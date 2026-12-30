using System;
using System.Collections.Generic;

namespace RotfReborn.World3D
{
    /// <summary>A body's mesh before Unity has it: made on another thread.</summary>
    public sealed class Cast { public float[] Position, Normal, Uv, Shade; public int[] Index; }

    /// <summary>
    /// Pours a flat pixel picture into a round body: the outline is smoothed, then blown up like a cushion, thickest where it is widest, front and back.
    /// Units are the picture's pixels, x to the right, y up from its lower edge, z toward the viewer. No Unity here.
    /// </summary>
    public static class Mould
    {
        /// <summary>solid: w x h, rows from the top. margin: clear pixels round it in the texture, for the uv. fat: thickness as part of the width.</summary>
        public static Cast Pour(bool[] solid, int w, int h, int margin, float fat = 0.85f)
        {
            int n = Math.Max(w, h), fine = n <= 10 ? 6 : n <= 18 ? 4 : n <= 34 ? 2 : 1, gw = (w + 2) * fine + 1, gh = (h + 2) * fine + 1; var field = new float[gw * gh];
            bool At(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && solid[y * w + x];
            const float s = 0.52f, level = 0.42f; // so that a lone pixel stays a bead and a staircase becomes a slope
            for (int j = 0; j < gh; j++)
                for (int i = 0; i < gw; i++)
                {
                    float x = i / (float)fine - 1, y = j / (float)fine - 1, sum = 0, all = 0; int cx = (int)Math.Floor(x), cy = (int)Math.Floor(y);
                    for (int b = cy - 2; b <= cy + 2; b++) for (int a = cx - 2; a <= cx + 2; a++) { float dx = a + 0.5f - x, dy = b + 0.5f - y, g = (float)Math.Exp(-(dx * dx + dy * dy) / (2 * s * s)); all += g; if (At(a, b)) sum += g; }
                    field[j * gw + i] = sum / all - level;
                }
            // how far inside: chamfer distance in pixels
            var deep = new float[gw * gh]; float step = 1f / fine, slant = 1.4142f / fine;
            for (int i = 0; i < deep.Length; i++) deep[i] = field[i] > 0 ? 1e6f : 0;
            for (int j = 1; j < gh; j++) for (int i = 1; i < gw - 1; i++) { int k = j * gw + i; deep[k] = Math.Min(deep[k], Math.Min(Math.Min(deep[k - 1], deep[k - gw]) + step, Math.Min(deep[k - gw - 1], deep[k - gw + 1]) + slant)); }
            for (int j = gh - 2; j >= 0; j--) for (int i = gw - 2; i > 0; i--) { int k = j * gw + i; deep[k] = Math.Min(deep[k], Math.Min(Math.Min(deep[k + 1], deep[k + gw]) + step, Math.Min(deep[k + gw + 1], deep[k + gw - 1]) + slant)); }
            float most = 0; foreach (float d in deep) most = Math.Max(most, d); float round = Math.Max(0.6f, Math.Min(most, n * 0.24f));
            var z = new float[gw * gh]; for (int i = 0; i < z.Length; i++) if (deep[i] > 0) { float t = 1 - Math.Min(deep[i], round) / round; z[i] = round * fat * (float)Math.Sqrt(Math.Max(0, 1 - t * t)); }
            var soft = new float[z.Length]; for (int pass = 0; pass < 3; pass++) { for (int j = 1; j < gh - 1; j++) for (int i = 1; i < gw - 1; i++) { int k = j * gw + i; soft[k] = deep[k] <= 0 ? 0 : (z[k] * 4 + z[k - 1] + z[k + 1] + z[k - gw] + z[k + gw]) / 8; } var o = z; z = soft; soft = o; }

            var pos = new List<float>(); var normal = new List<float>(); var uv = new List<float>(); var shade = new List<float>(); var index = new List<int>(); var made = new Dictionary<long, int>(); float tw = w + 2 * margin, th = h + 2 * margin;
            float Z(int i, int j) => i < 0 || j < 0 || i >= gw || j >= gh ? 0 : z[j * gw + i];
            int Vertex(long key, float gx, float gy, float height, float nx, float ny, float nz, bool front)
            {
                long id = key * 2 + (front ? 1 : 0); if (made.TryGetValue(id, out int at)) return at; at = pos.Count / 3; made[id] = at; float px = gx / fine - 1, py = gy / fine - 1, l = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                pos.Add(px - w / 2f); pos.Add(h - py); pos.Add(front ? height : -height * 0.8f); normal.Add(nx / l); normal.Add(-ny / l); normal.Add((front ? nz : -nz) / l); uv.Add((px + margin) / tw); uv.Add((py + margin) / th); shade.Add(0.55f + 0.45f * Math.Min(1, (h - py) / (h * 0.5f))); return at;
            }
            int Inside(int i, int j, bool front) { float gx = (Z(i + 1, j) - Z(i - 1, j)) * fine / 2, gy = (Z(i, j + 1) - Z(i, j - 1)) * fine / 2; return Vertex((long)(j * gw + i) * 4, i, j, Z(i, j), -gx, -gy, 1, front); }
            int Cross(int i, int j, bool across, bool front) // where the outline crosses the edge to the right or below
            {
                float a = field[j * gw + i], b = across ? field[j * gw + i + 1] : field[(j + 1) * gw + i], t = a / (a - b), gx = across ? i + t : i, gy = across ? j : j + t; int ii = Math.Max(1, Math.Min(gw - 2, (int)Math.Round(gx))), jj = Math.Max(1, Math.Min(gh - 2, (int)Math.Round(gy)));
                float dx = field[jj * gw + ii + 1] - field[jj * gw + ii - 1], dy = field[(jj + 1) * gw + ii] - field[(jj - 1) * gw + ii]; if (dx * dx + dy * dy < 1e-8f) dx = 1e-3f; float l = (float)Math.Sqrt(dx * dx + dy * dy);
                return Vertex((long)(j * gw + i) * 4 + (across ? 1 : 2), gx, gy, 0, -dx / l, -dy / l, 0.25f, front);
            }
            var ring = new int[8];
            for (int side = 0; side < 2; side++)
                for (int j = 0; j + 1 < gh; j++)
                    for (int i = 0; i + 1 < gw; i++)
                    {
                        bool a = field[j * gw + i] > 0, b = field[j * gw + i + 1] > 0, c = field[(j + 1) * gw + i + 1] > 0, d = field[(j + 1) * gw + i] > 0, f = side == 0; if (!(a || b || c || d)) continue; int m = 0;
                        if (a) ring[m++] = Inside(i, j, f); if (a != b) ring[m++] = Cross(i, j, true, f); if (b) ring[m++] = Inside(i + 1, j, f); if (b != c) ring[m++] = Cross(i + 1, j, false, f);
                        if (c) ring[m++] = Inside(i + 1, j + 1, f); if (c != d) ring[m++] = Cross(i, j + 1, true, f); if (d) ring[m++] = Inside(i, j + 1, f); if (d != a) ring[m++] = Cross(i, j, false, f);
                        for (int k = 1; k + 1 < m; k++) { index.Add(ring[0]); index.Add(ring[f ? k : k + 1]); index.Add(ring[f ? k + 1 : k]); }
                    }
            return new Cast { Position = pos.ToArray(), Normal = normal.ToArray(), Uv = uv.ToArray(), Shade = shade.ToArray(), Index = index.ToArray() };
        }
    }
}
