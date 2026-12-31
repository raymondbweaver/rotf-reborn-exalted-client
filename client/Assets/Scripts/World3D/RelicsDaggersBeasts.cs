using System;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Daggers nobody forged: horns, claws, fangs, tails and fingers that were somebody's.
    public static partial class Sculptor
    {
        /// <summary>The Angry Yeti's ram horn, wrenched out with a piece of the yeti. It curls once and then comes for you.</summary>
        [Relic("A Yeti's Horn", 0.30f)]
        private static void DgYeti(Forge g)
        {
            int horn = g.Mat(Stuff.Bone, 0x9A1428, 1.05f), groove = g.Mat(Stuff.Bone, 0x4C0618, 0.9f), tip = g.Mat(Stuff.Chitin, 0x30040E, 1), fur = g.Mat(Stuff.Fur, 0x2A68B8, 1.1f), pale = g.Mat(Stuff.Fur, 0x5FD0EC, 1.1f), hide = g.Mat(Stuff.Leather, 0x26305A, 0.9f), strap = g.Mat(Stuff.Leather, 0x6A4A34, 1), flesh = g.Mat(Stuff.Flesh, 0xA02028, 1), bone = g.Mat(Stuff.Bone, 0xD8CCB0);
            var way = DgCurl(V(0, 0.026f, -0.012f), 0.440f, t => -0.55f + 4.35f * t * (0.75f + 0.25f * t)); float R(float t) => 0.0285f * (float)Sure.Pow(1.004f - t, 0.72f); int rings = 17;
            g.Loft(horn, Curve(g.N(120), way), t => { float a = DgSaw(t * (1 + 0.35f * t), rings); return Vector2.one * R(t) * (t < 0.86f ? 0.90f + 0.15f * (float)Sure.Sqrt(a) : 0.95f); }, new[] { Dg2(0, -1.05f), Dg2(0.52f, -0.86f), Dg2(0.86f, -0.40f), Dg2(0.88f, 0.12f), Dg2(0.60f, 0.66f), Dg2(0, 0.92f), Dg2(-0.60f, 0.66f), Dg2(-0.88f, 0.12f), Dg2(-0.86f, -0.40f), Dg2(-0.52f, -0.86f) }, Vector3.right, false, 160);
            g.Loft(tip, Curve(g.N(10), t => way(0.88f + 0.12f * t)), t => Vector2.one * R(0.88f + 0.12f * t) * 1.06f, Statue.Circle8, Vector3.right, true, 175);
            if (g.Fine) for (int i = 0; i < 3; i++) { float a = 0.10f + 0.17f * i; foreach (float m in DgTwo) g.Tube(groove, Curve(9, t => way(a + 0.08f * t) + V(m * R(a + 0.08f * t) * 0.93f, 0, 0) + V(0, 0.003f * Sn(t * 9 + i), 0.004f * Sn(t * 7))), t => 0.0016f * Sn(0.15f + t * 2.8f), 5); } // where it met rock
            DgBound(g, hide, strap, t => V(0, -0.044f + 0.066f * t, -0.003f * t), 0.0118f, 6, 0.0034f); g.Ring(flesh, V(0, 0.020f, -0.006f), Vector3.up, 0.0185f, 0.0060f); DgTufts(g, fur, V(0, 0.020f, -0.008f), V(0, 1, -0.25f).normalized, 0.017f, 26, 0.034f, 0.55f, 0.0062f); DgTufts(g, pale, V(0, 0.017f, -0.006f), V(0, 1, 0), 0.018f, 13, 0.024f, 0.85f, 0.0046f);
            g.Ball(flesh, V(0, -0.047f, -0.003f), 0.0122f, 0.6f); g.Ball(bone, V(0, -0.052f, -0.003f), 0.0064f, 0.8f); DgTufts(g, fur, V(0, -0.044f, -0.003f), Vector3.down, 0.011f, 14, 0.030f, 0.32f, 0.0050f); DgTufts(g, pale, V(0, -0.046f, -0.003f), Vector3.down, 0.009f, 6, 0.022f, 0.25f, 0.0036f); DgSeat(g, false, 0.0125f);
        }

        /// <summary>Lycaon's own claw, two of its neighbours broken beside it. What the hand closes on are the bones of his wrist.</summary>
        [Relic("Claw of the Beast", 0.31f)]
        private static void DgLycaon(Forge g)
        {
            int claw = g.Mat(Stuff.Bone, 0xF4ECD8, 1.1f), root = g.Mat(Stuff.Bone, 0x8C7C66, 0.9f), fur = g.Mat(Stuff.Fur, 0x46303C, 1.05f), dark = g.Mat(Stuff.Fur, 0x22222E, 1.1f), blood = g.Mat(Stuff.Slime, 0xA81824, 1, 0.05f), bone = g.Mat(Stuff.Bone, 0xD0BC98), strap = g.Mat(Stuff.Leather, 0x5A2A2A, 1), pad = g.Mat(Stuff.Leather, 0x2A2026, 1);
            // radius and ulna, snapped, a thong round both
            foreach (float m in DgTwo) { g.Tube(bone, Curve(g.N(10), t => V(0.001f * m, -0.058f + 0.078f * t + (m > 0 ? 0.008f * (1 - t) : 0), m * (0.0062f + 0.0022f * (2 * t - 1) * (2 * t - 1)))), t => 0.0056f * (1.15f - 0.35f * Sn(t * 3.1f)), 9); for (int i = 0; i < 4; i++) g.Horn(bone, V(0.0025f * Cs(i * 1.6f), -0.056f + (m > 0 ? 0.008f : 0), m * 0.0082f + 0.0025f * Sn(i * 1.6f)), V(0.1f * Cs(i * 1.6f), -1, 0.1f * Sn(i * 1.6f)), Vector3.zero, 0.006f + 0.003f * (i & 1), 0.0024f, 0, 5); }
            if (g.Fine) for (int i = 0; i < 5; i++) { float y = -0.036f + i * 0.0088f; g.Loft(strap, Curve(22, t => { float a = t * Tau; return V(0.0072f * Cs(a), y + 0.0022f * Sn(a), 0.0136f * Sn(a)); }), t => Dg2(0.0011f, 0.0030f), Statue.Circle6, Vector3.right, false, 145); }
            // the paw
            var paw = g.Clay(fur, 0.0034f); paw.Lumps.Add(Ball(V(0, 0.036f, 0), V(0.0165f, 0.0230f, 0.0240f), 0)); paw.Lumps.Add(Cone(V(0, 0.046f, 0.006f), V(0, 0.082f, 0.004f), 0.0155f, 0.0110f, 0, 0.010f)); paw.Lumps.Add(Cone(V(0, 0.042f, 0.016f), V(0, 0.060f, 0.030f), 0.0110f, 0.0078f, 0, 0.007f)); paw.Lumps.Add(Cone(V(0, 0.042f, -0.012f), V(0, 0.066f, -0.022f), 0.0110f, 0.0080f, 0, 0.007f)); foreach (float m in DgTwo) g.Loft(pad, new[] { V(m * 0.0130f, 0.036f, 0.002f), V(m * 0.0172f, 0.037f, 0.002f), V(m * 0.0190f, 0.038f, 0.002f) }, t => Dg2(0.0092f, 0.0082f) * (1.05f - 0.5f * t), Statue.Circle10, Vector3.up, false);
            DgTufts(g, dark, V(0, 0.036f, 0), Vector3.down, 0.018f, 24, 0.022f, 0.45f, 0.0050f); DgTufts(g, fur, V(0, 0.044f, 0), Vector3.up, 0.016f, 16, 0.026f, 0.55f, 0.0044f); DgTufts(g, dark, V(0, 0.066f, 0.004f), Vector3.up, 0.0105f, 12, 0.022f, 0.35f, 0.0036f);
            // one great claw, two broken ones
            var big = DgCurl(V(0, 0.074f, 0.002f), 0.205f, t => -0.42f + 1.75f * t); DgFang(g, claw, claw, big, t => 0.0150f * (float)Sure.Pow(1.003f - t, 0.62f), t => 0.0088f * (float)Sure.Pow(1.003f - t, 0.75f), 34, false); g.Loft(root, Curve(g.N(4), t => big(0.10f * t)), t => Dg2(0.0100f, 0.0162f) * (1 - 0.1f * t), Statue.Circle(12), Vector3.right, false);
            DgFang(g, claw, claw, DgCurl(V(0, 0.058f, 0.028f), 0.072f, t => 0.35f + 1.5f * t), t => 0.0086f * (float)Sure.Pow(1.003f - t, 0.6f), t => 0.0062f * (1.003f - t), 16, false); var stub = DgCurl(V(0, 0.064f, -0.022f), 0.058f, t => -0.65f + 0.9f * t); DgFang(g, claw, claw, stub, t => 0.0084f * (1.05f - 0.45f * t), t => 0.0062f * (1.05f - 0.45f * t), 10, false); for (int i = 0; i < 3; i++) g.Horn(claw, stub(0.97f) + V(0.0018f * (i - 1), -0.001f, 0.0030f * (i - 1)), V(0, 1, -0.25f + 0.3f * i).normalized, Vector3.zero, 0.013f - 0.003f * i, 0.0034f, 0, 5);
            // what is still on it
            if (g.Fine) { foreach (float m in DgTwo) { g.Tube(blood, Curve(18, t => { var p = big(0.42f + 0.56f * t); return p + V(m * 0.0066f * (float)Sure.Pow(0.58f - 0.55f * t, 0.75f), 0.001f * Sn(t * 12), 0.003f * Sn(t * 6)); }), t => 0.0030f * (0.35f + 0.8f * t) * (t > 0.95f ? 0.6f : 1), 7); } var under = new Vector3[6]; for (int i = 0; i < 6; i++) { var p = big(0.62f + 0.07f * i); under[i] = p; } g.Drips(blood, under, 4, 0.034f, 0.0036f); } DgSeat(g, false, 0.0115f);
        }

        /// <summary>A fang as long as a forearm, with the gland it was fed from. The venom has not noticed that the spider is dead.</summary>
        [Relic("Poison Fang Dagger", 0.29f)]
        private static void DgPoisonFang(Forge g)
        {
            int fang = g.Mat(Stuff.Bone, 0xF2F8FA, 1.15f), blue = g.Mat(Stuff.Bone, 0xA8D4E4, 1), shell = g.Mat(Stuff.Chitin, 0x6A3E16, 1.05f), dark = g.Mat(Stuff.Chitin, 0x2A170A, 1), hair = g.Mat(Stuff.Hair, 0x3A2412, 1), venom = g.Mat(Stuff.Slime, 0x1ED060, 1.1f, 0.55f), gland = g.Mat(Stuff.Crystal, 0x28D868, 1, 0.5f), wrap = g.Mat(Stuff.Leather, 0x8C5A22, 1);
            var way = DgCurl(V(0, 0.052f, -0.010f), 0.222f, t => -0.40f + 1.35f * t * t + 0.25f * t); DgFang(g, fang, blue, way, t => 0.0190f * (float)Sure.Pow(1.003f - t, 0.70f) + (t > 0.12f && t < 0.72f ? 0.0014f * DgSaw(t, 26) : 0), t => 0.0098f * (float)Sure.Pow(1.003f - t, 0.8f), g.Fine ? 80 : 30, false);
            // the duct, open along both cheeks, and what runs from the tip
            foreach (float m in DgTwo) g.Tube(venom, Curve(g.N(20), t => way(0.06f + 0.86f * t) + V(m * 0.0092f * (float)Sure.Pow(1.003f - (0.06f + 0.86f * t), 0.8f), 0, -0.0030f * (1 - t))), t => 0.0019f * (1.2f - 0.7f * t), 6); { var p = way(1); g.Tube(venom, Curve(g.N(10), t => p - V(0, 0.040f * t - 0.004f, 0.001f)), t => 0.0022f * (t < 0.62f ? 0.8f - 0.5f * t : 0.5f + 3.2f * (t - 0.62f)) * (t > 0.96f ? 0.4f : 1), 8); g.Ball(venom, p - V(0, 0.054f, 0.001f), 0.0034f, 1.35f); }
            // the jaw it sat in: a hairy bulb with the gland showing
            var jaw = g.Clay(shell, 0.0030f); jaw.Lumps.Add(Ball(V(0, 0.040f, -0.004f), V(0.0170f, 0.0245f, 0.0225f), 0)); jaw.Lumps.Add(Cone(V(0, 0.026f, 0), V(0, 0.010f, 0), 0.0125f, 0.0105f, 0, 0.010f)); foreach (float m in DgTwo) jaw.Lumps.Add(Cut(Ball(V(m * 0.0190f, 0.040f, -0.004f), V(0.0078f, 0.0125f, 0.0105f), 0), 0.002f)); foreach (float m in DgTwo) g.Ball(gland, V(m * 0.0105f, 0.040f, -0.004f), 0.0076f, 1.25f); g.Ring(dark, V(0, 0.060f, -0.012f), V(0, 1, -0.42f).normalized, 0.0175f, 0.0034f);
            if (g.Fine) for (int i = 0; i < 34; i++) { float a = i * 2.4f, y = 0.022f + 0.036f * ((i * 7 % 34) / 34f); var d = V(Cs(a) * 0.75f, 0.35f, Sn(a)).normalized; g.Horn(hair, V(Cs(a) * 0.0140f, y, -0.004f + Sn(a) * 0.0190f), d, V(0, 0.5f, 0), 0.013f, 0.0011f, 0, 4); }
            foreach (float m in DgTwo) for (int i = 0; i < 2; i++) g.Horn(dark, V(0, 0.034f + 0.014f * i, -0.004f + m * 0.020f), V(0, 0.45f, m).normalized, V(0, 0.8f, -0.2f * m), 0.022f - 0.007f * i, 0.0042f);
            DgBound(g, shell, wrap, t => V(0, -0.040f + 0.052f * t, 0.002f * Sn(t * 3)), 0.0098f, 5, 0.0030f); g.Ball(dark, V(0, -0.044f, 0), 0.0112f, 0.75f); foreach (float m in DgTwo) g.Horn(dark, V(0, -0.047f, m * 0.005f), V(0, -1, m * 0.5f).normalized, V(0, -0.1f, -m * 0.8f), 0.022f, 0.0040f); DgSeat(g);
        }

        /// <summary>The Killer Bee Queen's stinger with the end of her abdomen on it. Its barbs all point the wrong way.</summary>
        [Relic("EH Queen's Stinger Dagger", 0.315f)]
        private static void DgStinger(Forge g)
        {
            int amber = g.Mat(Stuff.Crystal, 0xD83A10, 1.05f, 0.12f), red = g.Mat(Stuff.Chitin, 0x9C1410, 1.05f), black = g.Mat(Stuff.Chitin, 0x1A1614, 1), gold = g.Mat(Stuff.Fur, 0xF0A81C, 1.1f), wing = g.Mat(Stuff.Ghost, 0xF0D8B0, 0.9f), vein = g.Mat(Stuff.Chitin, 0x4A2A12, 1), honey = g.Mat(Stuff.Crystal, 0xFFB020, 1, 0.35f), comb = g.Mat(Stuff.Gold, 0xC88A24, 0.9f);
            // two lancets in a sheath
            foreach (float m in DgTwo) g.Tube(red, Curve(g.N(20), t => V(0, 0.072f + 0.196f * t, m * 0.0052f * (1 - t))), t => 0.0078f * (1.02f - 0.90f * t), 8, true); g.Tube(amber, Curve(g.N(14), t => V(0, 0.070f + 0.214f * t, 0)), t => 0.0098f * (1.01f - t), 8, true); for (int i = 0; i < (g.Fine ? 9 : 5); i++) { float t = 0.16f + 0.80f * i / (g.Fine ? 9 : 5); foreach (float m in DgTwo) g.Horn(red, V(0, 0.072f + 0.196f * t, m * (0.0118f * (1 - t) + 0.001f)), V(0, -0.75f, m).normalized, V(0, -0.35f, 0), 0.0185f * (1.05f - 0.70f * t), 0.0036f * (1.1f - 0.6f * t), 0, 6); }
            // the rings of her body, one in the other
            float[] ry = { 0.024f, 0.040f, 0.055f, 0.067f }, rr = { 0.0250f, 0.0235f, 0.0185f, 0.0128f }; for (int i = 0; i < 4; i++) { float y = ry[i], r = rr[i]; g.Loft((i & 1) == 0 ? black : gold, Rise(g.N(8), y - 0.012f, y + 0.012f), t => Dg2(0.80f, 1) * r * (0.72f + 0.30f * Sn(0.5f + t * 2.0f) - 0.16f * t * t), Statue.Circle(g.Fine ? 22 : 10), Vector3.right, false, 165); if (g.Fine && (i & 1) == 1) DgTufts(g, gold, V(0, y + 0.004f, 0), Vector3.up, r * 1.05f, 30, 0.011f, 0.55f, 0.0017f); }
            foreach (float m in DgTwo) for (int k = 0; k < 2; k++) { var root = V(0, 0.022f, m * 0.017f); var tip = V(0, 0.028f - 0.030f * k, m * (0.066f - 0.014f * k)); var side = V(0.35f * m, 0.9f, 0); g.Sheet(wing, 8, 12, (u, v) => Vector3.Lerp(root, tip, v) + V(0.003f * Sn(v * 3), (u - 0.45f) * (0.030f - 0.008f * k) * Sn(0.25f + Math.Min(1, v * 1.04f) * 2.85f), 0)); g.Tube(vein, Curve(g.N(8), t => Vector3.Lerp(root, tip, t) + V(0.003f * Sn(t * 3), 0.55f * (0.030f - 0.008f * k) * Sn(0.25f + Math.Min(1, t * 1.04f) * 2.85f), 0)), t => 0.0015f * (1.2f - t), 5); if (g.Fine) for (int i = 0; i < 3; i++) g.Tube(vein, Curve(6, t => Vector3.Lerp(root, tip, 0.1f + 0.85f * t) + V(0.003f * Sn((0.1f + 0.85f * t) * 3), (0.15f - 0.22f * i) * t * 0.034f, 0)), t => 0.0007f, 4); }
            g.Handle(black, g.Mat(Stuff.Leather, 0x4A2C14, 1.1f), -0.038f, 0.014f, 0.0098f, 0.86f); var hex = Statue.Circle(6); for (int i = 0; i < 7; i++) { float a = i * Tau / 6; var c = V(0, -0.054f, 0) + (i == 6 ? Vector3.zero : V(0, Cs(a), Sn(a)) * 0.0104f); if (!g.Fine && i < 6) continue; float r = g.Fine ? 0.0060f : 0.014f; g.Loft(comb, new[] { c - V(0.0072f, 0, 0), c + V(0.0072f, 0, 0) }, t => Vector2.one * r, hex, Vector3.up, true, 180); g.Loft((i % 3) == 2 ? black : honey, new[] { c - V(0.0078f, 0, 0), c + V(0.0078f, 0, 0) }, t => Vector2.one * r * 0.76f, hex, Vector3.up, true, 150); } if (g.Fine) g.Drips(honey, new[] { V(0, -0.062f, -0.010f), V(0, -0.066f, 0), V(0, -0.062f, 0.010f) }, 3, 0.022f, 0.0032f); DgSeat(g);
        }

        /// <summary>The last hand's breadth of a dragon that breathed fire, spade and all. Its blood still burns where it was cut.</summary>
        [Relic("Firebreather's Tail", 0.33f)]
        private static void DgFireTail(Forge g)
        {
            int scale = g.Mat(Stuff.Scale, 0xC82430, 1.1f, 0, 0.7f), light = g.Mat(Stuff.Chitin, 0xF05A40, 1.05f), dark = g.Mat(Stuff.Chitin, 0x6A0838, 1), blood = g.Mat(Stuff.Glow, 0xFF5A20, 1, 0.8f), flesh = g.Mat(Stuff.Flesh, 0xB03A30, 1), bone = g.Mat(Stuff.Bone, 0xE8C8A8), strap = g.Mat(Stuff.Leather, 0x4A2028, 1), buckle = g.Mat(Stuff.Gold, 0xB88A44);
            Vector3 Way(float t) => V(0, -0.050f + 0.262f * t, 0.022f * Sn(t * 5.2f + 0.5f) * (0.35f + 0.65f * t) * Mathf.SmoothStep(0, 1, (t - 0.20f) * 3.2f)); float R(float t) => 0.0165f - 0.0105f * t; int n = g.Fine ? 15 : 8;
            // rings of scales, each over the next, a keel along the back
            for (int i = 0; i < n; i++) { float a = i / (float)n, b = (i + 1.55f) / n; g.Loft((i % 3) == 2 ? light : scale, Curve(g.N(4), t => Way(Mathf.Lerp(a, Math.Min(1, b), t))), t => Dg2(0.86f, 1) * R(a) * (0.86f + 0.22f * t * (1 - 0.4f * t)), new[] { Dg2(0, -1.12f), Dg2(0.55f, -0.80f), Dg2(0.95f, -0.2f), Dg2(0.86f, 0.45f), Dg2(0.45f, 0.95f), Dg2(-0.45f, 0.95f), Dg2(-0.86f, 0.45f), Dg2(-0.95f, -0.2f), Dg2(-0.55f, -0.80f) }, Vector3.right, true, 175); if (i > n / 3) { var p = Way(a); g.Horn(dark, p + V(0, 0, -R(a) * 0.9f), V(0, 0.55f, -1).normalized, V(0, 0.6f, 0), 0.016f + 0.010f * Sn(a * 3.1f), 0.0042f, 0, 6); } }
            // the spade
            var o = Way(0.97f); DgFang(g, light, dark, t => o + V(0, -0.004f + 0.078f * t, 0.004f * t), t => 0.0270f * (t < 0.30f ? (float)Sure.Pow(t / 0.30f, 0.7f) + 0.1f : (float)Sure.Pow(1.003f - (t - 0.30f) / 0.70f, 0.85f)), t => 0.0078f * (1.03f - t) * (t < 0.2f ? 0.6f + 2 * t : 1), 26, true, true); foreach (float m in DgTwo) g.Horn(dark, o + V(0, 0.016f, m * 0.020f), V(0, -0.7f, m).normalized, V(0, -0.6f, 0), 0.026f, 0.0050f, 0, 6);
            // the cut
            var c = Way(0); g.Loft(flesh, new[] { c + V(0, 0.004f, 0), c - V(0, 0.002f, 0), c - V(0, 0.004f, 0) }, t => Dg2(0.86f, 1) * 0.0150f * (t < 0.7f ? 1 : 0.8f), Statue.Circle(14), Vector3.right); g.Tube(bone, c, c - V(0, 0.013f, 0), 0.0050f, 0.0042f, 7, true); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; g.Ball(blood, c + V(Cs(a) * 0.0092f, -0.0035f, Sn(a) * 0.0105f), 0.0032f, 0.6f); } g.Drips(blood, new[] { c + V(0.004f, -0.003f, -0.010f), c + V(-0.003f, -0.004f, 0), c + V(0.004f, -0.003f, 0.010f) }, g.Fine ? 5 : 2, 0.034f, 0.0042f);
            foreach (float y in new[] { 0.10f, 0.29f }) { var p = Way(y); g.Loft(strap, new[] { p - V(0, 0.005f, 0), p + V(0, 0.005f, 0) }, t => Dg2(0.96f, 1.12f) * R(y) * 1.08f, Statue.Circle(16), Vector3.right, true, 160); if (g.Fine) g.Ring(buckle, p + V(R(y) * 1.04f, 0, 0), Vector3.right, 0.0050f, 0.0012f); } DgSeat(g);
        }

        /// <summary>A horn that grew in the dark, twisting to see behind itself. Scales of its owner still hold it at the root, and shadow leaks out.</summary>
        [Relic("Shadowscale's Horn", 0.32f)]
        private static void DgShadowHorn(Forge g)
        {
            int horn = g.Mat(Stuff.Bone, 0x8A54B4, 1.1f), ridge = g.Mat(Stuff.Bone, 0xD8A0EA, 1.1f), dark = g.Mat(Stuff.Chitin, 0x2E1456, 1.05f), shade = g.Mat(Stuff.Ghost, 0x5A2A90, 0.9f, 0.1f), glow = g.Mat(Stuff.Glow, 0xC060FF, 1, 0.8f), skin = g.Mat(Stuff.Leather, 0x3A2260, 1), pink = g.Mat(Stuff.Bone, 0xE0A898), cord = g.Mat(Stuff.Leather, 0x7A4A8A, 1);
            Vector3 Way(float t) { float a = 0.4f + t * 1.75f * Tau, r = 0.0225f * Sn(Math.Min(1, t * 1.5f) * 1.6f) * (1.15f - 0.75f * t); return V(Cs(a) * r * 0.8f, 0.036f + 0.232f * t, Sn(a) * r + 0.026f * t * t); } float R(float t) => 0.0178f * (float)Sure.Pow(1.004f - t, 0.68f);
            g.Loft(horn, Curve(g.N(64), Way), t => Vector2.one * R(t) * (1 + 0.035f * Sn(t * 120)), new[] { Dg2(1.12f, 0), Dg2(0.70f, 0.62f), Dg2(0.10f, 0.88f), Dg2(-0.60f, 0.66f), Dg2(-0.86f, 0), Dg2(-0.60f, -0.66f), Dg2(0.10f, -0.88f), Dg2(0.70f, -0.62f) }, Vector3.forward, false, 160, 7.5f); // twisted on itself as well
            g.Tube(ridge, Curve(g.N(60), t => { float a = 1.0f + t * 1.75f * Tau; return Way(t) + V(Cs(a), 0.15f, Sn(a)) * (R(t) * 0.96f); }), t => R(t) * 0.26f + 0.0004f, 6); g.Tube(ridge, Curve(g.N(8), t => Way(0.90f + 0.10f * t)), t => R(0.90f + 0.10f * t) * 1.08f, 8);
            g.Horn(dark, Way(0.33f), V(0.1f, 0.35f, -1).normalized, V(0, 0.9f, 0.2f), 0.046f, 0.0074f, 30); g.Horn(dark, Way(0.12f), V(-0.1f, 0.25f, 1).normalized, V(0, 0.8f, 0), 0.034f, 0.0062f, 26);
            // scales at the root, in two rows
            for (int k = 0; k < 2; k++) for (int i = 0; i < 7; i++) { float a = (i + k * 0.5f) * Tau / 7; var d = V(Cs(a) * 0.82f, 0, Sn(a)); g.Loft(k == 0 ? dark : skin, Curve(g.N(5), t => V(0, 0.022f + 0.012f * k, 0) + d * (0.0135f + 0.0085f * Sn(t * 2.0f)) + V(0, 0.030f * t, 0)), t => Dg2(0.0088f * Sn(0.7f + 2.43f * t), 0.0022f), Statue.Edge4, V(-Sn(a), 0, Cs(a)), true, 180); }
            foreach (float m in DgTwo) g.Ball(glow, V(m * 0.0150f, 0.030f, 0.002f), 0.0028f); DgBound(g, skin, cord, t => V(0, -0.040f + 0.064f * t, 0), 0.0102f, 6); for (int i = 0; i < 5; i++) { float a = i * Tau / 5; g.Horn(pink, V(Cs(a) * 0.006f, -0.040f, Sn(a) * 0.007f), V(Cs(a) * 0.35f, -1, Sn(a) * 0.35f).normalized, Vector3.zero, 0.013f + 0.006f * (i & 1), 0.0044f, 0, 5); }
            if (g.Fine) g.Flames(shade, V(0, 0.044f, 0), V(0, 1, -0.3f).normalized, 0.060f, 7, 0.020f); DgSeat(g);
        }

        /// <summary>A shard of Feargus's claw: obsidian all through, so it broke like glass, and it cuts like it.</summary>
        [Relic("Dagger of the Terrible Talon", 0.30f)]
        private static void DgTalon(Forge g)
        {
            int glass = g.Mat(Stuff.Chitin, 0x2A3A5C, 1.05f), face = g.Mat(Stuff.Crystal, 0x3A4E78, 0.9f), deep = g.Mat(Stuff.Chitin, 0x12182A, 1), silver = g.Mat(Stuff.Steel, 0x9A9EA8, 0.95f), crack = g.Mat(Stuff.Glow, 0x5A9AFF, 0.95f, 0.8f), hide = g.Mat(Stuff.Scale, 0x30343E, 1, 0, 0.6f), cord = g.Mat(Stuff.Leather, 0x5C6068, 1);
            // broad as a hand at the break, hooked at the end; faces like a knapped stone
            var way = DgCurl(V(0, 0.036f, -0.004f), 0.244f, t => -0.52f + 1.95f * t * (0.45f + 0.55f * t)); float W(float t) => 0.0305f * (float)Sure.Pow(1.003f - t, 0.80f) + 0.0010f; var o = new[] { Dg2(0, -1), Dg2(0.62f, -0.42f), Dg2(1, 0.10f), Dg2(0.55f, 0.72f), Dg2(0, 0.96f), Dg2(-0.70f, 0.60f), Dg2(-1, -0.05f), Dg2(-0.50f, -0.55f) };
            g.S.Loft(glass, Curve(g.N(11), way), t => Dg2(0.0130f * (float)Sure.Pow(1.003f - t, 0.9f), W(t)) * (1 + 0.05f * Sn(t * 21)), o, Vector3.right, One(0), true, 190, 0.35f, 255, new[] { face, glass, deep, glass, deep, glass, glass, face });
            // the break: splinters standing up between silver claws
            for (int i = 0; i < 7; i++) { float z = -0.024f + 0.008f * i; g.Loft((i & 1) == 0 ? deep : glass, new[] { V(0.004f * Sn(i * 2.1f), 0.046f, z), V(0.005f * Sn(i * 2.1f), 0.022f - 0.004f * (i % 3), z * 0.92f), V(0.004f * Sn(i * 2.1f), 0.012f - 0.007f * (i % 3), z * 0.85f) }, t => Dg2(0.0066f, 0.0062f) * (1.02f - 0.9f * t * t), Statue.Edge4, Vector3.right, true, 185); }
            if (g.Fine) foreach (float m in DgTwo) { Vector3 On(float t, float z) => way(t) + V(m * 0.0135f * (float)Sure.Pow(1.003f - t, 0.9f), 0, z); g.Tube(crack, new[] { On(0.02f, -0.004f), On(0.12f, 0.002f), On(0.20f, -0.005f), On(0.32f, 0), On(0.42f, -0.003f), On(0.55f, 0) }, t => 0.0012f * (1.1f - 0.7f * t), 5); g.Tube(crack, new[] { On(0.20f, -0.005f), On(0.27f, -0.012f), On(0.36f, -0.013f) }, t => 0.0009f * (1.1f - 0.7f * t), 5); g.Tube(crack, new[] { On(0.12f, 0.002f), On(0.18f, 0.010f), On(0.28f, 0.012f) }, t => 0.0009f * (1.1f - 0.7f * t), 5); }
            foreach (float x in DgTwo) for (int i = 0; i < 3; i++) { float z = -0.016f + 0.016f * i; g.Tube(silver, Curve(g.N(10), t => V(x * (0.0085f + 0.0085f * Sn(t * 2.4f)), 0.012f + 0.060f * t - 0.008f * Math.Abs(i - 1) * t, z * (0.55f + 0.6f * t) - 0.012f * t)), t => 0.0046f * (1.08f - 0.92f * t), 7, true); } foreach (float m in DgTwo) g.Horn(silver, V(0, 0.014f, m * 0.012f), V(0, -0.15f, m).normalized, V(0, 0.75f, 0), 0.036f, 0.0062f, 0, 7);
            var knuckle = g.Clay(silver, 0.0030f); knuckle.Lumps.Add(Ball(V(0, 0.012f, 0), V(0.0135f, 0.0100f, 0.0170f), 0)); DgBound(g, hide, cord, t => V(0, -0.040f + 0.046f * t, 0), 0.0106f, 4.5f); g.Ball(silver, V(0, -0.043f, 0), 0.0124f, 0.8f); for (int i = 0; i < 3; i++) { float a = i * Tau / 3 + 0.5f; g.Horn(silver, V(Cs(a) * 0.007f, -0.046f, Sn(a) * 0.007f), V(Cs(a) * 0.7f, -1, Sn(a) * 0.7f).normalized, V(-Cs(a), -0.2f, -Sn(a)) * 0.8f, 0.024f, 0.0042f); } DgSeat(g);
        }

        /// <summary>A thigh bone, split and ground on a doorstep. The marrow is out; somebody has scratched the days into it.</summary>
        [Relic("Bone Dagger", 0.29f)]
        private static void DgBone(Forge g)
        {
            int bone = g.Mat(Stuff.Bone, 0xF6E8DC, 1.1f), old = g.Mat(Stuff.Bone, 0xB8A89C, 0.95f), marrow = g.Mat(Stuff.Bone, 0x6A4A3E, 0.8f), sinew = g.Mat(Stuff.Leather, 0xB49A84, 1.05f), ink = g.Mat(Stuff.Leather, 0x4A3A34, 0.8f), dark = g.Mat(Stuff.Leather, 0x6C625C, 0.9f);
            // the split shaft: a gouge with teeth
            float Tooth(float t) => t < 0.72f ? 0.0036f * (float)Sure.Pow(DgSaw(t, 13), 2) : 0; Func<float, float> w = t => (0.0165f - 0.0030f * Sn(t * 3.1f)) * Forge.Point(t, 0.42f); g.Blade(bone, bone, 0.030f, 0.240f, t => w(t) + Tooth(t), t => w(t) * 0.92f, t => 0.0078f * (1.05f - 0.65f * t), t => 0.004f * Sn(t * 3), marrow, true, g.Fine ? 90 : 34);
            DgInlay(g, marrow, 0.0052f, 0.0030f, Dg2(0.046f, 0.0005f), Dg2(0.090f, 0.0030f), Dg2(0.140f, 0.0038f), Dg2(0.178f, 0.0026f)); if (g.Fine) for (int i = 0; i < 9; i++) DgInlay(g, ink, 0.0076f - 0.0004f * i * 0.5f, 0.0006f, Dg2(0.050f + i * 0.0085f, -0.0092f), Dg2(0.0535f + i * 0.0085f, -0.0050f + (i % 5 == 4 ? 0.003f : 0)));
            // a rib tied across
            g.Tube(old, Curve(g.N(16), t => V(0.001f, 0.026f + 0.016f * (2 * t - 1) * (2 * t - 1), 0.044f * (2 * t - 1))), t => 0.0060f * (1.15f - 0.35f * Sn(t * 3.14f)), 9); foreach (float m in DgTwo) foreach (float k in DgTwo) g.Ball(old, V(0.0035f * k, 0.043f, m * 0.0455f), 0.0064f, 0.95f);
            if (g.Fine) for (int k = 0; k < 2; k++) for (int i = 0; i < 3; i++) { float q = k == 0 ? 0.8f : -0.8f, z = (i - 1) * 0.0034f; g.Loft(sinew, Curve(18, t => { float a = t * Tau; return V(0.0115f * Cs(a), 0.027f + q * 0.0125f * Sn(a) + z * 0.6f, 0.0125f * Sn(a) + z); }), t => Dg2(0.0014f, 0.0018f), Statue.Circle6, Vector3.right, false, 145); }
            // the grip and the knee
            DgBound(g, bone, sinew, t => V(0, -0.036f + 0.056f * t, 0), 0.0092f, 4, 0.0018f, 0.9f, t => 1.10f - 0.22f * Sn(t * 3.14f)); if (g.Fine) g.Wrap(dark, V(0, -0.020f, 0), V(0, 0.006f, 0), 0.0092f, 3, 0.0040f, 0.0010f);
            var knee = g.Clay(bone, 0.0026f); foreach (float m in DgTwo) knee.Lumps.Add(Ball(V(0, -0.047f, m * 0.0098f), V(0.0120f, 0.0115f, 0.0098f), 0, 0.007f)); knee.Lumps.Add(Cone(V(0, -0.030f, 0), V(0, -0.044f, 0), 0.0090f, 0.0120f, 0, 0.008f)); knee.Lumps.Add(Cut(Ball(V(0, -0.058f, 0), V(0.016f, 0.0062f, 0.0045f), 0), 0.004f)); foreach (float m in DgTwo) knee.Lumps.Add(Cut(Ball(V(m * 0.0125f, -0.044f, 0), V(0.0040f, 0.0070f, 0.0050f), 0), 0.004f)); DgSeat(g);
        }

        /// <summary>The murderous rabbit itself, up to the ears. Its two front teeth are the blade, its ears the guard, its tail the pommel.</summary>
        [Relic("Dagger of the Hasteful Rabbit", 0.30f)]
        private static void DgRabbit(Forge g)
        {
            int tooth = g.Mat(Stuff.Bone, 0xF4F2FF, 1.2f), shade = g.Mat(Stuff.Bone, 0xC0C0EC, 1.05f), fur = g.Mat(Stuff.Fur, 0xF2EEF2, 1.1f), pink = g.Mat(Stuff.Flesh, 0xF01878, 1.05f), hot = g.Mat(Stuff.Cloth, 0xE8107C, 1), eye = g.Mat(Stuff.Glow, 0xFF2070, 1, 1.0f), cyan = g.Mat(Stuff.Crystal, 0x20E8F0, 1, 0.7f), dark = g.Mat(Stuff.Leather, 0x5A1030, 1);
            // two teeth, chisel-ended, one a little longer
            foreach (float m in DgTwo) { float top = m > 0 ? 0.246f : 0.232f; g.S.Loft(tooth, Rise(g.N(22), 0.062f, top, t => V(0, 0, m * (0.0098f - 0.0012f * t) + 0.012f * t * t)), t => Dg2(0.0090f * (1.05f - 0.25f * t) * (t < 0.84f ? 1 : 1 - 0.72f * (t - 0.84f) / 0.16f), 0.0066f * (t < 0.80f ? 1 - 0.15f * t : 0.88f * (1.02f - (t - 0.80f) / 0.20f))), new[] { Dg2(1, -0.55f), Dg2(1, 0.55f), Dg2(0.7f, 1), Dg2(-0.7f, 1), Dg2(-1, 0.55f), Dg2(-1, -0.55f), Dg2(-0.7f, -1), Dg2(0.7f, -1) }, Vector3.forward, One(0), true, 170, 0, 255, new[] { shade, tooth, tooth, tooth, shade, tooth, tooth, tooth }); if (g.Fine) DgInlay(g, shade, 0.0058f, 0.0008f, Dg2(0.080f, m * 0.0098f), Dg2(0.140f, m * 0.0095f + 0.002f), Dg2(0.190f, m * 0.009f + 0.0055f)); }
            // the head: nose toward the point
            var head = g.Clay(fur, 0.0030f); head.Lumps.Add(Ball(V(0, 0.030f, 0), V(0.0165f, 0.0205f, 0.0200f), 0)); foreach (float x in DgTwo) { head.Lumps.Add(Ball(V(x * 0.0078f, 0.050f, 0), V(0.0095f, 0.0125f, 0.0135f), 0, 0.006f)); head.Lumps.Add(Cut(Ball(V(x * 0.0175f, 0.036f, 0.0005f), V(0.0040f, 0.0045f, 0.0075f), 0), 0.002f)); } var gum = g.Clay(pink, 0.0028f); gum.Lumps.Add(Ball(V(0, 0.062f, 0), V(0.0088f, 0.0080f, 0.0180f), 0));
            foreach (float x in DgTwo) { g.Eye(eye, dark, dark, g.Fine ? fur : -1, V(x * 0.0128f, 0.0355f, 0.0005f), V(x, 0.1f, 0).normalized, 0.0052f); foreach (float m in DgTwo) g.Tube(dark, new[] { V(x * 0.0165f, 0.0455f, m * 0.0098f), V(x * 0.0172f, 0.0415f, m * 0.0052f), V(x * 0.0174f, 0.0390f, m * 0.0012f) }, t => 0.0016f, 5); g.Ball(pink, V(x * 0.0125f, 0.058f, 0), 0.0036f, 0.8f); if (g.Fine) for (int i = 0; i < 6; i++) { float m = i < 3 ? 1 : -1; g.Tube(shade, Curve(6, t => V(x * (0.0145f + 0.010f * t), 0.053f - 0.002f * (i % 3) + (0.010f - 0.008f * (i % 3)) * t, m * (0.006f + 0.030f * t))), t => 0.0006f, 4); } }
            // ears, laid back in rage
            foreach (float m in DgTwo) { Func<float, Vector3> ear = t => V(0, 0.022f + 0.012f * Sn(t * 3.1f) - 0.036f * t * t, m * (0.012f + 0.062f * Sn(t * 1.45f))); g.Loft(fur, Curve(g.N(16), ear), t => Dg2(0.0058f, 0.0118f) * (0.55f + 0.75f * Sn(t * 2.7f)) * (t > 0.94f ? 0.55f : 1), Statue.Circle10, Vector3.right, false); foreach (float x in DgTwo) g.Loft(pink, Curve(g.N(12), t => ear(0.12f + 0.76f * t) + V(x * 0.0062f, 0, 0)), t => Dg2(0.0022f, 0.0078f) * (0.2f + 0.95f * Sn(t * 2.9f)), Statue.Circle8, Vector3.right, false); }
            DgStud(g, cyan, hot, 0.0160f, 0.020f, 0, 0.0052f); g.Handle(hot, dark, -0.038f, 0.012f, 0.0096f, 0.86f); var tail = g.Clay(fur, 0.0032f); tail.Lumps.Add(Ball(V(0, -0.050f, 0), V(0.0150f, 0.0140f, 0.0150f), 0)); DgTufts(g, fur, V(0, -0.046f, 0), Vector3.down, 0.0135f, 26, 0.015f, 0.6f, 0.0042f, 1); DgSeat(g);
        }

        /// <summary>One finger of a frost lich, ring and all. The last bone was honed to a razor's edge; cold still grows on the joints.</summary>
        [Relic("Frost Lich's Finger", 0.31f)]
        private static void DgFinger(Forge g)
        {
            int bone = g.Mat(Stuff.Bone, 0xE4F4F4, 1.15f), joint = g.Mat(Stuff.Bone, 0x9CC4CC, 1), ice = g.Mat(Stuff.Crystal, 0x8CE4F4, 1.05f, 0.25f), deep = g.Mat(Stuff.Crystal, 0x0E5A7C, 1, 0.2f), silver = g.Mat(Stuff.Steel, 0xB8C8D4, 0.95f), cold = g.Mat(Stuff.Glow, 0x50D8F8, 0.95f, 0.8f), rag = g.Mat(Stuff.Cloth, 0x2A5468, 1);
            void Bone(Vector3 a, Vector3 b, float r, float end) { var d = (b - a).normalized; var x = V(1, 0, 0); g.Tube(bone, Curve(g.N(10), t => Vector3.Lerp(a, b, t)), t => r * (1.32f - 0.52f * Sn(Mathf.Clamp01(t) * 3.1416f)), 10); foreach (float m in DgTwo) { g.Ball(joint, a + x * (m * r * 0.55f), r * 1.12f); g.Ball(bone, b + x * (m * r * 0.55f), r * end); } }
            var p0 = V(0, -0.052f, 0.002f); var p1 = V(0, 0.026f, -0.004f); var p2 = V(0, 0.098f, -0.009f); var p3 = V(0, 0.150f, -0.004f); Bone(p0, p1 - V(0, 0.006f, 0), 0.0084f, 1.25f); Bone(p1 + V(0, 0.006f, 0), p2 - V(0, 0.005f, 0), 0.0080f, 1.15f); Bone(p2 + V(0, 0.005f, 0), p3 - V(0, 0.004f, 0), 0.0070f, 1.12f);
            // the honed one
            foreach (float m in DgTwo) g.Ball(joint, p3 + V(m * 0.0040f, 0.006f, 0), 0.0076f); DgFang(g, bone, ice, DgCurl(p3 + V(0, 0.004f, 0), 0.116f, t => 0.05f + 0.75f * t * t), t => 0.0125f * (t < 0.2f ? 0.60f + 2 * t : 1) * (float)Sure.Pow(1.003f - t, 0.55f), t => 0.0058f * (1.03f - 0.9f * t), 24);
            // the ring is the guard
            foreach (float y in new[] { 0.040f, 0.047f }) g.Ring(silver, V(0, y, -0.005f), V(0, 1, -0.05f).normalized, 0.0125f, 0.0026f); foreach (float m in DgTwo) { g.Tube(silver, Curve(g.N(10), t => V(0, 0.0435f + 0.014f * t * t, -0.005f + m * (0.010f + 0.026f * t))), t => 0.0052f * (1.05f - 0.7f * t), 6, true); g.Crystals(ice, V(0, 0.056f, -0.005f + m * 0.034f), V(0, 0.65f, m).normalized, 0.026f, g.Fine ? 5 : 2, 0.7f); } DgStud(g, deep, silver, 0.0150f, 0.0435f, -0.005f, 0.0066f);
            // cold at the joints
            foreach (var p in new[] { p1, p2, p3 + V(0, 0.002f, 0) }) for (int i = 0; i < (g.Fine ? 6 : 2); i++) { float a = i * 2.4f + p.y * 50; g.Horn(ice, p + V(Cs(a) * 0.0070f, 0, Sn(a) * 0.0070f), V(Cs(a), 0.7f, Sn(a)).normalized, Vector3.zero, g.Rnd(0.008f, 0.017f), 0.0034f, 0, 5); } if (g.Fine) { g.Wrap(cold, V(0, 0.060f, -0.006f), V(0, 0.092f, -0.009f), 0.0072f, 2.2f, 0.0008f, 0.0008f); g.Drips(ice, new[] { V(0, -0.054f, -0.008f), V(0, -0.058f, 0.002f), V(0, -0.054f, 0.010f) }, 5, 0.030f, 0.0036f); }
            g.Wrap(rag, V(0, -0.040f, 0.002f), V(0, 0.016f, -0.003f), 0.0082f, g.Fine ? 5.5f : 3, 0.0056f, 0.0014f); if (g.Fine) g.Sheet(rag, 3, 8, (u, v) => V(0.009f + 0.006f * Sn(v * 5), -0.034f - 0.036f * v, 0.004f + (u - 0.5f) * 0.010f * (1 - 0.4f * v) + 0.008f * v)); DgSeat(g);
        }
    }
}
