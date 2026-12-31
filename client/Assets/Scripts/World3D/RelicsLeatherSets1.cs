using System;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Leather armours of the sets, first part: the treasure hunter's, the acidified assassin's, the horticultural huntress's, the crystal kunoichi's, the vampire's.
    public static partial class Sculptor
    {
        // ---- Ornate Armor: what the Genie's lamp was melted into. Its lid sits on one shoulder, the lamp itself, still smoking, on the other; every coin he found hangs from the belt.
        [Armour("2ArcherST2")] private static void LtGenieCut(Person p, Gear g) => LtCut(p, Stuff.Leather, 0x8F6A34, 0x3FA898, 0x5A4630, 0x6A4522, 0x5A3818, 2);
        [Plates("2ArcherST2")] private static void LtGenie(Forge g, Person p)
        {
            var b = LtOn(g, p); int gold = g.Mat(Stuff.Gold, 0xE0AC3C, 1.05f), old = g.Mat(Stuff.Gold, 0xA87830, 0.95f), mint = g.Mat(Stuff.Crystal, 0x8CF0D0, 1.05f, 0.5f), smoke = g.Mat(Stuff.Glow, 0x90F0D8, 0.9f, 0.7f), silk = g.Mat(Stuff.Cloth, 0x2F9C8C, 1.05f), paper = g.Mat(Stuff.Cloth, 0xD9C08A), wax = g.Mat(Stuff.Slime, 0xA02020), dark = g.Mat(Stuff.Leather, 0x3A2412);
            b.OnTrunk(() =>
            {
                // lamellae like the lamp's own fluting, and the lamp's stone
                b.Scales((j, i) => (i + j) % 5 == 0 ? old : gold, 0.632f, 0.705f, 3, 22, 0.0150f, 0.040f, 0, Tau, 0.0050f, 0.42f, 0.35f, 0.05f);
                b.Strap(silk, 0.0190f, 0.0125f, 26, t => new Vector2(-0.95f + 2.0f * t, 0.775f - 0.165f * t), 0.0035f, b.O); foreach (float k in new[] { -1f, 1 }) b.Line(gold, 0.0016f, 0.0160f, 26, t => new Vector2(-0.95f + 2.0f * t, 0.775f - 0.165f * t + k * 0.0165f), b.O);
                b.Plaque(gold, 0.03f, 0.690f, QvStar(12, 0.72f), 0.0195f, 0, 0.0320f, 0.72f); b.Plaque(mint, 0.03f, 0.690f, qvDiamond, 0.0285f, 0, 0.0235f, 0.52f); b.Studs(mint, 0.0036f, 0.0225f, 2, t => new Vector2(-0.24f + 0.54f * t, 0.690f), b.C);
            });
            b.Yoke(gold, old, a => 0.792f - 0.022f * LtBody.Front(a), 0.0040f, null, 0.822f, 36, 4); b.OnMantle(() => { for (int i = 0; i < 18; i++) { float a = (i + 0.5f) * Tau / 18, y = 0.790f - 0.022f * LtBody.Front(a); if (i % 2 == 0) b.Plaque(mint, a, y, qvDrop, 0.0095f, 3.14f, 0.0088f, 0.6f, true, 0, b.O); else b.Plaque(old, a, y, QvRound(8, q => 1), 0.0080f, 0, 0.0052f, 0.7f, true, 0, b.O); } }); foreach (float m in ltSides) b.Greave(m, gold, old, 0.16f, 0.62f, 2.2f, (u, v) => 0.004f * Sn(u * 3.1f));
            // the lid on the right shoulder, its knob outward
            b.OnShoulder(1, () => { var o = b.Arm(1) + V(-0.004f, 0.002f, 0); var d = V(1, 0.42f, 0.12f).normalized; b.Lathe(gold, o, d, 24, false, -0.012f, b.R * 1.16f, 0.004f, b.R * 1.22f, 0.010f, b.R * 1.20f, 0.013f, b.R * 1.04f, 0.028f, b.R * 0.98f, 0.044f, b.R * 0.78f, 0.054f, b.R * 0.50f, 0.058f, b.R * 0.20f, 0.066f, b.R * 0.17f, 0.069f, b.R * 0.30f, 0.076f, b.R * 0.34f, 0.083f, b.R * 0.24f, 0.092f, b.R * 0.04f); var t0 = Turn.Along(d, Vector3.forward); for (int i = 0; i < 12; i++) { float a = i * Tau / 12; var w = t0 * V(Cs(a), 0, Sn(a)); b.Stud(i % 2 == 0 ? mint : old, o + d * 0.004f + w * b.R * 1.215f, w, 0.0062f); g.Tube(old, g.Way(5, t => o + d * (0.014f + 0.038f * t) + w * b.R * (1.055f - 0.50f * t * t)), t => 0.0022f, 5); } });
            // the lamp on the left: belly, foot, handle, spout, and what still lives in it
            b.OnShoulder(-1, () => { var o = b.Arm(-1) + V(0, -0.004f, 0); var d = V(-1, 0.10f, 0).normalized; b.Lathe(gold, o, d, 24, false, -0.014f, b.R * 0.98f, 0.000f, b.R * 1.12f, 0.018f, b.R * 1.14f, 0.036f, b.R * 0.98f, 0.050f, b.R * 0.62f, 0.055f, b.R * 0.44f, 0.062f, b.R * 0.50f, 0.066f, b.R * 0.30f); foreach (float h in new[] { 0.004f, 0.034f }) g.Ring(old, o + d * h, d, b.R * (h < 0.01f ? 1.16f : 1.03f), 0.0028f); for (int i = 0; i < 9; i++) { float a = i * Tau / 9; var w = Turn.Along(d, Vector3.forward) * V(Cs(a), 0, Sn(a)); b.Stud(mint, o + d * 0.020f + w * b.R * 1.13f, w, 0.0064f); } var s0 = o + V(-0.022f, -0.004f, b.R * 0.95f); g.Tube(gold, g.Way(14, t => s0 + V(-0.030f * t - 0.020f * t * t, -0.016f * Sn(t * 3.1f) + 0.034f * t * t, 0.062f * t - 0.012f * t * t)), t => 0.0165f * (1 - 0.62f * t) + (t > 0.9f ? 0.0025f : 0), 9); var e = s0 + V(-0.050f, 0.034f, 0.050f); g.Tube(smoke, g.Way(16, t => e + V(-0.014f * Sn(t * 7) * (0.4f + t), 0.004f + 0.042f * t, 0.012f * Cs(t * 6) * t)), t => 0.0062f * Sn(0.35f + t * 2.6f) + 0.0004f, 7); });
            // the find: coins on two strings, a map, the wax of a broken seal
            b.Belt(dark, gold, 0.592f, 0.0165f); b.OnSkirt(() =>
            {
                for (int k = 0; k < 2; k++) for (int i = 0; i < 6 - k; i++) { float a0 = -1.55f + (i + 0.5f * k) * 0.52f, a1 = a0 + 0.52f; float y = 0.572f - 0.040f * k; b.Swag(old, a0, y, a1, y, 0.022f, 0.0016f, 0.014f, 8); for (int c = 0; c < 3; c++) { float t = (c + 0.5f) / 3, a = Mathf.Lerp(a0, a1, t), h = y - 0.022f * 4 * t * (1 - t) - 0.011f; b.Cutout(gold, b.At(a, h, 0.0155f), b.Out(a, h) + V(0.25f * Sn(i * 5 + c * 3), 0.1f, 0), Vector3.up, QvRound(b.Stand ? 14 : 8, q => 1), 0.0098f - 0.0012f * k, 0.0014f); } }
                Vector3 m = b.At(1.35f, 0.560f, 0.026f); g.Tube(paper, m + V(-0.012f, -0.044f, 0.030f), m + V(0.012f, 0.026f, -0.026f), 0.0118f, 0.0118f, 10); g.Wrap(silk, m + V(-0.003f, -0.017f, 0.009f), m + V(0.001f, -0.005f, 0.000f), 0.0122f, 2, 0.0036f); g.Ball(wax, m + V(0.010f, -0.010f, 0.012f), 0.0056f);
            });
            b.OnBone(Hips, () => { var at = b.At(0, 0.592f, 0.0110f); b.Lathe(gold, at, V(0, 0, 1), 18, false, -0.004f, 0.0215f, 0.003f, 0.0225f, 0.006f, 0.0195f, 0.0062f, 0.0170f); g.Ball(g.Mat(Stuff.Slime, 0xE8DDB8), at + V(0, 0, 0.0010f), 0.0168f, 0.98f); g.Tube(wax, at + V(-0.006f, 0.010f, 0.0175f), at + V(0.006f, -0.010f, 0.0175f), 0.0024f, 0.0006f, 5); });
            foreach (float m in ltSides) { b.Bracer(m, gold, old, 0.40f, 0.86f, 0.0050f); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 3; i++) b.Stud(mint, b.Fore(m, 0.2f, 0.48f + 0.15f * i, 0.0050f), (b.Fore(m, 0.2f, 0.5f, 0.02f) - b.Fore(m, 0.2f, 0.5f)).normalized, 0.0068f - 0.001f * i); }); }
        }

        // ---- Acidic Armor: rubber, glass and white glaze, made to nullify illnesses. The coat feeds itself from two canisters; the apron shows how often it was needed.
        [Armour("2AssassinST2")] private static void LtHazardCut(Person p, Gear g) => LtCut(p, Stuff.Leather, 0x3A434C, 0xBFE6E2, 0x2C3238, 0x22282C, 0x20262A);
        [Plates("2AssassinST2")] private static void LtHazard(Forge g, Person p)
        {
            var b = LtOn(g, p); int white = g.Mat(Stuff.Slime, 0xDDEFEE, 0.95f), rubber = g.Mat(Stuff.Leather, 0x262D32, 1.0f), steel = g.Mat(Stuff.Steel, 0xA8B4BC), acid = g.Mat(Stuff.Slime, 0xA6E01E, 1.15f, 0.55f), glass = g.Mat(Stuff.Slime, 0xC8F4E4, 1.0f, 0.10f), lime = g.Mat(Stuff.Slime, 0x7CB02A), burn = g.Mat(Stuff.Leather, 0x4C5A1A, 0.7f), black = g.Mat(Stuff.Leather, 0x0C0E10);
            b.OnTrunk(() =>
            {
                b.Shell(white, steel, -0.98f, 0.98f, u => 0.790f - 0.078f * (float)Sure.Pow(Math.Abs(2 * u - 1), 2), u => 0.622f + 0.022f * Math.Abs(2 * u - 1), 0.0070f, (u, v) => 0.0035f * Sn(v * 3.1f)); for (int i = 0; i < 6; i++) { float a = -0.86f + 0.344f * i; b.Stud(steel, b.At(a, 0.634f + 0.018f * Math.Abs(a), 0.0085f), b.Out(a, 0.634f), 0.0042f); }
                // the gauge
                var at = b.At(0, 0.688f, 0.0100f); var o = b.Out(0, 0.688f); b.Lathe(steel, at, o, 24, false, -0.004f, 0.0310f, 0.008f, 0.0320f, 0.012f, 0.0290f, 0.0122f, 0.0250f); g.Ball(acid, at + o * -0.004f, 0.0252f); b.Lathe(glass, at + o * 0.004f, o, 20, false, 0.0170f, 0.0125f, 0.0188f, 0.0001f); for (int i = 0; i < 7; i++) { float a = -1.9f + i * 0.63f; g.Tube(black, at + V(Sn(a) * 0.0195f, Cs(a) * 0.0195f, 0.0150f), at + V(Sn(a) * 0.0245f, Cs(a) * 0.0245f, 0.0130f), 0.0013f, 0.0013f, 5); } g.Tube(black, at + V(0, 0, 0.0215f), at + V(0.0130f, 0.0130f, 0.0190f), 0.0018f, 0.0008f, 5);
                // hoses round the ribs to the shoulders
                foreach (float m in ltSides) { b.Line(acid, 0.0066f, 0.0135f, 24, t => new Vector2(m * (0.34f + 1.36f * t), 0.682f - 0.040f * Sn(t * 3.14f) + 0.080f * t * t), b.C, 8); for (int i = 0; i < 6; i++) { float t = 0.08f + 0.16f * i; g.Ring(steel, b.At(m * (0.34f + 1.36f * t), 0.682f - 0.040f * Sn(t * 3.14f) + 0.080f * t * t, 0.0135f), V(m, 0, -0.4f * t), 0.0074f, 0.0018f); } }
            });
            // a neck of three rubber rings, higher in front: the mask closes on it
            for (int i = 0; i < 3; i++) { int k = i; b.OnMantle(() => { float q = (b.Hooded ? 0.0640f : 0.0500f) + 0.0030f * (2 - k); g.Tube(k == 1 ? white : rubber, g.Way(34, t => { float a = t * Tau; return V(Sn(a) * q * 1.05f, 0.822f + 0.0115f * k - 0.010f * Cs(a) + 0.006f * k * Math.Max(0, Cs(a)), -0.012f + Cs(a) * q); }), t => 0.0072f, 8); }); }
            foreach (float m in ltSides)
            {
                b.OnShoulder(m, () =>
                {
                    b.Pad(white, steel, m, 2.7f, u => 0.35f, u => 1.62f - 0.5f * Math.Abs(u - 0.5f), (u, v) => 0.004f + 0.004f * Sn(v * 3.1f)); // a cap of glaze
                    // the canister, strapped on, half empty on the left
                    var c = b.Sho(m, 0, 1.28f, b.R + 0.020f); var d = V(0, 0.10f, 1).normalized; float full = m > 0 ? 0.030f : 0.006f; g.Tube(acid, c - d * 0.032f, c + d * full, 0.0162f, 0.0162f, 12); g.Tube(glass, c + d * full, c + d * 0.032f, 0.0155f, 0.0155f, 12); foreach (float e in ltSides) b.Lathe(steel, c + d * (e * 0.030f), d * e, 14, false, 0, 0.0192f, 0.006f, 0.0196f, 0.010f, 0.0170f, 0.012f, 0.0080f, 0.019f, 0.0070f, 0.0205f, 0.0001f); foreach (float z in new[] { -0.012f, 0.014f }) g.Ring(rubber, c + d * z, d, 0.0178f, 0.0030f); b.Line(acid, 0, 0, 2, t => Vector2.zero);
                });
                b.Bracer(m, white, steel, 0.42f, 0.80f, 0.0055f, (u, v) => 0.010f * (1 - v) * (1 - v)); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 3; i++) g.Tube(lime, g.Way(6, t => b.Fore(m, 0.4f + 0.9f * i, 0.46f + (0.10f + 0.05f * i) * t, 0.0105f - 0.006f * t)), t => 0.0040f * (0.7f + 0.5f * t) * (t > 0.95f ? 0.4f : 1), 6); });
            }
            // the apron: glazed cloth, eaten through
            b.Belt(rubber, steel, 0.592f, 0.0165f); b.OnSkirt(() =>
            {
                float Rag(float x) => 0.016f * Sn(x * 5 + 1) + 0.012f * Sn(x * 11); b.Flap(white, rubber, 0, 0.062f, 0.580f, 0.392f, v => 1 + 0.22f * v, Rag, 0.0110f, (x, v) => 0.003f * Sn(x * 7 + v * 3), 0.0028f, 12, 12); foreach (var (a, y, s) in new[] { (-0.24f, 0.500f, 0.017f), (0.20f, 0.462f, 0.022f), (0.02f, 0.430f, 0.013f), (0.33f, 0.535f, 0.010f) }) { var hole = QvRound(11, q => 0.78f + 0.22f * Sn(q * 3 + a * 9)); b.Plaque(burn, a, y, hole, 0.0135f, 0, s * 1.28f, 0.9f); b.Plaque(black, a, y, hole, 0.0146f, 0, s, 0.95f); g.Tube(acid, g.Way(5, t => b.At(a, y - s * 0.8f - 0.026f * t, 0.0150f)), t => 0.0030f * (0.7f + 0.8f * t) * (t > 0.95f ? 0.3f : 1), 6); }
                foreach (float m in ltSides) for (int i = 0; i < 2; i++) b.Flap(rubber, white, m * (0.98f + 0.70f * i), 0.034f, 0.578f, 0.455f - 0.012f * i, v => 1 + 0.18f * v, null, 0.0100f);
            });
            // his mask, when he can do without
            b.OnBone(Hips, () => { var at = b.At(-1.00f, 0.545f, 0.030f); var o = V(-0.84f, 0.05f, 0.54f).normalized; var x = Vector3.Cross(Vector3.up, o).normalized; g.Ball(rubber, at, 0.0270f, 1.22f); foreach (float m in ltSides) { var e = at + x * (m * 0.0125f) + V(0, 0.010f, 0) + o * 0.0195f; b.Lathe(steel, e, o + x * (m * 0.25f), 14, false, 0, 0.0098f, 0.006f, 0.0104f, 0.0064f, 0.0078f); g.Ball(acid, e + o * 0.0020f, 0.0076f); } b.Lathe(steel, at + V(0, -0.016f, 0) + o * 0.018f, o + V(0, -0.5f, 0), 14, false, 0, 0.0100f, 0.004f, 0.0120f, 0.018f, 0.0120f, 0.020f, 0.0095f, 0.0205f, 0.0001f); });
        }

        // ---- Hollyhock Hide: a floral coat with the shell some colossal insect left behind. The split down its back is in front now, and the light it changed by still runs in it.
        [Armour("2HuntressST2")] private static void LtHollyCut(Person p, Gear g) => LtCut(p, Stuff.Cloth, 0x3A1A30, 0x7EC832, 0x4A7A28, 0x5A3420, 0x6A3A20);
        [Plates("2HuntressST2")] private static void LtHolly(Forge g, Person p)
        {
            var b = LtOn(g, p); int pink = g.Mat(Stuff.Leaf, 0xF078B8, 1.1f), rose = g.Mat(Stuff.Leaf, 0xC23A80, 1.0f), white = g.Mat(Stuff.Leaf, 0xF6EEF2, 1.0f), shell = g.Mat(Stuff.Chitin, 0xEDE6E4, 1.0f), seam = g.Mat(Stuff.Chitin, 0xB49CA8, 0.9f), leaf = g.Mat(Stuff.Leaf, 0x6CC42C, 1.05f), deep = g.Mat(Stuff.Leaf, 0x3E7E22), vein = g.Mat(Stuff.Glow, 0xB8FF60, 1, 0.8f), pollen = g.Mat(Stuff.Fur, 0xFFD84A, 1.1f), stem = g.Mat(Stuff.Wood, 0x5E7A2C);
            b.OnTrunk(() =>
            {
                // the cast skin: thorax and rings of the belly, open down the middle
                foreach (float m in ltSides) { b.Shell(shell, seam, m * 0.10f, m * 1.05f, u => 0.752f - 0.045f * u * u, u => 0.690f - 0.012f * u, 0.0080f, (u, v) => 0.0070f * Sn(v * 3.1f) * (1 - 0.5f * u), 10, 6); for (int i = 0; i < 4; i++) { float y = 0.690f - 0.022f * i; b.Shell(shell, seam, m * (0.045f + 0.02f * i), m * (1.42f - 0.08f * i), u => y - 0.010f * u, u => y - 0.024f - 0.014f * u, 0.0060f + 0.0008f * i, (u, v) => 0.0045f * Sn(v * 3.1f), 10, 4, 0.0018f); } for (int i = 0; i < 3; i++) { float y = 0.722f - 0.034f * i; b.Line(seam, 0.0046f, 0.0190f, 12, t => new Vector2(m * (0.60f + 1.05f * t), y - 0.030f * Sn(t * 2.6f)), null, 6, t => (1.1f - 0.75f * t) * (Math.Abs(t - 0.45f) < 0.06f ? 1.4f : 1)); } }
                b.Line(vein, 0.0036f, 0.0065f, 16, t => new Vector2(0.03f * Sn(t * 9), 0.750f - 0.145f * t), null, 6, t => 0.6f + 0.6f * Sn(t * 3.1f)); foreach (float m in ltSides) for (int i = 0; i < 3; i++) b.Line(vein, 0.0014f, 0.0085f, 5, t => new Vector2(m * (0.02f + 0.20f * t), 0.724f - 0.034f * i + 0.014f * t));
            });
            b.OnMantle(() => { for (int j = 1; j >= 0; j--) for (int i = 0; i < 13; i++) { float a = (i + 0.5f * j) * Tau / 13, y0 = 0.822f - 0.012f * j, y1 = y0 - 0.040f - 0.012f * LtBody.Front(a); Vector3 q = b.At(a, y0, 0.0045f, b.O), e = b.At(a, y1, 0.0055f, b.O); b.Scale((i + j) % 3 == 0 ? deep : leaf, q, e - q, b.O.Out(a, LtBody.T(y1)), 0.0170f, 0.058f, 0.7f, 0.25f, 0.06f); } });
            void Bloom(Vector3 at, Vector3 look, float size, bool full) { look = look.normalized; var x = Vector3.Cross(Math.Abs(look.y) < 0.9f ? Vector3.up : Vector3.forward, look).normalized; var y = Vector3.Cross(look, x); int bone = g.Bone; for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.3f; var o = x * Cs(a) + y * Sn(a); var s = Vector3.Cross(look, o); float lift = 0.0016f * (i % 2); g.S.Sheet(pink, b.Stand ? 8 : 4, b.Stand ? 6 : 4, (u, v) => { float q = 2 * u - 1, w = 0.16f + 0.66f * v * (1.12f - 0.12f * v), r = v * (1 - 0.10f * q * q + 0.03f * Sn(q * 9)); return at + o * (size * r) + s * (q * size * w) + look * (size * (0.10f + 0.34f * (float)Sure.Pow(r, 1.6) - 0.10f * v * Sn(q * 6 + i)) + lift); }, (u, v) => (bone, bone, 0), (u, v) => 0.60f + 0.40f * v); if (full) g.S.Sheet(white, 3, 3, (u, v) => { float q = 2 * u - 1, r = 0.46f * v; return at + o * (size * r) + s * (q * size * (0.07f + 0.17f * v) * (1.05f - v * v * 0.8f)) + look * (size * (0.125f + 0.34f * (float)Sure.Pow(r, 1.6)) + lift + 0.0008f); }, (u, v) => (bone, bone, 0)); } g.Tube(pollen, g.Way(6, t => at + look * (size * (0.10f + 0.46f * t))), t => size * (0.085f + 0.055f * Sn(t * 3)), 7); }
            foreach (float m in ltSides) { b.OnShoulder(m, () => { for (int i = 0; i < 5; i++) { float q = (i - 2) * 0.55f; var a = b.Sho(m, q, 0.80f, b.R + 0.002f); var e = b.Sho(m, q, 1.75f + 0.12f * (i & 1), b.R + 0.006f); b.Scale(i % 2 == 0 ? leaf : deep, a, e - a, a - b.Arm(m), 0.0230f, (e - a).magnitude * 1.15f, 0.7f, 0.22f, 0.20f); } Bloom(b.Sho(m, 0.18f, 0.98f, b.R + 0.006f), V(m, 0.55f, 0.32f), 0.054f, true); }); b.Bracer(m, leaf, deep, 0.42f, 0.88f, 0.0045f); }
            // a vine from the shoulder to the belt, in bud
            b.OnTrunk(() => { b.Line(stem, 0.0042f, 0.0205f, 30, t => new Vector2(0.95f - 1.75f * t, 0.755f - 0.150f * t + 0.006f * Sn(t * 16))); for (int i = 0; i < 6; i++) { float t = 0.08f + 0.17f * i, a = 0.95f - 1.75f * t, y = 0.755f - 0.150f * t; b.Scale(i % 2 == 0 ? leaf : deep, b.At(a, y, 0.0205f), V((i & 1) == 0 ? 0.8f : -0.8f, 0.5f, 0.5f), b.Out(a, y), 0.0095f, 0.026f, 0.7f); } Bloom(b.At(-0.42f, 0.640f, 0.0205f), b.Out(-0.42f, 0.640f), 0.0230f, false); g.Ball(rose, b.At(0.42f, 0.712f, 0.0225f), 0.0072f, 1.3f); });
            // the skirt is one flower upside down
            b.Belt(stem, deep, 0.592f, 0.0120f); b.OnSkirt(() => { Func<float, float> form = v => 0.55f + 0.62f * Sn(0.35f + v * 2.0f); for (int i = 0; i < 8; i++) b.Flap(rose, -1, (i + 0.5f) * Tau / 8, 0.054f, 0.586f, 0.432f, form, x => 0.004f * Sn(x * 8) - 0.024f * x * x, 0.0090f, (x, v) => 0.005f * Sn(x * 5) * v, 0, 7, 8, (x, v) => 0.62f + 0.38f * v); for (int i = 0; i < 8; i++) b.Flap(i % 4 == 2 ? white : pink, -1, i * Tau / 8, 0.047f, 0.588f, 0.464f, form, x => 0.004f * Sn(x * 9) - 0.024f * x * x, 0.0150f, (x, v) => 0.008f * v * v + 0.004f * Sn(x * 5 + 1) * v, 0, 7, 8, (x, v) => 0.62f + 0.38f * v); for (int i = 0; i < 9; i++) { float a = (i + 0.3f) * Tau / 9; Vector3 q = b.At(a, 0.590f, 0.0170f), e = b.At(a, 0.530f, 0.0190f); b.Scale(i % 2 == 0 ? leaf : deep, q, e - q, b.Out(a, 0.56f), 0.0175f, 0.062f, 0.7f, 0.2f, 0.10f); } });
        }

        // ---- Luminous Armor: it was perfect until something broke it through the heart. The Crystal Entity mended it in its own way: it still shines where it is broken.
        [Armour("2NinjaST2")] private static void LtLumenCut(Person p, Gear g) => LtCut(p, Stuff.Cloth, 0x3C3858, 0xC87AC8, 0x2A2844, 0x34304E, 0x4A3A66);
        [Plates("2NinjaST2")] private static void LtLumen(Forge g, Person p)
        {
            var b = LtOn(g, p); int white = g.Mat(Stuff.Crystal, 0xBFD6EC, 0.85f), blue = g.Mat(Stuff.Crystal, 0x5C9CE8, 0.95f), pink = g.Mat(Stuff.Crystal, 0xE870C4, 0.95f), rent = g.Mat(Stuff.Glow, 0xFFC8F4, 1, 1.4f), band = g.Mat(Stuff.Cloth, 0x6A4C96), cord = g.Mat(Stuff.Leather, 0x241E38); int[] three = { white, blue, pink };
            void Shard(int slot, Vector3 a, Vector3 way, Vector3 flat, float len, float wide, float thick) { way = way.normalized; g.Loft(slot, new[] { a - way * len * 0.05f, a + way * len * 0.16f, a + way * len * 0.66f, a + way * len }, t => new Vector2(wide, thick) * (t < 0.1f ? 0.55f : t < 0.4f ? 1 : t < 0.8f ? 0.80f : 0.02f), Statue.Circle6, Vector3.Cross(way, flat), true, 175); }
            b.OnTrunk(() =>
            {
                // the breastplate in the pieces it broke into: each keeps its own slant
                Vector2 Cr(float t) => new Vector2(0.42f - 0.80f * t + 0.09f * (((int)(t * 9)) % 2 == 0 ? 1 : -1), 0.768f - 0.160f * t); var rnd = new System.Random(5); foreach (float m in ltSides) for (int j = 0; j < 4; j++) for (int i = 0; i < 3; i++) { float y = 0.744f - 0.040f * j, a = 0.42f - 0.80f * (0.768f - y) / 0.160f + m * (0.21f + 0.33f * i); var o = new Vector2[5]; for (int k = 0; k < 5; k++) { float q = k * Tau / 5 + 0.4f * j + i; o[k] = new Vector2(Sn(q) * 0.0205f, Cs(q) * 0.0235f) * (0.86f + 0.26f * (float)rnd.NextDouble()); } b.Plaque(three[(i * 2 + j + (m > 0 ? 0 : 1)) % 3], a, y, o, 0.0085f + 0.0050f * (float)rnd.NextDouble(), 0, 1.0f, 0.62f); }
                b.Line(rent, 0.0058f, 0.0070f, 26, Cr, null, 5, t => 0.55f + 0.6f * Sn(t * 3.1f)); foreach (float t0 in new[] { 0.22f, 0.45f, 0.68f }) foreach (float m in ltSides) { var c = Cr(t0); b.Line(rent, 0.0022f, 0.0092f, 7, t => c + new Vector2(m * 0.36f * t + 0.03f * Sn(t * 20), -m * 0.018f * t + 0.007f * Sn(t * 13)), null, 5, t => 1.1f - t); }
                foreach (float y in new[] { 0.622f, 0.604f }) b.Strap(band, 0.0085f, 0.0085f, 34, t => new Vector2(t * Tau, y + 0.004f * Sn(t * Tau + y * 90)), 0.0030f);
            });
            foreach (float m in ltSides)
            {
                b.OnShoulder(m, () => { b.Pad(band, cord, m, 2.8f, u => 0.40f, u => 1.75f, (u, v) => 0.001f); for (int i = 0; i < 9; i++) { float q = (i % 5 - 2) * 0.50f + (i > 4 ? 0.25f : 0), h = i > 4 ? 1.50f : 1.02f; if (i == 8) continue; var a = b.Sho(m, q, h, b.R - 0.004f); var way = V(m * 1.0f, 0.10f - 0.55f * (i > 4 ? 1 : 0.25f), Sn(q) * 0.95f); Shard(three[(i * 2 + (m > 0 ? 0 : 1)) % 3], a, way, Vector3.up, i > 4 ? 0.046f : 0.070f - 0.010f * Math.Abs(i - 2), 0.0165f, 0.0115f); } });
                b.Bracer(m, band, cord, 0.38f, 0.90f, 0.0035f); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 3; i++) Shard(three[i], b.Fore(m, 0.1f, 0.78f - 0.17f * i, 0.002f), (b.Elbow(m) - b.Hand(m)).normalized + V(m * 0.55f, 0, 0), Vector3.forward, 0.052f - 0.008f * i, 0.0100f, 0.0065f); });
            }
            b.OnSkirt(() => { for (int i = 0; i < 13; i++) { float a = i * Tau / 13; var q = b.At(a, 0.578f, 0.012f); var e = b.At(a, 0.46f, 0.018f); Shard(three[i % 3], q, e - q, b.Out(a, 0.52f), (i & 1) == 0 ? 0.142f : 0.104f, 0.0190f, 0.0070f); } });
            b.OnMantle(() => { for (int i = 0; i < 15; i++) { float a = i * Tau / 15 + 0.2f, y = 0.812f - 0.014f * (i & 1); var q = b.At(a, y, 0.003f, b.O); var e = b.At(a, y - 0.03f, 0.010f, b.O); Shard(three[i % 3], q, e - q, b.O.Out(a, LtBody.T(y)), 0.034f + 0.020f * LtBody.Front(a), 0.0135f, 0.0062f); } });
            // the ribbon of the blade's hilt, tied in front
            b.OnSkirt(() => { foreach (float m in ltSides) b.Flap(band, -1, m * 0.16f + 0.1f, 0.0135f, 0.590f, 0.405f - 0.02f * m, null, x => 0.010f * x * m, 0.0230f, (x, v) => 0.005f * Sn(v * 8 + m)); }); b.OnBone(Hips, () => { var at = b.At(0.08f, 0.606f, 0.0140f); foreach (float m in ltSides) g.Tube(band, g.Way(12, t => at + V(m * 0.030f * Sn(t * 3.14f), 0.014f * Sn(t * 6.28f), 0.006f * Sn(t * 3.14f))), t => 0.0050f, 6); Shard(rent, at + V(0, 0.010f, 0.006f), V(0, -1, 0), V(0, 0, 1), 0.024f, 0.0080f, 0.0060f); });
        }

        // ---- Hallowed Hide: the skin of a false creature, given a mind by life-twisting magic. It has not forgotten: its hands hold its wearer by the shoulders.
        [Armour("2RogueST2")] private static void LtFalseCut(Person p, Gear g) => LtCut(p, Stuff.Leather, 0x23283A, 0xA01410, 0x1A1C28, 0x1C1618, 0x3A1014);
        [Plates("2RogueST2")] private static void LtFalse(Forge g, Person p)
        {
            var b = LtOn(g, p); int night = g.Mat(Stuff.Leather, 0x2A3046, 1.05f), grey = g.Mat(Stuff.Leather, 0x5C5A66), blood = g.Mat(Stuff.Leather, 0x9C1A14, 1.05f), rust = g.Mat(Stuff.Leather, 0xC24A1C), thread = g.Mat(Stuff.Slime, 0xE02818), claw = g.Mat(Stuff.Horn, 0xD8D0C4), ember = g.Mat(Stuff.Glow, 0xFF3018, 1, 1.2f), silver = g.Mat(Stuff.Steel, 0xD8D4D8), dark = g.Mat(Stuff.Leather, 0x08080C), bone = g.Mat(Stuff.Bone, 0xDCD2C0);
            b.OnTrunk(() =>
            {
                // pieces of whoever there was, sewn with one red thread
                foreach (var (a, y, s, w, slot) in new[] { (0.78f, 0.700f, 0.040f, 0.3f, grey), (-0.80f, 0.716f, 0.036f, 1.1f, blood), (-0.72f, 0.640f, 0.034f, 2.0f, night), (0.80f, 0.626f, 0.030f, 2.6f, rust), (1.75f, 0.680f, 0.042f, 0.8f, night), (-1.75f, 0.670f, 0.040f, 1.7f, grey), (2.7f, 0.720f, 0.040f, 0.2f, blood), (-2.75f, 0.650f, 0.044f, 0.9f, night), (0.30f, 0.768f, 0.034f, 0.5f, blood), (-0.38f, 0.780f, 0.030f, 1.4f, night), (0.86f, 0.782f, 0.028f, 2.2f, rust) }) { var o = QvRound(7, q => 0.84f + 0.18f * Sn(q * 2 + w * 5)); b.Plaque(slot, a, y, o, 0.0060f, w, s, 0.88f, true); for (int i = 0; i < 9; i++) { float q = i * Tau / 9, r = 0.90f * s; var c = b.C.On(a, LtBody.T(y), new Vector2(Sn(q), Cs(q)) * r * 0.86f, 0.0070f); var e = b.C.On(a, LtBody.T(y), new Vector2(Sn(q + 0.10f), Cs(q + 0.10f)) * r * 1.16f, 0.0055f); g.Tube(thread, c, e, 0.0016f, 0.0016f, 5); } }
                // its face, where the heart would be
                b.Plaque(grey, 0, 0.678f, QvPoly(0, 1.1f, 0.62f, 1.0f, 0.95f, 0.45f, 0.86f, -0.25f, 0.52f, -0.95f, 0, -1.2f, -0.52f, -0.95f, -0.86f, -0.25f, -0.95f, 0.45f, -0.62f, 1.0f), 0.0120f, 0, 0.0400f, 0.72f, false, 0.004f); foreach (float m in ltSides) { b.Plaque(dark, m * 0.215f, 0.688f, QvPoly(m * 0.9f, 0.55f, m * 0.7f, -0.35f, m * -0.5f, -0.55f, m * -0.8f, -0.1f), 0.0170f, 0, 0.0125f, 0.9f); g.Ball(ember, b.At(m * 0.205f, 0.686f, 0.0150f), 0.0042f); b.Line(grey, 0.0052f, 0.0155f, 6, t => new Vector2(m * (0.04f + 0.34f * t), 0.694f + 0.014f * t)); b.Plaque(dark, m * 0.045f, 0.668f, qvDrop, 0.0172f, m * 0.4f, 0.0055f, 0.9f); }
                b.Line(dark, 0.0038f, 0.0150f, 12, t => new Vector2(-0.30f + 0.60f * t, 0.652f - 0.007f * Sn(t * 3.14f))); for (int i = 0; i < 7; i++) { float a = -0.24f + 0.08f * i; if (i == 1 || i == 5) g.Horn(claw, b.At(a, 0.650f, 0.0160f), V(0, -1, 0.15f), Vector3.zero, 0.0150f, 0.0034f, 0, 6); else g.Tube(thread, b.At(a, 0.658f, 0.0165f), b.At(a, 0.640f, 0.0165f), 0.0015f, 0.0015f, 5); }
            });
            // the hands: from behind, over the shoulders
            foreach (float m in ltSides)
            {
                b.OnShoulder(m, () =>
                {
                    b.Pad(m > 0 ? night : grey, -1, m, 3.0f, u => 0.30f, u => 1.45f - 0.35f * Math.Abs(u - 0.5f), (u, v) => 0.004f + 0.003f * Sn(u * 12) * v); for (int k = 0; k < 4; k++) { float g0 = 0.30f + 0.36f * k; int c = k; Vector3 At(float t) => b.Sho(m, Mathf.Lerp(-0.1f + 0.10f * c, g0, Math.Min(1, t * 1.6f)), 0.72f + (0.98f + 0.10f * Sn(c * 2)) * t, b.R + 0.0110f + 0.0055f * Sn(t * 9.4f + 0.6f) * (1 - 0.4f * t)); g.Tube(m > 0 ? night : grey, g.Way(14, At), t => 0.0094f * (1.05f - 0.35f * t) * (1 + 0.18f * Cs(t * 12.5f)), 8); Vector3 e = At(1), d = (At(1) - At(0.9f)).normalized; g.Horn(claw, e - d * 0.004f, d, (b.Arm(m) + V(0, -0.05f, 0) - e).normalized * 0.45f, 0.026f, 0.0062f, 0, 7); } // a thumb behind
                    g.Tube(m > 0 ? night : grey, g.Way(10, t => b.Sho(m, -0.5f - 0.5f * t, 0.8f + 0.6f * t, b.R + 0.008f)), t => 0.0090f * (1.05f - 0.35f * t), 8); for (int i = 0; i < 5; i++) g.Tube(thread, b.Sho(m, -0.9f + 0.45f * i, 0.62f, b.R + 0.004f), b.Sho(m, -0.86f + 0.45f * i, 0.90f, b.R + 0.007f), 0.0018f, 0.0018f, 5);
                });
                b.Bracer(m, night, blood, 0.40f, 0.88f, 0.004f); b.OnBone(m > 0 ? RFore : LFore, () => { for (int i = 0; i < 3; i++) { var a = b.Fore(m, 0.3f, 0.48f + 0.16f * i, 0.003f); g.Horn(claw, a, (V(m, -0.2f, 0.2f)).normalized, V(0, 0.5f, 0), 0.026f - 0.004f * i, 0.0058f, 0, 7); } });
            }
            // it had wings too
            b.Belt(blood, dark, 0.592f, 0.0150f); b.OnSkirt(() => { for (int i = 0; i < 6; i++) { float a = (i + 0.5f) * Tau / 6; b.Flap(i % 2 == 0 ? night : blood, -1, a, 0.066f, 0.584f, 0.408f, v => 0.88f + 0.30f * v, x => -0.044f * (1 - x * x), 0.0100f, (x, v) => -0.006f * (1 - x * x) * v, 0, 8, 7); } for (int i = 0; i < 6; i++) { float a = i * Tau / 6; g.Tube(grey, g.Way(8, t => b.At(a, 0.584f - 0.172f * t, 0.0125f + 0.006f * t)), t => 0.0058f * (1.1f - 0.6f * t), 6); g.Horn(claw, b.At(a, 0.412f, 0.0185f), V(0, -1, 0) + b.Out(a, 0.5f) * 0.3f, Vector3.zero, 0.024f, 0.0042f, 0, 6); } });
            // Ruthven's Rosary, worn upside down
            b.OnSkirt(() => { for (int i = 0; i < 15; i++) { float t = i / 14f; g.Ball(i % 5 == 0 ? blood : dark, b.At(0.30f + 0.62f * t, 0.578f - 0.170f * t * (1 - t) * 1.4f, 0.0220f), 0.0046f); } var q = b.At(0.61f, 0.505f, 0.0250f); var o = b.Out(0.61f, 0.505f); b.Cutout(silver, q, o, Vector3.up, QvPoly(-0.22f, 1, 0.22f, 1, 0.22f, -0.25f, 0.75f, -0.25f, 0.75f, -0.65f, 0.22f, -0.65f, 0.22f, -1, -0.22f, -1, -0.22f, -0.65f, -0.75f, -0.65f, -0.75f, -0.25f, -0.22f, -0.25f), 0.0240f, 0.0028f); });
        }
        [Relic("2ArcherST2", 0.55f)] [Relic("2AssassinST2", 0.55f)] [Relic("2HuntressST2", 0.55f)] [Relic("2NinjaST2", 0.55f)] [Relic("2RogueST2", 0.55f)] private static void LtStand1(Forge g) => LtStand(g);
    }
}
