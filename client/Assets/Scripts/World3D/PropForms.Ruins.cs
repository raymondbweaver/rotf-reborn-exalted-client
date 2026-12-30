using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Ruins and rocks far off, seen from the ground: their blocks, joints and beds are drawn by the shader (Masonry, Cliff), their broken outline is real.</summary>
    public static partial class PropForms
    {
        private const float course = 0.34f; private static float Course(float y) => Mathf.Max(1, Mathf.Round(y / course)) * course;
        private static readonly Vector3 dark = new Vector3(0.022f, 0.022f, 0.026f);

        /// <summary>A broken wall along points of the ground, seen from its right side as its outer one. Each stretch ends at a course of its own; open ends show the wall's thickness.</summary>
        private static void Curtain(PropMaker m, Rng r, Vector3[] p, float thick, Func<int, float> top, bool closed, float batter, Vector3 c, Vector3 inner)
        {
            int n = p.Length - 1; var o = new Vector3[n + 1]; var u = new float[n + 1]; var h = new float[n]; for (int i = 0; i < n; i++) { h[i] = top(i); u[i + 1] = u[i] + (p[i + 1] - p[i]).magnitude; }
            for (int i = 0; i <= n; i++) { Vector3 a = i > 0 ? (p[i] - p[i - 1]).normalized : closed ? (p[n] - p[n - 1]).normalized : (p[1] - p[0]).normalized, b = i < n ? (p[i + 1] - p[i]).normalized : closed ? (p[1] - p[0]).normalized : a, d = (a + b).normalized; o[i] = V3(d.z, 0, -d.x); }
            void Face(Vector3 a, Vector3 b, Vector3 c1, Vector3 d, Vector3 na, Vector3 nb, float u0, float u1) { int k = m.Vert(a, na, u0, a.y); m.Vert(b, nb, u1, b.y); m.Vert(c1, nb, u1, c1.y); m.Vert(d, na, u0, d.y); m.Quad(k, k + 1, k + 2, k + 3); }
            Vector3 Out(int i, float y) => p[i] + V3(0, y, 0) + o[i] * (batter > 0 ? batter * Mathf.Pow(1 - Mathf.Clamp01(y / 1.7f), 2) : 0); Vector3 In(int i, float y) => p[i] + V3(0, y, 0) - o[i] * thick;
            for (int i = 0; i < n; i++)
            {
                if (h[i] <= 0) continue; m.Of(Mat.Masonry, c, 0.9f); float y0 = -0.5f; foreach (float y in batter > 0 ? new[] { 0.55f, 1.36f, h[i] } : new[] { h[i] }) { float y1 = Mathf.Min(y, h[i]); if (y1 <= y0 + 0.01f) continue; Face(Out(i, y0), Out(i + 1, y0), Out(i + 1, y1), Out(i, y1), o[i], o[i + 1], u[i], u[i + 1]); y0 = y1; }
                m.C = inner; Face(In(i, -0.5f), In(i + 1, -0.5f), In(i + 1, h[i]), In(i, h[i]), -o[i], -o[i + 1], u[i] + 3, u[i + 1] + 3);
                m.Of(Mat.Stone, Vary(c * 1.05f, r, 0.10f), 0.9f); m.Flat(Out(i, h[i]), Out(i + 1, h[i]), In(i + 1, h[i]), In(i, h[i]), Vector3.up);
            }
            for (int i = closed ? 1 : 0; i <= n; i++) { float a = i > 0 ? h[i - 1] : 0, b = i < n ? h[i] : closed ? h[0] : 0; if (Mathf.Abs(a - b) < 0.01f) continue; float y0 = Mathf.Min(a, b), y1 = Mathf.Max(a, b); if (y0 <= 0) y0 = -0.5f; Vector3 d = Vector3.Cross(o[i], Vector3.up) * (a > b ? -1 : 1); m.Of(Mat.Masonry, inner * 1.1f, 0.9f); Vector3 x = Out(i, y0), y = In(i, y0); int k = m.Vert(x, d, 0, y0); m.Vert(y, d, thick, y0); m.Vert(In(i, y1), d, thick, y1); m.Vert(Out(i, y1), d, 0, y1); m.Quad(k, k + 1, k + 2, k + 3); }
        }
        /// <summary>What fell down: blocks half sunk in a heap of earth or snow.</summary>
        private static void Rubble(PropMaker m, Rng r, Vector3 c, float wide, int n, float size, Vector3 stone, bool snowy, bool heap)
        {
            if (heap) { float a1 = r.F() * 6; const int rows = 4, cols = 11; m.Of(Mat.Cliff, snowy ? Hue.Rgb(0x8A8780) : Hue.Rgb(0x6E6658), 0.95f); float Up(float x, float z) { float q = Mathf.Sqrt(x * x + z * z) / wide, a = Mathf.Atan2(z, x); return size * 1.5f * Mathf.Pow(Mathf.Clamp01(1.05f - q * (1 + 0.25f * Mathf.Sin(a * 2 + a1) + 0.15f * Mathf.Sin(a * 5))), 1.3f) - 0.16f; } m.Strip(rows, cols, (i, j) => { float q = Mathf.Pow(i / (rows - 1f), 0.8f) * wide * 1.15f, a = j * 6.28319f / (cols - 1); return c + V3(Mathf.Cos(a) * q, Up(Mathf.Cos(a) * q, Mathf.Sin(a) * q), Mathf.Sin(a) * q); }, (i, j, p) => { Vector3 d = p - c; const float e = 0.05f; return V3(-(Up(d.x + e, d.z) - Up(d.x - e, d.z)) / (2 * e), 1, -(Up(d.x, d.z + e) - Up(d.x, d.z - e)) / (2 * e)); }); }
            for (int i = 0; i < n; i++) { float q = Mathf.Sqrt(r.F()), s = size * r.R(0.45f, 1.15f); m.Of(Mat.Stone, Vary(stone, r, 0.20f), 0.92f); Block(m, r, c + r.Around() * q * wide * 1.25f + V3(0, (1 - q) * size * (heap ? 1.2f : 0.2f) + s * 0.20f, 0), V3(s, s * 0.55f, s * 0.72f), PropMaker.Turn(r.Ball() + Vector3.up, r.R(5, 75)), 0.24f); }
        }
        /// <summary>A plate of rock with a broken outline and a worn rim.</summary>
        private static void Plate(PropMaker m, Rng r, Vector3 c, float wx, float wz, float y0, float y1, int n, float rim, float flare = 0.06f, float turn = 0, float[] like = null)
        {
            float a1 = r.F() * 6, a2 = r.F() * 6; var q = new float[n]; for (int i = 0; i < n; i++) { float a = i * 6.28319f / n; q[i] = 1 + 0.13f * Mathf.Sin(a * 2 + a1) + 0.09f * Mathf.Sin(a * 3 + a2) + r.Off(0.09f); if (like != null) q[i] = like[i] * (1 + r.Off(0.055f)); } var p = new List<Vector3>(); var t = new List<int>(); var spin = PropMaker.Spin(turn);
            for (int ring = 0; ring < 4; ring++) for (int i = 0; i < n; i++) { float a = (i + (ring == 0 ? 0.15f : 0)) * 6.28319f / n, k = q[i] * (ring == 0 ? 1 + flare : ring == 1 ? 1 : ring == 2 ? 1 - rim * 0.35f / Mathf.Min(wx, wz) : 1 - rim * 1.4f / Mathf.Min(wx, wz)), y = ring == 0 ? y0 : ring == 1 ? y1 - rim : ring == 2 ? y1 - rim * 0.28f : y1; p.Add(c + spin * V3(Mathf.Cos(a) * wx * k, y, Mathf.Sin(a) * wz * k)); }
            p.Add(c + V3(0, y1 + rim * 0.15f, 0)); for (int ring = 0; ring < 3; ring++) for (int i = 0; i < n; i++) { int j = (i + 1) % n, a = ring * n; t.AddRange(new[] { a + i, a + n + i, a + n + j, a + i, a + n + j, a + j }); } for (int i = 0; i < n; i++) t.AddRange(new[] { 3 * n + i, 4 * n, 3 * n + (i + 1) % n }); m.Facets(p, t.ToArray(), 0.72f, 0.05f);
        }
        private static void Slit(PropMaker m, Rng r, Vector3 at, float turn, float wide, float high, Vector3 c, bool arched)
        {
            m.In(at, PropMaker.Spin(turn), 1, () => { m.Snow *= 0.8f; m.Of(Mat.Plain, dark, 1); m.Flat(V3(-wide, -high, -0.035f), V3(wide, -high, -0.035f), V3(wide, high, -0.035f), V3(-wide, high, -0.035f), Vector3.back); for (int i = -1; i <= 1; i += 2) { m.Of(Mat.Stone, Vary(c * 1.12f, r, 0.12f), 0.9f); Block(m, r, V3(i * (wide + 0.06f), 0, 0), V3(0.075f, high, 0.075f), Quaternion.identity, 0.08f); } m.C = Vary(c * 1.18f, r, 0.10f); Block(m, r, V3(0, -high - 0.05f, -0.03f), V3(wide + 0.20f, 0.06f, 0.12f), Quaternion.identity, 0.08f); if (!arched) Block(m, r, V3(0, high + 0.06f, 0), V3(wide + 0.17f, 0.075f, 0.09f), Quaternion.identity, 0.08f); else for (int i = 0; i < 5; i++) { float a = (i + 0.5f) * Mathf.PI / 5; m.C = Vary(c * 1.12f, r, 0.14f); Block(m, r, V3(Mathf.Cos(a) * (wide + 0.09f), high + Mathf.Sin(a) * (wide + 0.09f) * 0.8f, 0), V3(wide * 0.36f, 0.13f, 0.10f), PropMaker.Turn(Vector3.forward, a * Mathf.Rad2Deg - 90), 0.08f); } if (arched) { m.Of(Mat.Plain, dark, 1); m.Flat(V3(-wide, high, -0.03f), V3(wide, high, -0.03f), V3(wide * 0.45f, high + wide * 0.85f, -0.03f), V3(-wide * 0.45f, high + wide * 0.85f, -0.03f), Vector3.back); } });
        }

        private static bool Ruined(PropMaker m, Rng r, string kind, int variant, bool snowy, bool lean)
        {
            float snow = snowy ? 0.40f : 0, moss = snowy ? 0 : 0.30f; m.Ground = 0.6f; Vector3 c = Hue.Rgb(new[] { 0x9C9484, 0x8B8882, 0xA08F78, 0x7F8078, 0x9A8C7C, 0x8E9088 }[variant % 6]), rock = Hue.Rgb(new[] { 0x8A8074, 0x77756F, 0x937F68, 0x6E7076, 0x84786A, 0x7C7A70 }[variant % 6]); m.Snow = snow; m.Moss = moss;
            switch (kind)
            {
                case "fartower":
                {
                    int n = lean ? 10 : 16; float t = 1.30f, h = r.R(4.8f, 6.6f), a0 = r.F() * 6.28f, bite = r.R(0.30f, 0.62f); var p = Enumerable.Range(0, n + 1).Select(i => { float a = i * 6.28319f / n; return V3(Mathf.Cos(a) * t, 0, Mathf.Sin(a) * t); }).ToArray(); float[] jag = Enumerable.Range(0, 16).Select(i => r.R(-0.5f, 0.5f)).ToArray();
                    float Top(int i) { float a = (i + 0.5f) / n * 6.28319f, q = Mathf.Clamp01(0.5f + 0.62f * Mathf.Cos(a - a0)); return Course(h * (1 - bite * Mathf.Pow(1 - q, 0.8f)) + jag[i * 16 / n] * 0.7f); }
                    Curtain(m, r, p, 0.30f, Top, true, 0.30f, c, c * 0.62f); Vector3 On(float a, float y, float o) => V3(Mathf.Cos(a) * (t + o), y, Mathf.Sin(a) * (t + o)); float Face(float a) => -a * Mathf.Rad2Deg - 90;
                    // a band of corbels under the old battlement, where it still stands; merlons on the highest part
                    for (int i = 0; i < n; i++) { float a = (i + 0.5f) / n * 6.28319f, y = Top(i); if (y > h * 0.72f) { m.Of(Mat.Stone, Vary(c * 1.10f, r, 0.10f), 0.9f); Block(m, r, On(a, h * 0.70f, 0.05f), V3(t * 3.1416f / n * 1.02f, 0.085f, 0.13f), PropMaker.Spin(Face(a)), 0.05f); } if (y > h * 0.90f && i % 2 == 0) { m.C = Vary(c, r, 0.12f); Block(m, r, On(a, y + 0.17f, -0.10f), V3(t * 2.6f / n, 0.19f, 0.17f), PropMaker.Spin(Face(a)), 0.12f); } }
                    for (int i = 0; i < (lean ? 6 : 13); i++) { int k = r.I(n); float a = (k + r.F()) / n * 6.28319f, y = Top(k); m.Of(Mat.Stone, Vary(c, r, 0.18f), 0.9f); Block(m, r, On(a, y + 0.06f, -0.15f + r.Off(0.07f)), V3(r.R(0.13f, 0.24f), 0.13f, 0.15f), PropMaker.Spin(Face(a) + r.Off(14)) * PropMaker.Turn(Vector3.forward, r.Off(9)), 0.14f); } // loose ones on its edge
                    for (int i = 0; i < 4; i++) { float a = a0 + new[] { -0.9f, 0.55f, 0.1f, -1.9f }[i], y = new[] { 1.75f, 2.6f, 3.75f, 1.45f }[i]; int k = (int)(Mathf.Repeat(a, 6.28319f) / 6.28319f * n) % n; if (y > Top(k) - 0.6f) continue; Slit(m, r, On((k + 0.5f) / n * 6.28319f, y, i == 2 ? -0.02f : 0.0f), Face((k + 0.5f) / n * 6.28319f), i == 2 ? 0.17f : 0.055f, i == 2 ? 0.26f : 0.30f, c, i == 2); }
                    { float a = a0 + 0.02f; int k = (int)(Mathf.Repeat(a, 6.28319f) / 6.28319f * n) % n; Slit(m, r, On((k + 0.5f) / n * 6.28319f, 0.62f, 0.13f), Face((k + 0.5f) / n * 6.28319f), 0.30f, 0.62f, c, true); }
                    if (!lean) { m.Of(Mat.Bark, Hue.Rgb(0x4A3C30), 0.95f); for (int i = 0; i < 3; i++) { float a = a0 + 2.4f + i * 0.45f; m.Stick(On(a, h * 0.42f, -0.35f), On(a, h * 0.42f + r.Off(0.1f), r.R(0.15f, 0.5f)), 0.055f, 0.045f, 5); } }
                    float fell = a0 + 3.14159f; Rubble(m, r, On(fell, 0, 0.75f), 1.15f, lean ? 8 : 20, 0.27f, c, snowy, true); if (!lean) Rubble(m, r, On(fell + 2.2f, 0, 0.5f), 0.7f, 7, 0.20f, c, snowy, false); if (!snowy && !lean) Creeper(m, r, a => On(a0 - 0.7f + a, 0, 0.03f), 2.9f, 0.55f, 26); break;
                }
                case "fararch":
                {
                    float w = 1.25f, t = 0.42f, spring = 5 * course + 0.34f; int gone = 5 + r.I(3); for (int side = -1; side <= 1; side += 2)
                    {
                        // a pier, and what is left of the wall that ran on from it
                        int n = lean ? 4 : 6; float[] down = Enumerable.Range(0, 9).Select(i => r.R(0.6f, 1.3f)).ToArray(); float full = side < 0 ? spring + 3 * course : spring + course; float x0 = side * (w - 0.02f), len = 0.36f; var p = Enumerable.Range(0, n + 1).Select(i => V3(x0 + side * (i == 0 ? 0 : 0.50f + (i - 1) * len), 0, -t)).ToArray(); if (side < 0) Array.Reverse(p);
                        float Top(int i) { int k = side < 0 ? n - 1 - i : i; float y = full; for (int j = 0; j < k; j++) y -= down[j] * (j == 0 ? 0.35f : 0.75f); return Mathf.Max(0, y < 0.4f ? 0 : Course(y)); }
                        Curtain(m, r, p, t * 2, Top, false, 0, c, c * 0.92f); m.Of(Mat.Stone, c * 1.15f, 0.88f); Block(m, r, V3(side * (w + 0.18f), spring - 0.02f, 0), V3(0.40f, 0.10f, t + 0.09f), Quaternion.identity, 0.05f); Block(m, r, V3(side * (w + 0.20f), 0.10f, 0), V3(0.42f, 0.22f, t + 0.10f), Quaternion.identity, 0.05f);
                        for (int i = 0; i < (lean ? 2 : 5); i++) { int k = r.I(n); float y = Top(k); if (y <= 0) continue; m.Of(Mat.Stone, Vary(c, r, 0.18f), 0.9f); Block(m, r, (p[k] + p[k + 1]) / 2 + V3(r.Off(0.08f), y + 0.10f, t + r.Off(0.16f)), V3(0.19f, 0.13f, 0.20f), PropMaker.Turn(r.Ball() * 0.3f + Vector3.up, r.Off(20)), 0.13f); }
                    }
                    const int stones = 11; for (int i = 0; i < stones; i++) { if (i >= gone && i < stones - 2) continue; float a = Mathf.PI - (i + 0.5f) * Mathf.PI / stones, k = i == stones / 2 ? 1.20f : 1; for (int two = 0; two < (lean ? 1 : 2); two++) { m.Of(Mat.Stone, Vary(c * 1.08f, r, 0.16f), 0.9f); Block(m, r, V3(Mathf.Cos(a) * (w + 0.22f), spring + 0.06f + Mathf.Sin(a) * (w + 0.22f), lean ? 0 : (two * 2 - 1) * t * 0.5f), V3(0.205f, 0.27f * k, lean ? t : t * 0.49f), PropMaker.Turn(Vector3.forward, a * Mathf.Rad2Deg - 90 + r.Off(2)), 0.07f); } }
                    for (int i = 0; i < gone - 1; i++) { float a = Mathf.PI - (i + 0.5f) * Mathf.PI / stones; float x = Mathf.Cos(a) * (w + 0.66f); if (i > 1) { m.Of(Mat.Stone, Vary(c, r, 0.16f), 0.9f); Block(m, r, V3(x, spring + 0.10f + Mathf.Sin(a) * (w + 0.62f), 0), V3(0.27f, 0.15f, t * 0.9f), PropMaker.Spin(r.Off(5)), 0.10f); } }
                    Rubble(m, r, V3(w * 0.45f, 0, -0.55f), 0.95f, lean ? 7 : 16, 0.24f, c, snowy, true); if (!lean) Rubble(m, r, V3(-w * 1.6f, 0, 0.6f), 0.7f, 7, 0.20f, c, snowy, false); if (!snowy && !lean) Creeper(m, r, a => V3(-w - 0.1f - a * 0.5f, 0, -t - 0.03f), 2.0f, 0.9f, 20); break;
                }
                case "farcolumns":
                {
                    int n = 4; float gap = 1.25f, t = 0.30f; int sides = lean ? 8 : 12; for (int step = 0; step < 2; step++) { float x = n * gap / 2 + 0.25f - step * 0.20f, z = 0.78f - step * 0.20f, y = 0.16f + step * 0.18f; m.Of(Mat.Masonry, c * (0.92f + step * 0.1f), 0.9f); var o = new[] { V3(-x, 0, -z), V3(x, 0, -z), V3(x, 0, z), V3(-x, 0, z) }; for (int i = 0; i < 4; i++) { Vector3 a = o[i], b = o[(i + 1) % 4], d = (b - a).normalized; int k = m.Vert(a - V3(0, 0.4f, 0), V3(d.z, 0, -d.x), a.x + a.z, -0.2f); m.Vert(b - V3(0, 0.4f, 0), V3(d.z, 0, -d.x), a.x + a.z + (b - a).magnitude, -0.2f); m.Vert(b + V3(0, y, 0), V3(d.z, 0, -d.x), a.x + a.z + (b - a).magnitude, 0.34f); m.Vert(a + V3(0, y, 0), V3(d.z, 0, -d.x), a.x + a.z, 0.34f); m.Quad(k, k + 1, k + 2, k + 3); } m.Of(Mat.Stone, c * 1.05f, 0.9f); m.Flat(o[0] + V3(0, y, 0), o[1] + V3(0, y, 0), o[2] + V3(0, y, 0), o[3] + V3(0, y, 0), Vector3.up); }
                    int whole = variant % 3; for (int i = 0; i < n; i++)
                    {
                        bool full = i == whole || i == whole + 1; int drums = full ? 5 : r.I(4); float y = 0.34f; Vector3 at = V3((i - (n - 1) / 2f) * gap, 0, 0); m.Of(Mat.Stone, Vary(c * 1.10f, r, 0.08f), 0.88f); Block(m, r, at + V3(0, y + 0.06f, 0), V3(0.40f, 0.09f, 0.40f), Quaternion.identity, 0.03f); y += 0.15f;
                        for (int k = 0; k < drums; k++) { float r0 = t * (1 - k * 0.028f), high = 0.56f; m.O = at + V3(r.Off(0.018f), y, r.Off(0.018f)); m.Q = PropMaker.Spin(r.Off(6)); m.Of(Mat.Stone, Vary(c * 1.10f, r, 0.11f), 0.88f); m.Lathe(sides, lean ? 0 : 6, 0.13f, new[] { r0 * 0.93f, 0, r0, 0.035f, r0 * 0.985f, high - 0.035f, r0 * 0.92f, high - 0.005f }); y += high; if (k == drums - 1 && !full) { m.Lathe(sides, r0 * 0.92f, high - 0.01f, 0.001f, high + r.R(0.02f, 0.12f)); } } m.O = Vector3.zero; m.Q = Quaternion.identity;
                        if (full) { m.Of(Mat.Stone, c * 1.12f, 0.88f); m.O = at; m.Lathe(sides, t * 0.88f, y - 0.01f, t * 0.95f, y + 0.05f, t * 1.42f, y + 0.18f); m.O = Vector3.zero; Block(m, r, at + V3(0, y + 0.24f, 0), V3(0.46f, 0.08f, 0.46f), Quaternion.identity, 0.03f); if (i == whole) for (int k = 0; k < 3; k++) { m.C = Vary(c * 1.05f, r, 0.10f); if (k == 2) Block(m, r, at + V3(gap * 0.18f, y + 0.72f, 0), V3(gap * 0.40f, 0.13f, 0.44f), PropMaker.Spin(3), 0.09f); else Block(m, r, at + V3(gap * (k == 0 ? 0.13f : 0.86f), y + 0.46f, 0), V3(gap * (k == 0 ? 0.40f : 0.33f), 0.15f, 0.36f), Quaternion.identity, 0.09f); } }
                        else { m.Of(Mat.Stone, Vary(c * 1.05f, r, 0.12f), 0.9f); m.In(at + V3(r.Off(0.4f), t * 0.62f, -1.15f - r.F() * 0.5f), PropMaker.Spin(r.R(-50, 50)) * PropMaker.Turn(Vector3.forward, 90), 1, () => m.Lathe(sides, lean ? 0 : 6, 0.13f, new[] { 0.001f, -0.29f, t * 0.92f, -0.28f, t, -0.24f, t, 0.24f, t * 0.92f, 0.28f, 0.001f, 0.29f })); }
                    }
                    Rubble(m, r, V3(-0.6f, 0, -1.2f), 1.2f, lean ? 4 : 10, 0.18f, c, snowy, false); break;
                }
                case "boulder":
                {
                    float h = r.R(1.5f, 2.4f), w = h * r.R(0.56f, 0.76f); m.Of(Mat.Cliff, rock, 0.9f); m.In(V3(0, h * 0.34f, 0), PropMaker.Turn(r.Around(), r.R(3, 12)), 1, () => m.Rock(Vector3.zero, V3(w, h * 0.68f, w * r.R(0.72f, 0.92f)), r, 13, lean ? 2 : 3, 0.14f, 0.86f)); for (int i = 0; i < (lean ? 1 : 3); i++) { float b = h * r.R(0.13f, 0.27f), a = r.F() * 6.28f; m.Of(Mat.Cliff, Vary(rock, r, 0.14f), 0.9f); m.Rock(V3(Mathf.Cos(a) * w * 1.12f, b * 0.35f, Mathf.Sin(a) * w * 1.08f), V3(b * 1.2f, b, b), r, 9, 1, 0.12f, 0.92f); } break;
                }
                case "outcrop":
                {
                    float h = r.R(1.7f, 3.1f); var lean1 = PropMaker.Turn(r.Around(), r.R(6, 15)); int stacks = 3; for (int s = 0; s < stacks; s++)
                    {
                        float a = s * 2.2f + r.F(), high = h * (s == 0 ? 1 : r.R(0.38f, 0.66f)), y = -0.45f, wide = h * (s == 0 ? 0.42f : 0.32f); Vector3 at = s == 0 ? Vector3.zero : V3(Mathf.Cos(a), 0, Mathf.Sin(a)) * h * 0.46f, creep = r.Around() * 0.05f; int k = 0, sides = lean ? 7 : 9; var like = Enumerable.Range(0, sides).Select(i => r.R(0.72f, 1.22f)).ToArray();
                        m.In(at, lean1, 1, () => { while (y < high) { float t = r.R(0.16f, 0.52f) * (lean ? 1.7f : 1), f = Mathf.Clamp01(y / high), q = wide * (1.12f - 0.30f * f - 0.28f * f * f * f) * (r.Is(0.3f) ? r.R(0.80f, 0.90f) : r.R(0.97f, 1.05f)); m.Of(Mat.Cliff, Vary(rock, r, 0.13f), 0.9f); Plate(m, r, creep * k + V3(r.Off(0.03f), 0, r.Off(0.03f)), q * 1.15f, q * 0.88f, y - 0.03f, y + t, sides, 0.05f, r.R(-0.03f, 0.05f), 0, like); y += t; k++; } });
                    }
                    for (int i = 0; i < (lean ? 2 : 5); i++) { float b = r.R(0.14f, 0.34f), a = r.F() * 6.28f; m.Of(Mat.Cliff, Vary(rock, r, 0.14f), 0.9f); m.Rock(V3(Mathf.Cos(a) * h * 0.66f, b * 0.3f, Mathf.Sin(a) * h * 0.60f), V3(b * 1.2f, b * 0.9f, b), r, 9, 1, 0.12f, 0.92f); } break;
                }
                default: return false;
            }
            return true;
        }
        /// <summary>Ivy that has climbed a wall.</summary>
        private static void Creeper(PropMaker m, Rng r, Func<float, Vector3> foot, float high, float wide, int n)
        {
            float moss = m.Moss; m.Moss = 0; for (int i = 0; i < n; i++) { float t = Mathf.Pow(r.F(), 0.8f), a = r.Off(wide) * (1 - t * 0.55f); Vector3 p = foot(a), o = V3(p.x, 0, p.z).normalized; m.Of(Mat.Leaf, Vary(Hue.Rgb(0x42552E), r, 0.22f), 0.55f); m.Card(p + V3(0, t * high, 0) + o * 0.03f, (o + r.Ball() * 0.35f).normalized, V3(r.Off(0.4f), -1, 0), r.R(0.32f, 0.55f), LeafCell.Ivy, o + Vector3.up * 0.4f, r.R(0.7f, 1)); } m.Moss = moss;
        }
    }
}
