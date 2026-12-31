using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Heavy armours of sets, second part: the tormentor's, the fairies', the slayer's, the discoverer's and the pirate king's.
    public static partial class Sculptor
    {
        private static Vector2[] HvMirror(Vector2[] o, bool turn) => ShShift(o, 0, 0, 0, 1, turn);
        /// <summary>A demon's face, about 1 high round 0, looking toward +z: brow, nose, cheeks, a jaw full of teeth. open: how far the mouth.</summary>
        private static void HvDemon(HvSmith h, int skin, int eye, int tooth, int dark, Vector3 at, Turn q, float k, float open = 0.10f, float grin = 1, bool full = true)
        {
            var g = h.G; h.In(at, q, k, () =>
            {
                var c = g.Clay(skin, 0.045f); c.Shown = true; var L = c.Lumps; int b = g.Bone; L.Add(Ball(V(0, 0.16f, -0.10f), V(0.40f, 0.40f, 0.34f), b, 0.05f)); L.Add(Ball(V(0, -0.10f, 0.02f), V(0.27f, 0.28f, 0.28f), b, 0.08f)); L.Add(Cone(V(0, 0.16f, 0.26f), V(0, -0.02f, 0.37f), 0.055f, 0.085f, b, 0.05f)); L.Add(Ball(V(0, -0.36f - open, 0.10f), V(0.17f, 0.12f, 0.20f), b, 0.06f)); L.Add(Cone(V(0, 0.42f, 0.20f), V(0, 0.18f, 0.30f), 0.05f, 0.04f, b, 0.05f));
                foreach (float m in HvSides) { L.Add(Cone(V(m * 0.05f, 0.17f, 0.31f), V(m * 0.33f, 0.31f, 0.14f), 0.065f, 0.055f, b, 0.04f)); L.Add(Ball(V(m * 0.25f, -0.03f, 0.16f), V(0.11f, 0.08f, 0.12f), b, 0.05f)); L.Add(Ball(V(m * 0.065f, -0.03f, 0.33f), V(0.055f, 0.045f, 0.06f), b, 0.03f)); L.Add(Cut(Ball(V(m * 0.155f, 0.115f, 0.30f), V(0.095f, 0.055f, 0.12f), b, 0, Turn.Roll(m * 0.38f)), 0.02f)); L.Add(Cone(V(m * 0.28f, -0.10f, 0.02f), V(m * 0.12f, -0.40f - open, 0.12f), 0.075f, 0.06f, b, 0.05f)); }
                L.Add(Cut(Ball(V(0, -0.245f - open * 0.5f, 0.30f), V(0.19f * grin, 0.055f + open * 0.62f, 0.26f), b), 0.02f)); var d = g.Clay(dark, 0.07f); d.Lumps.Add(Ball(V(0, -0.22f - open * 0.5f, 0.02f), V(0.20f, 0.10f + open * 0.5f, 0.16f), b)); d.Shy = true;
                foreach (float m in HvSides) h.Shard(eye, V(m * 0.085f, 0.078f, 0.275f), V(m * 0.95f, 0.36f, -0.22f).normalized, Vector3.up, 0.155f, 0.036f, 0.9f, 0.4f, 6, 0.2f);
                if (full) { for (int i = 0; i < 6; i++) { float u = (i - 2.5f) / 2.5f, l = Math.Abs(i - 2.5f) is float w && w > 1 && w < 2 ? 0.115f : 0.065f; g.Horn(tooth, V(u * 0.155f * grin, -0.185f - 0.02f * u * u, 0.30f - 0.12f * u * u), Vector3.down, V(0, 0, 0.1f), l + open * 0.35f, 0.026f, 0, 6); if (i > 0 && i < 5) g.Horn(tooth, V(u * 0.140f * grin, -0.310f - open, 0.275f - 0.10f * u * u), Vector3.up, Vector3.zero, 0.055f + open * 0.35f, 0.022f, 0, 6); } }
            });
        }
        /// <summary>A ram's horn that rolls itself up beside a head. m: which side.</summary>
        private static void HvRam(HvSmith h, int slot, Vector3 at, float m, float size, float thick, float turns = 1.15f, float lean = 0.42f, float rise = 0.25f) => h.G.Tube(slot, Curve(h.G.N(26), t => { float a = -1.9f + turns * Tau * t, r = size * (1.02f - 0.62f * t); return at + V(m * (size * 0.55f + lean * size * 1.6f * t), -Cs(a) * r * 0.86f + rise * size, -Sn(a) * r - size * 0.55f); }), t => thick * (1.05f - 0.88f * t) * (1 + 0.10f * Sn(t * 78)), 9);

        // ---- the Tormentor's Chainmail

        /// <summary>Sewn together from what its victims wore: a knight's plate, a monk's linen, a guard's yellow silk, somebody's good coat. The mail between them is still hot. On one shoulder the tormentor himself, on the other the visor of the last one.</summary>
        [Armour("HPaladinST2")] private static void HvTormentDress(Person p, Gear r) => HvSoft(p, Stuff.Scale, 0x96301A, 0x6A2412, 0x3A1A10, 0x4A1C14, 0x3A2418, 0x4A4044);
        [Relic("HPaladinST2", 0.55f)] private static void HvTorment(Forge g) => HvStand(g, HvTormentWork, 0.690f); [Plates("HPaladinST2")] private static void HvTormentOn(Forge g, Person p) => HvWear(g, p, HvTormentWork, 12000);
        private static void HvTormentWork(HvSmith h)
        {
            var g = h.G; h.Base(1, Stuff.Scale, 0x8C2A16, 1, 0.24f);
            int mail = g.Mat(Stuff.Scale, 0x9E3218, 1, 0, 0.24f), red = g.Mat(Stuff.Chitin, 0xB02A12), skin = g.Mat(Stuff.Hide, 0xB42814), dark = g.Mat(Stuff.Leather, 0x180806), iron = g.Mat(Stuff.Chitin, 0x7A7F8A), hide = g.Mat(Stuff.Leather, 0xA06838), linen = g.Mat(Stuff.Cloth, 0xD8C6A0), silk = g.Mat(Stuff.Cloth, 0xE0A018), coat = g.Mat(Stuff.Cloth, 0x34405C), gold = g.Mat(Stuff.Gold, 0xD89A2C), horn = g.Mat(Stuff.Horn, 0xE4D0A0), thread = g.Mat(Stuff.Bone, 0xF0E2C0), hot = g.Mat(Stuff.Glow, 0xFF5A10, 1, 1.0f), eye = g.Mat(Stuff.Glow, 0xFFD020, 1, 1.1f), chain = g.Mat(Stuff.Steel, 0x6E6A70), rust = g.Mat(Stuff.Chitin, 0x6A2A14);
            void Patch(ShSurf f, int slot, float high, bool torn, params float[] xy) { var o = new Vector2[xy.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = P2(xy[2 * i], xy[2 * i + 1]); f.Relief(slot, o, high, 0.0018f, 0.0016f, 0.0016f, slot, null, slot == iron); for (int i = 0; i < o.Length; i++) { var a = o[i]; var b = o[(i + 1) % o.Length]; float l = (b - a).magnitude; h.Stitch(f, thread, new[] { a, b }, Math.Max(2, (int)(l / (h.Stand ? 0.0115f : 0.0145f))), 0.0056f, h.Stand ? 0.0010f : 0.0014f, high + 0.0010f); } }
            h.Trunk(() =>
            {
                h.Front.Plate(mail, -1); h.Back.Plate(mail, -1); var f = h.Front; f.Line(rust, HvTrunk.Cut(), 0.0034f, 0.0040f, 0, true, Statue.Circle6);
                Patch(f, iron, 0.0040f, true, 0.018f, 0.790f, 0.072f, 0.800f, 0.086f, 0.756f, 0.070f, 0.724f, 0.022f, 0.734f); Patch(f, linen, 0.0026f, true, -0.020f, 0.792f, -0.066f, 0.802f, -0.082f, 0.764f, -0.040f, 0.742f, -0.014f, 0.756f); Patch(f, silk, 0.0024f, true, -0.034f, 0.738f, -0.090f, 0.744f, -0.120f, 0.708f, -0.092f, 0.676f, -0.046f, 0.690f); Patch(f, hide, 0.0032f, true, 0.028f, 0.722f, 0.078f, 0.716f, 0.118f, 0.722f, 0.116f, 0.672f, 0.060f, 0.660f, 0.030f, 0.676f); Patch(f, coat, 0.0024f, true, -0.024f, 0.680f, -0.082f, 0.668f, -0.112f, 0.650f, -0.100f, 0.614f, -0.032f, 0.616f); Patch(f, red, 0.0036f, true, 0.010f, 0.664f, 0.056f, 0.652f, 0.100f, 0.656f, 0.094f, 0.616f, 0.020f, 0.610f);
                Patch(h.Back, hide, 0.0032f, true, -0.070f, 0.790f, 0.010f, 0.780f, 0.004f, 0.716f, -0.080f, 0.724f); Patch(h.Back, linen, 0.0026f, true, 0.020f, 0.784f, 0.080f, 0.760f, 0.086f, 0.700f, 0.014f, 0.706f); Patch(h.Back, iron, 0.0040f, true, -0.060f, 0.704f, 0.020f, 0.696f, 0.030f, 0.634f, -0.066f, 0.640f);
                foreach (var q in new[] { P2(0.004f, 0.716f), P2(-0.006f, 0.662f), P2(0.006f, 0.755f) }) HvCrack(f, dark, hot, 0.0016f, q.x, q.y, q.x + 0.006f, q.y - 0.012f, q.x - 0.004f, q.y - 0.022f, q.x + 0.003f, q.y - 0.034f);
                // a ring with thorns holds the chains
                var at = f.P(0, 0.728f, 0.012f); g.Ring(gold, at, V(0, 0.10f, 1).normalized, 0.0230f, 0.0036f); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; h.Shard(gold, at + V(Sn(a), Cs(a), 0) * 0.0240f, V(Sn(a), Cs(a), 0.25f).normalized, Vector3.forward, 0.018f, 0.0042f, 0.9f, 0.2f); }
                foreach (float m in HvSides) { h.Links(chain, at + V(m * 0.018f, 0.014f, 0), f.P(-m * 0.066f, 0.808f, 0.006f), 0.004f, 0.0075f); h.Links(chain, at + V(m * 0.016f, -0.016f, 0), f.P(-m * 0.108f, 0.640f, 0.010f), 0.010f, 0.0075f); h.Links(chain, h.Back.P(m * 0.066f, 0.806f, 0.005f), h.Back.P(-m * 0.090f, 0.640f, 0.006f), 0.006f, 0.0075f); }
                h.Collar(rust, -1, 0.826f, 0.862f, 0.058f, 0.066f); for (int i = 0; i < 11; i++) { float a = i * Tau / 11; var d = V(Sn(a), 0, Cs(a)); h.Shard(gold, V(d.x * 0.066f, 0.848f, -0.012f + d.z * 0.062f), (d + V(0, 0.45f, 0)).normalized, Vector3.up, 0.030f, 0.0052f, 0.9f, 0.2f); }
            });
            h.Shoulder(1, () =>
            {
                // the tormentor looks out over the right shoulder
                var p = h.Pad(1, 0.0790f, 0.80f, 0.14f); h.Lames(p, red, gold, 3, -0.030f, -0.112f, t => 0.082f - 0.018f * t, 0, 0.0036f, 0.008f, 0.3f, 0.0022f); var c = p.P(0.010f, 0.012f, -0.006f); var q = HvSmith.Face(V(0.55f, 0.34f, 0.76f), Vector3.up); p.Relief(red, ShRound(20, 0.074f, 0.060f), 0.004f, 0.004f, 0.001f, 0.002f, rust); HvDemon(h, skin, eye, horn, dark, c + V(0.012f, 0.026f, 0.010f), q, 0.108f, 0.10f, 1.05f);
                h.In(c + V(0.012f, 0.050f, 0.006f), q, 1, () => { foreach (float m in HvSides) HvRam(h, horn, V(m * 0.022f, 0.002f, 0.004f), m, 0.030f, 0.0120f, 1.05f, 0.45f, 0.2f); });
            });
            h.Shoulder(-1, () =>
            {
                // the visor of somebody who came to stop him, cut in half and riveted on
                var p = h.Pad(-1, 0.0780f, 0.86f, 0.10f); h.Lames(p, mail, rust, 3, -0.020f, -0.112f, t => 0.078f - 0.016f * t, 0, 0.0030f, 0.010f, 0.3f, 0.0020f); p.Form = (x, y) => 0.016f * Bell(x, 0.006f, 0.030f) + 0.006f * Bell(y, 0, 0.03f); p.Relief(iron, ShEdge(40, false, 0.010f, 0.074f, 0.050f, 0.064f, 0.080f, 0.030f, 0.084f, -0.010f, 0.050f, -0.046f, 0.006f, -0.064f, 0.006f, -0.064f, -0.044f, -0.040f, -0.072f, -0.006f, -0.064f, 0.036f, -0.034f, 0.062f), 0.0046f, 0.0036f, 0.004f, 0.002f, iron, P2(0, 0), false, -0.004f, null, 7);
                p.Line(dark, new[] { P2(-0.050f, 0.014f), P2(-0.026f, 0.021f), P2(0.004f, 0.026f), P2(0.034f, 0.022f), P2(0.062f, 0.014f) }, 0.0060f, 0.0014f, 0.0110f, false, ShBar); foreach (float s in HvSides) for (int i = 0; i < 4; i++) p.Stud(dark, 0.004f + s * (0.012f + 0.010f * i), -0.014f - 0.009f * (i & 1), 0.0032f, 0.0008f, 0.0108f);
                p.Line(gold, new[] { P2(0.005f, 0.066f), P2(0.005f, 0.026f), P2(0.005f, -0.058f) }, 0.0036f, 0.0040f, 0.0082f, false, ShRoof); p.Scar(dark, chain, -0.030f, 0.056f, -0.052f, -0.024f, 0.0022f); p.Scar(dark, chain, -0.018f, 0.050f, -0.036f, -0.036f, 0.0018f); HvCrack(p, dark, hot, 0.0018f, 0.060f, 0.040f, 0.044f, 0.020f, 0.056f, 0.002f, 0.040f, -0.022f); foreach (var q in new[] { P2(0.060f, 0.040f), P2(0.066f, -0.016f), P2(-0.050f, 0.036f), P2(-0.056f, -0.014f) }) p.Stud(rust, q.x, q.y, 0.0050f, 0.004f, 0.008f);
            });
            h.Skirt(() =>
            {
                int[] cloths = { mail, hide, mail, coat, mail, linen, mail, silk }; for (int i = 0; i < 8; i++) { float a = (i + 0.5f) * Tau / 8, long_ = i % 2 == 0 ? 0.140f : 0.112f; int k = i; h.Skin(cloths[i], 7, 7, (u, v) => { float x = 2 * u - 1, b = a + x * 0.43f * (1 - 0.20f * v), y = 0.596f - (long_ - 0.018f * Math.Abs(Sn(u * 12 + k)) - 0.020f * x * x) * v; return h.On(b, y, 0.007f + 0.016f * v + 0.003f * Sn(u * 9)); }, V(0, 0.55f, 0), i % 2 == 0 ? rust : -1, 0.0020f, 0.0018f); }
                // hooks on chains
                foreach (float a in new[] { 0.75f, 1.55f, -0.62f, -1.45f, 2.5f, -2.3f }) { var o = h.On(a, 0.590f, 0.016f); float l = 0.100f + 0.035f * Sn(a * 5); var e = h.On(a, 0.590f - l, 0.036f); h.Links(chain, o, e, 0, 0.0080f); g.Tube(iron, Curve(g.N(12), t => e + V(0.014f * Sn(t * 4.4f), -0.006f - 0.016f * (1 - Cs(t * 4.4f)) * 0.9f, 0.002f)), t => 0.0034f * (1.05f - 0.85f * t * t), 6); }
                var bt = g.Clay(g.Mat(Stuff.Leather, 0x3A1C10), 0.0085f); bt.Lumps.Add(Band(V(0, 0.598f, 0), 0.0960f * h.W, 0.0790f * h.D, 0.0125f, 0.0045f, Hips)); h.Jewel(gold, eye, h.On(0, 0.598f, 0.016f), Vector3.forward, 0.0105f, 0.010f, 8);
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0390f, 0.0310f); b.Tube(m > 0 ? red : iron, rust, 0.006f, b.Long * 0.90f, 0.001f); for (int i = 0; i < 3; i++) h.Shard(gold, b.P(0, 0.030f + 0.034f * i, 0.002f), b.N(0, 0.05f), Vector3.up, 0.024f, 0.0062f, 0.9f, 0.2f); });
        }

        // ---- the Fairy Plate and the older one

        /// <summary>A flower with leaves of its own body: rings of petals and a heart.</summary>
        private static void HvBloom(HvSmith h, Vector3 at, Vector3 n, float r, int petals, int[] slots, int heart, int rings = 2, float cup = 0.5f, float point = 0.5f)
        {
            var q = HvSmith.Face(n, Vector3.up); for (int k = 0; k < rings; k++) for (int i = 0; i < petals; i++) { float a = (i + 0.5f * k) * Tau / petals, s = 1 - 0.30f * k; var d = q * V(Sn(a), Cs(a), 0); h.Petal(slots[k % slots.Length], at + d * (r * 0.10f) + n * (0.0016f + r * 0.09f * k), (d + n * (0.22f + cup * 0.5f * k)).normalized, n, r * s, r * 0.36f * s, 0.25f, 0.30f, point, -1, 5, 6, 0.0010f); }
            h.G.Ball(heart, at + n * (r * 0.20f), r * 0.17f); if (!h.G.Fine) return; for (int i = 0; i < 6; i++) { float a = i * Tau / 6 + 0.3f; var d = q * V(Sn(a), Cs(a), 0); h.G.Tube(heart, at + n * r * 0.15f, at + n * r * 0.42f + d * r * 0.20f, r * 0.020f, r * 0.012f, 4); ShBead(h.G, heart, at + n * r * 0.44f + d * r * 0.21f, r * 0.045f); }
        }
        /// <summary>One wing of a butterfly, its root at 0, reaching out by its outline; laid at a place with its face toward face.</summary>
        private static void HvFlutter(HvSmith h, Vector3 at, Vector3 out_, Vector3 face, float m, Vector2[] edge, float k, int skin, int inner, int vein, int dot, int[][] veins, float bend = 0.10f, float rim = 0.030f)
        {
            // as a board, seen from in front; behind it the same again
            var g = h.G; var z = Statue.Unit(face - out_ * Vector3.Dot(face, out_), Vector3.forward); var x = -out_ * 1; if (m > 0) x = out_; var q = new Turn(x, Vector3.Cross(z, x), z); var o = HvMirror(edge, m > 0); h.In(at, q, k, () =>
            {
                float c = g.C; var b = new ShBoard(g, o, 0, 0, (px, py) => bend * px * px - 0.05f * py * py) { Mid = Vector2.zero }; Vector2 mid = Vector2.zero; foreach (var e in o) mid += e; b.Mid = mid / o.Length; b.Face(skin, 0.006f, 0, 1, 5); b.Face(skin, -0.006f, 0, 1, 5); b.Rim(vein, rim, 0.014f, 0); foreach (float s in new[] { 0.010f }) b.Face(inner, s, 0, 0.62f, 3); g.C = c;
                foreach (var v in veins) { var p = new Vector2[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = P2(v[2 * i] * 0.01f * (m > 0 ? -1 : 1), v[2 * i + 1] * 0.01f); b.Line(vein, p, rim * 0.67f, 0.012f, 0.008f, false, Statue.Edge4, t => 1.2f - 0.7f * t); b.Line(vein, p, rim * 0.67f, -0.012f, -0.008f, false, Statue.Edge4, t => 1.2f - 0.7f * t); }
                if (dot >= 0) for (int i = 0; i < o.Length; i += 3) { var e = Vector2.Lerp(o[i], b.Mid, 0.10f); if (e.magnitude < 0.35f) continue; ShDome(g, dot, b.P(e.x, e.y, 0.010f), Vector3.forward, 0.026f, 0.010f, 6, false, 2); ShDome(g, dot, b.P(e.x, e.y, -0.010f), Vector3.back, 0.026f, 0.010f, 6, false, 2); }
            });
        }
        private static readonly int[][] HvVeinsUp = { new[] { 0, 0, 40, 34, 92, 72 }, new[] { 0, 0, 50, 22, 104, 40 }, new[] { 0, 0, 48, 8, 92, 8 }, new[] { 0, 0, 34, -4, 68, -14 } }, HvVeinsLow = { new[] { 0, 0, 38, -8, 70, -16 }, new[] { 0, 0, 32, -24, 58, -50 }, new[] { 0, 0, 18, -34, 30, -66 } };

        /// <summary>A gift of the fairies who dwell in the realm: petals of enamel, a great pink blossom over the heart, and butterflies big as bucklers that have settled on the shoulders and mean to stay.</summary>
        [Armour("PaladinST2")] private static void HvFairyDress(Person p, Gear r) { HvDress(p, 0xE07A18, 0x8A2AB0); p.Legs = Read.Plain(0x5A2A6A); }
        [Relic("PaladinST2", 0.55f)] private static void HvFairy(Forge g) => HvStand(g, HvFairyWork); [Plates("PaladinST2")] private static void HvFairyOn(Forge g, Person p) => HvWear(g, p, HvFairyWork, 13000);
        private static void HvFairyWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0xE05400); h.Base(7, Stuff.Chitin, 0xF0A8F0); h.Base(1, Stuff.Scale, 0x7A2A92, 1, 0.24f); h.BareShoulders();
            int orange = g.Mat(Stuff.Chitin, 0xEE5C00), amber = g.Mat(Stuff.Chitin, 0xF89410), purple = g.Mat(Stuff.Chitin, 0x7E22A4), violet = g.Mat(Stuff.Chitin, 0xA83CC8), pink = g.Mat(Stuff.Leaf, 0xF45CE0, 1, 0.12f), pale = g.Mat(Stuff.Leaf, 0xFCC6F6, 1, 0.12f), wing = g.Mat(Stuff.Chitin, 0xF05A00, 1, 0.15f), wing2 = g.Mat(Stuff.Chitin, 0xFF9A14, 1, 0.18f), vein = g.Mat(Stuff.Chitin, 0x2E0C3A), dot = g.Mat(Stuff.Glow, 0xFFE0FA, 1, 0.3f), heart = g.Mat(Stuff.Glow, 0xFFD848, 1, 0.8f), green = g.Mat(Stuff.Leaf, 0x5AA040), dust = g.Mat(Stuff.Glow, 0xFFB0F4, 1, 1.0f);
            h.Trunk(() =>
            {
                h.Front.Plate(purple, amber, HvTrunk.Cut(point: 0.016f)); h.Back.Plate(purple, amber);
                // petals from the waist upward, like a calyx
                foreach (var f in new[] { h.Front, h.Back }) for (int k = 0; k < 2; k++) for (int i = 0; i < 5; i++) { float x = (i - 2f) * 0.046f + (k == 1 ? 0 : 0.012f * Math.Sign(i - 2)), top = (k == 0 ? 0.752f : 0.704f) - 0.006f * Math.Abs(i - 2), low = 0.608f; f.Relief(k == 0 ? orange : amber, ShShift(ShEdge(22, true, 0, top - low, 0, top - low, 0.019f, (top - low) * 0.68f, 0.022f, (top - low) * 0.36f, 0.012f, 0), x, low), 0.0036f + 0.0016f * k, 0.003f, 0.0030f, 0.0024f, vein); f.Line(k == 0 ? amber : orange, new[] { P2(x, low + 0.004f), P2(x, top - 0.012f) }, 0.0012f, 0.0028f, 0.0060f + 0.0030f * k, false, Statue.Edge4); }
                HvBloom(h, h.Front.P(0, 0.738f, 0.008f), h.Front.N(0, 0.745f), 0.050f, 7, new[] { pink, pale }, heart, 2); foreach (float m in HvSides) for (int i = 0; i < 2; i++) h.Petal(green, h.Front.P(m * 0.020f, 0.752f - 0.020f * i, 0.005f), (h.Front.P(m * 0.085f, 0.775f - 0.040f * i, 0) - h.Front.P(m * 0.020f, 0.752f - 0.020f * i, 0)).normalized, h.Front.N(m * 0.05f, 0.75f), 0.064f, 0.012f, 0.08f, 0.3f, 0.8f, amber);
                // a collar of petals
                for (int i = 0; i < 10; i++) { float a = (i + 0.5f) * Tau / 10; if (Cs(a) > 0.86f) continue; var d = V(Sn(a), 0, Cs(a)); h.Petal(i % 2 == 0 ? violet : orange, V(d.x * 0.058f, 0.826f, -0.012f + d.z * 0.055f), (d * 0.45f + V(0, 1, 0)).normalized, d, 0.050f + 0.010f * Math.Max(0, -d.z), 0.021f, 0.35f, 0.2f, 0.5f, amber); }
            });
            var up = ShEdge(40, false, 0, 0.06f, 0.30f, 0.48f, 0.72f, 0.86f, 1.02f, 0.88f, 1.02f, 0.88f, 1.10f, 0.52f, 1.00f, 0.22f, 0.86f, -0.02f, 0.62f, -0.20f, 0.20f, -0.12f, 0, -0.04f); var low_ = ShEdge(36, false, 0, 0.04f, 0.34f, 0.02f, 0.70f, 0.02f, 0.84f, -0.22f, 0.72f, -0.52f, 0.50f, -0.64f, 0.40f, -0.90f, 0.40f, -0.90f, 0.30f, -0.66f, 0.12f, -0.36f, 0, -0.05f);
            h.Shoulders(m =>
            {
                var p = h.Pad(m, 0.0780f, 0.86f, 0.12f); h.Lames(p, orange, purple, 3, 0.020f, -0.110f, t => 0.080f - 0.014f * t, 0, 0.0034f, 0.006f, 0.4f, 0.0022f, x => 0.022f * (1 - Math.Abs(x))); var o = p.P(-0.004f, 0.040f, 0.005f);
                HvFlutter(h, o, V(m * 0.86f, 0.44f, -0.26f).normalized, V(-m * 0.30f, 0.30f, 1), m, up, 0.146f, wing, wing2, vein, dot, HvVeinsUp); HvFlutter(h, o + V(0, -0.006f, -0.004f), V(m * 0.90f, 0.05f, -0.42f).normalized, V(m * 0.40f, 0.10f, 1), m, low_, 0.120f, wing2, wing, vein, dot, HvVeinsLow);
                g.Loft(vein, Curve(g.N(9), t => o + V(m * 0.002f, 0.010f, 0.036f - 0.070f * t)), t => Vector2.one * 0.0072f * (0.35f + 1.0f * Sn(0.35f + t * 2.6f)) * (1 + 0.14f * Sn(t * 34)), Statue.Circle8, Vector3.up); ShBead(g, vein, o + V(m * 0.002f, 0.012f, 0.040f), 0.0070f); foreach (float s in HvSides) { g.Tube(vein, Curve(g.N(7), t => o + V(m * 0.002f + s * 0.016f * t, 0.016f + 0.034f * Sn(t * 1.7f), 0.043f + 0.018f * t)), t => 0.0011f, 4); ShBead(g, amber, o + V(m * 0.002f + s * 0.016f, 0.0498f, 0.061f), 0.0028f); }
            });
            h.Skirt(() => { for (int k = 1; k >= 0; k--) for (int i = 0; i < 9; i++) { float a = (i + 0.5f * k) * Tau / 9; var o = h.On(a, 0.598f, 0.007f - 0.002f * k); var e = h.On(a, k == 0 ? 0.500f : 0.462f, 0.024f); h.Petal(k == 0 ? (i % 2 == 0 ? violet : purple) : orange, o, (e - o).normalized, h.Out(a, 0.56f), (e - o).magnitude, 0.034f, 0.16f, -0.25f, 0.4f, amber); } });
            if (g.Fine) h.Shoulders(m => { for (int i = 0; i < 6; i++) { float a = i * 2.4f; ShBead(g, dust, V(m * (0.175f + 0.030f * Cs(a)), 0.880f + 0.034f * Sn(a * 1.3f), -0.02f + 0.045f * Sn(a)), 0.0018f + 0.0008f * (i % 2)); } });
            h.Arms(m => { var b = h.Bracer(m, 0.0385f, 0.0305f); for (int i = 0; i < 5; i++) { float x = (i - 2f) * 0.034f; var o = b.P(x, 0.020f, 0.002f); h.Petal(i % 2 == 0 ? orange : violet, o, (b.P(x, 0.120f, 0.012f) - o).normalized, b.N(x, 0.06f), 0.112f, 0.018f, 0.10f, 0.3f, 0.5f, amber); } });
            h.Shins(m => { var b = h.Greave(m); for (int i = 0; i < 3; i++) { float x = (i - 1f) * 0.030f; var o = b.P(x, 0.030f, 0.005f); h.Petal(i == 1 ? amber : purple, o, (b.P(x, 0.150f, 0.010f) - o).normalized, b.N(x, 0.09f), 0.140f, 0.020f, 0.06f, 0.3f, 0.5f, orange); } });
        }

        /// <summary>The first of its kind, from when the fairies still smithed in moonlight: long leaves of pale blue steel, bluebells that nod over the arms, and on the back the four wings of a dragonfly, which is what a Fairy thinks a knight lacks.</summary>
        [Armour("Legacy Fairy Plate")] private static void HvLegacyDress(Person p, Gear r) { HvDress(p, 0x9CC4DC, 0xD040C0); p.Legs = Read.Plain(0x5A7890); }
        [Relic("Legacy Fairy Plate", 0.55f)] private static void HvLegacy(Forge g) => HvStand(g, HvLegacyWork, 0.715f); [Plates("Legacy Fairy Plate")] private static void HvLegacyOn(Forge g, Person p) => HvWear(g, p, HvLegacyWork, 13000);
        private static void HvLegacyWork(HvSmith h)
        {
            var g = h.G; h.Base(6, Stuff.Chitin, 0x8AB8D4); h.Base(7, Stuff.Chitin, 0xD048C4); h.Base(1, Stuff.Scale, 0x5C86A4, 1, 0.20f); h.BareShoulders();
            int blue = g.Mat(Stuff.Chitin, 0x8CBCDA), deep = g.Mat(Stuff.Chitin, 0x4C7C9C), pale = g.Mat(Stuff.Chitin, 0xD4EEFA), rose = g.Mat(Stuff.Leaf, 0xE838D8, 1, 0.12f), rose2 = g.Mat(Stuff.Leaf, 0xF89AF0, 1, 0.12f), glass = g.Mat(Stuff.Chitin, 0x9ADCF6, 1, 0.20f), silver = g.Mat(Stuff.Steel, 0xC4D6E4), bell = g.Mat(Stuff.Leaf, 0x5A9CE0, 1, 0.12f), bell2 = g.Mat(Stuff.Leaf, 0x3A6EC0, 1), lamp = g.Mat(Stuff.Glow, 0xFFD0FA, 1, 1.0f), stem = g.Mat(Stuff.Leaf, 0x5E9A80);
            h.Trunk(() =>
            {
                h.Front.Plate(blue, silver, HvTrunk.Cut(point: 0.034f)); h.Back.Plate(blue, silver); var f = h.Front;
                // long leaves that grow from the point below up to the shoulders
                foreach (float m in HvSides) for (int i = 0; i < 4; i++) { float s = i; f.Relief(i % 2 == 0 ? pale : deep, ShEdge(26, false, m * (0.004f + 0.004f * s), 0.596f + 0.012f * s, m * (0.004f + 0.004f * s), 0.596f + 0.012f * s, m * (0.026f + 0.022f * s), 0.650f + 0.012f * s, m * (0.034f + 0.022f * s), 0.720f - 0.006f * s, m * (0.034f + 0.027f * s), 0.782f - 0.022f * s, m * (0.034f + 0.027f * s), 0.782f - 0.022f * s, m * (0.018f + 0.020f * s), 0.720f - 0.006f * s, m * (0.010f + 0.018f * s), 0.650f + 0.012f * s), 0.0050f - 0.0006f * i, 0.0045f, 0.0030f, 0.0010f, deep); h.Back.Relief(i % 2 == 0 ? pale : deep, ShEdge(26, false, m * 0.004f, 0.610f + 0.03f * s, m * 0.004f, 0.610f + 0.03f * s, m * (0.040f + 0.012f * s), 0.655f + 0.020f * s, m * 0.110f, 0.690f + 0.018f * s, m * 0.110f, 0.690f + 0.018f * s, m * 0.050f, 0.690f + 0.024f * s), 0.0034f, 0.003f, 0.0016f, 0.001f, deep); }
                // an orchid at the throat
                var at = f.P(0, 0.768f, 0.008f); var n = f.N(0, 0.765f); foreach (var (a, l, w, s) in new[] { (0f, 0.034f, 0.0100f, rose2), (1.15f, 0.040f, 0.0150f, rose), (-1.15f, 0.040f, 0.0150f, rose), (2.25f, 0.034f, 0.0095f, rose2), (-2.25f, 0.034f, 0.0095f, rose2) }) h.Petal(s, at, (V(Sn(a), Cs(a), 0) + n * 0.15f).normalized, n, l, w, 0.25f, 0.2f, 0.6f, pale); h.Petal(rose, at + n * 0.002f, V(0, -0.8f, 0.6f).normalized, n, 0.026f, 0.0110f, -0.4f, 0.5f, 0.2f, lamp); g.Ball(lamp, at + n * 0.006f, 0.0050f);
                g.Tube(stem, Curve(g.N(14), t => f.P(0.004f * Sn(t * 9), 0.752f - 0.150f * t, 0.0085f)), t => 0.0024f * (1.1f - 0.6f * t), 5);
                h.Collar(blue, silver, 0.826f, 0.874f, 0.058f, 0.070f, 0.55f, 5.73f, u => 0.60f + 0.40f * Math.Abs(Sn(u * 9.42f)), 0.0026f, 0.004f, 48);
            });
            // the wings: long, clear, with a dark spot near the end
            h.Bone(Chest, () =>
            {
                var long_ = ShEdge(34, false, 0, 0.03f, 0.40f, 0.10f, 0.92f, 0.105f, 1.0f, 0.03f, 0.96f, -0.05f, 0.62f, -0.105f, 0.24f, -0.07f, 0, -0.03f); int[][] veins = { new[] { 0, 0, 48, 5, 95, 3 }, new[] { 14, 0, 40, -5, 70, -8 }, new[] { 30, 3, 34, 9 }, new[] { 46, 4, 50, 10 }, new[] { 62, 4, 66, 10 }, new[] { 50, 4, 54, -8 }, new[] { 68, 4, 70, -7 }, new[] { 82, 4, 82, -5 } };
                foreach (float m in HvSides) { var o = V(m * 0.022f, 0.790f, -0.098f); HvFlutter(h, o, V(m * 0.82f, 0.52f, -0.42f).normalized, V(0, 0.30f, 1), m, long_, 0.300f, glass, glass, deep, -1, veins, 0.05f, 0.014f); HvFlutter(h, o - V(0, 0.034f, 0), V(m * 0.90f, -0.06f, -0.48f).normalized, V(0, 0.20f, 1), m, long_, 0.262f, glass, glass, deep, -1, veins, 0.05f, 0.014f); }
                for (int i = 0; i < 5; i++) { float y = 0.812f - 0.024f * i; g.Loft(i % 2 == 0 ? deep : silver, Curve(g.N(6), t => V(0.014f - 0.028f * t, y, h.Back.P(0, y, 0.006f).z)), t => new Vector2(0.0100f, 0.0085f) * (0.6f + 0.4f * Sn(t * 3.14f)), Statue.Circle8, Vector3.up); }
            });
            h.Shoulders(m =>
            {
                // bluebells, mouth down, one inside the other, on a stalk that comes over the shoulder
                var p = h.Pad(m, 0.0760f, 0.86f, 0.10f); void Bell_(Vector3 at, Vector3 down, float r, float l, int s, int inside) { var q = HvSmith.Face(V(0, 0.2f, 1), -down); var x = Statue.Unit(Vector3.Cross(down, V(0, 0.1f, 1)), Vector3.right); var z = Vector3.Cross(x, down); h.Skin(s, 30, 8, (u, v) => { float a = u * Tau, lobes = 1 + 0.12f * v * v * Cs(a * 6), w = r * (0.30f + 0.66f * (float)Sure.Pow(v, 0.55f) + 0.34f * v * v * v * v) * lobes; return at + down * (l * v * (1 + 0.10f * v * Cs(a * 6))) + (x * Cs(a) + z * Sn(a)) * w; }, at + down * l * 0.5f, -1, 0.0016f, 0, true, (u, v) => 0.75f + 0.25f * v, false, inside); }
                var top = p.P(0.004f, 0.034f, 0.010f); Bell_(top, (p.N(0, -0.030f) * 0.75f + V(0, -0.62f, 0.06f)).normalized, 0.066f, 0.100f, bell, bell2); foreach (float s in HvSides) Bell_(p.P(s * 0.060f, 0.034f, 0.006f), (p.N(s * 0.09f, -0.03f) * 0.8f + V(0, -0.55f, 0)).normalized, 0.038f, 0.062f, s > 0 ? bell2 : bell, bell2);
                g.Tube(stem, Curve(g.N(12), t => Vector3.Lerp(h.Front.P(-m * 0.052f, 0.812f, 0.006f), top, t) + V(0, 0.034f * Sn(t * 3.14f), 0.004f)), t => 0.0042f, 6); for (int i = 0; i < 3; i++) { var o = Vector3.Lerp(h.Front.P(-m * 0.052f, 0.812f, 0.006f), top, 0.35f + 0.22f * i) + V(0, 0.030f, 0); h.Petal(i == 1 ? pale : blue, o, V(m * (0.35f - 0.2f * i), 0.85f, i == 1 ? -0.5f : 0.4f).normalized, V(-m * 0.5f, 0.2f, 0.6f), 0.052f, 0.0100f, 0.35f, 0.3f, 0.9f, silver); }
                var tip = top + (p.N(0, -0.030f) * 0.75f + V(0, -0.62f, 0.06f)).normalized * 0.092f; g.Ball(lamp, tip, 0.0085f, 1.3f);
            });
            h.Skirt(() => { for (int k = 1; k >= 0; k--) for (int i = 0; i < 10; i++) { float a = (i + 0.5f * k) * Tau / 10; var o = h.On(a, 0.600f, 0.007f - 0.002f * k); var e = h.On(a, k == 0 ? 0.492f : 0.440f, 0.030f); h.Petal(k == 0 ? (i % 2 == 0 ? pale : blue) : deep, o, (e - o).normalized, h.Out(a, 0.56f), (e - o).magnitude, 0.024f, 0.10f, -0.2f, 0.95f, silver); } });
            h.Arms(m => { var b = h.Bracer(m, 0.0385f, 0.0305f); foreach (float s in HvSides) h.Petal(pale, b.P(s * 0.012f, 0.010f, 0.003f), (b.P(s * 0.030f, 0.130f, 0.014f) - b.P(s * 0.012f, 0.010f, 0.003f)).normalized, b.N(s * 0.02f, 0.06f), 0.135f, 0.017f, 0.12f, 0.3f, 0.9f, silver); });
        }

        // ---- the Kamishimo

        /// <summary>Only cloth: a stiff vest whose shoulders stand out like the eaves of a temple, and wide pleated trousers. No blade has gone through it yet; the masks of the akuma that tried hang at the sash.</summary>
        [Armour("SamuraiST2")] private static void HvKamiDress(Person p, Gear r) => HvSoft(p, Stuff.Cloth, 0x3A2C5E, 0x241C44, 0x2A1C34, 0x2A2248, 0x2A2028, 0x2A2440);
        [Relic("SamuraiST2", 0.55f)] private static void HvKami(Forge g) => HvStand(g, HvKamiWork, 0.690f); [Plates("SamuraiST2")] private static void HvKamiOn(Forge g, Person p) => HvWear(g, p, HvKamiWork, 12000);
        private static void HvKamiWork(HvSmith h)
        {
            var g = h.G; int indigo = g.Mat(Stuff.Cloth, 0x33265C), night = g.Mat(Stuff.Cloth, 0x1C1638), plum = g.Mat(Stuff.Cloth, 0x5E3A84), white = g.Mat(Stuff.Cloth, 0xE8E2EC), gold = g.Mat(Stuff.Gold, 0xDCA238), amber = g.Mat(Stuff.Cloth, 0xE0A030), brown = g.Mat(Stuff.Cloth, 0x8A5630), wood = g.Mat(Stuff.Chitin, 0x1A1420), mask = g.Mat(Stuff.Chitin, 0x6A3AA8), mask2 = g.Mat(Stuff.Chitin, 0xD8D0DC), eye = g.Mat(Stuff.Glow, 0xB45CFF, 1, 1.0f), tooth = g.Mat(Stuff.Bone, 0xF0E4C8), dark = g.Mat(Stuff.Leather, 0x100A18), red = g.Mat(Stuff.Cloth, 0xA02C3C), horn = g.Mat(Stuff.Horn, 0xE0B050);
            void Mon(Vector3 at, Vector3 n, Vector3 up, float r) { var q = HvSmith.Face(n, up); g.Ring(gold, at + n * 0.0010f, n, r, r * 0.075f, 1); for (int i = 0; i < 12; i++) { float a = i * Tau / 12; var d = q * V(Sn(a), Cs(a), 0); g.Loft(gold, new[] { at + d * r * 0.24f, at + d * r * 0.55f, at + d * r * 0.84f }, t => new Vector2(r * (0.06f + 0.12f * t), r * 0.07f), Statue.Edge6, Vector3.Cross(n, d), true, 180); } ShDome(g, gold, at, n, r * 0.22f, r * 0.14f, 10); }
            h.Trunk(() =>
            {
                // the kimono: white under indigo, right under left
                var f = h.Front; h.Back.Plate(indigo, -1); f.Relief(night, HvTrunk.Cut(), 0.0016f, 0.002f, 0, 0, night, P2(0, 0.7f), false, -0.004f, null, 9);
                foreach (float m in HvSides) { f.Line(white, new[] { P2(m * 0.044f, 0.820f), P2(m * 0.026f, 0.780f), P2(m * 0.004f - 0.004f, 0.730f), P2(-m * 0.016f, 0.700f) }, 0.0050f, 0.0040f + 0.0012f * m, 0.0006f, false, Statue.Edge6, null, false, 10); f.Line(plum, new[] { P2(m * 0.052f, 0.820f), P2(m * 0.035f, 0.780f), P2(m * 0.013f - 0.004f, 0.730f), P2(-m * 0.010f, 0.690f) }, 0.0050f, 0.0050f + 0.0012f * m, 0.0008f, false, Statue.Edge6, null, false, 10); }
                // the vest: two stiff panels to the sash
                foreach (float m in HvSides) { f.Relief(indigo, ShEdge(30, false, m * 0.018f, 0.604f, m * 0.018f, 0.604f, m * 0.056f, 0.604f, m * 0.056f, 0.604f, m * 0.086f, 0.690f, m * 0.098f, 0.752f, m * 0.090f, 0.806f, m * 0.054f, 0.822f, m * 0.054f, 0.822f, m * 0.040f, 0.750f), 0.0052f, 0.0016f, 0.0010f, 0, night); f.Line(gold, new[] { P2(m * 0.020f, 0.606f), P2(m * 0.041f, 0.750f), P2(m * 0.055f, 0.820f) }, 0.0013f, 0.0062f, 0.0010f, false, Statue.Edge4, null, false, 14); foreach (float s in new[] { 0.33f, 0.66f }) f.Line(night, new[] { P2(m * Mathf.Lerp(0.018f, 0.056f, s), 0.608f), P2(m * Mathf.Lerp(0.041f, 0.090f, s), 0.750f), P2(m * Mathf.Lerp(0.054f, 0.088f, s), 0.812f) }, 0.0009f, 0.0064f, 0.0010f, false, Statue.Edge4, null, false, 12); Mon(f.P(m * 0.066f, 0.762f, 0.0066f), f.N(m * 0.066f, 0.762f), Vector3.up, 0.0125f); }
                Mon(h.Back.P(0, 0.772f, 0.0046f), h.Back.N(0, 0.772f), Vector3.up, 0.0240f); for (int i = -2; i <= 2; i++) if (i != 0) h.Back.Line(night, new[] { P2(i * 0.014f, 0.610f), P2(i * 0.036f, 0.800f) }, 0.0009f, 0.0046f, 0, false, Statue.Edge4, null, false, 12);
            });
            h.Shoulders(m =>
            {
                // the wings of the vest: cloth folded round slats of whalebone
                Vector3 At(float u, float v) { float s = 2 * u - 1, x = Mathf.Lerp(0.050f, 0.252f, v), wide = Mathf.Lerp(0.072f, 0.098f, Soft01(v * 1.3f)), y = 0.838f + 0.030f * Sn(v * 2.3f) - 0.012f * v - (0.020f + 0.034f * v) * s * s, z = -0.012f + s * wide; if (s > 0) y -= 0.010f * (1 - v); return V(m * x, y + 0.0022f * Math.Abs(((u * 6) % 1) - 0.5f) * 2, z); }
                h.Skin(indigo, 24, 10, At, V(m * 0.12f, 0.60f, -0.01f), gold, 0.0036f, 0.0024f, false, (u, v) => 0.72f + 0.28f * Math.Abs(((u * 6) % 1) - 0.5f) * 2, false, plum); for (int i = 1; i < 6; i++) { float u = i / 6f; g.Tube(i == 3 ? gold : plum, Curve(g.N(9), t => At(u, 0.04f + 0.94f * t) + V(0, 0.0016f, 0)), t => 0.0015f, 5); }
                var c = At(0.5f, 0.66f); Mon(c + V(0, 0.0030f, 0), Vector3.Cross(At(0.55f, 0.66f) - At(0.45f, 0.66f), At(0.5f, 0.72f) - At(0.5f, 0.60f)).normalized is var n && n.y < 0 ? -n : n, V(0, 0, -1), 0.0250f);
            });
            // the sash, a knot, two masks, a fan
            h.Skirt(() =>
            {
                var o = g.Clay(brown, 0.0085f); o.Lumps.Add(Band(V(0, 0.604f, 0), 0.0990f * h.W, 0.0830f * h.D, 0.0210f, 0.0050f, Hips)); foreach (float y in new[] { 0.592f, 0.606f, 0.618f }) g.Loft(gold, Curve(g.N(40), t => { var p = h.On(t * Tau, y, 0.0120f); return p; }), t => Vector2.one * 0.0012f, Statue.Circle6, Vector3.up); var k = h.On(0, 0.606f, 0.020f); g.Loft(amber, Curve(g.N(8), t => k + V(-0.018f + 0.036f * t, 0, 0.003f * Sn(t * 3.1f))), t => new Vector2(0.0105f, 0.0085f) * (0.72f + 0.28f * Math.Abs(2 * t - 1)), Statue.Circle8, Vector3.up); g.Loft(amber, Curve(g.N(6), t => k + V(0, 0.012f - 0.024f * t, 0.004f)), t => new Vector2(0.0075f, 0.0085f), Statue.Circle8, Vector3.right);
                // hakama above the knee: pleats with sharp creases
                h.Exact(() => h.Skin(night, 72, 6, (u, v) => { float a = u * Tau, p = Math.Abs(((u * 18) % 1) - 0.5f) * 2; return h.On(a, 0.594f - 0.160f * v, 0.010f + 0.020f * v + 0.0100f * p * (0.4f + v)); }, V(0, 0.52f, 0), -1, 0.0020f, 0, true, (u, v) => 0.45f + 0.55f * Math.Abs(((u * 18) % 1) - 0.5f) * 2));
                foreach (float s in HvSides) g.Loft(plum, Curve(g.N(8), t => h.On(s * 0.45f, 0.592f - 0.08f * t, 0.020f + 0.012f * t)), t => new Vector2(0.0080f, 0.0014f), Statue.Edge4, Vector3.right);
                var q0 = h.On(-1.05f, 0.545f, 0.040f); HvDemon(h, mask, eye, tooth, dark, q0, HvSmith.Face(h.Out(-1.05f, 0.56f) + V(0, 0, 0.25f), V(0.10f, 1, 0)), 0.060f, 0.05f, 1.1f); foreach (float s in HvSides) g.Horn(horn, q0 + V(-0.004f + s * 0.012f, 0.020f, 0.010f), V(s * 0.45f, 0.9f, 0.1f).normalized, V(-s * 0.3f, 0.1f, 0), 0.034f, 0.0058f, 0, 7); g.Tube(red, Curve(g.N(6), t => Vector3.Lerp(h.On(-1.0f, 0.606f, 0.018f), q0 + V(0, 0.022f, -0.004f), t)), t => 0.0022f, 5);
                var q1 = h.On(-1.75f, 0.530f, 0.036f); HvDemon(h, mask2, eye, tooth, dark, q1, HvSmith.Face(h.Out(-1.75f, 0.56f), V(-0.12f, 1, 0)), 0.048f, 0.03f, 0.9f); g.Tube(red, Curve(g.N(6), t => Vector3.Lerp(h.On(-1.7f, 0.606f, 0.018f), q1 + V(0, 0.018f, -0.004f), t)), t => 0.0022f, 5);
                g.Loft(wood, Curve(g.N(4), t => h.On(0.62f, 0.655f - 0.090f * t, 0.018f)), t => new Vector2(0.0090f, 0.0046f) * (1.1f - 0.25f * t), Statue.Edge6, Vector3.right, true); g.Tube(gold, h.On(0.62f, 0.565f, 0.018f), h.On(0.62f, 0.555f, 0.018f), 0.0050f, 0.0050f, 8);
            });
            if (!h.Stand) h.Both(m => h.Do(() =>
            {
                Vector3 mid = M(h.Thigh, m), kn = M(h.Knee, m), ft = M(h.Foot, m) + V(0, 0.020f, 0.006f); Vector3 Mid(float v) => v < 0.5f ? Vector3.Lerp(mid + V(0, -0.02f, 0), kn, v * 2) : Vector3.Lerp(kn, ft, v * 2 - 1); h.Exact(() => h.Skin(indigo, 48, 10, (u, v) => { float a = u * Tau, p = Math.Abs(((u * 12) % 1) - 0.5f) * 2, r = 0.060f + 0.046f * v + 0.012f * p, x = Sn(a) * r; if (x * m < 0) x *= 0.62f + 0.10f * v; return Mid(v) + V(x, 0, Cs(a) * r * 1.02f); }, Mid(0.5f), night, 0.0020f, 0.0024f, true, (u, v) => 0.40f + 0.60f * Math.Abs(((u * 12) % 1) - 0.5f) * 2));
            }, (p, pull) => { float t = Soft01((0.335f - p.y) / 0.12f), hip = Soft01((p.y - 0.42f) / 0.10f) * 0.6f; pull[m > 0 ? RShin : LShin] = t; pull[Hips] = hip; pull[m > 0 ? RThigh : LThigh] = Math.Max(0, 1 - t - hip); }));
        }

        // ---- the Reinforced Root Armor

        /// <summary>A discoverer's armour: roots that were persuaded to grow round a body, and shards of iron they took hold of. Hit it and the leaves fold up and the roots draw in. A sapling has started on the right shoulder and nobody has had the heart to cut it.</summary>
        [Armour("2SamuraiST2")] private static void HvRootDress(Person p, Gear r) => HvSoft(p, Stuff.Leather, 0x6A4428, 0x4A3220, 0x8A7446, 0x4E3A28, 0x4A3426, 0x6C6C6A);
        [Relic("2SamuraiST2", 0.55f)] private static void HvRoot(Forge g) => HvStand(g, HvRootWork, 0.700f); [Plates("2SamuraiST2")] private static void HvRootOn(Forge g, Person p) => HvWear(g, p, HvRootWork, 13000);
        private static void HvRootWork(HvSmith h)
        {
            var g = h.G; int root = g.Mat(Stuff.Wood, 0x8A5530), old = g.Mat(Stuff.Wood, 0x4E2C1A), bark = g.Mat(Stuff.Wood, 0x6A3E22), iron = g.Mat(Stuff.Chitin, 0x9AA6B0), iron2 = g.Mat(Stuff.Chitin, 0x66727C), leaf = g.Mat(Stuff.Leaf, 0x2EA850), leaf2 = g.Mat(Stuff.Leaf, 0x64C840), moss = g.Mat(Stuff.Fur, 0x4C7A34), rope = g.Mat(Stuff.Cloth, 0xC0A878), dark = g.Mat(Stuff.Leather, 0x24160E), bud = g.Mat(Stuff.Leaf, 0xF070A0, 1, 0.1f);
            void Root(ShSurf f, int s, float w, float lift, params float[] xy) { var p = new Vector2[xy.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = P2(xy[2 * i], xy[2 * i + 1]); int n = p.Length - 1; Vector2 At(float t) { t *= n; int i = Math.Min(n - 1, (int)t); t -= i; Vector2 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n, i + 2)]; return 0.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * (t * t) + (3 * b - a - 3 * c + d) * (t * t * t)); } var q = new Vector2[g.N(n * 6) + 1]; for (int i = 0; i < q.Length; i++) q[i] = At(i / (q.Length - 1f)); f.Line(s, q, w, w * 1.1f, lift, false, Statue.Circle6, t => (1.10f - 0.65f * t) * (1 + 0.14f * Sn(t * 31 + w * 900)), false, q.Length - 1); }
            void Shard(ShSurf f, int s, float high, params float[] xy) { var o = new Vector2[xy.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = P2(xy[2 * i], xy[2 * i + 1]); f.Relief(s, o, high, 0.0028f, 0.0014f, 0.0008f, iron2, null, true); }
            h.Trunk(() =>
            {
                var f = h.Front; f.Relief(dark, HvTrunk.Cut(), 0.0010f, 0.002f, 0, 0, dark, P2(0, 0.7f), false, -0.004f, null, 9); h.Back.Relief(dark, HvTrunk.Cut(), 0.0010f, 0.002f, 0, 0, dark, P2(0, 0.7f), false, -0.004f, null, 9);
                Shard(f, iron, 0.0050f, 0.012f, 0.790f, 0.060f, 0.802f, 0.082f, 0.760f, 0.056f, 0.738f, 0.020f, 0.748f); Shard(f, iron2, 0.0046f, -0.012f, 0.778f, -0.052f, 0.806f, -0.084f, 0.770f, -0.074f, 0.732f, -0.030f, 0.740f); Shard(f, iron, 0.0056f, 0.004f, 0.736f, 0.046f, 0.728f, 0.060f, 0.690f, 0.024f, 0.664f, -0.012f, 0.690f); Shard(f, iron, 0.0048f, -0.028f, 0.728f, -0.084f, 0.722f, -0.118f, 0.700f, -0.084f, 0.664f, -0.036f, 0.672f); Shard(f, iron2, 0.0050f, 0.070f, 0.724f, 0.124f, 0.716f, 0.122f, 0.664f, 0.074f, 0.650f); Shard(f, iron, 0.0046f, -0.010f, 0.656f, 0.046f, 0.650f, 0.060f, 0.612f, -0.004f, 0.602f, -0.034f, 0.622f); Shard(f, iron2, 0.0046f, -0.050f, 0.652f, -0.104f, 0.650f, -0.110f, 0.616f, -0.056f, 0.610f);
                foreach (float s in HvSides) { Shard(h.Back, s > 0 ? iron : iron2, 0.0046f, s * 0.008f, 0.796f, s * 0.066f, 0.800f, s * 0.080f, 0.748f, s * 0.010f, 0.740f); Shard(h.Back, s > 0 ? iron2 : iron, 0.0046f, s * 0.012f, 0.724f, s * 0.096f, 0.716f, s * 0.086f, 0.656f, s * 0.008f, 0.648f); }
                // roots over and under each other; every one ends where it found iron
                Root(f, root, 0.0072f, 0.0050f, 0.070f, 0.814f, 0.052f, 0.760f, 0.014f, 0.720f, -0.030f, 0.690f, -0.070f, 0.650f, -0.116f, 0.630f); Root(f, bark, 0.0066f, 0.0040f, -0.072f, 0.814f, -0.048f, 0.768f, -0.022f, 0.735f, 0.026f, 0.700f, 0.066f, 0.664f, 0.118f, 0.650f); Root(f, old, 0.0056f, 0.0040f, -0.128f, 0.722f, -0.080f, 0.716f, -0.032f, 0.728f, 0.010f, 0.756f, 0.040f, 0.780f, 0.062f, 0.812f); Root(f, root, 0.0060f, 0.0046f, 0.128f, 0.716f, 0.080f, 0.736f, 0.040f, 0.728f, 0.012f, 0.694f, 0.002f, 0.650f, 0.016f, 0.606f); Root(f, bark, 0.0050f, 0.0044f, -0.126f, 0.676f, -0.088f, 0.690f, -0.050f, 0.664f, -0.026f, 0.634f, -0.040f, 0.604f); Root(f, old, 0.0050f, 0.0040f, 0.122f, 0.690f, 0.090f, 0.686f, 0.056f, 0.652f, 0.034f, 0.630f, 0.060f, 0.604f); Root(f, root, 0.0062f, 0.0030f, -0.124f, 0.612f, -0.060f, 0.600f, 0, 0.610f, 0.060f, 0.602f, 0.124f, 0.614f);
                Root(h.Back, root, 0.0066f, 0.0040f, 0.072f, 0.812f, 0.040f, 0.760f, -0.020f, 0.710f, -0.060f, 0.660f, -0.110f, 0.620f); Root(h.Back, bark, 0.0062f, 0.0040f, -0.072f, 0.812f, -0.030f, 0.754f, 0.016f, 0.716f, 0.070f, 0.664f, 0.112f, 0.616f); Root(h.Back, old, 0.0052f, 0.0036f, -0.120f, 0.716f, -0.050f, 0.728f, 0.030f, 0.724f, 0.120f, 0.710f);
                if (g.Fine) foreach (var (x, y, s, k) in new[] { (0.030f, 0.742f, 1f, 0), (-0.046f, 0.674f, -1f, 1), (0.080f, 0.668f, 1f, 1), (-0.062f, 0.790f, -1f, 0), (0.008f, 0.640f, -1f, 0), (-0.092f, 0.716f, -1f, 0), (0.104f, 0.728f, 1f, 1) }) { var o = f.P(x, y, 0.010f); var n = f.N(x, y); h.Petal(k == 0 ? leaf : leaf2, o, (V(-s * 0.7f, 0.5f, 0) + n * 0.55f).normalized, n, 0.032f, 0.0110f, 0.3f, 0.3f, 0.7f, leaf2); h.Petal(k == 0 ? leaf2 : leaf, o, (V(-s * 0.2f, 0.9f, 0) + n * 0.45f).normalized, n, 0.022f, 0.0080f, 0.3f, 0.3f, 0.7f, leaf); }
            });
            h.Bone(Chest, () =>
            {
                // ferns that have not opened yet stand round the neck
                for (int i = 0; i < 9; i++) { float a = 0.75f + i * 0.60f; var d = V(Sn(a), 0, Cs(a)); var o = V(d.x * 0.060f, 0.822f, -0.012f + d.z * 0.057f); float tall = 0.040f + 0.012f * Sn(i * 2.1f), c = 0.013f; int k = i; g.Tube(i % 2 == 0 ? leaf : leaf2, Curve(g.N(20), t => { if (t < 0.5f) return o + V(0, tall * t * 2, 0) + d * (0.010f * t); float q = (t - 0.5f) * 2, w = q * 8.2f, r = c * (1 - 0.75f * q); return o + V(0, tall, 0) + d * (0.005f + c) + (-d * Cs(w) + Vector3.up * Sn(w)) * r; }), t => 0.0040f * (1.1f - 0.6f * t), 6); }
                g.Loft(root, Curve(g.N(40), t => { float a = t * Tau; return V(Sn(a) * 0.063f, 0.824f + 0.004f * Sn(a * 5), -0.012f + Cs(a) * 0.060f); }), t => Vector2.one * 0.0074f * (1 + 0.15f * Sn(t * 40)), Statue.Circle8, Vector3.up);
            });
            h.Shoulder(1, () =>
            {
                var p = h.Pad(1, 0.0700f, 0.86f, 0.10f); var c = g.Clay(bark, 0.0078f); c.Rough = 0.004f; c.RoughSize = 30; c.Lumps.Add(Ball(p.C + V(0.014f, 0.022f, 0), V(0.072f, 0.058f, 0.078f), RArm, 0.02f, Turn.Roll(-0.5f))); c.Lumps.Add(Ball(p.C + V(0.034f, 0.046f, 0.030f), V(0.034f, 0.026f, 0.036f), RArm, 0.02f)); c.Lumps.Add(Ball(p.C + V(0.030f, 0.030f, -0.042f), V(0.036f, 0.030f, 0.030f), RArm, 0.02f)); for (int i = 0; i < 11; i++) { float a = i * 2.4f, q = 0.35f + 0.55f * i / 11; var d = V(0.35f + 0.6f * q * Cs(a), 0.75f - 0.4f * q, q * Sn(a)).normalized; c.Lumps.Add(Ball(p.C + V(0.010f, 0.012f, 0) + d * 0.064f, Vector3.one * (0.011f + 0.007f * (i % 3)), RArm, 0.008f)); } for (int i = 0; i < 6; i++) { float z = (i - 2.5f) * 0.024f; c.Lumps.Add(Cut(Cone(p.C + V(-0.010f, 0.085f, z), p.C + V(0.092f, -0.010f, z * 1.35f + 0.006f), 0.0038f, 0.0030f, RArm), 0.006f)); } c.Lumps.Add(Cut(Ball(p.C + V(-0.004f, -0.034f, 0), V(0.075f, 0.050f, 0.070f), RArm), 0.010f)); c.Shown = true;
                for (int i = 0; i < 9; i++) { float a = (i - 4) * 0.40f; int k = i; g.Tube(i % 2 == 0 ? root : old, Curve(g.N(12), t => p.P(0.088f * Sn(a) * (0.35f + 0.75f * t), 0.020f - 0.135f * t * Cs(a * 0.75f), 0.012f + 0.006f * Sn(t * 7 + k) - 0.004f * t)), t => 0.0086f * (1.08f - 0.75f * t), 7); }
                foreach (float s in HvSides) { var m0 = g.Clay(moss, 0.0085f); m0.Rough = 0.003f; m0.RoughSize = 60; m0.Lumps.Add(Ball(p.C + V(0.040f, 0.068f, s * 0.030f), V(0.028f, 0.010f, 0.024f), RArm)); }
                // the sapling
                var b = p.C + V(0.034f, 0.068f, 0.004f); Vector3 Trunk(float t) => b + V(0.018f * Sn(t * 3.2f) + 0.020f * t, 0.125f * t, -0.010f * Sn(t * 4)); g.Tube(root, Curve(g.N(12), Trunk), t => 0.0090f * (1.06f - 0.62f * t), 8); int many = g.Fine ? 7 : 4; for (int i = 0; i < many; i++) { float t = 0.42f + 0.58f * i / (many - 1f), a = i * 2.4f; var o = Trunk(t); var d = V(Cs(a), 0.55f, Sn(a)).normalized; float l = 0.046f * (1.25f - 0.6f * t); g.Tube(root, Curve(g.N(6), q => o + d * (l * q) + V(0, 0.010f * q * q, 0)), q => 0.0036f * (1.1f - 0.7f * q), 5); for (int j = 0; j < 5; j++) { float w = j * 1.35f + i; var e = o + d * (l * (0.55f + 0.11f * j)) + V(0, 0.006f, 0); h.Petal(j % 2 == 0 ? leaf : leaf2, e, (d * 0.6f + V(Cs(w), 0.45f, Sn(w))).normalized, Vector3.up, 0.030f, 0.0120f, 0.1f, 0.35f, 0.6f, -1, 4, 5, 0.0008f); } } h.Petal(bud, Trunk(1), V(0.1f, 1, 0.1f).normalized, V(0, 0, 1), 0.016f, 0.006f, 0.1f, 0.6f, 0.6f); h.Petal(bud, Trunk(1), V(-0.2f, 1, 0.3f).normalized, V(0, 0, -1), 0.014f, 0.006f, 0.1f, 0.6f, 0.6f);
            });
            h.Shoulder(-1, () =>
            {
                // three shards of what may have been a shield, and what holds them
                var p = h.Pad(-1, 0.0770f, 0.86f, 0.14f); p.Relief(iron2, new[] { P2(0.070f, -0.020f), P2(0.084f, -0.070f), P2(0.030f, -0.112f), P2(-0.034f, -0.104f), P2(-0.086f, -0.062f), P2(-0.066f, -0.020f) }, 0.0046f, 0.004f, 0.001f, 0.001f, iron, null, true, -0.004f, null, 5); p.Relief(iron, new[] { P2(0.052f, 0.050f), P2(0.096f, 0.012f), P2(0.082f, -0.042f), P2(0.012f, -0.062f), P2(-0.012f, 0.012f), P2(0.008f, 0.060f) }, 0.0056f, 0.004f, 0.0050f, 0.001f, iron2, null, true, -0.004f, null, 5); p.Relief(iron, new[] { P2(0.004f, 0.072f), P2(-0.010f, 0.010f), P2(0.006f, -0.040f), P2(-0.050f, -0.056f), P2(-0.096f, 0.004f), P2(-0.056f, 0.056f) }, 0.0062f, 0.004f, 0.0080f, 0.001f, iron2, null, true, -0.004f, null, 5);
                Root(p, root, 0.0078f, 0.0120f, 0.020f, 0.086f, 0.030f, 0.040f, 0.006f, -0.004f, 0.030f, -0.050f, 0.016f, -0.100f, 0.040f, -0.130f); Root(p, bark, 0.0068f, 0.0110f, -0.030f, 0.084f, -0.046f, 0.030f, -0.020f, -0.020f, -0.046f, -0.070f, -0.036f, -0.124f); Root(p, old, 0.0060f, 0.0100f, 0.098f, 0.022f, 0.050f, -0.004f, 0, 0.020f, -0.050f, -0.004f, -0.100f, 0.014f);
                for (int i = 0; i < 5; i++) { var o = p.P(-0.050f + 0.026f * i, -0.080f + 0.034f * (i % 3), 0.016f); h.Petal(i % 2 == 0 ? leaf : leaf2, o, (p.N(0, 0) + V(0, 0.5f, 0.5f * (i - 2))).normalized, Vector3.up, 0.036f, 0.0130f, 0.2f, 0.3f, 0.7f, leaf2); }
            });
            h.Skirt(() =>
            {
                for (int i = 0; i < 26; i++) { float a = i * Tau / 26, l = 0.095f + 0.050f * Math.Abs(Sn(i * 1.9f)); int k = i; g.Tube(i % 3 == 0 ? root : i % 3 == 1 ? bark : old, Curve(g.N(10), t => h.On(a + 0.10f * Sn(t * 5 + k), 0.604f - l * t, 0.006f + 0.016f * t + 0.004f * Sn(t * 6 + k * 2))), t => 0.0064f * (1.1f - 0.78f * t), 6); }
                for (int i = 0; i < 6; i++) { float a = (i + 0.35f) * Tau / 6; var o = h.On(a, 0.590f, 0.010f); h.Skin(i % 2 == 0 ? iron : iron2, 3, 3, (u, v) => h.On(a + (u - 0.5f) * 0.52f * (1 - 0.4f * v * v), 0.588f - (0.082f + 0.020f * Sn(i * 3f) - 0.030f * u) * v, 0.016f + 0.016f * v), V(0, 0.55f, 0), -1, 0.004f, 0, false, null, false, -1, true); h.Petal(leaf, o + V(0, -0.02f, 0), (h.Out(a, 0.56f) + V(0, -0.8f, 0)).normalized, h.Out(a, 0.56f), 0.044f, 0.0150f, 0.2f, 0.3f, 0.7f, leaf2); }
                foreach (float y in new[] { 0.594f, 0.604f }) g.Loft(rope, Curve(g.N(80), t => h.On(t * Tau, y, 0.0165f)), t => Vector2.one * 0.0052f * (1 + 0.12f * Sn(t * 260)), Statue.Circle6, Vector3.up); var kn = h.On(-0.25f, 0.598f, 0.022f); g.Ball(rope, kn, 0.0105f); foreach (float s in HvSides) g.Tube(rope, Curve(g.N(6), t => kn + V(s * 0.012f * t, -0.052f * t, 0.008f * t)), t => 0.0040f, 6);
            });
            h.Arms(m => { var b = h.Bracer(m, 0.0370f, 0.0290f); for (int i = 0; i < 5; i++) { float a = i * 1.26f; int k = i; g.Tube(i % 2 == 0 ? root : bark, Curve(g.N(14), t => b.P(0.034f * (a + t * 3.2f) - 0.10f, b.Long * (0.98f - 0.96f * t), 0.004f + 0.002f * Sn(t * 9 + k))), t => 0.0056f * (1.05f - 0.5f * t), 6); } b.Relief(iron, new[] { P2(0.018f, 0.110f), P2(0.022f, 0.050f), P2(-0.004f, 0.024f), P2(-0.022f, 0.060f), P2(-0.012f, 0.118f) }, 0.006f, 0.004f, 0.003f, 0.001f, iron2, null, true); });
        }

        // ---- the Naval Uniform

        /// <summary>What the buccaneers wore who raided the realm before Oryx ruled it: crimson, gold and more gold. Useless on a ship, which was the point: whoever wears it does not have to pull on ropes. The epaulettes come from an admiral who no longer needs them.</summary>
        [Armour("2WarriorST2")] private static void HvNavalDress(Person p, Gear r) => HvSoft(p, Stuff.Cloth, 0xA4161C, 0xE09A28, 0x2E1810, 0x2C2430, 0x241814, 0x3A3034);
        [Relic("2WarriorST2", 0.55f)] private static void HvNaval(Forge g) => HvStand(g, HvNavalWork, 0.670f); [Plates("2WarriorST2")] private static void HvNavalOn(Forge g, Person p) => HvWear(g, p, HvNavalWork, 13000);
        private static void HvNavalWork(HvSmith h)
        {
            var g = h.G; int coat = g.Mat(Stuff.Cloth, 0xA8141C), deep = g.Mat(Stuff.Cloth, 0x5C0A22), lapel = g.Mat(Stuff.Cloth, 0xE86A1C), gold = g.Mat(Stuff.Gold, 0xE4A42E), old = g.Mat(Stuff.Gold, 0xA8701C), lace = g.Mat(Stuff.Cloth, 0xF2EADC), vest = g.Mat(Stuff.Cloth, 0x3A0A1C), bone = g.Mat(Stuff.Bone, 0xF0E8D4), dark = g.Mat(Stuff.Leather, 0x1C100C), wood = g.Mat(Stuff.Wood, 0x7A4626), steel = g.Mat(Stuff.Steel, 0xB8BEC8), sash = g.Mat(Stuff.Cloth, 0x7A1238), ribbon = g.Mat(Stuff.Cloth, 0x2A4A8C), glow = g.Mat(Stuff.Glow, 0xFF7A20, 1, 0.8f);
            h.Trunk(() =>
            {
                var f = h.Front; f.Relief(vest, HvTrunk.Cut(), 0.0012f, 0.002f, 0, 0, vest, P2(0, 0.7f), false, -0.004f, null, 9); h.Back.Plate(coat, -1); for (int i = 0; i < 6; i++) f.Stud(gold, 0, 0.735f - 0.022f * i, 0.0046f, 0.0036f, 0.0012f, 10);
                h.Back.Line(gold, new[] { P2(0, 0.800f), P2(0, 0.612f) }, 0.0016f, 0.0050f, 0, false, Statue.Edge4); foreach (float m in HvSides) h.Back.Curl(gold, t => P2(m * (0.074f - 0.050f * Soft01(t * 1.2f)), 0.800f - 0.190f * t), 0.0016f, 0.0050f, 0);
                foreach (float m in HvSides)
                {
                    // the coat's front, turned back wide, held by braid that was never closed
                    var o = ShEdge(34, false, m * 0.030f, 0.604f, m * 0.030f, 0.604f, m * 0.136f, 0.604f, m * 0.138f, 0.720f, m * 0.096f, 0.746f, m * 0.084f, 0.806f, m * 0.050f, 0.820f, m * 0.050f, 0.820f, m * 0.032f, 0.740f); f.Relief(coat, o, 0.0060f, 0.002f, 0.0012f, 0, deep, P2(m * 0.085f, 0.690f)); f.Relief(lapel, ShEdge(24, false, m * 0.030f, 0.640f, m * 0.030f, 0.640f, m * 0.034f, 0.740f, m * 0.050f, 0.818f, m * 0.050f, 0.818f, m * 0.080f, 0.800f, m * 0.080f, 0.800f, m * 0.074f, 0.756f, m * 0.074f, 0.756f, m * 0.092f, 0.742f, m * 0.092f, 0.742f, m * 0.060f, 0.680f), 0.0096f, 0.002f, 0.0012f, 0.0012f, deep, P2(m * 0.055f, 0.735f)); f.Line(gold, ShEdge(24, false, m * 0.030f, 0.640f, m * 0.030f, 0.640f, m * 0.034f, 0.740f, m * 0.050f, 0.818f, m * 0.050f, 0.818f, m * 0.080f, 0.800f, m * 0.080f, 0.800f, m * 0.074f, 0.756f, m * 0.074f, 0.756f, m * 0.092f, 0.742f, m * 0.092f, 0.742f, m * 0.060f, 0.680f), 0.0022f, 0.0100f, 0.0012f, true, Statue.Circle6);
                    for (int i = 0; i < 4; i++) { float y = 0.696f - 0.022f * i; f.Line(gold, new[] { P2(m * 0.034f, y), P2(m * (0.082f - 0.004f * i), y + 0.003f) }, 0.0022f, 0.0082f, 0.0012f, false, Statue.Circle6); f.Stud(gold, m * (0.084f - 0.004f * i), y + 0.003f, 0.0052f, 0.0040f, 0.0070f, 10); }
                }
                // lace at the throat
                for (int k = 0; k < 4; k++) { float y = 0.806f - 0.022f * k, w = 0.030f + 0.004f * k; int q = k; h.Skin(lace, 22, 4, (u, v) => { float x = 2 * u - 1; var p = f.P(x * w * (0.7f + 0.3f * v), y - (0.026f - 0.008f * x * x) * v, 0.010f + 0.010f * Sn(v * 1.5f) + 0.0045f * Sn(u * 19 + q) * v); return p; }, V(0, y, 0), -1, 0.0010f); } h.Jewel(gold, glow, f.P(0, 0.806f, 0.016f), f.N(0, 0.80f), 0.0070f, 0.007f, 8, 0.0055f);
                // decorations, all of them other people's
                for (int i = 0; i < 3; i++) { float x = -0.064f - 0.017f * i, y = 0.746f - 0.006f * i; f.Line(i == 1 ? lace : ribbon, new[] { P2(x, y), P2(x, y - 0.014f) }, 0.0050f, 0.0014f, 0.0095f, false, Statue.Edge4); var at = f.P(x, y - 0.021f, 0.0098f); if (i == 1) h.Turned(gold, at, f.N(x, y), 14, false, 0, 0.0070f, 0.0016f, 0.0070f, 0.0024f, 0.0040f); else { for (int j = 0; j < 5; j++) { float a = j * Tau / 5; h.Shard(gold, at, V(Sn(a), Cs(a), 0.1f).normalized, Vector3.forward, 0.0095f, 0.0030f, 0.8f, 0.3f); } } }
                h.Collar(coat, gold, 0.822f, 0.872f, 0.060f, 0.082f, 0.62f, 5.66f, u => 0.75f + 0.25f * Sn(u * 3.14f), 0.003f, 0.008f, 40, lapel, 0.004f);
            });
            h.Shoulders(m =>
            {
                // epaulettes: a board, a crescent, and fringe like a chandelier
                var p = h.Pad(m, 0.0720f, 0.96f, 0.12f); p.Relief(old, ShEdge(26, false, 0.030f, 0.066f, 0.030f, 0.066f, 0.058f, 0.006f, 0.052f, -0.036f, 0, -0.058f, -0.052f, -0.036f, -0.058f, 0.006f, -0.030f, 0.066f, -0.030f, 0.066f), 0.0060f, 0.003f, 0.001f, 0.0030f, gold, P2(0, 0), false, -0.004f, null, 5); p.Line(gold, ShEdge(30, false, 0.030f, 0.066f, 0.030f, 0.066f, 0.058f, 0.006f, 0.052f, -0.036f, 0, -0.058f, -0.052f, -0.036f, -0.058f, 0.006f, -0.030f, 0.066f, -0.030f, 0.066f), 0.0066f, 0.0100f, 0.001f, true, Statue.Circle8); int n = h.Stand ? 32 : 24;
                for (int i = 0; i < n; i++) { float t = i / (n - 1f), a = -2.15f + 4.3f * t; float x = 0.060f * Sn(a), y = -0.006f - 0.050f * Cs(a); var o = p.P(x, y, 0.004f); var d = p.N(x, y); d.y = 0; d = Statue.Unit(d, V(m, 0, 0)); g.Tube(gold, Curve(g.N(4), q => o + d * (0.018f * Sn(q * 1.57f)) + V(0, -0.058f * q * q - 0.004f * q, 0)), q => 0.0050f * (0.85f + 0.2f * q), 5); }
                // a skull on each, for those who cannot read rank
                var c = p.P(0.004f, 0.004f, 0.012f); g.Skull(bone, glow, c, 0.0190f); h.Links(gold, p.P(0.034f, 0.058f, 0.006f), h.Front.P(-m * 0.040f, 0.742f, 0.013f), 0.026f, 0.0060f); h.Links(gold, p.P(0.030f, 0.060f, 0.006f), h.Front.P(-m * 0.036f, 0.720f, 0.013f), 0.042f, 0.0060f);
            });
            // sash and what is stuck in it
            h.Skirt(() =>
            {
                var o = g.Clay(sash, 0.0085f); for (int i = 0; i < 3; i++) o.Lumps.Add(Band(V(0, 0.584f + 0.013f * i, 0), 0.1010f * h.W, 0.0850f * h.D, 0.0080f, 0.0050f, Hips, 0.003f, Turn.Roll(0.05f * (i - 1)))); var k = h.On(0.75f, 0.596f, 0.024f); g.Ball(sash, k, 0.0150f, 0.85f); foreach (float s in HvSides) h.Skin(sash, 5, 8, (u, v) => k + V(0.010f + s * (0.010f + 0.016f * v) + (u - 0.5f) * (0.014f + 0.022f * v), -(0.120f + 0.018f * s) * v, 0.004f + 0.010f * v + 0.004f * Sn(u * 7 + v * 5)), k + V(0, -0.05f, -0.2f), gold, 0.0014f, 0.0016f);
                { var b = h.On(-0.30f, 0.598f, 0.022f); h.Turned(gold, b, h.Out(-0.30f, 0.6f), 16, true, 0, 0.0230f, 0.004f, 0.0230f, 0.006f, 0.0185f); g.Skull(bone, glow, b + h.Out(-0.30f, 0.6f) * 0.010f, 0.0155f); }
                // a flintlock
                { var a = h.On(-1.00f, 0.560f, 0.022f); var d = V(-0.55f, 0.80f, 0.22f).normalized; d = V(0.42f, 0.84f, 0.30f).normalized; g.Tube(wood, Curve(g.N(10), t => a + d * (0.105f * t) + V(-0.030f * (float)Sure.Pow(Math.Max(0, t - 0.62f), 1.2f) * 3, 0, 0)), t => 0.0066f * (1 + 0.35f * Soft01((t - 0.7f) * 3)), 8); g.Tube(steel, a - d * 0.030f + V(0, 0, 0.007f), a + d * 0.060f + V(0, 0, 0.007f), 0.0052f, 0.0056f, 8); ShBead(g, gold, a + d * 0.105f + V(-0.016f, 0, 0), 0.0105f); g.Tube(steel, Curve(g.N(6), t => a + d * (0.066f + 0.010f * t) + V(0.010f * Sn(t * 3), 0, 0.012f + 0.010f * t)), t => 0.0030f, 5); g.Ring(gold, a + d * 0.066f + V(-0.012f, 0, 0), V(0, 0, 1), 0.0085f, 0.0016f); }
            });
            // the tails: open in front, orange inside
            h.Hangs(() =>
            {
                float low = h.Stand ? 0.205f : 0.345f; foreach (float m in HvSides) h.Skin(coat, 14, 12, (u, v) => { float a = m * Mathf.Lerp(0.56f + 0.30f * v, 3.10f, u), l = low * (0.90f + 0.12f * Sn(u * 3.0f)); return h.On(a, 0.598f - 0.10f * v, 0.007f + 0.004f * v) is var p ? V(p.x * (1 + 0.10f * v), 0.600f - l * v, p.z * (1 + 0.16f * v)) + V(Sn(a), 0, Cs(a)) * (0.006f * v * Sn(u * 21)) : p; }, V(0, 0.45f, 0), gold, 0.0024f, 0.0030f, false, (u, v) => 0.80f + 0.20f * Sn(u * 21 + 1), false, lapel);
                foreach (float m in HvSides) for (int i = 0; i < 3; i++) { float y = 0.545f - 0.034f * i; var q = h.On(m * (0.98f + 0.10f * i), y, 0.016f + 0.002f * i); if (h.Stand || i < 3) { h.Rivet(gold, q * 1 + V(m * 0.004f, 0, 0.003f), h.Out(m * 1.0f, y), 0.0056f); } }
            });
            h.Arms(m =>
            {
                // cuffs one could keep a ham in
                var b = h.Bracer(m, 0.0400f, 0.0440f, 0.30f, 0.90f); b.Tube(lapel, gold, 0.002f, b.Long * 0.86f, 0.006f); b.Tube(coat, -1, b.Long * 0.80f, b.Long * 1.25f, 0.002f); for (int i = 0; i < 3; i++) b.Stud(gold, 0.016f * (i - 1), b.Long * 0.44f, 0.0050f, 0.004f, 0.007f, 10); h.Skin(lace, 26, 3, (u, v) => { float a = u * Tau; var q = b.P(a * 0.042f, -0.022f * v, 0.004f * Sn(a * 9) * v - 0.004f); return q; }, b.B_, -1, 0.0008f, 0, true);
            });
            h.Shins(m => { var b = h.Greave(m, 0.0440f, 0.0360f); b.Form = (x, y) => 0.012f * Soft01((y - b.Long * 0.70f) / (b.Long * 0.3f)); b.Tube(dark, gold, b.Long * 0.70f, b.Long * 0.98f, 0.002f); var q = b.P(0, 0.020f, 0.006f); g.Ring(gold, q, Vector3.forward, 0.0110f, 0.0022f); });
        }
    }
}
