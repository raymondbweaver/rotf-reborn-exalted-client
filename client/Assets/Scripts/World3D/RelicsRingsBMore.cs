using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // More rings with a story, and what they make of a hand. See RelicsRingsB.cs.
    public static partial class Sculptor
    {
        /// <summary>A small imp's head, as it dried: looks toward -z, about 2 high at size 1.</summary>
        private static void RbImp(Forge g, int hide, int dark, int horn, int fire, int tooth, float s)
        {
            g.RbEgg(hide, V(0, 0.10f, 0) * s, Turn.None, V(0.80f, 0.80f, 0.74f) * s, 18); g.RbEgg(hide, V(0, -0.42f, -0.16f) * s, Turn.None, V(0.52f, 0.50f, 0.52f) * s, 14); foreach (float m in new[] { -1f, 1 })
            {
                g.RbEgg(hide, V(m * 0.50f, -0.12f, -0.40f) * s, Turn.Roll(m * 0.5f), V(0.26f, 0.20f, 0.26f) * s, 10); g.RbEgg(dark, V(m * 0.33f, 0.10f, -0.58f) * s, Turn.Roll(m * -0.35f), V(0.27f, 0.17f, 0.16f) * s, 10); g.RbEgg(fire, V(m * 0.33f, 0.09f, -0.68f) * s, Turn.Roll(m * -0.35f), V(0.17f, 0.085f, 0.10f) * s, 9); g.RbLine(hide, t => s * (0.13f - 0.05f * t), 7, V(m * 0.08f, 0.16f, -0.74f) * s, V(m * 0.34f, 0.32f, -0.70f) * s, V(m * 0.62f, 0.48f, -0.46f) * s);
                g.Horn(horn, V(m * 0.40f, 0.62f, -0.12f) * s, V(m * 0.75f, 0.72f, -0.1f), V(-m * 0.55f, 0.75f, 0.05f), 0.95f * s, 0.22f * s, 40, 9); g.RbHull(new[] { hide }, new List<Vector3> { V(m * 0.68f, 0.12f, 0.05f) * s, V(m * 0.70f, -0.22f, 0.02f) * s, V(m * 1.45f, 0.42f, 0.22f) * s, V(m * 0.72f, 0f, -0.14f) * s, V(m * 0.72f, 0f, 0.16f) * s }); g.Horn(tooth, V(m * 0.24f, -0.44f, -0.62f) * s, Vector3.down, V(0, 0, -0.1f), 0.36f * s, 0.085f * s, 0, 6);
            }
            g.RbEgg(hide, V(0, -0.10f, -0.78f) * s, Turn.None, V(0.15f, 0.13f, 0.16f) * s, 9); g.RbLine(dark, t => s * 0.075f, 6, V(-0.42f, -0.36f, -0.52f) * s, V(-0.2f, -0.45f, -0.64f) * s, V(0, -0.42f, -0.68f) * s, V(0.2f, -0.45f, -0.64f) * s, V(0.42f, -0.36f, -0.52f) * s); for (int i = -1; i <= 1; i++) g.Horn(tooth, V(i * 0.09f, -0.47f, -0.66f) * s, Vector3.up, Vector3.zero, 0.14f * s, 0.05f * s, 0, 5); g.Horn(hide, V(0, -0.84f, -0.42f) * s, V(0, -0.8f, -0.4f), V(0, 0, -0.4f), 0.36f * s, 0.13f * s, 0, 6);
        }
        private static void RbImpInks(Forge g, out int hide, out int dark, out int horn, out int fire, out int tooth, out int blood) { hide = g.Mat(Stuff.Chitin, 0xC01A0C, 1.0f); dark = g.Mat(Stuff.Leather, 0x2A0A0C); horn = g.Mat(Stuff.Bone, 0xF0D49A, 1.05f); fire = g.Mat(Stuff.Glow, 0xFFE838, 1, 0.8f); tooth = g.Mat(Stuff.Bone, 0xFFE8C0, 1.1f); blood = g.Mat(Stuff.Chitin, 0x5E1016, 0.9f); }

        /// <summary>"The severed head of an imp grew horns posthumously, an eerie piece of natural decor." Its own tail is the band, sewn on below the ears.</summary>
        [Relic("HPaladinST3", 0.15f)]
        private static void RbHorned(Forge g)
        {
            RbImpInks(g, out int hide, out int dark, out int horn, out int fire, out int tooth, out int blood); int thread = g.Mat(Stuff.Cloth, 0xE8D8B0); g.RbHose(hide, t => { float a = RbQuarter - 0.25f - (Tau - 0.25f) * t; return Forge.RbAt(a, 0.0420f + 0.010f * t * t, -0.004f + 0.012f * t); }, t => 0.0062f * (1.08f - 0.62f * t), 60, 10); for (int i = 0; i < 15; i++) { float t = 0.04f + 0.054f * i, a = RbQuarter - 0.25f - (Tau - 0.25f) * t; g.Horn(blood, Forge.RbAt(a, 0.0460f + 0.010f * t * t, -0.004f + 0.012f * t), (Forge.RbAt(a, 1) + Forge.RbAt(a - RbQuarter, 0.7f)).normalized, Vector3.zero, 0.0080f * (1.1f - 0.6f * t), 0.0026f, 0, 6); }
            { float a = RbQuarter + 0.02f; var end = Forge.RbAt(a, 0.052f, 0.0080f); g.RbIn(end + V(0.010f, 0.001f, 0.003f), Turn.Roll(-1.9f), 1, () => g.RbSlab(blood, Forge.RbShape(0.011f, true, 0, 1.3f, 0.9f, -0.5f, 0.25f, -0.2f), 0.0022f, 0.0012f)); }
            g.RbIn(V(0, 0.0640f, -0.002f), Turn.None, 1, () => RbImp(g, hide, dark, horn, fire, tooth, 0.0245f)); for (int i = 0; i < (g.Fine ? 9 : 4); i++) { float a = i * Tau / (g.Fine ? 9 : 4) + 0.2f; g.RbLine(thread, t => 0.0009f, 5, V(Cs(a) * 0.0085f, 0.0435f, Sn(a) * 0.0075f - 0.004f), V(Cs(a) * 0.0120f, 0.0465f, Sn(a) * 0.0100f - 0.004f), V(Cs(a) * 0.0125f, 0.0510f, Sn(a) * 0.0110f - 0.004f)); }
        }
        [Worn("HPaladinST3")]
        private static void RbHornedWorn(Forge g)
        {
            g.RbFinger(() => RbHorned(g)); RbImpInks(g, out int hide, out int dark, out int horn, out int fire, out int tooth, out int blood); g.RbCuff(blood, 0.50f, 0.96f, 0.006f, 0.004f, (u, v) => 0.0018f * Sn(v * 20)); g.Bone = Motion.LFore; g.C = 1.7f; var p = g.RbArm(0.66f, 0.15f, 0.018f, out var away, out var along); g.RbIn(p, Forge.RbLook(away, -along), 1, () => RbImp(g, hide, dark, horn, fire, tooth, 0.0285f)); g.C = 1; for (int i = 0; i < 6; i++) { var q = g.RbArm(0.52f + 0.08f * i, 2.4f + 0.2f * (i % 2), 0.004f, out var o, out _); g.Horn(horn, q, o, -along * 0.4f, 0.022f, 0.0050f, 0, 6); }
        }

        /// <summary>"A ring fashioned out of the armor worn by the incinerator." Scorched plates of a walking furnace beaten round a finger: the grate still burns, both stacks still smoke.</summary>
        [Relic("Incinerator's Ring", 0.15f)]
        private static void RbIncinerator(Forge g)
        {
            int plate = g.Mat(Stuff.Chitin, 0xC06A30, 1.0f), rust = g.Mat(Stuff.Stone, 0x9A4422, 1.05f), dark = g.Mat(Stuff.Chitin, 0x4A1C28, 0.9f), soot = g.Mat(Stuff.Steel, 0x3A2A2A, 0.6f), rivet = g.Mat(Stuff.Gold, 0xE09A50), fire = g.Mat(Stuff.Glow, 0xFF7A1C, 1, 1.1f), hot = g.Mat(Stuff.Glow, 0xFFD060, 1, 1.2f);
            g.RbBand(soot, 0.0385f, 0.0098f, 0.0024f, Forge.RbSlabs, true, 40); for (int i = 0; i < 7; i++) { float a = -RbQuarter + (i - 3) * 0.66f, lift = (i % 2) * 0.0024f; g.RbIn(Forge.RbAt(a, 0.0428f + lift), Turn.Roll(a - RbQuarter), 1, () => { g.RbSkin(i % 3 == 0 ? rust : plate, 8, 6, (u, v) => { float x = (0.5f - u) * 0.0310f, z = (v - 0.5f) * 0.0250f; return V(x, 0.0045f - x * x * 9 - z * z * 7 + 0.0005f * Sn(x * 700 + z * 500 + i), z); }, false, false, false, 160); g.RbSkin(dark, 8, 6, (u, v) => { float x = (u - 0.5f) * 0.0310f, z = (v - 0.5f) * 0.0250f; return V(x, -0.0002f - x * x * 9 - z * z * 3, z); }); foreach (float x in new[] { -0.0125f, 0.0125f }) foreach (float z in new[] { -0.0088f, 0.0088f }) g.RbDot(rivet, V(x, 0.0030f, z), 0.0019f, 7); }); }
            // the furnace
            var o0 = Forge.RbShape(1, true, 0.0150f, 0.0190f, 0.0215f, 0.0130f, 0.0215f, -0.0080f, 0.0130f, -0.0150f); g.RbIn(V(0, 0.0600f, 0), Turn.None, 1, () => { g.RbSlab(plate, o0, 0.0125f, 0.0030f); g.RbSlab(dark, Forge.RbShape(1, true, 0.0110f, 0.0100f, 0.0135f, 0.0040f, 0.0120f, -0.0065f), 0.0130f, 0.0006f); foreach (float z in new[] { -1f, 1 }) { g.RbEgg(fire, V(0, 0.0010f, z * 0.0118f), Turn.None, V(0.0118f, 0.0075f, 0.0022f), 12); for (int i = 0; i < 5; i++) g.RbLine(soot, t => 0.0011f, 6, V(-0.0088f + 0.0044f * i, -0.0070f, z * 0.0134f), V(-0.0088f + 0.0044f * i, 0.0015f, z * 0.0152f), V(-0.0088f + 0.0044f * i, 0.0100f, z * 0.0134f)); } foreach (float x in new[] { -1f, 1 }) { foreach (float y in new[] { 0.0115f, -0.0075f }) g.RbDot(rivet, V(x * 0.0178f, y, -0.0125f), 0.0021f, 8); g.RbEgg(rust, V(x * 0.0225f, 0.0015f, 0), Turn.None, V(0.0055f, 0.0100f, 0.0098f), 12); } });
            foreach (float m in new[] { -1f, 1 }) { var b = V(m * 0.0135f, 0.0760f, 0.002f); g.RbIn(b, Turn.Roll(-m * 0.22f), 1, () => { g.RbLathe(plate, Vector3.zero, 12, false, 0.0066f, -0.003f, 0.0066f, 0.001f, 0.0050f, 0.003f, 0.0050f, 0.0125f, 0.0072f, 0.0150f, 0.0072f, 0.0180f, 0.0052f, 0.0180f, 0.0046f, 0.0120f); g.RbEgg(hot, V(0, 0.0145f, 0), Turn.None, V(0.0046f, 0.0022f, 0.0046f), 8); g.Flames(fire, V(0, 0.0150f, 0), Vector3.up, 0.020f, g.Fine ? 4 : 2, 0.0032f); }); }
            if (g.Fine) foreach (var (a, z) in new[] { (-0.4f, -0.0128f), (-2.6f, -0.0128f), (-1.5f, -0.0133f) }) g.RbLine(fire, t => 0.0006f, 5, Forge.RbAt(a, 0.0405f, z * 0.86f), Forge.RbAt(a + 0.05f, 0.0440f, z * 0.96f), Forge.RbAt(a - 0.03f, 0.0470f, z * 0.8f));
        }
        [Worn("Incinerator's Ring")]
        private static void RbIncineratorWorn(Forge g)
        {
            g.RbFinger(() => RbIncinerator(g), 0.29f); int plate = g.Mat(Stuff.Chitin, 0xC06A30), dark = g.Mat(Stuff.Chitin, 0x4A1C28), soot = g.Mat(Stuff.Steel, 0x3A2A2A, 0.6f), rivet = g.Mat(Stuff.Gold, 0xE09A50), fire = g.Mat(Stuff.Glow, 0xFF7A1C, 1, 1.1f); g.RbCuff(dark, 0.44f, 0.98f, 0.0045f); g.RbCuff(plate, 0.46f, 0.62f, 0.0100f, 0.005f, (u, v) => 0.004f * (1 - v)); g.RbCuff(plate, 0.66f, 0.80f, 0.0085f, 0.005f); g.RbCuff(plate, 0.84f, 0.96f, 0.0075f, 0.005f); g.RbCuff(fire, 0.61f, 0.67f, 0.0056f, 0.001f); g.RbCuff(fire, 0.79f, 0.85f, 0.0052f, 0.001f); g.Bone = Motion.LFore;
            for (int i = 0; i < 8; i++) { var q = g.RbArm(i % 2 == 0 ? 0.54f : 0.73f, i * 0.8f, 0.0095f); g.RbDot(rivet, q, 0.0036f, 6); } foreach (float a in new[] { -0.55f, 0.55f }) { var p = g.RbArm(0.60f, a, 0.012f, out var away, out var along); var up = (away * 0.55f - along).normalized; g.RbHose(soot, t => p + up * (0.050f * t), t => 0.0085f * (t > 0.8f ? 1.25f : 1), 6, 8); g.Flames(fire, p + up * 0.048f, up, 0.034f, 3, 0.006f); }
        }

        /// <summary>A gift of its maker: the god of doors has two faces and one eye that looks both ways, violet on what comes, red on what was.</summary>
        [Relic("Janus Eye Ring", 0.15f)]
        private static void RbJanus(Forge g)
        {
            int iron = g.Mat(Stuff.Steel, 0x474B58, 0.75f), black = g.Mat(Stuff.Chitin, 0x20222C, 0.9f), white = g.Mat(Stuff.Eye, 0xD8CCE0), violet = g.Mat(Stuff.Crystal, 0xB838D0, 1.1f, 0.8f), red = g.Mat(Stuff.Crystal, 0xD83048, 1.1f, 0.8f), pupil = g.Mat(Stuff.Leather, 0x0A0610), lit = g.Mat(Stuff.Glow, 0xF0A0FF, 1, 0.6f), key = g.Mat(Stuff.Gold, 0xB89A5A);
            g.RbBand(iron, a => 0.0425f, a => 0.0052f + 0.0038f * Math.Abs(Sn(a)), a => 0.0042f, Forge.RbKnife, true, null, 28); foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 3; i++) { float a = RbQuarter + m * (0.95f + 0.42f * i); g.RbIn(Forge.RbAt(a, 0.0465f), Turn.Roll(a - RbQuarter), 1, () => g.RbHull(new[] { black }, new List<Vector3> { V(-0.007f, -0.002f, -0.007f), V(0.007f, -0.002f, -0.007f), V(-0.007f, -0.002f, 0.007f), V(0.007f, -0.002f, 0.007f), V(-0.004f * m, 0.010f - 0.002f * i, -0.0035f), V(-0.004f * m, 0.010f - 0.002f * i, 0.0035f) })); }
            var c = V(0, 0.0660f, 0); g.RbEgg(white, c, Turn.None, V(0.0165f, 0.0165f, 0.0150f), 24); foreach (float z in new[] { -1f, 1 })
            {
                int iris = z < 0 ? violet : red; g.RbEgg(iris, c + V(0, 0, z * 0.0098f), Turn.None, V(0.0098f, 0.0118f, 0.0066f), 18); g.RbEgg(pupil, c + V(0, 0, z * 0.0142f), Turn.None, V(0.0017f, 0.0092f, 0.0030f), 10); g.RbDot(lit, c + V(-0.0036f, 0.0048f, z * 0.0155f), 0.0014f, 6);
                // a face round the eye: brow, cheeks, a nose below, the one smooth, the other lined
                foreach (float m in new[] { -1f, 1 }) { g.RbLine(iron, t => 0.0030f * (0.5f + 1.1f * Sn(t * 3.1f)), 8, c + V(m * 0.0010f, 0.0225f, z * 0.0085f), c + V(m * 0.0110f, 0.0170f, z * 0.0118f), c + V(m * 0.0168f, 0.0020f, z * 0.0095f), c + V(m * 0.0115f, -0.0130f, z * 0.0110f), c + V(m * 0.0020f, -0.0205f, z * 0.0095f)); if (g.Fine) for (int i = 0; i < (z < 0 ? 1 : 3); i++) g.RbLine(black, t => 0.0008f, 5, c + V(m * (0.0150f + 0.0022f * i), 0.0100f, z * 0.0100f), c + V(m * (0.0195f + 0.0020f * i), 0.0010f, z * 0.0060f), c + V(m * (0.0150f + 0.0022f * i), -0.0090f, z * 0.0095f)); }
            }
            foreach (float m in new[] { -1f, 1 }) g.RbHull(new[] { iron }, new List<Vector3> { c + V(m * 0.0150f, 0.013f, -0.006f), c + V(m * 0.0150f, 0.013f, 0.006f), c + V(m * 0.0150f, -0.013f, -0.006f), c + V(m * 0.0150f, -0.013f, 0.006f), c + V(m * 0.0240f, 0.020f, 0), c + V(m * 0.0240f, -0.016f, 0), c + V(m * 0.0205f, 0, -0.006f), c + V(m * 0.0205f, 0, 0.006f) }); g.RbSpar(new[] { iron }, c + V(0, 0.0185f, 0), Vector3.up, 0.0150f, 0.0036f, 4, 0.7f, 0.9f);
            // a door key: he keeps all doors
            g.RbIn(V(0, -0.0480f, -0.0085f), Turn.Roll(RbQuarter), 1, () => { g.RbHose(key, t => V(Cs(t * Tau) * 0.0042f, 0.0115f + Sn(t * Tau) * 0.0042f, 0), t => 0.0012f, 14, 6, true); g.RbLine(key, t => 0.0013f, 6, V(0, 0.0073f, 0), V(0, -0.012f, 0)); foreach (float y in new[] { -0.0085f, -0.0115f }) g.RbLine(key, t => 0.0011f, 6, V(0, y, 0), V(0.0040f, y, 0)); });
        }
        [Worn("Janus Eye Ring")]
        private static void RbJanusWorn(Forge g)
        {
            g.RbFinger(() => RbJanus(g)); int iron = g.Mat(Stuff.Steel, 0x474B58, 0.75f), white = g.Mat(Stuff.Eye, 0xD8CCE0), violet = g.Mat(Stuff.Glow, 0xC848E0, 0.9f, 0.5f), red = g.Mat(Stuff.Glow, 0xE83048, 0.9f, 0.5f), pupil = g.Mat(Stuff.Leather, 0x0A0610); g.RbCuff(iron, 0.48f, 0.58f, 0.006f); g.RbCuff(iron, 0.84f, 0.94f, 0.006f); g.Bone = Motion.LFore; for (int i = 0; i < 6; i++) { float a = i * Tau / 6; g.RbHose(iron, t => g.RbArm(0.55f + 0.32f * t, a, 0.006f + 0.006f * Sn(t * 3.14f)), t => 0.0042f, 5, 5); }
            foreach (float s in new[] { 0f, Tau / 2 }) { var p = g.RbArm(0.71f, 0.15f + s, 0.010f, out var away, out var along); g.C = 1.5f; g.Eye(white, s == 0 ? violet : red, pupil, iron, p, away, 0.0195f, true); g.C = 1; }
        }

        /// <summary>"An unsettling glow looms beneath the ancient gem's surface. Soon enough its power will be unleashed again." The older of the two: a ring of the Shatters' own masonry, grey with age, the stone broken in three, something green waiting in the cracks.</summary>
        [Relic("Legacy Forgotten Ring", 0.15f)]
        private static void RbForgottenOld(Forge g)
        {
            var wall = new[] { g.Mat(Stuff.Stone, 0x3A4C58), g.Mat(Stuff.Stone, 0x2C3C46), g.Mat(Stuff.Stone, 0x4C6270) }; int moss = g.Mat(Stuff.Leaf, 0x4A6A2A, 0.9f), glow = g.Mat(Stuff.Glow, 0xB8FF20, 1, 0.9f), iron = g.Mat(Stuff.Steel, 0x55616A, 0.7f); var stone = new[] { g.Mat(Stuff.Crystal, 0x6AA008, 0.9f, 0.18f), g.Mat(Stuff.Crystal, 0x4C7A06, 0.8f, 0.10f), g.Mat(Stuff.Crystal, 0x8CC41C, 1, 0.25f) };
            g.RbBand(glow, 0.0408f, 0.0052f, 0.0018f, Forge.RbRound, false, 44); int n = 13; for (int i = 0; i < n; i++) { if (i == 9) continue; float a = -RbQuarter + (i + 0.5f) * Tau / n, w = Tau / n * 0.44f, d = g.Rnd(0.0070f, 0.0088f), o = g.Rnd(0.0450f, 0.0485f), s = g.Rnd(-0.0010f, 0.0010f), tip = g.Rnd(-0.03f, 0.03f); var l = new List<Vector3>(); foreach (float e in new[] { -1f, 1 }) foreach (float z in new[] { -1f, 1 }) { l.Add(Forge.RbAt(a + e * w + tip, 0.0372f, z * d * 0.94f + s)); l.Add(Forge.RbAt(a + e * w * 0.98f + tip, o - 0.0012f, z * d + s)); l.Add(Forge.RbAt(a + e * w * 0.80f + tip, o, z * d * 0.78f + s)); } g.RbHull(new[] { wall[i % 3] }, l, 190); } g.RbRough(wall, Forge.RbAt(-RbQuarter + 9.4f * Tau / n, 0.0418f), V(0.0062f, 0.0050f, 0.0055f), 14, 0.22f);
            // the altar and the broken stone
            g.RbLathe(wall[0], V(0, 0.0450f, 0), 8, true, 0.0120f, -0.003f, 0.0165f, 0.002f, 0.0165f, 0.0055f, 0.0135f, 0.0070f); g.RbEgg(glow, V(0, 0.0590f, 0), Turn.None, V(0.0150f, 0.0075f, 0.0110f), 14); var c = V(0, 0.0600f, 0); foreach (var (from, to, dx, dy, dz) in new[] { (0.35f, 2.35f, 0.0010f, 0.0014f, 0.0016f), (2.55f, 4.25f, -0.0028f, 0.0002f, -0.0006f), (4.45f, 6.45f, 0.0020f, -0.0004f, -0.0016f) }) { var l = new List<Vector3>(); foreach (var (y, r) in new[] { (0.0125f, 0.55f), (0.0085f, 0.86f), (0.0020f, 1f), (-0.0060f, 0.70f) }) { for (int i = 0; i <= 3; i++) { float a = Mathf.Lerp(from, to, i / 3f); l.Add(c + V(Cs(a) * 0.0245f * r + dx, y + dy, Sn(a) * 0.0165f * r + dz)); } l.Add(c + V(dx * 1.2f, y + dy, dz * 1.2f)); } g.RbHull(stone, l); }
            foreach (float m in new[] { -1f, 1 }) { g.RbClaw(iron, V(m * 0.0150f, 0.0480f, -0.004f), c + V(m * 0.0195f, 0.0095f, -0.004f), c + V(m * 0.0330f, -0.003f, -0.004f), 0.0022f); g.RbClaw(iron, V(m * 0.0060f, 0.0480f, -0.0145f), c + V(m * 0.0070f, 0.0070f, -0.0140f), c + V(m * 0.0070f, -0.005f, -0.0240f), 0.0020f); } foreach (float a in new[] { -2.5f, -0.7f, 0.3f, 3.6f }) g.RbEgg(moss, Forge.RbAt(a, 0.0465f, -0.004f), Forge.RbUp(Forge.RbAt(a, 1)), V(0.0065f, 0.0016f, 0.0050f), 8);
            for (int i = 0; i < (g.Fine ? 5 : 0); i++) { float a = -RbQuarter + (i * 2 - 4 + 0.5f) * Tau / n; g.RbRune(glow, Forge.RbAt(a, 0.0425f, -0.0088f), Vector3.back, Forge.RbAt(a, 1), 0.0050f, i + 2, 0.08f); }
        }
        [Worn("Legacy Forgotten Ring")]
        private static void RbForgottenOldWorn(Forge g)
        {
            g.RbFinger(() => RbForgottenOld(g)); var wall = new[] { g.Mat(Stuff.Stone, 0x3A4C58), g.Mat(Stuff.Stone, 0x2C3C46), g.Mat(Stuff.Stone, 0x4C6270) }; int glow = g.Mat(Stuff.Glow, 0xB8FF20, 1, 0.8f); g.RbCuff(glow, 0.55f, 0.94f, 0.0020f, 0.001f); g.Bone = Motion.LFore; for (int j = 0; j < 3; j++) for (int i = 0; i < 7; i++) { if ((i * 5 + j * 3) % 8 == 3) continue; float a = (i + 0.5f * (j % 2)) * Tau / 7, t = 0.60f + 0.135f * j; var l = new List<Vector3>(); foreach (float e in new[] { -1f, 1 }) foreach (float q in new[] { -1f, 1 }) { l.Add(g.RbArm(t + q * 0.060f, a + e * 0.40f, 0)); l.Add(g.RbArm(t + q * 0.052f, a + e * 0.34f, 0.0095f + 0.002f * ((i + j) % 3))); } g.RbHull(new[] { wall[(i + j) % 3] }, l); }
            for (int i = 0; i < 5; i++) { float a = i * Tau / 5; var p = g.RbArm(0.50f - 0.03f * (i % 2), a, 0.018f, out var away, out _); g.RbRough(wall, p, V(0.0060f, 0.0080f, 0.0060f), 9, 0.25f); }
        }

        /// <summary>"Many do not realize how powerful a kind wish is." The older of the two: a wishbone for a setting, a fallen star caught in it, and the coin somebody threw into a well.</summary>
        [Relic("Legacy Ring of Pure Wishes", 0.15f)]
        private static void RbWishOld(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0x86A8BC, 1.05f), pale = g.Mat(Stuff.Steel, 0xD0ECFA, 1.15f), bone = g.Mat(Stuff.Bone, 0xF4EAD8, 1.1f), copper = g.Mat(Stuff.Gold, 0xD89A60), dust = g.Mat(Stuff.Glow, 0xFFC8FF, 1, 0.8f); var star = g.RbStone(0xD838C8, 0.75f);
            // the band: two reeds and a row of small wells
            foreach (float z in new[] { -1f, 1 }) g.RbBand(z < 0 ? pale : steel, a => 0.0425f, a => 0.0026f, a => 0.0038f, Forge.RbRound, false, a => z * (0.0036f + 0.0022f * Sn(a)), 64); g.RbBand(steel, 0.0412f, 0.0040f, 0.0018f, Forge.RbSlabs, true); for (int i = 0; i < (g.Fine ? 18 : 8); i++) { float a = 2.2f + (Tau - 1.26f) * i / (g.Fine ? 17f : 7f); g.RbDot(i % 3 == 0 ? dust : pale, Forge.RbAt(a, 0.0440f), 0.0022f, 7); }
            // the wishbone
            foreach (float m in new[] { -1f, 1 }) { g.RbLine(bone, t => 0.0034f * (1.15f - 0.35f * Sn(t * 3.1f)), 9, V(m * 0.0330f, 0.0310f, 0), V(m * 0.0300f, 0.0480f, -0.001f), V(m * 0.0215f, 0.0640f, -0.001f), V(m * 0.0225f, 0.0790f, 0), V(m * 0.0250f, 0.0900f, 0)); g.RbEgg(bone, V(m * 0.0255f, 0.0915f, 0), Turn.Roll(m * 0.3f), V(0.0048f, 0.0036f, 0.0044f), 10); g.RbHose(steel, t => V(m * 0.0318f, 0.0400f, 0) + V(Cs(t * 19) * 0.0044f, 0.006f * (t - 0.5f), Sn(t * 19) * 0.0044f), t => 0.0009f, 36, 5); } g.RbLine(bone, t => 0.0036f, 9, V(-0.020f, 0.0500f, 0), V(0, 0.0445f, 0), V(0.020f, 0.0500f, 0));
            // the star, hung between
            { var l = new List<Vector3>(); var c = V(0, 0.0700f, 0); for (int i = 0; i < 5; i++) { float a = RbQuarter + i * Tau / 5, b = a + Tau / 10; Vector3 tip = c + V(Cs(a), Sn(a), 0) * 0.0225f, l1 = c + V(Cs(b), Sn(b), 0) * 0.0098f, l0 = c + V(Cs(b - Tau / 5), Sn(b - Tau / 5), 0) * 0.0098f; g.RbHull(star, new List<Vector3> { tip, l1, l0, c + V(0, 0, -0.0088f), c + V(0, 0, 0.0088f) }); } } for (int i = 0; i < (g.Fine ? 9 : 4); i++) { float a = i * 2.4f; g.RbSpar(new[] { dust }, V(Cs(a) * (0.014f + 0.0018f * i), 0.082f + 0.0030f * (i % 5), Sn(a) * 0.012f), Vector3.up, 0.0050f, 0.0010f, 4, 0.5f, 0.2f); } foreach (float m in new[] { -1f, 1 }) g.RbLine(pale, t => 0.0008f, 5, V(m * 0.0220f, 0.0715f, 0), V(m * 0.0140f, 0.0735f, -0.003f), V(m * 0.0100f, 0.0730f, -0.003f));
            g.RbIn(Forge.RbAt(-1.02f, 0.0480f, -0.0085f), Turn.Euler(0.15f, 0.25f, 0.3f), 1, () => { g.RbSlab(copper, Forge.RbPolar(22, a => 0.0088f), 0.0011f, 0.0005f); g.RbSlab(copper, Forge.RbStar(5, 0.0055f, 0.0024f), 0.0019f, 0.0005f); g.RbHose(copper, t => V(Cs(t * Tau) * 0.0078f, Sn(t * Tau) * 0.0078f, -0.0011f), t => 0.0006f, 26, 5, true); });
        }
        [Worn("Legacy Ring of Pure Wishes")]
        private static void RbWishOldWorn(Forge g)
        {
            g.RbFinger(() => RbWishOld(g)); int ribbon = g.Mat(Stuff.Cloth, 0xC84AC0), pale = g.Mat(Stuff.Steel, 0xD0ECFA, 1.1f), dust = g.Mat(Stuff.Glow, 0xFFC8FF, 1, 0.8f), copper = g.Mat(Stuff.Gold, 0xD89A60), bone = g.Mat(Stuff.Bone, 0xF4EAD8, 1.1f); var star = g.RbStone(0xD838C8, 0.8f); g.RbCuff(pale, 0.86f, 0.95f, 0.005f); g.Bone = Motion.LFore; for (int k = 0; k < 2; k++) g.RbSkin(ribbon, 3, 26, (u, v) => g.RbArm(0.44f + 0.44f * v + 0.050f * (u - 0.5f), (k == 0 ? 1 : -1) * v * 7 + 0.5f, 0.0035f + 0.001f * k));
            { var p = g.RbArm(0.64f, 0.1f, 0.012f, out var away, out var along); g.RbIn(p, Forge.RbLook(away, -along), 1.5f, () => { for (int i = 0; i < 5; i++) { float a = RbQuarter + i * Tau / 5, b = a + Tau / 10; g.RbHull(star, new List<Vector3> { V(Cs(a), Sn(a), 0) * 0.0225f, V(Cs(b), Sn(b), 0) * 0.0098f, V(Cs(b - Tau / 5), Sn(b - Tau / 5), 0) * 0.0098f, V(0, 0, -0.0088f), V(0, 0, 0.0088f) }); } }); } for (int i = 0; i < 8; i++) { var p = g.RbArm(0.50f + 0.06f * i, i * 2.4f, 0.020f + 0.004f * (i % 3)); g.RbSpar(new[] { dust }, p, Vector3.up, 0.012f, 0.0022f, 4, 0.5f, 0.2f); } for (int i = 0; i < 4; i++) { var p = g.RbArm(0.92f, i * 1.5f + 0.4f, 0.006f, out var away, out var along); g.RbIn(p + along * 0.012f, Forge.RbLook(away, along), 1, () => g.RbSlab(copper, Forge.RbPolar(10, a => 0.0080f), 0.0012f, 0.0005f)); }
        }

        /// <summary>"Many do not realize how powerful a kind wish is." The Gigacorn's own: its horn wound into a band, the wish a heart that has wings and a crown of forelock.</summary>
        [Relic("PaladinST3", 0.15f)]
        private static void RbWish(Forge g)
        {
            int horn = g.Mat(Stuff.Bone, 0xB4DCEE, 1.1f), silver = g.Mat(Stuff.Steel, 0x7EA2B8, 1.05f), white = g.Mat(Stuff.Feather, 0xF4FBFF, 1.15f), pink = g.Mat(Stuff.Hair, 0xFF7AF0, 1.15f), mane = g.Mat(Stuff.Hair, 0xD040C8, 1.1f), gold = g.Mat(Stuff.Gold, 0xF4D080), light = g.Mat(Stuff.Glow, 0xFFD8FF, 1, 0.8f), heart = g.Mat(Stuff.Crystal, 0xD028C0, 1.05f, 0.45f);
            // a unicorn's horn, round once and past itself
            g.RbHose(horn, t => { float a = 1.02f - 5.75f * t; return Forge.RbAt(a, 0.0425f + 0.0065f * t * t * t, 0.0035f - 0.0070f * t); }, t => 0.0074f * (1.05f - 0.86f * t), 120, 12); g.RbHose(silver, t => { float a = 1.02f - 5.75f * t, q = t * 78, r = 0.0074f * (1.05f - 0.86f * t); return Forge.RbAt(a, 0.0425f + 0.0065f * t * t * t + r * 0.93f * Cs(q), 0.0035f - 0.0070f * t + r * 0.93f * Sn(q)); }, t => 0.0014f * (1.1f - 0.75f * t), 200, 5);
            g.RbLathe(gold, V(0.004f, 0.0440f, 0.002f), 14, false, 0.0085f, -0.004f, 0.0120f, 0, 0.0105f, 0.0035f, 0.0062f, 0.0060f); foreach (float m in new[] { -1f, 1 }) g.RbLine(gold, t => 0.0022f * (1.1f - 0.5f * t), 7, V(m * 0.004f, 0.0485f, 0), V(m * 0.0130f, 0.0510f, -0.004f), V(m * 0.0175f, 0.0590f, -0.0060f), V(m * 0.0125f, 0.0640f, -0.0085f));
            // the heart
            g.RbIn(V(0, 0.0690f, 0), Turn.None, 1, () => { g.RbPillow(heart, Forge.RbHeart(0.0200f, g.Fine ? 40 : 20), 0.0105f, 1.25f, false, 8); g.RbHose(gold, t => { var o = Forge.RbHeart(0.0206f, 40); float q = t * 40; int i = (int)q % 40; var p = Vector2.Lerp(o[i], o[(i + 1) % 40], q - (int)q); return V(p.x, p.y, 0); }, t => 0.0012f, 60, 6, true); g.RbEgg(light, V(-0.0075f, 0.0068f, -0.0085f), Turn.Roll(0.7f), V(0.0030f, 0.0016f, 0.0010f), 8); });
            foreach (float m in new[] { -1f, 1 }) for (int k = 0; k < 2; k++) for (int i = 0; i < (k == 0 ? 6 : 4); i++) { float q = i / 6f, l = (k == 0 ? 0.036f : 0.022f) * (1 - 0.55f * q); Vector3 o = V(m * (0.0165f + 0.001f * i), 0.0730f - 0.0030f * i, 0.0035f - 0.003f * k), d = V(m, 0.95f - 1.35f * q, 0.15f).normalized; g.Loft(white, g.Way(6, t => o + d * (l * t) + V(0, 0.005f * t * t, 0)), t => new Vector2(l * 0.15f * (t < 0.7f ? 0.7f + 0.5f * t : 1.05f * (float)Sure.Sqrt(Math.Max(0, (1 - t) / 0.3f))), 0.0009f), Statue.Edge4, V(d.y, -d.x, 0), true, 185); }
            for (int i = 0; i < (g.Fine ? 7 : 4); i++) { float p = (i - 3) * 0.0034f; g.RbLine(i % 2 == 0 ? pink : mane, t => 0.0019f * (1.2f - 0.95f * t), 6, V(p * 0.3f, 0.0800f, 0), V(p * 0.8f + 0.002f, 0.0905f, -0.004f), V(p * 1.5f + 0.006f, 0.0930f, -0.0105f + Math.Abs(p) * 0.6f), V(p * 1.9f + 0.010f, 0.0855f - Math.Abs(p) * 0.3f, -0.0140f), V(p * 2.1f + 0.009f, 0.0790f, -0.0125f)); }
        }
        [Worn("PaladinST3")]
        private static void RbWishWorn(Forge g)
        {
            g.RbFinger(() => RbWish(g)); int horn = g.Mat(Stuff.Bone, 0xD8F0FC, 1.1f), silver = g.Mat(Stuff.Steel, 0x7EA2B8), white = g.Mat(Stuff.Feather, 0xF4FBFF, 1.15f), pink = g.Mat(Stuff.Hair, 0xFF7AF0, 1.15f), mane = g.Mat(Stuff.Hair, 0xD040C8, 1.1f), heart = g.Mat(Stuff.Crystal, 0xD028C0, 1.05f, 0.7f); g.RbCuff(silver, 0.50f, 0.95f, 0.006f, 0.004f, (u, v) => 0.005f * (1 - v) * (1 - v)); g.Bone = Motion.LFore;
            { var p = g.RbArm(0.56f, 0.1f, 0.010f, out var away, out var along); g.RbHose(horn, t => p + (away * 0.8f - along * 0.75f).normalized * (0.105f * t) - along * (0.010f * t * t), t => 0.0105f * (1.05f - t) * (1 + 0.10f * Sn(t * 60)), 32, 8); for (int i = 0; i < 7; i++) { float k = (i - 3) * 0.32f; var s = Vector3.Cross(along, away); g.RbLine(i % 2 == 0 ? pink : mane, t => 0.0052f * (1.15f - t), 5, p + s * (k * 0.008f), p + s * (k * 0.030f) + away * 0.012f + along * 0.010f, p + s * (k * 0.044f) + away * 0.006f + along * 0.034f, p + s * (k * 0.040f) - away * 0.002f + along * 0.056f); } }
            g.C = 1.4f; { var p = g.RbArm(0.80f, 0.1f, 0.012f, out var away, out var along); g.RbIn(p, Forge.RbLook(away, -along), 0.9f, () => g.RbPillow(heart, Forge.RbHeart(0.0200f, 22), 0.0105f, 1.25f, false, 6)); foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 5; i++) { var s = Vector3.Cross(along, away) * m; var d = (s + away * 0.45f - along * (0.9f - 0.42f * i)).normalized; float l = 0.052f - 0.006f * i; var o = p + s * 0.014f; g.Loft(white, g.Way(4, t => o + d * (l * t)), t => new Vector2(l * 0.16f * (t < 0.7f ? 0.7f + 0.5f * t : (float)Sure.Sqrt(Math.Max(0, (1 - t) / 0.3f))), 0.0012f), Statue.Edge4, along, true, 185); } } g.C = 1;
        }
    }
}
