using System;
using UnityEngine;

namespace RotfReborn.Magic
{
    /// <summary>The patterns fire, smoke and plasma are cut from: r clouds, g cells, b ridges, a other clouds. It repeats without a seam.</summary>
    public static class MagicNoise
    {
        private const int N = 512;
        public static Texture2D Make(bool levels = false)
        {
            var r = new System.Random(7); float[] c = Clouds(r, 5, false), k = Cells(r, 9), v = Clouds(r, 6, true), a = Clouds(r, 7, false); var px = new ushort[N * N * 4]; // halves: with bytes the slopes worked out from it come in steps
            for (int i = 0; i < c.Length; i++) { px[i * 4] = Mathf.FloatToHalf(c[i]); px[i * 4 + 1] = Mathf.FloatToHalf(k[i]); px[i * 4 + 2] = Mathf.FloatToHalf(v[i]); px[i * 4 + 3] = Mathf.FloatToHalf(a[i]); }
            var t = new Texture2D(N, N, TextureFormat.RGBAHalf, levels, true) { name = "Magic noise", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            t.SetPixelData(px, 0); t.Apply(levels, true); return t;
        }

        // Gradient noise in four octaves, stretched to 0..1. ridges: bright where it crosses its middle.
        private static float[] Clouds(System.Random r, int cells, bool ridges)
        {
            var o = new float[N * N]; float strength = 1;
            for (int octave = 0; octave < 4; octave++, cells *= 2, strength /= 2)
            {
                var g = new Vector2[cells * cells]; for (int i = 0; i < g.Length; i++) { double t = r.NextDouble() * Math.PI * 2; g[i] = new Vector2((float)Math.Cos(t), (float)Math.Sin(t)); }
                int size = cells; float amount = strength;
                System.Threading.Tasks.Parallel.For(0, N, y =>
                {
                    for (int x = 0; x < N; x++)
                    {
                        float fx = x * size / (float)N, fy = y * size / (float)N; int ix = (int)fx, iy = (int)fy; fx -= ix; fy -= iy; int jx = (ix + 1) % size, jy = (iy + 1) % size;
                        float u = fx * fx * fx * (fx * (fx * 6 - 15) + 10), w = fy * fy * fy * (fy * (fy * 6 - 15) + 10); Vector2 p = g[iy * size + ix], q = g[iy * size + jx], s = g[jy * size + ix], t = g[jy * size + jx];
                        float top = Mathf.Lerp(p.x * fx + p.y * fy, q.x * (fx - 1) + q.y * fy, u), low = Mathf.Lerp(s.x * fx + s.y * (fy - 1), t.x * (fx - 1) + t.y * (fy - 1), u), n = Mathf.Lerp(top, low, w);
                        o[y * N + x] += (ridges ? 1 - 2.8f * Math.Abs(n) : n) * amount;
                    }
                });
            }
            return Stretch(o);
        }

        private static float[] Cells(System.Random r, int cells)
        {
            var o = new float[N * N]; var p = new Vector2[cells * cells]; for (int i = 0; i < p.Length; i++) p[i] = new Vector2((float)r.NextDouble(), (float)r.NextDouble());
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float fx = x * cells / (float)N, fy = y * cells / (float)N, best = 9; int ix = (int)fx, iy = (int)fy;
                    for (int j = -1; j < 2; j++) for (int i = -1; i < 2; i++) { var q = p[(iy + j + cells) % cells * cells + (ix + i + cells) % cells]; float dx = ix + i + q.x - fx, dy = iy + j + q.y - fy; best = Math.Min(best, dx * dx + dy * dy); }
                    o[y * N + x] = -Mathf.Sqrt(best);
                }
            return Stretch(o);
        }

        private static float[] Stretch(float[] o)
        {
            float lo = float.MaxValue, hi = float.MinValue; foreach (float f in o) { lo = Math.Min(lo, f); hi = Math.Max(hi, f); }
            for (int i = 0; i < o.Length; i++) o[i] = (o[i] - lo) / (hi - lo); return o;
        }
    }
}
