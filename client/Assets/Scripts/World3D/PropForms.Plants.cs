using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Trees, bushes, flowers and whatever else grows. Heights are in tiles; a tree stays under 2.3 high and 1.6 wide.</summary>
    public static partial class PropForms
    {
        private static Vector3 V3(float x, float y, float z) => new Vector3(x, y, z);
        private static Vector3 Vary(Vector3 c, Rng r, float a) => c * (1 + r.Off(a));
        private static readonly Vector3 barkBrown = Hue.Rgb(0x57402B), leafGreen = Hue.Rgb(0x4B6B2A);

        /// <summary>Splits a plant's sprite into its wood, its leaves, its fruit or blossoms, and how much snow lies on it.</summary>
        private static void Split(PropSpec s, out Vector3 wood, out Vector3[] leaves, out Vector3[] fruit, out float snow)
        {
            var k = s.Ink; wood = k.Mean(d => d.V < 0.35f && Mathf.Abs(d.U - 0.5f) < 0.32f && PropInk.Brown(d), k.Mean(PropInk.Brown, barkBrown)); if (Hue.Lum(wood) < 0.07f) wood = Vector3.Lerp(wood, barkBrown, 0.25f);
            var all = k.Dots.Where(d => d.V > 0.2f && !PropInk.Brown(d)).ToArray(); if (all.Length < k.Dots.Length * 0.12f) all = k.Dots.Where(d => d.V > 0.25f).ToArray(); if (all.Length == 0) all = k.Dots; if (all.Length == 0) { leaves = new[] { leafGreen }; fruit = new Vector3[0]; snow = 0; return; }
            var tinted = all.Where(d => !PropInk.White(d)).ToArray(); float white = 1 - tinted.Length / (float)all.Length; bool rosy = tinted.Length > 0 && tinted.Average(d => d.H.x > 290 || d.H.x < 12 ? 1f : 0) > 0.6f; snow = 0; if (white > 0.08f && tinted.Length > 0 && !rosy) { snow = Mathf.Min(0.60f, 0.15f + white * 0.8f); all = tinted; }
            float main = all.GroupBy(d => (int)d.H.x / 24).OrderByDescending(g => g.Count()).First().Average(d => d.H.x); var odd = all.Where(d => d.H.y > 0.45f && d.H.z > 0.45f && Hue.Apart(d.H.x, main) > 48).ToArray(); fruit = odd.Length > 0 && odd.Length < all.Length * 0.4f ? odd.Select(d => d.C).Distinct().ToArray() : new Vector3[0];
            var rest = fruit.Length > 0 ? all.Except(odd).ToArray() : all; leaves = rest.Select(d => Hue.Leafy(d.C)).ToArray(); if (leaves.Length == 0) leaves = new[] { leafGreen };
        }

        /// <summary>A bent path from a to b, for trunks and limbs.</summary>
        private static Vector3[] Bow(Vector3 a, Vector3 b, Vector3 bend, int n) { var p = new Vector3[n]; for (int i = 0; i < n; i++) { float t = i / (n - 1f); p[i] = Vector3.Lerp(a, b, t) + bend * Mathf.Sin(t * Mathf.PI); } return p; }
        private static float[] Thin(float from, float to, int n, float flare = 0) { var r = new float[n]; for (int i = 0; i < n; i++) { float t = i / (n - 1f); r[i] = Mathf.Lerp(from, to, t) * (1 + flare * Sure.Powf(1 - t, 6)); } return r; }

        private static void Roots(PropMaker m, Rng r, float thick, int n, float reach) { float a0 = r.F() * 6; for (int i = 0; i < n; i++) { float a = a0 + i * 6.283f / n + r.Off(0.3f); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)); float l = reach * r.R(0.7f, 1.2f); m.Tube(new[] { d * thick * 0.3f + Vector3.up * thick * 1.5f, d * (thick * 0.9f) + Vector3.up * thick * 0.55f, d * (thick + l * 0.5f) + Vector3.up * thick * 0.1f, d * (thick + l) - Vector3.up * 0.03f }, new[] { thick * 0.55f, thick * 0.50f, thick * 0.28f, thick * 0.10f }, 6); } }

        /// <summary>A cloud of leaf cards round a point, lit as one soft body. crown, spread: the whole tree's, for the dark inside.</summary>
        private static void Puff(PropMaker m, Rng r, Vector3 at, Vector3 size, int cards, float card, LeafCell cell, Vector3[] colors, Vector3 crown, Vector3 spread, Vector3 hue, float under = 0.4f)
        {
            float a0 = r.F() * 6; for (int i = 0; i < cards; i++)
            {
                float y = 1 - 2 * (i + 0.5f) / cards; if (y < -0.35f && r.Is(1 - under)) continue; float q = Sure.Sqrtf(1 - y * y), a = a0 + i * 2.39996f + r.Off(0.35f); Vector3 d = V3(Mathf.Cos(a) * q, y, Mathf.Sin(a) * q), p = at + Vector3.Scale(d, size) * r.R(0.72f, 1.06f);
                Vector3 o = V3((p.x - crown.x) / spread.x, (p.y - crown.y) / spread.y, (p.z - crown.z) / spread.z); float deep = Mathf.Clamp01((o.magnitude - 0.35f) / 0.6f), ao = Mathf.Lerp(0.42f, 1, deep) * (0.80f + 0.20f * d.y);
                Vector3 c = r.Of(colors); m.C = Vector3.Scale(Vary(c, r, 0.13f), hue) * Mathf.Lerp(0.82f, 1.14f, Mathf.Clamp01(0.5f + 0.5f * o.y)); Vector3 n = (d + r.Ball() * 0.65f + Vector3.up * 0.25f).normalized, up = (Vector3.Cross(r.Ball(), n) + Vector3.down * 0.1f).normalized;
                m.Card(p, n, up, card * r.R(0.8f, 1.2f), cell, d * 0.55f + o.normalized * 0.65f + Vector3.up * 0.15f, ao);
            }
        }
        private static void Litter(PropMaker m, Rng r, int n, float reach, float size, LeafCell cell, Vector3[] colors) // what has fallen
        {
            float sway = m.Sway; m.Sway = 0; for (int i = 0; i < n; i++) { Vector3 p = r.Around() * reach * Sure.Sqrtf(r.R(0.05f, 1)); p.y = 0.012f + i * 0.0004f; m.C = Vary(r.Of(colors), r, 0.15f) * 0.9f; m.Card(p, (Vector3.up + r.Ball() * 0.25f).normalized, r.Around(), size * r.R(0.7f, 1.2f), cell, Vector3.up, 1, 0); } m.Sway = sway;
        }

        private static void Broad(PropMaker m, PropSpec s) => Tree(m, s, s.Form == PropForm.Blossom);
        private static void Tree(PropMaker m, PropSpec s, bool blossom)
        {
            var r = s.R; Split(s, out var wood, out var leaves, out var fruit, out float snow); float w = Mathf.Clamp(s.Wide * 1.28f, 0.85f, 1.55f), h = Mathf.Clamp(Mathf.Max(s.High * 1.50f, w * 1.2f), 1.1f, 2.15f); if (s.Has("small sapling")) h *= 0.85f; int age = s.Variant % 5; if (s.Snowy && !blossom) snow = Mathf.Max(snow, 0.34f); snow = Mathf.Min(snow, 0.45f); if (age == 1) { w *= 0.86f; h = Mathf.Min(2.25f, h * 1.08f); } else if (age == 2) { w = Mathf.Min(1.6f, w * 1.10f); h *= 0.90f; } else if (age == 3) { w *= 0.80f; h *= 0.80f; } bool jungle = s.Has("jungle thicket"), huge = s.Has("landscaped prayer");
            if (blossom) { leaves = s.Ink.Dots.Where(d => d.V > 0.25f && !PropInk.Brown(d) && d.H.z > 0.5f).Select(d => Vector3.Lerp(d.C, Hue.From(338, 0.30f, 0.98f), 0.35f)).DefaultIfEmpty(Hue.Rgb(0xF7C6D6)).ToArray(); fruit = new Vector3[0]; snow = 0; }
            wood = Vector3.Lerp(wood, barkBrown, 0.45f); float thick = w * (huge ? 0.100f : age == 2 ? 0.092f : age == 3 ? 0.060f : 0.078f) * r.R(0.9f, 1.15f), fork = h * r.R(0.30f, 0.38f); Vector3 lean = r.Around() * h * (age == 4 ? r.R(0.10f, 0.15f) : r.R(0.01f, 0.06f)), top = lean + Vector3.up * fork, crown = lean + Vector3.up * h * (blossom ? 0.665f : 0.62f), spread = V3(w * (blossom ? 0.5f : 0.58f), h * (blossom ? 0.345f : 0.37f), w * (blossom ? 0.5f : 0.58f));
            m.SwayFrom = 0.25f; m.SwayHigh = h; m.Sway = 0.30f; m.Snow = snow * 0.6f; m.Of(Mat.Bark, wood, 0.9f); m.Tube(Bow(V3(0, -0.05f, 0), top, V3(r.Off(0.05f), 0, r.Off(0.05f)), 6), Thin(thick * 1.15f, thick * 0.60f, 6, 0.75f), 10, 0.10f); Roots(m, r, thick * 1.1f, 6, 0.30f);
            int limbs = 7; float turn = r.F() * 6, heavy = r.F() * 6; int gap = blossom ? -1 : 1 + r.I(limbs); var puffs = new List<Vector3>(); puffs.Add(crown + V3(r.Off(0.06f), h * 0.20f, r.Off(0.06f)));
            for (int i = 0; i < limbs; i++) { float a = turn + i * 6.283f / limbs + r.Off(0.36f), out1 = (blossom ? r.R(0.50f, 0.66f) : r.R(0.42f, 0.74f)) * (1 + (blossom ? 0 : 0.24f * Mathf.Cos(a - heavy))); if (i + 1 == gap) out1 *= 0.45f; puffs.Add(crown + V3(Mathf.Cos(a) * spread.x * out1, r.R(-0.62f, 0.26f) * spread.y, Mathf.Sin(a) * spread.z * out1)); }
            for (int i = 0; i < 3; i++) { float a = turn + 0.6f + i * 2.094f; puffs.Add(crown + V3(Mathf.Cos(a) * spread.x * 0.36f, spread.y * r.R(0.30f, 0.48f), Mathf.Sin(a) * spread.z * 0.36f)); }
            int bodies = puffs.Count; if (!blossom) for (int i = 0; i < 7; i++) { float a = turn + 0.4f + i * 0.898f + r.Off(0.3f), q = r.R(0.72f, 0.98f) * (1 + 0.15f * Mathf.Cos(a - heavy)); puffs.Add(crown + V3(Mathf.Cos(a) * spread.x * q, spread.y * r.R(-0.75f, 0.55f), Mathf.Sin(a) * spread.z * q)); } // sprays at the ends of long boughs
            for (int i = 0; i < puffs.Count; i++) { m.Of(Mat.Bark, wood, 0.9f); Vector3 from = top - Vector3.up * fork * r.R(0, 0.22f), to = puffs[i]; m.Tube(Bow(from, to, V3(0, -0.04f, 0) + r.Ball() * 0.03f, 4), Thin(thick * (i == 0 ? 0.62f : 0.50f), 0.008f, 4), 5); for (int j = 0; j < 2; j++) { Vector3 b = Vector3.Lerp(from, to, r.R(0.45f, 0.8f)); m.Tube(new[] { b, to + Vector3.Scale(r.Ball(), spread) * 0.30f }, new[] { thick * 0.20f, 0.004f }, 3); } }
            if (age == 2 || age == 4) for (int i = 0; i < 2 + age / 2; i++) { float a = r.F() * 6.28f; m.Snow = snow * 0.6f; m.Of(Mat.Bark, Vector3.Lerp(wood, Hue.Rgb(0x8A8074), 0.35f), 0.95f); Fork(m, r, Vector3.Lerp(Vector3.up * fork * 0.55f, top, r.F()), V3(Mathf.Cos(a), 0.45f, Mathf.Sin(a)).normalized, w * 0.20f, thick * 0.26f, 2, 0.6f, null); } // dead boughs
            m.Snow = snow; var cell = blossom ? LeafCell.Blossom : s.Has("maple japanese malogia") ? LeafCell.Maple : s.Variant % 2 == 0 ? LeafCell.Broad : LeafCell.Small; if (s.Has("candy")) cell = LeafCell.Blossom; m.Of(Mat.Leaf, leaves[0], 0.55f);
            for (int i = 0; i < puffs.Count; i++) { m.Of(Mat.Leaf, leaves[0], 0.55f); Vector3 hue = Vector3.one + V3(r.Off(0.06f), r.Off(0.03f), r.Off(0.05f)); float some = blossom ? r.R(0.85f, 1.12f) : i >= bodies ? r.R(0.38f, 0.60f) : r.R(0.62f, 1.15f); Puff(m, r, puffs[i], V3(w * 0.220f * r.R(0.85f, 1.2f), h * 0.115f, w * 0.220f) * some, blossom ? 80 : (int)(64 * some), w * 0.170f, cell, leaves, crown, spread, hue); if (snow > 0 && i < bodies) Pillow(m, puffs[i] + V3(-w * 0.08f, h * 0.090f, r.Off(0.03f)), puffs[i] + V3(w * 0.08f, h * 0.085f, r.Off(0.05f)), w * 0.075f * some, 0.050f); }
            if (jungle) { m.Of(Mat.Leaf, leaves[0], 0.6f); for (int i = 0; i < 9; i++) { Vector3 p = crown + Vector3.Scale(r.Around(), spread) * r.R(0.5f, 0.95f) + Vector3.down * spread.y * 0.3f; m.C = Vary(r.Of(leaves), r, 0.15f) * 0.9f; m.Frond(p, Vector3.down + r.Around() * 0.15f, r.R(0.25f, 0.5f), 0.10f, 0, 3, LeafCell.Fern, 0.1f, 0.8f, 0.3f); } }
            if (fruit.Length > 0) { m.Snow = 0; for (int i = 0; i < 16; i++) { Vector3 q = puffs[1 + r.I(puffs.Count - 1)], d = r.Ball(); d.y = Mathf.Abs(d.y) * 0.9f - 0.35f; m.Of(Mat.Flesh, Vary(Vector3.Lerp(r.Of(fruit), Vector3.one * 0.3f, 0.08f), r, 0.1f), 0.32f); m.Ball(q + Vector3.Scale(d.normalized, V3(w * 0.25f, h * 0.15f, w * 0.25f)), Vector3.one * w * 0.030f, 1); } }
            if (s.Id == "GOR Tree") { m.Snow = 0; m.Sway = 0; m.Of(Mat.Plain, V3(0.02f, 0.015f, 0.01f), 1); m.Ball(V3(0, fork * 0.45f, -thick * 1.15f), V3(thick * 0.55f, thick * 0.95f, thick * 0.3f), 2); }
            m.Of(Mat.Leaf, leaves[0], 0.7f); m.Snow = 0; if (blossom || Hue.Hsv(leaves[0]).x < 60 || s.Variant == 0) Litter(m, r, blossom ? 26 : 9, w * 0.55f, blossom ? 0.055f : 0.07f, LeafCell.Single, leaves);
        }

        /// <summary>Japanese pines and maples: bent trunks that carry flat clouds.</summary>
        private static void Pads(PropMaker m, PropSpec s)
        {
            var r = s.R; Split(s, out var wood, out var leaves, out _, out float snow); float w = Mathf.Clamp(s.Wide * 1.2f, 0.8f, 1.55f), h = Mathf.Clamp(s.High * 1.45f, 0.9f, 1.95f), thick = w * 0.055f; bool red = Hue.Hsv(leaves[0]).x > 180 || Hue.Hsv(leaves[0]).x < 50; m.SwayFrom = 0.2f; m.SwayHigh = h; m.Sway = 0.25f;
            Vector3 lean = r.Around() * w * 0.16f; var trunk = new Vector3[8]; for (int i = 0; i < 8; i++) { float t = i / 7f; trunk[i] = V3(0, -0.04f + h * 0.80f * t, 0) + lean * Mathf.Sin(t * 5.2f) * (0.4f + 0.6f * t); } m.Of(Mat.Bark, wood, 0.9f); m.Tube(trunk, Thin(thick, thick * 0.35f, 8, 0.7f), 8, 0.12f); Roots(m, r, thick, 5, thick * 2.4f);
            int n = 6; float a0 = r.F() * 6; for (int i = 0; i < n; i++)
            {
                float t = i / (n - 1f), a = a0 + i * 2.4f, reach = w * 0.5f * Mathf.Lerp(0.62f, 0.10f, t); Vector3 from = trunk[Mathf.Min(7, 3 + i * 4 / (n - 1))], at = from + V3(Mathf.Cos(a) * reach, h * Mathf.Lerp(0.10f, 0.20f, t), Mathf.Sin(a) * reach); if (at.y > h * 0.95f) at.y = h * 0.95f; Vector3 size = V3(w * r.R(0.25f, 0.31f), h * 0.075f, w * r.R(0.25f, 0.31f)); m.Snow = 0; m.Of(Mat.Bark, wood, 0.9f);
                m.Tube(Bow(from, at - Vector3.up * size.y * 0.5f, r.Ball() * 0.05f, 4), Thin(thick * 0.5f, 0.008f, 4), 5); for (int j = 0; j < 4; j++) m.Stick(Vector3.Lerp(from, at, 0.7f), at + Vector3.Scale(r.Around(), size) * 0.8f, thick * 0.15f, 0.004f, 3);
                m.Snow = snow; m.Of(Mat.Leaf, leaves[0], 0.55f); Puff(m, r, at, size, 110, w * 0.135f, red ? LeafCell.Maple : s.Has("malogia") ? LeafCell.Small : LeafCell.Tuft, leaves, at, size * 1.05f, Vector3.one * r.R(0.92f, 1.08f), 0.25f);
            }
            if (red) { m.Of(Mat.Leaf, leaves[0], 0.7f); Litter(m, r, 16, w * 0.5f, 0.06f, LeafCell.Single, leaves); }
        }

        private static void Branch(PropMaker m, PropSpec s) // a bough of blossoms that hangs over the path
        {
            var r = s.R; var pink = s.Ink.Dots.Where(d => d.H.z > 0.6f).Select(d => Vector3.Lerp(d.C, Hue.Rgb(0xF9C9DA), 0.3f)).DefaultIfEmpty(Hue.Rgb(0xF7C6D6)).ToArray(); float w = Mathf.Clamp(s.Wide * 1.15f, 0.5f, 1.5f), y = 0.75f; m.Ground = 1; m.Sway = 0.35f; m.SwayHigh = 1; Vector3 a = V3(-w / 2, y, r.Off(0.1f)), b = V3(w / 2, y + 0.12f, r.Off(0.1f)); m.Of(Mat.Bark, Hue.Rgb(0x4A332C), 0.9f); m.Tube(Bow(a, b, V3(0, 0.10f, 0), 7), Thin(0.028f, 0.008f, 7), 6, 0.1f);
            for (int i = 0; i < 6; i++) { Vector3 p = Vector3.Lerp(a, b, (i + 0.6f) / 6.4f) + Vector3.up * 0.09f, q = p + r.Ball() * 0.20f; m.Of(Mat.Bark, Hue.Rgb(0x4A332C), 0.9f); m.Stick(p, q, 0.011f, 0.004f, 4); m.Of(Mat.Leaf, pink[0], 0.55f); Puff(m, r, q, V3(0.17f, 0.12f, 0.17f), 30, 0.17f, LeafCell.Blossom, pink, q, V3(0.2f, 0.16f, 0.2f), Vector3.one); }
        }

        /// <summary>Snow that lies along a bough or on a stone: a soft lens of it from a to b, wide and thick in the middle.</summary>
        private static void Pillow(PropMaker m, Vector3 a, Vector3 b, float wide, float thick, float sway = 0)
        {
            m.Of(Mat.Snow, snowWhite, 0.9f); float keep = m.Snow, moss = m.Moss; m.Snow = m.Moss = 0; Vector3 d = b - a, side = Vector3.Cross(Vector3.up, d); side = side.sqrMagnitude < 1e-8f ? Vector3.right : side.normalized; Vector3 up = Vector3.Cross(d.normalized, side); m.Strip(5, 5, (i, j) => { float t = i / 4f, q = j / 2f - 1, w = wide * Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.06f, 0.94f)); return a + d * t + side * q * w + up * (thick * (1 - q * q) * Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.08f, 0.92f)) - 0.004f * Mathf.Abs(q)); }, (i, j, p) => up + side * (j / 2f - 1) * 0.9f + d.normalized * (i / 2f - 1) * 0.5f); m.Snow = keep; m.Moss = moss;
        }

        /// <summary>Firs of five ages: full grown, tall and slim, old and ragged with dead boughs below, young, bent by the wind. In snow every bough carries some.</summary>
        private static void Fir(PropMaker m, PropSpec s)
        {
            if (s.Form == PropForm.DeadFir && (s.Variant % 5 == 1 || s.Variant % 5 == 3)) { m.At(new Vector3(s.Variant % 5 == 1 ? 0.30f : -0.27f, 0, 0.16f), PropMaker.Spin(70), s.Variant % 5 == 1 ? 0.42f : 0.62f); OneFir(m, s, true); m.Home(); } OneFir(m, s); // a young one at its side
        }
        private static void OneFir(PropMaker m, PropSpec s, bool young = false)
        {
            var r = s.R; Split(s, out var wood, out var leaves, out var fruit, out float snow); bool dead = s.Form == PropForm.DeadFir, xmas = s.Form == PropForm.XmasTree; if (xmas) { leaves = s.Ink.Dots.Where(d => d.H.x > 80 && d.H.x < 190 && d.H.y > 0.25f).Select(d => Hue.Leafy(d.C)).DefaultIfEmpty(leafGreen).ToArray(); snow = 0; } int age = xmas ? 0 : s.Variant % 5; if (s.Snowy && !xmas) snow = Mathf.Max(snow, 0.30f); snow = Mathf.Min(snow, 0.42f);
            float w = Mathf.Clamp(s.Wide * 1.18f, 0.55f, 1.45f), h = Mathf.Clamp(Mathf.Max(s.High * 1.62f, w * 1.5f), 1.0f, 2.25f); if (age == 1) { w *= 0.80f; h = Mathf.Min(2.3f, h * 1.08f); } else if (age == 3) { w *= 0.78f; h *= 0.70f; } else if (age == 2) h *= 0.96f; float live = dead ? new[] { 0.95f, 0.70f, 0.12f, 0.90f, 0.35f }[age] : 0; if (dead) { h *= new[] { 1.12f, 0.86f, 0.98f, 0.80f, 1.0f }[age]; w *= new[] { 0.95f, 1.18f, 1.0f, 1.1f, 1.08f }[age]; } float thick = h * (age == 2 ? 0.036f : age == 3 ? 0.024f : 0.030f);
            wood = Vector3.Lerp(wood, dead ? Hue.Rgb(0x5C4C40) : Hue.Rgb(0x54402F), dead ? 0.62f : 0.5f); leaves = leaves.Select(c => { var q = Hue.Hsv(c); return PropInk.Brown(new PropInk.Dot { H = q }) ? Hue.Rgb(0x3A4A2C) : Hue.From(Mathf.Lerp(q.x, 118, 0.30f), q.y * 0.82f, q.z * 0.74f); }).ToArray(); if (s.Ink.Share(d => PropInk.Brown(d)) > 0.35f && !dead) leaves = new[] { Hue.Rgb(0x35482C), Hue.Rgb(0x43542F), Hue.Rgb(0x3B4B35) };
            Vector3 lean = xmas ? Vector3.zero : r.Around() * h * (age == 4 ? r.R(0.08f, 0.12f) : age == 2 ? r.R(0.04f, 0.07f) : r.R(0, 0.025f)), wind = lean.sqrMagnitude > 1e-6f ? lean.normalized : Vector3.right; float whole = dead && age == 2 ? 0.80f : 1; Vector3 Axis(float t) => Vector3.up * h * t + lean * t * t; m.SwayFrom = 0.2f; m.SwayHigh = h; m.Sway = 0.22f; m.Snow = dead ? snow * 0.5f : 0; m.Of(Mat.Bark, wood, 0.95f); var trunk = new Vector3[9]; for (int i = 0; i < 9; i++) trunk[i] = i == 0 ? V3(0, -0.05f, 0) : Axis(i / 8f * 0.97f * whole) + r.Ball() * 0.006f; m.Tube(trunk, Thin(thick, whole < 1 ? thick * 0.35f : 0.006f, 9, 0.7f), 9, 0.09f); Roots(m, r, thick, 5, thick * 2.6f); if (whole < 1) for (int i = 0; i < 5; i++) m.Prism(Axis(whole * 0.96f), Vector3.up + r.Ball() * 0.35f, r.R(0.05f, 0.12f), 0.010f, 4, r, 0.8f); // the top was struck off
            int rows = young ? 8 : dead ? 12 : Mathf.RoundToInt(h * (age == 3 ? 8.5f : 7.0f)); float low = xmas ? 0.10f : dead ? 0.13f : age == 1 ? 0.20f : age == 3 ? 0.07f : 0.13f, a0 = r.F() * 6;
            for (int i = 0; i < rows; i++)
            {
                float t = (i + r.R(0, 0.35f)) / rows, y = Mathf.Lerp(low, 0.95f, t); if (y > whole) break; float len = w * 0.58f * Sure.Powf(1 - t, age == 1 ? 0.70f : 0.82f) + 0.05f; int n = Mathf.Max(4, Mathf.RoundToInt(Mathf.Lerp(dead ? 7 : 9, 5, t))); bool bare = dead || age == 2 && t < 0.24f;
                for (int k = 0; k < n; k++)
                {
                    float a = a0 + i * 1.9f + k * 6.283f / n + r.Off(0.22f), l = len * r.R(0.72f, 1.15f); if (age == 4) l *= 1 + 0.35f * Vector3.Dot(V3(Mathf.Cos(a), 0, Mathf.Sin(a)), wind); if (age == 2 && r.Is(0.16f)) continue; if (dead && r.Is(0.14f)) continue; Vector3 flat = V3(Mathf.Cos(a), 0, Mathf.Sin(a)), d = (flat + Vector3.up * Mathf.Lerp(0.02f, 0.85f, t * t)).normalized, p = Axis(y) + Vector3.up * r.Off(0.025f), across = V3(-flat.z, 0, flat.x);
                    Vector3 e = p + d * l * 0.94f + Vector3.down * l * Mathf.Lerp(0.34f, 0.10f, t); Vector3 bow = Vector3.up * l * 0.10f; float tk = thick * 0.36f * (1.12f - t);
                    if (bare)
                    {
                        float cut = r.Is(0.25f) ? r.R(0.45f, 0.7f) : 1; Vector3 e1 = Vector3.Lerp(p, e, cut); m.Snow = snow * 0.5f; m.Of(Mat.Bark, Vary(wood * 1.08f, r, 0.16f), 0.95f); var path = Bow(p, e1, bow, 5); m.Tube(path, Thin(tk, cut < 1 ? tk * 0.5f : 0.003f, 5), 5); int twigs = young ? 1 : cut < 1 ? 2 : 6; for (int j = 0; j < twigs; j++) { float q = r.R(0.25f, 0.97f); Vector3 b = path[Mathf.Min(4, (int)(q * 5))], z = (d * 0.7f + across * (j % 2 * 2 - 1) * r.R(0.4f, 0.9f) + Vector3.down * r.R(0.1f, 0.6f)).normalized * l * r.R(0.18f, 0.36f) * (1.2f - q * 0.5f); m.Stick(b, b + z, tk * 0.32f, 0.0018f, 3); if (r.Is(0.5f)) m.Stick(b + z * 0.5f, b + z * 0.5f + (z.normalized + r.Ball() * 0.8f) * l * 0.10f, tk * 0.18f, 0.0015f, 3); }
                        if (r.Is(dead ? live * (1.1f - 0.5f * t) : 0.15f)) { m.Snow = snow * 0.8f; m.Of(Mat.Leaf, Vary(r.Is(dead ? 0.75f - 0.65f * live : 0.55f) ? Hue.Rgb(0x5A4428) : Hue.Rgb(0x43522F), r, 0.2f), 0.7f); m.Frond(Vector3.Lerp(p, e1, 0.10f), d + Vector3.down * 0.05f, l * r.R(0.62f, 0.95f) * cut, l * 0.62f, 40, 3, LeafCell.Needles, 0.35f, 0.7f, 0.12f); } if (snow > 0 && l > 0.15f && r.Is(0.75f)) { float q0 = r.R(0.1f, 0.35f), q1 = Mathf.Min(1, q0 + r.R(0.25f, 0.55f)); Vector3 u = path[Mathf.RoundToInt(q0 * 4)], v = path[Mathf.RoundToInt(q1 * 4)]; if (u != v) Pillow(m, u + Vector3.up * tk, v + Vector3.up * tk * 0.6f, 0.014f + tk * 1.3f, 0.018f + tk); } continue;
                    }
                    if (l > 0.13f) { m.Snow = 0; m.Of(Mat.Bark, wood * 0.9f, 0.95f); m.Tube(Bow(p, Vector3.Lerp(p, e, 0.72f), bow * 0.7f, 3), Thin(tk, 0.003f, 3), 4); }
                    m.Snow = snow * r.R(0.55f, 1.15f); Vector3 green = Vary(r.Of(leaves), r, 0.16f) * Mathf.Lerp(0.80f, 1.12f, t); if (r.Is(0.06f)) green = Vector3.Lerp(green, Hue.Rgb(0x6A5A2C), 0.6f); m.Of(Mat.Leaf, green, 0.6f); float droop = Mathf.Lerp(46, 18, t); m.Frond(p + d * l * 0.04f, d + Vector3.up * 0.10f, l, l * r.R(0.62f, 0.78f), droop, 4, LeafCell.Needles, 0.34f, 0.32f, 0.14f, 0.75f);
                    if (l > 0.15f) for (int side = -1; side <= 1; side += 2) { m.C = green * r.R(0.82f, 1.05f); Vector3 q = p + d * l * r.R(0.28f, 0.46f) + bow * 0.5f; m.Frond(q, d * 0.8f + across * side * 0.62f + Vector3.down * 0.16f, l * r.R(0.48f, 0.62f), l * 0.42f, droop + 12, 3, LeafCell.Needles, 0.40f, 0.5f, 0.16f, 0.8f); }
                    if (l > 0.2f && r.Is(0.55f)) { m.C = green * 0.62f; m.Snow = 0; m.Frond(p + d * l * 0.35f, d + Vector3.down * 0.75f, l * 0.45f, l * 0.40f, 30, 2, LeafCell.Needles, 0.3f, 0.35f, 0.14f); } // what hangs below, in its shade
                    if (snow > 0 && l > 0.16f && r.Is(0.62f)) { Vector3 u = p + d * l * r.R(0.25f, 0.4f) + bow + Vector3.up * 0.012f, v = p + d * l * r.R(0.72f, 0.88f) + Vector3.up * (0.030f - l * 0.17f); Pillow(m, u, v, l * r.R(0.11f, 0.18f), 0.022f + l * 0.05f); }
                }
            }
            if (!dead) { m.Snow = snow; m.Of(Mat.Leaf, r.Of(leaves), 0.6f); for (int k = 0; k < 4; k++) m.Frond(Axis(0.89f), V3(Mathf.Cos(k * 1.57f), 3.0f, Mathf.Sin(k * 1.57f)), h * 0.115f, 0.085f, 8, 2, LeafCell.Needles, 0.2f, 0.9f); if (snow > 0) Pillow(m, Axis(0.965f) - V3(0.025f, 0.01f, 0), Axis(0.965f) + V3(0.025f, 0, 0), 0.022f, 0.03f); if (!xmas && age != 3) for (int i = 0; i < 5; i++) { float t = r.R(0.70f, 0.90f), a = r.F() * 6.28f; Vector3 p = Axis(t) + V3(Mathf.Cos(a), 0, Mathf.Sin(a)) * w * 0.40f * (1 - t); m.Snow = 0; m.Of(Mat.Bark, Hue.Rgb(0x7A5434), 0.8f); m.Ball(p + V3(0, -0.035f, 0), V3(0.014f, 0.036f, 0.014f), 1); } } // cones
            m.Snow = 0; if (!xmas && snow == 0) Litter(m, r, 16, w * 0.55f, 0.075f, LeafCell.Needles, new[] { Hue.Rgb(0x6B4A2A), Hue.Rgb(0x7A5A34), Hue.Rgb(0x55422A) }); if (xmas) Dress(m, s, w, h);
        }
        private static void Dress(PropMaker m, PropSpec s, float w, float h) // lights along a spiral, balls, a star, presents below
        {
            var r = s.R; var bright = s.Ink.Dots.Where(d => d.H.z > 0.6f && !(d.H.x > 80 && d.H.x < 190)).Select(d => d.C).Distinct().DefaultIfEmpty(Hue.Rgb(0xFFE9A0)).ToArray(); m.Snow = 0; const int n = 66;
            for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n, y = Mathf.Lerp(h * 0.16f, h * 0.90f, t), q = w * 0.50f * Sure.Powf(1 - t, 0.85f) + 0.03f, a = i * 0.83f; m.Of(Mat.Bulb, Hue.Vivid(r.Of(bright), 0.45f), 0.3f, 2.2f); m.Ball(V3(Mathf.Cos(a) * q, y - q * 0.28f, Mathf.Sin(a) * q), 0.014f, 1); }
            var balls = bright.Where(c => Hue.Hsv(c).y > 0.5f).DefaultIfEmpty(Hue.Rgb(0xC22A2A)).ToArray(); for (int i = 0; i < 18; i++) { float t = (i + 0.3f) / 18, y = Mathf.Lerp(h * 0.18f, h * 0.80f, t), q = w * 0.50f * Sure.Powf(1 - t, 0.85f), a = i * 2.4f; m.Of(Mat.Metal, balls[i % balls.Length], 0.18f); m.Ball(V3(Mathf.Cos(a) * q, y - q * 0.34f, Mathf.Sin(a) * q), 0.034f, 2); }
            m.Of(Mat.Bulb, Hue.Rgb(0xFFD75A), 0.3f, 1.8f); m.Slab(PropMaker.Star(5, 0.10f, 0.045f, h * 1.0f), 0.05f, 0.02f);
            for (int i = 0; i < 4; i++) { float a = 3.9f + i * 0.55f; m.At(Mathf.Cos(a) * w * 0.40f, 0, Mathf.Sin(a) * w * 0.40f, r.R(0, 90)); Parcel(m, r, 0.15f * r.R(0.8f, 1.1f), 0.12f * r.R(0.8f, 1.2f), balls[i % balls.Length], i % 2 == 0 ? Hue.Rgb(0xF3E7C8) : Hue.Rgb(0xD9A53A)); } m.Home();
        }

        private static void Palm(PropMaker m, PropSpec s)
        {
            var r = s.R; Split(s, out var wood, out var leaves, out var fruit, out _); float h = Mathf.Clamp(s.High * 1.75f, 1.3f, 2.15f), w = Mathf.Clamp(s.Wide * 1.15f, 0.9f, 1.55f); bool feather = s.Has("flamefeather sp"); if (feather) wood = Vector3.Lerp(s.Ink.Dark, barkBrown, 0.3f); m.SwayFrom = 0; m.SwayHigh = h; m.Sway = 0.45f;
            Vector3 top = r.Around() * h * r.R(0.10f, 0.20f); top.y = h * 0.86f; const int n = 22; var p = Bow(V3(0, -0.04f, 0), top, -V3(top.x, 0, top.z) * 0.35f, n); var q = new float[n]; for (int i = 0; i < n; i++) q[i] = Mathf.Lerp(0.062f, 0.036f, i / (n - 1f)) * (i % 2 == 0 ? 1.12f : 0.94f) * (i == 0 ? 1.3f : 1); if (wood.x < wood.z || Hue.Lum(wood) < 0.2f && !feather) wood = Hue.Rgb(0x7A6146); m.Of(Mat.Bark, Vector3.Lerp(wood, Hue.Rgb(0x8A7458), 0.35f), 0.95f); m.Tube(p, q, 9);
            Vector3 head = p[n - 1]; m.Of(Mat.Bark, Hue.Rgb(0x6B5533), 0.95f); m.Ball(head, V3(0.055f, 0.07f, 0.055f), 1); m.Of(Mat.Leaf, leaves[0], 0.42f); int fronds = 15; float a0 = r.F() * 6;
            for (int i = 0; i < fronds; i++) { float a = a0 + i * 2.39996f, t = i / (float)fronds; m.C = Vary(r.Of(leaves), r, 0.12f) * Mathf.Lerp(0.85f, 1.15f, t); if (i < 2 && !feather) m.C = Vector3.Lerp(m.C, Hue.Rgb(0x8A7038), 0.7f); m.Frond(head + Vector3.up * 0.03f, V3(Mathf.Cos(a), Mathf.Lerp(0.15f, 1.5f, t), Mathf.Sin(a)), w * r.R(0.54f, 0.64f), w * 0.30f, Mathf.Lerp(80, 105, t), 7, LeafCell.Palm, 0.32f, 0.55f, 0.35f, 0.75f); }
            if (!feather) { m.Of(Mat.Bark, fruit.Length > 0 ? Vector3.Lerp(fruit[0], Hue.Rgb(0x5A4028), 0.45f) : Hue.Rgb(0x5E452B), 0.6f); for (int i = 0; i < 4; i++) { float a = i * 1.6f + a0; m.Ball(head + V3(Mathf.Cos(a) * 0.07f, -0.05f, Mathf.Sin(a) * 0.07f), V3(0.045f, 0.052f, 0.045f), 2); } }
        }

        /// <summary>Bare limbs that fork until they are twigs.</summary>
        private static void Fork(PropMaker m, Rng r, Vector3 p, Vector3 d, float len, float thick, int left, float wild, List<Vector3> ends)
        {
            Vector3 e = p + d * len, bend = Vector3.Cross(d, r.Ball()) * len * 0.12f; int parts = left > 2 ? 5 : 3; float end = thick * (left == 0 ? 0.25f : 0.66f); m.Tube(Bow(p, e, bend, parts), Thin(thick, end, parts), thick > 0.035f ? 8 : thick > 0.014f ? 5 : 3, thick > 0.03f ? 0.10f : 0); if (left == 0) { ends?.Add(e); return; }
            int n = left > 3 ? 3 : r.Is(0.35f) ? 3 : 2; float a0 = r.F() * 6; Vector3 u = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.right : Vector3.up).normalized, w = Vector3.Cross(d, u);
            for (int i = 0; i < n; i++) { float a = a0 + i * 6.283f / n + r.Off(0.4f), o = wild * r.R(0.75f, 1.25f); Vector3 q = (d + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * o + Vector3.up * 0.10f).normalized; Fork(m, r, e, q, len * r.R(0.62f, 0.86f), end * r.R(0.72f, 0.92f), left - 1, wild, ends); }
            if (left > 1 && r.Is(0.7f)) Fork(m, r, Vector3.Lerp(p, e, r.R(0.4f, 0.75f)) + bend * 0.8f, (d + (u * r.Off(1) + w * r.Off(1)) * 1.2f).normalized, len * 0.5f, thick * 0.34f, Math.Min(1, left - 1), wild, ends);
        }
        private static void Bare(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide * 1.2f, 0.5f, 1.5f), h = Mathf.Clamp(s.High * 1.55f, 0.9f, 2.1f), snow = k.Share(PropInk.White); bool ice = s.Has("ice"); Vector3 wood = k.Mean(PropInk.Brown, k.Mean(d => !PropInk.White(d), k.Main)); if (!ice && Hue.Lum(wood) < 0.10f) wood = Vector3.Lerp(wood, Hue.Rgb(0x3A322C), 0.6f); m.SwayFrom = 0.3f; m.SwayHigh = h; m.Sway = 0.16f; m.Snow = snow > 0.05f && !ice ? 0.30f + snow * 0.5f : s.Snowy && !ice ? 0.35f : 0; if (!ice) wood = Vector3.Lerp(wood, Hue.Rgb(0x5E5044), 0.45f);
            m.Of(ice ? Mat.Crystal : Mat.Bark, wood, ice ? 0.12f : 0.92f); var ends = new List<Vector3>(); float thick = w * 0.075f; Vector3 up = V3(r.Off(0.10f), 1, r.Off(0.10f)).normalized; m.Tube(Bow(V3(0, -0.05f, 0), up * h * 0.30f, V3(r.Off(0.03f), 0, r.Off(0.03f)), 5), Thin(thick * 1.1f, thick * 0.85f, 5, 0.8f), 9, 0.14f); Roots(m, r, thick, 5, thick * 2.6f);
            int limbs = s.Has("narrow") ? 2 : 4; float a0 = r.F() * 6, wide = s.Has("narrow") ? 0.35f : Mathf.Clamp(w / h, 0.5f, 1.0f); for (int i = 0; i < limbs; i++) { float a = a0 + i * 6.283f / limbs; Fork(m, r, up * h * r.R(0.22f, 0.30f), V3(Mathf.Cos(a) * wide, r.R(0.8f, 1.3f), Mathf.Sin(a) * wide).normalized, h * 0.27f, thick * 0.60f, 4, 0.55f, ends); }
            var leaf = k.Pick(d => d.H.x > 50 && d.H.x < 170 && d.H.y > 0.3f && d.V > 0.4f); if (leaf.Length > 0 && !s.Has("lights gb candy choco cm")) { m.Snow = 0; m.Of(Mat.Leaf, leaf[0], 0.6f); for (int i = 0; i < ends.Count; i += 4) { m.C = Hue.Leafy(Vary(r.Of(leaf), r, 0.15f)); m.Card(ends[i], (Vector3.up + r.Ball()).normalized, r.Ball(), 0.16f, LeafCell.Broad, Vector3.up + r.Ball() * 0.5f); } }
            var spark = k.Pick(d => d.H.z > 0.55f && !PropInk.White(d) && (d.H.y > 0.5f || d.H.x > 35 && d.H.x < 65)); if (spark.Length > 0 && s.Has("lights gb choco cm death")) { m.Snow = 0; for (int i = 0; i < ends.Count && i < 110; i += 2) { m.Of(Mat.Bulb, Hue.Vivid(r.Of(spark), 0.4f), 0.3f, s.Has("death") ? 0.4f : 2.4f); m.Ball(ends[i], 0.015f, 1); } }
        }
        private static void Trunk(PropMaker m, PropSpec s) // a mighty trunk whose crown is elsewhere
        {
            var r = s.R; float h = Mathf.Clamp(s.High * 1.3f, 0.8f, 2.0f), t = Mathf.Clamp(s.Wide * 0.17f, 0.12f, 0.24f); m.Of(Mat.Bark, s.Ink.Middle, 0.95f); m.Tube(Bow(V3(0, -0.05f, 0), V3(0, h * 0.55f, 0), V3(r.Off(0.05f), 0, r.Off(0.05f)), 7), Thin(t * 1.1f, t * 0.8f, 7, 0.6f), 12, 0.12f); Roots(m, r, t, 7, t * 1.5f); float a0 = r.F() * 6; for (int i = 0; i < 5; i++) { float a = a0 + i * 1.257f; Fork(m, r, V3(0, h * r.R(0.44f, 0.54f), 0), V3(Mathf.Cos(a), r.R(0.7f, 1.2f), Mathf.Sin(a)).normalized, h * 0.34f, t * 0.55f, 4, 0.5f, null); }
        }

        private static void Bush(PropMaker m, PropSpec s)
        {
            var r = s.R; Split(s, out var wood, out var leaves, out var fruit, out float snow); bool clipped = s.Id == "Hanami Grass" || s.Has("temple"), tall = s.Has("tall berries earthy"); float w = Mathf.Clamp(s.Wide * 1.18f, 0.45f, 1.25f), h = Mathf.Clamp(s.High * 1.15f, 0.34f, tall ? 1.3f : 0.95f); if (s.Snowy) snow = Mathf.Max(snow, 0.36f); snow = Mathf.Min(snow, 0.45f); if (!clipped) { float sz = new[] { 1f, 0.82f, 1.12f, 0.92f, 0.72f }[s.Variant % 5]; w *= sz; h *= new[] { 1f, 1.05f, 0.82f, 0.95f, 0.80f }[s.Variant % 5]; } m.SwayFrom = 0.05f; m.SwayHigh = h; m.Sway = clipped ? 0.06f : 0.20f; m.Ground = 0.42f;
            m.Of(Mat.Bark, wood, 0.95f); for (int i = 0; i < 9; i++) { Vector3 e = V3(r.Off(0.34f) * w, h * r.R(0.40f, 0.72f), r.Off(0.34f) * w); m.Tube(Bow(V3(r.Off(0.05f), -0.02f, r.Off(0.05f)), e, V3(e.x, 0, e.z) * 0.25f, 4), Thin(0.018f, 0.004f, 4), 4); }
            m.Snow = snow; m.Of(Mat.Leaf, leaves[0], 0.55f); Vector3 mid = V3(0, h * 0.52f, 0), spread = V3(w / 2, h * 0.50f, w / 2); var cell = clipped ? LeafCell.Small : s.Variant % 3 == 0 ? LeafCell.Round : s.Variant % 3 == 1 ? LeafCell.Broad : LeafCell.Small;
            if (clipped) Puff(m, r, mid, V3(w * 0.45f, h * 0.46f, w * 0.45f), 330, w * 0.20f, cell, leaves, mid, spread, Vector3.one, 0.5f);
            else { int n = 7; float a0 = r.F() * 6, heavy = r.F() * 6; Puff(m, r, mid + V3(r.Off(0.06f) * w, h * 0.04f, r.Off(0.06f) * w), V3(w * 0.24f, h * 0.30f, w * 0.24f), 74, w * 0.23f, cell, leaves, mid, spread, Vector3.one); for (int i = 0; i < n; i++) { float a = a0 + i * 6.283f / n + r.Off(0.35f), out1 = w * r.R(0.20f, 0.40f) * (1 + 0.28f * Mathf.Cos(a - heavy)), some = r.R(0.55f, 1.18f); Vector3 p = V3(Mathf.Cos(a) * out1, h * r.R(0.16f, 0.66f), Mathf.Sin(a) * out1); Puff(m, r, p, V3(w * 0.22f, h * 0.24f, w * 0.22f) * some, (int)(46 * some), w * 0.21f, cell, leaves, mid, spread, Vector3.one * r.R(0.93f, 1.08f)); }
                for (int i = 0; i < 9; i++) { Vector3 d = (r.Around() * r.R(0.3f, 0.9f) + Vector3.up).normalized, o = mid + V3(r.Off(0.25f) * w, h * 0.15f, r.Off(0.25f) * w), e = o + d * h * r.R(0.22f, 0.42f); m.Of(Mat.Bark, wood, 0.95f); m.Stick(o, e, 0.006f, 0.002f, 3); m.Of(Mat.Leaf, Vary(r.Of(leaves), r, 0.12f), 0.55f); for (int k = 0; k < 4; k++) m.Card(Vector3.Lerp(o, e, 0.45f + k * 0.18f) + r.Ball() * 0.02f, (r.Ball() + Vector3.up * 0.5f).normalized, d, w * 0.15f, cell, d + Vector3.up * 0.4f, 1); } // shoots that outgrew the rest
                for (int i = 0; i < 12; i++) { Vector3 d = r.Ball(); d.y = Mathf.Abs(d.y); m.C = Vary(r.Of(leaves), r, 0.12f) * 1.1f; m.Frond(mid + Vector3.Scale(d, spread) * 0.65f, d + Vector3.up * 0.5f, 0.20f * w / 0.7f, 0.12f, 40, 2, cell == LeafCell.Round ? LeafCell.Small : LeafCell.Broad, 0.1f, 0.8f); } }
            if (snow > 0) for (int i = 0; i < 5; i++) { float a = i * 1.257f + 0.4f, q = i == 0 ? 0 : 0.24f; Vector3 o = mid + V3(Mathf.Cos(a) * w * q, h * (i == 0 ? 0.47f : 0.36f), Mathf.Sin(a) * w * q); Pillow(m, o - V3(w * 0.12f, 0, r.Off(0.04f)), o + V3(w * 0.12f, 0, r.Off(0.04f)), w * 0.10f, 0.040f); }
            if (fruit.Length > 0) { m.Snow = 0; bool rose = s.Has("bella woods"); for (int i = 0; i < 22; i++) { Vector3 d = r.Ball(); d.y = Mathf.Abs(d.y); Vector3 p = mid + Vector3.Scale(d, spread) * 0.98f; if (rose) { m.Of(Mat.Leaf, Vary(r.Of(fruit), r, 0.08f), 0.6f); m.Card(p, d, r.Ball(), 0.11f, LeafCell.Petals, d); } else { m.Of(Mat.Flesh, r.Of(fruit), 0.3f); m.Ball(p, 0.017f, 1); } } }
        }
        private static void Twigs(PropMaker m, PropSpec s) // a dead bush
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide * 1.15f, 0.4f, 1.1f), h = Mathf.Clamp(s.High * 1.05f, 0.3f, 0.95f); Vector3 wood = k.Mean(PropInk.Brown, k.Middle); if (Hue.Lum(wood) < 0.14f) wood = Vector3.Lerp(wood, Hue.Rgb(0x5B4732), 0.55f); m.Snow = k.Share(PropInk.White) > 0.08f || s.Snowy ? 0.42f : 0; wood = Vector3.Lerp(wood, Hue.Rgb(0x54463A), 0.4f); m.SwayHigh = h; m.Sway = 0.18f; m.Of(Mat.Bark, wood, 0.92f); var ends = new List<Vector3>();
            int n = 7; float a0 = r.F() * 6; for (int i = 0; i < n; i++) { float a = a0 + i * 6.283f / n + r.Off(0.3f), o = i == 0 ? 0.1f : r.R(0.4f, 0.9f) * w / h; Fork(m, r, V3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.03f - Vector3.up * 0.02f, V3(Mathf.Cos(a) * o, 1, Mathf.Sin(a) * o).normalized, h * 0.34f, 0.017f, 3, 0.6f, ends); }
            var leaf = k.Pick(d => d.H.x > 45 && d.H.x < 170 && d.H.y > 0.4f && d.H.z > 0.2f); m.Snow = 0; if (leaf.Length > 0 && !s.Has("lights")) for (int i = 0; i < ends.Count; i += 7) { m.Of(Mat.Leaf, Vector3.Lerp(Hue.Leafy(r.Of(leaf)), Hue.Rgb(0x7D6A2E), 0.4f), 0.7f); m.Card(ends[i], r.Ball() + Vector3.up, r.Ball(), 0.08f, LeafCell.Single, Vector3.up); }
            var spark = k.Pick(d => d.H.z > 0.6f && !PropInk.White(d) && (d.H.y > 0.45f || d.H.x > 30 && d.H.x < 65)); if (spark.Length > 0 && s.Has("lights gb")) for (int i = 0; i < ends.Count && i < 90; i += 2) { m.Of(Mat.Bulb, Hue.Vivid(r.Of(spark), 0.4f), 0.3f, 2.4f); m.Ball(ends[i], 0.013f, 1); } else if (s.Has("death")) for (int i = 0; i < ends.Count; i += 5) { m.Of(Mat.Flesh, k.Strong, 0.3f); m.Ball(ends[i], 0.018f, 1); }
        }

        private static void Tuft(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide, 0.3f, 1.0f), h = Mathf.Clamp(s.High * 1.05f, 0.16f, 0.65f); var c = k.Dots.Select(d => Hue.Leafy(d.C)).ToArray(); if (c.Length == 0) return; m.SwayHigh = h; m.Sway = 0.08f; m.Ground = 0.6f; int clumps = Mathf.Clamp(Mathf.RoundToInt(w * 6), 2, 6);
            for (int j = 0; j < clumps; j++) { Vector3 o = r.Around() * w * 0.40f * Sure.Sqrtf(r.F()); float big = r.R(0.65f, 1.1f); for (int i = 0; i < 26; i++) { m.Of(Mat.Blade, Vary(r.Of(c), r, 0.18f) * 0.85f, 0.6f); Vector3 d = r.Around(); float open = r.R(0.05f, 0.75f); m.Blade(o + d * 0.045f * r.F(), d * open + Vector3.up, h * big * r.R(0.6f, 1.1f), 0.022f, open * 85, 4, Vector3.Lerp(m.C * 1.45f, Hue.Rgb(0xC9C27A), 0.12f), 0, 0.30f); } }
        }
        private static void Weed(PropMaker m, PropSpec s) // broad ribbons that wave as under water
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide, 0.3f, 0.9f), h = Mathf.Clamp(s.High * 1.3f, 0.5f, 1.3f); var c = k.Dots.Where(d => d.H.y > 0.15f).Select(d => d.C).DefaultIfEmpty(k.Main).ToArray(); m.SwayHigh = h; m.Sway = 0.5f; for (int i = 0; i < 24; i++) { m.Of(Mat.Blade, Vary(r.Of(c), r, 0.15f) * 0.9f, 0.35f); Vector3 d = r.Around(); m.Blade(d * w * 0.16f * r.F(), d * r.R(0.05f, 0.45f) + Vector3.up, h * r.R(0.5f, 1.05f), r.R(0.05f, 0.09f), r.R(-25, 45), 7, m.C * 1.4f, 0.45f, 0.5f); }
        }

        private static void Stem(PropMaker m, Rng r, Vector3 foot, Vector3 top, Vector3 green, float thick = 0.010f) { m.Of(Mat.Flesh, green, 0.6f); m.Tube(Bow(foot, top, r.Around() * 0.03f, 5), Thin(thick, thick * 0.7f, 5), 5); }
        private static void Head(PropMaker m, Rng r, Vector3 at, Vector3 look, float size, int petals, Vector3 c, Vector3 heart, float cup, float heartSize = 0.24f, int rings = 1) // a blossom with petals of its own
        {
            look = look.normalized; Vector3 u = Vector3.Cross(look, Mathf.Abs(look.y) > 0.9f ? Vector3.right : Vector3.up).normalized, w = Vector3.Cross(look, u); m.Of(Mat.Blade, c, 0.5f);
            for (int q = 0; q < rings; q++) for (int i = 0; i < petals; i++) { float a = (i + q * 0.5f) * 6.283f / petals; Vector3 d = u * Mathf.Cos(a) + w * Mathf.Sin(a); m.C = Vary(c, r, 0.08f) * (0.9f + 0.1f * q); m.Blade(at + d * size * heartSize * 0.6f, d + look * (cup + q * 0.35f), size * (1 - q * 0.22f), size * 5.2f / petals, cup * 30 - 8, 3, Vector3.Lerp(c, Vector3.one, 0.18f), 0.55f, 0.05f, 0.75f); }
            if (heartSize > 0) { m.Of(Mat.Flesh, heart, 0.85f); m.At(at + look * size * 0.05f, PropMaker.Turn(Vector3.Cross(Vector3.up, look) + Vector3.right * 1e-4f, Sure.Acosf(Mathf.Clamp(look.y, -1, 1)) * Mathf.Rad2Deg)); m.Ball(Vector3.zero, V3(heartSize, heartSize * 0.5f, heartSize) * size, 2); m.Home(); }
        }
        private static void Flower(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide * 1.1f, 0.3f, 1.0f), h = Mathf.Clamp(s.High * 1.05f, 0.28f, 1.1f); bool Leafy(PropInk.Dot d) => d.H.x > 65 && d.H.x < 185 && d.H.y > 0.2f; Vector3 green = Hue.Leafy(k.Mean(Leafy, Hue.Rgb(0x4C7A2C))); m.SwayHigh = h; m.Sway = 0.16f;
            var bloom = k.Dots.Where(d => !Leafy(d) && !(PropInk.Brown(d) && d.V < 0.5f)).GroupBy(d => d.C).OrderByDescending(g => g.Count()).Select(g => g.Key).ToArray(); if (bloom.Length == 0) bloom = new[] { Hue.Rgb(0xE8D35A) }; Vector3 petal = bloom[0], heart = bloom.Length > 1 ? bloom.FirstOrDefault(c => Hue.Apart(Hue.Hsv(c).x, Hue.Hsv(petal).x) > 20) : Vector3.zero; if (heart == Vector3.zero) heart = Hue.Rgb(0xE0B030);
            if (s.Id == "SN Sf" || s.Id.EndsWith(" Sf") || s.Has("happy")) // sunflowers, turned up to the light
            {
                h = Mathf.Max(h, 0.85f); int n = s.Has("happy") ? 1 : 1 + s.Variant % 2; Vector3 ray = Hue.Hsv(k.Strong).z > 0.5f ? Hue.Vivid(k.Strong, 0.8f) : Hue.Rgb(0x8A7A3A), seed = s.Has("happy") ? k.At(0.5f, 0.72f) : Hue.Rgb(0x4A2C14); for (int i = 0; i < n; i++) { Vector3 top = V3(r.Off(0.15f) + (i - (n - 1) / 2f) * 0.3f, h * r.R(0.8f, 1), r.Off(0.1f)); Stem(m, r, V3(top.x * 0.5f, 0, top.z * 0.5f), top, green, 0.020f); for (int j = 0; j < 5; j++) { m.Of(Mat.Leaf, Vary(green, r, 0.1f), 0.6f); Vector3 a = r.Around(0.5f); m.Frond(Vector3.Lerp(V3(top.x * 0.5f, 0, 0), top, 0.2f + j * 0.13f), a, 0.22f, 0.16f, 70, 3, LeafCell.Single, 0.2f, 0.8f); } Head(m, r, top, V3(r.Off(0.3f), 0.9f, -0.7f), 0.17f, 16, ray, seed, 0.12f, 0.52f, 2); } return;
            }
            bool pot = s.Id.StartsWith("Bella Plant"), big = k.High >= 13; int stems = pot ? 1 : big ? 5 : s.Has("jungle") || s.Id.Contains("Fl Br") ? 12 : 6; if (pot) { m.Of(Mat.Stone, k.At(0.5f, 0.02f), 0.7f); m.Lathe(20, 0.12f, 0, 0.15f, 0.10f, 0.19f, 0.15f, 0.20f, 0.19f, 0.16f, 0.19f, 0.14f, 0.15f, 0, 0.15f); }
            for (int i = 0; i < stems; i++)
            {
                Vector3 foot = pot ? V3(0, 0.14f, 0) : r.Around() * w * 0.20f * r.F(), top = pot ? V3(0, h, 0) : foot * 1.9f + V3(r.Off(0.10f), h * r.R(0.55f, 1.0f), r.Off(0.10f)); Vector3 c = bloom[Mathf.Min(bloom.Length - 1, r.I(Mathf.Min(3, bloom.Length)))]; if (s.Id != "SN Fl" && !s.Id.EndsWith(" Fl") && r.Is(0.6f)) c = petal; if (Hue.Lum(c) < 0.06f) c = Vector3.Lerp(c, petal, 0.5f); Stem(m, r, foot, top, green * 0.9f, big || pot ? 0.014f : 0.008f);
                for (int j = 0; j < 4; j++) { m.Of(Mat.Blade, Vary(green, r, 0.12f), 0.5f); Vector3 a = r.Around(1.1f); m.Blade(Vector3.Lerp(foot, top, r.R(0, 0.4f)), a, h * r.R(0.3f, 0.5f), 0.05f, 75, 4, green * 1.3f, 0.45f, 0.2f); }
                Head(m, r, top, V3(r.Off(0.5f), 1, r.Off(0.5f) - 0.25f), pot ? 0.24f : big ? 0.13f : r.R(0.070f, 0.10f), i % 2 == 0 ? 6 : 8, c, heart, pot ? 0.8f : r.R(0.25f, 0.7f), 0.24f, pot || big ? 3 : 1);
            }
        }
        private static void Fern(PropMaker m, PropSpec s)
        {
            var r = s.R; Split(s, out _, out var leaves, out _, out _); float w = Mathf.Clamp(s.Wide * 1.1f, 0.5f, 1.3f), h = Mathf.Clamp(s.High * 1.1f, 0.35f, 0.9f); m.SwayHigh = h; m.Sway = 0.12f; m.Ground = 0.6f;
            if (s.Has("succulent")) { for (int i = 0; i < 38; i++) { float t = i / 38f, a = i * 2.39996f; m.Of(Mat.Flesh, Vary(r.Of(leaves), r, 0.12f) * Mathf.Lerp(0.85f, 1.15f, t), 0.42f); m.Blade(V3(0, 0.01f, 0), V3(Mathf.Cos(a), Mathf.Lerp(0.30f, 2.4f, t), Mathf.Sin(a)), w * Mathf.Lerp(0.52f, 0.42f, t), 0.075f, Mathf.Lerp(-22, 12, t), 5, Vector3.Lerp(m.C, Hue.Rgb(0x9FAF5A), 0.4f), 0.32f, 0.04f, 0.35f); } return; }
            m.Of(Mat.Leaf, leaves[0], 0.5f); bool broad = s.Variant % 2 == 1 && s.Has("jungle thicket"); int n = broad ? 11 : 17; for (int i = 0; i < n; i++) { float t = i / (float)n, a = i * 2.39996f; m.C = Vary(r.Of(leaves), r, 0.14f) * Mathf.Lerp(0.85f, 1.15f, t); m.Frond(V3(0, 0.02f, 0), V3(Mathf.Cos(a), Mathf.Lerp(0.6f, 2.6f, t), Mathf.Sin(a)), Mathf.Max(w * 0.58f, h) * r.R(0.85f, 1.05f), broad ? 0.26f : 0.24f, Mathf.Lerp(95, 60, t), 6, broad ? LeafCell.Jungle : LeafCell.Fern, 0.22f, 0.4f, 0.25f, broad ? 1 : 0.9f); }
        }
        private static void Pine(PropMaker m, PropSpec s) // pineapple: the fruit in its rosette
        {
            var r = s.R; var k = s.Ink; Vector3 fruit = k.At(0.5f, 0.12f), green = Hue.Leafy(k.Mean(d => d.V > 0.5f, leafGreen)); m.SwayHigh = 1; m.Sway = 0.10f; float h = 0.36f; m.Of(Mat.Flesh, fruit, 0.6f); m.Lathe(18, 0.06f, 0, 0.125f, h * 0.25f, 0.13f, h * 0.55f, 0.09f, h * 0.92f, 0.03f, h); for (int row = 0; row < 8; row++) for (int i = 0; i < 12; i++) { float t = (row + 0.5f) / 8, a = (i + row * 0.5f) * 0.5236f, q = Mathf.Lerp(0.05f, 0.132f, Mathf.Sin(Mathf.PI * (0.12f + t * 0.78f))); m.C = Vary(fruit, r, 0.15f); m.Ball(V3(Mathf.Cos(a) * q, t * h, Mathf.Sin(a) * q), V3(0.024f, 0.020f, 0.024f), 1); }
            for (int i = 0; i < 26; i++) { float t = i / 26f, a = i * 2.39996f; m.Of(Mat.Blade, Vary(green, r, 0.14f), 0.45f); m.Blade(V3(0, h * 0.95f, 0), V3(Mathf.Cos(a), Mathf.Lerp(0.7f, 4, t), Mathf.Sin(a)), Mathf.Lerp(0.42f, 0.32f, t), 0.05f, Mathf.Lerp(70, 25, t), 5, green * 1.35f, 0.25f, 0.2f); }
        }

        private static void Limb(PropMaker m, Rng r, Vector3[] p, float thick, Vector3 c) // a cactus arm: ribs, a round head, rows of spines
        {
            const int ribs = 11, around = ribs * 4; Vector3 side = Vector3.zero; float along = 0; int first = m.V.Count, n = p.Length + 4; var q = new Vector3[n]; var w = new float[n]; for (int i = 0; i < p.Length; i++) { q[i] = p[i]; w[i] = thick; } Vector3 up = (p[p.Length - 1] - p[p.Length - 2]).normalized; for (int i = 1; i <= 4; i++) { float a = i / 4f * 1.5f; q[p.Length - 1 + i] = p[p.Length - 1] + up * Mathf.Sin(a) * thick * 1.05f; w[p.Length - 1 + i] = thick * Mathf.Cos(a); } m.Of(Mat.Flesh, c, 0.55f);
            for (int i = 0; i < n; i++)
            {
                Vector3 t = (q[Math.Min(n - 1, i + 1)] - q[Math.Max(0, i - 1)]).normalized; side = i == 0 ? Vector3.Cross(t, Mathf.Abs(t.y) > 0.9f ? Vector3.right : Vector3.up).normalized : (side - t * Vector3.Dot(side, t)).normalized; Vector3 over = Vector3.Cross(t, side); if (i > 0) along += (q[i] - q[i - 1]).magnitude;
                for (int j = 0; j <= around; j++) { float a = j * 6.28319f / around, rib = 0.5f + 0.5f * Mathf.Cos(a * ribs), g = 0.84f + 0.16f * rib, lean = 0.8f * Mathf.Sin(a * ribs); Vector3 d = side * Mathf.Cos(a) + over * Mathf.Sin(a), e = over * Mathf.Cos(a) - side * Mathf.Sin(a); m.C = c * Mathf.Lerp(0.62f, 1.16f, rib); m.Vert(q[i] + d * w[i] * g, d + e * lean + t * (i >= p.Length ? 1.0f * (i - p.Length + 1) / 3 : 0), along, a * thick, Mathf.Lerp(0.55f, 1, rib)); }
                if (i > 0 && i < n - 1) for (int j = 0; j < ribs; j++) { float a = j * 6.28319f / ribs; Vector3 d = side * Mathf.Cos(a) + over * Mathf.Sin(a), o = q[i] + d * w[i]; m.Of(Mat.Plain, Hue.Rgb(0xE5DDB8), 0.6f); for (int z = 0; z < 2; z++) { int v = m.V.Count; Vector3 e = o + (d + r.Ball() * 0.55f).normalized * 0.042f; Vector3 f = r.Ball() * 0.0028f; m.Vert(o - f, d); m.Vert(o + f, d); m.Vert(e, d); m.Tri(v, v + 1, v + 2); } m.Of(Mat.Flesh, c, 0.55f); }
            }
            int k = first; for (int i = 0; i < n; i++) { rows[i] = k; k += around + 1 + (i > 0 && i < n - 1 ? ribs * 6 : 0); } for (int i = 0; i + 1 < n; i++) for (int j = 0; j < around; j++) m.Quad(rows[i] + j, rows[i] + j + 1, rows[i + 1] + j + 1, rows[i + 1] + j);
        }
        [ThreadStatic] private static int[] rowsOf; private static int[] rows => rowsOf ?? (rowsOf = new int[64]);
        /// <summary>Sand blown against the foot of what stands in the desert.</summary>
        private static void SandHeap(PropMaker m, Rng r, float wide)
        {
            float a1 = r.F() * 6, a2 = r.F() * 6; m.Of(Mat.Plain, Hue.Rgb(0xBCAF8C), 0.95f); m.Ground = 0.9f; float Up(float x, float z) { float q = Sure.Sqrtf((x - 0.05f) * (x - 0.05f) + z * z) / wide, a = Mathf.Atan2(z, x), e = Mathf.Clamp01(1.05f - q * (1 + 0.12f * Mathf.Sin(a * 2 + a1) + 0.08f * Mathf.Sin(a * 5 + a2))); return 0.085f * e * e * (3 - 2 * e) - 0.012f; }
            m.Strip(7, 21, (i, j) => { float q = i / 6f * wide * 1.15f, a = j * 6.28319f / 20, x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q; return V3(x, Up(x, z), z); }, (i, j, p) => { const float e = 0.02f; return V3(-(Up(p.x + e, p.z) - Up(p.x - e, p.z)) / (2 * e), 1, -(Up(p.x, p.z + e) - Up(p.x, p.z - e)) / (2 * e)); });
        }
        /// <summary>Saguaros of all ages: a slender young one, an old one with many arms, one that leans, a family of three, a dead one whose ribs show.</summary>
        private static void Cactus(PropMaker m, PropSpec s)
        {
            var r = s.R; int age = s.Variant % 5; Vector3 c = Vector3.Lerp(Hue.Leafy(s.Ink.Middle), Hue.Rgb(0x6A7A54), 0.72f) * r.R(0.90f, 1.05f); float h = Mathf.Clamp(s.High * 1.35f, 0.5f, 1.65f) * new[] { 0.80f, 1.12f, 0.95f, 0.88f, 0.86f }[age], t = Mathf.Clamp(s.Wide * 0.13f, 0.07f, 0.115f) * new[] { 0.85f, 1.12f, 1f, 0.95f, 0.8f }[age]; float tilt = new[] { 0.05f, 0.05f, 0.26f, 0.09f, 0.16f }[age]; Vector3 lean = r.Around() * tilt * h; SandHeap(m, r, 0.34f); m.Ground = 0.7f;
            if (age == 4) // dead: the wooden ribs stand, the flesh hangs in rags
            {
                Vector3 wood = Hue.Rgb(0x9A8464); for (int i = 0; i < 9; i++) { float a = i * 0.698f, top = h * r.R(0.55f, 1.0f); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)); var p = new Vector3[6]; for (int j = 0; j < 6; j++) { float f = j / 5f; p[j] = d * t * (0.72f + 0.10f * Mathf.Sin(f * 5 + i)) + V3(0, -0.03f + top * f, 0) + lean * f * f * (top / h) + d * 0.10f * Sure.Powf(f, 5) * r.R(0.2f, 1); } m.Of(Mat.Bark, Vary(wood, r, 0.18f), 0.95f); m.Tube(p, Thin(0.016f, 0.006f, 6), 5, 0.1f); } m.Of(Mat.Bark, Hue.Rgb(0x5E4E38), 0.95f); m.Tube(new[] { V3(0, -0.03f, 0), V3(0, h * 0.16f, 0), V3(0, h * 0.30f, 0) + lean * 0.09f }, new[] { t * 1.02f, t * 0.98f, t * 0.55f }, 11, 0.12f); for (int i = 0; i < 2; i++) { float a = r.F() * 6.28f; Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)), o = d * r.R(0.18f, 0.30f) + V3(0, 0.035f, 0), e = V3(-d.z, 0, d.x) * r.R(0.10f, 0.18f); m.Of(Mat.Bark, Vary(wood, r, 0.15f), 0.95f); m.Stick(o - e, o + e, 0.020f, 0.010f, 6); } return;
            }
            Vector3[] Stand(Vector3 foot, float high, float thick, Vector3 over) { var p = new Vector3[9]; for (int i = 0; i < 9; i++) { float f = i / 8f; p[i] = foot + V3(0, -0.04f + (high - thick) * f, 0) + over * Sure.Powf(f, 1.6f); } return p; } Limb(m, r, Stand(Vector3.zero, h, t, lean), t, c);
            if (age == 3) for (int i = 0; i < 2; i++) { float a = i * 2.6f + r.F(), f = r.R(0.32f, 0.62f); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)); Limb(m, r, Stand(d * r.R(0.21f, 0.30f), h * f, t * r.R(0.62f, 0.80f), d * h * f * 0.16f), t * r.R(0.62f, 0.78f), c * r.R(0.94f, 1.08f)); }
            int arms = age == 0 ? s.Variant % 2 : age == 1 ? 4 : age == 3 ? 1 : 2; if (s.Has("egypt")) arms = 4; if (s.Has("small")) arms = Mathf.Min(arms, 2); float a0 = r.F() * 6.28f; for (int i = 0; i < arms; i++) { float a = a0 + i * 6.283f / arms + r.Off(0.4f), y = h * r.R(0.24f, 0.58f), o = t + r.R(0.08f, 0.16f), up = Mathf.Min(h * r.R(0.14f, 0.44f), h * 0.94f - y); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)), b = V3(0, y, 0) + lean * Sure.Powf(y / h, 1.6f); bool hangs = age == 1 && i == 3; var q = new Vector3[8]; for (int j = 0; j < 4; j++) { float z = j / 3f * 1.5708f; q[j] = b + d * (t * 0.4f + Mathf.Sin(z) * (o - t * 0.2f)) + Vector3.up * (1 - Mathf.Cos(z)) * 0.11f * (hangs ? -0.8f : 1); } for (int j = 4; j < 8; j++) q[j] = q[3] + (Vector3.up * (hangs ? -0.5f : 1) + d * r.R(0, 0.12f)) * up * (j - 3) / 4f; Limb(m, r, q, t * r.R(0.58f, 0.76f), c * r.R(0.93f, 1.08f)); if (age == 1 && i == 1) for (int k = 0; k < 4; k++) { float g = k * 1.571f; Head(m, r, q[7] + V3(Mathf.Cos(g) * t * 0.34f, t * 0.62f, Mathf.Sin(g) * t * 0.34f), V3(Mathf.Cos(g) * 0.6f, 1, Mathf.Sin(g) * 0.6f), 0.032f, 7, Hue.Rgb(0xE9DCCB), Hue.Rgb(0xD0A840), 0.7f); } }
            if (age == 0 || age == 2) { int n = age == 0 ? 3 : 5; Vector3 petal = Hue.Rgb(age == 0 ? 0xD9A0A8 : 0xE6DCCB); for (int i = 0; i < n; i++) { float a = i * 6.283f / n + 0.4f; Head(m, r, V3(0, h - 0.045f, 0) + lean + V3(Mathf.Cos(a) * t * 0.50f, -0.022f, Mathf.Sin(a) * t * 0.50f), V3(Mathf.Cos(a) * 0.6f, 1, Mathf.Sin(a) * 0.6f), 0.036f, 7, petal, Hue.Rgb(0xD0A840), 0.7f); } }
            for (int i = 0; i < 4; i++) { m.Of(Mat.Stone, Vary(Hue.Rgb(0x9A8766), r, 0.15f), 0.9f); Pebble(m, r, r.Around() * r.R(0.24f, 0.42f) + V3(0, 0.008f, 0), V3(1, 0.6f, 0.8f) * r.R(0.018f, 0.050f), 1); }
        }
        private static void Pear(PropMaker m, PropSpec s)
        {
            var r = s.R; Vector3 c = Vector3.Lerp(Hue.Leafy(s.Ink.Middle), Hue.Rgb(0x748258), 0.55f); SandHeap(m, r, 0.30f); m.Ground = 0.6f; float size = Mathf.Clamp(s.Wide * 0.27f, 0.17f, 0.27f);
            void Pad(Vector3 foot, Vector3 up, float turn, float big, int left)
            {
                up = up.normalized; Vector3 x = PropMaker.Spin(turn) * Vector3.right; x = (x - up * Vector3.Dot(x, up)).normalized; Vector3 n = Vector3.Cross(x, up), mid = foot + up * big * 0.92f; PropMaker.Ico(3, out var ip, out var it); int first = m.V.Count; m.Of(Mat.Flesh, Vary(c, r, 0.10f), 0.5f);
                foreach (var d in ip) { float narrow = Mathf.Lerp(0.62f, 1, Mathf.Clamp01(d.y * 0.5f + 0.75f)); m.Vert(mid + x * d.x * big * 0.80f * narrow + up * d.y * big + n * d.z * big * 0.17f, x * d.x * 0.35f + up * d.y * 0.3f + n * d.z * 1.7f); } foreach (int i in it) m.I.Add(first + i);
                m.Of(Mat.Plain, Hue.Rgb(0xE9DFB4), 0.6f); for (int i = 0; i < 26; i++) { float a = i * 2.4f, q = Sure.Sqrtf(i / 26f) * 0.9f; for (int z = -1; z <= 1; z += 2) { Vector3 o = mid + x * Mathf.Cos(a) * q * big * 0.78f + up * Mathf.Sin(a) * q * big * 0.95f + n * z * big * 0.17f * Sure.Sqrtf(Mathf.Max(0, 1 - q * q)); for (int w = 0; w < 2; w++) { Vector3 e = o + (n * z + r.Ball() * 0.7f).normalized * 0.04f, f = r.Ball() * 0.003f; int v = m.V.Count; m.Vert(o - f, n * z); m.Vert(o + f, n * z); m.Vert(e, n * z); m.Tri(v, v + 1, v + 2); } } }
                if (left > 0) { int k = left > 1 ? 2 + r.I(2) : r.I(3); for (int i = 0; i < k; i++) { float a = Mathf.Lerp(-1.0f, 1.0f, k == 1 ? 0.5f : i / (k - 1f)) + r.Off(0.2f); Vector3 d = x * Mathf.Sin(a) + up * Mathf.Cos(a); Pad(mid + x * Mathf.Sin(a) * big * 0.70f + up * Mathf.Cos(a) * big * 0.88f, d + r.Ball() * 0.45f + Vector3.up * 0.25f, turn + r.Off(70), big * r.R(0.68f, 0.86f), left - 1); } }
                else for (int i = -1; i <= 1; i++) if (r.Is(0.6f)) { Vector3 o = mid + x * i * big * 0.42f + up * big * 0.93f; m.Of(Mat.Flesh, Hue.Rgb(i == 0 ? 0xC2405A : 0xA82F4C), 0.4f); m.Ball(o, V3(0.022f, 0.034f, 0.022f), 1); }
            }
            Pad(V3(0, -0.05f, 0), V3(r.Off(0.2f), 1, r.Off(0.2f)), r.R(0, 180), size * new[] { 1f, 0.85f, 1.1f, 0.75f, 0.95f }[s.Variant % 5], s.Variant % 5 == 3 ? 1 : 2); Pad(V3(0.05f, -0.05f, 0.04f), V3(r.Off(0.9f), 1, r.Off(0.9f)), r.R(0, 180), size * 0.85f, 1);
        }

        private static void Mushroom(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; Vector3 cap = k.Mean(d => d.V > 0.5f && !PropInk.White(d), k.Main), stalk = k.Mean(d => d.V < 0.25f && Mathf.Abs(d.U - 0.5f) < 0.3f, Hue.Rgb(0xE8DECB)); bool spots = k.Share(d => d.V > 0.4f && PropInk.White(d)) > 0.02f && !PropInk.White(new PropInk.Dot { H = Hue.Hsv(cap) }); cap = Vector3.Lerp(cap, Vector3.one * Hue.Lum(cap), 0.12f); float w = Mathf.Clamp(s.Wide * 1.05f, 0.25f, 1.1f), h = Mathf.Clamp(s.High * 1.15f, 0.22f, 1.35f); int n = s.Has("large") || w > 0.6f ? 3 : 2; m.Ground = 0.6f;
            for (int j = 0; j < n; j++)
            {
                float big = j == 0 ? 1 : r.R(0.30f, 0.45f); Vector3 o = j == 0 ? Vector3.zero : r.Around() * w * 0.42f; float cw = w * 0.50f * big, ch = h * big, st = cw * 0.24f; m.At(o, PropMaker.Turn(r.Around(), j == 0 ? r.R(2, 7) : r.R(8, 20))); m.Of(Mat.Flesh, stalk, 0.7f); m.Lathe(16, st * 1.5f, -0.04f, st * 1.25f, ch * 0.10f, st * 0.92f, ch * 0.35f, st * 0.86f, ch * 0.70f); m.C = Vector3.Lerp(stalk, Vector3.one, 0.2f); m.Lathe(20, 10, 0.12f, new[] { st * 0.9f, ch * 0.60f, st * 1.75f, ch * 0.54f, st * 1.8f, ch * 0.55f, st * 0.9f, ch * 0.63f }); // skirt
                m.C = stalk * 0.72f; m.Lathe(48, 24, 0.05f, new[] { cw * 0.98f, ch * 0.60f, cw * 0.6f, ch * 0.70f, st * 0.8f, ch * 0.72f }); // gills
                m.Of(Mat.Flesh, cap, 0.62f); int first = m.V.Count; m.Lathe(28, cw * 0.95f, ch * 0.585f, cw * 1.02f, ch * 0.605f, cw * 1.0f, ch * 0.66f, cw * 0.88f, ch * 0.76f, cw * 0.66f, ch * 0.85f, cw * 0.38f, ch * 0.93f, cw * 0.16f, ch * 0.985f, 0.001f, ch); for (int i = first; i < m.V.Count; i++) { var v = m.V[i]; float t = Mathf.Clamp01((v.P.y - o.y) / ch); t = Mathf.Clamp01((t - 0.58f) / 0.42f); v.C.r = (byte)(v.C.r * Mathf.Lerp(1.0f, 0.86f, t)); v.C.g = (byte)(v.C.g * Mathf.Lerp(1.0f, 0.80f, t)); m.V[i] = v; }
                if (spots) { m.Of(Mat.Flesh, Hue.Rgb(0xF6F0E2), 0.8f); for (int i = 0; i < 20; i++) { float t = Sure.Sqrtf((i + 0.6f) / 20) * 0.98f, a = i * 2.4f + r.Off(0.3f), q = cw * t, y = ch * (0.62f + 0.38f * Sure.Sqrtf(Mathf.Max(0, 1 - t * t))); float big1 = cw * r.R(0.05f, 0.12f); m.At(o + V3(Mathf.Cos(a) * q * 0.985f, y - ch * 0.006f, Mathf.Sin(a) * q * 0.985f), PropMaker.Turn(V3(Mathf.Sin(a), 0, -Mathf.Cos(a)), t * 62)); m.Ball(Vector3.zero, V3(big1, big1 * 0.32f, big1 * r.R(0.75f, 1.1f)), 1); } }
            }
            m.Home();
        }
        private static void Coral(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide * 1.1f, 0.4f, 1.3f), h = Mathf.Clamp(s.High * 1.15f, 0.35f, 1.3f); Vector3 c = k.Middle; m.Ground = 0.6f; m.Of(Mat.Stone, Hue.Rgb(0x77706A), 0.9f); m.Rock(V3(0, 0, 0), V3(w * 0.26f, 0.08f, w * 0.26f), r, 10, 2);
            void Arm(Vector3 p, Vector3 d, float len, float t, int left) { m.C = Vector3.Lerp(k.Dark, k.Light, Mathf.Clamp01(p.y / h + 0.15f)); Vector3 e = p + d * len; var q = Bow(p, e, r.Ball() * len * 0.12f, 4); m.Tube(q, left == 0 ? new[] { t, t * 0.95f, t, t * 0.8f } : Thin(t, t * 0.85f, 4), 7, 0.08f); if (left == 0) { m.C = Vector3.Lerp(k.Light, Vector3.one, 0.35f); m.Ball(e, t * 0.92f, 1); return; } int n = 2 + r.I(2); float a0 = r.F() * 6; for (int i = 0; i < n; i++) { float a = a0 + i * 6.283f / n; Arm(e, (d + V3(Mathf.Cos(a), 0.35f, Mathf.Sin(a)) * 0.75f).normalized, len * r.R(0.68f, 0.9f), t * 0.76f, left - 1); } }
            m.Of(Mat.Flesh, c, 0.5f); for (int i = 0; i < 4; i++) { float a = i * 1.57f + r.Off(0.4f); Arm(V3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.04f + Vector3.up * 0.03f, V3(Mathf.Cos(a) * 0.55f * w / h, 1, Mathf.Sin(a) * 0.55f * w / h).normalized, h * 0.30f, w * 0.040f, 3); }
        }
        private static void Corn(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; Vector3 green = Hue.Leafy(k.Mean(d => d.H.x > 50, k.Middle)), ear = k.Strong; float h = Mathf.Clamp(s.High * 1.7f, 0.9f, 1.5f); m.SwayHigh = h; m.Sway = 0.30f; for (int j = 0; j < 3; j++) { Vector3 o = r.Around() * 0.13f, top = o * 1.4f + Vector3.up * h * r.R(0.85f, 1.05f); Stem(m, r, o, top, green, 0.018f); for (int i = 0; i < 9; i++) { float t = 0.1f + i * 0.095f, a = i * 3.14f + j + r.Off(0.5f); m.Of(Mat.Leaf, Vary(green, r, 0.14f), 0.5f); m.Frond(Vector3.Lerp(o, top, t), V3(Mathf.Cos(a), 1.3f, Mathf.Sin(a)), h * 0.42f, 0.17f, 115, 5, LeafCell.Corn, 0.3f, 0.7f, 0.3f); } for (int i = 0; i < 2; i++) { Vector3 e = Vector3.Lerp(o, top, 0.45f + i * 0.15f) + r.Around() * 0.03f; m.Of(Mat.Flesh, Vector3.Lerp(ear, Hue.Rgb(0xE9B93C), 0.5f), 0.45f); m.Ball(e + Vector3.up * 0.05f, V3(0.032f, 0.085f, 0.032f), 2); m.Of(Mat.Blade, green * 1.2f, 0.6f); for (int z = 0; z < 4; z++) m.Blade(e - Vector3.up * 0.04f, r.Around(3), 0.15f, 0.06f, 15, 3, green * 1.3f, 0.4f, 0); } for (int i = 0; i < 9; i++) { m.Of(Mat.Blade, Hue.Rgb(0xC9A85A), 0.7f); m.Blade(top, r.Around(2.2f), 0.15f, 0.012f, 40, 2, null, 0, 0.1f, 1); } }
        }
        private static void Rings(PropMaker m, Vector3 at, float r0, Vector3 wood) { m.Of(Mat.Wood, wood, 0.85f); m.At(at, Quaternion.identity); for (int i = 0; i < 5; i++) { m.C = wood * (i % 2 == 0 ? 1.0f : 0.84f); m.Lathe(18, r0 * (1 - i * 0.2f), 0.002f * i, r0 * (1 - (i + 1) * 0.2f), 0.002f * (i + 1)); } m.Home(); }
        private static void Stump(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; Vector3 wood = k.Mean(PropInk.Brown, k.Middle); float t = Mathf.Clamp(s.Wide * 0.27f, 0.11f, 0.24f), h = Mathf.Clamp(s.High * 0.75f, 0.18f, 0.42f); m.Snow = k.Share(PropInk.White) > 0.1f ? 0.7f : 0; m.Of(Mat.Bark, wood, 0.95f); m.Tube(new[] { V3(0, -0.04f, 0), V3(0, h * 0.3f, 0), V3(0, h * 0.7f, 0), V3(0, h, 0) }, new[] { t * 1.25f, t * 1.05f, t, t * 0.98f }, 14, 0.09f); Roots(m, r, t, 6, t * 1.2f); Rings(m, V3(0, h + 0.004f, 0), t * 0.93f, Hue.Rgb(0xB08B5A)); m.Snow = 0;
            if (s.Has("axe")) { m.At(V3(t * 0.2f, h + 0.02f, 0), PropMaker.Turn(V3(0, 0, 1), 38)); m.Of(Mat.Wood, Hue.Rgb(0x9A6A3C), 0.7f); m.Stick(V3(0, 0, 0), V3(0, 0.42f, 0), 0.016f, 0.018f); m.Of(Mat.Metal, Hue.Rgb(0xB9C0C6), 0.3f); m.Box(V3(-0.05f, 0.02f, 0), V3(0.075f, 0.05f, 0.016f), 0.014f); m.Home(); }
            else if (s.Variant % 2 == 0 && m.Snow == 0) for (int i = 0; i < 3; i++) { Vector3 o = r.Around() * t * 1.1f + Vector3.up * h * r.R(0.3f, 0.7f); m.Of(Mat.Flesh, Hue.Rgb(0xC08A52), 0.6f); m.Ball(o, V3(0.045f, 0.013f, 0.045f), 2); } // bracket fungus
        }
        private static void Log(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; Vector3 wood = k.Mean(PropInk.Brown, k.Middle); float l = Mathf.Clamp(s.Wide * 0.48f, 0.3f, 0.7f), t = s.Has("branch") ? 0.05f : 0.12f; m.Snow = k.Share(PropInk.White) > 0.1f ? 0.7f : 0; m.Of(Mat.Bark, wood, 0.95f); m.Tube(Bow(V3(-l, t * 0.8f, 0), V3(l, t * 0.8f, 0.05f), V3(0, 0, r.Off(0.05f)), 7), Thin(t, t * 0.85f, 7), 12, 0.09f); for (int i = 0; i < (s.Has("branch") ? 6 : 2); i++) { Vector3 p = V3(r.Off(l * 0.8f), t, 0); m.Stick(p, p + V3(r.Off(0.15f), r.R(0.10f, 0.22f), r.Off(0.2f)), t * 0.35f, t * 0.12f, 6); }
        }
        private static void Pumpkin(PropMaker m, PropSpec s)
        {
            var r = s.R; var k = s.Ink; bool face = k.Share(d => d.H.x > 55 && d.H.x < 100 && d.H.y > 0.6f && d.H.z > 0.6f) > 0.15f; Vector3 skin = face ? Hue.Rgb(0xB4521A) : k.Main; float t = Mathf.Clamp(s.Wide * 0.46f, 0.2f, 0.52f), h = t * 1.35f; m.Of(Mat.Flesh, skin, 0.38f); m.Lathe(60, 10, 0.13f, new[] { t * 0.30f, 0, t * 0.75f, h * 0.06f, t * 0.98f, h * 0.30f, t, h * 0.52f, t * 0.88f, h * 0.78f, t * 0.55f, h * 0.95f, t * 0.20f, h * 0.93f, 0.01f, h * 0.88f });
            m.Of(Mat.Bark, Hue.Rgb(0x6A6A33), 0.9f); m.Tube(new[] { V3(0, h * 0.85f, 0), V3(0.01f, h * 1.05f, 0), V3(0.05f, h * 1.18f, 0.02f) }, new[] { t * 0.15f, t * 0.10f, t * 0.09f }, 6, 0.2f); m.Of(Mat.Blade, Hue.Leafy(Hue.Rgb(0x3E7A2A)), 0.6f); for (int i = 0; i < 3; i++) m.Blade(V3(0, h * 0.95f, 0), r.Around(0.4f), t * 0.7f, t * 0.45f, 60, 4, null, 0.5f, 0.05f, 0.8f);
            if (!face) return; Vector3 lamp = Hue.Vivid(k.Strong); m.Of(Mat.Bulb, lamp, 0.5f, 2.2f); void Cut(float x, float y, Vector2[] line, float size) { Vector3 n = V3(x, (y - 0.5f) * 0.9f, -Sure.Sqrtf(Mathf.Max(0.1f, 1 - x * x))); m.At(V3(n.x * t * 0.93f, h * y, n.z * t * 0.93f), PropMaker.Turn(Vector3.up, -x * 60) * PropMaker.Turn(Vector3.right, 8)); m.Slab(line, t * 0.10f, 0.004f); m.Home(); }
            for (int i = -1; i <= 1; i += 2) Cut(i * 0.36f, 0.62f, new[] { new Vector2(-t * 0.17f, -t * 0.12f), new Vector2(t * 0.17f, -t * 0.12f), new Vector2(-i * t * 0.12f, t * 0.17f) }, 1); for (int i = -3; i <= 3; i++) Cut(i * 0.17f, 0.30f + 0.018f * i * i, i % 2 == 0 ? new[] { new Vector2(-t * 0.10f, -t * 0.09f), new Vector2(t * 0.10f, -t * 0.09f), new Vector2(t * 0.10f, t * 0.09f), new Vector2(-t * 0.10f, t * 0.09f) } : new[] { new Vector2(-t * 0.10f, -t * 0.03f), new Vector2(t * 0.10f, -t * 0.03f), new Vector2(t * 0.10f, t * 0.09f), new Vector2(-t * 0.10f, t * 0.09f) }, 1);
        }
        private static void Lotus(PropMaker m, PropSpec s) { var r = s.R; Vector3 c = s.Ink.Mean(d => d.H.x > 280 || PropInk.White(d), Hue.Rgb(0xF6C4DC)); Pad(m, r, V3(0.06f, 0.012f, 0.05f), 0.24f, Hue.Rgb(0x3F6E35)); Pad(m, r, V3(-0.20f, 0.010f, -0.08f), 0.15f, Hue.Rgb(0x4A7A3A)); Head(m, r, V3(0, 0.05f, 0), Vector3.up, 0.22f, 10, c, Hue.Rgb(0xE9C64A), 0.55f, 0.2f, 3); }
        private static void Pad(PropMaker m, Rng r, Vector3 at, float size, Vector3 c) // a lily pad with its notch
        {
            m.Of(Mat.Flesh, Vary(c, r, 0.12f), 0.30f); float a0 = r.F() * 6; int first = m.Vert(at + Vector3.up * 0.004f, Vector3.up); const int n = 22; for (int i = 0; i <= n; i++) { float a = a0 + 0.22f + i * (6.283f - 0.44f) / n; Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)); m.C = c * (0.92f + 0.16f * (i % 2)); m.Vert(at + d * size * 0.93f, Vector3.up); m.Vert(at + d * size + Vector3.up * 0.018f, Vector3.up - d * 0.8f); } for (int i = 0; i < n; i++) { int k = first + 1 + i * 2; m.Tri(first, k, k + 2); m.Quad(k, k + 1, k + 3, k + 2); }
        }
        private static void Sticks(PropMaker m, PropSpec s) { var r = s.R; Vector3 c = s.Ink.Middle; float h = Mathf.Clamp(s.High * 1.3f, 0.3f, 1.1f); m.SwayHigh = h; m.Sway = 0.08f; bool arrow = s.Has("arrow"); for (int i = 0; i < 4; i++) { Vector3 o = r.Around() * 0.15f, e = o + V3(r.Off(0.2f), h * r.R(0.6f, 1), r.Off(0.2f)); m.Of(arrow ? Mat.Wood : Mat.Bark, c, 0.9f); m.Tube(Bow(o - Vector3.up * 0.02f, e, r.Ball() * (arrow ? 0 : 0.03f), 4), Thin(0.013f, arrow ? 0.010f : 0.006f, 4), 5); if (arrow) { m.Of(Mat.Cloth, Hue.Rgb(0xE8E4DA), 0.9f); Vector3 d = (e - o).normalized; for (int j = 0; j < 3; j++) { Vector3 q = Vector3.Cross(d, V3(Mathf.Cos(j * 2.1f), 0.2f, Mathf.Sin(j * 2.1f))).normalized * 0.035f; int v = m.V.Count; m.Vert(e, q); m.Vert(e - d * 0.02f + q, q); m.Vert(e - d * 0.11f + q, q); m.Vert(e - d * 0.13f, q); m.Quad(v, v + 1, v + 2, v + 3); } } } }
        // ---- what lies flat on its tile: each pixel's place is kept

        private static Vector3 Spot(PropSpec s, PropInk.Dot d) => V3((s.Ink.X0 + d.U * s.Ink.Wide) / s.Ink.W - 0.5f, 0, 0.5f - (s.Ink.Y0 + (1 - d.V) * s.Ink.High) / s.Ink.H);
        private static void Meadow(PropMaker m, PropSpec s)
        {
            var r = s.R; bool Leafy(PropInk.Dot d) => d.H.x > 65 && d.H.x < 185 && d.H.y > 0.2f; var bloom = s.Ink.Dots.Where(d => !Leafy(d) && d.H.z > 0.35f).ToArray(); Vector3 green = Hue.Leafy(s.Ink.Mean(Leafy, Hue.Rgb(0x4F7A35))); m.SwayHigh = 0.4f; m.Sway = 0.10f; m.Ground = 0.6f; int left = 14; foreach (var d in bloom.OrderBy(x => r.F())) { if (left-- <= 0) break; Vector3 foot = Spot(s, d) + V3(r.Off(0.05f), 0, r.Off(0.05f)), top = foot + V3(r.Off(0.05f), r.R(0.10f, 0.24f), r.Off(0.05f)); Stem(m, r, foot, top, green * 0.9f, 0.006f); Head(m, r, top, V3(r.Off(0.5f), 1, r.Off(0.5f) - 0.2f), r.R(0.042f, 0.062f), 5 + r.I(3), d.C, Hue.Hsv(d.C).x > 35 && Hue.Hsv(d.C).x < 65 && Hue.Hsv(d.C).y > 0.4f ? Hue.Rgb(0x8A5A1E) : Hue.Rgb(0xEBC23C), r.R(0.15f, 0.6f)); }
            var at = s.Ink.Dots.Length > 0 ? s.Ink.Dots : null; if (at != null) for (int i = 0; i < 46; i++) { Vector3 p = Spot(s, r.Of(at)) + V3(r.Off(0.07f), 0, r.Off(0.07f)); m.Of(Mat.Blade, Vary(green, r, 0.2f), 0.6f); m.Blade(p, r.Around(r.R(1, 3)), r.R(0.07f, 0.16f), 0.018f, 45, 3, green * 1.5f); }
        }
        private static void Lilypad(PropMaker m, PropSpec s)
        {
            var r = s.R; m.Ground = 1; Vector3 green = Hue.Leafy(s.Ink.Mean(d => d.H.x > 60 && d.H.x < 190, Hue.Rgb(0x3F6E35))); int n = s.Has("small") ? 5 : 3; for (int i = 0; i < n && s.Ink.Dots.Length > 0; i++) Pad(m, r, Spot(s, s.Ink.Dots[(i * 2 + 1) * s.Ink.Dots.Length / (2 * n)]) * 0.8f + Vector3.up * (0.008f + i * 0.004f), s.Has("small") ? r.R(0.10f, 0.15f) : r.R(0.18f, 0.28f), green); if (s.Ink.Share(d => d.H.x > 280 || PropInk.White(d)) > 0.02f || s.Variant == 0) Head(m, r, V3(r.Off(0.1f), 0.035f, r.Off(0.1f)), Vector3.up, 0.13f, 9, Hue.Rgb(0xF6D3E2), Hue.Rgb(0xE9C64A), 0.55f, 0.2f, 3);
        }
        private static void Fallen(PropMaker m, PropSpec s) { var r = s.R; bool petals = s.Has("sakura"); m.Ground = 1; if (s.Ink.Dots.Length > 0) for (int i = 0; i < (petals ? 44 : 26); i++) { var d = r.Of(s.Ink.Dots); m.Of(Mat.Leaf, Vary(d.C, r, 0.15f), 0.7f); m.Card(Spot(s, d) + V3(r.Off(0.07f), 0.008f + i * 0.0005f, r.Off(0.07f)), (Vector3.up + r.Ball() * 0.35f).normalized, r.Around(), petals ? r.R(0.035f, 0.055f) : r.R(0.07f, 0.12f), LeafCell.Single, Vector3.up, 1, 0); } }

        private static void Thorn(PropMaker m, PropSpec s) // great curled thorns
        {
            var r = s.R; var k = s.Ink; float w = Mathf.Clamp(s.Wide * 1.1f, 0.4f, 1.2f), h = Mathf.Clamp(s.High * 1.35f, 0.5f, 1.7f); Vector3 c = k.Middle; m.Ground = 0.55f; int n = 3 + s.Variant % 3; float a0 = r.F() * 6;
            for (int i = 0; i < n; i++) { float a = a0 + i * 6.283f / n + r.Off(0.4f), big = i == 0 ? 1 : r.R(0.4f, 0.75f), curl = r.R(1.2f, 3.4f); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a)), p = d * w * 0.10f - Vector3.up * 0.05f; var q = new Vector3[12]; float step = h * big * 1.45f / 11; for (int j = 0; j < 12; j++) { q[j] = p; float t = j / 11f, z = t * t * curl + 0.12f; p += (Vector3.up * Mathf.Cos(z) + d * Mathf.Sin(z)) * step * (1 - t * 0.35f); } m.Of(Mat.Bark, c, 0.75f); m.Tube(q, Thin(w * 0.085f * big, 0.004f, 12, 0.3f), 9, 0.10f); for (int j = 2; j < 10; j++) { Vector3 e = (r.Ball() + Vector3.up * 0.3f).normalized; m.C = Vector3.Lerp(c, k.Light, 0.4f); float t = w * 0.085f * big * (1 - j / 11f); m.Stick(q[j], q[j] + e * (t + 0.06f), t * 0.45f, 0.002f, 4); } }
            var hot = k.Others(c, 40, 0.5f); if (hot.Length > 0 || s.Has("frostwood")) { Vector3 g = hot.Length > 0 ? hot[0] : k.At(0.5f, 0.05f); m.Of(Mat.Blade, g, 0.5f); m.Sway = 0.05f; for (int i = 0; i < 40; i++) { Vector3 d = r.Around(); m.C = Vary(g, r, 0.2f); m.Blade(d * w * 0.4f * Sure.Sqrtf(r.F()), d * 0.4f + Vector3.up, h * r.R(0.12f, 0.28f), 0.03f, 30, 3, g * 1.4f); } }
        }
    }
}
