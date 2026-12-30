using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Heavy armours that were alive, are alive, or could be eaten.
    public static partial class Sculptor
    {
        /// <summary>A stick of rock candy: two colours twisted round each other along a line.</summary>
        private static void HvCane(HvSmith h, int white, int red, IList<Vector3> line, float r, float turns, bool ring = false) { int n = h.Stand ? 12 : 8; var side = new int[n]; for (int i = 0; i < n; i++) side[i] = i * 4 / n % 2 == 0 ? white : red; h.S.Loft(white, line, t => Vector2.one * r * (ring ? 1 : t < 0.02f || t > 0.98f ? 0.7f : 1), Statue.Circle(n), Vector3.up, One(h.G.Bone), true, 150, turns * Tau, 255, side); }

        // ---- the Candy-Coated Armor

        /// <summary>From the candy forest, where trolls desire things and creampuffs are spoiled. Hard mint drops for the shoulders, canes for the rims, icing that was still warm. It is the strongest armour there is, and by evening one sticks to one's shield.</summary>
        [Armour("Candy-Coated Armor")] private static void HvCandyDress(Person p, Gear r) { HvDress(p, 0xD8F0EE, 0xE8303C); p.Legs = Read.Plain(0xB04858); }
        [Relic("Candy-Coated Armor", 0.55f)] private static void HvCandy(Forge g) => HvStand(g, HvCandyWork, 0.710f); [Plates("Candy-Coated Armor")] private static void HvCandyOn(Forge g, Person p) => HvWear(g, p, HvCandyWork, 15000);
        private static void HvCandyWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Slime, 0xC8EEEA); h.Base(7, Stuff.Slime, 0xE8283A); h.Base(1, Stuff.Scale, 0xD86070, 1, 0.24f); h.BareShoulders();
            int mint = g.Mat(Stuff.Slime, 0xBCEEE6), white = g.Mat(Stuff.Slime, 0xFBF6F2), red = g.Mat(Stuff.Slime, 0xE01428), rose = g.Mat(Stuff.Slime, 0xF86A78), icing = g.Mat(Stuff.Slime, 0xFFF4F6), choc = g.Mat(Stuff.Chitin, 0x5A2A1C), wafer = g.Mat(Stuff.Wood, 0xD89A50), stick = g.Mat(Stuff.Wood, 0xF0E4CC), gold = g.Mat(Stuff.Slime, 0xFFC838); int[] drops = { g.Mat(Stuff.Slime, 0x58D070), g.Mat(Stuff.Slime, 0xFFB020), g.Mat(Stuff.Slime, 0xF040A0), g.Mat(Stuff.Slime, 0x48A8F0), red };
            void Mint(Vector3 at, Vector3 n, float r, float thick, float swirl, int arms = 7)
            {
                var q = HvSmith.Face(n, Vector3.up); for (int side = 0; side < 2; side++) { float s = side == 0 ? 1 : -1; for (int i = 0; i < arms * 2; i++) { int k = i; ShSkin(g, i % 2 == 0 ? white : red, 3, h.Stand ? 9 : 6, (u, v) => { float a = (k + u) * Tau / (arms * 2) + swirl * v, d = r * (0.02f + 0.98f * v); return at + q * V(Sn(a) * d, Cs(a) * d, s * thick * (float)Math.Pow(Math.Max(0, 1 - v * v * v * v), 0.6f)); }, p => n * s, false, null, 150); } }
            }
            void Drop(ShSurf f, float x, float y, float r, int slot, float lift = 0.003f) { ShDome(g, slot, f.P(x, y, lift), f.N(x, y), r, r * 1.05f, 12, false, 5); if (h.Stand) for (int i = 0; i < 9; i++) { float a = i * 2.4f, k = 0.35f + 0.55f * i / 9; var q = f.P(x + r * k * Cs(a), y + r * k * Sn(a), lift + r * 1.05f * (float)Math.Sqrt(1 - k * k)); ShBead(g, white, q, 0.0011f); } }
            h.Trunk(() =>
            {
                h.Front.Plate(mint, -1); h.Back.Plate(mint, -1); var f = h.Front;
                // panes of red boiled sugar, poured in between leads of white
                foreach (float m in HvSides) { for (int i = 0; i < 6; i++) { float y = 0.742f - 0.030f * i, w = i == 0 ? 0.074f : i == 1 ? 0.116f : 0.122f, rise = i == 0 ? 0.052f : i == 1 ? 0.034f : 0.036f; f.Line(i % 2 == 0 ? red : rose, new[] { P2(m * 0.012f, y), P2(m * Mathf.Lerp(0.012f, w, 0.5f), y + rise * 0.52f), P2(m * w, y + rise) }, 0.0072f, 0.0052f, 0.0022f, false, Statue.Circle6, null, false, 14); } for (int i = 0; i < 6; i++) { float y = 0.742f - 0.030f * i, w = i == 0 ? 0.074f : i == 1 ? 0.112f : 0.120f; h.Back.Line(i % 2 == 0 ? red : rose, new[] { P2(0, y), P2(m * w * 0.5f, y + 0.020f), P2(m * w, y + 0.038f) }, 0.0072f, 0.0048f, 0.0022f, false, Statue.Circle6, null, false, 12); } }
                for (int i = 0; i < 5; i++) Drop(f, 0, 0.752f - 0.032f * i, 0.0110f, drops[i]);
                foreach (var s in new[] { h.Front, h.Back }) { var rim = HvTrunk.Cut(80); var l = new List<Vector3>(); for (int i = 0; i <= rim.Length; i++) { var q = rim[i % rim.Length]; l.Add(s.P(q.x, q.y, 0.0035f)); } HvCane(h, white, red, l, 0.0062f, 26, true); }
                // icing runs from the collar
                foreach (var s in new[] { h.Front, h.Back }) for (int i = 0; i < 7; i++) { float x = (i - 3) * 0.0195f, l = 0.022f + 0.022f * R01(i + (s == h.Front ? 0 : 4), 0.7549f), y0 = 0.804f + 0.010f * Bell(Math.Abs(x), 0.05f, 0.02f); s.Relief(icing, ShShift(ShEdge(18, true, 0, 0.010f, 0.0105f, 0.010f, 0.0090f, -l * 0.3f, 0.0066f, -l * 0.7f, 0.0080f, -l * 0.95f, 0, -l * 1.15f), x, y0), 0.0060f, 0.005f, 0.0020f, 0.003f, icing, P2(x, y0 - l * 0.4f)); }
            });
            h.Bone(Chest, () =>
            {
                var c = g.Clay(icing, 0.0085f); for (int i = 0; i < 12; i++) { float a = i * Tau / 12; c.Lumps.Add(Ball(V(Sn(a) * 0.064f, 0.834f + 0.004f * Sn(i * 2.3f), -0.012f + Cs(a) * 0.060f), V(0.0185f, 0.0135f, 0.0170f), Chest, 0.010f)); } c.Shown = true; if (g.Fine) for (int i = 0; i < (h.Stand ? 34 : 20); i++) { float a = i * 2.4f, b = 0.4f + 1.0f * R01(i, 0.5698f); var o = V(Sn(a) * (0.064f + 0.014f * Cs(b)), 0.834f + 0.0150f * Sn(b), -0.012f + Cs(a) * (0.060f + 0.014f * Cs(b))); var d = V(Cs(i * 1.7f), 0.2f, Sn(i * 1.7f)).normalized * 0.0040f; g.Tube(drops[i % 5], o - d, o + d, 0.0014f, 0.0014f, 5); }
                // two canes crossed on the back
                foreach (float m in HvSides) { var a = V(-m * 0.050f, 0.660f, h.Back.P(0, 0.70f, 0.012f).z - 0.004f * (m > 0 ? 1 : 3)); var way = V(m * 0.48f, 1, -0.05f).normalized; HvCane(h, white, red, Curve(h.Stand ? 40 : 26, t => { if (t < 0.62f) return a + way * (0.262f * t / 0.62f); float w = (t - 0.62f) / 0.38f * 3.5f; var x = Vector3.Cross(Vector3.forward, way) * -m; var e = a + way * 0.262f; return e + x * (0.024f * (1 - Cs(w))) + way * (0.024f * Sn(w)); }), 0.0092f, 9); } g.Ring(rose, V(0, 0.752f, h.Back.P(0, 0.75f, 0.016f).z), V(0, 0, 1), 0.0150f, 0.0060f); 
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0780f, 0.84f, 0.14f); h.Lames(p, mint, rose, 3, -0.026f, -0.114f, t => 0.082f - 0.012f * t, 0, 0.0036f, 0, 0.35f, 0.0026f, x => 0.020f * (1 - x * x)); var n = V(m * 0.66f, 0.74f, 0.12f).normalized; var at = p.C + n * 0.078f; Mint(at, n, 0.0720f, 0.0210f, m * 1.25f); { var q = HvSmith.Face(n, Vector3.up); g.S.Loft(rose, Curve(h.Stand ? 48 : 30, t => at + q * V(Sn(t * Tau) * 0.0715f, Cs(t * Tau) * 0.0715f, 0)), t => Vector2.one * 0.0050f, Statue.Circle6, n, One(g.Bone), false, 160); }
                var w = p.P(-0.020f, 0.058f, 0.002f); foreach (float s in HvSides) ShDome(g, s > 0 ? drops[2] : drops[3], p.P(s * 0.062f, -0.044f, 0.006f), p.N(s * 0.062f, -0.044f), 0.0130f, 0.0135f, 12, false, 5);
            });
            h.Skirt(() =>
            {
                for (int i = 0; i < 9; i++) { float a = (i + 0.5f) * Tau / 9; int k = i; h.Skin(wafer, 6, 6, (u, v) => { float x = 2 * u - 1; return h.On(a + x * 0.33f, 0.596f - (0.112f - 0.010f * x * x) * v, 0.010f + 0.018f * v); }, V(0, 0.55f, 0), -1, 0.0052f, 0); for (int j = 0; j < 4; j++) { float v = 0.18f + 0.22f * j; g.Tube(choc, Curve(3, t => h.On(a - 0.28f + 0.56f * t, 0.596f - 0.112f * v, 0.0112f + 0.018f * v)), t => 0.0016f, 4); } foreach (float s in new[] { -0.14f, 0.14f }) g.Tube(choc, Curve(4, t => h.On(a + s, 0.590f - 0.100f * t, 0.0112f + 0.018f * t)), t => 0.0016f, 4); h.Skin(icing, 8, 3, (u, v) => { float x = 2 * u - 1; return h.On(a + x * 0.36f, 0.606f - (0.030f + 0.014f * Math.Abs(Sn(u * 9.4f + k))) * v, 0.013f + 0.004f * Sn(v * 3.1f) + 0.006f * v); }, V(0, 0.55f, 0), -1, 0.003f, 0); }
                HvCane(h, white, red, Curve(h.Stand ? 90 : 54, t => h.On(t * Tau, 0.604f, 0.0160f)), 0.0085f, 22, true);
                // a lollipop for the way
                var o = h.On(-0.95f, 0.570f, 0.030f); g.Tube(stick, o - V(0.004f, 0.040f, 0), o + V(0.006f, 0.052f, 0.002f), 0.0030f, 0.0030f, 7); var c = o + V(0.008f, 0.070f, 0.006f); var nn = V(-0.35f, 0.05f, 1).normalized; Mint(c, nn, 0.0260f, 0.0085f, 2.6f, 4);
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0385f, 0.0305f); foreach (float y in new[] { 0.10f, 0.90f }) HvCane(h, white, red, Curve(26, t => b.P((t - 0.5f) * 3.1416f * 0.069f * h.Limb, b.Long * y, 0.004f)), 0.0058f, 7, true); Drop(b, 0, b.Long * 0.5f, 0.0120f, drops[m > 0 ? 0 : 1], 0.002f); });
            h.Shins(m => { var b = h.Greave(m); Mint(b.P(0, b.Long * 0.80f, 0.010f), b.N(0, 0.1f), 0.0270f, 0.0085f, 1.2f, 5); for (int i = 0; i < 2; i++) Drop(b, 0, b.Long * (0.48f - 0.20f * i), 0.0090f, drops[2 + i], 0.006f); });
        }

        // ---- the Fungal Breastplate

        /// <summary>A mushroom on its stalk: a cap with warts, gills below, a skirt of skin.</summary>
        private static void HvShroom(HvSmith h, Vector3 foot, Vector3 way, float len, float r, float high, int cap, int wart, int gill, int stalk, int seed, Vector3? tilt = null)
        {
            var g = h.G; var head = foot + way * len; var up = Statue.Unit(tilt ?? way, Vector3.up); var q = HvSmith.Face(up, V(0, 0.1f, 1)); int n = Mathf.Clamp((int)(r * (h.Stand ? 620 : 420)), 12, 40); g.Tube(stalk, Curve(g.N(6), t => Vector3.Lerp(foot, head, t) + V(0, 0, len * 0.10f * Sn(t * 3.1f))), t => r * (0.24f - 0.08f * Sn(t * 3.1f)), 9);
            Vector3 On(float a, float v) { float w = 1 + 0.05f * Sn(a * 3 + seed) + 0.03f * Sn(a * 5 + seed * 2); return head + q * V(Sn(a) * r * w * Sn(v * 1.5708f), Cs(a) * r * w * Sn(v * 1.5708f), high * (Cs(v * 1.5708f) - 0.10f * v * v)); } ShSkin(g, cap, n, Math.Max(4, n / 4), (u, v) => On(u * Tau, v), p => p - (head - up * high), true, (u, v) => 0.82f + 0.18f * (1 - v));
            ShSkin(g, gill, n * 2, 2, (u, v) => { float a = u * Tau; int i = (int)Math.Round(u * n * 2); var e = On(a, 1); var c = head - up * (high * 0.10f); return Vector3.Lerp(e, c, v * 0.86f) + up * (((i & 1) == 0 ? -1 : 0.3f) * r * 0.06f * Sn(v * 2.6f + 0.3f)); }, p => -up, true, (u, v) => 0.62f + 0.38f * (1 - v)); g.S.Loft(cap, Curve(n, t => On(t * Tau, 1)), t => Vector2.one * r * 0.035f, Statue.Circle6, up, One(g.Bone), false, 160);
            int many = r > 0.03f ? 11 : 5; for (int i = 0; i < many; i++) { float a = i * 2.4f + seed, v = i == 0 ? 0.05f : 0.25f + 0.58f * R01(i, 0.7549f); var o = On(a, v); var d = (o - (head - up * high * 0.6f)).normalized; ShDome(g, wart, o - d * r * 0.02f, d, r * (0.10f + 0.07f * R01(i + seed, 0.5698f)), r * 0.06f, 7, false, 3); }
        }
        /// <summary>It ate the metal and kept the shape. What is left of the plate are islands of rust in its flesh; the rest breathes, grows caps where shoulders are and closes over wounds by itself. The Chieftain's people call that being well dressed.</summary>
        [Armour("Fungal Breastplate")] private static void HvFungalDress(Person p, Gear r) => HvSoft(p, Stuff.Leather, 0xC8B49C, 0x9A7A60, 0x6A3428, 0x7A6250, 0x5A4436, 0x7A4438);
        [Relic("Fungal Breastplate", 0.55f)] private static void HvFungal(Forge g) => HvStand(g, HvFungalWork, 0.710f); [Plates("Fungal Breastplate")] private static void HvFungalOn(Forge g, Person p) => HvWear(g, p, HvFungalWork, 15000);
        private static void HvFungalWork(HvSmith h)
        {
            var g = h.G; int flesh = g.Mat(Stuff.Flesh, 0xC09A74), pale = g.Mat(Stuff.Flesh, 0xE4CCA0), cap = g.Mat(Stuff.Slime, 0xC01A1C), cap2 = g.Mat(Stuff.Slime, 0xE23A28), dark = g.Mat(Stuff.Slime, 0x7E1418), wart = g.Mat(Stuff.Bone, 0xF6ECD2), gill = g.Mat(Stuff.Flesh, 0xEED8B8), rust = g.Mat(Stuff.Stone, 0x7C3A22, 1, 0, 1.6f), rust2 = g.Mat(Stuff.Stone, 0x4E2418, 1, 0, 1.6f), shelf = g.Mat(Stuff.Slime, 0xC42818), rim = g.Mat(Stuff.Flesh, 0xE8C488), spore = g.Mat(Stuff.Glow, 0xFFE8A0, 1, 0.9f), thread = g.Mat(Stuff.Cloth, 0xF8F0E0);
            void Shelf(Vector3 at, Vector3 n, float r, float thick, int seed) { var up = Statue.Unit(Vector3.up - n * n.y, Vector3.up); var x = Vector3.Cross(up, n); Vector3 On(float u, float v) { float a = (u - 0.5f) * 3.3f, w = 1 + 0.07f * Sn(a * 5 + seed); return at + (x * Sn(a) + n * Cs(a) * 0.86f) * (r * v * w) + up * (thick * (0.55f - 0.55f * v * v) + r * 0.10f * v * Sn(a * 3 + seed)); } int k = Math.Max(10, (int)(r * (h.Stand ? 560 : 380))); foreach (var (v0, v1, s) in new[] { (0.02f, 0.40f, dark), (0.40f, 0.90f, shelf), (0.90f, 1.0f, rim) }) ShSkin(g, s, k, 3, (u, v) => On(u, Mathf.Lerp(v0, v1, v)), p => up, false, (u, v) => 0.80f + 0.20f * v); ShSkin(g, gill, k, 3, (u, v) => On(u, v) - up * (thick * 0.50f * (1 - v) + 0.0030f), p => -up, false, (u, v) => 0.60f + 0.40f * v); g.S.Loft(rim, Curve(k, t => On(t, 1) - up * 0.0015f), t => Vector2.one * 0.0022f, Statue.Circle6, up, One(g.Bone), false, 170); }
            h.Trunk(() =>
            {
                foreach (var f in new[] { h.Front, h.Back })
                {
                    f.Form = (x, y) => 0.0030f * Sn(x * 90 + Sn(y * 60) * 2) * Sn(y * 80 + x * 30) + 0.0020f * Sn(x * 170 + y * 140); f.Relief(flesh, HvTrunk.Cut(90), 0.0050f, 0.004f, 0, 0, flesh, P2(0, 0.7f), false, -0.004f, null, h.Stand ? 18 : 11); f.Line(pale, HvTrunk.Cut(70), 0.0070f, 0.0068f, 0, true, Statue.Circle6, t => 1 + 0.35f * Sn(t * 90));
                    // what is left of the plate
                    int k = f == h.Front ? 0 : 5; var spots = new[] { P2(0.050f, 0.775f), P2(-0.046f, 0.732f), P2(0.078f, 0.690f), P2(-0.086f, 0.672f), P2(0.026f, 0.634f), P2(-0.052f, 0.622f), P2(-0.056f, 0.790f) }; for (int i = 0; i < spots.Length; i++) { int s = i + k; float r0 = 0.020f + 0.009f * R01(s, 0.618f); var o = new Vector2[18]; for (int j = 0; j < 18; j++) { float a = -j * Tau / 18, w = r0 * (0.72f + 0.42f * R01(j + s * 7, 0.7549f)); o[j] = spots[i] + P2(Sn(a), Cs(a)) * w; } f.Relief(i % 2 == 0 ? rust : rust2, o, 0.0058f, 0.0030f, 0.0030f, 0.0010f, rust2, spots[i], true); if (h.Stand || i % 2 == 0) for (int j = 0; j < 4; j++) { float a = j * 1.7f + s; f.Stud(pale, spots[i].x + Sn(a) * r0 * 0.7f, spots[i].y + Cs(a) * r0 * 0.7f, 0.0042f + 0.002f * R01(j + s, 0.5698f), 0.0040f, 0.0060f); } }
                    if (g.Fine) for (int i = 0; i < 14; i++) { float a = i * 2.4f; var c = P2(0.085f * Sn(a) * R01(i, 0.7549f), 0.700f + 0.080f * Cs(a) * R01(i, 0.5698f)); int j = i; f.Curl(thread, t => c + P2(0.034f * t * Sn(a + t * 1.4f), 0.034f * t * Cs(a + t * 1.4f)), 0.0011f, 0.0012f, 0.0052f, t => 1.1f - 0.7f * t, 6); }
                }
                foreach (var (x, y, r, s) in new[] { (0.094f, 0.728f, 0.030f, 1), (0.104f, 0.700f, 0.036f, 2), (0.096f, 0.668f, 0.026f, 3), (-0.108f, 0.650f, 0.030f, 4), (-0.098f, 0.622f, 0.022f, 5) }) Shelf(h.Front.P(x, y, 0.003f), h.Front.N(x, y), r, 0.012f, s); foreach (var (x, y, r, s) in new[] { (-0.040f, 0.770f, 0.036f, 6), (-0.024f, 0.735f, 0.044f, 7), (-0.046f, 0.700f, 0.034f, 8), (0.060f, 0.690f, 0.030f, 9), (0.044f, 0.660f, 0.038f, 10) }) Shelf(h.Back.P(x, y, 0.003f), h.Back.N(x, y), r, 0.013f, s);
                foreach (var (x, y, l, r, s) in new[] { (-0.018f, 0.764f, 0.026f, 0.0150f, 1), (-0.034f, 0.752f, 0.018f, 0.0105f, 2), (-0.004f, 0.772f, 0.016f, 0.0090f, 3), (0.012f, 0.676f, 0.022f, 0.0125f, 4), (0.026f, 0.666f, 0.015f, 0.0090f, 5) }) { var n = h.Front.N(x, y); HvShroom(h, h.Front.P(x, y, 0.003f), (n + V(x * 3, 0.55f, 0)).normalized, l, r, r * 0.75f, s % 2 == 0 ? cap2 : cap, wart, gill, pale, s, (n * 0.45f + Vector3.up).normalized); }
            });
            h.Bone(Chest, () => { var c = g.Clay(pale, 0.0085f); for (int i = 0; i < 14; i++) { float a = i * Tau / 14; c.Lumps.Add(Ball(V(Sn(a) * 0.063f, 0.828f + 0.006f * Sn(i * 1.9f), -0.012f + Cs(a) * 0.060f), V(0.0150f, 0.0150f, 0.0150f) * (0.8f + 0.35f * R01(i, 0.618f)), Chest, 0.008f)); } c.Shown = true; for (int i = 0; i < 6; i++) { float a = 1.5f + i * 0.66f; var o = V(Sn(a) * 0.066f, 0.834f, -0.012f + Cs(a) * 0.063f); HvShroom(h, o, V(Sn(a) * 0.35f, 1, Cs(a) * 0.35f).normalized, 0.018f + 0.012f * R01(i, 0.7549f), 0.0115f, 0.0095f, i % 2 == 0 ? cap : cap2, wart, gill, pale, i, null); } });
            h.Shoulder(-1, () =>
            {
                // the old one: a cap broad as a buckler, two children under it
                var p = h.Pad(-1, 0.0700f, 0.80f, 0.12f); HvShroom(h, p.P(0, 0.010f, -0.020f), V(-0.42f, 0.90f, 0).normalized, 0.050f, 0.1000f, 0.062f, cap, wart, gill, pale, 3, V(-0.40f, 0.92f, 0.06f)); HvShroom(h, p.P(0.056f, -0.030f, -0.004f), V(-0.72f, 0.62f, 0.42f).normalized, 0.038f, 0.0270f, 0.0200f, cap2, wart, gill, pale, 5, V(-0.5f, 0.8f, 0.4f)); HvShroom(h, p.P(-0.054f, -0.034f, -0.004f), V(-0.74f, 0.58f, -0.40f).normalized, 0.034f, 0.0230f, 0.0180f, cap2, wart, gill, pale, 7, V(-0.5f, 0.8f, -0.4f));
            });
            h.Shoulder(1, () =>
            {
                // brackets, one over the other, as on a dead tree
                var p = h.Pad(1, 0.0690f, 0.84f, 0.12f); var c = g.Clay(flesh, 0.0095f); c.Lumps.Add(Ball(p.C + V(0.010f, 0.016f, 0), V(0.060f, 0.050f, 0.062f), RArm, 0.01f, Turn.Roll(-0.5f))); c.Lumps.Add(Cut(Ball(p.C + V(-0.006f, -0.032f, 0), V(0.064f, 0.045f, 0.058f), RArm), 0.008f)); c.Shown = true; for (int i = 0; i < 4; i++) { float y = 0.040f - 0.034f * i, s = i % 2 * 2 - 1; Shelf(p.P(0.012f * s, y, -0.008f), (p.N(0.030f * s, y - 0.030f) + V(0, 0.10f, 0)).normalized, 0.066f - 0.005f * i, 0.020f, i + 20); } HvShroom(h, p.P(-0.020f, 0.052f, -0.004f), V(0.20f, 1, -0.16f).normalized, 0.044f, 0.0230f, 0.0230f, cap, wart, gill, pale, 9, null); HvShroom(h, p.P(0.020f, 0.056f, -0.004f), V(0.10f, 1, 0.24f).normalized, 0.028f, 0.0160f, 0.0150f, cap2, wart, gill, pale, 10, null);
            });
            h.Skirt(() => { h.Skin(flesh, 40, 6, (u, v) => h.On(u * Tau, 0.604f - 0.108f * v + 0.010f * Sn(u * 44) * v, 0.004f + 0.006f * v + 0.003f * Sn(u * 31)), V(0, 0.55f, 0), pale, 0.003f, 0.003f, true); for (int k = 0; k < 3; k++) for (int i = 0; i < 9; i++) { float a = (i + 0.5f * (k & 1)) * Tau / 9; var n = h.Out(a, 0.57f); n.y = 0; Shelf(h.On(a, 0.590f - 0.034f * k, 0.003f), n.normalized, 0.040f + 0.004f * k, 0.012f, i + k * 9); } });
            if (g.Fine) h.Bone(Chest, () => { for (int i = 0; i < 16; i++) { float a = i * 2.4f, q = R01(i, 0.7549f); ShBead(g, spore, V(-0.10f + 0.26f * (R01(i, 0.618f) - 0.5f) + (i % 3 == 0 ? 0.24f : 0), 0.90f + 0.075f * q, 0.09f * Sn(a)), 0.0013f + 0.0010f * R01(i, 0.5698f)); } });
            h.Arms(m => { var b = h.Bracer(m, 0.0370f, 0.0290f); for (int i = 0; i < 3; i++) { float x = m * 0.012f * (i % 2 * 2 - 1), y = b.Long * (0.80f - 0.26f * i); Shelf(b.P(x, y, 0.001f), b.N(x, y), 0.030f - 0.004f * i, 0.010f, i + 31); } });
            h.Shins(m => { var b = h.Greave(m, 0.0400f, 0.0330f); for (int i = 0; i < 2; i++) Shelf(b.P(0.016f * m, b.Long * (0.72f - 0.24f * i), 0.001f), b.N(0.016f * m, 0.1f), 0.030f, 0.010f, i + 41); });
        }

        // ---- the Fire Dragon Battle Armor

        /// <summary>A dragon's head about 1 long, looking along +z, neck at 0. gape: how far the jaw hangs.</summary>
        private static void HvDragonHead(HvSmith h, int skin, int belly, int horn, int eye, int tooth, int fire, int dark, Vector3 at, Turn q, float k, float gape)
        {
            var g = h.G; h.In(at, q, k, () =>
            {
                int b = g.Bone; var c = g.Clay(skin, 0.036f); c.Shown = true; var L = c.Lumps; L.Add(Ball(V(0, 0.05f, 0.10f), V(0.21f, 0.18f, 0.24f), b, 0.06f)); L.Add(Cone(V(0, 0.06f, 0.20f), V(0, -0.01f, 0.72f), 0.150f, 0.090f, b, 0.06f, -1, 1.12f)); L.Add(Ball(V(0, 0.030f, 0.74f), V(0.105f, 0.070f, 0.085f), b, 0.04f)); L.Add(Cone(V(0, 0.17f, 0.12f), V(0, 0.07f, 0.70f), 0.040f, 0.030f, b, 0.04f)); L.Add(Cone(V(0, 0, -0.14f), V(0, 0, 0.06f), 0.17f, 0.17f, b, 0.08f));
                foreach (float m in HvSides) { L.Add(Cone(V(m * 0.06f, 0.165f, 0.34f), V(m * 0.185f, 0.185f, 0.10f), 0.048f, 0.040f, b, 0.03f)); L.Add(Cut(Ball(V(m * 0.160f, 0.095f, 0.265f), V(0.055f, 0.045f, 0.075f), b), 0.015f)); L.Add(Ball(V(m * 0.055f, 0.075f, 0.775f), V(0.035f, 0.035f, 0.04f), b, 0.02f)); L.Add(Cut(Ball(V(m * 0.060f, 0.085f, 0.820f), V(0.018f, 0.016f, 0.03f), b), 0.01f)); L.Add(Ball(V(m * 0.170f, -0.02f, 0.09f), V(0.07f, 0.11f, 0.12f), b, 0.04f)); }
                L.Add(Cut(Box(V(0, -0.115f, 0.52f), V(0.18f, 0.045f, 0.36f), 0.02f, b), 0.03f));
                // the jaw on its hinge
                var j = Turn.Nod(gape); var J0 = V(0, -0.075f, 0.10f); Vector3 J(float x, float y, float z) => J0 + j * V(x, y, z); var jaw = g.Clay(skin, 0.036f); jaw.Shown = true; jaw.Lumps.Add(Cone(J(0, -0.045f, 0.06f), J(0, -0.045f, 0.54f), 0.085f, 0.055f, b, 0.05f, -1, 1.35f)); jaw.Lumps.Add(Ball(J(0, -0.050f, 0.02f), V(0.150f, 0.075f, 0.11f), b, 0.05f)); jaw.Lumps.Add(Cut(Box(J(0, 0.055f, 0.34f), V(0.20f, 0.060f, 0.36f), 0.02f, b, 0, j), 0.02f)); g.Tube(dark, new[] { J(0, 0.004f, 0.06f), J(0, 0.006f, 0.25f), J(0, 0.000f, 0.46f) }, t => 0.070f * (1.1f - 0.5f * t), 8); h.Shard(fire, J(0, 0.020f, 0.02f), j * V(0, 0.06f, 1).normalized, Vector3.right, 0.46f, 0.060f, 0.5f, 0.3f);
                for (int i = 0; i < 6; i++) foreach (float m in HvSides) { float z = 0.24f + 0.105f * i, w = 0.128f - 0.075f * (z - 0.2f); float l = i == 5 ? 0.115f : 0.065f + 0.015f * (i % 2); g.Horn(tooth, V(m * w, -0.055f - 0.01f * i * 0.3f, z), V(0, -1, 0.10f), Vector3.zero, l, 0.021f, 0, 6); if (i < 5) g.Horn(tooth, J(m * (w - 0.015f), 0.000f, z - 0.10f), j * V(0, 1, 0.12f), Vector3.zero, i == 4 ? 0.10f : 0.055f, 0.018f, 0, 6); }
                foreach (float m in HvSides) { g.Ball(eye, V(m * 0.142f, 0.098f, 0.262f), 0.038f); h.Shard(dark, V(m * 0.168f, 0.128f, 0.268f), V(0, -1, 0), V(0, 0, 1), 0.06f, 0.010f, 1, 0.4f); g.Tube(horn, Curve(g.N(12), t => V(m * (0.095f + 0.13f * Sn(t * 1.8f)), 0.17f + 0.20f * t + 0.05f * t * t, 0.02f - 0.52f * t + 0.10f * t * t)), t => 0.052f * (1.05f - 0.98f * t) * (1 + 0.07f * Sn(t * 46)), 8); for (int i = 0; i < 3; i++) g.Horn(horn, V(m * (0.19f + 0.01f * i), 0.02f - 0.07f * i, -0.02f + 0.04f * i), V(m * 0.75f, 0.12f - 0.2f * i, -0.75f).normalized, V(0, 0.2f, 0), 0.17f - 0.035f * i, 0.026f, 0, 6); }
                for (int i = 0; i < 4; i++) g.Horn(horn, V(0, 0.185f - 0.030f * i, 0.18f + 0.14f * i), V(0, 1, -0.55f).normalized, Vector3.zero, 0.085f - 0.014f * i, 0.022f, 0, 6); for (int i = 0; i < 5; i++) g.Loft(belly, new[] { J(-0.075f + 0.008f * i, -0.080f, 0.06f + 0.095f * i), J(0, -0.118f + 0.008f * i, 0.075f + 0.095f * i), J(0.075f - 0.008f * i, -0.080f, 0.06f + 0.095f * i) }, t => new Vector2(0.040f, 0.016f), Statue.Edge6, Vector3.forward, true);
            });
        }
        /// <summary>Pyyr was not killed for this; he had to be shed. His old skin still fits itself to whoever puts it on: the head bites into the right shoulder, one claw holds the left, the tail goes round the waist. When its wearer casts, all of it breathes out.</summary>
        [Armour("Fire Dragon Battle Armor")] private static void HvPyyrDress(Person p, Gear r) { HvDress(p, 0xC03A10, 0xFF8A1C); p.Legs = Read.Plain(0x5A1E10); }
        [Relic("Fire Dragon Battle Armor", 0.55f)] private static void HvPyyr(Forge g) => HvStand(g, HvPyyrWork, 0.710f, 36000); [Plates("Fire Dragon Battle Armor")] private static void HvPyyrOn(Forge g, Person p) => HvWear(g, p, HvPyyrWork, 14000);
        private static void HvPyyrWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Scale, 0xF04406, 1.1f, 0.36f); h.Base(7, Stuff.Chitin, 0xF07818); h.Base(1, Stuff.Scale, 0x8A2008, 1, 0.24f); h.BareShoulders();
            int skin = g.Mat(Stuff.Scale, 0xFF5206, 1.15f, 0.06f, 0.26f), red = g.Mat(Stuff.Chitin, 0xEE3404, 1, 0.05f), deep = g.Mat(Stuff.Chitin, 0xA41C06), belly = g.Mat(Stuff.Chitin, 0xFF9A10), belly2 = g.Mat(Stuff.Chitin, 0xFF7406), horn = g.Mat(Stuff.Horn, 0x3A1C14), claw = g.Mat(Stuff.Horn, 0x1E1210), tooth = g.Mat(Stuff.Bone, 0xF8ECD0), eye = g.Mat(Stuff.Glow, 0xFFE040, 1, 1.2f), fire = g.Mat(Stuff.Glow, 0xFF7A10, 1, 1.4f), dark = g.Mat(Stuff.Leather, 0x240806), ember = g.Mat(Stuff.Glow, 0xFF4A08, 1, 1.0f), web = g.Mat(Stuff.Leather, 0xE85A14);
            h.Trunk(() =>
            {
                h.Front.Plate(skin, deep, HvTrunk.Cut(point: 0.008f)); h.Back.Plate(skin, deep); var f = h.Front;
                // a belly of broad plates, embers between them
                for (int i = 6; i >= 0; i--) { float y = 0.782f - 0.028f * i, w = 0.032f + 0.022f * Sn(i * 0.52f); f.Relief(i % 2 == 0 ? belly : belly2, ShShift(ShEdge(24, true, 0, 0.018f, w * 0.7f, 0.017f, w, 0.012f, w * 1.04f, -0.004f, w * 0.72f, -0.014f, 0, -0.022f), 0, y), 0.0070f + 0.0006f * (6 - i), 0.005f, 0.0022f, 0.0012f, red); if (i > 0) foreach (float m in HvSides) f.Line(ember, new[] { P2(m * 0.004f, y + 0.0165f), P2(m * w * 0.7f, y + 0.0185f), P2(m * w * 0.98f, y + 0.0215f) }, 0.0016f, 0.0040f, 0.0050f, false, Statue.Edge4); }
                // great scales up the flanks, each with a lit edge below
                foreach (var s in new[] { h.Front, h.Back }) foreach (float m in HvSides) for (int j = 0; j < 5; j++) for (int i = 0; i < 3; i++) { float x = m * ((s == h.Front ? 0.054f : 0.018f) + 0.028f * i + 0.013f * (j & 1)), y = 0.778f - 0.036f * j; if (Math.Abs(x) > 0.124f || y > 0.735f && Math.Abs(x) > 0.086f) continue; s.Relief((i + j) % 3 == 0 ? deep : red, ShShift(ShEdge(14, true, 0, 0.018f, 0.013f, 0.012f, 0.0155f, -0.002f, 0.008f, -0.018f, 0, -0.027f, 0, -0.027f), x, y, m * 0.10f), s == h.Front ? 0.0056f : 0.0044f, 0.005f, 0.0024f - 0.0003f * j, 0.0008f, belly2, null, false); }
                for (int i = 0; i < 8; i++) { float y = 0.806f - 0.029f * i; h.Shard(horn, h.Back.P(0, y, 0.001f), V(0, 0.55f, -1).normalized, Vector3.up, (0.052f - 0.003f * i), 0.0150f, 0.4f, 0.2f); }
                // his collar: spines with skin between
                h.Skin(web, h.Stand ? 40 : 28, 4, (u, v) => { float a = 1.15f + 3.98f * u, w = Math.Abs(((u * 7) % 1) - 0.5f) * 2, r = 0.062f + 0.024f * v; return V(Sn(a) * r * 1.06f, 0.822f + (0.030f + 0.030f * w) * v * (0.7f + 0.5f * Math.Max(0, -Cs(a))), -0.012f + Cs(a) * r); }, V(0, 0.84f, -0.012f), -1, 0.0016f, 0, false, (u, v) => 0.8f + 0.2f * v, false, deep); for (int i = 0; i <= 7; i++) { float a = 1.15f + 3.98f * i / 7; g.Tube(horn, V(Sn(a) * 0.065f, 0.820f, -0.012f + Cs(a) * 0.062f), V(Sn(a) * 0.0935f, 0.830f + 0.062f * (0.7f + 0.5f * Math.Max(0, -Cs(a))), -0.012f + Cs(a) * 0.088f), 0.0046f, 0.0008f, 6); }
            });
            h.Shoulder(1, () =>
            {
                var p = h.Pad(1, 0.0770f, 0.84f, 0.14f); h.Lames(p, skin, belly2, 3, -0.018f, -0.112f, t => 0.086f - 0.016f * t, 0, 0.0038f, 0.006f, 0.35f, 0.0022f); HvDragonHead(h, skin, belly, horn, eye, tooth, fire, dark, p.C + V(0.034f, 0.060f, -0.040f), HvSmith.Face(V(0.42f, -0.16f, 0.90f), V(0.12f, 1, 0)), 0.156f, 0.52f);
                for (int i = 0; i < 4; i++) h.Shard(horn, p.P(-0.052f - 0.012f * i, 0.040f - 0.028f * i, 0.002f), V(0.6f, 0.5f, -0.62f).normalized, V(0, 0, 1), 0.040f - 0.005f * i, 0.010f, 0.6f, 0.25f);
            });
            h.Shoulder(-1, () =>
            {
                // a claw takes hold from behind
                var p = h.Pad(-1, 0.0780f, 0.84f, 0.14f); h.Lames(p, skin, belly2, 4, 0.052f, -0.112f, t => 0.082f + 0.012f * Sn(t * 3), 0, 0.0038f, 0.006f, 0.35f, 0.0022f); var c = g.Clay(skin, 0.0085f); c.Shown = true; c.Lumps.Add(Ball(p.P(-0.050f, 0.030f, 0.014f), V(0.030f, 0.022f, 0.032f), LArm, 0.01f)); for (int i = 0; i < 4; i++) { float y = 0.056f - 0.030f * i; Vector3 K(float t) => p.P(-0.050f + (0.096f - 0.010f * Math.Abs(i - 1.5f)) * t, Mathf.Lerp(0.030f, y - 0.010f, t), 0.012f + 0.014f * Sn(t * 3.1f)); for (int j = 0; j < 3; j++) c.Lumps.Add(Cone(K(j / 3f), K((j + 1) / 3f), 0.0135f - 0.0016f * j, 0.0120f - 0.0016f * j, LArm, 0.008f)); foreach (float t in new[] { 0.34f, 0.68f }) c.Lumps.Add(Ball(K(t), Vector3.one * 0.0140f, LArm, 0.006f)); var e = K(1); var n = p.N(0.05f, y); g.Horn(claw, e - n * 0.002f, (K(1) - K(0.9f)).normalized * 0.8f + n * 0.30f, -n * 1.35f, 0.042f, 0.0098f, 0, 8); for (int j = 1; j < 3; j++) h.Shard(horn, K(j / 3f) + n * 0.008f, n, V(0, 0, 1), 0.016f, 0.0045f, 0.7f, 0.2f); }
                // and a wing, folded small
                var root = p.P(-0.044f, 0.044f, 0.006f); var tips = new[] { root + V(-0.074f, 0.126f, -0.040f), root + V(-0.120f, 0.066f, -0.062f), root + V(-0.118f, -0.006f, -0.076f) }; Vector3 Rib(int i, float t) => Vector3.Lerp(root, tips[i], t) + V(-0.010f * Sn(t * 3.1f), 0.016f * Sn(t * 3.1f), 0); for (int i = 0; i < 3; i++) { int k = i; g.Tube(horn, Curve(g.N(8), t => Rib(k, t)), t => 0.0062f * (1.05f - 0.9f * t), 6); if (i < 2) h.Skin(web, 6, 7, (u, v) => { var q = Vector3.Lerp(Rib(k, v), Rib(k + 1, v), u); return q + (root - q) * (0.28f * Sn(u * 3.14f) * v * v); }, root + V(0, 0, 0.5f), -1, 0.0012f, 0, false, (u, v) => 0.7f + 0.3f * Math.Abs(2 * u - 1), false, web); }
            });
            h.Skirt(() =>
            {
                for (int k = 2; k >= 0; k--) for (int i = 0; i < 12; i++) { float a = (i + 0.5f * (k & 1)) * Tau / 12; var o = h.On(a, 0.598f - 0.028f * k, 0.008f + 0.003f * (2 - k)); var e = h.On(a, 0.540f - 0.034f * k, 0.022f); h.Petal(k == 1 ? deep : red, o, (e - o).normalized, h.Out(a, 0.56f), (e - o).magnitude * 1.12f, 0.030f, 0.08f, -0.25f, 0.45f, belly2, 5, 6, 0.0024f); }
                // the tail: once round, and its end hangs down in front of the thigh
                Vector3 Tail(float t) => t < 0.78f ? h.On(-0.5f - t / 0.78f * 5.6f, 0.606f - 0.006f * t, 0.020f) : h.On(-6.1f - (t - 0.78f) * 1.0f, 0.601f - 0.152f * (t - 0.78f) / 0.22f, 0.020f + 0.024f * (t - 0.78f) / 0.22f); g.Loft(skin, Curve(h.Stand ? 70 : 44, Tail), t => Vector2.one * (0.0155f - 0.0095f * t), Statue.Circle(10), Vector3.up, false, 150); for (int i = 0; i < 16; i++) { float t = 0.03f + 0.93f * i / 15; var o = Tail(t); var n = V(o.x, 0, o.z).normalized; h.Shard(horn, o + n * (0.012f - 0.007f * t), (n + V(0, 0.55f, 0)).normalized, Vector3.up, 0.020f - 0.006f * t, 0.0058f, 0.6f, 0.2f); } h.Shard(horn, Tail(1), Vector3.down, V(1, 0, 0), 0.042f, 0.0150f, 0.35f, 0.3f);
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0385f, 0.0305f); for (int i = 3; i >= 0; i--) b.Relief(i % 2 == 0 ? red : deep, ShShift(ShEdge(16, true, 0, 0.026f, 0.024f, 0.018f, 0.026f, -0.004f, 0, -0.030f, 0, -0.030f), 0, 0.118f - 0.030f * i), 0.0050f, 0.004f, 0.0022f + 0.0006f * (3 - i), 0.001f, belly2); for (int i = 0; i < 3; i++) h.Shard(horn, b.P(0, 0.112f - 0.030f * i, 0.007f), (b.N(0, 0.1f) + V(0, 0.8f, 0)).normalized, V(0, 0, 1), 0.026f, 0.0070f, 0.5f, 0.2f); });
            h.Shins(m => { var b = h.Greave(m); for (int i = 4; i >= 0; i--) b.Relief(i % 2 == 0 ? red : deep, ShShift(ShEdge(16, true, 0, 0.026f, 0.022f, 0.018f, 0.024f, -0.004f, 0, -0.032f, 0, -0.032f), 0, 0.158f - 0.031f * i), 0.0050f, 0.004f, 0.0045f + 0.0006f * (4 - i), 0.001f, belly2); });
        }

        // ---- the Armor of the Demon Lord

        /// <summary>It was poured, not forged, in the Abyss, and never quite set. The belly is a mouth. The horns on the shoulders were a gift from two archdemons, who were not asked. Snow does not reach the one who wears it, nor does anybody's company.</summary>
        [Armour("Armor of the Demon Lord")] private static void HvLordDress(Person p, Gear r) { HvDress(p, 0xC84A12, 0x8A1418, 0x7A1014); p.Legs = Read.Plain(0x3A1410); }
        [Relic("Armor of the Demon Lord", 0.55f)] private static void HvLord(Forge g) => HvStand(g, HvLordWork, 0.720f); [Plates("Armor of the Demon Lord")] private static void HvLordOn(Forge g, Person p) => HvWear(g, p, HvLordWork, 13000);
        private static void HvLordWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0xC4400C); h.Base(7, Stuff.Chitin, 0xF8B020); h.Base(1, Stuff.Scale, 0x5A120C, 1, 0.22f); h.BareShoulders();
            int gold = g.Mat(Stuff.Chitin, 0xFFB81C, 1, 0.06f), orange = g.Mat(Stuff.Chitin, 0xF0600C), red = g.Mat(Stuff.Chitin, 0xB41A14), dark = g.Mat(Stuff.Chitin, 0x4A0C0C), black = g.Mat(Stuff.Leather, 0x140404), lava = g.Mat(Stuff.Glow, 0xFF8A10, 1, 1.4f), hot = g.Mat(Stuff.Glow, 0xFFE070, 1, 1.4f), horn = g.Mat(Stuff.Horn, 0x4A1E14), tip = g.Mat(Stuff.Glow, 0xFF5A10, 1, 1.0f), tooth = g.Mat(Stuff.Bone, 0xFCE8B8);
            Vector2[] Tongue(float w, float l, float bend) => ShEdge(20, false, -w, 0, -w * 1.05f, l * 0.34f, -w * 0.45f + bend * 0.4f, l * 0.72f, bend, l, bend, l, w * 0.50f + bend * 0.5f, l * 0.66f, w * 1.05f, l * 0.30f, w, 0);
            h.Trunk(() =>
            {
                h.Front.Plate(dark, orange, HvTrunk.Cut(point: 0.012f)); h.Back.Plate(dark, orange); var f = h.Front;
                // flames of metal, from the back rows forward: red, orange, gold
                foreach (var s in new[] { h.Front, h.Back }) for (int k = 0; k < 3; k++) for (int i = 0; i < 5 - (k & 1); i++) { float x = (i - (4 - (k & 1)) / 2f) * (0.044f - 0.004f * k), y = 0.684f - 0.026f * k + 0.012f * Math.Abs(i - (4 - (k & 1)) / 2f), l = (0.096f - 0.018f * k) * (1 - 0.10f * Math.Abs(i - 2)); if (Math.Abs(x) > 0.07f) l *= 0.62f; s.Relief(k == 0 ? red : k == 1 ? orange : gold, ShShift(Tongue(0.0185f, l, (x > 0 ? -1 : 1) * 0.010f + (i % 2 == 0 ? 0.004f : -0.004f)), x, y), 0.0050f + 0.0022f * k, 0.005f, 0.0020f, 0.0010f, k == 0 ? dark : red, P2(x, y + l * 0.35f)); }
                // the mouth
                var lips = ShEdge(44, false, -0.080f, 0.672f, -0.040f, 0.664f, 0, 0.660f, 0.040f, 0.664f, 0.080f, 0.672f, 0.080f, 0.672f, 0.066f, 0.636f, 0.034f, 0.614f, 0, 0.608f, -0.034f, 0.614f, -0.066f, 0.636f, -0.080f, 0.672f); f.Relief(black, lips, 0.0085f, 0.002f, 0.0030f, 0, black, P2(0, 0.642f)); f.Relief(lava, ShShift(lips, 0, 0.640f * 0.26f + 0.0005f, 0, 0.74f), 0.0012f, 0.002f, 0.0112f, 0, lava, P2(0, 0.6405f)); f.Line(gold, lips, 0.0052f, 0.0150f, 0.0020f, true, Statue.Circle6);
                for (int i = 0; i < 9; i++) { float t = i / 8f, x = Mathf.Lerp(-0.066f, 0.066f, t), top = 0.661f + 0.0016f * Math.Abs(x) * 100 * 0.6f, low = 0.610f + 0.036f * (float)Math.Pow(Math.Abs(x) / 0.07f, 2); bool big = i == 2 || i == 6; h.Shard(tooth, f.P(x, top, 0.0135f), V(0, -1, 0.10f).normalized, Vector3.right, big ? 0.034f : 0.021f, 0.0056f, 0.8f, 0.2f); if (i > 0 && i < 8) h.Shard(tooth, f.P(x + 0.007f, low, 0.0135f), V(0, 1, 0.10f).normalized, Vector3.right, i == 1 || i == 7 ? 0.030f : 0.018f, 0.0050f, 0.8f, 0.2f); }
                // eyes over it, slanted
                foreach (float m in HvSides) { f.Relief(black, HvFine(m * 0.016f, 0.716f, m * 0.074f, 0.738f, m * 0.064f, 0.718f, m * 0.024f, 0.704f), 0.0026f, 0.002f, 0.0100f, 0, black); f.Relief(hot, HvFine(m * 0.022f, 0.714f, m * 0.064f, 0.731f, m * 0.056f, 0.719f, m * 0.027f, 0.708f), 0.0024f, 0.002f, 0.0125f, 0.001f, lava); f.Line(gold, new[] { P2(m * 0.010f, 0.712f), P2(m * 0.044f, 0.734f), P2(m * 0.084f, 0.748f) }, 0.0050f, 0.0150f, 0.0020f, false, ShRoof, t => 0.7f + 0.6f * Sn(t * 3)); HvCrack(h.Back, black, lava, 0.0024f, 0, 0.690f, m * 0.024f, 0.712f, m * 0.034f, 0.700f, m * 0.064f, 0.730f, m * 0.086f, 0.724f); }
                // a collar of fire
                for (int i = 0; i < 13; i++) { float a = 0.95f + i * (Tau - 1.9f) / 12; var d = V(Sn(a), 0, Cs(a)); float l = (0.040f + 0.024f * R01(i, 0.618f)) * (0.8f + 0.4f * Math.Max(0, -d.z)); h.Petal(i % 3 == 0 ? red : i % 3 == 1 ? orange : gold, V(d.x * 0.062f, 0.818f, -0.012f + d.z * 0.059f), (d * 0.36f + Vector3.up).normalized, d, l, 0.0125f, 0.25f, 0.2f, 0.85f, lava, 4, 6, 0.0020f); }
            });
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0790f, 0.84f, 0.14f); h.Lames(p, red, gold, 3, -0.020f, -0.114f, t => 0.088f - 0.014f * t, 0, 0.0040f, 0.010f, 0.35f, 0.0024f); p.Relief(orange, ShEdge(40, false, 0.022f, 0.070f, 0.074f, 0.046f, 0.098f, 0, 0.060f, -0.028f, 0.034f, -0.022f, 0, -0.052f, -0.034f, -0.022f, -0.060f, -0.028f, -0.098f, 0, -0.074f, 0.046f, -0.022f, 0.070f), 0.0075f, 0.006f, 0.0040f, 0.003f, red, P2(0, 0.010f), false, -0.004f, null, 6); HvCrack(p, black, lava, 0.0026f, 0.004f, -0.036f, 0.018f, -0.012f, 0.008f, 0.006f, 0.034f, 0.024f, 0.050f, 0.020f); HvCrack(p, black, lava, 0.0024f, 0, -0.030f, -0.022f, -0.014f, -0.018f, 0.008f, -0.046f, 0.018f, -0.060f, 0.036f);
                // a horn thick as an arm: out, up and in again
                var o = p.P(0.004f, 0.004f, -0.004f); Vector3 Horn(float t) { float a = t * 2.15f; return o + V(m * (0.092f * Sn(a) + 0.004f), 0.030f * t + 0.108f * (1 - Cs(a)) * 0.72f, 0.030f * Sn(t * 2.4f)); } g.Tube(horn, Curve(h.Stand ? 40 : 24, Horn), t => 0.0300f * (1.02f - 0.94f * (float)Math.Pow(t, 1.15f)) * (1 + 0.055f * (float)Math.Pow(Math.Abs(Sn(t * 26)), 3)), 12); g.Tube(tip, Curve(6, t => Horn(0.88f + 0.125f * t)), t => 0.0068f * (1.05f - 0.98f * t), 7); g.Ring(gold, Horn(0.10f), (Horn(0.14f) - Horn(0.06f)).normalized, 0.0315f, 0.0052f); g.Ring(gold, Horn(0.42f), (Horn(0.45f) - Horn(0.39f)).normalized, 0.0200f, 0.0036f); for (int i = 0; i < 3; i++) g.Tube(lava, Curve(6, t => { float w = 0.16f + 0.24f * t; var c = Horn(w); float a = i * 2.1f + 0.8f * Sn(t * 5); return c + V(0, Sn(a), Cs(a)) * 0.0285f * (1.02f - 0.94f * w); }), t => 0.0020f * (1.1f - 0.7f * t), 4);
                // and fire behind it
                for (int i = 0; i < 5; i++) { var r = p.P(-0.052f + 0.010f * i, 0.052f - 0.018f * i, 0.002f); float l = 0.070f + 0.030f * R01(i, 0.618f); int k = i; g.Loft(i % 2 == 0 ? lava : tip, Curve(g.N(8), t => r + V(m * 0.022f * t + 0.007f * Sn(t * 6 + k), l * t, -0.026f * t + 0.006f * Sn(t * 5 + k * 2))), t => new Vector2(0.0090f, 0.0052f) * (1.02f - t) * (0.6f + 0.9f * Sn(Math.Min(1, t * 1.8f) * 1.9f)), Statue.Edge6, Vector3.forward, false); }
            });
            h.Skirt(() => { for (int k = 2; k >= 0; k--) for (int i = 0; i < 9; i++) { float a = (i + 0.5f * (k & 1)) * Tau / 9; if (h.P.Cape && Cs(a) < -0.3f) continue; var o = h.On(a, 0.600f, 0.010f - 0.002f * k); var e = h.On(a + 0.10f * (i % 2 * 2 - 1), 0.524f - 0.034f * k, 0.026f); h.Petal(k == 0 ? gold : k == 1 ? orange : red, o, (e - o).normalized, h.Out(a, 0.56f), (e - o).magnitude, 0.028f, 0.10f, -0.22f, 0.80f, k == 0 ? red : -1, 5, 7, 0.0026f); } });
            h.Arms(m => { var b = h.Bracer(m, 0.0390f, 0.0305f); b.Relief(red, ShShift(Tongue(0.024f, 0.134f, 0.004f), 0, 0.006f), 0.0050f, 0.004f, 0.002f, 0.001f, gold, P2(0, 0.05f)); b.Relief(gold, ShShift(Tongue(0.014f, 0.092f, -0.004f), 0, 0.010f), 0.0080f, 0.004f, 0.002f, 0.001f, orange, P2(0, 0.045f)); HvCrack(b, black, lava, 0.0018f, 0.030f, 0.020f, 0.024f, 0.050f, 0.034f, 0.080f); });
            h.Shins(m => { var b = h.Greave(m); b.Relief(red, ShShift(Tongue(0.024f, 0.176f, 0.004f), 0, 0.010f), 0.0050f, 0.004f, 0.0045f, 0.001f, gold, P2(0, 0.07f)); b.Relief(gold, ShShift(Tongue(0.014f, 0.120f, -0.004f), 0, 0.014f), 0.0080f, 0.004f, 0.0045f, 0.001f, orange, P2(0, 0.055f)); });
        }

        // ---- the pD Armor

        /// <summary>"Armaw? xD" is all that was ever written about it. So: an armour that is a maw. It laughs with its eyes squeezed shut, and what looks like sleeves are two more of them, which have each got hold of an arm. It came out of the parasites' chambers and thinks all of this is very funny.</summary>
        [Armour("pD Armor")] private static void HvMawDress(Person p, Gear r) => HvSoft(p, Stuff.Leather, 0xB04A4E, 0x8A2A30, 0xE8C8C0, 0x7A3A3C, 0x6A2A2C, 0x9A5A58);
        [Relic("pD Armor", 0.55f)] private static void HvMaw(Forge g) => HvStand(g, HvMawWork, 0.705f, 34000); [Plates("pD Armor")] private static void HvMawOn(Forge g, Person p) => HvWear(g, p, HvMawWork, 13000);
        private static void HvMawWork(HvSmith h)
        {
            var g = h.G; int skin = g.Mat(Stuff.Slime, 0xE07078), skin2 = g.Mat(Stuff.Slime, 0xC04850), deep = g.Mat(Stuff.Slime, 0x8E1E28), gum = g.Mat(Stuff.Slime, 0xF498A0), throat = g.Mat(Stuff.Slime, 0x4A0810), tooth = g.Mat(Stuff.Bone, 0xFFF6E8), tongue = g.Mat(Stuff.Slime, 0xF05A78), ink = g.Mat(Stuff.Slime, 0x5A0E18), wart = g.Mat(Stuff.Slime, 0xF8B4B4), eye = g.Mat(Stuff.Eye, 0xF4ECE0), pupil = g.Mat(Stuff.Eye, 0x280408), vein = g.Mat(Stuff.Slime, 0xA82C38);
            void Cross(ShSurf f, float x, float y, float s, float lift, float w) { foreach (float d in HvSides) { f.Line(ink, new[] { P2(x - s, y - s * d), P2(x, y), P2(x + s, y + s * d) }, w, w * 0.9f, lift, false, Statue.Circle6, t => 0.55f + 0.6f * Sn(t * 3.1f)); } f.Line(gum, new[] { P2(x - s * 1.35f, y + s * 1.5f), P2(x, y + s * 1.95f), P2(x + s * 1.35f, y + s * 1.5f) }, w * 1.1f, w * 0.9f, lift - 0.001f, false, Statue.Circle6, t => 0.4f + 0.8f * Sn(t * 3.1f)); }
            h.Trunk(() =>
            {
                foreach (var f in new[] { h.Front, h.Back }) { f.Form = (x, y) => 0.0060f + 0.010f * Bell(y, 0.690f, 0.080f) + 0.0016f * Sn(x * 120 + Sn(y * 90)) * Sn(y * 110); f.Relief(skin, HvTrunk.Cut(90), 0.0050f, 0.004f, 0, 0, skin2, P2(0, 0.7f), false, -0.010f, null, h.Stand ? 18 : 11); }
                var s = h.Front;
                // x D: the eyes shut tight, the mouth a D lying on its back
                foreach (float m in HvSides) Cross(s, m * 0.046f, 0.768f, 0.0155f, 0.0042f, 0.0066f);
                var mouth = ShEdge(60, false, -0.092f, 0.722f, -0.092f, 0.722f, 0, 0.732f, 0.092f, 0.722f, 0.092f, 0.722f, 0.082f, 0.676f, 0.050f, 0.638f, 0, 0.622f, -0.050f, 0.638f, -0.082f, 0.676f); s.Relief(throat, mouth, 0.0010f, 0.002f, 0.0050f, 0, throat, P2(0, 0.690f), false, -0.002f, null, 6); s.Line(gum, mouth, 0.0085f, 0.0090f, 0.0040f, true, Statue.Circle8, t => 1 + 0.10f * Sn(t * 70)); s.Relief(tongue, ShEdge(36, true, 0, 0.668f, 0.012f, 0.676f, 0.034f, 0.670f, 0.044f, 0.656f, 0.030f, 0.640f, 0, 0.632f), 0.0080f, 0.008f, 0.0055f, 0.003f, deep, P2(0, 0.655f)); s.Line(deep, new[] { P2(0, 0.672f), P2(0, 0.640f) }, 0.0016f, 0.0010f, 0.0155f, false, Statue.Edge4);
                for (int i = 0; i < 10; i++) { float x = -0.078f + 0.156f * i / 9f, y = 0.7225f + 0.0085f * (1 - x * x / 0.0085f) * 0.9f; s.Relief(tooth, ShShift(ShEdge(16, true, 0, 0.004f, 0.0076f, 0.004f, 0.0078f, -0.010f, 0.0050f, -0.0185f, 0, -0.0195f), x, y, 0, i == 0 || i == 9 ? 0.75f : 1), 0.0072f, 0.0035f, 0.0060f, 0.001f, tooth); if (i > 1 && i < 8) { float yy = 0.6225f + 0.030f * (float)Math.Pow(Math.Abs(x) / 0.058f, 2.0); s.Relief(tooth, ShShift(ShEdge(12, true, 0, 0.0135f, 0.0056f, 0.0120f, 0.0064f, 0, 0.0056f, -0.004f, 0, -0.004f), x, yy + 0.004f, -x * 7), 0.0062f, 0.003f, 0.0060f, 0.001f, tooth); } }
                foreach (float m in HvSides) { for (int i = 0; i < 2; i++) { s.Curl(vein, t => P2(m * (0.098f - 0.010f * i + 0.016f * t), 0.742f - 0.012f * i + 0.026f * Sn(t * 2.4f)), 0.0030f, 0.0026f, 0.004f, t => 1.1f - 0.6f * t); } s.Stud(wart, m * 0.108f, 0.650f, 0.0075f, 0.0055f, 0.004f); s.Stud(wart, m * 0.094f, 0.628f, 0.0055f, 0.0045f, 0.004f); s.Stud(wart, m * 0.022f, 0.792f, 0.0042f, 0.0035f, 0.004f); s.Relief(gum, ShShift(ShRound(16, 0.0125f, 0.0075f), m * 0.084f, 0.748f), 0.0016f, 0.004f, 0.0046f, 0.001f, gum); }
                // behind: the parasite's own spine and an eye it keeps open
                for (int i = 0; i < 6; i++) h.Back.Relief(i % 2 == 0 ? skin2 : gum, ShShift(ShRound(16, 0.0210f - 0.0015f * i, 0.0130f), 0, 0.780f - 0.030f * i), 0.0085f, 0.008f, 0.004f, 0.004f, deep); { var e = h.Back.P(-0.056f, 0.735f, 0.002f); g.Eye(eye, ink, pupil, skin2, e, h.Back.N(-0.056f, 0.735f), 0.0170f); } foreach (var (x, y) in new[] { (0.056f, 0.760f), (0.070f, 0.690f), (-0.070f, 0.670f), (0.044f, 0.650f) }) h.Back.Stud(wart, x, y, 0.0085f, 0.0065f, 0.004f);
            });
            h.Bone(Chest, () => { var c = g.Clay(skin2, 0.0090f); for (int i = 0; i < 9; i++) { float a = i * Tau / 9; c.Lumps.Add(Ball(V(Sn(a) * 0.062f, 0.830f, -0.012f + Cs(a) * 0.059f), V(0.0200f, 0.0160f, 0.0190f), Chest, 0.006f)); } c.Shown = true; });
            h.Shoulders(m =>
            {
                // a head that has swallowed the arm as far as it could
                int A = m > 0 ? RArm : LArm; var a = M(h.Arm, m); var e = M(h.Elbow, m); var d = (e - a).normalized; var c = g.Clay(skin, 0.0078f); c.Shown = true; c.Lumps.Add(Ball(a + V(m * 0.012f, 0.012f, 0), V(0.066f, 0.060f, 0.068f), A, 0.02f)); c.Lumps.Add(Cone(a + d * 0.020f, a + d * 0.074f, 0.056f, 0.054f, A, 0.03f)); c.Lumps.Add(Cut(Cone(a + d * 0.060f, a + d * 0.16f, 0.036f, 0.060f, A), 0.006f));
                var x = Statue.Unit(Vector3.Cross(d, Vector3.forward), Vector3.right); var z = Vector3.Cross(x, d); var o = a + d * 0.086f; g.S.Loft(gum, Curve(g.N(30), t => { float w = t * Tau; return o + (x * Sn(w) + z * Cs(w)) * 0.0505f; }), t => Vector2.one * 0.0098f * (1 + 0.09f * Sn(t * 60)), Statue.Circle8, d, One(A), false, 150); for (int i = 0; i < 12; i++) { float w = (i + 0.5f) * Tau / 12; var r = x * Sn(w) + z * Cs(w); g.Horn(tooth, o + r * 0.0470f + d * 0.002f, (d * 0.9f - r * 0.10f).normalized, -r * 0.55f, 0.030f, 0.0068f, 0, 7); }
                // its face looks outward: laughing too
                var pad = h.Pad(m, 0.0800f, 0.62f, 0.05f); pad.Scale = V(0.98f, 0.92f, 1.0f); foreach (float s in HvSides) Cross(pad, s * 0.026f, 0.010f, 0.0105f, 0.0010f, 0.0050f); foreach (float s in HvSides) pad.Relief(gum, ShShift(ShRound(14, 0.0090f, 0.0055f), s * 0.044f, -0.012f), 0.0014f, 0.003f, 0, 0.001f, gum);
                for (int i = 0; i < 3; i++) { float s = i - 1; var r = pad.P(s * 0.022f, 0.044f - 0.006f * Math.Abs(s), -0.006f); int k = i; float l = i == 1 ? 0.078f : 0.056f; var tip = Curve(g.N(10), t => r + V(m * (0.020f * t + 0.022f * t * t), l * (t - 0.32f * t * t), s * 0.034f * t) + V(0, 0, 0.007f * Sn(t * 5 + k))); g.Tube(skin2, tip, t => 0.0092f * (1.05f - 0.62f * t), 8); g.Ball(eye, tip[tip.Count - 1] + V(0, 0.004f, 0), 0.0090f); ShDome(g, pupil, tip[tip.Count - 1] + V(m * 0.0050f, 0.006f, 0.0060f), V(m * 0.5f, 0.2f, 0.75f).normalized, 0.0040f, 0.0020f, 8); }
            });
            h.Skirt(() =>
            {
                for (int i = 0; i < 15; i++) { float a = i * Tau / 15, l = 0.100f + 0.050f * R01(i, 0.618f); int k = i; g.Tube(i % 3 == 0 ? skin : i % 3 == 1 ? skin2 : deep, Curve(g.N(10), t => h.On(a + 0.13f * Sn(t * 5 + k), 0.606f - l * t, 0.012f + 0.018f * t + 0.010f * Sn(t * 2.6f))), t => 0.0165f * (1.05f - 0.82f * t), 8); if (h.Stand || i % 2 == 0) for (int j = 0; j < 3; j++) { float t = 0.30f + 0.20f * j; ShDome(g, wart, h.On(a + 0.13f * Sn(t * 5 + k), 0.606f - l * t, 0.012f + 0.018f * t + 0.010f * Sn(t * 2.6f) + 0.0165f * (1.05f - 0.82f * t) * 0.85f), h.Out(a, 0.56f), 0.0046f - 0.0008f * j, 0.0030f, 7, false, 2); } }
                var c = g.Clay(gum, 0.0085f); for (int i = 0; i < 18; i++) { float a = i * Tau / 18; c.Lumps.Add(Ball(h.On(a, 0.602f, 0.010f), V(0.0185f, 0.0135f, 0.0185f), Hips, 0.008f)); } c.Shown = true;
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0365f, 0.0290f); for (int i = 0; i < 6; i++) b.Stud(i % 2 == 0 ? wart : skin, 0.026f * Sn(i * 2.4f), b.Long * (0.12f + 0.15f * i), 0.0080f, 0.0055f, 0.001f); });
        }
    }
}
