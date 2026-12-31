using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Heavy armours of sets, third part: Easter's, Oryxmas's, the fleet's and the cheater's.
    public static partial class Sculptor
    {
        /// <summary>A tower's top: a round of merlons.</summary>
        private static void HvMerlons(Forge g, int slot, Vector3 at, Vector3 up, float r, int n, float high, float thick) { var q = HvSmith.Face(up, V(0, 0, 1)); for (int i = 0; i < n; i++) { float a = (i + 0.5f) * Tau / n; var d = q * V(Sn(a), Cs(a), 0); var side = Vector3.Cross(up, d); float w = r * 3.1416f / n * 0.58f; g.Loft(slot, new[] { at + d * r, at + d * r + up * high }, t => new Vector2(thick, w), Statue.Square, d, true, 185); } }

        // ---- the Eggre Battle Armor

        /// <summary>For the warriors of the Eggre, who hatch in their armour and keep the shell: a wicker basket for a breastplate, a painted egg cracked in two for the shoulders, and the ears stay on. In the nest round the neck lie the ones who have not decided yet.</summary>
        [Armour("Eggre Battle Armor")] private static void HvEggreDress(Person p, Gear r) { HvDress(p, 0x8A4A30, 0x2FA84A); p.Legs = Read.Plain(0x3E5A30); }
        [Relic("Eggre Battle Armor", 0.55f)] private static void HvEggre(Forge g) => HvStand(g, HvEggreWork, 0.710f); [Plates("Eggre Battle Armor")] private static void HvEggreOn(Forge g, Person p) => HvWear(g, p, HvEggreWork, 14000);
        private static void HvEggreWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x844428); h.Base(7, Stuff.Chitin, 0x44C050); h.Base(1, Stuff.Scale, 0x4A7A34, 1, 0.24f); h.BareShoulders();
            int choc = g.Mat(Stuff.Chitin, 0x7A3A22), milk = g.Mat(Stuff.Chitin, 0xB8704A), green = g.Mat(Stuff.Chitin, 0x26B04A), lime = g.Mat(Stuff.Chitin, 0x7CE850), pink = g.Mat(Stuff.Leaf, 0xF088C0, 1, 0.1f), white = g.Mat(Stuff.Chitin, 0xF4EEDC), leaf = g.Mat(Stuff.Leaf, 0x22A03C), leaf2 = g.Mat(Stuff.Leaf, 0x6CDC48), cane = g.Mat(Stuff.Wood, 0xA8683C), cane2 = g.Mat(Stuff.Wood, 0x744024), straw = g.Mat(Stuff.Wood, 0xD0A858), inside = g.Mat(Stuff.Chitin, 0xE8DCC4), blue = g.Mat(Stuff.Chitin, 0x58B0E0), yellow = g.Mat(Stuff.Chitin, 0xF2D048), dark = g.Mat(Stuff.Leather, 0x24120C), glow = g.Mat(Stuff.Glow, 0xF8A0E0, 1, 0.7f);
            h.Trunk(() =>
            {
                // wicker: uprights, and canes that go in front of one and behind the next
                foreach (var f in new[] { h.Front, h.Back })
                {
                    f.Relief(dark, HvTrunk.Cut(point: 0.010f), 0.0008f, 0.002f, 0, 0, dark, P2(0, 0.7f), false, -0.004f, null, 9); int rows = h.Stand ? 17 : 13, posts = 11; float Edge(float y) => y > 0.812f ? 0.050f : y > 0.745f ? Mathf.Lerp(0.092f, 0.078f, (y - 0.745f) / 0.06f) : y > 0.725f ? Mathf.Lerp(0.130f, 0.092f, (y - 0.725f) / 0.02f) : 0.130f;
                    for (int j = 0; j < rows; j++) { float y = 0.612f + 0.196f * j / (rows - 1), w = Edge(y), inner = y > 0.795f ? 0.030f : 0; int q = j; if (inner > 0) { foreach (float s in HvSides) f.Curl(j % 2 == 0 ? cane : milk, t => P2(s * Mathf.Lerp(inner, w, t), y), 0.0062f, 0.0052f, 0.0014f, null, 6); continue; } int n = 44; var p = new Vector2[n + 1]; for (int i = 0; i <= n; i++) p[i] = P2(Mathf.Lerp(-w, w, i / (float)n), y); var line = new List<Vector3>(); foreach (var e in p) line.Add(f.P(e.x, e.y, 0.0030f + 0.0026f * Sn(e.x * 125 + q * 3.1416f))); g.Loft(j % 5 == 2 ? green : j % 2 == 0 ? cane : cane2, line, t => new Vector2(0.0062f, 0.0030f), Statue.Circle6, Vector3.up); }
                    for (int i = 0; i < posts; i++) { float x = (i - (posts - 1) / 2f) * 0.0251f; float top = Math.Abs(x) < 0.030f ? 0.786f : Math.Abs(x) < 0.080f ? 0.806f : Math.Abs(x) < 0.095f ? 0.750f : 0.724f; f.Line(cane2, new[] { P2(x, 0.606f), P2(x, top) }, 0.0036f, 0.0036f, 0.0014f, false, Statue.Circle6, null, false, 12); }
                    var rim = HvTrunk.Cut(point: 0.010f); f.Line(green, rim, 0.0052f, 0.0060f, 0.0010f, true, Statue.Circle6); 
                }
                // an egg for a buckle over the heart, with the flower of the sword
                h.Front.Relief(choc, ShShift(ShRound(30, 0.038f, 0.050f, a => 1 - 0.10f * Cs(a)), 0, 0.716f), 0.0130f, 0.010f, 0.002f, 0.0060f, dark); foreach (float y in new[] { 0.690f, 0.742f }) { var p = new List<Vector2>(); float w = 0.031f - (y > 0.72f ? 0.004f : 0.002f); for (int i = 0; i <= 8; i++) p.Add(P2(Mathf.Lerp(-w, w, i / 8f), y + 0.0055f * ((i & 1) * 2 - 1))); h.Front.Line(y > 0.72f ? lime : white, p, 0.0022f, 0.0014f, 0.0190f, false, Statue.Edge4, null, true, 0); }
                HvBloom(h, h.Front.P(0, 0.716f, 0.021f), h.Front.N(0, 0.716f), 0.020f, 5, new[] { pink, white }, glow, 2, 0.4f, 0.2f);
            });
            h.Bone(Chest, () =>
            {
                // the nest
                for (int i = 0; i < 46; i++) { float a = i * 2.399f, q = R01(i, 0.7549f), k = R01(i, 0.5698f); var line = Curve(g.N(7), t => { float w = a + 1.1f * t; float r = 0.058f + 0.018f * q; return V(Sn(w) * r * 1.05f, 0.820f + 0.026f * k + 0.010f * Sn(t * 3 + i), -0.012f + Cs(w) * r); }); g.Tube(i % 3 == 0 ? cane2 : i % 3 == 1 ? straw : leaf, line, t => 0.0026f * (1.1f - 0.4f * t), 5); }
                int[] eggs = { blue, pink, yellow, lime, white }; for (int i = 0; i < 5; i++) { float a = new[] { 0.95f, 2.25f, 3.20f, 4.15f, 5.35f }[i]; var o = V(Sn(a) * 0.073f, 0.853f, -0.014f + Cs(a) * 0.069f); g.S.Loft(eggs[i], Curve(g.N(9), t => o + V(0, 0.032f * (t - 0.5f), 0)), t => Vector2.one * 0.0126f * (float)Sure.Sqrt(Math.Max(0.002f, 1 - (2 * t - 1) * (2 * t - 1))) * (1.08f - 0.16f * t), Statue.Circle(14), Vector3.right, One(Chest), false, 150); g.Ring(i % 2 == 0 ? white : choc, o, Vector3.up, 0.0131f, 0.0012f); }
            });
            h.Shoulders(m =>
            {
                // half an egg, cracked along its middle, painted in rings
                var p = h.Pad(m, 0.0800f, 0.88f, 0.05f); p.Scale = V(1.04f, 1.10f, 1.06f); float Zig(float a, float n, float d) { float u = a * n / Tau; u -= (float)Math.Floor(u); return d * (Math.Abs(u - 0.5f) * 4 - 1); } float Crack(float a) => 0.108f + Zig(a + 0.2f * Sn(a * 3), 11, 0.0105f);
                float[] ring = { 0.000f, 0.022f, 0.036f, 0.058f, 0.072f, 0.094f }; int[] paint = m > 0 ? new[] { lime, white, choc, green, milk, choc } : new[] { white, green, milk, lime, choc, milk };
                for (int i = 0; i < 6; i++) { int k = i; float n0 = i == 2 || i == 3 ? 0.0040f : 0, n1 = i == 1 || i == 2 ? 0.0040f : 0; ShSkin(g, paint[i], g.N(44), g.N(i == 5 ? 3 : 2), (u, v) => { float a = u * Tau, r0 = ring[k] + Zig(a, 11, n0), r1 = k == 5 ? Crack(a) : ring[k + 1] + Zig(a, 11, n1), r = Mathf.Lerp(r0, r1, v); return p.P(Sn(a) * r, Cs(a) * r, 0.002f); }, q => q - p.C, true); }
                ShSkin(g, inside, g.N(44), 5, (u, v) => { float a = u * Tau, r = Mathf.Lerp(0.004f, Crack(a), v); return p.P(Sn(a) * r, Cs(a) * r, -0.0022f); }, q => p.C - q, true); ShSkin(g, inside, g.N(44), 1, (u, v) => { float a = u * Tau, r = Crack(a); return p.P(Sn(a) * r, Cs(a) * r, 0.002f - 0.0042f * v); }, q => Vector3.down, true);
                for (int i = 0; i < 11; i++) { float a = (i + 0.5f) * Tau / 11; p.Stud(i % 2 == 0 ? pink : yellow, Sn(a) * 0.066f, Cs(a) * 0.066f, 0.0042f, 0.0022f, 0.0022f); } HvCrack(p, dark, inside, 0.0010f, 0.040f, -0.096f, 0.030f, -0.074f, 0.038f, -0.056f, 0.026f, -0.040f);
                // the ears
                foreach (float s in HvSides) { var o = p.P(s * 0.020f, 0.018f, 0); var way = V(m * 0.30f, 1, s * 0.34f).normalized; h.Petal(leaf, o, way, V(m * 0.25f, 0, 1), 0.128f, 0.0260f, s * 0.10f, 0.30f, 0.75f, leaf2, 7, 9, 0.0016f); h.Petal(pink, o + way * 0.018f + V(0, 0, 0.0040f), way, V(m * 0.25f, 0, 1), 0.086f, 0.0120f, s * 0.10f, 0.30f, 0.75f, -1, 5, 8, 0); }
                for (int i = 0; i < 6; i++) { float a = 1.0f + i * 0.86f; h.Petal(i % 2 == 0 ? leaf : leaf2, p.P(Sn(a) * 0.012f, 0.020f + Cs(a) * 0.012f, 0.002f), (p.P(Sn(a) * 0.05f, 0.020f + Cs(a) * 0.05f, 0.016f) - p.P(Sn(a) * 0.012f, 0.020f + Cs(a) * 0.012f, 0.002f)).normalized, p.N(0, 0.02f), 0.034f, 0.0105f, -0.2f, 0.3f, 0.7f, -1); }
            });
            h.Skirt(() => { for (int k = 2; k >= 0; k--) for (int i = 0; i < 11; i++) { float a = (i + 0.5f * k) * Tau / 11, low = k == 0 ? 0.520f : k == 1 ? 0.480f : 0.446f; var o = h.On(a, 0.600f, 0.009f - 0.002f * k); var e = h.On(a, low, 0.026f); h.Petal(k == 1 ? leaf2 : leaf, o, (e - o).normalized, h.Out(a, 0.56f), (e - o).magnitude, 0.026f, 0.10f, -0.25f, 0.72f, k == 1 ? leaf : leaf2); } g.Loft(cane, Curve(g.N(60), t => h.On(t * Tau, 0.602f, 0.0150f) + V(0, 0.0022f * Sn(t * 150), 0)), t => Vector2.one * 0.0062f, Statue.Circle6, Vector3.up); });
            h.Arms(m => { var b = h.Bracer(m, 0.0390f, 0.0310f); b.Tube(choc, lime, 0.006f, b.Long * 0.92f, 0.002f); for (int k = 0; k < 2; k++) { var p = new List<Vector2>(); for (int i = 0; i <= 16; i++) p.Add(P2((i / 16f - 0.5f) * 0.20f, 0.050f + 0.044f * k + 0.006f * ((i & 1) * 2 - 1))); b.Line(k == 0 ? white : lime, p, 0.0022f, 0.0014f, 0.0022f, false, Statue.Edge4, null, true, 0); } });
            h.Shins(m => { var b = h.Greave(m); for (int k = 0; k < 2; k++) { var p = new List<Vector2>(); for (int i = 0; i <= 8; i++) p.Add(P2((i / 8f - 0.5f) * 0.09f, 0.070f + 0.060f * k + 0.007f * ((i & 1) * 2 - 1))); b.Line(k == 0 ? lime : white, p, 0.0024f, 0.0016f, 0.0058f, false, Statue.Edge4, null, true, 0); } });
        }
        private static float R01(int i, float k) { float t = (i + 1) * k; return t - (float)Math.Floor(t); }

        // ---- the Frost Citadel Armor

        /// <summary>A keep that walks. The bravest of the citadel took its towers with them when they went to challenge the Mad God, lights still in the windows, ice on the walls and last night's snow on the battlements.</summary>
        [Armour("Frost Citadel Armor")] private static void HvFrostDress(Person p, Gear r) { HvDress(p, 0x2E9CB4, 0xCFF4FA, 0x0E5E7E); p.Legs = Read.Plain(0x1E4A5C); }
        [Relic("Frost Citadel Armor", 0.55f)] private static void HvFrost(Forge g) => HvStand(g, HvFrostWork, 0.715f); [Plates("Frost Citadel Armor")] private static void HvFrostOn(Forge g, Person p) => HvWear(g, p, HvFrostWork, 14000);
        private static void HvFrostWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x1C86A4); h.Base(7, Stuff.Chitin, 0xC8F2FA); h.Base(1, Stuff.Scale, 0x1E5A72, 1, 0.22f); h.BareShoulders();
            int teal = g.Mat(Stuff.Chitin, 0x138CAC), deep = g.Mat(Stuff.Chitin, 0x0C5274), ice = g.Mat(Stuff.Chitin, 0x34D4E8, 1, 0.12f), pale = g.Mat(Stuff.Chitin, 0xA8F0F8, 1, 0.14f), snow = g.Mat(Stuff.Cloth, 0xF6FCFF, 1.1f), stone = g.Mat(Stuff.Stone, 0x7CC0D4), stone2 = g.Mat(Stuff.Stone, 0x4E92AC), light = g.Mat(Stuff.Glow, 0xFFD890, 1, 1.0f), glow = g.Mat(Stuff.Glow, 0x70F4FF, 1, 1.0f), iron = g.Mat(Stuff.Steel, 0x3C5868), dark = g.Mat(Stuff.Chitin, 0x06202E);
            void Icicles(Func<float, Vector3> line, int n, float len, float r) { for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n, l = len * (0.45f + 0.75f * R01(i, 0.7549f)); g.Loft(i % 3 == 0 ? pale : ice, new[] { line(t) + V(0, 0.003f, 0), line(t) - V(0, l * 0.4f, 0), line(t) - V(0, l, 0) }, q => Vector2.one * r * (q < 0.2f ? 1 : q < 0.7f ? 0.62f : 0.04f), Statue.Circle6, Vector3.right, true, 175); } }
            void Tower(Vector3 at, Vector3 up, float r, float high, int seed)
            {
                g.S.Loft(stone, new[] { at - up * high * 0.35f, at + up * high * 0.80f, at + up * high * 0.80f, at + up * high * 0.86f, at + up * high }, t => Vector2.one * r * (t < 0.3f ? 1.0f : t < 0.6f ? 1.22f : 1.22f), Statue.Circle(10), Vector3.right, One(g.Bone), true, 170); for (int k = 0; k < 3; k++) g.Ring(stone2, at + up * (high * (0.10f + 0.23f * k)), up, r * 1.015f, r * 0.045f); HvMerlons(g, stone, at + up * high * 0.985f, up, r * 1.08f, 6, r * 0.55f, r * 0.17f);
                var q = HvSmith.Face(up, V(0, 0, 1)); for (int i = 0; i < 3; i++) { float a = i * 2.1f + seed; var d = q * V(Sn(a), Cs(a), 0); var o = at + up * high * (0.34f + 0.12f * (i % 2)) + d * r * 0.985f; g.Plate(dark, o, d, up, new[] { P2(r * 0.17f, -r * 0.34f), P2(r * 0.17f, r * 0.16f), P2(0, r * 0.38f), P2(-r * 0.17f, r * 0.16f), P2(-r * 0.17f, -r * 0.34f) }, r * 0.05f); g.Plate(light, o + d * r * 0.04f, d, up, new[] { P2(r * 0.10f, -r * 0.27f), P2(r * 0.10f, r * 0.12f), P2(0, r * 0.26f), P2(-r * 0.10f, r * 0.12f), P2(-r * 0.10f, -r * 0.27f) }, r * 0.04f); }
                g.Loft(snow, Curve(g.N(4), t => at + up * (high * 0.96f + r * 0.36f * Sn(t * 1.57f))), t => Vector2.one * r * Math.Max(0.04f, 0.90f * Cs(t * 1.5f)), Statue.Circle(12), Vector3.right); Icicles(t => at + up * high * 0.80f + q * V(Sn(t * Tau), Cs(t * Tau), 0) * r * 1.18f, 7, r * 1.1f, r * 0.13f);
            }
            h.Trunk(() =>
            {
                h.Front.Plate(teal, pale, HvTrunk.Cut(point: 0.020f)); h.Back.Plate(teal, pale); var f = h.Front;
                // slabs of ice, split from one block
                foreach (float m in HvSides) foreach (var (o, s) in new[] { (new[] { 0.034f, 0.792f, 0.074f, 0.804f, 0.082f, 0.768f, 0.100f, 0.738f, 0.056f, 0.724f, 0.038f, 0.752f }, ice), (new[] { 0.058f, 0.720f, 0.126f, 0.722f, 0.124f, 0.690f, 0.094f, 0.668f, 0.050f, 0.688f }, pale), (new[] { 0.050f, 0.682f, 0.090f, 0.662f, 0.120f, 0.680f, 0.112f, 0.632f, 0.062f, 0.622f, 0.046f, 0.646f }, ice), (new[] { 0.044f, 0.640f, 0.060f, 0.616f, 0.040f, 0.600f, 0.012f, 0.598f, 0.012f, 0.612f }, pale) }) { var q = new Vector2[o.Length / 2]; for (int i = 0; i < q.Length; i++) q[i] = P2(o[2 * i] * m, o[2 * i + 1]); f.Relief(s, q, 0.0090f, 0.0080f, 0.0024f, 0.0010f, deep, null, true); }
                // the gate: an arch, a portcullis, light behind it
                var arch = ShEdge(26, true, 0, 0.752f, 0.018f, 0.742f, 0.030f, 0.716f, 0.032f, 0.690f, 0.032f, 0.622f, 0.032f, 0.622f, 0, 0.622f); f.Relief(dark, arch, 0.0012f, 0.001f, 0.0030f, 0, dark, P2(0, 0.690f), false, -0.002f, null, 5); f.Relief(glow, ShEdge(22, true, 0, 0.742f, 0.013f, 0.734f, 0.022f, 0.712f, 0.023f, 0.690f, 0.023f, 0.630f, 0.023f, 0.630f, 0, 0.630f), 0.0008f, 0.001f, 0.0046f, 0, dark, P2(0, 0.690f), false, -0.002f, null, 5); f.Line(stone, arch, 0.0062f, 0.0110f, 0.0024f, true, Statue.Square);
                foreach (float x in new[] { -0.018f, -0.006f, 0.006f, 0.018f }) f.Line(iron, new[] { P2(x, 0.740f - Math.Abs(x) * 0.6f), P2(x, 0.640f), P2(x, 0.630f) }, 0.0024f, 0.0030f, 0.0070f, false, Statue.Edge6, t => t > 0.9f ? 0.4f : 1); foreach (float y in new[] { 0.722f, 0.700f, 0.678f, 0.656f }) f.Line(iron, new[] { P2(-0.024f, y), P2(0.024f, y) }, 0.0022f, 0.0034f, 0.0070f, false, Statue.Edge6); for (int i = 0; i < 7; i++) { float a = -1.35f + 0.45f * i; var o = P2(Sn(a) * 0.033f, 0.712f + Cs(a) * 0.036f); f.Relief(stone2, ShShift(new[] { P2(-0.0050f, -0.0060f), P2(-0.0062f, 0.0070f), P2(0.0062f, 0.0070f), P2(0.0050f, -0.0060f) }, o.x, o.y, -a), 0.0140f, 0.001f, 0.002f, 0, stone2, null, true); }
                Icicles(t => f.P(-0.110f + 0.220f * t, 0.606f - 0.016f * (1 - Math.Abs(2 * t - 1)), 0.004f), 13, 0.036f, 0.0042f);
                // a collar of ice that grew upward
                for (int i = 0; i < 15; i++) { float a = 0.95f + i * (Tau - 1.9f) / 14; var d = V(Sn(a), 0, Cs(a)); float l = (0.034f + 0.026f * R01(i, 0.618f)) * (0.75f + 0.45f * Math.Max(0, -d.z)); h.Shard(i % 2 == 0 ? ice : pale, V(d.x * 0.061f, 0.816f, -0.012f + d.z * 0.058f), (d * 0.38f + Vector3.up).normalized, Vector3.Cross(Vector3.up, d), l, 0.0105f, 0.65f, 0.4f); }
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0780f, 0.88f, 0.12f); h.Lames(p, teal, pale, 3, -0.010f, -0.112f, t => 0.088f - 0.012f * t, 0, 0.0038f, 0, 0.3f, 0.0022f, x => 0.012f + 0.010f * Math.Abs(Sn(x * 6))); p.Relief(ice, new[] { P2(0.030f, 0.066f), P2(0.082f, 0.036f), P2(0.096f, -0.010f), P2(0.044f, -0.040f), P2(-0.006f, -0.034f), P2(-0.056f, -0.042f), P2(-0.096f, -0.006f), P2(-0.074f, 0.040f), P2(-0.022f, 0.066f) }, 0.0100f, 0.007f, 0.002f, 0.002f, deep, P2(0, 0.01f), true, -0.004f, null, 5);
                var up = V(m * 0.20f, 1, 0).normalized; Tower(p.P(0, 0.012f, 0.004f), up, 0.0290f, 0.074f, 1); Tower(p.P(0.058f, 0.004f, 0.002f), (up + V(m * 0.10f, 0, 0.14f)).normalized, 0.0185f, 0.046f, 2); Tower(p.P(-0.058f, 0.004f, 0.002f), (up + V(m * 0.10f, 0, -0.14f)).normalized, 0.0185f, 0.052f, 3);
                Icicles(t => p.P(0.080f * (2 * t - 1), -0.112f + 0.006f * Sn(t * 9), 0.006f), 9, 0.046f, 0.0050f); foreach (float x in new[] { 0.030f, -0.032f }) g.Loft(snow, Curve(g.N(4), t => p.P(x, 0.018f, 0.006f + 0.010f * Sn(t * 1.57f))), t => new Vector2(0.017f, 0.021f) * Math.Max(0.05f, Cs(t * 1.5f)), Statue.Circle(10), V(0, 0, 1));
            });
            h.Skirt(() => { for (int i = 0; i < 7; i++) { float a = (i + 0.5f) * Tau / 7 - 0.05f; h.Skin(i % 2 == 0 ? teal : deep, 6, 5, (u, v) => { float x = 2 * u - 1; return h.On(a + x * 0.42f, 0.596f - (0.100f - 0.020f * Math.Abs(x)) * v, 0.009f + 0.018f * v); }, V(0, 0.55f, 0), pale, 0.0028f, 0.0022f); if (!h.P.Cape || Cs(a) > -0.3f) h.Rock(ice, h.On(a, 0.556f, 0.022f), V(0.020f, 0.024f, 0.010f), i + 3, Turn.Yaw(a)); } Icicles(t => h.On(h.P.Cape ? (t - 0.5f) * 4.2f : t * Tau, 0.500f, 0.026f), 26, 0.050f, 0.0050f); });
            h.Arms(m => { var b = h.Bracer(m, 0.0395f, 0.0310f); b.Relief(ice, new[] { P2(0, 0.138f), P2(0.030f, 0.104f), P2(0.020f, 0.036f), P2(0, 0.010f), P2(-0.018f, 0.040f), P2(-0.030f, 0.108f) }, 0.0085f, 0.006f, 0.002f, 0.001f, deep, null, true); for (int i = 0; i < 3; i++) h.Shard(pale, b.P(0.004f * (i - 1), 0.084f + 0.022f * i, 0.004f), (b.N(0, 0.1f) + V(0, 0.9f, 0)).normalized, V(0, 0, 1), 0.036f - 0.004f * i, 0.0070f, 0.8f, 0.3f); });
            h.Shins(m => { var b = h.Greave(m); b.Relief(ice, new[] { P2(0, 0.186f), P2(0.026f, 0.150f), P2(0.018f, 0.060f), P2(0, 0.020f), P2(-0.016f, 0.066f), P2(-0.026f, 0.154f) }, 0.0085f, 0.006f, 0.0045f, 0.001f, deep, null, true); });
        }

        // ---- the Heavy Protective Matrix

        /// <summary>Standard issue in Commander Calbrik's fleet, made in one size for things with more arms than we have. White shells on a dark suit, a core that hums at the belt and saves up; the six-sided plates that float outside the shoulders are the shield, waiting.</summary>
        [Armour("Heavy Protective Matrix")] private static void HvMatrixDress(Person p, Gear r) { HvDress(p, 0x2C304A, 0x7FE8F4); p.Legs = Read.Plain(0x1C2034); }
        [Relic("Heavy Protective Matrix", 0.55f)] private static void HvMatrix(Forge g) => HvStand(g, HvMatrixWork, 0.715f); [Plates("Heavy Protective Matrix")] private static void HvMatrixOn(Forge g, Person p) => HvWear(g, p, HvMatrixWork, 13000);
        private static void HvMatrixWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x2A2E48); h.Base(7, Stuff.Chitin, 0x565C7C); h.Base(1, Stuff.Leather, 0x1A1D30); h.BareShoulders();
            int shell = g.Mat(Stuff.Chitin, 0xEEF3F8), shade = g.Mat(Stuff.Chitin, 0x98A4BC), suit = g.Mat(Stuff.Chitin, 0x23263E), slate = g.Mat(Stuff.Chitin, 0x4A5072), black = g.Mat(Stuff.Leather, 0x0A0B12), cyan = g.Mat(Stuff.Glow, 0x4CE4F8, 1, 0.8f), glass = g.Mat(Stuff.Crystal, 0x66E8FF, 1, 0.35f), core = g.Mat(Stuff.Glow, 0xD4FFFF, 1, 1.4f), steel = g.Mat(Stuff.Steel, 0x8C94A8);
            void Hex(Vector3 at, Vector3 n, float r, Vector3 up) { var q = HvSmith.Face(n, up); var o = new Vector2[6]; for (int i = 0; i < 6; i++) o[i] = P2(Sn(i * Tau / 6) * r, Cs(i * Tau / 6) * r); g.Plate(glass, at, n, q.Y, o, r * 0.045f, 0.94f); var ring = Curve(6, t => at + q * V(Sn(t * Tau) * r, Cs(t * Tau) * r, 0)); g.Loft(cyan, ring, t => Vector2.one * r * 0.065f, Statue.Edge4, n, true); }
            h.Trunk(() =>
            {
                var f = h.Front; f.Relief(suit, HvTrunk.Cut(), 0.0022f, 0.002f, 0, 0, suit, P2(0, 0.7f), false, -0.004f, null, 9); h.Back.Relief(suit, HvTrunk.Cut(), 0.0022f, 0.002f, 0, 0, suit, P2(0, 0.7f), false, -0.004f, null, 9);
                foreach (float m in HvSides)
                {
                    // two shells that close over the chest, one line of light between them
                    f.Relief(shell, ShEdge(36, false, m * 0.0065f, 0.778f, m * 0.0065f, 0.778f, m * 0.034f, 0.798f, m * 0.060f, 0.812f, m * 0.080f, 0.800f, m * 0.086f, 0.760f, m * 0.120f, 0.728f, m * 0.122f, 0.698f, m * 0.122f, 0.698f, m * 0.034f, 0.690f, m * 0.0065f, 0.712f, m * 0.0065f, 0.712f), 0.0085f, 0.0050f, 0.0020f, 0.0012f, shade, P2(m * 0.056f, 0.745f)); f.Line(shade, new[] { P2(m * 0.022f, 0.756f), P2(m * 0.050f, 0.768f), P2(m * 0.078f, 0.744f) }, 0.0011f, 0.0010f, 0.0150f, false, Statue.Edge4); f.Line(cyan, new[] { P2(m * 0.088f, 0.722f), P2(m * 0.058f, 0.710f), P2(m * 0.030f, 0.716f) }, 0.0016f, 0.0012f, 0.0156f, false, Statue.Edge4);
                    // flanks: three ribs of armour each
                    for (int i = 0; i < 3; i++) f.Relief(i == 1 ? shade : shell, ShEdge(18, false, m * (0.046f + 0.004f * i), 0.680f - 0.024f * i, m * (0.046f + 0.004f * i), 0.680f - 0.024f * i, m * 0.120f, 0.692f - 0.026f * i, m * 0.120f, 0.692f - 0.026f * i, m * 0.116f, 0.672f - 0.024f * i, m * 0.116f, 0.672f - 0.024f * i, m * (0.052f + 0.004f * i), 0.662f - 0.024f * i, m * (0.052f + 0.004f * i), 0.662f - 0.024f * i), 0.0070f, 0.003f, 0.002f, 0.001f, shade);
                    h.Back.Relief(shell, ShEdge(26, false, m * 0.030f, 0.790f, m * 0.030f, 0.790f, m * 0.076f, 0.800f, m * 0.084f, 0.750f, m * 0.110f, 0.720f, m * 0.096f, 0.660f, m * 0.040f, 0.640f, m * 0.040f, 0.640f), 0.0070f, 0.005f, 0.002f, 0.003f, shade, P2(m * 0.065f, 0.725f));
                }
                f.Line(cyan, new[] { P2(0, 0.776f), P2(0, 0.716f) }, 0.0020f, 0.0060f, 0.0020f, false, Statue.Edge4); for (int i = 0; i < 4; i++) f.Relief(black, ShShift(ShEdge(16, false, -0.034f, 0.008f, -0.034f, 0.008f, 0.034f, 0.008f, 0.034f, 0.008f, 0.030f, -0.008f, 0.030f, -0.008f, -0.030f, -0.008f, -0.030f, -0.008f), 0, 0.624f + 0.0175f * i, 0, 0.80f + 0.06f * i), 0.0050f, 0.002f, 0.002f, 0.001f, slate);
                // the core
                { var at = f.P(0, 0.690f, 0.004f); var n = f.N(0, 0.690f); h.Turned(shade, at, n, 20, false, 0, 0.0270f, 0.008f, 0.0265f, 0.012f, 0.0230f, 0.0125f, 0.0185f); g.Loft(core, Curve(g.N(4), t => at + n * (0.010f + 0.008f * Sn(t * 1.57f))), t => Vector2.one * 0.0165f * Math.Max(0.05f, Cs(t * 1.5f)), Statue.Circle(16), Vector3.up); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var d = V(Sn(a), Cs(a), 0); g.Tube(steel, at + n * 0.010f + d * 0.0250f, at + n * 0.0195f + d * 0.0070f, 0.0022f, 0.0012f, 5); } }
                // the machine on the back: a case, two fins, a round fan
                { var c = g.Clay(shell, 0.0090f); var o = h.Back.P(0, 0.735f, 0.022f); c.Lumps.Add(Box(o, V(0.044f, 0.058f, 0.022f), 0.014f, Chest, 0.01f, null, -0.12f)); c.Lumps.Add(Cut(Ball(o + V(0, 0.012f, -0.026f), V(0.026f, 0.026f, 0.014f), Chest), 0.003f)); c.Shown = true; g.Ring(slate, o + V(0, 0.012f, -0.021f), Vector3.back, 0.0265f, 0.0030f); g.Ball(core, o + V(0, 0.012f, -0.014f), 0.0100f); for (int i = 0; i < 5; i++) { float a = i * Tau / 5; g.Tube(steel, o + V(Sn(a) * 0.010f, 0.012f + Cs(a) * 0.010f, -0.020f), o + V(Sn(a + 0.5f) * 0.024f, 0.012f + Cs(a + 0.5f) * 0.024f, -0.018f), 0.0022f, 0.0036f, 5); } foreach (float m in HvSides) { var a = o + V(m * 0.030f, 0.040f, -0.006f); var way = V(m * 0.55f, 0.95f, -0.42f).normalized; g.Loft(shell, new[] { a, a + way * 0.050f, a + way * 0.105f, a + way * 0.128f }, t => new Vector2(0.0048f, 0.0170f) * (t < 0.6f ? 1 : t < 0.9f ? 0.72f : 0.30f), Statue.Edge6, V(1, 0, 0), true, 190); g.Tube(cyan, new[] { a + way * 0.020f + V(0, -0.004f, -0.0140f), a + way * 0.070f + V(0, -0.004f, -0.0135f), a + way * 0.112f + V(0, -0.003f, -0.0095f) }, t => 0.0020f, 5); g.Tube(black, Curve(g.N(12), t => Vector3.Lerp(o + V(m * 0.034f, -0.036f, 0), h.Back.P(-m * -0.095f, 0.650f, 0.006f), t) + V(m * 0.018f * Sn(t * 3.1f), 0, -0.012f * Sn(t * 3.1f))), t => 0.0050f * (1 + 0.10f * Sn(t * 60)), 7); } for (int i = 0; i < 3; i++) h.Rivet(cyan, o + V(-0.012f + 0.012f * i, -0.036f, -0.022f), Vector3.back, 0.0028f); }
                h.Collar(shell, cyan, 0.826f, 0.866f, 0.062f, 0.074f, 0.60f, 5.68f, u => 0.55f + 0.45f * Sn(u * 3.14f), 0.0050f, 0.006f, 36, suit, 0.005f);
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0800f, 0.86f, 0.06f); p.Scale = V(1, 0.96f, 1.02f); h.Lames(p, suit, slate, 2, -0.050f, -0.122f, t => 0.082f - 0.010f * t, -0.004f, 0.0030f, 0, 0.3f, 0.0018f);
                p.Relief(shell, ShEdge(44, false, 0.026f, 0.066f, 0.074f, 0.046f, 0.098f, 0.002f, 0.086f, -0.044f, 0.040f, -0.066f, -0.040f, -0.066f, -0.086f, -0.044f, -0.098f, 0.002f, -0.074f, 0.046f, -0.026f, 0.066f), 0.0085f, 0.0060f, 0.0020f, 0.0060f, shade, P2(0, 0), false, -0.004f, null, 7); p.Line(shade, ShEdge(36, false, 0.020f, 0.048f, 0.060f, 0.030f, 0.074f, 0, 0.062f, -0.034f, 0.030f, -0.048f, -0.030f, -0.048f, -0.062f, -0.034f, -0.074f, 0, -0.060f, 0.030f, -0.020f, 0.048f), 0.0012f, 0.0012f, 0.0128f, true, Statue.Edge4);
                // the emitter
                var at = p.P(0, -0.004f, 0.014f); var n = p.N(0, -0.004f); h.Turned(slate, at, n, 18, false, 0, 0.0290f, 0.006f, 0.0280f, 0.0075f, 0.0210f, 0.004f, 0.0200f); g.Ring(cyan, at + n * 0.0060f, n, 0.0245f, 0.0022f); g.Ball(core, at + n * 0.004f, 0.0110f); foreach (float s in HvSides) p.Line(cyan, new[] { P2(s * 0.036f, -0.004f), P2(s * 0.080f, -0.010f) }, 0.0026f, 0.0014f, 0.0136f, false, Statue.Edge4);
                // the shield, asleep: six-sided plates in the air
                var up = V(-m * Sn(0.5f), Cs(0.5f), 0); float R0 = 0.118f; for (int i = 0; i < 5; i++) { float a = new[] { -0.02f, 0.62f, -0.62f, 0.32f, -0.34f }[i], b = i < 3 ? 0.42f : -0.06f; var d = V(m * Cs(a) * Cs(b), Sn(b), Sn(a) * Cs(b)); Hex(p.C + V(m * 0.006f, 0.006f, 0) + d * R0, d, 0.0310f - 0.003f * (i / 3), Vector3.up); }
            });
            h.Skirt(() =>
            {
                g.Loft(slate, Curve(g.N(44), t => h.On(t * Tau, 0.598f, 0.011f)), t => new Vector2(0.0130f, 0.0056f), Statue.Edge6, Vector3.up, true); foreach (float a in new[] { 0.62f, -0.62f, 1.85f, -1.85f, 3.1416f }) { bool side = Math.Abs(a) > 1 && Math.Abs(a) < 2.5f; h.Skin(shell, 9, 8, (u, v) => { float x = 2 * u - 1; return h.On(a + x * 0.46f * (1 - 0.30f * v * v), 0.590f - (side ? 0.118f : 0.100f) * v * (1 - 0.14f * x * x), 0.012f + 0.016f * v + 0.006f * (1 - x * x)); }, V(0, 0.55f, 0), shade, 0.0036f, 0.0024f, false, null, false, suit); var o = h.On(a, 0.520f, 0.030f); g.Tube(cyan, h.On(a - 0.16f, 0.522f, 0.0300f), h.On(a + 0.16f, 0.522f, 0.0300f), 0.0024f, 0.0024f, 5); }
                h.Skin(shell, 5, 6, (u, v) => h.On((2 * u - 1) * 0.20f * (1 - 0.4f * v), 0.590f - 0.080f * v, 0.014f + 0.014f * v), V(0, 0.55f, 0), shade, 0.0036f, 0.0022f);
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0400f, 0.0330f); b.Relief(shell, ShEdge(26, true, 0, 0.138f, 0.028f, 0.130f, 0.036f, 0.090f, 0.028f, 0.030f, 0, 0.014f), 0.0080f, 0.005f, 0.002f, 0.002f, shade); b.Line(cyan, new[] { P2(0, 0.118f), P2(0, 0.040f) }, 0.0026f, 0.0016f, 0.0116f, false, Statue.Edge4); });
            h.Shins(m => { var b = h.Greave(m); b.Relief(shell, ShEdge(26, true, 0, 0.184f, 0.026f, 0.172f, 0.030f, 0.110f, 0.018f, 0.030f, 0, 0.016f), 0.0080f, 0.005f, 0.0040f, 0.002f, shade); b.Line(cyan, new[] { P2(0, 0.150f), P2(0, 0.060f) }, 0.0026f, 0.0016f, 0.0140f, false, Statue.Edge4); });
            h.Thighs(m => { var b = h.Cuisse(m); b.Relief(shell, ShEdge(24, true, 0, 0.116f, 0.034f, 0.108f, 0.040f, 0.060f, 0.026f, 0.014f, 0, 0.008f), 0.0070f, 0.005f, 0.002f, 0.002f, shade); });
        }

        // ---- the Cheater Heavy Armor

        /// <summary>It was going to be a dragon's armour. Then somebody looked at the logs. Prison stripes in plate, dice on the shoulders that only ever show six, aces in the belt and up the sleeve, an iron ball, and on the back in big letters what happened to everybody who wore it.</summary>
        [Armour("Cheater Heavy Armor")] private static void HvCheatDress(Person p, Gear r) { HvDress(p, 0x8E8E90, 0x2A2A2C); p.Legs = Read.Plain(0x3A3A3C); }
        [Relic("Cheater Heavy Armor", 0.55f)] private static void HvCheat(Forge g) => HvStand(g, HvCheatWork, 0.715f); [Plates("Cheater Heavy Armor")] private static void HvCheatOn(Forge g, Person p) => HvWear(g, p, HvCheatWork, 13000);
        private static void HvCheatWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x8A8A8E); h.Base(7, Stuff.Chitin, 0x2E2E32); h.Base(1, Stuff.Scale, 0x3A3A3E, 1, 0.24f); h.BareShoulders();
            int white = g.Mat(Stuff.Chitin, 0xE6E6E4), black = g.Mat(Stuff.Chitin, 0x2A2A2D), grey = g.Mat(Stuff.Chitin, 0x7C7C80), ivory = g.Mat(Stuff.Chitin, 0xF6F4EC), pip = g.Mat(Stuff.Chitin, 0x101012), iron = g.Mat(Stuff.Steel, 0x4C4E54), paper = g.Mat(Stuff.Cloth, 0xF8F4E8), red = g.Mat(Stuff.Chitin, 0xD01C20), wood = g.Mat(Stuff.Wood, 0xB08A58), tape = g.Mat(Stuff.Cloth, 0xB8BCC4), rope = g.Mat(Stuff.Cloth, 0xC8B890);
            void Card(Vector3 at, Turn q, float k, int suit, bool back = false) => h.In(at, q, k, () => { var o = ShEdge(24, false, -0.46f, -0.70f, 0.46f, -0.70f, 0.50f, -0.66f, 0.50f, 0.66f, 0.46f, 0.70f, -0.46f, 0.70f, -0.50f, 0.66f, -0.50f, -0.66f); g.Plate(paper, Vector3.zero, Vector3.forward, Vector3.up, o, 0.014f, 1, false); if (back) return; int c = suit % 2 == 0 ? red : pip; var s = V(0, 0, 0.018f); foreach (float y in HvSides) { var e = s + V(y * 0.33f, y * 0.50f, 0); g.Plate(c, e, Vector3.forward, Vector3.up, new[] { P2(0.07f, -0.10f), P2(0, 0.12f), P2(-0.07f, -0.10f) }, 0.006f); } if (suit % 2 == 0) { foreach (float m in HvSides) g.Loft(c, new[] { s, s + V(0, 0, 0.012f) }, t => Vector2.one * 1f, ShShift(ShRound(12, 0.14f), m * 0.10f, 0.09f), Vector3.right, false); g.Plate(c, s + V(0, -0.02f, 0.004f), Vector3.forward, Vector3.up, new[] { P2(0.225f, 0.06f), P2(0, 0.10f), P2(-0.225f, 0.06f), P2(0, -0.26f) }, 0.006f); } else { foreach (float m in HvSides) g.Loft(c, new[] { s, s + V(0, 0, 0.012f) }, t => Vector2.one * 1f, ShShift(ShRound(12, 0.13f), m * 0.10f, -0.05f), Vector3.right, false); g.Plate(c, s + V(0, 0.02f, 0.004f), Vector3.forward, Vector3.up, new[] { P2(0.215f, -0.06f), P2(0, 0.28f), P2(-0.215f, -0.06f), P2(0, -0.10f) }, 0.006f); g.Plate(c, s + V(0, -0.20f, 0.004f), Vector3.forward, Vector3.up, new[] { P2(0.08f, -0.08f), P2(0, 0.14f), P2(-0.08f, -0.08f) }, 0.006f); } });
            h.Trunk(() =>
            {
                // stripes: hoops of plate, white over black
                foreach (var f in new[] { h.Front, h.Back })
                {
                    f.Relief(black, HvTrunk.Cut(), 0.0020f, 0.002f, 0, 0, black, P2(0, 0.7f), false, -0.004f, null, 9);
                    for (int i = 0; i < 8; i++) { float y = 0.608f + 0.0262f * i, y1 = y + 0.0145f; float W0(float q) => q > 0.800f ? 0.078f : q > 0.745f ? Mathf.Lerp(0.094f, 0.080f, (q - 0.745f) / 0.055f) : q > 0.724f ? Mathf.Lerp(0.134f, 0.094f, (q - 0.724f) / 0.021f) : 0.134f; if (i == 7) { foreach (float m in HvSides) f.Relief(white, new[] { P2(m * 0.034f, y), P2(m * W0(y), y), P2(m * W0(y1), y1), P2(m * 0.044f, y1) }, 0.0062f, 0.0022f, 0.0010f, 0, grey); continue; } int n = 12; var o = new Vector2[n * 2 + 2]; for (int k = 0; k <= n; k++) { float t = k / (float)n; o[k] = P2(Mathf.Lerp(-W0(y), W0(y), t), y); o[n * 2 + 1 - k] = P2(Mathf.Lerp(-W0(y1), W0(y1), t), y1); } ShSkin(g, white, n * 2, 3, (u, v) => { float q = Mathf.Lerp(y, y1, v), x = Mathf.Lerp(-W0(q), W0(q), u); return f.P(x, q, 0.0020f + 0.0046f * (float)Sure.Sqrt(Sn(v * 3.1416f) + 0.02f)); }, e => V(e.x, 0, e.z), false, (u, v) => 0.7f + 0.3f * Sn(v * 3.1f)); }
                }
                // on the front the tier it was, struck out; on the back the rest of the story
                var b = h.Front; var plaque = HvFine(0.050f, 0.758f, -0.054f, 0.764f, -0.056f, 0.716f, 0.048f, 0.710f); b.Relief(wood, plaque, 0.0105f, 0.0020f, 0.0020f, 0, wood, null, true); b.Rune(pip, "0,2 1.2,2;0.6,2 0.6,0", -0.036f, 0.724f, 0.0135f, 0.0030f, 0.0135f, -0.05f); b.Rune(pip, "0,1.5 0.5,2 0.5,0", -0.006f, 0.723f, 0.0135f, 0.0030f, 0.0135f, -0.05f); b.Rune(pip, "0.8,0 0.8,2 0,0.7 1.1,0.7", 0.014f, 0.722f, 0.0135f, 0.0030f, 0.0135f, -0.05f); b.Line(red, new[] { P2(-0.050f, 0.722f), P2(0, 0.740f), P2(0.046f, 0.754f) }, 0.0026f, 0.0030f, 0.0132f, false, ShBar); foreach (var q in new[] { P2(0.044f, 0.752f), P2(-0.049f, 0.758f), P2(-0.050f, 0.722f), P2(0.042f, 0.716f) }) b.Stud(iron, q.x, q.y, 0.0032f, 0.0020f, 0.0126f); foreach (float m in HvSides) b.Line(rope, new[] { P2(m * 0.046f, 0.758f), P2(m * 0.058f, 0.812f) }, 0.0024f, 0.0110f, 0.0010f, false, Statue.Circle6);
                var k0 = h.Back; k0.Relief(white, HvFine(0.088f, 0.754f, -0.088f, 0.754f, -0.088f, 0.706f, 0.088f, 0.706f), 0.0105f, 0.002f, 0.001f, 0, grey, null, true); string[] ban = { "0,0 0,2 0.8,1.6 0,1 0.9,0.5 0,0", "0,0 0.5,2 1,0;0.2,0.8 0.8,0.8", "0,0 0,2 1,0 1,2", "0,0 0,2 1,0 1,2", "1,2 0,2 0,0 1,0;0,1 0.8,1", "0,0 0,2 0.9,1.4 0.9,0.6 0,0" }; for (int i = 0; i < 6; i++) k0.Rune(red, ban[i], -0.077f + 0.0262f * i, 0.716f, 0.0135f, 0.0030f, 0.0130f);
                // tape: it was not even his size
                b.Relief(tape, HvFine(-0.124f, 0.690f, -0.052f, 0.672f, -0.050f, 0.656f, -0.124f, 0.672f), 0.0080f, 0.001f, 0.001f, 0, tape, null, true); b.Relief(tape, new[] { P2(-0.104f, 0.700f), P2(-0.090f, 0.700f), P2(-0.074f, 0.648f), P2(-0.090f, 0.646f) }, 0.0088f, 0.001f, 0.001f, 0, tape, null, true);
                h.Collar(iron, black, 0.826f, 0.858f, 0.060f, 0.064f, 0, 6.2832f, null, 0.004f); g.Ring(iron, V(0, 0.836f, 0.062f), V(1, 0, 0.1f).normalized, 0.0110f, 0.0026f);
            });
            h.Shoulders(m =>
            {
                // the dice: loaded, and not even subtly
                var p = h.Pad(m, 0.0740f, 0.84f, 0.12f); h.Lames(p, black, white, 3, -0.030f, -0.112f, t => 0.078f - 0.012f * t, 0, 0.0034f, 0, 0.3f, 0.0022f); const float e = 0.0430f; var at = p.C + V(m * 0.036f, 0.056f, 0); var q = Turn.Yaw(m * 0.42f) * Turn.Roll(-m * 0.36f) * Turn.Nod(0.10f);
                var c = g.Clay(ivory, 0.0062f); c.Lumps.Add(Box(at, Vector3.one * e, 0.0105f, m > 0 ? RArm : LArm, 0.01f, q)); c.Shown = true; foreach (var (n, u) in new[] { (q.X, q.Y), (-q.X, q.Y), (q.Z, q.Y), (-q.Z, q.Y), (q.Y, q.Z) }) { var s = Vector3.Cross(n, u); for (int i = 0; i < 6; i++) { var o = at + n * (e * 1.002f) + s * (e * 0.46f * (i % 2 * 2 - 1)) + u * (e * 0.56f * (i / 2 - 1)); g.Loft(pip, new[] { o - n * 0.001f, o + n * 0.0009f }, t => Vector2.one * e * 0.155f, Statue.Circle(12), u, false); } }
                foreach (float s in HvSides) g.Loft(iron, Curve(g.N(16), t => { float a = Mathf.Lerp(-0.3f, 3.44f, t); return at + q * V(Cs(a) * e * 1.10f, Sn(a) * e * 1.10f - e * 0.10f, 0) * 1; }), t => new Vector2(0.0014f, 0.0044f), Statue.Edge6, q * Vector3.right); 
                if (m > 0) foreach (float s in HvSides) Card(p.P(0.062f + 0.006f * s, -0.034f, 0.010f), HvSmith.Face(p.N(0.07f, -0.02f) + V(0, 0, 0.4f), V(0.2f + 0.3f * s, 1, 0)), 0.040f, s > 0 ? 0 : 1);
            });
            h.Skirt(() =>
            {
                for (int i = 0; i < 6; i++) { float y = 0.592f - 0.019f * i; int s = i % 2 == 0 ? white : black; h.Skin(s, 40, 3, (u, v) => h.On(u * Tau, y - 0.0215f * v, 0.006f + 0.0035f * i + 0.0040f * v), V(0, 0.55f, 0), -1, 0.0022f, 0, true, (u, v) => 0.7f + 0.3f * v); }
                g.Loft(rope, Curve(g.N(80), t => h.On(t * Tau, 0.598f, 0.0130f)), t => Vector2.one * 0.0060f * (1 + 0.12f * Sn(t * 230)), Statue.Circle6, Vector3.up);
                // a hand of aces in the belt
                for (int i = 0; i < 4; i++) { float a = 0.52f + 0.05f * i, w = -0.42f + 0.28f * i; Card(h.On(a + 0.10f * Sn(w), 0.606f, 0.020f + 0.0022f * i) + V(Sn(-w) * -0.020f, 0.012f * Cs(w), 0), HvSmith.Face(h.Out(a, 0.6f), V(Sn(w), Cs(w), 0)), 0.044f, i); }
                // the ball
                var o = h.On(-1.35f, 0.590f, 0.020f); var ball = h.On(-1.35f, 0.478f, 0.046f); h.Links(iron, o, ball + V(0, 0.026f, 0), 0, 0.0095f); g.Ball(iron, ball, 0.0270f); g.Ring(iron, ball + V(0, 0.028f, 0), V(1, 0, 0), 0.0070f, 0.0022f);
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0385f, 0.0305f); for (int i = 0; i < 5; i++) b.Tube(i % 2 == 0 ? white : black, -1, b.Long * (0.06f + 0.18f * i), b.Long * (0.22f + 0.18f * i), 0.003f - 0.001f * (i % 2)); if (m < 0) Card(b.P(0.020f, 0.012f, 0.006f), HvSmith.Face(b.N(0.02f, 0), V(0.4f, -1, 0)), 0.040f, 0); });
            h.Shins(m => { var b = h.Greave(m); for (int i = 0; i < 3; i++) b.Tube(i % 2 == 0 ? white : black, -1, b.Long * (0.12f + 0.26f * i), b.Long * (0.36f + 0.26f * i), 0.0065f - 0.001f * (i % 2)); if (m < 0) g.Ring(iron, b.P(0, 0.010f, 0.012f), Vector3.up, 0.0040f, 0.003f); });
        }
    }
}
