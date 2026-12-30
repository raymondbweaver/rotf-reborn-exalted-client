using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>What a baked sprite looks like: the key of the cache the AIR client spreads over redrawCaches, glowHashes, sharedLow_ and CachingColorTransformer.</summary>
    public struct Look : IEquatable<Look>
    {
        [Flags] public enum Flag : ushort { None = 0, Raw = 4, Large = 8, Grey = 16, Red = 32, Icon = 64, Small = 128, Smooth = 256 }
        public Cell Cell, Mask; public int Size, Glow, Tex1, Tex2; public Flag Flags;
        /// <summary>0 to 10: how red a player with little health blinks.</summary>
        public byte Low;

        public bool Equals(Look o) => Cell.Equals(o.Cell) && Size == o.Size && Glow == o.Glow && Tex1 == o.Tex1 && Tex2 == o.Tex2 && Flags == o.Flags && Low == o.Low && Mask.Equals(o.Mask);
        public override bool Equals(object o) => o is Look l && Equals(l);
        public override int GetHashCode() => ((((Cell.GetHashCode() * 397 ^ Size) * 397 ^ Glow) * 397 ^ Tex1) * 397 ^ Tex2) * 397 ^ ((int)Flags << 4 | Low);
    }

    /// <summary>
    /// TextureRedrawer.redraw and GlowRedrawer.outlineGlow: a sprite enlarged 5 times its size percentage (nearest), its cloths dyed, with the hard
    /// one pixel outline at 80 % black and, with a glow colour, two soft glows. 12 pixels of room around it, but only 1 below, so the feet stand on the ground.
    /// </summary>
    public sealed class SpriteBaker
    {
        public const int Margin = 12;
        private readonly Dictionary<Look, Picture> baked = new Dictionary<Look, Picture>();
        private readonly WorldAtlas atlas; private readonly PixelSource source; private readonly Bitmap bitmap = new Bitmap();
        private readonly Func<string, int, Cell> cellOf;

        public SpriteBaker(WorldAtlas atlas, PixelSource source, Func<string, int, Cell> cellOf) { this.atlas = atlas; this.source = source; this.cellOf = cellOf; }

        public Picture Get(in Look look)
        {
            if (!look.Cell.Valid) return null;
            if (baked.TryGetValue(look, out var p) && p.Alive) { atlas.Use(p); return p; }
            Bake(look); p = atlas.Add(bitmap); if (p != null) baked[look] = p;
            return p;
        }

        /// <summary>The cell as it is: tiles, walls, models.</summary>
        public Picture Raw(Cell cell) => Get(new Look { Cell = cell, Flags = Look.Flag.Raw });

        private void Bake(in Look k)
        {
            if ((k.Flags & Look.Flag.Raw) != 0) { Copy(k.Cell, 0, 0, k.Cell.W, k.Cell.H, false); return; }
            if ((k.Flags & Look.Flag.Icon) != 0) { Icon(k.Cell); return; }
            if ((k.Flags & Look.Flag.Small) != 0) { Small(k); return; }
            if ((k.Flags & Look.Flag.Smooth) != 0) { Smooth(k); return; }
            Draw(bitmap, k);
            if (k.Low > 0) { float v = k.Low / 10f * 128 / 255; bitmap.Add(v, -v, -v); }
            bitmap.Glow(0, 0.8f, 1.4f, 255);
            if (k.Glow != 0 && k.Glow != -1) { bitmap.Glow(k.Glow, 0.5f, 16, 3); bitmap.Glow(k.Glow, 0.3f, 12, 2); }
            if ((k.Flags & Look.Flag.Red) != 0) bitmap.Grey(true);
            if ((k.Flags & Look.Flag.Grey) != 0) bitmap.Grey(false);
        }

        /// <summary>For the modern look: the picture at Size as a round, lit little figure. Pixels vote for the colour of every point between them; the outline, blurred, is its height.</summary>
        private void Smooth(in Look k)
        {
            Small(new Look { Cell = k.Cell, Mask = k.Mask, Tex1 = k.Tex1, Tex2 = k.Tex2 }); const int m = World3D.Bodies.Margin; int sw = bitmap.W, sh = bitmap.H; var from = new float[sw * sh * 4]; Array.Copy(bitmap.Px, from, from.Length);
            Measure(new Look { Cell = k.Cell, Size = k.Size }, out int w, out int h); float sx = k.Cell.W / (float)w, sy = k.Cell.H / (float)h; int W = w + 2 * Margin, H = h + Margin + ((k.Flags & Look.Flag.Large) != 0 ? Margin : 1); var a = new float[W * H]; var c = new Vector3[W * H]; var near = new Vector4[16]; var g = new float[16];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float px = (x - Margin + 0.5f) * sx + m, py = (y - Margin + 0.5f) * sy + m; int bx = Mathf.FloorToInt(px - 0.5f), by = Mathf.FloorToInt(py - 0.5f); float all = 0, solid = 0;
                    for (int i = 0; i < 16; i++) { int qx = bx + (i & 3) - 1, qy = by + (i >> 2) - 1; near[i] = Vector4.zero; if (qx >= 0 && qy >= 0 && qx < sw && qy < sh) { int o = (qy * sw + qx) * 4; float al = from[o + 3]; near[i] = al > 0.01f ? new Vector4(from[o] / al, from[o + 1] / al, from[o + 2] / al, al) : Vector4.zero; } float ex = px - qx - 0.5f, ey = py - qy - 0.5f; g[i] = Mathf.Exp(-(ex * ex + ey * ey) * 1.6f); all += g[i]; solid += g[i] * near[i].w; }
                    a[y * W + x] = solid / all; if (solid <= 0.01f) continue; Vector3 sum = Vector3.zero; float votes = 0;
                    for (int i = 0; i < 16; i++) { if (near[i].w < 0.1f) continue; float s = 0.035f; for (int j = 0; j < 16; j++) { if (near[j].w < 0.1f) continue; float d = ((Vector3)near[i] - (Vector3)near[j]).sqrMagnitude * 90; s += g[j] / (1 + d * d); } float v = g[i] * s * s * s; sum += (Vector3)near[i] * v; votes += v; }
                    if (votes > 0) c[y * W + x] = sum / votes;
                }
            bitmap.Reset(W, H); float A(int x, int y) => a[Mathf.Clamp(y, 0, H - 1) * W + Mathf.Clamp(x, 0, W - 1)]; float sharp = 1 / Mathf.Max(sx, 0.05f) * 0.8f; int r = Math.Max(1, (int)(0.5f / sx));
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float cover = Mathf.Clamp01((A(x, y) - 0.42f) * sharp + 0.5f), dark = Mathf.Clamp01((A(x, y) - 0.16f) * sharp * 0.8f + 0.3f) * 0.75f; if (dark > 0.01f && A(x, y) > 0.05f) bitmap.Put(x, y, 0.02f, 0.02f, 0.03f, dark); if (cover <= 0) continue;
                    var n = new Vector3(-(A(x + r, y) - A(x - r, y)), -(A(x, y + r) - A(x, y - r)), 0.55f).normalized; float lit = 0.45f + 0.75f * Mathf.Max(0, n.x * -0.5f + n.y * -0.62f + n.z * 0.6f), shine = Mathf.Pow(Mathf.Max(0, n.x * -0.28f + n.y * -0.35f + n.z * 0.89f), 30) * 0.16f; var q = c[y * W + x];
                    bitmap.Put(x, y, Mathf.Clamp01(q.x * lit + shine), Mathf.Clamp01(q.y * lit + shine), Mathf.Clamp01(q.z * lit + shine), cover);
                }
        }

        /// <summary>For the 3D bodies: the picture at its own size with its dyes and states, two clear pixels round it.</summary>
        private void Small(in Look k)
        {
            int cw = k.Cell.W, ch = k.Cell.H; const int m = World3D.Bodies.Margin; bitmap.Reset(cw + 2 * m, ch + 2 * m); bool dyed = k.Mask.Valid && (k.Tex1 != 0 || k.Tex2 != 0); Cell a = default, b = default; if (dyed) { a = Cloth(k.Tex1); b = Cloth(k.Tex2); }
            for (int y = 0; y < ch; y++)
                for (int x = 0; x < cw; x++)
                {
                    Color32 c = k.Cell.At(x, y); if (dyed) { Color32 q = k.Mask.At(x, y); if (q.a > 0) c = q.r > 0 ? Dye(k.Tex1, a, q.r, x * 5 + 2, y * 5 + 2, c) : q.g > 0 ? Dye(k.Tex2, b, q.g, x * 5 + 2, y * 5 + 2, c) : new Color32(0, 0, 0, 255); }
                    if (c.a > 0) bitmap.Put(x + m, y + m, c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
                }
            if (k.Low > 0) { float v = k.Low / 10f * 128 / 255; bitmap.Add(v, -v, -v); }
            if ((k.Flags & Look.Flag.Red) != 0) bitmap.Grey(true); if ((k.Flags & Look.Flag.Grey) != 0) bitmap.Grey(false);
        }

        /// <summary>The pixels of a cell with its dyes, rows from the top: what a figure takes its colours from.</summary>
        public Color32[] Dyed(Cell cell, Cell mask, int tex1, int tex2)
        {
            Small(new Look { Cell = cell, Mask = mask, Tex1 = tex1, Tex2 = tex2 }); const int m = World3D.Bodies.Margin; var o = new Color32[cell.W * cell.H]; for (int y = 0; y < cell.H; y++) for (int x = 0; x < cell.W; x++) o[y * cell.W + x] = bitmap.At(x + m, y + m); return o;
        }

        private void Copy(Cell c, int left, int top, int w, int h, bool keep)
        {
            if (!keep) bitmap.Reset(w, h);
            for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) { var p = c.At(x, y); if (p.a > 0) bitmap.Put(left + x, top + y, p.r / 255f, p.g / 255f, p.b / 255f, p.a / 255f); }
        }

        /// <summary>ConditionEffect's icons: 8 x 8 in 16 x 16, or 16 x 16 in 18 x 18, outlined with a small shadow.</summary>
        private void Icon(Cell c)
        {
            int size = c.W > 8 ? 18 : 16, at = c.W > 8 ? 2 : 4; // 1.5 in the AIR client, which nearest drawing rounds
            bitmap.Reset(size, size); Copy(c, at, at, size, size, true);
            bitmap.Glow(0, 0.8f, 1.4f, 255); bitmap.Glow(0, 0.3f, 6, 2);
        }

        /// <summary>The size of the enlarged picture without its margins (TextureRedrawer.resize).</summary>
        public static void Measure(in Look k, out int w, out int h)
        {
            bool dyed = k.Mask.Valid && (k.Tex1 != 0 || k.Tex2 != 0);
            if (dyed) { double s = 5 * (k.Size / 5 / 100.0); w = (int)(s * k.Cell.W * 5); h = (int)(s * k.Cell.H * 5); }
            else { double s = 5 * (k.Size / 100.0); w = (int)(s * k.Cell.W); h = (int)(s * k.Cell.H); }
        }

        private void Draw(Bitmap to, in Look k)
        {
            Measure(k, out int w, out int h);
            int cw = k.Cell.W, ch = k.Cell.H;
            to.Reset(w + 2 * Margin, h + Margin + ((k.Flags & Look.Flag.Large) != 0 ? Margin : 1));
            bool dyed = k.Mask.Valid && (k.Tex1 != 0 || k.Tex2 != 0);
            Cell cloth1 = default, cloth2 = default; if (dyed) { cloth1 = Cloth(k.Tex1); cloth2 = Cloth(k.Tex2); }
            for (int y = 0; y < h; y++)
            {
                int fy = Math.Min(ch * 5 - 1, (int)((y + 0.5) * ch * 5 / h)), sy = fy / 5;
                for (int x = 0; x < w; x++)
                {
                    int fx = Math.Min(cw * 5 - 1, (int)((x + 0.5) * cw * 5 / w)), sx = fx / 5; // in the picture 5 times as big, which the cloths are laid on
                    Color32 c = k.Cell.At(sx, sy);
                    if (dyed)
                    {
                        // retexture's shader: what the mask covers is opaque, dyed where it is red or green and black elsewhere
                        Color32 m = k.Mask.At(sx, sy);
                        if (m.a > 0) c = m.r > 0 ? Dye(k.Tex1, cloth1, m.r, fx, fy, c) : m.g > 0 ? Dye(k.Tex2, cloth2, m.g, fx, fy, c) : new Color32(0, 0, 0, 255);
                    }
                    if (c.a > 0) to.Put(x + Margin, y + Margin, c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
                }
            }
        }

        private Cell Cloth(int id)
        {
            int kind = id >> 24 & 255;
            return kind == 4 || kind == 5 || kind == 9 || kind == 10 ? cellOf("textile" + kind + "x" + kind, id & 0xFFFFFF) : default;
        }

        // getTexture: 0 leaves the picture, 1 is a plain colour, any kind it does not know the last plain colour, white at first
        private static Color32 Dye(int id, Cell cloth, byte shade, int x, int y, Color32 own)
        {
            if (id == 0) return own;
            Color32 c = cloth.Valid ? cloth.At(x % cloth.W, y % cloth.H) : id >> 24 == 1 ? new Color32((byte)(id >> 16), (byte)(id >> 8), (byte)id, 255) : new Color32(255, 255, 255, 255);
            return new Color32((byte)(c.r * shade / 255), (byte)(c.g * shade / 255), (byte)(c.b * shade / 255), 255);
        }

        public Cell CellOf(Texture2D t, Rect uv, int w, int h) => Cell.Of(source, t, uv, w, h);
    }
}
