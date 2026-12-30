using System;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The fifteen swords everybody finds on the way up: one armourers' line, from a recruit's iron to an emperor's obsidian. Each step is longer, richer and stranger than the last, and each has an outline of its own.
    public static partial class Sculptor
    {
        // a beast's head of clay: at its throat, looking along t.Z, its crown toward t.Y; q: how large; gape: how far the jaw hangs
        private static Part SwBeast(Forge g, int skin, int tooth, int eye, Vector3 at, Turn t, float q, float gape, float snout = 1, int fangs = 4, float cell = 0.0042f)
        {
            byte b = (byte)g.Bone; Vector3 P(float x, float y, float z) => at + t * (V(x, y, z) * q); var jaw = t * Turn.Nod(gape); Vector3 J(float x, float y, float z) => P(0, -0.10f, 0.05f) + jaw * (V(x, y, z) * q); var c = g.Clay(skin, cell); var L = c.Lumps;
            L.Add(Ball(P(0, 0.02f, 0), V(0.30f, 0.28f, 0.34f) * q, b, 0.02f, t)); L.Add(Cone(P(0, 0.02f, 0.12f), P(0, -0.04f, 0.62f * snout), 0.235f * q, 0.125f * q, b, 0.10f * q, -1, 0.92f, t.X)); L.Add(Ball(P(0, 0.035f, 0.62f * snout), V(0.13f, 0.085f, 0.11f) * q, b, 0.06f * q, t)); L.Add(Cone(P(0, -0.02f, -0.08f), P(0, -0.02f, -0.36f), 0.24f * q, 0.13f * q, b, 0.10f * q));
            foreach (float m in new[] { -1f, 1 }) { L.Add(Cone(P(m * 0.215f, 0.215f, -0.10f), P(m * 0.120f, 0.125f, 0.33f), 0.070f * q, 0.040f * q, b, 0.03f * q)); L.Add(Cone(P(m * 0.13f, 0.02f, 0.30f), P(m * 0.10f, 0.03f, 0.56f * snout), 0.050f * q, 0.045f * q, b, 0.04f * q)); L.Add(Ball(P(m * 0.20f, -0.08f, 0.02f), V(0.11f, 0.13f, 0.17f) * q, b, 0.06f * q, t)); L.Add(Cut(Ball(P(m * 0.075f, 0.075f, 0.71f * snout), V(0.028f, 0.022f, 0.040f) * q, b), 0.012f * q)); L.Add(Cut(Ball(P(m * 0.225f, 0.085f, 0.17f), V(0.065f, 0.060f, 0.085f) * q, b, 0.02f, t), 0.02f * q)); { SwDot(g, eye, P(m * 0.190f, 0.090f, 0.165f), 0.052f * q); if (g.Fine) { var pupil = g.Mat(Stuff.Chitin, 0x080606); g.Tube(pupil, new[] { P(m * 0.226f, 0.045f, 0.182f), P(m * 0.240f, 0.090f, 0.180f), P(m * 0.226f, 0.132f, 0.176f) }, u => 0.012f * q * Sn(0.3f + u * 2.6f), 5); } } }
            L.Add(Cone(J(0, -0.02f, 0), J(0, -0.03f, 0.50f * snout), 0.165f * q, 0.085f * q, b, 0.05f * q, -1, 1.25f, t.X)); if (fangs > 0) { float s = snout; for (int i = 0; i < (g.Fine ? fangs : 1); i++) foreach (float m in new[] { -1f, 1 }) { float z = (0.60f - 0.40f * i / Math.Max(1, fangs - 1)) * s, w = 0.095f + 0.085f * i / Math.Max(1, fangs - 1), l = i == 0 ? 0.19f : 0.10f + 0.03f * (i & 1); g.Horn(tooth, P(m * w, -0.09f, z), t * V(0, -1, 0.05f), t * V(0, 0, -0.15f), l * q, 0.036f * q, 0, 7); g.Horn(tooth, J(m * w * 0.85f, 0.03f, z * 0.80f), jaw * V(0, 1, 0.05f), jaw * V(0, 0, -0.15f), l * 0.8f * q, 0.030f * q, 0, 7); } } return c;
        }

        /// <summary>What every recruit is handed: a stamped iron leaf, a wooden bar, a turned grip, and the dents of whoever had it before.</summary>
        [Relic("Short Sword", 0.50f)]
        private static void SwShort(Forge g)
        {
            int iron = SwSteel(g, 0x8A8A8E, 0.85f), edge = SwGround(g, 0xA6A8AC, 1.05f), wood = g.Mat(Stuff.Wood, 0x9A5C2E), dark = g.Mat(Stuff.Wood, 0x5E3A20), nail = g.Mat(Stuff.Steel, 0x5A5A5E, 0.8f); var nick = SwAlong("0,20 ~300,19 ~560,22 ~800,18 ~930,9 1000,0");
            SwBlade(g, new SwMetal(edge, iron), "ridge", SwUp(0.044f, 0.395f), t => nick(t) - Dent(t, 0.36f, 0.004f) - Dent(t, 0.61f, 0.003f), t => nick(t) - Dent(t, 0.50f, 0.003f), SwAlong("0,6 700,5 1000,1"), 44);
            SwTurned(g, wood, "9,-43 11,-40 ~11.5,-20 11,0 ~11.5,20 11,43 9,46", V(0, 0.036f, 0), V(0, 0, 1), 14, 1.05f); SwTurned(g, dark, "9,-42 ~10.5,-34 8.6,-28 ~10.8,-18 8.8,-9 ~11,1 8.8,11 ~10.6,20 9,30", default, null, 14, 0.85f); SwTurned(g, wood, "7,-68 ~14,-62 ~15,-54 ~10,-43 8,-41", default, null, 16); SwTurned(g, nail, "4,-71 ~4,-69 4,-66", default, null, 8); SwRivets(g, nail, "-26,36 26,36", 0.0110f, 0.0030f);
            SwFit(g, -0.043f, 0.024f);
        }
        private static float Dent(float t, float at, float deep, float wide = 0.012f) { float d = (t - at) / wide; return deep * (float)Math.Exp(-d * d); }

        /// <summary>A guardsman's: twice the iron, a wide fuller to make it bearable, bands on the wood where the last one split.</summary>
        [Relic("Broad Sword", 0.55f)]
        private static void SwBroad(Forge g)
        {
            int steel = SwSteel(g, 0x74767A, 0.9f), edge = SwGround(g, 0xA2A4A8, 1.1f), low = g.Mat(Stuff.Steel, 0x4E5054, 0.85f), wood = g.Mat(Stuff.Wood, 0x8E5428), iron = g.Mat(Stuff.Steel, 0x55565A, 0.9f), hide = g.Mat(Stuff.Leather, 0x5E3A22), strap = g.Mat(Stuff.Leather, 0x7A4C2C); var w = SwAlong("0,30 ~250,29 ~780,29 ~920,22 ~985,8 1000,0");
            SwBlade(g, new SwMetal(edge, steel, low), "wide", SwUp(0.046f, 0.455f), t => w(t) - Dent(t, 0.44f, 0.003f), w, SwAlong("0,6.5 800,5 1000,1"), 36);
            SwPlate(g, wood, wood, "-58,30 ~-60,38 -56,47 ~0,51 56,47 ~60,38 58,30 ~0,27", 0.0115f, 0.004f, 0.006f); foreach (float z in new[] { -0.046f, 0.046f, -0.020f, 0.020f }) g.Loft(iron, new[] { V(0, 0.0385f, z - 0.0045f), V(0, 0.0385f, z + 0.0045f) }, t => new Vector2(0.0126f, 0.0122f), new[] { new Vector2(1, 0.7f), new Vector2(0.7f, 1), new Vector2(-0.7f, 1), new Vector2(-1, 0.7f), new Vector2(-1, -0.7f), new Vector2(-0.7f, -1), new Vector2(0.7f, -1), new Vector2(1, -0.7f) }, Vector3.right, true, 175);
            SwStrap(g, hide, strap, -0.046f, 0.030f, 0.0110f, 8); SwTurned(g, iron, "11,-7.5 17,-6.5 ~18.5,0 17,6.5 11,7.5", V(0, -0.060f, 0), Vector3.right, 24); SwTurned(g, low, "3.2,-71.5 5,-79 4,-81 0,-82", V(0, 0, 0), null, 8); SwRivets(g, iron, "0,39", 0.0128f, 0.0052f); foreach (float m in new[] { -1f, 1 }) SwTurned(g, wood, "8,0 ~8,1 5,2.2", V(m * 0.0072f, -0.060f, 0), V(m, 0, 0), 14);
            SwFit(g, -0.0415f, 0.026f);
        }

        /// <summary>A rider's sabre: light, bent, brass bow over the knuckles, a beak at the end so that it stays in a wet hand.</summary>
        [Relic("Saber", 0.60f)]
        private static void SwSaber(Forge g)
        {
            int steel = SwSteel(g, 0x9A9CA2, 0.9f), edge = SwGround(g, 0xC0C2C8, 1.15f), low = g.Mat(Stuff.Steel, 0x5C5E64, 0.9f), brass = g.Mat(Stuff.Gold, 0xD8B850), grip = g.Mat(Stuff.Leather, 0x4A2C1A), wire = g.Mat(Stuff.Gold, 0xB08A40);
            SwBlade(g, new SwMetal(edge, steel, low, low), "back", t => V(0, 0.046f + 0.500f * t, 0.050f * Sn(t * 2.2f) - 0.105f * t * t), SwAlong("0,13 600,12 ~850,12 ~950,8 1000,0"), SwAlong("0,11 ~700,9 ~900,7 1000,0"), SwAlong("0,5.6 800,4 1000,1"), 40);
            SwPlate(g, brass, brass, "~34,30 ~44,36 ~40,44 ~18,42 ~0,49 ~-20,43 ~-38,40 ~-47,34 ~-40,28 ~-18,32 ~0,31 ~18,31", 0.0100f, 0.0035f, 0.0045f); g.Tube(brass, SwWay(g, 22, V(0, 0.037f, 0.038f), V(0, 0.022f, 0.054f), V(0, -0.012f, 0.056f), V(0, -0.046f, 0.040f), V(0, -0.060f, 0.012f)), t => 0.0046f + 0.0018f * Sn(t * 3.14f), 8); g.Ball(brass, V(0, 0.034f, -0.046f), 0.0078f);
            g.Tube(grip, SwWay(g, 14, V(0, 0.034f, 0), V(0, 0.005f, 0.004f), V(0, -0.030f, -0.001f), V(0, -0.058f, 0.006f)), t => 0.0112f + 0.0015f * Sn(t * 3.1f), 12); if (g.Fine) SwWind(g, wire, 0.030f, -0.050f, 0.0126f, 9, 0.0013f, 0.0013f); g.Tube(brass, SwWay(g, 12, V(0, -0.046f, 0.001f), V(0, -0.062f, 0.005f), V(0, -0.070f, 0.017f), V(0, -0.066f, 0.026f)), t => 0.0145f * (1.0f - 0.72f * t), 12); SwLine(g, brass, "0,54 0,72", 0.004f, y => 0.0056f);
            SwFit(g, -0.046f, 0.028f);
        }

        /// <summary>The knight's own: long, even, well made. Nothing on it that does not work, and everything on it works.</summary>
        [Relic("Long Sword", 0.65f)]
        private static void SwLong(Forge g)
        {
            int steel = SwSteel(g, 0x92949A, 0.92f), edge = SwGround(g, 0xBEC0C6, 1.15f), low = g.Mat(Stuff.Steel, 0x55575C, 0.9f), brass = g.Mat(Stuff.Gold, 0xE2C050), old = g.Mat(Stuff.Gold, 0xA88828, 0.85f), hide = g.Mat(Stuff.Leather, 0x6E5220), cord = g.Mat(Stuff.Leather, 0xA8862E); var w = SwAlong("0,18.5 60,18.5 ~400,17 ~800,14 ~930,9.5 1000,0");
            SwBlade(g, new SwMetal(edge, steel, low), "fuller", SwUp(0.050f, 0.585f), w, w, SwAlong("0,6.4 700,4.8 1000,0.8"), 34); SwPlate(g, steel, steel, "-13,48 13,48 11,82 ~0,92 -11,82", 0.0078f, 0.002f);
            foreach (float m in new[] { -1f, 1 }) { g.Loft(brass, SwWay(g, 14, V(0, 0.040f, 0), V(0, 0.041f, m * 0.030f), V(0, 0.047f, m * 0.062f)), t => new Vector2(0.0066f - 0.0018f * t, 0.0060f - 0.0010f * t) * (t > 0.84f ? 1 + (t - 0.84f) * 4.5f : 1), Statue.Circle8, Vector3.right, true, 175); g.Ball(brass, V(0, 0.0475f, m * 0.0645f), 0.0072f, 0.9f); } SwPlate(g, brass, brass, "-14,31 14,31 17,40 11,50 ~0,55 -11,50 -17,40", 0.0125f, 0.0035f, 0.006f); SwTurned(g, old, "8.5,0 8.5,1.2 6,1.8 5,1.0 0,1.6", V(0.0125f, 0.041f, 0), Vector3.right, 6, 1, null, true); SwTurned(g, old, "8.5,0 8.5,1.2 6,1.8 5,1.0 0,1.6", V(-0.0125f, 0.041f, 0), Vector3.left, 6, 1, null, true);
            SwCross(g, hide, cord, -0.050f, 0.031f, 0.0112f, 5); SwTurned(g, old, "12.4,-3 13.6,0 12.4,3", V(0, -0.010f, 0), null, 16, 0.84f); SwTurned(g, brass, "10,-50 12,-53 9,-56 ~14,-62 ~16,-70 ~12,-78 6,-82 4,-85", default, null, 6, 0.9f, null, true);
            SwFit(g, -0.05f, 0.03f);
        }

        /// <summary>A butcher's idea of a sword: all its weight before the hand, a back to beat on, a belly that opens mail.</summary>
        [Relic("Falchion", 0.58f)]
        private static void SwFalchion(Forge g)
        {
            int steel = SwSteel(g, 0x66686C, 0.95f), edge = SwGround(g, 0xB2B4BA, 1.15f), low = g.Mat(Stuff.Steel, 0x3E4044), brass = g.Mat(Stuff.Gold, 0xDCB648), hide = g.Mat(Stuff.Leather, 0x4E2E18), strap = g.Mat(Stuff.Leather, 0x86502A);
            SwPlate(g, steel, edge, "16,46 ~18,150 ~26,300 ~42,410 ~36,470 ~14,520 -4,536 ~-8,500 ~-22,452 -17,420 ~-14,300 -14,46", 0.0060f, 0.0125f, 0.0004f, null, v => 1.12f - 0.7f * v.y); foreach (float m in new[] { -1f, 1 }) g.Loft(low, SwWay(g, 18, V(m * 0.0058f, 0.075f, -0.006f), V(m * 0.0052f, 0.250f, -0.006f), V(m * 0.0046f, 0.400f, -0.007f)), t => new Vector2(0.0036f, 0.0008f) * (t < 0.05f || t > 0.95f ? 0.4f : 1), Statue.Circle6, Vector3.forward, false, 90); SwRunes(g, low, 0.315f, 0.385f, 3, 0.010f, y => 0.0052f, y => 0.012f, 0.0012f, 3);
            g.Loft(brass, SwWay(g, 24, V(0, 0.018f, 0.052f), V(0, 0.026f, 0.064f), V(0, 0.040f, 0.046f), V(0, 0.040f, 0), V(0, 0.040f, -0.046f), V(0, 0.056f, -0.062f), V(0, 0.064f, -0.048f)), t => new Vector2(0.0072f, 0.0062f) * (0.72f + 0.45f * Sn(t * 3.1416f)), Statue.Circle8, Vector3.right, true, 172); SwPlate(g, brass, brass, "-17,32 17,32 20,41 12,52 -12,52 -20,41", 0.0120f, 0.0035f, 0.006f); SwStrap(g, hide, strap, -0.046f, 0.032f, 0.0118f, 9); SwPlate(g, brass, brass, "-11,-46 11,-46 ~17,-56 ~15,-68 ~4,-73 ~-9,-70 ~-14,-58", 0.0125f, 0.004f, 0.006f); SwRivets(g, low, "2,-59", 0.0125f, 0.0046f); SwRivets(g, brass, "-2,62 8,62", 0.0065f, 0.0032f);
            SwFit(g, -0.046f, 0.031f);
        }

        /// <summary>Quenched in burning oil and never put out: a flame's outline, red under black scale, embers along the edge.</summary>
        [Relic("Fire Sword", 0.62f)]
        private static void SwFire(Forge g)
        {
            int red = g.Mat(Stuff.Crystal, 0xD01408, 0.72f, 0.10f), edge = g.Mat(Stuff.Gold, 0xF09A20, 0.95f, 0.25f), hot = g.Mat(Stuff.Glow, 0xFF6A10, 0.8f, 0.2f), black = g.Mat(Stuff.Steel, 0x26221F, 1.2f), wood = g.Mat(Stuff.Wood, 0x7A4722), ring = g.Mat(Stuff.Gold, 0xB8782C); float W(float t) => 0.0060f * Sn(t * 26) * (0.55f + 0.6f * t);
            SwBlade(g, new SwMetal(edge, red), "ridge", t => V(0, 0.050f + 0.505f * t, W(t)), SwAlong("0,26 ~120,22 ~500,24 ~820,19 ~930,11 1000,0"), SwAlong("0,26 ~120,22 ~500,24 ~820,19 ~930,11 1000,0"), SwAlong("0,7.5 700,5.6 1000,1"), 72); SwLine(g, hot, string.Join(" ", Enumerable.Range(0, 26).Select(i => { float t = 0.03f + i * 0.034f; return FormattableString.Invariant($"~{(W(t) + 0.0016f * Sn(i * 2.6f)) * 1000},{50 + 505 * t}"); })), 0.0017f, y => 0.0084f - 0.0044f * y);
            foreach (float m in new[] { -1f, 1 }) { g.Loft(black, SwWay(g, 18, V(0, 0.036f, 0), V(0, 0.034f, m * 0.034f), V(0, 0.052f, m * 0.056f), V(0, 0.092f, m * 0.050f), V(0, 0.112f, m * 0.060f)), t => new Vector2(0.0076f, 0.0088f) * (1.05f - 0.9f * t * t), Statue.Edge6, Vector3.right, true, 180); g.Loft(black, SwWay(g, 10, V(0, 0.040f, m * 0.036f), V(0, 0.030f, m * 0.060f), V(0, 0.036f, m * 0.078f)), t => new Vector2(0.0055f, 0.0065f) * (1.04f - t), Statue.Edge6, Vector3.right, true, 180); }
            SwTurned(g, black, "12,28 16,31 ~18,38 15,45 10,56", default, null, 8, 0.8f, null, true); if (g.Fine) foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 3; i++) SwShard(g, hot, V(m * 0.0135f, 0.036f, (i - 1) * 0.007f), V(m * 0.15f, 1, (i - 1) * 0.15f), 0.022f - 0.005f * Math.Abs(i - 1), 0.0026f, 0.0015f);
            SwTurned(g, wood, "9,-46 11,-44 ~12,-20 ~11,0 ~12,18 10,28", default, null, 14, 0.85f); foreach (float y in new[] { -0.030f, -0.012f, 0.006f }) SwTurned(g, ring, "12.4,-2 13.6,0 12.4,2", V(0, y, 0), null, 14, 0.85f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; g.Loft(black, SwWay(g, 8, V(0, -0.046f, 0), V(Cs(a) * 0.015f, -0.056f, Sn(a) * 0.015f), V(Cs(a) * 0.012f, -0.074f, Sn(a) * 0.012f), V(0, -0.082f, 0)), t => new Vector2(0.0030f, 0.0030f), Statue.Square, V(-Sn(a), 0, Cs(a)), true, 170); } SwHewn(g, hot, t => V(0, -0.072f + 0.018f * t, 0), t => Vector2.one * 0.0085f * (t < 0.1f || t > 0.9f ? 0.5f : 1), 3, 6, 0.25f, 5);
            SwFit(g, -0.046f, 0.025f);
        }

        /// <summary>One splinter of a pane nothing can break. Nobody could grind it either: the smith made a hilt that holds it as it fell.</summary>
        [Relic("Glass Sword", 0.62f)]
        private static void SwGlass(Forge g)
        {
            int glass = g.Mat(Stuff.Crystal, 0x8FC4DC, 0.62f), clear = g.Mat(Stuff.Crystal, 0xD8F0FA, 0.85f, 0.04f), iron = g.Mat(Stuff.Steel, 0x202226, 1.2f), bolt = g.Mat(Stuff.Steel, 0x6A6E76), hide = g.Mat(Stuff.Leather, 0x7C4A22), cord = g.Mat(Stuff.Leather, 0x9C6430);
            SwBlade(g, new SwMetal(clear, glass, glass), "glass", t => V(0, 0.034f + 0.535f * t, t < 0.7f ? 0 : -0.012f * (t - 0.7f) / 0.3f), SwAlong("0,14 90,29 260,22 270,25 560,20 700,22 1000,0"), SwAlong("0,14 140,22 430,23 450,18 830,10 1000,0"), SwAlong("0,6 300,7 800,4.5 1000,0.6"), 40, null, 205); if (g.Fine) { SwLine(g, clear, "-9,120 -2,196 -8,300", 0.0010f, y => 0.0058f); SwLine(g, clear, "4,250 9,330 4,420", 0.0009f, y => 0.0050f); SwShard(g, glass, V(0, 0.052f, -0.016f), V(0.1f, 1, -0.42f), 0.105f, 0.010f, 0.0042f); SwShard(g, glass, V(0, 0.050f, 0.018f), V(-0.12f, 1, 0.55f), 0.070f, 0.008f, 0.0038f); }
            foreach (float x in new[] { -1f, 1 }) foreach (float z in new[] { -1f, 1 }) { g.Loft(iron, SwWay(g, 10, V(x * 0.007f, 0.030f, z * 0.010f), V(x * 0.0135f, 0.050f, z * 0.017f), V(x * 0.0085f, 0.082f, z * 0.013f)), t => new Vector2(0.0050f, 0.0036f) * (1.05f - 0.75f * t), Statue.Edge6, Vector3.right, true, 180); } SwRivets(g, bolt, "-10,40 10,40", 0.0125f, 0.0036f);
            SwPlate(g, iron, iron, "-52,26 -46,42 -16,46 16,46 46,42 52,26 40,31 14,28 -14,28 -40,31", 0.0100f, 0.0040f, 0.003f); SwCross(g, hide, cord, -0.048f, 0.028f, 0.0108f, 5); SwTurned(g, iron, "10,-47 12,-50 ~12,-54 8,-56", default, null, 14); SwTurned(g, clear, "7,-55 11,-62 9,-71 0.1,-78", default, null, 6, 0.9f, null, true);
            SwFit(g, -0.047f, 0.026f);
        }

        /// <summary>Plated with gold for a great lord who never meant to draw it, and engraved from guard to tip with why he should be feared.</summary>
        [Relic("Golden Sword", 0.64f)]
        private static void SwGolden(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xF4D868, 1, 0, 2), edge = g.Mat(Stuff.Gold, 0xFFF0A0, 1.15f), rich = g.Mat(Stuff.Gold, 0xD8A820, 0.85f), silver = g.Mat(Stuff.Steel, 0x9EA2AA, 1, 0, 2), low = g.Mat(Stuff.Steel, 0x5E626A), blue = g.Mat(Stuff.Crystal, 0x0A14B0, 0.8f, 0.2f), silk = g.Mat(Stuff.Cloth, 0x1C2470), wire = g.Mat(Stuff.Steel, 0xB8BCC4); var w = SwAlong("0,17 50,17 70,23 ~200,21 ~600,20 ~850,18 ~950,11 1000,0");
            SwBlade(g, new SwMetal(edge, gold, rich), "wide", SwUp(0.054f, 0.580f), w, w, SwAlong("0,6.8 700,5 1000,1"), 40); if (g.Fine) for (int i = 0; i < 6; i++) { float y = 112 + i * 62; SwLine(g, gold, FormattableString.Invariant($"~0,{y - 26} ~7,{y - 12} ~5,{y + 4} ~-1,{y + 2} ~2,{y - 6}"), 0.0010f, q => 0.0036f, 0.0009f); SwLine(g, gold, FormattableString.Invariant($"~0,{y - 26} ~-7,{y + 4} ~-5,{y + 20} ~1,{y + 18} ~-2,{y + 10}"), 0.0010f, q => 0.0036f, 0.0009f); }
            // silver lilies for quillons
            SwPlate(g, silver, silver, SwBoth("0,64 6,54 16,51 ~34,50 ~44,58 ~52,68 ~50,54 ~66,54 72,45 ~64,40 ~52,42 ~56,28 ~44,34 ~34,39 16,36 8,30 0,29"), 0.0108f, 0.0040f, 0.003f, null, null, 6); SwJewels(g, blue, silver, 0.0100f, 0.0445f, 0, 0.0088f); SwRivets(g, rich, "-30,45 30,45", 0.0108f, 0.0036f);
            SwWire(g, silk, wire, -0.050f, 0.030f, 0.0112f, 11); SwTurned(g, silver, "11,27 13,30 11,33", default, null, 16); SwTurned(g, silver, "10,-49 13,-52 ~10,-55 ~17,-64 ~15,-74 8,-78", default, null, 24, 1, a => 1 + 0.09f * Math.Abs(Cs(a * 4))); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; g.Horn(rich, V(Cs(a) * 0.0105f, -0.076f, Sn(a) * 0.0105f), V(Cs(a) * 0.45f, -1, Sn(a) * 0.45f).normalized, Vector3.zero, 0.0130f, 0.0032f, 0, 6); } g.Gem(blue, V(0, -0.082f, 0), 0.0068f, 0.013f, 8);
            SwFit(g, -0.049f, 0.027f);
        }

        /// <summary>Consecrated over dead birds. The wings still lift a little when somebody is about to die, and the heart in the hilt beats.</summary>
        [Relic("Ravenheart Sword", 0.65f)]
        private static void SwRavenheart(Forge g)
        {
            int steel = g.Mat(Stuff.Crystal, 0x6A62B0, 0.62f, 0.02f), edge = SwGround(g, 0x7E78D0, 1), low = g.Mat(Stuff.Steel, 0x2C2A40, 1), black = g.Mat(Stuff.Feather, 0x1E1E26, 1.3f, 0, 0.5f), iron = g.Mat(Stuff.Steel, 0x24242C, 1.25f), bone = g.Mat(Stuff.Bone, 0x8E8878, 0.9f), heart = g.Mat(Stuff.Crystal, 0x7A14D0, 0.8f, 0.5f), hide = g.Mat(Stuff.Leather, 0x4A2A18), strap = g.Mat(Stuff.Leather, 0x86502C);
            SwPlate(g, steel, edge, SwBoth("0,592 ~8,560 ~14,500 ~15,300 ~14,200 21,176 13,168 20,140 13,132 19,104 12,96 13,56 0,52"), 0.0060f, 0.0090f, 0.0004f, null, v => 1.10f - 0.8f * v.y); SwLine(g, low, "0,176 0,520", 0.0034f, y => 0.0062f - 0.0055f * y, 0.0008f, false, 90); SwRunes(g, heart, 0.205f, 0.40f, 5, 0.009f, y => 0.0072f - 0.0055f * y);
            foreach (float m in new[] { -1f, 1 }) { g.Wing(black, iron, V(0, 0.044f, m * 0.024f), V(0, 0.034f, m * 0.064f), V(0, -0.040f, m * 0.010f), g.Fine ? 9 : 5, 0.0095f); g.Loft(iron, SwWay(g, 10, V(0, 0.036f, 0), V(0, 0.052f, m * 0.034f), V(0, 0.076f, m * 0.086f)), t => new Vector2(0.0072f, 0.0060f) * (1.06f - 0.85f * t), Statue.Circle8, Vector3.right, false, 170); }
            // the skull of the bird, its beak down the grip, the heart above it
            SwPlate(g, iron, iron, "-14,30 14,30 ~19,42 ~13,56 0,72 ~-13,56 ~-19,42", 0.0115f, 0.0042f, 0.005f); foreach (float m in new[] { -1f, 1 }) { if (g.Fine) { SwTurned(g, bone, "7.2,-9 ~7.4,-3 ~5.4,5 ~2.6,14 0.1,25", V(m * 0.0135f, 0.044f, 0), V(m * 0.12f, -1, 0), 12, 0.75f); foreach (float z in new[] { -1f, 1 }) SwDot(g, iron, V(m * 0.0178f, 0.0455f, z * 0.0036f), 0.0023f); } SwJewel(g, heart, iron, V(m * 0.0105f, 0.0575f, 0), V(m, 0, 0), 0.0056f, 0.7f, 6); }
            SwStrap(g, hide, strap, -0.050f, 0.031f, 0.0110f, 8); for (int i = 0; i < 4; i++) { float a = i * 1.5708f; g.Tube(iron, SwWay(g, 8, V(0, -0.048f, 0), V(Cs(a) * 0.014f, -0.058f, Sn(a) * 0.014f), V(Cs(a) * 0.012f, -0.076f, Sn(a) * 0.012f), V(Cs(a) * 0.002f, -0.084f, Sn(a) * 0.002f)), t => 0.0040f * (1.1f - 0.85f * t), 7); } g.Ball(heart, V(0, -0.066f, 0), 0.0100f);
            SwFit(g, -0.048f, 0.03f);
        }

        /// <summary>Forged where the mountain is still liquid. A dragon gave its blessing, and did not let go: its jaws are shut on the tang.</summary>
        [Relic("Dragonsoul Sword", 0.66f)]
        private static void SwDragonsoul(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xD8B440, 1, 0, 3), edge = g.Mat(Stuff.Gold, 0xF6E07A, 1.2f), low = g.Mat(Stuff.Gold, 0x8E6C14, 0.8f), hide = g.Mat(Stuff.Scale, 0x26241F, 1.4f, 0, 0.16f), horn = g.Mat(Stuff.Bone, 0x4C4436, 0.9f), tooth = g.Mat(Stuff.Bone, 0xE4D8B4), eye = g.Mat(Stuff.Glow, 0xFFB024, 1, 1.4f), ember = g.Mat(Stuff.Glow, 0xFF7418, 1, 0.8f), skin = g.Mat(Stuff.Scale, 0x8A5426, 0.9f, 0, 0.14f);
            SwPlate(g, gold, edge, SwBoth("0,600 ~7,565 ~13,520 21,488 ~15,470 ~16,380 24,350 ~17,330 ~17,240 25,210 ~18,190 ~17,100 0,70"), 0.0062f, 0.0095f, 0.0004f, null, v => 1.12f - 0.85f * v.y); SwLine(g, low, "0,120 0,540", 0.0044f, y => 0.0064f - 0.0052f * y, 0.0007f, false, 90); SwLine(g, ember, "0,130 0,150 3,170 -2,200 2,230 -1,270 1,330 0,420", 0.0011f, y => 0.0072f - 0.0052f * y);
            var c = SwBeast(g, hide, tooth, eye, V(0, 0.030f, 0), new Turn(Vector3.right, Vector3.forward * -1, Vector3.up), 0.092f, 0.42f, 0.95f, 4); foreach (float m in new[] { -1f, 1 }) { g.Horn(horn, V(m * 0.013f, 0.030f, -0.022f), V(m * 0.30f, -0.05f, -1).normalized, V(m * 0.05f, 0.55f, 0), 0.066f, 0.0066f, 40); g.Horn(horn, V(m * 0.018f, 0.026f, -0.010f), V(m * 0.9f, -0.35f, -0.5f).normalized, V(0, 0.3f, 0), 0.026f, 0.0040f, 30); } g.Horn(horn, V(0, 0.022f, 0.022f), V(0, 0.05f, 1), V(0, 0.60f, 0), 0.060f, 0.0070f, 40); if (g.Fine) for (int i = 0; i < 3; i++) g.Horn(horn, V(0, 0.040f - i * 0.013f, -0.027f + i * 0.0030f), V(0, -0.45f, -1).normalized, Vector3.zero, 0.013f, 0.0036f, 0, 6);
            g.Tube(skin, SwWay(g, 10, V(0, 0.020f, 0), V(0, -0.012f, 0), V(0, -0.046f, 0)), t => 0.0125f - 0.0010f * Sn(t * 3.1f), 14); if (g.Fine) SwWind(g, low, 0.010f, -0.044f, 0.0130f, 6, 0.0016f, 0.0014f); SwTurned(g, low, "12,-43 14.5,-46 12,-49", default, null, 14); for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.4f; g.Tube(horn, SwWay(g, 8, V(0, -0.048f, 0), V(Cs(a) * 0.016f, -0.058f, Sn(a) * 0.016f), V(Cs(a) * 0.014f, -0.077f, Sn(a) * 0.014f), V(Cs(a) * 0.004f, -0.088f, Sn(a) * 0.004f)), t => 0.0052f * (1.1f - 0.95f * t), 7); } g.Ball(ember, V(0, -0.067f, 0), 0.0098f);
            SwFit(g, -0.046f, -0.004f);
        }

        /// <summary>Older than smiths. The blade never touches the hilt, nor its own halves: what the ancients left between them holds it all.</summary>
        [Relic("Archon Sword", 0.67f)]
        private static void SwArchon(Forge g)
        {
            int red = g.Mat(Stuff.Crystal, 0xB81810, 0.72f, 0.05f), edge = SwGround(g, 0xD84838, 0.9f), black = g.Mat(Stuff.Steel, 0x2A2826, 1.2f), dark = g.Mat(Stuff.Stone, 0x34302E, 1.1f), gold = g.Mat(Stuff.Gold, 0xB07A34), power = g.Mat(Stuff.Glow, 0xFF4A30, 1, 1.2f), hide = g.Mat(Stuff.Leather, 0x5C3520), cord = g.Mat(Stuff.Leather, 0x9A6034);
            foreach (float m in new[] { -1f, 1 }) { string s = m < 0 ? "" : null; string F(string o) { if (s == null) return o; var w = o.Split(' '); for (int i = 0; i < w.Length; i++) { bool q = w[i][0] == '~'; var p = (q ? w[i].Substring(1) : w[i]).Split(','); w[i] = (q ? "~" : "") + (p[0][0] == '-' ? p[0].Substring(1) : "-" + p[0]) + "," + p[1]; } return string.Join(" ", w); } SwPlate(g, red, edge, F("5,104 13,92 22,112 ~20,220 ~20,360 23,400 ~17,470 5,540 5,430 8,420 8,300 5,290"), 0.0062f, 0.0055f, 0.0005f, null, v => 1.08f - 0.55f * v.y); SwPlate(g, black, black, F("9,60 ~24,58 ~40,74 ~42,96 34,118 ~32,92 ~24,76 9,76"), 0.0085f, 0.0035f, 0.001f); }
            SwPlate(g, red, edge, "0,618 7,566 5,548 -5,548 -7,566", 0.0050f, 0.0035f, 0.0004f); for (int i = 0; i < 7; i++) { float y = 0.130f + i * 0.062f; SwPlate(g, power, power, FormattableString.Invariant($"0,{y * 1000 - 17} {2.6f},{y * 1000} 0,{y * 1000 + 17} {-2.6f},{y * 1000}"), 0.0026f, 0.0016f); } SwRunes(g, power, 0.150f, 0.39f, 6, 0.0065f, y => 0.0068f - 0.0036f * y, y => 0.0140f, 0.0010f, 2); if (g.Fine) SwRunes(g, power, 0.150f, 0.39f, 6, 0.0065f, y => 0.0068f - 0.0036f * y, y => -0.0140f, 0.0010f, 7);
            // the ring they set round the seam
            g.Ring(black, V(0, 0.060f, 0), Vector3.right, 0.0300f, 0.0052f, 1.3f); g.Ring(gold, V(0, 0.060f, 0), Vector3.right, 0.0240f, 0.0016f, 3.0f); g.Gem(power, V(0, 0.060f, 0), 0.0098f, 0.030f, 6); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; if (Sn(a) > 0.5f || Sn(a) < -0.5f) continue; SwShard(g, dark, V(0, 0.060f + Sn(a) * 0.033f, Cs(a) * 0.033f), V(0, Sn(a), Cs(a)), 0.022f, 0.0050f, 0.0050f, 0.7f, 0.25f); }
            SwCross(g, hide, cord, -0.052f, 0.026f, 0.0112f, 6); SwTurned(g, black, "13,22 15,25 13,29 9,33", default, null, 8, 1, null, true); SwTurned(g, black, "11,-50 14,-54 10,-58", default, null, 8, 1, null, true); g.Ring(black, V(0, -0.074f, 0), Vector3.right, 0.0125f, 0.0036f); g.Gem(power, V(0, -0.074f, 0), 0.0056f, 0.015f, 6);
            SwFit(g, -0.05f, 0.022f);
        }

        /// <summary>Titans of the air tore the sky in two with it. The blade is still parted where the lightning went through.</summary>
        [Relic("Skysplitter Sword", 0.69f)]
        private static void SwSkysplitter(Forge g)
        {
            int blue = g.Mat(Stuff.Crystal, 0x1A40E0, 0.72f, 0.05f), edge = SwGround(g, 0x4A78F8, 1), bolt = g.Mat(Stuff.Glow, 0x8CC8FF, 1.15f, 1.5f), gold = g.Mat(Stuff.Gold, 0xE8C458), deep = g.Mat(Stuff.Gold, 0xA8842A, 0.9f, 0, 2), sky = g.Mat(Stuff.Crystal, 0x0C24E0, 0.8f, 0.35f), hide = g.Mat(Stuff.Leather, 0x202C60), wire = g.Mat(Stuff.Gold, 0xC8A040);
            SwPlate(g, blue, edge, "15,66 ~23,110 ~20,260 ~21,430 27,474 ~24,540 13,622 11,520 3,486 7,440 -1,392 5,330 0,300 -7,350 -3,410 -10,452 -5,500 -13,536 -16,582 ~-24,500 -28,452 ~-20,410 ~-20,260 ~-23,110 -15,66", 0.0064f, 0.0070f, 0.0004f, null, v => 1.10f - 0.7f * v.y, 6); SwLine(g, bolt, "0,82 4,128 -4,168 4,214 -3,256 0,304 5,330 -1,392 7,440 3,486 9,520", 0.0021f, y => y > 0.30f ? 0.0012f : 0.0072f - 0.0042f * y, 0.0012f, true);
            // clouds curl off the guard as the wind did
            foreach (float m in new[] { -1f, 1 }) { g.Loft(gold, SwWay(g, 26, V(0, 0.046f, m * 0.010f), V(0, 0.040f, m * 0.040f), V(0, 0.056f, m * 0.068f), V(0, 0.084f, m * 0.066f), V(0, 0.086f, m * 0.046f), V(0, 0.070f, m * 0.046f), V(0, 0.068f, m * 0.056f)), t => new Vector2(0.0072f, 0.0082f) * (1.1f - 0.75f * t), Statue.Edge6, Vector3.right, true, 178); g.Loft(gold, SwWay(g, 18, V(0, 0.040f, m * 0.020f), V(0, 0.026f, m * 0.048f), V(0, 0.034f, m * 0.074f), V(0, 0.050f, m * 0.082f), V(0, 0.052f, m * 0.072f)), t => new Vector2(0.0056f, 0.0064f) * (1.08f - 0.8f * t), Statue.Edge6, Vector3.right, true, 178); if (g.Fine) g.Loft(deep, SwWay(g, 12, V(0, 0.040f, m * 0.012f), V(0, 0.030f, m * 0.034f), V(0, 0.026f, m * 0.054f), V(0, 0.036f, m * 0.060f)), t => new Vector2(0.0046f, 0.0050f) * (1.08f - 0.8f * t), Statue.Edge6, Vector3.right, true, 178); }
            SwPlate(g, gold, gold, "-17,32 17,32 ~21,50 ~14,64 0,84 ~-14,64 ~-21,50", 0.0125f, 0.0045f, 0.005f); SwJewels(g, sky, deep, 0.0118f, 0.0500f, 0, 0.0108f, 0.75f, 6);
            SwWire(g, hide, wire, -0.054f, 0.032f, 0.0114f, 12); SwTurned(g, gold, "11,-52 14,-55 11,-58", default, null, 16); for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Loft(gold, SwWay(g, 12, V(0, -0.056f, 0), V(Cs(a) * 0.017f, -0.066f, Sn(a) * 0.017f), V(Cs(a + 0.9f) * 0.015f, -0.084f, Sn(a + 0.9f) * 0.015f), V(0, -0.097f, 0)), t => new Vector2(0.0050f, 0.0026f), Statue.Edge6, V(Cs(a), 0, Sn(a)), true, 175); } SwTurned(g, sky, "1,-61 9.5,-68 10.5,-76 6,-86 0.1,-91", default, null, 7, 1, null, true);
            SwFit(g, -0.052f, 0.026f);
        }

        /// <summary>Forged by the gods for whoever stood when all others had fallen: laurels that will not wither, purple that no king may wear.</summary>
        [Relic("Sword of Acclaim", 0.71f)]
        private static void SwAcclaim(Forge g)
        {
            int violet = g.Mat(Stuff.Crystal, 0x4814C8, 0.74f, 0.05f), edge = SwGround(g, 0x7848E0, 1), shine = g.Mat(Stuff.Crystal, 0x5A18E8, 0.8f, 0.35f), gold = g.Mat(Stuff.Gold, 0xF2D468), deep = g.Mat(Stuff.Gold, 0xB8902E, 0.9f, 0, 2), leaf = g.Mat(Stuff.Gold, 0xDCBC4A), hide = g.Mat(Stuff.Leather, 0x5A3418), strap = g.Mat(Stuff.Leather, 0xA06830), ribbon = g.Mat(Stuff.Cloth, 0x5A2AB8); var w = SwAlong("0,20 60,20 90,29 ~200,24 ~560,22 ~700,27 ~860,20 ~950,10 1000,0");
            SwBlade(g, new SwMetal(edge, violet, shine), "step", SwUp(0.062f, 0.636f), w, w, SwAlong("0,7.4 700,5.4 1000,1"), 54); foreach (float m in new[] { -1f, 1 }) SwPlate(g, gold, gold, FormattableString.Invariant($"{m * 3},58 {m * 21},58 {m * 24},92 ~{m * 14},112 ~{m * 9},150 {m * 4},190 {m * 3},120"), 0.0086f, 0.0024f, 0.0006f); SwRunes(g, gold, 0.225f, 0.52f, 6, 0.0085f, y => 0.0082f - 0.0036f * y, null, 0.0013f, 1);
            // two branches of laurel, tied under the blade
            foreach (float m in new[] { -1f, 1 }) { var way = SwWay(g, 22, V(0, 0.034f, m * 0.008f), V(0, 0.032f, m * 0.042f), V(0, 0.052f, m * 0.074f), V(0, 0.088f, m * 0.082f), V(0, 0.116f, m * 0.070f)); g.Tube(gold, way, t => 0.0052f * (1.1f - 0.75f * t), 8); int n = g.Fine ? 8 : 4; for (int i = 0; i < n; i++) { float t = 0.16f + 0.80f * i / (n - 1f); int k = Math.Min(way.Count - 2, (int)(t * (way.Count - 1))); Vector3 p = way[k], d = (way[k + 1] - way[k]).normalized, o = Vector3.Cross(d, Vector3.right) * m; foreach (float s in new[] { -1f, 1 }) SwShard(g, leaf, p, (d * 0.85f + o * s * 0.75f + V(s * 0.12f, 0, 0)).normalized, 0.026f - 0.006f * t, 0.0062f, 0.0021f, 1.57f, 0.42f); if (g.Fine && (i & 1) == 0) SwDot(g, shine, p + V((i & 2) == 0 ? 0.006f : -0.006f, 0, 0), 0.0030f); } }
            SwPlate(g, gold, gold, SwBoth("0,86 8,64 21,58 24,44 15,30 0,27"), 0.0128f, 0.0042f, 0.005f); SwJewels(g, shine, deep, 0.0120f, 0.0465f, 0, 0.0110f, 0.7f, 8);
            SwStrap(g, hide, strap, -0.056f, 0.028f, 0.0116f, 9); SwTurned(g, gold, "11.5,-54 15,-57 ~11,-61 9,-63", default, null, 18); SwTurned(g, violet, "8,-62 ~15,-68 ~16,-76 ~11,-85 6,-88", default, null, 20); for (int i = 0; i < 5; i++) { float a = i * Tau / 5; g.Loft(gold, SwWay(g, 8, V(Cs(a) * 0.009f, -0.062f, Sn(a) * 0.009f), V(Cs(a) * 0.0165f, -0.072f, Sn(a) * 0.0165f), V(Cs(a) * 0.0125f, -0.086f, Sn(a) * 0.0125f), V(0, -0.094f, 0)), t => new Vector2(0.0026f, 0.0022f), Statue.Circle6, V(-Sn(a), 0, Cs(a)), false, 170); } SwDot(g, gold, V(0, -0.096f, 0), 0.0046f);
            if (g.Fine) { SwRag(g, ribbon, V(0.004f, -0.058f, 0.010f), V(0.004f, -0.074f, 0.020f), V(0, 0.004f, 0.013f), 0.006f, 1, false); SwRag(g, ribbon, V(-0.004f, -0.058f, 0.012f), V(-0.004f, -0.052f, 0.036f), V(0, 0.007f, 0.011f), 0.006f, 4, false); }
            SwFit(g, -0.054f, 0.026f);
        }

        /// <summary>The august kings of old laid their crowns in the crucible, one after the other. It shines for whoever would be the next.</summary>
        [Relic("Sword of Splendor", 0.73f)]
        private static void SwSplendor(Forge g)
        {
            int white = SwSteel(g, 0xD6DADF, 0.86f), edge = SwGround(g, 0xF4F8FC, 1.1f), gold = g.Mat(Stuff.Gold, 0xF6D466), deep = g.Mat(Stuff.Gold, 0xC09030, 0.9f, 0, 2), ruby = g.Mat(Stuff.Crystal, 0xC00812, 0.8f, 0.28f), light = g.Mat(Stuff.Glow, 0xFFE8A0, 1, 0.8f), silk = g.Mat(Stuff.Cloth, 0x8A1420), wire = g.Mat(Stuff.Gold, 0xE0B850); var w = SwAlong("0,16 40,16 ~110,25 ~220,20 ~600,21 ~780,24 ~900,16 1000,0");
            SwBlade(g, new SwMetal(edge, white, deep), "twin", SwUp(0.070f, 0.660f), w, w, SwAlong("0,7.4 700,5.4 1000,1"), 54); SwPlate(g, gold, gold, SwBoth("0,330 3,250 ~7,200 ~4,170 11,140 ~8,120 15,92 14,66 0,60"), 0.0090f, 0.0030f, 0.0008f); SwJewels(g, ruby, gold, 0.0086f, 0.112f, 0, 0.0052f, 0.6f, 6); SwJewels(g, ruby, gold, 0.0084f, 0.170f, 0, 0.0038f, 0.6f, 6);
            // the sun rises behind the hand
            for (int i = 0; i < 13; i++) { float a = Mathf.Lerp(-0.30f, 3.4416f, i / 12f); bool big = (i & 1) == 0; if (Math.Abs(a - 1.5708f) < 0.30f) continue; Vector3 d = V(0, Sn(a), Cs(a)), o = V(0, 0.050f, 0) + d * 0.022f; if (big) SwShard(g, gold, o, d, 0.052f, 0.0066f, 0.0042f, 1.57f, 0.22f); else g.Loft(deep, Curve(g.N(12), t => o + d * (0.044f * t) + Vector3.Cross(d, Vector3.right) * (0.0034f * Sn(t * 9.4f))), t => new Vector2(0.0034f, 0.0034f) * (1.06f - t), Statue.Edge6, Vector3.right, true, 175); }
            SwTurned(g, gold, "19,-10 25,-8 ~27,0 25,8 19,10", V(0, 0.050f, 0), Vector3.right, 30); g.Ring(deep, V(0, 0.050f, 0), Vector3.right, 0.0215f, 0.0022f, 6.0f); SwJewels(g, ruby, deep, 0.0104f, 0.050f, 0, 0.0128f, 0.62f, 10); if (g.Fine) for (int i = 0; i < 10; i++) foreach (float m in new[] { -1f, 1 }) { float a = i * Tau / 10; SwDot(g, light, V(m * 0.0108f, 0.050f + Sn(a) * 0.0192f, Cs(a) * 0.0192f), 0.0017f); }
            SwWire(g, silk, wire, -0.058f, 0.026f, 0.0114f, 12); SwTurned(g, gold, "13,-14.5 14.6,-12 13,-9.5", default, null, 16, 0.85f); SwTurned(g, gold, "11.5,-56 14.5,-59 11,-62", default, null, 18); SwTurned(g, silk, "8,-62 ~14,-70 ~11,-81 4,-86", default, null, 16); g.Ring(gold, V(0, -0.066f, 0), Vector3.up, 0.0150f, 0.0026f, 1.6f); for (int i = 0; i < 6; i++) { float a = i * Tau / 6; var d = V(Cs(a), 0, Sn(a)); g.Loft(gold, SwWay(g, 7, V(0, -0.066f, 0) + d * 0.0150f, V(0, -0.078f, 0) + d * 0.0185f, V(0, -0.090f, 0) + d * 0.0150f), t => new Vector2(0.0040f, 0.0018f) * (1.1f - 0.6f * t), Statue.Edge6, Vector3.Cross(d, Vector3.up), true, 175); SwDot(g, (i & 1) == 0 ? ruby : gold, V(0, -0.0925f, 0) + d * 0.0148f, 0.0034f); } g.Ball(gold, V(0, -0.090f, 0), 0.0050f);
            SwFit(g, -0.056f, 0.022f);
        }

        /// <summary>Demons in chains knapped it out of the volcano's black glass for a mortal who ruled the world. They are still under the guard, still bearing it.</summary>
        [Relic("Sword of Majesty", 0.75f)]
        private static void SwMajesty(Forge g)
        {
            int glass = g.Mat(Stuff.Chitin, 0x0E0E18, 1), edge = g.Mat(Stuff.Chitin, 0x2A2A3C, 1), gold = g.Mat(Stuff.Gold, 0xF4CE58), deep = g.Mat(Stuff.Gold, 0xAE8026, 0.9f, 0, 2), fire = g.Mat(Stuff.Glow, 0xFF5A1C, 1, 1), ruby = g.Mat(Stuff.Crystal, 0xD01008, 0.8f, 0.5f), hide = g.Mat(Stuff.Leather, 0x3E2214), strap = g.Mat(Stuff.Leather, 0x8A5026), iron = g.Mat(Stuff.Steel, 0x3A3436, 1.1f), fiend = g.Mat(Stuff.Gold, 0xC8943A, 0.8f);
            // knapped, not ground: every flake is a facet
            var body = SwAlong("0,20 60,21 90,30 ~260,25 ~560,24 ~700,29 ~860,21 1000,2"); SwHewn(g, glass, t => V(0, 0.070f + 0.590f * t, 0), t => new Vector2(body(t), 0.0074f * (1.08f - 0.75f * t)), g.Fine ? 30 : 9, 8, 0.24f, 11, 195, 0.6f, new[] { new Vector2(1, 0), new Vector2(0.62f, 0.62f), new Vector2(0, 1), new Vector2(-0.62f, 0.62f), new Vector2(-1, 0), new Vector2(-0.62f, -0.62f), new Vector2(0, -1), new Vector2(0.62f, -0.62f) }); if (g.Fine) for (int i = 0; i < 9; i++) foreach (float m in new[] { -1f, 1 }) { float y = 0.17f + i * 0.050f; SwShard(g, edge, V(0, y, m * (body((y - 0.07f) / 0.59f) - 0.005f)), V(0, 0.75f, m).normalized, 0.018f, 0.0050f, 0.0024f, 1.57f, 0.3f); }
            SwLine(g, fire, "0,112 2,170 -2,220 2,290 0,350 1,430 0,540", 0.0010f, y => 0.0083f - 0.0072f * (y - 0.07f), 0.0009f, true); SwPlate(g, gold, gold, SwBoth("0,214 4,160 ~10,130 24,112 20,96 23,72 0,66"), 0.0104f, 0.0034f, 0.0010f); SwRunes(g, fire, 0.092f, 0.150f, 3, 0.0070f, y => 0.0108f, null, 0.0012f, 4);
            // the guard: an eagle's wings of gold, borne by two demons
            SwPlate(g, gold, gold, SwBoth("0,74 14,70 ~34,66 ~58,80 ~80,112 88,132 86,104 ~82,88 90,92 ~82,72 ~72,62 82,60 ~66,48 ~40,42 15,40 0,38"), 0.0092f, 0.0040f, 0.0012f, null, v => 1.15f - 5 * Math.Abs(v.x)); if (g.Fine) foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 4; i++) SwLine(g, deep, FormattableString.Invariant($"~{m * (24 + i * 9)},{50 + i * 3} ~{m * (42 + i * 9)},{60 + i * 6} {m * (58 + i * 8)},{76 + i * 13}"), 0.0013f, y => 0.0072f - 0.0010f * i, 0.0010f, false, 100);
            foreach (float m in new[] { -1f, 1 }) { SwBeast(g, fiend, gold, fire, V(0, 0.034f, m * 0.024f), Turn.Yaw(m > 0 ? 0 : 3.1416f) * Turn.Nod(0.35f), 0.046f, 0.35f, 0.72f, 2, 0.0034f); foreach (float x in new[] { -1f, 1 }) g.Horn(gold, V(x * 0.008f, 0.042f, m * 0.022f), V(x * 0.7f, 0.5f, m * 0.1f).normalized, V(0, 0.5f, m * 0.3f), 0.024f, 0.0034f, 24); if (g.Fine) { g.Chain(iron, V(0.002f * m, 0.022f, m * 0.042f), V(0, -0.058f, m * 0.044f), 0.001f, 0.0042f); g.Chain(iron, V(0, -0.058f, m * 0.044f), V(0, -0.066f, m * 0.014f), 0.002f, 0.0042f); } }
            SwPlate(g, gold, gold, "-18,28 18,28 22,46 12,66 0,78 -12,66 -22,46", 0.0136f, 0.0046f, 0.005f); SwJewels(g, ruby, deep, 0.0128f, 0.0480f, 0, 0.0118f, 0.75f, 6);
            SwStrap(g, hide, strap, -0.056f, 0.026f, 0.0118f, 8); SwTurned(g, gold, "12,-54 15,-57 12,-60", default, null, 18); SwTurned(g, gold, "9,-60 16,-66 16,-71 9,-80 5,-82", default, null, 8, 1, null, true); SwHewn(g, glass, t => V(0, -0.080f - 0.022f * t, 0), t => Vector2.one * (0.0095f * (1.05f - 0.8f * t)), 3, 6, 0.15f, 3, 200, 0.4f); SwJewels(g, ruby, -1, 0.0140f, -0.0685f, 0, 0.0056f, 0.7f, 6);
            SwFit(g, -0.054f, 0.018f);
        }
    }
}
