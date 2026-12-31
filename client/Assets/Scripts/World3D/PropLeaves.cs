using System;
using System.Threading.Tasks;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>The leaf picture's cells, 4 x 4.</summary>
    public enum LeafCell : byte { Broad, Small, Needles, Tuft, Blossom, Fern, Palm, Sedge, Maple, Round, Jungle, Ivy, Single, Feather, Petals, Corn }

    /// <summary>
    /// Leaves drawn in code, once, on another thread: r how bright (half is the vertex colour itself), g and b the slope of each leaf, a its outline. Each cell is
    /// a twig seen from above that grows from the middle of its lower edge, so a card of eight corners' work shows a dozen leaves with ribs of their own.
    /// </summary>
    public static class PropLeaves
    {
        private const int Cells = 4, Px = 256, Size = Cells * Px, Fine = 2, F = Px * Fine; private static Task<Color32[][]> work; private static Texture2D made;
        public static void Uv(LeafCell c, out float u, out float v, out float w) { const float e = 1.5f / Size; u = (int)c % Cells / (float)Cells + e; v = (int)c / Cells / (float)Cells + e; w = 1f / Cells - 2 * e; }

        /// <summary>Null until it is ready.</summary>
        public static Texture2D Picture()
        {
            if (made != null) return made; if (work == null) work = Task.Run(Draw); if (!work.IsCompleted) return null;
            if (work.IsFaulted) { Debug.LogException(work.Exception); made = Texture2D.whiteTexture; return made; }
            var t = new Texture2D(Size, Size, TextureFormat.RGBA32, work.Result.Length, true) { name = "Leaves", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4, hideFlags = HideFlags.HideAndDontSave };
            for (int i = 0; i < work.Result.Length; i++) t.SetPixelData(work.Result[i], i); t.Apply(false, true); work = null; return made = t;
        }

        private struct Pt { public float Shade, Nx, Ny, A; }
        private static Color32[][] Draw()
        {
            var big = new Color32[Size * Size]; Parallel.For(0, Cells * Cells, i => Shrink(Paint((LeafCell)i), big, i % Cells * Px, i / Cells * Px));
            // smaller ones; the outline keeps its area, or far trees would go bald
            var all = new Color32[7][]; all[0] = big; int n = Size;
            for (int l = 1; l < all.Length; l++)
            {
                var a = all[l - 1]; int m = n / 2; var b = new Color32[m * m];
                for (int y = 0; y < m; y++) for (int x = 0; x < m; x++)
                    {
                        float r = 0, g = 0, h = 0, s = 0; for (int k = 0; k < 4; k++) { var c = a[(y * 2 + k / 2) * n + x * 2 + k % 2]; float w = c.a + 0.5f; r += c.r * w; g += c.g * w; h += c.b * w; s += w; }
                        b[y * m + x] = new Color32((byte)(r / s), (byte)(g / s), (byte)(h / s), (byte)Math.Min(255, (s - 2) / 4 * 1.10f));
                    }
                all[l] = b; n = m;
            }
            return all;
        }
        private static void Shrink(Pt[] f, Color32[] to, int ox, int oy)
        {
            byte B(float v) => (byte)(Mathf.Clamp01(v) * 255 + 0.5f);
            for (int y = 0; y < Px; y++) for (int x = 0; x < Px; x++) { float r = 0, g = 0, b = 0, a = 0; for (int k = 0; k < Fine * Fine; k++) { var p = f[(y * Fine + k / Fine) * F + x * Fine + k % Fine]; float w = p.A + 0.002f; r += p.Shade * w; g += p.Nx * w; b += p.Ny * w; a += w; } to[(oy + y) * Size + ox + x] = new Color32(B(r / a), B(g / a * 0.5f + 0.5f), B(b / a * 0.5f + 0.5f), B((a - 0.008f) / (Fine * Fine))); }
        }

        /// <summary>One leaf. at, to: foot and tip (0 to 1, y up); wide: half its width as part of its length; belly: where it is widest; teeth, lobes: its edge; vein: how strong its side ribs are.</summary>
        private static void Leaf(Pt[] f, Rng r, Vector2 at, Vector2 to, float wide, float belly, float light, float teeth = 0, float vein = 1, float fold = 0.55f)
        {
            Vector2 d = to - at; float len = d.magnitude; if (len < 1e-4f) return; d /= len; var s = new Vector2(-d.y, d.x); float tiltX = r.Off(0.45f), tiltY = r.Off(0.45f), pow = Mathf.Log(0.5f) / Mathf.Log(belly), h = wide * len + 0.02f, bend = r.Off(0.10f);
            int x0 = Math.Max(0, (int)((Math.Min(at.x, to.x) - h) * F)), x1 = Math.Min(F - 1, (int)((Math.Max(at.x, to.x) + h) * F)), y0 = Math.Max(0, (int)((Math.Min(at.y, to.y) - h) * F)), y1 = Math.Min(F - 1, (int)((Math.Max(at.y, to.y) + h) * F));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    var q = new Vector2((x + 0.5f) / F, (y + 0.5f) / F) - at; float u = Vector2.Dot(q, d) / len, v = Vector2.Dot(q, s) / len; if (u < 0 || u > 1) { continue; } v -= bend * u * (1 - u);
                    float w = wide * Mathf.Sin(Mathf.PI * Sure.Powf(u, pow)) * (1 - teeth * Mathf.Abs(Mathf.Sin(u * 34))); float k = Mathf.Abs(v) / Mathf.Max(1e-5f, w); if (k > 1) { if (k < 1.5f && w > 0.02f) { ref Pt o = ref f[y * F + x]; o.Shade *= 0.93f; } continue; } // a soft shadow on the leaf below
                    float rib = Mathf.Exp(-k * k * 90) * 0.25f, side = vein * 0.10f * Sure.Powf(0.5f + 0.5f * Mathf.Cos((u * 9 - Mathf.Abs(v) / wide * 1.6f) * 6.2832f), 6) * (1 - k);
                    f[y * F + x] = new Pt { A = 1, Shade = light * (0.86f + 0.22f * u - 0.16f * k * k) + rib * light + side * light, Nx = tiltX + s.x * Math.Sign(v) * -fold * 0.7f + d.x * (u - 0.4f) * 0.7f, Ny = tiltY + s.y * Math.Sign(v) * -fold * 0.7f + d.y * (u - 0.4f) * 0.7f };
                }
        }
        private static void Twig(Pt[] f, Vector2 a, Vector2 b, float w0, float w1, float light)
        {
            Vector2 d = b - a; float l = d.magnitude; int n = Math.Max(2, (int)(l * F)); for (int i = 0; i <= n; i++) { float t = i / (float)n, w = Mathf.Lerp(w0, w1, t) * F; Vector2 p = (a + d * t) * F; for (int y = (int)(p.y - w); y <= p.y + w; y++) for (int x = (int)(p.x - w); x <= p.x + w; x++) if (x >= 0 && y >= 0 && x < F && y < F) { float q = (x + 0.5f - p.x) / Mathf.Max(0.5f, w); if (q * q <= 1) f[y * F + x] = new Pt { A = 1, Shade = light * (1 - 0.4f * q * q), Nx = q * 0.6f }; } }
        }
        private static Vector2 P(float x, float y) => new Vector2(x, y);
        private static Vector2 Dir(float a) => new Vector2(Mathf.Sin(a), Mathf.Cos(a));

        private static Pt[] Paint(LeafCell c)
        {
            var f = new Pt[F * F]; var r = new Rng(100 + (int)c); for (int i = 0; i < f.Length; i++) f[i].Shade = 0.4f; const float half = 0.5f;
            void Spray(int n, float from, float to, float len, float wide, float belly, float teeth, float reach) // leaves along a few twigs, the lower ones first
            {
                for (int pass = 0; pass < 3; pass++)
                {
                    int twigs = pass == 0 ? 5 : pass == 1 ? 4 : 3;
                    for (int t = 0; t < twigs; t++) { float a = Mathf.Lerp(-2.2f, 2.2f, (t + 0.5f) / twigs) + r.Off(0.3f), l = reach * r.R(0.75f, 1); Vector2 o = P(half, half - 0.10f), e = o + Dir(a) * l; Twig(f, o, e, 0.007f, 0.003f, 0.25f); for (int i = 0; i < n; i++) { float k = (i + 0.6f) / n, g = a + (i % 2 == 0 ? 1 : -1) * r.R(0.5f, 1.1f) * (1 - k * 0.6f); Vector2 p = Vector2.Lerp(o, e, k); Leaf(f, r, p, p + Dir(g) * len * r.R(0.8f, 1.15f), wide, belly, Mathf.Lerp(from, to, pass / 2f) * r.R(0.85f, 1.12f), teeth); } Leaf(f, r, e, e + Dir(a) * len, wide, belly, Mathf.Lerp(from, to, pass / 2f), teeth); }
                }
            }
            switch (c)
            {
                case LeafCell.Broad: Spray(4, 0.30f, 0.56f, 0.20f, 0.24f, 0.42f, 0.10f, 0.33f); break;
                case LeafCell.Small: Spray(6, 0.30f, 0.56f, 0.12f, 0.27f, 0.45f, 0, 0.37f); break;
                case LeafCell.Round: Spray(5, 0.28f, 0.56f, 0.14f, 0.40f, 0.52f, 0, 0.35f); break;
                case LeafCell.Maple: for (int i = 0; i < 26; i++) { float a = i * 2.4f, d = 0.37f * Sure.Sqrtf((26 - i) / 26f); Vector2 p = P(half, half) + Dir(a) * d; float s = r.R(0.09f, 0.13f), t = r.F() * 6, l = Mathf.Lerp(0.30f, 0.58f, i / 26f) * r.R(0.88f, 1.1f); for (int k = -3; k <= 3; k++) Leaf(f, r, p, p + Dir(t + k * 0.62f) * s * (1 - 0.09f * k * k * 0.7f), 0.20f, 0.45f, l, 0.12f, 0.4f); } break;
                case LeafCell.Needles: // a fir branch from above: side twigs, needles on each
                    Twig(f, P(half, 0), P(half, 0.97f), 0.016f, 0.005f, 0.24f);
                    for (int i = 0; i < 9; i++) for (int s = -1; s <= 1; s += 2) { float y = 0.02f + i * 0.098f + (s > 0 ? 0.04f : 0), l = 0.48f * (1 - y * 0.72f) * r.R(0.80f, 1.05f), a = s * r.R(0.80f, 1.02f); Vector2 o = P(half, y), e = o + Dir(a) * l; Twig(f, o, e, 0.006f, 0.003f, 0.26f); int m = (int)(l * 46); for (int k = 0; k < m; k++) for (int q = -1; q <= 1; q += 2) { Vector2 p = Vector2.Lerp(o, e, (k + 0.5f) / m); Leaf(f, r, p, p + Dir(a + q * r.R(0.55f, 0.85f)) * r.R(0.050f, 0.074f), 0.070f, 0.4f, r.R(0.36f, 0.66f), 0, 0, 0.2f); } }
                    for (int k = 0; k < 46; k++) for (int q = -1; q <= 1; q += 2) { Vector2 p = P(half, 0.04f + k * 0.0203f); Leaf(f, r, p, p + Dir(q * r.R(0.5f, 0.8f)) * 0.062f, 0.085f, 0.4f, r.R(0.42f, 0.62f), 0, 0, 0.2f); }
                    break;
                case LeafCell.Tuft: for (int i = 0; i < 150; i++) { float a = i * 2.4f; Leaf(f, r, P(half, half) + Dir(a) * 0.02f, P(half, half) + Dir(a + r.Off(0.2f)) * r.R(0.25f, 0.48f), 0.022f, 0.4f, Mathf.Lerp(0.3f, 0.62f, i / 150f) * r.R(0.85f, 1.1f), 0, 0, 0.2f); } break;
                case LeafCell.Blossom: // clusters of five petals each
                    for (int i = 0; i < 5; i++) Twig(f, P(half, half), P(half, half) + Dir(i * 1.26f + r.Off(0.3f)) * 0.4f, 0.007f, 0.003f, 0.22f);
                    for (int i = 0; i < 34; i++) { float a = i * 2.4f, d = 0.39f * Sure.Sqrtf((34 - i) / 34f), s = r.R(0.055f, 0.085f), t = r.F() * 6, l = Mathf.Lerp(0.36f, 0.56f, i / 34f) * r.R(0.92f, 1.06f); Vector2 p = P(half, half) + Dir(a) * d; for (int k = 0; k < 5; k++) Leaf(f, r, p, p + Dir(t + k * 1.2566f) * s, 0.40f, 0.62f, l, 0, 0.25f, 0.25f); Spot(f, p, s * 0.20f, 0.30f); }
                    break;
                case LeafCell.Fern: Twig(f, P(half, 0), P(half, 0.98f), 0.010f, 0.003f, 0.36f); for (int i = 0; i < 30; i++) for (int s = -1; s <= 1; s += 2) { float t = i / 30f, l = 0.46f * Mathf.Sin(Mathf.PI * Sure.Powf(0.10f + t * 0.88f, 0.72f)); Vector2 o = P(half, 0.02f + t * 0.95f); Leaf(f, r, o, o + Dir(s * (1.25f - t * 0.5f)) * l, 0.075f, 0.3f, r.R(0.40f, 0.58f), 0.30f, 0.3f, 0.4f); } break;
                case LeafCell.Palm: Twig(f, P(half, 0), P(half, 0.99f), 0.016f, 0.004f, 0.56f); for (int i = 0; i < 24; i++) for (int s = -1; s <= 1; s += 2) { float t = i / 24f, l = 0.50f * Sure.Powf(Mathf.Sin(Mathf.PI * (0.10f + t * 0.80f)), 0.5f); Vector2 o = P(half, 0.03f + t * 0.90f); Leaf(f, r, o, o + Dir(s * (1.02f - t * 0.62f + r.Off(0.05f))) * l, 0.040f, 0.35f, r.R(0.34f, 0.62f), 0, 0, 0.6f); } break;
                case LeafCell.Sedge: for (int i = 0; i < 44; i++) { float x = half + r.Off(0.16f), a = (x - half) * 3.2f + r.Off(0.25f), l = r.R(0.45f, 0.95f); Vector2 o = P(x, 0), e = o + Dir(a) * l; e.x = Mathf.Clamp(e.x, 0.03f, 0.97f); Leaf(f, r, o, e, 0.022f, 0.25f, Mathf.Lerp(0.3f, 0.6f, i / 44f), 0, 0); } break;
                case LeafCell.Jungle: Twig(f, P(half, 0), P(half, 0.2f), 0.014f, 0.012f, 0.5f); Leaf(f, r, P(half, 0.03f), P(half, 0.99f), 0.36f, 0.42f, 0.50f, 0.16f, 2.2f); break;
                case LeafCell.Ivy: for (int i = 0; i < 40; i++) { float a = i * 2.4f, d = 0.43f * Sure.Sqrtf((40 - i) / 40f), s = r.R(0.07f, 0.10f), t = r.F() * 6, l = Mathf.Lerp(0.28f, 0.58f, i / 40f); Vector2 p = P(half, half) + Dir(a) * d; for (int k = -1; k <= 1; k++) Leaf(f, r, p, p + Dir(t + k * 0.95f) * s * (k == 0 ? 1.15f : 0.85f), 0.36f, 0.36f, l, 0, 0.6f); } break;
                case LeafCell.Single: Leaf(f, r, P(half, 0.02f), P(half, 0.98f), 0.30f, 0.42f, 0.50f, 0.10f, 1.6f); break;
                case LeafCell.Feather: Twig(f, P(half, 0), P(half, 0.96f), 0.012f, 0.003f, 0.45f); for (int i = 0; i < 70; i++) for (int s = -1; s <= 1; s += 2) { float t = i / 70f; Vector2 o = P(half, 0.16f + t * 0.80f); Leaf(f, r, o, o + Dir(s * r.R(0.45f, 0.75f)) * 0.36f * Mathf.Sin(Mathf.PI * (0.12f + t * 0.8f)), 0.03f, 0.3f, r.R(0.36f, 0.60f), 0, 0, 0.3f); } break;
                case LeafCell.Petals: for (int ring = 0; ring < 2; ring++) for (int i = 0; i < 9; i++) { float a = i * 0.698f + ring * 0.35f; Leaf(f, r, P(half, half) + Dir(a) * 0.04f, P(half, half) + Dir(a) * (ring == 0 ? 0.49f : 0.42f), 0.19f, 0.62f, ring == 0 ? 0.42f : 0.54f, 0, 0.5f, 0.35f); } break;
                case LeafCell.Corn: Leaf(f, r, P(half, 0.01f), P(half, 0.99f), 0.13f, 0.35f, 0.52f, 0, 0.6f, 0.8f); break;
            }
            return f;
        }
        private static void Spot(Pt[] f, Vector2 at, float r, float light) { for (int y = (int)((at.y - r) * F); y <= (at.y + r) * F; y++) for (int x = (int)((at.x - r) * F); x <= (at.x + r) * F; x++) if (x >= 0 && y >= 0 && x < F && y < F) { var q = P((x + 0.5f) / F, (y + 0.5f) / F) - at; if (q.sqrMagnitude < r * r) f[y * F + x] = new Pt { A = 1, Shade = light }; } }
    }
}
