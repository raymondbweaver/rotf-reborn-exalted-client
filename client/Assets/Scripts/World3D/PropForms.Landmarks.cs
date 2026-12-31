using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Places in the empty land that one walks over: two to five tiles wide, nothing higher than 0.25. They bend with the ground (Props.Model.Lies), so they are made as if it were flat.</summary>
    public static partial class PropForms
    {
        private static readonly Vector3 earth = Vector3.one * 0.5f; // Soil: half is the ground's own colour

        /// <summary>A heap of the very ground, its rim lost in it. up: height by place.</summary>
        private static void Heap(PropMaker m, Func<float, float, float> up, Vector3 c, float wx, float wz, float turn, int rows, int cols, Vector3 tone, bool snowy, float ripple = 0)
        {
            m.Of(Mat.Soil, snowy ? earth * 1.04f : tone, 0.92f, ripple); float g = m.Ground, s = m.Snow, mo = m.Moss; m.Ground = 0.92f; m.Snow = m.Moss = 0; var q = PropMaker.Spin(turn); m.In(c, q, 1, () => m.Strip(rows, cols, (i, j) => { float x = (i / (rows - 1f) * 2 - 1) * wx, z = (j / (cols - 1f) * 2 - 1) * wz; return V3(x, up(x, z), z); }, (i, j, p) => { const float e = 0.02f; return V3(-(up(p.x + e, p.z) - up(p.x - e, p.z)) / (2 * e), 1, -(up(p.x, p.z + e) - up(p.x, p.z - e)) / (2 * e)); })); m.Ground = g; m.Snow = s; m.Moss = mo;
        }
        private static float Hump(float x, float z, float wx, float wz) { float q = x * x / (wx * wx) + z * z / (wz * wz); return q >= 1 ? 0 : (1 - q) * (1 - q); }
        /// <summary>A pool's outline and its raised rim. inner: what fills it.</summary>
        private static void Basin(PropMaker m, Rng r, float wx, float wz, Action inner, bool snowy, float rim, float wide)
        {
            const int cols = 49; float a1 = r.F() * 6, a2 = r.F() * 6, a3 = r.F() * 6; float K(float a) => 1 + 0.20f * Mathf.Sin(a * 2 + a1) + 0.12f * Mathf.Sin(a * 3 + a2) + 0.05f * Mathf.Sin(a * 7 + a3); Vector3 P(float a, float q, float o, float y) { float k = K(a); return V3(Mathf.Cos(a) * (wx * k * q + o), y, Mathf.Sin(a) * (wz * k * q + o)); }
            inner(); float g = m.Ground; m.Ground = 1; m.Strip(6, cols, (i, j) => P(j * 6.28319f / (cols - 1), i / 5f, 0.006f * i, 0.022f), (i, j, p) => Vector3.up); m.Of(Mat.Soil, earth * (snowy ? 1.05f : 0.60f), snowy ? 0.92f : 0.6f); m.Ground = 0.92f;
            float High(float a, float t) => rim * Sure.Powf(Mathf.Max(0, Mathf.Sin(Mathf.PI * Sure.Powf(t, 0.62f))), 1.2f) * (0.62f + 0.38f * Mathf.Sin(a * 5 + a2) * Mathf.Sin(a * 3 + a3)) + Mathf.Lerp(0.020f, -0.03f, t); m.Strip(8, cols, (i, j) => { float a = j * 6.28319f / (cols - 1), t = i / 7f; return P(a, 1, (t - 0.12f) * wide * (0.8f + 0.35f * Mathf.Sin(a * 4 + a1)), High(a, t)); }, (i, j, p) => { float a = j * 6.28319f / (cols - 1), t = i / 7f, e = 0.05f, k = -(High(a, Mathf.Min(1, t + e)) - High(a, Mathf.Max(0, t - e))) / (2 * e * wide); return V3(Mathf.Cos(a) * k, 1, Mathf.Sin(a) * k); }); m.Ground = g;
        }
        private static void Tufts(PropMaker m, Rng r, Func<Vector3> at, int n, bool snowy)
        {
            float s = m.Snow, mo = m.Moss; m.Snow = m.Moss = 0; float sway = m.Sway, sh = m.SwayHigh; m.Sway = 0.10f; m.SwayHigh = 0.28f; for (int i = 0; i < n; i++) { Vector3 o = at(); Vector3 g = Hue.Rgb(snowy || r.Is(0.5f) ? 0x9A8654 : 0x63753A); for (int k = 0; k < 11; k++) { Vector3 d = r.Around(); float open = r.F() * 0.8f; m.Of(Mat.Blade, Vary(g, r, 0.2f) * 0.85f, 0.65f); m.Blade(o + d * 0.02f, d * open + Vector3.up, r.R(0.08f, 0.20f), 0.008f, 20 + open * 60, 2, m.C * 1.4f, 0, 0.3f); } } m.Sway = sway; m.SwayHigh = sh; m.Snow = s; m.Moss = mo;
        }
        /// <summary>A crumpled sheet lying down: canvas, a blanket. ragged: how torn its edge is.</summary>
        private static void Sheet(PropMaker m, Rng r, Vector3 at, float turn, float wx, float wz, Vector3 c, float folds, float ragged, Vector3? stripe = null)
        {
            const int n = 17, k = 13; float a = r.F() * 9, b = r.F() * 9; float Up(float x, float z) => 0.022f + folds * (0.5f + 0.5f * Mathf.Sin(x * 7 + a + Mathf.Sin(z * 4 + b) * 1.6f)) * (0.55f + 0.45f * Mathf.Sin(z * 5 + x * 3 + b)); var rag = Enumerable.Range(0, 80).Select(i => r.F() * ragged).ToArray(); m.In(at, PropMaker.Spin(turn), 1, () =>
            {
                m.Of(Mat.Cloth, c, 0.95f); for (int i = 0; i + 1 < n; i++) for (int j = 0; j + 1 < k; j++) { m.C = stripe.HasValue && (i == 1 || i == 2 || i == 4 || i == n - 3 || i == n - 4 || i == n - 6) ? stripe.Value : c; int v = m.V.Count; for (int e = 0; e < 4; e++) { int ii = i + (e >> 1), jj = j + ((e & 1) ^ (e >> 1)); float u = ii / (n - 1f) * 2 - 1, w = jj / (k - 1f) * 2 - 1; float x = u * wx * (1 - (Mathf.Abs(u) > 0.99f ? rag[jj] : 0)), z = w * wz * (1 - (Mathf.Abs(w) > 0.99f ? rag[20 + ii] : 0)); const float d = 0.02f; bool rim = Mathf.Abs(u) > 0.99f || Mathf.Abs(w) > 0.99f; float y = rim ? 0.006f : Up(x, z); m.Vert(V3(x, y, z), V3(-(Up(x + d, z) - Up(x - d, z)) / (2 * d), 1, -(Up(x, z + d) - Up(x, z - d)) / (2 * d)), x, z, 0.75f + 0.25f * Mathf.Clamp01(y / (folds + 0.02f))); } m.Quad(v, v + 1, v + 2, v + 3); }
            });
        }
        private static void Wheel(PropMaker m, Rng r, Vector3 at, Quaternion turn, float t, Vector3 dead, int gone)
        {
            m.In(at, turn, 1, () => { m.Of(Mat.Wood, dead * 1.05f, 0.9f); for (int i = 0; i < 8; i++) { float a = i * 0.7854f; Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)); if (i != gone && i != (gone + 1) % 8) { m.C = Vary(dead, r, 0.12f); m.Tube(Enumerable.Range(0, 5).Select(j => V3(Mathf.Cos(a + j * 0.19f), 0, Mathf.Sin(a + j * 0.19f)) * t).ToArray(), Thin(t * 0.09f, t * 0.09f, 5), 6); } m.C = Vary(dead * 1.08f, r, 0.12f); m.Stick(d * 0.04f, d * (i == gone ? r.R(0.35f, 0.6f) * t : t * 0.96f), 0.015f, 0.013f, 5); } m.Lathe(12, 0.001f, -0.05f, 0.055f, -0.045f, 0.065f, 0, 0.050f, 0.05f, 0.025f, 0.052f, 0.022f, 0.02f, 0.001f, 0.02f); m.Of(Mat.Metal, Hue.Rgb(0x6A4A38), 0.75f); m.Lathe(14, 0.066f, -0.012f, 0.069f, 0, 0.066f, 0.012f); });
        }

        private static bool Landmark(PropMaker m, Rng r, string kind, int variant, bool snowy)
        {
            float snow = snowy ? 0.155f : 0, moss = snowy ? 0 : 0.22f; m.Ground = 0.7f; m.Snow = snow; m.Moss = 0; Vector3 stone = Hue.Rgb(new[] { 0x8C867A, 0x7C7A76, 0x96897A }[variant % 3]), dead = Hue.Rgb(new[] { 0x6A5846, 0x5E5044, 0x776552 }[variant % 3]);
            switch (kind)
            {
                case "ruinfloor":
                {
                    m.Moss = moss; const float g = 0.52f; if (snowy) m.Snow = 0.19f; const int n = 4; float a1 = r.F() * 6; Heap(m, (x, z) => 0.030f * Mathf.Clamp01(1.6f * Hump(x, z, 2.5f, 2.3f) * 2) - 0.02f, Vector3.zero, 2.5f, 2.3f, 0, 9, 9, earth * 0.80f, snowy);
                    for (int i = -n; i <= n; i++) for (int j = -n; j <= n; j++)
                        {
                            float x = (i + (j & 1) * 0.5f) * g, z = j * g, q = Sure.Sqrtf(x * x + z * z) / 2.15f, a = Mathf.Atan2(z, x), keep = 1.08f + 0.18f * Mathf.Sin(a * 2 + a1) + 0.10f * Mathf.Sin(a * 5) - q; if (keep < 0 || r.Is(0.13f) || keep < 0.25f && r.Is(0.5f)) continue; float sink = Mathf.Lerp(0.055f, 0.012f, Mathf.Clamp01(q)) + r.Off(0.010f), tilt = 1.5f + q * 5; m.Of(Mat.Stone, Vary(stone, r, 0.20f), 0.88f); var turn = PropMaker.Turn(r.Around(), r.Off(tilt));
                            if (r.Is(0.30f)) { float cut = r.R(-0.10f, 0.10f), skew = r.Off(0.10f); for (int s = -1; s <= 1; s += 2) { m.In(V3(x, sink, z), turn * PropMaker.Turn(r.Around(), r.Off(3)), 1, () => { float e = g * 0.485f * s; Vector3 A = V3(e, 0, -g * 0.485f), B = V3(cut + skew + 0.010f * s, 0, -g * 0.485f), C2 = V3(cut - skew + 0.010f * s, 0, g * 0.485f), D = V3(e, 0, g * 0.485f); if (s > 0) m.Plank(A, B, C2, D, 0.10f, 0.014f); else m.Plank(B, A, D, C2, 0.10f, 0.014f); }); } }
                            else { float e = g * 0.488f; m.In(V3(x, sink, z), turn, 1, () => { float o() => r.Off(0.014f); m.Plank(V3(-e + o(), 0, -e + o()), V3(e + o(), 0, -e + o()), V3(e + o(), 0, e + o()), V3(-e + o(), 0, e + o()), 0.10f, 0.014f); }); }
                        }
                    // the lowest course of a wall on two sides, a column's foot, what is left of its drums
                    for (int side = 0; side < 2; side++) { float x = -1.7f; while (x < 1.4f) { float w = r.R(0.24f, 0.44f); if (r.Is(side == 0 ? 0.75f : 0.5f)) { m.Of(Mat.Stone, Vary(stone * 1.05f, r, 0.16f), 0.9f); Vector3 p = side == 0 ? V3(x + w / 2, 0.075f, 2.02f) : V3(-2.22f, 0.075f, -x - w / 2); float hy = r.R(0.055f, 0.095f); m.In(p + V3(r.Off(0.03f), hy - 0.075f, r.Off(0.03f)), PropMaker.Spin((side == 0 ? 0 : 90) + r.Off(5)), 1, () => Chip(m, r, V3(w / 2 - 0.01f, hy, 0.15f))); } x += w; } }
                    m.Of(Mat.Stone, stone * 1.12f, 0.88f); m.O = V3(1.35f, 0.03f, -1.15f); m.Lathe(18, 0.34f, 0, 0.34f, 0.05f, 0.27f, 0.07f, 0.25f, 0.10f, 0.23f, 0.17f, 0.12f, 0.19f, 0.001f, 0.16f); m.Home(); for (int i = 0; i < 9; i++) { m.Of(Mat.Stone, Vary(stone, r, 0.2f), 0.9f); Pebble(m, r, r.Around() * r.R(1.7f, 2.5f) + V3(0, 0.01f, 0), V3(1, 0.6f, 0.8f) * r.R(0.03f, 0.09f), 1); } Tufts(m, r, () => r.Around() * r.R(0.4f, 2.3f), snowy ? 5 : 13, snowy); break;
                }
                case "icesheet": case "puddle":
                {
                    bool ice = kind == "icesheet"; float wx = ice ? r.R(1.35f, 1.9f) : r.R(0.85f, 1.3f), wz = wx * r.R(0.55f, 0.75f); Basin(m, r, wx, wz, () => { m.Snow = 0; m.Of(ice ? Mat.Ice : Mat.Pool, ice ? Hue.Rgb(0x6F95B0) : Hue.Rgb(0x33291E), 0.08f); }, snowy, ice ? 0.075f : 0.035f, ice ? 0.55f : 0.34f);
                    if (ice) { for (int i = 0; i < 5; i++) { float a = r.F() * 6.28f; m.Of(Mat.Ice, Hue.Rgb(0x9FC0D4), 0.08f); m.In(V3(Mathf.Cos(a) * wx * 0.92f, 0.035f, Mathf.Sin(a) * wz * 0.92f), PropMaker.Turn(r.Around(), r.R(6, 16)), 1, () => { float s = r.R(0.10f, 0.22f); m.Plank(V3(-s, 0.02f, -s * 0.7f), V3(s * 0.8f, 0.02f, -s), V3(s, 0.02f, s * 0.5f), V3(-s * 0.5f, 0.02f, s * 0.9f), 0.045f, 0.006f); }); } }
                    else for (int i = 0; i < 7; i++) { float a = r.F() * 6.28f; m.Of(Mat.Stone, Vary(stone * 0.7f, r, 0.2f), 0.6f); Pebble(m, r, V3(Mathf.Cos(a) * wx * r.R(0.6f, 1.15f), 0.02f, Mathf.Sin(a) * wz * r.R(0.6f, 1.15f)), V3(1, 0.6f, 0.8f) * r.R(0.03f, 0.08f), 1); }
                    { float a = r.F() * 6.28f; Tufts(m, r, () => { float b = a + r.Off(1.3f); return V3(Mathf.Cos(b) * (wx + 0.2f), 0.01f, Mathf.Sin(b) * (wz + 0.2f)); }, ice ? 6 : 9, snowy || ice); } break;
                }
                case "campfire":
                {
                    m.Snow = 0; float turn = r.F() * 360; m.Of(Mat.Coal, Hue.Rgb(0x2A2622), 1); m.O = Vector3.zero; m.Strip(4, 17, (i, j) => { float a = j * 6.28319f / 16, q = i / 3f * 0.36f; return V3(Mathf.Cos(a) * q, 0.045f - 0.03f * i / 3f + 0.010f * Mathf.Sin(a * 5 + i * 2), Mathf.Sin(a) * q); }, (i, j, p) => Vector3.up); m.Of(Mat.Plain, Hue.Rgb(0x8C8782), 1); m.Strip(3, 13, (i, j) => { float a = j * 6.28319f / 12, q = i / 2f * 0.20f * (1 + 0.25f * Mathf.Sin(a * 3)); return V3(Mathf.Cos(a) * q + 0.03f, 0.056f - 0.02f * i / 2f, Mathf.Sin(a) * q); }, (i, j, p) => Vector3.up);
                    for (int i = 0; i < 6; i++) { float a = i * 1.05f + r.Off(0.2f); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)); m.Of(Mat.Bark, i % 2 == 0 ? Hue.Rgb(0x1E1A17) : Hue.Rgb(0x342A22), 1); m.Tube(new[] { d * r.R(0.02f, 0.08f) + V3(0, 0.085f, 0), d * 0.18f + V3(0, 0.07f, 0), d * r.R(0.27f, 0.36f) + V3(0, 0.045f, 0) }, new[] { 0.020f, 0.030f, 0.034f }, 7, 0.1f); }
                    m.Snow = snow; for (int i = 0; i < 11; i++) { float a = i * 6.28319f / 11 + r.Off(0.1f), b = r.R(0.062f, 0.095f); m.Of(Mat.Stone, Vary(stone * 0.85f, r, 0.22f), 0.9f); Pebble(m, r, V3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.44f + V3(0, b * 0.3f, 0), V3(b * 1.15f, b * 0.85f, b), 2); }
                    m.Q = PropMaker.Spin(turn); m.O = m.Q * V3(0.78f, 0.115f, -0.12f); m.Q = m.Q * PropMaker.Turn(V3(0.3f, 0, 1), 68); m.Snow = snow * 0.5f; m.Of(Mat.Metal, Hue.Rgb(0x3A3836), 0.6f); m.Lathe(18, 0.001f, -0.085f, 0.075f, -0.078f, 0.118f, -0.02f, 0.112f, 0.045f, 0.098f, 0.075f, 0.118f, 0.092f, 0.110f, 0.098f, 0.090f, 0.075f, 0.100f, 0.03f, 0.075f, -0.06f, 0.001f, -0.07f); m.Ring(V3(0, 0.08f, 0), V3(1, 0, 0), 0.115f, 0.006f, 14, 5, 0, 180); m.Home();
                    m.In(Vector3.zero, PropMaker.Spin(turn), 1, () => { m.Snow = snow * 0.7f; Sheet(m, r, V3(-0.25f, 0, 1.05f), 8, 0.78f, 0.36f, Hue.Rgb(0x553530), 0.040f, 0.03f, Hue.Rgb(0x7E7054)); m.Of(Mat.Cloth, Hue.Rgb(0x57503E), 0.95f); m.Tube(new[] { V3(0.62f, 0.085f, 0.74f), V3(0.64f, 0.10f, 1.05f), V3(0.60f, 0.085f, 1.38f) }, new[] { 0.085f, 0.100f, 0.088f }, 12, 0.05f); m.Of(Mat.Skin, Hue.Rgb(0x4A3220), 0.7f); foreach (float z in new[] { 0.90f, 1.22f }) m.Ring(V3(0.63f, 0.093f, z), V3(0, 0, 1), 0.101f, 0.010f, 14, 5); m.Snow = snow; m.Moss = moss; m.Of(Mat.Bark, dead, 0.95f); m.Tube(new[] { V3(-1.0f, 0.075f, -0.55f), V3(-0.98f, 0.085f, 0.0f), V3(-1.02f, 0.075f, 0.50f) }, new[] { 0.095f, 0.10f, 0.088f }, 10, 0.08f); m.Moss = 0; m.Of(Mat.Wood, Hue.Rgb(0x8A6844), 0.75f); m.Lathe(10, 0.001f, 0, 0.030f, 0, 0.034f, 0.06f, 0.027f, 0.06f, 0.024f, 0.01f, 0.001f, 0.01f); m.Of(Mat.Flesh, Hue.Rgb(0xCBBE9E), 0.75f); LongBone(m, V3(0.42f, 0.014f, -0.62f), V3(0.58f, 0.014f, -0.55f), 0.010f); LongBone(m, V3(0.50f, 0.014f, -0.74f), V3(0.60f, 0.014f, -0.62f), 0.009f); }); break;
                }
                case "wreck":
                {
                    Heap(m, (x, z) => 0.075f * Hump(x - 0.2f, z, 1.7f, 1.2f) - 0.012f, Vector3.zero, 2.0f, 1.5f, 0, 11, 11, earth * 0.9f, snowy); Vector3 canvas = Hue.Rgb(0x9A9C96); void Bar(Vector3 a, Vector3 b, float w, float h, Vector3 c) { m.Of(Mat.Wood, Vary(c, r, 0.18f), 0.88f); Vector3 d = b - a; float l = d.magnitude; m.In((a + b) / 2, PropMaker.Spin(Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg) * PropMaker.Turn(V3(0, 0, 1), Sure.Asinf(Mathf.Clamp(d.y / l, -1, 1)) * Mathf.Rad2Deg) * PropMaker.Turn(V3(1, 0, 0), r.Off(7)), 1, () => m.Box(Vector3.zero, V3(l / 2, h, w), 0.006f)); }
                    // the wagon's bed, sunk to one side: two beams, boards over them, some broken off
                    Bar(V3(-1.15f, 0.08f, -0.34f), V3(1.25f, 0.13f, -0.30f), 0.045f, 0.045f, dead * 0.85f); Bar(V3(-1.10f, 0.06f, 0.36f), V3(0.95f, 0.10f, 0.40f), 0.045f, 0.045f, dead * 0.85f); for (int i = 0; i < 11; i++) { if (i == 4 || i == 8) continue; float x = -0.95f + i * 0.175f, z1 = r.Is(0.35f) ? r.R(-0.1f, 0.25f) : 0.52f; Bar(V3(x + r.Off(0.02f), 0.165f + r.R(0, 0.012f), -0.50f), V3(x + r.Off(0.03f), 0.130f + r.R(0, 0.012f), z1), 0.078f, 0.012f, dead); }
                    Bar(V3(1.2f, 0.12f, -0.02f), V3(2.0f, 0.03f, 0.18f), 0.030f, 0.030f, dead * 0.9f); Wheel(m, r, V3(-1.55f, 0.055f, 0.75f), PropMaker.Spin(r.F() * 360) * PropMaker.Turn(V3(1, 0, 0.3f), 9), 0.40f, dead, r.I(8)); Wheel(m, r, V3(1.05f, 0.05f, -1.05f), PropMaker.Spin(r.F() * 360) * PropMaker.Turn(V3(0.4f, 0, 1), 7), 0.40f, dead, r.I(8));
                    Sheet(m, r, V3(0.55f, 0.02f, 0.95f), r.Off(25), 0.95f, 0.55f, canvas, 0.075f, 0.30f); m.Of(Mat.Wood, dead, 0.9f); for (int i = 0; i < 2; i++) m.Tube(Enumerable.Range(0, 9).Select(k => V3(0.1f + i * 0.55f + Mathf.Cos(k * 0.39f) * 0.42f, 0.035f + 0.06f * Mathf.Sin(k * 0.39f), 0.72f + Mathf.Sin(k * 0.39f) * 0.52f)).ToArray(), Thin(0.014f, 0.012f, 9), 5);
                    // crates burst flat, a keg in staves, a torn sack
                    for (int c = 0; c < 2; c++) { Vector3 at = c == 0 ? V3(-0.55f, 0, -1.15f) : V3(-2.0f, 0, -0.35f); float turn = r.F() * 90; for (int s = 0; s < 4; s++) if (s != c) m.In(at, PropMaker.Spin(turn + s * 90 + r.Off(12)), 1, () => { for (int i = 0; i < 3; i++) Bar(V3(0.20f + i * 0.115f, 0.030f, -0.17f + r.Off(0.02f)), V3(0.20f + i * 0.115f + r.Off(0.02f), 0.028f, 0.17f + r.Off(0.02f)), 0.054f, 0.010f, Hue.Rgb(0x80623F)); Bar(V3(0.14f, 0.050f, -0.11f), V3(0.48f, 0.050f, -0.11f), 0.028f, 0.009f, Hue.Rgb(0x6E5236)); }); }
                    for (int i = 0; i < 7; i++) Bar(V3(1.6f + r.Off(0.35f), 0.028f, -0.45f + r.Off(0.3f)), V3(1.6f + r.Off(0.45f), 0.030f, -0.10f + r.Off(0.3f)), 0.032f, 0.008f, Hue.Rgb(0x75563A)); m.Of(Mat.Metal, Hue.Rgb(0x6A4A38), 0.75f); m.Ring(V3(1.55f, 0.035f, -0.35f), V3(0.1f, 1, 0.05f), 0.19f, 0.010f, 20, 5); m.Ring(V3(1.85f, 0.03f, -0.10f), V3(-0.1f, 1, 0.1f), 0.17f, 0.010f, 20, 5, 0, 300);
                    m.Of(Mat.Cloth, Hue.Rgb(0x9A8560), 0.95f); m.Ball(V3(-1.45f, 0.06f, -0.75f), V3(0.20f, 0.10f, 0.15f), 2); m.Ball(V3(-1.15f, 0.05f, -0.72f), V3(0.15f, 0.08f, 0.13f), 2); m.Of(Mat.Flesh, Hue.Rgb(0xC9A95C), 0.9f); for (int i = 0; i < 16; i++) m.Ball(V3(-1.32f + r.Off(0.17f), 0.02f, -0.98f + r.Off(0.10f)), V3(0.014f, 0.010f, 0.012f), 0); break;
                }
                case "giantbones":
                {
                    Vector3 old = Hue.Rgb(new[] { 0xC9BB99, 0xB9AC8E, 0xD2C7AC }[variant % 3]); m.Snow = snow * 0.8f; Heap(m, (x, z) => 0.10f * Hump(x + 0.3f, z - 0.2f, 2.3f, 0.85f) - 0.012f, Vector3.zero, 2.6f, 1.1f, 0, 13, 9, earth, snowy); m.Of(Mat.Flesh, old, 0.78f); const int n = 15; Vector3 Spine(float t) => V3(-1.55f + t * 3.6f, 0.13f - 0.10f * t * t, 0.32f * Mathf.Sin(t * 3.4f));
                    for (int i = 0; i < n; i++) { float t = i / (n - 1f), s = Mathf.Lerp(0.085f, 0.030f, t * t); Vector3 p = Spine(t), d = (Spine(t + 0.02f) - p).normalized; m.C = Vary(old, r, 0.10f); m.In(p, PropMaker.Spin(Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg + r.Off(7)), 1, () => { m.Stick(V3(-s * 0.95f, 0, 0), V3(s * 0.95f, 0, 0), s * 0.92f, s * 0.80f, 9); m.Ring(V3(-s * 0.9f, 0, 0), Vector3.right, s * 0.72f, s * 0.24f, 10, 5); if (t < 0.85f) { m.Stick(V3(0, s * 0.4f, 0), V3(s * 0.6f, Mathf.Min(s * 1.55f, 0.115f), 0), s * 0.34f, s * 0.12f, 5); for (int k = -1; k <= 1; k += 2) m.Stick(V3(0, 0, k * s * 0.5f), V3(s * 0.4f, -s * 0.2f, k * s * 1.7f), s * 0.30f, s * 0.13f, 5); } }); }
                    for (int i = 1; i < 9; i++) for (int side = -1; side <= 1; side += 2) { if (r.Is(0.12f)) continue; float t = i / (n - 1f), big = Mathf.Sin((i + 0.6f) / 9.6f * Mathf.PI), l = 0.35f + 0.62f * big; Vector3 p = Spine(t) + V3(0.03f, 0, side * 0.05f); bool cut = r.Is(0.25f); int k = cut ? 4 : 7; m.C = Vary(old, r, 0.12f); m.Tube(Enumerable.Range(0, k).Select(j => { float f = j / 6f; return p + V3(0.24f * f * f + r.Off(0.006f), Mathf.Sin(f * 2.75f) * 0.115f * (0.6f + 0.4f * big) - f * 0.05f, side * l * (1 - Sure.Powf(1 - f, 1.6f))); }).ToArray(), Thin(0.036f, cut ? 0.026f : 0.014f, k), 7, 0.06f); }
                    // the skull, half sunk, its teeth in the ground
                    m.In(V3(-2.02f, 0.055f, 0.05f), PropMaker.Spin(-10 + r.Off(16)) * PropMaker.Turn(V3(1, 0, 0), -7), 1, () => { m.C = old; m.Ball(V3(0.10f, 0.045f, 0), V3(0.27f, 0.135f, 0.23f), 3); m.Tube(new[] { V3(0, 0.03f, 0), V3(-0.24f, 0.030f, 0), V3(-0.44f, 0.018f, 0), V3(-0.55f, 0.0f, 0) }, new[] { 0.18f, 0.145f, 0.115f, 0.060f }, 12); for (int s = -1; s <= 1; s += 2) { m.Tube(new[] { V3(0.12f, 0.08f, s * 0.17f), V3(0.30f, 0.12f, s * 0.32f), V3(0.56f, 0.10f, s * 0.40f), V3(0.80f, 0.04f, s * 0.34f) }, new[] { 0.055f, 0.045f, 0.030f, 0.004f }, 8); m.Ball(V3(-0.08f, 0.115f, s * 0.115f), V3(0.075f, 0.03f, 0.040f), 1); for (int k = 0; k < 6; k++) m.Stick(V3(-0.20f - k * 0.062f, -0.01f, s * (0.115f - k * 0.010f)), V3(-0.21f - k * 0.062f, -0.075f, s * (0.130f - k * 0.010f)), 0.015f, 0.003f, 5); } m.Snow = 0; m.C = V3(0.06f, 0.05f, 0.04f); for (int s = -1; s <= 1; s += 2) { m.Ball(V3(-0.06f, 0.085f, s * 0.135f), V3(0.062f, 0.045f, 0.036f), 1); m.Ball(V3(-0.50f, 0.055f, s * 0.035f), V3(0.035f, 0.020f, 0.016f), 1); } m.Snow = snow * 0.8f; });
                    m.C = old; LongBone(m, V3(0.55f, 0.05f, -1.05f), V3(1.20f, 0.04f, -0.86f), 0.042f); LongBone(m, V3(-0.62f, 0.04f, 1.12f), V3(-0.10f, 0.05f, 1.28f), 0.036f); Tufts(m, r, () => V3(r.Off(1.8f), 0.02f, r.Off(1.0f)), 6, true); break;
                }
                case "deadtree":
                {
                    Vector3 bark = dead * 0.85f; m.Moss = moss * 1.2f; m.Of(Mat.Bark, bark, 0.95f); var p = Enumerable.Range(0, 12).Select(i => { float t = i / 11f; return V3(-1.35f + t * 3.3f, 0.115f - 0.045f * t + 0.012f * Mathf.Sin(i * 1.7f), 0.16f * Mathf.Sin(t * 3.2f + variant)); }).ToArray(); m.Tube(p, Enumerable.Range(0, 12).Select(i => Mathf.Lerp(0.128f, 0.040f, i / 11f) * (1 + 0.05f * Mathf.Sin(i * 2.9f))).ToArray(), 14, 0.09f);
                    for (int i = 0; i < 9; i++) { float a = (i - 4) * 0.36f + r.Off(0.1f); Vector3 d = V3(-Mathf.Cos(a), 0, Mathf.Sin(a)); float l = r.R(0.35f, 0.68f); m.C = Vary(bark, r, 0.12f); m.Tube(new[] { p[0] + V3(0.18f, 0, 0) + d * 0.02f, p[0] + d * l * 0.40f + V3(0, r.R(-0.02f, 0.06f), 0), p[0] + d * l * 0.75f + V3(0, r.R(-0.06f, 0.07f), r.Off(0.06f)), p[0] + d * l + V3(0, r.R(-0.12f, 0.02f), r.Off(0.10f)) }, new[] { 0.070f, 0.046f, 0.024f, 0.006f }, 7, 0.1f); }
                    Heap(m, (x, z) => 0.10f * Hump(x, z, 0.5f, 0.62f) - 0.015f, p[0] + V3(-0.16f, -p[0].y, 0), 0.55f, 0.68f, 0, 8, 8, earth * 0.62f, false); m.Moss = 0;
                    for (int i = 0; i < 9; i++) { int k = 3 + i; Vector3 o = p[Mathf.Min(11, k)]; float side = i % 2 * 2 - 1, l = Mathf.Lerp(0.95f, 0.35f, i / 8f) * r.R(0.8f, 1.15f); Vector3 d = V3(r.R(0.45f, 0.9f), 0, side).normalized, e = o + d * l; e.y = r.R(0.03f, 0.20f); Vector3 mid = Vector3.Lerp(o, e, 0.5f); mid.y = r.R(0.08f, 0.20f); float t = Mathf.Lerp(0.048f, 0.022f, i / 8f); m.C = Vary(bark, r, 0.12f); m.Tube(new[] { o, mid, e }, new[] { t, t * 0.65f, t * 0.22f }, 7, 0.08f); for (int j = 0; j < 4; j++) { Vector3 z = Vector3.Lerp(mid, e, j * 0.27f), w = z + (d + V3(r.Off(0.9f), 0, r.Off(0.9f))) * l * r.R(0.20f, 0.36f); w.y = r.R(0.02f, 0.24f); m.Tube(new[] { z, Vector3.Lerp(z, w, 0.5f) + r.Ball() * 0.02f, w }, new[] { t * 0.40f, t * 0.26f, 0.004f }, 4); } }
                    if (!snowy) for (int i = 0; i < 7; i++) { Vector3 o = p[1 + r.I(7)]; m.Of(Mat.Flesh, Vary(Hue.Rgb(0xB48A5C), r, 0.15f), 0.6f); m.Ball(o + V3(r.Off(0.1f), 0.01f, -0.105f), V3(0.055f, 0.013f, 0.048f), 2); } Tufts(m, r, () => p[r.I(11)] + V3(0, -0.09f, r.Is(0.5f) ? 0.16f : -0.16f), 7, snowy); break;
                }
                case "ledge":
                {
                    m.Moss = moss * 0.8f; Vector3 rock = Hue.Rgb(new[] { 0x857C70, 0x75736E, 0x8F7F6A }[variant % 3]); float turn = r.F() * 360, x = 0, y = -0.06f; for (int i = 0; i < 4; i++) { float w = new[] { 1.95f, 1.50f, 1.02f, 0.55f }[i], top = new[] { 0.045f, 0.105f, 0.165f, 0.215f }[i]; m.Of(Mat.Cliff, Vary(rock, r, 0.13f), 0.9f); m.In(Vector3.zero, PropMaker.Spin(turn), 1, () => { float b1 = r.F() * 6, b2 = r.F() * 6; Plate(m, r, V3(x, 0, r.Off(0.10f)), w, w * 0.66f, y, top, 26, 0.034f, 0.02f, 0, Enumerable.Range(0, 26).Select(k => { float a = k * 6.28319f / 26; return 1 + 0.15f * Mathf.Sin(a * 2 + b1) + 0.10f * Mathf.Sin(a * 3 + b2) + 0.05f * Mathf.Sin(a * 7 + b1); }).ToArray()); }); y = top - 0.04f; x += 0.20f; }
                    for (int i = 0; i < 12; i++) { float a = r.F() * 6.28f, b = r.R(0.025f, 0.10f); m.Of(Mat.Stone, Vary(rock, r, 0.2f), 0.9f); Vector3 d = PropMaker.Spin(turn) * V3(Mathf.Cos(a) * 2.05f, b * 0.2f, Mathf.Sin(a) * 1.45f); Pebble(m, r, d, V3(b, b * 0.6f, b * 0.8f), b > 0.06f ? 2 : 1); } Tufts(m, r, () => { float a = r.F() * 6.28f; return PropMaker.Spin(turn) * V3(Mathf.Cos(a) * 1.85f, 0.02f, Mathf.Sin(a) * 1.25f); }, 8, snowy); break;
                }
                case "drift": // two or three rounded backs beside each other, of the ground's own stuff
                {
                    float l = r.R(3.6f, 4.8f); Dune(m, r, Vector3.zero, l, 1.25f, r.R(0.22f, 0.28f), 0); Dune(m, r, V3(l * 0.24f, 0, 1.15f), l * 0.62f, 0.85f, r.R(0.13f, 0.18f), 8 + r.Off(8)); if (r.Is(0.6f)) Dune(m, r, V3(-l * 0.30f, 0, -1.0f), l * 0.45f, 0.65f, r.R(0.09f, 0.13f), r.Off(10)); Tufts(m, r, () => V3(r.Off(l * 0.4f), 0.01f, r.R(0.5f, 0.9f)), 4, true); break;
                }
                default: return false;
            }
            return true;
        }
        /// <summary>A block with a corner struck off.</summary>
        private static void Chip(PropMaker m, Rng r, Vector3 half) { m.Box(Vector3.zero, half, 0.022f); }
    }
}
