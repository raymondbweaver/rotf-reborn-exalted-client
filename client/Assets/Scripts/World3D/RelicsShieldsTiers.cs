using System;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The tiered shields: one family, a heater that is given more at every step: wood, an iron face, steel, ribs, gold, mithril, and then the three that armies died for.
    public static partial class Sculptor
    {
        private static Vector2[] ShHeater(int n, float w = 0.142f, float h = 0.178f, float peak = 0.010f, float waist = 0) => ShEdge(n, true, 0, h - 0.012f + peak, 0, h - 0.012f + peak, w * 0.55f, h - 0.010f, w, h - 0.014f, w, h - 0.014f, w * (1.0f - waist), h * 0.35f, w * 0.965f, -h * 0.18f, w * 0.66f, -h * 0.66f, 0, -h, 0, -h);
        private static int[] ShWoods(Forge g, int a, int b) => new[] { g.Mat(Stuff.Wood, a), g.Mat(Stuff.Wood, b), g.Mat(Stuff.Wood, a, 0.82f), g.Mat(Stuff.Wood, b, 1.15f) };
        private static void ShUsualBack(Forge g, ShBoard b, int how = 0, int iron = 0x5C5F66, int wood = 0x7C5A38, int pad = 0x4A2E1C) { int w = g.Mat(how == 2 ? Stuff.Steel : how == 1 ? Stuff.Leather : Stuff.Wood, wood, how == 2 ? 0.6f : 1); b.Back(how, w, g.Mat(Stuff.Wood, wood, 0.8f), g.Mat(Stuff.Steel, iron), g.Mat(Stuff.Leather, pad), g.Mat(Stuff.Leather, 0x2E1E14)); }

        /// <summary>Five boards, a hide edge laced on with cord, one iron boss; somebody's axe has been in it.</summary>
        [Relic("Wooden Shield", 0.36f)]
        private static void ShWooden(Forge g)
        {
            var b = new ShBoard(g, ShHeater(88)); var wood = ShWoods(g, 0x8A5028, 0x5E3820); int hide = g.Mat(Stuff.Leather, 0x6B4220), cord = g.Mat(Stuff.Leather, 0xB08A58), iron = g.Mat(Stuff.Steel, 0x5A5A5E, 0.8f), dark = g.Mat(Stuff.Leather, 0x120B07), raw = g.Mat(Stuff.Wood, 0xC08A54), under = g.Mat(Stuff.Wood, 0x1C100A);
            b.Face(under, -0.003f); b.Planks(wood, new[] { -0.142f, -0.086f, -0.029f, 0.030f, 0.088f, 0.142f }, false, 0.0022f, 0.0030f, 0.0010f); b.Rim(hide, 0.0085f, 0.0085f, 0.002f);
            if (g.Fine) { var i0 = b.In(-0.0005f); var i1 = b.In(0.0125f); for (int i = 1; i < i0.Length; i += 2) { var o = b.P(i0[i], 0.004f); var e = b.P(i1[(i + 1) % i1.Length], 0.0036f); g.Tube(cord, new[] { b.P(i0[i], -0.006f), Vector3.Lerp(o, e, 0.05f) + V(0, 0, 0.006f), e }, t => 0.0014f, 5); } }
            b.Relief(iron, ShRound(20, 0.035f), 0.0036f, 0.002f, 0.003f); ShDome(g, iron, b.P(0, 0, 0.005f), Vector3.forward, 0.0235f, 0.017f, 16); for (int i = 0; i < 6; i++) b.Stud(cord, Sn(i * Tau / 6) * 0.0290f, Cs(i * Tau / 6) * 0.0290f, 0.0030f, 0.0022f, 0.006f);
            foreach (float y in new[] { 0.098f, -0.082f }) for (int i = 0; i < 5; i++) { float x = -0.112f + 0.056f * i; if (y < 0 && Math.Abs(x) > 0.09f) continue; b.Stud(iron, x, y, 0.0040f, 0.0026f, 0.0024f); }
            // the axe's bite, a split that runs down from it, arrow holes
            if (g.Fine) { b.Line(dark, new[] { P2(0.050f, 0.120f), P2(0.098f, 0.060f) }, 0.0040f, 0.0010f, 0.0026f, false, Statue.Edge4, t => Sn(0.2f + t * 2.7f)); b.Line(raw, new[] { P2(0.054f, 0.124f), P2(0.102f, 0.064f) }, 0.0022f, 0.0016f, 0.0026f, false, Statue.Edge4, t => Sn(0.2f + t * 2.7f)); b.Line(dark, new[] { P2(-0.062f, -0.030f), P2(-0.058f, -0.060f), P2(-0.064f, -0.094f), P2(-0.060f, -0.118f) }, 0.0016f, 0.0008f, 0.0026f, false, Statue.Edge4, t => 1.1f - t); foreach (var q in new[] { P2(-0.050f, 0.062f), P2(0.018f, -0.105f) }) { b.Stud(raw, q.x, q.y, 0.0052f, 0.0010f, 0.0022f); b.Stud(dark, q.x, q.y, 0.0034f, 0.0014f, 0.0024f); } }
            ShUsualBack(g, b, 0, 0x4C4A48, 0x7A5230); b.Say(raw, "MOM", -0.004f, 0.098f, 0.0105f, 0.0014f, 0.0046f); // whoever made it for him
        }

        /// <summary>The same boards with a sheet of forged iron on them, in a frame of thick wood held by square nails.</summary>
        [Relic("Iron Shield", 0.36f)]
        private static void ShIron(Forge g)
        {
            var b = new ShBoard(g, ShHeater(92)).Dent(-0.045f, 0.070f, 0.020f, 0.006f).Dent(0.060f, -0.030f, 0.015f, 0.005f).Dent(0.030f, 0.108f, 0.012f, 0.003f).Dent(-0.030f, -0.095f, 0.014f, 0.004f); int iron = g.Mat(Stuff.Steel, 0x55565A, 0.50f, 0, 3), wood = g.Mat(Stuff.Wood, 0x94562C), wood2 = g.Mat(Stuff.Wood, 0x6A3E1E), nail = g.Mat(Stuff.Steel, 0x2E2E32), scar = g.Mat(Stuff.Steel, 0xB4B8BE), dark = g.Mat(Stuff.Steel, 0x1B1B1E);
            b.Face(iron, 0.001f, 0, 1, 16, null, false, g.Fine ? (Func<float, float, float>)((x, y) => 0.0009f * Sn(x * 210 + 1.5f * Sn(y * 130)) * Sn(y * 190 + 1.3f * Sn(x * 150))) : null); // beaten by hand
            b.Rim(wood, 0.0150f, 0.0080f, 0.008f, 0.001f, ShBar); b.Rim(wood2, 0.0050f, 0.0055f, 0.024f, 0.001f, ShRoof);
            b.Studs(nail, b.In(0.009f), 18, 0.0052f, true, 0.008f, 0.0034f, 4);
            b.Relief(iron, ShRound(24, 0.040f), 0.0040f, 0.003f, 0.001f); ShDome(g, iron, b.P(0, 0, 0.004f), Vector3.forward, 0.027f, 0.020f, 18); b.Line(wood2, ShRound(24, 0.030f), 0.0030f, 0.0024f, 0.0055f, true); for (int i = 0; i < 4; i++) b.Stud(nail, Sn(i * Tau / 4 + 0.785f) * 0.0355f, Cs(i * Tau / 4 + 0.785f) * 0.0355f, 0.0038f, 0.003f, 0.0048f, 4);
            b.Scar(dark, scar, -0.095f, 0.050f, -0.050f, -0.020f, 0.0016f); b.Scar(dark, scar, 0.058f, 0.085f, 0.090f, 0.020f, 0.0014f); b.Scar(dark, scar, 0.020f, -0.070f, 0.064f, -0.092f, 0.0012f);
            ShUsualBack(g, b, 0, 0x45464A, 0x7A5230);
        }

        /// <summary>One sheet of good steel folded to a ridge, bright border, a small cross of pattern steel at its heart. Plain because it can afford to be.</summary>
        [Relic("Steel Shield", 0.36f)]
        private static void ShSteel(Forge g)
        {
            var b = new ShBoard(g, ShHeater(92, 0.140f, 0.180f, 0.014f), 0, 0, (x, y) => 0.046f + 0.040f * (1 - ShPow(Math.Abs(x) / 0.140f, 1.15)) - 0.012f * y * y / 0.0324f); int field = g.Mat(Stuff.Steel, 0x50535A, 0.55f, 0, 3), bright = g.Mat(Stuff.Steel, 0xB6BAC2, 0.95f, 0, 3), blue = g.Mat(Stuff.Steel, 0x3A3F48, 0.8f), rivet = g.Mat(Stuff.Steel, 0xDDE0E6);
            b.Face(field, 0.001f, 0, 1, 12); b.Rim(bright, 0.0130f, 0.0062f, 0.006f, 0.001f, ShBar); b.Rim(blue, 0.0024f, 0.0016f, 0.024f, 0.001f, ShRoof); b.Rim(bright, 0.0018f, 0.0020f, 0.030f, 0.001f, ShRoof);
            b.Line(bright, 0.0055f, 0.0050f, 0, 0.150f, 0, -0.158f); b.Studs(rivet, b.In(0.006f), 28, 0.0033f, true, 0.0065f, 0.0022f);
            var star = ShEdge(32, true, 0, 0.052f, 0, 0.052f, 0.010f, 0.012f, 0.010f, 0.012f, 0.042f, 0, 0.042f, 0, 0.010f, -0.012f, 0.010f, -0.012f, 0, -0.066f, 0, -0.066f); b.Relief(blue, ShShift(star, 0, 0.010f, 0, 1.18f), 0.0050f, 0.002f); b.Relief(bright, ShShift(star, 0, 0.010f), 0.0078f, 0.004f); b.Jewel(bright, field, 0, 0.010f, 0.0085f, 0.0085f, 0.0085f, 6, 0.0070f);
            b.Scar(blue, rivet, 0.045f, 0.110f, 0.095f, 0.075f, 0.0010f); b.Scar(blue, rivet, -0.092f, -0.020f, -0.060f, -0.052f, 0.0010f);
            ShUsualBack(g, b, 1, 0x8A8E96, 0x4A2E20);
        }

        /// <summary>Steel under a net of iron ribs that cross at the heart, bolted at every end, with a second rim over the first.</summary>
        [Relic("Reinforced Shield", 0.36f)]
        private static void ShReinforced(Forge g)
        {
            var b = new ShBoard(g, ShEdge(100, true, 0, 0.172f, 0.040f, 0.172f, 0.052f, 0.166f, 0.052f, 0.166f, 0.098f, 0.166f, 0.098f, 0.166f, 0.110f, 0.176f, 0.148f, 0.172f, 0.148f, 0.172f, 0.143f, 0.110f, 0.147f, 0.030f, 0.142f, -0.040f, 0.098f, -0.118f, 0.030f, -0.176f, 0, -0.186f, 0, -0.186f), 0.040f); int field = g.Mat(Stuff.Steel, 0x4C4E54, 0.42f, 0, 3), rib = g.Mat(Stuff.Steel, 0x8E9198, 0.62f), rim = g.Mat(Stuff.Steel, 0xA4A7AE, 0.95f, 0, 2), bolt = g.Mat(Stuff.Steel, 0x34363B, 0.9f), rust = g.Mat(Stuff.Stone, 0x6A3A20, 0.8f), dark = g.Mat(Stuff.Steel, 0x202226);
            b.Face(field, 0.001f, 0, 1, 11); b.Rim(rim, 0.0140f, 0.0085f, 0.006f, 0, ShBar); b.Rim(rib, 0.0060f, 0.0070f, 0.024f, 0.001f, ShRoof);
            void Rib(float x0, float y0, float x1, float y1, float w) { b.Line(dark, new[] { P2(x0, y0), P2(x1, y1) }, w + 0.0032f, 0.0030f, 0.001f, false, ShBar); b.Line(rib, new[] { P2(x0, y0), P2(x1, y1) }, w, 0.0074f, 0.002f, false, ShBar, null, true); b.Line(rim, new[] { P2(x0, y0), P2(x1, y1) }, w * 0.35f, 0.0098f, 0.002f, false, ShRoof); }
            Rib(-0.112f, 0.142f, 0, 0.022f, 0.0085f); Rib(0.112f, 0.142f, 0, 0.022f, 0.0085f); Rib(-0.108f, -0.082f, 0, 0.022f, 0.0085f); Rib(0.108f, -0.082f, 0, 0.022f, 0.0085f); Rib(0, -0.158f, 0, 0.022f, 0.0070f); Rib(-0.128f, 0.022f, 0, 0.022f, 0.0060f); Rib(0.128f, 0.022f, 0, 0.022f, 0.0060f);
            foreach (float m in new[] { -1f, 1 }) foreach (var q in new[] { P2(0.112f, 0.142f), P2(0.108f, -0.082f), P2(0.130f, 0.022f) }) { b.Relief(rim, ShShift(ShRound(6, 0.0150f), m * q.x, q.y), 0.0105f, 0.003f, 0, 0, -1, null, true); b.Stud(bolt, m * q.x, q.y, 0.0072f, 0.0055f, 0.0100f, 6, true); }
            foreach (float m in new[] { -1f, 1 }) foreach (float t in new[] { 0.35f, 0.68f }) { b.Stud(bolt, m * 0.112f * t, 0.022f + 0.120f * t, 0.0036f, 0.0026f, 0.0100f); b.Stud(bolt, m * 0.108f * t, 0.022f - 0.104f * t, 0.0036f, 0.0026f, 0.0100f); }
            b.Relief(rib, ShShift(ShRound(8, 0.036f), 0, 0.022f, 0.393f), 0.0125f, 0.005f, 0, 0, -1, null, true); b.Relief(rim, ShShift(ShRound(8, 0.024f), 0, 0.022f, 0.393f), 0.0180f, 0.004f, 0, 0, -1, null, true); g.Loft(rim, new[] { b.P(0, 0.022f, 0.016f), b.P(0, 0.022f, 0.026f), b.P(0, 0.022f, 0.040f) }, t => Vector2.one * (0.0145f * (1.02f - t)), Statue.Circle(8), Vector3.up, true, 185);
            b.Studs(bolt, b.In(0.006f), 24, 0.0040f, true, 0.0085f, 0.0026f); if (g.Fine) foreach (float m in new[] { -1f, 1 }) b.Curl(rust, t => P2(m * (0.128f - 0.002f * Sn(t * 9)), 0.012f - 0.046f * t), 0.0026f, 0.0006f, 0.0014f, t => 1 - t, 6);
            ShUsualBack(g, b, 2, 0x808388, 0x4A4C52);
        }

        /// <summary>Oak under beaten gold: a sun with long rays, scrolls that climb away from it, a rope for a rim and a crown of leaves.</summary>
        [Relic("Golden Shield", 0.37f)]
        private static void ShGolden(Forge g)
        {
            if (g.C < 1.2f) g.C = 1.3f; // much on it: a little less of each
            var b = new ShBoard(g, ShEdge(104, true, 0, 0.186f, 0.022f, 0.176f, 0.060f, 0.160f, 0.104f, 0.164f, 0.150f, 0.182f, 0.150f, 0.182f, 0.138f, 0.120f, 0.143f, 0.050f, 0.138f, -0.036f, 0.096f, -0.118f, 0.030f, -0.172f, 0, -0.188f, 0, -0.188f), 0.040f); int field = g.Mat(Stuff.Gold, 0x8A6400, 0.62f, 0, 2), gold = g.Mat(Stuff.Gold, 0xFFC414, 1.05f), pale = g.Mat(Stuff.Gold, 0xFFE27A, 1.15f), dark = g.Mat(Stuff.Gold, 0x5A3C00, 0.5f), ruby = g.Mat(Stuff.Crystal, 0xD0301C, 1, 0.25f);
            b.Face(field, 0.001f, 0, 1, 11, null, false, g.Fine ? (Func<float, float, float>)((x, y) => 0.0005f * Sn(x * 420) * Sn(y * 420)) : null); b.Rim(gold, 0.0100f, 0.0080f, 0.005f); b.Rim(dark, 0.0026f, 0.0020f, 0.0185f, 0.001f, ShRoof);
            if (g.Fine) { var r0 = b.In(0.0235f); int n = 96; float L = r0.Length; for (int i = 0; i < n; i++) { float a = i * L / n; var p = b.P(r0[(int)a % r0.Length] * (1 - (a % 1)) + r0[((int)a + 1) % r0.Length] * (a % 1), 0.0016f); ShDome(g, pale, p, Vector3.forward, 0.0024f, 0.0020f, 6, false, 2); } }
            for (int i = 0; i < 16; i++) { float a = i * Tau / 16, l = (i & 1) == 0 ? 0.064f : 0.048f, w = (i & 1) == 0 ? 0.0070f : 0.0048f; b.Line((i & 1) == 0 ? gold : pale, new[] { P2(Sn(a) * 0.022f, 0.012f + Cs(a) * 0.022f), P2(Sn(a) * l, 0.012f + Cs(a) * l) }, w, 0.0055f, 0.001f, false, ShRoof, t => 1.05f - t, true, 4); }
            b.Line(gold, ShShift(ShRound(28, 0.029f), 0, 0.012f), 0.0040f, 0.0085f, 0, true); ShDome(g, pale, b.P(0, 0.012f, 0.002f), Vector3.forward, 0.025f, 0.018f, 18); b.Jewel(gold, ruby, 0, 0.012f, 0.0105f, 0.0105f, 0.0100f, 8, 0.0165f);
            foreach (float m in new[] { -1f, 1 }) { b.Scroll(gold, m * 0.012f, 0.150f, m * 1.75f, 0.105f, m * 4.4f, 0.0036f, 0.0050f); b.Scroll(gold, m * 0.062f, 0.138f, m * 2.6f, 0.060f, m * -4.2f, 0.0028f, 0.0040f); b.Scroll(gold, m * 0.112f, 0.052f, m * 3.0f, 0.100f, m * 4.6f, 0.0034f, 0.0046f); b.Scroll(gold, m * 0.108f, 0.050f, m * 0.1f, 0.075f, m * -4.6f, 0.0030f, 0.0044f); b.Scroll(gold, m * 0.008f, -0.150f, m * 0.75f, 0.120f, m * -4.6f, 0.0036f, 0.0050f); b.Scroll(gold, m * 0.040f, -0.104f, m * 0.5f, 0.060f, m * 4.0f, 0.0026f, 0.0040f); }
            foreach (float m in new[] { -1f, 0, 1 }) b.Relief(pale, ShShift(ShEdge(16, true, 0, 0.026f, 0, 0.026f, 0.0085f, 0.006f, 0, -0.010f, 0, -0.010f), m * 0.011f, 0.158f - 0.004f * Math.Abs(m), -m * 0.7f), 0.0075f, 0.004f, 0, 0.002f);
            ShUsualBack(g, b, 1, 0xC09A34, 0x6A2018);
        }

        /// <summary>Mithril, thin as a leaf: blue as deep water, silver branches drawn on it, a star that shines a little, and it is drawn out into points like a swallow's wings.</summary>
        [Relic("Mithril Shield", 0.38f)]
        private static void ShMithril(Forge g)
        {
            var b = new ShBoard(g, ShEdge(108, true, 0, 0.150f, 0, 0.150f, 0.040f, 0.166f, 0.096f, 0.170f, 0.160f, 0.206f, 0.160f, 0.206f, 0.140f, 0.132f, 0.134f, 0.050f, 0.128f, -0.030f, 0.080f, -0.120f, 0.022f, -0.176f, 0, -0.206f, 0, -0.206f), 0, 0, (x, y) => 0.044f + 0.044f * (1 - ShPow(Math.Abs(x) / 0.150f, 1.4)) - 0.012f * y * y / 0.0324f + 0.012f * ShBell(x - 0.15f, 0.04f) * ShBell(y - 0.19f, 0.05f) + 0.012f * ShBell(x + 0.15f, 0.04f) * ShBell(y - 0.19f, 0.05f)); int deep = g.Mat(Stuff.Chitin, 0x1420D8, 0.55f), blue = g.Mat(Stuff.Chitin, 0x2C4CFF, 0.95f), silver = g.Mat(Stuff.Steel, 0xB9C6F4, 1), white = g.Mat(Stuff.Steel, 0xE8EEFF, 1.1f), star = g.Mat(Stuff.Glow, 0xBFD4FF, 1, 0.9f), gem = g.Mat(Stuff.Crystal, 0x7FA4FF, 1.1f, 0.7f);
            b.Face(deep, 0.001f, 0, 1, 12); foreach (float m in new[] { -1f, 1 }) { var wing = ShEdge(40, false, m * 0.022f, 0.126f, m * 0.022f, 0.126f, m * 0.086f, 0.142f, m * 0.134f, 0.170f, m * 0.134f, 0.170f, m * 0.114f, 0.096f, m * 0.106f, 0.020f, m * 0.106f, 0.020f, m * 0.060f, 0.046f, m * 0.022f, 0.052f, m * 0.022f, 0.052f); b.Relief(blue, wing, 0.0042f, 0.004f, 0, 0.0015f); b.Relief(blue, ShEdge(36, false, m * 0.018f, 0.000f, m * 0.018f, 0.000f, m * 0.064f, -0.008f, m * 0.104f, -0.032f, m * 0.104f, -0.032f, m * 0.066f, -0.108f, m * 0.018f, -0.154f, m * 0.018f, -0.154f), 0.0042f, 0.004f, 0, 0.0015f); }
            b.Rim(silver, 0.0070f, 0.0070f, 0.003f); b.Rim(white, 0.0014f, 0.0024f, 0.0135f, 0.001f, ShRoof); b.Line(silver, 0.0040f, 0.0066f, 0, 0.140f, 0, -0.190f);
            foreach (float m in new[] { -1f, 1 }) { b.Curl(white, t => P2(m * (0.006f + 0.100f * t), 0.060f + 0.075f * t + 0.022f * Sn(t * 3.1f)), 0.0017f, 0.0030f, 0.0044f, t => 1.1f - 0.7f * t); b.Curl(white, t => P2(m * (0.006f + 0.082f * t), 0.076f + 0.020f * t - 0.014f * Sn(t * 3.1f)), 0.0015f, 0.0028f, 0.0044f, t => 1.1f - 0.7f * t); b.Curl(white, t => P2(m * (0.005f + 0.070f * t), -0.040f - 0.012f * t - 0.018f * Sn(t * 3.1f)), 0.0015f, 0.0028f, 0.0044f, t => 1.1f - 0.7f * t); b.Curl(white, t => P2(m * (0.005f + 0.052f * t), -0.078f - 0.022f * t - 0.012f * Sn(t * 3.1f)), 0.0014f, 0.0026f, 0.0044f, t => 1.1f - 0.7f * t); if (g.Fine) for (int i = 0; i < 5; i++) { float t = 0.25f + 0.17f * i; b.Relief(silver, ShShift(ShEdge(10, true, 0, 0.0120f, 0, 0.0120f, 0.0036f, 0, 0, -0.006f, 0, -0.006f), m * (0.006f + 0.100f * t), 0.060f + 0.075f * t + 0.022f * Sn(t * 3.1f) + (i % 2 == 0 ? 0.009f : -0.009f), -m * (i % 2 == 0 ? 0.3f : 1.7f)), 0.0032f, 0.002f, 0.0042f); } }
            var s8 = new Vector2[16]; for (int i = 0; i < 16; i++) { float a = -i * Tau / 16, r = (i & 1) == 1 ? 0.0125f : (i & 3) == 0 ? 0.040f : 0.024f; s8[i] = P2(Sn(a) * r, Cs(a) * r); } b.Relief(white, ShShift(s8, 0, 0.022f), 0.0100f, 0.004f, 0, 0.002f, silver, null, true); b.Jewel(silver, gem, 0, 0.022f, 0.0105f, 0.0105f, 0.0110f, 8, 0.0100f); if (g.Fine) foreach (float m in new[] { -1f, 1 }) b.Stud(star, m * 0.134f, 0.168f, 0.0038f, 0.0030f, 0.0040f);
            ShUsualBack(g, b, 1, 0xA9B6E6, 0x232C5E, 0x2A3050);
        }

        /// <summary>From the armories that dress golems: slabs of black slate steel bolted together, joints of green fire, and the arch, the sign of the door the constructs came through.</summary>
        [Relic("Colossus Shield", 0.38f)]
        private static void ShColossus(Forge g)
        {
            var b = new ShBoard(g, ShEdge(112, true, 0, 0.184f, 0.034f, 0.184f, 0.034f, 0.184f, 0.042f, 0.170f, 0.042f, 0.170f, 0.094f, 0.170f, 0.094f, 0.170f, 0.104f, 0.190f, 0.104f, 0.190f, 0.156f, 0.176f, 0.156f, 0.176f, 0.156f, 0.052f, 0.156f, 0.052f, 0.144f, 0.036f, 0.144f, 0.036f, 0.144f, -0.040f, 0.144f, -0.040f, 0.086f, -0.136f, 0.086f, -0.136f, 0.034f, -0.186f, 0.034f, -0.186f, 0, -0.194f), 0, 0, (x, y) => 0.046f + 0.034f * (1 - ShPow(Math.Abs(x) / 0.150f, 3)) - 0.008f * y * y / 0.0324f); int slab = g.Mat(Stuff.Steel, 0x46494B, 0.42f, 0, 4), stone = g.Mat(Stuff.Stone, 0x3A3D40, 0.9f), green = g.Mat(Stuff.Chitin, 0x1C9458, 0.85f), pale = g.Mat(Stuff.Chitin, 0x46D890, 1), fire = g.Mat(Stuff.Glow, 0x2CE08A, 1, 0.7f), bolt = g.Mat(Stuff.Steel, 0x23262A);
            b.Face(fire, -0.001f, 0, 1, 5); // what is inside shows in the joints
            foreach (float m in new[] { -1f, 1 }) { void Slab(int s, float h, params float[] q) { for (int i = 0; i < q.Length; i += 2) q[i] *= m; b.Relief(s, ShEdge(26, false, q), h, 0.0045f, 0, 0, bolt, null, false); }
                Slab(slab, 0.0075f, 0.006f, 0.172f, 0.006f, 0.172f, 0.036f, 0.172f, 0.036f, 0.172f, 0.044f, 0.158f, 0.044f, 0.158f, 0.094f, 0.158f, 0.094f, 0.158f, 0.094f, 0.118f, 0.094f, 0.118f, 0.006f, 0.118f, 0.006f, 0.118f); Slab(stone, 0.0105f, 0.099f, 0.156f, 0.099f, 0.156f, 0.107f, 0.176f, 0.107f, 0.176f, 0.146f, 0.166f, 0.146f, 0.166f, 0.146f, 0.060f, 0.146f, 0.060f, 0.099f, 0.082f, 0.099f, 0.082f);
                Slab(slab, 0.0065f, 0.006f, 0.112f, 0.006f, 0.112f, 0.094f, 0.112f, 0.094f, 0.112f, 0.094f, 0.078f, 0.094f, 0.078f, 0.134f, 0.056f, 0.134f, 0.056f, 0.134f, -0.030f, 0.134f, -0.030f, 0.006f, -0.030f, 0.006f, -0.030f); Slab(slab, 0.0080f, 0.006f, -0.036f, 0.006f, -0.036f, 0.132f, -0.036f, 0.132f, -0.036f, 0.080f, -0.126f, 0.080f, -0.126f, 0.030f, -0.174f, 0.030f, -0.174f, 0.006f, -0.177f, 0.006f, -0.177f); }
            b.Rim(green, 0.0100f, 0.0095f, 0.005f, 0, ShBar, true);
            // the arch over two lamps
            b.Line(green, new[] { P2(-0.052f, 0.000f), P2(-0.052f, 0.072f), P2(-0.032f, 0.092f), P2(0.032f, 0.092f), P2(0.052f, 0.072f), P2(0.052f, 0.000f) }, 0.0110f, 0.0150f, 0, false, ShBar, null, true); b.Line(pale, new[] { P2(-0.052f, 0.002f), P2(-0.052f, 0.072f), P2(-0.032f, 0.092f), P2(0.032f, 0.092f), P2(0.052f, 0.072f), P2(0.052f, 0.002f) }, 0.0034f, 0.0180f, 0, false, ShRoof, null, true); b.Line(fire, new[] { P2(-0.036f, 0.002f), P2(-0.036f, 0.066f), P2(-0.026f, 0.076f), P2(0.026f, 0.076f), P2(0.036f, 0.066f), P2(0.036f, 0.002f) }, 0.0016f, 0.0076f, 0, false, ShBar, null, true);
            foreach (float m in new[] { -1f, 1 }) { b.Relief(green, ShShift(ShRound(6, 0.0200f), m * 0.030f, -0.078f), 0.0150f, 0.004f, 0, 0, -1, null, true); b.Jewel(bolt, fire, m * 0.030f, -0.078f, 0.0085f, 0.0085f, 0.0060f, 6, 0.0140f); foreach (var q in new[] { P2(0.122f, 0.150f), P2(0.122f, 0.092f), P2(0.120f, -0.012f), P2(0.082f, 0.136f), P2(0.020f, 0.146f), P2(0.102f, -0.056f), P2(0.020f, -0.150f) }) b.Stud(bolt, m * q.x, q.y, 0.0058f, 0.0040f, q.x > 0.121f && q.y > 0.05f ? 0.0100f : 0.0070f, 6, true); }
            b.Rune(pale, "0,0 0,2 1,2;1,0 1,1", -0.009f, 0.018f, 0.0150f, 0.0022f, 0.0085f); ShUsualBack(g, b, 2, 0x2A6E4C, 0x2E3236, 0x24302A);
        }

        /// <summary>Forged in burning rivers for whoever rules the Orclands: blood red lacquer, a gold border hammered by big hands, tusks at the shoulders, a crowned skull with rubies.</summary>
        [Relic("Shield of Orcish Regalia", 0.39f)]
        private static void ShOrcish(Forge g)
        {
            if (g.C < 1.2f) g.C = 1.3f; // much on it: a little less of each
            var b = new ShBoard(g, ShEdge(112, true, 0, 0.176f, 0, 0.176f, 0.046f, 0.158f, 0.090f, 0.166f, 0.152f, 0.188f, 0.152f, 0.188f, 0.158f, 0.120f, 0.146f, 0.070f, 0.146f, 0.070f, 0.158f, 0.040f, 0.150f, -0.016f, 0.132f, -0.052f, 0.132f, -0.052f, 0.134f, -0.080f, 0.084f, -0.136f, 0.024f, -0.176f, 0, -0.200f, 0, -0.200f), 0.046f); int red = g.Mat(Stuff.Chitin, 0xA81420, 0.95f), blood = g.Mat(Stuff.Leather, 0x6A0E1A), gold = g.Mat(Stuff.Gold, 0xD8A83A, 0.95f), pale = g.Mat(Stuff.Gold, 0xF8DC70, 1.1f), old = g.Mat(Stuff.Gold, 0x7A5414, 0.6f), tusk = g.Mat(Stuff.Bone, 0xE4D6B0), root = g.Mat(Stuff.Bone, 0x9A8258), ruby = g.Mat(Stuff.Crystal, 0xE01028, 1.05f, 0.6f), iron = g.Mat(Stuff.Steel, 0x3A3234);
            b.Face(red, 0.001f, 0, 1, 12); b.Rim(gold, 0.0145f, 0.0085f, 0.008f, 0, ShBar); b.Rim(old, 0.0032f, 0.0022f, 0.0255f, 0.001f, ShRoof); b.Rim(pale, 0.0030f, 0.0104f, 0.008f, 0, ShRoof); b.Studs(old, b.In(0.0125f), 26, 0.0034f, true, 0.0070f, 0.003f);
            foreach (float m in new[] { -1f, 1 })
            {
                foreach (var q in new[] { (x: 0.146f, y: 0.150f, l: 0.105f, r: 0.0150f), (x: 0.144f, y: 0.010f, l: 0.066f, r: 0.0110f), (x: 0.112f, y: -0.092f, l: 0.052f, r: 0.0095f) }) { var p = b.P(m * q.x, q.y, 0.004f); g.Horn(tusk, p, V(-m * 0.55f, q.y > 0.1f ? 0.45f : -0.10f, 0.55f).normalized, V(-m * -0.25f, 0.75f, 0.15f), q.l, q.r, 0, 10); g.Loft(gold, new[] { p - V(0, 0, 0.004f), p + V(-m * 0.55f, 0.2f, 0.55f).normalized * 0.018f }, t => Vector2.one * q.r * (1.45f - 0.2f * t), Statue.Circle(12), Vector3.up, true, 180); g.Ring(pale, p + V(-m * 0.55f, 0.2f, 0.55f).normalized * 0.018f, V(-m * 0.55f, 0.2f, 0.55f).normalized, q.r * 1.22f, 0.0022f); }
                b.Line(blood, new[] { P2(m * 0.052f, 0.128f), P2(m * 0.112f, 0.090f), P2(m * 0.106f, 0.010f), P2(m * 0.070f, -0.064f), P2(m * 0.020f, -0.128f) }, 0.0120f, 0.0030f, 0.0010f); b.Studs(gold, new[] { P2(m * 0.052f, 0.128f), P2(m * 0.112f, 0.090f), P2(m * 0.106f, 0.010f), P2(m * 0.070f, -0.064f), P2(m * 0.020f, -0.128f) }, 9, 0.0052f, false, 0.0034f, 0.006f, 4);
            }
            // the skull of the last king who said no, crowned
            var c = b.P(0, 0.012f, 0.012f); g.Skull(gold, ruby, c + V(0, 0, 0.004f), 0.054f); foreach (float m in new[] { -1f, 1 }) { g.Horn(tusk, c + V(m * 0.017f, -0.036f, 0.030f), V(m * 0.35f, 0.75f, 0.45f).normalized, V(0, 0.3f, -0.35f), 0.040f, 0.0062f, 0, 8); g.Horn(root, c + V(m * 0.030f, 0.026f, 0.010f), V(m, 0.15f, 0.1f).normalized, V(0, 0.85f, 0.1f), 0.058f, 0.0105f, 40, 9); }
            for (int i = -2; i <= 2; i++) { float a = i * 0.52f; g.Loft(pale, new[] { c + V(Sn(a) * 0.031f, 0.034f, 0.006f + Cs(a) * 0.024f), c + V(Sn(a) * 0.035f, 0.050f, 0.006f + Cs(a) * 0.027f), c + V(Sn(a) * 0.041f, 0.068f + 0.010f * Cs(a * 2), 0.006f + Cs(a) * 0.030f) }, t => new Vector2(0.0078f * (1.03f - t), 0.0026f), Statue.Edge4, V(Cs(a), 0, -Sn(a)), true, 190); } g.Tube(pale, Curve(g.N(16), t => { float a = -1.35f + 2.7f * t; return c + V(Sn(a) * 0.0325f, 0.034f, 0.006f + Cs(a) * 0.0255f); }), t => 0.0036f, 8); g.Gem(ruby, c + V(0, 0.040f, 0.0335f), 0.0052f, 0.013f);
            b.Rune(pale, "0,0 1,2 2,0;0.5,1 1.5,1", -0.0110f, -0.112f, 0.0110f, 0.0026f, 0.0060f); if (g.Fine) { b.Scar(iron, pale, -0.066f, 0.098f, -0.036f, 0.070f, 0.0014f); b.Scar(iron, pale, 0.064f, -0.018f, 0.086f, -0.050f, 0.0014f); }
            ShUsualBack(g, b, 0, 0x9A7A30, 0x4A2018, 0x5A1A18);
        }

        /// <summary>The giants made it once; since then nations have broken on it. Bands of red and black iron as thick as a door, runes nobody dares to read out, and the points of all the swords and arrows that are still in it.</summary>
        [Relic("Shield of Belligerence", 0.40f)]
        private static void ShBelligerence(Forge g)
        {
            var b = new ShBoard(g, ShEdge(116, true, 0, 0.196f, 0.054f, 0.196f, 0.054f, 0.196f, 0.066f, 0.180f, 0.066f, 0.180f, 0.112f, 0.180f, 0.112f, 0.180f, 0.126f, 0.210f, 0.126f, 0.210f, 0.170f, 0.190f, 0.170f, 0.190f, 0.166f, 0.080f, 0.166f, 0.080f, 0.148f, 0.064f, 0.148f, 0.064f, 0.162f, 0.044f, 0.162f, 0.044f, 0.156f, -0.040f, 0.156f, -0.040f, 0.134f, -0.052f, 0.134f, -0.052f, 0.138f, -0.074f, 0.138f, -0.074f, 0.060f, -0.170f, 0.060f, -0.170f, 0, -0.212f, 0, -0.212f), 0.042f).Dent(0.070f, 0.110f, 0.016f, 0.005f).Dent(-0.088f, -0.010f, 0.018f, 0.005f); int black = g.Mat(Stuff.Steel, 0x46464A, 0.36f, 0, 4), red = g.Mat(Stuff.Chitin, 0xB80E0E, 0.85f), bright = g.Mat(Stuff.Chitin, 0xF03020, 1.05f), iron = g.Mat(Stuff.Steel, 0x26262A, 0.8f), steel = g.Mat(Stuff.Steel, 0xB8BCC4), hot = g.Mat(Stuff.Glow, 0xFF4A14, 1, 0.8f), wood = g.Mat(Stuff.Wood, 0x7A5A38), feather = g.Mat(Stuff.Feather, 0xD8D0C0), gold = g.Mat(Stuff.Gold, 0xC89A3C, 0.8f), rag = g.Mat(Stuff.Cloth, 0x2C3E78), rag2 = g.Mat(Stuff.Cloth, 0x8A7A28);
            b.Face(black, 0, 0, 1, 14); b.Rim(red, 0.0150f, 0.0110f, 0.009f, 0, ShBar, true); b.Rim(bright, 0.0040f, 0.0135f, 0.009f, 0, ShRoof, true);
            // four bands across, the third with the fork of the giants' rune
            void Band(float y0, float y1, int s, float h) { var a = b.Across(y0); var c = b.Across(y1); b.Relief(s, ShEdge(40, false, a.lo + 0.016f, y0, a.lo + 0.016f, y0, 0, y0, a.hi - 0.016f, y0, a.hi - 0.016f, y0, c.hi - 0.016f, y1, c.hi - 0.016f, y1, 0, y1, c.lo + 0.016f, y1, c.lo + 0.016f, y1), h, 0.004f); }
            Band(0.094f, 0.126f, red, 0.0085f); Band(0.006f, 0.036f, red, 0.0085f); foreach (float m in new[] { -1f, 1 }) b.Line(red, new[] { P2(m * 0.112f, 0.012f), P2(m * 0.100f, -0.040f), P2(m * 0.050f, -0.092f), P2(0, -0.110f) }, 0.0130f, 0.0095f, 0, false, ShBar);
            b.Line(bright, 0.0026f, 0.0110f, -0.132f, 0.110f, 0.132f, 0.110f); b.Line(bright, 0.0026f, 0.0110f, -0.128f, 0.021f, 0.128f, 0.021f);
            foreach (float y in new[] { 0.110f, 0.021f }) for (int i = 0; i < 6; i++) b.Stud(iron, -0.120f + 0.048f * i, y, 0.0086f, 0.0070f, 0.0080f, 6, true);
            string[] runes = { "0,0 0,3;0,3 1,2;0,2 1,1", "0,0 0,3;1,0 1,3;0,2 1,1", "0,0 1,3 2,0", "0,0 0,3 1,2 0,1;0,1 1,0", "0,1.5 1,3 1,0;1,1.5 2,3" }; for (int i = 0; i < 5; i++) b.Rune(hot, runes[i], -0.090f + 0.038f * i, 0.053f, 0.0072f, 0.0018f, 0.0022f); b.Rune(hot, "0,0 0,4;-1,3 0,2 1,3;-1,1 0,0 1,1", 0, -0.080f, 0.0125f, 0.0026f, 0.0034f);
            b.Relief(red, ShShift(ShRound(8, 0.050f), 0, 0.021f, 0.393f), 0.0130f, 0.006f, 0, 0, iron, null, true); b.Relief(iron, ShShift(ShRound(8, 0.036f), 0, 0.021f, 0.393f), 0.0180f, 0.004f, 0, 0, -1, null, true); var h0 = b.P(0, 0.021f, 0.016f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; g.Horn(bright, h0 + V(Cs(a) * 0.022f, Sn(a) * 0.022f, 0), V(Cs(a) * 0.45f, Sn(a) * 0.45f, 1).normalized, Vector3.zero, 0.030f, 0.0078f, 0, 4); } g.Horn(steel, h0, Vector3.forward, Vector3.zero, 0.056f, 0.0150f, 0, 4);
            if (g.Fine)
            {
                // what others left in it
                void Arrow(float x, float y, Vector3 d, float l, int fl) { var p = b.P(x, y, 0.001f); d = d.normalized; g.Tube(wood, p, p + d * l, 0.0026f, 0.0024f, 7); if (fl >= 0) for (int i = 0; i < 3; i++) { var t0 = Turn.Along(d, Vector3.up); float a = i * Tau / 3; var s = t0.X * Cs(a) + t0.Z * Sn(a); g.Sheet(fl, 1, 4, (u, v) => p + d * (l - 0.030f + 0.030f * v) + s * (u * 0.009f * Sn(0.4f + v * 2.5f))); } else g.Horn(wood, p + d * l, (d + V(0.1f, 0.1f, 0)).normalized, Vector3.zero, 0.010f, 0.0026f, 0, 5); b.Stud(iron, x, y, 0.0055f, 0.0012f); }
                Arrow(0.092f, 0.068f, V(-0.25f, 0.30f, 1), 0.085f, feather); Arrow(-0.056f, -0.036f, V(0.35f, 0.10f, 1), 0.040f, -1); Arrow(-0.118f, 0.064f, V(0.30f, 0.45f, 1), 0.078f, rag2);
                var q = b.P(-0.076f, 0.148f, 0); var w = V(0.30f, 0.85f, 0.55f).normalized; g.Loft(steel, new[] { q - w * 0.012f, q + w * 0.030f, q + w * 0.064f, q + w * 0.074f }, t => new Vector2(0.0130f * (t < 0.6f ? 1 - 0.1f * t : 0.55f), 0.0030f), Statue.Edge4, V(1, -0.3f, 0).normalized, true, 190); // a sword that broke off
                var e = b.P(0.046f, -0.088f, 0.002f); g.Loft(gold, new[] { e, e + V(-0.012f, 0.010f, 0.016f), e + V(-0.028f, 0.024f, 0.030f) }, t => new Vector2(0.0105f * (1.05f - t), 0.0034f), Statue.Edge4, V(0.7f, 0.7f, 0), true, 190); // a spear's gilded head, bent
                b.Scar(iron, steel, 0.030f, 0.170f, 0.094f, 0.140f, 0.0020f); b.Scar(iron, steel, -0.040f, -0.040f, -0.100f, -0.086f, 0.0020f); b.Scar(iron, steel, 0.016f, -0.130f, 0.050f, -0.112f, 0.0016f); b.Scar(iron, steel, 0.110f, -0.004f, 0.138f, -0.030f, 0.0016f);
                foreach (var (x, y, s) in new[] { (0.150f, 0.074f, rag), (-0.140f, -0.046f, rag2) }) { var a = b.P(x, y, 0.002f); g.Sheet(s, 3, 9, (u, v) => a + V((u - 0.5f) * 0.018f * (1 - 0.3f * v) + 0.006f * Sn(v * 5), -0.070f * v, 0.008f * Sn(v * 4 + u) + 0.010f)); g.Tube(s, Curve(8, t => a + V(0.012f * Cs(t * Tau), 0, 0.014f * Sn(t * Tau))), t => 0.0034f, 6); }
            }
            ShUsualBack(g, b, 2, 0x7A1614, 0x343438, 0x3A1814); b.Say(steel, "HERE", 0, 0.140f, 0.0120f, 0.0013f, 0.0008f); b.Behind(iron, 0.0030f, 0.0016f, 0.0010f, -0.040f, 0.146f, 0.044f, 0.158f); b.Say(gold, "NOBLE", -0.012f, 0.104f, 0.0105f, 0.0013f, 0.0008f); b.Behind(iron, 0.0030f, 0.0016f, 0.0010f, -0.060f, 0.118f, 0.038f, 0.110f); b.Say(steel, "||||/", 0.030f, -0.112f, 0.0085f, 0.0011f, 0.0008f, 1); // whose it has been: every name but the last struck out
        }
    }
}
