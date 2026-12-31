using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Rings with a story, each made for its own. A ring stands upright: hole along z, stone up, face toward -z. The bench is in RelicsRingsBKit.cs.
    public static partial class Sculptor
    {
        // ---- frost and light

        /// <summary>"The ice this item is made of doesn't seem to melt." A shard of Polaris: a blue heart, frozen into clear spars that grew round it, a star of rime on its breast.</summary>
        [Relic("Enchanted Ice Shard", 0.15f)]
        private static void RbIceShard(Forge g)
        {
            var clear = g.RbStone(0xD6ECFF, 0.30f); var ice = g.RbStone(0x5CA8F0, 0.30f, 0.9f); var heart = g.RbStone(0x0A50D8, 0.45f, 0.85f); int rime = g.Mat(Stuff.Glow, 0xF4FBFF, 1, 0.25f), frost = g.Mat(Stuff.Crystal, 0xFFFFFF, 1.1f, 0.35f);
            g.RbSpar(ice, V(0, -0.050f, 0.004f), V(0.02f, 1, 0), 0.128f, 0.0285f, 6, 0.34f, 0.55f); g.RbSpar(clear, V(-0.010f, -0.052f, -0.002f), V(-0.30f, 1, -0.05f), 0.096f, 0.0195f, 6, 0.36f, 0.6f); g.RbSpar(clear, V(0.012f, -0.052f, 0.002f), V(0.38f, 1, 0.05f), 0.088f, 0.0180f, 5, 0.4f, 0.6f);
            for (int i = 0; i < (g.Fine ? 9 : 4); i++) { float a = i * 2.4f + 0.5f; g.RbSpar(i % 3 == 0 ? ice : clear, V(Cs(a) * 0.014f, -0.044f, Sn(a) * 0.012f), V(Cs(a) * 1.2f, 0.75f - 0.25f * (i % 3), Sn(a)), g.Rnd(0.034f, 0.056f), g.Rnd(0.007f, 0.011f), 6, 0.45f, 0.7f); }
            g.RbSpar(clear, V(0, -0.044f, 0), V(0.06f, -1, 0), 0.034f, 0.013f, 5, 0.6f, 1); g.RbSpar(ice, V(0.010f, -0.044f, -0.004f), V(0.5f, -1, -0.1f), 0.022f, 0.007f, 5, 0.6f, 1);
            g.RbCut(heart, V(0.001f, 0.004f, -0.0245f), V(0.05f, 0.1f, -1), 0.0150f, 0.020f, 6, Forge.RbOval(1, 1.35f)); var t0 = Forge.RbLook(V(0.05f, 0.1f, -1), Vector3.up);
            for (int i = 0; i < 6; i++) { float a = i * Tau / 6 + 0.52f; Vector3 c = V(0.001f, 0.004f, -0.0300f), d = t0 * V(Cs(a), Sn(a) * 1.2f, 0), s = t0 * V(-Sn(a), Cs(a), 0); g.RbLine(rime, t => 0.0009f * (1.2f - t), 5, c + d * 0.0165f + V(0, 0, 0.004f), c + d * 0.024f + V(0, 0, 0.007f), c + d * 0.031f + V(0, 0, 0.010f)); if (g.Fine) foreach (float m in new[] { -1f, 1 }) g.RbLine(rime, t => 0.0007f, 5, c + d * 0.022f + V(0, 0, 0.006f), c + d * 0.027f + s * (0.005f * m) + V(0, 0, 0.0085f)); }
            for (int i = 0; i < (g.Fine ? 16 : 6); i++) { float a = i * 2.4f; g.RbDot(frost, V(Cs(a) * g.Rnd(0.02f, 0.05f), -0.02f + g.Rnd(-0.03f, 0.075f), Sn(a) * g.Rnd(0.015f, 0.03f)), g.Rnd(0.0010f, 0.0022f), 6); }
        }

        /// <summary>"You can still feel the warmth from years past through the frigid ice that has taken over." Two bands grown together, his and hers; ice has eaten the one, inside the gold is still warm.</summary>
        [Relic("Esben's Wedding Ring", 0.15f)]
        private static void RbEsben(Forge g)
        {
            int silver = g.Mat(Stuff.Steel, 0xC8D4E4, 1.05f), warm = g.Mat(Stuff.Gold, 0xF0B860, 1.1f, 0.10f), glow = g.Mat(Stuff.Glow, 0xFFB860, 0.9f, 0.5f), frost = g.Mat(Stuff.Crystal, 0xE8F6FF, 1.1f, 0.3f); var ice = g.RbStone(0xBEE4FA, 0.30f); var deep = g.RbStone(0x4668B4, 0.55f);
            g.RbBand(silver, a => 0.0430f, a => 0.0046f, a => 0.0042f, Forge.RbDee, false, a => -0.0050f + 0.0052f * Sn(a)); g.RbBand(warm, a => 0.0424f, a => 0.0034f, a => 0.0036f, Forge.RbDee, false, a => 0.0052f - 0.0052f * Sn(a)); g.RbBand(glow, 0.0384f, 0.0016f, 0.0006f, Forge.RbRound);
            // the stone of the two: a rose of blue in a swirl of silver
            var up = V(0, 0.055f, 0); g.RbLathe(silver, V(0, 0.043f, 0), 14, false, 0.006f, 0, 0.011f, 0.004f, 0.0165f, 0.010f, 0.0170f, 0.0125f, 0.0145f, 0.0125f); g.RbCut(deep, V(0, 0.0605f, 0), V(0, 1, -0.12f), 0.0175f, 0.022f, 9); g.RbHose(silver, t => V(Cs(t * 11 + 1) * (0.021f - 0.017f * t), 0.0555f + 0.0145f * t, Sn(t * 11 + 1) * (0.021f - 0.017f * t)), t => 0.0018f * (1.15f - 0.6f * t), 46, 7);
            // ice over the left side: spars, icicles, a sheet of it
            for (int i = 0; i < (g.Fine ? 17 : 7); i++) { float a = 1.75f + 0.165f * i * (g.Fine ? 1 : 2.4f), z = 0.0055f * Sn(i * 2.1f); var o = Forge.RbAt(a, 0.0445f, z); var way = (Forge.RbAt(a, 1) + V(0, Cs(a) < -0.5f ? 0.5f : -0.6f, 0.9f * Sn(i * 2.1f))).normalized; float l = 0.011f + 0.017f * Math.Abs(Sn(i * 1.7f)); g.RbSpar(ice, o - way * 0.002f, way, l, 0.0042f + 0.0024f * Math.Abs(Cs(i * 2.3f)), 5, 0.5f, 0.9f); }
            for (int i = 0; i < (g.Fine ? 5 : 3); i++) { float a = 3.75f + 0.24f * i; g.RbSpar(ice, Forge.RbAt(a, 0.0455f, 0.002f * (i % 2)), Vector3.down, 0.016f + 0.010f * (i % 3 == 1 ? 1 : 0.3f), 0.0032f, 5, 0.8f, 1); }
            g.RbSkin(frost, 40, 7, (u, v) => { float a = 1.95f + 2.3f * u, q = v * Tau, r = 0.0072f * (float)Sure.Sqrt(Math.Max(0.01f, Sn(u * 3.1416f))) * (1 + 0.16f * Sn(u * 23 + q * 2)); return Forge.RbAt(a, 0.0432f + r * Cs(q) * 0.85f, -r * Sn(q) * 1.25f); }, false, true); g.RbSpar(ice, V(-0.013f, 0.056f, -0.004f), V(-0.7f, 0.8f, -0.2f), 0.022f, 0.0062f, 5, 0.5f, 0.8f); g.RbSpar(ice, V(-0.010f, 0.053f, 0.008f), V(-0.5f, 0.9f, 0.5f), 0.018f, 0.0050f, 5, 0.5f, 0.8f);
            foreach (float a in new[] { -0.55f, -0.15f, 0.25f }) if (g.Fine) g.RbIn(Forge.RbAt(a, 0.0469f, -0.0068f + 0.0052f * Sn(a)), Forge.RbLook(Forge.RbAt(a, 1, -0.25f), Forge.RbAt(a + RbQuarter, 1)), 1, () => g.RbSlab(warm, Forge.RbHeart(0.0030f, 14), 0.0008f, 0.0003f, -1, false));
        }
        private const float RbQuarter = 1.5708f;

        /// <summary>"An early prototype ring." Out of Dr. Terrible's laboratory: bolted together from what lay on the bench, a spark in a valve, a copper coil, number stamped, never finished.</summary>
        [Relic("Experimental Ring", 0.15f)]
        private static void RbExperiment(Forge g)
        {
            int iron = g.Mat(Stuff.Steel, 0x55565A, 0.8f), dark = g.Mat(Stuff.Steel, 0x35353A, 0.7f), light = g.Mat(Stuff.Steel, 0x8E9096, 0.9f), copper = g.Mat(Stuff.Gold, 0xB86A3A, 0.9f), spark = g.Mat(Stuff.Glow, 0xBFE8FF, 1, 1.1f), red = g.Mat(Stuff.Chitin, 0xB02A20), ink = g.Mat(Stuff.Glow, 0x7ED0FF, 0.7f, 0.2f); var glass = g.RbStone(0xA8C4D4, 0.22f);
            // eight machined pieces, one of them a size too large, over an inner hoop
            g.RbBand(dark, 0.0385f, 0.0062f, 0.0022f, Forge.RbSlabs, true, 48); for (int i = 0; i < 8; i++) { if (i == 2) continue; float a = i * Tau / 8 + 0.02f, k = i == 5 ? 1.22f : 1, h = 0.0066f * k; g.RbIn(Forge.RbAt(a, 0.0430f + (k - 1) * 0.012f), Forge.RbLook(Vector3.back, Forge.RbAt(a, 1)), 1, () => { g.RbSlab(i % 3 == 1 ? light : iron, Forge.RbShape(1, true, 0.0128f * k, h * 0.8f, 0.0150f * k, h * 0.4f, 0.0135f * k, -h * 0.8f), 0.0084f * k, 0.0011f); foreach (float x in new[] { -1f, 1 }) { g.RbLathe(light, Vector3.zero, 6, true, 0, 0, 0, 0); g.RbIn(V(x * 0.0085f, 0, -0.0084f * k), Forge.RbUp(Vector3.back), 1, () => g.RbLathe(copper, Vector3.zero, 6, true, 0.0024f, 0, 0.0024f, 0.0012f, 0.0016f, 0.0018f, 0.0001f, 0.0018f)); } }); }
            // the head: a socket, a valve with a wire that glows, two clamps
            var top = V(0, 0.0440f, 0); g.RbLathe(iron, top, 6, true, 0.0100f, -0.002f, 0.0150f, 0.002f, 0.0150f, 0.0080f, 0.0118f, 0.0100f); g.RbLathe(copper, top, 20, false, 0.0110f, 0.0098f, 0.0128f, 0.0108f, 0.0128f, 0.0128f, 0.0108f, 0.0138f); g.RbVase(spark, top, 8, 8, 0.0002f, 0.012f, 0.0024f, 0.016f, 0.0034f, 0.022f, 0.0018f, 0.028f, 0.0002f, 0.031f);
            for (int i = 0; i < 4; i++) { float a = (i + 0.5f) * Tau / 4; g.RbClaw(light, top + V(Cs(a) * 0.012f, 0.010f, Sn(a) * 0.012f), top + V(Cs(a) * 0.0025f, 0.0390f, Sn(a) * 0.0025f), top + V(Cs(a) * 0.0165f, 0.0350f, Sn(a) * 0.0165f), 0.0013f, 0.8f); } g.RbHull(glass, new List<Vector3> { top + V(0.004f, 0.037f, 0), top + V(-0.004f, 0.037f, 0), top + V(0, 0.037f, 0.004f), top + V(0, 0.037f, -0.004f), top + V(0, 0.046f, 0), top + V(0.0036f, 0.040f, 0.0036f), top + V(-0.0036f, 0.040f, -0.0036f), top + V(-0.0036f, 0.040f, 0.0036f), top + V(0.0036f, 0.040f, -0.0036f) });
            // the coil on the right shoulder, its wires to the head, a red switch, a number
            { Vector3 At(float t) => Forge.RbAt(0.62f - 0.95f * t, 0.0520f); g.RbHose(dark, At, t => 0.0032f, 12, 8); g.RbHose(copper, t => { var c = At(t); var o = (c).normalized; float q = t * Tau * 11; return c + o * (Cs(q) * 0.0048f) + V(0, 0, Sn(q) * 0.0048f); }, t => 0.0011f, 11 * 11, 6); g.RbLine(copper, t => 0.0010f, 6, At(0), V(0.036f, 0.049f, -0.004f), V(0.024f, 0.056f, -0.007f), V(0.0145f, 0.051f, -0.004f)); g.RbLine(red, t => 0.0012f, 6, At(1), V(0.060f, -0.026f, -0.007f), V(0.050f, -0.040f, -0.010f), V(0.036f, -0.036f, -0.009f)); }
            g.RbIn(Forge.RbAt(2.55f, 0.0500f), Forge.RbUp(Forge.RbAt(2.55f, 1)), 1, () => { g.RbLathe(light, Vector3.zero, 10, false, 0.0048f, 0, 0.0048f, 0.003f, 0.0030f, 0.0036f); g.RbLine(light, t => 0.0012f, 6, V(0, 0.002f, 0), V(0.002f, 0.010f, 0)); g.RbDot(red, V(0.0026f, 0.0125f, 0), 0.0026f); });
            if (g.Fine) { int k = 0; foreach (float a in new[] { -1.50f, -1.62f }) g.RbRune(ink, Forge.RbAt(a, 0.0430f, -0.0088f), Vector3.back, Forge.RbAt(a, -1), 0.0062f, k++ * 3, 0.10f); }
        }

        /// <summary>"The magical drop of resin fixed atop this ring is a precious keepsake of the Fey." A living twig bent into a ring, the drop in a cup of leaves, and what sleeps in it has put its wings out.</summary>
        [Relic("Fairy Ring", 0.15f)]
        private static void RbFairy(Forge g)
        {
            int bark = g.Mat(Stuff.Wood, 0x7A5A30, 1.05f), old = g.Mat(Stuff.Wood, 0x553A24), leaf = g.Mat(Stuff.Leaf, 0x7ACB3C, 1.1f), young = g.Mat(Stuff.Leaf, 0xB8F048, 1.1f), wing = g.Mat(Stuff.Crystal, 0xE4FFC0, 1.1f, 0.45f), vein = g.Mat(Stuff.Glow, 0xF4FFD0, 0.9f, 0.3f), pink = g.Mat(Stuff.Leaf, 0xF49AC8, 1.2f), dew = g.Mat(Stuff.Crystal, 0xF0FFD8, 1.2f, 0.7f), sap = g.Mat(Stuff.Crystal, 0x9CF03C, 1.15f, 0.60f), core = g.Mat(Stuff.Glow, 0xF8FFB0, 1, 0.7f);
            g.RbTwist(new[] { bark, old, bark }, 0.0425f, 0.0042f, 0.0034f, 5); g.RbHose(old, t => { float a = 1.2f - 4.6f * t; return Forge.RbAt(a, 0.0480f + 0.0024f * Sn(t * 17), 0.0060f * Cs(t * 13)); }, t => 0.0015f * (1.2f - 0.8f * t), 50, 6);
            // the drop
            var top = V(0, 0.047f, 0); g.RbVase(sap, top, 22, 16, 0.0002f, -0.001f, 0.0085f, 0.002f, 0.0150f, 0.010f, 0.0148f, 0.018f, 0.0098f, 0.027f, 0.0042f, 0.036f, 0.0014f, 0.043f, 0.0002f, 0.047f); g.RbEgg(core, top + V(-0.003f, 0.016f, -0.0135f), Turn.Roll(0.4f), V(0.0024f, 0.0046f, 0.0014f), 8); g.RbDot(core, top + V(-0.0010f, 0.0225f, -0.0118f), 0.0019f, 8);
            for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.3f; g.Leaf(i % 2 == 0 ? leaf : young, top + V(Cs(a) * 0.006f, -0.003f, Sn(a) * 0.006f), V(Cs(a), 0.85f, Sn(a)), 0.026f); }
            // wings, folded back a little
            foreach (float m in new[] { -1f, 1 }) for (int k = 0; k < 2; k++) { float len = k == 0 ? 0.044f : 0.028f, up = k == 0 ? 0.62f : -0.10f; Vector3 o = top + V(m * 0.0115f, 0.018f - 0.007f * k, 0.004f), d = V(m, up, 0.35f).normalized, s = V(-m * up, 1, 0).normalized; g.RbIn(o, Turn.None, 1, () => { g.Sheet(wing, 6, 9, (u, v) => d * (len * v) + s * ((u - 0.42f) * len * 0.52f * Sn((float)Sure.Pow(Math.Max(0.0001f, v), 0.75f) * 3.0f + 0.08f)) + V(0, 0, 0.006f * Sn(v * 3) * (u - 0.5f)), (u, v) => 0.75f + 0.25f * v); if (g.Fine) foreach (float q in new[] { 0.10f, 0.42f, 0.74f }) g.RbHose(vein, t => { float v = 0.06f + 0.84f * t; return d * (len * v) + s * ((q - 0.42f) * len * 0.52f * Sn((float)Sure.Pow(v, 0.75f) * 3.0f + 0.08f)) + V(0, 0, -0.0006f + 0.006f * Sn(v * 3) * (q - 0.5f)); }, t => 0.0005f, 8, 5); }); }
            for (int i = 0; i < (g.Fine ? 8 : 5); i++) { float a = new[] { 0.55f, 2.6f, 0.05f, 3.2f, -0.55f, 3.9f, -1.0f, 4.4f }[i], m = i % 2 == 0 ? 1 : -1; g.Leaf(i % 3 == 1 ? young : leaf, Forge.RbAt(a, 0.0470f), Forge.RbAt(a, 1) + Forge.RbAt(a + RbQuarter, 0.8f * m, -0.5f + 0.5f * (i % 3)), 0.018f - 0.0008f * i); }
            foreach (float a in new[] { 0.32f, 3.55f }) { var c = Forge.RbAt(a, 0.0490f, -0.0050f); var n = Forge.RbAt(a, 0.7f, -0.8f); var t0 = Forge.RbUp(n); for (int i = 0; i < 5; i++) g.Leaf(pink, c, t0 * V(Cs(i * Tau / 5), 0.5f, Sn(i * Tau / 5)), 0.0092f); g.RbDot(core, c + n.normalized * 0.0018f, 0.0018f, 7); } foreach (float a in new[] { -1.2f, -1.9f, 0.8f }) g.RbDot(dew, Forge.RbAt(a, 0.0492f, -0.0030f), 0.0022f, 8);
        }

        /// <summary>"Forged by the God of Light for the human race, this ring lost most of its holy powers in an encounter with the Forgotten King." One half still a wing of silver light, the other black thorn and violet rot; the stone has a crack where they meet.</summary>
        [Relic("Forsaken Ring", 0.15f)]
        private static void RbForsaken(Forge g)
        {
            int silver = g.Mat(Stuff.Steel, 0x9CB4E0, 1.1f), feather = g.Mat(Stuff.Chitin, 0x5C80D8, 1.15f), black = g.Mat(Stuff.Chitin, 0x2A2436, 0.9f), rot = g.Mat(Stuff.Slime, 0x5A2350, 0.9f, 0.05f), vein = g.Mat(Stuff.Glow, 0xC43C98, 0.8f, 0.35f), light = g.Mat(Stuff.Glow, 0xA8F0FF, 1, 0.8f); var stone = g.RbStone(0x48A8F8, 0.75f); var sick = g.RbStone(0x54306A, 0.35f);
            g.RbSkin(silver, 44, 10, (u, v) => { float a = -RbQuarter + 3.1416f * u, q = v * Tau; return Forge.RbAt(a, 0.0425f + 0.0044f * Cs(q), -0.0068f * Sn(q) * (0.75f + 0.4f * u)); }, false, true); g.RbSkin(black, 40, 9, (u, v) => { float a = RbQuarter + 3.1416f * u, q = v * Tau, k = 1 + 0.16f * Sn(a * 17) + 0.10f * Sn(a * 29 + q * 2); return Forge.RbAt(a, 0.0425f + 0.0048f * k * Cs(q), -0.0066f * k * Sn(q)); }, false, true);
            // the wing on the right, feather over feather
            for (int k = 0; k < 2; k++) for (int i = 0; i < (k == 0 ? 7 : 5); i++) { float a = 1.05f - 0.34f * i, l = (k == 0 ? 0.034f : 0.022f) * (1 - 0.09f * i); Vector3 o = Forge.RbAt(a, 0.0450f, 0.001f - 0.0035f * k), d = (Forge.RbAt(a, 0.9f) + Forge.RbAt(a - RbQuarter, 0.75f + 0.06f * i)).normalized, s = Vector3.Cross(d, Vector3.back); int slot = k == 0 ? feather : silver; g.Loft(slot, g.Way(7, t => o + d * (l * t) + Forge.RbAt(a, 0.005f * t * t)), t => new Vector2(l * 0.17f * (t < 0.7f ? 0.7f + 0.5f * t : 1.05f * (float)Sure.Sqrt(Math.Max(0, (1 - t) / 0.3f))), 0.0010f), Statue.Edge4, s, true, 185); }
            // thorns and rot on the left
            for (int i = 0; i < (g.Fine ? 11 : 6); i++) { float a = 1.95f + 0.24f * i * (g.Fine ? 1 : 1.8f), l = 0.010f + 0.013f * Math.Abs(Sn(i * 1.9f)); g.Horn(black, Forge.RbAt(a, 0.0450f, 0.0040f * Sn(i * 2.6f)), (Forge.RbAt(a, 1) + V(0, 0, 0.7f * Sn(i * 2.6f))).normalized, Forge.RbAt(a - RbQuarter, 0.45f), l, 0.0034f, 0, 7); } for (int k = 0; k < 3; k++) g.RbHose(k == 1 ? vein : rot, t => { float a = 1.75f + (2.3f - 0.3f * k) * t; return Forge.RbAt(a, 0.0470f + 0.0012f * Sn(t * 21 + k), 0.0050f * Sn(t * 9 + k * 2.1f) - 0.002f); }, t => (k == 1 ? 0.0009f : 0.0018f) * (1.2f - 0.8f * t), 34, 6);
            // the stone: a half sound, a half dead, a line of light between, wing tips and thorns for claws
            var c = V(0, 0.0620f, 0); { var l = new List<Vector3>(); var m = new List<Vector3>(); foreach (var (y, r) in new[] { (0.0130f, 0.0080f), (0.0070f, 0.0150f), (0.0010f, 0.0178f), (-0.0060f, 0.0125f), (-0.0150f, 0.0020f) }) for (int i = 0; i <= 5; i++) { float a = -RbQuarter + i * Tau / 10; l.Add(c + V(0.0012f + Cs(a) * r, y, Sn(a) * r)); m.Add(c + V(-0.0012f - Cs(a) * r * 0.94f, y * (i % 2 == 0 ? 1 : 0.86f) - 0.001f, Sn(a) * r)); } g.RbHull(stone, l); g.RbHull(sick, m); } g.RbHose(light, t => c + V(0.0014f * Sn(t * 19), 0.0132f - 0.0142f * t * t - 0.001f * t, -0.0060f - 0.0122f * (float)Sure.Sqrt(t)), t => 0.0012f, 12, 6);
            for (int i = 0; i < 2; i++) { float z = i == 0 ? -0.007f : 0.007f; g.RbClaw(silver, V(0.010f, 0.043f, z), c + V(0.0125f, 0.009f, z * 1.1f), c + V(0.027f, -0.004f, z * 1.6f), 0.0024f); g.RbClaw(black, V(-0.010f, 0.043f, z), c + V(-0.0110f, 0.010f, z * 1.1f), c + V(-0.026f, -0.004f, z * 1.6f), 0.0027f, 0.3f); } g.RbLathe(silver, V(0, 0.0410f, 0), 12, false, 0.0100f, 0, 0.0125f, 0.005f, 0.0100f, 0.009f);
        }

        /// <summary>"Oryx siphons a drop of blood from each hero he slays for use in this intimidating crimson ring." Steel fingers in armour close over one great clot; the channel round the band is full of the others, and it still runs.</summary>
        [Relic("KnightST3", 0.15f)]
        private static void RbBloodstone(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0x66748C, 0.75f), white = g.Mat(Stuff.Steel, 0xE6ECF6, 1.1f), dark = g.Mat(Stuff.Steel, 0x3C4252, 0.7f), blood = g.Mat(Stuff.Slime, 0x8A0420, 1, 0.12f), fresh = g.Mat(Stuff.Slime, 0xC80840, 1.1f, 0.25f), gold = g.Mat(Stuff.Gold, 0xD8A848); var stone = g.RbStone(0xA80022, 0.85f, 0.7f);
            g.RbBand(steel, a => 0.0425f, a => 0.0088f + 0.0030f * Math.Max(0, Sn(a)), a => 0.0050f, Forge.RbGroove); for (int i = 0; i < (g.Fine ? 26 : 12); i++) { float a = 2.35f + (Tau - 1.55f) * i / (g.Fine ? 25f : 11f); g.RbEgg(i % 4 == 0 ? fresh : blood, Forge.RbAt(a, 0.0452f), Forge.RbUp(Forge.RbAt(a, 1)), V(0.0036f, 0.0026f, 0.0032f), g.Fine ? 9 : 7); }
            // the clot, and four fingers of plate with knuckles and nails over it
            var c = V(0, 0.0625f, 0); g.RbCut(stone, c, Vector3.up, 0.0230f, 0.027f, 10, Forge.RbOval(1.12f, 0.92f, 3)); g.RbLathe(dark, V(0, 0.0420f, 0), 16, false, 0.0120f, 0, 0.0180f, 0.0060f, 0.0215f, 0.0130f, 0.0225f, 0.0150f, 0.0190f, 0.0160f); g.RbHose(white, t => V(Cs(t * Tau) * 0.0238f, 0.0582f, Sn(t * Tau) * 0.0205f), t => 0.0017f, 40, 7, true);
            foreach (float mx in new[] { -1f, 1 }) foreach (float mz in new[] { -1f, 1 }) { var k = new[] { V(mx * 0.0160f, 0.0430f, mz * 0.0085f), V(mx * 0.0285f, 0.0560f, mz * 0.0110f), V(mx * 0.0270f, 0.0700f, mz * 0.0105f), V(mx * 0.0165f, 0.0770f, mz * 0.0080f), V(mx * 0.0080f, 0.0745f, mz * 0.0060f) }; for (int i = 0; i < 3; i++) { g.RbHose(i == 1 ? steel : white, t => Vector3.Lerp(k[i], k[i + 1], t), t => (0.0052f - 0.0007f * i) * (1.05f - 0.22f * t), 4, 8); g.RbDot(gold, k[i + 1] + V(mx, 0.1f, 0) * 0.0016f, 0.0034f - 0.0003f * i, 8); } g.Horn(white, k[3], (k[4] - k[3]).normalized, V(0, -0.35f, 0), 0.0130f, 0.0034f, 0, 7); }
            // what runs from under it
            foreach (var (x, l, r) in new[] { (-0.0075f, 0.017f, 0.0021f), (0.0020f, 0.030f, 0.0026f), (0.0100f, 0.011f, 0.0018f) }) { g.RbHose(fresh, t => V(x + 0.0008f * Sn(t * 6), 0.0600f - l * t, -0.0208f + 0.0075f * Math.Min(1, t * l / 0.013f)), t => r * (t < 0.72f ? 0.75f - 0.25f * t : 0.55f + 1.9f * (t - 0.72f)) * (t > 0.96f ? 0.5f : 1), 12, 8); }
            if (g.Fine) for (int i = 0; i < 9; i++) { float a = -RbQuarter + (i - 4) * 0.30f; foreach (float z in new[] { -1f, 1 }) g.RbRune(dark, Forge.RbAt(a, 0.0428f, z * 0.0092f), V(0, 0, z), Forge.RbAt(a, -1), 0.0052f, i, 0.10f); }
        }

        /// <summary>"An unfathomable amount of strength pulses through this ring." White light cut to a wedge, every colour at its edges; the gold can hardly hold it and has grown wings and rays.</summary>
        [Relic("Omnipotence Ring", 0.15f)]
        private static void RbOmnipotence(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xF2BE48, 1.12f), pale = g.Mat(Stuff.Gold, 0xFFE29A, 1.2f), white = g.Mat(Stuff.Glow, 0xFFFDF4, 1, 0.35f); var ink = new[] { 0xF4F4F8, 0xB8E4C8, 0xBCC8F4, 0xE4B8E8, 0xF4C4B8, 0xF6F0C4 }; var stone = new int[ink.Length]; for (int i = 0; i < ink.Length; i++) stone[i] = g.Mat(Stuff.Crystal, ink[i], 1.12f, i == 0 ? 0.75f : 0.45f);
            g.RbBand(gold, a => 0.0425f, a => 0.0058f + 0.0024f * (float)Math.Exp(-(a - RbQuarter) * (a - RbQuarter) * 2), a => 0.0044f, Forge.RbKnife); foreach (float z in new[] { -1f, 1 }) g.RbHose(pale, t => { float a = -RbQuarter + t * Tau; return Forge.RbAt(a, 0.0425f, z * (0.0060f + 0.0008f * Cs(a * 14))); }, t => 0.0010f, 80, 5, true);
            // the wedge
            var c = V(0, 0.050f, 0); { var l = new List<Vector3> { c + V(0, -0.010f, 0) }; for (int i = 0; i < 10; i++) { float a = (i + 0.5f) * Tau / 10, a2 = i * Tau / 10; l.Add(c + V(Cs(a) * 0.0290f, 0.0300f, Sn(a) * 0.0155f)); l.Add(c + V(Cs(a) * 0.0275f, 0.0335f, Sn(a) * 0.0145f)); l.Add(c + V(Cs(a2) * 0.0225f, 0.0390f, Sn(a2) * 0.0115f)); l.Add(c + V(Cs(a2) * 0.0178f, 0.0115f, Sn(a2) * 0.0102f)); } g.RbHull(stone, l); }
            // wings of gold carry it
            foreach (float m in new[] { -1f, 1 }) { for (int i = 0; i < 5; i++) { Vector3 o = V(m * (0.009f + 0.0040f * i), 0.0430f - 0.0014f * i * i * 0.5f, 0), d = V(m * (0.62f + 0.20f * i), 1.0f - 0.16f * i, 0).normalized; float l = 0.034f - 0.0030f * i; foreach (float z in new[] { -1f, 1 }) g.Loft(i % 2 == 0 ? gold : pale, g.Way(8, t => o + V(0, 0, z * (0.0050f + 0.0085f * Sn(Math.Min(1, t * 1.3f) * 1.57f))) + d * (l * t) + V(m * 0.006f * t * t, 0, 0)), t => new Vector2(0.0040f * (t < 0.65f ? 0.75f + 0.5f * t : 1.08f * (float)Sure.Sqrt(Math.Max(0, (1 - t) / 0.35f))), 0.0011f), Statue.Edge4, V(d.y, -d.x, 0), true, 185); } }
            // rays above it, small and bright, and a ring of light
            for (int i = 0; i < 7; i++) { float a = RbQuarter + (i - 3) * 0.33f; var d = Forge.RbAt(a, 1); g.RbSpar(new[] { white }, V(0, 0.066f, 0.004f) + d * (0.031f - 0.003f * Math.Abs(i - 3)), d, i % 2 == 1 ? 0.018f : 0.011f, 0.0013f, 4, 0.7f, 0.5f); } if (g.Fine) for (int i = 0; i < 12; i++) { float a = -RbQuarter + (i - 5.5f) * 0.28f; g.RbRune(white, Forge.RbAt(a, 0.0436f, -0.0054f), V(0, 0, -1) + Forge.RbAt(a, 0.7f), Forge.RbAt(a, 1), 0.0046f, i, 0.09f); }
        }

        /// <summary>"Only the most unreasonable mortals would ever consider voluntarily handicapping themselves so aggressively." The same ring, gone wrong in every way: the stone grey, cracked and upside down, the band crossed and bent, one wing gone, held with a rag.</summary>
        [Relic("Omni-Impotence Ring", 0.15f)]
        private static void RbImpotence(Forge g)
        {
            int brass = g.Mat(Stuff.Gold, 0xA89A10, 0.72f), green = g.Mat(Stuff.Stone, 0x5E7A3A, 0.9f), dull = g.Mat(Stuff.Gold, 0x7C7418, 0.6f), rag = g.Mat(Stuff.Cloth, 0xC8B898), old = g.Mat(Stuff.Cloth, 0x9A8462), ink = g.Mat(Stuff.Leather, 0x15131A), nail = g.Mat(Stuff.Steel, 0x8A8A90, 0.7f); var stone = new[] { g.Mat(Stuff.Stone, 0xA6A6A8), g.Mat(Stuff.Stone, 0x8A8A8E), g.Mat(Stuff.Stone, 0xC4C4C6), g.Mat(Stuff.Crystal, 0xB4B4B8, 0.8f) };
            // a band that was sat on, its ends crossing under it
            float Bend(float a) => 0.0425f + 0.0042f * Sn(a * 2 + 0.6f) + 0.0018f * Sn(a * 5); g.RbSkin(brass, 60, 9, (u, v) => { float a = -RbQuarter - 0.42f + (Tau + 0.84f) * u, q = v * Tau, z = (u - 0.5f) * 0.018f; return Forge.RbAt(a, Bend(a) + 0.0036f * Cs(q), z - 0.0052f * Sn(q)); }, false, true); foreach (float e in new[] { -0.44f, Tau + 0.44f }) { float a = -RbQuarter + e; g.RbDot(dull, Forge.RbAt(a, Bend(a), e > 0 ? 0.0090f : -0.0090f), 0.0062f, 9); }
            for (int i = 0; i < (g.Fine ? 14 : 6); i++) { float a = i * 2.4f; g.RbEgg(green, Forge.RbAt(a, Bend(a) + 0.0032f, 0.0040f * Sn(i * 1.7f)), Forge.RbUp(Forge.RbAt(a, 1)), V(g.Rnd(0.002f, 0.005f), 0.0011f, g.Rnd(0.002f, 0.004f)), 8); }
            // the stone hangs over to the right, with a piece missing
            var c = V(0.004f, 0.0610f, 0); var t0 = Turn.Roll(-0.32f); g.RbIn(c, t0, 1, () => { var l = new List<Vector3> { V(0, -0.020f, 0) }; for (int i = 0; i < 9; i++) { float a = i * Tau / 9, k = i == 7 ? 0.55f : g.Rnd(0.86f, 1.05f); l.Add(V(Cs(a) * 0.0250f * k, 0.0140f * (i == 7 ? 0.5f : 1), Sn(a) * 0.0145f * k)); l.Add(V(Cs(a) * 0.0200f * k, 0.0200f * (i == 7 ? 0.5f : 1), Sn(a) * 0.0115f * k)); } g.RbHull(stone, l); foreach (var w in new[] { new[] { V(-0.012f, 0.015f, -0.0122f), V(-0.007f, 0.006f, -0.0125f), V(-0.009f, 0.000f, -0.0108f), V(-0.003f, -0.007f, -0.0090f) }, new[] { V(-0.007f, 0.006f, -0.0125f), V(0.000f, 0.004f, -0.0128f), V(0.006f, 0.009f, -0.0133f) } }) g.RbLine(ink, t => 0.0009f * (1.2f - 0.7f * t), 5, w); });
            // its face: one can see that it knows
            g.RbIn(c + V(0.004f, 0.004f, -0.0142f), t0, 1, () => { foreach (float x in new[] { -1f, 1 }) { g.RbLine(ink, t => 0.0008f, 5, V(x * 0.007f - 0.0018f, 0.0045f, 0), V(x * 0.007f + 0.0018f, 0.0085f, 0)); g.RbLine(ink, t => 0.0008f, 5, V(x * 0.007f + 0.0018f, 0.0045f, 0), V(x * 0.007f - 0.0018f, 0.0085f, 0)); } g.RbLine(ink, t => 0.0008f, 5, V(-0.0045f, -0.0040f, 0.0022f), V(0, -0.0012f, 0.0008f), V(0.0045f, -0.0042f, 0.0022f)); });
            // a rag and two nails do what the claws did; one wing is left
            for (int i = 0; i < 4; i++) { float k = i; g.RbHose(i % 2 == 0 ? rag : old, t => { float a = t * Tau; return V(-0.001f + 0.0145f * Cs(a) + 0.002f * k, 0.0465f + 0.0030f * k + 0.0036f * Cs(a + k * 1.9f), Sn(a) * (0.0100f + 0.0004f * k)); }, t => 0.0026f, 30, 6, true); } g.Sheet(rag, 3, 8, (u, v) => V(-0.016f - 0.004f * v + 0.006f * (u - 0.5f), 0.0500f - 0.034f * v, -0.006f - 0.006f * Sn(v * 4 + u))); g.RbIn(V(-0.018f, 0.0600f, -0.006f), Turn.Roll(0.9f), 1, () => { g.RbLathe(nail, Vector3.zero, 8, true, 0.0001f, -0.022f, 0.0012f, -0.018f, 0.0012f, 0, 0.0034f, 0.0005f, 0.0034f, 0.0018f, 0.0001f, 0.0022f); });
            for (int i = 0; i < 3; i++) { Vector3 o = V(-0.012f - 0.0040f * i, 0.0440f - 0.002f * i, 0.0040f), d = V(-1, 0.35f - 0.55f * i, 0).normalized; g.Loft(dull, g.Way(7, t => o + d * (0.024f * (1 - 0.15f * i) * t) + V(0, -0.010f * t * t, 0)), t => new Vector2(0.0036f * (t < 0.65f ? 0.75f + 0.5f * t : 1.08f * (float)Sure.Sqrt(Math.Max(0, (1 - t) / 0.35f))), 0.0010f), Statue.Edge4, V(d.y, -d.x, 0), true, 185); }
        }
    }
}
