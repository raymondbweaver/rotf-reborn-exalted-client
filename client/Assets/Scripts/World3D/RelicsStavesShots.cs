using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What the special staves throw, first those of the sets. Each is a thing out of the weapon's story, about 1 long. Flat ones (Disc with Spin -1) keep their head toward +y and their upper side toward -z.
    public static partial class Sculptor
    {
        private static void StFly(ShotDesign d, Flight how, float size, float head, float ribbon, float light = 1, float wave = 0, float spin = 0) { d.Bare(); d.How = how; d.Size = size; d.Head = Math.Min(head, 0.12f); d.Ribbon = ribbon; d.Light = light * 0.6f; /* the body is what one should see, not its light */ d.Wave = wave; d.Spin = spin; }
        /// <summary>Tongues of fire that stream back from at: n of them, up to len long, out of a circle as wide as wide.</summary>
        private static void StStream(Forge g, int[] slots, Vector3 at, Vector3 way, float len, int n, float wide, float thick, float wild = 0.10f) { way = way.normalized; var t0 = Turn.Along(way, Math.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right); for (int i = 0; i < n; i++) { float a = i * 2.4f, w = wide * (float)Sure.Sqrt((i + 0.3f) / n), l = len * (1 - 0.45f * i / n); g.Tube(slots[i % slots.Length], g.Way(8, t => at + t0 * V(Cs(a) * w * (1 - 0.3f * t) + wild * l * Sn(t * 5 + i) * t, l * t, Sn(a) * w * (1 - 0.3f * t) + wild * l * Cs(t * 4 + i * 2) * t)), t => thick * (1.03f - t) * (0.65f + 0.75f * Sn(Math.Min(1, t * 1.5f + 0.1f) * 2.6f)), 6); } }

        /// <summary>Out of the crater comes one of the spirits themselves: soft, dripping, arms out, and it wants to burn whoever it can touch.</summary>
        [Shot("2MysticST0")]
        private static void StEruptionShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.14f, 0.7f, 1.4f, 0.8f, -1); d.Trails(Bit.Droplet, 0xFF8A18, 9, 0.08f, 0.7f, 0.4f, 0.3f, 6).Trails(Bit.Smoke, 0x2A2220, 4, 0.18f, 0.8f, 0.2f, 0.8f); d.Hits(Bit.Rock, 0x3A2A28, 6, 0.12f, 0.9f, 2.8f, 3, 9).Hits(Bit.Droplet, 0xFFC13C, 10, 0.10f, 0.8f, 2.4f, 2.6f, 8);
            d.Body = g =>
            {
                g.C = 1.6f;
                int lava = g.Mat(Stuff.Glow, 0xFF9420, 1, 0.9f), hot = g.Mat(Stuff.Glow, 0xFFEA73, 1, 1.3f), crust = g.Mat(Stuff.Stone, 0x4A2E22, 1), dark = g.Mat(Stuff.Stone, 0x1C0C08, 0.5f); var c = g.Clay(lava, 0.040f); c.Lumps.Add(Ball(V(0, 0.12f, 0), V(0.24f, 0.24f, 0.22f), 0)); c.Lumps.Add(Cone(V(0, 0, 0), V(0.04f, -0.42f, 0.12f), 0.20f, 0.05f, 0, 0.10f)); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Cone(V(m * 0.16f, 0.02f, -0.02f), V(m * 0.34f, 0.02f, -0.22f), 0.085f, 0.055f, 0, 0.06f)); c.Lumps.Add(Cone(V(m * 0.34f, 0.02f, -0.22f), V(m * 0.36f, -0.12f, -0.30f), 0.050f, 0.022f, 0, 0.04f)); g.Tube(dark, V(m * 0.035f, 0.125f, -0.215f), V(m * 0.130f, 0.195f, -0.175f), 0.026f, 0.036f, 6); g.Horn(crust, V(m * 0.10f, 0.30f, 0), V(m * 0.5f, 1, 0.1f).normalized, V(-m * 0.3f, 0, 0), 0.20f, 0.045f, 0, 6); }
                g.Ball(dark, V(0, 0.015f, -0.195f), 0.060f, 0.75f); StDot(g, hot, V(0, 0.010f, -0.215f), 0.034f, 0.6f); for (int i = 0; i < 5; i++) { float a = i * 1.257f + 0.7f; StSlab(g, crust, V(Cs(a) * 0.20f, 0.24f - 0.06f * (i % 3), 0.06f + 0.12f * Sn(a)), V(Cs(a), 0.5f, 0.6f), Vector3.up, Ring(6, q => 0.085f * (1 + 0.2f * Sn(q * 2 + i))), 0.022f, 0.7f); } g.Tube(hot, g.Way(8, t => V(0.06f * Sn(t * 6), 0.33f + 0.17f * t, 0)), t => 0.055f * (1.03f - t), 6);
            };
        }
        /// <summary>The tide in the shape of its trident: three prongs of water, foam at the points, turning as it comes.</summary>
        [Shot("2WizardST0")]
        private static void StTideShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.1f, 0.15f, 0.6f, 1, 0.9f, 0.9f); d.Trails(Bit.Droplet, 0x63E6E5, 13, 0.06f, 0.6f, 0.5f, 0.6f, 5).Trails(Bit.Bubble, 0xD8FFF4, 5, 0.08f, 0.8f, 0.3f, 0.5f); d.Hits(Bit.Droplet, 0x63E6E5, 16, 0.10f, 0.7f, 2.4f, 3, 8).Hits(Bit.Bubble, 0x9DFECC, 6, 0.12f, 1, 0.9f, 1, 0);
            d.Body = g =>
            {
                int water = g.Mat(Stuff.Crystal, 0x0898B8, 1, 0.45f), pale = g.Mat(Stuff.Crystal, 0x28D8B8, 1, 0.5f), foam = g.Mat(Stuff.Glow, 0xF4FFFC, 1, 0.8f); foreach (float m in new[] { -1f, 0, 1 }) { var line = m == 0 ? StWay(g, 5, V(0, -0.18f, 0), V(0, 0.12f, 0), V(0, 0.52f, 0)) : StWay(g, 5, V(m * 0.02f, -0.12f, 0), V(m * 0.20f, -0.02f, 0), V(m * 0.23f, 0.18f, 0), V(m * 0.17f, 0.40f, 0)); g.Tube(m == 0 ? pale : water, line, t => 0.058f * (t < 0.62f ? 0.75f : t < 0.72f ? 0.75f + 6 * (t - 0.62f) : 1.35f * (1.02f - t) / 0.28f), 8); foreach (float q in new[] { -1f, 1 }) if (m == 0 || q == m) g.Horn(foam, line[(int)(line.Count * 0.66f)], V(q, -0.55f, 0).normalized, V(0, -0.3f, 0), 0.10f, 0.026f, 0, 5); } for (int i = 0; i < 3; i++) { float p = i * Tau / 3; g.Tube(i == 0 ? foam : i == 1 ? water : pale, g.Way(18, t => { float a = p + t * 6.5f, r = 0.15f * (1 - 0.85f * t) + 0.02f; return V(Cs(a) * r, -0.10f - 0.40f * t, Sn(a) * r); }), t => 0.042f * (1.05f - 0.9f * t), 6); }
            };
        }
        /// <summary>A splinter off the splinter: a wedge of the comet, point first, and the fire that blew out behind Malogia's sky.</summary>
        [Shot("Comet of Calamity")]
        private static void StCalamityShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.15f, 0.12f, 0.75f, 1.3f, 0.9f, 0.5f); d.Trails(Bit.Ember, 0xFF705C, 20, 0.06f, 0.6f, 0.5f, 0.5f).Trails(Bit.Rock, 0x6A3432, 4, 0.06f, 0.7f, 0.5f, 0.2f, 4); d.Hits(Bit.Rock, 0x5A2A2C, 9, 0.13f, 0.9f, 3, 2.8f, 9).Hits(Bit.Ember, 0xFFD075, 14, 0.08f, 0.7f, 3.4f, 2, 5);
            d.Body = g =>
            {
                int rock = g.Mat(Stuff.Stone, 0x7A3A38, 1.05f), dark = g.Mat(Stuff.Stone, 0x4A2224, 1), red = g.Mat(Stuff.Glow, 0xE35050, 1, 0.8f), hot = g.Mat(Stuff.Glow, 0xFFB468, 1, 1.2f); g.Loft(rock, new[] { V(0.02f, -0.06f, 0), V(-0.01f, 0.06f, 0.01f), V(0.03f, 0.20f, 0), V(0, 0.36f, -0.01f), V(0.03f, 0.52f, 0) }, t => new Vector2(1, 0.82f) * (t < 0.1f ? 0.13f : t < 0.3f ? 0.215f : t < 0.6f ? 0.19f : t < 0.9f ? 0.115f : 0.01f), Ring(7, a => 1 + 0.20f * Sn(a * 2 + 1) + 0.08f * Sn(a * 5)), Vector3.right, true, 190, 0.5f); for (int i = 0; i < 4; i++) { float a = i * 1.57f + 0.4f; StShard(g, dark, V(Cs(a) * 0.15f, 0.02f + 0.05f * (i % 2), Sn(a) * 0.12f), V(Cs(a), -0.5f, Sn(a)), 0.060f, 0.20f, 5, 0.5f); g.Tube(hot, StWay(g, 2, V(Cs(a + 0.7f) * 0.20f, 0.06f, Sn(a + 0.7f) * 0.165f), V(Cs(a + 0.9f) * 0.185f, 0.20f, Sn(a + 0.9f) * 0.150f), V(Cs(a + 0.6f) * 0.115f, 0.36f, Sn(a + 0.6f) * 0.095f)), t => 0.016f * (1.2f - t), 5); } StStream(g, new[] { hot, red, red }, V(0, 0, 0), V(0, -1, 0), 0.56f, 8, 0.15f, 0.085f);
            };
        }
        /// <summary>Acid flung off a square of foramite: the green crescent eats, the ore in its hollow does not mind.</summary>
        [Shot("Foramite Staff")]
        private static void StForamiteShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.05f, 0.18f, 0.7f, 1.1f, 0.5f, -1); d.Trails(Bit.Droplet, 0x9CF55D, 10, 0.07f, 0.6f, 0.4f, 0.1f, 5).Trails(Bit.Bubble, 0xD8FFB8, 5, 0.07f, 0.7f, 0.2f, 0.6f); d.Hits(Bit.Droplet, 0x9CF55D, 12, 0.10f, 0.8f, 2.4f, 2.2f, 7).Hits(Bit.Crystal, 0x6A6E9A, 5, 0.09f, 0.8f, 2.6f, 2.4f, 8);
            d.Body = g =>
            {
                int acid = g.Mat(Stuff.Slime, 0x5CC818, 1.05f, 0.6f), hot = g.Mat(Stuff.Glow, 0xF2FFE0, 1, 0.8f), ore = g.Mat(Stuff.Chitin, 0x5C6090, 1.05f), pale = g.Mat(Stuff.Chitin, 0x8C92C8, 1.1f); Vector3 Arc(float t, float r) { float a = -0.75f + t * 4.6f; return V(Cs(a) * r, Sn(a) * r, 0); } g.Tube(acid, g.Way(26, t => Arc(t, 0.36f)), t => 0.105f * (float)Sure.Pow(Math.Max(0.0001f, Sn(0.03f + t * 3.08f)), 0.8f) * (1 + 0.10f * Sn(t * 34)), 9); g.Tube(hot, g.Way(18, t => Arc(0.18f + 0.6f * t, 0.385f) + V(0, 0, -0.075f)), t => 0.026f * Sn(0.1f + t * 2.9f), 6); foreach (float t in new[] { 0.22f, 0.45f, 0.72f }) { var o = Arc(t, 0.46f); g.Horn(acid, o, o.normalized, V(-o.y, o.x, 0), 0.14f, 0.045f, 0, 6); } g.Tube(ore, g.Way(16, t => Arc(0.08f + 0.84f * t, 0.27f)), t => 0.030f * Sn(0.15f + t * 2.85f), 6);
                foreach (var (r, th, z, s0) in new[] { (0.150f, 0.026f, 0f, ore), (0.095f, 0.022f, -0.030f, pale) }) for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f, b = a + 1.5708f; g.Tube(s0, new[] { V(Cs(a) * r, Sn(a) * r, z), V(Cs(b) * r, Sn(b) * r, z) }, t => th, 4, true); } g.Loft(ore, new[] { V(0, 0, 0.04f), V(0, 0, -0.04f) }, t => Vector2.one * 0.042f, Statue.Square, Vector3.right, true, 190);
            };
        }
        /// <summary>Frosty's Walking Stick throws what the children threw: a snowball with a face, the hat still on, and the carrot goes in front.</summary>
        [Shot("Frosty's Walking Stick")]
        private static void StFrostyShot(ShotDesign d)
        {
            StFly(d, Flight.Stand, 1.05f, 0.10f, 0.45f, 1, 0.5f); d.Trails(Bit.Flake, 0xFFFFFF, 14, 0.09f, 0.8f, 0.4f, 0, 0.8f).Trails(Bit.Snowball, 0xE8F6F8, 4, 0.06f, 0.7f, 0.4f, 0.2f, 5); d.Hits(Bit.Snowball, 0xFFFFFF, 11, 0.10f, 0.8f, 2.6f, 2.4f, 8).Hits(Bit.Flake, 0xBDE9ED, 10, 0.11f, 1, 1.6f, 1.2f, 1.5f);
            d.Body = g =>
            {
                int snow = g.Mat(Stuff.Cloth, 0xF6FCFF, 1.15f, 0.18f), hat = g.Mat(Stuff.Cloth, 0x14506A, 1), band = g.Mat(Stuff.Cloth, 0x38D0DC, 1.1f), coal = g.Mat(Stuff.Stone, 0x14161A, 0.7f), carrot = g.Mat(Stuff.Wood, 0xF08020, 1.2f), scarf = g.Mat(Stuff.Cloth, 0x18A8BC, 1.05f); StOrb(g, snow, V(0, -0.06f, 0), 0.29f, 0.96f); foreach (float m in new[] { -1f, 1 }) { StDot(g, coal, V(m * 0.10f, 0.01f, -0.255f), 0.040f); g.Tube(coal, V(m * 0.055f, 0.085f, -0.262f), V(m * 0.160f, 0.055f, -0.240f), 0.016f, 0.016f, 5); } g.Horn(carrot, V(0, -0.055f, -0.27f), V(0.10f, 0, -1).normalized, V(0, -0.08f, 0), 0.27f, 0.052f, 40, 8); for (int i = 0; i < 5; i++) { float a = -2.4f + i * 0.41f; StDot(g, coal, V(Cs(a) * 0.150f, -0.055f + Sn(a) * 0.130f, -0.252f + 0.012f * Math.Abs(i - 2)), 0.021f); }
                var q = Turn.Roll(0.18f) * Turn.Nod(-0.22f); void Hat(int s0, float y0, float y1, float r0, float r1) => g.Loft(s0, new[] { V(0, 0.15f, 0.02f) + q * V(0, y0, 0), V(0, 0.15f, 0.02f) + q * V(0, y1, 0) }, t => Vector2.one * Mathf.Lerp(r0, r1, t), Statue.Circle(14), q.X, false, 165); Hat(hat, 0, 0.035f, 0.300f, 0.290f); Hat(hat, 0.03f, 0.34f, 0.170f, 0.200f); Hat(band, 0.04f, 0.10f, 0.178f, 0.184f); foreach (float m in new[] { -1f, 1 }) StRag(g, scarf, V(m * 0.10f, -0.27f, 0.16f), V(m * 0.4f, -0.1f, 1), 0.42f, 0.055f, m > 0 ? 1 : 4, 0.16f);
            };
        }
        /// <summary>Stygian Torch: the flame gets wings when it leaves. A bat of fire, seen best from above.</summary>
        [Shot("HMysticST0")]
        private static void StStygianShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.2f, 0.14f, 0.7f, 1.4f, 0.4f, -1); d.Trails(Bit.Ember, 0xFF59FF, 22, 0.06f, 0.6f, 0.4f, 0.7f).Trails(Bit.Smoke, 0x2A1038, 4, 0.18f, 0.7f, 0.2f, 0.5f); d.Hits(Bit.Bat, 0xFF59FF, 5, 0.20f, 1.0f, 2.2f, 2, -0.6f).Hits(Bit.Flame, 0xFF80FF, 6, 0.24f, 0.45f, 1.6f, 1.2f, 0);
            d.Body = g =>
            {
                int pink = g.Mat(Stuff.Glow, 0xF848F8, 1, 0.8f), deep = g.Mat(Stuff.Glow, 0xB020C8, 1, 0.5f), white = g.Mat(Stuff.Glow, 0xFFF0FF, 1, 1.3f), dark = g.Mat(Stuff.Stone, 0x240830, 0.5f); g.Tube(white, StWay(g, 5, V(0, 0.30f, 0), V(0, 0.14f, 0), V(0, -0.10f, 0), V(0, -0.34f, 0)), t => 0.092f * (float)Sure.Pow(Math.Max(0.002f, Sn(0.35f + t * 2.76f)), 0.8f), 8); foreach (float m in new[] { -1f, 1 })
                {
                    g.Horn(pink, V(m * 0.050f, 0.27f, 0), V(m * 0.35f, 1, 0).normalized, Vector3.zero, 0.15f, 0.040f, 0, 6); StDot(g, dark, V(m * 0.040f, 0.245f, -0.075f), 0.024f); var tips = new[] { V(m * 0.62f, 0.10f, 0), V(m * 0.52f, -0.24f, 0), V(m * 0.34f, -0.34f, 0), V(m * 0.14f, -0.36f, 0) }; var root = V(m * 0.05f, 0.12f, 0); var elbow = V(m * 0.34f, 0.27f, -0.05f); g.Tube(pink, StWay(g, 4, root, elbow, tips[0]), t => 0.042f * (1.08f - 0.8f * t), 7); for (int k = 1; k < 4; k++) g.Tube(pink, StWay(g, 3, elbow, Vector3.Lerp(elbow, tips[k], 0.5f) + V(m * 0.03f, 0, -0.03f), tips[k]), t => 0.026f * (1.06f - 0.9f * t), 5);
                    for (int k = 0; k < 3; k++) { var a = tips[k]; var b = tips[k + 1]; g.Sheet(k == 1 ? pink : deep, 5, 4, (u, v) => { var e = Vector3.Lerp(a, b, u); var p = Vector3.Lerp(elbow, e, v); return p + (elbow - e) * (0.24f * v * Sn(u * 3.14159f)) + V(0, 0, -0.03f * Sn(v * 3.1f)); }); }
                } StStream(g, new[] { pink, white }, V(0, -0.20f, 0), V(0, -1, 0), 0.34f, 4, 0.05f, 0.05f);
            };
        }
        /// <summary>Supernatural Staff: what he beheld that night goes and looks at somebody else. Arms ahead, tail behind, mouth open.</summary>
        [Shot("HWizardST0")]
        private static void StEerieShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.22f, 0.55f, 1.2f, 0, -1); d.Trails(Bit.Mist, 0x42FFC6, 9, 0.18f, 0.8f, 0.2f, 0.3f).Trails(Bit.Bubble, 0xC8FFF0, 5, 0.07f, 0.8f, 0.3f, 0.6f); d.Hits(Bit.Mist, 0x42FFC6, 7, 0.32f, 1, 1, 0.9f, 0).Hits(Bit.Splinter, 0xC8F0F4, 8, 0.10f, 0.7f, 2.8f, 2, 7).Hits(Bit.Droplet, 0x42FFC6, 8, 0.09f, 0.7f, 2.2f, 2, 7);
            d.Body = g =>
            {
                int ghost = g.Mat(Stuff.Slime, 0x10D098, 1.05f, 0.55f), hem = g.Mat(Stuff.Slime, 0x087860, 1, 0.3f), dark = g.Mat(Stuff.Stone, 0x062A26, 0.5f), light = g.Mat(Stuff.Glow, 0xF0FFFC, 1, 1); var c = g.Clay(ghost, 0.036f); c.Lumps.Add(Ball(V(0, 0.18f, 0), V(0.19f, 0.21f, 0.16f), 0)); c.Lumps.Add(Cone(V(0, 0.08f, 0), V(0.04f, -0.20f, 0), 0.175f, 0.10f, 0, 0.10f)); c.Lumps.Add(Cone(V(0.04f, -0.20f, 0), V(-0.05f, -0.40f, 0), 0.095f, 0.050f, 0, 0.07f)); c.Lumps.Add(Cone(V(-0.05f, -0.40f, 0), V(0.05f, -0.54f, 0), 0.045f, 0.012f, 0, 0.05f)); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Cone(V(m * 0.15f, 0.04f, 0), V(m * 0.29f, 0.22f, -0.02f), 0.066f, 0.050f, 0, 0.05f)); c.Lumps.Add(Cone(V(m * 0.29f, 0.22f, -0.02f), V(m * 0.26f, 0.38f, -0.02f), 0.048f, 0.020f, 0, 0.04f)); g.Tube(dark, V(m * 0.075f, 0.215f, -0.135f), V(m * 0.085f, 0.300f, -0.110f), 0.036f, 0.032f, 7); StDot(g, light, V(m * 0.080f, 0.285f, -0.142f), 0.013f); } g.Tube(dark, V(0, 0.050f, -0.150f), V(0, 0.150f, -0.158f), 0.040f, 0.034f, 7); for (int i = 0; i < 3; i++) g.Tube(hem, StWay(g, 4, V((i - 1) * 0.11f, -0.06f, -0.10f), V((i - 1) * 0.08f + 0.03f, -0.24f, -0.07f), V((i - 1) * 0.03f - 0.03f, -0.42f, -0.03f)), t => 0.026f * (1.1f - t), 5);
            };
        }
        /// <summary>K.I.D.D. is short for knee-deep in dungeon design, but it is also somebody: he sits in the cell, he has a wrench, and version one of the staff simply throws him.</summary>
        [Shot("K.I.D.D. Force")]
        private static void StKiddShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.1f, 0.16f, 0.7f, 1.0f, 0.5f, -1); d.Trails(Bit.Page, 0xF4EABF, 4, 0.09f, 0.9f, 0.5f, 0.4f, 1.4f).Trails(Bit.Spark, 0x9CFF60, 12, 0.05f, 0.4f, 0.6f, 0.2f); d.Hits(Bit.Gear, 0xB6BAB8, 4, 0.13f, 0.9f, 2.6f, 2.6f, 8).Hits(Bit.Page, 0xF4EABF, 8, 0.12f, 1.2f, 1.9f, 2.2f, 2).Hits(Bit.Spark, 0x9CFF60, 12, 0.07f, 0.4f, 4, 2, 4);
            d.Body = g =>
            {
                g.C = 1.8f;
                int skin = g.Mat(Stuff.Skin, 0x9CC088, 1.1f, 0.15f), face = g.Mat(Stuff.Skin, 0xF4E4B8, 1.1f, 0.12f), hat = g.Mat(Stuff.Leather, 0x6A4020, 1.1f), eye = g.Mat(Stuff.Glow, 0xD01010, 1, 0.9f), steel = g.Mat(Stuff.Steel, 0xB6BAC0, 1.1f), boot = g.Mat(Stuff.Leather, 0x4A2C18, 1.1f), patch = g.Mat(Stuff.Cloth, 0xB04038, 1.05f), tooth = g.Mat(Stuff.Bone, 0xFFF8E0, 1.1f); var c = g.Clay(skin, 0.040f); c.Lumps.Add(Ball(V(0, 0.17f, 0), V(0.21f, 0.18f, 0.18f), 0)); c.Lumps.Add(Ball(V(0, -0.12f, 0), V(0.16f, 0.17f, 0.14f), 0, 0.06f)); foreach (float m in new[] { -1f, 1 }) { c.Lumps.Add(Cone(V(m * 0.17f, 0.18f, 0.02f), V(m * 0.44f, 0.30f, 0.05f), 0.075f, 0.014f, 0, 0.04f)); c.Lumps.Add(Cone(V(m * 0.13f, -0.06f, 0), V(m * 0.34f, m > 0 ? 0.04f : -0.04f, -0.08f), 0.058f, 0.050f, 0, 0.04f)); c.Lumps.Add(Cone(V(m * 0.08f, -0.24f, 0), V(m * 0.17f, -0.42f, -0.05f * m), 0.066f, 0.055f, 0, 0.04f)); g.Ball(boot, V(m * 0.18f, -0.45f, -0.05f * m - 0.03f), 0.078f, 0.7f); }
                StOrb(g, face, V(0, 0.150f, -0.075f), 0.140f, 0.85f); foreach (float m in new[] { -1f, 1 }) { g.Tube(eye, V(m * 0.030f, 0.170f, -0.212f), V(m * 0.105f, 0.200f, -0.190f), 0.022f, 0.028f, 6); StThorn(g, tooth, V(m * 0.045f, 0.092f, -0.205f), V(0, 1, -0.2f), 0.060f, 0.017f); } g.Tube(boot, V(-0.06f, 0.088f, -0.205f), V(0.06f, 0.088f, -0.205f), 0.012f, 0.012f, 5); g.Tube(hat, g.Way(5, t => V(0, 0.255f + 0.12f * t, 0.02f + 0.03f * t)), t => t < 0.2f ? 0.215f : 0.165f - 0.05f * t, 10); StSlab(g, patch, V(0.045f, -0.11f, -0.140f), V(0, 0, 1), Vector3.up, StOutline(0.040f, 1, 1, -1, 1, -1, -1, 1, -1), 0.012f, 0.9f); g.Tube(steel, V(0.36f, -0.10f, -0.09f), V(0.36f, 0.26f, -0.09f), 0.026f, 0.026f, 6); { int jet = g.Mat(Stuff.Glow, 0x70D838, 1, 0.8f); StStream(g, new[] { jet }, V(-0.18f, -0.44f, 0.04f), V(0, -1, 0), 0.24f, 2, 0.03f, 0.050f); StStream(g, new[] { jet }, V(0.18f, -0.44f, 0.04f), V(0, -1, 0), 0.24f, 2, 0.03f, 0.050f); } foreach (float m in new[] { -1f, 1 }) g.Tube(steel, V(0.36f, 0.25f, -0.09f), V(0.36f + m * 0.058f, 0.36f, -0.09f), 0.034f, 0.024f, 6);
            };
        }
        /// <summary>Sentient Staff: it sends an eye. The nerve still hangs on it, and it sees where it is going.</summary>
        [Shot("WizardST0")]
        private static void StSentientShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.15f, 0.18f, 0.7f, 1.2f, 0, -1); d.Trails(Bit.Droplet, 0x87FF2D, 9, 0.06f, 0.6f, 0.3f, 0.1f, 5).Trails(Bit.Glow, 0x76F60D, 6, 0.07f, 0.4f, 0.2f, 0.1f); d.Hits(Bit.Droplet, 0x87FF2D, 12, 0.10f, 0.7f, 2.4f, 2.2f, 7).Hits(Bit.Eye, 0x87FF2D, 2, 0.13f, 0.9f, 1.8f, 2.4f, 7);
            d.Body = g =>
            {
                int white = g.Mat(Stuff.Eye, 0xF0FFD8, 1.1f, 0.25f), iris = g.Mat(Stuff.Glow, 0x76F60D, 1, 1.0f), pupil = g.Mat(Stuff.Stone, 0x061004, 0.4f), nerve = g.Mat(Stuff.Slime, 0x9AE840, 1, 0.5f), lid = g.Mat(Stuff.Leather, 0x5E4A6A, 1.05f), claw = g.Mat(Stuff.Leather, 0x4A3858, 1.05f), dark = g.Mat(Stuff.Stone, 0x1C3A0C, 0.7f); var at = V(0, 0.20f, 0); var look = V(0, 0.52f, -0.85f).normalized; var q = Turn.Along(look, Vector3.up); g.Eye(white, iris, pupil, -1, at, look, 0.215f, true); g.Tube(dark, g.Way(22, t => at + q * V(Cs(t * Tau) * 0.128f, 0.180f, Sn(t * Tau) * 0.128f)), t => 0.018f, 5); for (int i = 0; i < 3; i++) { float p = i * Tau / 3; g.Tube(i == 0 ? lid : nerve, g.Way(16, t => { float a = p + t * 4.5f, r = 0.095f * (1 - 0.6f * t) + 0.05f * Sn(t * 7 + i) * t; return V(Cs(a) * r, 0.04f - 0.60f * t, Sn(a) * r); }), t => 0.052f * (1.06f - 0.93f * t), 6); } g.Loft(lid, g.Way(7, t => at - look * (0.21f * (1 - t))), t => Vector2.one * 0.226f * (float)Sure.Sqrt(Math.Max(0.02f, 1 - (1 - t) * (1 - t) * 0.92f)), Statue.Circle(14), Vector3.right, false, 150); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; var o = q * V(Cs(a), 0, Sn(a)); g.Horn(claw, at + o * 0.215f, (o * 0.55f + look).normalized, o * -0.9f, 0.15f, 0.034f, 0, 5); }
            };
        }
        /// <summary>Legacy Sentient Staff: the needle that sewed its mouth shut, and the thread comes with it, all of it.</summary>
        [Shot("Legacy Sentient Staff")]
        private static void StOldSentientShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.25f, 0.15f, 0.65f, 1.1f, 0, 0.6f); d.Trails(Bit.Glow, 0x76F60D, 10, 0.07f, 0.4f, 0.2f, 0).Trails(Bit.Web, 0xB8FF80, 2, 0.12f, 0.7f, 0.2f, 0, 0.5f); d.Hits(Bit.Web, 0xA8FF60, 5, 0.26f, 1, 1, 0.8f, 1).Hits(Bit.Thorn, 0xE8E0F0, 5, 0.12f, 0.7f, 3, 1.8f, 7);
            d.Body = g =>
            {
                int bone = g.Mat(Stuff.Bone, 0xF0ECD8, 1.1f, 0.1f), thread = g.Mat(Stuff.Glow, 0x76F60D, 1, 0.9f), pale = g.Mat(Stuff.Glow, 0xD9FF9B, 1, 1.0f), dark = g.Mat(Stuff.Leather, 0x4E3E5A, 1); g.Tube(bone, StWay(g, 5, V(0, -0.10f, 0), V(0.01f, 0.18f, 0), V(0, 0.58f, 0)), t => 0.070f * (1.02f - t) + 0.002f, 8); g.Tube(bone, g.Way(16, t => V(0.068f * Cs(t * Tau), -0.17f + 0.100f * Sn(t * Tau), 0)), t => 0.032f, 6); g.Tube(thread, g.Way(36, t => { float w = 0.074f * (1.02f - (0.10f + 0.34f * t) / 0.68f); return V(w * Cs(t * 24), -0.02f + 0.32f * t, w * Sn(t * 24)); }), t => 0.022f, 5); g.Tube(dark, g.Way(10, t => V(0, -0.075f + 0.05f * t, 0)), t => 0.082f, 8);
                g.Tube(thread, StWay(g, 5, V(0, -0.17f, -0.07f), V(0, -0.20f, 0.02f), V(0.13f, -0.30f, 0.05f), V(0.06f, -0.42f, -0.06f), V(-0.09f, -0.36f, -0.03f), V(-0.10f, -0.50f, 0.05f), V(0.05f, -0.62f, 0)), t => 0.040f * (1.1f - 0.6f * t), 6); g.Tube(pale, StWay(g, 5, V(0, -0.17f, 0.07f), V(-0.02f, -0.22f, -0.03f), V(-0.15f, -0.26f, -0.04f), V(-0.12f, -0.40f, 0.08f), V(0.07f, -0.46f, 0.06f), V(0.12f, -0.60f, -0.03f)), t => 0.017f * (1.1f - 0.6f * t), 6);
            };
        }
        /// <summary>The Phylactery reaches out: a hand of bones that carries the green orb in its open palm and means to give it to you.</summary>
        [Shot("MysticST0")]
        private static void StPhylacteryShot(ShotDesign d)
        {
            StFly(d, Flight.Straight, 1.2f, 0.18f, 0.6f, 1.2f, 0, 0.4f); d.Trails(Bit.Mist, 0x83B900, 8, 0.15f, 0.7f, 0.2f, 0.2f).Trails(Bit.Glow, 0xADF232, 7, 0.07f, 0.5f, 0.3f, 0.2f); d.Hits(Bit.Bone, 0xE0D8B8, 7, 0.14f, 0.9f, 2.6f, 2.4f, 8).Hits(Bit.Mist, 0xADF232, 6, 0.30f, 0.9f, 1, 0.9f, 0).Hits(Bit.Splinter, 0xADF232, 9, 0.09f, 0.7f, 3, 2, 7);
            d.Body = g =>
            {
                g.C = 1.7f;
                int bone = g.Mat(Stuff.Bone, 0xE8E0C0, 1.05f, 0.08f), glass = g.Mat(Stuff.Crystal, 0x68B400, 1, 0.65f), soul = g.Mat(Stuff.Glow, 0xEAFFAE, 1, 1.2f), rag = g.Mat(Stuff.Cloth, 0x46561E, 1.05f); StOrb(g, glass, V(0, 0.25f, 0), 0.215f); StDot(g, soul, V(0, 0.40f, 0), 0.090f, 1); foreach (float m in new[] { -1f, 1 }) { g.Tube(bone, V(m * 0.030f, -0.10f, 0), V(m * 0.042f, -0.46f, 0), 0.026f, 0.034f, 6); } g.Ball(bone, V(0, -0.06f, 0), 0.085f, 0.8f); for (int f = 0; f < 5; f++) { if (f == 1) continue; float a = f == 4 ? 2.6f : -1.9f + f * 0.82f; float o = f == 4 ? 0.215f : 0.235f, top = f == 4 ? 0.28f : 0.44f; var p = new[] { StRound(a, 0.05f, -0.02f), StRound(a, o * 0.85f, 0.10f), StRound(a, o * 1.08f, 0.26f * (f == 4 ? 0.75f : 1)), StRound(a, o * 0.86f, top), StRound(a, o * 0.42f, top + 0.055f) }; for (int k = 0; k < 4; k++) { g.Tube(bone, p[k], p[k + 1], 0.024f, k == 3 ? 0.008f : 0.021f, 5); if (k > 0) StDot(g, bone, p[k], 0.032f); } } StRag(g, rag, V(0.03f, -0.18f, 0.03f), V(0.2f, -1, 0.1f), 0.40f, 0.060f, 2, 0.16f); StRag(g, rag, V(-0.03f, -0.20f, -0.03f), V(-0.2f, -1, -0.1f), 0.34f, 0.050f, 5, 0.16f);
            };
        }
        /// <summary>Edictum Praetoris: the lictors' axes, four of them round one skull, thrown flat as the law goes: in every direction and over everybody.</summary>
        [Shot("NecroST0")]
        private static void StEdictumShot(ShotDesign d)
        {
            StFly(d, Flight.Disc, 1.1f, 0.18f, 0.75f, 1, 0.4f, 2.0f); d.Trails(Bit.Mist, 0x7CADC8, 8, 0.16f, 0.7f, 0.2f, 0.2f); d.Hits(Bit.Scrap, 0x9CC8DC, 7, 0.11f, 0.8f, 3, 2.2f, 8).Hits(Bit.Mist, 0x6E9AB2, 6, 0.30f, 0.9f, 1, 0.8f, 0).Hits(Bit.Page, 0xC8D0D0, 3, 0.14f, 1.2f, 1.4f, 2, 1.5f);
            d.Body = g =>
            {
                g.C = 1.7f;
                int steel = g.Mat(Stuff.Steel, 0x1C5C88, 1.05f, 0.25f), edge = g.Mat(Stuff.Glow, 0x4CA8DC, 1, 0.5f), rod = g.Mat(Stuff.Wood, 0x7A2A2E, 1.1f), bone = g.Mat(Stuff.Bone, 0x9CC0D4, 1.05f, 0.1f), eye = g.Mat(Stuff.Glow, 0xA8ECFF, 1, 1.3f); for (int i = 0; i < 4; i++) { float a = i * 1.5708f; Vector3 P(float r, float s) => V(Cs(a) * r - Sn(a) * s, Sn(a) * r + Cs(a) * s, 0); g.Tube(rod, P(0.10f, 0), P(0.50f, 0), 0.030f, 0.026f, 6); StEdge(g, steel, edge, StWay(g, 4, P(0.22f, 0.12f), P(0.31f, 0.235f), P(0.43f, 0.250f), P(0.55f, 0.150f)), t => 0.088f * Sn(0.25f + t * 2.6f) + 0.002f, 0.024f); g.Loft(steel, new[] { P(0.385f, 0), P(0.385f, 0.11f), P(0.390f, 0.20f) }, t => new Vector2(0.050f + 0.07f * t * t, 0.028f - 0.012f * t), Statue.Edge6, V(Cs(a), Sn(a), 0), true, 180); } { float fine = g.C; g.C = 1.9f; g.Skull(bone, eye, V(0, -0.01f, -0.05f), 0.155f, true); g.C = fine; }
            };
        }
    }
}
