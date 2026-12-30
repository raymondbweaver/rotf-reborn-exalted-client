using System;
using System.Collections.Generic;
using RotfReborn.Data;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>From a def to its icon: a model where there is one, else the item's own picture as a carved, inlaid relief. No Unity; for other threads.</summary>
    public static class IconArt
    {
        /// <summary>An item's picture with its dye on it. Cloths come as the cell of their pattern, marked Woven.</summary>
        public sealed class Sketch { public Flat Flat; public bool Woven; }

        public static Flat FlatOf(Sheets sheets, ObjectDef d) => SketchOf(sheets, d)?.Flat;
        public static Sketch SketchOf(Sheets sheets, ObjectDef d)
        {
            var t = d.Texture?.Pick(0); if (!sheets.Locate(t, out var pic, out var at)) return null; Color32 C(uint c) => new Color32((byte)c, (byte)(c >> 8), (byte)(c >> 16), (byte)(c >> 24));
            int id = d.Tex1 != 0 ? d.Tex1 : d.Tex2, kind = id < 0 ? 0 : id >> 24; Pixels mask = null; CharSheet.Frame under = default; if (t.MaskSheet != null && sheets.Find(t.MaskSheet) is Sheet m && m.Cell(t.MaskIndex, out int mx, out int my)) { mask = m.Picture; under = new CharSheet.Frame { X = mx, Y = my, W = m.CellW, H = m.CellH }; }
            if (id != 0 && mask != null && (kind == 4 || kind == 5 || kind == 9 || kind == 10)) { var c = DyeMixer.Find(sheets, id); if (c.Picture != null) { var w = new Flat { W = c.W, H = c.H, Px = new Color32[c.W * c.H] }; for (int y = 0; y < c.H; y++) for (int x = 0; x < c.W; x++) w.Px[y * c.W + x] = C(c.Picture.At(c.X + x, c.Y + y)); return new Sketch { Flat = w, Woven = true }; } }
            var f = new Flat { W = at.W, H = at.H, Px = new Color32[at.W * at.H] }; Pixels dyed = null; const int S = DyeMixer.Scale; if (id != 0 && mask != null) { dyed = new Pixels(at.W * S, at.H * S); DyeMixer.Draw(pic, at.X, at.Y, at.W, at.H, mask, under.X, under.Y, DyeMixer.Find(sheets, d.Tex1), DyeMixer.Find(sheets, d.Tex2), dyed, 0, 0); }
            for (int y = 0; y < at.H; y++) for (int x = 0; x < at.W; x++) f.Px[y * at.W + x] = C(dyed != null ? dyed.At(x * S + 2, y * S + 2) : pic.At(at.X + x, at.Y + y)); return new Sketch { Flat = f };
        }

        /// <summary>The icon, size x size, rows from the top. model: whether it is one, or the picture's relief.</summary>
        public static Color32[] Make(string name, int kind, int tier, Flat f, int seed, int size, IconPainter painter, out bool model, bool woven = false)
        {
            model = false; if (woven) return IconRelief.Cloth(f, name.StartsWith("Small"), size, painter); Statue s = null; Sculptor.Look3 look = default; s = Sculptor.Icon(name, kind, tier, f, seed, out look); if (s == null || s.Index.Count == 0) return IconRelief.Make(f, size, painter);
            model = true; var c = new Color32[s.Slots.Length]; for (int i = 0; i < c.Length; i++) c[i] = Planner.Of(s.Slots[i], f.Px); return painter.Paint(s, c, look.Yaw, look.Pitch, look.Roll, size, 0.92f, look.Stout <= 0 ? 1 : look.Stout);
        }
    }

    /// <summary>
    /// A small pixel picture as one would carve it: every colour becomes a smooth field with clear borders, set beside the others with a fine groove, the whole
    /// rounded toward its outline; metal, gold, leather and stones are told by their colours. Lit by IconPainter like the models.
    /// </summary>
    public static class IconRelief
    {
        private const int Fine = 3;
        private static float Lin(float c) => c * (c * (c * 0.305306f + 0.682171f) + 0.012523f);

        public static Color32[] Make(Flat f, int size, IconPainter painter)
        {
            int n = size * Fine, x0 = f.W, y0 = f.H, x1 = -1, y1 = -1; for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) if (f.Solid(x, y)) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); } if (x1 < 0) return new Color32[size * size];
            float pixel = n * 0.86f / Math.Max(3, Math.Max(x1 - x0 + 1, y1 - y0 + 1)), ox = n / 2f - (x0 + x1 + 1) / 2f * pixel, oy = n / 2f - (y0 + y1 + 1) / 2f * pixel;
            // colours that are nearly one become one; few enough to be seen
            var ink = new List<Vector3>(); var many = new List<int>(); var of = new int[f.W * f.H]; for (int i = 0; i < of.Length; i++) { of[i] = -1; if (f.Px[i].a <= 90) continue; var c = new Vector3(f.Px[i].r, f.Px[i].g, f.Px[i].b); int k = ink.FindIndex(q => (q / 1 - c).sqrMagnitude < 26 * 26); if (k < 0) { k = ink.Count; ink.Add(c); many.Add(0); } many[k]++; of[i] = k; }
            while (ink.Count > 12) { int a = 0, b = 1; float best = 1e9f; for (int i = 0; i < ink.Count; i++) for (int j = i + 1; j < ink.Count; j++) { float d = (ink[i] - ink[j]).sqrMagnitude * (1 + 0.05f * Math.Min(many[i], many[j])); if (d < best) { best = d; a = i; b = j; } } ink[a] = (ink[a] * many[a] + ink[b] * many[b]) / (many[a] + many[b]); many[a] += many[b]; ink.RemoveAt(b); many.RemoveAt(b); for (int i = 0; i < of.Length; i++) if (of[i] == b) of[i] = a; else if (of[i] > b) of[i]--; }
            int kinds = ink.Count; var top = new float[n * n]; var part = new short[n * n]; for (int i = 0; i < part.Length; i++) part[i] = -1; var color = new Vector3[n * n];
            const float S = 0.52f, Wide = 1.0f; var kx = new float[n * f.W]; var ky = new float[n * f.H]; var wx = new float[n * f.W]; var wy = new float[n * f.H]; for (int i = 0; i < n; i++) { float px = (i + 0.5f - ox) / pixel - 0.5f, py = (i + 0.5f - oy) / pixel - 0.5f; for (int x = 0; x < f.W; x++) { float d = (px - x) * (px - x); kx[i * f.W + x] = (float)Math.Exp(-d / (2 * S * S)); wx[i * f.W + x] = (float)Math.Exp(-d / (2 * Wide * Wide)); } for (int y = 0; y < f.H; y++) { float d = (py - y) * (py - y); ky[i * f.H + y] = (float)Math.Exp(-d / (2 * S * S)); wy[i * f.H + y] = (float)Math.Exp(-d / (2 * Wide * Wide)); } }
            var row = new float[f.H * n]; int Like(int x, int y, int k) { int l = 0; for (int b = -1; b < 2; b++) for (int a = -1; a < 2; a++) if ((a != 0 || b != 0) && x + a >= 0 && y + b >= 0 && x + a < f.W && y + b < f.H && of[(y + b) * f.W + x + a] == k) l++; return l; }
            for (int k = -1; k < kinds; k++) // -1: where there is nothing
            {
                Array.Clear(row, 0, row.Length); for (int y = 0; y < f.H; y++) for (int x = -1; x <= f.W; x++) { bool inside = x >= 0 && x < f.W; if ((inside ? of[y * f.W + x] : -1) != k) continue; if (!inside) continue; float w = k < 0 ? 0.92f : 1 + 0.42f * Math.Max(0, 1 - Like(x, y, k) / 2.5f); for (int i = 0; i < n; i++) row[y * n + i] += kx[i * f.W + x] * w; }
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float v = 0; for (int y = 0; y < f.H; y++) v += row[y * n + i] * ky[j * f.H + y]; int q = j * n + i; if (k < 0) { float px = (i + 0.5f - ox) / pixel, py = (j + 0.5f - oy) / pixel; v += px < 0 || py < 0 || px > f.W || py > f.H ? 9 : 0; float l = Math.Min(Math.Min(px, f.W - px), Math.Min(py, f.H - py)); if (l < 0.9f) v += 0.55f * (float)Math.Exp(-l * l / (2 * S * S)); } if (v > top[q]) { top[q] = v; part[q] = (short)k; } }
            }
            // each field keeps the shading its pixels had, softly
            var cr = new Vector3[f.H * n]; var cw = new float[f.H * n]; for (int k = 0; k < kinds; k++)
            {
                Array.Clear(cr, 0, cr.Length); Array.Clear(cw, 0, cw.Length); for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) { if (of[y * f.W + x] != k) continue; var p = f.Px[y * f.W + x]; var c = new Vector3(Lin(p.r / 255f), Lin(p.g / 255f), Lin(p.b / 255f)); for (int i = 0; i < n; i++) { float w = wx[i * f.W + x]; cr[y * n + i] += c * w; cw[y * n + i] += w; } }
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int q = j * n + i; if (part[q] != k) continue; Vector3 c = Vector3.zero; float w = 1e-9f; for (int y = 0; y < f.H; y++) { float g = wy[j * f.H + y]; c += cr[y * n + i] * g; w += cw[y * n + i] * g; } color[q] = c / w; }
            }
            // heights: round toward the outline, a groove between the fields, each a little swollen
            var h = new float[n * n]; var rim = Distance(part, n, -2); var own = Distance(part, n, -3); float half = n / 2f, R = 0.27f, G = 0.42f * pixel / half; for (int q = 0; q < h.Length; q++) { if (part[q] < 0) continue; float a = Mathf.Clamp01(rim[q] / half / R), b = Mathf.Clamp01(own[q] / half / Math.Max(0.03f, G)); h[q] = R * 0.78f * (float)Math.Sqrt(1 - (1 - a) * (1 - a)) + 0.050f * (float)Math.Sqrt(1 - (1 - b) * (1 - b)); }
            h = IconPainter.Blur(h, n, n * 0.0085f); for (int q = 0; q < h.Length; q++) if (part[q] < 0) h[q] = -1; else h[q] = Math.Max(0.001f, h[q]);
            var slots = new Slot[kinds]; var colors = new Color32[kinds]; int all = 0; foreach (int m in many) all += m; for (int k = 0; k < kinds; k++) { var c = new Color32((byte)ink[k].x, (byte)ink[k].y, (byte)ink[k].z, 255); colors[k] = c; slots[k] = StuffOf(c, many[k] / (float)all); } return painter.Paint(h, part, color, slots, colors, size);
        }

        private static Slot StuffOf(Color32 c, float share)
        {
            float v = Read.Vivid(c), l = Read.Light(c), h = Read.Hue(c); var s = new Slot { Light = 1, Size = 1, Stuff = Stuff.Chitin }; if (v < 0.16f && l > 0.26f) s.Stuff = l > 0.86f ? Stuff.Bone : Stuff.Steel; else if (h > 34 && h < 58 && v > 0.45f && l > 0.38f) s.Stuff = Stuff.Gold; else if (h > 10 && h < 42 && v > 0.3f && l < 0.42f) s.Stuff = Stuff.Leather; else if (v > 0.55f && l > 0.16f && share < 0.12f) { s.Stuff = Stuff.Crystal; s.Glow = 0.25f; } return s;
        }

        /// <summary>How far every point is from the outline (to -2: any empty point) or from another field (-3), in points.</summary>
        private static float[] Distance(short[] part, int n, int to)
        {
            // two sweeps over nearest border points: exact enough
            var nx = new int[n * n]; var ny = new int[n * n]; var d = new float[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { int q = y * n + x, k = part[q]; bool edge = k < 0 || x == 0 || y == 0 || x == n - 1 || y == n - 1; if (!edge) { if (to == -2) edge = part[q - 1] < 0 || part[q + 1] < 0 || part[q - n] < 0 || part[q + n] < 0; else edge = part[q - 1] != k || part[q + 1] != k || part[q - n] != k || part[q + n] != k; } nx[q] = edge ? x : -10000; ny[q] = edge ? y : -10000; d[q] = edge ? 0 : 1e18f; }
            void Try(int x, int y, int q, int o) { if (nx[o] < 0) return; float dx = x - nx[o], dy = y - ny[o], e = dx * dx + dy * dy; if (e < d[q]) { d[q] = e; nx[q] = nx[o]; ny[q] = ny[o]; } }
            for (int y = 0; y < n; y++) { for (int x = 0; x < n; x++) { int q = y * n + x; if (x > 0) Try(x, y, q, q - 1); if (y > 0) { Try(x, y, q, q - n); if (x > 0) Try(x, y, q, q - n - 1); if (x < n - 1) Try(x, y, q, q - n + 1); } } for (int x = n - 2; x >= 0; x--) Try(x, y, y * n + x, y * n + x + 1); }
            for (int y = n - 1; y >= 0; y--) { for (int x = n - 1; x >= 0; x--) { int q = y * n + x; if (x < n - 1) Try(x, y, q, q + 1); if (y < n - 1) { Try(x, y, q, q + n); if (x < n - 1) Try(x, y, q, q + n + 1); if (x > 0) Try(x, y, q, q + n - 1); } } for (int x = 1; x < n; x++) Try(x, y, y * n + x, y * n + x - 1); }
            for (int i = 0; i < d.Length; i++) d[i] = (float)Math.Sqrt(d[i]); return d;
        }

        /// <summary>A bolt of cloth, its end hanging down, printed with the pattern.</summary>
        public static Color32[] Cloth(Flat pattern, bool little, int size, IconPainter painter)
        {
            int n = size * Fine; var h = new float[n * n]; var part = new short[n * n]; var color = new Vector3[n * n]; float turn = -0.24f, c = (float)Math.Cos(turn), s = (float)Math.Sin(turn), k = little ? 1.25f : 1; var slots = new[] { new Slot { Stuff = Stuff.Cloth, Light = 1, Size = 1 }, new Slot { Stuff = Stuff.Gold, Light = 1, Size = 1 } }; var gold = new Vector3(0.58f, 0.36f, 0.11f); float tile = Math.Max(4, pattern.W) / (little ? 1.15f : 1.5f);
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                int q = y * n + x; float u0 = ((x + 0.5f) / n * 2 - 1) * k, v0 = (1 - (y + 0.5f) / n * 2) * k, u = u0 * c + v0 * s, v = -u0 * s + v0 * c; h[q] = -1; part[q] = -1; const float R = 0.235f, Mid = 0.47f; float half = 0.70f, dy = v - Mid; Vector3 Print(float a, float b) { int px = (int)Math.Floor(a * tile + 100 * pattern.W) % pattern.W, py = (int)Math.Floor(b * tile + 100 * pattern.H) % pattern.H; var p = pattern.Px[py * pattern.W + px]; return new Vector3(Lin(p.r / 255f), Lin(p.g / 255f), Lin(p.b / 255f)); }
                if (Math.Abs(u) < 0.86f && Math.Abs(u) > half && Math.Abs(dy) < 0.10f) { float knob = Math.Abs(u) > 0.76f ? 0.10f : 0.07f; if (Math.Abs(dy) < knob) { h[q] = 0.16f + (float)Math.Sqrt(knob * knob - dy * dy); part[q] = 1; color[q] = gold; } }
                if (Math.Abs(u) < half) { float end = Math.Max(0, Math.Abs(u) - half + 0.05f) / 0.05f; if (Math.Abs(dy) < R) { h[q] = 0.16f + (float)Math.Sqrt(R * R - dy * dy) * (1 - 0.12f * end * end); part[q] = 0; color[q] = Print(u, (float)Math.Asin(-dy / R) * R); } }
                if (Math.Abs(u) < half - 0.03f && dy < -R * 0.55f && part[q] != 0 || Math.Abs(u) < half - 0.03f && dy < 0 && dy > -R) { float len = 1.24f + 0.045f * (float)Math.Sin(u * 5 + 1), down = -dy; if (down < len) { float wave = 0.055f * (float)Math.Sin(u * 8.5f + 1.2f * Math.Sin(down * 2.6)) * Mathf.Clamp01(down * 1.3f), a = Math.Max(0.02f, 0.34f - 0.16f * down) + wave; if (a > h[q]) { h[q] = a; part[q] = 0; color[q] = Print(u + wave * 0.4f, down * 1.02f + 0.13f) * (len - down < 0.045f ? 0.62f : 1); } } }
            }
            return painter.Paint(h, part, color, slots, new[] { new Color32(200, 200, 200, 255), new Color32(200, 160, 90, 255) }, size);
        }
    }
}
