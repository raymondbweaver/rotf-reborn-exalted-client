using System;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What flies from the wakizashis that are somebody's.
    public static partial class Sculptor
    {
        /// <summary>Watarimono: the wanderer throws what a wanderer has. A length of dark oak with the iron still in it, end first.</summary>
        [Shot("2SamuraiST1")]
        private static void DgWatariShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.35f; d.Size = 1.15f; d.Head = 0.04f; d.Ribbon = 0.3f; d.Light = 0.6f; d.Trails(Bit.Leaf, 0x34B84C, 6, 0.10f, 0.9f, 0.5f, 0.2f, 1.2f); d.Hits(Bit.Scrap, 0xB0BCC0, 7, 0.12f, 0.9f, 3, 2.4f, 9).Hits(Bit.Thorn, 0x7A4420, 7, 0.14f, 0.9f, 2.8f, 2.2f, 8).Hits(Bit.Leaf, 0x34B84C, 7, 0.13f, 1.1f, 1.9f, 1.8f, 2.4f); d.Wave = 1.1f;
            d.Body = g =>
            {
                int bark = g.Mat(Stuff.Wood, 0x8A5028, 1.2f), dark = g.Mat(Stuff.Wood, 0x54301A, 1.1f), cut = g.Mat(Stuff.Wood, 0xE0B880, 1.2f), iron = g.Mat(Stuff.Steel, 0x98A4A8, 0.95f), edge = g.Mat(Stuff.Steel, 0xF4FAFA, 1.3f), leaf = g.Mat(Stuff.Leaf, 0x34C454, 1.2f), rope = g.Mat(Stuff.Leather, 0xC8A878, 1.1f); g.Tube(bark, Curve(9, t => V(0.02f * Sn(t * 7), -0.42f + 0.56f * t, 0)), t => 0.105f * (0.72f + 0.30f * t + 0.07f * Sn(t * 17)), 9); g.Loft(cut, new[] { V(0, -0.425f, 0), V(0, -0.435f, 0) }, t => Vector2.one * 0.068f, Statue.Circle(9), Vector3.right, true); foreach (float m in DgTwo) g.Tube(dark, Curve(6, t => V(m * (0.095f + 0.02f * Sn(t * 3)), -0.02f + 0.30f * t, 0.02f * Sn(t * 5))), t => 0.040f * (1.05f - 0.9f * t), 5);
                DgFlat(g, iron, edge, t => V(0.012f * Sn(t * 3), 0.02f + 0.53f * t, 0), t => 0.125f * (t < 0.50f ? 1 : (float)Math.Pow(1.003f - (t - 0.50f) / 0.50f, 0.8f)), t => 0.036f * (1.03f - 0.6f * t), 12); foreach (float y in new[] { 0.06f, -0.20f }) g.Loft(rope, new[] { V(0, y - 0.022f, 0), V(0, y + 0.022f, 0) }, t => Vector2.one * 0.120f, Statue.Circle(9), Vector3.right, true, 160); DgSpindle(g, bark, V(0.08f, -0.12f, 0), V(0.17f, -0.30f, 0.03f), 0.034f, 5, 0.2f); DgSpindle(g, bark, V(-0.08f, -0.22f, 0), V(-0.16f, -0.38f, -0.03f), 0.030f, 5, 0.2f); for (int i = 0; i < 3; i++) { g.Leaf(leaf, V(0.165f, -0.28f, 0.03f), V(0.45f - 0.30f * i, -1, 0.3f * (i - 1)), 0.16f); g.Leaf(leaf, V(-0.155f, -0.36f, -0.03f), V(-0.45f + 0.30f * i, -1, 0.3f * (i - 1)), 0.14f); }
            };
        }

        /// <summary>The mirror of the sun, blackened by Oryx and still true: eight rays that go out, and one that is meant.</summary>
        [Shot("AoOWaki")]
        private static void DgAmaterasuShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 0.9f; d.Size = 1.1f; d.Head = 0.14f; d.Ribbon = 0.55f; d.Light = 1.2f; d.Trails(Bit.Ember, 0xFF5A24, 12, 0.05f, 0.5f, 0.4f, 0.5f); d.Hits(Bit.Ember, 0xFF6A2C, 14, 0.07f, 0.7f, 3.6f, 2, 4).Hits(Bit.Splinter, 0xFFFFFF, 8, 0.07f, 0.4f, 5, 1, 2).Hits(Bit.Scrap, 0x39434C, 4, 0.11f, 0.8f, 2.6f, 2.2f, 8); d.Wave = 1.2f;
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x3A444E, 1.1f), white = g.Mat(Stuff.Steel, 0xF4FAFC, 1.3f), lens = g.Mat(Stuff.Crystal, 0xE02818, 1.05f, 0.6f), fire = g.Mat(Stuff.Glow, 0xFF6428, 1, 1.0f); for (int i = 0; i < 8; i++) { float a = i * Tau / 8; bool big = i % 2 == 0; var u = V(Cs(a), Sn(a), 0); g.Loft(big ? white : black, new[] { u * 0.18f, u * 0.27f, u * (big ? 0.53f : 0.42f) }, t => Dg2(big ? 0.066f : 0.078f, 0.030f) * (t < 0.3f ? 0.7f : t < 0.8f ? 1 : 0.03f), Statue.Edge4, V(-u.y, u.x, 0), true, 195); if (big) g.Tube(fire, u * 0.20f - V(0, 0, 0.030f), u * 0.44f - V(0, 0, 0.010f), 0.012f, 0.003f, 4); } g.Loft(black, new[] { V(0, 0, -0.045f), V(0, 0, -0.030f), V(0, 0, 0.030f), V(0, 0, 0.045f) }, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.185f : 0.205f), Statue.Circle(16), Vector3.right, true, 185);
                foreach (float z in DgTwo) { g.Loft(white, Curve(20, t => V(Cs(t * Tau) * 0.165f, Sn(t * Tau) * 0.165f, z * 0.050f)), t => Vector2.one * 0.016f, Statue.Edge4, Vector3.forward, false); g.Loft(lens, new[] { V(0, 0, z * 0.045f), V(0, 0, z * 0.075f), V(0, 0, z * 0.090f) }, t => Vector2.one * 0.115f * (t < 0.6f ? 1 - 0.2f * t : 0.35f), Statue.Circle(10), Vector3.right, true, 180); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.785f; DgOrb(g, fire, V(Cs(a) * 0.138f, Sn(a) * 0.138f, z * 0.052f), 0.015f, 1, 5); } }
            };
        }

        /// <summary>The picture was withdrawn. What you get instead is the notice, which spins.</summary>
        [Shot("NSFWakizashi")]
        private static void DgCensoredShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Tumble; d.Spin = 0.7f; d.Size = 1; d.Head = 0.04f; d.Ribbon = 0.5f; d.Light = 0.5f; d.Trails(Bit.Scrap, 0x7A4A8A, 5, 0.06f, 0.6f, 0.4f, 0.3f, 3); d.Hits(Bit.Scrap, 0x7A4A8A, 8, 0.10f, 0.9f, 2.4f, 2.4f, 7).Hits(Bit.Scrap, 0x8CC040, 4, 0.09f, 0.9f, 2.2f, 2.4f, 7).Hits(Bit.Page, 0xF8F8F8, 3, 0.14f, 1.1f, 1.6f, 2, 2);
            d.Body = g =>
            {
                int[] px = { g.Mat(Stuff.Slime, 0x5C2E70, 1.05f, 0.05f), g.Mat(Stuff.Slime, 0x8A5AA0, 1.05f, 0.05f), g.Mat(Stuff.Slime, 0xB48CC4, 1.05f, 0.05f), g.Mat(Stuff.Slime, 0x8CC040, 1.05f, 0.05f) }; int black = g.Mat(Stuff.Chitin, 0x0C0A10, 0.9f), white = g.Mat(Stuff.Bone, 0xFFFFFF, 1.25f, 0.15f), yellow = g.Mat(Stuff.Slime, 0xFFD020, 1.05f, 0.1f); for (int j = 0; j < 6; j++) for (int i = 0; i < 6; i++) { if ((i == 0 || i == 5) && (j == 0 || j == 5) || (i * 3 + j * 5) % 11 == 0) continue; float x = (i - 2.5f) * 0.105f, y = (j - 2.5f) * 0.105f, z = 0.040f + 0.030f * ((i * 7 + j * 3) % 4) / 3f; g.Loft(px[(i * 5 + j * 7 + i * j) % 7 % 4], new[] { V(x, y, -z), V(x, y, z) }, t => Vector2.one * 0.051f, Statue.Square, Vector3.right, true, 180); }
                g.Loft(black, new[] { V(-0.48f, 0.01f, 0), V(0.48f, 0.01f, 0) }, t => Dg2(0.092f, 0.100f), Statue.Square, Vector3.up, true, 185); foreach (float z in DgTwo) { for (int i = 0; i < 7; i++) if (i != 3) g.Loft(white, new[] { V((i - 3) * 0.115f, -0.030f, z * 0.102f), V((i - 3) * 0.115f, 0.050f, z * 0.102f) }, t => Dg2(0.030f, 0.004f), Statue.Square, Vector3.right, true); g.Loft(yellow, new[] { V(0, 0.005f, z * 0.100f), V(0, 0.005f, z * 0.112f) }, t => Vector2.one * 0.088f, new[] { Dg2(0, 1), Dg2(-0.92f, -0.55f), Dg2(0.92f, -0.55f) }, Vector3.right, true); g.Loft(black, new[] { V(0, 0.050f, z * 0.114f), V(0, -0.005f, z * 0.114f) }, t => Dg2(0.012f - 0.005f * t, 0.003f), Statue.Square, Vector3.right, true); DgOrb(g, black, V(0, -0.026f, z * 0.112f), 0.010f, 1, 5); }
            };
        }

        /// <summary>A cane off the tree, thrown by the crook: it goes round, and it would come back if it did not find anybody.</summary>
        [Shot("Peppermint Wakizashi")]
        private static void DgPeppermintShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 2.4f; d.Size = 1.15f; d.Head = 0.06f; d.Ribbon = 0.5f; d.Light = 0.8f; d.Trails(Bit.Flake, 0xFFFFFF, 10, 0.08f, 0.8f, 0.4f, 0, 0.8f); d.Hits(Bit.Candy, 0xE01414, 6, 0.12f, 1, 2.4f, 2.6f, 8).Hits(Bit.Crystal, 0xE8F8FF, 7, 0.11f, 0.9f, 3, 2.2f, 7).Hits(Bit.Leaf, 0x2CA024, 3, 0.13f, 1, 1.8f, 1.8f, 2.4f);
            d.Body = g =>
            {
                int white = g.Mat(Stuff.Slime, 0xFFFAF8, 1.1f, 0.1f), red = g.Mat(Stuff.Slime, 0xE41414, 1.05f, 0.1f), leaf = g.Mat(Stuff.Leaf, 0x34B81C, 1.2f), berry = g.Mat(Stuff.Slime, 0xF01018, 1.1f, 0.15f), ice = g.Mat(Stuff.Crystal, 0xD8F6FF, 1.12f, 0.4f), gold = g.Mat(Stuff.Gold, 0xF4D060, 1.1f); Vector3 Way(float t) { float y = -0.42f + 1.30f * t; if (y < 0.22f) return V(-0.13f, y, 0); float a = (y - 0.22f) / 0.155f; return V(-0.13f + 0.155f * (1 - Cs(a)), 0.22f + 0.155f * Sn(a), 0); } int n = 15; for (int i = 0; i < n; i++) { float a = i / (float)n, b = (i + 1.04f) / n; g.Loft(i % 2 == 0 ? white : red, Curve(2, t => Way(Mathf.Lerp(a, b, t) * 0.905f)), t => Vector2.one * 0.066f, Statue.Circle(9), Vector3.forward, false, 150); } DgSpindle(g, ice, V(-0.13f, -0.38f, 0), V(-0.13f, -0.58f, 0), 0.062f, 5, 0.2f); { var e = Way(0.905f); DgSpindle(g, ice, e + V(0, 0.02f, 0), e - V(0.01f, 0.17f, 0), 0.058f, 5, 0.2f); }
                foreach (float z in DgTwo) { for (int i = 0; i < 3; i++) { float a = 0.5f + i * 2.1f; DgHolly(g, leaf, V(-0.13f, 0.02f, z * 0.06f), V(Cs(a), Sn(a), z * 0.25f), 0.21f, 0.072f); } for (int i = 0; i < 3; i++) DgOrb(g, berry, V(-0.13f + 0.032f * Cs(i * 2.1f), 0.02f + 0.032f * Sn(i * 2.1f), z * 0.085f), 0.032f, 1, 7); } g.Loft(gold, new[] { V(-0.13f, -0.075f, 0), V(-0.13f, -0.045f, 0) }, t => Vector2.one * 0.074f, Statue.Circle(9), Vector3.right, true);
            };
        }

        /// <summary>He never drew first; he took off his hat. The rim has been sharpened, and has gone as blue as the rest of him.</summary>
        [Shot("Ronin's Wakizashi")]
        private static void DgRoninShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 2.8f; d.Size = 1.1f; d.Head = 0.14f; d.Ribbon = 0.5f; d.Light = 1.1f; d.Trails(Bit.Page, 0xF4ECD4, 2, 0.09f, 0.9f, 0.4f, 0.3f, 1.2f).Trails(Bit.Glow, 0x20D8FF, 8, 0.06f, 0.4f, 0.2f, 0); d.Hits(Bit.Page, 0xF4ECD4, 7, 0.13f, 1.3f, 2, 2, 1.8f).Hits(Bit.Splinter, 0x40E8FF, 12, 0.08f, 0.5f, 4.4f, 1.4f, 3).Hits(Bit.Thorn, 0xC8B488, 5, 0.10f, 0.8f, 2.4f, 2, 6);
            d.Body = g =>
            {
                int navy = g.Mat(Stuff.Wood, 0x2C5078, 1.2f), straw = g.Mat(Stuff.Wood, 0xA8C0C8, 1.15f), edge = g.Mat(Stuff.Glow, 0x18D8FF, 1, 1.0f), steel = g.Mat(Stuff.Steel, 0xE0FCFF, 1.35f), red = g.Mat(Stuff.Cloth, 0xC02838, 1.1f), dark = g.Mat(Stuff.Leather, 0x14283C, 1); g.Loft(navy, new[] { V(0, 0, 0.030f), V(0, 0, 0.020f), V(0, 0, -0.050f), V(0, 0, -0.115f), V(0, 0, -0.165f) }, t => Vector2.one * (t < 0.1f ? 0.36f : t < 0.3f ? 0.395f : t < 0.6f ? 0.265f : t < 0.8f ? 0.140f : 0.030f), Statue.Circle(20), Vector3.right, false, 165); for (int k = 0; k < 4; k++) { float r = 0.345f - 0.080f * k; g.Loft(straw, Curve(20, t => V(Cs(t * Tau) * r, Sn(t * Tau) * r, -0.008f - 0.044f * k)), t => Vector2.one * 0.010f, Statue.Edge4, Vector3.forward, false); } for (int i = 0; i < 12; i++) { float a = i * Tau / 12; g.Tube(straw, V(Cs(a) * 0.035f, Sn(a) * 0.035f, -0.168f), V(Cs(a) * 0.385f, Sn(a) * 0.385f, 0.010f), 0.007f, 0.008f, 4); }
                for (int i = 0; i < 4; i++) { float a0 = i * Tau / 4; DgFlat(g, edge, steel, t => { float a = a0 + 1.30f * t, r = 0.405f + 0.075f * t; return V(Cs(a) * r, Sn(a) * r, 0.024f); }, t => 0.040f * Sn(0.35f + t * 2.7f), t => 0.014f, 9); } foreach (float m in DgTwo) g.Sheet(red, 1, 6, (u, v) => V(m * (0.05f + 0.20f * v), -0.02f + 0.06f * Sn(v * 5) * m + (u - 0.5f) * 0.04f, 0.05f + 0.10f * v)); DgOrb(g, dark, V(0, 0, 0.02f), 0.090f, 0.6f, 8);
            };
        }

        /// <summary>One whole blossom, wide open and spinning on the wind it brought. It smells of spring, a moment before it hurts.</summary>
        [Shot("Sakura Wakizashi")]
        private static void DgSakuraShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = 1.6f; d.Size = 1.1f; d.Head = 0.10f; d.Ribbon = 0.55f; d.Trails(Bit.Petal, 0xF898C8, 13, 0.09f, 1.1f, 0.5f, 0.2f, 0.7f); d.Hits(Bit.Petal, 0xF898C8, 18, 0.12f, 1.5f, 2, 1.8f, 1.4f).Hits(Bit.Petal, 0xE0508C, 7, 0.10f, 1.3f, 1.6f, 2.2f, 1.6f);
            d.Body = g =>
            {
                int pink = g.Mat(Stuff.Leaf, 0xF470B0, 1.1f, 0.10f), rose = g.Mat(Stuff.Leaf, 0xC02868, 1.1f, 0.12f), edge = g.Mat(Stuff.Crystal, 0xB82068, 1.05f, 0.2f), gold = g.Mat(Stuff.Glow, 0xFFE070, 1, 0.8f), deep = g.Mat(Stuff.Crystal, 0x7A0C3C, 1.05f, 0.2f); for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.314f; var u = V(Cs(a), Sn(a), 0); var x = V(-Sn(a), Cs(a), 0); foreach (float m in DgTwo) DgFlat(g, pink, edge, t => u * (0.05f + 0.42f * t) + x * (m * 0.075f * Sn(t * 2.3f)) - V(0, 0, 0.09f * t * t), t => 0.110f * (float)Math.Pow(Sn(0.08f + t * 2.9f), 0.8f), t => 0.016f, 9); g.Tube(rose, u * 0.05f - V(0, 0, 0.022f), u * 0.32f - V(0, 0, 0.068f), 0.026f, 0.003f, 4); for (int k = 0; k < 2; k++) { var w = V(Cs(a + 0.35f + 0.5f * k), Sn(a + 0.35f + 0.5f * k), 0); g.Tube(rose, w * 0.03f, w * 0.13f - V(0, 0, 0.075f), 0.006f, 0.005f, 4); DgOrb(g, gold, w * 0.135f - V(0, 0, 0.080f), 0.017f, 1, 5); } } DgOrb(g, deep, V(0, 0, -0.012f), 0.060f, 1, 8);
            };
        }

        /// <summary>Ryu: one of the swarm. The old energy remembers being a dragon, whiskers and all, and is delighted to be let out.</summary>
        [Shot("SamuraiST1")]
        private static void DgRyuShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 0.3f; d.Size = 1.25f; d.Head = 0.20f; d.Ribbon = 0.6f; d.Light = 1.2f; d.Trails(Bit.Glow, 0x80FFD0, 12, 0.07f, 0.5f, 0.3f, 0.2f).Trails(Bit.Scale, 0x60E8B8, 3, 0.07f, 0.7f, 0.3f, 0.2f, 2); d.Hits(Bit.Scale, 0x70F0C4, 8, 0.12f, 0.9f, 2.6f, 2.2f, 6).Hits(Bit.Flame, 0x80FFD0, 5, 0.22f, 0.5f, 1.6f, 1.4f, 0); d.Wave = 0.9f;
            d.Body = g =>
            {
                int body = g.Mat(Stuff.Scale, 0x50E0B0, 1.15f, 0.35f, 0.35f), pale = g.Mat(Stuff.Glow, 0xD8FFF0, 0.95f, 0.6f), mane = g.Mat(Stuff.Ghost, 0x90FFD8, 1.05f, 0.5f), horn = g.Mat(Stuff.Bone, 0xF4FFF4, 1.2f, 0.2f), eye = g.Mat(Stuff.Glow, 0xFFF060, 1, 1.1f), maw = g.Mat(Stuff.Glow, 0x20B890, 1, 0.6f); Vector3 Way(float t) => V(0.15f * Sn(t * 10.5f) * (1.05f - 0.75f * t), -0.52f + 0.74f * t, 0.08f * Cs(t * 10.5f) * (1.05f - 0.8f * t)); g.Loft(body, Curve(40, Way), t => Vector2.one * 0.055f * (0.10f + 0.95f * Sn(0.1f + t * 1.7f)), Statue.Circle8, Vector3.right, false, 160); for (int i = 0; i < 12; i++) { var p = Way(0.08f + 0.076f * i); DgSpindle(g, mane, p, p + V(0.03f * (i % 2 == 0 ? 1 : -1), -0.09f, 0.085f), 0.026f, 4, 0.3f); } for (int i = 0; i < 2; i++) { var p = Way(0.36f + 0.34f * i); foreach (float m in DgTwo) for (int k = 0; k < 3; k++) DgSpindle(g, k == 0 ? body : pale, p + V(m * 0.03f, 0, -0.02f), p + V(m * (0.12f + 0.01f * k), 0.03f * k, -0.07f - 0.02f * k), k == 0 ? 0.024f : 0.010f, 4, 0.3f); }
                var h = Way(1); g.Loft(body, new[] { h - V(0, 0.02f, 0), h + V(0, 0.05f, 0.030f), h + V(0, 0.16f, 0.045f), h + V(0, 0.27f, 0.055f), h + V(0, 0.30f, 0.050f) }, t => Dg2(1, 0.72f) * (t < 0.1f ? 0.055f : t < 0.3f ? 0.088f : t < 0.6f ? 0.058f : t < 0.8f ? 0.052f : 0.024f), Statue.Circle8, Vector3.right, false, 170); g.Loft(body, new[] { h, h + V(0, 0.06f, -0.040f), h + V(0, 0.15f, -0.078f), h + V(0, 0.22f, -0.092f) }, t => Dg2(1, 0.55f) * (t < 0.1f ? 0.05f : t < 0.4f ? 0.062f : t < 0.8f ? 0.045f : 0.018f), Statue.Circle8, Vector3.right, false, 170); DgOrb(g, maw, h + V(0, 0.08f, -0.006f), 0.046f, 1.3f, 6); foreach (float m in DgTwo) { DgOrb(g, eye, h + V(m * 0.060f, 0.085f, 0.068f), 0.020f, 1, 6); g.Tube(horn, Curve(7, t => DgBow(h + V(m * 0.045f, 0.03f, 0.075f), h + V(m * 0.13f, -0.04f, 0.13f), h + V(m * 0.10f, -0.17f, 0.12f), t)), t => 0.020f * (1.04f - 0.9f * t), 5); DgSpindle(g, horn, h + V(m * 0.030f, 0.255f, 0.030f), h + V(m * 0.028f, 0.250f, -0.030f), 0.012f, 4, 0.2f); g.Tube(pale, Curve(8, t => DgBow(h + V(m * 0.030f, 0.27f, 0.05f), h + V(m * 0.24f, 0.30f, 0.07f), h + V(m * 0.21f, 0.02f, 0.03f), t) + V(0, 0.015f * Sn(t * 9), 0)), t => 0.009f * (1.1f - 0.8f * t), 4); for (int i = 0; i < 3; i++) DgSpindle(g, mane, h + V(m * 0.06f, 0.02f, 0.02f), h + V(m * (0.13f + 0.02f * i), -0.09f - 0.03f * i, 0.05f - 0.05f * i), 0.024f, 4, 0.3f); }
            };
        }

        /// <summary>Two fires out of one mask. They cross on the way, and cross again, and mean to be in the same place when they arrive.</summary>
        [Shot("Wakizashi of Crossing Fires")]
        private static void DgCrossingShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Straight; d.Spin = 1.6f; d.Size = 1.15f; d.Head = 0.16f; d.Ribbon = 0.5f; d.Light = 1.4f; d.Trails(Bit.Ember, 0xFF7A20, 18, 0.06f, 0.6f, 0.5f, 0.9f).Trails(Bit.Smoke, 0x2A1414, 4, 0.18f, 0.7f, 0.2f, 0.7f); d.Hits(Bit.Flame, 0xFF7A20, 6, 0.24f, 0.45f, 1.6f, 1.3f, 0).Hits(Bit.Ember, 0xFFB040, 14, 0.07f, 0.8f, 3.2f, 2.4f, 5).Hits(Bit.Tooth, 0xFFF0D8, 2, 0.12f, 0.8f, 2, 2.4f, 8);
            d.Body = g =>
            {
                int red = g.Mat(Stuff.Slime, 0xC81C10, 1.05f, 0.6f), orange = g.Mat(Stuff.Glow, 0xFF7414, 0.95f, 0.6f), yellow = g.Mat(Stuff.Glow, 0xFFD848, 1, 0.8f), wine = g.Mat(Stuff.Chitin, 0x7E1830, 1.1f), horn = g.Mat(Stuff.Bone, 0x40262A, 1.1f), eye = g.Mat(Stuff.Glow, 0xFFF080, 1, 1.1f); for (int k = 0; k < 2; k++) { float s = k * 3.1416f; Func<float, Vector3> way = t => { float a = s + t * 1.15f * Tau, r = 0.135f * (1 - 0.72f * t * t); return V(Cs(a) * r, -0.20f + 0.72f * t, Sn(a) * r); }; g.Loft(k == 0 ? red : orange, Curve(20, way), t => Vector2.one * 0.066f * (float)Math.Pow(1.004f - t, 0.55f) * (t < 0.08f ? 0.7f : 1), Statue.Circle6, Vector3.right, false, 150); g.Tube(yellow, Curve(20, t => way(t) + V(Cs(s + t * 1.15f * Tau), 0, Sn(s + t * 1.15f * Tau)) * (0.050f * (1.02f - t))), t => 0.018f * (1.05f - 0.8f * t), 4); for (int i = 0; i < 6; i++) { float t0 = 0.10f + 0.14f * i, a = s + t0 * 1.15f * Tau; var o = way(t0); var q = V(Cs(a), 0, Sn(a)); g.Tube(i % 2 == 0 ? orange : yellow, Curve(5, t => o + q * (0.04f + 0.085f * Sn(t * 1.8f)) - V(0, 0.15f * t, 0)), t => 0.034f * (1.03f - t), 5); } }
                DgOrb(g, wine, V(0, -0.27f, 0), 0.125f, 0.95f, 9); foreach (float z in DgTwo) { foreach (float m in DgTwo) DgSpindle(g, eye, V(m * 0.020f, -0.275f, z * 0.112f), V(m * 0.095f, -0.225f, z * 0.090f), 0.024f, 4, 0.5f); for (int i = 0; i < 4; i++) DgSpindle(g, eye, V(-0.042f + 0.028f * i, -0.325f, z * 0.105f), V(-0.042f + 0.028f * i, -0.355f, z * 0.100f), 0.010f, 4, 0.3f); } foreach (float m in DgTwo) g.Tube(horn, Curve(8, t => DgBow(V(m * 0.09f, -0.24f, 0), V(m * 0.30f, -0.28f, 0), V(m * 0.24f, 0.02f, 0), t)), t => 0.036f * (1.04f - t), 6); for (int i = 0; i < 5; i++) { float a = i * 2.4f; g.Tube(i % 2 == 0 ? orange : yellow, Curve(5, t => V(Cs(a) * 0.05f, -0.34f - (0.15f + 0.03f * (i % 3)) * t, Sn(a) * 0.05f)), t => 0.045f * (1.03f - t), 5); }
            };
        }

        /// <summary>The east wind, as painters draw it: three curls, a crest, and a feather that was on its way somewhere else.</summary>
        [Shot("Wakizashi of Eastern Winds")]
        private static void DgWindsShot(ShotDesign d)
        {
            d.Bare(); d.How = Flight.Disc; d.Spin = -1; d.Size = 1.15f; d.Head = 0.14f; d.Ribbon = 0.55f; d.Trails(Bit.Mist, 0xE8F6FF, 8, 0.15f, 0.6f, 0.3f, 0.1f).Trails(Bit.Feather, 0xFFFFFF, 3, 0.13f, 1, 0.5f, 0.2f, 0.7f); d.Hits(Bit.Feather, 0xD8F0FF, 8, 0.17f, 1.4f, 2.2f, 1.7f, 1.4f).Hits(Bit.Mist, 0xE8F6FF, 7, 0.32f, 0.8f, 2, 0.6f, 0); d.Wave = 1.1f;
            d.Body = g =>
            {
                int sky = g.Mat(Stuff.Slime, 0x4CA4F0, 1.05f, 0.15f), white = g.Mat(Stuff.Glow, 0xE8F8FF, 0.95f, 0.45f), blue = g.Mat(Stuff.Crystal, 0x1C50C0, 1.05f, 0.2f), navy = g.Mat(Stuff.Chitin, 0x142C68, 1.05f), feather = g.Mat(Stuff.Feather, 0xFFFFFF, 1.2f); (float x, float y, float r, float m, float turn)[] c = { (-0.27f, 0.02f, 0.155f, -1, 7.6f), (0.02f, 0.20f, 0.190f, 1, 8.2f), (0.30f, 0.01f, 0.145f, 1, 7.4f) }; for (int k = 0; k < 3; k++) { var q = c[k]; Vector3 Way(float t) { float a = q.m > 0 ? 2.9f - q.turn * t : 0.24f + q.turn * t, r = q.r * (1.04f - 0.92f * t); return V(q.x + Cs(a) * r, q.y + Sn(a) * r, 0.02f * k); } g.Loft(k == 1 ? white : sky, Curve(26, Way), t => Dg2(0.036f, 0.044f) * (0.35f + 0.75f * Sn(0.25f + t * 2.4f)), Statue.Edge6, Vector3.forward, false, 170); g.Tube(navy, Curve(20, t => Way(t * 0.96f) - V(0, 0, 0.036f)), t => 0.013f * (1.15f - 0.6f * t), 4); }
                g.Loft(blue, Curve(20, t => { float a = 2.95f - 2.75f * t; return V(Cs(a) * 0.47f, Sn(a) * 0.40f + 0.02f, 0); }), t => Dg2(0.030f, 0.074f) * Sn(0.08f + t * 2.98f), Statue.Edge4, Vector3.forward, true, 190); for (int i = 0; i < 4; i++) { float x = -0.30f + 0.19f * i; g.Loft(i % 2 == 0 ? sky : white, Curve(8, t => V(x + 0.05f * Sn(t * 5 + i), -0.10f - (0.30f + 0.05f * (i % 2)) * t, 0.03f * Sn(t * 4))), t => Dg2(0.020f, 0.034f) * (1.05f - t), Statue.Edge4, Vector3.forward, false); } g.Loft(feather, Curve(6, t => V(0.10f + 0.10f * t, -0.22f - 0.20f * t, -0.05f)), t => Dg2(0.050f, 0.008f) * Sn(0.4f + t * 2.6f), Statue.Edge4, V(0.8f, 0.6f, 0), true);
            };
        }
    }
}
