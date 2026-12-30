using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>The colours of a creature's picture by how much there is of them.</summary>
    internal struct Coat { public Swatch Main, Second, Third, Eye, Light, Dark, Vivid; public bool Lit; }

    /// <summary>Everything that is not a person: on four legs and eight, winged, crawling. Looks along +z, the ground at 0.</summary>
    public static partial class Sculptor
    {
        private const float Tau = 6.2831853f;
        private static float Sn(double a) => (float)Math.Sin(a); private static float Cs(double a) => (float)Math.Cos(a);

        internal static Coat CoatOf(Read r, int eye)
        {
            var c = new Coat { Main = r.All(0, x => Read.Light(x) > 0.07f) }; if (!c.Main.Any) c.Main = r.All(); var m = c.Main.Color; c.Second = Or(r.All(0, x => !Read.Near(x, m, 48) && Read.Light(x) > 0.05f), c.Main); var s = c.Second.Color; c.Third = Or(r.All(0, x => !Read.Near(x, m, 60) && !Read.Near(x, s, 60) && Read.Light(x) > 0.08f), c.Second); c.Light = Or(r.All(0, x => Read.Light(x) > Read.Light(m) + 0.12f), c.Second); c.Dark = Or(r.All(0, x => Read.Light(x) < Read.Light(m) - 0.08f), c.Main); c.Vivid = Or(r.All(0, x => Strong(x) && !Read.Near(x, m, 60)), c.Main);
            if (r.Eyes.Count > 0) c.Eye = r.Pixel(r.Eyes[0].x, r.Eyes[0].y); c.Lit = c.Eye.Any && Strong(c.Eye.Color); if (!c.Lit) { var red = r.All(0, x => Read.Vivid(x) > 0.7f && x.r > 170 && !Read.Near(x, m, 90) && !Read.Near(x, s, 60)); if (red.Any && red.Count <= 6) { c.Eye = red; c.Lit = true; } } if (!c.Eye.Any) c.Eye = Read.Plain(eye); return c;
        }

        /// <summary>An eye that shines, or a dark wet one.</summary>
        private static void EyeAt(Statue s, Kit k, Vector3 at, float r, Vector3 look, in Coat c, int bone)
        {
            int ball = c.Lit ? k.Of(Stuff.Glow, c.Eye, 1.1f, 1.8f) : k.Of(Stuff.Eye, Read.Plain(0x14100C)); s.Loft(ball, Curve(5, t => at + V(0, r * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle8, Vector3.right, One(bone), false); if (c.Lit) s.Loft(k.Of(Stuff.Eye, Read.Plain(0x120A06)), Curve(3, t => at + look.normalized * r * 0.78f + V(0, r * 0.75f * (2 * t - 1), 0)), t => Vector2.one * r * 0.34f * Bead(t), Statue.Circle6, Vector3.right, One(bone), false);
        }
        private static Func<float, (int, int, float)> Chain(int first, int[] bones) => t => { float x = t * bones.Length; int i = Math.Min(bones.Length - 1, (int)x); float f = x - i; return f < 0.5f ? (i == 0 ? first : bones[i - 1], bones[i], 0.5f + f) : (bones[i], bones[Math.Min(bones.Length - 1, i + 1)], f - 0.5f); };
        private static int[] Bones(Rig r, IList<Vector3> line, int n, int parent) { var b = new int[n]; for (int i = 0; i < n; i++) b[i] = r.Bone(Line(line, i / (float)n), i == 0 ? parent : b[i - 1]); return b; }

        // ---- four legs

        private sealed class Quad { public float Long = 1, Leg = 0.42f, Deep = 0.17f, Wide = 0.13f, Belly = 0.8f, Neck = 0.30f, NeckUp = 0.45f, NeckThick = 0.10f, Head = 1, LegThick = 0.055f, Paw = 0.050f, Tail = 0.5f, TailThick = 0.035f, Rump = 0.95f; public string Kind = "dog"; public Stuff Hide = Stuff.Fur; public bool Mane, Wings, Shell, Spikes, Horns, Hoof, Bushy, Rider, Low, Horn; }

        private static Statue FourLegs(Quad q, Coat c, int seed) => BsShared(q, c, seed);

        /// <summary>Somebody in the saddle: the upper half of a dark knight without a head.</summary>
        private static void Rider(Statue s, Rig r, Kit k, Coat c, Vector3 at)
        {
            int cloth = k.Of(Stuff.Cloth, c.Third, 0.7f), steel = k.Of(Stuff.Relic, Read.Plain(0x33363E), 0.9f), leather = k.Of(Stuff.Leather, Read.Plain(0x3A281C)); int W = r.Weapon = r.Bone(at + V(0.13f, 0.20f, 0.05f), 0); var t = s.Add(steel, 0.016f); t.Lumps.Add(Ball(at + V(0, 0.22f, 0), V(0.095f, 0.11f, 0.070f), 0)); t.Lumps.Add(Cone(at + V(0, 0.15f, 0), at, 0.065f, 0.070f, 0, 0.04f));
            foreach (float m in new[] { -1f, 1 }) { t.Lumps.Add(Ball(at + V(m * 0.115f, 0.29f, 0), V(0.052f, 0.045f, 0.055f), 0, 0.01f)); var l = s.Add(cloth, 0.017f); l.Lumps.Add(Cone(at + V(m * 0.05f, 0, 0), at + V(m * 0.15f, -0.10f, 0.10f), 0.052f, 0.040f, 0)); l.Lumps.Add(Cone(at + V(m * 0.15f, -0.10f, 0.10f), at + V(m * 0.15f, -0.27f, 0.05f), 0.038f, 0.030f, 0, 0.01f)); if (m > 0) t.Lumps.Add(Cone(at + V(m * 0.12f, 0.28f, 0), at + V(m * 0.15f, 0.16f, 0.06f), 0.034f, 0.030f, m > 0 ? W : 0, 0.01f)); if (m > 0) t.Lumps.Add(Cone(at + V(m * 0.15f, 0.16f, 0.06f), at + V(m * 0.10f, 0.12f, 0.17f), 0.028f, 0.022f, m > 0 ? W : 0, 0.01f)); }
            // where the head was: a torn collar; he carries it, a burning pumpkin, high in his left hand
            int gourd = k.Of(Stuff.Leaf, Read.Plain(0xD8641A)), ember = k.Of(Stuff.Glow, Read.Plain(0xFFB030), 1, 2.6f); for (int i = 0; i < 9; i++) { float a = i * Tau / 9; s.Loft(cloth, new[] { at + V(Sn(a) * 0.050f, 0.31f, Cs(a) * 0.045f), at + V(Sn(a) * 0.075f, 0.36f + 0.02f * (i % 3), Cs(a) * 0.066f) }, t => new Vector2(0.022f * (1.1f - t), 0.005f), Statue.Edge4, V(Cs(a), 0, -Sn(a)), One(0), true); }
            var h = at + V(-0.17f, 0.36f, 0.20f); t.Lumps.Add(Cone(at + V(-0.115f, 0.28f, 0.02f), at + V(-0.19f, 0.24f, 0.12f), 0.034f, 0.028f, 0, 0.01f)); t.Lumps.Add(Cone(at + V(-0.19f, 0.24f, 0.12f), h - V(0, 0.07f, 0), 0.027f, 0.022f, 0, 0.01f)); var g = s.Add(gourd, 0.0130f); for (int i = 0; i < 8; i++) { float a = i * Tau / 8; g.Lumps.Add(Ball(h + V(Sn(a) * 0.045f, 0, Cs(a) * 0.045f), V(0.046f, 0.068f, 0.046f), 0, 0.008f)); } g.Lumps.Add(Cone(h + V(0, 0.06f, 0), h + V(0.012f, 0.095f, 0), 0.014f, 0.009f, 0, 0.006f)); foreach (float m in new[] { -1f, 1 }) s.Loft(ember, new[] { h + V(m * 0.030f, 0.018f, 0.082f), h + V(m * 0.030f, 0.018f, 0.094f) }, t => Vector2.one * 0.017f, Statue.Edge4, Vector3.right, One(0), true); s.Loft(ember, new[] { h + V(-0.042f, -0.022f, 0.080f), h + V(0, -0.034f, 0.095f), h + V(0.042f, -0.022f, 0.080f) }, t => new Vector2(0.010f, 0.008f), Statue.Edge4, Vector3.up, One(0), true);
            var sd = s.Add(leather, 0.018f); sd.Lumps.Add(Ball(at + V(0, -0.015f, 0), V(0.105f, 0.035f, 0.14f), 0)); s.Sheet(cloth, 8, 9, (u, v) => at + V((u - 0.5f) * (0.22f + 0.20f * v), 0.31f - 0.42f * v, -0.075f - 0.24f * v + 0.02f * Sn(u * 18) * v), (u, v) => (0, 0, 0), (u, v) => 0.8f + 0.2f * Sn(u * 18)); Fire(s, k.Of(Stuff.Flame, c.Lit ? c.Eye : Read.Plain(0xFF7A20)), at + V(0, 0.33f, 0), 0.040f, 0.14f, 4, 0, 3); Fire(s, ember, h + V(0, 0.05f, -0.01f), 0.045f, 0.15f, 4, 0, 5); s.Loft(steel, Curve(6, u => at + V(0.10f, 0.12f + 0.42f * u, 0.19f + 0.20f * u)), u => new Vector2(0.018f * (1.05f - u * u), 0.005f), Statue.Edge4, Vector3.forward, One(W), true, 180);
        }

        // ---- birds and what flies

        private static Statue BirdOf(Coat c, bool hover, bool fat, bool burning, float flap) => BsBird(new BsWing { Hover = hover, Fat = fat ? 1.25f : 1, Burning = burning, Flap = flap, Fan = fat ? 13 : 7, FanLong = fat ? 0.42f : hover ? 0.40f : 0.26f, Upright = fat, Comb = !hover, Seed = c.Main.Color.r + c.Main.Color.b * 3 }, c);
        private static Statue BatOf(Coat c, bool dragonish) => BsBat(c, dragonish, c.Main.Color.r * 3 + c.Main.Color.g, 1);
        private static Statue InsectOf(Coat c, bool moth, bool queen) { int seed = c.Main.Color.r * 3 + c.Main.Color.g; if (!moth && Read.Vivid(c.Main.Color) < 0.3f && c.Vivid.Any && Strong(c.Vivid.Color)) { c.Second = c.Main; c.Main = c.Vivid; } return moth ? BsMoth(c, seed, 1) : BsWasp(c, seed, queen ? 1.35f : 1, 1); }

        // ---- without legs

        private static Statue SnakeOf(Coat c, bool cobra, bool wings, bool worm)
        {
            int seed = c.Main.Color.r * 7 + c.Main.Color.g * 3 + c.Main.Color.b; if (worm) return BsGrub(new BsWorm { Rings = 11 + seed % 5, Tusks = c.Second.Any && Read.Light(c.Second.Color) > 0.6f ? 0.8f : 0 }, c, seed);
            if (wings) { c.Main = c.Third; c.Second = default; } return BsSnake(new BsCoil { Hood = cobra ? 1 : 0, Rattle = seed % 3 == 0, Horned = seed % 5 == 1, Crest = seed % 4 == 2 ? 0.7f : 0, High = wings ? 0.62f : 0.58f, Second = !c.Second.Any || Read.Near(c.Second.Color, c.Main.Color, 40) ? default : c.Second }, c, seed, b => { if (wings) WingsOf(b.S, b.R, b.K.Of(Stuff.Feather, c.Light, 0.85f), b.Hide, V(0.04f, 0.27f, 0.03f), b.R.Spine[1], 0.50f, true); });
        }
    }
}
