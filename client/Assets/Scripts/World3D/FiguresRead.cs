using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>A flat picture of a character, rows from the top.</summary>
    public sealed class Flat { public int W, H; public Color32[] Px; public Color32 At(int x, int y) => x < 0 || y < 0 || x >= W || y >= H ? default : Px[y * W + x]; public bool Solid(int x, int y) => At(x, y).a > 90; }

    /// <summary>Some pixels of one colour.</summary>
    public struct Swatch { public int[] At, Dye; /* Dye: the places whose dye colours it, though it has a colour of its own */ public Color32 Color; public int Count; public bool Any => Count > 0; }

    /// <summary>
    /// Reads a character's front picture: where the body is, what it holds, its eyes, face, headgear, clothes. Works on 8 and 16 pixel pictures alike,
    /// because everything is asked for in parts of the body's own box.
    /// </summary>
    public sealed class Read
    {
        public readonly Flat F; public int X0, Y0, X1, Y1; public float Axis; public readonly bool[] Held; public int Solid; public readonly List<Vector2Int> Eyes = new List<Vector2Int>(); public int EyeRow = -1; public float Even; // Even: how alike left and right are, 0 to 1
        public int W => X1 - X0 + 1; public int H => Y1 - Y0 + 1;

        public Read(Flat f)
        {
            F = f; X0 = f.W; Y0 = f.H; X1 = Y1 = -1; Held = new bool[f.W * f.H]; for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) if (f.Solid(x, y)) { X0 = Math.Min(X0, x); X1 = Math.Max(X1, x); Y0 = Math.Min(Y0, y); Y1 = Math.Max(Y1, y); Solid++; }
            if (Solid == 0) { X0 = Y0 = X1 = Y1 = 0; return; }
            // the middle: where the upper half mirrors itself best
            float best = -1; Axis = (X0 + X1) / 2f; for (float a = X0 + W * 0.3f; a <= X1 - W * 0.22f; a += 0.5f) { a = (float)Math.Round(a * 2) / 2; float same = 0, all = 0; for (int y = Y0; y <= Y1; y++) for (int x = X0; x <= X1; x++) { if (!f.Solid(x, y)) continue; float m = 2 * a - x; int o = (int)Math.Round(m); float k = y < Y0 + H * 0.6f ? 1.5f : 1; all += k; if (f.Solid(o, y)) same += k * (Near(f.At(x, y), f.At(o, y), 60) ? 1 : 0.5f); } float s = same / all; if (s > best + 0.001f) { best = s; Axis = a; } }
            Even = best; float half = Math.Max(2.4f, Math.Min(Axis - X0, X1 - Axis) + 0.6f); for (int y = Y0; y <= Y1; y++) for (int x = X0; x <= X1; x++) Held[y * f.W + x] = f.Solid(x, y) && Math.Abs(x - Axis) > half;
            FindEyes();
        }

        public static bool Near(Color32 a, Color32 b, int by) { int r = a.r - b.r, g = a.g - b.g, c = a.b - b.b; return r * r + g * g + c * c < by * by; }
        public static float Light(Color32 c) => (c.r * 0.3f + c.g * 0.59f + c.b * 0.11f) / 255f;
        public static float Vivid(Color32 c) { int hi = Math.Max(c.r, Math.Max(c.g, c.b)), lo = Math.Min(c.r, Math.Min(c.g, c.b)); return hi == 0 ? 0 : (hi - lo) / (float)hi; }
        public static float Hue(Color32 c) { float r = c.r, g = c.g, b = c.b, hi = Math.Max(r, Math.Max(g, b)), lo = Math.Min(r, Math.Min(g, b)), d = hi - lo; if (d < 1) return 0; float h = hi == r ? (g - b) / d : hi == g ? 2 + (b - r) / d : 4 + (r - g) / d; return (h * 60 + 360) % 360; }
        public static bool Skinlike(Color32 c) { float h = Hue(c), s = Vivid(c), v = Math.Max(c.r, Math.Max(c.g, c.b)) / 255f; return v > 0.42f && (h > 8 && h < 56) && s > 0.14f && s < 0.68f; }
        public static bool Greyish(Color32 c) => Vivid(c) < 0.18f;

        // two alike spots in the upper half, the same way from the middle, unlike what is between and round them
        private void FindEyes()
        {
            float best = 0; for (int y = Y0 + Math.Max(0, H / 10); y <= Y0 + (int)(H * 0.55f); y++) for (int d = 1; d <= Math.Max(2, W / 4); d++)
            {
                int l = (int)Math.Ceiling(Axis - d - 0.01f), r = (int)Math.Floor(Axis + d + 0.01f); if (l >= r || !F.Solid(l, y) || !F.Solid(r, y)) continue; Color32 a = F.At(l, y), b = F.At(r, y); if (!Near(a, b, 40)) continue; float score = 0;
                for (int x = l + 1; x < r; x++) if (F.Solid(x, y)) score += Far(F.At(x, y), a) / Math.Max(1, r - l - 1) * 1.3f; if (r - l < 2) score += 0.2f; score += Far(F.At(l, y - 1), a) * 0.4f + Far(F.At(l, y + 1), a) * 0.6f; float light = Light(a), sat = Vivid(a); if (light < 0.16f) score *= 1.35f; if (sat > 0.6f && light > 0.2f) score *= 1.15f; score *= 1 - 0.12f * Math.Abs(d - W / 6.5f); score *= 1 - 0.8f * Math.Max(0, (y - Y0) / (float)H - 0.36f);
                if (score > best && score > 0.55f) { best = score; EyeRow = y; Eyes.Clear(); Eyes.Add(new Vector2Int(l, y)); Eyes.Add(new Vector2Int(r, y)); }
            }
        }
        private static float Far(Color32 a, Color32 b) { if (a.a < 90) return 0.25f; int r = a.r - b.r, g = a.g - b.g, c = a.b - b.b; return Math.Min(1, (float)Sure.Sqrt(r * r + g * g + c * c) / 260f); }

        /// <summary>The colour there is most of in a part of the body's box (0 to 1 across from the middle's left to its right, 0 to 1 down). rank 1: the second most.</summary>
        public Swatch Main(float u0, float v0, float u1, float v1, int rank = 0, Func<Color32, bool> which = null, bool held = false)
        {
            float half = Math.Max(Axis - X0, 2), left = Axis - half - 0.5f, wide = 2 * half + 1; var kinds = new List<(Color32 c, List<int> at)>();
            for (int y = Y0; y <= Y1; y++) for (int x = 0; x < F.W; x++)
            {
                float u = (x + 0.5f - left) / wide, v = (y + 0.5f - Y0) / H; int i = y * F.W + x; if (!F.Solid(x, y) || Held[i] != held || !held && (u < u0 || u > u1) || v < v0 || v > v1 || IsEye(x, y)) continue; var c = F.At(x, y); if (which != null && !which(c)) continue; int k = kinds.FindIndex(q => Near(q.c, c, 26)); if (k < 0) { kinds.Add((c, new List<int>())); k = kinds.Count - 1; } kinds[k].at.Add(i);
            }
            if (kinds.Count <= rank) return default; kinds.Sort((a, b) => b.at.Count != a.at.Count ? b.at.Count.CompareTo(a.at.Count) : a.at[0].CompareTo(b.at[0])); var o = kinds[rank]; return new Swatch { At = o.at.ToArray(), Color = o.c, Count = o.at.Count };
        }
        public bool IsEye(int x, int y) { foreach (var e in Eyes) if (e.x == x && e.y == y) return true; return false; }
        public Swatch All(int rank = 0, Func<Color32, bool> which = null) => Main(-9, 0, 9, 1, rank, which);
        public Swatch Pixel(int x, int y) => new Swatch { At = new[] { y * F.W + x }, Color = F.At(x, y), Count = 1 };
        public static Swatch Plain(int rgb) => new Swatch { Color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255), Count = 1 };
        /// <summary>How much of a part of the box is solid.</summary>
        public float Full(float u0, float v0, float u1, float v1) { int n = 0, s = 0; for (int y = 0; y < F.H; y++) for (int x = 0; x < F.W; x++) { float u = (x + 0.5f - X0) / W, v = (y + 0.5f - Y0) / H; if (u < u0 || u > u1 || v < v0 || v > v1) continue; n++; if (F.Solid(x, y)) s++; } return n == 0 ? 0 : s / (float)n; }
        /// <summary>Average width of rows in a part of the height, in parts of the box.</summary>
        public float Wide(float v0, float v1) { int n = 0; float s = 0; for (int y = Y0; y <= Y1; y++) { float v = (y + 0.5f - Y0) / H; if (v < v0 || v > v1) continue; n++; int a = 99, b = -1; for (int x = X0; x <= X1; x++) if (F.Solid(x, y) && !Held[y * F.W + x]) { a = Math.Min(a, x); b = Math.Max(b, x); } if (b >= 0) s += b - a + 1; } return n == 0 ? 0 : s / n / W; }
    }
}
