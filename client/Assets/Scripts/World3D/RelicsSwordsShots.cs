using System;
using UnityEngine;
using RotfReborn.Magic;

namespace RotfReborn.World3D
{
    // What the swords throw: each shot is a thing out of its weapon's own story, in the colours of its picture. First the tools, then the swords that belong to sets.
    public static partial class Sculptor
    {
        /// <summary>A shot begun anew. spin: -1 keeps a Disc's edge forward; head, ribbon: how much light stays round it and behind it.</summary>
        private static ShotDesign SwShot(ShotDesign d, Flight how, float spin, float size, float head = 0.10f, float ribbon = 0.40f, float light = 0.7f, float wave = 0) { d.Bare(); d.How = how; d.Spin = spin; d.Size = size; d.Head = head; d.Ribbon = ribbon; d.Light = light; d.Wave = wave; return d; }
        /// <summary>A plate that lies as a disc does: the outline's first number to the side, its second ahead; z: how deep it lies (up is -z).</summary>
        private static void SwLay(Forge g, int flat, int edge, string outline, float thick, float bevel, float z = 0, float rim = 0.004f, Func<Vector2, float> full = null, int fine = 6) => SwPlate(g, flat, edge, outline, thick, bevel, rim, p => V(p.z, p.y, p.x + z), full, fine);
        /// <summary>The way a creature stands that flies as a disc: ahead is +y, up is -z.</summary>
        private static readonly Turn swLow = new Turn(Vector3.right, V(0, 0, -1), Vector3.up);
        /// <summary>A lick of flame or vapour bent along its way.</summary>
        private static void SwLick(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r) => g.Tube(slot, Curve(g.N(9), t => at + way * (len * t) + bend * (len * t * t) + Vector3.Cross(way, bend).normalized * (len * 0.06f * Sn(t * 6))), t => r * (0.12f + 1.05f * Sn(0.35f + Math.Min(1, t * 1.05f) * 2.75f)) * (1.05f - 0.55f * t), 7);

        /// <summary>A horn, tooth or thorn of a few facets: hundreds of them are in the air.</summary>
        private static void SwSpike(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, float rings = 0, int sides = 5) { if (bend.sqrMagnitude < 1e-6f) { SwShard(g, slot, at - way.normalized * (r * 0.4f), way, len, r, r, 0.6f, 0.12f); return; } int n = len > 0.25f ? 6 : 3; g.Tube(slot, Curve(n, t => at + way * (len * t) + bend * (len * t * t)), t => r * (1.03f - t), sides); }

        // ---- the sets

