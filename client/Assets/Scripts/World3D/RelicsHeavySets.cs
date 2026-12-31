using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Heavy armours that belong to a set: each shares the motif, the metal and the stone of its sword, shield, helm or seal.
    public static partial class Sculptor
    {
        /// <summary>The Mad God's sign: a sword that points down, a crown on its pommel, horns for a guard.</summary>
        private static void HvMadSign(ShSurf f, int bright, int dark, float x, float y, float k)
        {
            f.Relief(bright, ShShift(ShEdge(16, true, 0, 0.052f, 0.0085f, 0.050f, 0.0085f, 0.050f, 0.0068f, -0.050f, 0.0068f, -0.050f, 0, -0.078f, 0, -0.078f), x, y, 0, k), 0.0052f * k, 0.0045f * k, 0.0034f, 0, dark, P2(x, y), true);
            foreach (float m in HvSides) f.Curl(bright, t => P2(x + m * k * (0.004f + 0.047f * Sn(t * 1.75f)), y + k * (0.048f - 0.010f * Sn(t * 3.1f) + 0.044f * t * t)), 0.0062f * k, 0.0050f * k, 0.0034f, t => 1.1f - t);
            f.Line(bright, new[] { P2(x, y + k * 0.048f), P2(x, y + k * 0.076f) }, 0.0036f * k, 0.0045f * k, 0.0034f);
            f.Relief(bright, ShShift(ShEdge(24, true, 0, 0.026f, 0, 0.026f, 0.006f, 0.010f, 0.006f, 0.010f, 0.016f, 0.022f, 0.016f, 0.022f, 0.012f, 0, 0.012f, 0, 0, -0.002f), x, y + 0.078f * k, 0, k), 0.0050f * k, 0.002f * k, 0.0034f, 0, dark, P2(x, y + 0.083f * k), true);
        }
        /// <summary>A crack that something shines through: dark lips and a thread of light.</summary>
        private static void HvCrack(ShSurf f, int dark, int light, float w, params float[] q) { var p = new Vector2[q.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = P2(q[2 * i], q[2 * i + 1]); f.Line(dark, p, w * 2.3f, 0.0014f, 0.0026f, false, Statue.Edge4, t => 1.15f - 0.9f * t, true); f.Line(light, p, w, 0.0024f, 0.0026f, false, Statue.Edge4, t => 1.15f - 0.9f * t, true); }

        // ---- Mercy's Bane

        /// <summary>Oryx's own plate, dark blue as his castle at night. Skuld sang his rage into the metal: it still glows in the cracks. On the shoulders stand the swords of those who asked for mercy, broken off and riveted down.</summary>
        [Armour("KnightST2")] private static void HvMercyDress(Person p, Gear r) => HvDress(p, 0x34465F, 0x7A0838, 0x5C0A2C);
        [Relic("KnightST2", 0.55f)] private static void HvMercy(Forge g) => HvStand(g, HvMercyWork); [Plates("KnightST2")] private static void HvMercyOn(Forge g, Person p) => HvWear(g, p, HvMercyWork);
        private static void HvMercyWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x1E3C68); h.Base(7, Stuff.Chitin, 0x7E92B0); h.BareShoulders();
            int navy = g.Mat(Stuff.Chitin, 0x1C3862), deep = g.Mat(Stuff.Chitin, 0x101C34), blue = g.Mat(Stuff.Chitin, 0x36619C), steel = g.Mat(Stuff.Steel, 0x8C9CB4), blade = g.Mat(Stuff.Steel, 0xE2E8F0, 1, 0, 1.6f), rage = g.Mat(Stuff.Glow, 0xF0125A, 1, 1.2f), black = g.Mat(Stuff.Chitin, 0x080A10), cloth = g.Mat(Stuff.Cloth, 0x7C0A3A), lining = g.Mat(Stuff.Cloth, 0x3A0418);
            h.Trunk(() =>
            {
                h.Front.Plate(navy, steel, HvTrunk.Cut(point: 0.022f)); h.Back.Plate(navy, steel);
                foreach (float m in HvSides)
                {
                    // the wings of the breast, one plate over the other
                    h.Front.Relief(blue, ShEdge(26, false, m * 0.016f, 0.780f, m * 0.016f, 0.780f, m * 0.058f, 0.798f, m * 0.074f, 0.772f, m * 0.098f, 0.732f, m * 0.108f, 0.700f, m * 0.108f, 0.700f, m * 0.060f, 0.690f, m * 0.018f, 0.716f, m * 0.018f, 0.716f), 0.0042f, 0.003f, 0.0030f, 0.0010f, deep);
                    for (int i = 0; i < 3; i++) h.Front.Relief(i == 1 ? navy : blue, ShEdge(20, false, m * 0.020f, 0.700f - 0.028f * i, m * 0.020f, 0.700f - 0.028f * i, m * 0.108f, 0.692f - 0.024f * i, m * 0.108f, 0.692f - 0.024f * i, m * 0.104f, 0.668f - 0.023f * i, m * 0.104f, 0.668f - 0.023f * i, m * 0.020f, 0.670f - 0.029f * i, m * 0.020f, 0.670f - 0.029f * i), 0.0036f, 0.002f, 0.0026f, 0.0006f, deep);
                    HvCrack(h.Front, black, rage, 0.0026f, m * 0.012f, 0.735f, m * 0.030f, 0.748f, m * 0.040f, 0.738f, m * 0.062f, 0.756f, m * 0.080f, 0.744f); HvCrack(h.Front, black, rage, 0.0023f, m * 0.012f, 0.690f, m * 0.034f, 0.682f, m * 0.046f, 0.690f, m * 0.070f, 0.668f, m * 0.092f, 0.672f); HvCrack(h.Front, black, rage, 0.0022f, m * 0.010f, 0.655f, m * 0.030f, 0.640f, m * 0.044f, 0.646f, m * 0.064f, 0.624f);
                    HvCrack(h.Back, black, rage, 0.0016f, 0, 0.740f, m * 0.028f, 0.760f, m * 0.046f, 0.742f, m * 0.080f, 0.760f);
                }
                HvMadSign(h.Front, blade, steel, 0, 0.700f, 0.92f);
                // a wall round the neck, as on the castle
                h.Collar(navy, -1, 0.826f, 0.868f, 0.060f, 0.071f, 1.75f, 4.53f, null, 0.004f, 0.006f, 30); for (int i = 0; i < 7; i++) { float a = 1.85f + 2.58f * i / 6; var d = V(Sn(a), 0, Cs(a)); var at = V(d.x * 0.0745f, 0.876f, -0.012f + d.z * 0.0705f - 0.006f * Math.Max(0, -d.z)); g.Plate(i % 2 == 0 ? navy : blue, at, d, Vector3.up, new[] { P2(0.0085f, 0.011f), P2(-0.0085f, 0.011f), P2(-0.0085f, -0.011f), P2(0.0085f, -0.011f) }, 0.0032f); }
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0820f, 0.84f, 0.12f); h.Lames(p, navy, steel, 3, -0.022f, -0.118f, t => 0.094f - 0.022f * t, 0, 0.0038f, 0, 0.3f, 0.0021f);
                p.Relief(navy, ShEdge(40, false, 0.024f, 0.074f, 0.070f, 0.050f, 0.104f, 0.004f, 0.104f, 0.004f, 0.066f, -0.034f, 0, -0.052f, 0, -0.052f, -0.066f, -0.034f, -0.104f, 0.004f, -0.104f, 0.004f, -0.070f, 0.050f, -0.024f, 0.074f), 0.0060f, 0.004f, 0.0040f, 0.002f, deep, P2(0, 0.004f), false, -0.004f, null, 6);
                p.Line(steel, ShEdge(40, false, 0.024f, 0.074f, 0.070f, 0.050f, 0.104f, 0.004f, 0.104f, 0.004f, 0.066f, -0.034f, 0, -0.052f, 0, -0.052f, -0.066f, -0.034f, -0.104f, 0.004f, -0.104f, 0.004f, -0.070f, 0.050f, -0.024f, 0.074f), 0.0026f, 0.0070f, 0.0032f, true, Statue.Circle6);
                HvCrack(p, black, rage, 0.0026f, 0.004f, -0.034f, 0.014f, -0.014f, 0.004f, 0.002f, 0.020f, 0.022f, 0.040f, 0.026f); HvCrack(p, black, rage, 0.0022f, -0.002f, -0.028f, -0.026f, -0.016f, -0.034f, 0.004f, -0.060f, 0.006f);
                // three swords, broken off
                for (int i = 0; i < 3; i++)
                {
                    float x = 0.050f * (i - 1), len = i == 1 ? 0.128f : 0.092f; var o = p.P(x, 0.012f - 0.006f * Math.Abs(i - 1), 0.004f); var n = p.N(x * 0.8f, 0.016f); var way = (n + V(m * 0.10f, 0.42f, 0)).normalized; var side = Statue.Unit(Vector3.Cross(way, V(m, 0.2f, 0)), Vector3.forward); float l = len, k = i; var a = o - way * 0.012f;
                    g.Loft(blade, new[] { a, a + way * l * 0.55f, a + way * l * 0.88f, a + way * l }, t => new Vector2(0.0185f, 0.0040f) * (t < 0.6f ? 1 : t < 0.8f ? 0.94f : 0.55f), Statue.Edge6, side, true, 200); g.Loft(steel, new[] { a, a + way * l * 0.80f }, t => new Vector2(0.0048f, 0.0048f), Statue.Edge4, side, true, 200); // its fuller
                    h.Shard(blade, a + way * (l * 0.96f) + side * (0.004f * (k - 1)), (way + side * (0.18f * (k == 1 ? 1 : k - 1))).normalized, side, 0.024f, 0.0110f, 0.36f); g.Plate(deep, o + n * 0.0035f, n, side, new[] { P2(0.023f, 0.0095f), P2(-0.023f, 0.0095f), P2(-0.023f, -0.0095f), P2(0.023f, -0.0095f) }, 0.0036f); foreach (float e in HvSides) h.Rivet(steel, o + n * 0.0070f + Vector3.Cross(n, side) * (0.0165f * e), n, 0.0034f);
                }
            });
            h.Skirt(() => { for (int i = 0; i < 6; i++) { float a = (i - 2.5f) * 0.62f + (i < 3 ? -0.22f : 0.22f); if (Math.Abs(i - 2.5f) > 2.9f) continue; float w = 0.27f; h.Skin(i % 2 == 0 ? navy : blue, 8, 8, (u, v) => { float x = 2 * u - 1, b = a + x * w * (1 - 0.45f * v * v), y = 0.596f - (0.128f - 0.075f * Math.Abs(x) * v) * v; return h.On(b, y, 0.010f + 0.018f * v + 0.003f * (1 - x * x)); }, V(0, 0.55f, 0), steel, 0.0026f, 0.0020f); } });
            h.Hangs(() => { foreach (float m in HvSides) h.Cloth(cloth, 6, 12, (u, v) => { float x = m * (0.004f + 0.044f * u * (1 + 0.35f * v)), tear = 0.020f * Math.Abs(Sn(u * 11 + m)) * (v > 0.8f ? (v - 0.8f) * 5 : 0); return V(x, 0.590f - (h.Stand ? 0.150f : 0.250f) * v * (1 - 0.18f * u) + tear, 0.092f + 0.030f * v + 0.004f * Sn(u * 7 + v * 3)); }, V(0, 0.5f, 0), -1, 0.0016f, lining); });
            h.Arms(m => { var b = h.Bracer(m, 0.0390f, 0.0305f); b.Relief(blue, ShEdge(22, true, 0, 0.128f, 0, 0.128f, 0.026f, 0.110f, 0.022f, 0.060f, 0.014f, 0.018f, 0, 0.004f, 0, 0.004f), 0.0042f, 0.003f, 0.0020f, 0.001f, deep); HvCrack(b, black, rage, 0.0014f, 0.002f, 0.100f, -0.008f, 0.076f, 0.006f, 0.058f, -0.002f, 0.030f); });
            h.Shins(m => { var b = h.Greave(m); b.Relief(blue, ShEdge(22, true, 0, 0.176f, 0, 0.176f, 0.024f, 0.160f, 0.018f, 0.080f, 0, 0.012f, 0, 0.012f), 0.0048f, 0.003f, 0.0045f, 0.001f, deep); });
        }

        // ---- Zaarvox's Heart

        /// <summary>Ulricht, the first tamer, took the heart of Zaarvox out of the dragon and did not dare to let it stop. It beats in a cage of golden claws, and its arteries run over the wearer's shoulders into wings that no longer fly.</summary>
        [Armour("WarriorST2")] private static void HvZaarvoxDress(Person p, Gear r) { HvDress(p, 0x2A2A32, 0xC98A1C); p.Legs = Read.Plain(0x2A2420); }
        [Relic("WarriorST2", 0.55f)] private static void HvZaarvox(Forge g) => HvStand(g, HvZaarvoxWork); [Plates("WarriorST2")] private static void HvZaarvoxOn(Forge g, Person p) => HvWear(g, p, HvZaarvoxWork);
        private static void HvZaarvoxWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x22222A); h.Base(7, Stuff.Gold, 0xC08A2C); h.Base(1, Stuff.Scale, 0x1C1A20, 1, 0.3f); h.BareShoulders();
            int black = g.Mat(Stuff.Chitin, 0x1E1D25), scale = g.Mat(Stuff.Scale, 0x3A3944, 1, 0, 0.30f), dark = g.Mat(Stuff.Chitin, 0x0C0B0F), gold = g.Mat(Stuff.Gold, 0xD0962E), old = g.Mat(Stuff.Gold, 0x8A5C1C), heart = g.Mat(Stuff.Slime, 0xB01408, 1, 0.45f), vein = g.Mat(Stuff.Glow, 0xFF6A10, 1, 1.2f), skin = g.Mat(Stuff.Leather, 0xA82E14, 1.05f), skin2 = g.Mat(Stuff.Leather, 0x3E100C);
            h.Trunk(() =>
            {
                h.Front.Plate(scale, gold, HvTrunk.Cut(point: 0.014f)); h.Back.Plate(scale, gold);
                // black plates that leave the middle open
                foreach (float m in HvSides) { h.Front.Relief(black, ShEdge(34, false, m * 0.030f, 0.792f, m * 0.030f, 0.792f, m * 0.062f, 0.804f, m * 0.078f, 0.768f, m * 0.122f, 0.720f, m * 0.122f, 0.720f, m * 0.112f, 0.660f, m * 0.080f, 0.640f, m * 0.080f, 0.640f, m * 0.060f, 0.680f, m * 0.058f, 0.735f, m * 0.034f, 0.765f), 0.0052f, 0.003f, 0.0026f, 0.001f, dark, P2(m * 0.082f, 0.725f)); h.Front.Line(gold, ShEdge(34, false, m * 0.030f, 0.792f, m * 0.030f, 0.792f, m * 0.062f, 0.804f, m * 0.078f, 0.768f, m * 0.122f, 0.720f, m * 0.122f, 0.720f, m * 0.112f, 0.660f, m * 0.080f, 0.640f, m * 0.080f, 0.640f, m * 0.060f, 0.680f, m * 0.058f, 0.735f, m * 0.034f, 0.765f), 0.0020f, 0.0060f, 0.0026f, true, Statue.Circle6); }
                // the spine of a dragon down the back
                for (int i = 0; i < 6; i++) { float y = 0.795f - 0.034f * i; var at = h.Back.P(0, y, 0.002f); h.Shard(gold, at, V(0, 0.45f, -1).normalized, Vector3.up, 0.034f - 0.002f * i, 0.0130f, 0.45f, 0.2f); }
            });
            h.Bone(Chest, () =>
            {
                // the heart
                var mid = h.Front.P(0, 0.712f, 0.008f); var c = g.Clay(heart, 0.0058f); c.Lumps.Add(Ball(mid + V(0.004f, 0.006f, 0.002f), V(0.0370f, 0.0400f, 0.0255f), Chest, 0.01f, Turn.Roll(0.35f))); c.Lumps.Add(Ball(mid + V(-0.012f, -0.021f, 0.003f), V(0.0260f, 0.0320f, 0.0220f), Chest, 0.012f, Turn.Roll(0.5f))); c.Lumps.Add(Ball(mid + V(0.019f, 0.027f, 0), V(0.0180f, 0.0180f, 0.0165f), Chest, 0.008f)); c.Lumps.Add(Ball(mid + V(-0.017f, 0.026f, 0), V(0.0170f, 0.0180f, 0.0165f), Chest, 0.008f)); c.Shown = true;
                for (int i = 0; i < 7; i++) { float a = i * 0.9f + 0.4f, q = i; g.Tube(vein, Curve(g.N(7), t => { var d = V(Sn(a + 0.5f * Sn(t * 4 + q)) * t, Cs(a + 0.5f * Sn(t * 4 + q)) * t, 0); return mid + V(d.x * 0.031f, d.y * 0.036f + 0.002f, 0.0292f * (float)Sure.Sqrt(Math.Max(0.02f, 1 - 0.80f * t * t)) - 0.0005f); }), t => 0.0019f * (1.1f - 0.8f * t), 5); }
                // golden claws hold it
                foreach (float m in HvSides) for (int i = 0; i < 4; i++) { float y = 0.755f - 0.028f * i, q = i; var a = h.Front.P(-m * 0.070f, y + 0.004f, 0.006f); var b = mid + V(m * 0.009f, (y - 0.712f) * 0.60f, 0.036f - 0.10f * Math.Abs(y - 0.712f)); g.Loft(i % 3 == 0 ? old : gold, Curve(g.N(12), t => Vector3.Lerp(a, b, t) + V(0, 0.004f * Sn(t * 3.1f), 0.020f * Sn(t * 2.7f))), t => new Vector2(0.0068f, 0.0052f) * (1.04f - 0.92f * t * t) * (1 + 0.10f * Sn(t * 26)), Statue.Circle8, Vector3.up); }
                // arteries: up from the heart and over the shoulders
                foreach (float m in HvSides) { var a = mid + V(m * 0.012f, 0.030f, 0.004f); var b = h.Front.P(-m * 0.040f, 0.800f, 0.009f); g.Tube(gold, Curve(g.N(14), t => Vector3.Lerp(a, b, t) + V(m * 0.010f * Sn(t * 6.3f), 0, 0.007f * Sn(t * 3.1f))), t => 0.0062f * (1 + 0.16f * Sn(t * 44)), 8); g.Tube(vein, Curve(g.N(12), t => Vector3.Lerp(a, b, t) + V(m * 0.010f * Sn(t * 6.3f), 0, 0.007f * Sn(t * 3.1f) + 0.0060f)), t => 0.0016f, 4); }
                h.Collar(black, gold, 0.822f, 0.872f, 0.060f, 0.078f, 1.30f, 4.98f, u => 0.55f + 0.45f * Sn(u * 3.14f) + 0.10f * Math.Abs(Sn(u * 15.7f)), 0.003f, 0.010f, 36, skin2);
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0790f, 0.84f, 0.10f); h.Lames(p, black, gold, 4, 0.055f, -0.112f, t => 0.082f + 0.020f * Sn(t * 3.0f), 0, 0.0034f, 0.006f, 0.35f, 0.0022f);
                // a wing: a wrist, three fingers, the skin between them
                var root = p.P(-0.004f, 0.030f, 0.004f); var tips = new[] { root + V(m * 0.070f, 0.135f, -0.012f), root + V(m * 0.128f, 0.082f, -0.030f), root + V(m * 0.138f, 0.012f, -0.052f), p.P(-0.052f, -0.060f, 0.012f) }; Vector3 Rib(int i, float t) => Vector3.Lerp(root, tips[i], t) + V(m * (0.012f - 0.010f * i) * Sn(t * 3.1f), 0.018f * Sn(t * 3.1f), 0);
                for (int i = 0; i < 3; i++) { int k = i; g.Tube(gold, Curve(g.N(9), t => Rib(k, t)), t => 0.0062f * (1.06f - 0.90f * t) * (1 + 0.25f * Bell(t, 0.42f, 0.05f)), 7); h.Skin(skin, 6, 8, (u, v) => { var q = Vector3.Lerp(Rib(k, v), Rib(k + 1, v), u); return q + (root - q) * (0.30f * Sn(u * 3.14f) * v * v) + V(0, 0, -0.008f * Sn(u * 3.14f) * v); }, root + V(0, 0, 0.5f), -1, 0.0012f, 0, false, (u, v) => 0.75f + 0.25f * Math.Abs(2 * u - 1), false, skin); }
                h.Shard(gold, root + V(0, 0.002f, 0), V(m * 0.25f, 0.75f, 0.55f).normalized, V(1, 0, 0), 0.048f, 0.0085f, 0.7f, 0.2f); g.Tube(vein, Curve(g.N(8), t => p.P(0.050f - 0.040f * t, 0.050f - 0.030f * t, 0.0075f)), t => 0.0018f, 4);
            });
            h.Skirt(() => { for (int i = 0; i < 6; i++) { float a = (i - 2.5f) * 0.80f; h.Skin(i % 2 == 0 ? black : scale, 9, 8, (u, v) => { float x = 2 * u - 1, b = a + x * 0.40f * (1 - 0.35f * v * v), y = 0.594f - (0.120f - 0.052f * x * x) * v; return h.On(b, y, 0.008f + 0.014f * v + 0.006f * (1 - x * x)); }, V(0, 0.55f, 0), gold, 0.0026f, 0.0021f); } });
            h.Arms(m => { var b = h.Bracer(m, 0.0385f, 0.0305f); b.Tube(scale, gold, 0.004f, b.Long * 0.92f, 0.0015f); for (int i = 0; i < 3; i++) h.Shard(gold, b.P(0, 0.030f + 0.034f * i, 0.002f), (b.N(0, 0.05f) + V(0, 0.8f, 0)).normalized, V(0, 0, 1), 0.030f, 0.0075f, 0.5f, 0.2f); });
            h.Shins(m => { var b = h.Greave(m); b.Relief(black, ShEdge(24, true, 0, 0.180f, 0.026f, 0.166f, 0.020f, 0.080f, 0, 0.010f, 0, 0.010f), 0.0050f, 0.003f, 0.0045f, 0.001f, dark); b.Line(gold, new[] { P2(0, 0.178f), P2(0, 0.014f) }, 0.0028f, 0.0075f, 0.004f, false, ShRoof); });
        }

        // ---- the Almandine Armor of Anger

        /// <summary>Heavy plate from the dungeons under Oryx's castle, black as they are. The dark red stones were not set: they grew in it, out of what was shouted there. Only the great one was cut, and three horns hold it.</summary>
        [Armour("Almandine Armor of Anger")] private static void HvAlmandineDress(Person p, Gear r) => HvDress(p, 0x1C1A1E, 0x7A0C10, 0x2C0608);
        [Relic("Almandine Armor of Anger", 0.55f)] private static void HvAlmandine(Forge g) => HvStand(g, HvAlmandineWork); [Plates("Almandine Armor of Anger")] private static void HvAlmandineOn(Forge g, Person p) => HvWear(g, p, HvAlmandineWork);
        private static void HvAlmandineWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x18171B); h.Base(7, Stuff.Chitin, 0x4A4850); h.BareShoulders();
            int onyx = g.Mat(Stuff.Chitin, 0x17161B), edge = g.Mat(Stuff.Chitin, 0x55525C), deep = g.Mat(Stuff.Chitin, 0x08070A), red = g.Mat(Stuff.Chitin, 0xA30C14, 1, 0.16f), red2 = g.Mat(Stuff.Chitin, 0x74060E, 1, 0.12f), bright = g.Mat(Stuff.Chitin, 0xD8202A, 1, 0.22f), glow = g.Mat(Stuff.Glow, 0xF01420, 1, 1.1f), horn = g.Mat(Stuff.Horn, 0x1A1618), gold = g.Mat(Stuff.Gold, 0x9A6A28);
            void Garnets(Vector3 at, Vector3 way, float size, int n, int seed) { var r = new System.Random(seed); for (int i = 0; i < n; i++) { float a = i * 2.4f, q = i == 0 ? 0 : 0.30f + 0.65f * i / n, l = size * (i == 0 ? 1 : 0.45f + 0.35f * (float)r.NextDouble()); var s = Statue.Unit(Vector3.Cross(way, V(0.3f, 0.1f, 1)), Vector3.right); var t = Vector3.Cross(way, s); var d = (way + s * (Cs(a) * q) + t * (Sn(a) * q)).normalized; g.S.Loft(i % 3 == 0 ? bright : i % 3 == 1 ? red : red2, new[] { at - d * l * 0.1f, at + d * l * 0.35f, at + d * l * 0.74f, at + d * l }, u => Vector2.one * l * (u < 0.2f ? 0.20f : u < 0.5f ? 0.27f : u < 0.8f ? 0.22f : 0.05f), Statue.Circle6, s, One(g.Bone), true, 175); } }
            h.Trunk(() =>
            {
                h.Front.Plate(onyx, edge, HvTrunk.Cut(point: 0.030f)); h.Back.Plate(onyx, edge);
                foreach (float m in HvSides)
                {
                    // plates like broken obsidian, each with a true edge
                    foreach (var o in new[] { new[] { 0.034f, 0.790f, 0.074f, 0.800f, 0.080f, 0.770f, 0.106f, 0.735f, 0.060f, 0.745f }, new[] { 0.058f, 0.740f, 0.126f, 0.724f, 0.120f, 0.690f, 0.050f, 0.708f }, new[] { 0.046f, 0.702f, 0.120f, 0.684f, 0.112f, 0.650f, 0.034f, 0.668f }, new[] { 0.032f, 0.662f, 0.112f, 0.644f, 0.106f, 0.614f, 0.020f, 0.622f } }) { var q = new Vector2[o.Length / 2]; for (int i = 0; i < q.Length; i++) q[i] = P2(o[2 * i] * m, o[2 * i + 1]); h.Front.Relief(onyx, q, 0.0060f, 0.0055f, 0.0026f, 0.0008f, edge, null, true); }
                    HvCrack(h.Front, deep, glow, 0.0020f, m * 0.034f, 0.735f, m * 0.062f, 0.742f, m * 0.092f, 0.733f, m * 0.128f, 0.722f); HvCrack(h.Front, deep, glow, 0.0018f, m * 0.034f, 0.698f, m * 0.056f, 0.704f, m * 0.084f, 0.694f, m * 0.120f, 0.686f); HvCrack(h.Front, deep, glow, 0.0018f, m * 0.020f, 0.664f, m * 0.050f, 0.664f, m * 0.078f, 0.654f, m * 0.112f, 0.648f);
                    HvCrack(h.Back, deep, glow, 0.0018f, 0, 0.700f, m * 0.030f, 0.715f, m * 0.052f, 0.700f, m * 0.096f, 0.716f);
                }
                // the great stone and the three horns that hold it
                var at = h.Front.P(0, 0.722f, 0.004f); var n = h.Front.N(0, 0.722f); h.Turned(edge, at, n, 6, true, 0, 0.0350f, 0.008f, 0.0330f, 0.012f, 0.0280f); g.Loft(bright, new[] { at + n * 0.006f, at + n * 0.014f, at + n * 0.022f, at + n * 0.026f }, t => Vector2.one * (t < 0.2f ? 0.0270f : t < 0.5f ? 0.0275f : t < 0.8f ? 0.0200f : 0.0125f), Statue.Circle6, Vector3.up, true, 175);
                foreach (var (x, y) in new[] { (0f, -1f), (0.90f, 0.55f), (-0.90f, 0.55f) }) { var o = at + V(x, y, 0) * 0.034f; g.Tube(horn, Curve(g.N(9), t => o + V(x, y, 0) * (0.014f * Sn(t * 3.1f) - 0.022f * t) + n * (0.004f + 0.030f * t)), t => 0.0078f * (1.05f - 0.95f * t), 7); }
                // stones in a row down to the belt
                for (int i = 0; i < 3; i++) h.Jewel(edge, i == 1 ? bright : red, h.Front.P(0, 0.672f - 0.026f * i, 0.003f), h.Front.N(0, 0.67f), 0.0090f - 0.0012f * i, 0.008f, 6);
                h.Collar(onyx, edge, 0.824f, 0.880f, 0.060f, 0.086f, 1.15f, 5.13f, u => 0.60f + 0.40f * Math.Abs(Sn(u * 12.57f)), 0.003f, 0.012f, 48, red2);
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0800f, 0.86f, 0.10f);
                for (int i = 2; i >= 0; i--) { float y = 0.052f - 0.052f * i, w = 0.100f - 0.010f * i; h.Skin(onyx, 6, 3, (u, v) => { float x = 2 * u - 1; return p.P(x * w, y - 0.072f * v + 0.016f * Math.Abs(x) * v, 0.003f + 0.004f * (2 - i) + 0.014f * v); }, p.C, edge, 0.004f, 0.0024f, false, null, false, deep, true); }
                // each step ends in a horn
                for (int i = 0; i < 3; i++) { float y = -0.016f - 0.052f * i; if (i == 2) y += 0.012f; var o = p.P(0, y, 0.014f); var d = (p.N(0, y) + V(0, 0.55f - 0.12f * i, 0)).normalized; g.Tube(horn, Curve(g.N(10), t => o + d * (t * (0.074f - 0.012f * i)) + V(0, 0.030f * t * t, 0)), t => (0.0125f - 0.002f * i) * (1.04f - 0.98f * t) * (1 + 0.05f * Sn(t * 40)), 8); }
                Garnets(p.P(0.034f, 0.030f, 0.002f), (p.N(0.034f, 0.030f) + V(0, 0.5f, 0.10f)).normalized, 0.062f, 7, 3); Garnets(p.P(-0.042f, 0.022f, 0.002f), (p.N(-0.042f, 0.022f) + V(0, 0.45f, -0.15f)).normalized, 0.050f, 6, 5);
            });
            h.Skirt(() => { for (int i = 0; i < 7; i++) { float a = (i - 3) * 0.72f; if (i == 3) continue; h.Skin(onyx, 4, 4, (u, v) => { float x = 2 * u - 1, b = a + x * 0.34f * (1 - 0.5f * v * v), y = 0.594f - (0.132f - 0.066f * Math.Abs(x)) * v; return h.On(b, y, 0.008f + 0.018f * v + 0.007f * (1 - Math.Abs(x))); }, V(0, 0.55f, 0), edge, 0.003f, 0.0020f, false, null, false, deep, true); var q = h.On(a, 0.552f, 0.021f); h.Jewel(edge, red, q, h.Out(a, 0.56f), 0.0068f, 0.007f, 6); } });
            h.Hangs(() => h.Cloth(g.Mat(Stuff.Cloth, 0x5A080C), 6, 12, (u, v) => V((u - 0.5f) * (0.062f + 0.02f * v), 0.590f - (h.Stand ? 0.150f : 0.240f) * v * (1 - 0.30f * Math.Abs(2 * u - 1)), 0.094f + 0.030f * v + 0.003f * Sn(u * 8)), V(0, 0.5f, 0), gold, 0.0016f));
            h.Arms(m => { var b = h.Bracer(m, 0.0395f, 0.0310f); b.Relief(onyx, new[] { P2(0, 0.136f), P2(0.028f, 0.112f), P2(0.018f, 0.030f), P2(0, 0.004f), P2(-0.018f, 0.030f), P2(-0.028f, 0.112f) }, 0.0065f, 0.005f, 0.002f, 0.001f, edge, null, true); var o = b.P(0, 0.112f, 0.004f); g.Tube(horn, Curve(g.N(8), t => o + b.N(0, 0.1f) * (0.040f * t) + V(0, 0.034f * t * t, 0)), t => 0.0090f * (1.04f - 0.98f * t), 7); h.Jewel(edge, red, b.P(0, 0.070f, 0.006f), b.N(0, 0.07f), 0.0080f, 0.008f, 6); });
            h.Shins(m => { var b = h.Greave(m); b.Relief(onyx, new[] { P2(0, 0.186f), P2(0.028f, 0.164f), P2(0.020f, 0.070f), P2(0, 0.008f), P2(-0.020f, 0.070f), P2(-0.028f, 0.164f) }, 0.0068f, 0.006f, 0.0045f, 0.001f, edge, null, true); });
        }
    }
}
