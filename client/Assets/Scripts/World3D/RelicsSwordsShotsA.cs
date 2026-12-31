using System;
using UnityEngine;
using RotfReborn.Magic;

namespace RotfReborn.World3D
{
    // What the untiered swords throw, A to F.
    public static partial class Sculptor
    {
        /// <summary>A click. The pointer lags, so there are three of it, the last ones half gone.</summary>
        [Shot("Admin Sword")]
        private static void SwAdminShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.15f, 0.10f, 0.3f, 0.8f, 0.5f).Trails(Bit.Page, 0xA010A8, 10, 0.07f, 0.6f, 0.3f, 0.2f).Trails(Bit.Page, 0x101014, 6, 0.07f, 0.6f, 0.3f, 0.2f).Hits(Bit.Page, 0xA010A8, 12, 0.10f, 0.9f, 3, 1.6f, 1).Hits(Bit.Page, 0x18181C, 9, 0.12f, 0.9f, 2.6f, 2, 1).Hits(Bit.Ring, 0xF0E0FF, 1, 0.5f, 0.4f, 0, 0.2f);
            d.Body = g =>
            {
                int white = g.Mat(Stuff.Bone, 0xF8F4FC, 1.1f), black = g.Mat(Stuff.Chitin, 0x141018), violet = g.Mat(Stuff.Glow, 0xA018B0, 0.8f, 0.5f), purple = g.Mat(Stuff.Chitin, 0x86108E, 1);
                string at = "0,480 300,60 135,75 215,-120 125,-160 50,40 -90,-70"; string Move(float x, float y, float q) => string.Join(" ", Array.ConvertAll(at.Split(' '), w => { var p = w.Split(','); return FormattableString.Invariant($"{float.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture) * q + x},{float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture) * q + y}"); }));
                SwLay(g, white, white, at, 0.050f, 0.020f, 0, 0.022f); foreach (float z in new[] { -0.048f, 0.048f }) SwLay(g, black, black, "8,400 235,92 98,108 176,-98 138,-114 62,86 -58,-8", 0.010f, 0.006f, z); SwLay(g, violet, purple, Move(-75, -170, 0.86f), 0.028f, 0.018f, 0.075f); SwLay(g, purple, violet, Move(-150, -325, 0.70f), 0.018f, 0.014f, 0.130f);
                for (int i = 0; i < 9; i++) { float q = i / 8f; SwBlock(g, i % 2 == 0 ? violet : black, V(-0.13f + 0.16f * Sn(i * 2.3f), -0.24f - 0.30f * q, 0.06f + 0.05f * Cs(i * 3.1f)), Vector3.one * (0.036f - 0.018f * q), 0.12f); }
            };
        }

        /// <summary>A standing stone from the forgotten age, sent through the air sideways up. It is slow. It does not need to be fast.</summary>
        [Shot("Ancient Stone Sword")]
        private static void SwStoneShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.35f, 1.2f, 0.05f, 0.25f, 0.4f, 1.0f).Trails(Bit.Rock, 0x8A8A92, 5, 0.06f, 0.7f, 0.3f, 0.1f, 5).Trails(Bit.Mist, 0xA8A8A4, 7, 0.18f, 0.7f, 0.2f, 0.1f).Circles(Bit.Rock, 0x9A9AA4, 3, 0.52f, 0.5f, 0.08f, true).Hits(Bit.Rock, 0x7C7C88, 12, 0.16f, 1, 2.8f, 3, 9).Hits(Bit.Mist, 0xB0B0AC, 6, 0.4f, 0.9f, 1.2f, 0.6f);
            d.Body = g =>
            {
                int stone = g.Mat(Stuff.Stone, 0xB8B8C0, 1.05f), dark = g.Mat(Stuff.Stone, 0x62626E, 1), cut = g.Mat(Stuff.Stone, 0x34343E, 0.9f), pale = g.Mat(Stuff.Stone, 0xD8D8DA, 1.1f), moss = g.Mat(Stuff.Fur, 0x66783C, 1);
                var slab = new[] { new Vector2(1, -0.7f), new Vector2(1.05f, 0.6f), new Vector2(0.8f, 1), new Vector2(-0.8f, 1), new Vector2(-1, 0.6f), new Vector2(-1.03f, -0.7f), new Vector2(-0.8f, -1), new Vector2(0.8f, -1) }; SwHewn(g, stone, t => V(0, -0.44f + 0.86f * t, 0.02f * Sn(t * 5)), t => new Vector2(0.215f + 0.035f * Sn(t * 6) - 0.05f * t, 0.115f), 8, 8, 0.08f, 17, 185, 0.05f, slab);
                foreach (float x in new[] { -1f, 1 }) { void Cut(string s) { var p = SwPath(s, 5, false, out _); g.Tube(cut, Array.ConvertAll(p, q => V(x * 0.121f, q.y, q.x)), t => 0.020f, 5); } Cut("-90,-250 -90,-60 90,-60 90,-250"); Cut("0,20 0,300"); Cut("-100,170 0,300 100,170"); }
                SwHewn(g, dark, t => V(0, -0.40f, Mathf.Lerp(-0.27f, 0.27f, t)), t => new Vector2(0.060f, 0.150f), 4, 6, 0.10f, 8, 180, 0.02f); foreach (var p in new[] { V(0.10f, 0.24f, 0.13f), V(-0.10f, 0.30f, 0.10f), V(0.11f, -0.30f, -0.16f), V(-0.11f, -0.12f, -0.18f) }) SwDot(g, moss, p, 0.050f, 0.6f); SwHewn(g, pale, t => V(0.05f, 0.45f + 0.05f * t, -0.08f), t => Vector2.one * 0.040f, 1, 5, 0.3f, 2);
            };
        }

        /// <summary>The tail of an evil chicken, three plumes in a grip of claw. Whoever has been hit by it checks the sky for the rest.</summary>
        [Shot("Apocalypse Feather")]
        private static void SwFeatherShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.06f, 0.35f, 0.6f, 0.2f).Trails(Bit.Feather, 0xD8F0FF, 7, 0.15f, 1.1f, 0.5f, 0.2f, 0.6f).Hits(Bit.Feather, 0xE8F8FF, 12, 0.20f, 1.4f, 2, 1.8f, 1.4f).Hits(Bit.Egg, 0xFFF4DC, 2, 0.18f, 1.1f, 1.6f, 3, 8);
            d.Body = g =>
            {
                int white = g.Mat(Stuff.Feather, 0x9CD8FF, 1.05f), pale = g.Mat(Stuff.Feather, 0x4CA0E0, 1), blue = g.Mat(Stuff.Feather, 0x1C5090, 1), quill = g.Mat(Stuff.Horn, 0x16385C), claw = g.Mat(Stuff.Horn, 0x3A3440), foot = g.Mat(Stuff.Hide, 0xF0B038, 1, 0, 0.5f);
                foreach (var (side, len, z, main) in new[] { (0f, 0.92f, 0f, white), (-0.34f, 0.76f, 0.035f, pale), (0.34f, 0.76f, 0.035f, pale) }) { float s = side, l = len, h = z; Vector3 Rib(float t) => V(s * (0.10f + 0.95f * t) * (0.55f + 0.45f * t) + 0.05f * t * t, -0.40f + l * t, h - 0.10f * Sn(t * 2.4f)); g.Tube(quill, Curve(g.N(10), Rib), t => 0.018f * (1.1f - 0.9f * t), 5); int n = 11; for (int i = 0; i < n; i++) foreach (float m in new[] { -1f, 1 }) { float t = 0.16f + 0.82f * i / (n - 1f), w = 0.165f * (float)Sure.Pow(Sn(0.12f + t * 2.95f), 0.6f); if (i == (m > 0 ? 4 : 7)) continue; Vector3 o = Rib(t), ahead = (Rib(Math.Min(1, t + 0.02f)) - Rib(t - 0.02f)).normalized, to = V(ahead.y, -ahead.x, 0) * m; g.Loft(t < 0.25f ? blue : i % 4 == 1 ? pale : main, new[] { o, o + to * (w * 0.6f) + ahead * (w * 0.28f) + V(0, 0, 0.004f * m), o + to * w + ahead * (w * 0.85f) }, u => new Vector2(0.058f * (u < 0.8f ? 1 : 0.15f), 0.008f), Statue.Edge4, ahead, false, 170); } }
                g.Tube(foot, V(0, -0.48f, 0), V(0, -0.30f, 0), 0.034f, 0.042f, 8); for (int i = 0; i < 3; i++) { float a = (i - 1) * 0.85f; g.Tube(foot, SwWay(g, 7, V(0, -0.32f, 0), V(Sn(a) * 0.12f, -0.26f, -0.06f), V(Sn(a) * 0.15f, -0.18f, -0.03f)), t => 0.026f, 6); SwSpike(g, claw, V(Sn(a) * 0.15f, -0.18f, -0.03f), V(0, 0.6f, 0.8f), Vector3.zero, 0.09f, 0.018f, 0, 5); }
            };
        }

        /// <summary>The end of the rapier itself: point, two links and a curl of its gilded cup, on the thread that will pull them home again.</summary>
        [Shot("Arcane Rapier")]
        private static void SwArcaneShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 2.4f, 1.25f, 0.14f, 0.8f, 1.0f).Trails(Bit.Spark, 0xFFFFF0, 14, 0.05f, 0.4f, 0.2f, 0).Trails(Bit.Rune, 0xD8CC80, 2, 0.12f, 0.6f, 0.2f, 0.2f).Hits(Bit.Rune, 0xF0E8A8, 5, 0.16f, 0.8f, 1.4f, 1.2f).Hits(Bit.Spark, 0xFFFFFF, 16, 0.06f, 0.35f, 4.5f, 1.2f, 3);
            d.Body = g =>
            {
                int ivory = g.Mat(Stuff.Steel, 0xFFFFF4, 0.95f), edge = g.Mat(Stuff.Steel, 0xD8D8C8, 0.8f), gold = g.Mat(Stuff.Gold, 0xE0D078, 1.05f), old = g.Mat(Stuff.Gold, 0xB0A050, 0.9f), thread = g.Mat(Stuff.Glow, 0xFFFFE8, 1, 1.0f), stone = g.Mat(Stuff.Crystal, 0xF8F0B0, 1, 0.7f);
                g.Tube(thread, Curve(g.N(16), t => V(0.012f * Sn(t * 14), -0.52f + 0.80f * t, 0.012f * Cs(t * 14))), t => 0.010f, 5); foreach (var (y0, y1, w) in new[] { (0.12f, 0.50f, 0.052f), (-0.10f, 0.10f, 0.062f), (-0.29f, -0.12f, 0.070f) }) for (int k = 0; k < 2; k++) { float a = k * 1.5708f; string o = FormattableString.Invariant($"0,{y1 * 1000} {w * 1000},{y0 * 1000 + 70} 0,{y0 * 1000} {-w * 1000},{y0 * 1000 + 70}"); SwPlate(g, ivory, edge, o, 0.020f, 0.030f, 0.002f, p => V(p.x * Cs(a) + p.z * Sn(a), p.y, -p.x * Sn(a) + p.z * Cs(a))); }
                foreach (float y in new[] { 0.112f, -0.112f }) SwTurned(g, stone, "1,-18 20,0 1,18", V(0, y, 0), null, 6, 1, null, true); for (int i = 0; i < 3; i++) { float p = i * Tau / 3; g.Tube(i == 0 ? old : gold, Curve(g.N(24), t => { float a = p + t * 7.0f, r = 0.055f + 0.135f * Sn(t * 3.0f); return V(Cs(a) * r, -0.40f + 0.34f * t, Sn(a) * r); }), t => 0.017f * (1.1f - 0.5f * t), 6); }
            };
        }

        /// <summary>Two moons on one skull, back to back. They fell from the sky over the Necropolis long ago, and Bel taught them to turn.</summary>
        [Shot("Bel's Decapitator")]
        private static void SwBelShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 2.8f, 1.2f, 0.10f, 0.45f, 0.7f, 0.6f).Trails(Bit.Mist, 0xA8C8B0, 7, 0.18f, 0.7f, 0.2f, 0.1f).Hits(Bit.Bone, 0xE8F0D4, 6, 0.16f, 1, 2.6f, 2.6f, 8).Hits(Bit.Skull, 0xD8E4C8, 1, 0.24f, 1.1f, 0.6f, 2.2f, -0.4f).Hits(Bit.Scrap, 0x7078A0, 6, 0.12f, 0.8f, 3, 2.2f, 8);
            d.Body = g =>
            {
                int bone = g.Mat(Stuff.Bone, 0xF0F6DC, 1.05f), steel = g.Mat(Stuff.Steel, 0x5C64A0, 0.95f), edge = g.Mat(Stuff.Steel, 0xD4E4E8, 0.9f), soul = g.Mat(Stuff.Glow, 0x98F8C8, 1, 0.9f), dark = g.Mat(Stuff.Chitin, 0x26242E);
                foreach (float m in new[] { -1f, 1 }) { float s = m; SwPlate(g, steel, steel, "60,-70 ~170,-90 ~270,-190 ~350,-60 ~350,80 ~270,200 ~170,95 60,70", 0.034f, 0.020f, 0.006f, p => V(s * p.z, p.y, p.x), null, 4); SwPlate(g, bone, edge, "250,-210 ~390,-150 ~470,0 ~390,240 ~190,430 -20,480 ~160,360 ~300,200 ~345,20", 0.026f, 0.040f, 0.003f, p => V(s * p.z, s * p.y, p.x), null, 5); for (int i = 0; i < 2; i++) { float a = -0.05f + i * 0.45f; SwSpike(g, bone, V(s * 0.45f * Cs(a), s * 0.45f * Sn(a), 0), V(s * Cs(a), s * Sn(a), 0), Vector3.zero, 0.085f, 0.022f, 0, 5); } }
                SwTurned(g, dark, "90,-52 120,-34 120,34 90,52", default, Vector3.forward, 10, 1, null, true); SwFace(g, bone, soul, V(0, 0.01f, -0.050f), V(0, 0, -1), 0.185f);
            };
        }

        /// <summary>A pane of sky, with a bit of cloud still on it and the first star. It fell before anybody could look up.</summary>
        [Shot("Blade of the Fallen Sky")]
        private static void SwFallenSkyShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 0.9f, 1.15f, 0.10f, 0.45f, 0.9f, 0.5f).Trails(Bit.Crystal, 0x60D0F0, 7, 0.07f, 0.7f, 0.4f, 0, 3).Trails(Bit.Mist, 0xE8F8FF, 5, 0.18f, 0.7f, 0.2f, 0.1f).Hits(Bit.Crystal, 0x30C8C8, 11, 0.15f, 0.9f, 3, 2.4f, 7).Hits(Bit.Mist, 0xF0FAFF, 6, 0.4f, 1, 1.1f, 0.7f).Hits(Bit.Star, 0xFFFFE0, 4, 0.12f, 1, 1.6f, 2, 1);
            d.Body = g =>
            {
                int sky = g.Mat(Stuff.Slime, 0x1898F0, 0.95f, 0.30f), teal = g.Mat(Stuff.Slime, 0x08A098, 0.95f, 0.25f), rim = g.Mat(Stuff.Chitin, 0x0C3458), cloud = g.Mat(Stuff.Fur, 0xFFFFFF, 1.15f), star = g.Mat(Stuff.Glow, 0xFFFFD8, 1, 1.2f);
                SwLay(g, sky, rim, "20,480 170,250 120,60 -60,30 -190,190", 0.030f, 0.022f); SwLay(g, teal, rim, "140,45 330,130 280,-140 110,-210 10,-20", 0.028f, 0.022f, 0.02f); SwLay(g, sky, rim, "-80,15 -10,-40 80,-230 -40,-450 -200,-200 -260,20", 0.030f, 0.022f, -0.01f); SwLay(g, teal, rim, "-215,170 -110,45 -270,45 -390,130", 0.026f, 0.020f, 0.03f); SwShard(g, rim, V(0.21f, 0.30f, 0), V(0.5f, 1, 0), 0.17f, 0.040f, 0.022f, 1.57f, 0.4f); SwShard(g, sky, V(0.12f, -0.30f, 0.02f), V(0.6f, -1, 0), 0.16f, 0.036f, 0.022f, 1.57f, 0.4f);
                foreach (float z in new[] { -0.045f, 0.045f }) { foreach (var (x, y, q) in new[] { (-0.10f, -0.16f, 0.070f), (-0.02f, -0.13f, 0.085f), (0.07f, -0.16f, 0.060f), (-0.15f, -0.19f, 0.048f) }) SwDot(g, cloud, V(x, y, z), q, 0.72f); for (int k = 0; k < 4; k++) { float a = k * 1.5708f; SwShard(g, star, V(0.01f, 0.26f, z), V(Cs(a), Sn(a), 0), k % 2 == 0 ? 0.085f : 0.12f, 0.020f, 0.014f, 1.57f, 0.18f); } }
            };
        }

        /// <summary>Two crystals that dance: they never touch, and never take their eyes off each other.</summary>
        [Shot("Crystal Sword")]
        private static void SwCrystalShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 2.0f, 1.2f, 0.14f, 0.6f, 1.0f, 0.2f).Trails(Bit.Crystal, 0x80F0C8, 6, 0.06f, 0.6f, 0.4f, 0.1f, 2).Trails(Bit.Spark, 0xE8FFF8, 10, 0.04f, 0.5f, 0.3f, 0.1f).Hits(Bit.Crystal, 0x38C890, 9, 0.14f, 0.9f, 3, 2.2f, 7).Hits(Bit.Crystal, 0xE0FFF4, 7, 0.10f, 0.9f, 2.6f, 2.6f, 7);
            d.Body = g =>
            {
                int green = g.Mat(Stuff.Crystal, 0x28B880, 0.9f, 0.30f), pale = g.Mat(Stuff.Crystal, 0xD8FFF0, 1.05f, 0.45f), light = g.Mat(Stuff.Glow, 0xC0FFE8, 0.9f, 0.7f);
                for (int k = 0; k < 2; k++) { float p = k * 3.1416f; Vector3 Way(float t) { float a = p + t * 3.6f; return V(Cs(a) * 0.115f, -0.46f + 0.94f * t, Sn(a) * 0.115f); } g.S.Loft(k == 0 ? green : pale, Curve(9, Way), t => new Vector2(0.070f, 0.038f) * (t < 0.75f ? 0.18f + 1.15f * t : (1.01f - t) * 4.1f), Statue.Circle6, V(Cs(p), 0, Sn(p)), t => (0, 0, 0), true, 205); for (int i = 0; i < 3; i++) { float t = 0.25f + 0.22f * i; var o = Way(t); SwShard(g, k == 0 ? pale : green, o, (Way(t + 0.05f) - o).normalized + V(o.x, 0, o.z) * 5, 0.15f, 0.028f, 0.022f, 0.5f, 0.35f); } } g.Tube(light, Curve(g.N(18), t => V(0.02f * Sn(t * 12), -0.42f + 0.74f * t, 0.02f * Cs(t * 12))), t => 0.017f * Sn(0.2f + t * 2.8f), 5);
            };
        }

        /// <summary>A test round, with a rubber cup so that nobody gets hurt. The readings say otherwise.</summary>
        [Shot("Def Test Sword")]
        private static void SwTestShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.8f, 1.05f, 0.04f, 0.2f, 0.3f, 0.3f).Trails(Bit.Page, 0xF0F0EC, 2, 0.09f, 0.8f, 0.3f, 0.3f, 1).Hits(Bit.Page, 0xF4F4F0, 7, 0.13f, 1.2f, 1.8f, 2.4f, 2).Hits(Bit.Gear, 0xB0B0B4, 2, 0.12f, 0.9f, 2, 2.6f, 8).Hits(Bit.Scrap, 0xF0D020, 4, 0.09f, 0.8f, 2.4f, 2.4f, 8);
            d.Body = g =>
            {
                int grey = g.Mat(Stuff.Steel, 0xC8C8CC, 0.85f), white = g.Mat(Stuff.Bone, 0xFAFAF6, 1.1f), rubber = g.Mat(Stuff.Leather, 0x9A9AA0, 1.1f), black = g.Mat(Stuff.Chitin, 0x18181C), yellow = g.Mat(Stuff.Cloth, 0xF4D41C, 1.05f);
                g.Tube(grey, V(0, -0.34f, 0), V(0, 0.30f, 0), 0.046f, 0.046f, 12); SwTurned(g, rubber, "50,280 ~64,320 ~90,360 ~185,440 200,470 175,470 ~80,400 1,390", default, null, 18); for (int i = 0; i < 8; i++) SwTurned(g, i % 4 == 0 ? yellow : black, "48,-6 50,0 48,6", V(0, -0.22f + i * 0.062f, 0), null, 12); SwTurned(g, white, "56,-60 60,-54 60,-6 56,0", V(0, -0.24f, 0), null, 12);
                for (int i = 0; i < 4; i++) { float a = i * 1.5708f; int k = i; SwPlate(g, k % 2 == 0 ? yellow : black, white, "40,-250 60,-190 190,-320 190,-480 40,-400", 0.014f, 0.010f, 0.006f, p => V(p.z * Cs(a) - p.x * Sn(a), p.y, p.z * Sn(a) + p.x * Cs(a))); }
            };
        }

        /// <summary>It bites, and the bite flies on: a pair of jaws with nothing behind them but hunger.</summary>
        [Shot("Demon Blade")]
        private static void SwDemonShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.15f, 0.16f, 0.55f, 1.1f, 0.3f).Trails(Bit.Ember, 0xFF5030, 12, 0.06f, 0.5f, 0.4f, 0.7f).Trails(Bit.Droplet, 0xE82018, 6, 0.06f, 0.6f, 0.3f, 0, 6).Hits(Bit.Tooth, 0xFFF080, 9, 0.13f, 0.9f, 2.8f, 2.6f, 8).Hits(Bit.Droplet, 0xE01818, 12, 0.09f, 0.7f, 2.6f, 2, 8);
            d.Body = g =>
            {
                int red = g.Mat(Stuff.Slime, 0xF03830, 1, 0.35f), dark = g.Mat(Stuff.Chitin, 0x8C1010), tooth = g.Mat(Stuff.Bone, 0xFFF468, 1.1f, 0.15f), hot = g.Mat(Stuff.Glow, 0xFFE830, 0.95f, 0.8f), maw = g.Mat(Stuff.Maw, 0x9A1420);
                foreach (float m in new[] { -1f, 1 }) { Vector3 Jaw(float t) => V(m * (0.10f + 0.26f * Sn(0.25f + t * 2.3f)), -0.34f + 0.80f * t, -0.03f * m); g.Loft(red, Curve(g.N(14), Jaw), t => new Vector2(0.080f, 0.070f) * (1.1f - 0.75f * t), Statue.Circle8, Vector3.forward); g.Tube(maw, Curve(g.N(12), t => Jaw(0.06f + 0.86f * t) - V(m * 0.050f, 0, 0)), t => 0.046f * (1.1f - 0.7f * t), 6); for (int i = 0; i < 7; i++) { float t = 0.12f + 0.80f * i / 6f; SwSpike(g, tooth, Jaw(t) - V(m * 0.06f, 0, 0), V(-m, 0.30f, 0).normalized, V(0, 0.3f, 0), (i == 5 ? 0.24f : 0.13f + 0.03f * (i % 2)), 0.030f, 0, 5); } for (int i = 0; i < 4; i++) SwSpike(g, dark, Jaw(0.15f + 0.2f * i) + V(m * 0.055f, 0, 0), V(m, -0.8f, 0).normalized, Vector3.zero, 0.15f - 0.02f * i, 0.028f, 0, 5); SwSpike(g, red, Jaw(1), V(-m * 0.35f, 1, 0).normalized, V(-m * 0.4f, 0, 0), 0.12f, 0.028f, 0, 6); SwLick(g, hot, V(m * 0.07f, -0.30f, 0), V(m * 0.25f, -1, 0).normalized, V(-m * 0.3f, 0, 0), 0.30f, 0.050f); }
                SwLick(g, hot, V(0, -0.30f, 0), V(0, 1, 0), V(0.10f, 0, 0), 0.52f, 0.040f); g.Ball(dark, V(0, -0.33f, 0), 0.105f);
            };
        }

        /// <summary>The Exalted Beam before it falls: a small sun with six wings, and a ring round it that has already decided.</summary>
        [Shot("Divinity")]
        private static void SwDivinityShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.25f, 0.24f, 0.7f, 1.5f, 1.0f).Trails(Bit.Star, 0xFFF4A0, 9, 0.08f, 0.7f, 0.3f, 0.3f).Trails(Bit.Feather, 0xFFFFFF, 3, 0.14f, 1, 0.3f, 0.2f, 0.6f).Hits(Bit.Feather, 0xFFFFFF, 7, 0.20f, 1.4f, 1.5f, 2, 1.2f).Hits(Bit.Star, 0xFFF090, 12, 0.11f, 0.8f, 3, 1.8f, 2).Hits(Bit.Glow, 0xFFFFE0, 8, 0.16f, 0.5f, 1.4f, 1.6f);
            d.Body = g =>
            {
                int sun = g.Mat(Stuff.Glow, 0xFFF8D8, 1, 1.4f), gold = g.Mat(Stuff.Gold, 0xFFE860, 1.1f), white = g.Mat(Stuff.Feather, 0xFFE850, 1.1f, 0.15f), deep = g.Mat(Stuff.Gold, 0xC07010, 0.9f), pale = g.Mat(Stuff.Feather, 0xD88A10, 1);
                g.Ball(sun, default, 0.105f); g.Ring(gold, default, V(0, 0.45f, 1).normalized, 0.185f, 0.017f); foreach (float m in new[] { -1f, 1 }) for (int w = 0; w < 3; w++) { float a = 0.95f - w * 0.95f, l = w == 1 ? 0.48f : 0.42f; var to = V(m * Cs(a), Sn(a), -0.12f + 0.12f * w).normalized; var fall = V(m * 0.10f, -1, 0) * 0.20f; int n = 6; g.Tube(gold, new[] { to * 0.09f, to * (l * 0.55f) + V(0, 0.03f, 0), to * l }, t => 0.020f * (1.1f - 0.7f * t), 5); for (int i = 0; i < n; i++) { float t = 0.25f + 0.75f * i / (n - 1f); var o = to * (l * t); var way = (fall.normalized * (1.1f - 0.7f * t) + to * (0.2f + 0.9f * t)).normalized; float len = 0.16f + 0.05f * Sn(t * 3); g.Loft(i % 2 == 0 ? white : pale, new[] { o - way * 0.02f, o + way * (len * 0.6f), o + way * len }, u => new Vector2(0.046f * (u < 0.8f ? 1 : 0.1f), 0.008f), Statue.Edge4, Vector3.Cross(way, Vector3.forward), true, 180); } }
                SwShard(g, gold, V(0, 0.10f, 0), Vector3.up, 0.40f, 0.040f, 0.030f, 1.57f, 0.2f); SwShard(g, deep, V(0, -0.10f, 0), Vector3.down, 0.34f, 0.034f, 0.026f, 1.57f, 0.2f);
            };
        }

        /// <summary>The beautiful power of bears.</summary>
        [Shot("Doctor Swordsworth")]
        private static void SwDoctorShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.10f, 0.45f, 0.5f, 0.8f).Trails(Bit.Mist, 0x8A6A44, 5, 0.18f, 0.6f, 0.3f, 0.1f).Hits(Bit.Claw, 0xF8ECD8, 3, 0.32f, 0.4f, 0.8f, 0.6f).Hits(Bit.Heart, 0xF08878, 3, 0.15f, 1.1f, 1, 2, -0.3f).Hits(Bit.Mist, 0xA88458, 5, 0.32f, 0.8f, 1.2f, 0.5f);
            d.Body = g =>
            {
                int fur = g.Mat(Stuff.Fur, 0x9A5C22, 1.1f), dark = g.Mat(Stuff.Fur, 0x5C3410, 1.05f), snout = g.Mat(Stuff.Fur, 0xE89C50, 1.1f), pink = g.Mat(Stuff.Skin, 0xF09C84, 1.05f), black = g.Mat(Stuff.Chitin, 0x0C0808), white = g.Mat(Stuff.Bone, 0xFFFFFC, 1.15f, 0.12f), red = g.Mat(Stuff.Glow, 0xF01818, 0.8f, 0.2f), claw = g.Mat(Stuff.Bone, 0xF4E8D0);
                // on all fours and in a hurry: ahead is +y, up is -z
                var b = g.Clay(fur, 0.036f); var L = b.Lumps; L.Add(Ball(V(0, -0.10f, 0), V(0.190f, 0.270f, 0.185f), 0)); L.Add(Ball(V(0, 0.09f, -0.05f), V(0.175f, 0.170f, 0.175f), 0, 0.05f)); L.Add(Ball(V(0, 0.29f, -0.085f), V(0.150f, 0.135f, 0.135f), 0, 0.03f)); foreach (float m in new[] { -1f, 1 }) { L.Add(Ball(V(m * 0.115f, 0.24f, -0.200f), V(0.058f, 0.032f, 0.058f), 0, 0.02f)); L.Add(Cone(V(m * 0.13f, 0.10f, 0.05f), V(m * 0.15f, m > 0 ? 0.30f : 0.16f, 0.22f), 0.080f, 0.066f, 0, 0.04f)); L.Add(Cone(V(m * 0.13f, -0.24f, 0.05f), V(m * 0.15f, m > 0 ? -0.36f : -0.22f, 0.22f), 0.090f, 0.070f, 0, 0.04f)); SwDot(g, pink, V(m * 0.115f, 0.275f, -0.200f), 0.034f); SwDot(g, black, V(m * 0.062f, 0.405f, -0.135f), 0.022f); for (int i = -1; i <= 1; i++) SwSpike(g, claw, V(m * 0.15f + i * 0.035f, m > 0 ? 0.35f : 0.21f, 0.255f), V(0, 1, 0.3f).normalized, Vector3.zero, 0.065f, 0.013f, 0, 4); }
                L.Add(Ball(V(0, -0.38f, -0.06f), Vector3.one * 0.055f, 0, 0.01f)); g.Ball(snout, V(0, 0.415f, -0.060f), 0.068f, 0.95f); g.Ball(black, V(0, 0.478f, -0.082f), 0.026f, 0.8f); SwDot(g, dark, V(0, 0.468f, -0.030f), 0.022f); // a cap, as doctors have
                SwTurned(g, white, "62,0 78,55 70,72 1,78", V(0, 0.215f, -0.200f), V(0, 0.12f, -1), 12, 1, null, true); foreach (bool up in new[] { true, false }) SwBlock(g, red, V(0, 0.205f, -0.281f), up ? V(0.014f, 0.044f, 0.007f) : V(0.044f, 0.014f, 0.0075f), 0.1f);
            };
        }

        /// <summary>Finesse of the high seas: a swordfish, on its way to a duel.</summary>
        [Shot("Dreadstump's Rapier")]
        private static void SwDreadstumpShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.3f, 0.04f, 0.3f, 0.5f, 0.5f).Trails(Bit.Droplet, 0xC8E0F0, 10, 0.06f, 0.6f, 0.4f, 0.4f, 5).Trails(Bit.Bubble, 0xE8F8FF, 4, 0.07f, 0.8f, 0.3f, 0.5f).Hits(Bit.Droplet, 0xC0DCF0, 13, 0.09f, 0.7f, 2.4f, 2.8f, 8).Hits(Bit.Scale, 0xD8DCE4, 6, 0.10f, 0.9f, 2.2f, 2.2f, 7);
            d.Body = g =>
            {
                int back = g.Mat(Stuff.Scale, 0x7C8494, 1.05f, 0, 0.5f), belly = g.Mat(Stuff.Scale, 0xF0F4F8, 1.1f, 0, 0.5f), fin = g.Mat(Stuff.Wing, 0xA0A8B8, 1.05f), bill = g.Mat(Stuff.Steel, 0xF0F0F4, 0.95f), eye = g.Mat(Stuff.Slime, 0x101018), gold = g.Mat(Stuff.Gold, 0xE8B840);
                Vector3 Mid(float t) => V(0.05f * Sn(t * 5 + 0.5f) * (1 - t), -0.40f + 0.62f * t, 0); g.Loft(back, Curve(g.N(16), Mid), t => new Vector2(0.075f, 0.105f) * (0.18f + 0.95f * Sn(Math.Min(1, 0.12f + t * 0.95f) * 2.6f)), Statue.Circle10, Vector3.right); g.Loft(belly, Curve(g.N(12), t => Mid(0.18f + 0.80f * t) + V(0, 0, 0.028f)), t => new Vector2(0.066f, 0.086f) * (0.18f + 0.95f * Sn(Math.Min(1, 0.2f + t * 0.85f) * 2.6f)), Statue.Circle8, Vector3.right);
                g.Tube(bill, SwWay(g, 6, V(0, 0.18f, 0), V(0, 0.34f, -0.004f), V(0, 0.58f, 0)), t => 0.034f * (1.03f - t), 7); void Fin(string o, Func<Vector3, Vector3> at) => SwPlate(g, fin, back, o, 0.007f, 0.012f, 0.003f, at, null, 4); Fin("70,120 ~210,60 ~235,-20 ~150,-10 ~100,-90 60,-160 60,60", p => V(p.x, p.y, -p.z)); Fin("30,-370 ~110,-440 230,-570 ~120,-500 ~50,-470 -50,-470 ~-120,-500 -230,-570 ~-110,-440 -30,-370", p => V(p.z, p.y, p.x)); foreach (float m in new[] { -1f, 1 }) { Fin("60,60 ~190,-40 260,-150 ~150,-90 60,-40", p => V(m * p.z, p.y, 0.04f + p.x + 0.3f * p.z)); SwDot(g, eye, V(m * 0.062f, 0.13f, -0.025f), 0.020f); SwHoop(g, gold, V(m * 0.066f, 0.13f, -0.025f), V(m, 0, 0), 0.026f, 0.006f); }
            };
        }

        /// <summary>One flake, as large as a shield, with the runes of the blade turning round it. There is no second like it. There is one more every second.</summary>
        [Shot("Enchanted Ice Blade")]
        private static void SwIceBladeShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 1.3f, 1.1f, 0.12f, 0.45f, 0.9f, 0.3f).Circles(Bit.Rune, 0x60E8F8, 3, 0.62f, -0.7f, 0.13f, true).Trails(Bit.Flake, 0xFFFFFF, 14, 0.10f, 0.9f, 0.4f, 0, 0.7f).Hits(Bit.Flake, 0xFFFFFF, 14, 0.13f, 1.1f, 2, 1.4f, 1.5f).Hits(Bit.Crystal, 0x60C8E0, 6, 0.12f, 0.9f, 2.6f, 2.2f, 7);
            d.Body = g =>
            {
                int ice = g.Mat(Stuff.Crystal, 0x68D0EC, 0.95f, 0.30f), white = g.Mat(Stuff.Crystal, 0xF0FFFF, 1.1f, 0.45f), blue = g.Mat(Stuff.Crystal, 0x3898C0, 0.85f, 0.25f), core = g.Mat(Stuff.Glow, 0xE0FFFF, 1, 1);
                for (int i = 0; i < 6; i++) { float a = i * Tau / 6; Vector3 o = V(Cs(a), Sn(a), 0), e = V(-Sn(a), Cs(a), 0); void Bar(int s, Vector3 p, Vector3 q, float w) => g.S.Loft(s, new[] { p, Vector3.Lerp(p, q, 0.88f), q }, t => new Vector2(w, w * 0.8f) * (t > 0.9f ? 0.1f : 1), Statue.Circle6, Vector3.forward, t => (0, 0, 0), true, 200); Bar(ice, o * 0.08f, o * 0.50f, 0.034f); foreach (var (at, l) in new[] { (0.21f, 0.17f), (0.34f, 0.12f) }) foreach (float m in new[] { -1f, 1 }) Bar(at < 0.3f ? white : ice, o * at, o * (at + l * 0.72f) + e * (m * l * 0.80f), 0.023f); SwLay(g, blue, white, string.Join(" ", Array.ConvertAll(new[] { (0.07f, 0f), (0.13f, 0.055f), (0.21f, 0f), (0.13f, -0.055f) }, p => FormattableString.Invariant($"{(o.x * p.Item1 + e.x * p.Item2) * 1000},{(o.y * p.Item1 + e.y * p.Item2) * 1000}"))), 0.040f, 0.020f); } SwTurned(g, white, "70,-45 95,0 70,45", default, Vector3.forward, 6, 1, null, true); foreach (float z in new[] { -1f, 1 }) SwJewel(g, core, -1, V(0, 0, z * 0.035f), V(0, 0, z), 0.055f, 0.6f, 6);
            };
        }

        /// <summary>The knot of three triangles that opened the bridge. It still turns like a key in a lock that is not there, and a little of the seven colours runs along it.</summary>
        [Shot("Enchanted Uru Sword")]
        private static void SwUruShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 1.0f, 1.15f, 0.12f, 0.5f, 0.9f, 0.5f).Trails(Bit.Spark, 0x80D8FF, 12, 0.05f, 0.5f, 0.3f, 0.1f).Trails(Bit.Rune, 0x5898E8, 3, 0.13f, 0.8f, 0.2f, 0.3f).Hits(Bit.Rune, 0x78C8FF, 7, 0.19f, 1, 1.6f, 1.4f).Hits(Bit.Scrap, 0x5C1838, 6, 0.12f, 0.8f, 2.8f, 2.4f, 8).Hits(Bit.Spark, 0x90E0FF, 14, 0.06f, 0.35f, 4.5f, 1.6f, 4);
            d.Body = g =>
            {
                int uru = g.Mat(Stuff.Chitin, 0x5C1444), wine = g.Mat(Stuff.Chitin, 0x9C2434), blue = g.Mat(Stuff.Glow, 0x58A8F8, 0.9f, 0.6f), pale = g.Mat(Stuff.Glow, 0xB0E8FF, 0.95f, 0.8f); int[] bow = { 0xF03838, 0xF8A030, 0xF0F048, 0x48E058, 0x48C8F8, 0x5058F0, 0xB048E8 };
                for (int k = 0; k < 3; k++) { float turn = k * Tau / 3 + 1.5708f; var c = V(Cs(turn), Sn(turn), 0) * 0.185f; Vector3 Corner(int i) { float a = turn + (i % 3) * Tau / 3; return c + V(Cs(a), Sn(a), 0) * 0.262f; } for (int i = 0; i < 3; i++) { Vector3 p = Corner(i), q = Corner(i + 1); var mid = Vector3.Lerp(p, q, 0.5f); float up = 0.035f; g.S.Loft(k == 1 ? wine : uru, new[] { p + V(0, 0, up), mid - V(0, 0, up), q + V(0, 0, up) }, t => new Vector2(0.034f, 0.030f), Statue.Square, Vector3.forward, t => (0, 0, 0), true, 190); g.Tube(k == 0 ? pale : blue, new[] { p + V(0, 0, up - 0.048f), mid - V(0, 0, up + 0.046f), q + V(0, 0, up - 0.048f) }, t => 0.011f, 4); SwTurned(g, wine, "30,-52 50,-30 50,30 30,52", p + V(0, 0, up), Vector3.forward, 6, 1, null, true); } }
                for (int i = 0; i < 7; i++) { float a = i * Tau / 7; SwJewel(g, g.Mat(Stuff.Glow, bow[i], 0.9f, 0.7f), -1, V(Cs(a) * 0.075f, Sn(a) * 0.075f, -0.02f), V(0, 0, -1), 0.026f, 0.7f, 6); } SwTurned(g, uru, "95,-26 112,-14 112,14 95,26", default, Vector3.forward, 14);
            };
        }

        /// <summary>What wore the fang comes for it: a wolf's head of rose ice, howling, its mane blown to splinters.</summary>
        [Shot("Fang of Frost")]
        private static void SwFangShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.14f, 0.5f, 1.0f, 0.3f).Trails(Bit.Crystal, 0xF8A8D0, 7, 0.08f, 0.7f, 0.4f, 0, 2).Trails(Bit.Mist, 0xF8D8EC, 6, 0.18f, 0.7f, 0.2f, 0.1f).Hits(Bit.Crystal, 0xE81880, 11, 0.14f, 0.9f, 3, 2.4f, 7).Hits(Bit.Tooth, 0xFFF0F8, 5, 0.12f, 0.9f, 2.6f, 2.4f, 8).Hits(Bit.Flake, 0xFFE8F4, 8, 0.10f, 1, 1.6f, 1, 1.5f);
            d.Body = g =>
            {
                int rose = g.Mat(Stuff.Crystal, 0xF01080, 0.9f, 0.28f), pale = g.Mat(Stuff.Crystal, 0xFFB8DC, 1.05f, 0.40f), frost = g.Mat(Stuff.Crystal, 0xFFF0F8, 1.1f, 0.4f), tooth = g.Mat(Stuff.Bone, 0xFFFFFF, 1.1f), eye = g.Mat(Stuff.Glow, 0xFFFFFF, 1, 1.4f), dark = g.Mat(Stuff.Crystal, 0x98085C, 0.8f, 0.15f);
                // cut in facets, not modelled: ahead +y, up -z
                Vector3 P(float x, float y, float z) => V(x * 1.12f, (y > 0.10f ? 0.10f + (y - 0.10f) * 0.72f : y) + 0.06f, -z * 1.12f); SwHewn(g, rose, t => P(0, -0.12f + 0.26f * t, 0.03f), t => new Vector2(0.150f, 0.165f) * (t > 0.8f ? 0.82f : 1), 3, 7, 0.06f, 3, 200, 0.02f); SwHewn(g, rose, t => P(0, 0.10f + 0.36f * t, 0.05f + 0.045f * t), t => new Vector2(0.088f, 0.112f) * (1.08f - 0.48f * t), 3, 6, 0.05f, 5, 205, 0.05f); SwHewn(g, dark, t => P(0, 0.06f + 0.33f * t, -0.09f - 0.115f * t), t => new Vector2(0.044f, 0.074f) * (1.05f - 0.5f * t), 3, 5, 0.05f, 7, 200, 0.05f);
                foreach (float m in new[] { -1f, 1 }) { SwShard(g, pale, P(m * 0.085f, -0.05f, 0.13f), V(m * 0.35f, -0.30f, -1), 0.34f, 0.085f, 0.040f, 0.4f, 0.3f); SwDot(g, eye, P(m * 0.105f, 0.10f, 0.105f), 0.024f); for (int i = 0; i < 4; i++) { SwSpike(g, tooth, P(m * (0.036f + 0.012f * (3 - i)), 0.44f - 0.075f * i, 0.035f), V(0, 0, 1), Vector3.zero, i == 1 ? 0.13f : 0.07f, 0.017f, 0, 4); SwSpike(g, tooth, P(m * (0.028f + 0.011f * (3 - i)), 0.37f - 0.070f * i, -0.165f + 0.022f * i), V(0, 0, -1), Vector3.zero, i == 1 ? 0.10f : 0.055f, 0.014f, 0, 4); } } SwDot(g, dark, P(0, 0.49f, 0.105f), 0.028f);
                var r = new System.Random(6); for (int i = 0; i < 26; i++) { float a = i * 2.4f; SwShard(g, i % 3 == 0 ? frost : i % 3 == 1 ? pale : rose, P(Cs(a) * 0.13f, -0.06f - 0.004f * i, 0.03f + Sn(a) * 0.13f), V(Cs(a) * 0.55f, -1, -Sn(a) * 0.55f), 0.24f + 0.20f * (float)r.NextDouble(), 0.036f, 0.024f, a, 0.3f); }
            };
        }

        /// <summary>So hot, it's cool: a bomb of ice with a live coal inside, and a fuse. Both are winning.</summary>
        [Shot("Frostbite")]
        private static void SwFrostbiteShot(ShotDesign d)
        {
            SwShot(d, Flight.Tumble, 0.8f, 1.0f, 0.14f, 0.4f, 1.0f, 1.0f).Trails(Bit.Flake, 0xFFFFFF, 10, 0.09f, 0.9f, 0.4f, 0, 0.7f).Trails(Bit.Ember, 0xFF8038, 7, 0.05f, 0.4f, 0.5f, 0.8f).Hits(Bit.Crystal, 0x88FFF0, 14, 0.17f, 1, 3.4f, 2.8f, 7).Hits(Bit.Ember, 0xFF6828, 12, 0.08f, 0.8f, 3, 2.6f, 5).Hits(Bit.Mist, 0xE8FFFC, 6, 0.4f, 1, 1.3f, 0.6f);
            d.Body = g =>
            {
                int ice = g.Mat(Stuff.Crystal, 0x70F8E8, 0.95f, 0.22f), white = g.Mat(Stuff.Crystal, 0xF4FFFF, 1.1f, 0.35f), coal = g.Mat(Stuff.Glow, 0xFF5418, 0.95f, 0.9f), iron = g.Mat(Stuff.Steel, 0xD0D8E0, 0.9f), rope = g.Mat(Stuff.Cloth, 0xC8B898), spark = g.Mat(Stuff.Glow, 0xFFD060, 1, 1.4f), rock = g.Mat(Stuff.Rock, 0x3A2420);
                g.Ball(coal, V(0, -0.06f, 0), 0.215f); for (int i = 0; i < 12; i++) { float y = 1 - (i + 0.5f) / 6f, q = (float)Sure.Sqrt(Math.Max(0, 1 - y * y)), a = i * 2.4f; var o = V(Cs(a) * q, y, Sn(a) * q); if (i == 0) continue; g.S.Loft(i % 3 == 0 ? white : ice, new[] { V(0, -0.06f, 0) + o * 0.15f, V(0, -0.06f, 0) + o * 0.27f, V(0, -0.06f, 0) + o * 0.345f }, t => Vector2.one * (t < 0.3f ? 0.085f : t < 0.8f ? 0.128f : 0.070f), Statue.Circle(5 + i % 2), V(o.y, o.z, o.x), t => (0, 0, 0), true, 205); }
                SwTurned(g, iron, "78,200 98,215 98,290 78,300", default, null, 8, 1, null, true); g.Tube(rope, SwWay(g, 9, V(0, 0.28f, 0), V(0.02f, 0.37f, 0.02f), V(0.09f, 0.42f, 0), V(0.13f, 0.40f, -0.03f)), t => 0.020f, 6); for (int i = 0; i < 6; i++) { float a = i * 1.05f; SwShard(g, spark, V(0.135f, 0.40f, -0.03f), V(Cs(a) + 0.4f, Sn(a) * 0.9f, Sn(i * 2)), 0.10f, 0.014f, 0.014f, 0.5f, 0.3f); } for (int i = 0; i < 5; i++) { float a = i * 1.26f + 0.5f; SwShard(g, white, V(Cs(a) * 0.24f, -0.20f, Sn(a) * 0.24f), V(Cs(a) * 0.3f, -1, Sn(a) * 0.3f), 0.20f, 0.034f, 0.030f, 0.5f, 0.15f); }
            };
        }
    }
}
