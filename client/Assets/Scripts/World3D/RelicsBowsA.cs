using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The great names: bows every archer has dreamed of.
    public static partial class Sculptor
    {
        /// <summary>Septavius' bow, once a marksman of an ancient kingdom: black iron thick as an arm, thorns that point back at the archer, a crowned skull for a sight and a string of plaited sinew. Every shot must be rested from.</summary>
        [Relic("Doom Bow")]
        private static void BwDoom(Forge g)
        {
            int iron = g.Mat(Stuff.Horn, 0x26262C, 1), edge = g.Mat(Stuff.Steel, 0x8E929C, 1.1f, 0, 3), bone = g.Mat(Stuff.Bone, 0xE4DDCB), old = g.Mat(Stuff.Bone, 0xA99F88, 0.9f), hide = g.Mat(Stuff.Leather, 0x1A1618), cord = g.Mat(Stuff.Leather, 0x463C3A), soul = g.Mat(Stuff.Glow, 0xC8F4FF, 1, 1.6f), black = g.Mat(Stuff.Horn, 0x1B1A20);
            var b = new BwBow(g, new[] { 0.036f, 0.010f, 0.10f, 0.052f, 0.185f, 0.045f, 0.265f, -0.022f, 0.315f, -0.092f, 0.352f, -0.088f }) { Tie = 0.93f }; b.Nock.z = b.P(b.Tie, 1).z;
            var section = new[] { new Vector2(0, 1.15f), new Vector2(0.72f, 0.55f), new Vector2(1, -0.1f), new Vector2(0.6f, -0.85f), new Vector2(-0.6f, -0.85f), new Vector2(-1, -0.1f), new Vector2(-0.72f, 0.55f) };
            b.Both(m =>
            {
                b.Limb(iron, m, t => new Vector2(0.0220f - 0.0118f * t, 0.0270f - 0.0150f * t) * (1 + 0.08f * Sn(t * 34)), section, true, 0, 1, 34); // hammered in seven heats
                for (int i = 0; i < 7; i++) { float t = 0.12f + i * 0.125f, l = 0.088f * Sn(0.75f + i * 0.24f) * (i % 2 == 0 ? 1 : 0.62f); BwSpike(g, iron, b.P(t, m, 0, 0.012f), (b.N(t, m) - b.D(t, m) * 0.35f).normalized, -b.D(t, m) * 0.5f, l, 0.0135f - 0.0009f * i, 5, 6); if (g.Fine) BwSpike(g, edge, b.P(t + 0.045f, m, 0, -0.012f), (b.D(t, m) * 0.5f - b.N(t, m)).normalized, Vector3.zero, 0.018f, 0.0046f, 4, 2, true); }
                for (int i = 0; i < 5; i++) foreach (float x in new[] { -1f, 1 }) { float t = 0.20f + 0.15f * i; BwSpike(g, i % 2 == 0 ? edge : iron, b.P(t, m, x * (0.015f - 0.008f * t)), (V(x, 0, 0) - b.N(t, m) * 0.55f + b.D(t, m) * 0.5f).normalized, b.D(t, m) * 0.5f, 0.030f - 0.003f * i, 0.0058f, 4, 3, true); } // what the archer sees of it
                g.Horn(black, b.P(0.94f, m), b.D(0.98f, m), b.N(1, m) * 0.9f, 0.082f, 0.0100f, 40); if (g.Fine) for (int i = 0; i < 4; i++) { float t = 0.20f + 0.17f * i; b.Band(edge, t, m, new Vector2(0.0232f - 0.0118f * t, 0.0290f - 0.0150f * t), 0.0045f, true); foreach (float x in new[] { -1f, 1 }) BwDot(g, edge, b.P(t, m, x * (0.0212f - 0.0110f * t)), 0.0034f); }
                // ribs clasp the riser
                for (int i = 0; i < 3; i++) foreach (float x in new[] { -1f, 1 }) { float y = m * (0.050f + 0.0165f * i); g.Tube(old, BwLine(g, 10, V(x * 0.004f, y, -0.012f), V(x * 0.024f, y + m * 0.004f, 0.004f), V(x * 0.021f, y + m * 0.010f, 0.036f), V(x * 0.005f, y + m * 0.013f, 0.052f - 0.004f * i)), t => 0.0036f * (1.1f - 0.6f * t), 7); }
            });
            // the skull looks where the arrow goes, crowned with nails
            g.Skull(bone, soul, V(0.004f, 0.0f, 0.054f), 0.052f); for (int i = 0; i < 7; i++) { float a = -1.5f + i * 0.5f; BwSpike(g, edge, V(0.004f + 0.018f * Sn(a), 0.020f, 0.046f + 0.016f * Cs(a)), V(0.35f * Sn(a), 1, 0.35f * Cs(a) - 0.1f).normalized, Vector3.zero, i % 2 == 0 ? 0.026f : 0.016f, 0.0036f, 4, 2, true); }
            BwGrip(g, hide, cord, edge, 0.0132f, 0.040f); int sinew = g.Mat(Stuff.Bone, 0xF2EEE2, 1.1f); b.String(sinew, 0.0026f, cord); b.Knots(sinew, 0.0098f, 5);
            if (g.Fine) { g.Chain(edge, b.P(0.33f, 1, 0.012f, -0.010f), V(0.015f, -0.040f, -0.004f), 0.030f, 0.0090f); foreach (float x in new[] { -1f, 1 }) foreach (float m in new[] { -1f, 1 }) g.Tube(sinew, b.P(b.Tie - 0.05f, m, x * 0.004f, -0.006f), b.P(b.Tie - 0.30f, m, x * 0.008f, -0.010f), 0.0014f, 0.0014f, 5); }
            b.Shaft = 0.53f; b.Arrow(black, edge, g.Mat(Stuff.Feather, 0x1C1A20), h => { g.Loft(iron, new[] { h, h + V(0, 0, 0.020f), h + V(0, 0, 0.080f) }, t => new Vector2(t < 0.4f ? 0.009f : t < 0.7f ? 0.0155f : 0.0004f, t < 0.7f ? 0.0055f : 0.0004f), Statue.Edge4, Vector3.up, true, 190); foreach (float m in new[] { -1f, 1 }) BwSpike(g, iron, h + V(0, m * 0.010f, 0.022f), V(0, m * 0.6f, -1).normalized, V(0, m * 0.3f, 0), 0.034f, 0.0045f, 5, 4); }, 0.0056f, 0.105f, 0.024f, 3, edge); b.Done();
        }

        /// <summary>Living coral from the trenches of Thessal's realm: it branches like antlers toward the light, polyps open in it, a shell holds a pearl where the arrow lies, and sea grass is the string.</summary>
        [Relic("Coral Bow")]
        private static void BwCoral(Forge g)
        {
            var pink = g.Ink(0, 0xFF39B8); int coral = g.Mat(Stuff.Flesh, 0xF04CB4, 1, 0.05f, 0.5f), deep = g.Mat(Stuff.Bone, 0xA04CC8, 0.95f), tip = g.Mat(Stuff.Slime, 0xFFC4EC, 1, 0.5f), pearl = g.Mat(Stuff.Slime, 0xF4ECF8, 1.1f, 0.15f), shell = g.Mat(Stuff.Shell, 0xF0D8C8), weed = g.Mat(Stuff.Slime, 0x2FA88C, 1, 0.1f), sand = g.Mat(Stuff.Bone, 0xD8C8A8), gold = g.Mat(Stuff.Gold, 0xB89A58), polyp = g.Mat(Stuff.Glow, 0x86F4FF, 1, 0.9f);
            var b = new BwBow(g, new[] { 0.034f, 0.006f, 0.095f, 0.030f, 0.160f, 0.022f, 0.225f, -0.010f, 0.290f, -0.062f, 0.322f, -0.108f });
            void Twig(Vector3 at, Vector3 way, Vector3 bend, float l, float r, int deepness, int slot) { g.Tube(slot, Curve(g.N(7), t => at + way * (l * t) + bend * (l * t * t) + V(0.05f * l * Sn(t * 9 + l * 90), 0, 0.04f * l * Sn(t * 11))), t => r * (1.05f - 0.62f * t) * (1 + 0.10f * Sn(t * 17)), 7); var end = at + way * l + bend * l; BwDot(g, deepness == 0 || l < 0.05f ? tip : slot, end, r * (deepness == 0 ? 0.62f : 0.5f)); if (deepness > 0) for (int i = 0; i < 2; i++) { float q = i == 0 ? 0.42f : 0.68f, s = i == 0 ? 1 : -1; var o = at + way * (l * q) + bend * (l * q * q); var side = Vector3.Cross(way, Vector3.right).normalized; Twig(o, (way * 0.75f + side * (0.75f * s) + V(s * g.Rnd(0.05f, 0.5f), 0, 0)).normalized, way * 0.25f, l * 0.58f, r * 0.66f, deepness - 1, slot); } }
            b.Both(m =>
            {
                b.Limb(m > 0 ? coral : coral, m, t => new Vector2(0.0140f - 0.0088f * t, 0.0135f - 0.0080f * t) * (1 + 0.10f * Sn(t * 23 + m) + 0.05f * Sn(t * 51)), Ring(g.Fine ? 14 : 7, a => 1 + 0.07f * Sn(a * 3))); b.Limb(deep, m, t => new Vector2(0.0072f - 0.004f * t, 0.0072f - 0.004f * t), null, false, 0.05f, 0.93f); g.Tube(deep, b.Way(m, 0.02f, 0.80f, 24, t => new Vector2(0.012f * Sn(t * 13), 0.011f * Cs(t * 13))), t => 0.0046f * (1.1f - 0.7f * t), 7);
                float[] at = { 0.14f, 0.30f, 0.46f, 0.62f, 0.78f }, l = { 0.066f, 0.088f, 0.074f, 0.056f, 0.036f }; for (int i = 0; i < 5; i++) { float t = at[i] + (m > 0 ? 0 : 0.05f), s = i % 2 == 0 ? 1 : -1; Twig(b.P(t, m), (b.N(t, m) + b.D(t, m) * 0.85f + V(0.30f * s, 0, 0)).normalized, b.D(t, m) * 0.25f, l[i] * (m > 0 ? 1 : 0.86f), 0.0066f - 0.0006f * i, g.Fine && i < 4 ? 1 : 0, i % 2 == 0 ? coral : deep); }
                if (g.Fine) for (int i = 0; i < 12; i++) { float t = 0.06f + 0.07f * i, a = i * 2.4f; var p = b.P(t, m, 0.0125f * (1 - 0.6f * t) * Sn(a), 0.0125f * (1 - 0.6f * t) * Cs(a)); var o = (p - b.P(t, m)).normalized; if (i % 3 == 0) for (int k = 0; k < 6; k++) { float e = k * Tau / 6; var s0 = b.D(t, m); var s1 = Vector3.Cross(o, s0); BwSpike(g, polyp, p, (o + (s0 * Cs(e) + s1 * Sn(e)) * 0.9f).normalized, o * 0.6f, 0.009f, 0.0012f, 3, 3); } else g.Tube(sand, new[] { p, p + o * 0.0035f, p + o * 0.0050f }, q => 0.0042f - 0.0018f * q, 8); } // polyps feel for food; barnacles sit
            });
            // a scallop with its pearl under the arrow
            for (int i = -4; i <= 4; i++) { float a = i * 0.30f; g.Tube(shell, BwLine(g, 6, V(0.004f, 0, 0.018f), V(0.013f, 0.018f * Sn(a), 0.018f + 0.020f * Cs(a)), V(0.008f, 0.038f * Sn(a), 0.018f + 0.036f * Cs(a))), t => 0.0022f + 0.0040f * t, 6); } g.Ball(pearl, V(-0.004f, 0, 0.033f), 0.0110f); g.Ring(gold, V(0.004f, 0, 0.020f), Vector3.forward, 0.0100f, 0.0030f);
            BwGrip(g, g.Mat(Stuff.Leather, 0x2C5058), g.Mat(Stuff.Leather, 0x5C9C98), gold); foreach (float m in new[] { -1f, 1 }) g.Ball(pearl, V(0, m * 0.050f, 0.012f), 0.0062f);
            b.String(weed, 0.0019f, gold); b.Knots(weed, 0.0060f, 4); if (g.Fine) for (int i = 0; i < 3; i++) g.Leaf(weed, b.P(0.95f, i == 1 ? -1 : 1, 0.004f * (i - 1)), V(0.3f * (i - 1), -1, -0.3f), 0.040f + 0.01f * i);
            b.Arrow(deep, tip, g.Mat(Stuff.Wing, 0xE05CC0, 1.1f, 0.1f), h => { g.Tube(coral, new[] { h - V(0, 0, 0.010f), h + V(0, 0, 0.012f), h + V(0, 0, 0.085f) }, t => 0.0080f * (1.02f - t) + 0.0008f, 7); foreach (float m in new[] { -1f, 1 }) { Twig(h + V(0, 0, 0.012f), V(0, m * 0.65f, 0.75f), V(0, 0, 0.4f), 0.034f, 0.0040f, 0, coral); Twig(h + V(0, 0, -0.012f), V(m * 0.6f, 0, 0.8f), V(0, 0, 0.4f), 0.024f, 0.0034f, 0, deep); } }, 0.0040f); b.Done();
        }

        /// <summary>"A rib strung together by a tendon": two ribs of something very large, a piece of its spine between them, joined by gristle, the tendon still red.</summary>
        [Relic("HArcherST0")]
        private static void BwRib(Forge g)
        {
            int bone = g.Mat(Stuff.Bone, 0xF0E9DA, 1.05f), old = g.Mat(Stuff.Bone, 0xB9A98C, 0.9f), red = g.Mat(Stuff.Flesh, 0x8A2A20, 1, 0.02f, 0.6f), dark = g.Mat(Stuff.Flesh, 0x4E1612, 0.9f), wrap = g.Mat(Stuff.Cloth, 0x8C7C62), marrow = g.Mat(Stuff.Glow, 0xFF7A2A, 1, 1.2f);
            var b = new BwBow(g, new[] { 0.030f, 0.004f, 0.075f, 0.048f, 0.150f, 0.066f, 0.230f, 0.036f, 0.290f, -0.026f, 0.318f, -0.090f }, new[] { 0.030f, 0.004f, 0.070f, 0.044f, 0.140f, 0.060f, 0.212f, 0.032f, 0.270f, -0.026f, 0.298f, -0.090f }) { Alone = true }; b.Nock.z = -0.086f;
            var rib = new[] { new Vector2(0, 1.25f), new Vector2(0.55f, 0.85f), new Vector2(0.62f, 0), new Vector2(0.45f, -0.9f), new Vector2(0, -1.05f), new Vector2(-0.45f, -0.9f), new Vector2(-0.62f, 0), new Vector2(-0.55f, 0.85f) };
            b.Both(m =>
            {
                b.Limb(bone, m, t => new Vector2(0.0125f - 0.0050f * t, 0.0160f - 0.0072f * t + 0.0050f * (float)Math.Exp(-t * 14)) * (1 + 0.035f * Sn(t * 13 + m)), rib, false, 0, 1, 30, 165); g.Ball(bone, b.P(0.02f, m), 0.0185f, 0.9f); g.Ball(bone, b.P(0.995f, m), 0.0088f, 1.2f); // head and end of the rib
                b.Limb(dark, m, t => new Vector2(0.0024f, 0.0024f), null, false, 0.10f, 0.72f); if (g.Fine) { g.Tube(old, b.Way(m, 0.10f, 0.86f, 20, t => new Vector2(0.0062f - 0.002f * t, -0.0060f + 0.003f * t)), t => 0.0024f, 5); // the groove where a vessel ran
                    for (int i = 0; i < 4; i++) { float t = 0.26f + 0.15f * i + (m > 0 ? 0 : 0.06f), x = i % 2 == 0 ? 1 : -1; for (int k = 0; k < 3; k++) g.Tube(dark, b.P(t, m, x * 0.0078f, 0.009f - 0.006f * k), b.P(t + 0.022f, m, x * 0.0076f, 0.005f - 0.006f * k), 0.0009f, 0.0007f, 4); } } // tooth marks
                // threads of gristle hold rib and spine
                for (int i = 0; i < (g.Fine ? 7 : 3); i++) { float a = i * 0.9f; g.Tube(red, BwLine(g, 9, V(0.014f * Sn(a), m * 0.022f, 0.014f * Cs(a)), V(0.021f * Sn(a + 0.6f), m * 0.042f, 0.010f + 0.020f * Cs(a + 0.6f)), b.P(0.16f + 0.05f * (i % 3), m, 0.009f * Sn(a + 1.1f), 0.012f * Cs(a + 1.1f))), t => 0.0034f * (1.05f - 0.6f * t), 6); }
                g.Tube(red, b.Way(m, 0.86f, 0.99f, 26, t => new Vector2(0.0076f * Sn(t * 240), 0.0088f * Cs(t * 240))), t => 0.0021f, 5);
            });
            // five vertebrae: the middle three are the grip, worn smooth, their spines look forward
            for (int i = -2; i <= 2; i++) { float y = i * 0.0205f; g.Tube(i == 0 ? old : bone, new[] { V(0, y - 0.0088f, 0), V(0, y - 0.0066f, 0), V(0, y + 0.0066f, 0), V(0, y + 0.0088f, 0) }, t => t < 0.1f || t > 0.9f ? 0.0118f : 0.0142f - 0.0022f * Sn(t * 3.14f), 12); g.Ball(dark, V(0, y + 0.0102f, 0), 0.0108f, 0.35f); if (Math.Abs(i) == 2 || g.Fine) { g.Horn(old, V(0, y, 0.011f), V(0, i * 0.16f, 1).normalized, V(0, 0.25f * i, 0), Math.Abs(i) == 2 ? 0.040f : 0.018f, 0.0056f, 0, 6); if (Math.Abs(i) == 2) foreach (float x in new[] { -1f, 1 }) g.Horn(old, V(x * 0.010f, y, 0.003f), V(x, 0.1f * i, 0.25f).normalized, V(0, 0.2f * i, -0.2f), 0.022f, 0.0050f, 0, 6); } }
            g.Ball(marrow, V(0, 0, 0.030f), 0.0048f); if (g.Fine) { g.Wrap(wrap, V(0, -0.034f, 0), V(0, -0.012f, 0), 0.0150f, 3, 0.0042f); g.Sheet(wrap, 2, 7, (u, v) => V(0.013f + 0.004f * Sn(v * 5), -0.034f - 0.050f * v, -0.006f + 0.010f * (u - 0.5f) + 0.006f * Sn(v * 7)), (u, v) => 0.8f + 0.2f * Sn(v * 40)); }
            b.String(red, 0.0024f, dark, b.P(0.95f, 1), b.P(0.95f, -1)); b.Arrow(old, bone, -1, h => { g.Tube(bone, new[] { h - V(0, 0, 0.012f), h + V(0, 0, 0.004f), h + V(0, 0, 0.016f), h + V(0, 0, 0.078f) }, t => t < 0.1f ? 0.0050f : t < 0.4f ? 0.0092f : t < 0.7f ? 0.0100f : 0.0006f, 5, true); g.Wrap(red, h - V(0, 0, 0.022f), h + V(0, 0, 0.002f), 0.0064f, 5, 0.0018f, 0.0018f); }, 0.0050f); b.OnArrow(n => { g.Ball(bone, n + V(0, 0.0030f, 0.004f), 0.0060f); g.Ball(bone, n + V(0, -0.0030f, 0.004f), 0.0060f); for (int i = 0; i < 5; i++) foreach (float m in new[] { -1f, 1 }) BwSpike(g, bone, n + V(0, 0, 0.030f + 0.014f * i), V(0, m, -0.8f).normalized, V(0, 0, -0.35f), 0.024f - 0.003f * i, 0.0023f, 5, 4); }); b.Done(); // a fish-spine of fingers for feathers
        }

        /// <summary>From logs of the Woodland Labyrinth: each limb is one great leaf on its rib of wood, veined and a little curled, the string a tendril, and what it shoots are leaves.</summary>
        [Relic("Leaf Bow")]
        private static void BwLeaves(Forge g)
        {
            int bark = g.Mat(Stuff.Wood, 0x8A4E1C, 0.9f), wood = g.Mat(Stuff.Wood, 0xC47A34, 1.1f), leaf = g.Mat(Stuff.Leaf, 0xB4651E, 1.1f), young = g.Mat(Stuff.Leaf, 0xA8D034, 1.1f), vine = g.Mat(Stuff.Leaf, 0x5E8A16, 1), vein = g.Mat(Stuff.Wood, 0xD8C878, 1.1f), bud = g.Mat(Stuff.Glow, 0xD8FF6A, 1, 0.9f), moss = g.Mat(Stuff.Fur, 0x5A7A24);
            var b = new BwBow(g, new[] { 0.032f, 0.004f, 0.090f, 0.036f, 0.165f, 0.034f, 0.240f, -0.002f, 0.300f, -0.058f, 0.330f, -0.100f });
            b.Both(m =>
            {
                b.Limb(bark, m, t => new Vector2(0.0135f - 0.0090f * t, 0.0135f - 0.0088f * t) * (1 + 0.06f * Sn(t * 19)), Ring(g.Fine ? 14 : 7, a => 1 + 0.10f * Sn(a * 4 + 1)), false, 0, 1, 30); b.Limb(wood, m, t => new Vector2(0.0040f, 0.0040f), null, false, 0.1f, 0.2f);
                // the leaf: its two halves stand out from the rib, forward and back, serrated
                float Wide(float v) => 0.056f * Sure.Powf(Math.Max(0, Sn(Math.Min(1, 0.03f + v * 0.985f) * 3.1416f)), 0.8f) * (1.18f - 0.45f * v); foreach (float s in new[] { 1f, -1 }) { float k = s > 0 ? 1 : 0.62f; g.Sheet(s > 0 ? leaf : young, 6, g.Fine ? 40 : 16, (u, v) => { float t = 0.17f + 0.80f * v, w = Wide(v) * k * (1 - (g.Fine ? 0.07f : 0) * Mathf.Repeat(v * 15, 1)) * u; return b.P(t, m, 0.016f * Sn(u * 2.6f) * (0.5f + 0.5f * v) + 0.0025f * Sn(v * 46) * u, s * (0.003f + w)) + b.D(t, m) * (w * 0.42f); }, (u, v) => 0.72f + 0.28f * Mathf.Repeat(v * 7.5f - u * 0.5f, 1)); }
                if (g.Fine) for (int i = 0; i < 7; i++) { float v = 0.10f + 0.115f * i; foreach (float s in new[] { 1f, -1 }) { float w = Wide(v) * (s > 0 ? 0.86f : 0.54f), t = 0.17f + 0.80f * v; g.Tube(vein, BwLine(g, 5, b.P(t, m, 0, s * 0.004f), b.P(t, m, 0.013f, s * w * 0.55f) + b.D(t, m) * (w * 0.42f * 0.55f), b.P(t, m, 0.011f, s * w) + b.D(t, m) * (w * 0.42f)), q => 0.0014f * (1.1f - 0.8f * q), 5); } }
                g.Vines(vine, b.P(0.02f, m), b.P(0.30f, m), 0.0135f, 0.0028f, 2, 1.6f, g.Fine ? young : -1); g.Horn(bark, b.P(0.97f, m), b.D(1, m), b.N(1, m) * 1.2f, 0.034f, 0.0048f, 0, 7); if (g.Fine) { g.Tube(vine, Curve(20, t => b.P(0.99f, m) + b.N(1, m) * (0.010f + 0.016f * t) + V(0.012f * t * Sn(t * 11), 0.012f * t * Cs(t * 11), 0)), t => 0.0014f * (1.1f - t), 5); g.Ball(bud, b.P(0.115f, m, m * 0.013f, 0.004f), 0.0045f, 1.3f); }
            });
            var knot = g.Clay(moss, 0.0046f); foreach (float m in new[] { -1f, 1 }) knot.Lumps.Add(Ball(V(0.003f, m * 0.052f, 0.014f), V(0.0125f, 0.0085f, 0.0100f), 0, 0.008f)); BwGrip(g, g.Mat(Stuff.Leather, 0x5A3A1C), g.Mat(Stuff.Leather, 0x8E6A34), -1);
            g.Leaf(young, V(0.006f, 0.046f, 0.014f), V(0.25f, 0.55f, 1), 0.052f); g.Leaf(young, V(0.004f, -0.046f, 0.014f), V(0.2f, -0.5f, 1), 0.046f); b.String(vine, 0.0018f, young); b.Knots(vine, 0.0056f);
            b.Shaft = 0.49f; b.Arrow(vine, young, -1, h => { foreach (float s in new[] { 1f, -1 }) g.Sheet(s > 0 ? young : leaf, 4, 14, (u, v) => h + V(-0.004f * u, s * u * 0.021f * Sure.Powf(Sn((0.04f + 0.95f * v) * 3.1416f), 0.75f) * (1.25f - 0.5f * v), -0.020f + 0.100f * v), (u, v) => 0.8f + 0.2f * Mathf.Repeat(v * 6 - u * 0.6f, 1)); g.Tube(vein, h - V(0, 0, 0.020f), h + V(0, 0, 0.082f), 0.0019f, 0.0004f, 6); }, 0.0030f); b.OnArrow(n => { for (int i = 0; i < 4; i++) { float s = i % 2 == 0 ? 1 : -1; g.Leaf(i < 2 ? leaf : young, n + V(0, 0, 0.060f - 0.018f * (i / 2)), V(0.3f * (i - 1.5f), s, -0.9f), 0.036f); } }); b.Done();
        }
    }
}
