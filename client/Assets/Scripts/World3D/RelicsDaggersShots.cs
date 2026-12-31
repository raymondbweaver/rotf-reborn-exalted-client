using System;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What flies from the daggers, first half: the beasts' own pieces and the sets. A body is about 1 long, round 0, and flies toward +y.
    public static partial class Sculptor
    {
        // ---- tools

        /// <summary>A flat blade, fin or horn along any line in x and y, sharp on both sides.</summary>
        private static void DgFlat(Forge g, int flat, int edge, Func<float, Vector3> way, Func<float, float> wide, Func<float, float> thick, int n = 18) => g.S.Loft(flat, Curve(g.N(n), way), t => Dg2(Math.Max(0.001f, thick(t)), Math.Max(0.001f, wide(t))), new[] { Dg2(0, -1), Dg2(0.72f, -0.45f), Dg2(1, 0), Dg2(0.72f, 0.45f), Dg2(0, 1), Dg2(-0.72f, 0.45f), Dg2(-1, 0), Dg2(-0.72f, -0.45f) }, Vector3.forward, One(g.Bone), true, 175, 0, 255, new[] { edge, flat, flat, edge, edge, flat, flat, edge });
        /// <summary>A splinter: thin, thick a third of the way, thin.</summary>
        private static void DgSpindle(Forge g, int slot, Vector3 a, Vector3 b, float r, int sides = 5, float belly = 0.35f) => g.Loft(slot, new[] { a, Vector3.Lerp(a, b, belly), b }, t => Vector2.one * r * (t < 0.2f ? 0.12f : t < 0.8f ? 1 : 0.03f), Statue.Circle(sides), Math.Abs((b - a).normalized.x) < 0.9f ? Vector3.right : Vector3.forward, true, 180);
        /// <summary>A round thing with few corners.</summary>
        private static void DgOrb(Forge g, int slot, Vector3 at, float r, float high = 1, int sides = 9) => g.Loft(slot, Curve(6, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle(sides), Vector3.right, false, 150);
        private static void DgSkullOf(Forge g, int bone, int light, Vector3 at, float r) { DgOrb(g, bone, at, r, 1.05f, 9); g.Tube(bone, at + V(0, 0.2f * r, -0.5f * r), at + V(0, -1.05f * r, -0.55f * r), r * 0.62f, r * 0.48f, 7); foreach (float m in DgTwo) DgOrb(g, light, at + V(m * 0.42f * r, 0.02f * r, -0.86f * r), r * 0.25f, 1.1f, 6); }

        // ---- the beasts

        /// <summary>The tail goes on lashing without its dragon, and what is left of its fire comes out of the wrong end.</summary>
        [Shot("Firebreather's Tail")]
        private static void DgFireTailShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.35f; d.Size = 1.2f; d.Head = 0.10f; d.Ribbon = 0.35f; d.Light = 1.1f; d.Trails(Bit.Flame, 0xFF5A1C, 7, 0.16f, 0.45f, 0.4f, 0.8f).Trails(Bit.Droplet, 0xFF4A18, 8, 0.05f, 0.6f, 0.3f, 0.1f, 6); d.Hits(Bit.Scale, 0xC82430, 8, 0.12f, 0.9f, 2.8f, 2.4f, 8).Hits(Bit.Flame, 0xFF6A20, 4, 0.24f, 0.45f, 1.3f, 1.2f, 0).Hits(Bit.Droplet, 0xFF4A18, 6, 0.08f, 0.7f, 2.4f, 2, 8);
            d.Body = g =>
            {
                int scale = g.Mat(Stuff.Scale, 0xD02838, 1.1f, 0.1f, 0.5f), light = g.Mat(Stuff.Chitin, 0xF05A40, 1.05f), dark = g.Mat(Stuff.Chitin, 0x7A0A40, 1.05f), fire = g.Mat(Stuff.Glow, 0xFF7A20, 1, 0.9f), hot = g.Mat(Stuff.Glow, 0xFFD060, 1, 1.0f); Vector3 Way(float t) => V(0.15f * Sn(t * 6.8f + 0.4f) * (1 - 0.75f * t), -0.42f + 0.62f * t, 0.03f * Sn(t * 9));
                for (int i = 0; i < 9; i++) { float a = i / 9f, b = (i + 1.45f) / 9f; g.Loft(i % 3 == 1 ? light : scale, Curve(3, t => Way(Mathf.Lerp(a, Math.Min(1, b), t))), t => Dg2(1, 0.85f) * (0.082f - 0.052f * a) * (0.84f + 0.24f * t), Statue.Circle(8), Vector3.right, true, 180); if (i > 1) DgSpindle(g, dark, Way(a), Way(a) + V(0.10f * (1 - 0.4f * a), -0.05f, 0.03f), 0.020f, 4, 0.2f); }
                DgFlat(g, light, dark, t => V(-0.02f, 0.17f + 0.35f * t, 0), t => 0.135f * (t < 0.30f ? 0.15f + 2.8f * t : (float)Sure.Pow(1.003f - (t - 0.30f) / 0.70f, 0.9f)), t => 0.045f * (1.03f - t), 14); foreach (float m in DgTwo) DgSpindle(g, dark, V(-0.02f + m * 0.06f, 0.26f, 0), V(-0.02f + m * 0.20f, 0.12f, 0), 0.030f, 4, 0.2f);
                for (int i = 0; i < 7; i++) { float a = i * 2.4f; var o = Way(0); g.Tube(i % 2 == 0 ? fire : hot, Curve(6, t => o + V(Cs(a) * (0.05f - 0.02f * t) + 0.03f * Sn(t * 7 + i), -(0.13f + 0.09f * (i % 3)) * t, Sn(a) * (0.045f - 0.02f * t))), t => 0.036f * (1.03f - t) * (0.6f + 0.9f * Sn(Math.Min(1, t * 1.5f) * 2.3f)), 5); }
            };
        }

        /// <summary>The horn comes off and bores its way there, and the dark that lived in it streams after.</summary>
        [Shot("Shadowscale's Horn")]
        private static void DgShadowHornShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 2.4f; d.Size = 1.15f; d.Head = 0.08f; d.Ribbon = 0.5f; d.Light = 0.7f; d.Trails(Bit.Smoke, 0x3A1A5A, 11, 0.20f, 0.7f, 0.2f, 0.2f).Trails(Bit.Scale, 0x4A2A80, 3, 0.08f, 0.7f, 0.4f, 0.2f, 3); d.Hits(Bit.Scale, 0x5A3494, 7, 0.12f, 0.9f, 2.6f, 2.2f, 7).Hits(Bit.Smoke, 0x2A1044, 6, 0.38f, 0.9f, 1.3f, 0.7f, 0).Hits(Bit.Tooth, 0xD8A0EA, 4, 0.12f, 0.8f, 2.8f, 2.4f, 8);
            d.Body = g =>
            {
                int horn = g.Mat(Stuff.Bone, 0x9A60C4, 1.1f, 0.05f), ridge = g.Mat(Stuff.Bone, 0xE8B8F8, 1.15f, 0.15f), dark = g.Mat(Stuff.Chitin, 0x361A60, 1.05f), glow = g.Mat(Stuff.Glow, 0xC060FF, 1, 0.9f); Vector3 Way(float t) { float a = t * 1.6f * Tau, r = 0.085f * Sn(Math.Min(1, t * 1.6f) * 1.57f) * (1.1f - t); return V(Cs(a) * r, -0.36f + 0.88f * t, Sn(a) * r); } float R(float t) => 0.092f * (float)Sure.Pow(1.004f - t, 0.7f);
                g.Loft(horn, Curve(26, Way), t => Vector2.one * R(t), Statue.Circle8, Vector3.right, false, 160); g.Tube(ridge, Curve(34, t => { float a = 0.8f + t * 3.0f * Tau; return Way(t) + V(Cs(a), 0, Sn(a)) * R(t) * 0.98f; }), t => 0.022f * (1.1f - t) + 0.002f, 5); for (int k = 0; k < 2; k++) for (int i = 0; i < 6; i++) { float a = (i + 0.5f * k) * Tau / 6; var q = V(Cs(a), 0, Sn(a)); g.Loft(dark, new[] { V(0, -0.44f + 0.05f * k, 0) + q * 0.05f, V(0, -0.36f + 0.06f * k, 0) + q * 0.125f, V(0, -0.20f + 0.08f * k, 0) + q * 0.130f }, t => Dg2(0.055f, 0.016f) * (t < 0.8f ? 1 : 0.05f), Statue.Edge4, V(-Sn(a), 0, Cs(a)), true, 185); } DgOrb(g, glow, V(0, -0.42f, 0), 0.055f, 0.8f, 7);
            };
        }

        /// <summary>The ram's horn, thrown as he would throw his head: round and round, fur and snow coming off it.</summary>
        [Shot("A Yeti's Horn")]
        private static void DgYetiShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 2.6f; d.Size = 1.2f; d.Head = 0.06f; d.Ribbon = 0.5f; d.Light = 0.6f; d.Trails(Bit.Flake, 0xF0FAFF, 12, 0.08f, 0.8f, 0.5f, 0, 0.8f).Trails(Bit.Mist, 0xC8E8FF, 4, 0.18f, 0.5f, 0.2f, 0.1f); d.Hits(Bit.Snowball, 0xF4FAFF, 6, 0.12f, 0.9f, 2.4f, 2.4f, 8).Hits(Bit.Rock, 0x7A1024, 5, 0.12f, 0.9f, 2.6f, 2.4f, 8).Hits(Bit.Flake, 0xFFFFFF, 9, 0.10f, 0.9f, 1.7f, 1, 1.5f); d.Wave = 0.6f;
            d.Body = g =>
            {
                int horn = g.Mat(Stuff.Bone, 0xB01C34, 1.1f, 0.08f), dark = g.Mat(Stuff.Chitin, 0x3A0612, 1.05f), fur = g.Mat(Stuff.Fur, 0x2E74C8, 1.15f), pale = g.Mat(Stuff.Fur, 0x86E0F8, 1.15f); Vector3 Way(float t) { float a = -0.9f + t * 4.5f, r = 0.36f - 0.10f * t; return V(Cs(a) * r, Sn(a) * r, 0.03f * Sn(t * 3)); } g.Loft(horn, Curve(40, Way), t => Vector2.one * 0.125f * (float)Sure.Pow(1.004f - t, 0.75f) * (0.90f + 0.16f * DgSaw(t, 11)), Statue.Circle8, Vector3.forward, false, 165); g.Loft(dark, Curve(6, t => Way(0.88f + 0.12f * t)), t => Vector2.one * 0.135f * (float)Sure.Pow(1.004f - (0.88f + 0.12f * t), 0.75f), Statue.Circle6, Vector3.forward, true); var back = (Way(0) - Way(0.03f)).normalized; var o = Way(0);
                for (int i = 0; i < 15; i++) { float a = i * 2.4f; var x = Vector3.Cross(back, Vector3.forward); var q = x * Cs(a) + Vector3.forward * Sn(a); DgSpindle(g, i % 3 == 0 ? pale : fur, o + q * 0.09f - back * 0.03f, o + q * (0.15f + 0.02f * (i % 2)) + back * (0.10f + 0.03f * (i % 4)), 0.034f, 4, 0.4f); }
            };
        }

        /// <summary>What comes is the whole paw, opened: Lycaon's, for the moment it takes to land.</summary>
        [Shot("Claw of the Beast")]
        private static void DgLycaonShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.15f; d.Head = 0.05f; d.Ribbon = 0.35f; d.Light = 0.6f; d.Trails(Bit.Droplet, 0xA01018, 10, 0.05f, 0.6f, 0.3f, 0.2f, 6); d.Hits(Bit.Claw, 0xFFF4E4, 3, 0.34f, 0.4f, 0.8f, 0.4f, 0).Hits(Bit.Droplet, 0xA81018, 12, 0.08f, 0.7f, 2.8f, 2.2f, 8);
            d.Body = g =>
            {
                int claw = g.Mat(Stuff.Bone, 0xFFF6E6, 1.2f, 0.12f), root = g.Mat(Stuff.Bone, 0xB4A48C, 1), fur = g.Mat(Stuff.Fur, 0x5A4048, 1.15f), pad = g.Mat(Stuff.Leather, 0x2A2026, 1), blood = g.Mat(Stuff.Slime, 0xB81420, 1.05f, 0.15f); float[] fx = { -0.27f, -0.10f, 0.09f, 0.26f }, fy = { 0.00f, 0.09f, 0.08f, -0.02f };
                for (int i = 0; i < 4; i++) { float x = fx[i], y = fy[i]; g.Tube(fur, V(x * 0.45f, -0.20f, 0), V(x, y, 0.03f), 0.080f, 0.064f, 7); DgOrb(g, root, V(x, y + 0.02f, 0.02f), 0.052f, 1, 7); g.Loft(claw, Curve(9, t => V(x + 0.10f * t * (x < 0 ? 0.6f : 0.2f), y + 0.03f + 0.36f * t, 0.05f - 0.16f * t * t)), t => Dg2(0.038f, 0.048f) * (float)Sure.Pow(1.004f - t, 0.7f), Statue.Circle6, Vector3.right, false, 170); g.Tube(blood, Curve(6, t => V(x, y - 0.10f - 0.34f * t, 0.02f + 0.02f * Sn(t * 6 + i))), t => 0.016f * (1.03f - t), 4); }
                DgOrb(g, fur, V(0, -0.22f, 0.01f), 0.165f, 0.85f, 10); DgOrb(g, pad, V(0, -0.19f, -0.10f), 0.090f, 0.75f, 8); for (int i = 0; i < 11; i++) { float a = 3.6f + i * 0.21f; DgSpindle(g, fur, V(Cs(a) * 0.11f, -0.24f + Sn(a) * 0.08f, 0.02f), V(Cs(a) * 0.22f, -0.26f + Sn(a) * 0.23f, 0.02f * (i % 3 - 1)), 0.034f, 4, 0.3f); }
            };
        }

        /// <summary>Both fangs this time, closing; between them hangs the drop, and behind them the thread she let herself down by.</summary>
        [Shot("Poison Fang Dagger")]
        private static void DgPoisonFangShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.1f; d.Head = 0.12f; d.Ribbon = 0.4f; d.Trails(Bit.Droplet, 0x1ED060, 11, 0.06f, 0.6f, 0.3f, 0.1f, 5).Trails(Bit.Web, 0xE8F4EC, 2, 0.16f, 0.8f, 0.2f, 0, 0.3f); d.Hits(Bit.Droplet, 0x1ED060, 12, 0.09f, 0.7f, 2.6f, 2.2f, 7).Hits(Bit.Web, 0xF0F8F2, 3, 0.36f, 1.2f, 0.8f, 0.6f, 1).Hits(Bit.Tooth, 0xF0F8FA, 3, 0.12f, 0.8f, 2.4f, 2.4f, 8);
            d.Body = g =>
            {
                int fang = g.Mat(Stuff.Bone, 0xF2FFF6, 1.2f, 0.1f), green = g.Mat(Stuff.Slime, 0x1ED060, 1.1f, 0.5f), glow = g.Mat(Stuff.Glow, 0x60FF90, 1, 0.9f), shell = g.Mat(Stuff.Chitin, 0x2E6A34, 1.05f), dark = g.Mat(Stuff.Chitin, 0x14281A, 1);
                foreach (float m in DgTwo) { g.Tube(shell, Curve(6, t => V(m * (0.06f + 0.16f * Sn(t * 1.6f)), -0.34f + 0.30f * t, 0)), t => 0.085f * (0.85f + 0.3f * Sn(t * 3)), 8); for (int i = 0; i < 4; i++) DgSpindle(g, dark, V(m * 0.20f, -0.26f + 0.06f * i, 0), V(m * 0.36f, -0.30f + 0.07f * i, 0.03f * (i % 2)), 0.014f, 4, 0.2f); g.Loft(fang, Curve(14, t => DgBow(V(m * 0.215f, -0.06f, 0), V(m * 0.36f, 0.24f, 0), V(m * 0.035f, 0.46f, 0), t)), t => Dg2(0.050f, 0.062f) * (float)Sure.Pow(1.004f - t, 0.65f), Statue.Circle8, Vector3.forward, false, 170); g.Tube(green, Curve(10, t => DgBow(V(m * 0.215f, 0, -0.045f), V(m * 0.34f, 0.24f, -0.035f), V(m * 0.05f, 0.44f, -0.006f), t)), t => 0.013f, 5); }
                DgOrb(g, glow, V(0, 0.27f, 0), 0.050f, 1.4f, 8); g.Tube(green, V(0, -0.02f, 0), V(0, 0.22f, 0), 0.012f, 0.010f, 5); for (int i = 0; i < 6; i++) DgOrb(g, glow, V((i % 3 - 1) * 0.055f, -0.36f + 0.06f * (i / 3), -0.075f), 0.020f, 1, 6); DgOrb(g, shell, V(0, -0.38f, 0), 0.105f, 0.8f, 9);
            };
        }

        /// <summary>She sends her guard: one killer bee, tail first, as they are taught.</summary>
        [Shot("EH Queen's Stinger Dagger")]
        private static void DgStingerShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.25f; d.Size = 1.1f; d.Head = 0.08f; d.Ribbon = 0.45f; d.Light = 0.8f; d.Trails(Bit.Droplet, 0xFFB020, 6, 0.05f, 0.6f, 0.3f, 0.1f, 5).Trails(Bit.Glow, 0xFF6A20, 5, 0.06f, 0.3f, 0.2f, 0); d.Hits(Bit.Moth, 0x2A1A10, 5, 0.13f, 1.1f, 2, 1.8f, -0.3f).Hits(Bit.Droplet, 0xFFB020, 9, 0.09f, 0.8f, 2.2f, 2.2f, 8);
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x201A18, 1), gold = g.Mat(Stuff.Fur, 0xF4A81C, 1.15f), red = g.Mat(Stuff.Crystal, 0xE03A14, 1.05f, 0.3f), hot = g.Mat(Stuff.Glow, 0xFF7030, 1, 0.8f), wing = g.Mat(Stuff.Ghost, 0xFFC890, 1, 0.15f), eye = g.Mat(Stuff.Chitin, 0x8A1410, 1.1f); float[] y = { -0.10f, 0.00f, 0.09f, 0.17f }, r = { 0.155f, 0.150f, 0.118f, 0.074f };
                for (int i = 0; i < 4; i++) { float a = y[i], q = r[i]; g.Loft(i % 2 == 0 ? black : gold, Curve(4, t => V(0, a - 0.075f + 0.15f * t, 0)), t => Vector2.one * q * (0.74f + 0.30f * Sn(0.5f + t * 2.1f) - 0.14f * t * t), Statue.Circle(11), Vector3.right, false, 165); } g.Loft(red, Curve(6, t => V(0, 0.20f + 0.32f * t, 0)), t => Vector2.one * 0.046f * (1.003f - t), Statue.Circle6, Vector3.right, true, 185); for (int i = 0; i < 6; i++) { float a = i * 2.4f, h = 0.26f + 0.032f * i; DgSpindle(g, hot, V(0, h, 0), V(Cs(a) * 0.075f, h - 0.07f, Sn(a) * 0.075f), 0.010f, 4, 0.2f); }
                DgOrb(g, gold, V(0, -0.25f, 0), 0.115f, 1, 9); DgOrb(g, black, V(0, -0.38f, 0), 0.082f, 0.9f, 8); foreach (float m in DgTwo) { DgOrb(g, eye, V(m * 0.058f, -0.40f, -0.03f), 0.042f, 1.3f, 7); g.Tube(black, Curve(4, t => V(m * (0.03f + 0.09f * t), -0.43f - 0.07f * t, -0.03f - 0.05f * t * t)), t => 0.008f, 4); for (int k = 0; k < 2; k++) { float l = 0.40f - 0.12f * k; g.Sheet(wing, 3, 7, (u, v) => V(m * (0.06f + 0.46f * l * v) + m * (u - 0.5f) * 0.13f * Sn(0.3f + v * 2.6f), -0.16f - (0.86f - 0.10f * k) * l * v, 0.09f + 0.05f * v)); } for (int i = 0; i < 3; i++) g.Tube(black, new[] { V(m * 0.08f, -0.28f + 0.06f * i, -0.06f), V(m * 0.17f, -0.27f + 0.07f * i, -0.13f), V(m * 0.15f, -0.34f + 0.07f * i, -0.20f) }, t => 0.011f * (1.1f - 0.6f * t), 4, true); }
            };
        }

        /// <summary>A hole in the air with Feargus's claw round it: splinters of obsidian that go in and never arrive.</summary>
        [Shot("Dagger of the Terrible Talon")]
        private static void DgTalonShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 2.2f; d.Size = 1.05f; d.Head = 0.18f; d.Ribbon = 0.5f; d.Light = 0.9f; d.Trails(Bit.Smoke, 0x1A1034, 8, 0.18f, 0.6f, 0.2f, 0.1f).Trails(Bit.Crystal, 0x3A2A80, 4, 0.08f, 0.6f, 0.4f, 0.1f, 3); d.Hits(Bit.Crystal, 0x241A50, 11, 0.14f, 0.9f, 3.2f, 2.2f, 8).Hits(Bit.Smoke, 0x120A28, 5, 0.35f, 0.8f, 1.2f, 0.6f, 0); d.Wave = 0.5f;
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x181430, 1.05f), face = g.Mat(Stuff.Crystal, 0x3A24A0, 1, 0.12f), edge = g.Mat(Stuff.Glow, 0x5A10FF, 1, 0.8f), hole = g.Mat(Stuff.Chitin, 0x020104, 0.4f); for (int i = 0; i < 6; i++) { float a0 = i * Tau / 6; DgFlat(g, black, i % 2 == 0 ? edge : face, t => { float a = a0 + 1.75f * t, r = 0.13f + 0.36f * t; return V(Cs(a) * r, Sn(a) * r, 0.05f * Sn(t * 3)); }, t => 0.082f * Sn(0.55f + 2.55f * t), t => 0.040f * (1.05f - 0.9f * t), 12); } DgOrb(g, hole, Vector3.zero, 0.115f, 1, 11); g.Loft(edge, Curve(24, t => V(Cs(t * Tau) * 0.135f, Sn(t * Tau) * 0.135f, 0)), t => Vector2.one * 0.013f, Statue.Edge4, Vector3.forward, false);
                for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = 0.22f + 0.026f * i; DgSpindle(g, i % 2 == 0 ? face : black, V(Cs(a) * r, Sn(a) * r, 0.07f), V(Cs(a + 0.35f) * (r + 0.02f), Sn(a + 0.35f) * (r + 0.02f), 0.05f), 0.020f, 4); }
            };
        }

        /// <summary>A backbone, picked clean, that still knows how to swim. The skull stayed with the one who scratched the days.</summary>
        [Shot("Bone Dagger")]
        private static void DgBoneShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.5f; d.Size = 1.15f; d.Head = 0.05f; d.Ribbon = 0.3f; d.Light = 0.6f; d.Trails(Bit.Mist, 0xD8D0C0, 5, 0.14f, 0.5f, 0.2f, 0.1f); d.Hits(Bit.Bone, 0xF6E8DC, 7, 0.16f, 0.9f, 2.8f, 2.4f, 8).Hits(Bit.Splinter, 0xFFF4E8, 8, 0.06f, 0.5f, 3.6f, 1.6f, 5);
            d.Body = g =>
            {
                int bone = g.Mat(Stuff.Bone, 0xFFF0E4, 1.15f, 0.08f), old = g.Mat(Stuff.Bone, 0xC0B0A4, 1); Vector3 Way(float t) => V(0.05f * Sn(t * 5), -0.46f + 0.66f * t, 0.02f * Cs(t * 5)); for (int i = 0; i < 9; i++) { float t = i / 8f; var p = Way(t); float r = 0.030f + 0.024f * t; g.Loft(i % 2 == 0 ? bone : old, new[] { p - V(0, 0.032f, 0), p - V(0, 0.012f, 0), p + V(0, 0.012f, 0), p + V(0, 0.032f, 0) }, q => Vector2.one * r * (q < 0.1f || q > 0.9f ? 1.05f : 0.78f), Statue.Circle6, Vector3.right, true, 180); DgSpindle(g, old, p, p + V(0, -0.05f, 0.05f + 0.07f * t), 0.017f, 4, 0.3f); if (i > 1 && i < 8) foreach (float m in DgTwo) { float l = 0.10f + 0.16f * Sn((t - 0.1f) * 3.1f); g.Tube(bone, Curve(5, q => p + V(m * l * Sn(q * 1.5f), -0.13f * q * q - 0.02f * q, -0.03f - 0.06f * q * q)), q => 0.016f * (1.08f - 0.8f * q), 5); } }
                g.Loft(bone, Curve(8, t => V(0.05f * Sn(5) * (1 - t), 0.19f + 0.33f * t, 0)), t => Dg2(0.070f, 0.040f) * (t < 0.18f ? 0.6f + 2.2f * t : (float)Sure.Pow(1.003f - (t - 0.18f) / 0.82f, 0.85f)), Statue.Edge6, Vector3.right, true, 190);
            };
        }

        /// <summary>The angry rabbit the dagger summons: all teeth, ears flat, already in the air.</summary>
        [Shot("Dagger of the Hasteful Rabbit")]
        private static void DgRabbitShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Stand; d.Size = 1.1f; d.Head = 0.05f; d.Ribbon = 0.3f; d.Light = 0.7f; d.Trails(Bit.Snowball, 0xFFFFFF, 6, 0.05f, 0.5f, 0.4f, 0.3f, 3); d.Hits(Bit.Egg, 0xF01878, 3, 0.12f, 1, 2, 2.6f, 8).Hits(Bit.Egg, 0x20E8F0, 3, 0.12f, 1, 2, 2.6f, 8).Hits(Bit.Tooth, 0xFFFFFF, 3, 0.12f, 0.8f, 2.4f, 2, 8).Hits(Bit.Snowball, 0xFFFFFF, 8, 0.08f, 0.8f, 1.8f, 1.6f, 4);
            d.Body = g =>
            {
                int fur = g.Mat(Stuff.Fur, 0xE4DCF4, 1.05f), tooth = g.Mat(Stuff.Bone, 0xFFFFFF, 1.25f, 0.1f), pink = g.Mat(Stuff.Flesh, 0xF01878, 1.05f), eye = g.Mat(Stuff.Glow, 0xFF1060, 1, 1.0f), dark = g.Mat(Stuff.Leather, 0x4A0C28, 1); DgOrb(g, fur, V(0, 0.02f, 0.18f), 0.200f, 0.95f, 11); DgOrb(g, fur, V(0, 0.06f, -0.12f), 0.165f, 0.95f, 11); DgOrb(g, fur, V(0, 0.10f, 0.39f), 0.075f, 1, 8); foreach (float m in DgTwo)
                {
                    DgOrb(g, fur, V(m * 0.055f, 0.005f, -0.245f), 0.065f, 0.85f, 8); DgOrb(g, eye, V(m * 0.090f, 0.095f, -0.240f), 0.034f, 1, 7); g.Tube(dark, V(m * 0.150f, 0.165f, -0.215f), V(m * 0.045f, 0.110f, -0.275f), 0.018f, 0.012f, 4, true); g.Loft(tooth, new[] { V(m * 0.026f, -0.03f, -0.285f), V(m * 0.026f, -0.13f, -0.310f), V(m * 0.022f, -0.21f, -0.325f) }, t => Dg2(0.025f, 0.016f) * (t < 0.7f ? 1 : 0.35f), Statue.Square, Vector3.right, true, 185);
                    g.Loft(fur, Curve(7, t => V(m * (0.06f + 0.05f * t), 0.19f + 0.10f * Sn(t * 2.2f), -0.08f + 0.36f * t)), t => Dg2(0.050f, 0.026f) * (0.5f + 0.75f * Sn(t * 2.8f)), Statue.Circle6, Vector3.right, false); g.Loft(pink, Curve(5, t => V(m * (0.063f + 0.045f * t), 0.216f + 0.10f * Sn(t * 2.2f), -0.04f + 0.27f * t)), t => Dg2(0.026f, 0.018f) * Sn(0.3f + t * 2.6f), Statue.Circle6, Vector3.right, false); g.Tube(fur, V(m * 0.10f, -0.08f, -0.06f), V(m * 0.13f, -0.10f, -0.36f), 0.052f, 0.040f, 7); g.Tube(fur, V(m * 0.12f, -0.08f, 0.22f), V(m * 0.14f, -0.15f, 0.48f), 0.070f, 0.042f, 7);
                }
                DgOrb(g, pink, V(0, 0.045f, -0.300f), 0.024f, 0.8f, 6);
            };
        }

        /// <summary>The rest of the hand, reaching for what the finger pointed at. Everything it closes on is cold afterwards.</summary>
        [Shot("Frost Lich's Finger")]
        private static void DgFingerShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.2f; d.Size = 1.15f; d.Head = 0.14f; d.Ribbon = 0.45f; d.Trails(Bit.Flake, 0xE8FAFF, 10, 0.08f, 0.8f, 0.4f, 0, 0.8f).Trails(Bit.Mist, 0x8CD8F0, 5, 0.18f, 0.6f, 0.2f, 0.1f); d.Hits(Bit.Bone, 0xE4F4F4, 5, 0.13f, 0.9f, 2.4f, 2.4f, 8).Hits(Bit.Crystal, 0x8CE4F4, 8, 0.12f, 0.9f, 2.8f, 2.2f, 7).Hits(Bit.Flake, 0xFFFFFF, 7, 0.10f, 0.9f, 1.6f, 1, 1.5f);
            d.Body = g =>
            {
                int bone = g.Mat(Stuff.Bone, 0xE0F6F8, 1.15f, 0.1f), ice = g.Mat(Stuff.Crystal, 0x7CDCF4, 1.05f, 0.35f), deep = g.Mat(Stuff.Glow, 0x30A8D8, 1, 0.8f); float[] x = { -0.27f, -0.125f, 0.0f, 0.12f, 0.23f }, y = { -0.04f, 0.27f, 0.34f, 0.29f, 0.20f }; for (int i = 0; i < 5; i++) { var a = V(x[i] * 0.42f, -0.16f, 0); var c = V(x[i], y[i], -0.10f); var b = V(x[i] * 0.85f, Mathf.Lerp(-0.16f, y[i], 0.52f), 0.045f); g.Tube(bone, new[] { a, Vector3.Lerp(a, b, 0.5f), b }, t => 0.024f * (1.25f - 0.5f * Sn(t * 3.1f)), 6); DgOrb(g, bone, b, 0.034f, 1, 6); var e = Vector3.Lerp(b, c, 0.55f); g.Tube(bone, new[] { b, e }, t => 0.021f, 6); DgOrb(g, bone, e, 0.028f, 1, 6); g.Loft(ice, new[] { e, Vector3.Lerp(e, c, 0.4f), c + V(0, 0.09f, -0.03f) }, t => Vector2.one * (t < 0.2f ? 0.024f : t < 0.8f ? 0.028f : 0.001f), Statue.Circle(5), Vector3.right, true, 185); }
                g.Loft(bone, Curve(4, t => V(0, -0.30f + 0.17f * t, 0)), t => Dg2(0.075f + 0.055f * t, 0.040f), Statue.Edge6, Vector3.right, true, 180); foreach (float m in DgTwo) g.Tube(bone, V(m * 0.030f, -0.28f, 0), V(m * 0.045f, -0.50f, 0), 0.024f, 0.030f, 6); g.Ring(deep, V(0, -0.36f, 0), Vector3.up, 0.080f, 0.014f); for (int i = 0; i < 7; i++) { float a = i * 2.4f; DgSpindle(g, ice, V(Cs(a) * 0.06f, -0.22f, Sn(a) * 0.03f), V(Cs(a) * 0.17f, -0.32f - 0.02f * (i % 3), Sn(a) * 0.13f), 0.022f, 4); }
            };
        }

        // ---- the sets

        /// <summary>Acidified Assassin: a tooth, pulled, dropped in the jar, and thrown before it was quite gone.</summary>
        [Shot("2AssassinST0")]
        private static void DgToxinShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Tumble; d.Spin = 0.9f; d.Size = 1.1f; d.Head = 0.12f; d.Ribbon = 0.5f; d.Trails(Bit.Bubble, 0xD0F020, 10, 0.08f, 0.7f, 0.3f, 0.7f).Trails(Bit.Droplet, 0xB8E020, 7, 0.06f, 0.6f, 0.3f, 0.1f, 6); d.Hits(Bit.Droplet, 0xC8F020, 13, 0.10f, 0.7f, 2.6f, 2.4f, 8).Hits(Bit.Bubble, 0xE8FF80, 6, 0.13f, 1, 0.9f, 1.1f, 0).Hits(Bit.Tooth, 0xF4F8D8, 3, 0.13f, 0.8f, 2.4f, 2.4f, 8);
            d.Body = g =>
            {
                int tooth = g.Mat(Stuff.Bone, 0xD8DC9C, 1.05f), acid = g.Mat(Stuff.Slime, 0x94C808, 1.05f, 0.25f), hot = g.Mat(Stuff.Glow, 0xE8FF50, 1, 0.8f), pit = g.Mat(Stuff.Chitin, 0x4A6A10, 1); foreach (float m in DgTwo) foreach (float q in DgTwo) { DgOrb(g, tooth, V(m * 0.085f, 0.17f, q * 0.080f), 0.105f, 0.85f, 8); g.Loft(tooth, Curve(6, t => V(m * (0.085f + 0.05f * Sn(t * 2.5f)), 0.12f - 0.52f * t - 0.03f * (m * q), q * (0.075f + 0.02f * t))), t => Vector2.one * 0.082f * (float)Sure.Pow(1.004f - t, 0.6f), Statue.Circle6, Vector3.right, false, 165); }
                g.Loft(acid, Curve(8, t => V(0, 0.30f - 0.26f * t, 0)), t => Vector2.one * 0.205f * (t < 0.12f ? 0.55f + 3.5f * t : 1.02f - 0.22f * t), Ring(12, a => 1 + 0.10f * Sn(a * 5)), Vector3.right, false, 150); for (int i = 0; i < 6; i++) { float a = i * Tau / 6 + 0.3f, l = 0.16f + 0.10f * (i % 3); g.Tube(acid, Curve(6, t => V(Cs(a) * 0.180f, 0.10f - l * t, Sn(a) * 0.180f)), t => 0.034f * (t < 0.7f ? 1 - 0.6f * t : 0.58f + 1.4f * (t - 0.7f)) * (t > 0.96f ? 0.3f : 1), 6); } for (int i = 0; i < 6; i++) { float a = i * 2.4f; DgOrb(g, i % 2 == 0 ? hot : acid, V(Cs(a) * (0.20f + 0.03f * (i % 3)), 0.24f + 0.055f * i % 0.2f, Sn(a) * 0.22f), 0.034f + 0.012f * (i % 3), 1, 7); } foreach (float m in DgTwo) DgOrb(g, pit, V(m * 0.05f, 0.302f, 0.03f * m), 0.036f, 0.4f, 6);
            };
        }

        /// <summary>Vampire Rogue: it leaves the hand whole, turning on its own two faces, reaping whatever is on either side.</summary>
        [Shot("2RogueST0")]
        private static void DgSoulScytheShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 2.4f; d.Size = 1.2f; d.Head = 0.06f; d.Ribbon = 0.5f; d.Light = 0.8f; d.Trails(Bit.Droplet, 0xA00C14, 9, 0.05f, 0.6f, 0.3f, 0.1f, 6).Trails(Bit.Smoke, 0x14162C, 5, 0.16f, 0.6f, 0.2f, 0.1f); d.Hits(Bit.Bat, 0x1A1424, 4, 0.20f, 1.1f, 2.2f, 2.2f, -0.5f).Hits(Bit.Droplet, 0xA80C14, 11, 0.09f, 0.7f, 2.6f, 2.2f, 8);
            d.Body = g =>
            {
                int navy = g.Mat(Stuff.Chitin, 0x20264C, 1.05f), white = g.Mat(Stuff.Steel, 0xF4F4FA, 1.2f), pale = g.Mat(Stuff.Bone, 0xE8E0D8, 1.15f, 0.05f), red = g.Mat(Stuff.Crystal, 0xC01018, 1.05f, 0.3f), eye = g.Mat(Stuff.Glow, 0xFF2A20, 1, 1.0f); g.Tube(navy, V(0, -0.34f, 0), V(0, 0.34f, 0), 0.026f, 0.026f, 6, true); foreach (float m in DgTwo) { DgFlat(g, m > 0 ? red : pale, white, t => { float a = 1.75f - 2.55f * t; return V(m * (0.045f + 0.36f * Cs(a)), m * (0.36f * Sn(a) - 0.01f), 0); }, t => 0.070f * Sn(0.85f + 2.26f * t), t => 0.026f * (1.05f - 0.8f * t), 18); DgOrb(g, navy, V(0, m * 0.34f, 0), 0.046f, 1, 7); DgTurned(g, navy, 6, true, 1, Dg2(m * 0.18f - 0.015f, 0.026f), Dg2(m * 0.18f, 0.042f), Dg2(m * 0.18f + 0.015f, 0.026f)); } DgOrb(g, pale, Vector3.zero, 0.095f, 1, 10); foreach (float z in DgTwo) { foreach (float m in DgTwo) DgOrb(g, eye, V(m * 0.040f, 0.010f, z * 0.078f), 0.025f, 1.1f, 6); g.Tube(pale, V(0, -0.05f, z * 0.05f), V(0, -0.12f, z * 0.05f), 0.055f, 0.042f, 6); }
            };
        }

        /// <summary>Flesh Collector: one of them lets go of the hilt. It has a mouth at the front and nothing else that matters.</summary>
        [Shot("AssassinST0")]
        private static void DgParasiteShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.6f; d.Size = 1.1f; d.Head = 0.05f; d.Ribbon = 0.3f; d.Light = 0.6f; d.Trails(Bit.Droplet, 0xB05048, 9, 0.06f, 0.6f, 0.3f, 0.1f, 6); d.Hits(Bit.Droplet, 0xA83C30, 12, 0.09f, 0.7f, 2.4f, 2.2f, 8).Hits(Bit.Tooth, 0xF4E6D8, 6, 0.09f, 0.8f, 2.6f, 2.4f, 8);
            d.Body = g =>
            {
                int skin = g.Mat(Stuff.Flesh, 0xC89490, 1.1f, 0.05f), pale = g.Mat(Stuff.Flesh, 0xF4D0CC, 1.15f, 0.05f), maw = g.Mat(Stuff.Flesh, 0x7A1418, 1), tooth = g.Mat(Stuff.Bone, 0xFFF4E8, 1.2f, 0.1f), eye = g.Mat(Stuff.Glow, 0xE04020, 1, 0.9f); Vector3 Way(float t) => V(0.13f * Sn(t * 7.2f) * (1.05f - t), -0.50f + 0.76f * t, 0.05f * Cs(t * 7) * (1 - t)); g.Loft(skin, Curve(34, Way), t => Vector2.one * (0.012f + 0.112f * (float)Sure.Pow(t, 0.7f)) * (1 + 0.10f * Sn(t * 88)), Statue.Circle(10), Vector3.right, false, 155);
                g.Loft(pale, Curve(5, t => V(0, 0.22f + 0.13f * t, 0)), t => Vector2.one * (0.115f + 0.045f * Sn(t * 2.6f)), Statue.Circle(12), Vector3.right, false, 165); g.Loft(maw, new[] { V(0, 0.33f, 0), V(0, 0.352f, 0) }, t => Vector2.one * 0.112f, Statue.Circle(12), Vector3.right, false); for (int k = 0; k < 2; k++) for (int i = 0; i < 10; i++) { float a = (i + 0.5f * k) * Tau / 10, r = 0.130f - 0.045f * k; DgSpindle(g, tooth, V(Cs(a) * r, 0.335f, Sn(a) * r), V(Cs(a) * r * 0.55f, 0.455f - 0.03f * k, Sn(a) * r * 0.55f), 0.022f - 0.005f * k, 4, 0.2f); } for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.4f; DgOrb(g, eye, V(Cs(a) * 0.135f, 0.215f, Sn(a) * 0.135f), 0.026f + 0.010f * (i % 2), 1, 6); } foreach (float m in DgTwo) g.Tube(pale, Curve(6, t => V(m * (0.12f + 0.16f * Sn(t * 1.8f)), 0.18f - 0.22f * t, 0.04f * Sn(t * 4))), t => 0.020f * (1.1f - 0.8f * t), 5);
            };
        }

        /// <summary>Alien gear: the charge out of the clamp. A canister, and the acid that broke out of it and froze on the way.</summary>
        [Shot("Corrosion Cutter")]
        private static void DgCorrosionShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 1.4f; d.Size = 1.1f; d.Head = 0.14f; d.Ribbon = 0.5f; d.Trails(Bit.Droplet, 0x7CF040, 11, 0.06f, 0.6f, 0.3f, 0.1f, 5).Trails(Bit.Mist, 0xC8FFD8, 4, 0.14f, 0.5f, 0.2f, 0.2f); d.Hits(Bit.Crystal, 0x58D840, 9, 0.12f, 0.9f, 3, 2.2f, 7).Hits(Bit.Scrap, 0x6A7094, 5, 0.11f, 0.8f, 2.8f, 2.2f, 8).Hits(Bit.Droplet, 0x9CFF50, 7, 0.08f, 0.7f, 2.2f, 2, 8);
            d.Body = g =>
            {
                int slate = g.Mat(Stuff.Steel, 0x6A7094, 0.95f), dark = g.Mat(Stuff.Chitin, 0x2E3350, 1.05f), green = g.Mat(Stuff.Crystal, 0x34B83C, 1.05f, 0.25f), lime = g.Mat(Stuff.Crystal, 0xA8FF60, 1.1f, 0.5f), lamp = g.Mat(Stuff.Glow, 0xB8FF70, 1, 1.0f); DgTurned(g, slate, 8, true, 1, Dg2(-0.44f, 0.060f), Dg2(-0.40f, 0.100f), Dg2(-0.16f, 0.105f), Dg2(-0.11f, 0.085f)); foreach (float y in new[] { -0.37f, -0.20f }) DgTurned(g, dark, 8, true, 1, Dg2(y - 0.018f, 0.108f), Dg2(y, 0.120f), Dg2(y + 0.018f, 0.108f)); g.Loft(lamp, new[] { V(0, -0.315f, 0), V(0, -0.255f, 0) }, t => Vector2.one * 0.110f, Statue.Circle8, Vector3.right, true); for (int i = 0; i < 4; i++) { float a = i * Tau / 4; var q = V(Cs(a), 0, Sn(a)); g.Loft(slate, new[] { q * 0.08f + V(0, -0.30f, 0), q * 0.19f + V(0, -0.44f, 0), q * 0.17f + V(0, -0.52f, 0) }, t => Dg2(0.014f, 0.060f * (1.05f - 0.6f * t)), Statue.Edge4, Vector3.Cross(q, Vector3.up), true, 185); }
                DgSpindle(g, green, V(0, -0.14f, 0), V(0, 0.52f, 0), 0.105f, 6, 0.30f); for (int i = 0; i < 8; i++) { float a = i * 2.4f, l = 0.34f - 0.022f * i; var q = V(Cs(a), 0, Sn(a)); DgSpindle(g, i % 2 == 0 ? lime : green, q * 0.05f + V(0, -0.12f + 0.02f * i, 0), q * (0.15f + 0.015f * (i % 3)) + V(0, -0.10f + l, 0), 0.036f, 5, 0.35f); } for (int i = 0; i < 4; i++) DgOrb(g, lime, V(0.16f * Cs(i * 1.9f), 0.16f + 0.07f * i, 0.16f * Sn(i * 1.9f)), 0.017f, 1, 5);
            };
        }

        /// <summary>Alien gear: both of them go, of course. They circle each other all the way and neither looks where it is flying.</summary>
        [Shot("Dueling Daggers")]
        private static void DgDuelShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 1.8f; d.Size = 1.1f; d.Head = 0.12f; d.Ribbon = 0.45f; d.Trails(Bit.Spark, 0x90F0FF, 14, 0.05f, 0.25f, 1.6f, 0.2f); d.Hits(Bit.Spark, 0xB0F8FF, 18, 0.06f, 0.35f, 5.4f, 1.6f, 3).Hits(Bit.Scrap, 0x4AA6F4, 5, 0.11f, 0.8f, 2.8f, 2.2f, 8);
            d.Body = g =>
            {
                int[] body = { g.Mat(Stuff.Chitin, 0x2A72C8, 1.1f), g.Mat(Stuff.Chitin, 0x66BCFF, 1.1f) }; int edge = g.Mat(Stuff.Steel, 0xE8FFFF, 1.3f), white = g.Mat(Stuff.Steel, 0xD0F0F0, 1), grip = g.Mat(Stuff.Leather, 0x1E3E68, 1), eye = g.Mat(Stuff.Glow, 0xE0FFFF, 1, 1.0f), pupil = g.Mat(Stuff.Chitin, 0x04101C), arc = g.Mat(Stuff.Glow, 0x70E8FF, 1, 1.1f);
                for (int k = 0; k < 2; k++) { float m = k == 0 ? 1 : -1, y0 = k == 0 ? 0 : -0.10f; Vector3 At(float x, float y, float z) => V(m * (0.155f + x), y + y0, m * z); DgFlat(g, body[k], edge, t => At(-0.10f * t * t + 0.03f * Sn(t * 3), 0.02f + 0.46f * t, 0), t => 0.056f * (float)Sure.Pow(1.003f - t, 0.6f) + 0.018f * DgDip(t, 0.3f, 0.06f), t => 0.022f * (1.03f - 0.8f * t), 14); g.Tube(white, new[] { At(-0.11f, 0.03f, 0), At(0, 0, 0), At(0.11f, 0.05f, 0) }, t => 0.024f * (0.5f + 0.7f * Sn(t * 3.1f)), 5, true); g.Tube(grip, At(0, 0, 0), At(0.02f, -0.20f, 0), 0.024f, 0.022f, 6, true); DgOrb(g, arc, At(0.02f, -0.225f, 0), 0.028f, 1, 6); DgOrb(g, eye, At(-0.012f, 0.005f, 0), 0.044f, 1, 8); DgOrb(g, pupil, At(-0.045f, 0.005f, 0), 0.020f, 1.5f, 6); }
                for (int i = 0; i < 3; i++) { float y = 0.08f + 0.11f * i; g.Tube(arc, new[] { V(-0.12f + 0.02f * i, y - 0.05f, 0), V(-0.04f, y + 0.02f, 0.02f), V(0.03f, y - 0.03f, -0.02f), V(0.12f - 0.02f * i, y + 0.02f, 0) }, t => 0.007f, 4, true); }
            };
        }

        /// <summary>Scarecrow Trickster: one candy corn, hard as a wedge, still in its husk. The crow that wanted it lost some feathers.</summary>
        [Shot("HTricksterST0")]
        private static void DgMaizeShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 1.1f; d.Size = 1.05f; d.Head = 0.05f; d.Ribbon = 0.3f; d.Light = 0.7f; d.Trails(Bit.Feather, 0x181820, 4, 0.14f, 1, 0.5f, 0.2f, 0.8f).Trails(Bit.Candy, 0xFFC820, 3, 0.07f, 0.7f, 0.4f, 0.3f, 4); d.Hits(Bit.Feather, 0x181820, 6, 0.18f, 1.3f, 1.8f, 1.6f, 1.6f).Hits(Bit.Candy, 0xF0780C, 6, 0.11f, 1, 2.2f, 2.6f, 8).Hits(Bit.Leaf, 0xA89A50, 4, 0.14f, 1, 1.8f, 1.6f, 2.4f);
            d.Body = g =>
            {
                int[] c = { g.Mat(Stuff.Slime, 0xFFD028, 1.05f, 0.1f), g.Mat(Stuff.Slime, 0xF87A0C, 1.05f, 0.12f), g.Mat(Stuff.Slime, 0xFFFFF4, 1.1f, 0.12f) }; int husk = g.Mat(Stuff.Leaf, 0xA8984C, 1.15f), dry = g.Mat(Stuff.Leaf, 0x7E6438, 1.1f); var o = new[] { Dg2(1, 0.35f), Dg2(0.8f, 0.8f), Dg2(-0.8f, 0.8f), Dg2(-1, 0.35f), Dg2(-1, -0.35f), Dg2(-0.8f, -0.8f), Dg2(0.8f, -0.8f), Dg2(1, -0.35f) }; float[] y = { -0.24f, 0.00f, 0.24f, 0.48f }; float R(float h) => 0.235f * (0.48f - h) / 0.72f + 0.002f; for (int i = 0; i < 3; i++) { float a = y[i], b = y[i + 1]; g.Loft(c[i], new[] { V(0, a, 0), V(0, a + 0.02f, 0), V(0, b - 0.02f, 0), V(0, b, 0) }, t => Dg2(1, 0.72f) * (t < 0.1f ? R(a) * 0.93f : t < 0.5f ? R(a + 0.02f) : t < 0.9f ? R(b - 0.02f) : R(b) * 0.93f), o, Vector3.right, false, 160); }
                for (int k = 0; k < 2; k++) for (int i = 0; i < 6; i++) { float a = (i + 0.5f * k) * Tau / 6; var q = V(Cs(a), 0, Sn(a) * 0.8f); var x = V(-Sn(a), 0, Cs(a)); g.Sheet(k == 0 ? husk : dry, 2, 6, (u, v) => q * (0.05f + (0.20f + 0.05f * k) * Sn(v * 1.9f)) + V(0, -0.40f + (0.26f - 0.24f * k) * v - 0.16f * k * v * v, 0) + x * ((u - 0.5f) * 0.17f * Sn(0.4f + v * 2.7f))); } g.Tube(dry, V(0, -0.36f, 0), V(0.02f, -0.50f, 0), 0.050f, 0.034f, 6, true);
            };
        }

        /// <summary>Skuld's own: the shriek itself. A mouth, what it says, and the rings it says it in.</summary>
        [Shot("RogueST0")]
        private static void DgEtheriteShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Stand; d.Size = 1.15f; d.Head = 0.22f; d.Ribbon = 0.45f; d.Light = 1.1f; d.Trails(Bit.Mist, 0x80FF60, 11, 0.18f, 0.7f, 0.2f, 0.3f); d.Circles(Bit.Ring, 0xA0FF80, 1, 0, 1.2f, 0.55f); d.Hits(Bit.Mist, 0x80FF60, 8, 0.34f, 1, 1.2f, 0.9f, 0).Hits(Bit.Skull, 0xA8FF90, 2, 0.18f, 0.9f, 0.9f, 1.8f, -0.6f); d.Wave = 1.1f;
            d.Body = g =>
            {
                int ghost = g.Mat(Stuff.Ghost, 0x70F050, 1.05f, 0.5f), pale = g.Mat(Stuff.Glow, 0xD8FFC8, 0.95f, 0.6f), dark = g.Mat(Stuff.Chitin, 0x081A08, 0.8f), sound = g.Mat(Stuff.Glow, 0x90FF70, 0.95f, 0.8f); g.Loft(ghost, Curve(10, t => V(0, -0.26f + 0.58f * t, 0.02f)), t => Dg2(0.205f, 0.165f) * (0.55f + 0.55f * Sn(0.35f + t * 2.3f)) * (t > 0.95f ? 0.6f : 1), Statue.Circle(12), Vector3.right, false, 150); g.Loft(dark, new[] { V(0, -0.07f, -0.12f), V(0, -0.07f, -0.185f) }, t => Dg2(0.082f, 0.125f), Statue.Circle(12), Vector3.right, false); foreach (float m in DgTwo) { g.Loft(dark, new[] { V(m * 0.085f, 0.150f, -0.12f), V(m * 0.085f, 0.150f, -0.180f) }, t => Dg2(0.040f, 0.058f), Statue.Circle8, V(1, m * 0.4f, 0).normalized, false); DgOrb(g, pale, V(m * 0.080f, 0.140f, -0.185f), 0.014f, 1, 5); }
                g.Loft(pale, Curve(22, t => V(Cs(t * Tau) * 0.088f, -0.07f + Sn(t * Tau) * 0.132f, -0.186f)), t => Vector2.one * 0.010f, Statue.Edge4, Vector3.forward, false); for (int k = 0; k < 2; k++) { float r = 0.21f + 0.13f * k; g.Loft(sound, Curve(30, t => V(Cs(t * Tau) * r, -0.05f + Sn(t * Tau) * r * 1.1f, -0.28f - 0.10f * k)), t => Vector2.one * (0.013f - 0.004f * k) * (0.5f + 0.5f * Math.Abs(Sn(t * 9.4f))), Statue.Edge4, Vector3.forward, false); } for (int i = 0; i < 9; i++) { float a = i * 2.4f; g.Tube(ghost, Curve(7, t => V(Cs(a) * (0.12f + 0.04f * t) + 0.03f * Sn(t * 6 + i), 0.05f + Sn(a) * 0.16f - 0.05f * t, 0.10f + (0.22f + 0.03f * (i % 4)) * t)), t => 0.050f * (1.03f - t), 5); }
            };
        }

        /// <summary>The older one: only its point comes, which had gone ahead long ago. It has been on its way ever since.</summary>
        [Shot("Legacy Etherite Dagger")]
        private static void DgEtheriteOldShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.4f; d.Size = 1.15f; d.Head = 0.20f; d.Ribbon = 0.6f; d.Trails(Bit.Mist, 0x70F050, 9, 0.16f, 0.8f, 0.2f, 0.2f).Trails(Bit.Scrap, 0x8C7A66, 3, 0.06f, 0.7f, 0.4f, 0.1f, 4); d.Hits(Bit.Scrap, 0x8C7A66, 7, 0.10f, 0.8f, 2.8f, 2.2f, 8).Hits(Bit.Mist, 0x70F050, 6, 0.30f, 0.9f, 1, 0.8f, 0).Hits(Bit.Coin, 0xC89020, 2, 0.10f, 0.9f, 1.8f, 2.4f, 8);
            d.Body = g =>
            {
                int ghost = g.Mat(Stuff.Ghost, 0x40D828, 1.05f, 0.4f), edge = g.Mat(Stuff.Glow, 0x90FF70, 0.9f, 0.45f), metal = g.Mat(Stuff.Chitin, 0x9A8670, 1.05f), rust = g.Mat(Stuff.Stone, 0x5A4632, 1.1f); Vector3 Way(float t) => V(0.12f - 0.24f * t * t + 0.05f * t, -0.16f + 0.68f * t, 0); DgFlat(g, ghost, edge, Way, t => 0.125f * (float)Sure.Pow(1.003f - t, 0.55f), t => 0.034f * (1.03f - 0.8f * t), 18); for (int i = 0; i < 7; i++) { float x = 0.12f + (i - 3) * 0.036f; DgSpindle(g, i % 2 == 0 ? metal : rust, V(x + 0.02f * Sn(i * 2), -0.32f - 0.05f * (i * 3 % 4) / 3f, 0.012f * (i % 3 - 1)), V(x, -0.12f + 0.07f * (i * 5 % 4) / 3f, 0), 0.032f, 4, 0.6f); } for (int i = 0; i < 6; i++) { float a = i * 1.3f; g.Tube(ghost, Curve(8, t => V(0.12f + 0.09f * Cs(a) * (1 - 0.4f * t) + 0.04f * Sn(t * 7 + i), -0.26f - (0.20f + 0.03f * (i % 3)) * t, 0.06f * Sn(a) + 0.03f * Sn(t * 6))), t => 0.026f * (1.03f - t), 5); } for (int i = 0; i < 5; i++) DgSpindle(g, metal, V(0.13f * Sn(i * 2.1f) + 0.08f, 0.02f + 0.08f * i, 0.07f * Cs(i * 2.7f)), V(0.13f * Sn(i * 2.1f) + 0.09f, 0.07f + 0.08f * i, 0.07f * Cs(i * 2.7f)), 0.014f, 4);
            };
        }

        /// <summary>Lost Golem: the fist, or most of it. The light that held it together is doing its best.</summary>
        [Shot("TricksterST0")]
        private static void DgGolemShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.3f; d.Size = 1.1f; d.Head = 0.08f; d.Ribbon = 0.35f; d.Light = 0.9f; d.Trails(Bit.Rock, 0xB04818, 5, 0.07f, 0.7f, 0.5f, 0.3f, 6).Trails(Bit.Ember, 0xFFB030, 7, 0.05f, 0.5f, 0.3f, 0.3f); d.Circles(Bit.Rock, 0xE08020, 3, 0.52f, 0.9f, 0.09f); d.Hits(Bit.Rock, 0xD8641C, 10, 0.14f, 0.9f, 2.8f, 2.8f, 9).Hits(Bit.Mist, 0xD8A060, 5, 0.3f, 0.8f, 1, 0.5f, 0); d.Wave = 1;
            d.Body = g =>
            {
                int red = g.Mat(Stuff.Stone, 0xA83418, 1.2f), orange = g.Mat(Stuff.Stone, 0xE8781C, 1.25f), gold = g.Mat(Stuff.Stone, 0xFFC038, 1.3f), heart = g.Mat(Stuff.Glow, 0xFFB030, 1, 1.0f), rope = g.Mat(Stuff.Leather, 0xB89464, 1.1f); DgOrb(g, heart, V(0, 0.02f, 0), 0.145f, 1, 8); for (int i = 0; i < 4; i++) { float x = -0.165f + 0.11f * i; DgRock(g, i % 2 == 0 ? orange : gold, V(x, 0.05f, 0.09f), V(x, 0.28f + 0.02f * (i % 2), 0.05f), 0.056f, 0.066f, 5 + i, 0.9f); DgRock(g, orange, V(x, 0.29f, 0.04f), V(x, 0.24f, -0.15f), 0.056f, 0.060f, 11 + i, 0.85f); } DgRock(g, red, V(0.22f, -0.06f, -0.02f), V(0.05f, 0.12f, -0.19f), 0.058f, 0.066f, 21, 0.7f); DgRock(g, red, V(0, -0.20f, 0.02f), V(0, 0.09f, 0.02f), 0.190f, 0.125f, 24, 0.95f); DgRock(g, orange, V(0.01f, -0.44f, 0), V(0, -0.21f, 0), 0.105f, 0.100f, 31, 1); foreach (float y in new[] { -0.215f, -0.185f }) g.Ring(rope, V(0, y, 0.005f), Vector3.up, 0.128f, 0.018f); for (int i = 0; i < 4; i++) DgRock(g, i % 2 == 0 ? red : orange, V(0.10f * Sn(i * 2.3f), -0.50f - 0.03f * i, 0.09f * Cs(i * 2.3f)), V(0.12f * Sn(i * 2.3f), -0.44f - 0.03f * i, 0.10f * Cs(i * 2.3f)), 0.030f, 0.034f, 40 + i, 0.8f);
            };
        }

        /// <summary>The Mistake: the mango, thrown. It has woken up. It is not grateful.</summary>
        [Shot("Mister Mango")]
        private static void DgMangoShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Tumble; d.Spin = 0.8f; d.Size = 1.1f; d.Head = 0.04f; d.Ribbon = 0.45f; d.Light = 0.6f; d.Trails(Bit.Droplet, 0xFFB428, 7, 0.06f, 0.6f, 0.3f, 0.1f, 6).Trails(Bit.Leaf, 0x2E8A2C, 2, 0.12f, 0.9f, 0.4f, 0.2f, 1.2f); d.Hits(Bit.Droplet, 0xFFB428, 15, 0.11f, 0.8f, 2.8f, 2.6f, 8).Hits(Bit.Leaf, 0x2E9A30, 4, 0.16f, 1.1f, 1.8f, 1.8f, 2.4f).Hits(Bit.Eye, 0xFF3010, 1, 0.14f, 1.1f, 1.4f, 2.8f, 7);
            d.Body = g =>
            {
                int green = g.Mat(Stuff.Slime, 0x18B030, 1.05f, 0.08f), gold = g.Mat(Stuff.Slime, 0xE8C020, 1.05f, 0.08f), red = g.Mat(Stuff.Slime, 0xC03018, 1, 0.05f), eye = g.Mat(Stuff.Eye, 0xFFF8D8), iris = g.Mat(Stuff.Glow, 0xFF3010, 1, 1.1f), black = g.Mat(Stuff.Chitin, 0x080404), leaf = g.Mat(Stuff.Leaf, 0x38A034, 1.15f), twig = g.Mat(Stuff.Wood, 0x5A3418, 1.1f), stone = g.Mat(Stuff.Bone, 0xFFF0C8, 1.25f); g.Loft(green, Curve(10, t => V(0.05f * Sn(t * 3), -0.30f + 0.58f * t, 0)), t => Dg2(0.225f, 0.195f) * Bead(0.06f + 0.90f * t) * (1.08f - 0.16f * t), Statue.Circle(12), Vector3.right, false, 150); DgOrb(g, gold, V(0.09f, 0.12f, 0.06f), 0.150f, 1.05f, 10); DgOrb(g, red, V(-0.08f, -0.17f, 0.07f), 0.150f, 0.9f, 9); DgOrb(g, green, V(-0.13f, 0.08f, 0.03f), 0.110f, 1, 8);
                DgOrb(g, eye, V(0.03f, 0.03f, -0.165f), 0.085f, 1, 10); DgOrb(g, iris, V(0.03f, 0.035f, -0.222f), 0.045f, 1, 8); DgOrb(g, black, V(0.03f, 0.035f, -0.252f), 0.018f, 2, 6); g.Tube(red, V(-0.085f, 0.145f, -0.160f), V(0.13f, 0.075f, -0.215f), 0.034f, 0.026f, 6); g.Tube(black, Curve(7, t => V(-0.10f + 0.22f * t, -0.135f - 0.05f * Sn(t * 3.1f), -0.165f - 0.02f * Sn(t * 3))), t => 0.017f, 5); for (int i = 0; i < 4; i++) DgSpindle(g, stone, V(-0.065f + 0.045f * i, -0.145f, -0.185f), V(-0.060f + 0.045f * i, -0.195f, -0.200f), 0.014f, 4, 0.2f); DgFlat(g, stone, stone, t => V(0.05f + 0.05f * t, 0.24f + 0.26f * t, 0), t => 0.060f * (1.003f - t), t => 0.030f * (1.003f - t), 6); g.Tube(twig, V(0, -0.29f, 0), V(-0.03f, -0.42f, 0), 0.024f, 0.018f, 5); foreach (float m in DgTwo) g.Leaf(leaf, V(-0.02f, -0.36f, 0), V(m, -0.25f, 0.3f), 0.23f);
            };
        }
    }
}