        /// <summary>Pirate King's gold: the grapnel he boards with, three claws and a length of rope, thrown to be followed.</summary>
        [Shot("2WarriorST0")]
        private static void SwSickleShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.5f, 1.15f, 0.08f, 0.35f, 0.7f, 0.5f).Trails(Bit.Spark, 0xFFC040, 8, 0.05f, 0.4f, 0.3f, 0.2f).Hits(Bit.Coin, 0xFFB830, 9, 0.13f, 1.0f, 2.4f, 3.2f, 9).Hits(Bit.Scrap, 0x8A5A30, 5, 0.10f, 0.8f, 2.4f, 2.2f, 8);
            d.Body = g =>
            {
                int gold = g.Mat(Stuff.Gold, 0xFFA428), steel = g.Mat(Stuff.Steel, 0xE8ECF8, 0.9f), dark = g.Mat(Stuff.Gold, 0xC05A14, 0.9f), rope = g.Mat(Stuff.Cloth, 0xD8A868);
                g.Tube(gold, V(0, -0.16f, 0), V(0, 0.34f, 0), 0.036f, 0.046f, 10); for (int i = 0; i < 3; i++) { float a = i * Tau / 3; var o = V(Cs(a), 0, Sn(a)); g.Loft(gold, SwWay(g, 14, V(0, 0.32f, 0), V(0, 0.44f, 0) + o * 0.10f, V(0, 0.36f, 0) + o * 0.27f, V(0, 0.12f, 0) + o * 0.31f), t => new Vector2(0.040f, 0.034f) * (1.05f - 0.35f * t), Statue.Circle6, Vector3.Cross(o, Vector3.up)); SwPlate(g, steel, steel, "-70,40 0,-190 70,40 0,0", 0.022f, 0.022f, 0.002f, p => V(0, 0.15f + p.y, 0) + o * (0.31f + p.z * 0.35f) + Vector3.Cross(o, Vector3.up) * p.x); }
                SwTurned(g, dark, "40,-60 66,-30 66,30 40,60", V(0, 0.10f, 0), null, 8, 1, null, true); SwHoop(g, steel, V(0, -0.20f, 0), Vector3.right, 0.055f, 0.017f);
                for (int k = 0; k < 2; k++) { float p = k * 3.1416f; g.Tube(rope, Curve(g.N(20), t => V(Cs(t * 24 + p) * 0.022f + 0.035f * Sn(t * 7), -0.24f - 0.28f * t, Sn(t * 24 + p) * 0.022f)), t => 0.022f * (1.05f - 0.35f * t), 6); }
            };
        }

        /// <summary>A gobbet of Forax's rain with a splinter of the blade still dissolving in it.</summary>
        [Shot("Acidic Slasher")]
        private static void SwAcidShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.35f, 1.1f, 0.20f, 0.55f, 0.9f, 0.7f).Trails(Bit.Bubble, 0xA8F860, 8, 0.09f, 0.7f, 0.3f, 0.7f).Trails(Bit.Droplet, 0x90F040, 9, 0.07f, 0.6f, 0.3f, 0, 6).Hits(Bit.Droplet, 0x98F850, 12, 0.10f, 0.8f, 2.6f, 2.4f, 8).Hits(Bit.Scrap, 0xD8E0E0, 5, 0.10f, 0.8f, 2.4f, 2.4f, 8).Hits(Bit.Mist, 0x90E040, 4, 0.35f, 1.0f, 0.8f, 0.6f);
            d.Body = g =>
            {
                int acid = g.Mat(Stuff.Slime, 0x86F038, 1, 0.45f), pale = g.Mat(Stuff.Slime, 0xE4FFC0, 1.05f, 0.4f), steel = g.Mat(Stuff.Steel, 0xF0F4F4, 0.95f), dark = g.Mat(Stuff.Steel, 0x707A80, 0.8f);
                // the splinter, eaten at both edges
                SwPlate(g, steel, dark, "0,500 90,330 ~40,290 ~70,230 130,190 ~60,130 ~90,60 120,0 60,-160 -60,-150 -110,20 ~-50,60 ~-60,130 -130,160 ~-60,220 ~-50,290 -100,320", 0.040f, 0.035f, 0.006f, null, null, 4);
                // what eats it: it hangs back in drops
                var c = g.Clay(acid, 0.040f); var L = c.Lumps; L.Add(Ball(V(0, 0.03f, 0), V(0.20f, 0.17f, 0.20f), 0)); foreach (var (x, z, y, q) in new[] { (0.09f, 0.04f, -0.20f, 0.075f), (-0.07f, 0.08f, -0.30f, 0.060f), (-0.03f, -0.09f, -0.38f, 0.055f) }) { L.Add(Cone(V(x * 0.8f, -0.02f, z * 0.8f), V(x, y, z), 0.095f, q * 0.42f, 0, 0.07f)); L.Add(Ball(V(x, y - 0.05f, z), Vector3.one * q, 0, 0.03f)); } L.Add(Ball(V(0.13f, 0.12f, -0.07f), Vector3.one * 0.075f, 0, 0.05f)); L.Add(Ball(V(-0.14f, 0.08f, 0.05f), Vector3.one * 0.070f, 0, 0.05f)); foreach (var p in new[] { V(0.10f, 0.14f, 0.13f), V(-0.16f, -0.02f, -0.09f), V(0.06f, -0.10f, -0.18f), V(-0.10f, 0.15f, -0.13f), V(0.17f, -0.05f, 0.08f) }) SwDot(g, pale, p, 0.036f); SwDot(g, acid, V(0.03f, -0.47f, 0.02f), 0.034f, 1.3f);
            };
        }

        /// <summary>"Say it with flower." So it does: a whole bouquet, tied with a ribbon, stems last. There are eggs in it.</summary>
        [Shot("Eternal Graved Great Sword")]
        private static void SwEggsShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 0.6f, 1.1f, 0.08f, 0.3f, 0.6f, 0.4f).Trails(Bit.Petal, 0xF898C8, 10, 0.11f, 1.0f, 0.5f, 0.2f, 0.9f).Trails(Bit.Leaf, 0x60D860, 4, 0.12f, 0.9f, 0.4f, 0.2f, 1.2f).Hits(Bit.Petal, 0xF898C8, 12, 0.13f, 1.3f, 2, 1.9f, 1.8f).Hits(Bit.Egg, 0xF8E0A0, 4, 0.15f, 1.1f, 2.2f, 3, 8).Hits(Bit.Egg, 0x90D8F0, 3, 0.14f, 1.1f, 2, 3.2f, 8);
            d.Body = g =>
            {
                int pink = g.Mat(Stuff.Leaf, 0xF890C4, 1.1f), white = g.Mat(Stuff.Leaf, 0xFFE8F4, 1.1f), heart = g.Mat(Stuff.Gold, 0xF8D050), green = g.Mat(Stuff.Leaf, 0x68E060, 1.05f), deep = g.Mat(Stuff.Leaf, 0x209848), stem = g.Mat(Stuff.Wood, 0x8A3A30), silk = g.Mat(Stuff.Cloth, 0xF0F0FF);
                foreach (var (x, z, y, q) in new[] { (0f, 0f, 0.36f, 0), (0.115f, 0.04f, 0.27f, 1), (-0.08f, 0.10f, 0.26f, 1), (-0.07f, -0.10f, 0.26f, 0), (0.06f, -0.115f, 0.22f, 1) }) { var look = V(x * 2.2f, 1, z * 2.2f); SwBloom(g, q == 0 ? pink : white, heart, V(x, y, z), look, 0.130f, 5, 0.75f, 1); g.Tube(stem, SwWay(g, 7, V(x, y, z), V(x * 0.4f, -0.02f, z * 0.4f), V(-x * 0.45f, -0.56f, -z * 0.45f)), t => 0.019f, 5); }
                for (int i = 0; i < 9; i++) { float a = i * Tau / 9 + 0.3f; var o = V(Cs(a), 0, Sn(a)); g.Leaf(i % 2 == 0 ? green : deep, V(0, -0.02f, 0) + o * 0.05f, V(0, 1.35f, 0) + o, 0.34f); } SwTurned(g, silk, "52,-60 74,-40 64,0 74,40 60,56", V(0, -0.09f, 0), null, 14); foreach (float m in new[] { -1f, 1 }) { g.Sheet(silk, 3, 5, (u, v) => V(m * (0.06f + 0.15f * Sn(v * 3.1f)), -0.10f + (u - 0.5f) * 0.09f * (0.4f + Sn(v * 3.1f)) - 0.03f * v, 0.05f * Sn(v * 6))); g.Sheet(silk, 2, 6, (u, v) => V(m * (0.05f + 0.10f * v), -0.12f - 0.26f * v, 0.05f + (u - 0.5f) * 0.05f + 0.03f * Sn(v * 7))); }
            };
        }

        /// <summary>The nozzle coughs, and a perfect ring of gas rolls out of it, turning inside out all the way.</summary>
        [Shot("Gaseous Glaive")]
        private static void SwGasShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.1f, 0.16f, 0.35f, 0.8f, 0.5f).Trails(Bit.Mist, 0xE8B848, 12, 0.24f, 0.8f, 0.3f, 0.2f).Hits(Bit.Mist, 0xF0D060, 9, 0.42f, 1.1f, 1.5f, 0.7f).Hits(Bit.Mist, 0x8A5A30, 5, 0.34f, 1.2f, 1.1f, 0.9f);
            d.Body = g =>
            {
                // it lies as it flies, so that it is a ring from above; the wisps are its wake
                int gas = g.Mat(Stuff.Slime, 0xFFD820, 1, 0.40f), deep = g.Mat(Stuff.Slime, 0xB06818, 0.95f, 0.12f), pale = g.Mat(Stuff.Slime, 0xFFF4C0, 1.05f, 0.4f), dark = g.Mat(Stuff.Slime, 0x6A3C14, 0.95f);
                Vector3 Hoop(float a, float r, float z) => V(Cs(a) * r, 0.20f + Sn(a) * r * 0.92f, z); g.Tube(deep, Curve(g.N(30), t => Hoop(t * Tau, 0.225f, 0)), t => 0.082f, 7); for (int k = 0; k < 4; k++) { float p = k * Tau / 4; g.Tube(k % 2 == 0 ? gas : k == 1 ? pale : dark, Curve(g.N(26), t => { float a = p + t * Tau * 0.75f, b = t * 8 + k * 2.1f; return Hoop(a, 0.225f + 0.090f * Cs(b), 0.090f * Sn(b)); }), t => 0.042f * Sn(0.12f + t * 2.9f), 6); }
                for (int i = 0; i < 7; i++) { float x = (i - 3) / 3f, a = -1.5708f + x * 1.05f; SwLick(g, i % 3 == 0 ? dark : i % 3 == 1 ? gas : deep, Hoop(a, 0.24f, 0.03f * (i % 3 - 1)), V(x * 0.10f, -1, 0).normalized, V(-x * 0.35f, 0, 0.10f * (i % 2 * 2 - 1)), 0.62f - 0.16f * Math.Abs(x), 0.052f); }
            };
        }

        /// <summary>Hellfire Broadsword. The horned ring lets go of a little of what it holds back: a head with horns, a mouth full of furnace, and the flames it left in.</summary>
        [Shot("HPaladinST0")]
        private static void SwHellfireShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.1f, 0.22f, 0.5f, 1.2f, 0.4f).Trails(Bit.Ember, 0xFFB038, 16, 0.06f, 0.6f, 0.5f, 1).Trails(Bit.Smoke, 0x3A1A14, 4, 0.2f, 0.7f, 0.2f, 0.7f).Hits(Bit.Flame, 0xFFC040, 5, 0.24f, 0.45f, 1.6f, 1.2f).Hits(Bit.Ember, 0xFFD860, 14, 0.07f, 0.7f, 3, 2.2f, 5).Hits(Bit.Claw, 0xF08030, 2, 0.24f, 0.4f, 0.8f, 0.5f);
            d.Body = g =>
            {
                int hide = g.Mat(Stuff.Slime, 0xF09038, 1, 0.45f), hot = g.Mat(Stuff.Glow, 0xFFF0B0, 0.95f, 0.8f), yellow = g.Mat(Stuff.Slime, 0xFFE040, 1, 0.55f), horn = g.Mat(Stuff.Horn, 0x7A2014), tooth = g.Mat(Stuff.Bone, 0xFFF4D8);
                SwBeast(g, hide, tooth, hot, V(0, -0.02f, 0), swLow, 0.50f, 0.62f, 0.62f, 3, 0.034f); foreach (float m in new[] { -1f, 1 }) { SwSpike(g, horn, V(m * 0.10f, -0.02f, -0.08f), V(m, 0.10f, -0.2f).normalized, V(-m * 0.45f, 0.95f, 0), 0.46f, 0.062f, 26, 8); SwSpike(g, horn, V(m * 0.13f, 0.02f, 0), V(m, -0.2f, 0).normalized, V(0, 0.3f, 0), 0.18f, 0.034f, 0, 6); } g.Ball(hot, V(0, 0.10f, 0.05f), 0.060f);
                for (int i = 0; i < 7; i++) { float a = (i - 3) * 0.38f; SwLick(g, i % 3 == 0 ? hide : i % 3 == 1 ? yellow : hot, V(Sn(a) * 0.12f, -0.10f, -0.05f + 0.10f * (i % 2)), V(Sn(a), -Cs(a), -0.1f + 0.2f * (i % 2)).normalized, V(-Sn(a) * 0.5f, 0, 0), 0.42f - 0.04f * Math.Abs(i - 3), 0.062f); }
            };
        }

        /// <summary>Oryx's Greatsword. He need not come himself: his helm does, with nobody in it.</summary>
        [Shot("KnightST0")]
        private static void SwGreatShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.15f, 0.12f, 0.5f, 0.8f, 0.7f).Trails(Bit.Mist, 0x86A8D0, 7, 0.18f, 0.6f, 0.2f, 0.2f).Hits(Bit.Scrap, 0xC0D4E8, 9, 0.12f, 0.8f, 3, 2.6f, 8).Hits(Bit.Spark, 0xE8F4FF, 12, 0.06f, 0.35f, 4, 1.8f, 5).Hits(Bit.Skull, 0x90A8C0, 1, 0.24f, 0.9f, 0.5f, 1.8f, -0.5f);
            d.Body = g =>
            {
                int steel = g.Mat(Stuff.Steel, 0xDCE8F4, 0.9f), blue = g.Mat(Stuff.Steel, 0x7090B4, 0.85f), dark = g.Mat(Stuff.Chitin, 0x141C28), deep = g.Mat(Stuff.Steel, 0x3C5878, 0.9f), eye = g.Mat(Stuff.Glow, 0xE8F8FF, 1, 1.2f), mist = g.Mat(Stuff.Ghost, 0x9CC0E8, 1, 0.3f);
                // skull cap, cheeks drawn to a beak, brow; it looks toward -z
                SwTurned(g, blue, "150,-60 ~205,40 ~200,160 ~130,270 ~50,318 1,325", V(0, 0, 0.02f), null, 14, 0.92f); SwTurned(g, dark, "120,-220 170,-60 170,40", V(0, 0, 0.02f), null, 12, 0.92f); foreach (float m in new[] { -1f, 1 }) { SwPlate(g, steel, deep, "12,70 40,-40 30,-330 150,-190 215,20 200,90 90,40", 0.022f, 0.026f, 0.006f, p => V(m * p.z * 0.92f, p.y, -0.205f + 0.95f * p.z * p.z / 0.21f + p.x)); SwPlate(g, eye, eye, "40,62 150,108 158,76 60,22", 0.012f, 0.010f, 0.004f, p => V(m * p.z, p.y, -0.195f + 0.85f * p.z * p.z / 0.21f + p.x)); SwSpike(g, steel, V(m * 0.17f, 0.15f, 0), V(m, 0.15f, 0.1f).normalized, V(-m * 0.20f, 0.95f, 0), 0.42f, 0.060f, 30, 8); SwSpike(g, deep, V(m * 0.17f, 0.02f, 0.02f), V(m, -0.1f, 0.5f).normalized, V(0, 0.4f, 0.2f), 0.24f, 0.036f, 0, 6); SwLick(g, mist, V(m * 0.08f, -0.18f, 0.06f), V(m * 0.12f, -1, 0.15f).normalized, V(-m * 0.3f, 0, 0), 0.46f, 0.070f); }
                SwPlate(g, steel, steel, SwBoth("0,350 26,240 20,60 0,-20"), 0.020f, 0.018f, 0.004f, p => V(p.z, p.y, -0.215f + 0.55f * Math.Max(0, p.y - 0.06f) * Math.Max(0, p.y - 0.06f) * 2 + p.x)); for (int i = 0; i < 5; i++) SwSpike(g, blue, V(0, 0.33f - 0.05f * i, 0.02f + 0.045f * i), V(0, 0.8f, 0.6f).normalized, V(0, 0, 0.4f), 0.13f, 0.024f, 0, 5);
            };
        }

        /// <summary>Whoever gave this sword away sent its own kind with it: a butterfly of pink light on wings of clear blue.</summary>
        [Shot("Legacy Pixie-Enchanted Sword")]
        private static void SwPixieOldShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.2f, 0.18f, 0.45f, 1.0f, 0.2f).Trails(Bit.Star, 0xFFB8F8, 10, 0.06f, 0.7f, 0.3f, 0.1f).Trails(Bit.Petal, 0xF070E0, 4, 0.08f, 0.9f, 0.4f, 0.1f, 0.6f).Hits(Bit.Moth, 0xF878E8, 5, 0.15f, 1.2f, 1.5f, 1.8f, -0.6f).Hits(Bit.Star, 0xFFD8FF, 10, 0.08f, 0.7f, 2.2f, 1.2f);
            d.Body = g =>
            {
                int wing = g.Mat(Stuff.Slime, 0xF020C8, 0.95f, 0.30f), rim = g.Mat(Stuff.Chitin, 0x7A0C68), low = g.Mat(Stuff.Slime, 0x58A8F8, 0.95f, 0.25f), body = g.Mat(Stuff.Glow, 0xFFB0F8, 0.9f, 0.6f), dot = g.Mat(Stuff.Glow, 0xFFFFFF, 0.9f, 0.5f), line = g.Mat(Stuff.Chitin, 0x801070);
                foreach (float m in new[] { -1f, 1 }) { Vector3 Fold(Vector3 p) => V(m * p.z, p.y, p.x - 0.42f * p.z); SwPlate(g, wing, rim, "20,40 ~90,210 ~230,340 ~430,380 ~480,260 ~420,120 ~230,40", 0.012f, 0.040f, 0.003f, Fold, null, 5); SwPlate(g, low, rim, "20,10 ~200,0 ~350,-70 ~360,-190 ~280,-260 250,-430 ~190,-280 ~90,-130", 0.012f, 0.034f, 0.003f, Fold, null, 5); foreach (var (a, b) in new[] { (0.36f, 0.27f), (0.26f, 0.21f), (0.27f, -0.14f) }) SwDot(g, dot, Fold(V(-0.014f, b, a)), 0.030f); g.Tube(line, SwWay(g, 8, V(m * 0.02f, 0.20f, -0.02f), V(m * 0.07f, 0.34f, -0.05f), V(m * 0.16f, 0.42f, -0.06f)), t => 0.009f * (1.1f - 0.4f * t), 5); SwDot(g, body, V(m * 0.165f, 0.43f, -0.06f), 0.020f); }
                g.Tube(body, Curve(g.N(14), t => V(0, -0.26f + 0.46f * t, 0.01f)), t => 0.052f * (0.35f + 0.75f * Sn(0.2f + t * 2.8f)) * (1 + 0.12f * Sn(t * 26)), 9); g.Ball(body, V(0, 0.21f, 0), 0.055f);
            };
        }

        /// <summary>Pixie-Enchanted Sword. Four at once, as a unicorn has hooves: a silver-pink shoe, studded with stars, still galloping.</summary>
        [Shot("PaladinST0")]
        private static void SwPixieShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, 1.6f, 1.0f, 0.16f, 0.5f, 1.0f, 0.3f).Trails(Bit.Star, 0xFFA8F8, 12, 0.07f, 0.7f, 0.3f, 0.2f).Trails(Bit.Heart, 0xF060D8, 2, 0.10f, 0.8f, 0.3f, 0.6f, -0.3f).Hits(Bit.Star, 0xFFD0FF, 12, 0.10f, 0.8f, 2.6f, 1.6f, 2).Hits(Bit.Heart, 0xF070E0, 3, 0.14f, 1, 1.2f, 2, 0.5f);
            d.Body = g =>
            {
                int shoe = g.Mat(Stuff.Slime, 0xF030D0, 0.95f, 0.22f), rim = g.Mat(Stuff.Chitin, 0x7C0C70), star = g.Mat(Stuff.Glow, 0xFFFFFF, 0.95f, 0.8f), deep = g.Mat(Stuff.Crystal, 0xD030B8, 0.8f, 0.2f);
                var way = Curve(g.N(26), t => { float a = Mathf.Lerp(-0.86f, 4.0f, t); return V(Cs(a) * 0.36f * (1 - 0.10f * Math.Max(0, -Sn(a))), Sn(a) * 0.43f, 0); }); g.Loft(shoe, way, t => new Vector2(0.048f, 0.095f + 0.015f * Sn(t * 3.1f)), new[] { new Vector2(1, 0.55f), new Vector2(0.6f, 1), new Vector2(-0.6f, 1), new Vector2(-1, 0.55f), new Vector2(-1, -0.55f), new Vector2(-0.6f, -1), new Vector2(0.6f, -1), new Vector2(1, -0.55f) }, Vector3.forward, true, 190); g.Tube(rim, way.ConvertAll(p => p * 1.16f), t => 0.020f, 6); g.Tube(deep, way.ConvertAll(p => p * 0.99f - V(0, 0, 0.050f)), t => 0.016f, 5);
                for (int i = 0; i < 7; i++) { float a = Mathf.Lerp(-0.55f, 3.69f, i / 6f); var o = V(Cs(a) * 0.36f, Sn(a) * 0.43f, 0); foreach (float z in new[] { -1f, 1 }) for (int k = 0; k < 2; k++) SwShard(g, star, o + V(0, 0, z * 0.050f) - (k == 0 ? V(0.055f, 0, 0) : V(0, 0.055f, 0)), k == 0 ? Vector3.right : Vector3.up, 0.11f, 0.018f, 0.018f, 0.7f, 0.5f); } foreach (float t in new[] { 0f, 1f }) { var e = way[t < 0.5f ? 0 : way.Count - 1]; SwBlock(g, rim, e, V(0.075f, 0.050f, 0.060f), 0.25f); }
            };
        }

        /// <summary>M. Again: M.</summary>
        [Shot("MMace MMurderer")]
        private static void SwMmaceShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.15f, 0.06f, 0.25f, 0.4f, 0.8f).Trails(Bit.Mist, 0x3A3A40, 6, 0.15f, 0.6f, 0.2f, 0.1f).Circles(Bit.Scrap, 0x484850, 2, 0.68f, 0.8f, 0.10f, true).Hits(Bit.Scrap, 0x3C3C44, 11, 0.12f, 0.9f, 2.8f, 3, 9).Hits(Bit.Spark, 0xFFE0B0, 10, 0.05f, 0.35f, 4, 2, 6);
            d.Body = g =>
            {
                int iron = g.Mat(Stuff.Chitin, 0x1C1C22, 1), edge = g.Mat(Stuff.Steel, 0xE4E4F0, 0.95f), rust = g.Mat(Stuff.Steel, 0x8A5028, 0.9f), black = g.Mat(Stuff.Chitin, 0x0C0C10);
                foreach (float z in new[] { 0.075f, -0.045f }) SwLay(g, z > 0 ? black : iron, edge, "-470,-430 -440,430 -260,450 0,130 260,450 440,430 470,-430 290,-430 270,120 60,-150 -60,-150 -270,120 -290,-430", 0.055f, 0.050f, z, 0.012f);
                foreach (var (x, y) in new[] { (-0.37f, -0.34f), (0.37f, -0.34f), (-0.35f, 0.36f), (0.35f, 0.36f), (0f, -0.04f) }) { SwTurned(g, rust, "36,0 ~36,14 ~20,34 1,38", V(x, y, -0.098f), V(0, 0, -1), 8); } for (int i = 0; i < 4; i++) { float x = i < 2 ? -0.36f : 0.36f; SwSpike(g, edge, V(x + (i % 2 == 0 ? -0.08f : 0.07f), 0.43f, 0), V(i % 2 == 0 ? -0.25f : 0.25f, 1, 0).normalized, Vector3.zero, 0.15f, 0.036f, 0, 5); }
            };
        }

        /// <summary>Saint Nicolas' Blade. The very naughty get theirs as well: wrapped in ice-blue paper, tied with snow. It is coal.</summary>
        [Shot("Saint Nicolas' Blade")]
        private static void SwNicolasShot(ShotDesign d)
        {
            SwShot(d, Flight.Tumble, 0.9f, 0.95f, 0.10f, 0.4f, 0.7f, 0.5f).Trails(Bit.Flake, 0xFFFFFF, 12, 0.09f, 0.9f, 0.4f, 0, 0.8f).Trails(Bit.Star, 0xB0F0FF, 4, 0.07f, 0.7f, 0.3f, 0.2f).Hits(Bit.Rock, 0x1C1C22, 7, 0.13f, 1, 2.6f, 3, 9).Hits(Bit.Page, 0x88D8E8, 9, 0.11f, 1.2f, 2, 2.2f, 2.4f).Hits(Bit.Flake, 0xFFFFFF, 8, 0.10f, 1, 1.6f, 1, 1.5f);
            d.Body = g =>
            {
                int paper = g.Mat(Stuff.Cloth, 0x8CDCEC, 1.05f), ribbon = g.Mat(Stuff.Cloth, 0xFFFFFF, 1.15f), teal = g.Mat(Stuff.Cloth, 0x3C98B4, 1), snow = g.Mat(Stuff.Fur, 0xF8FCFF, 1.1f), bell = g.Mat(Stuff.Gold, 0xD8E8F0, 1), coal = g.Mat(Stuff.Rock, 0x18181E);
                SwBlock(g, paper, V(0, -0.06f, 0), V(0.29f, 0.26f, 0.29f), 0.10f); SwBlock(g, teal, V(0, 0.20f, 0), V(0.32f, 0.070f, 0.32f), 0.16f); foreach (var h in new[] { V(0.055f, 0.265f, 0.30f), V(0.30f, 0.265f, 0.055f) }) SwBlock(g, ribbon, V(0, -0.058f, 0), h + V(0, 0, 0), 0.05f); foreach (var h in new[] { V(0.055f, 0.076f, 0.33f), V(0.33f, 0.076f, 0.055f) }) SwBlock(g, ribbon, V(0, 0.20f, 0), h, 0.05f);
                for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; var o = V(Cs(a), 0, Sn(a)); g.Loft(ribbon, SwWay(g, 12, V(0, 0.28f, 0), V(0, 0.42f, 0) + o * 0.12f, V(0, 0.38f, 0) + o * 0.25f, V(0, 0.29f, 0) + o * 0.05f), t => new Vector2(0.050f, 0.013f), Statue.Edge6, V(-Sn(a), 0, Cs(a))); } g.Ball(bell, V(0, 0.32f, 0), 0.065f); for (int i = 0; i < 7; i++) { float a = i * 2.4f; SwDot(g, snow, V(Cs(a) * 0.27f, 0.275f, Sn(a) * 0.27f), 0.060f, 0.5f); } SwHewn(g, coal, t => V(0.25f + 0.09f * t, -0.17f + 0.04f * t, 0.20f), t => Vector2.one * 0.075f, 2, 6, 0.2f, 3);
            };
        }

        /// <summary>His crown, thrown by those who made it: ten black points forward, bloodstones between them, and his temper burning in the middle.</summary>
        [Shot("Sword of the Mad God")]
        private static void SwMadGodShot(ShotDesign d)
        {
            SwShot(d, Flight.Straight, 1.1f, 1.1f, 0.22f, 0.6f, 1.0f, 0.6f).Trails(Bit.Glow, 0xE01818, 9, 0.08f, 0.5f, 0.2f, 0.1f).Trails(Bit.Smoke, 0x180808, 6, 0.18f, 0.7f, 0.2f, 0.3f).Hits(Bit.Crystal, 0xD01018, 9, 0.12f, 0.9f, 3, 2.4f, 8).Hits(Bit.Thorn, 0x16161A, 8, 0.15f, 0.8f, 3, 2, 7).Hits(Bit.Smoke, 0x200808, 4, 0.35f, 0.9f, 1, 0.8f);
            d.Body = g =>
            {
                int black = g.Mat(Stuff.Chitin, 0x18141A), worn = g.Mat(Stuff.Steel, 0x4A4046, 0.9f), blood = g.Mat(Stuff.Crystal, 0xE01418, 0.9f, 0.55f), fire = g.Mat(Stuff.Glow, 0xF01C1C, 0.9f, 0.8f), dark = g.Mat(Stuff.Slime, 0x780810, 0.9f, 0.25f);
                SwTurned(g, black, "240,-140 300,-130 ~315,-50 300,30 262,40 ~255,-50 240,-140", default, null, 20, 1, null, false, 2); foreach (float y in new[] { -0.13f, 0.02f }) { float h = y; g.Tube(worn, Curve(18, t => V(Cs(t * Tau) * 0.29f, h, Sn(t * Tau) * 0.29f)), t => 0.021f, 5); } for (int i = 0; i < 10; i++) { float a = i * Tau / 10; var o = V(Cs(a), 0, Sn(a)); bool big = i % 2 == 0; SwSpike(g, black, V(0, 0.0f, 0) + o * 0.275f, (V(0, 1, 0) + o * 0.22f).normalized, -o * 0.16f, big ? 0.52f : 0.33f, big ? 0.050f : 0.038f, 0, 6); if (big) SwJewel(g, blood, -1, V(0, -0.05f, 0) + o * 0.300f, o, 0.052f, 0.6f, 6); }
                g.Ball(fire, V(0, 0.04f, 0), 0.115f, 1.6f); for (int i = 0; i < 7; i++) { float a = i * 0.9f; SwLick(g, i % 2 == 0 ? fire : dark, V(Cs(a) * 0.10f, -0.06f, Sn(a) * 0.10f), V(Cs(a) * 0.15f, -1, Sn(a) * 0.15f).normalized, V(Sn(a), 0, Cs(a)) * 0.25f, 0.44f - 0.03f * (i % 3), 0.060f); }
            };
        }

        /// <summary>Indomptable. The dragon goes along for the ride: a head of fire, mouth open, and its neck still coming out of the sword.</summary>
        [Shot("WarriorST0")]
        private static void SwIndomptableShot(ShotDesign d)
        {
            SwShot(d, Flight.Disc, -1, 1.25f, 0.20f, 0.6f, 1.3f, 0.7f).Trails(Bit.Ember, 0xFFA020, 18, 0.07f, 0.7f, 0.5f, 1.1f).Trails(Bit.Scale, 0xF08010, 3, 0.09f, 0.7f, 0.4f, 0.1f, 3).Hits(Bit.Flame, 0xFFB020, 6, 0.28f, 0.45f, 1.6f, 1.4f).Hits(Bit.Scale, 0xF09018, 8, 0.13f, 0.9f, 2.6f, 2.4f, 7).Hits(Bit.Tooth, 0xFFF0D0, 4, 0.11f, 0.9f, 2.4f, 2.6f, 8);
            d.Body = g =>
            {
                int fire = g.Mat(Stuff.Slime, 0xFF9810, 1, 0.50f), deep = g.Mat(Stuff.Slime, 0xE05808, 0.95f, 0.35f), hot = g.Mat(Stuff.Glow, 0xFFE070, 0.95f, 0.8f), tooth = g.Mat(Stuff.Bone, 0xFFF4DC), horn = g.Mat(Stuff.Horn, 0x8A3408);
                SwBeast(g, fire, tooth, hot, V(0, 0.08f, 0), swLow, 0.46f, 0.72f, 1.0f, 4, 0.032f); foreach (float m in new[] { -1f, 1 }) { SwSpike(g, horn, V(m * 0.06f, 0.06f, -0.09f), V(m * 0.45f, -1, -0.35f).normalized, V(m * 0.2f, 0.1f, -0.2f), 0.34f, 0.040f, 26, 7); for (int i = 0; i < 2; i++) SwLick(g, i % 2 == 0 ? deep : hot, V(m * 0.11f, 0.02f - 0.05f * i, 0), V(m * 0.8f, -1, 0).normalized, V(-m * 0.3f, -0.2f, 0), 0.30f, 0.045f); } g.Ball(hot, V(0, 0.20f, 0.05f), 0.060f);
                g.Tube(fire, Curve(g.N(15), t => V(0.075f * Sn(t * 6.5f), 0.02f - 0.54f * t, 0.02f * Sn(t * 4))), t => 0.115f * (1.05f - 0.85f * t), 9); for (int i = 0; i < 6; i++) { float t = (i + 0.5f) / 6; SwSpike(g, i % 2 == 0 ? hot : deep, V(0.075f * Sn(t * 6.5f), 0.02f - 0.54f * t, -0.09f * (1.05f - 0.8f * t)), V(0, -0.7f, -0.7f), Vector3.zero, 0.14f * (1.1f - 0.6f * t), 0.036f, 0, 5); }
            };
        }
    }
}
