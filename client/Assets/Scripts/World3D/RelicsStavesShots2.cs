using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What the legendary staves throw.
    public static partial class Sculptor
    {
        /// <summary>The idol is a pointer, so what it does is click: the arrow itself, and it leaves copies of itself on the way as when the machine cannot keep up.</summary>
        [Shot("Admin Staff")]
        private static void StAdminShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.2f, 0.16f, 0.4f, 1.1f, 0.6f, -1); d.Trails(Bit.Scrap, 0xF0EEF4, 5, 0.05f, 0.5f, 0.3f, 0.1f, 1).Trails(Bit.Glow, 0xD040D0, 8, 0.07f, 0.4f, 0.2f, 0); d.Hits(Bit.Scrap, 0xE040E0, 9, 0.08f, 0.7f, 3.2f, 1.8f, 5).Hits(Bit.Gear, 0x4A4858, 3, 0.15f, 0.9f, 2.2f, 2.4f, 8).Hits(Bit.Ring, 0xD040D0, 1, 0.5f, 0.35f, 0, 0, 0);
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x101014, 1), white = g.Mat(Stuff.Glow, 0xF4F0F8, 1, 0.35f), violet = g.Mat(Stuff.Crystal, 0xA0109C, 1, 0.8f), dim = g.Mat(Stuff.Glow, 0x8A1888, 1, 0.3f), light = g.Mat(Stuff.Glow, 0xE858E8, 1, 1.0f); var arrow = StOutline(0.21f, 0, 1.5f, -1.12f, -0.72f, -0.40f, -0.50f, -0.40f, -1.55f, 0.40f, -1.55f, 0.40f, -0.50f, 1.12f, -0.72f); for (int i = 2; i >= 1; i--) { var o = V(0.03f * (i % 2 == 0 ? -1 : 1), -0.17f * i, 0.055f * i); for (int k = 0; k < 7; k++) { var a = arrow[k]; var b = arrow[(k + 1) % 7]; g.Tube(i == 1 ? light : dim, o + V(a.x, a.y, 0) * (1 - 0.08f * i), o + V(b.x, b.y, 0) * (1 - 0.08f * i), 0.014f, 0.014f, 4); } } var at = V(0, 0.12f, 0); StSlab(g, white, at, V(0, 0, 1), Vector3.up, StOutline(0.21f, 0, 1.86f, -1.48f, -0.98f, -0.60f, -0.74f, -0.60f, -1.76f, 0.60f, -1.76f, 0.60f, -0.74f, 1.48f, -0.98f), 0.030f, 0.94f); StSlab(g, black, at, V(0, 0, 1), Vector3.up, arrow, 0.055f, 0.94f); foreach (float z in new[] { -1f, 1 }) StShard(g, violet, at + V(0, 0.02f, z * 0.05f), Vector3.up, 0.062f, 0.30f, 6, 0.45f);
            };
        }
        /// <summary>A duck. It is not in a hurry, and nothing has ever stopped it.</summary>
        [Shot("Anatis Staff")]
        private static void StAnatisShot(ShotDesign d)
        {
            StFly(d, Flight.Stand, 1.15f, 0.14f, 0.35f, 1.2f, 0.9f); d.Trails(Bit.Feather, 0xFFE60C, 5, 0.12f, 1, 0.4f, 0.4f, 0.7f).Trails(Bit.Spark, 0xFFF080, 7, 0.05f, 0.5f, 0.3f, 0.3f); d.Hits(Bit.Feather, 0xFFE60C, 11, 0.17f, 1.4f, 1.9f, 1.8f, 1.4f).Hits(Bit.Egg, 0xFFF4D0, 3, 0.13f, 0.9f, 1.8f, 2.8f, 9);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Slime, 0xFFDC10, 1.05f, 0.35f), wing = g.Mat(Stuff.Slime, 0xF0B808, 1.05f, 0.25f), bill = g.Mat(Stuff.Slime, 0xFF7A10, 1.05f, 0.3f), eye = g.Mat(Stuff.Stone, 0x181208, 0.5f), shine = g.Mat(Stuff.Glow, 0xFFFFFF, 1, 1); var c = g.Clay(gold, 0.038f); c.Lumps.Add(Ball(V(0, -0.14f, 0.05f), V(0.25f, 0.20f, 0.31f), 0)); c.Lumps.Add(Ball(V(0, 0.19f, -0.13f), V(0.165f, 0.165f, 0.165f), 0, 0.07f)); c.Lumps.Add(Cone(V(0, -0.10f, 0.26f), V(0, 0.08f, 0.44f), 0.13f, 0.030f, 0, 0.08f)); c.Lumps.Add(Cone(V(0, 0.33f, -0.10f), V(0, 0.42f, 0), 0.045f, 0.012f, 0, 0.04f)); foreach (float m in new[] { -1f, 1 }) { g.Loft(wing, StWay(g, 4, V(m * 0.23f, -0.08f, -0.12f), V(m * 0.29f, -0.07f, 0.08f), V(m * 0.24f, 0.03f, 0.32f)), t => new Vector2(0.115f * Sn(0.45f + t * 2.5f), 0.040f), Statue.Circle8, Vector3.up, false, 150); StDot(g, eye, V(m * 0.105f, 0.235f, -0.245f), 0.034f); StDot(g, shine, V(m * 0.098f, 0.250f, -0.275f), 0.011f); } g.Loft(bill, StWay(g, 3, V(0, 0.165f, -0.27f), V(0, 0.155f, -0.37f), V(0, 0.180f, -0.46f)), t => new Vector2(0.092f - 0.030f * t, 0.036f - 0.014f * t), Statue.Circle10, Vector3.right, false, 160); g.Loft(bill, StWay(g, 3, V(0, 0.115f, -0.26f), V(0, 0.095f, -0.34f), V(0, 0.092f, -0.41f)), t => new Vector2(0.075f - 0.028f * t, 0.026f - 0.010f * t), Statue.Circle8, Vector3.right, false, 160);
            };
        }
        /// <summary>Space junk: the globe from his study, stand and all. The plaster was already on it.</summary>
        [Shot("Barely Attuned Magic Thingy")]
        private static void StThingyShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.05f, 0.14f, 0.75f, 1.0f, 0.5f, -1); d.Trails(Bit.Scrap, 0xA8A8B0, 4, 0.07f, 0.8f, 0.4f, 0.1f, 1).Trails(Bit.Spark, 0x88B0FF, 7, 0.05f, 0.5f, 0.3f, 0.1f); d.Hits(Bit.Scrap, 0xD0A818, 6, 0.11f, 0.9f, 2.8f, 2.4f, 8).Hits(Bit.Rock, 0x002ACF, 5, 0.12f, 0.9f, 2.4f, 2.4f, 8).Hits(Bit.Leaf, 0x55A600, 5, 0.11f, 1, 2, 2, 3); 
            d.Body = g =>
            {
                int sea = g.Mat(Stuff.Slime, 0x0A32D8, 1.05f, 0.25f), land = g.Mat(Stuff.Leaf, 0x58B008, 1.1f, 0.15f), brass = g.Mat(Stuff.Gold, 0xD0A028, 1.05f), wood = g.Mat(Stuff.Wood, 0x8A5A30, 1.1f), tape = g.Mat(Stuff.Cloth, 0xF0D8B0, 1.1f); StOrb(g, sea, V(0, 0, 0), 0.32f); { int hot = g.Mat(Stuff.Glow, 0x4C98FF, 1, 0.9f), pale = g.Mat(Stuff.Glow, 0xD0E8FF, 1, 1.1f); StStream(g, new[] { hot, pale, hot }, V(0, -0.20f, 0.02f), V(0, -1, 0), 0.46f, 8, 0.24f, 0.080f); } var axis = Turn.Roll(0.41f); foreach (var (a, y, r) in new[] { (0.2f, 0.25f, 0.17f), (0.9f, -0.35f, 0.13f), (2.3f, 0.40f, 0.18f), (3.1f, -0.10f, 0.15f), (4.2f, 0.20f, 0.17f), (5.0f, -0.50f, 0.12f), (5.6f, 0.62f, 0.13f), (1.6f, 0.05f, 0.10f) }) { float q = (float)Sure.Sqrt(1 - y * y); var n = axis * V(Cs(a) * q, y, Sn(a) * q); StSlab(g, land, n * 0.316f, n, Math.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right, Ring(8, u => r * (0.8f + 0.28f * Sn(u * 2 + a) + 0.14f * Sn(u * 3))), 0.012f, 0.75f, 0.014f); }
                g.Loft(brass, g.Way(24, t => { float a = 1.5708f + 0.2f + t * 3.0f; return axis * V(Cs(a) * 0.385f, Sn(a) * 0.385f, 0); }), t => new Vector2(0.024f, 0.017f), Statue.Square, V(0, 0, 1), true, 180); foreach (float m in new[] { -1f, 1 }) g.Tube(brass, axis * V(0, m * 0.30f, 0), axis * V(0, m * 0.43f, 0), 0.020f, 0.024f, 6); var foot = axis * V(-0.37f, -0.12f, 0); g.Tube(wood, foot, V(-0.42f, -0.40f, 0), 0.030f, 0.036f, 7); g.Tube(wood, g.Way(4, t => V(-0.42f, -0.40f - 0.07f * t, 0)), t => 0.09f + 0.06f * t, 9); foreach (float m in new[] { -1f, 1 }) { var u = Turn.Roll(m * 0.75f); StSlab(g, tape, V(0.05f, 0.03f, -0.328f), V(0.15f, 0.1f, -1), u * Vector3.up, StOutline(1, 0.030f, 0.105f, -0.030f, 0.105f, -0.030f, -0.105f, 0.030f, -0.105f), 0.007f, 0.95f); }
            };
        }
        /// <summary>Its own crystals, blown out of the socket: a yellow one in front, the rest torn along, glass still on them.</summary>
        [Shot("Flameblast Staff")]
        private static void StFlameblastShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.15f, 0.15f, 0.7f, 1.5f, 0.8f, 0.8f); d.Trails(Bit.Ember, 0xFFAB41, 22, 0.06f, 0.6f, 0.5f, 1).Trails(Bit.Crystal, 0xFFD547, 4, 0.06f, 0.6f, 0.4f, 0.2f, 3); d.Hits(Bit.Crystal, 0xFFD547, 9, 0.13f, 0.9f, 3, 2.2f, 7).Hits(Bit.Flame, 0xE06B31, 5, 0.26f, 0.4f, 1.5f, 1.2f, 0).Hits(Bit.Ember, 0xFFAB41, 12, 0.07f, 0.8f, 3, 2.4f, 5);
            d.Body = g =>
            {
                int pale = g.Mat(Stuff.Crystal, 0xFFC818, 1.05f, 0.8f), gold = g.Mat(Stuff.Crystal, 0xF08A10, 1, 0.8f), red = g.Mat(Stuff.Crystal, 0xD84410, 1, 0.7f), glass = g.Mat(Stuff.Chitin, 0x3C0A38, 1.1f), fire = g.Mat(Stuff.Glow, 0xFF8A28, 1, 0.9f), hot = g.Mat(Stuff.Glow, 0xFFF0A0, 1, 1.2f); StShard(g, pale, V(0, 0.24f, 0), Vector3.up, 0.115f, 0.62f, 6, 0.40f); for (int i = 0; i < 6; i++) { float a = i * Tau / 6 + 0.3f, l = i % 2 == 0 ? 0.38f : 0.28f; var w = V(Cs(a) * 0.55f, 1, Sn(a) * 0.55f).normalized; StShard(g, i % 2 == 0 ? gold : red, V(Cs(a) * 0.04f, -0.06f, Sn(a) * 0.04f) + w * (l * 0.42f), w, 0.062f, l, 5, 0.42f); StShard(g, glass, V(Cs(a + 0.5f) * 0.075f, -0.09f, Sn(a + 0.5f) * 0.075f), V(Cs(a + 0.5f) * 0.6f, 0.8f, Sn(a + 0.5f) * 0.6f), 0.056f, 0.23f, 5, 0.4f); } StStream(g, new[] { fire, hot, fire }, V(0, -0.08f, 0), V(0, -1, 0), 0.46f, 7, 0.09f, 0.070f);
            };
        }
        /// <summary>One shovelful out of a grave: earth, roots, half a skull that would rather stay, and the two worms that had just moved in.</summary>
        [Shot("Gravedigger's Shovel")]
        private static void StShovelShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.1f, 0.14f, 0.7f, 1.0f, 0.7f, -1); d.Trails(Bit.Rock, 0x5A4030, 9, 0.06f, 0.7f, 0.4f, 0.1f, 6).Trails(Bit.Mist, 0xD61A88, 4, 0.14f, 0.6f, 0.2f, 0.2f); d.Hits(Bit.Rock, 0x5A4030, 12, 0.11f, 0.9f, 2.6f, 2.6f, 9).Hits(Bit.Bone, 0xE8E4D8, 4, 0.14f, 0.9f, 2.2f, 2.6f, 8).Hits(Bit.Mist, 0xC6D831, 4, 0.30f, 0.9f, 1, 1.1f, 0);
            d.Body = g =>
            {
                g.C = 1.8f;
                int earth = g.Mat(Stuff.Stone, 0x6A4A36, 1.1f), root = g.Mat(Stuff.Wood, 0xA88058, 1.05f), bone = g.Mat(Stuff.Bone, 0xDCE4EC, 1.1f, 0.1f), eye = g.Mat(Stuff.Glow, 0xFF417D, 1, 1.3f), worm = g.Mat(Stuff.Slime, 0xE82890, 1.05f, 0.45f), worm2 = g.Mat(Stuff.Slime, 0x8CC02A, 1.05f, 0.45f), grass = g.Mat(Stuff.Leaf, 0x77B02A, 1.1f); var c = g.Clay(earth, 0.046f); c.Rough = 0.022f; c.RoughSize = 22; c.Lumps.Add(Ball(V(0, 0, 0.06f), V(0.29f, 0.24f, 0.22f), 0)); c.Lumps.Add(Ball(V(0.16f, 0.13f, 0.02f), V(0.16f, 0.13f, 0.15f), 0, 0.05f)); c.Lumps.Add(Ball(V(-0.17f, -0.12f, 0.04f), V(0.15f, 0.13f, 0.15f), 0, 0.05f)); { float fine = g.C; g.C = 1.9f; g.Skull(bone, eye, V(0, 0.22f, -0.10f), 0.185f, true); g.C = fine; }
                void Worm(int s0, Vector3 a, Vector3 b, Vector3 e, Vector3 f) { g.Tube(s0, StWay(g, 6, a, b, e, f), t => 0.044f * (t > 0.93f ? 0.6f : 0.85f + 0.2f * Sn(t * 3)) * (1 + 0.10f * Sn(t * 60)), 7); } Worm(worm, V(0.12f, -0.02f, -0.12f), V(0.27f, -0.18f, -0.14f), V(0.16f, -0.36f, -0.08f), V(0.25f, -0.56f, -0.02f)); Worm(worm2, V(-0.12f, -0.02f, -0.12f), V(-0.27f, -0.16f, -0.14f), V(-0.14f, -0.32f, -0.08f), V(-0.20f, -0.50f, -0.02f)); Worm(worm, V(-0.02f, -0.10f, -0.14f), V(0.05f, -0.28f, -0.12f), V(-0.05f, -0.44f, -0.04f), V(0.02f, -0.60f, 0)); for (int i = 0; i < 6; i++) { float a = 2.7f + i * 0.78f; var o = V(Cs(a) * 0.25f, Sn(a) * 0.20f, 0.06f); g.Tube(root, StWay(g, 2, o, o * 1.45f + V(0, 0, 0.04f), o * 1.75f + V(0.05f * Sn(i * 3), 0.05f, 0)), t => 0.017f * (1.1f - t), 5); if (i % 2 == 0) for (int k = 0; k < 3; k++) StThorn(g, grass, o * 1.02f + V(0.02f * k, 0.03f, -0.02f), (o + V(0.1f * (k - 1), 0.15f, 0)).normalized, 0.15f, 0.017f); }
            };
        }
        /// <summary>The Firebreather bites from afar: its head made of its own fire, jaws wide, horns laid back, a mane of flame for a neck.</summary>
        [Shot("Head of the Firebreather")]
        private static void StFirebreatherShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.2f, 0.14f, 0.7f, 1.3f, 0.6f, -1); d.Trails(Bit.Ember, 0xFF5A48, 20, 0.06f, 0.6f, 0.5f, 0.9f).Trails(Bit.Scale, 0x73253F, 3, 0.08f, 0.7f, 0.4f, 0.1f, 3); d.Hits(Bit.Flame, 0xCC364F, 6, 0.26f, 0.45f, 1.6f, 1.2f, 0).Hits(Bit.Tooth, 0xF0E0C0, 6, 0.10f, 0.8f, 2.8f, 2.4f, 8).Hits(Bit.Scale, 0xA82F48, 6, 0.12f, 0.9f, 2.6f, 2.2f, 7);
            d.Body = g =>
            {
                g.C = 1.75f;
                int red = g.Mat(Stuff.Slime, 0xD0324C, 1.1f, 0.35f), dark = g.Mat(Stuff.Chitin, 0x73253F, 1.2f), horn = g.Mat(Stuff.Bone, 0xF0C890, 1.15f), tooth = g.Mat(Stuff.Bone, 0xFFF4DC, 1.15f, 0.15f), fire = g.Mat(Stuff.Glow, 0xF04A50, 1, 0.8f), hot = g.Mat(Stuff.Glow, 0xFFC070, 1, 1.3f), pit = g.Mat(Stuff.Stone, 0x2A060C, 0.5f);
                // the skull from above: broad behind the eyes, a long snout; the lower jaw hangs open under it and fire comes out between
                var c = g.Clay(red, 0.036f); c.Lumps.Add(Ball(V(0, 0, -0.03f), V(0.170f, 0.165f, 0.105f), 0)); c.Lumps.Add(Cone(V(0, 0.08f, -0.05f), V(0, 0.38f, -0.06f), 0.115f, 0.070f, 0, 0.06f)); c.Lumps.Add(Ball(V(0, 0.42f, -0.065f), V(0.090f, 0.060f, 0.055f), 0, 0.03f)); c.Lumps.Add(Cone(V(0, 0.02f, 0.06f), V(0, 0.32f, 0.17f), 0.085f, 0.048f, 0, 0.04f)); foreach (float m in new[] { -1f, 1 })
                {
                    c.Lumps.Add(Cone(V(m * 0.05f, 0.20f, -0.115f), V(m * 0.14f, 0.04f, -0.110f), 0.034f, 0.048f, 0, 0.03f)); g.Tube(hot, V(m * 0.085f, 0.160f, -0.118f), V(m * 0.150f, 0.095f, -0.092f), 0.018f, 0.032f, 6); StDot(g, pit, V(m * 0.040f, 0.440f, -0.112f), 0.020f); for (int k = 0; k < 4; k++) { StThorn(g, tooth, V(m * (0.088f - 0.012f * (3 - k) * 0f - 0.004f * k), 0.18f + 0.078f * k, -0.010f), V(m * 0.25f, 0.15f, 1).normalized, k == 3 ? 0.13f : 0.085f, 0.020f); if (k < 3) StThorn(g, tooth, V(m * 0.062f, 0.13f + 0.075f * k, 0.105f + 0.02f * k), V(m * 0.2f, 0.1f, -1).normalized, 0.075f, 0.017f); }
                    g.Horn(horn, V(m * 0.11f, -0.07f, -0.08f), V(m * 0.55f, -0.8f, -0.30f).normalized, V(-m * 0.10f, -0.25f, 0), 0.36f, 0.046f, 30, 7); g.Horn(horn, V(m * 0.16f, 0, 0), V(m, -0.40f, 0).normalized, V(0, -0.5f, 0), 0.20f, 0.034f, 0, 6); var a0 = V(m * 0.15f, -0.02f, -0.02f); var tips = new[] { V(m * 0.40f, 0.02f, 0.02f), V(m * 0.42f, -0.16f, 0.02f), V(m * 0.32f, -0.30f, 0.02f) }; for (int k = 0; k < 2; k++) g.Sheet(dark, 4, 4, (u, v) => { var e = Vector3.Lerp(tips[k], tips[k + 1], u); return Vector3.Lerp(a0, e, v) + (a0 - e) * (0.20f * v * Sn(u * 3.14159f)); });
                } for (int i = 0; i < 3; i++) StThorn(g, horn, V(0, 0.02f - 0.08f * i, -0.13f + 0.01f * i), V(0, -0.7f, -0.7f), 0.12f, 0.028f); StStream(g, new[] { hot, fire }, V(0, 0.16f, 0.060f), V(0, 1, 0.12f), 0.42f, 5, 0.05f, 0.050f); StStream(g, new[] { fire, fire, hot }, V(0, -0.08f, 0.01f), V(0, -1, 0), 0.50f, 8, 0.14f, 0.075f);
            };
        }
        /// <summary>Hela's crown, thrown as a ring: black antlers turned outward round the dark that still looks at you.</summary>
        [Shot("Hela's Power")]
        private static void StHelaShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.18f, 0.8f, 1, 0.5f, 1.7f); d.Trails(Bit.Smoke, 0x12123A, 6, 0.17f, 0.6f, 0.2f, 0.2f).Trails(Bit.Glow, 0x6161DB, 8, 0.07f, 0.4f, 0.2f, 0.1f); d.Hits(Bit.Thorn, 0x20205A, 9, 0.16f, 0.8f, 3, 2, 7).Hits(Bit.Smoke, 0x12123A, 5, 0.34f, 0.9f, 1.1f, 0.8f, 0).Hits(Bit.Spark, 0x8088FF, 12, 0.07f, 0.4f, 4.4f, 1.4f, 2);
            d.Body = g =>
            {
                g.C = 1.45f;
                int black = g.Mat(Stuff.Chitin, 0x20205E, 1.15f, 0.1f), blue = g.Mat(Stuff.Slime, 0x5054E4, 1.05f, 0.6f), light = g.Mat(Stuff.Glow, 0x9098FF, 1, 1.0f), pit = g.Mat(Stuff.Stone, 0x020208, 0.3f); g.Tube(blue, g.Way(26, t => V(Cs(t * Tau) * 0.20f, Sn(t * Tau) * 0.20f, 0)), t => 0.050f, 8); StOrb(g, pit, V(0, 0, 0), 0.105f, 0.7f); StDot(g, light, V(0.02f, 0.02f, -0.075f), 0.030f); for (int i = 0; i < 3; i++) { float p = i * Tau / 3; g.Tube(light, g.Way(12, t => { float a = p + t * 2.4f, r = 0.11f + 0.07f * t; return V(Cs(a) * r, Sn(a) * r, -0.035f); }), t => 0.018f * Sn(0.2f + t * 2.8f), 5); } for (int i = 0; i < 5; i++) { float a = i * Tau / 5; Vector3 P(float r, float s) => V(Cs(a) * r - Sn(a) * s, Sn(a) * r + Cs(a) * s, 0); g.Tube(black, StWay(g, 5, P(0.22f, 0), P(0.34f, -0.05f), P(0.44f, 0.04f), P(0.58f, 0.10f)), t => 0.054f * (1.06f - 0.93f * t), 7); g.Tube(black, StWay(g, 3, P(0.33f, -0.05f), P(0.42f, -0.12f), P(0.51f, -0.12f)), t => 0.026f * (1.06f - 0.93f * t), 5); g.Tube(black, StWay(g, 3, P(0.43f, 0.03f), P(0.46f, 0.12f), P(0.44f, 0.20f)), t => 0.022f * (1.06f - 0.93f * t), 5); }
            };
        }
        /// <summary>A eucalyptus leaf, and he is still on it. He takes this better than you will.</summary>
        [Shot("KoalaPOW")]
        private static void StKoalaShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.10f, 0.4f, 0.9f, 0.5f, -1); d.Trails(Bit.Leaf, 0x89AD02, 8, 0.12f, 0.9f, 0.5f, 0.2f, 1.2f); d.Hits(Bit.Leaf, 0x89AD02, 14, 0.15f, 1.2f, 2, 2, 2.4f).Hits(Bit.Droplet, 0x20C8C0, 6, 0.08f, 0.7f, 2.2f, 2.2f, 7);
            d.Body = g =>
            {
                int leaf = g.Mat(Stuff.Leaf, 0x8CB404, 1.15f, 0.2f), vein = g.Mat(Stuff.Leaf, 0x6F8D08, 1, 0.1f), fur = g.Mat(Stuff.Fur, 0x9A9CA8, 1.1f), white = g.Mat(Stuff.Fur, 0xF0EEEA, 1.1f), nose = g.Mat(Stuff.Leather, 0x1C1A20, 1); Vector3 L(float u, float v) { float w = 0.21f * (float)Sure.Pow(Math.Max(0, Sn(0.02f + v * 3.10f)), 0.75f), x = u * 2 - 1; return V(x * w + 0.09f * Sn(v * 3.1f), -0.50f + 1.08f * v, 0.05f - 0.07f * x * x - 0.10f * Sn(v * 3.1f) * 0.3f); } g.Sheet(leaf, 9, 14, L, (u, v) => 0.86f + 0.14f * Math.Abs(u * 2 - 1)); g.Sheet(leaf, 9, 14, (u, v) => L(1 - u, v) + V(0, 0, 0.012f), (u, v) => 0.8f); g.Tube(vein, g.Way(10, t => L(0.5f, t * 0.96f) + V(0, 0, 0)), t => 0.018f * (1.15f - t), 5); for (int i = 0; i < 8; i++) { float v = 0.16f + 0.09f * i, m = i % 2 == 0 ? 0.12f : 0.88f; g.Tube(vein, L(0.5f, v), L(m, v + 0.09f), 0.010f, 0.005f, 4); } g.Tube(vein, StWay(g, 2, L(0.5f, 0), V(-0.02f, -0.58f, 0.03f), V(-0.06f, -0.64f, 0.02f)), t => 0.022f, 6);
                var b = V(0.08f, -0.04f, -0.12f); var c = g.Clay(fur, 0.032f); c.Lumps.Add(Ball(b, V(0.105f, 0.130f, 0.095f), 0)); c.Lumps.Add(Ball(b + V(0, 0.145f, -0.055f), V(0.110f, 0.095f, 0.095f), 0, 0.03f)); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Ball(b + V(m * 0.115f, 0.175f, -0.095f), V(0.060f, 0.040f, 0.060f), 0, 0.02f)); c.Lumps.Add(Cone(b + V(m * 0.075f, 0.050f, 0), b + V(m * 0.14f, 0.13f, 0.05f), 0.042f, 0.036f, 0, 0.02f)); c.Lumps.Add(Cone(b + V(m * 0.070f, -0.090f, 0), b + V(m * 0.15f, -0.15f, 0.06f), 0.050f, 0.040f, 0, 0.02f)); StDot(g, nose, b + V(m * 0.050f, 0.205f, -0.125f), 0.017f); StDot(g, white, b + V(m * 0.118f, 0.195f, -0.115f), 0.036f, 0.7f); } StDot(g, nose, b + V(0, 0.225f, -0.105f), 0.027f, 1.3f);
            };
        }
        /// <summary>Realm Missile: iron shot from Oryx's own foundry, cast by the thousand. Four tusks set into it, and the furnace is still lit inside.</summary>
        [Shot("Oppressor's Staff")]
        private static void StOppressorShot(ShotDesign d)
        {
            StFly(d, Flight.Tumble, 1.1f, 0.16f, 0.8f, 1.1f, 0.9f, 1.2f); d.Trails(Bit.Smoke, 0x2A2A30, 7, 0.16f, 0.7f, 0.2f, 0.4f).Trails(Bit.Ember, 0xD6471C, 10, 0.05f, 0.4f, 0.4f, 0.4f); d.Hits(Bit.Tooth, 0xFFFFFF, 6, 0.15f, 0.9f, 2.8f, 2.6f, 8).Hits(Bit.Scrap, 0x505C66, 8, 0.11f, 0.8f, 3, 2.2f, 8).Hits(Bit.Ember, 0xFF6A30, 10, 0.08f, 0.6f, 3, 2, 5);
            d.Body = g =>
            {
                int iron = g.Mat(Stuff.Chitin, 0x2A343E, 1.15f), plate = g.Mat(Stuff.Steel, 0xA8B8C0, 1.05f), tusk = g.Mat(Stuff.Bone, 0xFFFFFA, 1.15f, 0.15f), ember = g.Mat(Stuff.Glow, 0xE84818, 1, 1.0f), hot = g.Mat(Stuff.Glow, 0xFFC080, 1, 1.3f); StOrb(g, iron, V(0, 0, 0), 0.225f); for (int k = 0; k < 2; k++) g.Loft(plate, g.Way(22, t => k == 0 ? V(Cs(t * Tau) * 0.228f, Sn(t * Tau) * 0.228f, 0) : V(0, Cs(t * Tau) * 0.228f, Sn(t * Tau) * 0.228f)), t => new Vector2(0.036f, 0.014f), Statue.Square, k == 0 ? V(0, 0, 1) : V(1, 0, 0), true, 180); foreach (float z in new[] { -1f, 1 }) { g.Tube(ember, V(-0.105f, 0.02f, z * 0.185f), V(0.105f, 0.02f, z * 0.185f), 0.056f, 0.056f, 7); StDot(g, hot, V(0, 0.02f, z * 0.222f), 0.040f); } for (int i = 0; i < 4; i++) { float a = 0.785f + i * 1.5708f; var o = V(Cs(a), Sn(a), 0); var s = V(-Sn(a), Cs(a), 0); StDot(g, plate, o * 0.225f, 0.075f); g.Tube(tusk, StWay(g, 4, o * 0.22f, o * 0.38f + s * 0.02f, o * 0.49f + s * 0.13f, o * 0.50f + s * 0.26f), t => 0.058f * (1.04f - 0.97f * t), 7); } foreach (float m in new[] { -1f, 1 }) { StThorn(g, tusk, V(m * 0.10f, -0.05f, -0.20f), V(m * 0.3f, -0.5f, -1).normalized, 0.15f, 0.034f); StThorn(g, tusk, V(m * 0.10f, -0.05f, 0.20f), V(m * 0.3f, -0.5f, 1).normalized, 0.15f, 0.034f); }
            };
        }
        /// <summary>Of all who lie under that tree one goes each time: helm, shield and levelled sword, no feet any more, but the oath holds.</summary>
        [Shot("Spirit Staff")]
        private static void StSpiritShot(ShotDesign d)
        {
            StFly(d, Flight.Stand, 1.2f, 0.22f, 0.6f, 1.2f); d.Trails(Bit.Leaf, 0x78CC3D, 5, 0.09f, 0.8f, 0.3f, 0.2f, 0.8f).Trails(Bit.Mist, 0xBFFF3F, 8, 0.16f, 0.7f, 0.2f, 0.3f); d.Hits(Bit.Leaf, 0x78CC3D, 8, 0.13f, 1, 1.9f, 1.8f, 2).Hits(Bit.Mist, 0xBFFF3F, 6, 0.30f, 0.9f, 1, 1.2f, 0).Hits(Bit.Star, 0xF0FFC0, 6, 0.09f, 0.7f, 2.2f, 1.6f, 1);
            d.Body = g =>
            {
                int soul = g.Mat(Stuff.Slime, 0x48A414, 1.05f, 0.5f), pale = g.Mat(Stuff.Glow, 0x90E028, 1, 0.7f), white = g.Mat(Stuff.Glow, 0xC8FF50, 1, 0.9f), dark = g.Mat(Stuff.Stone, 0x1E3A0C, 0.5f), leaf = g.Mat(Stuff.Leaf, 0x2C6A18, 1.1f, 0.1f); g.Tube(soul, StWay(g, 5, V(0, 0.14f, 0), V(0, 0, 0.02f), V(0.03f, -0.20f, 0.10f), V(-0.03f, -0.36f, 0.22f), V(0.03f, -0.46f, 0.36f)), t => 0.145f * (1.02f - 0.97f * t) + 0.004f, 9); StOrb(g, soul, V(0, 0.29f, -0.02f), 0.115f, 1.1f); g.Tube(dark, V(-0.060f, 0.300f, -0.115f), V(0.060f, 0.300f, -0.115f), 0.022f, 0.022f, 5); g.Tube(dark, V(0, 0.295f, -0.122f), V(0, 0.215f, -0.115f), 0.014f, 0.012f, 5); for (int i = 0; i < 5; i++) StThorn(g, pale, V(0, 0.385f - 0.022f * i, -0.06f + 0.05f * i), V(0, 0.8f, 0.6f).normalized, 0.15f, 0.026f); foreach (float m in new[] { -1f, 1 }) StOrb(g, pale, V(m * 0.165f, 0.13f, 0), 0.075f, 0.8f); g.Tube(soul, StWay(g, 3, V(0.17f, 0.11f, 0), V(0.21f, 0.02f, -0.10f), V(0.15f, 0.05f, -0.21f)), t => 0.050f, 7); g.Tube(pale, V(0.09f, 0.05f, -0.23f), V(0.21f, 0.05f, -0.23f), 0.020f, 0.020f, 5); StEdge(g, white, pale, new[] { V(0.15f, 0.05f, -0.23f), V(0.15f, 0.05f, -0.42f), V(0.15f, 0.05f, -0.68f) }, t => 0.064f * Forge.Point(t, 0.4f), 0.022f, V(1, 0, 0)); g.Tube(soul, StWay(g, 3, V(-0.17f, 0.11f, 0), V(-0.22f, 0.02f, -0.08f), V(-0.14f, 0, -0.17f)), t => 0.048f, 7); StSlab(g, leaf, V(-0.15f, 0, -0.21f), V(-0.2f, 0, -1), Vector3.up, StOutline(0.145f, 0, 1, -0.75f, 0.75f, -0.72f, -0.15f, 0, -1.15f, 0.72f, -0.15f, 0.75f, 0.75f), 0.018f, 0.88f, 0.02f); StDot(g, pale, V(-0.155f, 0, -0.245f), 0.034f);
            };
        }
        /// <summary>A flat full heart with its point backward, for what flies toward +y.</summary>
        private static void StHeartOn(Forge g, int slot, Vector3 at, float s) { var o = new Vector2[22]; for (int k = 0; k < 22; k++) { float q = k * Tau / 22; o[21 - k] = new Vector2(16 * (float)Sure.Pow(Sn(q), 3), 13 * Cs(q) - 5 * Cs(2 * q) - 2 * Cs(3 * q) - Cs(4 * q)) * (s / 16); } StSlab(g, slot, at, V(0, 0, 1), Vector3.up, o, s * 0.24f, 0.78f, s * 0.22f); }
        /// <summary>The handfasting cord: two strands that were tied once and now fly together, knot in front, ends behind, a heart caught in the loop.</summary>
        [Shot("Staff of Adoration")]
        private static void StAdorationShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.2f, 0.15f, 0.6f, 1.1f, 0, 0.6f); d.Trails(Bit.Petal, 0xD849E1, 9, 0.10f, 1, 0.4f, 0.2f, 0.9f); d.Hits(Bit.Heart, 0xD849E1, 6, 0.16f, 1.1f, 1.7f, 2, 0.8f).Hits(Bit.Petal, 0xDEF0FF, 12, 0.12f, 1.3f, 1.9f, 1.8f, 1.8f);
            d.Body = g =>
            {
                g.C = 1.7f;
                int violet = g.Mat(Stuff.Slime, 0xB428C4, 1.05f, 0.45f), white = g.Mat(Stuff.Slime, 0xB8D0FF, 1.05f, 0.35f), heart = g.Mat(Stuff.Crystal, 0xC01070, 1, 0.7f), gold = g.Mat(Stuff.Gold, 0xF0C060, 1.05f); Vector3 Loop(float t, float m) { float a = t * Tau; return V(m * (0.085f + 0.095f * Cs(a)), 0.08f + 0.105f * Sn(a), -0.09f + 0.03f * Sn(a + (m > 0 ? 0 : 3.14159f))); } g.Tube(violet, g.Way(22, t => Loop(t, 1)), t => 0.032f, 7); g.Tube(white, g.Way(22, t => Loop(t, -1)), t => 0.032f, 7); foreach (float m in new[] { -1f, 1 }) g.Tube(m > 0 ? violet : white, g.Way(34, t => { float a = (m > 0 ? 0 : 3.14159f) + t * 11; float r = 0.052f + 0.10f * (float)Sure.Pow(t, 3); return V(Cs(a) * r, 0.16f - 0.72f * t, Sn(a) * r); }), t => 0.052f * (1.03f - 0.35f * t), 7); StDot(g, gold, V(0, 0.08f, -0.09f), 0.060f); StHeartOn(g, heart, V(0, 0.33f, 0), 0.215f); foreach (float m in new[] { -1f, 1 }) for (int k = 0; k < 3; k++) { float a = (m > 0 ? 0 : 3.14159f) + 11 + 0.5f * (k - 1); g.Tube(m > 0 ? violet : white, V(Cs(a) * 0.15f, -0.57f, Sn(a) * 0.15f), V(Cs(a) * 0.19f, -0.66f, Sn(a) * 0.19f), 0.012f, 0.006f, 4); }
            };
        }
        /// <summary>What closed round Esben closes round you: a claw of glacier ice, fingers first, with the blue spark in its palm.</summary>
        [Shot("Staff of Esben")]
        private static void StEsbenShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.2f, 0.18f, 0.6f, 1.1f, 0.5f, 0.45f); d.Trails(Bit.Flake, 0xFFFFFF, 11, 0.09f, 0.8f, 0.4f, 0, 0.8f).Trails(Bit.Crystal, 0x5EB3FF, 4, 0.06f, 0.6f, 0.3f, 0.1f, 3); d.Hits(Bit.Crystal, 0x5EB3FF, 9, 0.14f, 0.9f, 2.8f, 2.2f, 7).Hits(Bit.Feather, 0xFFFFFF, 3, 0.15f, 1.2f, 1.2f, 1.6f, 1.2f).Hits(Bit.Flake, 0xB3DCFF, 9, 0.11f, 1, 1.6f, 1, 1.5f);
            d.Body = g =>
            {
                int ice = g.Mat(Stuff.Crystal, 0x0870E8, 1, 0.5f), pale = g.Mat(Stuff.Crystal, 0x58B0FF, 1.05f, 0.45f), soul = g.Mat(Stuff.Glow, 0x40B4FF, 1, 1.4f), dark = g.Mat(Stuff.Stone, 0x0C1838, 0.5f), feather = g.Mat(Stuff.Feather, 0xF0F6FF, 1.1f, 0.1f); StDot(g, soul, V(0, 0.16f, 0), 0.095f); StDot(g, dark, V(0, 0.225f, 0), 0.052f); StShard(g, pale, V(0, -0.12f, 0), V(0, -1, 0), 0.105f, 0.52f, 7, 0.30f); for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.3f; float k = i == 4 ? 0.8f : 1; g.Tube(i % 2 == 0 ? ice : pale, new[] { StRound(a, 0.055f, -0.02f), StRound(a, 0.185f * k, 0.12f), StRound(a, 0.215f * k, 0.30f * k), StRound(a, 0.150f * k, 0.46f * k), StRound(a, 0.045f, 0.57f * k) }, t => t > 0.99f ? 0.006f : 0.060f * (1.12f - 0.55f * t), 5, true); StShard(g, i % 2 == 0 ? pale : ice, StRound(a, 0.235f * k, 0.20f), V(Cs(a), 0.35f, Sn(a)), 0.024f, 0.13f, 5, 0.3f); } for (int i = 0; i < 3; i++) { float a = i * 2.1f; StPlume(g, feather, pale, StRound(a, 0.08f, -0.20f), V(Cs(a) * 0.4f, -1, Sn(a) * 0.4f), 0.34f, 0.045f); }
            };
        }
        /// <summary>It can no longer send a beam, so it sends itself: a third of the cracked ring, spikes outward, a splinter of the lens still burning in it.</summary>
        [Shot("Staff of Extreme Prejudice")]
        private static void StPrejudiceShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.16f, 0.75f, 1.3f, 0.6f, -1); d.Trails(Bit.Spark, 0xFFD400, 16, 0.05f, 0.3f, 0.8f, 0.3f, 2).Trails(Bit.Ember, 0xFF2010, 8, 0.05f, 0.5f, 0.3f, 0.4f); d.Hits(Bit.Scrap, 0x2A2A30, 7, 0.13f, 0.9f, 3.2f, 2.2f, 8).Hits(Bit.Splinter, 0xFF3020, 10, 0.10f, 0.7f, 3.4f, 2, 7).Hits(Bit.Spark, 0xFFD400, 14, 0.07f, 0.35f, 5, 2, 4);
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x2A262C, 1.15f), red = g.Mat(Stuff.Glow, 0xFF1008, 1, 0.55f), gold = g.Mat(Stuff.Glow, 0xFFD020, 1, 1.1f), lens = g.Mat(Stuff.Crystal, 0xFF5038, 1, 0.9f), steel = g.Mat(Stuff.Steel, 0xC0C4CC, 1.1f); Vector3 P(float a, float r) => V(Cs(a) * r, Sn(a) * r - 0.20f, 0); g.Loft(black, g.Way(16, t => P(0.45f + t * 2.25f, 0.36f)), t => new Vector2(0.050f, 0.052f), Statue.Edge6, V(0, 0, 1), true, 180); foreach (float a in new[] { 0.40f, 2.75f }) StShard(g, black, P(a, 0.36f), V(-Sn(a) * (a > 1 ? 1 : -1), Cs(a) * (a > 1 ? 1 : -1), 0.2f), 0.040f, 0.19f, 4, 0.3f); for (int i = 0; i < 5; i++) { float a = 0.62f + i * 0.475f; bool big = i % 2 == 0; var o = V(Cs(a), Sn(a), 0); StEdge(g, big ? red : steel, big ? gold : steel, new[] { P(a, 0.385f), P(a, 0.385f) + o * 0.09f, P(a, 0.385f) + o * (big ? 0.33f : 0.19f) }, t => (big ? 0.066f : 0.048f) * (t < 0.1f ? 0.75f : Forge.Point(t, 0.7f)), 0.030f); if (big) StBolt(g, gold, V(0, -0.10f, 0), P(a, 0.31f), 0.015f, 3, 0.030f); } StShard(g, lens, V(0, -0.10f, 0), V(0.3f, 1, 0), 0.085f, 0.30f, 5, 0.45f); StShard(g, lens, V(0.09f, -0.20f, 0.02f), V(1, -0.4f, 0), 0.045f, 0.16f, 5, 0.45f); StDot(g, gold, V(0, -0.10f, -0.06f), 0.036f);
            };
        }
        /// <summary>The rune it dispenses is cut in stone, and the stone has a mouth. Better left unread.</summary>
        [Shot("Staff of Horrific Knowledge")]
        private static void StKnowledgeShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.0f, 0.14f, 0.7f, 1.1f, 0.6f, -1); d.Trails(Bit.Rune, 0xFFA000, 4, 0.13f, 0.8f, 0.2f, 0.3f).Trails(Bit.Rock, 0x767676, 5, 0.05f, 0.7f, 0.3f, 0, 5); d.Hits(Bit.Rock, 0x9C9C9C, 9, 0.12f, 0.9f, 2.6f, 2.6f, 9).Hits(Bit.Rune, 0xFFA000, 5, 0.20f, 1.1f, 1.4f, 1.4f, 0).Hits(Bit.Tooth, 0xF0E8D0, 5, 0.10f, 0.8f, 2.6f, 2.2f, 8);
            d.Body = g =>
            {
                int stone = g.Mat(Stuff.Stone, 0x7E7E80, 1.05f), dark = g.Mat(Stuff.Stone, 0x6E6E70, 1.1f), rune = g.Mat(Stuff.Glow, 0xFFA000, 1, 1.0f), pit = g.Mat(Stuff.Stone, 0x120C06, 0.4f), tooth = g.Mat(Stuff.Bone, 0xF4ECD4, 1.1f), eye = g.Mat(Stuff.Glow, 0xFFE8A0, 1, 1.2f); StSlab(g, stone, V(0, 0, 0), V(0, 0, 1), Vector3.up, StOutline(0.36f, 0.62f, 1.08f, 0.10f, 1.16f, -0.58f, 1.05f, -0.98f, 0.62f, -1.12f, -0.02f, -0.96f, -0.66f, -0.58f, -1.10f, 0.05f, -1.18f, 0.66f, -1.02f, 1.02f, -0.55f, 1.10f, 0.05f, 0.95f, 0.70f), 0.105f, 0.84f); void Bar(float x0, float y0, float x1, float y1, float r) { foreach (float z in new[] { -1f, 1 }) g.Tube(rune, V(x0, y0, z * 0.108f), V(x1, y1, z * 0.108f), r, r, 5); } Bar(-0.22f, 0.245f, 0.22f, 0.225f, 0.040f); Bar(-0.115f, 0.235f, -0.125f, 0, 0.034f); Bar(0.105f, 0.230f, 0.125f, 0.02f, 0.034f); StStream(g, new[] { rune, eye }, V(0, -0.33f, 0.02f), V(0, -1, 0), 0.32f, 6, 0.20f, 0.070f); foreach (float m in new[] { -1f, 1 }) { StDot(g, pit, V(m * 0.255f, 0.10f, -0.085f), 0.060f, 0.8f); StDot(g, eye, V(m * 0.255f, 0.10f, -0.122f), 0.030f, 0.8f); } g.Loft(pit, StWay(g, 4, V(-0.245f, -0.13f, -0.085f), V(0, -0.20f, -0.095f), V(0.245f, -0.13f, -0.085f)), t => new Vector2(0.030f, 0.070f * Sn(0.35f + t * 2.45f)), Statue.Circle8, V(0, 0, 1)); for (int i = 0; i < 6; i++) { float x = -0.19f + 0.076f * i, y = -0.20f + 0.9f * x * x; StThorn(g, tooth, V(x, y + 0.065f, -0.110f), V(0, -1, -0.1f), 0.085f, 0.026f); if (i < 5) StThorn(g, tooth, V(x + 0.038f, y - 0.062f, -0.110f), V(0, 1, -0.1f), 0.070f, 0.022f); } for (int i = 0; i < 4; i++) StShard(g, dark, V(0.36f * Cs(i * 1.57f + 0.7f), 0.36f * Sn(i * 1.57f + 0.7f), 0.03f), V(Cs(i * 1.57f + 0.7f), Sn(i * 1.57f + 0.7f), 0.2f), 0.048f, 0.17f, 5, 0.4f);
            };
        }
        /// <summary>The moment itself: a splash that froze as it flew. A bow of clear ice and out of it, forward, every drop with its tail.</summary>
        [Shot("Staff of Iceblast")]
        private static void StIceblastShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.16f, 0.45f, 1.1f, 0.7f, -1); d.Trails(Bit.Flake, 0xFFFFFF, 13, 0.09f, 0.8f, 0.4f, 0, 0.8f).Trails(Bit.Mist, 0xBDE9ED, 5, 0.18f, 0.7f, 0.2f, 0.1f); d.Hits(Bit.Crystal, 0x6CC6D8, 11, 0.14f, 0.9f, 3, 2.4f, 7).Hits(Bit.Flake, 0xFFFFFF, 10, 0.11f, 1, 1.8f, 1, 1.5f);
            d.Body = g =>
            {
                int ice = g.Mat(Stuff.Crystal, 0x0494B0, 1, 0.5f), pale = g.Mat(Stuff.Crystal, 0x38C8DC, 1.05f, 0.5f), white = g.Mat(Stuff.Glow, 0xFFFFFF, 1, 0.7f); Vector3 A(float t, float r) { float a = 0.42f + t * 2.30f; return V(Cs(a) * r, Sn(a) * r - 0.34f, 0); } g.Loft(ice, g.Way(20, t => A(t, 0.46f)), t => new Vector2(0.070f, 0.110f) * (0.12f + Sn(t * 3.14159f)), Statue.Edge6, V(0, 0, 1), true, 185); g.Tube(white, g.Way(18, t => A(0.06f + 0.88f * t, 0.53f) + V(0, 0, -0.02f)), t => 0.028f * Sn(0.1f + t * 2.9f), 6); for (int i = 0; i < 7; i++) { float t = (i + 0.5f) / 7, l = (0.13f + 0.17f * Sn(t * 3.14f)) * (i % 2 == 0 ? 1.15f : 0.75f); var o = A(t, 0.50f); var w = (A(t, 1.5f) - o).normalized + V(0, 0.35f, (i % 3 - 1) * 0.35f); w = w.normalized; StShard(g, i % 3 == 0 ? ice : pale, o + w * (l * 0.42f), w, 0.058f, l, 5, 0.25f); } for (int i = 0; i < 5; i++) { float t = 0.2f + 0.15f * i; var o = A(t, 0.40f); StShard(g, i % 2 == 0 ? pale : ice, o - V(0, 0.09f, 0), V(0.3f * Sn(i * 2), -1, 0), 0.026f, 0.22f, 5, 0.3f); }
            };
        }
        /// <summary>A winged seed, as big as a fist: two blades of living green turn round a nut that will be a forest where it falls.</summary>
        [Shot("Staff of Nature")]
        private static void StNatureShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.2f, 0.16f, 0.75f, 1, 0.7f, 2.2f); d.Trails(Bit.Leaf, 0x28C074, 7, 0.11f, 0.9f, 0.4f, 0.2f, 1.2f).Trails(Bit.Glow, 0x3DFF6E, 7, 0.06f, 0.6f, 0.2f, 0.2f); d.Hits(Bit.Leaf, 0x3DFF6E, 12, 0.14f, 1.2f, 2, 2.2f, 2.4f).Hits(Bit.Petal, 0xFFB060, 7, 0.11f, 1.3f, 1.6f, 2, 1.6f).Hits(Bit.Thorn, 0x8A4420, 4, 0.12f, 0.7f, 2.6f, 1.8f, 6);
            d.Body = g =>
            {
                int green = g.Mat(Stuff.Leaf, 0x3CF470, 1.15f, 0.35f), teal = g.Mat(Stuff.Leaf, 0x14A49C, 1.15f, 0.25f), vein = g.Mat(Stuff.Leaf, 0x1C7A50, 1.05f), nut = g.Mat(Stuff.Wood, 0xC06028, 1.15f), cap = g.Mat(Stuff.Wood, 0x7A3018, 1.1f), light = g.Mat(Stuff.Glow, 0xB0FFC0, 1, 1.1f); for (int s = 0; s < 2; s++) { float m = s * 2 - 1; Vector3 W(float u, float v) { float w = 0.200f * (0.35f + 0.75f * Sn(0.15f + v * 2.75f)) * (v > 0.9f ? (1 - v) / 0.1f * 0.7f + 0.3f : 1), bend = m * 0.16f * v * v; return V(m * (0.07f + 0.50f * v), bend + (u - 0.42f) * w * 1.7f * m, 0.05f * Sn(u * 3) * v - 0.07f * v); } int a = s == 0 ? green : teal; g.Sheet(a, 6, 12, W, (u, v) => 0.8f + 0.2f * u); g.Sheet(a, 6, 12, (u, v) => W(1 - u, v) + V(0, 0, 0.014f), (u, v) => 0.8f); g.Tube(vein, g.Way(10, t => W(0.08f, t * 0.97f)), t => 0.026f * (1.1f - 0.7f * t), 6); for (int i = 0; i < 6; i++) g.Tube(vein, W(0.10f, 0.15f + 0.13f * i), W(0.92f, 0.26f + 0.12f * i), 0.010f, 0.004f, 4); } StOrb(g, nut, V(0, 0, 0), 0.125f, 1.1f); g.Tube(cap, g.Way(5, t => V(0, 0.02f + 0.11f * t, 0)), t => 0.140f * (1.02f - 0.72f * t * t), 10); g.Tube(green, StWay(g, 4, V(0, -0.11f, -0.02f), V(0.03f, -0.20f, -0.04f), V(-0.02f, -0.28f, -0.05f)), t => 0.024f * (1.1f - 0.5f * t), 6); g.Leaf(green, V(-0.02f, -0.27f, -0.05f), V(-0.8f, -0.7f, -0.2f), 0.13f); g.Leaf(teal, V(-0.02f, -0.27f, -0.05f), V(0.8f, -0.7f, -0.2f), 0.12f); StDot(g, light, V(0, -0.03f, -0.125f), 0.030f);
            };
        }
        /// <summary>Molek charges, whichever way you point him: a bull's skull in fire, horns down.</summary>
        [Shot("Staff of Unholy Sacrifice")]
        private static void StSacrificeShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.25f, 0.14f, 0.75f, 1.5f, 1.1f, -1); d.Trails(Bit.Ember, 0xFF8E16, 24, 0.06f, 0.6f, 0.5f, 1).Trails(Bit.Smoke, 0x1A0A0A, 6, 0.20f, 0.8f, 0.2f, 0.7f); d.Hits(Bit.Bone, 0xF0E0D0, 6, 0.15f, 0.9f, 2.6f, 2.6f, 8).Hits(Bit.Flame, 0xEA1919, 7, 0.30f, 0.5f, 1.8f, 1.3f, 0).Hits(Bit.Droplet, 0xB00010, 8, 0.09f, 0.7f, 2.4f, 2.2f, 8);
            d.Body = g =>
            {
                int bone = g.Mat(Stuff.Bone, 0xF4DCC0, 1.15f, 0.12f), horn = g.Mat(Stuff.Chitin, 0x3A2A2C, 1.15f), red = g.Mat(Stuff.Glow, 0xEA1919, 1, 0.7f), orange = g.Mat(Stuff.Glow, 0xFF8E16, 1, 1.0f), hot = g.Mat(Stuff.Glow, 0xFFD42B, 1, 1.3f), dark = g.Mat(Stuff.Stone, 0x200806, 0.4f); var c = g.Clay(bone, 0.034f); c.Lumps.Add(Ball(V(0, 0, 0), V(0.150f, 0.130f, 0.095f), 0)); c.Lumps.Add(Cone(V(0, 0.06f, 0), V(0, 0.33f, 0.02f), 0.110f, 0.066f, 0, 0.05f)); c.Lumps.Add(Ball(V(0, 0.36f, 0.02f), V(0.082f, 0.052f, 0.055f), 0, 0.03f)); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Cone(V(m * 0.10f, -0.02f, 0), V(m * 0.20f, -0.03f, 0), 0.062f, 0.050f, 0, 0.03f)); g.Tube(dark, V(m * 0.085f, 0.055f, -0.070f), V(m * 0.120f, 0.110f, -0.050f), 0.040f, 0.030f, 7); StDot(g, hot, V(m * 0.100f, 0.082f, -0.098f), 0.026f); g.Tube(dark, V(m * 0.030f, 0.340f, -0.030f), V(m * 0.045f, 0.390f, -0.020f), 0.018f, 0.014f, 5); g.Tube(horn, StWay(g, 5, V(m * 0.19f, -0.03f, 0), V(m * 0.37f, -0.04f, -0.01f), V(m * 0.48f, 0.12f, -0.02f), V(m * 0.40f, 0.36f, -0.02f)), t => 0.062f * (1.04f - 0.96f * t), 8); g.Tube(orange, StWay(g, 3, V(m * 0.42f, -0.02f, 0.03f), V(m * 0.50f, -0.16f, 0.03f), V(m * 0.46f, -0.32f, 0.02f)), t => 0.050f * (1.03f - t), 6); } StStream(g, new[] { orange, red, hot, red }, V(0, -0.05f, 0.03f), V(0, -1, 0), 0.58f, 10, 0.18f, 0.090f);
            };
        }
        /// <summary>Killer carols: two bells on one beam, as a pair of quavers is written, holly for a tie. You hear it before you see it.</summary>
        [Shot("Staff of Yuletide Carols")]
        private static void StCarolsShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.1f, 0.14f, 0.7f, 1, 1.0f, -1); d.Trails(Bit.Note, 0x3CA018, 5, 0.15f, 0.9f, 0.4f, 0.7f).Trails(Bit.Star, 0xFFE8A0, 5, 0.06f, 0.6f, 0.2f, 0.2f); d.Hits(Bit.Note, 0x3CA018, 7, 0.20f, 1.1f, 1.7f, 1.9f, 0.6f).Hits(Bit.Leaf, 0x1B6E00, 6, 0.13f, 1, 1.9f, 1.8f, 2.4f).Hits(Bit.Droplet, 0xD01420, 5, 0.08f, 0.8f, 2.2f, 2.4f, 8);
            d.Body = g =>
            {
                int green = g.Mat(Stuff.Slime, 0x1E7C04, 1.05f, 0.35f), pale = g.Mat(Stuff.Slime, 0x3C9C28, 1.05f, 0.35f), gold = g.Mat(Stuff.Gold, 0xF0C840, 1.1f), berry = g.Mat(Stuff.Slime, 0xE01828, 1.1f, 0.3f), leaf = g.Mat(Stuff.Leaf, 0x1F8A20, 1.15f, 0.15f); foreach (float m in new[] { -1f, 1 }) { float top = 0.30f + m * 0.05f, b = -0.16f + m * 0.05f; g.Tube(gold, V(m * 0.24f, b, 0), V(m * 0.24f, top, 0), 0.026f, 0.026f, 6); var q = Turn.Roll(m * 0.22f); float[] r = { 0.178f, 0.170f, 0.120f, 0.105f, 0.070f, 0.015f }, y = { -0.26f, -0.22f, -0.13f, -0.03f, 0.03f, 0.06f }; var o = V(m * 0.24f, b, 0); var line = new Vector3[6]; for (int i = 0; i < 6; i++) line[i] = o + q * V(0, y[i], 0); g.Loft(m > 0 ? green : pale, line, t => Vector2.one * r[(int)Math.Round(t * 5)], Statue.Circle(14), Vector3.right, false, 170); g.Loft(gold, new[] { o + q * V(0, -0.262f, 0), o + q * V(0, -0.225f, 0) }, t => Vector2.one * 0.182f, Statue.Circle(14), Vector3.right, false, 175); StDot(g, gold, o + q * V(0, -0.285f, 0), 0.052f); } for (int k = 0; k < 2; k++) g.Loft(k == 0 ? gold : green, new[] { V(-0.265f, 0.245f - 0.11f * k, 0), V(0.265f, 0.345f - 0.11f * k, 0) }, t => new Vector2(0.034f, 0.030f), Statue.Square, V(0, 0, 1), true, 180); foreach (float m in new[] { -1f, 1 }) g.Sheet(leaf, 7, 7, (u, v) => { float w = 0.080f * Sn(0.12f + v * 2.95f) * (0.75f + 0.5f * Math.Abs(Sn(v * 12.5f))); return V(m * v * 0.24f, 0.36f + 0.13f * v + (u - 0.5f) * 2 * w, -0.05f - 0.03f * Math.Abs(u - 0.5f)); }); for (int i = 0; i < 3; i++) StDot(g, berry, V(0.045f * Cs(i * 2.1f + 0.5f), 0.36f + 0.045f * Sn(i * 2.1f + 0.5f), -0.085f), 0.044f);
            };
        }
        /// <summary>A hole in the world with pieces of the staff falling into it for ever. Behind it is what it has already used up.</summary>
        [Shot("Staff of annihilation")]
        private static void StAnnihilationShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.15f, 0.08f, 0.30f, 0.9f, 1.3f, 1.1f); d.Trails(Bit.Glow, 0x7BF24D, 6, 0.06f, 0.4f, 0.2f, 0).Trails(Bit.Rock, 0x4A4A50, 4, 0.06f, 0.7f, 0.4f, 0.1f, 2); d.Hits(Bit.Rock, 0x515055, 10, 0.14f, 1, 3.4f, 2.4f, 8).Hits(Bit.Spark, 0x7BF24D, 20, 0.08f, 0.45f, 6, 1.6f, 2).Hits(Bit.Ring, 0x7BF24D, 1, 0.9f, 0.4f, 0, 0, 0);
            d.Body = g =>
            {
                int pit = g.Mat(Stuff.Stone, 0x000002, 0.2f), green = g.Mat(Stuff.Glow, 0x7BF24D, 1, 1.1f), deep = g.Mat(Stuff.Glow, 0x2E9A40, 1, 0.7f), black = g.Mat(Stuff.Chitin, 0x26262C, 1.2f), grey = g.Mat(Stuff.Stone, 0x9A989C, 1.1f), violet = g.Mat(Stuff.Chitin, 0x5E3868, 1.2f); var at = V(0, 0.18f, 0); StOrb(g, pit, at, 0.165f); g.Tube(green, g.Way(24, t => at + V(Cs(t * Tau) * 0.190f, -0.02f, Sn(t * Tau) * 0.190f)), t => 0.022f, 6); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var o = V(Cs(a), 0, Sn(a)); var w = (o * 0.55f + V(0, 1, 0)).normalized; StShard(g, i % 3 == 0 ? grey : i % 3 == 1 ? black : violet, at + o * 0.265f + V(0, 0.03f * Sn(i * 2.3f), 0), w, 0.055f, 0.32f, 5, 0.42f); } for (int i = 0; i < 4; i++) { float p = i * 1.5708f; g.Tube(i % 2 == 0 ? green : deep, g.Way(14, t => { float a = p + t * 3.2f, r = 0.155f * (float)Sure.Pow(1 - t, 0.8) + 0.004f; return V(Cs(a) * r, 0.10f - 0.70f * t, Sn(a) * r); }), t => 0.050f * (1.03f - t), 6); } StShard(g, black, V(0.10f, -0.34f, 0.05f), V(0.5f, 1, 0), 0.034f, 0.12f, 5, 0.5f); StShard(g, grey, V(-0.08f, -0.48f, -0.04f), V(-0.4f, 1, 0.3f), 0.026f, 0.09f, 5, 0.5f);
            };
        }
        /// <summary>The messenger goes: a serpent of violet crystal, swimming through the air with its feathers up.</summary>
        [Shot("Staff of the Crystal Serpent")]
        private static void StCrystalSerpentShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.25f, 0.14f, 0.55f, 1.1f, 0, -1); d.Trails(Bit.Crystal, 0x6D25FF, 7, 0.07f, 0.6f, 0.3f, 0.1f, 2).Trails(Bit.Feather, 0xCB11FF, 2, 0.12f, 0.9f, 0.3f, 0.2f, 0.7f); d.Hits(Bit.Crystal, 0x6D25FF, 11, 0.13f, 0.9f, 3, 2.2f, 7).Hits(Bit.Feather, 0xCB11FF, 5, 0.17f, 1.3f, 1.7f, 1.7f, 1.4f).Hits(Bit.Tooth, 0xF8F0D8, 3, 0.10f, 0.8f, 2.6f, 2.4f, 8);
            d.Body = g =>
            {
                int violet = g.Mat(Stuff.Crystal, 0x6D25FF, 1.05f, 0.6f), pink = g.Mat(Stuff.Crystal, 0xCB11FF, 1.05f, 0.65f), gold = g.Mat(Stuff.Gold, 0xF0B030, 1.1f), fang = g.Mat(Stuff.Bone, 0xFFF8E4, 1.1f), eye = g.Mat(Stuff.Glow, 0xFFE040, 1, 1.3f), plume = g.Mat(Stuff.Feather, 0xE040C0, 1.15f, 0.2f), plume2 = g.Mat(Stuff.Feather, 0x4048F0, 1.15f, 0.2f); Vector3 B(float t) => V(0.115f * Sn(t * 9.2f) * (1 - 0.45f * t), -0.60f + 0.86f * t, 0); const int n = 15; for (int i = 0; i < n; i++) { float t = i / (float)n; var a = B(t); var b = B(t + 1f / n); float r = 0.020f + 0.084f * Sn(Math.Min(1, t * 1.25f) * 1.57f); g.Loft(i % 3 == 1 ? pink : violet, new[] { a, Vector3.Lerp(a, b, 0.35f), b + (b - a) * 0.12f }, k => Vector2.one * r * (k < 0.1f ? 0.72f : k < 0.7f ? 1.08f : 0.84f), Statue.Circle6, V(0, 0, 1), true, 185); if (i % 2 == 0 && i > 1) StThorn(g, gold, a + V(0, 0, -r * 0.8f), V(0, -0.6f, -1).normalized, 0.075f, 0.018f); }
                var h = B(1) + V(0, 0.03f, 0); g.Loft(violet, new[] { h - V(0, 0.05f, 0), h + V(0, 0.03f, 0), h + V(0, 0.13f, 0), h + V(0, 0.24f, 0) }, t => new Vector2(1, 0.70f) * (t < 0.1f ? 0.085f : t < 0.4f ? 0.142f : t < 0.8f ? 0.100f : 0.050f), Statue.Circle8, Vector3.right, true, 185); foreach (float m in new[] { -1f, 1 }) { StDot(g, eye, h + V(m * 0.092f, 0.075f, -0.064f), 0.030f); StThorn(g, fang, h + V(m * 0.045f, 0.215f, 0.02f), V(m * 0.25f, 0.8f, 0.55f).normalized, 0.12f, 0.018f); } g.Tube(pink, h + V(0, 0.22f, 0), h + V(0, 0.34f, 0.01f), 0.013f, 0.010f, 5); foreach (float m in new[] { -1f, 1 }) g.Tube(pink, h + V(0, 0.34f, 0.01f), h + V(m * 0.045f, 0.40f, 0.01f), 0.010f, 0.004f, 5); for (int i = 0; i < 7; i++) { float a = 3.14159f + 0.35f + i * 0.41f; StPlume(g, i % 2 == 0 ? plume : plume2, gold, h + V(Cs(a) * 0.07f, 0.01f + Sn(a) * 0.03f, -0.045f), V(Cs(a) * 1.1f, 0.55f + Sn(a) * 0.9f, -0.25f), 0.25f, 0.038f); }
            };
        }
        /// <summary>Morning, thrown: half a disc over its bank of cloud, rays first. Night is still red behind it.</summary>
        [Shot("Staff of the Rising Sun")]
        private static void StSunriseShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.2f, 0.16f, 0.65f, 1.6f, 1.0f, -1); d.Trails(Bit.Ember, 0xE14500, 16, 0.06f, 0.6f, 0.4f, 0.6f).Trails(Bit.Mist, 0xFFB080, 5, 0.18f, 0.7f, 0.2f, 0.2f); d.Hits(Bit.Star, 0xFFE070, 9, 0.11f, 0.8f, 2.6f, 1.8f, 2).Hits(Bit.Flame, 0xE1A100, 5, 0.26f, 0.45f, 1.6f, 1.2f, 0).Hits(Bit.Ember, 0xB22411, 12, 0.07f, 0.8f, 3, 2.4f, 5);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Glow, 0xF0A800, 1, 0.8f), pale = g.Mat(Stuff.Glow, 0xFFE840, 1, 1.2f), orange = g.Mat(Stuff.Glow, 0xE85000, 1, 0.8f), red = g.Mat(Stuff.Glow, 0xB82410, 1, 0.5f), cloud = g.Mat(Stuff.Cloth, 0xFFD0B0, 1.2f, 0.2f), face = g.Mat(Stuff.Gold, 0xC86008, 1.05f); var half = new Vector2[14]; for (int i = 0; i < 14; i++) { float a = i * 3.14159f / 13; half[i] = new Vector2(Cs(a) * 0.25f, Sn(a) * 0.25f - 0.06f); } StSlab(g, gold, V(0, 0, 0), V(0, 0, 1), Vector3.up, half, 0.045f, 0.90f, 0.03f, false); for (int i = 0; i < 9; i++) { float a = 0.12f + i * (2.90f / 8); var o = V(Cs(a), Sn(a), 0); float l = i % 2 == 0 ? 0.30f : 0.19f; StEdge(g, i % 2 == 0 ? pale : orange, i % 2 == 0 ? gold : orange, new[] { o * 0.265f - V(0, 0.05f, 0), o * (0.265f + l * 0.35f) - V(0, 0.05f, 0), o * (0.265f + l) - V(0, 0.05f, 0) }, t => 0.052f * (t < 0.1f ? 0.85f : Forge.Point(t, 0.75f)), 0.022f); } foreach (float m in new[] { -1f, 1 }) g.Tube(face, StWay(g, 3, V(m * 0.045f, 0.085f, -0.070f), V(m * 0.090f, 0.070f, -0.068f), V(m * 0.140f, 0.090f, -0.055f)), t => 0.012f, 5); g.Tube(face, StWay(g, 3, V(-0.055f, 0.025f, -0.068f), V(0, 0.008f, -0.074f), V(0.055f, 0.025f, -0.068f)), t => 0.011f, 5); var c = g.Clay(cloud, 0.044f); foreach (var (x, y, r) in new[] { (0f, -0.11f, 0.105f), (0.14f, -0.12f, 0.095f), (-0.15f, -0.115f, 0.100f), (0.27f, -0.14f, 0.070f), (-0.28f, -0.14f, 0.072f), (0.36f, -0.155f, 0.042f), (-0.37f, -0.155f, 0.044f) }) c.Lumps.Add(Ball(V(x, y, 0), V(r * 1.15f, r * 0.75f, r * 0.9f), 0, 0.03f)); StStream(g, new[] { red, orange, red }, V(0, -0.14f, 0.01f), V(0, -1, 0), 0.36f, 7, 0.20f, 0.060f);
            };
        }
        /// <summary>Razorlight: four leaves, and every one has an edge. The coin in the middle comes down heads; it always does.</summary>
        [Shot("Staff of the Saint")]
        private static void StSaintShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.1f, 0.18f, 0.8f, 1.2f, 0.4f, 2.8f); d.Trails(Bit.Spark, 0xD5FD99, 12, 0.05f, 0.5f, 0.3f, 0.3f).Trails(Bit.Leaf, 0x2AFD55, 3, 0.09f, 0.8f, 0.4f, 0.2f, 1.2f); d.Hits(Bit.Coin, 0xFFC838, 8, 0.12f, 1, 2.2f, 3, 9).Hits(Bit.Leaf, 0x2AFD55, 8, 0.13f, 1.1f, 2, 2, 2.4f);
            d.Body = g =>
            {
                int leaf = g.Mat(Stuff.Crystal, 0x08B428, 1.05f, 0.55f), rim = g.Mat(Stuff.Chitin, 0x0A4A1C, 1.05f), edge = g.Mat(Stuff.Glow, 0x40F060, 1, 0.8f), pale = g.Mat(Stuff.Glow, 0xD5FD99, 1, 0.8f), gold = g.Mat(Stuff.Gold, 0xF0B828, 1.1f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f; Vector3 P(float r, float s) => V(Cs(a) * r - Sn(a) * s, Sn(a) * r + Cs(a) * s, 0); var o = new Vector2[14]; for (int k = 0; k < 14; k++) { float q = k * Tau / 14; o[13 - k] = new Vector2(16 * (float)Sure.Pow(Sn(q), 3), 13 * Cs(q) - 5 * Cs(2 * q) - 2 * Cs(3 * q) - Cs(4 * q)) * 0.0125f; } StSlab(g, leaf, P(0.265f, 0), V(0, 0, 1), V(Cs(a), Sn(a), 0), o, 0.030f, 0.80f, 0.022f); { var o2 = new Vector2[14]; for (int k = 0; k < 14; k++) o2[k] = o[k] * 1.16f; StSlab(g, rim, P(0.268f, 0), V(0, 0, 1), V(Cs(a), Sn(a), 0), o2, 0.014f, 0.95f); } g.Loft(edge, StWay(g, 4, P(0.10f, 0.11f), P(0.26f, 0.225f), P(0.41f, 0.190f), P(0.53f, 0.05f)), t => new Vector2(0.040f * Sn(0.15f + t * 2.7f), 0.012f), Statue.Edge4, V(-Sn(a), Cs(a), 0), true, 190); g.Tube(pale, P(0.06f, 0) + V(0, 0, -0.050f), P(0.36f, 0) + V(0, 0, -0.052f), 0.016f, 0.005f, 5); } g.Loft(gold, new[] { V(0, 0, 0.070f), V(0, 0, 0.060f), V(0, 0, -0.060f), V(0, 0, -0.070f) }, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.090f : 0.100f), Statue.Circle(14), Vector3.right, false, 175); foreach (float z in new[] { -1f, 1 }) StSlab(g, pale, V(0, 0, z * 0.070f), V(0, 0, 1), Vector3.up, StStar(4, 0.066f, 0.026f), 0.010f, 0.8f);
            };
        }
        /// <summary>A small constellation: three stars that belong together, drawn with a line as the old charts do, the largest leads.</summary>
        [Shot("Starlight Crook")]
        private static void StStarlightShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.2f, 0.18f, 0.75f, 1.4f, 0, 0.8f); d.Trails(Bit.Star, 0xFFFFFF, 10, 0.06f, 0.9f, 0.3f, 0).Trails(Bit.Mist, 0xA060C0, 4, 0.18f, 0.7f, 0.2f, 0); d.Hits(Bit.Star, 0xD480BB, 9, 0.12f, 1, 2.6f, 1.2f, 0).Hits(Bit.Star, 0xFFE0B7, 7, 0.08f, 0.9f, 3.2f, 1, 0);
            d.Body = g =>
            {
                int pink = g.Mat(Stuff.Crystal, 0xD050B0, 1.05f, 0.65f), white = g.Mat(Stuff.Glow, 0xFFF0DC, 1, 1.3f), line = g.Mat(Stuff.Glow, 0xD860C0, 1, 0.8f), violet = g.Mat(Stuff.Crystal, 0x6A38C8, 1.05f, 0.6f); void Star(Vector3 o, float r, float turn) { for (int k = 0; k < 2; k++) StSlab(g, k == 0 ? pink : violet, o, k == 0 ? V(0, 0, 1) : V(1, 0, 0), V(0, 1, 0), StStar(4, r * (k == 0 ? 1 : 0.92f), r * 0.32f), r * 0.12f, 0.65f, r * 0.08f); StSlab(g, pink, o, V(0, 0, 1), V(1, 1, 0).normalized, StStar(4, r * 0.62f, r * 0.30f), r * 0.10f, 0.65f, r * 0.08f); StDot(g, white, o, r * 0.24f); } var a = V(0, 0.27f, 0); var b = V(-0.11f, -0.14f, 0.04f); var c = V(0.09f, -0.43f, -0.03f); Star(a, 0.30f, 0); Star(b, 0.185f, 0.3f); Star(c, 0.115f, 0.7f); g.Tube(line, a, b, 0.030f, 0.024f, 5); g.Tube(line, b, c, 0.024f, 0.016f, 5); g.Tube(line, c, V(-0.02f, -0.58f, 0), 0.009f, 0.004f, 5); StDot(g, white, V(-0.02f, -0.59f, 0), 0.022f);
            };
        }
        /// <summary>The Chancellor seldom does things himself. This is the hand with which he has them done: one silver finger, pointing at you.</summary>
        [Shot("Superior")]
        private static void StSuperiorShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.2f, 0.18f, 0.6f, 1.1f, 0.6f, -1); d.Trails(Bit.Glow, 0xBC33FF, 10, 0.08f, 0.5f, 0.2f, 0.1f).Trails(Bit.Mist, 0x5A1890, 4, 0.18f, 0.6f, 0.2f, 0.1f); d.Hits(Bit.Ring, 0xBC33FF, 1, 0.8f, 0.4f, 0, 0, 0).Hits(Bit.Scrap, 0xD8E8F8, 7, 0.11f, 0.8f, 3, 2.2f, 8).Hits(Bit.Crystal, 0x8716D8, 7, 0.11f, 0.9f, 2.8f, 2, 7);
            d.Body = g =>
            {
                int silver = g.Mat(Stuff.Steel, 0x6E92BC, 1.05f, 0.15f), pale = g.Mat(Stuff.Steel, 0xB4CEE8, 1.1f, 0.2f), violet = g.Mat(Stuff.Slime, 0x8716D8, 1.05f, 0.5f), light = g.Mat(Stuff.Glow, 0xD070FF, 1, 1.1f), gem = g.Mat(Stuff.Crystal, 0xBC33FF, 1, 0.9f); g.Loft(silver, StWay(g, 3, V(0, -0.20f, 0), V(0, -0.06f, 0), V(0, 0.08f, 0)), t => new Vector2(0.095f + 0.045f * Sn(t * 2.4f), 0.062f), Statue.Circle8, Vector3.right, true, 180); void Finger(Vector3[] p, float r, int s0) { for (int k = 0; k + 1 < p.Length; k++) { bool last = k + 2 == p.Length; g.Loft(k % 2 == 0 ? s0 : pale, new[] { p[k], Vector3.Lerp(p[k], p[k + 1], 0.15f), Vector3.Lerp(p[k], p[k + 1], 0.9f), p[k + 1] + (p[k + 1] - p[k]) * 0.05f }, t => Vector2.one * r * (1 - 0.09f * k) * (t < 0.1f ? 0.95f : t < 0.4f ? 1.12f : t < 0.9f ? 0.95f : last ? 0.15f : 0.8f), Statue.Circle6, Vector3.right, true, 185); } } Finger(new[] { V(0.085f, 0.07f, 0), V(0.095f, 0.25f, -0.01f), V(0.095f, 0.40f, -0.01f), V(0.090f, 0.60f, 0) }, 0.046f, silver); for (int i = 0; i < 3; i++) { float x = 0.012f - 0.072f * i; Finger(new[] { V(x, 0.07f - 0.01f * i, 0), V(x - 0.005f, 0.19f - 0.015f * i, -0.02f), V(x, 0.20f - 0.015f * i, 0.09f), V(x, 0.06f, 0.10f) }, 0.043f, silver); } Finger(new[] { V(0.125f, -0.08f, 0.02f), V(0.20f, 0.03f, 0.05f), V(0.13f, 0.13f, 0.09f), V(0.04f, 0.14f, 0.11f) }, 0.045f, silver);
                g.Tube(violet, g.Way(6, t => V(0, -0.19f - 0.20f * t, 0)), t => 0.105f + 0.09f * t * t, 10); g.Tube(pale, g.Way(18, t => V(Cs(t * Tau) * 0.198f, -0.39f, Sn(t * Tau) * 0.198f)), t => 0.020f, 6); g.Tube(pale, g.Way(14, t => V(Cs(t * Tau) * 0.112f, -0.195f, Sn(t * Tau) * 0.095f)), t => 0.020f, 6); g.Gem(gem, V(0, -0.02f, -0.070f), 0.046f, 0.11f); StStream(g, new[] { light, violet }, V(0, -0.38f, 0), V(0, -1, 0), 0.28f, 6, 0.13f, 0.050f); StDot(g, light, V(0.090f, 0.60f, 0), 0.030f);
            };
        }
        /// <summary>A missile, as the label says, of chocolate: praline nose, a pink biscuit body, wafers for fins, and it is melting.</summary>
        [Shot("Sweet Sugar Rush Staff")]
        private static void StSugarShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.2f, 0.08f, 0.35f, 0.9f, 0.6f, 1.0f); d.Trails(Bit.Droplet, 0x724038, 7, 0.07f, 0.7f, 0.3f, 0.1f, 6).Trails(Bit.Candy, 0xFF9B84, 5, 0.07f, 0.8f, 0.4f, 0.4f, 3); d.Hits(Bit.Droplet, 0x724038, 12, 0.11f, 0.8f, 2.4f, 2.4f, 8).Hits(Bit.Candy, 0xE6463A, 6, 0.12f, 1, 2.2f, 2.8f, 7).Hits(Bit.Candy, 0xFFF0E0, 5, 0.10f, 1, 2, 2.8f, 7);
            d.Body = g =>
            {
                int choco = g.Mat(Stuff.Slime, 0x7A4030, 1.1f, 0.12f), dark = g.Mat(Stuff.Slime, 0x4A2418, 1.1f), pink = g.Mat(Stuff.Slime, 0xFFA08C, 1.1f, 0.2f), cream = g.Mat(Stuff.Slime, 0xFFF4E8, 1.1f, 0.2f), wafer = g.Mat(Stuff.Wood, 0xF0B468, 1.25f), berry = g.Mat(Stuff.Slime, 0xE6362E, 1.1f, 0.3f); g.Tube(pink, StWay(g, 4, V(0, -0.36f, 0), V(0, -0.10f, 0), V(0, 0.14f, 0)), t => 0.118f, 12); g.Tube(choco, StWay(g, 5, V(0, 0.08f, 0), V(0, 0.24f, 0), V(0, 0.38f, 0), V(0, 0.50f, 0)), t => 0.142f * (float)Sure.Sqrt(Math.Max(0.004f, 1 - t * t * 0.97f)), 12); for (int i = 0; i < 6; i++) { float a = i * Tau / 6, l = 0.09f + 0.10f * Math.Abs(Sn(i * 2.2f)); g.Tube(choco, g.Way(5, t => StRound(a, 0.120f, 0.11f - l * t)), t => 0.036f + 0.012f * t * t, 6); } g.Tube(dark, g.Way(30, t => StRound(t * 13, 0.148f * (float)Sure.Sqrt(Math.Max(0.02f, 1 - t * t * 0.9f)), 0.14f + 0.31f * t)), t => 0.017f, 5); StOrb(g, berry, V(0, 0.52f, 0), 0.062f); g.Tube(cream, g.Way(28, t => StRound(t * 12, 0.118f, -0.24f + 0.26f * t)), t => 0.022f, 5); g.Ball(cream, V(0, -0.38f, 0), 0.095f, 0.6f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.4f; var o = V(Cs(a), 0, Sn(a)); StSlab(g, wafer, o * 0.17f + V(0, -0.34f, 0), V(-Sn(a), 0, Cs(a)), Vector3.up, Math.Abs(1) > 0 ? StOutline(1, 0.11f, -0.17f, 0.11f, 0.02f, 0.02f, 0.17f, -0.09f, 0.17f, -0.09f, -0.10f) : null, 0.018f, 0.92f); }
            };
        }
        /// <summary>Basilisk spit: the hook of the sting, already wet, and the acid that will do the rest streams off it.</summary>
        [Shot("Tezcacoatl's Tail")]
        private static void StTailShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.2f, 0.15f, 0.65f, 1.2f, 0.4f, 0.9f); d.Trails(Bit.Droplet, 0xE90054, 14, 0.07f, 0.7f, 0.3f, 0, 6).Trails(Bit.Bubble, 0xFF7854, 5, 0.07f, 0.7f, 0.2f, 0.6f); d.Hits(Bit.Droplet, 0xE90054, 14, 0.11f, 0.8f, 2.6f, 2.2f, 7).Hits(Bit.Scale, 0x691040, 6, 0.11f, 0.9f, 2.4f, 2.2f, 7).Hits(Bit.Bubble, 0xFF7854, 5, 0.13f, 1, 0.9f, 1, 0);
            d.Body = g =>
            {
                int acid = g.Mat(Stuff.Slime, 0xF00858, 1.05f, 0.65f), hot = g.Mat(Stuff.Glow, 0xFF8860, 1, 1.0f), deep = g.Mat(Stuff.Slime, 0xB20E4A, 1.05f, 0.4f), sting = g.Mat(Stuff.Chitin, 0x4A1230, 1.2f), pale = g.Mat(Stuff.Bone, 0xE0B8C0, 1.1f); g.Tube(sting, StWay(g, 6, V(-0.02f, 0.02f, 0), V(0.03f, 0.20f, 0), V(0.03f, 0.38f, 0), V(-0.09f, 0.60f, 0)), t => 0.082f * (1.03f - t) + 0.002f, 8); g.Tube(pale, StWay(g, 4, V(0.075f, 0.12f, -0.05f), V(0.085f, 0.28f, -0.03f), V(0.03f, 0.46f, -0.01f)), t => 0.014f * (1.1f - t), 5); var c = g.Clay(acid, 0.036f); c.Lumps.Add(Ball(V(0, 0, 0), V(0.155f, 0.165f, 0.150f), 0)); c.Lumps.Add(Cone(V(0.01f, 0.08f, 0), V(0.04f, 0.25f, 0), 0.105f, 0.060f, 0, 0.06f)); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.4f; c.Lumps.Add(Cone(V(Cs(a) * 0.06f, -0.05f, Sn(a) * 0.06f), V(Cs(a) * 0.12f, -0.28f - 0.10f * (i % 2), Sn(a) * 0.12f), 0.075f, 0.026f, 0, 0.05f)); StDot(g, i % 2 == 0 ? acid : hot, V(Cs(a) * 0.14f, -0.42f - 0.09f * (i % 2), Sn(a) * 0.14f), 0.036f, 1.4f); } g.Tube(deep, g.Way(18, t => { float a = t * 7.5f; return V(Cs(a) * 0.150f * (1 - 0.5f * t), 0.08f - 0.42f * t, Sn(a) * 0.150f * (1 - 0.5f * t)); }), t => 0.030f * (1.1f - 0.8f * t), 6); StDot(g, hot, V(0.03f, 0.03f, -0.125f), 0.052f); StDot(g, hot, V(-0.07f, -0.06f, -0.105f), 0.032f);
            };
        }
    }
}
