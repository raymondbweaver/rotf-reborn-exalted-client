using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Light and dark: a repeater, a snowflake, the void, a star, a nightmare, a thunderbolt.
    public static partial class Sculptor
    {
        /// <summary>A marvel of craftsmanship, and heavy: a repeating crossbow with a box of bolts on its back, a rack and three wheels on its flank, a lever to work it and leaves of sprung steel for a bow. The maker counted: 1000 is stamped on it.</summary>
        [Relic("Thousand Shot")]
        private static void BwThousand(Forge g)
        {
            int black = g.Mat(Stuff.Horn, 0x1E1E24), steel = g.Mat(Stuff.Steel, 0x9CA2AC, 1, 0, 3), bright = g.Mat(Stuff.Steel, 0xE4E8EE, 1.2f, 0, 4), wood = g.Mat(Stuff.Wood, 0x3A2A22), dark = g.Mat(Stuff.Wood, 0x241A18), brass = g.Mat(Stuff.Gold, 0xB08A48), hide = g.Mat(Stuff.Leather, 0x2A2022), cord = g.Mat(Stuff.Leather, 0x58443A);
            var b = new BwBow(g, new[] { 0.016f, 0.112f, 0.080f, 0.108f, 0.150f, 0.082f, 0.210f, 0.034f, 0.246f, -0.018f, 0.262f, -0.026f }) { Tie = 0.93f, Shaft = 0.43f, Over = 0.046f }; b.Nock.z = b.P(b.Tie, 1).z - 0.006f; b.Nock.x = -0.0105f;
            BwTiller(g, wood, bright, -0.170f, 0.135f, t => new Vector2(0.0125f + 0.010f * Sure.Powf(1 - t, 5) + 0.003f * Sure.Powf(t, 6), 0.0118f + 0.003f * Sure.Powf(1 - t, 6)), 0.020f);
            b.Both(m =>
            {
                // three leaves of steel, each shorter than the last, held by clamps
                for (int i = 0; i < 3; i++) { float to = 1 - 0.30f * i, off = -0.0048f * i; int k = i; b.G.Loft(i == 1 ? steel : black, b.Way(m, 0, to, 20, t => new Vector2(0, off)), t => new Vector2((0.0165f - 0.0075f * t * to), 0.0021f), Statue.Square, Vector3.right, true, 175); }
                foreach (float t in new[] { 0.22f, 0.46f }) { b.Band(steel, t, m, new Vector2(0.0175f - 0.006f * t, 0.0115f), 0.0055f, true); BwDot(g, bright, b.P(t, m, 0, 0.0110f), 0.0040f); }
                g.Tube(steel, new[] { b.P(0.90f, m), b.P(0.94f, m), b.P(1, m) }, t => 0.0078f - 0.0030f * t, 8); g.Tube(steel, V(0.006f, m * 0.010f + 0.018f, 0.050f), b.P(0.24f, m, 0.004f, -0.012f), 0.0034f, 0.0030f, 7); // stays
            });
            var lump = g.Clay(black, 0.0046f); lump.Lumps.Add(Box(V(0.006f, 0.006f, 0.104f), V(0.0165f, 0.030f, 0.016f), 0.005f, 0)); foreach (float m in new[] { -1f, 1 }) lump.Lumps.Add(Cone(V(0.006f, 0.006f + m * 0.022f, 0.104f), b.P(0.20f, m, 0.004f, -0.004f), 0.0135f, 0.0080f, 0, 0.010f)); // the head
            g.Tube(steel, BwLine(g, 22, V(0.004f, 0.034f, 0.130f), V(0.004f, 0.052f, 0.168f), V(0.004f, 0.018f, 0.196f), V(0.004f, -0.016f, 0.168f), V(0.004f, 0.002f, 0.130f)), t => 0.0040f, 8); // a stirrup for the foot
            // the box: bolts stand in it, one falls after another
            Vector3 box = V(-0.050f, 0.018f, 0.030f); g.Loft(dark, new[] { box + V(0.030f, 0, 0), box + V(0.026f, 0, 0), box - V(0.026f, 0, 0), box - V(0.030f, 0, 0) }, t => new Vector2(0.044f, 0.0115f) * (t < 0.1f || t > 0.9f ? 0.92f : 1), Statue.Square, Vector3.forward, true, 175); foreach (float z in new[] { -0.034f, 0.034f }) g.Loft(steel, new[] { box + V(0.031f, 0, z), box - V(0.031f, 0, -z) }, t => new Vector2(0.0040f, 0.0128f), Statue.Square, Vector3.forward, true, 180); foreach (float x in new[] { 0.022f, -0.025f }) g.Loft(steel, new[] { box + V(x + 0.003f, 0, 0), box + V(x - 0.003f, 0, 0) }, t => new Vector2(0.0452f, 0.0126f), Statue.Square, Vector3.forward, true, 180);
            for (int i = 0; i < (g.Fine ? 5 : 2); i++) g.Tube(i % 2 == 0 ? bright : wood, box + V(-0.034f, -0.007f + 0.0035f * i, -0.030f), box + V(-0.034f, -0.007f + 0.0035f * i, 0.040f), 0.0017f, 0.0017f, 5); if (g.Fine) foreach (float m in new[] { -1f, 1 }) { for (int i = 0; i < 4; i++) { float z = 0.019f - 0.0105f * i; if (i == 0) g.Tube(brass, box + V(0.010f, m * 0.0118f, z), box + V(-0.008f, m * 0.0118f, z), 0.0013f, 0.0013f, 4); else BwHoop(g, brass, box + V(0.001f, m * 0.0118f, z), Vector3.up, 0.0052f, 0.0011f, 1, 12); } for (int i = 0; i < 4; i++) BwDot(g, bright, box + V(i < 2 ? 0.022f : -0.025f, m * 0.0128f, i % 2 == 0 ? 0.040f : -0.040f), 0.0024f); } // 1000
            // wheels on the flank and a ratchet
            float side = 0.0315f; g.Gear(brass, V(0.004f, side, -0.036f), Vector3.up, 0.0190f, 14, 0.0026f); g.Gear(steel, V(0.0045f, side + 0.001f, -0.002f), Vector3.up, 0.0120f, 10, 0.0026f); if (g.Fine) { g.Gear(brass, V(0.004f, side, 0.022f), Vector3.up, 0.0095f, 8, 0.0024f); foreach (float z in new[] { -0.036f, -0.002f, 0.022f }) BwDot(g, bright, V(0.004f, side + 0.0035f, z), 0.0044f, 0.7f); for (int i = 0; i < 5; i++) { float a = i * Tau / 5; g.Tube(steel, V(0.004f, side + 0.003f, -0.036f), V(0.004f + 0.013f * Cs(a), side + 0.003f, -0.036f + 0.013f * Sn(a)), 0.0014f, 0.0014f, 4); } }
            g.Tube(steel, BwLine(g, 12, V(0.004f, side + 0.003f, -0.036f), V(-0.018f, side + 0.004f, -0.064f), V(-0.034f, side + 0.002f, -0.104f)), t => 0.0036f, 7); g.Tube(wood, V(-0.034f, side - 0.010f, -0.106f), V(-0.034f, side + 0.026f, -0.106f), 0.0062f, 0.0050f, 9); BwDot(g, brass, V(-0.034f, side + 0.028f, -0.106f), 0.0064f);
            g.Tube(steel, BwLine(g, 12, V(0.018f, 0.018f, -0.048f), V(0.034f, 0.018f, -0.040f), V(0.040f, 0.018f, -0.072f), V(0.022f, 0.018f, -0.098f)), t => 0.0026f, 6); g.Tube(bright, BwLine(g, 6, V(0.016f, 0.018f, -0.066f), V(0.028f, 0.018f, -0.062f), V(0.034f, 0.018f, -0.052f)), t => 0.0022f, 6); BwGrip(g, hide, cord, steel, 0.0128f, 0.040f);
            int gut = g.Mat(Stuff.Bone, 0xEEE8D8, 1.1f); b.String(gut, 0.0022f, cord); b.Knots(gut, 0.0080f, 4); b.Arrow(wood, bright, g.Mat(Stuff.Leather, 0xD8D8D8), h => g.Loft(bright, new[] { h - V(0, 0, 0.004f), h + V(0, 0, 0.006f), h + V(0, 0, 0.022f), h + V(0, 0, 0.070f) }, t => Vector2.one * (t < 0.1f ? 0.0058f : t < 0.4f ? 0.0078f : t < 0.7f ? 0.0082f : 0.0004f), Statue.Edge4, Vector3.up, true, 190), 0.0050f, 0.060f, 0.015f, 2); b.Done();
        }

        /// <summary>"You are not a unique snowflake": but this one is. The two limbs are the longest arms of a six-armed star of ice, grown from its middle in one breath; "one of five" are the flakes that hang on it.</summary>
        [Relic("Bow of Eternal Frost")]
        private static void BwFlake(Forge g)
        {
            int ice = g.Mat(Stuff.Crystal, 0x2CB8F4, 0.95f, 0.10f), deep = g.Mat(Stuff.Crystal, 0x1070E0, 0.90f, 0.08f), white = g.Mat(Stuff.Crystal, 0x9CF0FF, 1.05f, 0.20f), heart = g.Mat(Stuff.Glow, 0xC8F8FF, 1, 1.3f), silver = g.Mat(Stuff.Steel, 0xC8DCE8, 1.1f, 0, 3), hide = g.Mat(Stuff.Leather, 0x1E3C64), cord = g.Mat(Stuff.Leather, 0x6FA8D0);
            var b = new BwBow(g, new[] { 0.026f, 0.020f, 0.095f, 0.030f, 0.170f, 0.016f, 0.240f, -0.020f, 0.300f, -0.072f, 0.330f, -0.110f }) { Ahead = true, Style = 0 }; Vector3 mid = V(0, 0, 0.070f);
            void Needle(int slot, Vector3 a, Vector3 c, float r) => g.S.Loft(slot, new[] { a, Vector3.Lerp(a, c, 0.55f), c }, t => new Vector2(r * 0.62f, r) * (t < 0.3f ? 1 : t < 0.7f ? 0.82f : 0.10f), Statue.Circle6, Vector3.right, thing, true, 175);
            void Fern(Vector3 o, Vector3 d, Vector3 side, float l, float r, int n, bool two, int slot) { Needle(slot, o, o + d * l, r); for (int i = 0; i < n; i++) { float q = 0.30f + 0.55f * i / Math.Max(1, n - 1), s = l * 0.52f * (1.12f - q) + l * 0.06f; foreach (float m in new[] { -1f, 1 }) { if (!two && m < 0) continue; var e = (d * 0.5f + side * (0.866f * m)).normalized; Needle(i % 2 == 0 ? white : slot, o + d * (l * q), o + d * (l * q) + e * s, r * 0.62f); } } }
            b.Both(m =>
            {
                b.Limb(ice, m, t => new Vector2(0.0110f - 0.0070f * t, 0.0125f - 0.0072f * t), Statue.Circle6, true, 0, 1, 14, 175); b.Limb(heart, m, t => new Vector2(0.0112f - 0.0070f * t, 0.0022f), Statue.Square, true, 0.04f, 0.90f, 14);
                for (int i = 0; i < 7; i++) { float t = 0.17f + 0.115f * i, l = 0.112f * Sn(0.75f + t * 2.0f) * (1.10f - 0.45f * t); Vector3 o = b.P(t, m), d = b.D(t, m), n = b.N(t, m); Fern(o, (d * 0.5f + n * 0.866f).normalized, d, l, 0.0068f - 0.0004f * i, g.Fine ? i < 5 ? 3 : 2 : 0, false, i % 2 == 0 ? deep : ice); Fern(o, (d * 0.5f - n * 0.866f).normalized, d, l * 0.36f, 0.0046f, 0, false, white); }
                foreach (float x in new[] { -1f, 1 }) if (g.Fine) for (int i = 0; i < 4; i++) { float t = 0.14f + 0.2f * i; Needle(white, b.P(t, m), b.P(t + 0.05f, m, x * 0.024f), 0.0036f); }
            });
            // the four short arms, and a hexagon of plates round the heart
            foreach (float s in new[] { -1f, 1 }) { var d = V(0, s * 0.5f, 0.866f); Fern(mid, d, V(0, s * 0.866f, -0.5f), 0.125f, 0.0082f, g.Fine ? 4 : 1, true, ice); } Fern(mid, Vector3.forward, Vector3.up, 0.108f, 0.0074f, g.Fine ? 4 : 1, true, deep); BwSlab(g, white, mid, Vector3.right, Vector3.up, Statue.Circle(6).Bwx(0.026f), 0.0090f, 0.70f); BwSlab(g, deep, mid, Vector3.right, Vector3.up, Statue.Circle(6).Bwx(0.017f), 0.0110f, 0.70f); BwDot(g, heart, mid - V(0.010f, 0, 0), 0.0065f);
            BwGrip(g, hide, cord, silver); b.String(white, 0.0016f, silver);
            // five small ones on threads
            if (g.Fine) for (int k = 0; k < 5; k++) { float m = k % 2 == 0 ? 1 : -1; var a = b.P(0.90f - 0.10f * k, m, 0, -0.004f); var o = a - V(0, 0.022f + 0.006f * k, 0); g.Tube(silver, a, o, 0.0005f, 0.0005f, 4); for (int i = 0; i < 3; i++) { float e = i * Tau / 6 + 0.3f * k; var d = V(0, Sn(e), Cs(e)) * 0.0085f; g.S.Loft(white, new[] { o - d, o + d }, t => new Vector2(0.0008f, 0.0011f), Statue.Edge4, Vector3.right, thing, true, 180); } }
            b.Arrow(silver, white, -1, h => { for (int i = 0; i < 3; i++) { float a = i * Tau / 3; Needle(ice, h - V(0, 0, 0.006f), h + V(0.012f * Sn(a), 0.012f * Cs(a), 0.026f), 0.0050f); } Needle(white, h - V(0, 0, 0.010f), h + V(0, 0, 0.085f), 0.0088f); }, 0.0034f); b.OnArrow(n => { for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var e = V(Sn(a), Cs(a), 0); g.Bone = 2; g.S.Loft(i % 2 == 0 ? white : deep, new[] { n + V(0, 0, 0.060f), n + e * 0.020f + V(0, 0, 0.034f), n + e * 0.027f + V(0, 0, 0.022f) }, t => new Vector2(0.0030f, 0.0012f) * (1.05f - t), Statue.Edge4, Vector3.Cross(e, Vector3.forward), One(2), true, 175); } }); b.Done();
        }
        private static Vector2[] Bwx(this Vector2[] o, float k) { var r = new Vector2[o.Length]; for (int i = 0; i < r.Length; i++) r[i] = o[i] * k; return r; }

        /// <summary>The Void Entity's own: nothing holds it together. Shards of a broken bow float where the bow once was round a hole that drinks the light; the souls of forgotten heroes stream toward it.</summary>
        [Relic("Bow of the Void")]
        private static void BwVoid(Forge g)
        {
            int shard = g.Mat(Stuff.Chitin, 0x2E2378, 0.9f), rim = g.Mat(Stuff.Crystal, 0x8A2BFF, 1.1f, 0.9f), pale = g.Mat(Stuff.Glow, 0xC9A4FF, 1, 1.3f), hole = g.Mat(Stuff.Shell, 0x050308, 0.4f), ghost = g.Mat(Stuff.Ghost, 0x7D6CFF, 1, 0.6f), iron = g.Mat(Stuff.Horn, 0x15102A), cord = g.Mat(Stuff.Cloth, 0x4B32A0), thread = g.Mat(Stuff.Glow, 0x5B38FF, 1, 0.9f);
            var b = new BwBow(g, new[] { 0.040f, 0.008f, 0.105f, 0.046f, 0.180f, 0.044f, 0.250f, 0.000f, 0.300f, -0.058f, 0.348f, -0.080f }) { Tie = 0.95f }; b.Nock.z = b.P(b.Tie, 1).z;
            b.Both(m =>
            {
                b.Limb(thread, m, t => Vector2.one * (0.0022f - 0.0012f * t), null, false, 0, 1, 20);
                for (int i = 0; i < 8; i++)
                {
                    float t0 = 0.02f + 0.123f * i, t1 = t0 + 0.108f, w = 0.027f * (1.06f - 0.085f * i) * (i % 2 == 0 ? 1 : 0.76f), lift = (i % 3 - 1) * 0.0045f, x = ((i * 5 + (m > 0 ? 0 : 2)) % 3 - 1) * 0.0035f; var pts = new[] { b.P(t0, m, x, lift), b.P(t0 + 0.020f, m, x, lift + 0.003f), b.P(t1 - 0.030f, m, x, lift + 0.002f), b.P(t1, m, x, lift + 0.010f) };
                    var o = new[] { new Vector2(0, 1.25f), new Vector2(1, 0.10f), new Vector2(0.45f, -0.75f), new Vector2(-0.45f, -0.75f), new Vector2(-1, 0.10f) }; g.S.Loft(shard, pts, t => new Vector2(0.0100f - 0.0008f * i, w * 0.62f) * (t < 0.1f ? 0.62f : t > 0.9f ? 0.16f : t > 0.5f ? 0.80f : 1), o, Vector3.right, thing, true, 190, 0, 255, new[] { shard, shard, rim, shard, shard });
                    if (g.Fine) { var c = b.P((t0 + t1) / 2, m); for (int k = 0; k < 2; k++) { var q = b.P(t0 + 0.05f * k + 0.02f, m, 0.018f * (k * 2 - 1), w * (0.9f + 0.4f * k)); g.S.Loft(k == 0 ? shard : rim, new[] { q, q + b.D(t0, m) * 0.006f, q + b.D(t0, m) * 0.013f }, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.0003f : 0.0028f), Statue.Edge4, Vector3.right, thing, true, 180); } }
                }
                // souls drawn along the limbs toward the hole
                for (int i = 0; i < (g.Fine ? 3 : 1); i++) { float s = 0.35f + 0.22f * i, x = i % 2 == 0 ? 1 : -1; g.Tube(ghost, BwLine(g, 14, b.P(s + 0.26f, m, x * 0.010f, 0.030f), b.P(s + 0.14f, m, x * 0.016f, 0.022f), b.P(s, m, x * 0.013f, 0.030f), b.P(s - 0.10f, m, x * 0.007f, 0.026f)), t => 0.0070f * (0.10f + 0.9f * t) * (t > 0.92f ? 0.75f : 1), 7); }
            });
            // the hole: black, a thin ring of falling light, a wider one aslant
            Vector3 c0 = V(0, 0, 0.066f); g.Ball(hole, c0, 0.0245f); foreach (var (r, t, tilt) in new[] { (0.030f, 0.0022f, 0.25f), (0.041f, 0.0013f, 0.42f) }) g.Loft(r < 0.035f ? pale : rim, Curve(g.N(40), q => c0 + Turn.Roll(tilt) * Turn.Nod(1.25f) * V(Cs(q * Tau) * r, 0, Sn(q * Tau) * r)), q => new Vector2(t * 2.6f, t * 0.8f), Statue.Edge4, Turn.Roll(tilt) * V(1, 0, 0), true, 160);
            for (int i = 0; i < 4; i++) { float a = 0.785f + i * Tau / 4; g.Horn(iron, V(0.015f * Cs(a), 0.030f * Sn(a), 0.018f), V(0.5f * Cs(a), 0.55f * Sn(a), 0.75f).normalized, V(-0.45f * Cs(a), -0.50f * Sn(a), 0.1f), 0.058f, 0.0058f, 0, 6); } // claws that hold it
            BwGrip(g, iron, cord, rim, 0.0125f, 0.040f); b.String(thread, 0.0016f, pale);
            b.Arrow(-1, rim, -1, h => { g.S.Loft(shard, new[] { h - V(0, 0, 0.030f), h + V(0, 0, 0.004f), h + V(0, 0, 0.086f) }, t => new Vector2(0.0155f, 0.0050f) * (t < 0.1f ? 0.15f : t < 0.7f ? 1 : 0.02f), Statue.Edge4, Vector3.up, One(2), true, 190); g.Tube(pale, h - V(0, 0, 0.034f), h + V(0, 0, 0.090f), 0.0018f, 0.0004f, 5); }); b.OnArrow(n => { float to = b.Shaft - 0.115f; g.Tube(rim, n, n + V(0, 0, to), 0.0026f, 0.0036f, 6); for (int k = 0; k < 3; k++) { float p = k * Tau / 3; g.Tube(ghost, Curve(g.N(16), t => n + V(Sn(p + t * 9) * 0.0085f * (1 - 0.5f * t), Cs(p + t * 9) * 0.0085f * (1 - 0.5f * t), 0.010f + 0.30f * t)), t => 0.0030f * (1 - 0.8f * t), 5); } }); b.Done();
        }

        /// <summary>Forged by angels of the morning star itself: its eight rays are here, the two longest bent into limbs, a halo holding all of them, blue heaven at the tips.</summary>
        [Relic("Bow of the Morning Star")]
        private static void BwMorning(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xF2D25A, 1.1f), pale = g.Mat(Stuff.Gold, 0xFFF2B8, 1.2f), white = g.Mat(Stuff.Shell, 0xFFFDF0, 1.15f), blue = g.Mat(Stuff.Crystal, 0x6C6CE0, 1.05f, 0.35f), sky = g.Mat(Stuff.Crystal, 0xA8B0FF, 1.1f, 0.5f), light = g.Mat(Stuff.Glow, 0xFFF6C8, 1, 1.7f), silk = g.Mat(Stuff.Cloth, 0xF4F0E4), cord = g.Mat(Stuff.Gold, 0xC8A040);
            var b = new BwBow(g, new[] { 0.030f, 0.014f, 0.085f, 0.028f, 0.165f, 0.020f, 0.245f, -0.012f, 0.318f, -0.064f, 0.352f, -0.098f }); Vector3 mid = V(0, 0, 0.044f); var ray = new[] { new Vector2(0, 1), new Vector2(1, 0), new Vector2(0, -1), new Vector2(-1, 0) };
            void Ray(int slot, int edge, Vector3 d, float l, float w, float from = 0.012f) { var up = Vector3.Cross(d, Vector3.right).normalized; g.S.Loft(slot, new[] { mid + d * from, mid + d * (from + (l - from) * 0.22f), mid + d * l }, t => new Vector2(0.0075f, w) * (t < 0.1f ? 0.45f : t < 0.7f ? 1 : 0.01f), ray, Vector3.right, thing, true, 190, 0, 255, new[] { slot, edge, slot, edge }); }
            b.Both(m =>
            {
                b.Limb(gold, m, t => new Vector2(0.0100f - 0.0070f * t, (0.0215f - 0.0165f * t) * (1 - 0.25f * Sn(t * 3.1f))), ray, true, 0, 0.80f, 16, 190); b.Limb(blue, m, t => new Vector2(0.0100f - 0.0060f * t, 0.0090f - 0.0055f * t), ray, true, 0.74f, 1, 8, 190); b.Limb(light, m, t => new Vector2(0.0102f - 0.0070f * t, 0.0016f), Statue.Square, true, 0.02f, 0.78f, 16);
                BwSlab(g, pale, b.P(0.77f, m), Vector3.right, b.D(0.77f, m), BwRays(4, 0.021f, 0.0065f), 0.0062f, 0.5f); BwDot(g, sky, b.P(0.77f, m, -0.0062f), 0.0044f); BwDot(g, sky, b.P(0.77f, m, 0.0062f), 0.0044f); g.Gem(sky, b.P(1, m) + b.D(1, m) * 0.010f, 0.0050f, 0.024f, 6);
                foreach (float s in new[] { -1f, 1 }) g.Tube(white, b.Way(m, 0.06f, 0.60f, 14, t => new Vector2(s * (0.0085f - 0.003f * t), 0.017f * (1 - 1.2f * t))), t => 0.0022f * (1.1f - 0.7f * t), 6); // white wire along the ridge
            });
            foreach (float s in new[] { -1f, 1 }) { Ray(pale, gold, V(0, s * 0.72f, 0.70f).normalized, 0.128f, 0.0145f); Ray(gold, pale, V(0, s * 0.32f, 0.95f).normalized, 0.088f, 0.0090f); if (g.Fine) Ray(gold, pale, V(0, s * 0.94f, 0.32f).normalized, 0.072f, 0.0085f); } Ray(pale, white, Vector3.forward, 0.150f, 0.0160f);
            g.Loft(gold, Curve(g.N(48), t => mid + V(0, Sn(t * Tau), Cs(t * Tau)) * 0.0580f), t => new Vector2(0.0036f, 0.0026f), Statue.Circle6, Vector3.right, false, 175); if (g.Fine) { g.Loft(blue, Curve(g.N(48), t => mid + V(0, Sn(t * Tau), Cs(t * Tau)) * 0.0525f), t => new Vector2(0.0022f, 0.0030f), Statue.Square, Vector3.right, true, 175); for (int i = 0; i < 12; i++) { float a = i * Tau / 12 + 0.26f; BwDot(g, white, mid + V(0, Sn(a), Cs(a)) * 0.0580f, 0.0044f); } }
            g.Ball(light, mid, 0.0165f); foreach (float x in new[] { -1f, 1 }) BwSlab(g, pale, mid + V(x * 0.0125f, 0, 0), V(x, 0, 0), Vector3.up, BwRays(8, 0.021f, 0.0095f), 0.0024f, 0.6f);
            BwGrip(g, silk, cord, gold); b.String(light, 0.0015f, gold); b.Shaft = 0.52f;
            b.Arrow(pale, light, g.Mat(Stuff.Feather, 0xFFFFFF, 1.1f), h => { g.S.Loft(pale, new[] { h - V(0, 0, 0.022f), h + V(0, 0, 0.010f), h + V(0, 0, 0.092f) }, t => new Vector2(0.0170f, 0.0050f) * (t < 0.1f ? 0.05f : t < 0.7f ? 1 : 0.01f), Statue.Edge4, Vector3.up, One(2), true, 190); g.S.Loft(gold, new[] { h - V(0, 0.030f, -0.010f), h + V(0, 0, 0.010f), h + V(0, 0.030f, 0.010f) }, t => Vector2.one * (t < 0.3f || t > 0.7f ? 0.0002f : 0.0062f), Statue.Edge4, Vector3.right, One(2), true, 190); BwDot(g, light, h + V(-0.004f, 0, 0.010f), 0.0050f); }, 0.0034f); b.Done();
        }

        /// <summary>You hear the screams as you draw it: a bat's wing torn from a bad dream, its fingers the bow, faces caught in the grip with their mouths open, and one eye that never sleeps.</summary>
        [Relic("Bow of Nightmares")]
        private static void BwNightmare(Forge g)
        {
            int hide = g.Mat(Stuff.Leather, 0x5C1C48, 0.9f), skin = g.Mat(Stuff.Wing, 0x7A2060, 1), arm = g.Mat(Stuff.Horn, 0x3A0C30), claw = g.Mat(Stuff.Bone, 0xC8C49A), green = g.Mat(Stuff.Glow, 0x9ACB2C, 1, 1.1f), olive = g.Mat(Stuff.Slime, 0x5E6C1C, 1, 0.15f), face = g.Mat(Stuff.Flesh, 0x86506C, 0.9f), white = g.Mat(Stuff.Eye, 0xE6E4B8), iris = g.Mat(Stuff.Glow, 0xA8E02C, 1, 1), black = g.Mat(Stuff.Horn, 0x0A0508), lid = g.Mat(Stuff.Flesh, 0x4A1238), cord = g.Mat(Stuff.Leather, 0x8A3C70);
            var b = new BwBow(g, new[] { 0.038f, 0.012f, 0.100f, 0.030f, 0.170f, 0.012f, 0.225f, -0.034f, 0.285f, -0.070f, 0.345f, -0.082f }) { Tie = 0.96f }; b.Nock.z = -0.080f;
            b.Both(m =>
            {
                b.Limb(arm, m, t => new Vector2(0.0130f - 0.0092f * t, 0.0135f - 0.0095f * t) * (1 + 0.32f * (float)Math.Exp(-(t - 0.46f) * (t - 0.46f) * 300) + 0.20f * (float)Math.Exp(-(t - 0.76f) * (t - 0.76f) * 600)), null, false, 0, 1, 30); b.Limb(hide, m, t => new Vector2(0.0136f, 0.0142f) * (1.1f - 0.3f * t), null, false, 0, 0.12f, 6);
                // the skin of the wing between its fingers, ragged at the hem
                Vector3[] tip = { b.P(0.10f, m, 0, 0.066f), b.P(0.36f, m, 0, 0.088f), b.P(0.62f, m, 0, 0.098f) + V(0, m * 0.012f, 0), b.P(0.82f, m, 0, 0.076f) + V(0, m * 0.024f, 0), b.P(0.995f, m) }; float[] root = { 0.08f, 0.44f, 0.46f, 0.48f, 0.995f };
                Vector3 Finger(int i, float q) => i == 0 ? Vector3.Lerp(b.P(0.05f, m), tip[0], q) : i == 4 ? b.P(Mathf.Lerp(0.47f, 0.995f, q), m) : Vector3.Lerp(b.P(root[i], m), tip[i], q) + (b.D(0.5f, m) * 0.3f - V(0, 0, 0.0f)) * (0.03f * Sn(q * 3.14f));
                for (int i = 0; i < 4; i++) { int k = i; g.Sheet(skin, 8, g.Fine ? 10 : 5, (u, v) => { float dip = 1 - 0.26f * Sn(u * 3.14159f) * v - (g.Fine ? 0.035f * Math.Max(0, Sn(u * 21 + k * 2)) * v : 0); var p = Vector3.Lerp(Finger(k, v * dip), Finger(k + 1, v * dip), u); return p + V(0.010f * Sn(u * 3.14f) * Sn(v * 2.5f), 0, 0); }, (u, v) => 0.70f + 0.30f * Sn(u * 3.14f) + 0.10f * Sn(v * 25)); if (i > 0) { g.Tube(arm, Curve(g.N(8), q => Finger(k, q)), q => 0.0040f * (1.1f - 0.7f * q), 6); BwSpike(g, claw, tip[i] - (tip[i] - b.P(root[i], m)).normalized * 0.004f, (tip[i] - b.P(root[i], m)).normalized, b.D(0.5f, m) * -0.5f, 0.020f, 0.0032f); } }
                g.Horn(claw, b.P(0.46f, m, 0, 0), (b.N(0.46f, m) * 0.3f + b.D(0.46f, m)).normalized, b.N(0.46f, m) * 1.1f, 0.042f, 0.0070f, 0, 7); // the thumb
                if (g.Fine) for (int i = 0; i < 5; i++) { float t = 0.10f + 0.07f * i; g.Tube(olive, BwLine(g, 6, b.P(t, m, 0.008f, 0.008f), b.P(t + 0.03f, m, 0.011f, 0), b.P(t + 0.02f, m, 0.008f, -0.009f)), q => 0.0016f, 5); }
                // a face, crying out
                Vector3 h = V(0, m * 0.058f, 0.018f); var f = g.Clay(face, 0.0034f); f.Lumps.Add(Ball(h, V(0.0165f, 0.0215f, 0.0180f), 0, 0.01f)); f.Lumps.Add(Cone(h + V(0, -0.012f, 0.006f), h + V(0, -0.024f, 0.009f), 0.0110f, 0.0065f, 0, 0.010f)); f.Lumps.Add(Cut(Ball(h + V(0, -0.0125f, 0.0170f), V(0.0062f, 0.0115f, 0.0110f), 0), 0.003f)); foreach (float x in new[] { -1f, 1 }) { f.Lumps.Add(Cut(Ball(h + V(x * 0.0068f, 0.0060f, 0.0160f), V(0.0042f, 0.0056f, 0.0075f), 0, 0, Turn.Roll(x * 0.4f)), 0.003f)); BwDot(g, green, h + V(x * 0.0066f, 0.0055f, 0.0105f), 0.0026f); } BwDot(g, green, h + V(0, -0.0125f, 0.0085f), 0.0042f);
            });
            g.Eye(white, iris, black, lid, V(0, 0, 0.026f), Vector3.forward, 0.0140f, true); BwGrip(g, hide, cord, -1, 0.0124f, 0.036f); b.String(olive, 0.0018f, green); b.Knots(olive, 0.0056f);
            b.Arrow(arm, claw, g.Mat(Stuff.Wing, 0x6A1C54, 1), h => { g.Horn(claw, h - V(0, 0, 0.006f), Vector3.forward, V(0, 0.10f, 0), 0.080f, 0.0078f, 0, 7); foreach (float m in new[] { -1f, 1 }) g.Horn(claw, h, V(0, m * 0.8f, 0.6f).normalized, V(0, -m * 0.35f, 0.5f), 0.036f, 0.0050f, 0, 6); BwDot(g, green, h - V(0, 0, 0.010f), 0.0072f); }, 0.0040f, 0.095f, 0.024f, 2); b.Done();
        }

        /// <summary>A bolt of Xolotl's caught between two hammers: limbs that go the way lightning goes, a dog-god's golden mask with its orange beak, and sparks that run along the string.</summary>
        [Relic("Bow of the Lightning God")]
        private static void BwBolt(Forge g)
        {
            int blue = g.Mat(Stuff.Horn, 0x1E50B8, 1.1f), deep = g.Mat(Stuff.Horn, 0x14306A), edge = g.Mat(Stuff.Crystal, 0x2A8CF0, 0.95f, 0.10f), bolt = g.Mat(Stuff.Glow, 0xFFE85A, 1, 1.4f), gold = g.Mat(Stuff.Gold, 0xE0A838, 1.05f), beak = g.Mat(Stuff.Horn, 0xD8702A), hide = g.Mat(Stuff.Leather, 0x182448), cord = g.Mat(Stuff.Leather, 0x4878B8), plume = g.Mat(Stuff.Feather, 0x3C8CE8, 1.1f), plume2 = g.Mat(Stuff.Feather, 0xFFC83C, 1.1f);
            var b = new BwBow(g, new[] { 0.030f, 0.006f, 0.078f, 0.050f, 0.118f, 0.010f, 0.190f, 0.046f, 0.214f, -0.012f, 0.292f, 0.004f, 0.340f, -0.090f }, null, true) { Tie = 0.985f };
            b.Both(m =>
            {
                Vector3[] c = new Vector3[7]; for (int i = 0; i < 7; i++) c[i] = b.P(i / 6f, m); for (int i = 0; i < 6; i++) { Vector3 a = c[i], e = c[i + 1], d = (e - a).normalized; float w0 = 0.0200f - 0.0022f * i, w1 = i == 5 ? 0.001f : 0.0200f - 0.0022f * (i + 1); a -= d * w0 * 0.55f; e += d * w1 * 0.55f; var o = new[] { new Vector2(0, 1), new Vector2(0.75f, 0.35f), new Vector2(0.75f, -0.35f), new Vector2(0, -1), new Vector2(-0.75f, -0.35f), new Vector2(-0.75f, 0.35f) }; g.S.Loft(blue, new[] { a, Vector3.Lerp(a, e, 0.08f), Vector3.Lerp(a, e, 0.92f), e }, t => new Vector2(0.0130f - 0.0011f * i, Mathf.Lerp(w0, w1, t)) * (t < 0.05f || (t > 0.95f && i < 5) ? 0.72f : 1), o, Vector3.right, thing, true, 195, 0, 255, new[] { edge, blue, edge, edge, blue, edge });
                    foreach (float x in new[] { -1f, 1 }) g.S.Loft(bolt, new[] { a + d * 0.006f + V(x * (0.0100f - 0.0008f * i), 0, 0), e - d * 0.004f + V(x * (0.0094f - 0.0009f * i), 0, 0) }, t => new Vector2(0.0008f, 0.0022f * (i == 5 ? 1.05f - t : 1)), Statue.Square, Vector3.right, thing, true, 170); if (i > 0 && i < 5) { b.Band(gold, i / 6f, m, new Vector2(0.0142f - 0.0011f * i, 0.0205f - 0.0022f * i), 0.0040f, true); } }
                if (g.Fine) for (int k = 0; k < 4; k++) { float s = k * 1.7f + m; Vector3 a = c[k + 1], e = c[k + 2]; g.S.Loft(bolt, Curve(9, t => Vector3.Lerp(a, e, t) + V(0.014f * Sn(t * 23 + s) * Sn(t * 3.14f), 0.007f * Sn(t * 31 + s), 0.020f * Sn(t * 3.14f) + 0.009f * Sn(t * 19 + s))), t => Vector2.one * 0.0010f, Statue.Edge4, Vector3.right, thing, true); } // arcs that leap the corners
                for (int i = 0; i < (g.Fine ? 5 : 3); i++) { float a = 0.35f + 0.26f * i; var o = V(0.0f, m * 0.028f, 0.018f); var d = V(0, m * Cs(a), Sn(a) * 0.55f - 0.1f).normalized; g.Leaf(i % 2 == 0 ? plume : plume2, o + V(0.004f * (i - 2), 0, 0), d + V(0.10f * (i - 2), 0, 0), 0.060f - 0.005f * i); }
            });
            // the mask: brows, a beak that opens, eyes that see far
            var f = g.Clay(gold, 0.0038f); f.Lumps.Add(Ball(V(0, 0.004f, 0.022f), V(0.0185f, 0.0240f, 0.0160f), 0, 0.01f)); foreach (float x in new[] { -1f, 1 }) { f.Lumps.Add(Cone(V(x * 0.004f, 0.0115f, 0.040f), V(x * 0.0200f, 0.0200f, 0.026f), 0.0042f, 0.0030f, 0, 0.005f)); BwDot(g, bolt, V(x * 0.0095f, 0.0070f, 0.0365f), 0.0040f); g.Horn(gold, V(x * 0.013f, 0.022f, 0.018f), V(x * 0.55f, 0.85f, 0).normalized, V(0, 0, 0.4f), 0.032f, 0.0056f, 0, 6); } g.Horn(beak, V(0, 0.002f, 0.034f), V(0, -0.10f, 1).normalized, V(0, -0.55f, 0), 0.040f, 0.0100f, 0, 8); g.Horn(beak, V(0, -0.009f, 0.032f), V(0, -0.35f, 1).normalized, V(0, -0.15f, 0), 0.026f, 0.0072f, 0, 7);
            BwGrip(g, hide, cord, gold, 0.0125f, 0.038f); b.String(bolt, 0.0014f, gold); { var t0 = b.P(b.Tie, 1); if (g.Fine) foreach (float m in new[] { -1f, 1 }) { var tip = b.P(b.Tie, m); g.S.Loft(bolt, Curve(18, t => Vector3.Lerp(tip, b.Nock, t) + V(0.005f * Sn(t * 40), 0, 0.0055f * Sn(t * 53 + m)) * Sn(t * 3.14f)), t => Vector2.one * 0.0007f, Statue.Edge4, Vector3.right, t => (0, 1, t), true); } }
            b.Arrow(-1, bolt, -1, h => { g.S.Loft(edge, new[] { h - V(0, 0, 0.012f), h + V(0, 0, 0.012f), h + V(0, 0, 0.086f) }, t => new Vector2(0.0160f, 0.0052f) * (t < 0.1f ? 0.2f : t < 0.7f ? 1 : 0.01f), Statue.Edge4, Vector3.up, One(2), true, 190); }); b.OnArrow(n => { float to = b.Shaft - 0.080f; var z = new List<Vector3>(); for (int i = 0; i <= 10; i++) z.Add(n + V(0, i == 0 || i == 10 ? 0 : i % 2 == 0 ? 0.0052f : -0.0052f, to * i / 10)); g.S.Loft(bolt, z, t => new Vector2(0.0026f, 0.0032f), Statue.Edge4, Vector3.right, One(2), true, 180); foreach (float m in new[] { -1f, 1 }) { g.Leaf(plume, n + V(0, m * 0.004f, 0.078f), V(0, m * 0.42f, -1), 0.074f); g.Leaf(plume2, n + V(0, m * 0.003f, 0.100f), V(0.3f, m * 0.40f, -1), 0.050f); } }); b.Done();
        }
    }
}
