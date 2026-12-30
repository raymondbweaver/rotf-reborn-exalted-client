using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The tiered staves and scepters: two families that grow richer from tier to tier. All staves are a shaft that opens round one long crystal; all scepters are a rod that ends in a charged stone and a spark's point.
    public static partial class Sculptor
    {
        // ---- staves

        private sealed class StStock { public int Wood, Metal, Stone, Core, Cord, Spark; public float Neck; }
        /// <summary>What every tiered staff has: a shaft, a hold, collars, a foot; more of each as they grow. Returns its colours and where its head begins.</summary>
        private static StStock StStaff(Forge g, int tier, float neck, float r, int hold, int foot, Stuff wood, float light, int metal)
        {
            var s = new StStock { Neck = neck }; var shaft = g.Line.Color(0, 0.5f); s.Wood = g.Mat(wood, wood == Stuff.Gold ? Read.Plain(0xBC8A2C) : shaft.Any ? shaft : g.Ink(0, 0x9A6230), light, 0, wood == Stuff.Gold ? 2 : 1); s.Metal = metal; int gem = new[] { 0xD4DCEC, 0xC83A20, 0x7078B8, 0x18B858, 0xF0B400, 0xE82030, 0xA018B8, 0xC00010, 0x1840F0, 0xC8D0D8, 0x7010C8, 0x18A888, 0xDC1420, 0xF08C10, 0x3040E0 }[tier]; s.Stone = g.Mat(Stuff.Crystal, gem, 0.95f, 0.35f + 0.02f * tier); s.Spark = g.Mat(Stuff.Glow, gem, 1.1f, 0.3f);
            s.Core = g.Mat(Stuff.Leather, tier < 5 ? 0x4A3322 : tier < 9 ? 0x2A1E1A : 0x3A2030); s.Cord = g.Mat(Stuff.Leather, tier < 5 ? 0x7A5836 : tier < 9 ? 0x5A4030 : tier < 12 ? 0x6A2A38 : tier == 12 ? 0x7A1A22 : tier == 13 ? 0x7A4A1C : 0x2A3474);
            StHold(g, s.Core, s.Cord, -0.046f, 0.046f, 0.0106f, hold); StFoot(g, metal, -0.262f, r * 0.95f, foot); return s;
        }

        /// <summary>A stick from the hedge, split at the top; the crystal is tied into it with twine.</summary>
        [Relic("Energy Staff", 0.70f)]
        private static void StEnergy(Forge g)
        {
            var s = StStaff(g, 0, 0.300f, 0.0092f, 0, 0, Stuff.Wood, 1, g.Mat(Stuff.Steel, 0x6A6660, 0.8f)); StBranch(g, s.Wood, -0.262f, 0.300f, 0.0088f, 0.0110f, 0.0030f, 1); int twine = g.Mat(Stuff.Cloth, 0xC8B48A);
            for (int i = 0; i < 2; i++) { float m = i * 2 - 1; g.Tube(s.Wood, StWay(g, 6, V(0, 0.285f, 0), V(m * 0.013f, 0.315f, 0), V(m * 0.019f, 0.350f, 0.002f * m), V(m * 0.014f, 0.385f - 0.012f * i, 0)), t => 0.0078f * (1.08f - 0.62f * t), 9); } StShard(g, s.Stone, V(0, 0.372f, 0), V(0.05f, 1, 0), 0.0150f, 0.088f); g.Wrap(twine, V(0, 0.296f, 0), V(0, 0.312f, 0), 0.0135f, 4, 0.0018f, 0.0018f); g.Wrap(twine, V(0, 0.352f, 0), V(0, 0.362f, 0), 0.0215f, 2, 0.0014f, 0.0014f); StFit(g);
        }

        /// <summary>The same stick, dipped in the fire it was made for: black above, a crack that still glows, a red crystal between two charred horns.</summary>
        [Relic("Firebrand Staff", 0.70f)]
        private static void StFirebrand(Forge g)
        {
            var s = StStaff(g, 1, 0.295f, 0.0092f, 0, 0, Stuff.Wood, 0.95f, g.Mat(Stuff.Steel, 0x55504A, 0.8f)); int coal = g.Mat(Stuff.Wood, 0x2A1C16, 0.9f); StBranch(g, s.Wood, -0.262f, 0.205f, 0.0088f, 0.0102f, 0.0028f, 2); StBranch(g, coal, 0.195f, 0.300f, 0.0104f, 0.0118f, 0.0020f, 5); StCollar(g, s.Metal, 0.200f, 0.0106f);
            for (int i = 0; i < 3; i++) { float a = i * Tau / 3 + 0.5f; g.Tube(coal, g.Way(12, t => StRound(a + t * 0.9f, 0.006f + 0.021f * Sn(t * 2.5f), 0.290f + 0.100f * t)), t => 0.0082f * (1.06f - 0.9f * t), 8); } StShard(g, s.Stone, V(0, 0.366f, 0), Vector3.up, 0.0160f, 0.092f);
            if (g.Fine) for (int i = 0; i < 3; i++) { float a = i * 2.1f - 1.9f; g.Tube(s.Spark, g.Way(8, t => StRound(a + 0.25f * Sn(t * 9), 0.0112f, 0.215f + 0.070f * t)), t => 0.0012f * (1.2f - t), 5); } StFit(g);
        }

        /// <summary>A fork bent by speed: both its horns and three splinters trail to one side, as a comet's tail.</summary>
        [Relic("Comet Staff", 0.70f)]
        private static void StComet(Forge g)
        {
            var s = StStaff(g, 2, 0.290f, 0.0092f, 0, 0, Stuff.Wood, 0.92f, g.Mat(Stuff.Steel, 0x8A92A0, 0.9f)); StBranch(g, s.Wood, -0.262f, 0.292f, 0.0088f, 0.0108f, 0.0022f, 3); StCollar(g, s.Metal, 0.180f, 0.0106f); StCollar(g, s.Metal, 0.280f, 0.0116f, 1);
            g.Tube(s.Wood, StWay(g, 6, V(0, 0.285f, 0), V(0.020f, 0.312f, 0), V(0.027f, 0.348f, 0), V(0.006f, 0.392f, 0), V(-0.032f, 0.415f, 0)), t => 0.0082f * (1.05f - 0.85f * t), 9); g.Tube(s.Wood, StWay(g, 6, V(0, 0.285f, 0), V(-0.016f, 0.303f, 0), V(-0.032f, 0.322f, 0), V(-0.056f, 0.330f, 0)), t => 0.0072f * (1.05f - 0.85f * t), 9);
            StShard(g, s.Stone, V(-0.001f, 0.348f, 0), V(0.45f, 1, 0), 0.0165f, 0.078f, 6, 0.6f); StShard(g, s.Stone, V(-0.028f, 0.366f, 0), V(1, 0.10f, 0), 0.0062f, 0.032f); StShard(g, s.Stone, V(-0.050f, 0.380f, 0.004f), V(1, -0.05f, 0), 0.0044f, 0.024f); StShard(g, s.Stone, V(-0.047f, 0.350f, -0.004f), V(1, 0.10f, 0), 0.0036f, 0.020f); StFit(g);
        }

        /// <summary>One of Stheno's snakes, carved and then painted with her venom: it climbs the shaft and holds the crystal in its open jaws.</summary>
        [Relic("Serpentine Staff", 0.70f)]
        private static void StSerpentine(Forge g)
        {
            var s = StStaff(g, 3, 0.290f, 0.0092f, 1, 0, Stuff.Wood, 0.85f, g.Mat(Stuff.Gold, 0x8A6A3A, 0.9f)); int scale = g.Mat(Stuff.Scale, 0x4E8A4A, 0.95f, 0, 0.35f), belly = g.Mat(Stuff.Bone, 0xD8D0A0), eye = g.Mat(Stuff.Glow, 0xFFD23A, 1, 0.8f); StBranch(g, s.Wood, -0.262f, 0.305f, 0.0086f, 0.0088f, 0.0015f, 4); StCollar(g, s.Metal, 0.062f, 0.0100f, 1, 0.8f);
            g.Tube(scale, g.Way(70, t => StRound(0.6f + t * 3.4f * Tau, 0.0138f + 0.002f * t, 0.085f + 0.205f * t)), t => 0.0024f + 0.0058f * Sn(Math.Min(1, t * 1.6f) * 1.57f), 9); var neck = StRound(0.6f + 3.4f * Tau, 0.0158f, 0.290f);
            g.Tube(scale, StWay(g, 6, neck, V(-0.022f, 0.310f, 0.004f), V(-0.020f, 0.332f, 0.002f), V(-0.004f, 0.342f, 0)), t => 0.0082f + 0.0035f * t, 10); var c = g.Clay(scale, 0.0030f); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Cone(V(m * 0.004f, 0.344f, 0), V(m * 0.026f, 0.366f, 0), 0.0125f, 0.0085f, 0, 0.008f)); c.Lumps.Add(Cone(V(m * 0.026f, 0.366f, 0), V(m * 0.024f, 0.397f, 0), 0.0080f, 0.0052f, 0, 0.006f)); if (g.Fine) foreach (float z in new[] { -1f, 1 }) { g.Horn(belly, V(m * 0.021f, 0.392f, z * 0.004f), V(-m, -0.15f, 0).normalized, V(0, -0.5f, 0), 0.013f, 0.0020f, 0, 6); } } foreach (float z in new[] { -1f, 1 }) StDot(g, eye, V(-0.021f, 0.362f, z * 0.0092f), 0.0048f); StShard(g, s.Stone, V(0, 0.388f, 0), Vector3.up, 0.0165f, 0.080f); StFit(g);
        }

        /// <summary>Three bronze claws and a hoop that caught a falling star; its crust has burst and gold light stands in the cracks.</summary>
        [Relic("Meteor Staff", 0.70f)]
        private static void StMeteor(Forge g)
        {
            var s = StStaff(g, 4, 0.290f, 0.0094f, 1, 0, Stuff.Wood, 0.85f, g.Mat(Stuff.Gold, 0xA0703A, 0.95f)); StBranch(g, s.Wood, -0.262f, 0.290f, 0.0088f, 0.0100f, 0.0012f, 6); StCollar(g, s.Metal, 0.062f, 0.0104f, 1); StCollar(g, s.Metal, 0.190f, 0.0100f); StCollar(g, s.Metal, 0.286f, 0.0110f, 2); int crust = g.Mat(Stuff.Stone, 0x5A4632);
            StPetals(g, s.Metal, 3, 0.292f, 0.402f, 0.010f, 0.034f, 0.020f, 0.0065f, 0.0034f, -1.5708f); var at = V(0, 0.360f, 0); StShard(g, s.Stone, at, V(0.1f, 1, 0), 0.0195f, 0.092f, 7, 0.45f); for (int i = 0; i < (g.Fine ? 7 : 4); i++) { float a = i * 2.4f, y = -0.022f + 0.0075f * i; var d = V(Cs(a), 0.15f * Sn(i * 3), Sn(a)).normalized; StSlab(g, crust, at + d * 0.0175f + V(0, y, 0), d, Vector3.up, Ring(6, q => 0.0092f * (1 + 0.22f * Cs(q * 2 + i))), 0.0034f, 0.7f); } g.Ring(s.Metal, at + V(0, 0.002f, 0), V(0.35f, 1, 0.1f).normalized, 0.0375f, 0.0026f, 1.6f); StFit(g);
        }

        /// <summary>Forged by demons for a war on mortals: black iron runs the whole shaft, two barbed horns stand for a guard, the stone between them is red.</summary>
        [Relic("Slayer Staff", 0.70f)]
        private static void StSlayer(Forge g)
        {
            int iron = g.Mat(Stuff.Steel, 0x1C1719, 0.8f), edge = g.Mat(Stuff.Steel, 0x807478, 1.1f); var s = StStaff(g, 5, 0.285f, 0.0094f, 2, 1, Stuff.Wood, 0.70f, iron); StBranch(g, s.Wood, -0.262f, 0.290f, 0.0090f, 0.0104f, 0.0010f, 7); StCollar(g, iron, 0.060f, 0.0106f, 3); StCollar(g, iron, -0.058f, 0.0106f); StCollar(g, iron, 0.280f, 0.0116f, 3);
            for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Loft(iron, g.Way(10, t => StRound(a + t * 1.2f, 0.0108f, 0.080f + 0.185f * t)), t => new Vector2(0.0040f, 0.0016f), Statue.Edge6, V(-Sn(a), 0, Cs(a)), true); } StShard(g, s.Stone, V(0, 0.356f, 0), Vector3.up, 0.0175f, 0.108f, 6, 0.42f);
            foreach (float m in new[] { -1f, 1 }) { StEdge(g, iron, edge, StWay(g, 7, V(m * 0.006f, 0.292f, 0), V(m * 0.034f, 0.312f, 0), V(m * 0.042f, 0.352f, 0), V(m * 0.026f, 0.408f, 0)), t => 0.0110f * Forge.Point(t, 0.6f), 0.0052f); for (int k = 0; k < 2; k++) g.Horn(iron, V(m * (0.040f + 0.002f * k), 0.322f + 0.026f * k, 0), V(m, 0.35f, 0).normalized, V(0, 0.7f, 0), 0.026f - 0.006f * k, 0.0052f, 0, 6); } StFit(g);
        }

        /// <summary>Slender, of felwood: two silver wings for justice, a downward blade between them for vengeance, a violet stone above.</summary>
        [Relic("Avenger Staff", 0.71f)]
        private static void StAvenger(Forge g)
        {
            int silver = g.Mat(Stuff.Steel, 0x86848F, 1), dark = g.Mat(Stuff.Steel, 0x4A4456, 0.9f); var s = StStaff(g, 6, 0.285f, 0.0082f, 2, 1, Stuff.Wood, 0.62f, silver); s.Wood = g.Mat(Stuff.Wood, 0x7A4C5A, 0.75f); g.Loft(s.Wood, StWay(g, 10, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.290f, 0)), t => Vector2.one * (0.0088f - 0.0014f * Sn(t * 3.14f)), Ring(g.Fine ? 18 : 6, a => 1 + 0.10f * Cs(a * 6)), Vector3.right, false, 145, 5); StCollar(g, silver, 0.060f, 0.0100f, 1); StCollar(g, silver, -0.058f, 0.0100f); StCollar(g, silver, 0.170f, 0.0086f); StCollar(g, silver, 0.276f, 0.0096f, 2);
            foreach (float m in new[] { -1f, 1 }) for (int k = 0; k < (g.Fine ? 5 : 3); k++) { float u = k / (g.Fine ? 4f : 2f); var o = V(m * (0.008f + 0.010f * u), 0.300f + 0.018f * u, 0.0016f * (k & 1)); StEdge(g, k % 2 == 0 ? silver : dark, silver, StWay(g, 6, o, o + V(m * (0.034f - 0.012f * u), 0.014f + 0.016f * u, 0), o + V(m * (0.052f - 0.026f * u), 0.048f + 0.040f * u, 0)), t => 0.0066f * (0.5f + 0.8f * Sn(t * 2.2f)) * Forge.Point(t, 0.5f), 0.0020f); }
            StLathe(g, silver, V(0, 0.288f, 0), 14, 0, 0.0100f, 0.004f, 0.0085f, 0.016f, 0.0110f, 0.026f, 0.0120f, 0.031f, 0.0060f, 0.038f, 0.0020f); StShard(g, s.Stone, V(0, 0.378f, 0), Vector3.up, 0.0150f, 0.118f, 6, 0.36f); g.Ring(silver, V(0, 0.352f, 0), Vector3.up, 0.0150f, 0.0026f, 1.4f); StPearls(g, s.Spark, V(0, 0.170f, 0), 0.0114f, 4, 0.0022f); StFit(g);
        }

        /// <summary>Old knurlwood that its own power is tearing apart: the head has burst, its splinters stand in the air with the pieces of the stone.</summary>
        [Relic("Staff of Destruction", 0.70f)]
        private static void StDestruction(Forge g)
        {
            int iron = g.Mat(Stuff.Steel, 0x2A2220, 0.85f); var s = StStaff(g, 7, 0.280f, 0.0100f, 1, 1, Stuff.Wood, 0.62f, iron); StBranch(g, s.Wood, -0.262f, 0.270f, 0.0096f, 0.0112f, 0.0024f, 6, 14); StCollar(g, iron, 0.062f, 0.0108f, 3); StCollar(g, iron, -0.060f, 0.0108f); g.Wrap(iron, V(0, 0.190f, 0), V(0, 0.225f, 0), 0.0135f, 3, 0.0030f, 0.0016f);
            for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.3f, l = i % 2 == 0 ? 0.105f : 0.074f; var d = V(Cs(a), 0, Sn(a)); g.Tube(s.Wood, StWay(g, 5, V(0, 0.256f, 0) + d * 0.004f, V(0, 0.290f, 0) + d * 0.022f, V(0, 0.262f + l * 0.75f, 0) + d * 0.036f, V(0, 0.268f + l, 0) + d * 0.031f), t => 0.0092f * (1.05f - 0.82f * t) * (1 + 0.12f * Sn(t * 23 + i)), 8); }
            StShard(g, s.Stone, V(0.002f, 0.336f, 0), V(0.12f, 1, 0), 0.0175f, 0.086f, 6, 0.45f); StShard(g, s.Stone, V(0.016f, 0.397f, 0), V(0.35f, 1, 0.2f), 0.0092f, 0.040f, 5); StShard(g, s.Stone, V(-0.014f, 0.388f, 0.006f), V(-0.5f, 1, 0), 0.0070f, 0.030f, 5); StShard(g, s.Stone, V(-0.004f, 0.420f, -0.008f), V(-0.1f, 1, -0.3f), 0.0048f, 0.024f, 5);
            if (g.Fine) { for (int i = 0; i < 5; i++) { float a = i * 1.35f; g.Tube(s.Spark, g.Way(9, t => StRound(a + 0.35f * Sn(t * 8 + i), 0.0116f + 0.0014f * t, 0.110f + 0.02f * i + 0.090f * t)), t => 0.0014f * (0.3f + Sn(t * 3)), 5); } for (int i = 0; i < 4; i++) { float a = i * 1.9f + 0.6f; StShard(g, s.Wood, V(Cs(a) * 0.046f, 0.350f + 0.020f * i, Sn(a) * 0.040f), V(Cs(a), 1, 0), 0.0030f, 0.018f, 4); } } StFit(g);
        }

        /// <summary>Runewood on which somebody carved what he saw: three screaming faces round the stone, blue signs all the way down.</summary>
        [Relic("Staff of Horror", 0.70f)]
        private static void StHorror(Forge g)
        {
            int iron = g.Mat(Stuff.Steel, 0x30303A, 0.9f); var s = StStaff(g, 8, 0.270f, 0.0098f, 2, 1, Stuff.Wood, 0.55f, iron); g.Loft(s.Wood, StWay(g, 14, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.150f, 0), V(0, 0.285f, 0)), t => Vector2.one * (0.0096f + 0.0018f * t), Ring(g.Fine ? 12 : 6, a => 1 + 0.08f * Cs(a * 6)), Vector3.right, true, 145); StCollar(g, iron, 0.060f, 0.0106f, 3); StCollar(g, iron, -0.058f, 0.0106f); StCollar(g, iron, 0.262f, 0.0116f, 3); StRunes(g, s.Spark, 0.090f, 0.235f, 0.0118f, 7, 3); StRunes(g, s.Spark, -0.235f, -0.085f, 0.0102f, 6, 2);
            int face = g.Mat(Stuff.Wood, 0xA87848, 0.85f); var c = g.Clay(face, 0.0036f); c.Lumps.Add(Cone(V(0, 0.268f, 0), V(0, 0.300f, 0), 0.012f, 0.017f, 0, 0.012f)); for (int i = 0; i < 3; i++) { float a = i * Tau / 3 - 1.5708f; var q = Turn.Along(Vector3.up, V(Cs(a), 0, Sn(a))); Vector3 P(float x, float y, float z) => V(0, 0.326f, 0) + q * V(x, y, z); c.Lumps.Add(Ball(P(0, 0, 0.013f), V(0.0205f, 0.034f, 0.017f), 0, 0.006f, q)); c.Lumps.Add(Cone(P(0, 0.026f, 0.014f), P(0, 0.064f, 0.022f), 0.0095f, 0.0026f, 0, 0.012f)); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Cone(P(m * 0.004f, 0.012f, 0.030f), P(m * 0.017f, 0.019f, 0.024f), 0.0035f, 0.0040f, 0, 0.004f)); c.Lumps.Add(Cut(Ball(P(m * 0.0088f, 0.007f, 0.029f), V(0.0058f, 0.0050f, 0.009f), 0, 0, q), 0.003f)); StDot(g, s.Spark, P(m * 0.0088f, 0.007f, 0.0225f), 0.0030f); } c.Lumps.Add(Cut(Ball(P(0, -0.016f, 0.030f), V(0.0072f, 0.0125f, 0.012f), 0, 0, q), 0.003f)); }
            StShard(g, s.Stone, V(0, 0.384f, 0), Vector3.up, 0.0165f, 0.092f, 6, 0.40f); StFit(g);
        }

        /// <summary>The first of the golden ones: a spine with ribs, and the white stone lies where the heart was.</summary>
        [Relic("Staff of Necrotic Arcana", 0.71f)]
        private static void StNecrotic(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xBC8A2C, 0.95f, 0, 2), old = g.Mat(Stuff.Gold, 0x8A6A2C, 0.8f); var s = StStaff(g, 9, 0.270f, 0.0090f, 1, 2, Stuff.Gold, 0.95f, gold); g.Tube(old, StWay(g, 14, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.300f, 0)), t => 0.0078f, 10); StLathe(g, gold, V(0, 0.284f, 0), 14, -0.008f, 0.0080f, -0.006f, 0.0125f, 0.002f, 0.0140f, 0.012f, 0.0165f, 0.016f, 0.0150f, 0.018f, 0.0060f); StCollar(g, gold, 0.058f, 0.0106f, 1); StCollar(g, gold, -0.058f, 0.0106f, 1);
            void Bone(float y, float k) { g.Loft(gold, new[] { V(0, y - 0.0080f, 0), V(0, y - 0.0066f, 0), V(0, y - 0.0040f, 0), V(0, y - 0.0018f, 0), V(0, y + 0.0018f, 0), V(0, y + 0.0040f, 0), V(0, y + 0.0066f, 0), V(0, y + 0.0080f, 0) }, t => Vector2.one * k * (t < 0.05f || t > 0.95f ? 0.0076f : t > 0.4f && t < 0.6f ? 0.0086f : 0.0104f), Statue.Circle(g.Fine ? 12 : 6), Vector3.right, false, 170); if (!g.Fine || y < 0) return; StThorn(g, gold, V(0, y, 0.007f), V(0, -0.45f, 1).normalized, 0.0125f * k, 0.0036f); foreach (float m in new[] { -1f, 1 }) StThorn(g, gold, V(m * 0.007f, y, 0.002f), V(m, 0.1f, 0.2f).normalized, 0.0095f * k, 0.0032f); }
            for (int i = 0; i < (g.Fine ? 11 : 6); i++) Bone(0.082f + i * 0.0182f * (g.Fine ? 1 : 1.9f), 1); for (int i = 0; i < (g.Fine ? 10 : 5); i++) Bone(-0.082f - i * 0.0182f * (g.Fine ? 1 : 1.9f), 1.05f); g.Tube(gold, V(0, 0.286f, 0.013f), V(0, 0.392f, 0.018f), 0.0066f, 0.0040f, 8);
            for (int k = 0; k < 4; k++) foreach (float m in new[] { -1f, 1 }) { float y = 0.306f + 0.024f * k, w = new[] { 0.026f, 0.036f, 0.037f, 0.029f }[k]; g.Tube(gold, StWay(g, 5, V(0, y, 0.015f), V(m * w * 0.85f, y + 0.010f, 0.016f), V(m * w, y + 0.002f, -0.006f), V(m * w * 0.40f, y - 0.010f, -0.026f)), t => 0.0040f * (1.1f - 0.6f * t), 7); } StShard(g, s.Stone, V(0, 0.350f, -0.002f), Vector3.up, 0.0185f, 0.112f, 6, 0.42f); StDot(g, gold, V(0, 0.398f, 0.018f), 0.0066f); StFit(g);
        }

        /// <summary>A devil's own: two horns over a lidded eye that keeps what it was told; the pages it wrote are nailed below.</summary>
        [Relic("Staff of Diabolic Secrets", 0.72f)]
        private static void StDiabolic(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xBC8A2C, 0.95f, 0, 2), old = g.Mat(Stuff.Gold, 0x7A5A28, 0.75f); var s = StStaff(g, 10, 0.270f, 0.0092f, 1, 2, Stuff.Gold, 0.95f, gold); g.Loft(s.Wood, StWay(g, 16, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.290f, 0)), t => Vector2.one * 0.0092f, Ring(g.Fine ? 16 : 6, a => 1 + 0.13f * Cs(a * 4)), Vector3.right, false, 160, 14); StCollar(g, gold, 0.060f, 0.0106f, 3); StCollar(g, gold, -0.058f, 0.0106f, 1); StCollar(g, old, 0.165f, 0.0096f, 3); StCollar(g, gold, 0.272f, 0.0106f, 2, 1.2f);
            var at = V(0, 0.338f, 0); StLathe(g, gold, V(0, 0.288f, 0), 14, 0, 0.0120f, 0.003f, 0.0075f, 0.012f, 0.0070f, 0.020f, 0.0110f, 0.028f, 0.0120f, 0.030f, 0.0050f); StSlab(g, old, at, V(0, 0, 1), Vector3.up, Ring(24, a => 0.036f * (0.72f + 0.28f * Math.Abs(Cs(a)))), 0.0050f, 0.88f, 0.004f, false); foreach (float z in new[] { -1f, 1 }) { StShard(g, s.Stone, at + V(0, 0, z * 0.008f), V(0, 1, 0), 0.0135f, 0.040f, 8, 0.5f); foreach (float m in new[] { -1f, 1 }) g.Tube(gold, g.Way(16, t => at + V(0.041f * (t * 2 - 1), m * (0.0215f * Sn(t * 3.14159f)), z * (0.006f + 0.008f * Sn(t * 3.14159f)))), t => 0.0040f * (0.45f + 0.65f * Sn(t * 3.14f)), 7); }
            foreach (float m in new[] { -1f, 1 }) { g.Horn(gold, at + V(m * 0.030f, 0.012f, 0), V(m, 0.35f, 0).normalized, V(-m * 0.75f, 1.05f, 0), 0.068f, 0.0098f, 44); for (int k = 0; k < 3; k++) g.Horn(gold, at + V(m * (0.014f + 0.010f * k), -0.022f + 0.003f * k, 0), V(m * (0.25f + 0.3f * k), -1, 0).normalized, Vector3.zero, 0.020f - 0.003f * k, 0.0036f, 0, 6); } StShard(g, s.Stone, at + V(0, 0.054f, 0), Vector3.up, 0.0092f, 0.052f, 6, 0.4f); StLathe(g, gold, at + V(0, 0.028f, 0), 12, -0.006f, 0.006f, 0, 0.0095f, 0.004f, 0.0098f, 0.005f, 0.005f);
            if (g.Fine) { int page = g.Mat(Stuff.Cloth, 0xD8C8A0, 0.9f); StRag(g, page, V(0.006f, 0.162f, -0.0125f), V(0.12f, -1, -0.10f), 0.052f, 0.0085f, 1, 0.06f); StRag(g, page, V(-0.007f, 0.160f, -0.0115f), V(-0.22f, -1, -0.02f), 0.040f, 0.0070f, 4, 0.08f); StRunes(g, s.Spark, 0.190f, 0.250f, 0.0104f, 3, 3); } StFit(g);
        }

        /// <summary>A scholar's gold: a star of eight rays inside the hoop on which he read the sky, degrees cut into it.</summary>
        [Relic("Staff of Astral Knowledge", 0.73f)]
        private static void StAstral(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xBC8A2C, 1, 0, 2), old = g.Mat(Stuff.Gold, 0x8A6A2C, 0.8f); var s = StStaff(g, 11, 0.270f, 0.0092f, 1, 2, Stuff.Gold, 0.95f, gold); g.Loft(s.Wood, StWay(g, 16, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.285f, 0)), t => Vector2.one * 0.0090f, Statue.Circle8, Vector3.right, true, 160, 3); StCollar(g, gold, 0.060f, 0.0106f, 3); StCollar(g, gold, -0.058f, 0.0106f, 1); StCollar(g, gold, 0.150f, 0.0096f, 1); StCollar(g, gold, 0.264f, 0.0100f, 2, 1.25f);
            var at = V(0, 0.352f, 0); g.Ring(gold, at, Vector3.forward, 0.054f, 0.0030f, 2.0f); g.Ring(old, at, V(0.25f, 1, 0.35f).normalized, 0.0475f, 0.0024f, 1.8f); StSlab(g, gold, at, V(0, 0, 1), Vector3.up, StStar(8, 0.0475f, 0.0165f), 0.0034f, 0.80f, 0.006f); foreach (float z in new[] { -1f, 1 }) StSlab(g, s.Stone, at + V(0, 0, z * 0.0075f), V(0, 0, 1), Vector3.up, StStar(4, 0.030f, 0.0105f), 0.0040f, 0.7f, 0.004f); g.Tube(gold, V(0, 0.276f, 0), V(0, 0.300f, 0), 0.0092f, 0.0060f, 10); StShard(g, s.Stone, at + V(0, 0.072f, 0), Vector3.up, 0.0085f, 0.042f, 6, 0.35f);
            foreach (float m in new[] { -1f, 1 }) { g.Tube(gold, StCurl(g, V(m * 0.023f, 0.286f, 0), 0.0145f, m > 0 ? 2.8f : 0.34f, m * -1.2f), t => 0.0036f * (1.1f - 0.5f * t), 7); StDot(g, s.Stone, at + V(m * 0.054f, 0, 0), 0.0062f); } if (g.Fine) { for (int i = 0; i < 24; i++) { float a = i * Tau / 24; if (i % 12 == 0) continue; g.Tube(old, StFace(at, a, 0.0515f, -0.0062f), StFace(at, a, i % 3 == 0 ? 0.0570f : 0.0550f, -0.0062f), 0.0009f, 0.0009f, 4); } StRunes(g, s.Spark, 0.175f, 0.240f, 0.0096f, 4, 4, 0.005f); } StFit(g);
        }

        /// <summary>White as the first light: a red crystal from before the world turns between two orbits, and small worlds go round on them.</summary>
        [Relic("Staff of the Cosmic Whole", 0.74f)]
        private static void StCosmic(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xBC8A2C, 1, 0, 2), white = g.Mat(Stuff.Bone, 0xE4DED2, 1); var s = StStaff(g, 12, 0.265f, 0.0092f, 1, 2, Stuff.Gold, 0.95f, gold); g.Tube(white, StWay(g, 14, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.270f, 0)), t => 0.0082f, 14); StBraid(g, new[] { gold, gold }, 0.070f, 0.255f, 0.0088f, 0.0022f, 3.2f); StBraid(g, new[] { gold, gold }, -0.250f, -0.070f, 0.0084f, 0.0020f, -3.2f); StCollar(g, gold, 0.062f, 0.0106f, 3); StCollar(g, gold, -0.060f, 0.0106f, 3); StCollar(g, gold, 0.256f, 0.0100f, 2, 1.3f);
            var at = V(0, 0.352f, 0); StPetals(g, white, 4, 0.266f, 0.342f, 0.010f, 0.032f, 0.036f, 0.0095f, 0.0030f, 0.785f, 0, 0.75f); StShard(g, s.Stone, at + V(0, 0.004f, 0), Vector3.up, 0.0215f, 0.122f, 8, 0.44f); var t0 = Turn.Roll(0.42f) * Turn.Nod(0.35f); var t1 = Turn.Roll(-0.62f) * Turn.Nod(-0.30f); g.Ring(gold, at, t0.Y, 0.060f, 0.0024f, 1.5f); g.Ring(gold, at, t1.Y, 0.050f, 0.0022f, 1.5f);
            void World(in Turn t, float r, float a, float size, int slot) { var p = at + t * V(Cs(a) * r, 0, Sn(a) * r); StDot(g, slot, p, size); if (g.Fine && size > 0.006f) g.Ring(gold, p, V(0.4f, 1, 0.1f).normalized, size * 1.55f, 0.0008f, 2.2f); } World(t0, 0.060f, 0.25f, 0.0078f, white); World(t0, 0.060f, 3.5f, 0.0056f, s.Stone); World(t1, 0.050f, 2.9f, 0.0066f, gold); World(t1, 0.050f, 5.9f, 0.0046f, white); if (g.Fine) StPearls(g, s.Stone, V(0, 0.256f, 0), 0.0165f, 6, 0.0024f); StFit(g);
        }

        /// <summary>Two become one: a white and a golden wing rise from two strands that wind up the shaft and hold the sun between them.</summary>
        [Relic("Staff of the Vital Unity", 0.75f)]
        private static void StVital(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xBC8A2C, 1, 0, 2), white = g.Mat(Stuff.Bone, 0xE6E0D4, 1), core = g.Mat(Stuff.Gold, 0x8A6428, 0.8f); var s = StStaff(g, 13, 0.250f, 0.0092f, 1, 2, Stuff.Gold, 0.95f, gold); g.Tube(core, StWay(g, 14, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.262f, 0)), t => 0.0056f, 8); StBraid(g, new[] { gold, white }, 0.066f, 0.262f, 0.0062f, 0.0060f, 2.75f); StBraid(g, new[] { gold, white }, -0.252f, -0.066f, 0.0058f, 0.0056f, -2.5f); StCollar(g, gold, 0.062f, 0.0106f, 3); StCollar(g, gold, -0.060f, 0.0106f, 3);
            var at = V(0, 0.350f, 0); foreach (float m in new[] { -1f, 1 }) { int a = m > 0 ? gold : white, b = m > 0 ? white : gold; g.Tube(a, StWay(g, 7, V(m * 0.006f, 0.258f, 0), V(m * 0.030f, 0.290f, 0), V(m * 0.045f, 0.340f, 0), V(m * 0.036f, 0.392f, 0), V(m * 0.010f, 0.424f, 0)), t => 0.0072f * (1.08f - 0.62f * t), 10); for (int k = 0; k < (g.Fine ? 6 : 3); k++) { float u = (k + 0.4f) / (g.Fine ? 6 : 3); var o = V(m * (0.020f + 0.026f * Sn(0.4f + u * 1.9f)), 0.282f + 0.110f * u, 0.002f * (k & 1) - 0.001f); StEdge(g, k % 3 == 2 ? b : a, a, StWay(g, 5, o, o + V(m * 0.024f, 0.012f, 0), o + V(m * (0.044f - 0.016f * u), 0.040f + 0.012f * u, 0)), t => 0.0070f * (0.5f + 0.8f * Sn(t * 2.3f)) * Forge.Point(t, 0.5f), 0.0020f); } }
            StSlab(g, gold, at + V(0, 0, 0.004f), V(0, 0, 1), Vector3.up, StStar(16, 0.0335f, 0.0225f), 0.0020f, 0.86f); StShard(g, s.Stone, at, Vector3.up, 0.0195f, 0.104f, 8, 0.46f); g.Ring(white, at, Vector3.forward, 0.0225f, 0.0026f, 1.2f); g.Gem(s.Stone, V(0, 0.430f, 0), 0.0080f, 0.028f); StRunes(g, s.Spark, 0.10f, 0.10f, 0.0128f, 1, 1); if (g.Fine) StPearls(g, s.Stone, V(0, 0.062f, 0), 0.0172f, 6, 0.0022f); StFit(g);
        }

        /// <summary>The last of them: a core of blue light in three nested hoops under a crown, blue stones down the shaft and a cross-hilted second heart at its foot.</summary>
        [Relic("Staff of the Fundamental Core", 0.80f)]
        private static void StFundamental(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xBC8A2C, 1, 0, 2), old = g.Mat(Stuff.Gold, 0x8A6828, 0.8f), white = g.Mat(Stuff.Steel, 0xA0A6B4, 1); var s = StStaff(g, 14, 0.250f, 0.0092f, 1, 0, Stuff.Gold, 0.95f, gold); g.Loft(s.Wood, StWay(g, 16, V(0, -0.262f, 0), V(0, 0, 0), V(0, 0.262f, 0)), t => Vector2.one * 0.0090f, Ring(g.Fine ? 20 : 6, a => 1 + 0.10f * Cs(a * 5)), Vector3.right, false, 160, 9); foreach (float y in new[] { 0.062f, -0.060f, 0.158f }) { StCollar(g, gold, y, 0.0106f, 3); StPearls(g, s.Stone, V(0, y, 0), 0.0166f, 5, 0.0026f, 0.3f); } StCollar(g, gold, 0.250f, 0.0104f, 2, 1.5f);
            var at = V(0, 0.350f, 0); g.Ring(gold, at, Vector3.forward, 0.062f, 0.0034f, 1.7f); g.Ring(white, at, V(0.85f, 0.5f, 0.15f).normalized, 0.0525f, 0.0024f, 1.7f); g.Ring(gold, at, V(-0.6f, 0.75f, 0.3f).normalized, 0.0430f, 0.0022f, 1.7f); StShard(g, s.Stone, at, Vector3.up, 0.0235f, 0.092f, 8, 0.5f); StDot(g, s.Spark, at, 0.0085f, 2.4f); g.Tube(gold, V(0, 0.268f, 0), V(0, 0.292f, 0), 0.0105f, 0.0075f, 12);
            for (int k = -2; k <= 2; k++) { float a = 1.5708f - k * 0.40f, l = k == 0 ? 0.050f : 0.036f - 0.006f * Math.Abs(k); StEdge(g, gold, white, new[] { StFace(at, a, 0.062f), StFace(at, a, 0.062f + l * 0.35f), StFace(at, a, 0.062f + l) }, t => t < 0.2f ? 0.0036f : t < 0.7f ? 0.0066f : 0.0005f, 0.0034f); g.Gem(s.Stone, StFace(at, a, 0.062f + l + 0.0065f), 0.0034f, 0.012f); }
            foreach (float m in new[] { -1f, 1 }) { g.Tube(gold, StWay(g, 6, V(m * 0.009f, 0.262f, 0), V(m * 0.036f, 0.268f, 0), V(m * 0.060f, 0.298f, 0), V(m * 0.078f, 0.346f, 0)), t => 0.0056f * (1.1f - 0.75f * t), 8); g.Tube(gold, StCurl(g, V(m * 0.026f, 0.252f, 0), 0.0135f, m > 0 ? 1.9f : 1.24f, m * -1.3f), t => 0.0034f * (1.1f - 0.5f * t), 7); g.Gem(s.Stone, V(m * 0.0705f, 0.352f, 0), 0.0070f, 0.030f); }
            var foot = V(0, -0.292f, 0); g.Gem(s.Stone, foot, 0.0125f, 0.036f, 8); g.Ring(gold, foot, Vector3.forward, 0.0175f, 0.0030f, 1.4f); foreach (float m in new[] { -1f, 1 }) StEdge(g, gold, old, new[] { foot + V(m * 0.018f, 0, 0), foot + V(m * 0.030f, 0.002f, 0), foot + V(m * 0.046f, 0.012f, 0) }, t => 0.0072f * Forge.Point(t, 0.7f), 0.0040f); StEdge(g, gold, old, new[] { foot + V(0, -0.018f, 0), foot + V(0, -0.028f, 0), foot + V(0, -0.052f, 0) }, t => 0.0074f * Forge.Point(t, 0.7f), 0.0042f); if (g.Fine) StRunes(g, s.Spark, 0.185f, 0.225f, 0.0100f, 2, 5, 0.005f); StFit(g);
        }
    }
}
