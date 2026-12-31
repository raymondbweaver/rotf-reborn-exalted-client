using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    public static partial class Sculptor
    {
        /// <summary>The Riverborn's four wings on a branch the river smoothed; its water still climbs it.</summary>
        [Relic("The Winged Wand", 0.32f)]
        private static void WnWinged(Forge g)
        {
            int drift = g.Mat(Stuff.Wood, 0x7A4A3E), dark = g.Mat(Stuff.Wood, 0x47282C), pale = g.Mat(Stuff.Feather, 0x74D2CE, 1.05f), mid = g.Mat(Stuff.Feather, 0x3C8CA0), deep = g.Mat(Stuff.Feather, 0x1F5486), water = g.Mat(Stuff.Crystal, 0x58C4E8, 1.1f, 0.5f), pearl = g.Mat(Stuff.Crystal, 0xDFF6F4, 1.1f, 0.7f), skin = g.Mat(Stuff.Scale, 0x2C6A78, 0.9f, 0, 0.5f), silver = g.Mat(Stuff.Steel, 0x5E8088, 0.9f);
            Vector3 Sway(float t) => V(0.0042f * Sn(t * 6.0f) * t, 0, 0.0034f * Sn(t * 8 + 1) * t); WnRod(g, drift, -0.058f, 0.180f, t => 0.0084f - 0.0018f * t + 0.0007f * Sn(t * 34), 5, 0.13f, 2.2f, Sway, 30, 20); WnGrip(g, skin, silver, -0.036f, 0.034f, 0.0086f); WnBands(g, silver, 0.0084f, 0.038f, -0.040f);
            WnLathe(g, silver, V(0, -0.052f, 0), Vector3.down, new[] { -0.004f, 0.0080f, 0, 0.0100f, 0.004f, 0.0086f, 0.006f, 0.0050f }); g.Ball(pearl, V(0, -0.0635f, 0), 0.0072f);
            // the river goes up it and lets go in drops
            for (int i = 0; i < 2; i++) { var w = WnHelix(g, 0.046f, 0.172f, t => 0.0118f + 0.0035f * Sn(t * 9 + i * 2), 2.4f, i * 3.1f); g.Tube(water, w, t => 0.0021f * (0.35f + 0.9f * Sn(t * 3.1f)), 7); if (g.Fine) for (int k = 4; k < w.Count - 2; k += 6) WnBead(g, water, w[k] * 1f + V(w[k].x, 0.004f, w[k].z) * 0.55f, 0.0013f + 0.0009f * (k % 3), 1.35f); }
            // the knot the wings grew from holds a pearl
            var knot = g.Clay(dark, 0.0030f); knot.Lumps.Add(Ball(V(0.002f, 0.188f, 0), V(0.0135f, 0.0170f, 0.0120f), 0, 0.006f)); foreach (float m in new[] { -1f, 1 }) { WnLimb(knot, 0.0075f, 0.0036f, 0.005f, V(0, 0.190f, 0), V(m * 0.018f, 0.203f, 0.001f), V(m * 0.032f, 0.215f, 0.001f)); WnLimb(knot, 0.0068f, 0.0030f, 0.005f, V(0, 0.184f, 0), V(m * 0.016f, 0.178f, 0.001f), V(m * 0.026f, 0.171f, 0.001f)); } knot.Rough = 0.0009f; knot.RoughSize = 240;
            g.Ball(pearl, V(0.002f, 0.190f, -0.0105f), 0.0066f); g.Ring(silver, V(0.002f, 0.190f, -0.0112f), Vector3.back, 0.0076f, 0.0011f);
            foreach (float m in new[] { -1f, 1 })
            {
                var up = V(m * 0.074f, 0.044f, 0.012f); var low = V(m * 0.060f, -0.030f, 0.012f); int n = g.Fine ? 11 : 6; g.Wing(deep, dark, V(m * 0.010f, 0.196f, 0.002f), up, V(m * 0.012f, -0.066f, 0), n, 0.0078f); g.Wing(mid, dark, V(m * 0.010f, 0.197f, -0.0010f), up * 0.97f, V(m * 0.010f, -0.044f, 0), n, 0.0070f); if (g.Fine) g.Wing(pale, dark, V(m * 0.010f, 0.198f, -0.0036f), up * 0.93f, V(m * 0.008f, -0.024f, 0), n, 0.0062f);
                g.Wing(deep, dark, V(m * 0.009f, 0.180f, 0.002f), low, V(m * 0.002f, -0.046f, 0), g.Fine ? 8 : 5, 0.0066f); if (g.Fine) g.Wing(pale, dark, V(m * 0.009f, 0.181f, -0.0016f), low * 0.95f, V(m * 0.006f, -0.022f, 0), 8, 0.0058f);
            }
        }

        /// <summary>The realm giant's arm, no longer than ours now, and on its palm a world nobody has a name for.</summary>
        [Relic("Realm Power", 0.32f)]
        private static void WnRealm(Forge g)
        {
            int rock = g.Mat(Stuff.Stone, 0xA49ED2, 1.05f), dark = g.Mat(Stuff.Stone, 0x514A8E), seam = g.Mat(Stuff.Glow, 0x7A4CFF, 1, 0.9f), world = g.Mat(Stuff.Crystal, 0x4B2FB4, 1, 0.7f), land = g.Mat(Stuff.Stone, 0xE6E0FF, 1.05f), hide = g.Mat(Stuff.Leather, 0x2A2348), cord = g.Mat(Stuff.Leather, 0x5C5494), ring = g.Mat(Stuff.Steel, 0x8E88C0, 0.9f);
            g.Tube(seam, V(0, -0.050f, 0), V(0, 0.168f, 0), 0.0052f, 0.0060f, 8); WnHold(g, hide, cord, ring, 0.0088f);
            // an arm of boulders, light between them
            float y = 0.047f; for (int i = 0; i < 7; i++) { float h = 0.0135f + 0.0035f * (i % 2), r = 0.0082f + 0.0011f * i, a = g.Rnd(0, 6); g.Loft(i % 3 == 1 ? dark : rock, new[] { V(0, y, 0), V(0.0005f, y + h * 0.22f, 0), V(0, y + h * 0.75f, 0.0005f), V(0, y + h, 0) }, t => Vector2.one * r * (t < 0.1f ? 0.72f : t < 0.5f ? 1.04f : t < 0.9f ? 1 : 0.70f), Ring(g.Fine ? 9 : 6, q => 1 + 0.13f * Sn(q * 3 + a) + 0.07f * Cs(q * 5 + a)), Vector3.right, true, 175); y += h + 0.0016f; }
            WnLathe(g, dark, V(0, -0.046f, 0), Vector3.down, new[] { 0, 0.0088f, 0.006f, 0.0125f, 0.014f, 0.0118f, 0.020f, 0.0070f, 0.022f, 0.0030f }, 9, true); g.Gem(seam, V(0, -0.0700f, 0), 0.0050f, 0.013f);
            // the open hand
            var hand = g.Clay(rock, 0.0030f); hand.Rough = 0.0007f; hand.RoughSize = 330; float py = 0.176f; hand.Lumps.Add(Ball(V(0, py, 0), V(0.0200f, 0.0105f, 0.0185f), 0, 0.006f)); hand.Lumps.Add(Cone(V(0, 0.155f, 0), V(0, py - 0.004f, 0), 0.0128f, 0.0160f, 0, 0.007f));
            for (int i = 0; i < 4; i++) { float a = -0.85f + i * 0.57f; var o = V(Sn(a), 0, Cs(a)); float l = i == 1 || i == 2 ? 1.12f : 1; var b0 = V(0, py + 0.004f, 0) + o * 0.0165f; WnLimb(hand, 0.0072f, 0.0056f, 0.003f, b0, V(0, py + 0.020f * l, 0) + o * 0.0310f, V(0, py + 0.040f * l, 0) + o * 0.0335f, V(0, py + 0.056f * l, 0) + o * 0.0245f); } WnLimb(hand, 0.0080f, 0.0060f, 0.004f, V(-0.012f, py, -0.008f), V(-0.027f, py + 0.012f, -0.018f), V(-0.027f, py + 0.030f, -0.022f));
            // the unknown world and its moons
            var c = V(0, 0.214f, 0); g.Ball(world, c, 0.0185f); if (g.Fine) { var crust = g.Clay(land, 0.0024f); for (int i = 0; i < 7; i++) { float a = i * 2.4f, h = 0.7f - i * 0.23f, q = (float)Sure.Sqrt(1 - h * h); crust.Lumps.Add(Ball(c + V(Cs(a) * q, h, Sn(a) * q) * 0.0168f, V(0.0062f, 0.0040f + 0.0008f * (i % 3), 0.0058f), 0, 0.004f)); } }
            var tilt = V(0.35f, 0.90f, -0.28f).normalized; g.Ring(ring, c, tilt, 0.0445f, 0.0009f, 2.4f); var t0 = Turn.Along(tilt, Vector3.forward); foreach (float a in new[] { 4.0f, 0.6f, 2.5f }) g.Gem(a > 3 ? seam : land, c + t0 * V(Cs(a) * 0.0445f, 0, Sn(a) * 0.0445f), 0.0044f, 0.011f, 7);
        }

        /// <summary>Two serpents of starlit glass climb to the galaxy they were born in.</summary>
        [Relic("Celestial Caduceus", 0.32f)]
        private static void WnCelestial(Forge g)
        {
            int night = g.Mat(Stuff.Steel, 0x2A2468, 0.75f), silver = g.Mat(Stuff.Steel, 0x7670B8, 0.9f), snake = g.Mat(Stuff.Crystal, 0x3A2CA8, 0.9f, 0.18f), other = g.Mat(Stuff.Crystal, 0xA83C9C, 0.9f, 0.18f), star = g.Mat(Stuff.Glow, 0xFFF2FF, 1, 1.0f), pink = g.Mat(Stuff.Glow, 0xE58AD0, 0.9f, 0.5f), violet = g.Mat(Stuff.Glow, 0x9262E8, 0.8f, 0.3f), blue = g.Mat(Stuff.Glow, 0x4C62E0, 0.7f, 0.2f), hide = g.Mat(Stuff.Leather, 0x1E1C46), cord = g.Mat(Stuff.Leather, 0x5A52A4);
            WnRod(g, night, -0.052f, 0.180f, t => 0.0080f - 0.0024f * t, 6, 0.10f, 5); WnHold(g, hide, cord, silver, 0.0084f); WnLathe(g, silver, V(0, -0.044f, 0), Vector3.down, new[] { 0, 0.0080f, 0.003f, 0.0106f, 0.010f, 0.0112f, 0.016f, 0.0070f, 0.018f, 0.0040f }, 16); g.Gem(star, V(0, -0.0665f, 0), 0.0042f, 0.0130f, 4);
            for (int i = 0; i < 2; i++) { float m = i * 2 - 1; var way = WnHelix(g, 0.046f, 0.168f, t => 0.0085f + 0.0110f * Sn(t * 3.0f), 1.75f, i * 3.1416f + 3.1416f, 22); var end = way[way.Count - 1]; way.Add(V(m * -0.012f, 0.176f, -0.004f)); way.Add(V(m * -0.0185f, 0.183f, -0.006f)); way.Add(V(m * -0.0205f, 0.190f, -0.006f)); WnSnake(g, i == 0 ? snake : other, star, pink, way, 0.0041f, V(m, 0, 0)); if (g.Fine) for (int k = 5; k < way.Count - 5; k += 3) WnDots(g, star, new[] { way[k] + V(way[k].x, 0, way[k].z).normalized * 0.0040f }, 0.0008f); }
            // the galaxy, seen aslant
            var c = V(0, 0.222f, 0); var axis = V(0.30f, 0.50f, -0.80f).normalized; var t0 = Turn.Along(axis, Vector3.up); Vector3 On(float r, float a, float h) => c + t0 * V(Cs(a) * r, h, Sn(a) * r); WnLathe(g, silver, V(0, 0.178f, 0), Vector3.up, new[] { -0.004f, 0.0062f, 0, 0.0090f, 0.004f, 0.0070f, 0.010f, 0.0030f, 0.030f, 0.0022f });
            g.Loft(star, Curve(8, t => c + axis * (0.0085f * (2 * t - 1))), t => Vector2.one * 0.0115f * Bead(t), Statue.Circle(16), Vector3.right);
            for (int arm = 0; arm < 4; arm++) { float a0 = arm * Tau / 4, big = (arm & 1) == 0 ? 1 : 0.74f; for (int part = 0; part < 3; part++) { float s = part / 3f, e = (part + 1.04f) / 3f; g.Loft(part == 0 ? pink : part == 1 ? violet : blue, Curve(g.N(10), t => { float q = Mathf.Lerp(s, e, t); return On((0.0075f + 0.0445f * q) * big, a0 + 3.9f * (float)Sure.Pow(q, 0.8f), 0); }), t => { float q = Mathf.Lerp(s, e, t); return new Vector2(0.0010f + 0.0012f * (1 - q), 0.0062f * big * (1.04f - 0.92f * q)); }, Statue.Edge6, axis); } }
            if (g.Fine) for (int i = 0; i < 34; i++) { float r = 0.012f + 0.042f * (float)Sure.Sqrt(g.Rnd(0, 1)), a = g.Rnd(0, Tau); WnDots(g, i % 3 == 0 ? pink : star, new[] { On(r, a, g.Rnd(-0.004f, 0.004f)) }, 0.0007f + 0.0009f * (i % 5 == 0 ? 1 : 0)); }
        }

        /// <summary>A crown for a family that is gone, and the rubies it was forged with still burn.</summary>
        [Relic("Radiant Wand of Royalism", 0.32f)]
        private static void WnRoyal(Forge g)
        {
            int gold = g.Mat(Stuff.Gold, 0xF2B03C, 1.05f, 0, 2), old = g.Mat(Stuff.Gold, 0xB4702C, 0.9f), ruby = g.Mat(Stuff.Crystal, 0xA8082E, 0.95f, 0.45f), fire = g.Mat(Stuff.Glow, 0xFFC83A, 1, 0.7f), hot = g.Mat(Stuff.Glow, 0xF86A28, 1, 0.6f), velvet = g.Mat(Stuff.Cloth, 0x8A1840, 0.9f), pearl = g.Mat(Stuff.Bone, 0xF4EBD8, 1.1f), wire = g.Mat(Stuff.Gold, 0xB88434, 0.8f);
            WnRod(g, gold, -0.054f, 0.166f, t => 0.0076f - 0.0010f * t, 8, 0.10f, 0); WnGrip(g, velvet, wire, -0.036f, 0.034f, 0.0086f); WnBands(g, gold, 0.0088f, -0.040f, 0.038f, 0.086f, 0.128f);
            WnLathe(g, old, V(0, -0.044f, 0), Vector3.down, new[] { 0, 0.0082f, 0.004f, 0.0120f, 0.010f, 0.0128f, 0.017f, 0.0090f, 0.020f, 0.0052f }, 8, true); g.Gem(ruby, V(0, -0.0670f, 0), 0.0066f, 0.0140f, 8);
            if (g.Fine) foreach (float y in new[] { 0.062f, 0.107f, 0.147f }) for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + Tau / 8; var o = V(Cs(a), 0, Sn(a)); WnSlab(g, ruby, V(0, y, 0) + o * 0.0074f, o, Vector3.up, WnShape(1, 0, 0, 1.9f, -1, 0, 0, -1.9f), 0.0036f, 0.0018f, 0.6f, 0.0012f); }
            // the crown: a circlet with stones, lilies, four arches and the orb they carry
            float cy = 0.180f, cr = 0.0270f; WnLathe(g, gold, V(0, 0.164f, 0), Vector3.up, new[] { -0.004f, 0.0072f, 0, 0.0110f, 0.004f, 0.0090f, 0.010f, 0.0170f, 0.014f, cr - 0.002f }, 20, false, true); WnLathe(g, velvet, V(0, cy, 0), Vector3.up, new[] { -0.002f, cr - 0.0030f, 0.008f, cr - 0.0030f, 0.010f, cr - 0.008f, 0.0105f, 0.003f }); WnLathe(g, gold, V(0, cy, 0), Vector3.up, new[] { -0.003f, cr - 0.002f, -0.0025f, cr + 0.0018f, 0, cr + 0.0020f, 0.001f, cr + 0.0004f, 0.008f, cr + 0.0004f, 0.009f, cr + 0.0020f, 0.0115f, cr + 0.0018f, 0.0118f, cr - 0.0026f, 0.004f, cr - 0.0026f }, 28);
            var lily = WnTwin(0, 1.25f, 0.24f, 0.85f, 0.34f, 0.45f, 0.20f, 0.10f, 0.52f, 0.22f, 0.86f, 0.20f, 1.0f, -0.12f, 0.80f, -0.36f, 0.62f, -0.10f, 0.26f, -0.26f, 0.44f, -0.85f, 0, -0.85f);
            for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; var o = V(Cs(a), 0, Sn(a)); if ((i & 1) == 0) WnSlab(g, gold, V(0, cy + 0.0205f, 0) + o * (cr + 0.0010f), o + V(0, -0.12f, 0), Vector3.up, lily, 0.0112f, 0.0034f, 0.80f, 0.0008f); else { g.Horn(gold, V(0, cy + 0.0105f, 0) + o * cr, V(0, 1, 0), o * 0.10f, 0.0110f, 0.0030f, 0, 6); g.Ball(pearl, V(0, cy + 0.0230f, 0) + o * (cr + 0.0010f), 0.0030f); } if (g.Fine) g.Gem((i & 1) == 0 ? ruby : pearl, V(0, cy + 0.0045f, 0) + o * (cr + 0.0010f), 0.0030f, 0.0070f, 6); }
            for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.785f + 0.39f; var o = V(Cs(a), 0, Sn(a)); g.Loft(gold, WnWay(g, 12, V(0, cy + 0.010f, 0) + o * cr, V(0, cy + 0.030f, 0) + o * (cr + 0.0040f), V(0, cy + 0.047f, 0) + o * (cr * 0.70f), V(0, cy + 0.050f, 0) + o * 0.003f), t => new Vector2(0.0030f, 0.0013f), Statue.Circle6, V(-o.z, 0, o.x)); }
            g.Ball(gold, V(0, cy + 0.0545f, 0), 0.0058f); g.Gem(ruby, V(0, cy + 0.0660f, 0), 0.0042f, 0.0130f, 4); g.Gem(ruby, V(0, cy + 0.0245f, 0), 0.0135f, 0.0400f, 8); g.Flames(fire, V(0, cy + 0.009f, 0), Vector3.up, 0.026f, g.Fine ? 7 : 3, 0.018f); g.Flames(hot, V(0, cy + 0.009f, 0), Vector3.up, 0.018f, g.Fine ? 6 : 2, 0.021f);
        }

        /// <summary>Somebody wanted every kind of star in one wand. Maybe they got them.</summary>
        [Relic("Wand of the Rising Star", 0.32f)]
        private static void WnRising(Forge g)
        {
            int dusk = g.Mat(Stuff.Wood, 0x4A4690, 0.95f), dark = g.Mat(Stuff.Steel, 0x2C3058), gold = g.Mat(Stuff.Gold, 0xF6B84A, 1.1f, 0, 2), sun = g.Mat(Stuff.Crystal, 0xFFD840, 1.1f, 0.75f), rust = g.Mat(Stuff.Chitin, 0xD8560E, 1.1f), pale = g.Mat(Stuff.Glow, 0xFFF3C0, 1, 0.6f), violet = g.Mat(Stuff.Crystal, 0x3E2EC8, 0.9f, 0.2f), hide = g.Mat(Stuff.Leather, 0x26264C), cord = g.Mat(Stuff.Leather, 0x6E66B8);
            WnRod(g, dusk, -0.054f, 0.170f, t => 0.0080f - 0.0022f * t, 5, 0.14f, 4); WnHold(g, hide, cord, gold, 0.0086f); WnLathe(g, dark, V(0, -0.044f, 0), Vector3.down, new[] { 0, 0.0084f, 0.005f, 0.0112f, 0.012f, 0.0100f, 0.018f, 0.0040f }, 10, true); WnSlab(g, gold, V(0, -0.0665f, 0), Vector3.back, Vector3.up, WnStar(4, 0.30f), 0.0085f, 0.004f, 0.5f, 0.0010f);
            // up a wire, one after another: a cross, a plain one, a snowy one, a comet
            var wire = WnHelix(g, 0.046f, 0.172f, t => 0.0125f + 0.0060f * t, 2.25f, -1.2f, 24); g.Tube(gold, wire, t => 0.0011f, 6); int kind = 0; foreach (float t in g.Fine ? new[] { 0.07f, 0.25f, 0.43f, 0.60f, 0.78f, 0.93f } : new[] { 0.25f, 0.6f, 0.93f }) { var p = wire[(int)(t * (wire.Count - 1))]; var o = V(p.x, 0, p.z).normalized; p += o * 0.0016f; int n = new[] { 4, 5, 6, 4, 8, 5 }[kind]; WnSlab(g, new[] { pale, gold, violet, sun, pale, violet }[kind], p, o, Vector3.up, WnStar(n, n == 4 ? 0.26f : n == 5 ? 0.42f : 0.55f), 0.0058f + 0.0006f * kind, 0.0026f, 0.4f, 0.0012f); kind++; }
            // the dawn: a crescent of dusk, and the great star that has just left it
            var c = V(0, 0.216f, 0); g.Loft(violet, Curve(g.N(26), t => { float a = Mathf.Lerp(-2.95f, -0.19f, t); return c + V(Cs(a) * 0.0500f, Sn(a) * 0.0470f, 0.004f); }), t => new Vector2(0.0040f, 0.0010f + 0.0105f * Sn(t * 3.1416f)), Statue.Edge6, Vector3.back, true); WnLathe(g, gold, V(0, 0.166f, 0), Vector3.up, new[] { -0.006f, 0.0064f, -0.002f, 0.0098f, 0.002f, 0.0070f, 0.010f, 0.0050f });
            WnSlab(g, rust, c + V(0, 0.003f, 0.003f), Vector3.back, Vector3.up, WnStar(5, 0.44f, 0.628f), 0.0400f, 0.0050f, 0.55f, 0.003f); WnSlab(g, gold, c + V(0, 0.003f, 0), Vector3.back, Vector3.up, WnStar(5, 0.40f), 0.0470f, 0.0070f, 0.80f, 0.0010f); WnSlab(g, sun, c + V(0, 0.003f, 0), Vector3.back, Vector3.up, WnStar(5, 0.40f), 0.0330f, 0.0090f, 0.42f, 0.0040f); g.Gem(pale, c + V(0, 0.003f, 0), 0.0100f, 0.0190f, 8);
            if (g.Fine) for (int i = 0; i < 5; i++) { float a = Tau / 4 + i * Tau / 5 + Tau / 10; WnSlab(g, pale, c + V(Cs(a) * 0.041f, Sn(a) * 0.041f + 0.003f, 0), Vector3.back, Vector3.up, WnStar(4, 0.2f), 0.0056f, 0.002f, 0.4f, 0.0008f); }
        }

        /// <summary>Diagon's own spine and ribs, closed about the heart that would not stop.</summary>
        [Relic("Wand of Bone", 0.32f)]
        private static void WnBone(Forge g)
        {
            int bone = g.Mat(Stuff.Bone, 0xDCD2A2, 1.05f), old = g.Mat(Stuff.Bone, 0xA39664, 0.95f), heart = g.Mat(Stuff.Slime, 0xB02430, 0.95f, 0.35f), vein = g.Mat(Stuff.Slime, 0x6E1420, 0.9f, 0.1f), light = g.Mat(Stuff.Glow, 0xFF6A5C, 1, 0.8f), sinew = g.Mat(Stuff.Leather, 0x7C3430, 0.9f), dry = g.Mat(Stuff.Leather, 0xB08A62, 0.9f);
            // the thigh one holds
            var thigh = g.Clay(bone, 0.0030f); thigh.Lumps.Add(Cone(V(0, -0.052f, 0), V(0, 0.040f, 0), 0.0076f, 0.0078f, 0, 0.004f)); foreach (float m in new[] { -1f, 1 }) thigh.Lumps.Add(Ball(V(m * 0.0070f, -0.060f, 0.001f), V(0.0088f, 0.0100f, 0.0098f), 0, 0.005f)); thigh.Lumps.Add(Ball(V(0, 0.044f, 0), V(0.0108f, 0.0060f, 0.0108f), 0, 0.005f)); thigh.Rough = 0.0004f; thigh.RoughSize = 300;
            WnBind(g, sinew, V(0, -0.034f, 0), V(0, 0.034f, 0), 0.0104f, 11, 0.0071f, 0.0011f); g.Wrap(dry, V(0, -0.030f, 0), V(0, 0.030f, 0), 0.0112f, 5, 0.0018f, 0.0010f);
            // a spine
            for (int i = 0; i < 10; i++) { float y = 0.054f + i * 0.0118f, s = 1 - 0.022f * i, sw = 0.0022f * Sn(i * 0.9f); WnLathe(g, i % 3 == 2 ? old : bone, V(sw, y, 0), Vector3.up, new[] { -0.0056f, 0.0050f * s, -0.0048f, 0.0088f * s, -0.0010f, 0.0066f * s, 0.0026f, 0.0070f * s, 0.0044f, 0.0090f * s, 0.0052f, 0.0050f * s }, 12, false, true); foreach (float m in new[] { -1f, 1 }) g.Horn(old, V(sw + m * 0.0050f * s, y, 0.002f), V(m, 0.10f, 0.35f).normalized, V(0, -0.25f, 0), 0.0135f * s, 0.0030f, 0, 6); g.Horn(bone, V(sw, y, 0.005f), V(0, -0.35f, 1).normalized, V(0, -0.3f, 0), 0.0135f * s, 0.0034f, 0, 6); }
            g.Tube(vein, WnHelix(g, 0.048f, 0.176f, t => 0.0096f - 0.001f * t, 2.2f, 0.5f), t => 0.0014f, 6);
            // the ribs reach out, and close again
            var c = V(0, 0.206f, 0); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.2f, hi = (i & 1) == 0 ? 1 : 0.78f; var o = V(Cs(a), 0, Sn(a)); g.Loft((i & 1) == 0 ? bone : old, WnWay(g, 16, V(0, 0.168f, 0) + o * 0.004f, V(0, 0.176f, 0) + o * 0.026f * hi, V(0, 0.202f, 0) + o * 0.044f * hi, V(0, 0.228f, 0) + o * 0.040f * hi, V(0, 0.206f + 0.044f * hi, 0) + o * 0.021f * hi), t => new Vector2(0.0050f, 0.0030f) * (1.12f - 0.98f * t), Statue.Circle(8), V(-o.z, 0, o.x)); }
            g.Ball(bone, V(0, 0.169f, 0), 0.0105f, 0.8f);
            var h = g.Clay(heart, 0.0028f); h.Lumps.Add(Ball(c + V(-0.006f, 0.004f, 0), V(0.0110f, 0.0125f, 0.0105f), 0, 0.007f)); h.Lumps.Add(Ball(c + V(0.007f, 0.005f, 0), V(0.0098f, 0.0112f, 0.0098f), 0, 0.007f)); h.Lumps.Add(Cone(c + V(0, 0.001f, 0), c + V(0.003f, -0.018f, 0), 0.0120f, 0.0040f, 0, 0.007f)); g.Tube(vein, WnWay(g, 8, c + V(-0.004f, 0.012f, 0), c + V(-0.006f, 0.022f, 0), c + V(0.003f, 0.028f, 0), c + V(0.009f, 0.020f, 0)), t => 0.0036f, 8); g.Tube(vein, WnWay(g, 6, c + V(0.007f, 0.012f, 0), c + V(0.010f, 0.024f, 0.002f), c + V(0.008f, 0.032f, 0.002f)), t => 0.0030f * (1.2f - 0.4f * t), 8);
            if (g.Fine) { foreach (float m in new[] { -1f, 0.2f, 1.2f }) g.Tube(vein, WnWay(g, 8, c + V(m * 0.006f, 0.014f, -0.0085f), c + V(m * 0.0085f, 0.002f, -0.0112f), c + V(m * 0.0050f, -0.010f, -0.0095f)), t => 0.0010f * (1.2f - t), 5); g.Drips(heart, new[] { c + V(-0.004f, -0.016f, 0), c + V(0.008f, -0.016f, 0) }, 3, 0.016f, 0.0022f); } g.Gem(light, c + V(0.001f, -0.002f, -0.0105f), 0.0030f, 0.0110f, 5);
        }

        /// <summary>Novus kept it chained: a black summit that burst from within and has not finished falling apart.</summary>
        [Relic("The Apex Bulwark", 0.33f)]
        private static void WnApex(Forge g)
        {
            int black = g.Mat(Stuff.Chitin, 0x131828, 0.8f), edge = g.Mat(Stuff.Chitin, 0x4A0620, 1f), red = g.Mat(Stuff.Crystal, 0xA00020, 0.95f, 0.5f), wine = g.Mat(Stuff.Chitin, 0xA8002A, 1.1f), core = g.Mat(Stuff.Glow, 0xFF2E4E, 1, 0.9f), iron = g.Mat(Stuff.Steel, 0x30333E, 0.6f), hide = g.Mat(Stuff.Leather, 0x181A28), cord = g.Mat(Stuff.Leather, 0x5E1428);
            g.Loft(black, Rise(g.N(16), -0.050f, 0.160f), t => Vector2.one * (0.0084f + 0.0010f * t), Statue.Circle6, Vector3.right, true, 170, 1.0f); WnHold(g, hide, cord, black, 0.0088f); WnLathe(g, black, V(0, -0.043f, 0), Vector3.down, new[] { 0, 0.0090f, 0.004f, 0.0130f, 0.012f, 0.0110f, 0.026f, 0.0006f }, 4, true); g.Gem(core, V(0, -0.052f, -0.0088f), 0.0030f, 0.0080f, 4);
            if (g.Fine) for (int i = 0; i < 3; i++) g.Tube(core, Curve(14, t => { float a = i * 2.1f + t * 2.2f + 0.35f * Sn(t * 23 + i); return V(Cs(a) * 0.0090f, 0.050f + 0.100f * t, Sn(a) * 0.0090f); }), t => 0.0010f * Sn(0.2f + t * 2.8f), 5);
            // the pieces of the summit stand open like a flower of slate
            var c = V(0, 0.206f, 0); g.Loft(black, new[] { V(0, 0.154f, 0), V(0, 0.162f, 0), V(0, 0.172f, 0) }, t => Vector2.one * (t < 0.2f ? 0.0085f : t < 0.7f ? 0.0165f : 0.0120f), Statue.Circle6, Vector3.right, true, 175); g.Gem(core, V(0, 0.196f, 0), 0.0088f, 0.066f, 5);
            for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.5f, l = new[] { 0.086f, 0.066f, 0.076f, 0.058f }[i]; var o = V(Cs(a), 0, Sn(a)); g.Loft(black, new[] { V(0, 0.170f, 0) + o * 0.0100f, V(0, 0.180f, 0) + o * 0.0185f, V(0, 0.196f, 0) + o * 0.0190f, V(0, 0.170f + l, 0) + o * 0.0070f }, t => new Vector2(0.0125f, 0.0050f) * (t < 0.1f ? 0.7f : t < 0.5f ? 1 : t < 0.8f ? 0.86f : 0.02f), WnShape(1, -0.5f, 0.6f, 1, -0.6f, 1, -1, -0.5f, 0, -1), V(-o.z, 0, o.x), true, 185); g.Loft(red, new[] { V(0, 0.178f, 0) + o * 0.0232f, V(0, 0.192f, 0) + o * 0.0250f, V(0, 0.166f + l * 0.72f, 0) + o * 0.0172f }, t => new Vector2(0.0052f, 0.0022f) * (t < 0.7f ? 1 : 0.1f), Statue.Edge4, V(-o.z, 0, o.x), true, 170); }
            // shields that broke, circling
            for (int i = 0; i < 6; i++) { float a = i * Tau / 6 + 0.2f, r = 0.040f + 0.004f * (i % 2), y = 0.190f + 0.0085f * i; var o = V(Cs(a), 0.16f * Sn(i * 2f), Sn(a)).normalized; WnSlab(g, i % 2 == 0 ? wine : edge, V(0, y, 0) + V(Cs(a), 0, Sn(a)) * r, o, V(0.3f * Sn(i * 1.7f), 1, 0.2f), WnTwin(0, 1.0f, 0.62f, 0.80f, 0.78f, 0.1f, 0.40f, -0.75f, 0, -1.2f), 0.0128f + 0.0016f * (i % 3), 0.0034f, 0.74f, 0.0016f); }
            if (g.Fine) { var ch = WnHelix(g, 0.150f, 0.052f, t => 0.0125f + 0.002f * Sn(t * 7), 1.6f, 2.4f, 6); for (int i = 0; i + 1 < ch.Count; i++) g.Chain(iron, ch[i], ch[i + 1], 0, 0.0036f); g.Chain(iron, V(0.013f, 0.160f, 0.004f), V(0.030f, 0.186f, 0.008f), 0.006f, 0.0036f); g.Chain(iron, V(-0.013f, 0.160f, -0.004f), V(-0.032f, 0.196f, -0.008f), 0.006f, 0.0036f); }
        }

        /// <summary>A glass that is not meant to hold what is in it: the stuff arcane beings are made of, splashing over the rim.</summary>
        [Relic("Wand Full of Mana", 0.32f)]
        private static void WnMana(Forge g)
        {
            int glass = g.Mat(Stuff.Crystal, 0xF08A08, 0.95f, 0.30f), mana = g.Mat(Stuff.Glow, 0xFFF05A, 1, 0.5f), foam = g.Mat(Stuff.Glow, 0xFFFBD0, 1, 0.8f), wine = g.Mat(Stuff.Chitin, 0x980A38, 0.95f), deep = g.Mat(Stuff.Chitin, 0x5A0630, 0.9f), amber = g.Mat(Stuff.Gold, 0xF0A83C), hide = g.Mat(Stuff.Leather, 0x4A0A28), cord = g.Mat(Stuff.Leather, 0xB84060);
            // the long neck of the glass runs down to the hand, bubbles in it
            WnLathe(g, glass, V(0, 0.040f, 0), Vector3.up, new[] { 0, 0.0060f, 0.020f, 0.0058f, 0.050f, 0.0062f, 0.090f, 0.0066f, 0.112f, 0.0090f, 0.128f, 0.0190f, 0.146f, 0.0268f, 0.164f, 0.0262f, 0.178f, 0.0180f, 0.186f, 0.0118f, 0.190f, 0.0108f }, 24, false, true);
            WnHold(g, hide, cord, amber, 0.0088f); WnLathe(g, wine, V(0, -0.044f, 0), Vector3.down, new[] { 0, 0.0086f, 0.004f, 0.0124f, 0.009f, 0.0130f, 0.014f, 0.0090f, 0.016f, 0.0060f }, 18, false, true); g.Ball(glass, V(0, -0.0640f, 0), 0.0072f);
            for (int i = 0; i < 2; i++) { g.Loft(i == 0 ? wine : deep, WnHelix(g, 0.044f, 0.156f, t => 0.0082f + 0.0042f * t * t, 2.6f, i * 3.1416f), t => new Vector2(0.0018f, 0.0040f), Statue.Circle6, Vector3.right); }
            for (int i = 0; i < 5; i++) { float a = i * Tau / 5; var o = V(Cs(a), 0, Sn(a)); var o2 = V(Cs(a + 0.8f), 0, Sn(a + 0.8f)); g.Loft(i % 2 == 0 ? wine : deep, WnWay(g, 16, V(0, 0.150f, 0) + o * 0.0110f, V(0, 0.166f, 0) + o * 0.0215f, V(0, 0.188f, 0) + Vector3.Lerp(o, o2, 0.45f) * 0.0310f, V(0, 0.208f, 0) + o2 * 0.0265f, V(0, 0.224f, 0) + o2 * 0.0200f, V(0, 0.233f, 0) + o2 * 0.0265f), t => new Vector2(0.0040f, 0.0017f) * (1.15f - 0.85f * t), Statue.Circle6, V(-o.z, 0, o.x)); }
            WnBands(g, amber, 0.0100f, 0.150f); WnLathe(g, amber, V(0, 0.226f, 0), Vector3.up, new[] { 0, 0.0118f, 0.002f, 0.0140f, 0.005f, 0.0136f, 0.006f, 0.0108f }, 22);
            // over the rim
            WnLathe(g, mana, V(0, 0.230f, 0), Vector3.up, new[] { 0, 0.0112f, 0.003f, 0.0096f, 0.006f, 0.0030f }, 16, false, true); for (int i = 0; i < 7; i++) { float a = i * Tau / 7 + 0.3f, l = 0.014f + 0.007f * ((i * 3) % 4) / 3; var o = V(Cs(a), 0, Sn(a)); var end = V(0, 0.231f + l, 0) + o * (0.012f + l * 0.72f); g.Tube(mana, WnWay(g, 8, V(0, 0.229f, 0) + o * 0.0085f, V(0, 0.231f + l * 0.7f, 0) + o * 0.0125f, end), t => 0.0036f * (1 - 0.72f * t), 7); WnBead(g, foam, end + V(0, 0.0012f, 0), 0.0021f, 1.25f); if (g.Fine && i % 2 == 0) WnBead(g, mana, end + o * 0.005f + V(0, 0.007f, 0), 0.0015f, 1.4f); }
            if (g.Fine) { for (int i = 0; i < 12; i++) { float a = i * 2.4f, y = 0.176f + 0.0042f * i, r = 0.0262f * (float)Sure.Sqrt(Math.Max(0.1f, 1 - Sure.Pow((y - 0.196f) / 0.036f, 2))); WnBead(g, foam, V(Cs(a) * r, y, Sn(a) * r), 0.0011f + 0.0006f * (i % 3)); } g.Drips(mana, new[] { V(-0.012f, 0.226f, -0.0085f), V(0.012f, 0.226f, -0.0090f) }, 3, 0.022f, 0.0022f); }
        }

        /// <summary>Pulled from the Frozen Queen's floor with the earth still on it; the ice has grown her crown again.</summary>
        [Relic("Wand of the Frozen Queen", 0.33f)]
        private static void WnQueen(Forge g)
        {
            int ice = g.Mat(Stuff.Crystal, 0x0A5ED8, 0.95f, 0.15f), pale = g.Mat(Stuff.Crystal, 0x5CC0F8, 1f, 0.2f), snow = g.Mat(Stuff.Cloth, 0xEAF8FF, 1.1f), earth = g.Mat(Stuff.Stone, 0x7A3E20), dark = g.Mat(Stuff.Stone, 0x4A2014), root = g.Mat(Stuff.Wood, 0x8A5434), eye = g.Mat(Stuff.Glow, 0x2A9CFF, 1, 0.8f), silver = g.Mat(Stuff.Steel, 0x8CB4D0, 0.95f), fur = g.Mat(Stuff.Fur, 0xE4EEF4), cord = g.Mat(Stuff.Leather, 0x3E6C94);
            // an icicle, root end up
            g.Loft(ice, Rise(g.N(14), -0.074f, 0.158f, t => V(0.0016f * Sn(t * 7), 0, 0.0016f * Cs(t * 6))), t => Vector2.one * (t < 0.12f ? 0.0014f + 0.052f * t : 0.0078f + 0.0022f * t + 0.0008f * Sn(t * 41)), Ring(7, a => 1 + 0.10f * Cs(a * 3)), Vector3.right, true, 175, 0.8f); WnGrip(g, fur, cord, -0.034f, 0.032f, 0.0086f); WnBands(g, silver, 0.0086f, 0.036f);
            if (g.Fine) for (int i = 0; i < 8; i++) { float a = i * 2.4f, y = 0.054f + 0.012f * i; g.Crystals(pale, V(Cs(a) * 0.0078f, y, Sn(a) * 0.0078f), V(Cs(a), 0.9f, Sn(a)).normalized, 0.013f, 2, 0.5f); }
            // the clod it was standing in
            var clod = g.Clay(earth, 0.0030f); clod.Rough = 0.0022f; clod.RoughSize = 210; clod.Lumps.Add(Ball(V(0.001f, 0.162f, 0), V(0.0190f, 0.0125f, 0.0175f), 0, 0.006f)); clod.Lumps.Add(Ball(V(-0.010f, 0.153f, 0.004f), V(0.0105f, 0.0090f, 0.0100f), 0, 0.006f)); clod.Lumps.Add(Ball(V(0.011f, 0.155f, -0.004f), V(0.0090f, 0.0105f, 0.0090f), 0, 0.006f)); foreach (int i in new[] { 0, 1, 2, 3, 4 }) { float a = i * 1.3f + 0.4f; g.Gem(i % 2 == 0 ? dark : ice, V(Cs(a) * 0.017f, 0.157f + 0.003f * (i % 3), Sn(a) * 0.017f), 0.0046f, 0.0090f, 5); }
            for (int i = 0; i < (g.Fine ? 7 : 3); i++) { float a = i * 0.95f + 0.2f, l = 0.026f + 0.010f * (i % 3); var o = V(Cs(a), 0, Sn(a)); g.Tube(root, WnWay(g, 10, V(0, 0.152f, 0) + o * 0.012f, V(0, 0.144f, 0) + o * 0.018f, V(0, 0.150f - l, 0) + o * (0.012f + 0.004f * (i % 2)), V(0, 0.145f - l * 1.2f, 0) + o * 0.018f), t => 0.0019f * (1.1f - 0.9f * t), 5); }
            // snow, and the crown
            WnLathe(g, snow, V(0, 0.171f, 0), Vector3.up, new[] { -0.004f, 0.0182f, 0, 0.0196f, 0.0035f, 0.0150f, 0.005f, 0.0040f }, 18, false, true, a => 1 + 0.07f * Sn(a * 3) + 0.05f * Cs(a * 5)); WnLathe(g, silver, V(0, 0.180f, 0), Vector3.up, new[] { -0.002f, 0.0185f, 0, 0.0206f, 0.006f, 0.0214f, 0.008f, 0.0204f, 0.0085f, 0.0180f, 0.002f, 0.0170f }, 26);
            for (int i = 0; i < 9; i++) { float a = -Tau / 4 + (i - 4) * Tau / 9, k = 1 - Math.Abs(i - 4) / 4f; var o = V(Cs(a), 0, Sn(a)); float l = 0.028f + 0.040f * k * k + (i % 2) * 0.004f; g.Loft(i % 2 == 0 ? pale : ice, new[] { V(0, 0.182f, 0) + o * 0.0190f, V(0, 0.182f + l * 0.35f, 0) + o * 0.0215f, V(0, 0.182f + l, 0) + o * (0.0215f + l * 0.16f) }, t => new Vector2(0.0050f, 0.0034f) * (t < 0.2f ? 0.8f : t < 0.8f ? 1 : 0.03f), Statue.Circle6, V(-o.z, 0, o.x), true, 180); if (g.Fine) WnSlab(g, silver, V(0, 0.184f, 0) + o * 0.0214f, o, Vector3.up, WnStar(6, 0.5f), 0.0034f, 0.0020f, 0.6f, 0.0006f); }
            g.Gem(eye, V(0, 0.203f, 0), 0.0105f, 0.0360f, 6); g.Gem(eye, V(0, 0.1845f, -0.0225f), 0.0044f, 0.0100f, 6);
        }
    }
}
