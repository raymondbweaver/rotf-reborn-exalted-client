using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// util/TileRedrawer: the picture of a tile that its neighbours change. Tiles with a higher BlendPriority grow over its corners through ragged masks,
    /// tiles with an Edge get their border toward other tiles, and the "Composite" tile takes a quarter from each neighbour. Each combination
    /// is drawn once. Rows go down.
    /// </summary>
    public sealed class TileBlender
    {
        public const int Composite = 253, Nothing = 255;
        private readonly struct Sig : IEquatable<Sig>
        {
            private readonly ulong a, b; private readonly uint c;
            public Sig(int[] s) { a = (uint)s[0] | (ulong)(uint)s[1] << 16 | (ulong)(uint)s[2] << 32 | (ulong)(uint)s[3] << 48; b = (uint)s[4] | (ulong)(uint)s[5] << 16 | (ulong)(uint)s[6] << 32 | (ulong)(uint)s[7] << 48; c = (uint)s[8]; }
            public bool Equals(Sig o) => a == o.a && b == o.b && c == o.c;
            public override bool Equals(object o) => o is Sig s && Equals(s);
            public override int GetHashCode() => (a * 0x9E3779B97F4A7C15UL ^ b * 0xC2B2AE3D27D4EB4FUL ^ c).GetHashCode();
        }

        private sealed class Image
        {
            public readonly int W, H; public readonly Color32[] Px;
            public Image(int w, int h) { W = w; H = h; Px = new Color32[w * h]; }
            public static Image Of(Cell c) { if (!c.Valid) return null; var i = new Image(c.W, c.H); for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) i.Px[y * c.W + x] = c.At(x, y); return i; }
            public Image Clone() { var i = new Image(W, H); Px.CopyTo(i.Px, 0); return i; }
            /// <summary>BitmapUtil.rotateBitmapData: clockwise quarter turns.</summary>
            public Image Rotate(int turns)
            {
                Image i = this;
                for (turns &= 3; turns > 0; turns--) { var r = new Image(i.H, i.W); for (int y = 0; y < i.H; y++) for (int x = 0; x < i.W; x++) r.Px[x * r.W + (i.H - 1 - y)] = i.Px[y * i.W + x]; i = r; }
                return i;
            }
            /// <summary>copyPixels with an alpha mask, laid over what is there.</summary>
            public void Over(Image from, int left, int top, int w, int h, Image mask = null)
            {
                if (from == null) return;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int px = left + x, py = top + y; if (px >= W || py >= H || px >= from.W || py >= from.H || mask != null && (x >= mask.W || y >= mask.H)) continue;
                        Color32 s = from.Px[py * from.W + px], d = Px[py * W + px]; float a = s.a / 255f * (mask != null ? mask.Px[y * mask.W + x].a / 255f : 1);
                        if (a <= 0) continue;
                        float da = d.a / 255f * (1 - a), all = a + da;
                        Px[py * W + px] = new Color32(Mix(s.r, d.r, a, da, all), Mix(s.g, d.g, a, da, all), Mix(s.b, d.b, a, da, all), (byte)(all * 255 + 0.5f));
                    }
            }
            private static byte Mix(byte s, byte d, float a, float da, float all) => (byte)((s * a + d * da) / all + 0.5f);
            public Cell ToCell(ref int nextId)
            {
                var s = new PixelSource.Sheet { Id = --nextId, W = W, H = H, Px = new Color32[Px.Length] };
                for (int y = 0; y < H; y++) Array.Copy(Px, y * W, s.Px, (H - 1 - y) * W, W);
                return new Cell(s, 0, 0, W, H);
            }
        }

        private const int Inner = 0, Side0 = 1, Side1 = 2, Outer = 3, InnerP1 = 4, InnerP2 = 5;
        private static readonly string[] maskSets = { "inner_mask", "sides_mask", "sides_mask", "outer_mask", "innerP1_mask", "innerP2_mask" };
        private readonly Dictionary<Sig, Cell> cache = new Dictionary<Sig, Cell>(); // an invalid Cell: nothing to change
        private readonly Dictionary<int, Image> images = new Dictionary<int, Image>(); private readonly Dictionary<int, Image[]> edges = new Dictionary<int, Image[]>(), innerCorners = new Dictionary<int, Image[]>();
        private readonly Func<int, GroundDef> ground; private readonly Func<TextureDef, int, Cell> cellOf; private readonly Func<string, int, Cell> maskCell;
        /// <summary>Whether the server named this tile yet. One it did not counts as "the same" for edges (Map.lookupSquare gives null).</summary>
        public Func<int, int, bool> Known;
        private readonly System.Random random = new System.Random();
        private Image[][][] masks; private readonly int[] sig = new int[9]; private int nextId;

        public TileBlender(Func<int, GroundDef> ground, Func<TextureDef, int, Cell> cellOf, Func<string, int, Cell> maskCell) { this.ground = ground; this.cellOf = cellOf; this.maskCell = maskCell; }

        /// <summary>The changed picture of the tile at (x, y), or an invalid Cell when it stays as it is. background false: only what lies over it, for moving tiles.</summary>
        public Cell Redraw(World world, int x, int y, bool background)
        {
            int type = world.TileAt(x, y); var def = ground(type); if (def == null) return default;
            if (type == Composite) CompositeSig(world, x, y); else if (def.HasEdge) { if (!EdgeSig(world, x, y, def)) return default; } else BlendSig(world, x, y, def);
            var key = new Sig(sig);
            if (cache.TryGetValue(key, out var c)) return c;
            Image i = type == Composite ? DrawComposite() : def.HasEdge ? DrawEdges(def) : DrawBlend(background);
            return cache[key] = i == null ? default : i.ToCell(ref nextId);
        }

        private Image Picture(int type)
        {
            if (images.TryGetValue(type, out var i)) return i;
            var def = ground(type); return images[type] = def == null ? null : Image.Of(cellOf(def.Texture, 0));
        }

        // ---- blending

        private void BlendSig(World w, int cx, int cy, GroundDef def)
        {
            int own = w.TileAt(cx, cy), n = 0;
            for (int y = cy - 1; y <= cy + 1; y++)
                for (int x = cx - 1; x <= cx + 1; x++)
                {
                    int t = own;
                    if (w.Inside(x, y) && (x != cx || y != cy)) { t = w.TileAt(x, y); var g = ground(t); if (g == null || g.BlendPriority <= def.BlendPriority) t = own; }
                    sig[n++] = t;
                }
        }

        private Image DrawBlend(bool background)
        {
            int c = sig[4]; bool n = sig[1] != c, w = sig[3] != c, e = sig[5] != c, s = sig[7] != c;
            bool q0 = n || w || sig[0] != c, q1 = n || e || sig[2] != c, q2 = w || s || sig[6] != c, q3 = e || s || sig[8] != c;
            var own = Picture(c); if (own == null || !(q0 || q1 || q2 || q3)) return null;
            var to = background ? own.Clone() : new Image(own.W, own.H);
            if (q0) Quarter(to, 0, 0, 0, c, sig[3], sig[0], sig[1]);
            if (q1) Quarter(to, 1, 4, 0, c, sig[1], sig[2], sig[5]);
            if (q2) Quarter(to, 2, 0, 4, c, sig[7], sig[6], sig[3]);
            if (q3) Quarter(to, 3, 4, 4, c, sig[5], sig[8], sig[7]);
            return to;
        }

        private void Quarter(Image to, int quarter, int x, int y, int own, int n0, int n1, int n2)
        {
            if (own == n0 && own == n2) to.Over(Picture(n1), x, y, 4, 4, Mask(quarter, Outer));
            else if (own != n0 && own != n2)
            {
                if (n0 == n2) to.Over(Picture(n0), x, y, 4, 4, Mask(quarter, Inner));
                else { to.Over(Picture(n0), x, y, 4, 4, Mask(quarter, InnerP1)); to.Over(Picture(n2), x, y, 4, 4, Mask(quarter, InnerP2)); }
            }
            else if (own != n0) to.Over(Picture(n0), x, y, 4, 4, Mask(quarter, Side0));
            else to.Over(Picture(n2), x, y, 4, 4, Mask(quarter, Side1));
        }

        private Image Mask(int quarter, int kind)
        {
            if (masks == null)
            {
                masks = new Image[4][][]; var turns = new[] { -1, 0, 2, 1 };
                for (int q = 0; q < 4; q++)
                {
                    masks[q] = new Image[6][];
                    for (int k = 0; k < 6; k++)
                    {
                        var set = new List<Image>();
                        for (int i = 0; ; i++) { var m = Image.Of(maskCell(maskSets[k], i)); if (m == null) break; set.Add(m.Rotate(k == Side0 ? turns[q] - 1 : turns[q])); }
                        masks[q][k] = set.ToArray();
                    }
                }
            }
            var of = masks[quarter][kind]; return of.Length == 0 ? null : of[random.Next(of.Length)];
        }

        // ---- the composite tile

        private void CompositeSig(World w, int x, int y)
        {
            int Priority(int px, int py) => w.Inside(px, py) ? ground(w.TileAt(px, py))?.CompositePriority ?? -1 : -1;
            int p1 = Priority(x, y - 1), p3 = Priority(x - 1, y), p5 = Priority(x + 1, y), p7 = Priority(x, y + 1);
            int Corner(int pa, int ax, int ay, int pb, int bx, int by, int cx, int cy) =>
                pa < 0 && pb < 0 ? Priority(cx, cy) < 0 ? Nothing : w.TileAt(cx, cy) : pa < pb ? w.TileAt(bx, by) : w.TileAt(ax, ay);
            sig[0] = Corner(p1, x, y - 1, p3, x - 1, y, x - 1, y - 1); sig[1] = Corner(p1, x, y - 1, p5, x + 1, y, x + 1, y - 1);
            sig[2] = Corner(p3, x - 1, y, p7, x, y + 1, x - 1, y + 1); sig[3] = Corner(p5, x + 1, y, p7, x, y + 1, x + 1, y + 1);
            sig[4] = Composite; sig[5] = sig[6] = sig[7] = sig[8] = 0;
        }

        private Image DrawComposite()
        {
            var to = new Image(8, 8); for (int i = 0; i < to.Px.Length; i++) to.Px[i] = new Color32(0, 0, 0, 255);
            for (int q = 0; q < 4; q++) if (sig[q] != Nothing) to.Over(Picture(sig[q]), (q & 1) * 4, (q >> 1) * 4, 4, 4);
            return to;
        }

        // ---- edges

        private bool EdgeSig(World w, int cx, int cy, GroundDef def)
        {
            int own = w.TileAt(cx, cy), n = 0; bool any = false;
            for (int y = cy - 1; y <= cy + 1; y++)
                for (int x = cx - 1; x <= cx + 1; x++)
                {
                    if (x == cx && y == cy) { sig[n++] = own; continue; }
                    bool same = !w.Inside(x, y) || Known != null && !Known(x, y) || (def.SameTypeEdgeMode ? w.TileAt(x, y) == own : w.TileAt(x, y) != Nothing);
                    sig[n++] = same ? 1 : 0; any |= !same;
                }
            return any;
        }

        // GroundProperties.getEdges and getInnerCorners: the picture for the west side and the north west corner, turned to the others
        private Image[] Edges(GroundDef d)
        {
            if (edges.TryGetValue(d.Type, out var e)) return e;
            e = new Image[9]; Image side = Image.Of(cellOf(d.Edge, 0)), corner = d.Corner != null ? Image.Of(cellOf(d.Corner, 0)) : null;
            if (side != null) { e[3] = side; e[1] = side.Rotate(1); e[5] = side.Rotate(2); e[7] = side.Rotate(3); }
            if (corner != null) { e[0] = corner; e[2] = corner.Rotate(1); e[8] = corner.Rotate(2); e[6] = corner.Rotate(3); }
            return edges[d.Type] = e;
        }
        private Image[] InnerCorners(GroundDef d)
        {
            if (innerCorners.TryGetValue(d.Type, out var e)) return e;
            var corner = d.InnerCorner != null ? Image.Of(cellOf(d.InnerCorner, 0)) : null;
            if (corner != null) { e = new Image[9]; e[0] = corner; e[2] = corner.Rotate(1); e[8] = corner.Rotate(2); e[6] = corner.Rotate(3); }
            return innerCorners[d.Type] = e;
        }

        private Image DrawEdges(GroundDef d)
        {
            var to = Picture(sig[4])?.Clone(); if (to == null) return null;
            var e = Edges(d); var inner = InnerCorners(d); void Lay(Image i) { if (i != null) to.Over(i, 0, 0, i.W, i.H); }
            for (int i = 1; i < 8; i += 2) if (sig[i] == 0) Lay(e[i]);
            bool n = sig[1] != 0, w = sig[3] != 0, o = sig[5] != 0, s = sig[7] != 0;
            if (w && n && sig[0] == 0) Lay(e[0]); if (n && o && sig[2] == 0) Lay(e[2]); if (o && s && sig[8] == 0) Lay(e[8]); if (w && s && sig[6] == 0) Lay(e[6]);
            if (inner == null) return to;
            if (!w && !n) Lay(inner[0]); if (!n && !o) Lay(inner[2]); if (!o && !s) Lay(inner[8]); if (!w && !s) Lay(inner[6]);
            return to;
        }
    }
}
