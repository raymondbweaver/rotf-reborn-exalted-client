using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What a wall is built of. Picture: only its sprite says what it is, so it keeps the painted block.</summary>
    public enum WallKind : byte { Picture, Timber, Stone, Brick, Rock, Ice, Hedge, Plaster, Metal, Flesh, Candy, Parapet, Table }
    [Flags] public enum WallPart : byte { None = 0, Window = 1, Torch = 2, Door = 4, Banner = 8, Shelf = 16, Bars = 32, Painting = 64, Laid = 128 }

    /// <summary>The life on a town's walls.</summary>
    public enum WallExtra : byte { None, Ivy, Wreath, Cloth, Barrel, Crates, Awning, Chimney }

    /// <summary>What a tile of a longer wall is to the house that the wall is the front of.</summary>
    public enum HousePart : byte { None, Window, Door, Shop, Chimney }

    /// <summary>One tile of wall to build.</summary>
    public sealed class WallSpec
    {
        /// <summary>Bits 0 to 3: a wall goes on to the south, west, north, east; 4 to 7: also at the corner after each of them (south-west, north-west, north-east, south-east).</summary>
        public int Mask; public WallKind Kind; public WallPart Part; public PropInk Side, Top; public string Id = ""; public int Variant; public bool Tall, Snowy, Lamp, Post, Plain; public int Levels = 1; public WallExtra Extra;
        /// <summary>0: just a wall. Else which of the six house fronts; Start and End: its first and last tile, counted to the east or south.</summary>
        public int House; public HousePart Role; public bool Start, End, Above;
        public bool Joins(int side) => (Mask >> (side & 3) & 1) != 0; public bool Corner(int side) => (Mask >> 4 + (side & 3) & 1) != 0;
    }

    /// <summary>Sorts the game's walls by name, and by colour where that says nothing.</summary>
    public static class WallStyle
    {
        private static bool Any(HashSet<string> words, string list) { foreach (string w in list.Split(' ')) if (words.Contains(w)) return true; return false; }
        public static WallKind Of(string id, PropInk ink, out WallPart part)
        {
            part = WallPart.None; var w = new HashSet<string>(ShotStyle.Words(id)); if (id.StartsWith("EH ") || id.StartsWith("ASG ") || Any(w, "waterfall black invisible illu pokerface group todd retro atst fame") || id.StartsWith("SN") && !Any(w, "wall") && Any(w, "cw pl")) return WallKind.Picture;
            if (Any(w, "window")) part |= WallPart.Window; if (Any(w, "torch flame lit candles candle light glow") && !Any(w, "unlit")) part |= WallPart.Torch; if (Any(w, "door gate gt l")) part |= Any(w, "door gate") ? WallPart.Door : 0; if (Any(w, "banner curtains")) part |= WallPart.Banner; if (Any(w, "bookshelf shelf keg")) part |= WallPart.Shelf; if (Any(w, "bars brig")) part |= WallPart.Bars; if (Any(w, "painting portrait landscape drawing map kakejiku art")) part |= WallPart.Painting;
            if (Any(w, "ice frozen")) return WallKind.Ice; if (Any(w, "candy")) return WallKind.Candy; if (Any(w, "flesh maw vein") || id.StartsWith("pD")) return WallKind.Flesh; if (Any(w, "forrest forest hedge")) return WallKind.Hedge; if (Any(w, "lab machine factory iron vault")) return WallKind.Metal;
            if (Any(w, "japanese paper onsen")) return Any(w, "outside gate") ? WallKind.Stone : WallKind.Plaster; if (Any(w, "cave dirt earth rock") && !Any(w, "temple")) return WallKind.Rock; if (Any(w, "bricks brick")) return WallKind.Brick; if (Any(w, "wood wooden plank ghostship wine keg")) return WallKind.Timber; if (Any(w, "stone castle gothic temple tomb arena")) return WallKind.Stone;
            var h = Hue.Hsv(ink.All); return h.x > 14 && h.x < 46 && h.y > 0.42f && h.z > 0.2f ? WallKind.Timber : WallKind.Stone;
        }
    }

    /// <summary>Walls, a tile at a time: they fill their tile exactly and join their neighbours. From above they are a tile high, seen from the ground 1.8.</summary>
    public static class PropWalls
    {
        private static Vector3 V3(float x, float y, float z) => new Vector3(x, y, z); private static Vector3 Vary(Vector3 c, Rng r, float a) => c * (1 + r.Off(a));
        private static readonly Vector3 iron = Hue.Rgb(0x3E4044), warm = Hue.Rgb(0xFFB860);

        public static void Build(PropMaker m, WallSpec w)
        {
            var r = new Rng(w.Variant * 977 + w.Mask * 31 + (w.Tall ? 7 : 0)); m.Ground = 0.55f; float h = w.Tall ? 1.8f * w.Levels : w.Levels;
            switch (w.Kind)
            {
                case WallKind.Timber: case WallKind.Plaster: Timber(m, w, r, h); break;
                case WallKind.Rock: case WallKind.Ice: case WallKind.Flesh: case WallKind.Candy: case WallKind.Hedge: Crag(m, w, r, h); break;
                case WallKind.Parapet: Parapet(m, w, r); break; case WallKind.Table: Board(m, w, r); break;
                case WallKind.Metal: Plates(m, w, r, h); break;
                default: Stone(m, w, r, h); break;
            }
        }

        // ---- the frame of a side: it looks to -z, x runs to its right

        private static void Face(PropMaker m, int side) { m.Home(); m.Q = PropMaker.Spin(side * 90); }
        /// <summary>From where to where an open side's surface runs when it lies deep behind the edge of the tile.</summary>
        private static void Reach(WallSpec w, int side, float deep, out float from, out float to) { from = w.Joins(side + 1) ? w.Corner(side) ? -0.5f - deep : -0.5f : -0.5f + deep; to = w.Joins(side + 3) ? w.Corner(side + 3) ? 0.5f + deep : 0.5f : 0.5f - deep; }

        // ---- timber: a footing of field stones, posts and boards, a roof of shingles

        private static void Timber(PropMaker m, WallSpec w, Rng r, float h)
        {
            var k = w.Side; bool plaster = w.Kind == WallKind.Plaster, dark = Hue.Lum(k.All) < 0.22f; Vector3 board = Vector3.Lerp(k.Mean(d => d.H.z > 0.25f, k.Middle), dark ? Hue.Rgb(0x4A3A2E) : Hue.Rgb(0x74563E), 0.68f), beam = Vector3.Lerp(board * 0.62f, Hue.Rgb(0x3D2A1C), 0.45f), lime = Vector3.Lerp(k.Light, Hue.Rgb(0xCFC8BA), plaster ? 0.4f : 0.88f), field = Hue.Rgb(0x77736C); if (dark) lime *= 0.55f;
            bool house = w.House > 0, limed = house && w.House % 3 != 0; Vector3 tile = Vector3.Lerp(board * 0.78f, Hue.Rgb(0x5A4A3C), 0.55f); if (house) { int i = (w.House - 1) % 6; lime = Hue.Rgb(new[] { 0xCDC4B2, 0xBFA077, 0xD2CDC4, 0xA8715C, 0x9FA89C, 0xC4B48E }[i]); board = Vector3.Lerp(board, Hue.Rgb(new[] { 0x74563E, 0x5E4634, 0x6B5A48, 0x4F3E32, 0x6E5C48, 0x5A3E30 }[i]), 0.7f); beam = Hue.Rgb(new[] { 0x3E2C20, 0x33261E, 0x4A3A2C, 0x32241C, 0x3A3028, 0x402A1E }[i]); tile = Hue.Rgb(new[] { 0x6A4638, 0x4C4A4C, 0x5C4A38, 0x4A4440, 0x64503C, 0x5A3A32 }[i]); if (w.Part == 0) { if (w.Role == HousePart.Door) w.Part = WallPart.Door; else w.Part = WallPart.Window; } }
            float foot = w.Tall ? 0.24f : 0.17f, rise = w.Tall ? 0.30f : 0.21f, eave = h - rise, snow = w.Snowy ? 0.40f : 0; const float deep = 0.085f, post = 0.075f; if (w.Plain) { Simple(m, w, h, eave, limed ? lime * 0.9f : board, house ? tile : beam, deep, snow, limed); if (w.Role == HousePart.Door) Gable(m, w, r, eave, rise, deep, lime, beam, tile, snow); return; }
            for (int side = 0; side < 4; side++)
            {
                if (w.Joins(side)) continue; Face(m, side); Reach(w, side, deep, out float a, out float b); float zf = -0.5f + deep;
                // field stones, no two alike; the last ones meet the next tile's
                for (int row = 0; row < 2; row++) { float x = a - 0.01f; bool first = true; while (x < b - 0.02f) { float wide = r.R(0.15f, 0.27f); if (b - x - wide < 0.10f) wide = b - x + 0.01f; m.Snow = row == 1 ? snow * 0.9f : 0; m.Moss = w.Snowy ? 0 : 0.22f; m.Of(Mat.Stone, Vary(field, r, 0.20f), 0.9f); float y0 = row * foot * 0.52f, y1 = y0 + foot * r.R(0.50f, 0.60f); Chipped(m, r, V3(x + wide / 2, (y0 + y1) / 2, zf + 0.06f - (first || wide > b - x ? 0 : r.R(0, 0.015f))), V3(wide / 2 - 0.004f, (y1 - y0) / 2, 0.06f + deep * (row == 0 ? 0.92f : 0.66f)), 0.018f); x += wide; first = false; } }
                m.Moss = 0; m.Snow = 0; float mid = w.Tall ? eave * 0.50f : eave, y = foot; int boards = w.Tall ? 4 : 5; bool window = (w.Part & WallPart.Window) != 0 || w.Tall && w.Lamp && w.Part == 0 && (w.Extra == WallExtra.None || w.Extra == WallExtra.Chimney), door = (w.Part & WallPart.Door) != 0; float hole = window && !w.Tall ? 0.20f : 0, sill = w.Tall ? mid + 0.10f : foot + 0.10f, top = w.Tall ? eave - 0.16f : eave - 0.10f; if (w.Tall && window) hole = 0.17f; bool niche = (w.Extra == WallExtra.Barrel || w.Extra == WallExtra.Crates) && !window && !door; float ntop = w.Tall ? mid - 0.07f : eave - 0.13f;
                for (int i = 0; i < boards; i++)
                {
                    float y1 = foot + (mid - foot) * (i + 1) / boards, lie = r.R(0, 0.010f), cut = r.Is(0.35f) && !window ? r.R(a + 0.25f, b - 0.25f) : 99; void Board(float x0, float x1) { if (x1 - x0 < 0.01f) return; if (limed) { m.Of(Mat.Plain, lime * (y < foot + 0.05f ? 0.80f : 0.95f), 0.95f); m.Flat(V3(x0, y, zf + 0.012f), V3(x1, y, zf + 0.012f), V3(x1, y1, zf + 0.012f), V3(x0, y1, zf + 0.012f), Vector3.back); return; } m.Of(Mat.Wood, Vary(board, r, 0.17f), 0.72f); m.Box(V3((x0 + x1) / 2, (y + y1) / 2, zf + 0.02f - lie), V3((x1 - x0) / 2 + 0.001f, (y1 - y) / 2 - 0.003f, 0.02f), 0.007f); }
                    bool through = window && !w.Tall && y1 > sill && y < top, open = niche && y < ntop - 0.02f; if (open) { Board(a, -0.29f); Board(0.29f, b); } else if (through) { Board(a, -hole); Board(hole, b); } else if (cut < 90) { Board(a, cut - 0.003f); Board(cut + 0.003f, b); } else Board(a, b); y = y1;
                }
                m.Of(Mat.Wood, beam * 0.35f, 0.95f); if (niche) { m.Box(V3((a - 0.29f) / 2, eave / 2, zf + 0.055f), V3((-0.29f - a) / 2, eave / 2, 0.012f), 0.001f); m.Box(V3((b + 0.29f) / 2, eave / 2, zf + 0.055f), V3((b - 0.29f) / 2, eave / 2, 0.012f), 0.001f); m.Box(V3(0, (ntop + eave) / 2, zf + 0.055f), V3(0.29f, (eave - ntop) / 2, 0.012f), 0.001f); Niche(m, w, r, zf, foot, ntop, board, beam); } else m.Box(V3((a + b) / 2, eave / 2, zf + 0.055f), V3((b - a) / 2, eave / 2, 0.012f), 0.001f); // the dark behind the joints
                if (w.Tall)
                {
                    // the upper storey: lime between beams, a brace or a window
                    m.Of(Mat.Plain, lime, 0.95f); void Lime(float x0, float x1, float y0, float y1) => m.Box(V3((x0 + x1) / 2, (y0 + y1) / 2, zf + 0.030f), V3((x1 - x0) / 2, (y1 - y0) / 2, 0.018f), 0.004f); if (window) { Lime(a, -hole, mid, eave); Lime(hole, b, mid, eave); Lime(-hole, hole, mid, sill); Lime(-hole, hole, top, eave); } else Lime(a, b, mid, eave);
                    m.Of(Mat.Wood, beam, 0.75f); m.Box(V3((a + b) / 2, mid, zf - 0.008f), V3((b - a) / 2, 0.045f, 0.040f), 0.012f); if (!window && w.Part == 0 && (w.Extra == WallExtra.None || w.Extra >= WallExtra.Barrel && w.Extra != WallExtra.Awning)) { float lean = w.Variant % 2 == 0 ? 1 : -1; Beam(m, V3(lean * -0.40f, mid + 0.03f, zf + 0.004f), V3(lean * 0.02f, eave - 0.06f, zf + 0.004f), 0.062f, 0.034f); }
                }
                if (window) Window(m, w, r, V3(0, (sill + top) / 2, zf), hole, (top - sill) / 2, beam, w.Tall);
                if (door) Door(m, w, r, zf, w.Tall ? 1.22f : eave - 0.06f, board, beam);
                if (house) Front(m, w, r, zf, a, b, foot, mid, eave, lime, board, beam, limed, door);
                if ((w.Part & WallPart.Banner) != 0) Banner(m, w, zf - 0.02f, eave - 0.10f, w.Tall ? 0.9f : 0.55f); if ((w.Part & WallPart.Shelf) != 0) Shelf(m, w, r, zf, foot, eave - 0.06f, beam); if ((w.Part & WallPart.Painting) != 0) Painting(m, w, zf, w.Tall ? 1.05f : 0.50f, w.Tall ? 0.30f : 0.24f, beam);
                // posts: at every corner, at a wall's end, and along a run on every second tile
                m.Of(Mat.Wood, beam, 0.75f); if (!w.Joins(side + 1)) m.Box(V3(-0.5f + deep * 0.75f, (eave + foot * 0.4f) / 2, -0.5f + deep * 0.75f), V3(post, (eave - foot * 0.4f) / 2, post), 0.016f);
                if (w.Joins(side + 1) && w.Post && !w.Corner(side)) m.Box(V3(-0.5f + 0.002f, (eave + foot * 0.6f) / 2, zf), V3(post * 0.85f, (eave - foot * 0.6f) / 2, post * 0.75f), 0.014f);
                m.Of(Mat.Wood, Vary(beam, r, 0.06f), 0.72f); float pa = w.Joins(side + 1) ? a : -0.5f + 0.012f, pb = w.Joins(side + 3) ? b : 0.5f - 0.012f; m.Box(V3((pa + pb) / 2, eave - 0.038f, -0.5f + deep * 0.75f + 0.02f), V3((pb - pa) / 2, 0.040f, deep * 0.75f), 0.010f);
                if ((w.Part & WallPart.Torch) != 0) Torch(m, V3(0, w.Tall ? 1.05f : 0.60f, zf - 0.01f), 0.9f); else if (w.Lamp && !w.Tall && w.Part == 0) Lantern(m, V3(0, eave - 0.10f, -0.5f + deep * 0.2f), 0.24f, beam);
                Extras(m, w, r, zf, a, b, foot, eave, window, sill, hole, beam);
            }
            Roof(m, w, r, eave, rise, tile, beam, snow); m.Home(); if (w.Role == HousePart.Door) Gable(m, w, r, eave, rise, deep, lime, beam, tile, snow); if (w.End || w.Start) Party(m, w, r, eave, rise, lime, snow); m.Home(); m.Snow = 0; if (w.Extra == WallExtra.Chimney || w.Role == HousePart.Chimney) Chimney(m, w, r, eave + rise);
        }
        private static void Beam(PropMaker m, Vector3 a, Vector3 b, float wide, float deep) { Vector3 d = b - a, o = m.O; var q = m.Q; m.O = o + q * ((a + b) / 2); m.Q = q * PropMaker.Turn(Vector3.forward, Mathf.Atan2(-d.x, d.y) * Mathf.Rad2Deg); m.Box(Vector3.zero, V3(wide / 2, d.magnitude / 2, deep), 0.010f); m.O = o; m.Q = q; }

        /// <summary>The wall without its details: for shadows and for afar.</summary>
        private static void Simple(PropMaker m, WallSpec w, float h, float eave, Vector3 board, Vector3 roof, float deep, float snow, bool limed = false)
        {
            for (int side = 0; side < 4; side++) if (!w.Joins(side)) { Face(m, side); Reach(w, side, deep, out float a, out float b); m.Of(limed ? Mat.Plain : Mat.Wood, board * 0.92f, 0.8f); m.Wall(a, b, 0, eave, -0.5f + deep, true); m.Of(Mat.Wood, roof, 0.8f); m.Flat(V3(a, eave - 0.03f, -0.5f), V3(b, eave - 0.03f, -0.5f), V3(b, eave - 0.03f, -0.5f + deep), V3(a, eave - 0.03f, -0.5f + deep), Vector3.down); }
            m.Snow = snow; Slopes(w, (o, q, lo, hi, side) => { m.O = o; m.Q = q; m.Of(Mat.Wood, Vector3.Lerp(roof, Hue.Rgb(0x5A4A3C), 0.5f), 0.85f); Vector3 P(float u, float v) => V3(v, eave + (h - eave) * u * 2, u); Vector3 n = V3(0, 0.5f, -(h - eave)).normalized; m.Flat(P(0, lo(0)), P(0, hi(0)), P(0.5f, hi(0.5f)), P(0.5f, lo(0.5f)), n); }, (o, q) => { m.O = o; m.Q = q; m.Of(Mat.Wood, roof, 0.85f); m.Flat(V3(0, h, 0), V3(0.5f, h, 0), V3(0.5f, h, 0.5f), V3(0, h, 0.5f), Vector3.up); }); m.Home(); m.Snow = 0;
        }

        /// <summary>A roof over any run of walls: each quarter of the tile rises with the distance to the nearest open tile. slope: its frame (u inward from the eave is z, v along it is x), where a row at u begins and ends; flat: the inner quarters.</summary>
        private static void Slopes(WallSpec w, Action<Vector3, Quaternion, Func<float, float>, Func<float, float>, int> slope, Action<Vector3, Quaternion> flat)
        {
            for (int side = 0; side < 4; side++)
            {
                // the quarter to the left of this side, between it and the next; x: 0 at the corner, z: 0 at this side's edge
                var q = PropMaker.Spin(side * 90); Vector3 o = q * V3(-0.5f, 0, -0.5f); int next = (side + 1) & 3; var q2 = PropMaker.Spin(next * 90); Vector3 o2 = q2 * V3(0.5f, 0, -0.5f); bool a = !w.Joins(side), b = !w.Joins(next), c = !w.Corner(side);
                if (a && b) { slope(o, q, u => u, u => 0.5f, side); slope(o2, q2, u => -0.5f, u => -u, next); } else if (a) slope(o, q, u => 0, u => 0.5f, side); else if (b) slope(o2, q2, u => -0.5f, u => 0, next); else if (c) { slope(o, q, u => 0, u => u, side); slope(o2, q2, u => -u, u => 0, next); } else flat(o, q);
            }
        }
        private static void Roof(PropMaker m, WallSpec w, Rng r, float eave, float rise, Vector3 c, Vector3 beam, float snow)
        {
            const int rows = 4; m.Snow = snow * 0.55f; m.Moss = w.Snowy ? 0 : 0.12f;
            Slopes(w, (o, q, lo, hi, side) =>
            {
                m.O = o; m.Q = q; Vector3 n = V3(0, 0.5f, -rise).normalized; for (int i = 0; i < rows; i++)
                {
                    float u0 = i * 0.5f / rows, u1 = (i + 1.25f) * 0.5f / rows, step = 0.125f, off = (i & 1) * 0.0625f; if (u1 > 0.5f) u1 = 0.5f; for (float v = -0.5f - off; v < 0.5f; v += step)
                    {
                        float L(float x, float u) => Mathf.Clamp(x, lo(u), hi(u)); float a0 = L(v + 0.003f, u0), b0 = L(v + step - 0.003f, u0), a1 = L(v + 0.003f, u1), b1 = L(v + step - 0.003f, u1); if (b0 - a0 < 0.004f && b1 - a1 < 0.004f) continue; float lift = 0.020f + r.R(0, 0.009f), low = u0 - (i == 0 ? 0 : r.R(0, 0.012f)); Vector3 P(float x, float u, float up) => V3(x, eave + rise * u * 2 + up, u);
                        m.Of(Mat.Wood, Vary(c, r, 0.20f), 0.85f); m.Shingle(P(a0, low, lift), P(b0, low, lift), P(b1, u1, 0.004f), P(a1, u1, 0.004f), n, 0.022f);
                    }
                }
            }, (o, q) => { m.O = o; m.Q = q; for (int i = 0; i < 4; i++) { m.Of(Mat.Wood, Vary(c, r, 0.16f), 0.85f); m.Box(V3(0.25f, eave + rise - 0.012f, 0.0625f + i * 0.125f), V3(0.25f, 0.014f, 0.0605f), 0.004f); } });
            if (w.Snowy) Blanket(m, w, eave + 0.012f, rise, 0.045f);
            // the ridge
            for (int side = 0; side < 4; side++) if (w.Joins(side) && (!w.Joins(side + 1) || !w.Corner(side)) && (!w.Joins(side + 3) || !w.Corner(side + 3))) { Face(m, side); m.Of(Mat.Wood, Vary(beam, r, 0.1f), 0.8f); for (int i = -1; i <= 1; i += 2) { m.O = m.Q * V3(0, eave + rise + 0.016f, -0.25f); m.Q = PropMaker.Spin(side * 90) * PropMaker.Turn(Vector3.forward, i * 24); m.Box(V3(-i * 0.030f, -0.004f, 0), V3(0.034f, 0.009f, 0.252f), 0.004f); m.Q = PropMaker.Spin(side * 90); } }
            m.Home(); m.Snow = snow; int joins = 0; for (int i = 0; i < 4; i++) if (w.Joins(i)) joins++; if (joins < 2 || joins == 2 && w.Joins(0) != w.Joins(2) && (w.Mask >> 4 & (w.Joins(0) ? w.Joins(1) ? 1 : 8 : w.Joins(1) ? 2 : 4)) == 0) { m.Of(Mat.Wood, beam, 0.75f); m.Lathe(8, 0.052f, eave + rise - 0.03f, 0.055f, eave + rise + 0.030f, 0.030f, eave + rise + 0.045f, 0.034f, eave + rise + 0.065f, 0.001f, eave + rise + 0.10f); } // a finial where ridges meet or end
            m.Moss = 0;
        }

        /// <summary>Snow that lies on a roof or a wall's top: thick, soft, its lower edge wandering, and it goes on over the next tile.</summary>
        private static void Blanket(PropMaker m, WallSpec w, float y, float rise, float thick)
        {
            m.Of(Mat.Snow, Hue.Rgb(0xF2F6FB), 0.9f); m.Moss = 0; const int nu = 7, nv = 12; Slopes(w, (o, q, lo, hi, side) =>
            {
                m.O = o; m.Q = q; float brim = rise > 0 ? 0.115f : y < 0.7f ? 0.20f : 0.13f; float Edge(float v, float u) { float x = v + 0.5f, near = Mathf.Clamp01(Mathf.Min(Mathf.Abs(v - lo(u)), Mathf.Abs(hi(u) - v)) * 9); return brim + near * (0.050f * Mathf.Sin(x * 12.5664f + side * 1.3f) * Mathf.Sin(x * 6.28319f + 0.6f) + 0.026f * Mathf.Sin(x * 25.1327f + side)); } float Deep(float u, float v) { float t = Mathf.Clamp01((u - Edge(v, brim)) / 0.10f); return thick * Mathf.Sqrt(t * (2 - t)) * (1 + 0.22f * Mathf.Sin(v * 12.5664f) * Mathf.Sin(u * 12.5664f)); }
                m.Strip(nu + 1, nv + 1, (i, j) => { float t = i / (float)nu, u0 = 0.5f * t, v = Mathf.Lerp(lo(u0), hi(u0), j / (float)nv), u = i == nu ? 0.5f : Mathf.Lerp(Edge(v, brim), 0.5f, t * t * 0.7f + t * 0.3f); v = Mathf.Clamp(v, lo(u), hi(u)); return V3(v, y + rise * u * 2 + (i == 0 ? -0.012f : Deep(u, v)), u); }, (i, j, p) => { const float e = 0.012f; return V3(-(Deep(p.z, p.x + e) - Deep(p.z, p.x - e)) / (2 * e), 1, -(Deep(p.z + e, p.x) - Deep(p.z - e, p.x)) / (2 * e) * 0.6f - rise * 2 - (i == 0 ? 1.5f : 0)); });
            }, (o, q) => { m.O = o; m.Q = q; m.Strip(5, 5, (i, j) => V3(j / 4f * 0.5f, y + rise + thick * (1 + 0.25f * Mathf.Sin(j / 4f * 6.28319f) * Mathf.Sin(i / 4f * 6.28319f)), i / 4f * 0.5f), (i, j, p) => Vector3.up); });
            m.Home();
        }
        private static void Icicles(PropMaker m, Rng r, float a, float b, float y, float z, int n) { for (int i = 0; i < n; i++) { float x = r.R(a, b), l = r.R(0.03f, 0.11f); m.Of(Mat.Crystal, Hue.Rgb(0xCFE6F6), 0.08f, 0.03f); m.Stick(V3(x, y + 0.01f, z), V3(x, y - l, z), 0.010f, 0.001f, 5); } }

        // ---- the low walls of towns, and tables that run over several tiles

        private static void Parapet(PropMaker m, WallSpec w, Rng r)
        {
            Vector3 board = Vector3.Lerp(w.Side.All, Hue.Rgb(0x74563E), 0.62f), beam = Vector3.Lerp(board * 0.62f, Hue.Rgb(0x3D2A1C), 0.45f), field = Hue.Rgb(0x7B776F); float h = w.Tall ? 0.78f : 0.42f, foot = w.Tall ? 0.20f : 0.13f, cap = 0.055f, snow = w.Snowy ? 0.12f : 0; const float deep = 0.075f;
            for (int side = 0; side < 4; side++)
            {
                if (w.Joins(side)) continue; Face(m, side); Reach(w, side, deep, out float a, out float b); float zf = -0.5f + deep; if (w.Plain) { m.Of(Mat.Wood, board * 0.92f, 0.8f); m.Wall(a, b, 0, h, zf, false); continue; }
                float x = a; bool first = true; while (x < b - 0.02f) { float wide = r.R(0.17f, 0.30f); if (b - x - wide < 0.11f) wide = b - x; m.Snow = snow; m.Moss = w.Snowy ? 0 : 0.22f; m.Of(Mat.Stone, Vary(field, r, 0.20f), 0.9f); Chipped(m, r, V3(x + wide / 2, foot / 2, zf + 0.045f - (first ? 0 : r.R(0, 0.012f))), V3(wide / 2 - 0.004f, foot * r.R(0.46f, 0.54f), 0.05f + deep * 0.6f), 0.016f); x += wide; first = false; } m.Moss = m.Snow = 0;
                int n = Mathf.Max(3, Mathf.RoundToInt((b - a) / 0.145f)); for (int i = 0; i < n; i++) { float x0 = Mathf.Lerp(a, b, i / (float)n), x1 = Mathf.Lerp(a, b, (i + 1f) / n); m.Of(Mat.Wood, Vary(board, r, 0.18f), 0.75f); m.Box(V3((x0 + x1) / 2, (foot + h - cap) / 2, zf + 0.02f - r.R(0, 0.008f)), V3((x1 - x0) / 2 - 0.003f, (h - cap - foot) / 2, 0.018f), 0.006f); } // boards on end
                m.Of(Mat.Wood, beam, 0.72f); m.Box(V3((a + b) / 2, foot + 0.022f, zf - 0.006f), V3((b - a) / 2, 0.022f, 0.022f), 0.006f); if (w.Tall) m.Box(V3((a + b) / 2, h * 0.62f, zf - 0.006f), V3((b - a) / 2, 0.026f, 0.022f), 0.006f); m.C = beam * 0.35f; m.Wall(a, b, 0, h - 0.02f, zf + 0.036f, false);
                if (w.Snowy) Icicles(m, r, a, b, h - cap, -0.488f, 4);
            }
            // the cap: long planks that lie along the wall, mitred where it turns
            m.Home(); if (w.Plain) { m.Of(Mat.Wood, board, 0.8f); m.Snow = snow; m.Flat(V3(-0.5f, h, -0.5f), V3(0.5f, h, -0.5f), V3(0.5f, h, 0.5f), V3(-0.5f, h, 0.5f), Vector3.up); m.Snow = 0; return; } m.Snow = snow;
            Slopes(w, (o, q, lo, hi, side) => { m.O = o; m.Q = q; for (int i = 0; i < 3; i++) { float u0 = i / 6f + (i == 0 ? 0.004f : 0.003f), u1 = (i + 1) / 6f - 0.003f; m.Of(Mat.Wood, Vary(i == 0 ? beam * 1.15f : board * 0.95f, r, 0.12f), 0.72f); m.Plank(V3(lo(u0), h, u0), V3(hi(u0), h, u0), V3(hi(u1), h, u1), V3(lo(u1), h, u1), cap, 0.008f); } }, (o, q) => { m.O = o; m.Q = q; m.Of(Mat.Wood, Vary(board, r, 0.12f), 0.75f); m.Box(V3(0.25f, h - cap / 2, 0.25f), V3(0.247f, cap / 2, 0.247f), 0.008f); });
            if (w.Snowy) Blanket(m, w, h - 0.002f, 0, 0.040f);
            // posts at corners and ends, and on every second joint; some carry a lantern
            m.Home(); for (int side = 0; side < 4; side++) { bool open = !w.Joins(side), next = !w.Joins(side + 1); if (open && next) { Vector3 at = PropMaker.Spin(side * 90) * V3(-0.40f, 0, -0.40f); int ends = 0; for (int i = 0; i < 4; i++) if (w.Joins(i)) ends++; if (ends < 2) Newel(m, w, at, h, beam, snow, false); } }
            { int ends = 0; Vector3 way = Vector3.zero; for (int i = 0; i < 4; i++) if (w.Joins(i)) { ends++; way += PropMaker.Spin(i * 90) * Vector3.back; } if (ends >= 2 && way.sqrMagnitude > 0.5f && (w.Mask & 240) == 0) Newel(m, w, Vector3.zero, h, beam, snow, true); else if (w.Post && w.Lamp && (w.Mask & 240) == 0) Newel(m, w, Vector3.zero, h, beam, snow, true); }
            m.Home(); m.Snow = 0; if (w.Extra != WallExtra.None) Laden(m, w, r, h + (w.Snowy ? 0.03f : 0), beam);
        }
        /// <summary>What people have put down on a low wall: it stands on the wall's own tile, where nobody can walk.</summary>
        private static void Laden(PropMaker m, WallSpec w, Rng r, float y, Vector3 beam)
        {
            bool ew = w.Joins(1) || w.Joins(3); var turn = ew ? Quaternion.identity : PropMaker.Spin(90); float snow = w.Snowy ? 0.30f : 0; void Crate(Vector3 at, float t, float spin) => m.In(at + V3(0, t / 2, 0), PropMaker.Spin(spin), 1, () => { m.Snow = snow; m.Of(Mat.Wood, Vary(Hue.Rgb(0x86643F), r, 0.14f), 0.8f); m.Box(Vector3.zero, V3(t * 0.47f, t * 0.47f, t * 0.47f), 0.008f); m.C *= 0.72f; for (int f = 0; f < 4; f++) { var q = m.Q; m.Q = q * PropMaker.Spin(f * 90); for (int i = -1; i <= 1; i += 2) { m.Box(V3(i * t * 0.42f, 0, -t * 0.475f), V3(t * 0.075f, t * 0.5f, 0.010f), 0.003f); m.Box(V3(0, i * t * 0.42f, -t * 0.482f), V3(t * 0.5f, t * 0.075f, 0.010f), 0.003f); } m.Q = q; } for (int i = -1; i <= 1; i += 2) m.Box(V3(0, t * 0.482f, i * t * 0.42f), V3(t * 0.5f, 0.010f, t * 0.075f), 0.003f); });
            void Cask(Vector3 at, float h) { m.O += m.Q * at; float t = h * 0.36f; m.Snow = 0; m.Of(Mat.Wood, Vary(Hue.Rgb(0x75563C), r, 0.12f), 0.75f); m.Lathe(16, 16, 0.02f, new[] { t * 0.82f, 0, t * 0.97f, h * 0.28f, t, h * 0.5f, t * 0.97f, h * 0.72f, t * 0.82f, h, t * 0.76f, h }); m.Snow = snow; m.Lathe(14, t * 0.77f, h * 0.965f, 0.001f, h * 0.97f); m.Snow = 0; m.Of(Mat.Metal, iron, 0.45f); foreach (float f in new[] { 0.12f, 0.36f, 0.64f, 0.88f }) { float e = t * (0.82f + 0.19f * Mathf.Sin(f * Mathf.PI)); m.Lathe(18, e, h * f - 0.012f, e + 0.006f, h * f, e, h * f + 0.012f); } m.O -= m.Q * at; }
            m.Home(); m.Q = turn; switch (w.Extra)
            {
                case WallExtra.Crates: Crate(V3(-0.17f, y, 0.02f), 0.36f, r.Off(10)); Crate(V3(0.21f, y, -0.05f), 0.29f, r.Off(18)); Crate(V3(-0.12f, y + 0.36f, 0.0f), 0.25f, r.Off(24)); break;
                case WallExtra.Barrel: Cask(V3(-0.17f, y, 0.03f), 0.46f); Cask(V3(0.20f, y, -0.06f), 0.38f); m.Of(Mat.Cloth, Hue.Rgb(0x9A8560), 0.95f); m.Snow = snow * 0.7f; m.Ball(V3(0.02f, y + 0.08f, -0.25f), V3(0.13f, 0.10f, 0.10f), 2); m.Of(Mat.Cloth, Hue.Rgb(0xA08A62), 0.95f); m.Stick(V3(0.02f, y + 0.16f, -0.25f), V3(0.03f, y + 0.21f, -0.26f), 0.025f, 0.045f, 8); break;
                case WallExtra.Cloth:
                    m.Of(Mat.Wood, beam, 0.7f); m.Stick(V3(0, y - 0.05f, 0), V3(0, y + 1.12f, 0), 0.032f, 0.026f, 8); m.Of(Mat.Metal, Hue.Rgb(0xB08A3C), 0.32f); m.Prism(V3(0, y + 1.12f, 0), Vector3.up, 0.13f, 0.024f, 6, r, 0.7f); m.Q = Quaternion.identity; PropForms.HangCloth(m, V3(0, y + 1.02f, -0.045f), 0.16f, 0.74f, Hue.Rgb(new[] { 0x7A2A28, 0x2C4668, 0x3E5A3C }[w.Variant % 3]), w.Variant % 2); break;
                case WallExtra.Ivy: // a small fir in a tub, or a bush in summer
                    m.O = V3(0, y, 0); m.Of(Mat.Wood, Vary(Hue.Rgb(0x6A4C34), r, 0.1f), 0.75f); m.Lathe(14, 14, 0.03f, new[] { 0.15f, 0, 0.19f, 0.20f, 0.20f, 0.23f, 0.17f, 0.23f, 0.165f, 0.19f, 0.001f, 0.19f }); m.Of(Mat.Metal, iron, 0.45f); m.Lathe(18, 0.168f, 0.05f, 0.176f, 0.065f, 0.172f, 0.08f); m.Lathe(18, 0.187f, 0.155f, 0.195f, 0.17f, 0.191f, 0.185f); m.Of(Mat.Bark, Hue.Rgb(0x54402F), 0.95f); m.Stick(V3(0, 0.18f, 0), V3(0, 0.80f, 0), 0.020f, 0.004f, 6); m.Snow = snow * 0.7f; m.Sway = 0;
                    for (int i = 0; i < 40; i++) { float t = i / 40f, a = i * 2.39996f, l = Mathf.Lerp(0.27f, 0.06f, t); m.Of(Mat.Leaf, Vary(Hue.Rgb(0x3A5434), r, 0.18f), 0.6f); m.Frond(V3(0, 0.25f + t * 0.52f, 0), V3(Mathf.Cos(a), 0.05f + t * 0.7f, Mathf.Sin(a)), l, l * 0.72f, 38, 3, LeafCell.Needles, 0.32f, 0.4f, 0.03f, 0.78f); } break;
                default: // sacks and a rolled cloth
                    m.Snow = snow * 0.8f; for (int i = 0; i < 4; i++) { m.Of(Mat.Cloth, Vary(Hue.Rgb(0x948060), r, 0.12f), 0.95f); Vector3 c = V3(i == 3 ? -0.03f : (i - 1) * 0.22f, y + (i == 3 ? 0.23f : 0.085f), r.Off(0.05f)); m.In(c, PropMaker.Spin(r.Off(30)), 1, () => { m.Ball(Vector3.zero, V3(0.14f, 0.10f, 0.115f), 2); for (int s = -1; s <= 1; s += 2) m.Ball(V3(s * 0.12f, 0.035f, 0), V3(0.028f, 0.024f, 0.045f), 1); }); } break;
            }
            m.Home(); m.Snow = 0;
        }
        private static void Newel(PropMaker m, WallSpec w, Vector3 at, float h, Vector3 wood, float snow, bool lamp)
        {
            float t = lamp ? 0.085f : 0.07f, up = h + (lamp ? 0.20f : 0.13f); m.At(at, Quaternion.identity); m.Snow = 0; m.Of(Mat.Wood, wood, 0.72f); m.Box(V3(0, up / 2, 0), V3(t, up / 2, t), 0.014f); m.Box(V3(0, h + 0.035f, 0), V3(t + 0.014f, 0.016f, t + 0.014f), 0.008f); m.Snow = snow * 4; m.Lathe(4, 0.001f, up - 0.005f, (t + 0.03f) * 1.41f, up, (t + 0.03f) * 1.41f, up + 0.025f, 0.02f, up + 0.075f, 0.001f, up + 0.08f); m.Snow = 0; Turned(m, 45, 3 * 4 * 5);
            if (!lamp || !w.Lamp && !w.Tall && !w.Post) { m.Home(); return; } float s = 0.26f; m.At(at + V3(0, up + 0.06f, 0), PropMaker.Spin(45), s); m.Of(Mat.Metal, iron, 0.42f); m.Lathe(4, 0.001f, 0, 0.32f, 0, 0.33f, 0.06f, 0.001f, 0.06f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f; m.Stick(V3(Mathf.Cos(a) * 0.28f, 0.05f, Mathf.Sin(a) * 0.28f), V3(Mathf.Cos(a) * 0.32f, 0.66f, Mathf.Sin(a) * 0.32f), 0.026f, 0.026f, 4); } m.Snow = snow * 4; m.Lathe(4, 0.001f, 0.64f, 0.42f, 0.65f, 0.42f, 0.70f, 0.14f, 0.90f, 0.05f, 0.94f, 0.05f, 1.04f, 0.001f, 1.05f); m.Snow = 0; m.Of(Mat.Bulb, warm, 0.3f, 1.5f); m.Lathe(4, 0.24f, 0.07f, 0.27f, 0.64f); m.Flame(V3(0, 0.36f, 0), 0, new Color(1, 0.70f, 0.36f)); m.Home();
        }
        /// <summary>Turns the last corners that were made about the maker's own axis.</summary>
        private static void Turned(PropMaker m, float degrees, int count) { var q = PropMaker.Spin(degrees); for (int i = Mathf.Max(0, m.V.Count - count); i < m.V.Count; i++) { var v = m.V[i]; if (v.P.y < m.O.y + 0.3f && count > 60) continue; v.P = m.O + q * (v.P - m.O); Vector3 n = q * (V3((sbyte)v.N.r, (sbyte)v.N.g, (sbyte)v.N.b) / 127f); v.N = new Color32(unchecked((byte)(sbyte)(n.x * 127)), unchecked((byte)(sbyte)(n.y * 127)), unchecked((byte)(sbyte)(n.z * 127)), v.N.a); m.V[i] = v; } }

        private static void Board(PropMaker m, WallSpec w, Rng r)
        {
            Vector3 c = w.Side.All; var hs = Hue.Hsv(c); c = Hue.From(hs.x, Mathf.Min(0.55f, hs.y * 0.85f), Mathf.Max(0.16f, hs.z)); const float h = 0.42f; float y = w.Tall ? 0.52f : h; bool along = w.Joins(1) || w.Joins(3) || !w.Joins(0) && !w.Joins(2); m.Home(); if (!along) m.Q = PropMaker.Spin(90); m.Of(Mat.Wood, c, 0.5f); if (w.Plain) { m.Box(V3(0, y - 0.03f, 0), V3(0.5f, 0.03f, 0.5f), 0.01f); return; }
            for (int i = 0; i < 6; i++) { m.C = Vary(c, r, 0.12f); m.Box(V3(0, y - 0.022f, (i - 2.5f) / 6), V3(0.5f, 0.022f, 1 / 12f - 0.002f), 0.006f); } m.Home(); for (int side = 0; side < 4; side++) if (!w.Joins(side)) { Face(m, side); m.Of(Mat.Wood, c * 0.72f, 0.55f); { float a = w.Joins(side + 1) ? -0.5f : -0.44f, b = w.Joins(side + 3) ? 0.5f : 0.44f; m.Box(V3((a + b) / 2, y - 0.085f, -0.45f), V3((b - a) / 2, 0.045f, 0.018f), 0.004f); } if (!w.Joins(side + 1)) { m.O = m.Q * V3(-0.42f, 0, -0.42f); m.Lathe(4, 0.055f, 0, 0.058f, 0.05f, 0.05f, 0.06f, 0.062f, y - 0.05f); } }
            m.Home(); if ((w.Part & WallPart.Torch) != 0) { m.Of(Mat.Flesh, Hue.Rgb(0xEFE4CB), 0.35f, 0.06f); m.Lathe(14, 0.05f, y, 0.045f, y + 0.02f, 0.032f, y + 0.025f, 0.030f, y + 0.17f, 0.001f, y + 0.165f); m.Flame(V3(0, y + 0.18f, 0), 0.10f, PropMaker.Fire); }
            if ((w.Part & WallPart.Shelf) != 0) for (int i = 0; i < 3; i++) { Vector3 o = V3(r.Off(0.28f), y, r.Off(0.28f)); for (int j = 0; j < 1 + r.I(3); j++) { m.At(o + V3(0, j * 0.052f, 0), PropMaker.Spin(r.F() * 90)); m.Of(Mat.Skin, Hue.From(r.F() * 360, 0.5f, 0.36f), 0.5f); m.Box(0, 0, 0, 0.21f, 0.048f, 0.15f, 0.008f); m.Of(Mat.Cloth, Hue.Rgb(0xE8DDC2), 0.9f); m.Box(0.006f, 0.008f, 0, 0.205f, 0.032f, 0.154f, 0.002f); } }
            if ((w.Part & WallPart.Laid) != 0) for (int i = 0; i < 3; i++) { m.At(V3(r.Off(0.3f), y + 0.004f + i * 0.003f, r.Off(0.3f)), PropMaker.Spin(r.F() * 360)); m.Of(Mat.Cloth, Hue.Rgb(0xE6DABB), 0.95f); m.Box(0, 0, 0, 0.20f, 0.003f, 0.27f, 0.001f); m.C = Hue.Rgb(0x5A4E40); for (int j = 0; j < 6; j++) m.Box(-0.01f, 0.003f, 0.09f - j * 0.032f, r.R(0.10f, 0.15f), 0.0015f, 0.005f, 0.0005f); }
            m.Home();
        }

        // ---- the life on a town's walls: all of it keeps to the wall's own tile, but for what hangs above everybody's head

        private static void Niche(PropMaker m, WallSpec w, Rng r, float zf, float y0, float y1, Vector3 board, Vector3 beam) // a store in the wall
        {
            const float x = 0.29f, deep = 0.35f; m.Of(Mat.Wood, board * 0.42f, 0.95f); float zb = zf + deep; m.Wall(-x, x, y0 - 0.02f, y1, zb, false); for (int i = -1; i <= 1; i += 2) m.Flat(V3(i * x, y0 - 0.02f, zf), V3(i * x, y0 - 0.02f, zb), V3(i * x, y1, zb), V3(i * x, y1, zf), V3(-i, 0, 0)); m.C = board * 0.6f; m.Flat(V3(-x, y0, zf), V3(x, y0, zf), V3(x, y0, zb), V3(-x, y0, zb), Vector3.up); m.C = board * 0.35f; m.Flat(V3(-x, y1, zf), V3(x, y1, zf), V3(x, y1, zb), V3(-x, y1, zb), Vector3.down);
            m.Of(Mat.Wood, beam, 0.75f); for (int i = -1; i <= 1; i += 2) m.Box(V3(i * (x + 0.012f), (y0 + y1) / 2, zf - 0.004f), V3(0.030f, (y1 - y0) / 2, 0.034f), 0.009f); m.Box(V3(0, y1 + 0.015f, zf - 0.006f), V3(x + 0.045f, 0.030f, 0.036f), 0.009f); float room = y1 - y0 - 0.03f;
            if (w.Extra == WallExtra.Barrel) { float h = Mathf.Min(0.42f, room); for (int k = 0; k < 2; k++) { float t = h * (k == 0 ? 0.33f : 0.27f), q = k == 0 ? 1 : 0.80f; Vector3 o = V3(k == 0 ? -0.10f : 0.17f, y0, zf + (k == 0 ? 0.16f : 0.13f)); m.O += m.Q * o; m.Of(Mat.Wood, Vary(Hue.Rgb(0x7A5638), r, 0.12f), 0.75f); m.Lathe(16, 16, 0.02f, new[] { t * 0.82f, 0, t * 0.97f, h * q * 0.28f, t, h * q * 0.5f, t * 0.97f, h * q * 0.72f, t * 0.82f, h * q, t * 0.76f, h * q, t * 0.75f, h * q * 0.96f, 0.001f, h * q * 0.96f }); m.Of(Mat.Metal, iron, 0.45f); foreach (float f in new[] { 0.13f, 0.36f, 0.64f, 0.87f }) { float e = t * (0.82f + 0.19f * Mathf.Sin(f * Mathf.PI)); m.Lathe(18, e, h * q * f - 0.012f, e + 0.006f, h * q * f, e, h * q * f + 0.012f); } m.O -= m.Q * o; } }
            else { for (int k = 0; k < 3; k++) { float t = k == 2 ? 0.17f : 0.24f, y = k == 2 ? y0 + 0.235f : y0; if (y + t > y1) break; Vector3 o = V3(k == 0 ? -0.14f : k == 1 ? 0.14f : -0.05f, y + t / 2, zf + 0.15f + r.Off(0.02f)); m.Of(Mat.Wood, Vary(Hue.Rgb(0x8A6844), r, 0.14f), 0.8f); m.Box(o, V3(t * 0.48f, t * 0.48f, t * 0.46f), 0.008f); m.C *= 0.82f; for (int i = -1; i <= 1; i += 2) { m.Box(o + V3(i * t * 0.42f, 0, -t * 0.47f), V3(t * 0.07f, t * 0.49f, 0.008f), 0.003f); m.Box(o + V3(0, i * t * 0.42f, -t * 0.475f), V3(t * 0.49f, t * 0.07f, 0.008f), 0.003f); } } }
        }
        private static void Extras(PropMaker m, WallSpec w, Rng r, float zf, float a, float b, float foot, float eave, bool window, float sill, float hole, Vector3 beam)
        {
            if (window) // a box of earth under the window: flowers in summer, fir and berries in snow
            {
                float x = hole + 0.05f, y = sill - 0.075f, z = zf - 0.040f; m.Of(Mat.Wood, Vector3.Lerp(beam, Hue.Rgb(0x6E4E34), 0.5f), 0.75f); m.Box(V3(0, y, z), V3(x, 0.040f, 0.036f), 0.007f); m.Of(Mat.Bark, Hue.Rgb(0x3A2C20), 0.95f); m.Box(V3(0, y + 0.036f, z), V3(x - 0.012f, 0.008f, 0.028f), 0.003f); m.Snow = w.Snowy ? 0.34f : 0; int n = (int)(x * 90); for (int i = 0; i < n; i++) { Vector3 p = V3(r.Off(x * 0.95f), y + 0.040f, z + r.Off(0.02f)); m.Of(Mat.Leaf, Vary(w.Snowy ? Hue.Rgb(0x34502F) : Hue.Rgb(0x4E6E34), r, 0.2f), 0.6f); m.Frond(p, V3(r.Off(0.7f), 1, r.R(-0.9f, 0.1f)), r.R(0.05f, 0.10f), 0.045f, 60, 2, w.Snowy ? LeafCell.Needles : LeafCell.Small, 0.2f, 0.7f, 0.04f); if (i % 3 == 0) { m.Of(Mat.Flesh, w.Snowy ? Hue.Rgb(0x9A2A28) : Hue.Rgb(new[] { 0xB04A5A, 0xD0B060, 0xC8C0D0 }[r.I(3)]), 0.5f); m.Ball(p + V3(r.Off(0.02f), r.R(0.03f, 0.065f), -0.020f), w.Snowy ? 0.008f : 0.014f, 1); } } m.Snow = 0;
            }
            if (w.Part != WallPart.None && !(w.Tall && w.Role == HousePart.Shop) || w.House > 0 && !w.Tall) return; float top = eave - 0.09f; m.Sway = 0;
            switch (w.Role == HousePart.Shop ? WallExtra.Awning : w.Extra)
            {
                case WallExtra.Ivy: { m.Of(Mat.Bark, Hue.Rgb(0x4A3A2A), 0.95f); float x0 = r.Off(0.25f); for (int i = 0; i < 4; i++) { var p = new Vector3[6]; for (int j = 0; j < 6; j++) p[j] = V3(Mathf.Clamp(x0 + (i - 1.5f) * 0.10f * j + r.Off(0.03f), a + 0.03f, b - 0.03f), j / 5f * top * r.R(0.85f, 1), zf - 0.006f); m.Tube(p, new[] { 0.012f, 0.010f, 0.008f, 0.006f, 0.004f, 0.002f }, 4); } m.Snow = w.Snowy ? 0.25f : 0; m.Sway = 0.03f; int n = (int)(95 * top); for (int i = 0; i < n; i++) { float t = Mathf.Sqrt(r.F()), x = Mathf.Clamp(x0 + r.Off(0.12f + 0.30f * t), a + 0.04f, b - 0.04f); m.Of(Mat.Leaf, Vary(r.Is(0.25f) ? Hue.Rgb(0x6A4A2A) : Hue.Rgb(0x3E5630), r, 0.22f), 0.5f); m.Card(V3(x, t * top, zf - r.R(0.012f, 0.045f)), (Vector3.back + r.Ball() * 0.45f).normalized, V3(r.Off(0.5f), -1, 0), r.R(0.13f, 0.20f), LeafCell.Ivy, Vector3.back + Vector3.up * 0.5f, r.R(0.7f, 1)); } m.Sway = 0; m.Snow = 0; break; }
                case WallExtra.Wreath: { float y = w.Tall ? 1.10f : 0.50f, q = w.Tall ? 0.17f : 0.13f; m.Snow = w.Snowy ? 0.22f : 0; for (int i = 0; i < 78; i++) { float g = i * 6.2832f / 78; Vector3 d = V3(Mathf.Cos(g), Mathf.Sin(g), 0), e = V3(-d.y, d.x, 0); m.Of(Mat.Leaf, Vary(Hue.Rgb(0x35532F), r, 0.2f), 0.6f); m.Frond(V3(0, y, zf - 0.018f) + d * q, e + d * r.Off(0.9f) + V3(0, 0, -0.5f), q * 0.62f, q * 0.55f, 25, 2, LeafCell.Needles, 0.2f, 0.75f, 0); } m.Snow = 0; m.Of(Mat.Flesh, Hue.Rgb(0x9A2A28), 0.35f); for (int i = 0; i < 9; i++) { float g = i * 0.70f; m.Ball(V3(Mathf.Cos(g) * q, y + Mathf.Sin(g) * q, zf - 0.050f), 0.012f, 1); } m.Of(Mat.Cloth, Hue.Rgb(0x8E2A2A), 0.8f); for (int i = -1; i <= 1; i += 2) { m.Tube(new[] { V3(0, y - q, zf - 0.055f), V3(i * q * 0.38f, y - q * 0.75f, zf - 0.060f), V3(i * q * 0.55f, y - q, zf - 0.058f), V3(0, y - q, zf - 0.055f) }, new[] { 0.008f, 0.017f, 0.018f, 0.008f }, 5); m.Tube(new[] { V3(0, y - q, zf - 0.055f), V3(i * q * 0.35f, y - q * 1.7f, zf - 0.045f) }, new[] { 0.010f, 0.016f }, 5); } break; }
                case WallExtra.Cloth: { int c = w.Variant; PropForms.HangCloth(m, V3(0, top, zf - 0.030f), w.Tall ? 0.19f : 0.15f, w.Tall ? 0.95f : 0.50f, Hue.Rgb(new[] { 0x7A2A28, 0x2C4668, 0x3E5A3C }[c % 3]), c % 2); break; }
                case WallExtra.Awning:
                    if (!w.Tall) goto case WallExtra.Wreath; else
                    {
                        float y0 = 1.50f, y1 = 1.27f, z0 = zf - 0.01f, z1 = w.Above ? -0.62f : -0.82f; Vector3 cream = Hue.Rgb(0xC6B898), c = Hue.Rgb(new[] { 0x74302A, 0x2F4A62, 0x4E5E38 }[w.Variant % 3]); int n = 8; for (int i = 0; i < n; i++) { float x0 = Mathf.Lerp(-0.47f, 0.47f, i / (float)n), x1 = Mathf.Lerp(-0.47f, 0.47f, (i + 1f) / n); m.Of(Mat.Cloth, i % 2 == 0 ? c : cream, 0.92f); m.Strip(6, 2, (j, k) => { float t = j / 5f; return V3(k == 0 ? x0 : x1, Mathf.Lerp(y0, y1, t) - 0.035f * Mathf.Sin(t * Mathf.PI), Mathf.Lerp(z0, z1, t)); }, (j, k, p) => V3(0, 1, -0.4f)); m.Strip(2, 3, (j, k) => V3(Mathf.Lerp(x0, x1, k / 2f), y1 - (j == 0 ? 0 : k == 1 ? 0.085f : 0.045f), z1 - 0.002f), (j, k, p) => V3(0, 0.1f, -1)); }
                        m.Of(Mat.Wood, beam, 0.7f); m.Stick(V3(-0.48f, y1 + 0.004f, z1 + 0.01f), V3(0.48f, y1 + 0.004f, z1 + 0.01f), 0.012f, 0.012f, 7); for (int i = -1; i <= 1; i += 2) m.Stick(V3(i * 0.44f, 1.02f, zf), V3(i * 0.44f, y1, z1 + 0.02f), 0.012f, 0.012f, 7);
                        // and under it a sign on an iron arm
                        m.Of(Mat.Metal, iron, 0.45f); m.Stick(V3(0, 1.36f, zf), V3(0, 1.36f, zf - 0.30f), 0.008f, 0.008f, 6); m.In(V3(0, 1.21f, zf - 0.17f), PropMaker.Spin(90), 1, () => { m.Of(Mat.Wood, Hue.Rgb(0x6E4E34), 0.6f); m.Slab(new[] { new Vector2(-0.12f, -0.085f), new Vector2(0.12f, -0.085f), new Vector2(0.13f, 0.055f), new Vector2(0, 0.105f), new Vector2(-0.13f, 0.055f) }, 0.022f, 0.006f); m.Of(Mat.Metal, Hue.Rgb(0xB08A3C), 0.32f); for (int side = -1; side <= 1; side += 2) switch (w.Variant % 3) { case 0: m.Ring(V3(0, -0.01f, side * 0.013f), Vector3.forward, 0.045f, 0.007f, 18, 5); m.Box(V3(0, 0.01f, side * 0.014f), V3(0.007f, 0.035f, 0.004f), 0.002f); break; case 1: m.Box(V3(0, 0, side * 0.014f), V3(0.008f, 0.060f, 0.004f), 0.002f); m.Box(V3(0, 0.025f, side * 0.014f), V3(0.035f, 0.007f, 0.004f), 0.002f); break; default: m.Ball(V3(0, -0.02f, side * 0.014f), V3(0.036f, 0.036f, 0.006f), 1); m.Box(V3(0, 0.03f, side * 0.014f), V3(0.012f, 0.026f, 0.004f), 0.002f); break; } }); m.Of(Mat.Metal, iron, 0.45f); foreach (float z in new[] { zf - 0.08f, zf - 0.26f }) m.Stick(V3(0, 1.36f, z), V3(0, 1.28f, z), 0.003f, 0.003f, 4);
                    }
                    break;
            }
        }
        // ---- houses: a long wall is the front of several

        /// <summary>Doorstep and lamp, the lower windows, a shop's window and board, the timbers of a limed front.</summary>
        private static void Front(PropMaker m, WallSpec w, Rng r, float zf, float a, float b, float foot, float mid, float eave, Vector3 lime, Vector3 board, Vector3 beam, bool limed, bool door)
        {
            void Bar(float x0, float y0, float x1, float y1, float wide = 0.050f) { m.Of(Mat.Wood, Vary(beam, r, 0.08f), 0.75f); Beam(m, V3(x0, y0, zf + 0.004f), V3(x1, y1, zf + 0.004f), wide, 0.020f); }
            if (limed) { float top = w.Tall ? mid : eave; if (!door) { Bar(-0.40f, foot, -0.40f, top); Bar(0.40f, foot, 0.40f, top); if (w.Tall || w.Role != HousePart.Shop) { float y = w.Tall ? foot + 0.10f : foot + 0.06f; Bar(-0.40f, y, 0.40f, y, 0.042f); } if (w.Role == HousePart.Chimney) { Bar(-0.40f, foot + 0.02f, -0.24f, top - 0.05f, 0.042f); Bar(0.40f, foot + 0.02f, 0.24f, top - 0.05f, 0.042f); } } else { Bar(-0.44f, foot, -0.44f, top, 0.040f); Bar(0.44f, foot, 0.44f, top, 0.040f); } }
            if (door)
            {
                m.Snow = w.Snowy ? 0.2f : 0; m.Of(Mat.Stone, Hue.Rgb(0x8A857C), 0.85f); m.Box(V3(0, 0.022f, zf - 0.050f), V3(0.36f, 0.024f, 0.050f), 0.010f); m.Snow = 0; if (w.Tall) { m.Of(Mat.Bulb, warm, 0.3f, 0.85f); m.Box(V3(0, 1.10f, zf - 0.030f), V3(0.26f, 0.060f, 0.004f), 0.002f); m.Of(Mat.Wood, beam, 0.7f); for (int i = -1; i <= 1; i++) m.Box(V3(i * 0.13f, 1.10f, zf - 0.036f), V3(0.008f, 0.062f, 0.006f), 0.002f); }
                Lantern(m, V3(0.43f, w.Tall ? 1.24f : eave - 0.07f, zf - 0.035f), w.Tall ? 0.26f : 0.21f, beam); return;
            }
            if (w.Tall)
            {
                bool shop = w.Role == HousePart.Shop; float wide = shop ? 0.34f : 0.19f, high = shop ? 0.20f : 0.155f, y = foot + (mid - foot) * (shop ? 0.55f : 0.60f); Vector3 at = V3(0, y, zf - 0.050f); Window(m, w, r, at, wide, high, beam, false);
                if (shop) { m.Of(Mat.Wood, beam, 0.7f); for (int i = -1; i <= 1; i += 2) m.Box(at + V3(i * wide * 0.5f, 0, 0.026f), V3(0.009f, high, 0.012f), 0.003f); m.Of(Mat.Wood, Vary(board, r, 0.1f), 0.65f); m.Box(V3(0, y - high - 0.035f, zf - 0.045f), V3(wide + 0.07f, 0.014f, 0.050f), 0.005f); for (int i = 0; i < 6; i++) { float x = -wide * 0.8f + i * wide * 0.32f; m.Of(i % 2 == 0 ? Mat.Metal : Mat.Flesh, Hue.Rgb(new[] { 0xB08A3C, 0x8E3A2E, 0x8A8E92, 0x4E6E3C }[(i + w.Variant) % 4]), 0.35f); m.Ball(V3(x, y - high + 0.045f, zf - 0.024f), V3(0.024f, r.R(0.020f, 0.042f), 0.010f), 1); } }
            }
            else if (w.Role == HousePart.Shop) // from above: a painted board under the eave
            {
                m.Of(Mat.Wood, Hue.Rgb(new[] { 0x6A2E28, 0x2C4660, 0x4A5A36 }[w.Variant % 3]), 0.6f); m.Box(V3(0, eave - 0.075f, zf - 0.040f), V3(0.30f, 0.050f, 0.014f), 0.006f); m.Of(Mat.Metal, Hue.Rgb(0xC09A48), 0.35f); m.Box(V3(0, eave - 0.075f, zf - 0.058f), V3(0.045f, 0.028f, 0.005f), 0.003f); for (int i = -1; i <= 1; i += 2) for (int k = 0; k < 3; k++) m.Box(V3(i * (0.095f + k * 0.062f), eave - 0.075f, zf - 0.056f), V3(0.020f, k % 2 == 0 ? 0.020f : 0.011f, 0.004f), 0.002f);
            }
        }
        /// <summary>A gable over the door: its small roof runs back to the ridge.</summary>
        private static void Gable(PropMaker m, WallSpec w, Rng r, float eave, float rise, float deep, Vector3 lime, Vector3 beam, Vector3 tile, float snow)
        {
            float g = 0.43f, top = eave + rise + (w.Tall ? 0.16f : 0.045f), low = eave - 0.015f, z0 = -0.5f - (w.Tall ? 0.03f : 0), zw = -0.5f + deep * 0.62f; for (int side = 0; side < 4; side++)
            {
                if (w.Joins(side)) continue; Face(m, side); m.Snow = 0; m.Of(Mat.Plain, lime, 0.95f); int k = m.Vert(V3(-g + 0.03f, low, zw), Vector3.back, 0, 0); m.Vert(V3(g - 0.03f, low, zw), Vector3.back, 1, 0); m.Vert(V3(0, top - 0.02f, zw), Vector3.back, 0.5f, 1); m.Tri(k, k + 1, k + 2);
                if (!w.Plain) { m.Of(Mat.Wood, beam, 0.72f); m.Box(V3(0, low + 0.012f, zw - 0.012f), V3(g, 0.026f, 0.022f), 0.006f); float y = Mathf.Lerp(low, top, 0.42f), q = (top - low) * 0.20f; m.Of(Mat.Bulb, warm, 0.3f, 0.8f); m.Ball(V3(0, y, zw - 0.004f), V3(q, q, 0.006f), 2); m.Of(Mat.Wood, beam, 0.72f); m.Ring(V3(0, y, zw - 0.008f), Vector3.forward, q, 0.012f, 16, 5); m.Box(V3(0, y, zw - 0.012f), V3(0.007f, q, 0.005f), 0.002f); m.Box(V3(0, y, zw - 0.012f), V3(q, 0.007f, 0.005f), 0.002f); }
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 A = V3(s * (g + 0.02f), low, z0), B = V3(0, top, z0), n = V3(s * (top - low), g, 0).normalized; Vector3 Back(float f) { var q = Vector3.Lerp(A, B, f); q.z = Mathf.Clamp(-0.5f + 0.5f * (q.y - eave) / rise + 0.035f, z0 + 0.01f, 0.003f); return q; } m.Snow = snow * 0.5f; int rows = w.Plain ? 2 : 5; for (int i = 0; i < rows; i++)
                    {
                        float f0 = i / (float)rows, f1 = Mathf.Min(1, (i + 1.2f) / rows); Vector3 a0 = Vector3.Lerp(A, B, f0), b0 = Back(f0), a1 = Vector3.Lerp(A, B, f1), b1 = Back(f1); int parts = w.Plain ? 1 : 1 + (int)((b0.z - a0.z) / 0.13f);
                        for (int j = 0; j < parts; j++) { float t0 = j / (float)parts, t1 = (j + 0.95f) / parts, lift = w.Plain ? 0.01f : 0.012f + r.R(0, 0.008f); m.Of(Mat.Wood, Vary(tile, r, 0.18f), 0.85f); Vector3 u = n * lift; int v = m.Vert(Vector3.Lerp(a0, b0, t0) + u, n, 0, j * 0.13f); m.Vert(Vector3.Lerp(a0, b0, t1) + u, n, 0, (j + 0.95f) * 0.13f); m.Vert(Vector3.Lerp(a1, b1, t1), n, 0.14f, (j + 0.95f) * 0.13f); m.Vert(Vector3.Lerp(a1, b1, t0), n, 0.14f, j * 0.13f); m.Quad(v, v + 1, v + 2, v + 3); Vector3 e0 = Vector3.Lerp(a0, b0, t0) + u, e1 = Vector3.Lerp(a0, b0, t1) + u, d = Vector3.down * 0.018f; Vector3 ny = V3(s, 0.1f, 0); v = m.Vert(e0, ny); m.Vert(e1, ny); m.Vert(e1 + d, ny); m.Vert(e0 + d, ny); m.Quad(v, v + 1, v + 2, v + 3); }
                    }
                    if (w.Snowy && !w.Plain) { m.Of(Mat.Snow, Hue.Rgb(0xF2F6FB), 0.9f); m.Snow = 0; m.Strip(6, 6, (i, j) => { float f = 0.22f + 0.78f * i / 5f, t = j / 5f; if (i == 0) f += 0.05f * Mathf.Sin(t * 11 + s); Vector3 p = Vector3.Lerp(Vector3.Lerp(A, B, f), Back(f), t); return p + n * (i == 0 || j == 0 ? 0.012f : 0.036f + 0.006f * Mathf.Sin(t * 9 + i)); }, (i, j, p) => i == 0 ? n + V3(s, 0, 0) : j == 0 ? n + Vector3.back * 0.8f : n); }
                    m.Snow = snow * 0.4f; if (!w.Plain) { m.Of(Mat.Wood, beam, 0.72f); Beam(m, A + V3(0, 0.006f, 0.002f), B + V3(0, 0.006f, 0.002f), 0.042f, 0.014f); }
                }
            }
            m.Home(); m.Snow = 0;
        }
        /// <summary>Where one house ends and the next begins: a low wall of dressed stone goes up over the roof.</summary>
        private static void Party(PropMaker m, WallSpec w, Rng r, float eave, float rise, Vector3 lime, float snow)
        {
            bool ew = w.Joins(1) || w.Joins(3); var turn = ew ? Quaternion.identity : PropMaker.Spin(90); m.Snow = snow; m.Moss = w.Snowy ? 0 : 0.2f; float tilt = Mathf.Atan2(rise, 0.5f) * Mathf.Rad2Deg, len = Mathf.Sqrt(rise * rise + 0.25f); for (int end = 0; end < 2; end++)
            {
                if (end == 0 ? !w.Start : !w.End) continue; float x = end == 0 ? -0.5f : 0.5f; if (end == 0 ? !w.Joins(ew ? 1 : 2) : !w.Joins(ew ? 3 : 0)) continue; x -= Mathf.Sign(x) * 0.028f; m.O = Vector3.zero; m.Q = turn; // each of the two tiles that meet there builds its half
                for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 3; i++) { m.Of(Mat.Stone, Vary(Hue.Rgb(0x8C867C), r, 0.12f), 0.88f); float f = (i + 0.5f) / 3; m.In(V3(x, eave + rise * f + 0.030f, s * 0.5f * (1 - f)), PropMaker.Turn(V3(1, 0, 0), s * tilt), 1, () => m.Box(Vector3.zero, V3(0.0285f, 0.046f, len / 6 - 0.003f), 0.007f)); }
                for (int s = -1; s <= 1; s += 2) { m.C = Hue.Rgb(0x8C867C); m.Box(V3(x, eave - 0.02f, s * 0.478f), V3(0.0285f, 0.075f, 0.030f), 0.008f); } m.Box(V3(x, eave + rise + 0.045f, 0), V3(0.0285f, 0.055f, 0.055f), 0.010f);
            }
            m.Home(); m.Moss = 0;
        }

        private static void Chimney(PropMaker m, WallSpec w, Rng r, float ridge)
        {
            float x = w.Joins(1) && w.Joins(3) && w.House == 0 ? 0.22f : 0, z = x == 0 && w.House == 0 ? 0.22f : 0, h = w.Tall ? 0.50f : 0.30f; m.Home(); m.Snow = w.Snowy ? 0.3f : 0; int rows = w.Tall ? 6 : 4; for (int i = 0; i < rows; i++) { float y = ridge - 0.12f + (h + 0.12f) * i / rows, t = 0.105f + (i & 1) * 0.004f; m.Of(Mat.Stone, Vary(Hue.Rgb(0x7E6A5C), r, 0.14f), 0.9f); m.Box(x, y, z, t * 2, (h + 0.12f) / rows * 0.96f, t * 2, 0.012f); } m.C = Hue.Rgb(0x6A6058); m.Box(x, ridge + h, z, 0.27f, 0.045f, 0.27f, 0.012f); m.Snow = 0; m.Of(Mat.Stone, Hue.Rgb(0x9A5A42), 0.85f); m.O = V3(x, ridge + h + 0.04f, z); m.Lathe(12, 0.062f, 0, 0.050f, 0.10f, 0.058f, 0.12f, 0.038f, 0.12f, 0.034f, 0.02f); m.Home();
            // smoke: a ribbon that turns to who looks at it, worked out in PropGlass3D
            m.Of(Mat.Smoke, V3(0.62f, 0.62f, 0.64f), 1); Vector3 foot = V3(x, ridge + h + 0.14f, z); int v = m.V.Count; const int n = 9; for (int i = 0; i <= n; i++) { m.Vert(foot, Vector3.up, -1, i / (float)n); m.Vert(foot, Vector3.up, 1, i / (float)n); } for (int i = 0; i < n; i++) m.Quad(v + i * 2, v + i * 2 + 1, v + i * 2 + 3, v + i * 2 + 2);
        }

        /// <summary>The edge of a deck over water: a beam along it, a face of boards, posts that go down, here and there one that stands up with a rope on it. mask: which sides are water, south, west, north, east.</summary>
        public static void Quay(PropMaker m, int mask, int variant, bool snowy, bool stone)
        {
            var r = new Rng(mask * 131 + variant * 977); Vector3 wood = Hue.Rgb(0x5E4632), c = Hue.Rgb(0x77726A); m.Ground = 1; for (int side = 0; side < 4; side++)
            {
                if ((mask >> side & 1) == 0) continue; Face(m, side); float a = (mask >> (side + 1 & 3) & 1) != 0 ? -0.565f : -0.5f, b = (mask >> (side + 3 & 3) & 1) != 0 ? 0.565f : 0.5f; m.Snow = snowy ? 0.05f : 0;
                if (stone) { float x = a; while (x < b - 0.02f) { float w = r.R(0.20f, 0.34f); if (b - x - w < 0.12f) w = b - x; m.Moss = snowy ? 0 : 0.3f; m.Of(Mat.Stone, Vary(c, r, 0.14f), 0.88f); m.Box(V3(x + w / 2, -0.125f, -0.532f), V3(w / 2 - 0.004f, 0.140f, 0.034f), 0.012f); x += w; } m.Moss = 0; m.Of(Mat.Stone, c * 1.05f, 0.85f); m.Box(V3((a + b) / 2, 0.012f, -0.515f), V3((b - a) / 2, 0.022f, 0.056f), 0.010f); continue; }
                m.Of(Mat.Wood, wood, 0.8f); m.Box(V3((a + b) / 2, -0.004f, -0.528f), V3((b - a) / 2, 0.036f, 0.038f), 0.010f); m.Snow = 0; for (int i = 0; i < 2; i++) { m.C = Vary(wood * 0.72f, r, 0.14f); m.Box(V3((a + b) / 2, -0.085f - i * 0.085f, -0.512f), V3((b - a) / 2, 0.039f, 0.012f), 0.005f); }
                for (int i = 0; i < 2; i++) { float x = i == 0 ? -0.25f : 0.25f; bool up = i == 0 && variant == 0; m.Of(Mat.Wood, Vary(wood * 0.85f, r, 0.12f), 0.85f); m.Stick(V3(x, -0.40f, -0.555f), V3(x, up ? 0.20f : 0.018f, -0.555f), 0.044f, 0.040f, 9); if (!up) continue; m.Snow = snowy ? 0.4f : 0; m.C = wood * 1.1f; m.Ball(V3(x, 0.20f, -0.555f), V3(0.042f, 0.016f, 0.042f), 1); m.Snow = 0; m.Of(Mat.Cloth, Hue.Rgb(0xA08A62), 0.95f); for (int k = 0; k < 3; k++) m.Ring(V3(x, 0.075f + k * 0.022f, -0.555f), V3(0.08f * (k - 1), 1, 0), 0.048f, 0.011f, 14, 5); m.Tube(new[] { V3(x + 0.045f, 0.075f, -0.565f), V3(x + 0.07f, 0.0f, -0.60f), V3(x + 0.05f, -0.16f, -0.60f) }, new[] { 0.010f, 0.010f, 0.009f }, 5); }
            }
            m.Home(); m.Snow = 0;
        }

        // ---- what hangs on walls

        private static void Window(PropMaker m, WallSpec w, Rng r, Vector3 at, float wide, float high, Vector3 frame, bool tall)
        {
            m.Of(Mat.Bulb, warm, 0.3f, tall ? 0.85f : 0.75f); m.Box(at + V3(0, 0, 0.045f), V3(wide, high, 0.006f), 0.002f); m.Of(Mat.Wood, frame, 0.7f); for (int i = -1; i <= 1; i += 2) { m.Box(at + V3(i * wide, 0, 0), V3(0.024f, high + 0.024f, 0.045f), 0.007f); m.Box(at + V3(0, i * high, 0), V3(wide + 0.030f, 0.022f, i < 0 ? 0.062f : 0.045f), 0.007f); }
            m.Box(at + V3(0, 0, 0.026f), V3(0.010f, high, 0.012f), 0.003f); m.Box(at + V3(0, high * 0.15f, 0.026f), V3(wide, 0.010f, 0.012f), 0.003f); if (tall) for (int i = -1; i <= 1; i += 2) { m.Of(Mat.Wood, Vector3.Lerp(frame, Hue.Rgb(0x3F5A4A), 0.6f), 0.7f); Vector3 o = m.O; var q = m.Q; m.O = o + q * (at + V3(i * (wide + 0.024f), 0, -0.036f)); m.Q = q * PropMaker.Spin(i * -14); m.Box(V3(i * wide * 0.44f, 0, 0), V3(wide * 0.42f, high, 0.010f), 0.004f); for (int j = -1; j <= 1; j += 2) m.Box(V3(i * wide * 0.44f, j * high * 0.6f, -0.012f), V3(wide * 0.40f, 0.018f, 0.007f), 0.003f); m.O = o; m.Q = q; }
        }
        private static void Door(PropMaker m, WallSpec w, Rng r, float zf, float high, Vector3 board, Vector3 frame)
        {
            m.Of(Mat.Wood, frame, 0.72f); for (int i = -1; i <= 1; i += 2) m.Box(V3(i * 0.34f, high / 2, zf - 0.02f), V3(0.045f, high / 2, 0.045f), 0.012f); m.Box(V3(0, high, zf - 0.022f), V3(0.42f, 0.045f, 0.050f), 0.012f); for (int i = 0; i < 5; i++) { m.Of(Mat.Wood, Vary(board * 0.9f, r, 0.15f), 0.7f); m.Box(V3((i - 2) * 0.118f, high / 2 - 0.02f, zf - 0.012f), V3(0.057f, high / 2 - 0.03f, 0.016f), 0.006f); }
            m.Of(Mat.Metal, iron, 0.45f); for (int i = 0; i < 2; i++) { m.Box(V3(0, high * (0.24f + i * 0.48f), zf - 0.032f), V3(0.29f, 0.022f, 0.007f), 0.003f); for (int j = 0; j < 5; j++) m.Ball(V3((j - 2) * 0.118f, high * (0.24f + i * 0.48f), zf - 0.041f), 0.010f, 1); } m.Ring(V3(0.17f, high * 0.47f, zf - 0.045f), Vector3.forward, 0.032f, 0.007f, 14, 5);
        }
        private static void Banner(PropMaker m, WallSpec w, float z, float top, float len)
        {
            Vector3 c = w.Side.Strong; m.Of(Mat.Metal, Hue.Rgb(0xB08A3C), 0.35f); m.Stick(V3(-0.27f, top, z - 0.03f), V3(0.27f, top, z - 0.03f), 0.012f, 0.012f, 7); for (int i = -1; i <= 1; i += 2) m.Ball(V3(i * 0.28f, top, z - 0.03f), 0.020f, 1); m.Of(Mat.Cloth, c, 0.9f); const int n = 8, k = 10; int first = m.V.Count; for (int i = 0; i <= n; i++) for (int j = 0; j <= k; j++) { float t = i / (float)n, x = j / (float)k * 2 - 1, fold = Mathf.Sin(x * 7) * 0.012f * (0.3f + t); m.C = Mathf.Abs(x) > 0.82f || t > 0.92f ? Hue.Rgb(0xC79A3E) : c; m.Vert(V3(x * 0.23f, top - t * len * (1 - 0.16f * Mathf.Abs(x)) - 0.01f, z - 0.03f - fold), V3(-Mathf.Cos(x * 7) * 0.4f, 0, -1), x * 0.23f, t * len); if (i > 0 && j > 0) { int q = first + i * (k + 1) + j; m.Quad(q - k - 2, q - k - 1, q, q - 1); } }
        }
        private static void Shelf(PropMaker m, WallSpec w, Rng r, float zf, float y0, float y1, Vector3 wood)
        {
            m.Of(Mat.Wood, wood, 0.7f); for (int i = -1; i <= 1; i += 2) m.Box(V3(i * 0.44f, (y0 + y1) / 2, zf - 0.02f), V3(0.028f, (y1 - y0) / 2, 0.055f), 0.008f); int rows = y1 > 1 ? 4 : 2; for (int i = 0; i <= rows; i++) { float y = Mathf.Lerp(y0, y1, i / (float)rows); m.Of(Mat.Wood, wood, 0.7f); m.Box(V3(0, y, zf - 0.02f), V3(0.44f, 0.014f, 0.055f), 0.005f); if (i == rows) break; float x = -0.40f, room = (y1 - y0) / rows - 0.03f; while (x < 0.38f) { float t = r.R(0.022f, 0.045f), high = room * r.R(0.62f, 0.92f); if (r.Is(0.12f)) { x += 0.05f; continue; } var c = w.Side.Dots[r.I(w.Side.Dots.Length)]; m.Of(Mat.Skin, Vector3.Lerp(c.C, Hue.From(r.F() * 360, 0.5f, 0.4f), c.H.y > 0.3f ? 0.25f : 0.7f), 0.6f); m.Box(V3(x + t / 2, y + 0.014f + high / 2, zf - 0.024f), V3(t / 2 - 0.001f, high / 2, 0.034f), 0.005f); x += t; } }
        }
        private static void Painting(PropMaker m, WallSpec w, float zf, float y, float size, Vector3 frame)
        {
            m.Of(Mat.Metal, Hue.Rgb(0xA8823A), 0.4f); for (int i = -1; i <= 1; i += 2) { m.Box(V3(i * size, y, zf - 0.02f), V3(0.026f, size * 0.8f + 0.026f, 0.022f), 0.008f); m.Box(V3(0, y + i * size * 0.8f, zf - 0.02f), V3(size + 0.026f, 0.026f, 0.022f), 0.008f); } m.Of(Mat.Cloth, Vector3.one, 0.7f); const int n = 14; int first = m.V.Count; for (int i = 0; i <= n; i++) for (int j = 0; j <= n; j++) { m.C = w.Side.Soft(j / (float)n, 1 - i / (float)n, 0); m.Vert(V3((j / (float)n * 2 - 1) * size, y + (i / (float)n * 2 - 1) * size * 0.8f, zf - 0.016f), Vector3.back, j * 0.05f, i * 0.05f); if (i > 0 && j > 0) { int q = first + i * (n + 1) + j; m.Quad(q - n - 2, q - n - 1, q, q - 1); } }
        }
        private static void Torch(PropMaker m, Vector3 at, float u)
        {
            m.Of(Mat.Metal, iron, 0.45f); m.Box(at + V3(0, -0.04f, 0), V3(0.028f, 0.07f, 0.010f) * u, 0.005f); m.Tube(new[] { at + V3(0, -0.07f, 0), at + V3(0, -0.06f, -0.06f) * u, at + V3(0, 0.02f, -0.085f) * u }, new[] { 0.010f, 0.011f, 0.012f }, 6); m.Ring(at + V3(0, 0.03f, -0.085f) * u, Vector3.up, 0.030f * u, 0.007f, 14, 5); m.Of(Mat.Wood, Hue.Rgb(0x5A3C24), 0.8f); m.Stick(at + V3(0, -0.06f, -0.085f) * u, at + V3(0, 0.08f, -0.085f) * u, 0.016f, 0.022f, 8); m.Of(Mat.Coal, V3(1, 0.52f, 0.17f), 0.95f, 1.8f); m.Ball(at + V3(0, 0.09f, -0.085f) * u, V3(0.030f, 0.028f, 0.030f) * u, 1); m.Flame(at + V3(0, 0.10f, -0.085f) * u, 0.20f * u, PropMaker.Fire);
        }
        private static void Lantern(PropMaker m, Vector3 at, float size, Vector3 frame)
        {
            m.Of(Mat.Metal, iron, 0.45f); m.Stick(at + V3(0, 0.02f, 0.05f), at + V3(0, 0.03f, -0.055f), 0.008f, 0.007f, 5); Vector3 o = at + V3(0, -size * 0.92f, -0.052f), keep = m.O; var q = m.Q; m.O = keep + q * o; m.Q = q * PropMaker.Spin(45); m.S = size; m.Lathe(4, 0.001f, 0, 0.30f, 0, 0.31f, 0.06f, 0.001f, 0.06f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f; m.Stick(V3(Mathf.Cos(a) * 0.27f, 0.05f, Mathf.Sin(a) * 0.27f), V3(Mathf.Cos(a) * 0.29f, 0.62f, Mathf.Sin(a) * 0.29f), 0.028f, 0.028f, 4); } m.Lathe(4, 0.001f, 0.60f, 0.38f, 0.61f, 0.38f, 0.66f, 0.12f, 0.84f, 0.05f, 0.88f, 0.04f, 0.97f, 0.001f, 0.98f); m.Of(Mat.Bulb, warm, 0.3f, 1.5f); m.Lathe(4, 0.22f, 0.07f, 0.24f, 0.60f); m.Flame(V3(0, 0.3f, 0), 0, new Color(1, 0.70f, 0.36f)); m.O = keep; m.Q = q; m.S = 1;
        }

        // ---- masonry: blocks of many sizes, a coping of slabs

        /// <summary>A block whose corners have seen years: a box with one or two of them struck off.</summary>
        private static void Chipped(PropMaker m, Rng r, Vector3 c, Vector3 half, float bevel) { Vector3 old = m.C; int v = m.V.Count; m.Box(c, half, bevel * r.R(0.8f, 1.3f)); Vector3 tilt = V3(r.Off(0.010f), r.Off(0.008f), 0); var q = m.Q; for (int i = v; i < m.V.Count; i++) { var p = m.V[i]; Vector3 at = new Quaternion(-q.x, -q.y, -q.z, q.w) * (p.P - m.O) / m.S - c; float push = at.x / Mathf.Max(0.01f, half.x) * tilt.x + at.y / Mathf.Max(0.01f, half.y) * tilt.y; if (at.z < 0) p.P += q * V3(0, 0, push) * m.S; m.V[i] = p; } m.C = old; }

        private static void Stone(PropMaker m, WallSpec w, Rng r, float h)
        {
            var k = w.Side; bool brick = w.Kind == WallKind.Brick; Vector3 c = k.All, t = w.Top != null && !w.Top.Empty ? w.Top.All : c; var hs = Hue.Hsv(c); c = Hue.From(hs.x, hs.y * 0.72f, Mathf.Clamp(hs.z * 1.06f, 0.17f, 0.80f)); hs = Hue.Hsv(t); t = Hue.From(hs.x, hs.y * 0.70f, Mathf.Clamp(hs.z * 1.04f, 0.15f, 0.76f)); float cap = w.Tall ? 0.11f : 0.09f, body = h - cap, snow = w.Snowy ? 0.40f : 0; const float deep = 0.055f; float moss = w.Snowy || Hue.Hsv(k.All).x < 30 && Hue.Hsv(k.All).y > 0.6f ? 0 : 0.20f;
            if (w.Plain) { for (int side = 0; side < 4; side++) if (!w.Joins(side)) { Face(m, side); Reach(w, side, deep, out float a, out float b); m.Of(Mat.Stone, c * 0.9f, 0.9f); m.Wall(a, b, 0, h, -0.5f + deep, false); } m.Home(); m.Snow = snow; m.Of(Mat.Stone, t, 0.9f); m.Flat(V3(-0.5f, h, -0.5f), V3(0.5f, h, -0.5f), V3(0.5f, h, 0.5f), V3(-0.5f, h, 0.5f), Vector3.up); m.Snow = 0; return; }
            int rows = Mathf.RoundToInt(body / (brick ? 0.115f : 0.21f)); var level = new float[rows + 1]; var same = new Rng(rows * 131); for (int i = 1; i < rows; i++) level[i] = body * (i + (brick ? 0 : same.Off(0.20f))) / rows; level[rows] = body; // the courses run on from tile to tile
            for (int side = 0; side < 4; side++)
            {
                if (w.Joins(side)) continue; Face(m, side); Reach(w, side, deep, out float a, out float b); float zf = -0.5f + deep; bool window = (w.Part & WallPart.Window) != 0 || w.Tall && w.Lamp && w.Part == 0, door = (w.Part & WallPart.Door) != 0, bars = (w.Part & WallPart.Bars) != 0; float hole = window || bars ? 0.17f : 0, sill = w.Tall ? 0.85f : 0.32f, top = w.Tall ? 1.32f : 0.74f; if (door) { hole = 0.33f; sill = 0; top = w.Tall ? 1.25f : body - 0.10f; } if (hole > 0) { float Near(float y) { float best = level[0]; foreach (float q in level) if (Mathf.Abs(q - y) < Mathf.Abs(best - y)) best = q; return best; } sill = Near(sill); top = Near(top); if (top - sill < 0.15f) top = sill + 0.25f; }
                m.Moss = 0; m.Of(Mat.Stone, c * 0.42f, 0.95f); if (hole > 0) { m.Wall(a, -hole, 0, body, zf + 0.030f, false); m.Wall(hole, b, 0, body, zf + 0.030f, false); m.Wall(-hole, hole, 0, sill, zf + 0.030f, false); m.Wall(-hole, hole, top, body, zf + 0.030f, false); } else m.Wall(a, b, 0, body, zf + 0.030f, false); // the mortar
                for (int i = 0; i < rows; i++)
                {
                    float y0 = level[i], y1 = level[i + 1], x = a, size = brick ? 0.235f : 0.30f; bool odd = (i & 1) == 1; int n = 0; bool cut = hole > 0 && y1 > sill + 0.02f && y0 < top - 0.02f;
                    while (x < b - 0.012f)
                    {
                        float wide = brick ? size : r.R(0.18f, 0.40f); if (n++ == 0 && odd) wide *= 0.5f; if (b - x - wide < (brick ? 0.05f : 0.12f)) wide = b - x; float x1 = x + wide; if (cut && x < hole && x1 > -hole) { if (x < -hole - 0.02f) x1 = -hole; else { x = hole; if (x1 <= hole) x1 = hole + r.R(0.12f, 0.2f); x1 = Mathf.Min(x1, b); if (x1 - x < 0.01f) break; } }
                        bool edge = x <= a + 0.001f && w.Joins(side + 1) || x1 >= b - 0.001f && w.Joins(side + 3); float outward = edge ? 0 : r.R(-0.010f, brick ? 0.006f : 0.018f); m.Moss = moss * (y0 < 0.4f ? 1.3f : 0.7f); m.Of(Mat.Stone, Vary(c, r, edge ? 0.04f : 0.15f), 0.88f); Chipped(m, r, V3((x + x1) / 2, (y0 + y1) / 2, zf + 0.035f - outward), V3((x1 - x) / 2 - 0.005f, (y1 - y0) / 2 - 0.005f, 0.035f), brick ? 0.010f : 0.018f); x = x1;
                    }
                }
                m.Moss = 0; Vector3 wood = Hue.Rgb(0x5A402A); if (window) { Arch(m, r, 0, sill, top, hole, zf, c * 1.08f, w.Tall); m.Of(Mat.Bulb, warm, 0.3f, 0.75f); m.Box(V3(0, (sill + top) / 2, zf + 0.055f), V3(hole, (top - sill) / 2, 0.004f), 0.001f); m.Of(Mat.Metal, iron, 0.5f); for (int i = -1; i <= 1; i++) m.Stick(V3(i * hole * 0.5f, sill, zf + 0.025f), V3(i * hole * 0.5f, top, zf + 0.025f), 0.007f, 0.007f, 5); m.Stick(V3(-hole, (sill + top) / 2, zf + 0.025f), V3(hole, (sill + top) / 2, zf + 0.025f), 0.007f, 0.007f, 5); }
                if (bars) { Arch(m, r, 0, sill, top, hole, zf, c * 1.08f, w.Tall); m.Of(Mat.Plain, V3(0.02f, 0.02f, 0.025f), 1); m.Box(V3(0, (sill + top) / 2, zf + 0.060f), V3(hole, (top - sill) / 2, 0.004f), 0.001f); m.Of(Mat.Metal, iron, 0.45f); for (int i = -2; i <= 2; i++) m.Stick(V3(i * hole * 0.4f, sill, zf + 0.015f), V3(i * hole * 0.4f, top, zf + 0.015f), 0.010f, 0.010f, 6); }
                if (door) { Door(m, w, r, zf + 0.01f, top, wood, wood * 0.6f); }
                if ((w.Part & WallPart.Banner) != 0) Banner(m, w, zf - 0.03f, body - 0.08f, w.Tall ? 1.0f : 0.6f); if ((w.Part & WallPart.Shelf) != 0) Shelf(m, w, r, zf - 0.02f, 0.06f, body - 0.04f, wood); if ((w.Part & WallPart.Painting) != 0) Painting(m, w, zf - 0.02f, w.Tall ? 1.05f : 0.52f, w.Tall ? 0.32f : 0.25f, wood); if ((w.Part & WallPart.Torch) != 0) Torch(m, V3(0, w.Tall ? 1.05f : 0.55f, zf - 0.015f), 1);
                if (w.Extra == WallExtra.Ivy || w.Extra == WallExtra.Cloth) { m.Moss = m.Snow = 0; Extras(m, w, r, zf - 0.012f, a, b, 0, body + 0.05f, false, 0, 0, wood * 0.6f); }
                if (w.Joins(side + 1) && w.Post && !w.Corner(side) && !door) { m.Moss = moss; float y = 0; for (int i = 0; y < body - 0.02f; i++) { float y1 = Mathf.Min(body, y + (i == 0 ? 0.16f : r.R(0.17f, 0.24f))); if (body - y1 < 0.08f) y1 = body; m.Of(Mat.Stone, Vary(c * 1.05f, r, 0.10f), 0.88f); Chipped(m, r, V3(-0.5f, (y + y1) / 2, -0.5f + deep * 0.5f + 0.006f), V3(0.105f + (i & 1) * 0.02f + (i == 0 ? 0.03f : 0), (y1 - y) / 2 - 0.004f, deep * 0.5f + 0.004f), 0.016f); y = y1; } } // a buttress every other tile
            }
            // the coping
            m.Home(); m.Snow = snow * 0.35f; m.Moss = moss; bool inner = w.Mask == 255; int nx = inner ? 2 : 3; for (int i = 0; i < nx; i++) { bool along = w.Joins(1) || w.Joins(3) || !w.Joins(0) && !w.Joins(2); int parts = inner ? 2 : !w.Joins(0) && !w.Joins(2) || !w.Joins(1) && !w.Joins(3) ? 1 : 2; for (int j = 0; j < parts; j++) { float a0 = -0.5f + i / (float)nx, a1 = a0 + 1f / nx, b0 = -0.5f + j / (float)parts, b1 = b0 + 1f / parts; m.Of(Mat.Stone, Vary(t, r, 0.13f), 0.88f); Vector3 mid = V3((a0 + a1) / 2, body + cap / 2 - r.R(0, 0.012f), (b0 + b1) / 2), half = V3((a1 - a0) / 2 - 0.004f, cap / 2, (b1 - b0) / 2 - (parts > 1 ? 0.004f : 0.002f)); if (!along) { mid = V3(mid.z, mid.y, mid.x); half = V3(half.z, half.y, half.x); } Top(m, r, mid, half, 0.022f); } }
            m.Snow = 0; m.Moss = 0; if (w.Snowy) Blanket(m, w, h - 0.012f, 0, 0.040f);
        }
        private static void Top(PropMaker m, Rng r, Vector3 c, Vector3 half, float bevel) { int v = m.V.Count; m.Box(c, half, bevel); float a = r.Off(0.012f), b = r.Off(0.012f); for (int i = v; i < m.V.Count; i++) { var p = m.V[i]; if (p.P.y > c.y) p.P.y += (p.P.x - c.x) / half.x * a + (p.P.z - c.z) / half.z * b; m.V[i] = p; } }
        private static void Arch(PropMaker m, Rng r, float x, float sill, float top, float half, float zf, Vector3 c, bool tall) { m.Of(Mat.Stone, Vary(c, r, 0.05f), 0.85f); m.Box(V3(x, sill - 0.022f, zf - 0.010f), V3(half + 0.06f, 0.028f, 0.045f), 0.010f); m.Box(V3(x, top + 0.030f, zf - 0.004f), V3(half + 0.06f, 0.036f, 0.034f), 0.010f); for (int i = -1; i <= 1; i += 2) m.Box(V3(x + i * (half + 0.018f), (sill + top) / 2, zf + 0.004f), V3(0.026f, (top - sill) / 2, 0.034f), 0.008f); }

        // ---- plates of metal

        private static void Plates(PropMaker m, WallSpec w, Rng r, float h)
        {
            Vector3 c = Vector3.Lerp(w.Side.All, Hue.Rgb(0x9AA2AC), 0.55f), t = Vector3.Lerp(w.Top != null && !w.Top.Empty ? w.Top.All : c, Hue.Rgb(0x8A929C), 0.5f), glow = Hue.Vivid(w.Side.Strong, 0.6f); const float deep = 0.05f; if (w.Plain) { w.Kind = WallKind.Stone; Stone(m, w, r, h); w.Kind = WallKind.Metal; return; } bool lit = (w.Part & WallPart.Torch) != 0 || Hue.Hsv(w.Side.Strong).y > 0.55f && Hue.Hsv(w.Side.Strong).z > 0.6f;
            for (int side = 0; side < 4; side++)
            {
                if (w.Joins(side)) continue; Face(m, side); Reach(w, side, deep, out float a, out float b); float zf = -0.5f + deep; m.Of(Mat.Metal, c * 0.4f, 0.7f); m.Wall(a, b, 0, h, zf + 0.03f, false); int rows = w.Tall ? 3 : 2; for (int i = 0; i < rows; i++) for (int j = 0; j < 2; j++) { float x0 = Mathf.Lerp(a, b, j / 2f), x1 = Mathf.Lerp(a, b, (j + 1) / 2f), y0 = 0.10f + (h - 0.16f) * i / rows, y1 = 0.10f + (h - 0.16f) * (i + 1) / rows; m.Of(Mat.Metal, Vary(c, r, 0.10f), 0.42f); m.Box(V3((x0 + x1) / 2, (y0 + y1) / 2, zf + 0.015f), V3((x1 - x0) / 2 - 0.006f, (y1 - y0) / 2 - 0.006f, 0.020f), 0.010f); m.C = c * 1.15f; for (int q = 0; q < 4; q++) m.Ball(V3((q & 1) == 0 ? x0 + 0.045f : x1 - 0.045f, q < 2 ? y0 + 0.045f : y1 - 0.045f, zf - 0.006f), 0.012f, 1); }
                m.Of(Mat.Metal, c * 0.7f, 0.45f); m.Box(V3((a + b) / 2, 0.05f, -0.5f + deep * 0.7f), V3((b - a) / 2, 0.05f, deep * 0.7f), 0.012f); m.Box(V3((a + b) / 2, h - 0.03f, -0.5f + deep * 0.7f), V3((b - a) / 2, 0.03f, deep * 0.7f), 0.010f); if (lit) { m.Of(Mat.Bulb, glow, 0.2f, 1.4f); m.Box(V3(0, h * 0.55f, zf - 0.010f), V3(0.20f, 0.022f, 0.008f), 0.005f); } if ((w.Part & WallPart.Window) != 0) { m.Of(Mat.Bulb, Hue.Rgb(0x9FE8FF), 0.1f, 0.5f); m.Box(V3(0, h * 0.62f, zf - 0.004f), V3(0.26f, h * 0.16f, 0.008f), 0.004f); } if (w.Joins(side + 1) && w.Post) { m.Of(Mat.Metal, c * 0.8f, 0.4f); m.Stick(V3(-0.5f, 0, -0.5f + deep * 0.6f), V3(-0.5f, h, -0.5f + deep * 0.6f), 0.03f, 0.03f, 10); }
            }
            m.Home(); for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) { m.Of(Mat.Metal, Vary(t, r, 0.08f), 0.45f); m.Box(V3(i - 0.5f, 0, j - 0.5f) * 0.5f + V3(0, h - 0.02f, 0), V3(0.246f, 0.02f, 0.246f), 0.010f); }
        }

        // ---- grown and frozen: rock, ice, hedges

        private static float Wave(float x, float a, float b) => Mathf.Sin(6.28319f * x + a) * 0.6f + Mathf.Sin(12.5664f * x + b) * 0.4f;
        /// <summary>How far a point of the block's skin is pushed: it repeats from tile to tile, and only the middle of a tile is its own.</summary>
        private static Vector3 Push(Vector3 p, float rough, int variant)
        {
            float own = Mathf.Clamp01((0.5f - Mathf.Abs(p.x)) * 4) * Mathf.Clamp01((0.5f - Mathf.Abs(p.z)) * 4), y = p.y; Vector3 a = V3(Wave(p.z + y * 0.7f, 1, 2.2f) + Wave(y * 1.3f, 0.4f, 1), Wave(p.x, 0.3f, 1.7f) * Wave(p.z, 2, 0.5f) - 0.2f, Wave(p.x + y * 0.8f, 2.6f, 0.2f) + Wave(y * 1.1f, 3, 2)), b = V3(Wave(p.x * 1 + variant * 0.3f + y, variant, 1), Wave(p.x + p.z + variant * 0.37f, variant * 2, 0.6f), Wave(p.z + variant * 0.21f - y, variant + 1, 3)); return (a + b * own * 0.8f) * rough;
        }
        private static void Crag(PropMaker m, WallSpec w, Rng r, float h)
        {
            var k = w.Side; Vector3 c = k.All, t = w.Top != null && !w.Top.Empty ? w.Top.All : c; bool hedge = w.Kind == WallKind.Hedge, ice = w.Kind == WallKind.Ice, sweet = w.Kind == WallKind.Candy, flesh = w.Kind == WallKind.Flesh; Mat mat = ice ? Mat.Crystal : sweet || flesh ? Mat.Flesh : hedge ? Mat.Bark : Mat.Stone; float rough = ice ? 0.14f : sweet ? 0.15f : flesh ? 0.25f : 0.9f, push = hedge ? 0.02f : flesh ? 0.022f : ice ? 0.036f : 0.050f; if (!sweet && !ice) { var q = Hue.Hsv(c); c = Hue.From(q.x, q.y * 0.75f, Mathf.Clamp(q.z * 1.1f, 0.14f, 0.8f)); q = Hue.Hsv(t); t = Hue.From(q.x, q.y * 0.75f, Mathf.Clamp(q.z * 1.1f, 0.14f, 0.8f)); }
            int n = w.Plain ? 2 : 8, up = w.Plain ? 1 : w.Tall ? 14 : 8; float deep = w.Kind == WallKind.Rock ? 0.09f : 0.05f; m.Snow = w.Snowy && !ice ? 0.6f : 0; m.Moss = w.Kind == WallKind.Rock && !w.Snowy ? 0.22f : 0; float low = hedge ? 0.90f : 1;
            Vector3 At(Vector3 p) { Vector3 d = Push(p, push, w.Variant); if (p.y <= 0.001f) d.y = 0; if (w.Kind == WallKind.Rock) { float bed = p.y * 5.5f + 0.35f * Wave(p.x + p.z, 1, 2), ledge = (Mathf.Repeat(bed, 1) < 0.35f ? 0.035f : -0.012f) * Mathf.Clamp01((h - p.y) * 6 + 0.3f); if (Mathf.Abs(p.x) > 0.36f && !(p.x < 0 ? w.Joins(1) : w.Joins(3))) d.x += Mathf.Sign(p.x) * ledge; if (Mathf.Abs(p.z) > 0.36f && !(p.z < 0 ? w.Joins(0) : w.Joins(2))) d.z += Mathf.Sign(p.z) * ledge; } return p + d; }
            void Grid(Func<float, float, Vector3> f, int a, int b, Vector3 color) { var p = new List<Vector3>(); var i3 = new List<int>(); for (int j = 0; j <= b; j++) for (int i = 0; i <= a; i++) { p.Add(At(f(i / (float)a, j / (float)b))); if (i > 0 && j > 0) { int q = j * (a + 1) + i; bool turn = ((i + j) & 1) == 0; if (turn) i3.AddRange(new[] { q - a - 2, q - a - 1, q, q - a - 2, q, q - 1 }); else i3.AddRange(new[] { q - a - 2, q - a - 1, q - 1, q - a - 1, q, q - 1 }); } } m.Of(mat, color, rough, ice ? 0.08f : 0); m.Facets(p, i3.ToArray(), flesh || sweet ? 0.2f : 0.93f, sweet || flesh ? 0.02f : 0.10f); }
            m.Home(); for (int side = 0; side < 4; side++) { if (w.Joins(side)) continue; var spin = PropMaker.Spin(side * 90); Reach(w, side, deep, out float a, out float b); float ia = w.Joins(side + 1) ? 0 : 0.035f, ib = w.Joins(side + 3) ? 0 : 0.035f; if (ia == 0) a = -0.5f; if (ib == 0) b = 0.5f; Grid((x, y) => spin * V3(Mathf.Lerp(b - ib * y * y, a + ia * y * y, x), y * h * low, -0.5f + deep + 0.035f * y * y), n, up, c); }
            float X(float x) => Mathf.Lerp(w.Joins(1) ? -0.5f : -0.5f + deep + 0.035f, w.Joins(3) ? 0.5f : 0.5f - deep - 0.035f, x); float Z(float z) => Mathf.Lerp(w.Joins(0) ? -0.5f : -0.5f + deep + 0.035f, w.Joins(2) ? 0.5f : 0.5f - deep - 0.035f, z); Grid((x, z) => V3(X(1 - x), h * low, Z(z)), n, n, t); m.Moss = 0; if (w.Plain) return;
            if (hedge) { m.Snow = w.Snowy ? 0.6f : 0; Vector3 green = Hue.Leafy(k.Mean(d => d.H.x > 60 && d.H.x < 180, Hue.Rgb(0x3A5A2A))); m.Sway = 0.04f; for (int i = 0; i < 90; i++) { m.C = Vary(green, r, 0.2f); m.Of(Mat.Leaf, m.C, 0.6f); m.Card(V3(r.Off(0.46f), h * low + r.R(0, 0.06f), r.Off(0.46f)), (Vector3.up + r.Ball() * 0.6f).normalized, r.Ball(), 0.24f, r.Is(0.5f) ? LeafCell.Broad : LeafCell.Small, Vector3.up + r.Ball() * 0.4f, r.R(0.7f, 1)); } for (int side = 0; side < 4; side++) if (!w.Joins(side)) { var spin = PropMaker.Spin(side * 90); for (int i = 0; i < 80 * h; i++) { Vector3 d = spin * Vector3.back; float y = r.R(0.05f, h); m.Of(Mat.Leaf, Vary(green, r, 0.2f), 0.6f); m.Card(spin * V3(r.Off(0.5f), y, -0.44f - r.R(0, 0.05f)), (d + r.Ball() * 0.6f).normalized, r.Ball(), 0.24f, r.Is(0.5f) ? LeafCell.Broad : LeafCell.Small, d + Vector3.up * 0.4f, Mathf.Lerp(0.5f, 1, y / h)); } } m.Sway = 0; m.Snow = 0; return; }
            if (!sweet && !flesh) for (int side = 0; side < 4; side++) if (!w.Joins(side)) { Face(m, side); for (int i = 0; i < 3; i++) { m.Of(mat, Vary(c * 0.95f, r, 0.12f), rough); float b = r.R(0.05f, 0.11f); if (ice) m.Prism(V3(r.Off(0.42f), 0, -0.44f), V3(r.Off(0.3f), 1, -0.15f), b * 2.6f, b * 0.5f, 6, r); else m.Rock(V3(r.Off(0.42f), b * 0.4f, -0.5f + b * 0.62f), V3(b, b * r.R(0.7f, 1.1f), b * 0.6f), r, 9, 1); } } // what has come down
            if ((w.Part & WallPart.Torch) != 0) for (int side = 0; side < 4; side++) if (!w.Joins(side)) { Face(m, side); Torch(m, V3(0, w.Tall ? 1.05f : 0.55f, -0.46f), 1); } m.Home(); m.Snow = 0;
        }
    }
}
