using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Oryx and his court: what each of them throws has his face on it.
    public static partial class Sculptor
    {
        private static bool GdHas(ShotDesign d, string w) => d.Shot.IndexOf(w, StringComparison.Ordinal) >= 0;

        // ---- Oryx: his own skull in steel, horns laid back, coming at you; and the arms he won his name with

        /// <summary>The head of an oryx: a long face, burning eyes, two long horns swept back.</summary>
        private static void GdmOryx(Forge g, in GdM m, Vector3 at, Vector3 front, Vector3 up, float size)
        {
            var P = GdOn(at, front, up, size); var r = Vector3.Cross(front, up); g.Loft(m.Dark, new[] { P(0, -0.16f, 0), P(0, 0.02f, 0.02f), P(0, 0.26f, 0), P(0, 0.48f, -0.01f) }, t => new Vector2(0.20f, 0.17f) * size * (t < 0.01f ? 0.7f : t < 0.4f ? 1 : t < 0.7f ? 0.66f : 0.30f), Statue.Circle8, r, false, 170); g.Loft(m.Trim, new[] { P(0, -0.12f, 0.16f), P(0, 0.10f, 0.17f), P(0, 0.44f, 0.06f) }, t => new Vector2(0.055f, 0.035f) * size, Statue.Edge4, r, true, 190); foreach (float s in new[] { -1f, 1 }) { g.Ball(m.Glow, P(s * 0.125f, 0.10f, 0.09f), 0.058f * size); g.Ball(m.Glow, P(s * 0.125f, 0.10f, -0.09f), 0.050f * size); var a = P(s * 0.10f, -0.08f, 0.04f); var b = P(s * 0.27f, -0.30f, 0.06f); var c = P(s * 0.24f, -0.78f, 0.02f); g.Tube(m.Trim, g.Way(9, t => (1 - t) * (1 - t) * a + 2 * t * (1 - t) * b + t * t * c), t => 0.068f * size * (1.04f - t) * (1 + 0.08f * Sn(t * 50)), 7); g.Horn(m.Trim, P(s * 0.16f, 0.00f, -0.03f), (r * s - front * 0.3f).normalized, front * -0.5f, 0.22f * size, 0.040f * size, 0, 5); }
        }
        private static Func<Forge, GdM> GdOryxStuff(ShotDesign d, int steel, int horn, float take = 0.55f) => GdStuff(d, Stuff.Steel, steel, Stuff.Chitin, 0x18161E, Stuff.Horn, horn, take, 1.1f);

        /// <summary>White: cold steel out of the dark. Exalted: the same weapons, burning gold.</summary>
        [Shot("Oryx the Mad God 3")] private static void GdOryx3Shots(ShotDesign d)
        {
            bool gold = GdHas(d, "Exalted"); d.Bare(); bool big = GdHas(d, "Big"); string k = GdHas(d, "Missile") ? big ? "missile" : "bolt" : GdHas(d, "Spike") ? "spike" : GdHas(d, "Wheel") ? "wheel" : GdHas(d, "Spinner") ? "spinner" : GdHas(d, "Ball") ? "ball" : GdHas(d, "Blast") ? "blast" : GdHas(d, "Wave") ? big ? "wave" : "boomerang" : GdHas(d, "Big Bolt") ? "bigbolt" : GdHas(d, "Bolt") ? "sword" : GdHas(d, "Bash") ? "bash" : GdHas(d, "Glaive") ? "glaive" : GdHas(d, "Spear") ? "spear" : GdHas(d, "Slash") ? "slash" : "orb"; GdShot(d, k, GdOryxStuff(d, gold ? 0xF0C050 : 0xD0D4E4, gold ? 0xFFF0C8 : 0xE8E0D0), GdmOryx, big ? 1.10f : 1.05f); if (k == "boomerang") d.Spin = -1;
            if (gold) d.Trails(Bit.Ember, 0xFFC040, 16, 0.06f, 0.6f, 0.5f, 1.0f).Hits(Bit.Ember, 0xFFC040, 14, 0.08f, 0.8f, 3, 2.4f, 5).Hits(Bit.Crystal, 0xFFE8A0, 5, 0.12f, 0.8f, 2.6f, 2.2f, 7); else d.Trails(Bit.Spark, 0xC8C0FF, 10, 0.05f, 0.35f, 0.5f, 0.3f).Trails(Bit.Smoke, 0x1C1626, 4, 0.16f, 0.6f, 0.2f, 0.3f).Hits(Bit.Scrap, 0xC8CCDC, 6, 0.10f, 0.8f, 3, 2.4f, 8).Hits(Bit.Spark, d.Rgb, 10, 0.06f, 0.4f, 4, 1.6f, 4); if (GdHas(d, "Bash") || GdHas(d, "Wave")) d.Wave = 0.9f; d.Light = gold ? 1.3f : 0.9f;
        }
        [Shot("Oryx the Mad God 1")] private static void GdOryx1Shots(ShotDesign d) => GdOryxOld(d, 0xB8BCC4, 0xD8CCB0);
        [Shot("Oryx the Mad God 2")] private static void GdOryx2Shots(ShotDesign d) => GdOryxOld(d, 0x9094A0, 0xD0C4A8);
        [Shot("ROTF Oryx the Mad God")] private static void GdOryx4Shots(ShotDesign d) => GdOryxOld(d, 0xA87850, 0xE0A860);
        private static void GdOryxOld(ShotDesign d, int steel, int horn)
        {
            d.Bare(); bool fire = GdHas(d, "Fire") || GdHas(d, "Flame"), stun = GdHas(d, "Stunner"); string k = GdHas(d, "Shield") ? "bash" : GdHas(d, "Blade") ? "greatsword" : GdHas(d, "Gray Spinner") ? "spinner" : GdHas(d, "Bubble") ? "orb" : GdHas(d, "Ball Blast") || GdHas(d, "Superblast") ? "blast" : GdHas(d, "Ball") ? "ball" : GdHas(d, "Flame") ? "missile" : GdHas(d, "Fire Bolt") ? "bolt" : GdHas(d, "White Bolt") ? "sword" : GdHas(d, "Star") ? "star" : "bullet"; GdShot(d, k, GdHas(d, "Dark Gray") ? GdStuff(d, Stuff.Chitin, 0x4C505C, Stuff.Chitin, 0x18161E, Stuff.Horn, horn, 0.25f, 1) : GdOryxStuff(d, steel, horn, k == "star" || fire ? 0.75f : 0.4f), GdmOryx, stun ? 1.15f : 1.05f);
            if (fire) d.Trails(Bit.Ember, d.Rgb, 18, 0.06f, 0.6f, 0.5f, 1.1f).Hits(Bit.Ember, d.Rgb, 12, 0.07f, 0.8f, 3, 2.4f, 5); else d.Trails(Bit.Spark, d.Rgb, 9, 0.05f, 0.35f, 0.5f, 0.3f).Hits(Bit.Scrap, 0xB0B4C0, 5, 0.10f, 0.8f, 3, 2.4f, 8).Hits(Bit.Spark, d.Rgb, 10, 0.06f, 0.4f, 4, 1.6f, 4); if (k == "bash") d.Wave = 0.9f;
        }

        // ---- Gemsbok pays in coin

        /// <summary>A coin with a crowned head on it, thick as a finger, clipped at the rim.</summary>
        private static void GdmCoin(Forge g, in GdM m, Vector3 at, Vector3 front, Vector3 up, float size)
        {
            var P = GdOn(at, front, up, size); var r = Vector3.Cross(front, up); g.Loft(m.Trim, new[] { P(0, 0, -0.075f), P(0, 0, 0.075f) }, t => Vector2.one * 0.40f * size, Statue.Circle(12), r, true, 190); foreach (float z in new[] { -1f, 1 }) { g.Ring(m.Main, P(0, 0, z * 0.08f), up, 0.34f * size, 0.040f * size); g.Ball(m.Dark, P(0, -0.04f, z * 0.07f), 0.13f * size); for (int i = 0; i < 3; i++) GdLeaf(g, m.Glow, P((i - 1) * 0.10f, 0.03f, z * 0.10f), P((i - 1) * 0.16f, 0.24f + (i == 1 ? 0.05f : 0), z * 0.10f), r, 0.060f * size, 0.040f * size, 0.25f, 1); g.Loft(m.Glow, new[] { P(-0.14f, 0.04f, z * 0.10f), P(0.14f, 0.04f, z * 0.10f) }, t => Vector2.one * 0.035f * size, Statue.Square, front, true); }
        }
        [Shot("Treasurer Gemsbok")] private static void GdGemsbokShots(ShotDesign d)
        {
            d.Bare(); char last = d.Shot[d.Shot.Length - 1]; int core = d.Shot[Math.Max(0, d.Shot.Length - 2)] != ' ' ? -1 : last == 'R' ? 0xFF4838 : last == 'B' ? 0x4C8CFF : last == 'G' ? 0x48E058 : last == 'Y' ? 0xFFE040 : -1; /* the colour in the middle tells them apart */ string k = GdHas(d, "Shuriken") ? "star" : GdHas(d, "Wave") ? "wave" : GdHas(d, "Bolt") ? "dagger" : GdHas(d, "Spinner") ? "wheel" : GdHas(d, "Trishot") ? "missile" : "spike"; GdShot(d, k, GdStuff(d, Stuff.Crystal, 0x9040E0, Stuff.Chitin, 0x1E1428, Stuff.Gold, 0xF0B838, core >= 0 ? 0.25f : 0.80f, 1.0f, core), GdmCoin, 1.05f); d.Trails(Bit.Coin, 0xFFC838, 3, 0.10f, 0.8f, 0.4f, 0.6f, 5).Trails(Bit.Spark, d.Rgb, 10, 0.05f, 0.45f, 0.3f, 0.3f).Hits(Bit.Coin, 0xFFC838, 9, 0.12f, 1, 2.2f, 3, 9).Hits(Bit.Crystal, d.Rgb, 5, 0.11f, 0.8f, 2.6f, 2.2f, 7);
        }

        // ---- Dammah signs, and a door opens

        /// <summary>A door the size of a shield: an eye in a ring, golden antlers over it.</summary>
        private static void GdmDoor(Forge g, in GdM m, Vector3 at, Vector3 front, Vector3 up, float size)
        {
            var P = GdOn(at, front, up, size); var r = Vector3.Cross(front, up); g.Ring(m.Trim, at, up, 0.27f * size, 0.060f * size); g.Loft(m.Dark, new[] { P(0, 0, -0.05f), P(0, 0, 0.05f) }, t => Vector2.one * 0.26f * size, Statue.Circle10, r, true, 100); foreach (float z in new[] { -1f, 1 }) { g.Loft(m.Glow, new[] { P(0, -0.20f, z * 0.07f), P(0, 0, z * 0.09f), P(0, 0.20f, z * 0.07f) }, t => new Vector2(0.095f, 0.030f) * size * (t > 0.2f && t < 0.8f ? 1 : 0.05f), Statue.Edge4, r, true); g.Ball(m.Dark, P(0, 0, z * 0.11f), 0.045f * size); } foreach (float s in new[] { -1f, 1 }) { Vector3 A(float t) => P(s * (0.18f + 0.30f * Sn(t * 1.7f)), 0.18f - 0.10f * t - 0.42f * t * t, 0); g.Tube(m.Trim, g.Way(8, A), t => 0.046f * size * (1.08f - 0.85f * t), 6); for (int i = 0; i < 3; i++) g.Horn(m.Trim, A(0.25f + 0.25f * i), (r * s + front * (0.7f - 0.3f * i)).normalized, front * 0.4f, 0.17f * size, 0.030f * size, 0, 5); }
        }
        [Shot("O3C Boss")] private static void GdDammahShots(ShotDesign d)
        {
            d.Bare(); string k = GdHas(d, "Disk") ? "disk" : GdHas(d, "Missile") ? "missile" : GdHas(d, "Beam") ? "beam" : GdHas(d, "axe") ? "axe" : GdHas(d, "Pike") ? "pike" : GdHas(d, "Spike") ? "spike" : GdHas(d, "Shockwave") ? "wave" : GdHas(d, "Star") ? "star" : "bullet"; GdShot(d, k, GdStuff(d, Stuff.Chitin, 0x4A3A58, Stuff.Chitin, 0x141018, Stuff.Gold, 0xD8A840, 0.6f, 1.2f), GdmDoor, 1.05f); d.Trails(Bit.Page, 0xE8DCC0, 3, 0.10f, 0.8f, 0.4f, 0.3f, 1.4f).Trails(Bit.Glow, d.Rgb, 8, 0.07f, 0.5f, 0.3f, 0.2f).Hits(Bit.Page, 0xE8DCC0, 5, 0.13f, 1.2f, 1.8f, 2.0f, 2).Hits(Bit.Ring, d.Rgb, 2, 0.30f, 0.5f, 0.4f, 0.4f, 0).Hits(Bit.Spark, d.Rgb, 9, 0.06f, 0.4f, 3.4f, 1.4f, 3);
        }

        // ---- Beisa: every weapon of the arena, each used before

        /// <summary>A gladiator's helm: a grille, a crest like a saw.</summary>
        private static void GdmHelm(Forge g, in GdM m, Vector3 at, Vector3 front, Vector3 up, float size)
        {
            var P = GdOn(at, front, up, size); var r = Vector3.Cross(front, up); g.Loft(m.Trim, new[] { P(0, -0.24f, 0), P(0, -0.10f, 0), P(0, 0.14f, 0), P(0, 0.30f, 0) }, t => Vector2.one * size * (t < 0.01f ? 0.21f : t < 0.4f ? 0.235f : t < 0.8f ? 0.20f : 0.07f), Statue.Circle8, r, false, 175); foreach (float z in new[] { -1f, 1 }) { for (int i = 0; i < 3; i++) g.Loft(m.Glow, new[] { P((i - 1) * 0.11f, 0.00f, z * 0.215f), P((i - 1) * 0.09f, 0.16f, z * 0.195f) }, t => new Vector2(0.032f, 0.025f) * size, Statue.Edge4, r, true); g.Loft(m.Dark, new[] { P(-0.21f, -0.06f, z * 0.13f), P(0, -0.05f, z * 0.235f), P(0.21f, -0.06f, z * 0.13f) }, t => Vector2.one * 0.034f * size, Statue.Edge4, front, true); } g.Loft(m.Main, new[] { P(0, 0.26f, 0), P(0, 0.05f, 0), P(0, -0.22f, 0), P(0, -0.48f, 0) }, t => new Vector2(0.035f, t < 0.01f ? 0.10f : 0.33f - 0.10f * t) * size, Statue.Edge4, r, true, 185); foreach (float s in new[] { -1f, 1 }) g.Horn(m.Trim, P(s * 0.17f, -0.05f, 0), (r * s + front * 0.2f).normalized, front * 0.8f, 0.34f * size, 0.058f * size, 0, 6);
        }
        [Shot("O3B Boss")] private static void GdBeisaShots(ShotDesign d)
        {
            d.Bare(); string s = d.Shot, k = GdHas(d, "axe") ? "axe" : GdHas(d, "Claymore") ? "claymore" : GdHas(d, "Greatsword") ? "greatsword" : GdHas(d, "Halberd") ? "halberd" : GdHas(d, "Katana") ? "katana" : GdHas(d, "Pike") ? "pike" : GdHas(d, "Stab") ? "dagger" : GdHas(d, "Spear") ? "spear" : GdHas(d, "Boomerang") ? "boomerang" : GdHas(d, "Ball") ? "ball" : GdHas(d, "Blast") ? "blast" : GdHas(d, "Disk") ? "disk" : GdHas(d, "Wave") ? "wave" : GdHas(d, "Big Bolt") ? "bigbolt" : GdHas(d, "Bolt") ? "sword" : GdHas(d, "Wheel") ? GdHas(d, "Big") ? "ring" : "wheel" : GdHas(d, "Bash") ? "bash" : GdHas(d, "Missile") ? "missile" : GdHas(d, "Spike") ? "spike" : GdHas(d, "Spinner") ? "spinner" : "star"; GdShot(d, k, GdStuff(d, GdHas(d, "Black") ? Stuff.Chitin : Stuff.Steel, GdHas(d, "Black") ? 0x383E48 : 0xC0B8A8, Stuff.Leather, 0x2A1814, Stuff.Gold, 0xC89038, 0.55f, 1.0f), GdmHelm, 1.08f); d.Trails(Bit.Mist, 0xC8A878, 6, 0.14f, 0.5f, 0.3f, 0.1f).Trails(Bit.Spark, d.Rgb, 8, 0.05f, 0.3f, 0.6f, 0.3f, 3).Hits(Bit.Mist, 0xC8A878, 5, 0.28f, 0.7f, 1.4f, 0.6f, 0).Hits(Bit.Scrap, 0xC8B090, 6, 0.10f, 0.8f, 3, 2.4f, 8).Hits(Bit.Spark, d.Rgb, 9, 0.06f, 0.35f, 4, 1.8f, 5); if (k == "bash" || k == "wave" || k == "axe") d.Wave = 0.9f;
        }

        // ---- Leucoryx preaches

        /// <summary>His cross, its foot to heaven, a flame where it is crossed.</summary>
        private static void GdmCross(Forge g, in GdM m, Vector3 at, Vector3 front, Vector3 up, float size)
        {
            var P = GdOn(at, front, up, size); var r = Vector3.Cross(front, up); g.Loft(m.Trim, new[] { P(0, -0.46f, 0), P(0, 0.46f, 0) }, t => new Vector2(0.075f, 0.060f) * size * (1.15f - 0.3f * t), Statue.Square, r, true, 190); g.Loft(m.Trim, new[] { P(-0.28f, 0.16f, 0), P(0.28f, 0.16f, 0) }, t => new Vector2(0.070f, 0.056f) * size, Statue.Square, front, true, 190); foreach (var (x, y) in new[] { (-0.30f, 0.16f), (0.30f, 0.16f), (0f, 0.48f) }) g.Ball(m.Main, P(x, y, 0), 0.085f * size); foreach (float z in new[] { -1f, 1 }) GdLeaf(g, m.Glow, P(0, 0.02f, z * 0.07f), P(0, 0.36f, z * 0.09f), r, 0.105f * size, 0.040f * size, 0.35f, 0.5f);
        }
        /// <summary>A candle that is thrown before it has burnt down.</summary>
        private static void GdCandle(ShotDesign d) { d.How = Flight.Straight; d.Size = 1.05f; d.Body = g => { int wax = g.Mat(Stuff.Bone, ShMix(0xF4ECDC, GdInk(d), 0.25f), 1.1f), gold = g.Mat(Stuff.Gold, 0xE0A840), glow = g.Mat(Stuff.Glow, GdInk(d), 1, 1.4f), dark = g.Mat(Stuff.Leather, 0x201418); g.Tube(wax, g.Way(8, t => V(0, -0.38f + 0.50f * t, 0)), t => 0.095f - 0.012f * t, 8); for (int i = 0; i < 6; i++) { float a = i * 1.05f; g.Tube(wax, new[] { V(Sn(a) * 0.075f, 0.12f, Cs(a) * 0.075f), V(Sn(a) * 0.105f, 0.04f, Cs(a) * 0.105f), V(Sn(a) * 0.10f, -0.05f - 0.05f * (i % 3), Cs(a) * 0.10f) }, t => 0.024f * (0.7f + 0.6f * t), 5); } g.Tube(dark, V(0, 0.12f, 0), V(0, 0.20f, 0), 0.016f, 0.014f, 5); g.Loft(glow, new[] { V(0, 0.13f, 0), V(0, 0.24f, 0), V(0, 0.38f, 0), V(0, 0.54f, 0) }, t => Vector2.one * (t < 0.01f ? 0.04f : t < 0.4f ? 0.110f : t < 0.8f ? 0.070f : 0.003f), Statue.Circle6, V(1, 0, 0), false); g.Ring(gold, V(0, -0.36f, 0), V(0, 1, 0), 0.125f, 0.034f); foreach (float s in new[] { -1f, 1 }) { g.Horn(gold, V(s * 0.09f, -0.36f, 0), V(s, -0.3f, 0).normalized, V(0, -0.6f, 0), 0.22f, 0.040f, 0, 6); g.Horn(gold, V(0, -0.36f, s * 0.09f), V(0, -0.3f, s).normalized, V(0, -0.6f, 0), 0.22f, 0.040f, 0, 6); } }; }
        [Shot("Archbishop Leucoryx")] private static void GdLeucoryxShots(ShotDesign d)
        {
            d.Bare(); bool red = GdHas(d, "Red") || GdHas(d, "Chaos") || GdHas(d, "Mask"), violet = GdHas(d, "Purple"); string k = GdHas(d, "Wheel") ? "wheel" : GdHas(d, "Spinner") ? "spinner" : GdHas(d, "Baller") ? "ball" : GdHas(d, "Powerwave") ? "glaive" : GdHas(d, "Big Wave") ? "wave" : GdHas(d, "Powershot") ? "missile" : GdHas(d, "Dagger") ? "dagger" : GdHas(d, "Muramasa") ? "slash" : GdHas(d, "Cross") ? "mark" : GdHas(d, "Idol") || GdHas(d, "Big Blast") ? "blast" : GdHas(d, "Glaive") ? "glaive" : GdHas(d, "Big Spear") ? "spear" : GdHas(d, "Bash") ? "bash" : GdHas(d, "Star") ? "star" : GdHas(d, "Spike") ? "spike" : GdHas(d, "Vortex") ? "vortex" : GdHas(d, "Acid") || GdHas(d, "Spit") ? "bolt" : GdHas(d, "Bullet") ? "bullet" : "orb"; GdShot(d, k, GdStuff(d, violet ? Stuff.Crystal : Stuff.Chitin, violet ? 0x6030C0 : 0xD0D0DC, Stuff.Chitin, 0x1C1224, Stuff.Gold, 0xE0A840, 0.7f, 1.1f), GdmCross, 1.05f); if (GdHas(d, "Candle")) GdCandle(d);
            d.Trails(Bit.Smoke, 0xB8A8A0, 5, 0.15f, 0.8f, 0.2f, 0.7f).Trails(Bit.Ember, d.Rgb, 10, 0.05f, 0.5f, 0.3f, 0.7f).Hits(Bit.Flame, d.Rgb, 4, 0.22f, 0.45f, 1.2f, 1.2f, 0).Hits(Bit.Droplet, red ? 0xA01018 : 0xF0E8D8, 7, 0.08f, 0.8f, 2.2f, 2.4f, 7).Hits(Bit.Smoke, 0x8A7C78, 3, 0.30f, 0.9f, 0.9f, 0.9f, 0); if (k == "bash" || k == "wave") d.Wave = 0.9f; d.Light = 1.15f;
        }
    }
}
