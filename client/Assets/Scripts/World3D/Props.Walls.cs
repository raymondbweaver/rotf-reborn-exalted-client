using System.Collections.Generic;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>Which piece of wall a tile needs: what its neighbours are, whether it lies in snow, what hangs on it.</summary>
    public sealed partial class WorldObjects
    {
        private sealed class WallView { public Props.Model Model; public int More = -1, Next, Variant; public Cell Side, Top; public WallKind Kind; public WallPart Part; public Matrix4x4 At; }
        private readonly Dictionary<ObjectView, WallView> wallViews = new Dictionary<ObjectView, WallView>(); private readonly Dictionary<Cell, (WallKind, WallPart)> wallKinds = new Dictionary<Cell, (WallKind, WallPart)>();
        private static readonly int[] beside = { 0, 1, -1, 0, 0, -1, 1, 0, -1, 1, -1, -1, 1, -1, 1, 1 }; // south, west, north, east, then the corners after each

        /// <summary>Where nobody fights: there houses stand as high as houses.</summary>
        private bool Town => world != null && (world.Info.Name == "Nexus" || world.Info.Name == "Vault" || world.Info.Name == "Market" || world.Info.Name.StartsWith("Guild"));
        private static bool Low(ObjectDef d) => d.Model == "Table" || d.Model == "Table Edge";
        private static bool Tall(ObjectDef d) => d.Model == "Candy Col Whole" && d.Id.Contains(" Wall") && (d.Id.StartsWith("O3 ") || d.Id.StartsWith("SW "));
        /// <summary>True: this tile of wall, or of a table as long as several tiles, is there as a real one.</summary>
        private bool RealWall(ObjectView v, int high)
        {
            if (!wallViews.TryGetValue(v, out var w)) { wallViews[v] = w = new WallView { Next = int.MinValue }; int x = (int)v.E.X, y = (int)v.E.Y; w.Variant = (int)((uint)(x * 73856093 ^ y * 19349663) >> 5) % 3; w.At = Matrix4x4.Translate(Scene3D.At(x + 0.5, y + 0.5)); }
            if (now >= w.Next || w.Next - now > 5000)
            {
                bool low = high == 0; w.Next = now + 350 + (v.E.Id & 127); w.Side = Picture(v, out _, out _); if (!w.Side.Valid) return false; w.Top = low ? default : CellOf(sprites.Of(v.Def.Top, v.E.Id), out _); int x = (int)v.E.X, y = (int)v.E.Y, more = 0;
                if (low) { var words = v.Def.Id; w.Kind = Run(x, y) >= 10 ? WallKind.Parapet : WallKind.Table; w.Part = words.Contains("Cdle") ? WallPart.Torch : words.Contains("Bks") ? WallPart.Shelf : words.Contains("Paper") || words.Contains("Pp") ? WallPart.Laid : WallPart.None; }
                else { if (!wallKinds.TryGetValue(w.Side, out var kind)) { var k = WallStyle.Of(v.Def.Id, new PropInk(w.Side), out var part); wallKinds[w.Side] = kind = (k, part); } (w.Kind, w.Part) = kind; }
                for (int i = 0; i < 8; i++) { int px = x + beside[i * 2], py = y + beside[i * 2 + 1]; var s = world.Inside(px, py) ? ground.At(px, py) : null; var o = s?.Object; if (s == null || !s.HasTexture || o != null && !o.E.Dead && (low ? Low(o.Def) || o.IsWall : high == 2 && Tall(o.Def) || o.IsWall && (high == 1 || o.Kind == ObjectView.Kinds.DoubleWall))) more |= 1 << i; }
                w.More = more | (InSnow(x, y) ? 512 : 0) | (((uint)(x * 83492791 ^ y * 39916801) >> 7) % 7 == 0 ? 1024 : 0); if ((x + y & 1) == 0) w.More |= 2048; if (high == 2) w.More |= 4096;
                if (low && w.Kind == WallKind.Parapet && Town && ((more & 15) == 5 || (more & 15) == 10) && (w.More & 1024) == 0) { uint pick = (uint)(x * 39916801 ^ y * 83492791) >> 9; int e = (pick % 17) switch { 0 => 5, 1 => 4, 2 => 3, 3 => 1, 4 => 1, 5 => 6, 6 => 3, _ => 0 }; w.More |= e << 14; }
                if (!low && more != 255 && high == 1 && !Scene.Indoors) { uint pick = (uint)(x * 39916801 ^ y * 83492791) >> 9; bool timber = w.Kind == WallKind.Timber || w.Kind == WallKind.Plaster, straight = (more & 15) == 5 || (more & 15) == 10; int e = timber ? (pick % 13) switch { 0 => 1, 1 => InSnow(x, y) ? 2 : 1, 2 => 3, 3 => 4, 4 => 5, 5 => 6, 6 => 6, 7 => straight ? 7 : 2, _ => 0 } : w.Kind == WallKind.Stone || w.Kind == WallKind.Brick ? (pick % 9) switch { 0 => 1, 1 => 3, _ => 0 } : 0; int h = timber && straight | (more & 15) != 0 ? House(x, y, more) : 0; if (h != 0) { w.More = w.More & ~1024 | h; w.Variant = (h >> 17 & 7) % 3; if (e != 1 || (h >> 20 & 7) != 1) e = 0; } w.More |= e << 14; if (e == 4 || e == 5) w.More &= ~1024; }
            }
            if (w.Kind == WallKind.Picture) return false; bool first = Scene.First; if (!InView(v, first)) return true; var was = w.Model; bool tall = !first && high == 1 && (w.Kind == WallKind.Timber || w.Kind == WallKind.Plaster) && Town; int want = w.More | (first || tall ? 256 : 0) | (tall ? 1 << 25 : 0);
            var m = Props.Wall(v.Def, w.Side, w.Top, w.Kind, w.Part, want | (w.Kind == WallKind.Parapet ? 8192 : 0), w.Variant); if (m.Poured) return false; if (m.Ready) w.Model = m; else if (was != null && was.Ready && Props.Alive(was)) m = was; else return false; // until it is made the painted block stands there
            float s1 = cam.ScaleAt(v.E.X, v.E.Y); Props.Draw(m, w.At, Vector4.one, default, Scene.Detail > 1 || s1 * cam.PixelsPerUnit < (Scene.Detail == 1 ? 1.1f : 0.7f)); if (m.Flames.Length > 0) Glow(m, w.At, v.E.Id); return true;
        }
        /// <summary>A straight stretch of wall at least three tiles long is the front of a house. Where houses begin follows from the map, not from what has been seen of the wall, so that they stay as they are while more of it comes into sight.</summary>
        private int House(int x, int y, int mask)
        {
            bool ew = (mask & 10) != 0 && (mask & 5) == 0, ns = (mask & 5) != 0 && (mask & 10) == 0; if (!ew && !ns) return 0; int t = ew ? x : y, o = ew ? y : x;
            bool Wall(int px, int py) { var q = world.Inside(px, py) ? ground.At(px, py)?.Object : null; return q != null && !q.E.Dead && q.IsWall; } bool On(int i) => ew ? Wall(i, o) && !Wall(i, o - 1) && !Wall(i, o + 1) : Wall(o, i) && !Wall(o - 1, i) && !Wall(o + 1, i);
            int Plot(int i) { int nine = (i >= 0 ? i : i - 8) / 9; return nine * 2 + (i - nine * 9 < 4 ? 0 : 1); } int From(int p) => (p >> 1) * 9 + (p & 1) * 4; int To(int p) => From(p) + 3 + (p & 1); void Clip(int i, out int lo, out int hi) { int p = Plot(i); lo = hi = i; while (lo > From(p) && On(lo - 1)) lo--; while (hi < To(p) && On(hi + 1)) hi++; }
            // plots of four and five tiles in turn; what is left over of a plot, one or two tiles, goes to the house beside it
            Clip(t, out int a, out int b); if (b - a < 2) { if (b == To(Plot(t)) && On(b + 1)) Clip(b + 1, out a, out b); else if (a == From(Plot(t)) && On(a - 1)) { Clip(a - 1, out int a1, out int b1); if (b1 - a1 >= 2) (a, b) = (a1, b1); } } int from = From(Plot(a)); if (a == from && On(a - 1)) { Clip(a - 1, out int a1, out int b1); if (b1 - a1 < 2) a = a1; } if (b == To(Plot(b)) && On(b + 1)) { Clip(b + 1, out int a1, out int b1); if (b1 - a1 < 2 && !(b1 == To(Plot(b1)) && On(b1 + 1))) b = b1; } int n = b - a + 1, slot = t - a; if (n < 3) return 0;
            uint h = (uint)(from * 73856093 ^ o * 19349663 ^ (ew ? 0 : 83492791)); h = (h ^ h >> 13) * 1274126177; h ^= h >> 16; if ((h >> 4 & 1) != 0) slot = n - 1 - slot; int door = (n - 1) / 2; var part = slot == door ? HousePart.Door : slot == n - 1 ? HousePart.Chimney : slot == (n >= 5 ? 1 : 0) && (h >> 5) % 3 != 0 ? HousePart.Shop : HousePart.Window; return (int)(1 + h % 6) << 17 | (int)part << 20 | (t == a ? 1 << 23 : 0) | (t == b ? 1 << 24 : 0);
        }
        private readonly List<(Matrix4x4, int, int, bool, bool)> quays = new List<(Matrix4x4, int, int, bool, bool)>(); private int quaysAt, quayX = int.MinValue, quayY;
        /// <summary>Beams and posts where a deck ends at water. The land is looked over again twice a second, or when we have walked on.</summary>
        private void Quays()
        {
            if (!Solid || world == null) return; int cx = (int)cam.X, cy = (int)cam.Y; if (now - quaysAt > 500 || now < quaysAt || cx != quayX || cy != quayY)
            {
                quaysAt = now; quayX = cx; quayY = cy; quays.Clear(); for (int y = cy - 14; y <= cy + 14; y++) for (int x = cx - 17; x <= cx + 17; x++)
                    {
                        if (!world.Inside(x, y)) continue; var s = ground.At(x, y); if (s == null || !s.HasTexture) continue; var soil = Scene.SoilOf(s); if (!GroundStyle.Built(soil)) continue; int mask = 0; for (int i = 0; i < 4; i++) { int px = x + beside[i * 2], py = y + beside[i * 2 + 1]; var o = world.Inside(px, py) ? ground.At(px, py) : null; if (o != null && o.HasTexture && Scene.SoilOf(o) == Soil.Water) mask |= 1 << i; } if (mask != 0) quays.Add((Matrix4x4.Translate(Scene3D.At(x + 0.5, y + 0.5)), mask, (x + y) % 4 == 0 ? 0 : 1, InSnow(x, y), soil == Soil.Tile));
                    }
            }
            foreach (var (at, mask, variant, snowy, stone) in quays) { var m = Props.Quay(mask, variant, snowy, stone); if (m.Mesh != null) Props.Draw(m, at, Vector4.one, default, Scene.Detail > 1); }
        }
        private readonly List<(int, int)> run = new List<(int, int)>();
        /// <summary>How many table tiles hang together, counted up to 12: a dozen in a row are no table but the low wall of a garden or a quay.</summary>
        private int Run(int x, int y) { run.Clear(); run.Add((x, y)); for (int k = 0; k < run.Count && run.Count < 12; k++) for (int i = 0; i < 4; i++) { var q = (run[k].Item1 + beside[i * 2], run[k].Item2 + beside[i * 2 + 1]); if (run.Contains(q)) continue; var o = ground.At(q.Item1, q.Item2)?.Object; if (o != null && Low(o.Def)) run.Add(q); } return run.Count; }
        /// <summary>Its lamps and torches light what is round them.</summary>
        private void Glow(Props.Model m, in Matrix4x4 at, int id) { float beat = now / 1000f + id * 1.7f, flicker = 1 + 0.10f * Mathf.Sin(beat * 11) + 0.07f * Mathf.Sin(beat * 23.7f + 1); int n = Mathf.Min(2, m.Flames.Length); for (int i = 0; i < n; i++) { var f = m.Flames[i]; bool burns = f.Size > 0; Scene.Lights.Add(new Light3 { At = at.MultiplyPoint3x4(f.At) + (burns ? Sway(beat) * 0.7f : Vector3.zero), Reach = burns ? 6.8f : 4.6f, Color = burns ? Warm(f.Color) * (4.2f * flicker) : f.Color * 2.0f }); } }

        private readonly Dictionary<(int, int), (bool, int)> snowAt = new Dictionary<(int, int), (bool, int)>(); private World snowIn;
        /// <summary>Whether snow or ice lies near: looked up once for every four by four tiles, and again while part of it is unknown.</summary>
        private bool InSnow(int x, int y)
        {
            if (world != snowIn) { snowIn = world; snowAt.Clear(); }
            var key = (x >> 2, y >> 2); if (snowAt.TryGetValue(key, out var k) && (k.Item2 < 0 || now < k.Item2 && k.Item2 - now < 3000)) return k.Item1; int snow = 0, known = 0, cx = (x >> 2) * 4 + 2, cy = (y >> 2) * 4 + 2; for (int j = -6; j <= 6; j += 2) for (int i = -6; i <= 6; i += 2) { var s = ground.At(cx + i, cy + j); if (s == null || !s.HasTexture) continue; known++; var soil = Scene.SoilOf(s); if (soil == Soil.Snow || soil == Soil.Ice) snow++; }
            if (snowAt.Count > 4000) snowAt.Clear(); bool yes = snow * 8 > known; snowAt[key] = (yes, known > 46 ? -1 : now + 1500); return yes;
        }
    }
}
