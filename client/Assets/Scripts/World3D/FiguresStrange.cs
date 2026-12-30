using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What has no legs to stand on: slimes, eyes, brains, skulls, ghosts, spirits, flames, trees, plants, squids and stones.</summary>
    public static partial class Sculptor
    {
        private static Statue SlimeOf(Coat c, int seed, bool god, bool cube) => SgCommonSlime(c, seed, god);

        // ---- what floats

        private static void Tentacles(Statue s, Rig r, int slot, int tip, int n, Func<int, (Vector3 at, Vector3 way)> from, float len, float thick, int body, float curl, int seed)
        {
            var all = new List<int>(r.Tail); for (int i = 0; i < n; i++) { var (at, way) = from(i); way = way.normalized; float a = i * 1.7f + seed % 7; var side = Vector3.Cross(way, V(0.1f, 1, 0.2f)).normalized; var line = Curve(9, t => at + way * (len * t) + side * (curl * len * 0.22f * Sn(t * 4.4f + a)) + V(0, -curl * len * 0.30f * t * t, 0)); var b = Bones(r, line, 3, body); all.AddRange(b); s.Loft(slot, Curve(16, t => Line(line, t)), t => Vector2.one * thick * (1.04f - 0.90f * t) * (1 + 0.07f * Sn(t * 45)), Statue.Circle8, Vector3.right, Chain(body, b), false); if (tip >= 0) { var e = line[9]; s.Loft(tip, Curve(4, t => e + way * (thick * 0.9f * (2 * t - 0.6f))), t => Vector2.one * thick * 0.62f * Bead(t), Statue.Circle8, Vector3.right, One(b[2]), false); } } r.Tail = all.ToArray();
        }

        private static Statue EyeOf(Coat c, int seed, bool limbs) => SgCommonEye(c, seed, limbs);

        private static Statue BrainOf(Coat c, int seed) => SgBrain(SgSome("Brain", seed), SgBlank(), false);

        private static void Fire(Statue s, int slot, Vector3 at, float wide, float high, int n, int bone, int seed, int[] sway = null)
        {
            var rnd = new System.Random(seed); n = n * 3 / 2; for (int j = 0; j < n; j++) { int i = j; float a = i * 2.4f, d = wide * (float)Math.Sqrt((i + 0.2f) / n), h = high * (1.06f - 0.72f * d / Math.Max(0.01f, wide)) * (0.70f + 0.50f * (float)rnd.NextDouble()), w = wide * (0.30f - 0.10f * i / n), curl = 0.6f + (float)rnd.NextDouble(), lean = 0.35f + 0.5f * (float)rnd.NextDouble(); var p = at + V(Sn(a) * d, 0, Cs(a) * d); s.Loft(slot, Curve(12, t => p + V(Sn(t * 5.2f * curl + i) * 0.075f * high * t - Sn(a) * d * lean * t, h * t, Cs(t * 4.6f * curl + i * 2) * 0.065f * high * t - Cs(a) * d * lean * t)), t => new Vector2(1, 0.62f) * w * (0.35f + 1.25f * t) * (float)Math.Pow(Math.Max(0.0004, 1 - t), 1.35) * 1.7f, Statue.Circle8, V(Cs(i), 0, Sn(i)), sway == null ? One(bone) : Chain(bone, sway), false, 128, 1.2f); }
        }
        private static Statue SkullOf(Coat c, Read rd, int seed, bool burning, bool shrine) => shrine ? SgSkullShrine(SgSome("Skull Shrine", seed), rd) : SgFireSkull(SgSome("Skull", seed), rd, SgRgb(c.Vivid), SgRgb(c.Light), SgRgb(c.Main), SgRgb(c.Lit ? c.Eye : c.Vivid));

        private static Statue GhostOf(Coat c, bool god, bool dark)
        {
            var s = new Statue(); var r = s.Rig = new Rig { Gait = Gait.Soft, Floats = true, Hover = 0.045f, Stride = 0.4f, Wave = 1.1f }; var k = new Kit(); int body = k.Of(dark ? Stuff.Cloth : Stuff.Ghost, c.Main), black = k.Of(Stuff.Leather, Read.Plain(0x07080B)), eye = k.Of(Stuff.Glow, c.Lit ? c.Eye : Read.Plain(dark ? 0xFF3A28 : 0xE0FAFF), 1, 2); float y = 0.72f; r.Bone(V(0, y, 0), 0); r.Head = r.Bone(V(0, y + 0.10f, 0), 0); var line = new List<Vector3> { V(0, y, 0), V(0, 0.50f, -0.02f), V(0.03f, 0.30f, -0.07f), V(-0.03f, 0.14f, -0.14f), V(0.02f, 0.05f, -0.22f) }; var S = r.Spine = Bones(r, line, 4, 0);
            var b = s.Add(body, 0.0175f); b.Rough = 0.005f; b.RoughSize = 24; var L = b.Lumps; L.Add(Ball(V(0, y + 0.13f, 0.02f), V(0.115f, 0.125f, 0.120f), r.Head, 0.05f)); L.Add(Cone(V(0, y + 0.18f, -0.03f), V(0, y + 0.19f, -0.15f), 0.075f, 0.018f, r.Head, 0.05f)); L.Add(Ball(V(0, y - 0.04f, 0), V(0.175f, 0.120f, 0.120f), 0, 0.08f)); for (int i = 0; i < 4; i++) { float t = i / 4f, w = 0.140f - 0.026f * i; L.Add(Cone(Line(line, t), Line(line, t + 0.25f), w, w - 0.030f, S[i], 0.05f, S[Math.Min(3, i + 1)], 1.25f)); }
            for (int i = 0; i < 9; i++) { float a = i * Tau / 9; var p = V(Sn(a) * 0.12f, 0.42f, Cs(a) * 0.085f - 0.03f); L.Add(Cone(p, p + V(Sn(a) * 0.055f, -0.20f - 0.05f * (i & 1), Cs(a) * 0.045f - 0.06f), 0.042f, 0.008f, S[1], 0.04f, S[2])); } foreach (float m in new[] { -1f, 1 }) { float x = m; Vector3 a = V(m * 0.15f, y - 0.01f, 0.01f), e = V(m * 0.24f, y - 0.10f, 0.12f), h = V(m * 0.20f, y - 0.05f, 0.26f); L.Add(Cone(a, e, 0.060f, 0.050f, 0, 0.04f)); L.Add(Cone(e, h, 0.050f, 0.030f, 0, 0.03f)); L.Add(Cone(e, e + V(0, -0.13f, -0.03f), 0.045f, 0.008f, 0, 0.05f)); for (int i = 0; i < 3; i++) L.Add(Cone(h, h + V(m * (i - 1) * 0.030f, -0.030f - 0.01f * i, 0.070f), 0.016f, 0.006f, 0, 0.01f)); s.Loft(eye, Curve(5, t => V(x * 0.043f, y + 0.148f + 0.013f * (2 * t - 1), 0.112f)), t => Vector2.one * 0.013f * Bead(t), Statue.Circle8, Vector3.right, One(r.Head), false); } foreach (float m in new[] { -1f, 1 }) L.Add(Cut(Ball(V(m * 0.043f, y + 0.150f, 0.130f), V(0.027f, 0.034f, 0.05f), r.Head), 0.008f)); L.Add(Cut(Ball(V(0, y + 0.065f, 0.140f), V(0.026f, god ? 0.045f : 0.030f, 0.05f), r.Head), 0.008f)); var i0 = s.Add(black, 0.018f); i0.Shy = i0.Shown = true; i0.Lumps.Add(Ball(V(0, y + 0.115f, 0.035f), V(0.080f, 0.090f, 0.066f), r.Head)); s.Slots = k.Slots.ToArray(); s.High = 1.0f; s.Wide = 0.7f; s.Goal = 6500; s.Fire(); return s;
        }

        /// <summary>Sprites and elementals: a being of its own element, a bright heart in a swirl of tongues.</summary>
        private static Statue SpiritOf(Coat c, int seed, Stuff stuff, bool god) => SgSprite(SgSome("Sprite", seed), SgBlank(), god ? 'g' : stuff == Stuff.Slime ? 'n' : stuff == Stuff.Crystal ? 'i' : stuff == Stuff.Ghost ? 'd' : Read.Hue(c.Main.Color) > 150 && Read.Hue(c.Main.Color) < 300 ? 'm' : 'f');

        private static Statue FlameOf(Coat c, int seed, bool hearth) => SgSoul(c, seed, hearth);


        // ---- what grows

        private static void Leaves(Statue s, int slot, Vector3 at, float size, int n, int bone, System.Random rnd)
        {
            float R() => (float)rnd.NextDouble(); for (int i = 0; i < n; i++) { float a = R() * Tau, h = R() * 1.7f - 0.5f, q = (float)Math.Sqrt(Math.Max(0.05, 1 - Math.Min(1, h * h))); var o = V(Sn(a) * q, h, Cs(a) * q).normalized; var p = at + o * size * (0.60f + 0.35f * R()); var side = Vector3.Cross(o, V(0.2f, 1, 0.1f)).normalized; var d = (o * 0.55f + side * (R() - 0.5f) * 1.8f + V(0, -0.35f, 0)).normalized; side = Vector3.Cross(d, o).normalized; float l = size * (0.42f + 0.25f * R()), sh = 0.55f + 0.45f * Mathf.Clamp01(h * 0.6f + 0.5f) * (0.75f + 0.25f * R()); s.Sheet(slot, 2, 2, (u, v) => p + d * l * (v - 0.2f) + side * ((u - 0.5f) * l * 0.62f * Sn(0.35f + v * 2.6f)) + o * (0.10f * l * (1 - Math.Abs(u - 0.5f) * 4) + 0.05f * l * Sn(v * 3)), (u, v) => (bone, bone, 0), (u, v) => sh); }
        }
        private static Statue TreeOf(Coat c, Read rd, int seed, bool bare) => SgGallows(SgSome("Tree", seed), rd, new SgWood { Leafy = bare ? 0 : 1, Leaf = SgRgb(c.Light) });

        private static Statue PlantOf(Plan plan, Coat c, int seed, bool legs) => plan == Plan.Flower ? SgMawFlower(c, seed) : plan == Plan.Pumpkin ? SgPumpkin(SgSome("Pumpkin", seed), SgBlank(), legs ? 2 : 1, 0xF08020, 0xFFE060) : SgShroom(SgSome("Mushroom", seed), SgBlank());

        private static Statue SquidOf(Coat c, int seed, bool jelly, bool oneEye) => SgCommonSquid(c, seed, jelly, oneEye);

        private static Statue StoneOf(Coat c, int seed, bool orb) => orb ? SgTrapped(c, seed) : SgGeode(c, seed);
    }
}
