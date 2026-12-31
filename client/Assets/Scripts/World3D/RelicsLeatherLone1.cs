using System;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Leather armours nobody found a second piece to, first part: acid, nothing, the deep, bones, a funeral, a centaur, a champion, fire, coral, the cosmos.
    public static partial class Sculptor
    {
        // ---- Acid Armor: copper that somebody poured acid over and put on anyway. It runs from the shoulders, it eats, it blisters, and it is still running.
        [Armour("Acid Armor")] private static void LtAcidCut(Person p, Gear g) => LtCut(p, Stuff.Leather, 0x3E6A10, 0xC87820, 0x4A3A18, 0x5A3A1C, 0x6A4018);
        [Plates("Acid Armor")] private static void LtAcid(Forge g, Person p)
        {
            var b = LtOn(g, p); int slime = g.Mat(Stuff.Slime, 0x7EE010, 1.1f, 0.35f), deep = g.Mat(Stuff.Slime, 0x3E9A0A, 1.0f, 0.10f), yellow = g.Mat(Stuff.Slime, 0xF0D820, 1.1f, 0.45f), copper = g.Mat(Stuff.Gold, 0xB0682C, 0.95f), rust = g.Mat(Stuff.Leather, 0x7A4420), green = g.Mat(Stuff.Leather, 0x4E8A6A), dark = g.Mat(Stuff.Leather, 0x101A06);
            b.OnTrunk(() =>
            {
                b.Shell(copper, rust, -1.15f, 1.15f, u => 0.790f - 0.060f * (float)Sure.Pow(Math.Abs(2 * u - 1), 2), u => 0.618f + 0.012f * Sn(u * 21) + 0.008f * Sn(u * 47), 0.0065f, (u, v) => 0.0040f * Sn(v * 3.1f)); foreach (var (a, y, s) in new[] { (-0.55f, 0.675f, 0.019f), (0.48f, 0.650f, 0.022f), (0.72f, 0.712f, 0.014f), (-0.80f, 0.640f, 0.013f), (-0.12f, 0.640f, 0.010f) }) { var hole = QvRound(12, q => 0.80f + 0.22f * Sn(q * 3 + a * 7)); b.Plaque(green, a, y, hole, 0.0108f, 0, s * 1.35f, 0.92f); b.Plaque(dark, a, y, hole, 0.0118f, 0, s, 0.95f); g.Tube(deep, Curve(12, t => b.C.On(a, LtBody.T(y), new Vector2(Sn(t * Tau), Cs(t * Tau)) * s * 1.02f, 0.0125f)), t => 0.0018f + 0.0014f * Math.Max(0, -Cs(t * Tau)), 5); }
            });
            // what was poured: a sheet of slime over neck and shoulders whose lower edge has fingers
            float Edge(float a) { float f = 0; for (int i = 0; i < 9; i++) { float c = i * Tau / 9 + 0.35f * Sn(i * 3.1f), d = Math.Abs(a - c); d = Math.Min(d, Tau - d); f = Math.Max(f, (0.030f + 0.055f * (float)Math.Abs(Sn(i * 2.3f + 1))) * (float)Math.Exp(-d * d * 60)); } return f * (Cs(a) < -0.5f ? 0.7f : 1); }
            b.Yoke(slime, -1, a => 0.785f - Edge(a), 0.0060f, (a, v) => 0.0038f * Sn(v * 3.1f) + 0.0060f * v * Math.Min(1, Edge(a) * 30) * (1 - (float)Sure.Pow(v, 6)), 0.828f, 90, 12); b.OnMantle(() => { for (int i = 0; i < 9; i++) { float a = i * Tau / 9 + 0.35f * Sn(i * 3.1f); a = (a + Tau) % Tau; var c = b.At(a, 0.787f - Edge(a), 0.0100f, b.O); g.Ball(slime, c, 0.0082f, 1.25f); } for (int i = 0; i < 8; i++) { float a = -1.9f + i * 0.55f; g.Ball(i % 3 == 0 ? yellow : slime, b.At(a, 0.802f - 0.016f * (i & 1), 0.0090f, b.O), 0.0045f + 0.0022f * (i % 3)); } });
            foreach (float m in ltSides) b.OnShoulder(m, () =>
            {
                float Dr(float u) { float f = 0; for (int i = 0; i < 5; i++) { float d = u - (0.10f + 0.20f * i); f = Math.Max(f, (0.25f + 0.55f * (float)Math.Abs(Sn(i * 1.9f + m))) * (float)Math.Exp(-d * d * 420)); } return f; }
                b.Pad(copper, rust, m, 2.7f, u => 0.55f, u => 1.60f, (u, v) => 0.0035f); b.Pad(slime, -1, m, 3.0f, u => 0.10f, u => 1.05f + Dr(u), (u, v) => 0.0085f + 0.0050f * Sn(v * 3.1f) * (0.6f + Dr(u)), 40, 10); for (int i = 0; i < 5; i++) { float u = 0.10f + 0.20f * i; var e = b.Sho(m, (u - 0.5f) * 3.0f, 1.03f + Dr(u), b.R + 0.0110f); g.Ball(slime, e, 0.0090f, 1.3f); if (i % 2 == 0) { g.Tube(slime, g.Way(5, t => e - V(0, 0.040f * t, 0)), t => 0.0036f * (1.1f - 0.75f * t), 6); g.Ball(yellow, e - V(0, 0.044f, 0), 0.0050f, 1.4f); } } foreach (var (q, h, r) in new[] { (0.35f, 0.75f, 0.0135f), (-0.30f, 0.90f, 0.0105f), (0.75f, 1.05f, 0.0085f), (0.05f, 0.45f, 0.0080f) }) g.Ball(m > 0 == (r > 0.01f) ? yellow : slime, b.Sho(m, q, h, b.R + 0.0100f), r); // blisters
            });
            foreach (float m in ltSides) { b.Bracer(m, copper, rust, 0.40f, 0.84f, 0.0045f); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 5; i++) { float u = -0.8f + 0.55f * i; g.Tube(slime, g.Way(7, t => b.Fore(m, u, 0.30f + (0.18f + 0.30f * (float)Math.Abs(Sn(i * 2.1f))) * t, 0.0080f)), t => 0.0062f * (0.75f + 0.5f * t * t) * (t > 0.96f ? 0.5f : 1), 7); } }); b.Greave(m, copper, rust, 0.10f, 0.72f, 2.2f); }
            b.Belt(rust, copper, 0.592f, 0.0145f); b.OnSkirt(() => { for (int i = 0; i < 10; i++) { int q = i; float a = i * Tau / 10; b.Flap(i % 2 == 0 ? copper : rust, -1, a, 0.0320f, 0.582f, 0.468f, v => 1 + 0.10f * v, x => 0.020f * Sn(x * 4 + q * 2) + 0.010f * Sn(x * 11 + q), 0.0090f, null, 0, 8, 7); if (i % 2 == 0) { float l = 0.060f + 0.050f * (float)Math.Abs(Sn(i * 1.3f)); g.Tube(slime, g.Way(9, t => b.At(a + 0.05f, 0.590f - l * t, 0.0165f)), t => 0.0075f * (0.75f + 0.5f * t * t) * (t > 0.96f ? 0.5f : 1), 7); g.Ball(slime, b.At(a + 0.05f, 0.590f - l, 0.0165f), 0.0088f, 1.2f); } } });
        }

        // ---- Armor of Nil: it does not deflect; it engulfs. In its middle is a hole, everything on it leans toward the hole, and three arrows are still on their way in.
        [Armour("Armor of Nil")] private static void LtNilCut(Person p, Gear g) => LtCut(p, Stuff.Leather, 0x14143A, 0x3A2A9C, 0x101026, 0x0E0E20, 0x1A1840);
        [Plates("Armor of Nil")] private static void LtNil(Forge g, Person p)
        {
            var b = LtOn(g, p); int plate = g.Mat(Stuff.Chitin, 0x2A3ABC, 1.0f), dusk = g.Mat(Stuff.Chitin, 0x1A1C5C, 1.05f), violet = g.Mat(Stuff.Glow, 0xB040FF, 1, 0.9f), haze = g.Mat(Stuff.Glow, 0x5A3AE8, 0.6f, 0.5f), hole = g.Mat(Stuff.Cloth, 0x000002, 0.05f), star = g.Mat(Stuff.Glow, 0xE8E0FF, 1, 0.9f), wood = g.Mat(Stuff.Wood, 0x8A6A40), vane = g.Mat(Stuff.Feather, 0xC0C0D8);
            var c = b.At(0, 0.694f, 0.0120f);
            b.OnTrunk(() =>
            {
                // plates in a spiral, each drawn out toward the middle
                for (int ring = 2; ring >= 0; ring--) for (int i = 0; i < 9; i++) { float a = i * Tau / 9 + 0.38f * ring, r = 0.0360f + 0.0250f * ring, s = 0.0125f + 0.0042f * ring; float lx = Sn(a) * r, ly = Cs(a) * r * 1.05f; float an = lx / 0.078f, y = 0.694f + ly; if (y > 0.800f || y < 0.612f) continue; b.Plaque((i + ring) % 3 == 0 ? dusk : plate, an, y, QvPoly(0.15f, -1.7f, 0.95f, 0.1f, 0.75f, 0.95f, -0.55f, 1.05f, -0.95f, 0.35f, -0.35f, -0.5f), 0.0080f + 0.0018f * ring, -a + 0.45f, s, 0.75f); }
                for (int k = 0; k < 2; k++) for (int i = 0; i < 3; i++) { float a0 = i * Tau / 3 + k * 1.05f; g.Tube(k == 0 ? violet : haze, g.Way(18, t => { float r = 0.0235f + 0.060f * t * t, a = a0 + t * 2.3f; return b.C.On(0, LtBody.T(0.694f), new Vector2(Sn(a) * r, Cs(a) * r), 0.0150f - 0.003f * t); }), t => 0.0034f * (1.05f - t), 5); }
                g.Ball(hole, c + V(0, 0, -0.010f), 0.0265f); b.Lathe(hole, c + V(0, 0, 0.004f), V(0, 0, 1), 24, false, 0, 0.0245f, 0.0030f, 0.0225f, 0.0032f, 0.0001f); g.Ring(violet, c + V(0, 0, 0.0055f), V(0.05f, 0.1f, 1), 0.0250f, 0.0032f); g.Ring(haze, c + V(0, 0, 0.0025f), V(-0.1f, -0.05f, 1), 0.0305f, 0.0020f);
                // three arrows that did not come out behind
                foreach (var (dx, dy, l) in new[] { (0.62f, 0.45f, 0.058f), (-0.70f, 0.10f, 0.046f), (0.10f, -0.75f, 0.050f) }) { var way = V(dx * 0.55f, dy * 0.45f, 0.8f).normalized; var q = c + V(dx * 0.013f, dy * 0.013f, 0.004f); g.Tube(wood, q, q + way * l, 0.0010f, 0.0024f, 6); for (int i = 0; i < 3; i++) { var s = Turn.Along(way, Vector3.up) * V(Cs(i * Tau / 3), 0, Sn(i * Tau / 3)); int bone = g.Bone; g.S.Sheet(vane, 1, 3, (u, v) => q + way * (l * (0.62f + 0.38f * v)) + s * (0.0085f * u * Sn(0.5f + v * 2.2f)), (u, v) => (bone, bone, 0)); } }
            });
            b.Yoke(dusk, haze, a => 0.775f - 0.012f * Math.Abs(Sn(a * 4)) - 0.016f * LtBody.Front(a), 0.0050f, (a, v) => 0.0035f * v, 0.828f, 56, 6, 0.0018f);
            b.OnMantle(() => { for (int i = 0; i < 8; i++) { float a0 = -2.6f + 0.74f * i; int k = i; g.Tube(k % 2 == 0 ? violet : haze, g.Way(14, t => b.At(Mathf.Lerp(a0, a0 * 0.16f, t * t), 0.815f - 0.044f * t - 0.010f * Sn(t * 3.1f), 0.0072f, b.O)), t => 0.0030f * (1.05f - 0.75f * t), 5); } });
            foreach (float m in ltSides) b.OnShoulder(m, () =>
            {
                // the horizon: a black dome in two crooked rings, its shell coming off in splinters that will not fall
                b.Pad(hole, violet, m, 2.8f, u => 0.18f, u => 1.45f, (u, v) => 0.0045f, 18, 8, 0.0026f, (u, v) => 0.2f); var o = b.Arm(m); g.S.Loft(violet, Curve(36, t => { float q = -1.5f + 3.0f * t; return b.Sho(m, q, 0.92f + 0.30f * Sn(q * 1.1f), b.R + 0.0150f); }), t => Vector2.one * 0.0030f * Sn(0.15f + t * 2.85f), Statue.Circle6, Vector3.up, One(g.Bone), false); for (int i = 0; i < 9; i++) { float q = -1.15f + 0.29f * i, h = i % 2 == 0 ? 0.66f : 1.22f; var at = b.Sho(m, q, h, b.R + 0.0100f + 0.0035f * (i % 3)); b.Cutout(i % 3 == 0 ? dusk : plate, at, at - o + V(0.02f * Sn(i * 3), 0, 0.02f * Cs(i * 2)), V(0.3f * Sn(i), 1, 0.4f), QvPoly(0, 1.1f, 0.75f, 0.3f, 0.45f, -0.9f, -0.35f, -1, -0.85f, 0.1f), 0.0150f, 0.0030f, 0.7f); } for (int i = 0; i < 5; i++) LtBead(g, star, b.Sho(m, -1 + 0.5f * i, 0.45f + 0.25f * (i * 2 % 5), b.R + 0.0060f), 0.0020f);
            });
            foreach (float m in ltSides) { b.Bracer(m, dusk, violet, 0.38f, 0.90f, 0.0045f); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 4; i++) { var at = b.Fore(m, 0.3f + 0.5f * (i % 2), 0.42f + 0.13f * i, 0.0100f); b.Cutout(plate, at, b.Fore(m, 0.3f, 0.5f, 0.05f) - b.Fore(m, 0.3f, 0.5f), b.Elbow(m) - b.Hand(m), QvPoly(0, 1.1f, 0.75f, 0.3f, 0.45f, -0.9f, -0.35f, -1, -0.85f, 0.1f), 0.0130f, 0.0026f, 0.7f); } }); b.Greave(m, dusk, haze, 0.02f, 0.78f, 2.5f, (u, v) => 0.004f * Sn(u * 3.1f)); }
            // the skirt is coming apart from below
            b.Belt(dusk, violet, 0.592f, 0.0135f); b.OnSkirt(() => { for (int j = 0; j < 4; j++) for (int i = 0; i < 12; i++) { float a = (i + 0.5f * (j & 1)) * Tau / 12, y = 0.560f - 0.036f * j; if (j == 3 && i % 2 == 0) continue; float s = 0.0225f - 0.0035f * j, off = 0.0060f + 0.0045f * j; b.Plaque((i * 2 + j) % 5 == 0 ? haze : (i + j) % 2 == 0 ? plate : dusk, a, y, QvPoly(0, 1.05f, 0.85f, 0.45f, 0.60f, -0.85f, -0.30f, -1.05f, -0.90f, 0.05f), off + 0.0045f, 0.25f * Sn(i * 2 + j), s, 0.72f); } });
        }

        // ---- Armor of the Blue Depths: "Uh, I found this in an Ocean Trench, it seems pretty powerful..." A diver's coat. The glass on its breast still shows what looked in last; the trench has moved into the rest.
        [Armour("Armor of the Blue Depths")] private static void LtDepthCut(Person p, Gear g) => LtCut(p, Stuff.Leather, 0x16243A, 0x2A8AB8, 0x14202E, 0x1A1E2A, 0x2A2238);
        [Plates("Armor of the Blue Depths")] private static void LtDepth(Forge g, Person p)
        {
            var b = LtOn(g, p); int bronze = g.Mat(Stuff.Gold, 0x8A5A8C, 0.9f), verd = g.Mat(Stuff.Chitin, 0x2E7EA8, 1.0f), dark = g.Mat(Stuff.Leather, 0x0C1420), water = g.Mat(Stuff.Slime, 0x38D0C8, 1.1f, 0.5f), glow = g.Mat(Stuff.Glow, 0x80FFE8, 1, 1.1f), weed = g.Mat(Stuff.Leaf, 0x2A6E8C, 1.0f), weed2 = g.Mat(Stuff.Leaf, 0x6A3E7C, 1.0f), barn = g.Mat(Stuff.Bone, 0xA8C4CC, 0.95f), shell = g.Mat(Stuff.Slime, 0x7A5AA0, 1.0f), rope = g.Mat(Stuff.Leather, 0x4A5A5A), tooth = g.Mat(Stuff.Horn, 0xD8F0F0);
            void Barnacle(Vector3 at, Vector3 o, float r) => b.Lathe(barn, at, o, 8, true, 0, r, r * 0.9f, r * 0.62f, r * 0.95f, r * 0.40f, r * 0.5f, r * 0.28f, r * 0.45f, 0.0002f);
            b.OnTrunk(() =>
            {
                b.Shell(verd, bronze, -1.05f, 1.05f, u => 0.782f - 0.050f * (float)Sure.Pow(2 * u - 1, 2), u => 0.628f + 0.010f * Math.Abs(2 * u - 1), 0.0060f, (u, v) => 0.0050f * Sn(v * 3.1f)); // the breast of the suit and its porthole
                var c = b.At(0, 0.695f, 0.0110f); var o = V(0, 0, 1); b.Lathe(bronze, c, o, 26, false, -0.004f, 0.0400f, 0.006f, 0.0410f, 0.012f, 0.0380f, 0.013f, 0.0300f, 0.006f, 0.0290f); b.Lathe(water, c + o * 0.0125f, o, 22, false, 0, 0.0298f, 0.0025f, 0.0220f, 0.0040f, 0.0100f, 0.0042f, 0.0002f); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.2f; b.Stud(verd, c + V(Sn(a), Cs(a), 0) * 0.0350f + o * 0.0125f, o, 0.0042f); } g.Tube(dark, g.Way(26, t => c + o * (0.0165f - 0.0010f * t) + V(Sn(t * 10), Cs(t * 10), 0) * (0.0245f * (1 - t * 0.86f))), t => 0.0036f * (0.35f + 0.8f * t), 6); g.Ball(glow, c + o * 0.0170f, 0.0040f); // a tentacle, and an eye
                foreach (var (a, y, r) in new[] { (0.72f, 0.735f, 0.0090f), (0.84f, 0.715f, 0.0065f), (0.66f, 0.712f, 0.0055f), (-0.78f, 0.650f, 0.0085f), (-0.66f, 0.638f, 0.0060f), (-0.90f, 0.668f, 0.0055f) }) Barnacle(b.At(a, y, 0.0100f), b.Out(a, y), r); b.Strap(rope, 0.0075f, 0.0125f, 34, t => new Vector2(1.0f - t * Tau, 0.700f + 0.060f * Cs(t * Tau)), 0.0034f);
            });
            // the neck ring for a helmet that is gone, bolted
            b.OnMantle(() => { float q = b.Hooded ? 0.0720f : 0.0560f; g.Tube(bronze, g.Way(40, t => { float a = t * Tau; return V(Sn(a) * q * 1.06f, 0.822f - 0.012f * Cs(a), -0.010f + Cs(a) * q); }), t => 0.0095f, 10); for (int i = 0; i < 12; i++) { float a = i * Tau / 12; b.Stud(verd, V(Sn(a) * (q + 0.008f) * 1.06f, 0.824f - 0.012f * Cs(a), -0.010f + Cs(a) * (q + 0.008f)), V(Sn(a), 0.4f, Cs(a)).normalized, 0.0046f); } });
            foreach (float m in ltSides) b.OnShoulder(m, () =>
            {
                // a great scallop grown over the joint
                b.Pad(shell, -1, m, 2.9f, u => 0.16f, u => 1.48f + 0.10f * Math.Abs(Sn(u * 25)), (u, v) => 0.0055f + 0.0065f * Math.Abs(Sn(u * 25)) * (0.25f + 0.75f * v) + 0.005f * Sn(v * 2.6f), b.Stand ? 64 : 40, 7, 0, (u, v) => 0.62f + 0.38f * Math.Abs(Sn(u * 25))); for (int k = 0; k < 2; k++) g.Tube(k == 0 ? verd : bronze, g.Way(30, t => b.Sho(m, (t - 0.5f) * 2.9f, 0.70f + 0.42f * k, b.R + 0.0095f + 0.0062f * Math.Abs(Sn(t * 25)) * (0.5f + 0.3f * k))), t => 0.0018f, 5); foreach (var (q, h, r) in new[] { (0.55f, 0.55f, 0.0085f), (0.78f, 0.72f, 0.0065f), (-0.5f, 0.62f, 0.0070f) }) { var at = b.Sho(m, q, h, b.R + 0.0095f); Barnacle(at, (at - b.Arm(m)).normalized, r); }
                if (m < 0) { var a0 = b.Sho(m, 0.30f, 1.05f, b.R + 0.008f); Vector3 L(float t) => a0 + V(-0.060f * Sn(t * 2.0f), 0.030f * Sn(t * 3.0f), 0.070f * t); g.Tube(dark, g.Way(14, L), t => 0.0042f * (1.05f - 0.6f * t), 6); g.Ball(glow, L(1), 0.0088f); for (int i = 0; i < 3; i++) g.Horn(dark, L(0.92f), V(Sn(i * 2.1f) * 0.6f, Cs(i * 2.1f) * 0.6f, 0.6f).normalized, Vector3.zero, 0.018f, 0.0018f, 0, 4); } // what lures them
                else for (int i = 0; i < 4; i++) g.Horn(tooth, b.Sho(m, -0.6f + 0.4f * i, 1.50f, b.R + 0.008f), V(m * 0.35f, -1, 0).normalized, Vector3.zero, 0.030f, 0.0052f, 0, 6);
            });
            foreach (float m in ltSides) { b.Bracer(m, verd, bronze, 0.40f, 0.86f, 0.0050f); b.OnBone(m > 0 ? RFore : LFore, () => { g.Tube(weed, g.Way(24, t => b.Fore(m, t * 11, 0.40f + 0.48f * t, 0.0085f)), t => 0.0042f, 5); Barnacle(b.Fore(m, 0.6f, 0.55f, 0.0060f), b.Fore(m, 0.6f, 0.55f, 0.02f) - b.Fore(m, 0.6f, 0.55f), 0.0080f); }); b.Greave(m, verd, bronze, 0.05f, 0.75f, 2.6f, (u, v) => 0.004f * Sn(u * 3.1f)); }
            b.Belt(g.Mat(Stuff.Leather, 0x3A2A4C), bronze, 0.592f, 0.0160f); b.OnSkirt(() =>
            {
                for (int i = 0; i < 14; i++) { float a = i * Tau / 14, l = 0.135f + 0.050f * (float)Math.Abs(Sn(i * 1.7f)); int q = i; b.Flap(i % 3 == 1 ? weed2 : weed, -1, a, 0.0185f, 0.584f, 0.584f - l, v => (0.75f + 0.25f * Sn(v * 14 + q)) * (1.05f - 0.75f * v * v), null, 0.0110f + 0.003f * (i & 1), (x, v) => 0.010f * Sn(v * 8 + q * 1.3f + x) * v, 0, 4, 12); }
                // lead for the way down, an anchor for the way back
                foreach (float a in new[] { -1.15f, -0.75f, 0.95f, 1.35f }) { var c = b.At(a, 0.590f, 0.0200f); b.Cutout(dark, c, b.Out(a, 0.59f), Vector3.up, QvPoly(-0.8f, -1, 0.8f, -1, 0.8f, 1, -0.8f, 1), 0.0150f, 0.0060f, 0.85f); } var n = b.At(0.30f, 0.520f, 0.0230f); var u = b.Out(0.3f, 0.52f); var x = Vector3.Cross(Vector3.up, u); g.Tube(bronze, n + V(0, 0.034f, 0), n - V(0, 0.034f, 0), 0.0036f, 0.0036f, 7); g.Tube(bronze, n + V(0, 0.020f, 0) - x * 0.014f, n + V(0, 0.020f, 0) + x * 0.014f, 0.0030f, 0.0030f, 6); g.Ring(bronze, n + V(0, 0.040f, 0), u, 0.0070f, 0.0022f); g.Tube(bronze, g.Way(14, t => n + V(0, -0.034f + 0.022f * (2 * t - 1) * (2 * t - 1), 0) + x * (0.0255f * (2 * t - 1))), t => 0.0040f, 7); foreach (float m in ltSides) g.Horn(bronze, n + x * (m * 0.0245f) + V(0, -0.014f, 0), V(0, 1, 0) - x * m * 0.35f, Vector3.zero, 0.0150f, 0.0056f, 0, 5);
            });
        }

        // ---- Bonemail of the Fallen: bones and flesh of many poor victims, none of them asked. Jaws for lames, skulls for shoulders, and what held them together is still wet.
        [Armour("Bonemail of the Fallen")] private static void LtFallenCut(Person p, Gear g) => LtCut(p, Stuff.Flesh, 0x6A1428, 0x8A7048, 0x3A1420, 0x3A2018, 0x5A2A20);
        [Plates("Bonemail of the Fallen")] private static void LtFallen(Forge g, Person p)
        {
            var b = LtOn(g, p); int bone = g.Mat(Stuff.Bone, 0xE4D49C, 1.0f), old = g.Mat(Stuff.Bone, 0xB89A60, 0.95f), flesh = g.Mat(Stuff.Slime, 0x8E1830, 0.95f), meat = g.Mat(Stuff.Flesh, 0x5E0A24, 1.0f), tooth = g.Mat(Stuff.Bone, 0xF4ECCC, 1.05f), dark = g.Mat(Stuff.Cloth, 0x0A0206), ember = g.Mat(Stuff.Glow, 0xE02838, 0.8f, 0.5f), fly = g.Mat(Stuff.Chitin, 0x1A2018);
            b.OnTrunk(() =>
            {
                // rows of jaws, chin down, their teeth upward
                for (int j = 0; j < 4; j++) for (int i = 0; i < 7; i++) { float a = (i + 0.5f * (j & 1)) * Tau / 7, y = 0.752f - 0.042f * j; int s = (i + j) % 3 == 0 ? old : bone; b.Line(s, 0.0062f, 0.0105f, 12, t => new Vector2(a + 0.40f * (2 * t - 1), y - 0.022f * (1 - (float)Sure.Pow(Math.Abs(2 * t - 1), 2.2)) + 0.004f), null, 7, t => 0.85f + 0.45f * Bell(t, 0.5f, 0.2f)); for (int k = 0; k < 6; k++) { float t = (k + 1) / 7f; float ya = y - 0.022f * (1 - (float)Sure.Pow(Math.Abs(2 * t - 1), 2.2)) + 0.006f; if ((i * 3 + k + j) % 7 == 0) continue; g.Horn(tooth, b.At(a + 0.40f * (2 * t - 1), ya, 0.0125f), V(0, 1, 0), Vector3.zero, 0.0110f, 0.0036f, 0, 5); } }
                for (int i = 0; i < 10; i++) { float a = i * 0.63f + 0.3f; b.Line(flesh, 0.0040f, 0.0065f, 10, t => new Vector2(a + 0.25f * Sn(t * 5 + i), 0.770f - 0.160f * t), null, 6, t => 0.7f + 0.5f * Sn(t * 9 + i)); }
            });
            b.Yoke(meat, flesh, a => 0.782f - 0.012f * Math.Abs(Sn(a * 5)) - 0.014f * LtBody.Front(a), 0.0040f, (a, v) => 0.0030f * Sn(a * 13) * v, 0.828f, 50, 6, 0.0036f); // necks strung on a sinew: vertebrae
            b.OnMantle(() => { for (int i = 0; i < 22; i++) { float a = i * Tau / 22; bool back = Cs(a) < -0.4f; var c = b.At(a, 0.800f - 0.014f * LtBody.Front(a), 0.0090f, b.O); var o = b.O.Out(a, LtBody.T(0.8f)); b.Lathe(i % 3 == 0 ? old : bone, c - o * 0.002f, o, 8, false, 0, 0.0088f, 0.005f, 0.0080f, 0.0052f, 0.0040f); if (!back) g.Horn(bone, c + o * 0.002f, (o + V(0, -0.6f, 0)).normalized, V(0, -0.3f, 0), 0.0210f, 0.0042f, 0, 5); } });
            foreach (float m in ltSides) b.OnShoulder(m, () =>
            {
                b.Pad(meat, flesh, m, 2.9f, u => 0.25f, u => 1.62f + 0.10f * Sn(u * 17), (u, v) => 0.0030f + 0.0025f * Sn(u * 17 + v * 4), 20, 7, 0.0036f); var at = b.Sho(m, 0.25f, 1.02f, b.R + 0.004f); b.Skull(m > 0 ? bone : old, ember, at + V(m * 0.010f, 0.004f, 0.006f), V(m * 0.75f, 0.20f, 0.65f), V(-m * 0.35f, 1, -0.10f), 0.0330f); // it looks where he looks
                for (int i = 0; i < 4; i++) g.Horn(i % 2 == 0 ? bone : old, b.Sho(m, -1.05f + 0.35f * i, 1.10f + 0.10f * i, b.R - 0.002f), V(m, -0.10f, -0.9f + 0.45f * i).normalized, V(0, 0.45f, 0), 0.052f - 0.004f * i, 0.0068f, 0, 7); g.Drips(flesh, new[] { b.Sho(m, -0.8f, 1.65f, b.R), b.Sho(m, 0, 1.65f, b.R + 0.004f), b.Sho(m, 0.8f, 1.65f, b.R) }, 6, 0.034f, 0.0046f);
            });
            foreach (float m in ltSides) { b.Bracer(m, meat, flesh, 0.38f, 0.90f, 0.0035f); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 4; i++) g.Horn(i % 2 == 0 ? bone : old, b.Fore(m, 0.1f + 0.3f * (i % 2), 0.86f - 0.12f * i, 0.002f), (b.Elbow(m) - b.Hand(m)).normalized + V(m * 0.7f, 0, 0), Vector3.zero, 0.042f, 0.0060f, 0, 6); }); b.OnBone(m > 0 ? RShin : LShin, () => { for (int i = 0; i < 5; i++) { float v = 0.08f + 0.15f * i; g.Tube(i % 2 == 0 ? bone : old, g.Way(12, t => b.Shin(m, 1.5708f + 2.4f * (t - 0.5f), v + 0.05f * Sn(t * 3.1f), 0.0060f)), t => 0.0050f * (0.6f + 0.6f * Sn(t * 3.1f)), 6); } }); }
            // hands that held on, for a skirt
            b.Belt(meat, bone, 0.592f, 0.0145f); b.OnSkirt(() =>
            {
                for (int i = 0; i < 8; i++) { float a = i * Tau / 8; var o = b.Out(a, 0.5f); var x = Vector3.Cross(Vector3.up, o); int s = i % 2 == 0 ? bone : old; foreach (float m in ltSides) g.Tube(s, b.At(a, 0.582f, 0.0140f) + x * (m * 0.0050f), b.At(a, 0.520f, 0.0160f) + x * (m * 0.0036f), 0.0040f, 0.0034f, 6); var w = b.At(a, 0.514f, 0.0170f); g.Ball(s, w, 0.0092f, 0.8f); for (int k = 0; k < 5; k++) { float s0 = (k - 2) * 0.32f; Vector3 F(float t) => w + x * (Sn(s0) * 0.050f * t) + V(0, -0.056f * t * Cs(s0) * (k == 0 ? 0.65f : 1), 0) + o * (0.010f * Sn(t * 3.1f) - 0.016f * t * t); g.Tube(s, g.Way(b.Stand ? 9 : 5, F), t => 0.0032f * (1.1f - 0.5f * t) * (1 + 0.25f * Cs(t * 18)), 5); } } for (int i = 0; i < 8; i++) b.Flap(meat, -1, (i + 0.5f) * Tau / 8, 0.0270f, 0.584f, 0.450f, v => 1 - 0.3f * v, x => 0.016f * Sn(x * 6 + i), 0.0080f, null, 0, 4, 6);
            });
            b.OnBone(Hips, () => { for (int i = 0; i < 3; i++) { var c = b.At(-0.6f + 0.5f * i, 0.625f + 0.02f * (i & 1), 0.0300f); g.Ball(fly, c, 0.0032f, 0.8f); } }); // the stench brings company
        }

        // ---- Carrier's Suit: "Even the non-living are required to look formal whilst performing a job." Tailcoat, starched shirt, white lily; the straps are for the coffin.
        [Armour("Carrier's Suit")] private static void LtCarrierCut(Person p, Gear g) => LtCut(p, Stuff.Cloth, 0x222A40, 0x3A4258, 0x2A2E3A, 0x08080A, 0x5A3A24);
        [Plates("Carrier's Suit")] private static void LtCarrier(Forge g, Person p)
        {
            var b = LtOn(g, p); int coat = g.Mat(Stuff.Cloth, 0x2C3650, 1.05f), silk = g.Mat(Stuff.Leather, 0x4A5468, 1.05f), shirt = g.Mat(Stuff.Cloth, 0xF2F0EC, 1.05f), pleat = g.Mat(Stuff.Cloth, 0xC8C6C4), tie = g.Mat(Stuff.Leather, 0x06070A), silver = g.Mat(Stuff.Steel, 0xC8CCD4), lily = g.Mat(Stuff.Leaf, 0xFFFDF4, 1.05f), leaf = g.Mat(Stuff.Leaf, 0x3E6A34), pollen = g.Mat(Stuff.Slime, 0xE8A020), wood = g.Mat(Stuff.Wood, 0x6A4024), strap = g.Mat(Stuff.Leather, 0x4A2E1C), light = g.Mat(Stuff.Glow, 0xA8D8FF, 0.8f, 0.5f); QvCase on = b.Hooded ? b.O : b.C; float T(float y) => LtBody.T(y);
            b.OnTrunk(() =>
            {
                b.Shell(shirt, -1, -0.62f, 0.62f, u => 0.822f, u => 0.606f, 0.0050f, (u, v) => 0.0014f * Math.Abs(Sn(u * 25)) * (Math.Abs(u - 0.5f) > 0.10f ? 1 : 0), 34, 10, 0, on, (u, v) => 0.86f + 0.14f * Math.Abs(Sn(u * 25))); for (int i = 0; i < 4; i++) b.Stud(silver, on.At(0, T(0.752f - 0.034f * i), 0.0062f), on.Out(0, T(0.752f - 0.034f * i)), 0.0036f);
                // the coat: cut away in front, silk lapels, two rows of buttons
                foreach (float m in ltSides) { b.Shell(coat, silk, m * 0.42f, m * 2.0f, u => 0.800f - 0.020f * u, u => 0.592f, 0.0085f, null, 14, 10, 0.0020f, on); Vector3 La(float u, float v) { float inn = 0.17f + 0.21f * (float)Sure.Pow(v, 0.8), y = 0.812f - 0.168f * v, w = (v < 0.30f ? 0.16f + 0.42f * v : v < 0.36f ? 0.20f : 0.50f * (1 - (v - 0.36f) / 0.64f)) + 0.04f; return on.At(m * (inn + w * u), T(y), 0.0130f + 0.0030f * Sn(u * 3.1f)); } g.Sheet(silk, 5, 22, (u, v) => La(m > 0 ? u : 1 - u, v)); g.Tube(silk, g.Way(18, t => La(0, t)), t => 0.0028f, 6); for (int i = 0; i < 3; i++) b.Stud(silver, on.At(m * 0.50f, T(0.668f - 0.026f * i), 0.0095f), on.Out(m * 0.5f, T(0.65f)), 0.0056f, 0.5f); }
                // the bow, and the lily
                var c = on.At(0, T(0.806f), 0.0130f); foreach (float m in ltSides) { int bone = g.Bone; g.S.Loft(tie, Curve(6, t => c + V(m * (0.003f + 0.027f * t), 0, 0.002f * Sn(t * 3))), t => new Vector2(0.0045f + 0.0105f * t, 0.0040f), Statue.Circle8, Vector3.up, t => (bone, bone, 0), false, 160); } g.Ball(tie, c + V(0, 0, 0.003f), 0.0062f); var f = on.At(-0.62f, T(0.752f), 0.0180f); var o = (on.Out(-0.62f, T(0.752f)) + V(0, 0.35f, 0)).normalized; for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var w = Turn.Along(o, Vector3.up) * V(Sn(a), 0, Cs(a)); b.Scale(lily, f, w + o * (i % 2 == 0 ? 0.75f : 0.95f), o - w * 0.3f, 0.0078f, 0.0290f, 0.7f, 0.15f, 0.22f); } g.Tube(pollen, f, f + o * 0.0190f, 0.0014f, 0.0022f, 5); b.Scale(leaf, f, V(0.25f, -1, 0.2f), o, 0.0065f, 0.034f, 0.7f); b.Cutout(shirt, on.At(0.66f, T(0.744f), 0.0125f), on.Out(0.66f, T(0.744f)), Vector3.up, QvPoly(-1, -0.5f, 1, -0.5f, 0.9f, 0.7f, 0.35f, 0.2f, 0, 1, -0.4f, 0.2f, -0.9f, 0.8f), 0.0120f, 0.0020f);
            });
            foreach (float m in ltSides) b.OnShoulder(m, () =>
            {
                // pads worn flat by the box; its corner and one of its handles came along
                b.Pad(coat, silk, m, 2.6f, u => 0.10f, u => 1.58f, (u, v) => 0.0030f + 0.0025f * Sn(v * 3.1f), 16, 7, 0.0026f); b.Pad(strap, tie, m, 1.3f, u => 0.12f, u => 1.20f, (u, v) => 0.0085f, 10, 6, 0.0024f); foreach (float q in new[] { -0.52f, 0, 0.52f }) b.Stud(silver, b.Sho(m, q, 1.08f, b.R + 0.0085f), (b.Sho(m, q, 1.08f, 0.1f) - b.Arm(m)).normalized, 0.0046f); var c = b.Sho(m, 0, 1.32f, b.R + 0.0130f); var o = V(m, 0, 0); g.Tube(silver, g.Way(12, t => { float a = 3.1416f * t; return c + V(m * (0.004f + 0.014f * Sn(a)), -0.010f * Sn(a), 0.024f * Cs(a)); }), t => 0.0042f, 8); foreach (float z in ltSides) b.Lathe(silver, c + V(-m * 0.004f, 0, z * 0.024f), o, 12, false, 0, 0.0085f, 0.004f, 0.0080f, 0.007f, 0.0040f, 0.0072f, 0.0001f);
            });
            foreach (float m in ltSides) { b.LongSleeve(m, coat, silk); b.Bracer(m, shirt, pleat, 0.80f, 0.93f, 0.0060f); b.OnBone(m > 0 ? RFore : LFore, () => b.Stud(silver, b.Fore(m, 0.7f, 0.87f, 0.0065f), (b.Fore(m, 0.7f, 0.87f, 0.03f) - b.Fore(m, 0.7f, 0.87f, 0.0f)).normalized, 0.0046f)); b.Greave(m, silk, silver, 0.40f, 0.98f, 4.6f, null, 0.0040f); }
            // tails, a watch, the measuring tape
            b.Belt(silk, -1, 0.594f, 0.0170f, 0.0090f); b.OnSkirt(() => { foreach (float m in ltSides) { b.Flap(coat, silk, 3.1416f - m * 0.42f, 0.0470f, 0.592f, 0.290f, v => 1 - 0.35f * v, x => 0.030f * x * m * -1, 0.0120f, (x, v) => 0.004f * Sn(x * 4 + v * 5) * v, 0.0022f, 6, 14); b.Flap(coat, silk, m * 1.42f, 0.0620f, 0.592f, 0.440f, v => 1, x => 0.075f * Math.Max(0, -x * m) * -1 + 0.075f * Math.Max(0, x * m * 0 + 0.5f + 0.5f * x * m), 0.0100f, null, 0.0022f, 8, 9); b.Stud(silver, b.At(3.1416f - m * 0.30f, 0.590f, 0.0150f), b.Out(3.1416f - m * 0.3f, 0.59f), 0.0062f); } b.Swag(silver, -0.10f, 0.612f, -0.85f, 0.606f, 0.024f, 0.0018f, 0.0165f, 14); b.Flap(strap, tie, 0.55f, 0.0110f, 0.586f, 0.470f, null, null, 0.0190f); });
            b.OnBone(Hips, () => { var c = b.At(0.0f, 0.594f, 0.0110f); b.Cutout(wood, c, V(0, 0, 1), Vector3.up, QvPoly(-0.42f, 1, 0.42f, 1, 0.72f, 0.42f, 0.40f, -1, -0.40f, -1, -0.72f, 0.42f), 0.0210f, 0.0045f, 0.85f); b.Cutout(silver, c + V(0, 0.003f, 0.005f), V(0, 0, 1), Vector3.up, QvPoly(-0.2f, 1, 0.2f, 1, 0.2f, 0.4f, 0.7f, 0.4f, 0.7f, 0, 0.2f, 0, 0.2f, -1, -0.2f, -1, -0.2f, 0, -0.7f, 0, -0.7f, 0.4f, -0.2f, 0.4f), 0.0105f, 0.0016f); });
        }
        [Relic("Acid Armor", 0.55f)] [Relic("Armor of Nil", 0.55f)] [Relic("Armor of the Blue Depths", 0.55f)] [Relic("Bonemail of the Fallen", 0.55f)] [Relic("Carrier's Suit", 0.55f)] private static void LtStand4(Forge g) => LtStand(g);
    }
}
