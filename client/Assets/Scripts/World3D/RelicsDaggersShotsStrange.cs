using System;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What flies from the daggers, second half: those with a story of their own.
    public static partial class Sculptor
    {
        /// <summary>The Cult's: not a stab but a click. Black, blocky, purple where it has not loaded, and whatever it lands on has been selected.</summary>
        [Shot("Admin Dagger")]
        private static void DgAdminShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.1f; d.Head = 0.10f; d.Ribbon = 0.5f; d.Light = 1; d.Trails(Bit.Rune, 0xC020D0, 4, 0.10f, 0.6f, 0.2f, 0.2f).Trails(Bit.Glow, 0xC020D0, 7, 0.05f, 0.4f, 0.4f, 0.2f); d.Hits(Bit.Rune, 0xD040E0, 9, 0.15f, 0.9f, 2.2f, 1.6f, 0.5f).Hits(Bit.Scrap, 0x141018, 6, 0.10f, 0.8f, 2.8f, 2.2f, 8); d.Wave = 0.8f;
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x120C16, 1), rim = g.Mat(Stuff.Glow, 0xA008B8, 0.9f, 0.45f), white = g.Mat(Stuff.Steel, 0xF4F0F8, 1.15f); string[] map = { "....#....", "...###...", "...#o#...", "..##o##..", "..#ooo#..", ".##ooo##.", ".#ooooo#.", "##ooooo##", "#oo#o#oo#", "###.o.###", "...#o#...", "...###..." }; const float c = 0.078f; for (int j = 0; j < map.Length; j++) { int from = -1; for (int i = 0; i <= 9; i++) { char q = i < 9 ? map[j][i] : '.', w = from >= 0 ? map[j][from] : '.'; if (from >= 0 && q != w) { float x0 = (from - 4) * c - c / 2, x1 = (i - 1 - 4) * c + c / 2, y = 0.44f - j * c, z = (j * 5 % 3 - 1) * 0.012f; g.Loft(w == '#' ? rim : black, new[] { V(x0 + 0.004f, y, z), V(x1 - 0.004f, y, z) }, t => Dg2(c * 0.47f, w == '#' ? 0.034f : 0.060f), Statue.Square, Vector3.up, true, 185); from = -1; } if (from < 0 && q != '.') from = i; } }
                for (int i = 0; i < 9; i++) { float a = i * 2.4f; var p = V((i % 2 == 0 ? 1 : -1) * (0.26f + 0.05f * (i % 3)), 0.12f - 0.075f * i, 0.03f * Sn(a)); g.Loft(i % 3 == 0 ? white : i % 3 == 1 ? rim : black, new[] { p - V(0, 0.020f, 0), p + V(0, 0.020f, 0) }, t => Vector2.one * 0.024f, Statue.Square, Vector3.right, true, 185); }
            };
        }

        /// <summary>Crude, but effective, and there are more where that came from: a fistful, snow and all.</summary>
        [Shot("An Icicle")]
        private static void DgIcicleShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.9f; d.Size = 1.1f; d.Head = 0.10f; d.Ribbon = 0.4f; d.Trails(Bit.Flake, 0xFFFFFF, 9, 0.08f, 0.8f, 0.4f, 0, 0.8f).Trails(Bit.Droplet, 0xBFEFFF, 5, 0.05f, 0.6f, 0.2f, 0, 5); d.Hits(Bit.Crystal, 0xD8F6FF, 13, 0.13f, 0.9f, 3.2f, 2.2f, 8).Hits(Bit.Snowball, 0xFFFFFF, 5, 0.12f, 0.8f, 1.8f, 1.8f, 7);
            d.Body = g =>
            {
                int ice = g.Mat(Stuff.Crystal, 0x6CC4F0, 1, 0.12f), deep = g.Mat(Stuff.Crystal, 0x1E6CB0, 1, 0.12f), snow = g.Mat(Stuff.Fur, 0xF0FAFF, 1.15f), rag = g.Mat(Stuff.Leather, 0x26384C, 1); float[] x = { 0, -0.10f, 0.11f, 0.03f, -0.05f, 0.05f }, z = { 0, 0.03f, 0.02f, -0.09f, 0.08f, 0.09f }, l = { 0.86f, 0.58f, 0.50f, 0.42f, 0.34f, 0.26f }; for (int i = 0; i < 6; i++) { int k = i; g.Tube(i % 2 == 0 ? ice : deep, Curve(12, t => V(x[k] * (1 + 0.35f * t), -0.32f + l[k] * t, z[k] * (1 + 0.35f * t))), t => (0.078f - 0.006f * k) * (float)Math.Pow(1.004f - t, 0.8f) * (1 + 0.10f * Sn(t * l[k] * 60 + k)), 7); } for (int i = 0; i < 6; i++) DgOrb(g, snow, V(0.11f * Cs(i * 1.05f), -0.34f - 0.03f * (i % 2), 0.10f * Sn(i * 1.05f)), 0.080f + 0.012f * (i % 3), 0.85f, 7); DgOrb(g, snow, V(0, -0.39f, 0), 0.105f, 0.8f, 8); foreach (float y in new[] { -0.24f, -0.17f }) DgTurned(g, rag, 10, true, 1, Dg2(y - 0.024f, 0.165f), Dg2(y, 0.180f), Dg2(y + 0.024f, 0.165f)); for (int i = 0; i < 4; i++) { float a = i * Tau / 4; g.Tube(deep, new[] { V(Cs(a) * 0.080f, -0.14f, Sn(a) * 0.080f), V(Cs(a) * 0.052f, 0.16f, Sn(a) * 0.052f), V(0, 0.52f, 0) }, t => 0.017f * (1.1f - 0.9f * t), 4); }
            };
        }

        /// <summary>He would never throw the knife; it cost too much. He sends the family head, in gold, at a gallop, and picks up the change afterwards.</summary>
        [Shot("Avarice")]
        private static void DgAvariceShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.15f; d.Head = 0.08f; d.Ribbon = 0.4f; d.Light = 0.9f; d.Trails(Bit.Coin, 0xFFC820, 6, 0.09f, 0.8f, 0.5f, 0.6f, 5).Trails(Bit.Spark, 0xFFF0A0, 8, 0.04f, 0.4f, 0.3f, 0.3f); d.Hits(Bit.Coin, 0xFFC820, 14, 0.12f, 1, 2.6f, 3.2f, 9).Hits(Bit.Crystal, 0xF01850, 3, 0.09f, 0.9f, 2.2f, 2.6f, 8);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xFFC414, 1.1f), pale = g.Mat(Stuff.Gold, 0xFFF0A0, 1.3f), deep = g.Mat(Stuff.Gold, 0xD07C08, 0.95f), ruby = g.Mat(Stuff.Crystal, 0xF01850, 1.05f, 0.6f), silk = g.Mat(Stuff.Cloth, 0xD00C48, 1.15f); g.Loft(gold, new[] { V(0, 0.16f, 0), V(0, 0.08f, -0.02f), V(0, -0.06f, -0.03f), V(0, -0.24f, -0.02f), V(0, -0.38f, 0), V(0, -0.43f, 0.01f) }, t => Dg2(1, 0.85f) * (t < 0.1f ? 0.070f : t < 0.3f ? 0.128f : t < 0.5f ? 0.118f : t < 0.7f ? 0.078f : t < 0.9f ? 0.072f : 0.040f), Statue.Circle(9), Vector3.right, true, 175);
                foreach (float m in DgTwo) { g.Loft(deep, Curve(18, t => V(m * (0.055f + 0.17f * t), 0.12f + 0.40f * t, 0.02f + 0.03f * t)), t => Vector2.one * 0.030f * (1.04f - 0.95f * t) * (1 + (t < 0.7f ? 0.16f * Sn(t * 62) : 0)), Statue.Circle6, Vector3.right, false, 170); DgOrb(g, ruby, V(m * 0.092f, 0.035f, -0.080f), 0.026f, 1, 6); g.Leaf(gold, V(m * 0.10f, 0.09f, 0), V(m, -0.12f, 0.1f), 0.20f); g.Leaf(gold, V(m * 0.10f, 0.09f, -0.004f), V(m, -0.12f, 0.08f), 0.19f); g.Loft(deep, new[] { V(m * 0.050f, 0.10f, -0.115f), V(m * 0.048f, -0.08f, -0.135f), V(m * 0.030f, -0.30f, -0.085f) }, t => Dg2(0.020f, 0.008f), Statue.Edge4, Vector3.right, true); g.Sheet(silk, 2, 9, (u, v) => V(m * (0.06f + 0.10f * v) + 0.03f * Sn(v * 7), -0.02f - 0.46f * v, 0.10f + 0.03f * Sn(v * 6)) + V((u - 0.5f) * 0.07f * (1 - 0.5f * v), 0, 0)); }
                g.Loft(pale, new[] { V(0, 0.115f, -0.095f), V(0, 0.115f, -0.128f) }, t => Vector2.one * 0.046f, Statue.Circle(10), Vector3.right, true, 180); for (int i = 0; i < 4; i++) { var p = V(0.17f * Sn(i * 2.2f), -0.16f - 0.09f * i, 0.09f * Cs(i * 1.9f)); g.Loft(pale, new[] { p, p + V(0.003f, 0.006f, 0.012f) }, t => Vector2.one * 0.040f, Statue.Circle8, Vector3.right, true, 180); }
            };
        }

        /// <summary>First the knife, then the reason: the order comes with it, and is delivered at the same moment.</summary>
        [Shot("Bounty Hunter's Dagger")]
        private static void DgBountyShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.25f; d.Size = 1.1f; d.Head = 0.05f; d.Ribbon = 0.3f; d.Light = 0.6f; d.Trails(Bit.Page, 0xE0D0A8, 3, 0.10f, 0.8f, 0.5f, 0.3f, 1.2f); d.Hits(Bit.Page, 0xE0D0A8, 8, 0.14f, 1.2f, 2.2f, 2, 2).Hits(Bit.Coin, 0xF0C040, 4, 0.10f, 0.9f, 2.2f, 2.6f, 8).Hits(Bit.Spark, 0xFFD0A0, 8, 0.05f, 0.3f, 4, 1.8f, 6);
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x343C48, 1.1f), edge = g.Mat(Stuff.Steel, 0xC0CCDA, 1.25f), white = g.Mat(Stuff.Steel, 0xF0F2F4, 1.15f), ember = g.Mat(Stuff.Glow, 0xFF5A20, 1, 1.0f), paper = g.Mat(Stuff.Cloth, 0xF0E0B8, 1.2f), ink = g.Mat(Stuff.Leather, 0x33241C, 0.9f), wax = g.Mat(Stuff.Slime, 0xC81818, 1.05f, 0.1f); DgFlat(g, black, edge, t => V(0, -0.02f + 0.54f * t, 0), t => 0.074f * (t < 0.62f ? 1 : (float)Math.Pow(1.003f - (t - 0.62f) / 0.38f, 0.8f)), t => 0.024f * (1.03f - 0.8f * t), 12); g.Tube(white, new[] { V(-0.13f, 0.03f, 0), V(-0.05f, -0.03f, 0), V(0.05f, -0.03f, 0), V(0.13f, 0.03f, 0) }, t => 0.026f * (0.4f + 0.8f * Sn(t * 3.1f)), 6, true); DgOrb(g, ember, V(0, -0.025f, -0.030f), 0.026f, 1, 6); DgOrb(g, ember, V(0, -0.025f, 0.030f), 0.026f, 1, 6); g.Tube(black, V(0, -0.04f, 0), V(0, -0.24f, 0), 0.027f, 0.024f, 7, true); g.Loft(white, Curve(14, t => V(Cs(t * Tau) * 0.056f, -0.295f + Sn(t * Tau) * 0.056f, 0)), t => Vector2.one * 0.016f, Statue.Edge4, Vector3.forward, false);
                // run through on the way out of the door
                Vector3 On(float u, float v) => V((u - 0.5f) * 0.42f, 0.24f - 0.36f * v + 0.05f * Sn(u * 3.1f), 0.034f + 0.11f * v * v + 0.05f * (u - 0.5f) * Sn(v * 5)); g.Sheet(paper, 5, 7, On, (u, v) => 0.85f + 0.15f * Sn(v * 11 + u * 4)); for (int i = 0; i < 4; i++) { float v = 0.30f + 0.15f * i; g.Tube(ink, new[] { On(0.14f, v) - V(0, 0, 0.008f), On(0.5f, v) - V(0, 0, 0.008f), On(i == 3 ? 0.62f : 0.86f, v) - V(0, 0, 0.008f) }, t => i == 0 ? 0.013f : 0.007f, 4); g.Tube(ink, new[] { On(0.14f, v) + V(0, 0, 0.008f), On(0.5f, v) + V(0, 0, 0.008f), On(i == 3 ? 0.62f : 0.86f, v) + V(0, 0, 0.008f) }, t => i == 0 ? 0.013f : 0.007f, 4); } DgOrb(g, wax, On(0.80f, 0.86f), 0.034f, 1, 7);
            };
        }

        /// <summary>A second helping. Of doom.</summary>
        [Shot("Chicken Leg of Doom")]
        private static void DgChickenShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Tumble; d.Spin = 1.3f; d.Size = 1.1f; d.Head = 0.06f; d.Ribbon = 0.45f; d.Light = 0.9f; d.Trails(Bit.Smoke, 0x2A1A14, 6, 0.18f, 0.7f, 0.2f, 0.6f).Trails(Bit.Ember, 0xFF5A18, 7, 0.05f, 0.5f, 0.3f, 0.5f); d.Hits(Bit.Feather, 0xFFFFFF, 9, 0.18f, 1.3f, 2, 1.8f, 1.6f).Hits(Bit.Bone, 0xE8E0D0, 3, 0.15f, 0.9f, 2.2f, 2.6f, 8).Hits(Bit.Flame, 0xFF6A20, 3, 0.22f, 0.4f, 1.2f, 1.2f, 0); d.Wave = 0.8f;
            d.Body = g =>
            {
                int skin = g.Mat(Stuff.Slime, 0x9A4A10, 1.05f, 0.05f), dark = g.Mat(Stuff.Leather, 0x55260C, 1.05f), bone = g.Mat(Stuff.Bone, 0xF4EEE0, 1.2f, 0.08f), doom = g.Mat(Stuff.Glow, 0xFF5A14, 1, 1.0f), horn = g.Mat(Stuff.Bone, 0x3A2420, 1.05f), meat = g.Mat(Stuff.Flesh, 0xF4C898, 1.1f), eye = g.Mat(Stuff.Glow, 0xFFD040, 1, 1.1f); g.Loft(skin, Curve(10, t => V(0.02f * Sn(t * 3), -0.16f + 0.52f * t, 0)), t => Dg2(1, 0.88f) * (t < 0.25f ? 0.062f + 0.30f * t * t : 0.24f * (float)Math.Sqrt(Math.Max(0.01f, 1 - (t - 0.60f) * (t - 0.60f) * 5.9f)) * 0.98f + 0.002f), Statue.Circle(12), Vector3.right, false, 150); DgOrb(g, meat, V(0.13f, 0.21f, 0.07f), 0.130f, 1, 8); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; DgSpindle(g, dark, V(Cs(a) * 0.045f, -0.12f, Sn(a) * 0.045f), V(Cs(a) * 0.085f, -0.23f, Sn(a) * 0.085f), 0.028f, 4, 0.3f); }
                g.Tube(bone, V(0, -0.12f, 0), V(0, -0.40f, 0), 0.042f, 0.036f, 8); foreach (float m in DgTwo) { DgOrb(g, bone, V(m * 0.042f, -0.43f, 0), 0.056f, 1, 8); g.Tube(horn, Curve(7, t => DgBow(V(m * 0.12f, 0.30f, 0), V(m * 0.30f, 0.38f, 0), V(m * 0.20f, 0.56f, 0), t)), t => 0.040f * (1.04f - t), 6); g.Loft(eye, new[] { V(m * 0.075f, 0.20f, -0.150f), V(m * 0.070f, 0.20f, -0.215f) }, t => Dg2(0.046f, 0.020f), Statue.Edge6, V(1, m * 0.55f, 0).normalized, true); } g.Loft(doom, Curve(10, t => V(-0.11f + 0.22f * t, 0.075f + 0.018f * ((int)(t * 10.01f) % 2 == 0 ? 1 : -1), -0.190f - 0.02f * Sn(t * 3.1f))), t => Dg2(0.012f, 0.022f), Statue.Edge4, Vector3.forward, true); DgFlat(g, bone, bone, t => V(0.03f, 0.32f + 0.18f * t, 0), t => 0.046f * (1.003f - t), t => 0.026f * (1.003f - t), 5);
            };
        }

        /// <summary>A comet, small enough to aim. It was going somewhere else.</summary>
        [Shot("Cometstrike Dirk")]
        private static void DgCometShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.5f; d.Size = 1.2f; d.Head = 0.22f; d.Ribbon = 0.8f; d.Light = 1.3f; d.Trails(Bit.Star, 0xFFE8F8, 11, 0.06f, 0.8f, 0.3f, 0).Trails(Bit.Rock, 0x5A4A90, 3, 0.05f, 0.7f, 0.3f, 0.1f, 2); d.Hits(Bit.Star, 0xF090D0, 12, 0.11f, 0.9f, 2.8f, 1.6f, 1).Hits(Bit.Rock, 0x5A4A90, 7, 0.13f, 0.9f, 2.6f, 2.6f, 8); d.Wave = 1.2f;
            d.Body = g =>
            {
                int rock = g.Mat(Stuff.Stone, 0x7A6AB0, 1.15f), pink = g.Mat(Stuff.Crystal, 0xF080C8, 1.05f, 0.4f), hot = g.Mat(Stuff.Glow, 0xFFE8D0, 1, 1.1f), tail = g.Mat(Stuff.Ghost, 0xE090E0, 1, 0.5f), violet = g.Mat(Stuff.Ghost, 0x8A60E0, 1, 0.4f); DgRock(g, rock, V(0, 0.10f, 0), V(0, 0.38f, 0), 0.140f, 0.150f, 4, 0.75f); DgOrb(g, hot, V(0, 0.27f, 0), 0.152f, 0.9f, 9); g.Loft(pink, new[] { V(0, 0.24f, 0), V(0, 0.32f, 0), V(0, 0.52f, 0) }, t => Vector2.one * (t < 0.1f ? 0.175f : t < 0.8f ? 0.120f : 0.004f), Statue.Circle6, Vector3.right, true, 185);
                for (int i = 0; i < 9; i++) { float a = i * 2.4f, l = 0.62f + 0.09f * (i % 4); g.Tube(i % 2 == 0 ? tail : violet, Curve(9, t => V(Cs(a) * (0.14f + 0.06f * Sn(t * 2.4f) - 0.05f * t), 0.26f - l * t, Sn(a) * (0.14f + 0.06f * Sn(t * 2.4f) - 0.05f * t))), t => 0.055f * (1.02f - t), 5); } for (int i = 0; i < 6; i++) { float a = i * 1.9f; DgSpindle(g, rock, V(Cs(a) * 0.19f, 0.06f - 0.07f * i, Sn(a) * 0.19f), V(Cs(a) * 0.20f, 0.12f - 0.07f * i, Sn(a) * 0.20f), 0.024f, 4, 0.5f); }
            };
        }

        /// <summary>For once the curse has made up its mind what to be, and it is what Lord Ruthven would have been. It does not hold the shape well.</summary>
        [Shot("Corruption Cutter")]
        private static void DgCorruptionShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.15f; d.Head = 0.10f; d.Ribbon = 0.45f; d.Trails(Bit.Droplet, 0xA00C10, 13, 0.07f, 0.7f, 0.3f, 0.1f, 6); d.Hits(Bit.Droplet, 0xB00E14, 14, 0.10f, 0.8f, 2.6f, 2.4f, 8).Hits(Bit.Bat, 0x7A0810, 4, 0.18f, 1.1f, 2.2f, 2.2f, -0.6f);
            d.Body = g =>
            {
                int blood = g.Mat(Stuff.Slime, 0x9A0A0E, 1.05f, 0.12f), red = g.Mat(Stuff.Crystal, 0xE01C1C, 1.05f, 0.35f), rose = g.Mat(Stuff.Slime, 0xFF8480, 1.1f, 0.2f), white = g.Mat(Stuff.Bone, 0xFFF8F4, 1.25f, 0.15f), eye = g.Mat(Stuff.Glow, 0xFFF0D0, 1, 1.1f); DgOrb(g, blood, V(0, 0.02f, 0), 0.105f, 1.35f, 9); DgOrb(g, blood, V(0, 0.19f, -0.01f), 0.085f, 1, 8); foreach (float m in DgTwo)
                {
                    DgSpindle(g, blood, V(m * 0.045f, 0.22f, 0), V(m * 0.085f, 0.36f, 0.02f), 0.032f, 4, 0.3f); DgOrb(g, eye, V(m * 0.038f, 0.225f, -0.068f), 0.019f, 1, 5); DgSpindle(g, white, V(m * 0.026f, 0.250f, -0.045f), V(m * 0.022f, 0.345f, -0.060f), 0.015f, 4, 0.2f); var s = V(m * 0.07f, 0.09f, 0); var w = V(m * 0.30f, 0.27f, 0.05f); g.Tube(red, new[] { s, w }, t => 0.024f * (1.1f - 0.4f * t), 5); Vector3[] tip = { V(m * 0.56f, 0.12f, 0.02f), V(m * 0.47f, -0.12f, 0.02f), V(m * 0.29f, -0.24f, 0.01f), V(m * 0.08f, -0.17f, 0) };
                    for (int i = 0; i < 4; i++) { if (i < 3) g.Tube(red, new[] { w, tip[i] }, t => 0.017f * (1.1f - 0.85f * t), 4); var a = i == 0 ? tip[0] : tip[i - 1]; if (i > 0) { var b = tip[i]; foreach (float z in DgTwo) g.Sheet(i % 2 == 0 ? blood : rose, 3, 4, (u, v) => Vector3.Lerp(w, Vector3.Lerp(a, b, u) + (w - Vector3.Lerp(a, b, u)) * (0.28f * Sn(u * 3.14f)), v) + V(0, 0, 0.006f * z + 0.02f * Sn(v * 3))); } } g.Tube(white, new[] { w, w + V(m * 0.03f, 0.10f, 0) }, t => 0.020f * (1.03f - t), 4); for (int i = 0; i < 3; i++) { var p = tip[i]; g.Tube(blood, Curve(5, t => p - V(0, 0.12f * t, 0)), t => 0.018f * (t < 0.65f ? 0.8f - 0.6f * t : 0.42f + 2 * (t - 0.65f)) * (t > 0.95f ? 0.3f : 1), 5); }
                }
                for (int i = 0; i < 4; i++) g.Tube(blood, Curve(6, t => V((i - 1.5f) * 0.045f, -0.08f - (0.16f + 0.05f * (i % 2)) * t, 0.01f * Sn(t * 6))), t => 0.026f * (t < 0.65f ? 0.9f - 0.7f * t : 0.45f + 1.8f * (t - 0.65f)) * (t > 0.95f ? 0.3f : 1), 5);
            };
        }

        /// <summary>Her nautilus, older than the Trench. It comes out turning, and the sea comes with it.</summary>
        [Shot("Dagger of Goddess of Goddesses")]
        private static void DgGoddessShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 1.3f; d.Size = 1.1f; d.Head = 0.12f; d.Ribbon = 0.5f; d.Trails(Bit.Bubble, 0xB0F4FF, 7, 0.07f, 0.8f, 0.3f, 0.6f).Trails(Bit.Droplet, 0x40C8E0, 9, 0.06f, 0.6f, 0.4f, 0.3f, 5); d.Hits(Bit.Droplet, 0x40C8E0, 14, 0.10f, 0.8f, 2.6f, 3, 8).Hits(Bit.Bubble, 0xFFE0F4, 5, 0.12f, 1, 1, 1.2f, 0).Hits(Bit.Scale, 0xB060C0, 4, 0.11f, 0.9f, 2.2f, 2.2f, 7); d.Wave = 1.2f;
            d.Body = g =>
            {
                int[] c = { g.Mat(Stuff.Slime, 0x8A58C0, 1.1f, 0.1f), g.Mat(Stuff.Slime, 0xE8A0E0, 1.15f, 0.12f), g.Mat(Stuff.Slime, 0x50C8E0, 1.1f, 0.15f) }; int pearl = g.Mat(Stuff.Slime, 0xFFF4FF, 1.15f, 0.3f), arm = g.Mat(Stuff.Slime, 0x40D8E0, 1.1f, 0.25f), pink = g.Mat(Stuff.Slime, 0xE070D0, 1.1f, 0.2f), eye = g.Mat(Stuff.Glow, 0xFFF080, 1, 1), black = g.Mat(Stuff.Chitin, 0x0A0818); Vector3 Way(float t) { float a = 0.6f - t * 10.6f, r = 0.31f * (float)Math.Exp(-t * 2.5f); return V(Cs(a) * r - 0.02f, Sn(a) * r + 0.02f, 0); } int n = 16; for (int i = 0; i < n; i++) { float a = i / (float)n, b = (i + 1.12f) / n; g.Loft(c[i % 3], Curve(3, t => Way(Mathf.Lerp(a, Math.Min(1, b), t))), t => Dg2(0.92f, 1) * 0.175f * (float)Math.Exp(-Mathf.Lerp(a, b, t) * 2.35f) * (0.94f + 0.10f * t), Statue.Circle8, Vector3.forward, false, 165); } DgOrb(g, pearl, V(-0.02f, 0.02f, -0.055f), 0.060f, 1, 8); DgOrb(g, pearl, V(-0.02f, 0.02f, 0.055f), 0.060f, 1, 8);
                var o = Way(0); var dir = (Way(0) - Way(0.02f)).normalized; for (int i = 0; i < 8; i++) { float a = i * Tau / 8; var q = Vector3.Cross(dir, Vector3.forward) * Cs(a) + Vector3.forward * Sn(a); g.Tube(i % 2 == 0 ? arm : pink, Curve(8, t => o + q * (0.09f + 0.07f * Sn(t * 2.4f)) + dir * ((0.24f + 0.05f * (i % 3)) * t) + q * (0.03f * Sn(t * 7 + i))), t => 0.026f * (1.05f - 0.85f * t), 5); } foreach (float z in DgTwo) { DgOrb(g, eye, o + V(0, 0, z * 0.135f) - dir * 0.02f, 0.038f, 1, 7); DgOrb(g, black, o + V(0, 0, z * 0.165f) - dir * 0.02f, 0.016f, 1.4f, 5); }
            };
        }

        /// <summary>Light goes in at one side and comes out of the other as everything it was made of. The owner stands safely behind.</summary>
        [Shot("Dagger of the Amethyst Prism")]
        private static void DgAmethystShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.15f; d.Head = 0.14f; d.Ribbon = 0.5f; d.Light = 1.2f; d.Trails(Bit.Spark, 0xF8F4FF, 10, 0.04f, 0.4f, 0.3f, 0.2f).Trails(Bit.Crystal, 0xA060FF, 4, 0.07f, 0.6f, 0.3f, 0.1f, 2); d.Hits(Bit.Crystal, 0xF4F4FA, 9, 0.12f, 0.9f, 3, 2.2f, 7).Hits(Bit.Crystal, 0x8A30F0, 6, 0.11f, 0.9f, 2.6f, 2.4f, 7);
            d.Body = g =>
            {
                int steel = g.Mat(Stuff.Steel, 0xF4F4F8, 1.25f), am = g.Mat(Stuff.Crystal, 0x8424F0, 1.05f, 0.35f), pale = g.Mat(Stuff.Crystal, 0xE0D0FF, 1.15f, 0.5f), white = g.Mat(Stuff.Glow, 0xFFFFFF, 1, 1.0f), gold = g.Mat(Stuff.Gold, 0xF4D050); int[] ray = { g.Mat(Stuff.Glow, 0xFF6070, 0.9f, 0.5f), g.Mat(Stuff.Glow, 0xFFC050, 0.9f, 0.5f), g.Mat(Stuff.Glow, 0x90F080, 0.9f, 0.5f), g.Mat(Stuff.Glow, 0x60C0FF, 0.9f, 0.5f), g.Mat(Stuff.Glow, 0xB070FF, 0.9f, 0.5f) }; Vector3 a = V(0, 0.44f, 0), b = V(-0.29f, -0.05f, 0), c = V(0.29f, -0.05f, 0); g.Loft(am, new[] { V(0, 0.115f, -0.075f), V(0, 0.115f, 0.075f) }, t => Vector2.one * 0.275f, new[] { Dg2(0, 1.0f), Dg2(-0.88f, -0.5f), Dg2(0.88f, -0.5f) }, Vector3.right, true, 200); g.Loft(pale, new[] { V(0, 0.105f, -0.090f), V(0, 0.105f, 0.090f) }, t => Vector2.one * 0.130f, new[] { Dg2(0, 1.0f), Dg2(-0.88f, -0.5f), Dg2(0.88f, -0.5f) }, Vector3.right, true, 200);
                foreach (float z in DgTwo) foreach (var (p, q) in new[] { (a, b), (b, c), (c, a) }) g.Tube(steel, p + V(0, 0, z * 0.075f), q + V(0, 0, z * 0.075f), 0.022f, 0.022f, 4, true); foreach (var p in new[] { b, c }) g.Tube(gold, p - V(0, 0, 0.085f), p + V(0, 0, 0.085f), 0.034f, 0.034f, 6, true); DgSpindle(g, steel, a - V(0, 0.05f, 0), a + V(0, 0.11f, 0), 0.055f, 4, 0.3f); g.Tube(white, V(0, 0.10f, 0), V(0, 0.46f, 0), 0.012f, 0.005f, 4); for (int i = 0; i < 5; i++) { float x = (i - 2) * 0.085f; g.Loft(ray[i], new[] { V(x * 0.6f, -0.05f, 0), V(x * 1.3f, -0.26f, 0), V(x * 2.1f, -0.50f, 0) }, t => Dg2(0.030f * (1.05f - 0.95f * t), 0.008f), Statue.Edge4, Vector3.right, true, 128); }
            };
        }

        /// <summary>All the splinters set out, but the hole went with them. They have not caught up with it; they never will.</summary>
        [Shot("Dagger of the Endless Void")]
        private static void DgVoidShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.8f; d.Size = 1.15f; d.Head = 0.05f; d.Ribbon = 0.3f; d.Light = 0.8f; d.Trails(Bit.Smoke, 0x101018, 9, 0.20f, 0.7f, 0.1f, 0.1f).Trails(Bit.Star, 0xFFFFFF, 4, 0.04f, 0.7f, 0.2f, 0); d.Circles(Bit.Ring, 0xE8E8F8, 1, 0, 0.5f, 0.40f, true); d.Hits(Bit.Smoke, 0x08080C, 8, 0.45f, 0.9f, 1.4f, 0.5f, 0).Hits(Bit.Crystal, 0xB0B0C4, 8, 0.13f, 0.9f, 3, 2, 6); d.Wave = 1.1f; d.Burst = 0.4f;
            d.Body = g =>
            {
                int hole = g.Mat(Stuff.Chitin, 0x000002, 0.3f), halo = g.Mat(Stuff.Glow, 0xF4F4FF, 1, 1.0f), grey = g.Mat(Stuff.Steel, 0xB8B8C8, 1.1f), dark = g.Mat(Stuff.Chitin, 0x2A2A38, 1.05f), pale = g.Mat(Stuff.Crystal, 0xE0E0F4, 1.1f, 0.3f); DgOrb(g, hole, V(0, 0.20f, 0), 0.165f, 1, 13); var c = V(0, 0.20f, 0); g.Loft(halo, Curve(30, t => c + V(Cs(t * Tau) * 0.178f, Sn(t * Tau) * 0.178f, 0)), t => Vector2.one * 0.012f, Statue.Edge4, Vector3.forward, false); g.Loft(halo, Curve(34, t => c + V(Cs(t * Tau) * 0.285f, Sn(t * Tau) * 0.10f, Sn(t * Tau) * 0.27f)), t => Dg2(0.030f, 0.006f) * (0.55f + 0.45f * Sn(t * Tau * 2 + 1)), Statue.Edge4, Vector3.up, false); int[] s = { grey, dark, pale }; for (int i = 0; i < 15; i++) { float a = i * 2.4f, y = 0.02f - 0.040f * i, r = 0.17f * (1 - 0.055f * i) + 0.02f; DgSpindle(g, s[i % 3], V(Cs(a) * r, y - 0.08f, Sn(a) * r), V(Cs(a) * r * 0.75f, y + 0.09f - 0.003f * i, Sn(a) * r * 0.75f), 0.036f - 0.0012f * i, 4, 0.55f); }
            };
        }

        /// <summary>Not a bolt: a drill, still being driven. It stops when there is nothing in front of it.</summary>
        [Shot("Destructor Dagger")]
        private static void DgDestructorShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 3.2f; d.Size = 1.15f; d.Head = 0.10f; d.Ribbon = 0.4f; d.Light = 1.2f; d.Trails(Bit.Ember, 0xFF5020, 14, 0.05f, 0.5f, 0.7f, 0.4f).Trails(Bit.Smoke, 0x1A1416, 7, 0.18f, 0.7f, 0.2f, 0.5f); d.Hits(Bit.Scrap, 0x2A2024, 9, 0.13f, 0.9f, 3.2f, 2.6f, 9).Hits(Bit.Gear, 0x6A6A70, 3, 0.14f, 0.9f, 2.4f, 2.8f, 8).Hits(Bit.Ember, 0xFF5A20, 12, 0.07f, 0.7f, 3.4f, 2.4f, 5); d.Wave = 1.3f; d.Burst = 1;
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x241C20, 1.05f), wine = g.Mat(Stuff.Chitin, 0x8A1830, 1.1f), hot = g.Mat(Stuff.Glow, 0xFF4418, 1, 0.9f), white = g.Mat(Stuff.Glow, 0xFFC080, 1, 1.1f), steel = g.Mat(Stuff.Steel, 0x8C8C94, 1); g.Loft(wine, new[] { V(0, -0.10f, 0), V(0, 0.18f, 0), V(0, 0.44f, 0) }, t => Vector2.one * (0.135f * (1.02f - t) + 0.006f), Statue.Circle8, Vector3.right, true, 180); for (int k = 0; k < 2; k++) { float a0 = k * 3.1416f; g.Loft(k == 0 ? hot : black, Curve(26, t => { float a = a0 + t * 2.6f * Tau, r = 0.150f * (1.03f - t) + 0.004f; return V(Cs(a) * r, -0.10f + 0.56f * t, Sn(a) * r); }), t => Dg2(0.048f, 0.026f) * (1.05f - 0.8f * t), Statue.Edge4, Vector3.up, true, 185); } DgSpindle(g, white, V(0, 0.36f, 0), V(0, 0.53f, 0), 0.032f, 5, 0.3f);
                DgTurned(g, black, 8, true, 1, Dg2(-0.36f, 0.080f), Dg2(-0.34f, 0.125f), Dg2(-0.14f, 0.135f), Dg2(-0.10f, 0.110f)); g.Gear(steel, V(0, -0.13f, 0), Vector3.up, 0.165f, 10, 0.022f); g.Gear(steel, V(0, -0.33f, 0), Vector3.up, 0.140f, 8, 0.020f); g.Loft(hot, new[] { V(0, -0.25f, 0), V(0, -0.21f, 0) }, t => Vector2.one * 0.136f, Statue.Circle8, Vector3.right, true); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.4f; g.Tube(white, Curve(4, t => V(Cs(a) * 0.055f, -0.36f - 0.13f * t, Sn(a) * 0.055f)), t => 0.034f * (1.03f - t), 5); }
            };
        }

        /// <summary>The hour itself, with his sickle for a hand. When it arrives, that is what time it was.</summary>
        [Shot("Dirk of Cronus")]
        private static void DgCronusShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 1.6f; d.Size = 1.15f; d.Head = 0.12f; d.Ribbon = 0.6f; d.Trails(Bit.Glow, 0xF01060, 5, 0.06f, 0.4f, 0.2f, 0).Trails(Bit.Glow, 0x4030FF, 5, 0.06f, 0.4f, 0.2f, 0).Trails(Bit.Mist, 0xFFC860, 4, 0.08f, 0.6f, 0.2f, 0.1f); d.Hits(Bit.Gear, 0xE0B048, 5, 0.13f, 1, 2.4f, 2.6f, 8).Hits(Bit.Splinter, 0xE040F0, 8, 0.07f, 0.5f, 3.6f, 1.6f, 4).Hits(Bit.Ring, 0x7040FF, 2, 0.20f, 0.6f, 0.9f, 1, 0); d.Wave = 1.2f;
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xF0C050, 1.1f), violet = g.Mat(Stuff.Crystal, 0x7A1CE0, 1.05f, 0.3f), red = g.Mat(Stuff.Crystal, 0xF01030, 1.05f, 0.4f), blue = g.Mat(Stuff.Crystal, 0x2C28F0, 1.1f, 0.4f), glass = g.Mat(Stuff.Ghost, 0x6A30C0, 0.9f, 0.15f), white = g.Mat(Stuff.Glow, 0xFFE8FF, 1, 1.0f); g.Loft(gold, Curve(32, t => V(Cs(t * Tau) * 0.40f, Sn(t * Tau) * 0.40f, 0)), t => Dg2(0.026f, 0.034f), Statue.Edge6, Vector3.forward, false, 175); g.Loft(violet, Curve(32, t => V(Cs(t * Tau) * 0.345f, Sn(t * Tau) * 0.345f, 0)), t => Dg2(0.012f, 0.020f), Statue.Edge4, Vector3.forward, false); g.Loft(glass, new[] { V(0, 0, 0.012f), V(0, 0, 0.020f) }, t => Vector2.one * 0.34f, Statue.Circle(18), Vector3.right, true); for (int i = 0; i < 12; i++) { float a = i * Tau / 12; bool big = i % 3 == 0; DgSpindle(g, big ? white : gold, V(Cs(a) * (big ? 0.24f : 0.28f), Sn(a) * (big ? 0.24f : 0.28f), -0.01f), V(Cs(a) * (big ? 0.50f : 0.37f), Sn(a) * (big ? 0.50f : 0.37f), 0), big ? 0.022f : 0.012f, 4, 0.5f); }
                DgFlat(g, blue, red, t => { float a = 1.9f - 2.7f * t, r = 0.17f; return V(0.02f + Cs(a) * r, 0.20f + Sn(a) * r * 0.95f - 0.10f * t, -0.03f); }, t => 0.050f * Sn(0.5f + 2.6f * t), t => 0.020f * (1.05f - 0.8f * t), 14); g.Tube(violet, V(0, -0.06f, -0.03f), V(-0.035f, 0.36f, -0.03f), 0.022f, 0.012f, 5, true); DgSpindle(g, red, V(0.03f, 0.03f, -0.03f), V(-0.24f, -0.17f, -0.03f), 0.026f, 4, 0.25f); DgOrb(g, gold, V(0, 0, -0.03f), 0.042f, 1, 8);
            };
        }

        /// <summary>It found somebody. A heart with a point on it, and the needle that never was in doubt.</summary>
        [Shot("Heartfind Dagger")]
        private static void DgHeartfindShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.1f; d.Head = 0.14f; d.Ribbon = 0.55f; d.Trails(Bit.Heart, 0xE01838, 4, 0.09f, 0.8f, 0.3f, 0.5f).Trails(Bit.Petal, 0xC01028, 5, 0.08f, 0.9f, 0.4f, 0.1f, 0.9f); d.Hits(Bit.Heart, 0xF02848, 7, 0.14f, 1.1f, 2, 2.4f, 1.5f).Hits(Bit.Petal, 0xC01028, 9, 0.11f, 1.2f, 1.8f, 1.6f, 1.8f);
            d.Body = g =>
            {
                int crimson = g.Mat(Stuff.Crystal, 0xB80C20, 1.05f, 0.25f), edge = g.Mat(Stuff.Steel, 0xFFC0C8, 1.3f), glow = g.Mat(Stuff.Glow, 0xFF3050, 1, 1.0f), silver = g.Mat(Stuff.Steel, 0xE8E8F0, 1.1f), dark = g.Mat(Stuff.Chitin, 0x2A2024, 1); foreach (float m in DgTwo) DgFlat(g, crimson, edge, t => t < 0.38f ? DgBow(V(0, -0.20f, 0), V(m * 0.06f, -0.44f, 0), V(m * 0.29f, -0.20f, 0), t / 0.38f) : DgBow(V(m * 0.29f, -0.20f, 0), V(m * 0.36f, 0.10f, 0), V(m * 0.004f, 0.46f, 0), (t - 0.38f) / 0.62f), t => 0.066f * (t > 0.8f ? 1 - 1.5f * (t - 0.8f) : 1), t => 0.034f, 24); DgSpindle(g, edge, V(0, 0.30f, 0), V(0, 0.54f, 0), 0.050f, 4, 0.3f);
                DgSpindle(g, glow, V(0, -0.04f, 0), V(0, 0.26f, 0), 0.048f, 4, 0.35f); g.Tube(silver, V(0, -0.36f, 0), V(0, 0.02f, 0), 0.012f, 0.012f, 5); for (int i = 0; i < 3; i++) foreach (float m in DgTwo) g.Loft(glow, new[] { V(0, -0.30f + 0.05f * i, 0), V(m * 0.055f, -0.36f + 0.05f * i, 0) }, t => Dg2(0.006f, 0.020f), Statue.Edge4, Vector3.forward, true); g.Loft(dark, Curve(20, t => V(Cs(t * Tau) * 0.095f, -0.06f + Sn(t * Tau) * 0.095f, 0)), t => Vector2.one * 0.016f, Statue.Edge4, Vector3.forward, false);
            };
        }

        /// <summary>The snake lets go of the blade and does it himself.</summary>
        [Shot("Loki's Dagger")]
        private static void DgLokiShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.3f; d.Size = 1.2f; d.Head = 0.10f; d.Ribbon = 0.45f; d.Trails(Bit.Droplet, 0xB0F020, 11, 0.06f, 0.6f, 0.3f, 0.1f, 6).Trails(Bit.Mist, 0x80D030, 4, 0.14f, 0.6f, 0.2f, 0.2f); d.Hits(Bit.Droplet, 0xB0F020, 13, 0.10f, 0.7f, 2.6f, 2.2f, 8).Hits(Bit.Scale, 0x86C820, 6, 0.10f, 0.9f, 2.4f, 2.2f, 7);
            d.Body = g =>
            {
                int snake = g.Mat(Stuff.Scale, 0x8ED424, 1.15f, 0.1f, 0.35f), belly = g.Mat(Stuff.Chitin, 0xE4F040, 1.15f), lilac = g.Mat(Stuff.Chitin, 0xB0A4E0, 1.1f), maw = g.Mat(Stuff.Flesh, 0xB01838, 1.05f), fang = g.Mat(Stuff.Bone, 0xFFFFFF, 1.25f, 0.15f), venom = g.Mat(Stuff.Glow, 0xD0FF40, 1, 0.9f), gold = g.Mat(Stuff.Gold, 0xF0C040, 1.1f), eye = g.Mat(Stuff.Glow, 0xFFE020, 1, 1.0f); Vector3 Way(float t) => V(0.17f * Sn(t * 8.6f) * (1 - 0.65f * t), -0.50f + 0.72f * t, 0.05f * Cs(t * 8.6f)); g.Loft(snake, Curve(36, Way), t => Vector2.one * 0.062f * (0.12f + 0.98f * Sn(0.05f + t * 1.75f)), Statue.Circle8, Vector3.right, false, 160); for (int i = 0; i < 8; i++) { float t = 0.22f + 0.088f * i; g.Loft(lilac, new[] { Way(t) - V(0, 0.016f, 0), Way(t) + V(0, 0.016f, 0) }, q => Vector2.one * 0.066f * (0.12f + 0.98f * Sn(0.05f + t * 1.75f)), Statue.Circle8, Vector3.right, true); } var h = Way(1);
                g.Loft(belly, new[] { h, h + V(0, 0.05f, 0.035f), h + V(0, 0.15f, 0.085f), h + V(0, 0.24f, 0.115f) }, t => Dg2(0.080f, 0.040f) * (t < 0.1f ? 0.8f : t < 0.4f ? 1.15f : t < 0.8f ? 0.85f : 0.35f), Statue.Circle8, Vector3.right, false, 170); g.Loft(snake, new[] { h, h + V(0, 0.05f, -0.035f), h + V(0, 0.14f, -0.075f), h + V(0, 0.21f, -0.095f) }, t => Dg2(0.074f, 0.034f) * (t < 0.1f ? 0.8f : t < 0.4f ? 1.05f : t < 0.8f ? 0.75f : 0.32f), Statue.Circle8, Vector3.right, false, 170); DgOrb(g, maw, h + V(0, 0.07f, 0), 0.056f, 1.1f, 7); foreach (float m in DgTwo) { DgSpindle(g, fang, h + V(m * 0.036f, 0.17f, 0.088f), h + V(m * 0.030f, 0.215f, -0.010f), 0.015f, 4, 0.2f); DgSpindle(g, fang, h + V(m * 0.032f, 0.15f, -0.060f), h + V(m * 0.030f, 0.180f, 0.010f), 0.011f, 4, 0.2f); DgOrb(g, eye, h + V(m * 0.076f, 0.085f, 0.060f), 0.021f, 1, 6); g.Tube(gold, Curve(7, t => DgBow(h + V(m * 0.055f, 0.02f, 0.055f), h + V(m * 0.20f, 0.00f, 0.09f), h + V(m * 0.16f, 0.20f, 0.12f), t)), t => 0.020f * (1.04f - t), 5); } DgOrb(g, venom, h + V(0, 0.225f, -0.015f), 0.022f, 1.3f, 6);
            };
        }

        /// <summary>Whoever it was, he is still going. Arms up, dirk in hand, no feet worth mentioning; somewhere there is a chicken.</summary>
        [Shot("Phantasm Dirk")]
        private static void DgPhantasmShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Stand; d.Size = 1.15f; d.Head = 0.18f; d.Ribbon = 0.45f; d.Light = 1; d.Trails(Bit.Mist, 0x90F8D0, 10, 0.17f, 0.8f, 0.2f, 0.3f); d.Hits(Bit.Feather, 0xFFFFFF, 7, 0.17f, 1.3f, 1.8f, 1.8f, 1.6f).Hits(Bit.Mist, 0x90F8D0, 7, 0.32f, 1, 1, 0.9f, 0).Hits(Bit.Egg, 0xFFF8E8, 1, 0.13f, 1, 1.4f, 2.6f, 8);
            d.Body = g =>
            {
                int ghost = g.Mat(Stuff.Ghost, 0x80F4CC, 1.05f, 0.45f), pale = g.Mat(Stuff.Glow, 0xE4FFF4, 0.95f, 0.6f), dark = g.Mat(Stuff.Chitin, 0x0A2A34, 0.9f), indigo = g.Mat(Stuff.Leather, 0x4E5CB0, 1.1f), steel = g.Mat(Stuff.Steel, 0xE8FFFF, 1.3f), hat = g.Mat(Stuff.Cloth, 0x5A68C0, 1.1f); g.Loft(ghost, Curve(11, t => V(0, 0.34f - 0.62f * t, 0.05f + 0.16f * t * t)), t => Dg2(0.150f, 0.130f) * (0.35f + 0.80f * Sn(Math.Min(1.57f, 0.35f + t * 3.2f)) + 0.12f * t), Ring(14, a => 1 + 0.06f * Sn(a * 7)), Vector3.right, false, 150); for (int i = 0; i < 7; i++) { float a = i * Tau / 7; g.Tube(ghost, Curve(5, t => V(Cs(a) * 0.145f, -0.26f - (0.14f + 0.05f * (i % 2)) * t, 0.20f + Sn(a) * 0.11f + 0.12f * t)), t => 0.058f * (1.03f - t), 5); }
                foreach (float m in DgTwo) { g.Loft(dark, new[] { V(m * 0.058f, 0.185f, -0.06f), V(m * 0.058f, 0.185f, -0.108f) }, t => Dg2(0.028f, 0.044f), Statue.Circle8, V(1, m * 0.4f, 0).normalized, false); DgOrb(g, pale, V(m * 0.056f, 0.180f, -0.112f), 0.011f, 1, 5); g.Tube(ghost, Curve(6, t => DgBow(V(m * 0.12f, 0.05f, 0.03f), V(m * 0.32f, 0.00f, -0.06f), V(m * 0.29f, 0.27f, -0.16f), t)), t => 0.050f * (1.05f - 0.35f * t), 7); for (int i = 0; i < 3; i++) DgSpindle(g, pale, V(m * 0.29f, 0.27f, -0.16f), V(m * 0.29f + 0.045f * (i - 1), 0.355f, -0.20f), 0.020f, 4, 0.4f); } g.Loft(dark, new[] { V(0, 0.075f, -0.08f), V(0, 0.075f, -0.122f) }, t => Dg2(0.042f, 0.054f), Statue.Circle8, Vector3.right, false);
                g.Loft(hat, new[] { V(0, 0.285f, 0.05f), V(0, 0.295f, 0.05f), V(0, 0.36f, 0.055f), V(0.02f, 0.46f, 0.08f), V(0.06f, 0.52f, 0.13f) }, t => Vector2.one * (t < 0.1f ? 0.150f : t < 0.3f ? 0.156f : t < 0.6f ? 0.098f : t < 0.8f ? 0.048f : 0.006f), Statue.Circle8, Vector3.right, false, 165); g.Tube(indigo, V(0.29f, 0.24f, -0.19f), V(0.29f, 0.36f, -0.19f), 0.020f, 0.020f, 5, true); g.Tube(indigo, V(0.22f, 0.36f, -0.19f), V(0.36f, 0.36f, -0.19f), 0.016f, 0.016f, 4, true); DgFlat(g, steel, steel, t => V(0.29f, 0.37f + 0.20f * t, -0.19f), t => 0.030f * (float)Math.Pow(1.003f - t, 0.6f), t => 0.010f, 6);
            };
        }

        /// <summary>His whole hand, face up. It wins.</summary>
        [Shot("PoOoOoOokkErrRr")]
        private static void DgPokerShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 1.9f; d.Size = 1.05f; d.Head = 0.04f; d.Ribbon = 0.5f; d.Light = 0.7f; d.Trails(Bit.Card, 0xFFFFFF, 3, 0.13f, 0.9f, 0.5f, 0.3f, 1.2f); d.Hits(Bit.Card, 0xFFFFFF, 9, 0.18f, 1.3f, 2.4f, 2.2f, 2).Hits(Bit.Coin, 0xE0183C, 3, 0.12f, 1, 2, 2.8f, 8).Hits(Bit.Coin, 0x202028, 3, 0.12f, 1, 2, 2.8f, 8);
            d.Body = g =>
            {
                int white = g.Mat(Stuff.Bone, 0xFFFFFF, 1.25f, 0.12f), black = g.Mat(Stuff.Chitin, 0x18161C, 1), red = g.Mat(Stuff.Crystal, 0xF01838, 1.05f, 0.4f); for (int k = 0; k < 5; k++) { float a = (k - 2) * 0.36f; var up = V(Sn(a), Cs(a), 0); var x = V(Cs(a), -Sn(a), 0); var c = V(0, -0.30f, 0.016f * (k - 2)) + up * 0.42f; float z = 0.016f * (k - 2); g.Loft(white, new[] { c - V(0, 0, 0.006f), c + V(0, 0, 0.006f) }, t => Dg2(0.150f, 0.215f), new[] { Dg2(1, 0.88f), Dg2(0.84f, 1), Dg2(-0.84f, 1), Dg2(-1, 0.88f), Dg2(-1, -0.88f), Dg2(-0.84f, -1), Dg2(0.84f, -1), Dg2(1, -0.88f) }, x, true, 190); foreach (float s in DgTwo) { g.Loft(black, new[] { c + V(0, 0, s * 0.0062f), c + V(0, 0, s * 0.0085f) }, t => Dg2(0.128f, 0.192f), Statue.Square, x, true, 140); int suit = k % 2 == 0 ? red : white; var o = c + V(0, 0, s * 0.012f); if (k % 2 == 0) { foreach (float m in DgTwo) g.Tube(suit, new[] { o + x * (m * 0.032f) + up * 0.026f, o - up * 0.055f }, t => 0.036f * (1.03f - 0.95f * t), 6); } else { DgSpindle(g, suit, o - up * 0.07f, o + up * 0.075f, 0.045f, 4, 0.5f); } } }
            };
        }

        /// <summary>A four-leaved clover with an edge on every leaf, and a piece of the rainbow it was standing at the end of.</summary>
        [Shot("Prismatic Slasher")]
        private static void DgPrismaticShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 2.6f; d.Size = 1.05f; d.Head = 0.12f; d.Ribbon = 0.5f; d.Light = 1.1f; foreach (int c in new[] { 0xFF4050, 0xFFD840, 0x40A8FF }) d.Trails(Bit.Glow, c, 5, 0.07f, 0.6f, 0.2f, 0); d.Hits(Bit.Leaf, 0x34C83C, 8, 0.13f, 1.1f, 2.2f, 2, 2.4f).Hits(Bit.Coin, 0xFFC830, 4, 0.10f, 1, 2, 2.8f, 8);
            d.Body = g =>
            {
                int green = g.Mat(Stuff.Crystal, 0x12B038, 1.05f, 0.18f), light = g.Mat(Stuff.Glow, 0xC0FFB0, 0.95f, 0.6f), edge = g.Mat(Stuff.Crystal, 0x0C5A28, 1, 0.05f), white = g.Mat(Stuff.Glow, 0xFFFFFF, 1, 1.1f); int[] bow = { g.Mat(Stuff.Crystal, 0xFF3040, 1.05f, 0.4f), g.Mat(Stuff.Crystal, 0xFFD030, 1.05f, 0.4f), g.Mat(Stuff.Crystal, 0x38A0FF, 1.05f, 0.4f) }; for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.6f; var u = V(Cs(a), Sn(a), 0); var x = V(-Sn(a), Cs(a), 0); foreach (float m in DgTwo) { DgFlat(g, green, edge, t => u * (0.06f + 0.42f * t) + x * (m * (0.010f + 0.082f * Sn(t * 1.9f))), t => 0.092f * (float)Math.Pow(Sn(0.06f + t * 3.02f), 0.75f), t => 0.030f * Sn(0.2f + t * 2.8f), 12); } g.Tube(light, u * 0.06f - V(0, 0, 0.022f), u * 0.36f - V(0, 0, 0.022f), 0.014f, 0.004f, 4); }
                for (int k = 0; k < 3; k++) { float r = 0.150f + 0.030f * k; g.Loft(bow[k], Curve(24, t => V(Cs(t * Tau) * r, Sn(t * Tau) * r, -0.034f)), t => Dg2(0.010f, 0.014f), Statue.Edge4, Vector3.forward, false); } DgOrb(g, white, V(0, 0, -0.01f), 0.105f, 1, 9);
            };
        }

        /// <summary>The anchor goes over the side again. This time the spirit holds the other end.</summary>
        [Shot("Spirit Dagger")]
        private static void DgSpiritShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.3f; d.Size = 1.15f; d.Head = 0.20f; d.Ribbon = 0.5f; d.Trails(Bit.Mist, 0x9080FF, 9, 0.16f, 0.7f, 0.2f, 0.2f).Trails(Bit.Bubble, 0xD0C8FF, 5, 0.07f, 0.8f, 0.3f, 0.7f); d.Hits(Bit.Skull, 0xB0A0FF, 1, 0.24f, 1, 0.8f, 1.8f, -0.6f).Hits(Bit.Droplet, 0x8878F0, 12, 0.09f, 0.7f, 2.6f, 2.8f, 8).Hits(Bit.Bubble, 0xE0D8FF, 6, 0.12f, 1, 1, 1.2f, 0); d.Wave = 1.2f;
            d.Body = g =>
            {
                int ghost = g.Mat(Stuff.Ghost, 0x8C78F8, 1.05f, 0.45f), pale = g.Mat(Stuff.Glow, 0xDCD4FF, 0.95f, 0.6f), iron = g.Mat(Stuff.Steel, 0x7A70D0, 0.95f), shell = g.Mat(Stuff.Bone, 0xE4DCF8, 1.1f), weed = g.Mat(Stuff.Leaf, 0x4A8474, 1.1f); g.Tube(iron, V(0, -0.24f, 0), V(0, 0.36f, 0), 0.034f, 0.044f, 6, true); foreach (float m in DgTwo) { Func<float, Vector3> arm = t => V(m * 0.36f * Sn(t * 1.45f), 0.38f - 0.34f * (1 - Cs(t * 1.45f)), 0); g.Loft(iron, Curve(9, arm), t => Vector2.one * 0.044f * (1.05f - 0.25f * t), Statue.Circle6, Vector3.forward, true, 180); g.Loft(pale, new[] { arm(1) + V(0, 0.07f, 0), arm(1) + V(m * 0.01f, 0, 0), arm(1) + V(-m * 0.02f, -0.15f, 0) }, t => Dg2(0.020f, t < 0.1f ? 0.030f : t < 0.8f ? 0.085f : 0.003f), Statue.Edge4, Vector3.forward, true, 185); } DgSpindle(g, pale, V(0, 0.34f, 0), V(0, 0.53f, 0), 0.070f, 4, 0.3f); g.Tube(iron, V(-0.15f, -0.17f, 0), V(0.15f, -0.17f, 0), 0.024f, 0.024f, 6); g.Loft(iron, Curve(14, t => V(Cs(t * Tau) * 0.062f, -0.30f + Sn(t * Tau) * 0.062f, 0)), t => Vector2.one * 0.016f, Statue.Edge4, Vector3.forward, false); for (int i = 0; i < 4; i++) { var c = V(0.03f * Sn(i * 1.5f), -0.40f - 0.075f * i, 0.03f * Cs(i * 1.5f)); bool f = i % 2 == 0; g.Loft(ghost, Curve(9, t => c + V(f ? 0 : Cs(t * Tau) * 0.030f, Sn(t * Tau) * 0.052f, f ? Cs(t * Tau) * 0.030f : 0)), t => Vector2.one * 0.011f, Statue.Edge4, f ? Vector3.right : Vector3.forward, false); }
                for (int i = 0; i < 6; i++) { float a = i * 2.4f; g.Tube(ghost, Curve(7, t => V(Cs(a) * (0.05f + 0.10f * Sn(t * 2)), 0.26f - (0.42f + 0.05f * (i % 3)) * t, Sn(a) * (0.06f + 0.09f * Sn(t * 2)))), t => 0.032f * (1.03f - t), 5); } for (int i = 0; i < 6; i++) DgBead(g, shell, V((i - 2.5f) * 0.10f, 0.38f - 0.34f * (1 - Cs(Math.Abs(i - 2.5f) * 0.40f)), -0.042f), Vector3.back, 0.022f, 0.028f, 6); g.Sheet(weed, 1, 6, (u, v) => V(-0.12f + 0.03f * Sn(v * 7) + (u - 0.5f) * 0.035f, 0.30f - 0.30f * v, -0.05f));
            };
        }

        /// <summary>Here comes the sun. It is so pleased to see you.</summary>
        [Shot("Sunshine Shiv")]
        private static void DgSunshineShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Stand; d.Size = 1; d.Head = 0.14f; d.Ribbon = 0.5f; d.Light = 1.5f; d.Trails(Bit.Star, 0xFFF4A0, 6, 0.08f, 0.8f, 0.4f, 0.4f); foreach (int c in new[] { 0xFF60A0, 0x60F0A0, 0x60C8FF }) d.Trails(Bit.Glow, c, 3, 0.05f, 0.7f, 0.2f, 0.2f); d.Hits(Bit.Star, 0xFFE040, 8, 0.13f, 1, 2.4f, 2.2f, 2).Hits(Bit.Heart, 0xFF80B0, 5, 0.13f, 1.1f, 1.8f, 2.4f, 1);
            d.Body = g =>
            {
                int sun = g.Mat(Stuff.Slime, 0xFFD820, 1.1f, 0.35f), ray = g.Mat(Stuff.Glow, 0xFFB818, 1, 0.6f), pale = g.Mat(Stuff.Glow, 0xFFEE70, 1, 0.7f), black = g.Mat(Stuff.Chitin, 0x3A1E08), cheek = g.Mat(Stuff.Slime, 0xFF8878, 1.05f, 0.15f), white = g.Mat(Stuff.Bone, 0xFFFFFF, 1.2f), horn = g.Mat(Stuff.Slime, 0xFF90D0, 1.1f, 0.2f), mint = g.Mat(Stuff.Slime, 0x80F0E0, 1.1f, 0.2f); DgOrb(g, sun, Vector3.zero, 0.255f, 1, 16); for (int i = 0; i < 12; i++) { float a = i * Tau / 12 + 0.26f; var u = V(Cs(a), Sn(a), 0); bool big = i % 2 == 0; g.Loft(big ? ray : pale, new[] { u * 0.235f, u * 0.29f, u * (big ? 0.48f : 0.40f) }, t => Dg2(0.055f, 0.040f) * (1.02f - 0.98f * t * t), Statue.Edge4, V(-u.y, u.x, 0), true, 180); }
                foreach (float m in DgTwo) { g.Tube(black, Curve(7, t => V(m * (0.050f + 0.075f * t), 0.055f + 0.040f * Sn(t * 3.1f), -0.245f + 0.022f * t)), t => 0.013f, 5); DgOrb(g, cheek, V(m * 0.145f, -0.030f, -0.195f), 0.038f, 0.9f, 7); } g.Loft(black, new[] { V(0, -0.075f, -0.215f), V(0, -0.075f, -0.246f) }, t => Dg2(0.082f, 0.062f), new[] { Dg2(1, 0.55f), Dg2(-1, 0.55f), Dg2(-0.8f, -0.3f), Dg2(-0.35f, -0.9f), Dg2(0.35f, -0.9f), Dg2(0.8f, -0.3f) }, Vector3.right, true); g.Loft(white, new[] { V(0, -0.050f, -0.240f), V(0, -0.050f, -0.256f) }, t => Dg2(0.026f, 0.014f), Statue.Square, Vector3.right, true); for (int k = 0; k < 2; k++) g.Tube(k == 0 ? horn : mint, Curve(12, t => { float a = k * 3.14f + t * 13, r = 0.028f * (1.02f - t); return V(Cs(a) * r, 0.16f + 0.16f * t, -0.19f - 0.17f * t + Sn(a) * r); }), t => 0.028f * (1.02f - 0.95f * t), 5);
            };
        }

        /// <summary>Batteries not included: one foam dart, orange at the end so that nobody mistakes it for a real one. The nail in it is not from the factory.</summary>
        [Shot("Toy Knife")]
        private static void DgToyShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.8f; d.Size = 1; d.Head = 0.03f; d.Ribbon = 0.3f; d.Light = 0.5f; d.Trails(Bit.Mist, 0xFFFFF0, 3, 0.09f, 0.4f, 0.2f, 0.1f); d.Hits(Bit.Star, 0xFFE040, 5, 0.13f, 0.7f, 1.8f, 1.8f, 1).Hits(Bit.Candy, 0xF05010, 2, 0.10f, 0.9f, 1.8f, 2.6f, 8).Hits(Bit.Gear, 0xC8A040, 1, 0.12f, 0.9f, 1.6f, 2.6f, 8);
            d.Body = g =>
            {
                int foam = g.Mat(Stuff.Fur, 0xF0E408, 1.1f), cup = g.Mat(Stuff.Slime, 0xF05808, 1.05f, 0.08f), dark = g.Mat(Stuff.Leather, 0xB83C04, 1), steel = g.Mat(Stuff.Steel, 0xE0E4EC, 1.25f), blue = g.Mat(Stuff.Slime, 0x2E7ACC, 1.05f); DgTurned(g, foam, 12, false, 1, Dg2(-0.44f, 0.082f), Dg2(-0.42f, 0.095f), Dg2(0.12f, 0.095f), Dg2(0.14f, 0.086f)); foreach (float y in new[] { -0.34f, -0.27f }) DgTurned(g, blue, 12, true, 1, Dg2(y - 0.018f, 0.098f), Dg2(y + 0.018f, 0.098f)); DgTurned(g, dark, 10, false, 1, Dg2(-0.445f, 0.050f), Dg2(-0.435f, 0.050f)); DgTurned(g, cup, 14, false, 1, Dg2(0.12f, 0.070f), Dg2(0.20f, 0.074f), Dg2(0.25f, 0.050f), Dg2(0.29f, 0.056f), Dg2(0.34f, 0.105f), Dg2(0.385f, 0.150f), Dg2(0.395f, 0.150f)); DgTurned(g, dark, 14, false, 1, Dg2(0.392f, 0.142f), Dg2(0.396f, 0.120f)); g.Tube(steel, V(0, 0.34f, 0), V(0, 0.44f, 0), 0.016f, 0.015f, 6); DgSpindle(g, steel, V(0, 0.42f, 0), V(0, 0.53f, 0), 0.016f, 6, 0.1f);
            };
        }
    }
}
