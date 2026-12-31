using System;
using UnityEngine;
using RotfReborn.Magic;

namespace RotfReborn.World3D
{
    // What the untiered swords throw, St to W.
    public static partial class Sculptor
    {
        /// <summary>A comet: a lump of the oldest rock there is, light bursting out of its cracks, and a tail that arrives after everything is over.</summary>
        [Shot("Starbuster Blade")]
        private static void SwStarbusterShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.9f, 1.25f, 0.22f, 0.9f, 1.4f, 1.0f).Trails(Bit.Star, 0xFFE8D0, 12, 0.07f, 0.9f, 0.3f, 0).Trails(Bit.Mist, 0xD070C8, 6, 0.2f, 0.8f, 0.2f, 0).Hits(Bit.Star, 0xFFD0F0, 16, 0.12f, 1, 3.4f, 1.4f).Hits(Bit.Rock, 0x6A5878, 6, 0.12f, 0.9f, 2.8f, 2.6f, 7).Hits(Bit.Ring, 0xF8B0E8, 1, 0.7f, 0.5f, 0, 0.1f);
            d.Body = g =>
            {
                int rock = g.Mat(Stuff.Rock, 0x6A5470, 1, 0.12f), core = g.Mat(Stuff.Glow, 0xFFF4E8, 1, 1.4f), pink = g.Mat(Stuff.Crystal, 0xE078D0, 0.9f, 0.35f), peach = g.Mat(Stuff.Crystal, 0xFFD8B0, 1.05f, 0.5f), violet = g.Mat(Stuff.Crystal, 0x9058D8, 0.85f, 0.3f);
                g.Ball(core, V(0, 0.27f, 0), 0.110f); for (int i = 0; i < 8; i++) { float y = 1 - (i + 0.5f) / 4f, q = (float)Sure.Sqrt(Math.Max(0, 1 - y * y)), a = i * 2.4f; var o = V(Cs(a) * q, y, Sn(a) * q); g.S.Loft(rock, new[] { V(0, 0.27f, 0) + o * 0.06f, V(0, 0.27f, 0) + o * 0.125f, V(0, 0.27f, 0) + o * 0.165f }, t => Vector2.one * (t < 0.8f ? 0.076f : 0.044f), Statue.Circle(5), V(o.y, o.z, o.x), t => (0, 0, 0), true, 180); } for (int i = 0; i < 6; i++) { float a = i * Tau / 6; SwShard(g, i % 2 == 0 ? core : peach, V(0, 0.27f, 0) + V(Cs(a), 0.2f, Sn(a)) * 0.12f, V(Cs(a), 0.55f, Sn(a)), i % 2 == 0 ? 0.20f : 0.13f, 0.022f, 0.022f, 0.6f, 0.2f); } SwShard(g, core, V(0, 0.38f, 0), Vector3.up, 0.18f, 0.028f, 0.028f, 0.6f, 0.2f);
                for (int i = 0; i < 9; i++) { float a = i * 2.4f, l = 0.50f + 0.24f * ((i * 4) % 9) / 9f; var o = V(Cs(a), 0, Sn(a)); int k = i; g.S.Loft(i % 3 == 0 ? peach : i % 3 == 1 ? pink : violet, Curve(6, t => V(0, 0.24f - l * t, 0) + V(Cs(a + t * 1.2f), 0, Sn(a + t * 1.2f)) * (0.115f - 0.045f * t)), t => new Vector2(0.046f, 0.018f) * (1.03f - t), Statue.Edge4, o, t => (0, 0, 0), true, 200); }
            };
        }

        /// <summary>The eye that fell from the sky, on four black blades from the bottom of the sea. It keeps looking at you while the rest of it turns.</summary>
        [Shot("Sword Of Oryx")]
        private static void SwOryxShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 2.4f, 1.2f, 0.16f, 0.5f, 0.9f, 0.7f).Trails(Bit.Smoke, 0x101014, 9, 0.2f, 0.8f, 0.3f, 0.3f).Trails(Bit.Glow, 0xD01018, 5, 0.07f, 0.4f, 0.2f, 0.1f).Hits(Bit.Rock, 0x3A3A40, 9, 0.14f, 1, 3, 2.8f, 9).Hits(Bit.Eye, 0xD01820, 1, 0.22f, 1, 0.8f, 2.6f, 6).Hits(Bit.Smoke, 0x101014, 5, 0.4f, 1, 1.2f, 0.8f);
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x141418), edge = g.Mat(Stuff.Steel, 0x70747E, 0.85f), rock = g.Mat(Stuff.Stone, 0x6A6A70, 1.1f), grey = g.Mat(Stuff.Stone, 0x909098, 1.1f), white = g.Mat(Stuff.Eye, 0xF4E8E0), iris = g.Mat(Stuff.Glow, 0xE81020, 1, 1.0f), pupil = g.Mat(Stuff.Chitin, 0x080406), lid = g.Mat(Stuff.Chitin, 0x2A2024);
                for (int i = 0; i < 4; i++) { float a = i * 1.5708f, ca = Cs(a), sa = Sn(a); SwPlate(g, black, edge, "-60,140 70,130 ~130,280 ~110,390 230,500 60,470 -60,520 -40,420 -120,430 ~-40,330 ~-20,230", 0.036f, 0.028f, 0.004f, p => V(p.z * ca - p.y * sa, p.z * sa + p.y * ca, p.x), null, 3); }
                for (int i = 0; i < 8; i++) { float a = i * Tau / 8, b = a - 0.33f, e = a + 0.33f; SwHewn(g, i % 2 == 0 ? rock : grey, t => V(Cs(Mathf.Lerp(b, e, t)), Sn(Mathf.Lerp(b, e, t)), 0) * 0.195f, t => new Vector2(0.050f, 0.056f), 1, 6, 0.08f, 20 + i, 185, 0.01f); } foreach (float z in new[] { -1f, 1 }) g.Eye(white, iris, pupil, lid, V(0, 0, z * 0.004f), V(0, 0, z), 0.118f, true);
            };
        }

        /// <summary>What comes out of the ruby: the ruby, alight. Whoever is true of heart sees a lamp. Whoever is not sees it coming.</summary>
        [Shot("Sword of Illumination")]
        private static void SwIlluminationShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.8f, 1.15f, 0.35f, 0.7f, 1.7f, 0.6f).Trails(Bit.Ember, 0xFFB030, 20, 0.07f, 0.6f, 0.5f, 1.1f).Trails(Bit.Smoke, 0x3A2018, 3, 0.2f, 0.7f, 0.2f, 0.9f).Hits(Bit.Flame, 0xFF9018, 7, 0.30f, 0.45f, 1.8f, 1.5f).Hits(Bit.Crystal, 0xE01018, 7, 0.12f, 0.9f, 2.8f, 2.4f, 7).Hits(Bit.Ember, 0xFFE040, 14, 0.08f, 0.8f, 3, 2.6f, 5);
            d.Body = g =>
            {
                int ruby = g.Mat(Stuff.Crystal, 0xE81010, 0.95f, 0.75f), white = g.Mat(Stuff.Glow, 0xFFFFF0, 1, 1.5f), yellow = g.Mat(Stuff.Glow, 0xF8E818, 0.95f, 0.7f), orange = g.Mat(Stuff.Glow, 0xFF7808, 0.9f, 0.5f), red = g.Mat(Stuff.Glow, 0xE81808, 0.85f, 0.35f), gold = g.Mat(Stuff.Gold, 0xF8D868, 1.05f);
                SwTurned(g, ruby, "1,110 95,185 120,265 90,335 45,390 1,398", default, null, 8, 1, null, true); g.Ball(white, V(0, 0.27f, 0), 0.062f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.4f; var o = V(Cs(a), 0, Sn(a)); g.Tube(gold, SwWay(g, 7, V(0, 0.06f, 0) + o * 0.05f, V(0, 0.18f, 0) + o * 0.115f, V(0, 0.28f, 0) + o * 0.128f, V(0, 0.37f, 0) + o * 0.075f), t => 0.014f * (1.1f - 0.5f * t), 5); }
                for (int i = 0; i < 14; i++) { float a = i * 2.4f; int q = i % 3; var o = V(Cs(a), 0, Sn(a)); SwLick(g, q == 0 ? yellow : q == 1 ? orange : red, V(0, q == 0 ? 0.40f : q == 1 ? 0.30f : 0.20f, 0) + o * (q == 0 ? 0.045f : 0.13f), (o * (q == 0 ? 0.85f : 0.60f) - V(0, 1, 0)).normalized, V(-Sn(a), 0, Cs(a)) * 0.30f - o * (q == 0 ? 0.55f : 0.50f), q == 0 ? 0.42f : q == 1 ? 0.62f : 0.70f - 0.015f * i, q == 0 ? 0.050f : 0.070f); }
            };
        }

        /// <summary>The head of his trident, and as much sea as it could carry.</summary>
        [Shot("Sword of the Aquatic God")]
        private static void SwAquaticShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.9f, 1.25f, 0.14f, 0.7f, 0.9f, 1.1f).Trails(Bit.Droplet, 0x40C8FF, 14, 0.07f, 0.7f, 0.5f, 0.6f, 5).Trails(Bit.Bubble, 0xD8FCFF, 5, 0.08f, 0.8f, 0.3f, 0.5f).Hits(Bit.Droplet, 0x30B8FF, 18, 0.11f, 0.8f, 2.8f, 3.2f, 8).Hits(Bit.Bubble, 0xE0FCFF, 7, 0.14f, 1.1f, 1.2f, 1.4f).Hits(Bit.Scale, 0xE8B838, 4, 0.12f, 0.9f, 2.4f, 2.4f, 7);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xF8C038, 1.05f), bronze = g.Mat(Stuff.Gold, 0xB86C28, 0.95f), water = g.Mat(Stuff.Slime, 0x1870F0, 1, 0.25f), light = g.Mat(Stuff.Slime, 0x40E8FF, 1.05f, 0.45f), foam = g.Mat(Stuff.Slime, 0xF0FFFF, 1.1f, 0.3f), violet = g.Mat(Stuff.Crystal, 0x7030A0, 0.85f, 0.25f);
                g.Tube(bronze, V(0, -0.20f, 0), V(0, 0.18f, 0), 0.030f, 0.036f, 8); foreach (float x in new[] { -1f, 0, 1 }) { float s = x, top = x == 0 ? 0.36f : 0.28f; g.Loft(gold, x == 0 ? new[] { V(0, 0.10f, 0), V(0, 0.24f, 0), V(0, top, 0) } : SwWay(g, 9, V(0, 0.12f, 0), V(s * 0.15f, 0.10f, 0), V(s * 0.205f, 0.19f, 0), V(s * 0.19f, top, 0)).ToArray(), t => new Vector2(0.026f, 0.030f), Statue.Circle6, Vector3.forward, true, 185); SwPlate(g, gold, gold, FormattableString.Invariant($"0,{top * 1000 + 150} 62,{top * 1000 - 40} 0,{top * 1000 + 10} -62,{top * 1000 - 40}"), 0.022f, 0.022f, 0.002f, p => V(s * (x == 0 ? 0 : 0.19f) + p.z, p.y, p.x)); } SwTurned(g, gold, "40,60 70,90 70,130 40,160", default, null, 8, 1, null, true); foreach (float z in new[] { -1f, 1 }) SwJewel(g, violet, -1, V(0, 0.11f, z * 0.060f), V(0, 0, z), 0.036f, 0.6f, 6);
                for (int k = 0; k < 4; k++) { float p = k * 1.5708f; g.Tube(k % 2 == 0 ? water : light, Curve(g.N(17), t => { float a = p + t * 6.5f, r = 0.075f + 0.115f * Sn(0.3f + t * 2.6f); return V(Cs(a) * r, 0.14f - 0.62f * t, Sn(a) * r); }), t => 0.055f * Sn(0.35f + t * 2.65f), 7); } for (int i = 0; i < 9; i++) { float t = i / 8f, a = i * 2.4f; SwDot(g, foam, V(Cs(a) * (0.12f + 0.07f * Sn(t * 3)), 0.12f - 0.60f * t, Sn(a) * (0.12f + 0.07f * Sn(t * 3))), 0.026f - 0.010f * t); }
            };
        }

        /// <summary>A drum of one of his own columns, torn out and thrown. The gold in the cracks is where he mended it after the last time.</summary>
        [Shot("Sword of the Colossus")]
        private static void SwColossusShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.6f, 1.25f, 0.14f, 0.6f, 1.0f, 1.3f).Trails(Bit.Rock, 0xF0ECE0, 5, 0.06f, 0.7f, 0.3f, 0.1f, 5).Trails(Bit.Spark, 0xFFD848, 9, 0.05f, 0.5f, 0.3f, 0.2f).Hits(Bit.Rock, 0xF4F0E8, 14, 0.17f, 1.1f, 3, 3.2f, 9).Hits(Bit.Scrap, 0xF8D040, 7, 0.11f, 0.9f, 3, 2.6f, 8).Hits(Bit.Mist, 0xF8F4EC, 5, 0.4f, 0.9f, 1.3f, 0.6f);
            d.Body = g =>
            {
                // the broken end goes first; the capital and its gold come after
                int marble = g.Mat(Stuff.Stone, 0xF4F0E4, 1.1f), gold = g.Mat(Stuff.Gold, 0xFFC820, 1.05f), deep = g.Mat(Stuff.Gold, 0xA8640C, 0.85f), light = g.Mat(Stuff.Glow, 0xFFD040, 0.95f, 0.8f), raw = g.Mat(Stuff.Rock, 0x6E5A38, 1);
                SwTurned(g, marble, "150,-300 ~158,-60 148,190", default, null, 36, 1, a => 1 - 0.13f * Math.Abs(Cs(a * 6))); for (int i = 0; i < 12; i++) { float a = (i + 0.5f) * Tau / 12; g.Tube(deep, new[] { V(Cs(a) * 0.142f, -0.28f, Sn(a) * 0.142f), V(Cs(a) * 0.148f, -0.06f, Sn(a) * 0.148f), V(Cs(a) * 0.140f, 0.18f, Sn(a) * 0.140f) }, t => 0.012f, 4); }
                SwHewn(g, raw, t => V(0.01f * Sn(t * 6), 0.18f + 0.24f * t, 0), t => Vector2.one * (0.148f - 0.105f * t), 3, 8, 0.16f, 6, 180, 0.12f); SwShard(g, light, V(0, 0.34f, 0), Vector3.up, 0.20f, 0.040f, 0.036f, 0.5f, 0.3f); foreach (var (y, r) in new[] { (0.165f, 0.172f), (-0.10f, 0.178f), (-0.285f, 0.178f) }) SwTurned(g, gold, FormattableString.Invariant($"{r * 900},{y * 1000 - 24} {r * 1000},{y * 1000 - 14} {r * 1000},{y * 1000 + 14} {r * 900},{y * 1000 + 24}"), default, null, 16);
                SwBlock(g, gold, V(0, -0.365f, 0), V(0.215f, 0.050f, 0.215f), 0.18f); SwBlock(g, deep, V(0, -0.445f, 0), V(0.185f, 0.034f, 0.185f), 0.2f); for (int k = 0; k < 4; k++) { float p = k * 1.7f; g.Tube(light, Curve(7, t => { float a = p + 0.40f * Sn(t * 9 + k) + 0.25f * t; return V(Cs(a) * 0.158f, -0.24f + 0.40f * t, Sn(a) * 0.158f); }), t => 0.013f, 4); }
            };
        }

        /// <summary>His tongue again. It has found something, and draws back only to bring it along.</summary>
        [Shot("Sword of the Demon Lord")]
        private static void SwDemonLordShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.25f, 0.20f, 0.6f, 1.3f, 0.4f).Trails(Bit.Ember, 0xFFA020, 16, 0.06f, 0.6f, 0.5f, 1).Trails(Bit.Droplet, 0xD81818, 5, 0.06f, 0.6f, 0.3f, 0, 6).Hits(Bit.Flame, 0xFF9820, 5, 0.26f, 0.45f, 1.6f, 1.3f).Hits(Bit.Thorn, 0xA81414, 9, 0.15f, 0.9f, 3, 2.4f, 8).Hits(Bit.Droplet, 0xE82018, 9, 0.09f, 0.7f, 2.6f, 2, 8);
            d.Body = g =>
            {
                int red = g.Mat(Stuff.Slime, 0xD01810, 1, 0.22f), dark = g.Mat(Stuff.Chitin, 0x7C0C0C), orange = g.Mat(Stuff.Slime, 0xF04810, 1, 0.25f), hot = g.Mat(Stuff.Glow, 0xFFB830, 0.95f, 0.7f), horn = g.Mat(Stuff.Horn, 0x3C1010);
                Vector3 Way(float t) => V(0.13f * Sn(t * 7.2f) * t, 0.24f - 0.74f * t, 0.03f * Sn(t * 5)); g.Loft(red, Curve(g.N(20), Way), t => new Vector2(0.056f, 0.078f) * (1.05f - 0.70f * t) * (1 + 0.10f * Sn(t * 44)), Statue.Circle8, Vector3.forward); g.Tube(hot, Curve(g.N(16), t => Way(0.94f * t) - V(0, 0, 0.050f * (1.05f - 0.70f * t))), t => 0.026f * (1.1f - 0.7f * t), 5); for (int i = 0; i < 6; i++) foreach (float m in new[] { -1f, 1 }) { float t = 0.12f + 0.135f * i; SwSpike(g, i % 2 == 0 ? dark : horn, Way(t) + V(m * 0.06f * (1 - 0.6f * t), 0, 0), V(m, -0.75f, 0).normalized, V(0, -0.3f, 0), 0.17f * (1.1f - 0.75f * t), 0.030f); }
                // the spade at its end, forked, barbed
                foreach (float m in new[] { -1f, 1 }) SwPlate(g, orange, hot, "0,300 ~40,360 90,560 ~130,400 ~150,300 260,190 ~140,220 ~60,200 0,170", 0.042f, 0.034f, 0.004f, p => V(m * p.z, p.y, p.x), null, 4); SwJewel(g, hot, dark, V(0, 0.27f, -0.050f), V(0, 0, -1), 0.044f, 0.7f, 6); SwJewel(g, hot, dark, V(0, 0.27f, 0.050f), V(0, 0, 1), 0.044f, 0.7f, 6);
            };
        }

        /// <summary>The King of the Giants took off his ring and flicked it. It has a town's worth of gold in it, and the end of his knife is still stuck through.</summary>
        [Shot("Sword of the Fallen")]
        private static void SwFallenShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.12f, 0.6f, 0.9f, 1.2f).Trails(Bit.Spark, 0xFFC850, 10, 0.05f, 0.5f, 0.3f, 0.2f).Trails(Bit.Glow, 0x60A8F0, 4, 0.08f, 0.5f, 0.2f, 0.1f).Hits(Bit.Rock, 0x6A6088, 10, 0.17f, 1.1f, 3, 3.2f, 9).Hits(Bit.Crystal, 0x50A0F0, 6, 0.14f, 0.9f, 2.8f, 2.4f, 7).Hits(Bit.Scrap, 0xF8B838, 6, 0.12f, 0.9f, 2.8f, 2.6f, 8);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xF8B838, 1.05f), deep = g.Mat(Stuff.Gold, 0xB85C28, 0.95f), pale = g.Mat(Stuff.Gold, 0xFFE070, 1.1f), blue = g.Mat(Stuff.Crystal, 0x2C78E0, 0.95f, 0.40f), ice = g.Mat(Stuff.Crystal, 0xA8E8FF, 1.05f, 0.55f), steel = g.Mat(Stuff.Steel, 0x7870A0, 0.95f), edge = g.Mat(Stuff.Steel, 0xC0B8E0, 0.95f);
                g.Loft(gold, Curve(g.N(24), t => V(Cs(t * Tau) * 0.265f, Sn(t * Tau) * 0.265f - 0.09f, 0)), t => { float q = 1 + 0.35f * Math.Max(0, Sn(t * Tau)); return new Vector2(0.090f * q, 0.056f * q); }, Statue.Circle8, Vector3.forward, false, 175); foreach (float z in new[] { -1f, 1 }) { float h = z; g.Tube(deep, Curve(g.N(20), t => V(Cs(t * Tau) * 0.275f, Sn(t * Tau) * 0.275f - 0.09f, h * 0.080f)), t => 0.018f, 4); }
                SwTurned(g, deep, "110,190 150,215 150,250 120,275", default, null, 8, 1, null, true); SwTurned(g, blue, "110,250 135,290 118,345 65,385 1,385", default, null, 8, 1, null, true); SwTurned(g, ice, "62,380 40,402 1,402", default, null, 8, 1, null, true); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; SwSpike(g, pale, V(Cs(a) * 0.135f, 0.23f, Sn(a) * 0.135f), V(-Cs(a) * 0.12f, 1, -Sn(a) * 0.12f).normalized, V(-Cs(a) * 0.4f, 0, -Sn(a) * 0.4f), 0.15f, 0.032f); }
                SwPlate(g, steel, edge, "-60,-480 80,-440 95,-180 ~88,-60 70,120 20,60 -10,130 -50,40 -75,90 -70,-200", 0.030f, 0.030f, 0.004f, p => V(p.z * 0.5f + p.x * 0.85f + 0.03f, p.y - 0.02f, p.z * 0.85f - p.x * 0.5f), null, 3);
            };
        }

        /// <summary>The end of the rainbow, still going: a small one, cloud to cloud, that somebody will find a pot under.</summary>
        [Shot("Sword of the Rainbow's End")]
        private static void SwRainbowShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.14f, 0.7f, 1.0f, 0.3f).Trails(Bit.Star, d.Rgb, 8, 0.08f, 0.8f, 0.3f, 0.2f).Trails(Bit.Star, 0x60E8F0, 5, 0.07f, 0.8f, 0.3f, 0.2f).Hits(Bit.Star, 0xF83030, 4, 0.12f, 0.9f, 2.6f, 2, 2).Hits(Bit.Star, 0xF8E030, 4, 0.12f, 0.9f, 2.4f, 2.2f, 2).Hits(Bit.Star, 0x40E048, 4, 0.12f, 0.9f, 2.6f, 1.8f, 2).Hits(Bit.Star, 0x4060F8, 4, 0.12f, 0.9f, 2.4f, 2, 2).Hits(Bit.Coin, 0xF8D040, 4, 0.12f, 1, 1.8f, 3.2f, 9);
            d.Body = g =>
            {
                int[] hue = { 0xF82020, 0xFF8020, 0xFFE828, 0x28D830, 0x30C8F0, 0x3848F0, 0x9038D8 }; int cloud = g.Mat(Stuff.Fur, 0xFFFFFF, 1.15f), mist = g.Mat(Stuff.Fur, 0xC8C4F4, 1.1f), gold = g.Mat(Stuff.Gold, 0xF8D040, 1.1f);
                for (int i = 0; i < 7; i++) { int c = g.Mat(Stuff.Slime, hue[i], 1.05f, 0.35f); float r = 0.43f - i * 0.036f; g.Loft(c, Curve(g.N(16), t => { float a = 0.12f + t * 2.90f; return V(Cs(a) * r, Sn(a) * r * 1.02f - 0.10f, 0.006f * (i % 2)); }), t => new Vector2(0.040f, 0.0195f), Statue.Circle6, Vector3.forward); }
                foreach (float m in new[] { -1f, 1 }) foreach (var (x, y, z, q, s) in new[] { (0.33f, -0.10f, 0f, 0.105f, 0), (0.23f, -0.14f, 0.02f, 0.085f, 1), (0.43f, -0.14f, -0.01f, 0.080f, 1), (0.33f, -0.19f, -0.03f, 0.090f, 0), (0.40f, -0.06f, 0.03f, 0.060f, 0) }) g.Tube(s == 0 ? cloud : mist, Curve(5, t => V(m * x, y + q * 0.85f * (2 * t - 1), z)), t => q * Bead(t), 8); SwTurned(g, gold, "60,-14 66,0 60,14", V(0, -0.12f, 0), V(0.3f, 0.2f, 1), 12); for (int k = 0; k < 4; k++) { float a = k * 1.5708f + 0.785f; SwShard(g, gold, V(0, -0.12f, 0), V(Cs(a), Sn(a), 0), 0.13f, 0.018f, 0.018f, 0.7f, 0.2f); }
            };
        }

        /// <summary>A lash of kelp out of the Riverborn's beard, foam on it, and the one small fish that had been living there.</summary>
        [Shot("The Seaweed Sword")]
        private static void SwSeaweedShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 1.0f, 1.2f, 0.08f, 0.45f, 0.6f, 0.7f).Circles(Bit.Bubble, 0xD0FFF8, 3, 0.45f, 0.9f, 0.08f).Trails(Bit.Bubble, 0xC8FCF4, 9, 0.08f, 0.9f, 0.3f, 0.6f).Trails(Bit.Leaf, 0x389898, 4, 0.11f, 0.9f, 0.4f, 0, 1.2f).Hits(Bit.Leaf, 0x50B8B0, 10, 0.15f, 1.2f, 2, 2, 2.4f).Hits(Bit.Droplet, 0x60C8D0, 11, 0.09f, 0.7f, 2.4f, 2.6f, 8).Hits(Bit.Bubble, 0xD8FFF8, 6, 0.13f, 1.1f, 1.2f, 1.2f);
            d.Body = g =>
            {
                int teal = g.Mat(Stuff.Leaf, 0x40A8A8, 1.1f), light = g.Mat(Stuff.Leaf, 0x88F0E0, 1.15f), navy = g.Mat(Stuff.Leaf, 0x1C4478, 1.1f), pod = g.Mat(Stuff.Slime, 0xA8FFE8, 1.05f, 0.3f), foam = g.Mat(Stuff.Slime, 0xF0FFFF, 1.1f, 0.25f), fish = g.Mat(Stuff.Scale, 0xF89838, 1.1f, 0, 0.5f), eye = g.Mat(Stuff.Slime, 0x101018);
                for (int k = 0; k < 5; k++) { float p = k * Tau / 5, l = 0.90f - 0.09f * (k % 3); int q = k; Vector3 Mid(float t) { float a = p + t * 4.4f, r = 0.040f + 0.125f * Sn(0.15f + t * 2.6f); return V(Cs(a) * r, 0.42f - l * t, Sn(a) * r); } float W(float t) => 0.072f * (0.25f + Sn(Math.Min(1, t * 1.04f) * 2.9f)); g.S.Loft(k % 3 == 0 ? light : k % 3 == 1 ? teal : navy, Curve(g.N(17), Mid), t => new Vector2(W(t) * (1 + 0.22f * Sn(t * 34 + q)), 0.013f), Statue.Edge4, V(-Sn(p), 0.2f, Cs(p)), t => (0, 0, 0), false, 170); for (int i = 0; i < 2; i++) { float t = 0.35f + 0.3f * i; SwDot(g, pod, Mid(t) * 1.02f + V(Mid(t).x, 0, Mid(t).z) * 0.35f, 0.030f - 0.006f * i, 1.3f); } }
                for (int i = 0; i < 6; i++) { float a = i * 1.05f; SwDot(g, foam, V(Cs(a) * 0.075f, 0.40f + 0.035f * Sn(i * 2.5f), Sn(a) * 0.075f), 0.040f); } var o = V(0.05f, 0.05f, 0); g.Loft(fish, new[] { o - V(0, 0.09f, 0), o - V(0, 0.05f, 0), o + V(0, 0.03f, 0), o + V(0, 0.085f, 0), o + V(0, 0.11f, 0) }, t => t < 0.1f ? new Vector2(0.065f, 0.006f) : t < 0.3f ? new Vector2(0.020f, 0.012f) : new Vector2(0.062f, 0.036f) * (t > 0.9f ? 0.25f : t > 0.7f ? 0.7f : 1), Statue.Circle8, Vector3.forward); foreach (float m in new[] { -1f, 1 }) SwDot(g, eye, o + V(m * 0.030f, 0.070f, -0.018f), 0.013f);
            };
        }

        /// <summary>The spear, and the shout. You can see it coming off the whistle in rings: his name, again.</summary>
        [Shot("Throwing Spear")]
        private static void SwJavelinShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 1.6f, 1.3f, 0.05f, 0.5f, 0.5f, 0.8f).Trails(Bit.Page, 0xB02038, 4, 0.07f, 0.8f, 0.3f, 0.1f, 1).Hits(Bit.Scrap, 0x9CB0C8, 6, 0.12f, 0.9f, 2.8f, 2.4f, 8).Hits(Bit.Note, 0xE84858, 3, 0.20f, 1.1f, 1.2f, 1.8f).Hits(Bit.Thorn, 0x3A2018, 6, 0.13f, 0.9f, 2.6f, 2.4f, 8);
            d.Body = g =>
            {
                int slate = g.Mat(Stuff.Steel, 0x5C5884, 0.95f), edge = g.Mat(Stuff.Steel, 0xD8F0F4, 1.0f), wood = g.Mat(Stuff.Wood, 0x3C2418, 1.3f), red = g.Mat(Stuff.Cloth, 0xC82040, 1.1f), bone = g.Mat(Stuff.Bone, 0xE0D4B8), shout = g.Mat(Stuff.Glow, 0xF05868, 0.85f, 0.6f), hole = g.Mat(Stuff.Chitin, 0x0C0C14);
                g.Tube(wood, V(0, -0.50f, 0), V(0, 0.22f, 0), 0.015f, 0.022f, 7); for (int k = 0; k < 2; k++) { float a = k * 1.5708f; SwPlate(g, slate, edge, SwBoth("0,540 34,430 44,360 30,300 92,190 40,240 0,220"), 0.016f, 0.018f, 0.002f, p => V(p.z * Cs(a) + p.x * Sn(a), p.y, p.z * Sn(a) - p.x * Cs(a)), null, 3); } SwTurned(g, slate, "20,130 ~40,175 ~34,220 20,240", default, null, 8); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; SwDot(g, hole, V(Cs(a) * 0.036f, 0.18f, Sn(a) * 0.036f), 0.012f); }
                for (int i = 0; i < 4; i++) { float r = 0.075f + 0.042f * i, y = 0.17f - 0.095f * i; g.Tube(shout, Curve(16, t => V(Cs(t * Tau) * r, y, Sn(t * Tau) * r)), t => 0.012f - 0.002f * i, 4); } for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Sheet(red, 2, 9, (u, v) => V(Cs(a), 0, Sn(a)) * (0.02f + 0.07f * v) + V(-Sn(a), 0, Cs(a)) * ((u - 0.5f) * 0.055f + 0.03f * Sn(v * 8 + i)) + V(0, 0.12f - 0.40f * v, 0)); } foreach (float y in new[] { -0.10f, -0.30f }) SwTurned(g, bone, "20,-12 26,0 20,12", V(0, y, 0), null, 7); for (int i = 0; i < 3; i++) { float a = i * Tau / 3 + 0.5f; SwPlate(g, red, red, "14,-320 60,-380 60,-500 14,-480", 0.005f, 0.008f, 0.002f, p => V(Cs(a) * p.z - Sn(a) * p.x, p.y, Sn(a) * p.z + Cs(a) * p.x), null, 3); }
            };
        }

        /// <summary>One moon, where Bel has two. It comes edge first, with three ribs behind it, and what it has cut before is still dripping.</summary>
        [Shot("Thusala's Slasher")]
        private static void SwThusalaShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.08f, 0.5f, 0.7f, 0.4f).Trails(Bit.Droplet, 0xA01020, 11, 0.07f, 0.7f, 0.3f, 0.1f, 6).Trails(Bit.Mist, 0xA8B8C8, 4, 0.16f, 0.6f, 0.2f, 0.1f).Hits(Bit.Droplet, 0xA81020, 16, 0.10f, 0.8f, 2.8f, 2.2f, 8).Hits(Bit.Bone, 0xE8F0D4, 5, 0.15f, 1, 2.4f, 2.6f, 8);
            d.Body = g =>
            {
                int steel = g.Mat(Stuff.Steel, 0x707CAC, 0.95f), edge = g.Mat(Stuff.Steel, 0xF4FAE4, 1.0f), bone = g.Mat(Stuff.Bone, 0xF0F4DC, 1.05f), blood = g.Mat(Stuff.Slime, 0xB01020, 1, 0.12f), soul = g.Mat(Stuff.Glow, 0x98F8C8, 1, 0.9f), dark = g.Mat(Stuff.Chitin, 0x28242E);
                SwLay(g, steel, steel, "-330,-140 ~-250,130 ~0,260 ~250,130 330,-140 ~200,40 ~0,110 ~-200,40", 0.040f, 0.022f, 0, 0.008f); SwLay(g, edge, edge, "-480,-280 ~-370,170 ~0,430 ~370,170 480,-280 ~290,110 ~0,245 ~-290,110", 0.028f, 0.060f, 0, 0.002f); foreach (float x in new[] { -0.24f, -0.05f, 0.17f }) { float q = 0.30f - Math.Abs(x) * 0.6f; g.Tube(blood, new[] { V(x, q + 0.09f, -0.030f), V(x * 1.02f, q, -0.036f), V(x * 1.03f, q - 0.11f, -0.034f) }, t => 0.012f + 0.014f * t, 5); }
                for (int i = 0; i < 3; i++) { float x = (i - 1) * 0.16f; g.Loft(bone, SwWay(g, 7, V(x * 0.7f, 0.10f, 0), V(x * 1.2f, -0.06f, -0.05f), V(x * 1.5f, -0.22f, -0.02f), V(x * 1.35f, -0.36f, 0.05f)), t => new Vector2(0.030f, 0.028f) * (1.08f - 0.85f * t), Statue.Circle6, Vector3.forward); } SwBlock(g, dark, V(0, 0.09f, 0), V(0.120f, 0.060f, 0.055f), 0.25f); SwFace(g, bone, soul, V(0, 0.10f, -0.045f), V(0, 0, -1), 0.150f);
            };
        }

        /// <summary>A hat. It is not known whose.</summary>
        [Shot("Unstable Anomaly")]
        private static void SwAnomalyShot(ShotDesign d)
        {
            SwShot(d, Flight.Tumble, 1.0f, 1.1f, 0.10f, 0.4f, 0.9f, 0.2f).Circles(Bit.Page, 0x48FF20, 4, 0.55f, 1.5f, 0.06f).Trails(Bit.Page, 0x50FF28, 9, 0.05f, 0.5f, 0.4f, 0.2f).Trails(Bit.Glow, 0x40F018, 5, 0.09f, 0.4f, 0.2f, 0.1f).Hits(Bit.Card, 0xF8F8F0, 5, 0.15f, 1.2f, 2.2f, 2.4f, 2).Hits(Bit.Page, 0x50FF28, 10, 0.07f, 0.8f, 2.8f, 2, 2).Hits(Bit.Spark, 0x80FF50, 12, 0.06f, 0.3f, 4.5f, 1.4f, 3);
            d.Body = g =>
            {
                int felt = g.Mat(Stuff.Cloth, 0x505058, 1.05f), dark = g.Mat(Stuff.Cloth, 0x26262C, 1.1f), band = g.Mat(Stuff.Cloth, 0xD01818, 1.1f), green = g.Mat(Stuff.Glow, 0x48FF18, 0.95f, 0.9f), hot = g.Mat(Stuff.Glow, 0xE0FFB0, 1, 1.2f), card = g.Mat(Stuff.Bone, 0xF8F4E8, 1.1f);
                SwTurned(g, dark, "270,-215 ~400,-205 ~470,-165 460,-145 ~390,-180 280,-190", default, null, 24, 1, null, false, 4); g.Tube(green, Curve(22, t => V(Cs(t * Tau) * 0.468f, -0.155f, Sn(t * Tau) * 0.468f)), t => 0.016f, 4); SwTurned(g, felt, "280,-190 ~255,0 290,270 278,285 1,288", default, null, 24, 1, null, false, 4); SwTurned(g, band, "284,-188 274,-95", default, null, 24); SwTurned(g, dark, "262,-216 238,-80 1,-60", default, null, 20); SwPlate(g, band, band, "0,-190 70,-90 150,-120 120,-30 40,-60 -20,-100", 0.012f, 0.010f, 0.004f, p => V(0.275f + p.x, p.y, p.z)); SwPlate(g, card, card, "-60,-60 60,-60 60,110 -60,110", 0.006f, 0.006f, 0.003f, p => V(0.06f + p.z * 0.9f, p.y - 0.08f, -0.285f + p.x - 0.2f * p.y));
                // what is in it, instead of a rabbit
                for (int i = 0; i < 7; i++) { float a = i * 2.4f; SwLick(g, i % 3 == 0 ? hot : green, V(Cs(a) * 0.10f, -0.13f, Sn(a) * 0.10f), V(Cs(a) * 0.30f, -1, Sn(a) * 0.30f).normalized, V(-Sn(a), 0, Cs(a)) * 0.6f, 0.32f + 0.05f * (i % 3), 0.050f); } for (int i = 0; i < 5; i++) { float a = i * 1.26f; SwBlock(g, i % 2 == 0 ? green : hot, V(Cs(a) * 0.20f, -0.34f - 0.05f * (i % 3), Sn(a) * 0.20f), Vector3.one * 0.026f, 0.12f); }
            };
        }

        /// <summary>A berry. They look sweet. This one has thorns wound round it, for those who had made up their minds.</summary>
        [Shot("Vinesword")]
        private static void SwVineShot(ShotDesign d)
        {
            SwShot(d, Flight.Tumble, 0.7f, 1.0f, 0.10f, 0.4f, 0.5f, 0.3f).Trails(Bit.Leaf, 0x3C8C38, 6, 0.11f, 0.9f, 0.4f, 0.1f, 1.2f).Trails(Bit.Droplet, 0x4818A0, 5, 0.06f, 0.6f, 0.3f, 0, 5).Hits(Bit.Droplet, 0x5020B8, 16, 0.11f, 0.8f, 2.8f, 2.4f, 8).Hits(Bit.Petal, 0xC078B0, 7, 0.13f, 1.3f, 1.8f, 2, 1.8f).Hits(Bit.Thorn, 0x4C7838, 6, 0.12f, 0.9f, 2.8f, 2.2f, 7);
            d.Body = g =>
            {
                int berry = g.Mat(Stuff.Slime, 0x3A14A0, 0.95f, 0.10f), shine = g.Mat(Stuff.Slime, 0xB8A0FF, 1.1f, 0.4f), green = g.Mat(Stuff.Leaf, 0x3C9838, 1.05f), deep = g.Mat(Stuff.Leaf, 0x1C6824, 1), vine = g.Mat(Stuff.Wood, 0x5C8C48, 1.1f), thorn = g.Mat(Stuff.Horn, 0xD0C890), petal = g.Mat(Stuff.Leaf, 0xC070A8, 1.1f), yolk = g.Mat(Stuff.Gold, 0xF0D860);
                SwTurned(g, berry, "1,-350 ~150,-320 ~290,-190 ~325,-30 ~280,130 ~150,220 1,235", default, null, 20, 1, null, false, 4); foreach (var (x, y, z, q) in new[] { (-0.15f, 0.06f, -0.235f, 0.050f), (-0.10f, 0.11f, -0.235f, 0.026f) }) SwDot(g, shine, V(x, y, z), q); for (int i = 0; i < 5; i++) { float a = i * Tau / 5; var o = V(Cs(a), 0, Sn(a)); g.Leaf(i % 2 == 0 ? green : deep, V(0, 0.22f, 0) + o * 0.02f, V(0, 0.28f, 0) + o, 0.40f); } g.Tube(vine, SwWay(g, 7, V(0, 0.21f, 0), V(0.02f, 0.32f, 0.01f), V(0.10f, 0.42f, 0.03f)), t => 0.034f * (1.05f - 0.4f * t), 6);
                for (int k = 0; k < 2; k++) { float p = k * 2.2f, lean = k == 0 ? 0.45f : -0.55f; Vector3 Round(float t) { float a = p + t * Tau * 0.92f; return V(Cs(a) * 0.325f, -0.05f + lean * Cs(a) * 0.30f, Sn(a) * 0.325f) * 0.99f; } g.Tube(vine, Curve(g.N(20), Round), t => 0.026f * Sn(0.2f + t * 2.75f), 5); for (int i = 0; i < 7; i++) { var o = Round(0.10f + 0.13f * i); SwSpike(g, thorn, o, o.normalized, Vector3.zero, 0.12f, 0.022f); } } SwBloom(g, petal, yolk, V(0.21f, 0.16f, -0.15f), V(0.8f, 0.5f, -0.7f), 0.15f, 5, 0.5f, 1);
            };
        }

        /// <summary>The colours go ahead. What is left of them, at any rate: torn, on fire at the hem, and nobody has taken them down yet.</summary>
        [Shot("Warbringer's Flagpole")]
        private static void SwFlagShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.3f, 0.10f, 0.6f, 0.9f, 0.6f).Trails(Bit.Page, 0xD02040, 8, 0.10f, 0.9f, 0.4f, 0.2f, 0.9f).Trails(Bit.Ember, 0xF85048, 6, 0.05f, 0.5f, 0.4f, 0.7f).Hits(Bit.Page, 0xD82040, 12, 0.15f, 1.3f, 2.2f, 2.2f, 2).Hits(Bit.Page, 0x781050, 6, 0.13f, 1.3f, 2, 2.4f, 2).Hits(Bit.Thorn, 0x4A3A50, 5, 0.15f, 0.9f, 2.6f, 2.6f, 8);
            d.Body = g =>
            {
                int red = g.Mat(Stuff.Cloth, 0xF82848, 1.2f, 0.12f), wine = g.Mat(Stuff.Gold, 0xF8C850, 1.05f), gold = g.Mat(Stuff.Gold, 0xF8D068, 1.1f), pole = g.Mat(Stuff.Wood, 0x54446A, 1.15f), steel = g.Mat(Stuff.Steel, 0xD0C8F0, 0.95f), ember = g.Mat(Stuff.Glow, 0xFF6040, 0.9f, 0.7f);
                // the staff lies across, the point ahead on it; the cloth streams back in waves
                g.Tube(pole, V(-0.40f, 0.30f, 0), V(0.40f, 0.30f, 0), 0.026f, 0.026f, 8); foreach (float m in new[] { -1f, 1 }) SwTurned(g, gold, "26,-10 ~46,20 ~30,52 1,80", V(m * 0.39f, 0.30f, 0), V(m, 0, 0), 9); SwLay(g, steel, steel, "0,580 60,440 38,400 110,410 60,330 -60,330 -110,410 -38,400 -60,440", 0.030f, 0.026f); SwTurned(g, gold, "44,-30 60,0 44,30", V(0, 0.32f, 0), Vector3.up, 8, 1, null, true);
                Vector3 Cloth(float u, float v) { float torn = v > 0.80f ? 0.17f * (v - 0.80f) / 0.20f * (0.5f + 0.5f * Sn(u * 27) + 0.5f * Sn(u * 11 + 1)) : 0; return V((u - 0.5f) * 0.68f * (1 - 0.16f * v), 0.28f - 0.76f * v + torn, 0.055f * Sn(v * 9 + u * 1.6f) * (0.3f + v)); } g.S.Sheet(red, 14, 13, Cloth, (u, v) => (0, 0, 0), (u, v) => 0.74f + 0.26f * Cs(v * 9 + u * 1.6f)); foreach (float z in new[] { -0.012f, 0.012f }) { float h = z; foreach (var (a, b) in new[] { (0.02f, 0.11f), (0.89f, 0.98f) }) g.S.Sheet(wine, 1, 12, (u, v) => Cloth(Mathf.Lerp(a, b, u), v * 0.90f) + V(0, 0, h), (u, v) => (0, 0, 0)); foreach (string s in new[] { "500,200 500,680", "390,330 610,330", "~300,300 ~270,480 ~400,650", "~700,300 ~730,480 ~600,650", "380,200 370,130 440,165 500,110 560,165 630,130 620,200 380,200" }) { var p = SwPath(s, 4, false, out _); g.Tube(gold, Array.ConvertAll(p, w => Cloth(w.x, w.y) + V(0, 0, h * 1.6f)), t => 0.010f, 4); } } for (int i = 0; i < 6; i++) SwDot(g, ember, Cloth(0.08f + 0.17f * i, 0.99f), 0.016f);
            };
        }
    }
}
