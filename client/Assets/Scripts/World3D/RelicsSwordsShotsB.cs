using System;
using UnityEngine;
using RotfReborn.Magic;

namespace RotfReborn.World3D
{
    // What the untiered swords throw, G to Sk.
    public static partial class Sculptor
    {
        /// <summary>Thought, or Memory; nobody has ever told them apart at that speed. A raven of the Allfather's gold with the spear's point for a beak.</summary>
        [Shot("Gungnir")]
        private static void SwGungnirShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.3f, 0.12f, 0.7f, 1.0f, 0.4f).Trails(Bit.Feather, 0xE8A850, 5, 0.13f, 1, 0.4f, 0.1f, 0.7f).Trails(Bit.Rune, 0x60D8F8, 3, 0.11f, 0.7f, 0.2f, 0.2f).Hits(Bit.Feather, 0xF8D060, 8, 0.18f, 1.3f, 2, 1.8f, 1.5f).Hits(Bit.Rune, 0x70E0FF, 5, 0.18f, 0.9f, 1.5f, 1.4f).Hits(Bit.Spark, 0xFFE890, 12, 0.06f, 0.35f, 4.5f, 1.5f, 4);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xF8CC58, 1.05f), feather = g.Mat(Stuff.Feather, 0xE8A850, 1.05f), bright = g.Mat(Stuff.Feather, 0xFFDC78, 1.1f), dark = g.Mat(Stuff.Feather, 0x8A3C28, 1), steel = g.Mat(Stuff.Gold, 0xFFF0B8, 1.15f), cyan = g.Mat(Stuff.Glow, 0x48E0FF, 1, 1.1f);
                g.Loft(feather, Curve(g.N(12), t => V(0, -0.24f + 0.50f * t, 0.01f)), t => new Vector2(0.072f, 0.066f) * (0.30f + 0.85f * Sn(0.25f + t * 2.5f)), Statue.Circle8, Vector3.right); g.Ball(bright, V(0, 0.235f, -0.02f), 0.062f); SwPlate(g, steel, gold, SwBoth("0,560 24,440 52,350 30,270 0,240"), 0.022f, 0.022f, 0.002f, p => V(p.z, p.y, p.x - 0.02f)); foreach (float m in new[] { -1f, 1 })
                {
                    SwDot(g, cyan, V(m * 0.045f, 0.255f, -0.055f), 0.017f); Vector3 Arm(float t) => V(m * (0.05f + 0.43f * t), 0.10f + 0.10f * Sn(t * 2.6f) - 0.12f * t * t, -0.03f - 0.05f * Sn(t * 3.1f)); g.Tube(gold, Curve(g.N(8), Arm), t => 0.028f * (1.1f - 0.7f * t), 6); for (int i = 0; i < 9; i++) { float t = 0.05f + 0.95f * i / 8f, l = 0.21f + 0.10f * t; var o = Arm(t); var way = V(m * (0.10f + 0.75f * t * t), -1, 0.05f).normalized; g.Loft(i % 3 == 2 ? dark : i % 3 == 0 ? bright : feather, new[] { o, o + way * (l * 0.6f), o + way * l }, u => new Vector2(0.036f * (u < 0.8f ? 1 : 0.12f), 0.009f), Statue.Edge4, Vector3.Cross(way, Vector3.forward), true, 175); }
                } for (int i = 0; i < 5; i++) { float a = (i - 2) * 0.22f; var way = V(Sn(a), -Cs(a), 0); g.Loft(i % 2 == 0 ? feather : dark, new[] { V(0, -0.20f, 0.01f), V(0, -0.20f, 0.01f) + way * 0.16f, V(0, -0.20f, 0.01f) + way * 0.27f }, u => new Vector2(0.036f * (u < 0.8f ? 1 : 0.4f), 0.009f), Statue.Edge4, Vector3.Cross(way, Vector3.forward), true, 175); } SwJewel(g, cyan, gold, V(0, 0.05f, -0.062f), V(0, 0, -1), 0.032f, 0.6f, 6);
            };
        }

        /// <summary>The lesson itself: an iron fist, sent ahead, with a yard of chain to remember it by.</summary>
        [Shot("Henchman's Claymore")]
        private static void SwHenchmanShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.05f, 0.3f, 0.4f, 1.0f).Trails(Bit.Spark, 0xFFE8C8, 8, 0.05f, 0.3f, 0.6f, 0.3f, 3).Hits(Bit.Scrap, 0xC8D4D8, 8, 0.13f, 0.9f, 3, 2.8f, 9).Hits(Bit.Star, 0xFFF0A0, 6, 0.11f, 0.8f, 1.6f, 2, 0).Hits(Bit.Rock, 0x707880, 5, 0.11f, 0.9f, 2.6f, 2.8f, 9);
            d.Body = g =>
            {
                int steel = g.Mat(Stuff.Steel, 0xC4D0D4, 0.85f), pale = g.Mat(Stuff.Steel, 0xF4FAFA, 0.95f), dark = g.Mat(Stuff.Steel, 0x58646C, 0.85f), hide = g.Mat(Stuff.Leather, 0x2A2628), ember = g.Mat(Stuff.Crystal, 0xE84818, 0.95f, 0.6f);
                SwBlock(g, steel, V(0, 0.18f, 0.02f), V(0.205f, 0.150f, 0.120f), 0.20f); for (int i = 0; i < 4; i++) { float x = -0.150f + i * 0.100f; g.Tube(i % 2 == 0 ? pale : steel, SwWay(g, 8, V(x, 0.25f, -0.100f), V(x, 0.42f, -0.095f), V(x, 0.445f, 0.040f), V(x, 0.30f, 0.105f)), t => 0.058f, 6); SwSpike(g, dark, V(x, 0.33f, -0.150f), V(0, 0.4f, -1), Vector3.zero, 0.11f, 0.030f); SwTurned(g, dark, "52,-10 60,0 52,10", V(x, 0.40f, -0.10f), V(0, 1, 0), 8); } g.Tube(steel, SwWay(g, 8, V(0.20f, 0.06f, 0.05f), V(0.245f, 0.20f, 0.11f), V(0.14f, 0.33f, 0.165f), V(0.00f, 0.34f, 0.170f)), t => 0.056f, 7); SwPlate(g, pale, dark, "-150,60 150,60 170,180 90,240 -90,240 -170,180", 0.018f, 0.020f, 0.006f, p => V(p.z, p.y, p.x - 0.125f)); SwJewel(g, ember, dark, V(0, 0.15f, -0.142f), V(0, 0, -1), 0.045f, 0.6f, 6);
                SwTurned(g, dark, "150,-60 165,-20 150,40", V(0, 0.02f, 0.01f), null, 12, 1); SwTurned(g, steel, "210,-230 ~150,-90 140,10", V(0, 0.02f, 0.01f), null, 12); SwTurned(g, hide, "110,-240 110,-100", V(0, 0.02f, 0.01f), null, 10); for (int i = 0; i < 5; i++) { var c = V(0.03f * Sn(i * 1.4f), -0.25f - 0.068f * i, 0.01f); g.Loft(i % 2 == 0 ? pale : dark, Curve(9, t => c + V(i % 2 == 0 ? Cs(t * Tau) * 0.030f : 0, Sn(t * Tau) * 0.050f, i % 2 == 0 ? 0 : Cs(t * Tau) * 0.030f)), t => Vector2.one * 0.012f, Statue.Edge4, i % 2 == 0 ? Vector3.forward : Vector3.right); }
            };
        }

        /// <summary>One of the infinite keys. It has decided that you are a lock, and it is not particular about which way round it goes in.</summary>
        [Shot("Keychain Cutlass")]
        private static void SwKeysShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 2.2f, 1.1f, 0.08f, 0.4f, 0.7f, 0.2f).Circles(Bit.Key, 0xE8C850, 3, 0.62f, 1.1f, 0.13f).Trails(Bit.Spark, 0xFFD870, 8, 0.05f, 0.4f, 0.3f, 0.2f).Hits(Bit.Key, 0xF8E070, 8, 0.16f, 1, 2.6f, 2.8f, 8).Hits(Bit.Key, 0xC8C8D0, 5, 0.14f, 1, 2.4f, 3, 8).Hits(Bit.Gear, 0xC04028, 2, 0.12f, 0.9f, 2, 2.6f, 8);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xFFE070, 1.05f), deep = g.Mat(Stuff.Gold, 0xE8A818, 0.95f), red = g.Mat(Stuff.Crystal, 0xE01010, 0.9f, 0.30f), dark = g.Mat(Stuff.Chitin, 0x30080C), eye = g.Mat(Stuff.Glow, 0xFFF0B0, 0.95f, 0.8f);
                // a bow of three red rings, a grinning collar, a stem and four teeth
                foreach (var (x, y, r) in new[] { (0f, 0.36f, 0.105f), (-0.135f, 0.215f, 0.095f), (0.135f, 0.215f, 0.095f) }) { float cx = x, cy = y, q = r; g.Loft(red, Curve(g.N(18), t => V(cx + Cs(t * Tau) * q, cy + Sn(t * Tau) * q, 0)), t => new Vector2(0.036f, 0.034f), Statue.Circle6, Vector3.forward, true, 190); SwTurned(g, deep, "1,-16 34,0 1,16", V(x, y, 0), Vector3.forward, 6, 1, null, true); } SwTurned(g, deep, "52,60 80,85 86,140 60,170 44,175", default, null, 8, 1, null, true); foreach (float z in new[] { -1f, 1 }) foreach (float m in new[] { -1f, 1 }) { SwDot(g, dark, V(m * 0.030f, 0.125f, z * 0.076f), 0.022f); SwDot(g, eye, V(m * 0.030f, 0.127f, z * 0.092f), 0.009f); }
                g.Tube(gold, V(0, 0.08f, 0), V(0, -0.48f, 0), 0.044f, 0.038f, 8); foreach (float y in new[] { 0.02f, -0.12f }) SwTurned(g, deep, "44,-14 58,0 44,14", V(0, y, 0), null, 8); SwLay(g, gold, deep, "20,-200 190,-200 190,-255 120,-255 120,-290 170,-290 170,-340 90,-340 90,-385 200,-385 200,-460 20,-460", 0.036f, 0.012f, 0, 0.016f); SwSpike(g, deep, V(0, -0.46f, 0), Vector3.down, Vector3.zero, 0.09f, 0.036f);
            };
        }

        /// <summary>The last letter, and what it has to say. The red point in the middle is the full stop.</summary>
        [Shot("Omega Ancient Sword")]
        private static void SwOmegaShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.18f, 0.6f, 1.1f, 1.0f).Trails(Bit.Rune, 0xB048E0, 4, 0.14f, 0.8f, 0.2f, 0.2f).Trails(Bit.Crystal, 0x8020B0, 5, 0.07f, 0.7f, 0.4f, 0, 2).Hits(Bit.Rock, 0x34343E, 8, 0.14f, 1, 2.8f, 2.8f, 9).Hits(Bit.Crystal, 0xC848F0, 10, 0.14f, 0.9f, 3, 2.4f, 7).Hits(Bit.Rune, 0xE070FF, 4, 0.20f, 1, 1.2f, 1.6f);
            d.Body = g =>
            {
                int stone = g.Mat(Stuff.Stone, 0x3C3C4C, 1.1f), violet = g.Mat(Stuff.Crystal, 0xA030D0, 0.9f, 0.35f), bright = g.Mat(Stuff.Crystal, 0xE888FF, 1.05f, 0.5f), red = g.Mat(Stuff.Glow, 0xF02848, 1, 1.0f), line = g.Mat(Stuff.Glow, 0xD050FF, 0.9f, 0.7f), dark = g.Mat(Stuff.Chitin, 0x1C1826);
                var way = SwWay(g, 26, V(0.40f, -0.36f, 0), V(0.17f, -0.36f, 0), V(0.17f, -0.27f, 0), V(0.345f, -0.02f, 0), V(0.26f, 0.23f, 0), V(0, 0.33f, 0), V(-0.26f, 0.23f, 0), V(-0.345f, -0.02f, 0), V(-0.17f, -0.27f, 0), V(-0.17f, -0.36f, 0), V(-0.40f, -0.36f, 0)); g.Loft(stone, way, t => new Vector2(0.070f, 0.062f), new[] { new Vector2(1, 0.55f), new Vector2(0.55f, 1), new Vector2(-0.55f, 1), new Vector2(-1, 0.55f), new Vector2(-1, -0.55f), new Vector2(-0.55f, -1), new Vector2(0.55f, -1), new Vector2(1, -0.55f) }, Vector3.forward, true, 185); foreach (float z in new[] { -0.072f, 0.072f }) { float h = z; g.Tube(line, way.ConvertAll(p => p + V(0, 0, h)), t => 0.015f, 4); }
                SwLay(g, violet, bright, "0,560 70,430 45,340 60,120 0,60 -60,120 -45,340 -70,430", 0.048f, 0.030f); foreach (float m in new[] { -1f, 1 }) { SwShard(g, bright, V(m * 0.31f, 0.18f, 0), V(m, 0.8f, 0), 0.20f, 0.040f, 0.034f, 0.5f, 0.25f); SwShard(g, violet, V(m * 0.36f, -0.05f, 0), V(m, 0.1f, 0), 0.15f, 0.034f, 0.030f, 0.5f, 0.25f); g.Tube(dark, V(m * 0.07f, -0.02f, 0), V(m * 0.32f, -0.02f, 0), 0.018f, 0.026f, 5); } SwTurned(g, dark, "70,-50 96,-30 96,30 70,50", V(0, -0.02f, 0), Vector3.forward, 8, 1, null, true); g.Ball(red, V(0, -0.02f, 0), 0.066f);
            };
        }

        /// <summary>A coin from a dead king's eye. It is a great deal of gold, and it always comes back to the one it was meant for, rather unexpectedly.</summary>
        [Shot("Pirate King's Cutlass")]
        private static void SwPirateShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 1.2f, 1.05f, 0.12f, 0.8f, 0.9f, 0.4f).Trails(Bit.Spark, 0xFFE888, 12, 0.05f, 0.5f, 0.3f, 0.3f).Trails(Bit.Mist, 0x60D8A0, 4, 0.16f, 0.6f, 0.2f, 0.2f).Hits(Bit.Coin, 0xF8C838, 13, 0.14f, 1.1f, 2.4f, 3.4f, 9).Hits(Bit.Skull, 0x70E8B0, 1, 0.20f, 1, 0.5f, 2, -0.5f);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xF8C830, 1.05f), pale = g.Mat(Stuff.Gold, 0xFFECA8, 1.1f), deep = g.Mat(Stuff.Gold, 0xB88018, 0.9f), curse = g.Mat(Stuff.Glow, 0x58F0A8, 0.95f, 0.8f);
                SwTurned(g, gold, "400,-42 430,-28 430,28 400,42", default, Vector3.forward, 26); foreach (float z in new[] { -1f, 1 }) { SwTurned(g, deep, "330,0 345,8 330,16", V(0, 0, z * 0.034f), V(0, 0, z), 24); for (int i = 0; i < 12; i++) { float a = i * Tau / 12; SwTurned(g, pale, "26,0 26,10 1,18", V(Cs(a) * 0.382f, Sn(a) * 0.382f, z * 0.040f), V(0, 0, z), 5, 1, null, true); } { SwPlate(g, deep, pale, "-150,0 150,0 185,115 90,55 0,135 -90,55 -185,115", 0.012f, 0.010f, 0.004f, p => V(p.z, p.y + 0.160f, z * 0.046f + p.x)); } foreach (float m in new[] { -1f, 1 }) g.Tube(pale, V(m * 0.23f, -0.24f, z * 0.050f), V(-m * 0.23f, -0.10f, z * 0.050f), 0.026f, 0.026f, 5); }
                SwFace(g, pale, curse, V(0, -0.01f, -0.015f), V(0, 0, -1), 0.24f); SwDot(g, curse, V(0, 0.05f, 0.05f), 0.030f);
            };
        }

        /// <summary>It lets go of nothing but itself: the hand goes on alone, fingers first, and the flies cannot keep up.</summary>
        [Shot("Rotting Arm")]
        private static void SwArmShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.15f, 0.04f, 0.2f, 0.4f, 0.2f).Circles(Bit.Moth, 0x2A2018, 3, 0.55f, 1.6f, 0.07f).Trails(Bit.Droplet, 0xA02838, 8, 0.07f, 0.6f, 0.3f, 0.1f, 6).Hits(Bit.Droplet, 0x982030, 11, 0.10f, 0.7f, 2.4f, 2.2f, 8).Hits(Bit.Bone, 0xF0D8A8, 5, 0.12f, 1, 2.4f, 2.6f, 8).Hits(Bit.Moth, 0x2A2018, 5, 0.09f, 1.3f, 1.4f, 1.6f, -0.4f);
            d.Body = g =>
            {
                int skin = g.Mat(Stuff.Flesh, 0xF89C54, 1.05f), rot = g.Mat(Stuff.Flesh, 0x9C2C30, 1), bone = g.Mat(Stuff.Bone, 0xF8E8C4, 1.05f), nail = g.Mat(Stuff.Chitin, 0x4A2010), dark = g.Mat(Stuff.Flesh, 0x641828, 1);
                var c = g.Clay(skin, 0.032f); var L = c.Lumps; L.Add(Box(V(0, 0.0f, 0), V(0.165f, 0.150f, 0.055f), 0.050f, 0, 0.04f)); L.Add(Cone(V(0, -0.10f, 0), V(0, -0.24f, 0.01f), 0.105f, 0.082f, 0, 0.05f)); Vector3[][] f = { new[] { V(-0.135f, 0.12f, 0), V(-0.185f, 0.27f, -0.07f), V(-0.190f, 0.38f, -0.01f), V(-0.170f, 0.42f, 0.08f) }, new[] { V(-0.045f, 0.13f, 0), V(-0.055f, 0.32f, -0.09f), V(-0.055f, 0.45f, -0.02f), V(-0.045f, 0.49f, 0.08f) }, new[] { V(0.045f, 0.13f, 0), V(0.060f, 0.30f, -0.09f), V(0.065f, 0.43f, -0.02f), V(0.060f, 0.47f, 0.08f) }, new[] { V(0.135f, 0.10f, 0), V(0.185f, 0.23f, -0.06f), V(0.200f, 0.32f, 0), V(0.185f, 0.36f, 0.08f) }, new[] { V(-0.13f, -0.06f, 0.02f), V(-0.27f, 0.03f, 0.03f), V(-0.31f, 0.15f, 0.05f), V(-0.27f, 0.22f, 0.09f) } };
                for (int i = 0; i < 5; i++) for (int k = 0; k < 3; k++) { float r = (i == 4 ? 0.047f : 0.041f) * (1 - 0.13f * k); if (i == 2) { g.Tube(bone, new[] { f[i][k], Vector3.Lerp(f[i][k], f[i][k + 1], 0.5f), f[i][k + 1] }, t => 0.026f * (0.6f + 0.8f * Math.Abs(t - 0.5f)), 5); SwDot(g, bone, f[i][k + 1], 0.024f); } else L.Add(Cone(f[i][k], f[i][k + 1], r, r * 0.88f, 0, 0.018f)); if (k == 2) SwSpike(g, i == 2 ? bone : nail, f[i][3], (f[i][3] - f[i][2]).normalized, Vector3.zero, 0.08f, 0.022f); }
                foreach (float x in new[] { -1f, 1 }) { g.Tube(bone, V(x * 0.034f, -0.20f, 0.01f), V(x * 0.040f, -0.44f, 0.02f), 0.028f, 0.034f, 6); SwDot(g, bone, V(x * 0.040f, -0.45f, 0.02f), 0.042f, 0.8f); } for (int i = 0; i < 8; i++) { float a = i * Tau / 8; SwSpike(g, i % 2 == 0 ? rot : dark, V(Cs(a) * 0.070f, -0.21f, 0.01f + Sn(a) * 0.070f), V(Cs(a) * 0.25f, -1, Sn(a) * 0.25f).normalized, Vector3.zero, 0.15f + 0.05f * (i % 3), 0.034f); } SwDot(g, rot, V(0.06f, 0.02f, -0.055f), 0.050f, 1.2f); SwDot(g, dark, V(-0.07f, -0.04f, -0.050f), 0.034f);
            };
        }

        /// <summary>Whoever is short of a leg in Shadowland can hear it go by: a skull, a spine and as many ribs as it could carry.</summary>
        [Shot("Shadowbone Sword")]
        private static void SwShadowboneShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.25f, 0.12f, 0.5f, 0.8f, 0.3f).Trails(Bit.Smoke, 0x3A2058, 8, 0.18f, 0.8f, 0.3f, 0.3f).Trails(Bit.Bone, 0xC088DC, 2, 0.09f, 0.8f, 0.4f, 0.3f, 4).Hits(Bit.Bone, 0xD8A0EC, 9, 0.17f, 1, 2.6f, 2.8f, 8).Hits(Bit.Tooth, 0xF0D0FF, 5, 0.09f, 0.8f, 2.8f, 2, 8).Hits(Bit.Smoke, 0x2A1840, 5, 0.36f, 1, 1.1f, 0.8f);
            d.Body = g =>
            {
                int pale = g.Mat(Stuff.Bone, 0xE8B0F4, 1.05f), bone = g.Mat(Stuff.Bone, 0xA868C8, 1), deep = g.Mat(Stuff.Bone, 0x5C3488, 1), light = g.Mat(Stuff.Glow, 0xD070FF, 1, 1.0f);
                Vector3 Spine(float t) => V(0.085f * Sn(t * 6.2f), 0.20f - 0.68f * t, 0); for (int i = 0; i < 10; i++) { float t = i / 9f, s = 1.1f - 0.65f * t; SwTurned(g, i % 2 == 0 ? bone : deep, FormattableString.Invariant($"{24 * s},{-30 * s} {40 * s},{-16 * s} {40 * s},{16 * s} {24 * s},{30 * s}"), Spine(t), Spine(Math.Min(1, t + 0.05f)) - Spine(Math.Max(0, t - 0.05f)), 6, 1, null, true); if (i > 0 && i < 8) foreach (float m in new[] { -1f, 1 }) { float l = 0.19f * (1.05f - 0.085f * i); var c = Spine(t); g.Loft(i % 3 == 1 ? pale : bone, SwWay(g, 6, c, c + V(m * l * 0.65f, 0.03f, -0.02f), c + V(m * l * 1.0f, -0.05f, 0.02f), c + V(m * l * 0.78f, -0.16f, 0.06f)), q => new Vector2(0.018f, 0.020f) * (1.1f - 0.75f * q), Statue.Circle6, Vector3.forward); } SwSpike(g, deep, Spine(t) - V(0, 0, 0.03f), V(0, -0.6f, -1).normalized, Vector3.zero, 0.09f * s, 0.018f); }
                // the skull lies face up, crown ahead
                var b = g.Clay(pale, 0.030f); var L = b.Lumps; L.Add(Ball(V(0, 0.37f, 0), V(0.115f, 0.120f, 0.095f), 0)); L.Add(Box(V(0, 0.255f, -0.015f), V(0.062f, 0.050f, 0.055f), 0.022f, 0, 0.03f)); foreach (float m in new[] { -1f, 1 }) { L.Add(Cut(Ball(V(m * 0.045f, 0.345f, -0.100f), V(0.034f, 0.032f, 0.052f), 0), 0.008f)); SwDot(g, light, V(m * 0.045f, 0.345f, -0.062f), 0.019f); SwSpike(g, bone, V(m * 0.085f, 0.42f, 0), V(m * 0.6f, 1, 0).normalized, V(-m * 0.5f, 0, 0), 0.17f, 0.026f); } for (int i = -2; i <= 2; i++) SwSpike(g, pale, V(i * 0.022f, 0.225f, -0.055f), V(0, -1, 0), Vector3.zero, 0.055f, 0.013f);
            };
        }

        /// <summary>The axe, still shattering. The angels hold each piece where it was; only the whole of it moves.</summary>
        [Shot("Shattered War Axe")]
        private static void SwWarAxeShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 1.7f, 1.2f, 0.14f, 0.5f, 1.0f, 0.6f).Circles(Bit.Scrap, 0xC0D8E4, 4, 0.60f, -0.9f, 0.08f, true).Trails(Bit.Feather, 0xF4FCFF, 3, 0.13f, 1, 0.3f, 0.1f, 0.6f).Trails(Bit.Scrap, 0x90A4BC, 3, 0.07f, 0.7f, 0.4f, 0.1f, 4).Hits(Bit.Scrap, 0xD8ECF0, 13, 0.15f, 1, 3.2f, 2.8f, 8).Hits(Bit.Feather, 0xFFFFFF, 6, 0.19f, 1.3f, 1.5f, 2, 1.3f);
            d.Body = g =>
            {
                int steel = g.Mat(Stuff.Steel, 0x7088AC, 0.95f), edge = g.Mat(Stuff.Steel, 0xE4FAFA, 1.0f), dark = g.Mat(Stuff.Steel, 0x3C3C68, 0.95f), light = g.Mat(Stuff.Glow, 0xE0FFFF, 1, 1.2f), wood = g.Mat(Stuff.Wood, 0x3A3A5A, 1.1f);
                var parts = new[] { "90,-60 230,-90 260,60 210,120 90,70", "250,-100 380,-190 420,-60 285,50", "285,75 425,-35 ~440,90 330,170 235,130", "350,-215 ~250,-330 160,-360 220,-190 330,-160", "90,95 210,145 320,190 ~250,330 150,340", "-90,60 -210,80 -240,-50 -100,-70", "-235,95 -370,190 -410,60 -262,-45", "-280,-70 -410,30 ~-430,-110 -320,-200 -225,-120", "-90,-95 -205,-130 -300,-215 ~-200,-330 -120,-320", "-340,215 ~-250,330 -150,350 -210,130" }; for (int i = 0; i < parts.Length; i++) { float z = 0.022f * Sn(i * 2.2f), k = 0.10f * Sn(i * 3.7f); SwPlate(g, i % 4 == 2 ? dark : steel, edge, parts[i], 0.034f, 0.024f, 0.003f, p => V(p.z * 1.06f, p.y * 1.06f, p.x + z + k * (Math.Abs(p.z) - 0.25f)), null, 3); }
                g.Tube(light, V(0, -0.38f, 0), V(0, 0.38f, 0), 0.024f, 0.024f, 6); SwHewn(g, wood, t => V(0, 0.16f + 0.24f * t, 0), t => Vector2.one * 0.046f, 2, 6, 0.12f, 3, 170, 0.05f); SwHewn(g, wood, t => V(0.01f, -0.06f - 0.38f * t, 0), t => Vector2.one * 0.044f, 3, 6, 0.12f, 4, 170, 0.05f); g.Ball(light, V(0, 0.05f, 0), 0.050f);
            };
        }

        /// <summary>BAN. It arrives as a block of flint with the word cut on its face, so that it can be read afterwards, on you.</summary>
        [Shot("Silex's Hammer")]
        private static void SwSilexShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.06f, 0.3f, 0.6f, 1.6f).Trails(Bit.Mist, 0xB8B4D0, 6, 0.18f, 0.6f, 0.2f, 0.1f).Trails(Bit.Rock, 0x9A98B4, 3, 0.06f, 0.6f, 0.3f, 0.1f, 5).Hits(Bit.Rock, 0xB0ACC8, 13, 0.16f, 1.1f, 3, 3.2f, 9).Hits(Bit.Scrap, 0x8898E0, 6, 0.13f, 0.9f, 2.4f, 3, 8).Hits(Bit.Mist, 0xC8C4DC, 6, 0.42f, 0.9f, 1.4f, 0.6f);
            d.Body = g =>
            {
                int flint = g.Mat(Stuff.Stone, 0x3C3A60, 1.0f), pale = g.Mat(Stuff.Stone, 0x7C7AA8, 1.05f), blue = g.Mat(Stuff.Glow, 0x90A0F0, 0.85f, 0.45f), steel = g.Mat(Stuff.Chitin, 0x26243C), rim = g.Mat(Stuff.Crystal, 0xC8D0FF, 1, 0.4f);
                SwHewn(g, flint, t => V(Mathf.Lerp(-0.47f, 0.47f, t), 0, 0.03f), t => new Vector2(0.105f, 0.285f) * (t < 0.05f || t > 0.95f ? 0.92f : 1), 6, 8, 0.055f, 9, 185, 0.01f, new[] { new Vector2(1, 0.8f), new Vector2(0.75f, 1), new Vector2(-0.75f, 1), new Vector2(-1, 0.8f), new Vector2(-1, -0.8f), new Vector2(-0.75f, -1), new Vector2(0.75f, -1), new Vector2(1, -0.8f) });
                // the letters, on both faces
                foreach (float s in new[] { -1f, 1 }) { void Letter(string o, float x) { SwPlate(g, blue, rim, o, 0.030f, 0.012f, 0.008f, p => V((p.z + x) * -s, p.y, 0.03f + s * 0.118f + p.x)); } Letter("-95,-190 40,-190 90,-150 90,-40 50,0 90,40 90,150 40,190 -95,190 -95,125 20,125 20,35 -30,35 -30,-35 20,-35 20,-125 -95,-125", -0.29f); Letter("-95,-190 -30,-190 -30,190 -95,190", -0.29f); Letter("-120,-190 -50,-190 -30,-90 30,-90 50,-190 120,-190 45,190 -45,190", 0.0f); Letter("-105,-190 -40,-190 -40,60 45,-190 105,-190 105,190 40,190 40,-50 -40,190 -105,190", 0.29f); }
                foreach (float x in new[] { -0.475f, 0.475f }) foreach (float y in new[] { -0.21f, 0.21f }) SwBlock(g, steel, V(x, y, 0.03f), V(0.030f, 0.075f, 0.120f), 0.2f); foreach (float x in new[] { -0.32f, 0.05f, 0.30f }) SwShard(g, pale, V(x, 0.27f, 0.03f), V(0.2f, 1, 0), 0.12f, 0.060f, 0.050f, 0.5f, 0.15f);
            };
        }
    }
}
