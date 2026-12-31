using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The fifteen tiered katanas: one family, from a rusted find with a rag for a grip to the sword heaven gives away. Each step adds something: a true guard, silk, a temper line, engraving, inlay, a soul.
    public static partial class Sculptor
    {
        private static Func<float, float> KtThick(float h) => t => h * (1.05f - 0.25f * t);

        /// <summary>Tier 0: dug out of a field. Pitted, notched, its point gone, half the grip rotted off the tang.</summary>
        [Relic("Rusty Katana", 0.64f)]
        private static void KtRusty(Forge g)
        {
            int rust = g.Mat(Stuff.Stone, 0x7A4E2C, 1.0f, 0, 2.2f), dull = KtTint(g, 0x9A8470), dark = g.Mat(Stuff.Steel, 0x45342A, 0.7f, 0, 2), iron = g.Mat(Stuff.Steel, 0x55504A, 0.6f, 0, 2), rag = g.Mat(Stuff.Cloth, 0x6E6A62, 0.8f), wood = g.Mat(Stuff.Wood, 0x4C3622, 0.8f);
            float Bite(float t) { float b = 0; foreach (var (at, deep, w) in new[] { (0.17f, 0.0035f, 0.012f), (0.34f, 0.0062f, 0.016f), (0.41f, 0.0030f, 0.007f), (0.63f, 0.0050f, 0.010f), (0.78f, 0.0070f, 0.020f) }) { float d = (t - at) / w; b += deep * (float)Math.Exp(-d * d); } return b + 0.0006f * Sn(t * 90) + 0.0005f * Sn(t * 211); }
            var front = KtEdge(0.0132f, 0.0120f, 0.03f); KtBlade(g, rust, dull, dark, 0.070f, 0.500f, t => t > 0.985f ? front(0.97f) - 0.010f - 0.2f * (t - 0.985f) : front(Math.Min(t, 0.97f)) - Bite(t), KtSpine(0.0120f), KtThick(0.0042f), KtBend(0.046f), t => 0.42f + 0.20f * Sn(t * 23) + 0.12f * Sn(t * 61), -1, 96, 0.3f, 20);
            KtGuard(g, iron, dark, a => 0.0265f + 0.0010f * Sn(a * 3) - (a > 1.9f && a < 2.4f ? 0.006f : 0), KtTop, 0.0050f, null, 40, 0.0006f); g.Loft(dark, Rise(2, KtTop + 0.004f, KtTop + 0.018f), t => new Vector2(0.0150f, 0.0062f), Statue.Edge6, Vector3.forward, true);
            g.Loft(dark, Rise(4, KtFoot - 0.006f, 0.02f), t => new Vector2(0.0098f, 0.0036f), Statue.Edge6, Vector3.forward, true); g.Loft(wood, Rise(5, -0.092f, KtTop - 0.001f), t => KtHalf * (0.93f + 0.07f * t), Statue.Circle(g.N(12)), Vector3.forward); KtStrap(g, rag, -0.116f, 0.042f, 13.5f, 0.0062f, 1.02f, 0.0016f, 0.05f);
            if (g.Fine) { KtRibbon(g, rag, 14, t => V(0.009f + 0.004f * Sn(t * 7), -0.124f - 0.050f * t, 0.006f + 0.012f * Sn(t * 4)), V(0, 0.3f, 1).normalized, 0.0100f, 0.7f); foreach (float m in new[] { -1f, 1 }) g.Loft(iron, new[] { V(m * 0.003f, KtFoot + 0.004f, 0), V(m * 0.0048f, KtFoot + 0.004f, 0) }, t => Vector2.one * 0.0026f, Statue.Circle8, Vector3.up, true); }
        }

        /// <summary>Tier 1: for practice. Four staves of bamboo in a leather sleeve, laced to a yellow string, with a leather cap.</summary>
        [Relic("Kendo Stick", 0.66f)]
        private static void KtKendo(Forge g)
        {
            int cane = g.Mat(Stuff.Wood, 0xC8803A, 1.25f, 0, 1.5f), node = g.Mat(Stuff.Wood, 0x8A4A1C, 1.0f), hide = g.Mat(Stuff.Leather, 0xD8C09A, 0.9f), dark = g.Mat(Stuff.Leather, 0x5A2E14, 0.9f), cord = g.Mat(Stuff.Cloth, 0xE0B040, 1.0f);
            float R(float t) => 0.0112f - 0.0040f * t; for (int i = 0; i < 4; i++) { float a = (i + 0.5f) * Tau / 4; var d = V(Sn(a), 0, Cs(a)); g.Tube(cane, g.Way(20, t => V(0, Mathf.Lerp(0.055f, 0.515f, t), 0) + d * (R(t) * 0.62f)), t => R(t) * 0.66f, 10); if (g.Fine) for (int k = 0; k < 4; k++) { float t = 0.14f + 0.24f * k + 0.05f * (i & 1); KtRing(g, node, V(0, Mathf.Lerp(0.055f, 0.515f, t), 0) + d * (R(t) * 0.62f), Vector3.up, R(t) * 0.62f, 0.0011f); } }
            g.Tube(hide, new[] { V(0, 0.500f, 0), V(0, 0.512f, 0), V(0, 0.530f, 0), V(0, 0.536f, 0) }, t => t > 0.9f ? 0.0050f : 0.0094f, 14); KtRing(g, dark, V(0, 0.502f, 0), Vector3.up, 0.0094f, 0.0014f); g.Wrap(hide, V(0, 0.375f, 0), V(0, 0.397f, 0), 0.0095f, 4, 0.0030f, 0.0014f); g.Tube(cord, new[] { V(0, 0.505f, -0.0098f), V(0, 0.386f, -0.0118f), V(0, 0.075f, -0.0150f) }, t => 0.0011f, 6);
            KtGuard(g, hide, dark, a => 0.0280f, KtTop - 0.002f, 0.0085f, null, 40, 0.0010f); KtRing(g, dark, V(0, KtTop + 0.012f, 0), Vector3.up, 0.0140f, 0.0042f);
            g.Loft(hide, Rise(8, KtFoot - 0.010f, KtTop - 0.002f), t => KtHalf * 1.09f * (t < 0.03f ? 0.8f : 1), Statue.Circle(g.N(16)), Vector3.forward); KtRing(g, dark, V(0, KtFoot - 0.002f, 0), Vector3.up, 0.0122f, 0.0016f); if (g.Fine) { for (int i = 0; i < 12; i++) { float y = -0.112f + 0.013f * i; g.Tube(dark, V(-0.0030f, y, 0.0117f), V(0.0030f, y + 0.007f, 0.0117f), 0.0008f, 0.0008f, 5); g.Tube(dark, V(0.0030f, y, 0.0117f), V(-0.0030f, y + 0.007f, 0.0117f), 0.0008f, 0.0008f, 5); } KtRibbon(g, dark, 6, t => V(0.0135f + 0.010f * t, 0.386f - 0.034f * t, 0.004f), Vector3.forward, 0.0040f); }
        }

        /// <summary>Tier 2: the first honest one. Clean steel, an iron disc, brown cotton.</summary>
        [Relic("Plain Katana", 0.66f)]
        private static void KtPlain(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0x9A8E88, 0.95f, 0, 3), edge = g.Mat(Stuff.Steel, 0xD8D2CC, 1.15f, 0, 4), iron = KtTint(g, 0x4E4A48), brass = g.Mat(Stuff.Gold, 0x9A7A48, 0.8f), core = g.Mat(Stuff.Bone, 0xCFC4AE, 0.85f), cord = g.Mat(Stuff.Cloth, 0x5C4A3E, 0.9f);
            KtBlade(g, steel, edge, steel, 0.070f, KtEnd, KtEdge(0.0135f, 0.0125f), KtSpine(0.0125f), KtThick(0.0044f), KtBend(0.050f), KtTemper(0, 0.42f, 0, 0)); KtGuard(g, iron, iron, a => 0.0290f); KtCollar(g, brass, iron); KtGrip(g, core, cord); KtCap(g, iron);
        }

        /// <summary>Tier 3: strikes. White silk, a guard of four bolts, and lightning run down the hardened edge.</summary>
        [Relic("Thunder Katana", 0.66f)]
        private static void KtThunder(Forge g)
        {
            int steel = KtTint(g, 0x3C4048), edge = g.Mat(Stuff.Steel, 0xF2F4F8, 1.15f, 0, 4), black = KtTint(g, 0x1C1E24), gold = g.Mat(Stuff.Gold, 0xF0C818, 1.1f), bolt = g.Mat(Stuff.Crystal, 0xFFE418, 1.1f, 0.35f), core = g.Mat(Stuff.Leather, 0x202228, 0.9f), cord = g.Mat(Stuff.Cloth, 0xE4E6EA, 1.0f);
            var lean = KtBend(0.050f); KtBlade(g, steel, edge, black, 0.070f, KtEnd, KtEdge(0.0140f, 0.0122f), KtSpine(0.0122f), KtThick(0.0044f), lean, KtTemper(3, 0.30f, 0.48f, 11), -1, 110);
            float Z(float y) => lean((y - 0.07f) / 0.46f); var zig = new Vector2[9]; for (int i = 0; i < 9; i++) { float y = 0.098f + 0.022f * i; zig[i] = KtP(y, Z(y) - 0.0070f + ((i & 1) == 0 ? 0.0030f : -0.0022f)); } KtInlay(g, bolt, 0.0014f, (y, z) => 0.0042f, zig);
            foreach (int i in new[] { 0, 1, 2, 3 }) { float a = i * Tau / 4 + Tau / 8; var d = V(Sn(a), 0, Cs(a)); var e = V(Cs(a), 0, -Sn(a)); var at = V(0, KtTop + 0.0032f, 0); g.Tube(gold, new[] { at + d * 0.014f, at + d * 0.025f + e * 0.005f, at + d * 0.024f - e * 0.003f, at + d * 0.043f }, t => 0.0044f * (1.02f - t * t), 6, true, 180); } KtGuard(g, black, gold, a => 0.0225f + 0.0015f * Cs(a * 4), KtTop); KtCollar(g, gold, black); KtGrip(g, core, cord, 0, gold); KtCap(g, gold);
        }

        /// <summary>Tier 4: cuts a line as thin as a razor's. Narrow, nearly straight, ruled like a measure along its back.</summary>
        [Relic("Line Kutter Katana", 0.67f)]
        private static void KtLine(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0x8E9096, 1.0f, 0, 4), edge = g.Mat(Stuff.Steel, 0xF4F6FA, 1.25f, 0, 5), black = KtTint(g, 0x17181C), silver = g.Mat(Stuff.Steel, 0xBCC0C8, 1.05f), core = g.Mat(Stuff.Leather, 0x101114, 0.8f), cord = g.Mat(Stuff.Leather, 0x2A2C32, 0.9f), red = g.Mat(Stuff.Crystal, 0xC81E28, 1, 0.3f);
            var lean = KtBend(0.016f); KtBlade(g, steel, edge, black, 0.070f, 0.545f, t => 0.0096f * (1 - 0.10f * t) - (t > 0.955f ? (t - 0.955f) / 0.045f * 0.0172f : 0), KtSpine(0.0090f, 0.10f), KtThick(0.0032f), lean, KtTemper(0, 0.55f, 0, 0), black, 70, 0.34f);
            if (g.Fine) for (int i = 0; i < 27; i++) { float y = 0.100f + 0.0155f * i, z = lean((y - 0.07f) / 0.475f) - 0.0088f; float l = i % 5 == 0 ? 0.0058f : 0.0028f; KtInlay(g, i % 5 == 0 ? black : black, 0.0007f, (a, b) => 0.0030f, KtP(y, z), KtP(y, z + l)); }
            KtGuard(g, black, silver, a => { float s = Math.Abs(Sn(a)), c = Math.Abs(Cs(a)); return Math.Min(0.017f / Math.Max(0.01f, s), 0.027f / Math.Max(0.01f, c)); }, KtTop, 0.0052f, a => { float s = Math.Abs(Sn(a)), c = Math.Abs(Cs(a)); return Math.Min(0.0125f / Math.Max(0.01f, s), 0.0225f / Math.Max(0.01f, c)); }, 96, 0.0004f); KtCollar(g, silver, black, 0.82f);
            KtGrip(g, core, cord, 2); KtCap(g, silver); foreach (float m in new[] { -1f, 1 }) g.Loft(red, new[] { V(m * 0.0060f, 0.079f, 0), V(m * 0.0078f, 0.079f, 0) }, t => Vector2.one * 0.0022f * (1.1f - 0.4f * t), Statue.Circle8, Vector3.up, true);
        }

        /// <summary>Tier 5: old, and black as the hour it is named for. A guard of crescent moons, silk the colour of dried blood.</summary>
        [Relic("Night Edge", 0.66f)]
        private static void KtNight(Forge g)
        {
            int jet = KtTint(g, 0x15161C), edge = g.Mat(Stuff.Steel, 0x767C8C, 1.0f, 0, 4), iron = KtTint(g, 0x38181A), moon = g.Mat(Stuff.Steel, 0xC6CAD6, 1.05f, 0, 3), core = g.Mat(Stuff.Scale, 0x1A1416, 1, 0, 0.3f), cord = g.Mat(Stuff.Cloth, 0x6A1A1C, 0.85f), star = g.Mat(Stuff.Glow, 0xD8E0FF, 0.9f, 0.4f);
            var lean = KtBend(0.056f); KtBlade(g, jet, edge, jet, 0.070f, 0.534f, KtEdge(0.0142f, 0.0125f, 0.10f), KtSpine(0.0125f), KtThick(0.0044f), lean, KtTemper(1, 0.30f, 0.08f, 5), jet, 64);
            foreach (float m in new[] { -1f, 1 }) { g.Tube(iron, g.Way(18, t => { float a = m * (0.35f + 2.45f * t); return V(Sn(a) * 0.020f, KtTop + 0.003f, m * 0 + Cs(a) * 0.034f); }), t => 0.0048f * Sn(0.25f + t * 2.65f), 8); g.Tube(moon, g.Way(18, t => { float a = m * 1.5708f - 1.95f + 3.9f * t; return V(Sn(a) * 0.0105f + m * 0.024f, KtTop + 0.003f, Cs(a) * 0.0125f); }), t => 0.0034f * (float)Sure.Pow(Sn(0.02f + t * 3.10f), 0.8), 8); }
            KtGuard(g, iron, iron, a => 0.0205f + 0.0020f * Cs(a * 2), KtTop); KtCollar(g, moon, jet); KtGrip(g, core, cord, 0, moon); KtCap(g, iron); KtRing(g, moon, V(0, KtFoot - 0.013f, 0), Vector3.right, 0.0052f, 0.0014f);
            if (g.Fine) foreach (var (y, d, r) in new[] { (0.135f, 0.002f, 0.0011f), (0.168f, -0.003f, 0.0008f), (0.19f, 0.003f, 0.0007f), (0.236f, -0.001f, 0.0012f), (0.27f, 0.002f, 0.0007f), (0.31f, -0.003f, 0.0009f), (0.36f, 0.001f, 0.0008f) }) foreach (float m in new[] { -1f, 1 }) g.Loft(star, new[] { V(m * 0.0036f, y, lean((y - 0.07f) / 0.464f) + d), V(m * 0.0045f, y, lean((y - 0.07f) / 0.464f) + d) }, t => Vector2.one * r, Statue.Edge4, Vector3.up, true);
        }

        /// <summary>Tier 6: cooled in the mist of a mountain's top. Blue steel, cloud after cloud along the edge, a guard of rolling cloud.</summary>
        [Relic("Sky Edge", 0.665f)]
        private static void KtSky(Forge g)
        {
            int blue = KtTint(g, 0x4A3CC8), mist = g.Mat(Stuff.Steel, 0xD6D4FF, 1.15f, 0, 4), deep = KtTint(g, 0x2C2290), silver = g.Mat(Stuff.Steel, 0xC2C6D2, 1.05f, 0, 3), core = g.Mat(Stuff.Bone, 0xD8DCE6, 0.9f), cord = g.Mat(Stuff.Cloth, 0x4C4E5C, 0.95f), stone = g.Mat(Stuff.Crystal, 0x7A62FF, 1.1f, 0.4f);
            var lean = KtBend(0.052f); KtBlade(g, blue, mist, deep, 0.070f, 0.535f, KtEdge(0.0145f, 0.0125f), KtSpine(0.0125f), KtThick(0.0045f), lean, KtTemper(4, 0.48f, 0.34f, 7), deep, 110);
            // clouds: three curls a side round a plate
            KtGuard(g, silver, silver, a => 0.0235f + 0.0042f * (float)Math.Abs(Math.Sin(a * 3)), KtTop, 0.0060f, null, 96); for (int i = 0; i < 6; i++) { float a = i * Tau / 6 + 0.52f; var c = V(Sn(a) * 0.0265f, KtTop + 0.0035f, Cs(a) * 0.0265f); float m = (i & 1) == 0 ? 1 : -1; g.Tube(silver, g.Way(20, t => { float b = a + m * (t * 7.5f - 1.6f), r = 0.0092f * (1 - 0.80f * t); return c + V(Sn(b) * r, 0.0012f, Cs(b) * r); }), t => 0.0030f * (1.05f - 0.55f * t), 7); }
            // a peak engraved above the collar, mist below it
            if (g.Fine) { float Z(float y) => lean((y - 0.07f) / 0.465f); KtInlay(g, silver, 0.0010f, (y, z) => 0.0045f, KtP(0.105f, Z(0.105f) - 0.010f), KtP(0.122f, Z(0.12f) - 0.004f), KtP(0.116f, Z(0.116f) - 0.001f), KtP(0.133f, Z(0.133f) + 0.0015f)); KtInlay(g, silver, 0.0009f, (y, z) => 0.0045f, KtP(0.150f, Z(0.150f) - 0.0085f), KtP(0.162f, Z(0.162f) - 0.005f), KtP(0.174f, Z(0.174f) - 0.0085f), KtP(0.190f, Z(0.190f) - 0.006f)); }
            KtCollar(g, silver, deep); KtGrip(g, core, cord, 0, stone); KtCap(g, silver); KtBall(g, stone, V(0, KtFoot - 0.0125f, 0), 0.0056f);
        }

        /// <summary>Tier 7: a hero's from long ago, and he was strong: twice as broad, two sockets by the guard, a blue sash that has seen the road.</summary>
        [Relic("Buster Katana", 0.68f)]
        private static void KtBuster(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0xB6C4EC, 1.0f, 0, 3), edge = g.Mat(Stuff.Steel, 0xF6FAFF, 1.2f, 0, 4), blue = KtTint(g, 0x5C7CF0), dark = KtTint(g, 0x2A3044), brass = g.Mat(Stuff.Gold, 0xC8A050), core = g.Mat(Stuff.Leather, 0x20242E), cord = g.Mat(Stuff.Leather, 0x4A4E5E, 1.0f), sash = g.Mat(Stuff.Cloth, 0x3C58C8, 1.0f), green = g.Mat(Stuff.Slime, 0x48E0A0, 1.0f, 0.3f), amber = g.Mat(Stuff.Slime, 0xFFB040, 1.0f, 0.3f);
            var lean = KtBend(0.030f); KtBlade(g, steel, edge, blue, 0.074f, 0.550f, t => 0.0275f * (0.80f + 0.20f * Math.Min(1, t * 5)) * (1 + 0.08f * t) - (t > 0.90f ? (float)Sure.Pow((t - 0.90f) / 0.10f, 1.25) * 0.0490f : 0), t => 0.0190f + 0.002f * t, KtThick(0.0062f), lean, KtTemper(1, 0.42f, 0.07f, 6), blue, 70, 0.30f);
            foreach (var (y, s) in new[] { (0.118f, green), (0.150f, amber) }) foreach (float m in new[] { -1f, 1 }) { var at = V(m * 0.0058f, y, 0.001f + lean((y - 0.074f) / 0.476f)); KtRing(g, brass, at, Vector3.right, 0.0082f, 0.0019f); g.Loft(dark, new[] { at, at + V(m * 0.0008f, 0, 0) }, t => Vector2.one * 0.0078f, Statue.Circle(18), Vector3.up, true); KtBall(g, s, at + V(m * 0.0008f, 0, 0), 0.0050f); }
            if (g.Fine) foreach (float y in new[] { 0.36f, 0.372f }) { float z = lean((y - 0.074f) / 0.476f); KtInlay(g, dark, 0.0010f, (a, b) => 0.0050f, KtP(y, z + 0.017f), KtP(y + 0.016f, z + 0.002f)); } // it has been hit, too
            g.Clay(dark, 0.0040f).Lumps.AddRange(new[] { Box(V(0, KtTop + 0.008f, 0.002f), V(0.0120f, 0.0085f, 0.0330f), 0.003f, 0), Box(V(0, KtTop + 0.008f, 0.036f), V(0.0145f, 0.0110f, 0.0055f), 0.003f, 0, 0.003f), Box(V(0, KtTop + 0.008f, -0.032f), V(0.0145f, 0.0110f, 0.0055f), 0.003f, 0, 0.003f) }); foreach (float m in new[] { -1f, 1 }) foreach (float z in new[] { -0.016f, 0.020f }) KtBall(g, brass, V(m * 0.0118f, KtTop + 0.008f, z), 0.0030f);
            KtGrip(g, core, cord, 1); KtCap(g, brass, KtFoot, 1.08f); KtStrap(g, sash, 0.0515f, 0.0590f, 2, 0.0050f, 1.24f, 0.0018f); foreach (float m in new[] { -1f, 1 }) KtRibbon(g, sash, 16, t => V(0.0130f * m + 0.010f * t, 0.0560f + 0.009f * m * t + 0.004f * Sn(t * 7 + m), -0.010f - 0.072f * t), V(0.25f, 1, 0.2f).normalized, 0.0140f, 0.35f);
        }

        /// <summary>Tier 8: made in hell's own flame. A crack of embers down the blade, barbs on its back, a horned mask for a guard.</summary>
        [Relic("Demon Edge", 0.67f)]
        private static void KtDemon(Forge g)
        {
            int red = KtTint(g, 0xB41010), edge = g.Mat(Stuff.Steel, 0xFF6A50, 1.0f, 0, 4), black = KtTint(g, 0x140C0C), ember = g.Mat(Stuff.Glow, 0xFF5A14, 1.0f, 0.9f), core = g.Mat(Stuff.Leather, 0x0C0808), cord = g.Mat(Stuff.Leather, 0x241416, 1.1f), horn = g.Mat(Stuff.Horn, 0x2A1614, 1.1f), iron = KtTint(g, 0x3A1212), fang = g.Mat(Stuff.Bone, 0xE0D0B0);
            var lean = KtBend(0.058f); float Barb(float t) { if (t < 0.08f || t > 0.86f) return 0; float q = (t - 0.08f) / 0.13f; q -= (float)Math.Floor(q); return 0.0105f * (q < 0.86f ? (float)Sure.Pow(q / 0.86f, 2.4) : (1 - q) / 0.14f); } KtBlade(g, red, edge, black, 0.070f, 0.538f, KtEdge(0.0150f, 0.0125f, 0.11f), t => KtSpine(0.0120f)(t) + Barb(t), KtThick(0.0046f), lean, KtTemper(3, 0.28f, 0.36f, 9), -1, 130, 0.42f);
            var crack = new Vector2[15]; for (int i = 0; i < 15; i++) { float y = 0.092f + 0.0245f * i; crack[i] = KtP(y, lean((y - 0.07f) / 0.468f) - 0.0005f + 0.0026f * Sn(i * 2.4f)); } KtInlay(g, ember, 0.0015f, (y, z) => 0.0044f, crack); if (g.Fine) for (int i = 1; i < 14; i += 2) KtInlay(g, ember, 0.0009f, (y, z) => 0.0042f - 0.0010f * Math.Abs(z - crack[i].y) / 0.008f, crack[i], KtP(crack[i].x + 0.008f, crack[i].y + 0.0055f), KtP(crack[i].x + 0.016f, crack[i].y + 0.0050f));
            // the mask looks out on both sides, its horns are the guard
            var mask = g.Clay(iron, 0.0030f); foreach (float m in new[] { -1f, 1 }) { mask.Lumps.Add(Ball(V(m * 0.004f, KtTop + 0.008f, 0), V(0.0110f, 0.0150f, 0.0165f), 0, 0.004f)); mask.Lumps.Add(Ball(V(m * 0.0155f, KtTop + 0.006f, 0), V(0.0050f, 0.0040f, 0.0034f), 0, 0.004f)); foreach (float q in new[] { -1f, 1 }) { mask.Lumps.Add(Cone(V(m * 0.0130f, KtTop + 0.0105f, q * 0.0030f), V(m * 0.0125f, KtTop + 0.0170f, q * 0.0125f), 0.0028f, 0.0022f, 0, 0.002f)); mask.Lumps.Add(Cut(Ball(V(m * 0.0150f, KtTop + 0.0095f, q * 0.0070f), V(0.0040f, 0.0026f, 0.0036f), 0), 0.001f)); mask.Lumps.Add(Ball(V(m * 0.0115f, KtTop + 0.0020f, q * 0.0085f), V(0.0045f, 0.0040f, 0.0050f), 0, 0.003f)); KtBall(g, ember, V(m * 0.0126f, KtTop + 0.0092f, q * 0.0070f), 0.0022f, 0.7f); g.Horn(fang, V(m * 0.0135f, KtTop - 0.0008f, q * 0.0060f), V(m * 0.15f, 1, 0).normalized, Vector3.zero, 0.0090f, 0.0017f, 0, 7); } mask.Lumps.Add(Cut(Box(V(m * 0.0150f, KtTop + 0.0002f, 0), V(0.0045f, 0.0020f, 0.0085f), 0.001f, 0), 0.001f)); g.Horn(horn, V(0, KtTop + 0.013f, m * 0.0120f), V(0, 0.35f, m).normalized, V(0, 0.95f, -m * 0.25f), 0.040f, 0.0064f, 44); }
            g.Loft(black, Rise(3, KtTop - 0.013f, KtTop), t => new Vector2(0.0160f, 0.0115f), Statue.Circle(16), Vector3.forward, true); KtGrip(g, core, cord, 0, fang); KtCap(g, black); g.Horn(horn, V(0, KtFoot - 0.010f, 0), V(0, -1, 0), V(0, 0, 0.5f), 0.022f, 0.0066f, 30);
        }

        /// <summary>Tier 9: the eye in its hilt is of crystal and does not sleep.</summary>
        [Relic("Jewel Eye Katana", 0.67f)]
        private static void KtJewelEye(Forge g)
        {
            int violet = KtTint(g, 0x4C2E9C), edge = g.Mat(Stuff.Steel, 0xCBB8FF, 1.1f, 0, 4), dark = KtTint(g, 0x1E1034), gold = g.Mat(Stuff.Gold, 0xC89A50, 0.95f), white = g.Mat(Stuff.Slime, 0xE8D8F4, 1.0f, 0.1f), iris = g.Mat(Stuff.Crystal, 0xF01C8C, 1.2f, 0.7f), pupil = g.Mat(Stuff.Steel, 0x08040C, 0.5f), core = g.Mat(Stuff.Scale, 0x2A1A48, 1.0f, 0, 0.3f), cord = g.Mat(Stuff.Cloth, 0x1C1030, 1.1f), vein = g.Mat(Stuff.Crystal, 0xF02C98, 1.0f, 0.45f);
            var lean = KtBend(0.052f); KtBlade(g, violet, edge, dark, 0.092f, 0.540f, KtEdge(0.0150f, 0.0128f, 0.09f), KtSpine(0.0128f), KtThick(0.0046f), lean, KtTemper(2, 0.30f, 0.26f, 9), dark, 110);
            // lids of gold holding the eye, lashes for a guard
            float y0 = KtTop + 0.019f; foreach (float m in new[] { -1f, 1 }) { g.Eye(white, iris, pupil, gold, V(m * 0.0040f, y0, 0), V(m, 0, 0), 0.0135f, true); if (g.Fine) for (int i = 0; i < 6; i++) { float a = i * 1.05f; g.Tube(vein, new[] { V(m * 0.0150f, y0 + 0.007f * Cs(a), 0.007f * Sn(a)), V(m * 0.0128f, y0 + 0.0105f * Cs(a + 0.2f), 0.0105f * Sn(a + 0.2f)) }, t => 0.0005f, 4); } } KtRing(g, gold, V(0, y0, 0), Vector3.right, 0.0165f, 0.0052f);
            for (int i = 0; i < 5; i++) foreach (float m in new[] { -1f, 1 }) { float a = 0.62f + 0.42f * i; var d = V(0, Cs(a), m * Sn(a)); g.Horn(gold, V(0, y0, 0) + d * 0.0165f, d, V(0, 0.35f, 0), 0.030f - 0.004f * Math.Abs(i - 2), 0.0034f, 0, 7); } g.Loft(gold, Rise(4, KtTop - 0.016f, KtTop + 0.007f), t => new Vector2(0.0162f, 0.0116f) * (1 - 0.18f * t), Statue.Circle(16), Vector3.forward, true);
            if (g.Fine) { float Z(float y) => lean((y - 0.092f) / 0.448f); foreach (float o in new[] { 0f, 0.055f, 0.11f }) KtInlay(g, vein, 0.0010f, (y, z) => 0.0046f, KtP(0.125f + o, Z(0.125f + o) - 0.0015f), KtP(0.140f + o, Z(0.14f + o) + 0.0020f), KtP(0.155f + o, Z(0.155f + o) - 0.0015f), KtP(0.140f + o, Z(0.14f + o) - 0.0050f), KtP(0.125f + o, Z(0.125f + o) - 0.0015f)); }
            KtGrip(g, core, cord, 0, gold); KtCap(g, gold); g.Gem(vein, V(0, KtFoot - 0.014f, 0), 0.0062f, 0.016f);
        }

        /// <summary>Tier 10: a great blade of the master who signs with one stroke. White steel, clove buds along the edge, a chrysanthemum guard, a silver tassel.</summary>
        [Relic("Ichimonji", 0.68f)]
        private static void KtIchimonji(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0xAEB2BA, 1.0f, 0, 4), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.25f, 0, 5), back = g.Mat(Stuff.Steel, 0x7E828C, 0.95f, 0, 4), silver = g.Mat(Stuff.Steel, 0xD2D4DA, 1.1f, 0, 3), dark = KtTint(g, 0x3A3C44), gold = g.Mat(Stuff.Gold, 0xD8B25C), core = g.Mat(Stuff.Bone, 0xF0ECE2), cord = g.Mat(Stuff.Cloth, 0x5C5E68, 1.0f), silk = g.Mat(Stuff.Hair, 0xD8DAE2, 1.0f);
            var lean = KtBend(0.060f); KtBlade(g, steel, edge, back, 0.070f, 0.552f, KtEdge(0.0148f, 0.0128f, 0.08f), KtSpine(0.0128f, 0.24f), KtThick(0.0046f), lean, KtTemper(2, 0.26f, 0.44f, 17), back, 140);
            KtGuard(g, dark, silver, a => 0.0300f + 0.0016f * (float)Math.Abs(Math.Cos(a * 8)), KtTop, 0.0060f, null, 128); if (g.Fine) for (int i = 0; i < 16; i++) { float a = i * Tau / 16; var d = V(Sn(a), 0, Cs(a)); foreach (float q in new[] { -0.0008f, 0.0066f }) g.Tube(silver, new[] { V(0, KtTop + q, 0) + d * 0.0125f, V(0, KtTop + q, 0) + d * 0.020f, V(0, KtTop + q, 0) + d * 0.0262f }, t => 0.0010f + 0.0018f * t, 7); }
            // the one stroke, in gold
            { float y = 0.150f, z = lean((y - 0.07f) / 0.482f) - 0.0005f; KtInlay(g, gold, 0.0018f, (a, b) => 0.0040f, KtP(y - 0.026f, z - 0.0012f), KtP(y - 0.020f, z), KtP(y + 0.018f, z + 0.0003f), KtP(y + 0.026f, z + 0.0024f)); }
            KtCollar(g, gold, dark); KtGrip(g, core, cord, 0, gold); KtCap(g, silver); KtRing(g, silver, V(0, KtFoot - 0.0135f, 0), Vector3.right, 0.0050f, 0.0013f); KtTassel(g, silk, gold, V(0, KtFoot - 0.018f, 0), V(0.05f, -1, 0.35f), 0.060f);
        }

        /// <summary>Tier 11: it hungers. Fangs for a guard, a throat of violet light down the blade, an edge that ripples like something swallowing.</summary>
        [Relic("Muramasa", 0.685f)]
        private static void KtMuramasa(Forge g)
        {
            int steel = KtTint(g, 0x5A54C8), edge = g.Mat(Stuff.Steel, 0xC4C2FF, 1.1f, 0, 4), dark = KtTint(g, 0x1A0F3A), throat = g.Mat(Stuff.Crystal, 0x8A2CF0, 1.1f, 0.7f), fang = g.Mat(Stuff.Bone, 0xD8C8E8), gum = g.Mat(Stuff.Hide, 0x4A1070, 1.0f), core = g.Mat(Stuff.Scale, 0x140A28, 1, 0, 0.28f), cord = g.Mat(Stuff.Leather, 0x5A1CA0, 1.0f), blood = g.Mat(Stuff.Slime, 0x8C0A3C, 1.0f, 0.1f), silver = g.Mat(Stuff.Steel, 0x8C88B4, 1.0f);
            var lean = KtBend(0.062f); var f = KtEdge(0.0150f, 0.0130f, 0.13f); KtBlade(g, steel, edge, dark, 0.066f, 0.555f, t => f(t) + 0.0030f * Sn(t * 38) * Mathf.Clamp01((0.95f - t) * 6) * (0.4f + t), t => KtSpine(0.0130f)(t) + 0.0016f * Sn(t * 38 + 1.5f) * Mathf.Clamp01((0.95f - t) * 6), KtThick(0.0048f), lean, KtTemper(1, 0.36f, 0.16f, 12), throat, 104, 0.42f, 34, null, (0.05f, 0.86f));
            // jaws that hold the blade
            var jaw = g.Clay(gum, 0.0034f); jaw.Lumps.Add(Box(V(0, KtTop + 0.004f, 0), V(0.0145f, 0.0060f, 0.0200f), 0.005f, 0)); foreach (float m in new[] { -1f, 1 }) { jaw.Lumps.Add(Cone(V(0, KtTop + 0.004f, m * 0.017f), V(0, KtTop + 0.026f, m * 0.034f), 0.0095f, 0.0050f, 0, 0.008f, -1, 0.9f)); jaw.Lumps.Add(Cone(V(0, KtTop + 0.026f, m * 0.034f), V(0, KtTop + 0.052f, m * 0.031f), 0.0050f, 0.0020f, 0, 0.004f)); for (int i = 0; i < 4; i++) foreach (float x in new[] { -1f, 1 }) { var o = V(x * 0.0050f, KtTop + 0.013f + 0.0095f * i, m * (0.0245f + 0.0033f * i - 0.0012f * i * i)); g.Horn(fang, o, V(-x * 0.2f, 0.35f, -m).normalized, V(0, 0.4f, 0), 0.0155f - 0.0018f * i, 0.0030f, 0, 7); } g.Horn(fang, V(0, KtTop + 0.050f, m * 0.0315f), V(0, 1, m * 0.10f).normalized, V(0, 0, -m * 0.55f), 0.026f, 0.0036f, 0, 8); foreach (float q in new[] { -1f, 1 }) KtBall(g, throat, V(m * 0.0135f, KtTop + 0.0055f, q * 0.0085f), 0.0034f, 0.55f); }
            g.Loft(silver, Rise(3, KtTop - 0.016f, KtTop - 0.001f), t => new Vector2(0.0162f, 0.0116f), Statue.Circle(18), Vector3.forward, true); KtGrip(g, core, cord, 0, silver); KtCap(g, silver); for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Horn(fang, V(Sn(a) * 0.006f, KtFoot - 0.009f, Cs(a) * 0.009f), V(Sn(a) * 0.45f, -1, Cs(a) * 0.45f).normalized, V(-Sn(a), 0, -Cs(a)) * 0.6f, 0.018f, 0.0032f, 0, 7); } KtBall(g, throat, V(0, KtFoot - 0.014f, 0), 0.0050f);
            if (g.Fine) { g.Drips(blood, new[] { V(0.001f, 0.36f, lean(0.60f) + 0.0125f), V(0.001f, 0.46f, lean(0.80f) + 0.0118f) }, 5, 0.020f, 0.0022f); foreach (float o in new[] { 0.21f, 0.30f, 0.39f }) { float z = lean((o - 0.066f) / 0.489f); KtInlay(g, dark, 0.0011f, (a, b) => 0.0046f, KtP(o - 0.012f, z + 0.0010f), KtP(o, z + 0.0036f), KtP(o + 0.004f, z), KtP(o + 0.018f, z + 0.0032f)); } }
        }

        /// <summary>Tier 12: Masamune's, that cuts nobody who does not deserve it. A rising sun on wings, gold in the groove, blue silk and a drop of clear water.</summary>
        [Relic("Masamune", 0.69f)]
        private static void KtMasamune(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0xE8E8E4, 1.05f, 0, 4), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.3f, 0, 5), light = g.Mat(Stuff.Gold, 0xFFE860, 1.2f, 0.12f), gold = g.Mat(Stuff.Gold, 0xE8BC40, 1.05f), feather = g.Mat(Stuff.Feather, 0xF4F0DC, 1.05f), blue = g.Mat(Stuff.Cloth, 0x1468D8, 1.0f), dark = KtTint(g, 0x123C74), water = g.Mat(Stuff.Slime, 0x28D8F8, 1.1f, 0.5f), core = g.Mat(Stuff.Bone, 0xF6F2E6), silk = g.Mat(Stuff.Hair, 0x2C86F0, 1.0f);
            var lean = KtBend(0.056f); KtBlade(g, steel, edge, light, 0.070f, 0.562f, KtEdge(0.0152f, 0.0130f, 0.09f), KtSpine(0.0130f, 0.22f), KtThick(0.0048f), lean, KtTemper(1, 0.44f, 0.14f, 6), light, 120);
            // the sun and its wings
            float y0 = KtTop + 0.004f; KtGuard(g, gold, gold, a => 0.0215f + 0.0022f * (float)Math.Abs(Math.Cos(a * 6)), KtTop, 0.0068f, null, 96); foreach (float m in new[] { -1f, 1 }) { g.Bone = 0; g.Wing(feather, gold, V(0, y0 + 0.002f, m * 0.0165f), V(0, 0.030f, m * 0.046f), V(0, 0.026f, m * 0.006f), g.Fine ? 9 : 5, 0.0042f); g.Wing(light, gold, V(0, y0 + 0.000f, m * 0.0155f), V(0, 0.012f, m * 0.040f), V(0, 0.015f, m * 0.004f), g.Fine ? 7 : 4, 0.0034f); }
            foreach (float m in new[] { -1f, 1 }) { g.Loft(gold, new[] { V(m * 0.0070f, y0 + 0.016f, 0), V(m * 0.0092f, y0 + 0.016f, 0) }, t => Vector2.one * 0.0088f * (1 - 0.1f * t), KtRound(32, a => 1 + 0.22f * Cs(a * 8)), Vector3.up, true, 180); KtBall(g, water, V(m * 0.0088f, y0 + 0.016f, 0), 0.0050f, 1); }
            if (g.Fine) { float Z(float y) => lean((y - 0.07f) / 0.492f); foreach (float o in new[] { 0.135f, 0.185f, 0.235f }) { KtInlay(g, gold, 0.0011f, (a, b) => 0.0047f, KtP(o, Z(o) - 0.0010f), KtP(o + 0.012f, Z(o) + 0.0028f), KtP(o + 0.026f, Z(o + 0.026f) + 0.0010f), KtP(o + 0.034f, Z(o + 0.034f) - 0.0005f)); KtInlay(g, gold, 0.0011f, (a, b) => 0.0047f, KtP(o + 0.006f, Z(o) - 0.0030f), KtP(o + 0.018f, Z(o + 0.018f) - 0.0012f), KtP(o + 0.030f, Z(o + 0.03f) - 0.0026f)); } }
            KtCollar(g, gold, dark); KtGrip(g, core, blue, 0, gold); KtCap(g, gold); KtBall(g, water, V(0, KtFoot - 0.0150f, 0), 0.0066f); KtRing(g, gold, V(0, KtFoot - 0.0150f, 0), Vector3.up, 0.0068f, 0.0012f); KtTassel(g, silk, gold, V(0, KtFoot - 0.0035f, 0.0150f), V(0.05f, -1, 0.30f), 0.062f);
        }

        /// <summary>Tier 13: every master for centuries added his own: folded grain, plum blossom in three golds climbing the blade, a guard of petals in three layers, a seal for each of them.</summary>
        [Relic("Sadamune", 0.695f)]
        private static void KtSadamune(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0xD8C8F4, 1.0f, 0, 4), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.3f, 0, 5), violet = g.Mat(Stuff.Crystal, 0xB06CF0, 1.0f, 0.4f), gold = g.Mat(Stuff.Gold, 0xF0A828, 1.05f), red = g.Mat(Stuff.Gold, 0xC86414, 0.95f), pale = g.Mat(Stuff.Gold, 0xFFE8A0, 1.15f), dark = KtTint(g, 0x3A2030), core = g.Mat(Stuff.Bone, 0xFFF4DC), cord = g.Mat(Stuff.Cloth, 0xB4480C, 1.0f), silk = g.Mat(Stuff.Hair, 0xF08C1C, 1.0f), petal = g.Mat(Stuff.Crystal, 0xF4B8E8, 1.1f, 0.3f);
            var lean = KtBend(0.060f); KtBlade(g, steel, edge, violet, 0.070f, 0.568f, KtEdge(0.0156f, 0.0132f, 0.10f), KtSpine(0.0132f, 0.2f), KtThick(0.0050f), lean, KtTemper(2, 0.30f, 0.38f, 13), violet, 110);
            float Z(float y) => lean((y - 0.07f) / 0.498f); var twig = new Vector2[16]; for (int i = 0; i < 16; i++) { float y = 0.098f + 0.0155f * i; twig[i] = KtP(y, Z(y) + 0.0002f + 0.0022f * Sn(i * 1.1f)); } KtInlay(g, red, 0.0014f, (a, b) => 0.0050f, twig);
            if (g.Fine) for (int i = 1; i < 16; i += 2) { var c = twig[i] + KtP(0.003f, (i & 2) == 0 ? 0.0038f : -0.0034f); foreach (float m in new[] { -1f, 1 }) { g.Loft(i % 4 == 1 ? pale : petal, new[] { V(m * 0.0040f, c.x, c.y), V(m * 0.0058f, c.x, c.y) }, t => Vector2.one * (0.0050f - 0.0002f * i) * (1 - 0.12f * t), KtRound(20, a => 0.62f + 0.42f * (float)Math.Abs(Math.Cos(a * 2.5f))), Vector3.up, true, 175); g.Gem(gold, V(m * 0.0056f, c.x, c.y), 0.0014f, 0.0024f, 5); } }
            // petals in three layers
            for (int l = 0; l < 3; l++) { int s = l == 0 ? red : l == 1 ? gold : pale; float r = 0.0345f - 0.0068f * l, y = KtTop + 0.0022f * l; int n = 8 - l; for (int i = 0; i < n; i++) { float a = (i + 0.5f * l) * Tau / n; var d = V(Sn(a), 0, Cs(a)); g.Loft(s, g.Way(8, t => d * Mathf.Lerp(0.010f, r, t) + V(0, y + 0.0060f * t * t, 0)), t => new Vector2(0.0105f * Sn(0.35f + t * 2.55f), 0.0014f), Statue.Edge6, V(Cs(a), 0, -Sn(a)), true, 175); } }
            KtCollar(g, gold, dark, 1.05f, KtTop + 0.004f, 0.024f); if (g.Fine) for (int i = 0; i < 4; i++) foreach (float m in new[] { -1f, 1 }) g.Loft(i % 2 == 0 ? red : pale, new[] { V(m * 0.0064f, KtTop + 0.020f + 0.0052f * i, -0.0040f), V(m * 0.0076f, KtTop + 0.020f + 0.0052f * i, -0.0040f) }, t => Vector2.one * 0.0019f, Statue.Square, Vector3.up, true, 180);
            KtGrip(g, core, cord, 2, pale); KtCap(g, gold); KtRing(g, gold, V(0, KtFoot - 0.0135f, 0), Vector3.right, 0.0055f, 0.0015f); foreach (float m in new[] { -1f, 1 }) KtTassel(g, silk, pale, V(0, KtFoot - 0.0175f, m * 0.002f), V(0.05f, -1, 0.10f + 0.34f * m), 0.056f + 0.008f * m);
        }

        /// <summary>Tier 14: Kusanagi, the grass-cutter, out of heaven. The old leaf-shaped blade; the gale it leads goes round it, reeds bow at its guard, a comma-shaped jewel hangs from it.</summary>
        [Relic("Kusanagi", 0.71f)]
        private static void KtKusanagi(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0xD8F0F8, 1.05f, 0, 4), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.35f, 0.04f, 5), wind = g.Mat(Stuff.Crystal, 0x2CC8C0, 1.1f, 0.45f), teal = KtTint(g, 0x0E7C80), dark = KtTint(g, 0x20242A), silver = g.Mat(Stuff.Steel, 0xC8D8E0, 1.1f, 0, 3), core = g.Mat(Stuff.Scale, 0x3A4248, 1, 0, 0.3f), cord = g.Mat(Stuff.Cloth, 0x16181C, 1.1f), jade = g.Mat(Stuff.Slime, 0x30E0B8, 1.0f, 0.3f), rune = g.Mat(Stuff.Glow, 0x70FFF0, 0.9f, 0.6f), silk = g.Mat(Stuff.Hair, 0x149090, 1.0f);
            var lean = KtBend(0.014f); float Leaf(float t) => 0.0125f * (0.92f + 0.55f * Sn(Mathf.Clamp01((t - 0.12f) / 0.88f) * 3.0f) * (0.4f + 0.8f * t)) * (t < 0.62f ? 1 : 1 - (float)Sure.Pow((t - 0.62f) / 0.38f, 2.6));
            g.Blade(steel, edge, 0.074f, 0.585f, Leaf, Leaf, t => 0.0054f * (1.05f - 0.40f * t) * Math.Min(1, (1.002f - t) * 12), lean, teal, true, 90); if (g.Fine) for (int i = 0; i < 7; i++) { float y = 0.130f + 0.046f * i, z = lean((y - 0.074f) / 0.511f); KtInlay(g, rune, 0.0009f, (a, b) => 0.0034f, KtP(y, z + 0.0016f), KtP(y + 0.007f, z - 0.0016f), KtP(y + 0.014f, z + 0.0016f)); if (i % 2 == 0) KtInlay(g, rune, 0.0009f, (a, b) => 0.0034f, KtP(y + 0.019f, z - 0.0014f), KtP(y + 0.024f, z + 0.0014f)); }
            // the gale: three streamers of it round the blade, growing thin toward the point
            for (int i = 0; i < 3; i++) { float p = i * Tau / 3; float turns = 1.35f; Vector3 W(float t) { float a = p + t * turns * Tau, r = 0.0270f + 0.0075f * Sn(t * 3.1f) - 0.012f * t; return V(Sn(a) * r * 0.62f, Mathf.Lerp(0.088f, 0.455f + 0.03f * i, t), Cs(a) * r + lean(t)); } g.Loft(wind, g.Way(44, W), t => new Vector2(0.0050f, 0.0009f) * (float)Sure.Pow(Sn(0.03f + t * 3.08f), 0.8), Statue.Edge4, Vector3.up, false, 170); }
            // reeds bowing outward for a guard, under a curl of cloud
            KtGuard(g, dark, silver, a => 0.0235f + 0.0020f * Cs(a * 5), KtTop, 0.0064f, null, 80); foreach (float m in new[] { -1f, 1 }) { for (int i = 0; i < 4; i++) { float s = (i - 1.5f) * 0.0045f, l = 0.052f - 0.006f * Math.Abs(i - 1.5f); g.Loft(i % 2 == 0 ? teal : wind, g.Way(12, t => V(s, KtTop + 0.004f + (0.026f - 0.005f * i) * Sn(t * 2.3f) , m * (0.014f + l * t))), t => new Vector2(0.0032f * (1.02f - t), 0.0011f), Statue.Edge4, Vector3.right, true, 170); } g.Tube(silver, g.Way(22, t => { float a = -1.2f + t * 7.2f, r = 0.0110f * (1 - 0.78f * t); return V(0, KtTop + 0.014f + Sn(a) * r, m * (0.0235f + Cs(a) * r)); }), t => 0.0030f * (1.05f - 0.6f * t), 8); }
            KtCollar(g, silver, teal, 0.92f); KtGrip(g, core, cord, 0, jade); KtCap(g, silver); KtRing(g, silver, V(0, KtFoot - 0.020f, 0), Vector3.right, 0.0100f, 0.0022f); for (int i = 0; i < 3; i++) KtBall(g, jade, V(0, KtFoot - 0.020f, 0) + V(0, Cs(i * Tau / 3), Sn(i * Tau / 3)) * 0.0100f, 0.0030f);
            { var o = V(0.002f, KtFoot - 0.052f, 0.012f); g.Tube(cord, new[] { V(0, KtFoot - 0.030f, 0), V(0.001f, KtFoot - 0.038f, 0.006f), o + V(0, 0.008f, 0) }, t => 0.0010f, 5); g.Tube(jade, g.Way(16, t => { float a = 0.2f + t * 4.0f; return o + V(0, Cs(a) * 0.0070f, Sn(a) * 0.0070f); }), t => 0.0058f * (1.05f - 0.88f * t) * (t < 0.08f ? 0.7f : 1), 10); }
        }
    }
}
