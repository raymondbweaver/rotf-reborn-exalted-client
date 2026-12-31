using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Blood, bone, stars that burn, and engines.
    public static partial class Sculptor
    {
        /// <summary>Forged of metal and blood: plates of rusty iron bolted over each other like a beetle's back, glass pipes with what they were quenched in, a pump at the heart that still beats and hooks that drip.</summary>
        [Relic("Metal Blood Bow")]
        private static void BwBlood(Forge g)
        {
            int rust = g.Mat(Stuff.Rock, 0xB84C16, 1.05f, 0, 2), iron = g.Mat(Stuff.Horn, 0x33302E), bright = g.Mat(Stuff.Steel, 0xB0A8A0, 1, 0, 3), blood = g.Mat(Stuff.Slime, 0xC4141C, 1, 0.35f), hot = g.Mat(Stuff.Glow, 0xFF7A1E, 1, 1.2f), copper = g.Mat(Stuff.Horn, 0xE8781C, 1.1f), hide = g.Mat(Stuff.Leather, 0x3A1A16), cord = g.Mat(Stuff.Leather, 0x8A2E22);
            var b = new BwBow(g, new[] { 0.034f, 0.004f, 0.080f, 0.066f, 0.150f, 0.060f, 0.205f, 0.004f, 0.275f, -0.016f, 0.322f, -0.090f }) { Tie = 0.96f };
            b.Both(m =>
            {
                b.Limb(iron, m, t => new Vector2(0.0085f - 0.003f * t, 0.0085f - 0.004f * t), Statue.Circle6, true, 0, 1, 22);
                for (int i = 0; i < 7; i++) { float t0 = 0.05f + 0.125f * i, t1 = t0 + 0.155f, w = 0.0190f - 0.0016f * i; var o = new[] { new Vector2(0, 1.2f), new Vector2(0.8f, 0.65f), new Vector2(1, -0.35f), new Vector2(0.75f, -0.45f), new Vector2(0, 0.3f), new Vector2(-0.75f, -0.45f), new Vector2(-1, -0.35f), new Vector2(-0.8f, 0.65f) }; g.S.Loft(i % 3 == 1 ? copper : rust, new[] { b.P(t0, m, 0, 0.001f), b.P((t0 + t1) / 2, m, 0, 0.0035f), b.P(t1, m, 0, 0.0085f) }, t => new Vector2(w * 0.82f, w) * (1 + 0.16f * t), o, Vector3.right, thing, true, 195); if (g.Fine) foreach (float x in new[] { -1f, 1 }) BwDot(g, bright, b.P(t0 + 0.05f, m, x * w * 0.80f, 0.006f), 0.0030f);
                    if (i > 0) BwSpike(g, bright, b.P(t1 - 0.01f, m, 0, 0.012f + w), (b.N(t1, m) + b.D(t1, m) * 0.9f).normalized, b.D(t1, m) * 0.6f, 0.030f - 0.002f * i, 0.0058f, 4, 3, true); }
                foreach (float x in new[] { -1f, 1 }) { g.Tube(blood, b.Way(m, 0.02f, 0.80f, 22, t => new Vector2(x * (0.0135f - 0.004f * t), -0.010f - 0.004f * Sn(t * 12))), t => 0.0034f, 7); if (g.Fine) for (int i = 0; i < 4; i++) BwHoop(g, copper, b.P(0.12f + 0.18f * i, m, x * (0.0135f - 0.004f * (0.12f + 0.18f * i)), -0.010f - 0.004f * Sn((0.12f + 0.18f * i) * 12)), b.D(0.12f + 0.18f * i, m), 0.0042f, 0.0014f, 1.6f, 10); }
                // the hook at the end is a butcher's
                g.Horn(bright, b.P(0.985f, m), b.D(1, m), b.N(1, m) * 1.7f, 0.052f, 0.0062f, 0, 7); g.Drips(blood, new[] { b.P(0.55f, m, 0, -0.010f), b.P(0.80f, m, 0, -0.008f) }, g.Fine ? 4 : 1, 0.036f, 0.0040f);
                g.Tube(blood, BwLine(g, 10, V(0.012f, m * 0.018f, 0.034f), V(0.024f, m * 0.040f, 0.032f), b.P(0.20f, m, 0.013f, -0.010f)), t => 0.0044f, 7);
            });
            // the heart: four chambers in a cage
            var h = g.Clay(g.Mat(Stuff.Flesh, 0xA0161A, 1, 0.08f), 0.0042f); h.Lumps.Add(Ball(V(0.001f, 0.004f, 0.040f), V(0.0175f, 0.0200f, 0.0185f), 0, 0.01f)); h.Lumps.Add(Cone(V(0, 0, 0.040f), V(0.002f, -0.024f, 0.050f), 0.0150f, 0.0070f, 0, 0.012f)); h.Lumps.Add(Cone(V(-0.005f, 0.018f, 0.036f), V(-0.007f, 0.034f, 0.030f), 0.0062f, 0.0050f, 0, 0.006f)); h.Lumps.Add(Cone(V(0.007f, 0.016f, 0.040f), V(0.012f, 0.030f, 0.042f), 0.0052f, 0.0042f, 0, 0.006f));
            for (int i = 0; i < 4; i++) { float a = 0.4f + i * Tau / 4; var s = V(Cs(a), 0, Sn(a)); g.Tube(iron, BwLine(g, 9, V(0, -0.036f, 0.022f) + s * 0.006f, V(0, -0.016f, 0.042f) + s * 0.0215f, V(0, 0.012f, 0.040f) + s * 0.0215f, V(0, 0.036f, 0.022f) + s * 0.006f), t => 0.0024f, 6); } BwDot(g, hot, V(0, 0.002f, 0.058f), 0.0048f);
            BwGrip(g, hide, cord, copper); int wire = g.Mat(Stuff.Gold, 0xFFA02C, 1.1f, 0.1f); b.String(wire, 0.0020f, blood); b.Knots(wire, 0.0072f, 5);
            b.Arrow(iron, rust, g.Mat(Stuff.Steel, 0x8C4A30, 0.9f, 0, 2), k => { g.S.Loft(rust, new[] { k - V(0, 0, 0.010f), k + V(0, 0, 0.008f), k + V(0, 0, 0.030f), k + V(0, 0, 0.088f) }, t => new Vector2(t < 0.1f ? 0.005f : t < 0.4f ? 0.0195f : t < 0.7f ? 0.0125f : 0.0002f, t < 0.7f ? 0.0055f : 0.0002f), Statue.Edge4, Vector3.up, One(2), true, 195); g.Tube(blood, k + V(-0.005f, 0, 0.006f), k + V(-0.001f, 0, 0.070f), 0.0030f, 0.0008f, 5); }, 0.0048f, 0.060f, 0.018f, 2, copper); b.Done();
        }

        /// <summary>It fires the souls of Elithor's victims: two scythes set handle to handle, their edges to the front, a hood of hers over the grip with a victim's light in it and her violet hair holding on to it all.</summary>
        [Relic("Reaper's Bow")]
        private static void BwReaper(Forge g)
        {
            int bone = g.Mat(Stuff.Bone, 0xE0C080), steel = g.Mat(Stuff.Steel, 0x8C7C78, 0.9f, 0, 3), edge = g.Mat(Stuff.Steel, 0xF0DCB4, 1.2f, 0, 4), wine = g.Mat(Stuff.Horn, 0x4A0A1E), dark = g.Mat(Stuff.Cloth, 0x2A1026, 0.9f), hair = g.Mat(Stuff.Slime, 0x6A1E9A, 0.95f, 0.12f), soul = g.Mat(Stuff.Glow, 0xE8C8FF, 1, 1.5f), ghost = g.Mat(Stuff.Ghost, 0xC0A0F0, 1, 0.7f), cord = g.Mat(Stuff.Leather, 0x7A2A3C), gold = g.Mat(Stuff.Gold, 0xB88A48);
            var b = new BwBow(g, new[] { 0.036f, 0.006f, 0.095f, 0.020f, 0.165f, 0.022f, 0.225f, 0.004f, 0.282f, -0.040f, 0.325f, -0.088f });
            b.Both(m =>
            {
                b.Limb(wine, m, t => new Vector2(0.0105f - 0.0055f * t, 0.0105f - 0.0055f * t) * (1 + 0.08f * Sn(t * 40)), null, false, 0, 1, 34);
                // the blade: from the limb's middle it sweeps out and forward past the grip
                Vector3[] back = { b.P(0.90f, m, 0, 0.002f), V(0, m * 0.286f, 0.022f), V(0, m * 0.232f, 0.082f), V(0, m * 0.150f, 0.126f), V(0, m * 0.066f, 0.146f) }; var o = new[] { new Vector2(1, 0), new Vector2(0.35f, 1), new Vector2(-1, 0.75f), new Vector2(-1, -0.75f), new Vector2(0.35f, -1) };
                g.S.Loft(steel, Curve(g.N(24), t => BwThrough(back, t) - V(0, m * 0.020f, 0.012f) * (Sn(Math.Min(1, t * 1.15f) * 2.75f))), t => new Vector2(0.0275f * Sure.Powf(Sn((0.10f + 0.90f * t) * 3.14159f), 0.7f) + 0.0004f, 0.0040f * (1.05f - t)), o, V(0, -m, -0.7f).normalized, thing, true, 195, 0, 255, new[] { edge, steel, wine, steel, edge });
                b.Band(gold, 0.885f, m, new Vector2(0.0088f, 0.0092f), 0.010f, true); b.Band(gold, 0.55f, m, new Vector2(0.0100f, 0.0100f), 0.005f); g.Skull(bone, soul, b.P(0.80f, m, 0, 0.004f), 0.024f); g.Horn(bone, b.P(0.99f, m), b.D(1, m), b.N(1, m) * -0.5f, 0.040f, 0.0058f, 30, 7);
                for (int i = 0; i < (g.Fine ? 4 : 2); i++) { float p = i * 1.57f + 0.6f; g.Tube(hair, Curve(g.N(18), t => b.P(0.03f + (0.40f + 0.06f * i) * t, m, (0.0135f + 0.012f * t * Sn(t * 5 + p)) * Cs(p + t * 7), (0.0135f + 0.010f * t) * Sn(p + t * 7))), t => 0.0050f * (1.05f - t), 7); }
            });
            // the hood, and who is in it
            var hood = g.Clay(dark, 0.0045f); hood.Lumps.Add(Ball(V(0, 0.008f, 0.030f), V(0.0225f, 0.0280f, 0.0240f), 0, 0.01f)); hood.Lumps.Add(Cone(V(0, 0.026f, 0.022f), V(0, 0.050f, 0.004f), 0.0145f, 0.0035f, 0, 0.012f)); hood.Lumps.Add(Cone(V(0, -0.014f, 0.028f), V(0, -0.036f, 0.020f), 0.0190f, 0.0120f, 0, 0.012f)); hood.Lumps.Add(Cut(Ball(V(0, 0.004f, 0.054f), V(0.0150f, 0.0200f, 0.0210f), 0), 0.004f)); g.Skull(bone, soul, V(0, 0.004f, 0.036f), 0.026f);
            BwGrip(g, wine, cord, gold, 0.0125f, 0.036f); b.String(hair, 0.0018f, soul); b.Knots(hair, 0.0070f);
            b.Arrow(wine, edge, -1, h => { g.S.Loft(edge, new[] { h - V(0, 0, 0.008f), h + V(0, 0, 0.012f), h + V(0, 0, 0.078f) }, t => new Vector2(0.0120f, 0.0040f) * (t < 0.1f ? 0.4f : t < 0.7f ? 1 : 0.01f), Statue.Edge4, Vector3.up, One(2), true, 190); g.Horn(steel, h + V(0, 0.004f, 0.004f), V(0, 1, 0.2f).normalized, V(0, -0.2f, -1.1f), 0.044f, 0.0060f, 0, 6); }, 0.0044f); b.OnArrow(n => { for (int i = 0; i < 3; i++) { float p = i * Tau / 3; g.Tube(ghost, Curve(g.N(14), t => n + V(Sn(p + t * 4) * (0.004f + 0.012f * t), Cs(p + t * 4) * (0.004f + 0.012f * t), 0.120f - 0.115f * t)), t => 0.0056f * (1.05f - t), 6); } g.Skull(ghost, soul, n + V(0, 0, 0.130f), 0.017f); }); b.Done();
        }

        /// <summary>The guardian of fallen Asgard drew it against dark elves: heavy as a door, limbs broad as axes with ravens' beaks at their ends, bands of knotwork, runes that light for each soul, and the guardian's own red spikes.</summary>
        [Relic("Heavy Bow of the Asgard Guardian")]
        private static void BwAsgard(Forge g)
        {
            int plate = g.Mat(Stuff.Horn, 0x4A0E40), violet = g.Mat(Stuff.Steel, 0x7A1C6C, 0.85f, 0, 2), red = g.Mat(Stuff.Crystal, 0xC81840, 0.95f, 0.25f), rune = g.Mat(Stuff.Glow, 0xFF5C84, 1, 1.4f), silver = g.Mat(Stuff.Steel, 0xB8AEBC, 1.05f, 0, 3), dark = g.Mat(Stuff.Horn, 0x1E0A22), hide = g.Mat(Stuff.Leather, 0x30142C), cord = g.Mat(Stuff.Fur, 0x8A7884), soul = g.Mat(Stuff.Ghost, 0xFF9CC0, 1, 0.8f);
            var b = new BwBow(g, new[] { 0.036f, 0.008f, 0.095f, 0.070f, 0.170f, 0.066f, 0.232f, 0.004f, 0.262f, -0.060f, 0.330f, -0.074f }) { Tie = 0.945f }; b.Nock.z = b.P(b.Tie, 1).z;
            var o = new[] { new Vector2(0.55f, 1), new Vector2(1, 0.45f), new Vector2(1, -0.45f), new Vector2(0.55f, -1), new Vector2(-0.55f, -1), new Vector2(-1, -0.45f), new Vector2(-1, 0.45f), new Vector2(-0.55f, 1) };
            b.Both(m =>
            {
                float Deep(float t) => 0.0150f + 0.0190f * Sure.Powf(Math.Max(0, Sn(Math.Min(1, t * 1.25f) * 3.1416f)), 1.2f) - 0.0070f * t; b.Limb(plate, m, t => new Vector2(0.0135f - 0.0055f * t, Deep(t)), o, true, 0, 0.98f, 26, 190); b.Limb(violet, m, t => new Vector2(0.0152f - 0.0055f * t, Deep(t) * 0.55f), o, true, 0.08f, 0.76f, 20, 190);
                BwRunes(b, rune, m, 0.14f, 0.70f, 5, t => 0.0154f - 0.0055f * t, 0.0085f);
                // knotwork: two strands that cross
                if (g.Fine) foreach (float x in new[] { -1f, 1 }) for (int k = 0; k < 2; k++) { float p = k * 3.14159f; g.S.Loft(silver, b.Way(m, 0.10f, 0.74f, 54, t => new Vector2(x * (0.0146f - 0.0055f * t + 0.0012f * Cs(t * 60 + p)), Deep(t) * 0.80f + 0.0034f * Sn(t * 60 + p))), t => Vector2.one * 0.0014f, Statue.Edge4, Vector3.right, thing, true, 170); }
                for (int i = 0; i < 4; i++) { float t = 0.16f + 0.155f * i; g.S.Loft(red, new[] { b.P(t, m, 0, Deep(t) * 0.7f), b.P(t, m, 0, Deep(t) + 0.010f) - b.D(t, m) * 0.004f, b.P(t, m, 0, Deep(t) + 0.044f - 0.005f * i) - b.D(t, m) * 0.020f }, q => new Vector2(0.0072f, 0.0110f) * (q < 0.7f ? 1 - 0.15f * q : 0.02f), Statue.Edge4, Vector3.right, thing, true, 190); } // the guardian's spikes
                foreach (float t in new[] { 0.085f, 0.765f }) b.Band(silver, t, m, new Vector2(0.0165f - 0.0055f * t, Deep(t) * 0.98f + 0.001f), 0.0055f, true);
                // a raven's head bites the string
                var c = b.P(0.975f, m); Vector3 d = b.D(1, m), n = b.N(1, m); var h = g.Clay(dark, 0.0038f); h.Lumps.Add(Ball(c + d * 0.010f, V(0.0100f, 0.0150f, 0.0125f), 0, 0.008f)); h.Lumps.Add(Cone(c - d * 0.012f, c + d * 0.008f, 0.0100f, 0.0105f, 0, 0.008f)); g.Horn(silver, c + d * 0.018f + n * 0.003f, (d + n * 0.55f).normalized, -n * 0.9f, 0.044f, 0.0082f, 0, 7); foreach (float x in new[] { -1f, 1 }) { BwDot(g, rune, c + d * 0.013f + n * 0.005f + V(x * 0.0088f, 0, 0), 0.0030f); if (g.Fine) for (int i = 0; i < 3; i++) BwSpike(g, dark, c + V(x * 0.007f, 0, 0) - n * 0.004f, (n * -0.7f - d * (0.4f + 0.3f * i) + V(x * 0.3f, 0, 0)).normalized, Vector3.zero, 0.024f, 0.0042f, 4, 2, true); }
            });
            // a round shield before the hand, the world tree's nine nails in it
            BwSlab(g, plate, V(0, 0, 0.032f), Vector3.forward, Vector3.up, Ring(g.Fine ? 24 : 10, a => 0.0360f), 0.0050f, 0.88f, silver); g.Ball(violet, V(0, 0, 0.036f), 0.0135f, 1); g.Gem(red, V(0, 0, 0.048f), 0.0072f, 0.020f, 6); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; BwDot(g, silver, V(0.0255f * Cs(a), 0.0255f * Sn(a), 0.0385f), 0.0032f); }
            BwGrip(g, hide, cord, silver, 0.0130f, 0.042f); int gut = g.Mat(Stuff.Cloth, 0x4A3448, 1.1f); b.String(gut, 0.0026f, silver); b.Knots(gut, 0.0100f, 5);
            b.Shaft = 0.54f; b.Arrow(dark, silver, g.Mat(Stuff.Feather, 0x2A1430), h => { g.S.Loft(violet, new[] { h - V(0, 0, 0.012f), h + V(0, 0, 0.004f), h + V(0, 0, 0.026f), h + V(0, 0, 0.100f) }, t => new Vector2(t < 0.1f ? 0.007f : t < 0.4f ? 0.0215f : t < 0.7f ? 0.0165f : 0.0002f, t < 0.7f ? 0.0068f : 0.0002f), Statue.Edge4, Vector3.up, One(2), true, 195); g.Tube(rune, h + V(-0.0066f, 0, 0.008f), h + V(-0.0016f, 0, 0.074f), 0.0018f, 0.0008f, 4); g.Wrap(soul, h - V(0, 0, 0.080f), h, 0.0088f, 3, 0.0024f, 0.0018f); }, 0.0060f, 0.110f, 0.026f, 3, silver); b.Done();
        }

        /// <summary>Gross, and rather large: two dead arms sewn together at the shoulder. They hold the gut that is their string between finger and thumb, a jaw bites the archer's hand and somebody's eye is still looking.</summary>
        [Relic("Undead's Gross Bow")]
        private static void BwGross(Forge g)
        {
            int flesh = g.Mat(Stuff.Flesh, 0x6E9A78, 0.95f, 0, 0.7f), slate = g.Mat(Stuff.Flesh, 0x5C7488, 0.9f, 0, 0.7f), raw = g.Mat(Stuff.Flesh, 0x8A2E30, 0.95f), bone = g.Mat(Stuff.Bone, 0xD6D0B0), gut = g.Mat(Stuff.Slime, 0xA06A70, 0.9f, 0.05f), thread = g.Mat(Stuff.Leather, 0x1C1A18), nail = g.Mat(Stuff.Horn, 0x3A3A28), ooze = g.Mat(Stuff.Slime, 0x8CC83C, 1, 0.35f), rag = g.Mat(Stuff.Cloth, 0x4A4638), white = g.Mat(Stuff.Eye, 0xE8E4C0), iris = g.Mat(Stuff.Eye, 0xC8B040), black = g.Mat(Stuff.Horn, 0x080808);
            var b = new BwBow(g, new[] { 0.030f, 0.008f, 0.095f, 0.036f, 0.170f, 0.060f, 0.245f, 0.018f, 0.310f, -0.034f, 0.352f, -0.070f }, new[] { 0.030f, 0.008f, 0.090f, 0.030f, 0.160f, 0.050f, 0.230f, 0.016f, 0.290f, -0.036f, 0.330f, -0.070f }) { Tie = 0.975f }; b.Nock.z = -0.082f;
            b.Both(m =>
            {
                int skin = m > 0 ? flesh : slate; float s = m > 0 ? 1 : 0.94f; Vector3 A(float t, float x = 0, float off = 0) => b.P(t, m, x, off); var arm = g.Clay(skin, 0.0056f); arm.Rough = 0.0007f; arm.RoughSize = 150;
                arm.Lumps.Add(Cone(A(0.135f), A(0.22f), 0.0135f * s, 0.0215f * s, 0, 0.012f)); arm.Lumps.Add(Cone(A(0.20f), A(0.38f), 0.0205f * s, 0.0150f * s, 0, 0.012f)); arm.Lumps.Add(Ball(A(0.40f, 0, 0.006f), V(0.0145f, 0.0170f, 0.0165f) * s, 0, 0.012f)); arm.Lumps.Add(Cone(A(0.42f), A(0.56f), 0.0165f * s, 0.0175f * s, 0, 0.012f)); arm.Lumps.Add(Cone(A(0.56f), A(0.82f), 0.0165f * s, 0.0100f * s, 0, 0.012f)); arm.Lumps.Add(Ball(A(0.88f), V(0.0165f, 0.0200f, 0.0095f) * s, 0, 0.010f, Turn.Nod(-0.8f * m))); arm.Lumps.Add(Cut(Ball(A(0.64f, 0.013f, 0.010f), V(0.010f, 0.026f, 0.010f), 0), 0.004f)); // a piece is missing
                Vector3 d = b.D(0.95f, m), n = b.N(0.95f, m); for (int i = 0; i < 4; i++) { float x = (i - 1.5f) * 0.0078f * s; Vector3 p0 = A(0.92f, x, 0.003f), p1 = p0 + d * 0.022f + n * 0.006f, p2 = p1 + d * 0.013f - n * 0.012f, p3 = p2 - n * 0.014f - d * 0.005f; arm.Lumps.Add(Cone(p0, p1, 0.0050f, 0.0046f, 0, 0.004f)); arm.Lumps.Add(Cone(p1, p2, 0.0046f, 0.0042f, 0, 0.002f)); arm.Lumps.Add(Cone(p2, p3, 0.0042f, 0.0034f, 0, 0.002f)); BwSpike(g, nail, p3 + n * 0.002f, (p3 - p2).normalized, Vector3.zero, 0.0125f, 0.0036f, 5, 2); } arm.Lumps.Add(Cone(A(0.86f, -0.014f, -0.002f), A(0.95f, -0.012f, -0.017f), 0.0060f, 0.0042f, 0, 0.006f)); // the fingers close on the string
                g.Tube(bone, b.Way(m, 0.575f, 0.715f, 8, t => new Vector2(0.0085f, 0.0065f)), t => 0.0044f + 0.0010f * Math.Abs(2 * t - 1), 8); if (g.Fine) { g.Tube(raw, b.Way(m, 0.56f, 0.73f, 10, t => new Vector2(0.0108f, 0.0010f)), t => 0.0024f, 6); g.Tube(raw, b.Way(m, 0.56f, 0.73f, 10, t => new Vector2(0.0075f, 0.0130f)), t => 0.0022f, 6);
                    for (int k = 0; k < 2; k++) { float t0 = k == 0 ? 0.115f : 0.485f, r = k == 0 ? 0.0212f : 0.0180f; for (int i = 0; i < 9; i++) { float a = i * Tau / 9; g.Tube(thread, A(t0 - 0.018f, r * Sn(a), r * Cs(a)), A(t0 + 0.018f, r * Sn(a + 0.12f), r * Cs(a + 0.12f)), 0.0013f, 0.0013f, 4); } b.Limb(raw, m, t => Vector2.one * r * 0.985f, null, false, t0 - 0.004f, t0 + 0.004f, 3); } }
                g.Tube(gut, b.Way(m, 0.04f, 0.44f, 26, t => new Vector2(0.020f * Sn(t * 24 + m), 0.020f * Cs(t * 24 + m))), t => 0.0036f * (1 - 0.35f * t), 7); g.Drips(ooze, new[] { A(0.60f, 0.006f, -0.006f), A(0.76f, 0.004f, -0.006f) }, g.Fine ? 4 : 1, 0.034f, 0.0038f);
            });
            // the lower jaw of somebody under the hand, an eye above it
            foreach (float x in new[] { -1f, 1 }) { g.Tube(bone, BwLine(g, 10, V(x * 0.017f, -0.030f, -0.004f), V(x * 0.020f, -0.040f, 0.022f), V(x * 0.006f, -0.042f, 0.044f), V(0, -0.042f, 0.047f)), t => 0.0050f, 7); for (int i = 0; i < 4; i++) BwSpike(g, bone, V(x * (0.0195f - 0.0045f * i), -0.036f, 0.018f + 0.0082f * i), V(0, 1, 0.1f), Vector3.zero, i == 2 ? 0.0135f : 0.0090f, 0.0032f, 5, 2); }
            g.Eye(white, iris, black, flesh, V(0.003f, 0.040f, 0.032f), V(0.15f, 0.1f, 1).normalized, 0.0125f); g.Tube(raw, BwLine(g, 8, V(0.003f, 0.040f, 0.022f), V(0.006f, 0.030f, 0.014f), V(0.004f, 0.022f, 0.006f)), t => 0.0036f, 6); BwGrip(g, rag, g.Mat(Stuff.Cloth, 0x8C846A), -1, 0.0130f, 0.036f);
            b.String(gut, 0.0026f, thread); b.Arrow(bone, nail, -1, h => { g.Tube(raw, h - V(0, 0, 0.030f), h + V(0, 0, 0.004f), 0.0070f, 0.0060f, 8); for (int i = 0; i < 5; i++) { float x = (i - 2) * 0.0040f, l = i == 2 ? 0.034f : 0.026f; g.Tube(slate, BwLine(g, 5, h + V(0, x, 0), h + V(-0.003f, x * 1.8f, l * 0.6f), h + V(0.001f, x * 2.1f, l * 1.3f)), t => 0.0038f - 0.0010f * t, 6); BwSpike(g, nail, h + V(0.001f, x * 2.1f, l * 1.25f), V(0.1f, 0, 1).normalized, Vector3.zero, 0.022f, 0.0032f, 4, 2); } }, 0.0048f); b.OnArrow(n => { g.Ball(bone, n + V(0, 0.003f, 0.004f), 0.0062f); g.Ball(bone, n + V(0, -0.003f, 0.004f), 0.0062f); for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Sheet(rag, 2, 5, (u, v) => n + V(Sn(a), Cs(a), 0) * (0.004f + 0.017f * u * (1 - 0.3f * Sn(v * 19))) + V(0.003f * Sn(v * 9), 0, 0.020f + 0.070f * v), (u, v) => 0.7f + 0.3f * Sn(v * 21)); } }); b.Done(); // the arrow is a hand too
        }

        // ---- Alien gear: gunmetal ribs, cells of light in rows, things that hang in the air. The core of the set has four of these cells.
        private static void BwCells(BwBow b, int frame, int cell, float m, float from, float to, int n, float x, float off, float size) { for (int i = 0; i < n; i++) { float t = Mathf.Lerp(from, to, (i + 0.5f) / n), k = size * (1.1f - 0.45f * i / n); foreach (float s in new[] { -1f, 1 }) { var p = b.P(t, m, s * x * (1.1f - 0.5f * t), off); BwSlab(b.G, frame, p, V(s, 0, 0), b.D(t, m), Statue.Circle(6).Bwx(k * 1.25f), 0.0024f, 0.9f); BwSlab(b.G, cell, p + V(s * 0.0012f, 0, 0), V(s, 0, 0), b.D(t, m), Statue.Circle(6).Bwx(k), 0.0024f, 0.6f); } } }

        /// <summary>Malogia's moons hide its sun: here is that moment. A black moon before a sun that boils over its rim, six more moons strung along limbs of glowing crust, the rare short hours of light at their tips.</summary>
        [Relic("Sun's Judgement")]
        private static void BwEclipse(Forge g)
        {
            int crust = g.Mat(Stuff.Rock, 0x8A3A34, 0.9f), lava = g.Mat(Stuff.Glow, 0xFF6A34, 1, 1.3f), sun = g.Mat(Stuff.Flame, 0xFFB44A, 1.1f, 1.5f), white = g.Mat(Stuff.Glow, 0xFFE8A8, 1, 1.6f), moon = g.Mat(Stuff.Stone, 0x2A1E22, 0.9f), frame = g.Mat(Stuff.Steel, 0xD8885A, 0.9f, 0, 2), sand = g.Mat(Stuff.Gold, 0xF0B460), hide = g.Mat(Stuff.Leather, 0x4A2222), cord = g.Mat(Stuff.Leather, 0xB8524A);
            var b = new BwBow(g, new[] { 0.042f, 0.010f, 0.110f, 0.062f, 0.190f, 0.052f, 0.262f, 0.006f, 0.312f, -0.054f, 0.330f, -0.104f }) { Ahead = true, Style = 1 };
            b.Both(m =>
            {
                b.Limb(lava, m, t => new Vector2(0.0070f - 0.003f * t, 0.0085f - 0.004f * t), Statue.Circle6, true, 0, 1, 20);
                for (int i = 0; i < 9; i++) { float t0 = 0.02f + 0.106f * i, t1 = t0 + 0.092f, w = 0.0165f - 0.0011f * i; for (int k = -1; k <= 1; k += 2) { float s = k; g.S.Loft(i % 4 == 3 ? sand : crust, new[] { b.P(t0, m, s * 0.0014f, 0), b.P(t0 + 0.02f, m, s * 0.0030f, 0.0012f * s), b.P(t1 - 0.02f, m, s * 0.0030f, 0.0016f), b.P(t1, m, s * 0.0014f, 0) }, t => new Vector2(0.0072f - 0.0004f * i, w) * (t < 0.1f || t > 0.9f ? 0.70f : 1), new[] { new Vector2(s, 0.55f), new Vector2(0.3f * s, 1), new Vector2(-0.3f * s, 0.8f), new Vector2(-0.3f * s, -0.8f), new Vector2(0.3f * s, -1), new Vector2(s, -0.55f) }.Bwo(k > 0), Vector3.right, thing, true, 200); } }
                float[] at = { 0.24f, 0.52f, 0.78f }, r = { 0.0165f, 0.0125f, 0.0090f }; for (int i = 0; i < 3; i++) { var c = b.P(at[i], m, 0, 0.036f - 0.006f * i); g.Ball(moon, c, r[i]); g.Loft(white, Curve(g.N(20), t => c - b.N(at[i], m) * 0.002f + (b.N(at[i], m) * -Cs((t - 0.5f) * 3.6f) + b.D(at[i], m) * Sn((t - 0.5f) * 3.6f)) * r[i] * 1.02f), t => Vector2.one * r[i] * 0.16f * Sn(t * 3.14159f), Statue.Edge4, Vector3.right, false); } // moons, lit from behind
                for (int i = 0; i < 3; i++) g.Horn(sun, b.P(0.985f, m), (b.D(1, m) + b.N(1, m) * (0.5f * (i - 0.4f))).normalized, b.N(1, m) * 0.8f, 0.050f - 0.010f * i, 0.0052f, 0, 6);
            });
            Vector3 mid = V(0, 0, 0.082f); g.Ball(moon, mid + V(0, 0, 0.006f), 0.0280f); g.Ball(lava, mid, 0.0286f); for (int i = 0; i < (g.Fine ? 18 : 9); i++) { float a = i * Tau / (g.Fine ? 18 : 9) + 0.1f, l = i % 3 == 0 ? 0.044f : i % 3 == 1 ? 0.026f : 0.018f; var d = V(0.25f * Sn(i * 2.7f), Sn(a), Cs(a)).normalized; if (d.z < -0.72f) continue; g.Horn(i % 3 == 0 ? sun : white, mid + d * 0.024f, d, Vector3.Cross(d, Vector3.right) * 0.7f, l, 0.0068f, 0, 6); } // the crown of fire
            foreach (float x in new[] { -1f, 1 }) g.Loft(frame, Curve(g.N(30), t => mid + V(x * 0.017f, Sn((t - 0.5f) * 4.4f) * 0.034f, -Cs((t - 0.5f) * 4.4f) * 0.034f)), t => new Vector2(0.0026f, 0.0044f), Statue.Square, Vector3.right, true, 175);
            BwGrip(g, hide, cord, sand, 0.0125f, 0.040f); BwCells(b, frame, white, 1, 0.02f, 0.11f, 1, 0.0140f, 0, 0.0070f); BwCells(b, frame, white, -1, 0.02f, 0.11f, 1, 0.0140f, 0, 0.0070f); b.String(lava, 0.0016f, white);
            b.Arrow(-1, sun, -1, h => { g.Ball(moon, h + V(0, 0, 0.006f), 0.0125f); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var d = V(Sn(a), Cs(a), 0); g.Horn(sun, h + V(0, 0, 0.002f) + d * 0.009f, (d + V(0, 0, 0.5f)).normalized, V(0, 0, 1.2f) - d * 0.8f, 0.044f, 0.0060f, 0, 6); } g.Horn(white, h + V(0, 0, 0.012f), Vector3.forward, Vector3.zero, 0.066f, 0.0080f, 0, 7); }); b.OnArrow(n => { g.Tube(lava, n, n + V(0, 0, b.Shaft - 0.075f), 0.0030f, 0.0040f, 7); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.4f; g.Horn(sun, n + V(0, 0, 0.075f), (V(Sn(a), Cs(a), 0) * 0.32f - V(0, 0, 1)).normalized, V(Sn(a), Cs(a), 0) * 0.3f, 0.070f, 0.0052f, 0, 6); } }); b.Done();
        }
        private static Vector2[] Bwo(this Vector2[] o, bool keep) { if (!keep) return o; var r = (Vector2[])o.Clone(); Array.Reverse(r); return r; }

        /// <summary>Made in a massive star many lightyears away, and it never quite cooled: four prongs in a cross, the two behind for the string, the two before to aim the blast, a piece of that star held between them by nothing.</summary>
        [Relic("Blazon Bow")]
        private static void BwBlazon(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xFFD23C, 1.1f), amber = g.Mat(Stuff.Gold, 0xD88A2C, 1), hot = g.Mat(Stuff.Glow, 0xFFF4B0, 1, 1.7f), fire = g.Mat(Stuff.Glow, 0xFFA020, 1, 1.1f), gun = g.Mat(Stuff.Steel, 0x8C8478, 0.8f, 0, 2), dark = g.Mat(Stuff.Horn, 0x2C2420), hide = g.Mat(Stuff.Leather, 0x3A2C20), cord = g.Mat(Stuff.Leather, 0xB08030);
            var b = new BwBow(g, new[] { 0.024f, 0.036f, 0.090f, 0.022f, 0.160f, -0.004f, 0.222f, -0.044f, 0.262f, -0.092f, 0.284f, -0.112f }, null, true) { Tie = 0.95f }; b.Nock.z = b.P(b.Tie, 1).z; Vector3 mid = V(0, 0, 0.060f);
            var hull = new[] { new Vector2(0, 1), new Vector2(1, 0.35f), new Vector2(0.72f, -0.75f), new Vector2(-0.72f, -0.75f), new Vector2(-1, 0.35f) };
            void Prong(Vector3[] c, float w, float from) { for (int i = 0; i + 1 < c.Length; i++) { Vector3 a = c[i], e = c[i + 1], d = (e - a).normalized; float k0 = 1 - 0.55f * i / (c.Length - 1f), k1 = 1 - 0.55f * (i + 1) / (c.Length - 1f); a += d * 0.0022f; e -= d * 0.0022f; g.S.Loft(i % 2 == 0 ? gold : amber, new[] { a, a + d * 0.004f, e - d * 0.006f, e }, t => new Vector2(0.0115f, w) * Mathf.Lerp(k0, k1, t) * (t < 0.05f || t > 0.95f ? 0.7f : 1), hull, Vector3.right, thing, true, 200); foreach (float x in new[] { -1f, 1 }) g.S.Loft(hot, new[] { a + d * 0.005f + V(x * 0.0098f * k0, 0, 0), e - d * 0.007f + V(x * 0.0098f * k1, 0, 0) }, t => new Vector2(0.0010f, w * 0.13f), Statue.Square, Vector3.right, thing, true); } g.S.Loft(hot, c, t => Vector2.one * (0.0038f - 0.0016f * t), Statue.Circle6, Vector3.right, thing, false); }
            b.Both(m =>
            {
                var c = new Vector3[6]; for (int i = 0; i < 6; i++) c[i] = b.P(i / 5f, m); Prong(c, 0.0185f, 0); Prong(new[] { V(0, m * 0.024f, 0.052f), V(0, m * 0.074f, 0.092f), V(0, m * 0.112f, 0.140f), V(0, m * 0.122f, 0.198f) }, 0.0165f, 0); BwSpike(g, gold, V(0, m * 0.122f, 0.196f), V(0, -m * 0.35f, 1).normalized, V(0, -m * 0.3f, 0), 0.046f, 0.0078f, 4, 3, true); BwSpike(g, gold, b.P(1, m), b.D(1, m), b.N(1, m) * -0.4f, 0.040f, 0.0064f, 4, 3, true);
                for (int i = 0; i < 3; i++) { var p = V(0, m * (0.150f + 0.030f * i), 0.052f - 0.026f * i); BwSlab(g, i == 1 ? amber : gold, p, Vector3.right, V(0, m, -0.9f).normalized, new[] { new Vector2(0, 1), new Vector2(0.45f, 0), new Vector2(0, -0.7f), new Vector2(-0.45f, 0) }.Bwx(0.022f - 0.004f * i), 0.0040f, 0.6f, fire); } // pieces that broke off and stayed
            });
            BwCells(b, gun, hot, 1, 0.02f, 0.62f, 3, 0.0150f, 0.002f, 0.0072f); BwCells(b, gun, hot, -1, 0.02f, 0.62f, 3, 0.0150f, 0.002f, 0.0072f);
            g.Ball(hot, mid, 0.0135f); foreach (float x in new[] { -1f, 1 }) BwSlab(g, gun, mid + V(x * 0.0160f, 0, 0), V(x, 0, 0), Vector3.up, Statue.Circle(6).Bwx(0.0215f), 0.0030f, 0.85f, gold); for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Loft(fire, Curve(g.N(26), t => mid + Turn.Roll(a) * Turn.Nod(1.1f) * V(Cs(t * Tau) * 0.021f, 0, Sn(t * Tau) * 0.021f)), t => Vector2.one * 0.0011f, Statue.Edge4, Vector3.up, true); }
            g.Tube(dark, V(0, -0.030f, 0.018f), V(0, 0.030f, 0.018f), 0.0100f, 0.0100f, 6, true); BwGrip(g, hide, cord, gold, 0.0125f, 0.038f); b.String(hot, 0.0016f, fire);
            b.Arrow(-1, hot, -1, h => { g.S.Loft(gold, new[] { h - V(0, 0, 0.022f), h + V(0, 0, 0.004f), h + V(0, 0, 0.082f) }, t => new Vector2(0.0135f, 0.0070f) * (t < 0.1f ? 0.3f : t < 0.7f ? 1 : 0.01f), Statue.Edge4, Vector3.up, One(2), true, 195); }); b.OnArrow(n => { for (int i = 0; i < 6; i++) { float z = 0.004f + 0.066f * i; g.S.Loft(i % 2 == 0 ? gun : amber, new[] { n + V(0, 0, z), n + V(0, 0, z + 0.050f) }, t => Vector2.one * 0.0040f, Statue.Circle6, Vector3.right, One(2), true, 180); } g.Tube(hot, n, n + V(0, 0, b.Shaft - 0.095f), 0.0022f, 0.0022f, 5); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.785f; g.S.Loft(gold, new[] { n + V(0, 0, 0.012f) + V(Sn(a), Cs(a), 0) * 0.004f, n + V(0, 0, 0.004f) + V(Sn(a), Cs(a), 0) * 0.022f }, t => new Vector2(0.0012f, 0.022f - 0.012f * t), Statue.Square, V(Cs(a), -Sn(a), 0), One(2), true, 190); } }); b.Done();
        }
    }
}
