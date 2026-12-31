using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Throwing stars: flat, y up, about 0.16 across. First the nine tiers, then those of sets, then the lone ones.
    public static partial class Sculptor
    {
        private static Vector3 KtFlat(float a, float r, float y = 0) => V(Sn(a) * r, y, Cs(a) * r);
        /// <summary>The same small thing on both faces of a star; one that flies is seen from above and has its ornament there.</summary>
        private static void KtBoth(Action<float> make) { make(1); if (!ktAloft) make(-1); }
        [ThreadStatic] private static bool ktAloft; // a star is being made for the air
        /// <summary>A cut stone or boss let into a face.</summary>
        private static void KtBoss(Forge g, int slot, Vector3 at, float r, float high, int sides, float m, float top = 0.55f, float turn = 0) => g.Loft(slot, new[] { at, at + V(0, m * high * 0.55f, 0), at + V(0, m * high, 0) }, t => Vector2.one * r * (t < 0.6f ? 1 : top), Statue.Circle(sides), V(Cs(turn), 0, Sn(turn)), true, 185);
        /// <summary>A line drawn on a face, through places given by angle and radius.</summary>
        private static void KtDraw(Forge g, int slot, float y, float thick, int n, Func<float, Vector3> at) => KtBoth(m => g.S.Loft(slot, Curve(g.N(n), t => { var p = at(t); return V(p.x, m * (y + p.y), p.z); }), t => new Vector2(thick, thick * 0.7f), Statue.Edge4, Vector3.up, One(g.Bone), true, 165));

        /// <summary>What was made since from (rings and balls, not cloth or clay) once more on the other face, as if the star had been turned over: a hand that throws shows its owner the lower one.</summary>
        private static void KtOver(Forge g, int from) { if (ktAloft) return; var s = g.S; int end = s.Corners.Count, by = end - from, last = s.Index.Count, first = last; while (first >= 3 && s.Index[first - 1] >= from && s.Index[first - 2] >= from && s.Index[first - 3] >= from) first -= 3; for (int i = from; i < end; i++) { var c = s.Corners[i]; c.At = KtTurned(c.At); c.Normal = KtTurned(c.Normal); s.Corners.Add(c); } for (int i = first; i < last; i++) s.Index.Add(s.Index[i] + by); }
        private static Vector3 KtTurned(Vector3 v) => V(-v.x, -v.y, v.z);

        // ---- the nine tiers: each keeps what the last one learned and adds to it

        /// <summary>Tier 0: cut out of a plate with shears, hammered thin at the ends. One point has been used.</summary>
        [Relic("Basic Star", 0.155f)]
        private static void KtStarBasic(Forge g)
        {
            int iron = KtTint(g, 0x4E4E50), edge = g.Mat(Stuff.Steel, 0x808084, 0.6f, 0, 2), dark = KtTint(g, 0x333336); var p = KtPoints(4, 0.0255f, 0.078f, 2.7f); KtStar(g, iron, edge, a => 0.0095f + 0.0006f * Sn(a * 3), a => p(a) * 0.66f + 0.0010f * Sn(a * 7), a => p(a) + 0.0007f * Sn(a * 13) - (a > 1.45f && a < 1.70f ? 0.0085f : 0), 0.0040f, 96, r => r * 3.2f, dark);
            if (g.Fine) { KtDraw(g, dark, 0.0034f, 0.0010f, 5, t => KtFlat(0.55f + 0.5f * t, 0.0125f + 0.004f * t)); KtDraw(g, dark, 0.0032f, 0.0008f, 5, t => KtFlat(3.6f + 0.3f * t, 0.0120f + 0.005f * t)); for (int i = 0; i < 7; i++) { float a = i * 0.93f, r = 0.0140f + 0.0004f * i; KtBoth(m => g.Loft(dark, new[] { KtFlat(a, r, m * 0.0030f), KtFlat(a, r, m * 0.0042f) }, t => new Vector2(0.0016f, 0.0024f), Statue.Circle8, Vector3.right, false, 90)); } }
        }

        /// <summary>Tier 1: four points like needles, a square cut out of the middle, a ridge along each.</summary>
        [Relic("Four-Point Star", 0.165f)]
        private static void KtStarFour(Forge g)
        {
            int steel = g.Mat(Stuff.Steel, 0x86868A, 0.9f, 0, 3), edge = g.Mat(Stuff.Steel, 0xC8C8CE, 1.1f, 0, 4), dark = KtTint(g, 0x3C3C42); var p = KtPoints(4, 0.0205f, 0.084f, 4.0f, 0.785f); KtStar(g, steel, edge, a => 0.0088f / Math.Max(Math.Abs(Cs(a)), Math.Abs(Sn(a))), a => 0.0200f + (p(a) - 0.0215f) * 0.34f, p, 0.0046f, 128, null, dark);
            for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + Tau / 8; KtBoth(m => KtBoss(g, dark, KtFlat(a, 0.0245f, m * 0.0034f), 0.0030f, 0.0016f, 10, m, 0.7f)); if (g.Fine) KtDraw(g, dark, 0.0040f, 0.0009f, 3, t => KtFlat(a, 0.0285f + 0.0055f * t)); }
        }

        /// <summary>Tier 2: six blades that wind out of the middle like water going down.</summary>
        [Relic("Spiral Shuriken", 0.165f)]
        private static void KtStarSpiral(Forge g)
        {
            int dark = KtTint(g, 0x3A3A40), steel = g.Mat(Stuff.Steel, 0x77777C, 0.9f, 0, 3), edge = g.Mat(Stuff.Steel, 0xC4C6CC, 1.1f, 0, 4), hub = KtTint(g, 0x26262A); int n = 6; for (int i = 0; i < n; i++) { float a = i * Tau / n; KtSickle(g, i % 2 == 0 ? steel : dark, edge, g.Way(20, t => KtFlat(a + 1.75f * t + 0.35f * t * t, 0.0150f + 0.0660f * t, 0.0012f * (i % 2 * 2 - 1) * (1 - t))), t => 0.0098f * (float)Sure.Pow(1.005f - t, 0.62) * (t < 0.15f ? 0.7f + 2 * t : 1), 0.0034f); }
            KtStar(g, hub, steel, a => 0.0078f, a => 0.0165f, a => 0.0205f + 0.0010f * Cs(a * 6), 0.0056f, 60, null, steel); if (g.Fine) for (int i = 0; i < 3; i++) { float a = i * Tau / 3; KtDraw(g, steel, 0.0054f, 0.0010f, 12, t => KtFlat(a + 2.0f * t, 0.0092f + 0.0070f * t)); }
        }

        /// <summary>Tier 3: beautifully made. Silver in two layers, the lower one looks out between the points of the upper; ferns engraved, a moonstone.</summary>
        [Relic("Silver Star", 0.165f)]
        private static void KtStarSilver(Forge g)
        {
            int silver = ktAloft ? KtTint(g, 0x5C6474) : g.Mat(Stuff.Steel, 0xACB0BA, 0.8f, 0, 4), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.3f, 0, 5), old = KtTint(g, 0x5E626E), line = KtTint(g, 0x54565E), moon = g.Mat(Stuff.Slime, 0xC8D4E8, 1.1f, 0.12f); var p = KtPoints(4, 0.0245f, 0.084f, 3.2f); var q = KtPoints(4, 0.024f, 0.060f, 2.8f, 0.785f);
            KtStar(g, old, silver, a => 0.010f, a => 0.022f + (q(a) - 0.024f) * 0.5f, q, 0.0030f, 112, r => r * 4.5f); KtStar(g, silver, edge, a => 0.0105f, a => 0.0225f + (p(a) - 0.0245f) * 0.52f, p, 0.0052f, 144, r => r * 5.0f, old);
            KtBoth(m => { KtRing(g, old, V(0, m * 0.0050f, 0), Vector3.up, 0.0205f, 0.0008f); KtRing(g, silver, V(0, m * 0.0050f, 0), Vector3.up, 0.0118f, 0.0016f); KtBall(g, moon, V(0, m * 0.0026f, 0), 0.0098f, 0.42f); }); if (g.Fine) for (int i = 0; i < 4; i++) { float a = i * Tau / 4; KtDraw(g, line, 0.0044f, 0.0008f, 10, t => KtFlat(a + (0.024f + 0.026f * t) * 5.0f, 0.024f + 0.026f * t)); for (int k = 0; k < 4; k++) foreach (float s in new[] { -1f, 1 }) { float r = 0.026f + 0.0055f * k; KtDraw(g, line, 0.0044f, 0.0006f, 4, t => KtFlat(a + r * 5.0f + s * 0.13f * t * (1 - 0.25f * k), r + 0.0065f * t)); } }
        }

        /// <summary>Tier 4: sacred to the wind. A hoop of jade with four horns; inside, where another star would be solid, three gusts chase each other.</summary>
        [Relic("Wind Circle", 0.165f)]
        private static void KtStarWind(Forge g)
        {
            int jade = KtTint(g, 0x1C9410), pale = g.Mat(Stuff.Crystal, 0x68D820, 1.05f, 0.25f), dark = KtTint(g, 0x0E5408), edge = g.Mat(Stuff.Steel, 0xD8F8C8, 1.15f, 0, 4), gold = g.Mat(Stuff.Gold, 0xC8B050, 0.95f), wind = g.Mat(Stuff.Crystal, 0x98F050, 1.05f, 0.40f);
            KtStar(g, jade, dark, a => 0.0410f, a => 0.0530f, a => 0.0565f, 0.0056f, 72, null, pale); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + Tau / 8; foreach (float s in new[] { -1f, 1 }) KtSickle(g, s > 0 ? jade : dark, edge, g.Way(12, t => KtFlat(a + s * (0.36f * (1 - t) * (1 - t) - 0.02f), 0.0510f + 0.0330f * t, s * 0.0006f)), t => 0.0088f * (float)Sure.Pow(1.004f - t, 0.8), 0.0042f); KtBoth(m => { g.Loft(gold, new[] { KtFlat(a, 0.0475f, m * 0.0040f), KtFlat(a, 0.0475f, m * 0.0068f) }, t => new Vector2(0.0058f, 0.0072f) * (1 - 0.15f * t), Statue.Edge6, KtFlat(a, 1), true, 180); KtBall(g, pale, KtFlat(a, 0.0475f, m * 0.0062f), 0.0030f, 0.7f); }); }
            for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Loft(wind, g.Way(26, t => KtFlat(a + 3.6f * t, 0.0425f * (1 - 0.86f * t), 0.0030f * Sn(t * 6 + i))), t => new Vector2(0.0013f, 0.0062f * (float)Sure.Pow(1.02f - t, 0.7)), Statue.Edge6, Vector3.up, false, 170); if (g.Fine) g.Loft(pale, g.Way(18, t => KtFlat(a + 0.55f + 2.6f * t, 0.0425f * (1 - 0.70f * t), -0.0015f)), t => new Vector2(0.0009f, 0.0028f * (1.02f - t)), Statue.Edge4, Vector3.up, false, 160); }
            if (g.Fine) for (int i = 0; i < 24; i++) { float a = i * Tau / 24; if (i % 6 == 3) continue; KtDraw(g, dark, 0.0054f, 0.0008f, 5, t => KtFlat(a + 0.16f * t, 0.0435f + 0.0070f * Sn(t * 3.1f))); }
        }

        /// <summary>Tier 5: ice that has never thawed. Four long crystals and four short, grown out of a frozen drop with a snowflake in it.</summary>
        [Relic("Ice Star", 0.17f)]
        private static void KtStarIce(Forge g)
        {
            int ice = g.Mat(Stuff.Crystal, ktAloft ? 0x1C80E0 : 0x58B8F0, 1.05f, 0.18f), pale = g.Mat(Stuff.Crystal, ktAloft ? 0x68C8F0 : 0xB0E4F8, 1.1f, 0.15f), deep = g.Mat(Stuff.Crystal, 0x2464B8, 1.0f, 0.20f), frost = g.Mat(Stuff.Stone, 0xE4F4FC, 1.15f, 0.05f, 3), light = g.Mat(Stuff.Glow, 0xD0F4FF, 0.9f, 0.4f);
            for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + Tau / 8; bool big = i % 2 == 0; float l = big ? 0.086f : 0.050f, w = big ? 0.0135f : 0.0085f; var d = KtFlat(a, 1); g.Loft(big ? ice : pale, new[] { d * 0.006f, d * (l * 0.24f), d * (l * 0.62f), d * (l * 0.82f), d * l }, t => new Vector2(w, w * 0.52f) * (t < 0.1f ? 0.6f : t < 0.3f ? 1 : t < 0.6f ? 0.82f : t < 0.8f ? 0.46f : 0.01f), new[] { new Vector2(1, 0.1f), new Vector2(0.42f, 0.95f), new Vector2(-0.30f, 1.05f), new Vector2(-1, 0.2f), new Vector2(-0.55f, -0.9f), new Vector2(0.50f, -1) }, KtFlat(a + 1.5708f, 1), true, 195); if (big) foreach (float s in new[] { -1f, 1 }) g.Crystals(s > 0 ? pale : deep, d * (l * 0.42f) + KtFlat(a + s * 1.5708f, w * 0.7f), (d * 0.9f + KtFlat(a + s * 1.5708f, 1)).normalized, 0.0230f, g.Fine ? 3 : 1, 0.45f); }
            KtBoth(m => { KtBoss(g, deep, V(0, m * 0.002f, 0), 0.0185f, 0.0082f, 8, m, 0.62f, 0.2f); for (int i = 0; i < 3; i++) { float a = i * Tau / 6; g.Tube(light, KtFlat(a, -0.0102f, m * 0.0104f), KtFlat(a, 0.0102f, m * 0.0104f), 0.0009f, 0.0009f, 5); } }); if (g.Fine) for (int i = 0; i < 16; i++) { float a = g.Rnd(0, Tau), r = g.Rnd(0.0175f, 0.0225f); KtBoth(m => KtBall(g, frost, KtFlat(a, r, m * 0.0052f), g.Rnd(0.0014f, 0.0030f), 0.6f)); }
        }

        /// <summary>Tier 6: older than its name. A black hoop with eight claws outside and a ring of teeth inside; the writing round it is still wet.</summary>
        [Relic("Doom Circle", 0.17f)]
        private static void KtStarDoom(Forge g)
        {
            int black = KtTint(g, 0x100C0E), iron = KtTint(g, 0x2C2226), red = KtTint(g, 0x8C0808), edge = ktAloft ? g.Mat(Stuff.Bone, 0xF0D8C4, 1.15f) : g.Mat(Stuff.Crystal, 0xA80804, 1.0f, 0.12f), rune = g.Mat(Stuff.Glow, 0xFF2410, 1.0f, 0.5f), fang = g.Mat(Stuff.Bone, 0xC8B8A4, 0.95f);
            KtStar(g, black, iron, a => 0.0365f, a => 0.0530f, a => 0.0570f + 0.0012f * (float)Math.Abs(Math.Cos(a * 4)), 0.0066f, 96, null, iron); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + Tau / 16; KtSickle(g, red, edge, g.Way(14, t => KtFlat(a + 0.10f - 0.30f * t * t, 0.0510f + 0.0350f * t)), t => 0.0094f * (float)Sure.Pow(1.004f - t, 0.72), 0.0050f); g.Loft(iron, g.Way(4, t => KtFlat(a + 0.10f, 0.0480f + 0.0130f * t)), t => new Vector2(0.0104f - 0.002f * t, 0.0074f * (1 - 0.2f * t)), Statue.Edge6, KtFlat(a + 1.67f, 1), true, 175); g.Horn(fang, KtFlat(a - 0.39f, 0.0385f), KtFlat(a - 0.39f, -1), KtFlat(a + 1.2f, 0.30f), i % 2 == 0 ? 0.0210f : 0.0150f, 0.0044f, 0, 7); }
            if (g.Fine) for (int i = 0; i < 16; i++) { float a = i * Tau / 16, w = 0.10f; switch (i % 4) { case 0: KtDraw(g, rune, 0.0066f, 0.0011f, 2, t => KtFlat(a - w + 2 * w * t, 0.0415f + 0.0065f * t)); break; case 1: KtDraw(g, rune, 0.0066f, 0.0011f, 2, t => KtFlat(a - w + 2 * w * t, t < 0.4f || t > 0.6f ? 0.0480f : 0.0410f)); break; case 2: KtDraw(g, rune, 0.0066f, 0.0011f, 1, t => KtFlat(a, 0.0405f + 0.0085f * t)); break; default: KtDraw(g, rune, 0.0066f, 0.0011f, 1, t => KtFlat(a - w * 0.7f + 1.4f * w * t, 0.0485f - 0.0065f * t)); break; } } else KtBoth(m => KtRing(g, rune, V(0, m * 0.0066f, 0), Vector3.up, 0.0445f, 0.0014f));
        }

        /// <summary>Tier 7: a dynasty's own. Eight gilded blades turn round a black shield with the family's three leaves; every generation has set a ruby.</summary>
        [Relic("Dynastic Star", 0.17f)]
        private static void KtStarDynasty(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xE8BC40, 1.05f), pale = g.Mat(Stuff.Gold, 0xFFF0A8, 1.2f), old = g.Mat(Stuff.Gold, 0xA87420, 0.85f), black = KtTint(g, 0x1C1A20), edge = g.Mat(Stuff.Steel, 0xFFFBE4, 1.3f, 0, 5), ruby = g.Mat(Stuff.Crystal, 0xC01028, 1.1f, 0.35f);
            for (int i = 0; i < 8; i++) { float a = i * Tau / 8; bool big = i % 2 == 0; KtSickle(g, big ? gold : old, edge, g.Way(16, t => KtFlat(a + 0.95f * t, 0.0270f + (big ? 0.0580f : 0.0450f) * t, big ? 0.0010f : -0.0010f)), t => (big ? 0.0150f : 0.0125f) * (float)Sure.Pow(1.004f - t, 0.70) * (t < 0.2f ? 0.75f + 1.25f * t : 1), 0.0046f); if (g.Fine && big) { KtDraw(g, pale, 0.0050f, 0.0010f, 12, t => KtFlat(a - 0.10f + 0.95f * (0.12f + 0.62f * t), 0.0270f + 0.058f * (0.12f + 0.62f * t))); KtDraw(g, black, 0.0048f, 0.0008f, 10, t => KtFlat(a + 0.10f + 0.95f * (0.12f + 0.42f * t), 0.0270f + 0.058f * (0.12f + 0.42f * t))); } }
            KtStar(g, black, gold, a => 0.0050f, a => 0.0265f, a => 0.0315f + 0.0012f * Cs(a * 16), 0.0072f, 96, null, gold); KtBoth(m => { KtRing(g, pale, V(0, m * 0.0066f, 0), Vector3.up, 0.0262f, 0.0011f); for (int i = 0; i < 3; i++) { float a = i * Tau / 3; g.Loft(gold, g.Way(8, t => KtFlat(a, 0.0055f + 0.0175f * t, m * 0.0070f)), t => new Vector2(0.0088f * Sn(0.12f + 2.95f * (float)Sure.Pow(t, 0.8)), 0.0018f), Statue.Edge6, KtFlat(a + 1.5708f, 1), true, 185); g.Tube(old, KtFlat(a, 0.0060f, m * 0.0088f), KtFlat(a, 0.0205f, m * 0.0086f), 0.0009f, 0.0005f, 5); KtBall(g, pale, KtFlat(a + 1.047f, 0.0160f, m * 0.0068f), 0.0022f); } KtBoss(g, ruby, V(0, m * 0.0060f, 0), 0.0062f, 0.0050f, 8, m); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.16f; KtBoss(g, ruby, KtFlat(a, 0.0345f, m * 0.0044f), 0.0026f, 0.0022f, 6, m); } });
        }

        /// <summary>Tier 8: light and dark in one. The two drops turn in the middle; round the bright one stand the sun's rays, round the dark one the horns of the moon.</summary>
        [Relic("Circle of Unity", 0.175f)]
        private static void KtStarUnity(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xF0A810, 1.05f), pale = g.Mat(Stuff.Gold, 0xFFEC90, 1.2f), white = g.Mat(Stuff.Bone, 0xFFF8EA, 1.15f), night = KtTint(g, 0x1C1626), silver = g.Mat(Stuff.Steel, 0xC8CCE0, 1.05f, 0, 4), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.3f, 0, 5), amber = g.Mat(Stuff.Crystal, 0xE86808, 1.1f, 0.45f), blue = g.Mat(Stuff.Crystal, 0x5060E0, 1.1f, 0.45f), brown = g.Mat(Stuff.Gold, 0x8C5410, 0.85f);
            KtStar(g, gold, gold, a => 0.0340f, a => 0.0470f, a => 0.0500f, 0.0062f, 72, null, brown); for (int i = 0; i < 12; i++) { float a = (i + 0.5f) * Tau / 12; bool sun = i < 6; if (sun) { bool big = i % 2 == 0; KtSickle(g, big ? gold : pale, edge, g.Way(12, t => KtFlat(a + (big ? 0 : 0.10f * Sn(t * 6)), 0.0460f + (big ? 0.0420f : 0.0290f) * t)), t => (big ? 0.0112f : 0.0068f) * (1.004f - t), 0.0046f, true); } else if (i % 2 == 1) KtSickle(g, silver, edge, g.Way(18, t => { float b = a - 0.52f + 0.98f * t; return KtFlat(b, 0.0490f + 0.0390f * Sn(t * 1.5708f) * (0.55f + 0.45f * t)); }), t => 0.0100f * (float)Sure.Pow(Sn(0.10f + 3.02f * t), 0.7), 0.0044f); }
            // the two drops: each a sheet between the rim and the line that divides them, one lies higher
            const float R0 = 0.0345f; float Line(float s) => (s > 0 ? 1 : -1) * (float)Sure.Sqrt(Math.Max(0, 0.25f - (Math.Abs(s) - 0.5f) * (Math.Abs(s) - 0.5f))); float Rim(float s) => (float)Sure.Sqrt(Math.Max(0, 1 - s * s)); KtBoth(m => { g.Sheet(white, 8, 28, (u, v) => { float s = -Cs(v * 3.14159f), x = Mathf.Lerp(Line(s), Rim(s), u); return V(x * R0, m * (0.0040f + 0.0022f * Sn(Math.Min(1, (1 - Math.Abs(2 * u - 1)) * 2) * 1.57f)), s * R0); }); g.Sheet(night, 8, 28, (u, v) => { float s = -Cs(v * 3.14159f), x = Mathf.Lerp(-Rim(s), Line(s), u); return V(x * R0, m * (0.0040f + 0.0010f * Sn(Math.Min(1, (1 - Math.Abs(2 * u - 1)) * 2) * 1.57f)), s * R0); }); KtBoss(g, blue, V(-R0 * 0.02f, m * 0.0045f, R0 * -0.5f), 0.0058f, 0.0040f, 8, m); KtBoss(g, amber, V(R0 * 0.02f, m * 0.0045f, R0 * 0.5f), 0.0058f, 0.0040f, 8, m); g.Tube(gold, g.Way(30, t => { float s = -Cs(t * 3.14159f); return V(Line(s) * R0, m * 0.0052f, s * R0); }), t => 0.0011f, 6); });
            g.Loft(brown, Rise(1, -0.0034f, 0.0034f), t => Vector2.one * R0, Statue.Circle(g.N(36)), Vector3.right, true, 120); if (g.Fine) for (int i = 0; i < 24; i++) { float a = (i + 0.5f) * Tau / 24; KtBoth(m => KtBall(g, i < 12 ? pale : silver, KtFlat(a, 0.0408f, m * 0.0062f), 0.0021f, 0.7f)); }
        }

        // ---- of sets

        /// <summary>Crystalline Kunai, Crystal Kunoichi: monsters of mineral chiselled these to try it. Three splinters of the quartz the katana is of, each tied to its neighbour through a ring of cavern rock.</summary>
        [Relic("2NinjaST1", 0.18f)]
        private static void KtKunai(Forge g)
        {
            int clear = g.Mat(Stuff.Crystal, 0xBCCCF0, 0.98f, 0.05f), ice = g.Mat(Stuff.Crystal, 0x4C90EC, 1.0f, 0.12f), rose = g.Mat(Stuff.Crystal, 0xDC50B0, 1.0f, 0.12f), rock = g.Mat(Stuff.Rock, 0x5C5478, 1.0f, 0, 0.6f), sash = g.Mat(Stuff.Cloth, 0xE884C4, 0.95f), dark = g.Mat(Stuff.Cloth, 0x3E3A5C, 0.95f);
            void One3(float a, float l, float lift, int main, int tip) { var o = V(0, lift, -0.058f); var d = KtFlat(a, 1); var x = KtFlat(a + 1.5708f, 1); var gem = new[] { new Vector2(1, 0.05f), new Vector2(0.38f, 0.95f), new Vector2(-0.28f, 1.05f), new Vector2(-1, -0.05f), new Vector2(-0.42f, -0.95f), new Vector2(0.32f, -1.05f) }; float z = 0.045f; g.Loft(main, new[] { o + d * (z - 0.004f), o + d * (z + l * 0.10f), o + d * (z + l * 0.34f), o + d * (z + l * 0.72f), o + d * (z + l) }, t => new Vector2(0.0150f, 0.0066f) * (t < 0.1f ? 0.35f : t < 0.3f ? 0.92f : t < 0.6f ? 1 : t < 0.8f ? 0.58f : 0.01f), gem, x, true, 195); g.Loft(tip, new[] { o + d * (z + l * 0.55f) - x * 0.003f, o + d * (z + l * 0.70f) - x * 0.0035f, o + d * (z + l * 0.98f) - x * 0.001f }, t => new Vector2(0.0074f, 0.0050f) * (t < 0.1f ? 0.5f : t < 0.6f ? 1 : 0.02f), gem, x, true, 200); foreach (float m in new[] { -1f, 1 }) g.Crystals(ice, o + d * (z + 0.002f) + x * (m * 0.005f), (x * m + d * 0.45f).normalized, 0.0190f, g.Fine ? 3 : 1, 0.45f); g.Tube(rock, new[] { o + d * 0.010f, o + d * 0.026f, o + d * (z + 0.002f) }, t => 0.0048f * (1 + 0.10f * Sn(t * 19)), 7, true); g.Wrap(sash == 0 ? dark : dark, o + d * 0.014f, o + d * 0.038f, 0.0054f, 5, 0.0022f, 0.0013f); }
            One3(0.50f, 0.078f, 0.0030f, clear, ice); One3(-0.50f, 0.078f, -0.0030f, clear, ice); One3(0, 0.100f, 0, clear, rose); var hoop = g.Clay(rock, 0.0030f); for (int i = 0; i < 9; i++) { float a = i * Tau / 9; hoop.Lumps.Add(Box(V(0, 0, -0.058f) + KtFlat(a, 0.0105f), V(0.0046f, 0.0048f + 0.0008f * (i % 3), 0.0044f), 0.0012f, 0, 0.0015f, Turn.Euler(i, a, i * 0.7f))); } g.Crystals(rose, V(0, 0, -0.070f), V(0, 0.15f, -1).normalized, 0.0150f, g.Fine ? 4 : 2, 0.7f); foreach (float m in new[] { -1f, 1 }) KtRibbon(g, sash, 12, t => V(m * (0.008f + 0.024f * t), 0.0040f + 0.003f * Sn(t * 7), -0.064f - 0.018f * t + 0.006f * Sn(t * 5)), V(0.3f * m, 0.35f, 1).normalized, 0.0080f, 0.15f);
        }

        /// <summary>Daybreak Chakram, Raijin Disciple: 'Circle of sunlight / empowers a fragile bloom / and scours the world.' Exactly that: a hoop of dawn, in it a red flower no wind has touched, and the drummer's commas on the rim.</summary>
        [Relic("NinjaST1", 0.17f)]
        private static void KtDaybreak(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xD08010, 0.95f), bright = g.Mat(Stuff.Gold, 0xFFD850, 1.2f), edge = g.Mat(Stuff.Steel, 0xFFF4CC, 1.3f, 0.04f, 5), red = g.Mat(Stuff.Leaf, 0xC01C1C, 1.05f), deep = g.Mat(Stuff.Leaf, 0x74101C, 1.0f), dawn = g.Mat(Stuff.Crystal, 0xF08808, 1.1f, 0.55f), wood = KtTint(g, 0x5C1A1A), pollen = g.Mat(Stuff.Glow, 0xFFE070, 1.0f, 0.4f);
            KtStar(g, gold, edge, a => 0.0500f, a => 0.0640f, a => 0.0745f, 0.0050f, 96, null, wood); for (int i = 0; i < 8; i++) { float a = i * Tau / 8; KtSickle(g, bright, edge, g.Way(12, t => KtFlat(a + 0.34f * t, 0.0680f + 0.0170f * Sn(t * 1.57f))), t => 0.0062f * (1.004f - t), 0.0034f); KtBoth(m => { g.Loft(wood, new[] { KtFlat(a + 0.39f, 0.0572f, m * 0.0036f), KtFlat(a + 0.39f, 0.0572f, m * 0.0060f) }, t => Vector2.one * 0.0066f, Statue.Circle(g.N(16)), Vector3.right, true, 180); for (int k = 0; k < 3; k++) { float p = k * Tau / 3; g.Tube(bright, g.Way(6, t => KtFlat(a + 0.39f, 0.0572f, m * 0.0063f) + KtFlat(p + 1.7f * t, 0.0036f)), t => 0.0014f * (1.05f - t), 5); } }); }
            // the flower hangs on five threads of light
            for (int i = 0; i < 5; i++) { float a = i * Tau / 5 + 0.3f; g.Tube(dawn, g.Way(10, t => KtFlat(a + 0.55f * Sn(t * 1.57f), 0.0270f + 0.0240f * t, 0.0020f * Sn(t * 3.1f))), t => 0.0019f * (0.7f + 0.6f * Math.Abs(2 * t - 1)), 6); } foreach (bool under in ktAloft ? new[] { false } : new[] { false, true }) for (int l = 0; l < 3; l++) { int n = l == 2 ? 5 : 7; float r = 0.0330f - 0.0090f * l; for (int i = 0; i < n; i++) { float a = (i + 0.5f * l) * Tau / n; float up = 0.0040f + 0.0050f * l; g.Sheet(l % 2 == 0 ? red : deep, 5, 7, (u, v) => { float w = (u - 0.5f) * 2, q = 0.0045f + (r - 0.0045f) * v; float half = 0.0128f * (1 - 0.18f * l) * (float)Sure.Pow(Sn(0.10f + 2.55f * v), 0.8); var o = KtFlat(a, q - 0.0024f * w * w * v) + KtFlat(a + 1.5708f, w * half) + V(0, 0.0008f + up * v * v + 0.0030f * w * w * v + 0.0016f * l, 0); return under ? KtTurned(o) : o; }, (u, v) => 0.65f + 0.35f * v); } } int heart = g.S.Corners.Count; KtBall(g, dawn, V(0, 0.0072f, 0), 0.0048f, 0.8f); if (g.Fine) for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = 0.0035f + 0.0006f * i; g.Tube(bright, KtFlat(a, 0.003f, 0.008f), KtFlat(a, r + 0.003f, 0.0155f), 0.0005f, 0.0005f, 4); KtBall(g, pollen, KtFlat(a, r + 0.003f, 0.0158f), 0.0011f); } KtOver(g, heart);
        }

        /// <summary>Ilex Star, Oryxmas: four leaves of holly laid across each other, sharp enough already; whoever enchanted them only had to add silver to the thorns.</summary>
        [Relic("Ilex Star", 0.17f)]
        private static void KtIlex(Forge g)
        {
            int leaf = g.Mat(Stuff.Leaf, 0x4C9818, 1.05f), dark = g.Mat(Stuff.Leaf, 0x2C6410, 1.0f), vein = g.Mat(Stuff.Leaf, 0xA8D858, 1.1f), thorn = g.Mat(Stuff.Steel, 0xF0FAEC, 1.2f, 0, 4), berry = g.Mat(Stuff.Slime, 0xD01818, 1.05f, 0.08f), stem = g.Mat(Stuff.Wood, 0x5C3C1C), snow = g.Mat(Stuff.Cloth, 0xFAFEFF, 1.15f), gold = g.Mat(Stuff.Gold, 0xE0B040);
            for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + Tau / 8; int lobes = 4; float Half(float v) { float q = v * lobes - (float)Math.Floor(v * lobes), body = 0.0190f * (float)Sure.Pow(Sn(0.10f + 2.95f * v), 0.65); return body * (0.62f + 0.38f * (float)Sure.Pow(Math.Abs(2 * q - 1), 1.6)); } float lift = i % 2 == 0 ? 0.0012f : -0.0012f; Vector3 At(float w, float v) => KtFlat(a, 0.0080f + 0.0740f * v) + KtFlat(a + 1.5708f, w * Half(v)) + V(0, lift + 0.0050f * w * w * Sn(v * 3.1f) + 0.0022f * Sn(v * 25) * Math.Abs(w) + 0.004f * v * v, 0);
                foreach (float m in new[] { 1f, -1 }) g.Sheet(m > 0 ? leaf : dark, 8, 34, (u, v) => At(2 * u - 1, v) + V(0, m * 0.0009f, 0), (u, v) => 0.72f + 0.28f * Math.Abs(2 * u - 1)); g.Tube(vein, g.Way(12, t => At(0, t) + V(0, 0.0012f, 0)), t => 0.0015f * (1.08f - t), 6); for (int k = 0; k <= lobes; k++) { float v = Math.Min(0.985f, k / (float)lobes + (k == 0 ? 0.03f : 0)); if (k == lobes) { g.Horn(thorn, At(0, 0.94f), KtFlat(a, 1), V(0, 0.2f, 0), 0.0125f, 0.0026f, 0, 6); break; } if (k == 0) continue; foreach (float w in new[] { -1f, 1 }) { var o = At(w * 0.94f, v); g.Horn(thorn, o, (KtFlat(a + 1.5708f, w) + KtFlat(a, 0.35f) + V(0, 0.35f, 0)).normalized, Vector3.zero, 0.0098f, 0.0022f, 0, 6); if (g.Fine) g.Tube(vein, g.Way(5, t => At(w * 0.88f * t, v - 0.12f * (1 - t)) + V(0, 0.0012f, 0)), t => 0.0009f * (1.1f - 0.7f * t), 5); } } }
            int berries = g.S.Corners.Count; foreach (var (x, z, r) in new[] { (0.0075f, 0.0030f, 0.0082f), (-0.0062f, 0.0066f, 0.0078f), (-0.0010f, -0.0082f, 0.0085f) }) { KtBall(g, berry, V(x, 0.0068f, z), r); KtBall(g, stem, V(x * 1.15f, 0.0068f + r * 0.92f, z * 1.15f), 0.0014f); } KtOver(g, berries); KtRing(g, gold, V(0, 0.0004f, 0), Vector3.up, 0.0135f, 0.0020f); if (g.Fine) for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + Tau / 8 + 0.12f; var o = KtFlat(a, 0.034f + 0.006f * (i % 2), 0.0035f); g.Loft(snow, new[] { o, o + V(0, 0.0018f, 0), o + V(0, 0.0030f, 0) }, t => new Vector2(0.0052f, 0.0076f) * (t > 0.8f ? 0.5f : 1 - 0.1f * t), KtRound(12, q => 1 + 0.16f * Sn(q * 3 + i)), Vector3.right, false, 120); }
        }

        /// <summary>Unshuriken, The Mistake: it could be a great star if it made up its mind. No arm agrees with the next: one hooks left, one right, one is an arrow, one gave up and is a question; half of it is white, the other half is not.</summary>
        [Relic("Unshuriken", 0.17f)]
        private static void KtUnsure(Forge g)
        {
            int white = g.Mat(Stuff.Bone, 0xF8F2E6, 1.15f), orange = g.Mat(Stuff.Leaf, 0xE8680C, 1.05f), brown = KtTint(g, 0x74280A), cream = g.Mat(Stuff.Gold, 0xF8D880, 1.15f), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.25f, 0, 4), chalk = g.Mat(Stuff.Cloth, 0xC8C4BC, 1.0f), red = g.Mat(Stuff.Crystal, 0xD82010, 1.05f, 0.3f);
            // the hub: two half discs that do not quite fit
            foreach (float m in new[] { -1f, 1 }) { var half = new Vector2[14]; for (int i = 0; i < 14; i++) { float a = i * 3.14159f / 13; half[i] = new Vector2(Sn(a) * m, Cs(a)) * 0.0235f + new Vector2(0, m * 0.0028f); } g.Plate(m > 0 ? white : orange, V(0, 0, 0), Vector3.up, Vector3.forward, m > 0 ? half : KtRev(half), 0.0056f, 0.88f); } KtBoth(m => { KtRing(g, brown, V(0, m * 0.0052f, 0), Vector3.up, 0.0088f, 0.0018f); KtBall(g, red, V(0.0022f, m * 0.0050f, 0.0012f), 0.0040f, 0.6f); });
            // hooks left, hooks right
            KtSickle(g, white, edge, g.Way(16, t => KtFlat(0.25f + 1.05f * t * t, 0.0190f + 0.0640f * t)), t => 0.0118f * (float)Sure.Pow(1.004f - t, 0.65), 0.0044f); KtSickle(g, orange, edge, g.Way(16, t => KtFlat(3.35f - 1.05f * t * t, 0.0190f + 0.0640f * t)), t => 0.0118f * (float)Sure.Pow(1.004f - t, 0.65), 0.0044f);
            // the arrow: sure of itself, and pointing back
            g.Loft(brown, g.Way(4, t => V(0.0200f + 0.0400f * t, 0, 0.002f)), t => new Vector2(0.0050f, 0.0036f), Statue.Edge6, Vector3.forward, true, 180); g.Plate(cream, V(0.0670f, 0, 0.002f), Vector3.up, Vector3.right, new[] { new Vector2(0, -0.0150f), new Vector2(0.0170f, 0.0100f), new Vector2(0.0060f, 0.0060f), new Vector2(-0.0060f, 0.0060f), new Vector2(-0.0170f, 0.0100f) }, 0.0040f, 0.72f);
            // the question
            g.Loft(orange, g.Way(26, t => { if (t < 0.20f) return V(-0.0400f - 0.0140f * t / 0.20f, 0, -0.0010f); float a = (t - 0.20f) / 0.80f * 4.4f; return V(-0.0540f - 0.0150f * (1 - Cs(a)), 0, -0.0010f + 0.0150f * Sn(a)); }), t => new Vector2(0.0050f, 0.0042f) * (0.85f + 0.35f * Sn(t * 3.1f)), Statue.Edge6, Vector3.up, true, 180); KtBall(g, orange, V(-0.0310f, 0, -0.0010f), 0.0056f, 0.8f); g.Tube(brown, V(-0.0200f, 0, -0.0010f), V(-0.0410f, 0, -0.0010f), 0.0014f, 0.0014f, 5);
            // two more it began and left as chalk lines; a stump
            if (g.Fine) { for (int i = 0; i < 6; i++) { float t = i / 6f; foreach (float s in new[] { -1f, 1 }) g.Tube(chalk, V(0.012f, 0, -0.018f) + V(0.030f * t + s * 0.0065f * (1 - t), 0, -0.042f * t), V(0.012f, 0, -0.018f) + V(0.030f * (t + 0.09f) + s * 0.0065f * (0.91f - t), 0, -0.042f * (t + 0.09f)), 0.0009f, 0.0009f, 4); } } g.Loft(white, new[] { V(-0.012f, 0, 0.018f), V(-0.020f, 0, 0.030f), V(-0.0235f, 0, 0.0355f) }, t => new Vector2(0.0090f, 0.0044f) * (1 - 0.12f * t), new[] { new Vector2(1, 0), new Vector2(0.4f, 1), new Vector2(-0.4f, 0.8f), new Vector2(-1, 0), new Vector2(-0.4f, -1), new Vector2(0.4f, -0.8f) }, V(0.83f, 0, 0.55f), true, 190); foreach (float q in new[] { 0f, 1 }) g.Loft(brown, new[] { V(-0.0205f - 0.004f * q, 0, 0.0305f + 0.0060f * q), V(-0.0222f - 0.004f * q, 0, 0.0332f + 0.0060f * q) }, t => new Vector2(0.0082f - 0.002f * q, 0.0036f), Statue.Edge6, V(0.75f, 0.1f, 0.65f), true, 170);
        }
        private static Vector2[] KtRev(Vector2[] o) { var r = (Vector2[])o.Clone(); Array.Reverse(r); return r; }
    }
}
