using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What goes on four legs, built as they are: blades that slide over the ribs, elbows under the chest, a knee ahead and a hock behind.</summary>
    public static partial class Sculptor
    {
        private enum BsFace { Wolf, Cat, Rat, Hare, Horse, Drake, Lizard, None }
        /// <summary>The measures of a beast; 1 or a wolf's where nothing is said.</summary>
        private sealed class BsForm
        {
            public float Long = 1, Leg = 0.42f, Deep = 0.18f, Wide = 0.125f, Belly = 0.72f, Neck = 0.24f, NeckUp = 0.10f, NeckThick = 0.085f, Head = 1.15f, Limb = 0.052f, Paw = 0.052f, Tail = 0.46f, TailThick = 0.030f, TailUp = 0, Hump = 1, Rump = 1, Ribs = 1, Toe = 1, Splay = 0, Rough = 0.004f, Cell = 0.0125f, Bony = 1;
            public BsFace Face = BsFace.Wolf; public Stuff Hide = Stuff.Pelt; public bool Hoof, Low, Two; /* Two: a wyvern stands on its hind legs, its wings are its arms */ public int Tooth = 0xCDBB8C, Claw = 0x6A5A48; public Func<Vector3, Vector3, float> Tint; public Color32? Second; public float Light = 1, Scale = 1;
        }

        private static BsBody BsFour(BsForm f, Coat c, int seed, Action<BsBody> before = null)
        {
            var b = new BsBody(c, seed); var r = b.R; r.Gait = Gait.Beast; r.Stride = f.Leg; r.Bob = f.Low ? 0.4f : 1; float L = b.L = f.Long * 0.5f, H = b.H = f.Leg, D = b.Deep = f.Deep, W = b.Wide = f.Wide, y = H + D * 0.55f, q = f.Limb, P = f.Paw; BsPaint(b, f.Hide, c.Main, f.Second ?? Color32.Lerp(c.Main.Color, new Color32(206, 180, 150, 255), 0.55f), f.Light, f.Tooth, f.Claw, f.Scale); before?.Invoke(b); var s = b.S;
            b.Mid = V(0, y, 0); r.Bone(b.Mid, 0); int chest = b.Chest = r.Bone(V(0, y + D * 0.2f, L * 0.18f), 0); r.Spine = new[] { chest }; Vector3 n0 = V(0, y + D * (0.42f + 0.25f * f.Hump), L * 0.80f), n1 = n0 + V(0, f.Neck * Sn(f.NeckUp * 1.57f), f.Neck * Cs(f.NeckUp * 1.57f)); r.Neck = r.Bone(n0 - V(0, D * 0.15f, 0.02f), chest); r.Head = r.Bone(n1, r.Neck); b.Nape = n0; b.Withers = V(0, y + D * (0.78f + 0.30f * f.Hump), L * 0.52f); b.Rump = V(0, y + D * 0.72f * f.Rump, -L * 0.72f); int J = r.Jaw = r.Bone(n1 + V(0, -0.010f, 0.012f) * f.Head, r.Head);
            var p = b.Skin = s.Add(b.Hide, f.Cell); var B = p.Lumps; p.Tint = f.Tint ?? ((v, g) => 0.5f + 0.42f * Smooth(0.35f, 0.95f, -g.y)); p.Rough = f.Rough; p.RoughSize = 46; float back = b.Withers.y, bony = f.Bony; Lump Slab(Vector3 a, Vector3 e, float ra, float rb, int bone, float k, float flat, int bone2 = -1) => Cone(a, e, ra, rb, bone, k, bone2, flat);
            // the barrel: a deep narrow chest with a keel, a waist drawn up under the loins, the pelvis
            B.Add(Ball(V(0, y + D * 0.06f, L * 0.42f), V(W * 1.02f, D * 0.98f, L * 0.52f), chest, 0.06f)); B.Add(Slab(V(0, y - D * 0.62f, L * 0.78f), V(0, y - D * 0.58f, L * 0.10f), W * 0.46f, W * 0.40f, chest, 0.05f, 0.8f)); B.Add(Slab(V(0, y + D * 0.28f, L * 0.10f), V(0, y + D * 0.30f, -L * 0.48f), D * 0.66f * f.Belly, D * 0.60f * f.Belly, 0, 0.07f, Math.Min(1.3f, W / D * 1.05f))); B.Add(Ball(V(0, y + D * 0.18f, -L * 0.66f), V(W * 0.86f, D * 0.66f * f.Rump, L * 0.32f), 0, 0.06f)); if (f.Belly > 0.85f) B.Add(Ball(V(0, y - D * 0.18f, -L * 0.05f), V(W * 1.10f * f.Belly, D * 0.80f * f.Belly, L * 0.55f), 0, 0.06f));
            B.Add(Slab(V(0, b.Withers.y - D * 0.36f, L * 0.62f), V(0, y + D * 0.52f, L * 0.05f), D * 0.36f, D * 0.26f, chest, 0.05f, 0.62f)); int knobs = (int)(9 + 4 * f.Long); for (int i = 0; i < knobs; i++) { float t = i / (knobs - 1f); var at = t < 0.4f ? Vector3.Lerp(V(0, b.Withers.y - 0.006f, L * 0.62f), V(0, y + D * 0.80f, L * 0.02f), t / 0.4f) : Vector3.Lerp(V(0, y + D * 0.80f, L * 0.02f), V(0, y + D * 0.76f * f.Rump, -L * 0.88f), (t - 0.4f) / 0.6f); B.Add(Ball(at, V(0.0095f, 0.0150f, L * 0.040f) * (0.6f + 0.4f * bony), at.z > 0.02f ? chest : 0, 0.022f)); } // the spine
            foreach (float m in new[] { -1f, 1 })
            {
                for (int i = 0; i < 7 && f.Ribs > 0; i++) { float z = L * (0.50f - 0.125f * i); B.Add(Cone(V(m * W * 0.50f, y + D * 0.62f, z), V(m * W * 1.02f, y - D * 0.05f, z - L * 0.05f), 0.0075f * f.Ribs, 0.0085f * f.Ribs, chest, 0.014f)); B.Add(Cone(V(m * W * 1.02f, y - D * 0.05f, z - L * 0.05f), V(m * W * 0.62f, y - D * 0.66f, z + L * 0.02f), 0.0085f * f.Ribs, 0.0060f, chest, 0.014f)); }
                B.Add(Ball(V(m * W * 0.50f, y + D * 0.70f * f.Rump, -L * 0.50f), V(0.024f, 0.020f, 0.034f) * (0.5f + 0.5f * bony), 0, 0.024f)); B.Add(Cone(V(m * W * 0.42f, y - D * 0.10f, -L * 0.42f), V(m * W * 0.72f, y + D * 0.12f, -L * 0.60f), D * 0.16f, D * 0.30f, 0, 0.05f)); // the hip bone, the fold of the flank
            }
            // neck: a heavy crest above, the windpipe below; a long one rises in a bow
            float nt = f.NeckThick; var nb = V(0, y + D * 0.10f, L * 0.70f); if (f.Neck < 0.30f)
            {
                b.Arch = new List<Vector3> { n0 - V(0, 0.02f, 0.02f), Vector3.Lerp(n0, n1, 0.5f), n1 + V(0, 0.01f, -0.02f) }; B.Add(Cone(nb, n1 + V(0, -0.012f, -0.02f), D * 0.62f, nt, chest, 0.06f, r.Neck, Math.Min(1, W / D * 1.1f))); B.Add(Cone(b.Withers - V(0, D * 0.16f, 0), n1 + V(0, nt * 0.42f, -0.025f), D * 0.24f, nt * 0.60f, chest, 0.05f, r.Neck)); foreach (float m in new[] { -1f, 1 }) B.Add(Cone(V(m * W * 0.55f, y - D * 0.05f, L * 0.86f), n1 + V(m * nt * 0.55f, -nt * 0.35f, -0.03f), 0.024f, 0.020f, chest, 0.022f, r.Neck));
            }
            else
            {
                var way = n1 - n0; var bow = Statue.Unit(V(0, -way.z, way.y), Vector3.back); if (bow.z > 0) bow = -bow; b.Arch = Curve(7, t => Vector3.Lerp(nb + V(0, D * 0.25f, -0.02f), n1 + V(0, -0.004f, -0.018f), t) - bow * (0.18f * f.Neck * Sn(t * 6.2832f * 0.92f) * (1 - 0.3f * t)) + V(0, 0, 0)); for (int i = 0; i < 7; i++) { float t0 = i / 7f, t1 = (i + 1) / 7f; float Th(float t) => Mathf.Lerp(D * 0.66f, nt, (float)Math.Pow(t, 0.62f)); int bone = i == 0 ? chest : r.Neck; B.Add(Cone(b.Arch[i], b.Arch[i + 1], Th(t0), Th(t1), bone, 0.035f, r.Neck, 0.86f)); if (i > 0) B.Add(Ball(b.Arch[i] + Statue.Unit(V(0, b.Arch[i + 1].z - b.Arch[i].z, b.Arch[i].y - b.Arch[i + 1].y), Vector3.up) * Th(t0) * 0.90f, V(0.012f, 0.016f, 0.020f) * (0.6f + 0.4f * bony), r.Neck, 0.020f)); } foreach (float m in new[] { -1f, 1 }) { B.Add(Cone(V(m * W * 0.55f, y, L * 0.80f), b.Arch[5] + V(m * nt * 0.72f, 0, 0.02f), 0.026f, 0.016f, chest, 0.022f, r.Neck)); B.Add(Cone(b.Arch[2] + V(m * nt * 0.5f, 0, nt * 0.95f), n1 + V(m * nt * 0.35f, -nt * 0.7f, -0.01f), 0.016f, 0.014f, r.Neck, 0.018f)); }
            }
            r.Legs = new Leg[4]; for (int i = f.Two ? 2 : 0; i < 4; i++) if (f.Low) BsSprawl(b, f, p, i, y); else BsLimb(b, f, p, i, y); if (f.Two) { r.Legs = new[] { r.Legs[2], r.Legs[3] }; r.Legs[0].Phase = 0; r.Legs[1].Phase = 0.5f; }
            b.Head = new Seat(n1 + V(0, -0.030f * f.Head, -0.004f), Turn.Nod(0.05f), 1.30f * f.Head); return b;
        }

        /// <summary>One leg that stands under the body. Two bones: the front one bends at the elbow, the hind one at the hock; the knee between is part of the thigh.</summary>
        private static void BsLimb(BsBody b, BsForm f, Part p, int i, float y)
        {
            var B = p.Lumps; var r = b.R; bool front = i < 2; float m = i % 2 == 0 ? 1 : -1, W = b.Wide, D = b.Deep, H = b.H, L = b.L, q = f.Limb, P = f.Paw, hz = front ? L * 0.66f : f.Two ? -L * 0.12f : -L * 0.66f, out_ = f.Splay * m;
            if (front)
            {
                Vector3 a = V(m * W * 0.84f, y - D * 0.10f, hz + 0.010f), k = V(m * W * 0.92f + out_ * 0.5f, H * 0.76f, hz - 0.052f), w = V(m * W * 0.84f + out_, H * 0.27f, hz + 0.012f), e = V(m * W * 0.88f + out_, P * 0.74f, hz + 0.030f); int A = r.Bone(a, b.Chest), K = r.Bone(k, A), F = r.Bone(e, K); r.Legs[i] = new Leg { Hip = A, Knee = K, Foot = F, Home = e, Pole = V(0, 0, -1), Phase = i == 0 ? 0 : 0.5f };
                // the blade slides with the leg; upper arm, its muscle behind, the elbow's point
                B.Add(Cone(V(m * W * 0.42f, b.Withers.y - D * 0.10f, hz - L * 0.16f), a, q * 0.62f, q * 0.95f, b.Chest, 0.030f, A, 0.62f)); B.Add(Cone(V(m * W * 0.40f, b.Withers.y - D * 0.06f, hz - L * 0.20f), a + V(m * 0.012f, 0.01f, 0), q * 0.24f, q * 0.26f, b.Chest, 0.018f, A)); B.Add(Cone(a, k, q * 1.12f, q * 0.80f, A, 0.028f, -1, 0.82f)); B.Add(Ball(Vector3.Lerp(a, k, 0.45f) + V(m * 0.006f, 0.012f, -0.042f), V(q * 0.66f, q * 1.45f, q * 0.95f), A, 0.022f, Turn.Nod(0.35f))); B.Add(Ball(a + V(m * 0.004f, -0.008f, 0.026f), V(q * 0.72f, q * 1.1f, q * 0.66f), A, 0.020f)); B.Add(Ball(k + V(0, 0.012f, -0.014f), Vector3.one * q * 0.46f, K, 0.014f));
                B.Add(Cone(k, w, q * 0.74f, q * 0.40f, K, 0.018f, -1, 0.85f)); B.Add(Ball(Vector3.Lerp(k, w, 0.24f) + V(m * 0.006f, 0, 0.012f), V(q * 0.50f, q * 1.35f, q * 0.52f), K, 0.016f)); B.Add(Cone(Vector3.Lerp(k, w, 0.3f) - V(0, 0, 0.016f), w - V(0, -0.012f, 0.016f), q * 0.26f, q * 0.17f, K, 0.010f)); B.Add(Ball(w, V(q * 0.46f, q * 0.52f, q * 0.48f), K, 0.012f)); B.Add(Cone(w, e + V(0, P * 0.25f, -0.006f), q * 0.38f, q * 0.44f, K, 0.014f)); if (!f.Hoof) Spike(b.S, b.Claw, w - V(m * q * 0.30f, 0.016f, 0.012f), w - V(m * q * 0.40f, 0.034f, 0.004f), w - V(m * q * 0.34f, 0.050f, -0.010f), q * 0.13f, K, 3, 5); BsPaw(b, f, p, e, m, F);
            }
            else
            {
                Vector3 a = V(m * W * 0.70f, y + D * 0.10f, hz), t = V(m * W * 1.02f + out_ * 0.6f, H * 0.80f, hz + 0.088f), k = V(m * W * 0.92f + out_, H * 0.37f, hz - 0.082f), e = V(m * W * 0.94f + out_, P * 0.74f, hz - 0.040f); int A = r.Bone(a, 0), K = r.Bone(k, A), F = r.Bone(e, K); r.Legs[i] = new Leg { Hip = A, Knee = K, Foot = F, Home = e, Pole = V(0, 0, -1), Phase = i == 2 ? 0.42f : 0.92f };
                float u = f.Rump; B.Add(Cone(a, t, q * 1.72f * u, q * 1.02f, A, 0.036f, -1, 0.66f)); B.Add(Cone(a + V(m * 0.010f, -0.012f, -0.050f), Vector3.Lerp(t, k, 0.50f) + V(0, 0.010f, -0.012f), q * 1.30f * u, q * 0.52f, A, 0.026f, -1, 0.66f)); B.Add(Ball(Vector3.Lerp(a, t, 0.55f) + V(m * 0.022f, 0.006f, -0.006f), V(q * 0.62f, q * 1.75f, q * 1.05f) * u, A, 0.020f, Turn.Nod(-0.55f))); B.Add(Ball(t + V(0, 0.006f, 0.008f), V(q * 0.56f, q * 0.66f, q * 0.56f), A, 0.016f)); // thigh, ham, the kneecap
                B.Add(Cone(t, k, q * 0.78f, q * 0.36f, A, 0.018f, -1, 0.85f)); B.Add(Ball(Vector3.Lerp(t, k, 0.30f) + V(m * 0.006f, 0, -0.012f), V(q * 0.52f, q * 1.15f, q * 0.64f), A, 0.016f, Turn.Nod(0.8f))); B.Add(Cone(Vector3.Lerp(t, k, 0.42f) + V(0, 0.010f, -0.026f), k + V(0, 0.018f, -0.022f), q * 0.24f, q * 0.17f, A, 0.007f)); B.Add(Ball(k + V(0, 0.012f, -0.018f), V(q * 0.34f, q * 0.42f, q * 0.36f), K, 0.009f)); B.Add(Cone(k, e + V(0, P * 0.25f, -0.008f), q * 0.40f, q * 0.42f, K, 0.013f, -1, 0.9f)); BsPaw(b, f, p, e, m, F); // the tendon stands off the shank, the heel's point
            }
        }

        /// <summary>A leg set out to the side: lizards, crocodiles, tortoises.</summary>
        private static void BsSprawl(BsBody b, BsForm f, Part p, int i, float y)
        {
            var B = p.Lumps; var r = b.R; bool front = i < 2; float m = i % 2 == 0 ? 1 : -1, W = b.Wide, D = b.Deep, H = b.H, L = b.L, q = f.Limb, P = f.Paw, hz = front ? L * 0.60f : -L * 0.62f; Vector3 a = V(m * W * 0.80f, y - D * 0.15f, hz), e = V(m * (W * 1.30f + H * 0.62f), P * 0.62f, hz + (front ? 0.045f : -0.010f)), k = V(m * (W * 1.20f + H * 0.42f), H * 0.92f, hz + (front ? -0.045f : 0.030f)); int A = r.Bone(a, front ? b.Chest : 0), K = r.Bone(k, A), F = r.Bone(e, K); r.Legs[i] = new Leg { Hip = A, Knee = K, Foot = F, Home = e, Pole = V(m, 1, 0), Phase = i == 0 || i == 3 ? 0 : 0.5f, Lift = 0.7f };
            B.Add(Cone(a, k, q * 1.35f, q * 0.82f, A, 0.030f, -1, 0.9f)); B.Add(Ball(Vector3.Lerp(a, k, 0.45f) + V(0, 0.012f, front ? -0.012f : 0.012f), V(q * 1.35f, q * 0.80f, q * 0.95f), A, 0.022f, Turn.Roll(m * 0.25f))); B.Add(Ball(k + V(0, 0.004f, 0), Vector3.one * q * 0.62f, K, 0.014f)); B.Add(Cone(k, e + V(0, P * 0.3f, 0), q * 0.80f, q * 0.52f, K, 0.016f)); B.Add(Ball(Vector3.Lerp(k, e, 0.30f) + V(m * 0.008f, 0, 0), V(q * 0.60f, q * 1.0f, q * 0.70f), K, 0.014f)); BsPaw(b, f, p, e, m, F, front ? 0.35f : 0.65f);
        }

        /// <summary>Four toes that spread, each with its knuckle and its own claw; or a hoof.</summary>
        private static void BsPaw(BsBody b, BsForm f, Part p, Vector3 e, float m, int F, float turned = 0.06f)
        {
            float P = f.Paw; var B = p.Lumps; var t = Turn.Yaw(m * turned); B.Add(Cut(Box(V(e.x, -0.05f, e.z), V(0.24f, 0.05f, 0.30f), 0.001f, F), 0.002f)); if (f.Hoof) { B.Add(Ball(e + V(0, P * 0.35f, -P * 0.1f), V(P * 0.62f, P * 0.42f, P * 0.66f), F, 0.012f)); foreach (float x in new[] { -1f, 1 }) b.S.Loft(b.Claw, new[] { e + V(x * P * 0.10f, P * 0.35f, 0), e + V(x * P * 0.16f, -P * 0.20f, P * 0.18f), e + V(x * P * 0.20f, -P * 0.74f, P * 0.36f) }, u => new Vector2(0.46f + 0.16f * u, 0.74f + 0.24f * u) * P, Statue.Circle10, Vector3.right, One(F), false, 140, 0, (byte)(110 + 60 * (x + 1) / 2)); return; }
            B.Add(Ball(e + t * V(0, P * 0.02f, P * 0.22f), V(P * 0.70f, P * 0.52f, P * 0.86f), F, 0.012f, t)); int n = f.Toe < 1 ? 3 : 4; for (int j = 0; j < n; j++) { float u = (j - (n - 1) / 2f) / ((n - 1) / 2f), l = P * (1 - 0.16f * u * u) * f.Toe; var d = t * Statue.Unit(V(u * 0.46f, 0, 1), Vector3.forward); var k0 = e + t * V(u * P * 0.60f, -P * 0.05f, P * 0.52f); var k1 = k0 + d * l * 0.50f + V(0, P * 0.16f, 0); var k2 = k1 + d * l * 0.46f - V(0, P * 0.42f, 0); B.Add(Cone(k0, k1, P * 0.26f, P * 0.27f, F, 0.007f)); B.Add(Cone(k1, k2, P * 0.27f, P * 0.20f, F, 0.005f)); Spike(b.S, b.Claw, k2 - d * P * 0.10f + V(0, P * 0.08f, 0), k2 + d * P * 0.42f + V(0, P * 0.26f, 0), k2 + d * P * (0.80f * f.Toe) - V(0, P * 0.24f, 0), P * 0.155f, F, 5, 6); }
        }

        /// <summary>A tail along a line, of bone and hide.</summary>
        private static List<Vector3> BsTail(BsBody b, int slot, Vector3 at, Func<float, Vector3> way, float thick, int cells, float end = 0.12f, int n = 6, Func<float, float, float> tint = null, float ridge = 0)
        {
            var line = Curve(12, t => at + way(t)); b.R.Tail = Bones(b.R, line, n, 0); Tube(b.S, slot, Curve(26, t => Line(line, t)), _ => V(0, 1, -0.2f), (t, a) => thick * (1.04f - (1 - end) * Mathf.Pow(t, 0.85f)) * (1 + ridge * (float)Math.Pow(Math.Max(0, Cs(a)), 8)), 12, cells, Chain(0, b.R.Tail), tint ?? ((t, a) => 0.5f), (t, a) => 0.4f * Smooth(0.2f, 1, Cs(a))); return line;
        }

        /// <summary>A wolf's head with its lips drawn back: wrinkles on the muzzle, gums, teeth that no two are alike, ears laid back and torn.</summary>
        private static void BsWolfHead(BsBody b, float gape = 1, float snout = 1, float tear = 1, bool ears = true, float skull = 0)
        {
            var s = b.S; Seat f = b.Head; int H = b.R.Head, J = b.R.Jaw; var p = s.Add(b.Hide, 0.0052f * f.S); p.Dear = true; p.Rough = 0.0014f; p.RoughSize = 110; p.Tint = (v, g) => { var q = f.Back(v); return Mathf.Lerp(0.5f, 0.16f, Smooth(0.070f, 0.120f, q.z) * Smooth(0.062f, 0.030f, q.y)); }; var L = p.Lumps; float l = 0.150f * snout, o = 0.062f * gape; Vector3 T(float u) => V(0, -0.012f - o * u, l * 0.92f * u); // T: along the lower jaw
            L.Add(B(f, 0, 0.050f, -0.012f, 0.050f, 0.044f, 0.062f, H)); L.Add(C(f, V(0, 0.092f, -0.052f), V(0, 0.080f, 0.026f), 0.0085f, 0.0060f, H, 0.014f)); L.Add(C(f, V(0, 0.038f, 0.036f), V(0, 0.026f, l), 0.0310f, 0.0165f, H, 0.024f, -1, 1.05f)); L.Add(C(f, V(0, 0.058f, 0.046f), V(0, 0.040f, l), 0.0120f, 0.0090f, H, 0.012f)); L.Add(C(f, T(-0.05f), T(1), 0.0230f, 0.0090f, J, 0.010f, -1, 1.25f)); L.Add(Cut(C(f, V(0, -0.006f, 0.030f), V(0, -0.006f, l + 0.02f), 0.0190f, 0.0125f, H), 0.004f * f.S));
            foreach (float m in new[] { -1f, 1 })
            {
                L.Add(B(f, m * 0.038f, 0.020f, -0.002f, 0.022f, 0.036f, 0.038f, H, 0.018f)); L.Add(C(f, V(m * 0.053f, 0.034f, -0.004f), V(m * 0.030f, 0.028f, 0.070f), 0.0100f, 0.0085f, H, 0.009f)); L.Add(C(f, V(m * 0.008f, 0.064f, 0.062f), V(m * 0.049f, 0.080f, 0.020f), 0.0115f, 0.0095f, H, 0.009f)); L.Add(Cut(B(f, m * 0.0330f, 0.0510f, 0.0640f, 0.0165f, 0.0090f, 0.0180f, H, 0, Turn.Roll(m * 0.42f)), 0.006f * f.S)); L.Add(Cut(B(f, m * 0.050f, 0.052f, 0.012f, 0.012f, 0.014f, 0.022f, H), 0.012f * f.S));
                L.Add(C(f, V(m * 0.0165f, 0.0165f, l - 0.006f), V(m * 0.0320f, 0.0060f, 0.046f), 0.0068f, 0.0085f, H, 0.006f)); L.Add(C(f, V(m * 0.0320f, 0.0060f, 0.046f), V(m * 0.0360f, -0.014f, 0.018f), 0.0085f, 0.0070f, H, 0.008f)); L.Add(C(f, V(m * 0.026f, -0.006f, 0.004f), V(m * 0.0105f, T(0.96f).y + 0.004f, T(0.96f).z), 0.0110f, 0.0062f, J, 0.006f)); for (int i = 0; i < 4; i++) { float z = 0.080f * snout + 0.0165f * i; L.Add(C(f, V(m * 0.003f, 0.0555f - 0.0040f * i, z), V(m * (0.0270f - 0.0022f * i), 0.0290f - 0.0020f * i, z - 0.012f), 0.0040f, 0.0036f, H, 0.0045f)); } // the snarl's folds
                L.Add(Cut(B(f, m * 0.0085f, 0.0330f, l + 0.016f, 0.0036f, 0.0044f, 0.010f, H), 0.002f * f.S));
                if (ears) { float x = m, torn = m > 0 ? tear : 0.4f * tear; L.Add(C(f, V(m * 0.037f, 0.078f, -0.024f), V(m * 0.075f, 0.128f, -0.094f), 0.0220f, 0.0030f, H, 0.010f, -1, 0.42f, V(m * 0.75f, 0.2f, 0.7f))); L.Add(Cut(C(f, V(m * 0.049f, 0.084f, -0.018f), V(m * 0.079f, 0.122f, -0.078f), 0.0115f, 0.0024f, H), 0.005f * f.S)); if (torn > 0.5f) { L.Add(Cut(B(f, m * 0.082f, 0.108f, -0.066f, 0.014f, 0.0085f, 0.011f, H, 0, Turn.Roll(0.6f)), 0.001f)); L.Add(Cut(B(f, m * 0.055f, 0.121f, -0.078f, 0.007f, 0.011f, 0.006f, H), 0.001f)); } }
                // gums, and what grows from them
                { float x = m; s.Loft(b.Mouth, Curve(8, t => f.P(x * Mathf.Lerp(0.0130f, 0.0265f, t), 0.0050f - 0.004f * t, Mathf.Lerp(l - 0.004f, 0.046f, t))), t => new Vector2(0.0050f, 0.0062f) * f.S, Statue.Circle6, Vector3.up, One(H), false); s.Loft(b.Mouth, Curve(8, t => { var q = T(0.98f - 0.66f * t); return f.P(x * Mathf.Lerp(0.0080f, 0.0220f, t), q.y + 0.0085f, q.z); }), t => new Vector2(0.0044f, 0.0056f) * f.S, Statue.Circle6, Vector3.up, One(J), false); }
                BsTooth(b, f, m * 0.0150f, 0.003f, l - 0.010f, -0.041f, 0.0064f, H, m * 0.003f, 0.006f, 0.08f); { var q = T(0.90f); BsTooth(b, f, m * 0.0110f, q.y + 0.010f, q.z, 0.034f, 0.0056f, J, m * 0.004f, 0.005f, 0.08f); } for (int i = 0; i < 2; i++) { BsTooth(b, f, m * (0.0030f + 0.0052f * i), 0.004f, l + 0.004f - 0.002f * i, -0.0110f, 0.0031f, H); var q = T(0.99f); BsTooth(b, f, m * (0.0026f + 0.0042f * i), q.y + 0.008f, q.z - 0.001f * i, 0.0095f, 0.0027f, J); }
                for (int i = 0; i < 5; i++) { float t = i / 4f; BsTooth(b, f, m * Mathf.Lerp(0.0185f, 0.0275f, t), 0.0015f - 0.003f * t, Mathf.Lerp(l - 0.030f, 0.052f, t), -0.0150f - 0.006f * (i == 3 ? 1 : 0), 0.0050f, H, m * 0.002f); var q = T(0.76f - 0.42f * t); BsTooth(b, f, m * Mathf.Lerp(0.0135f, 0.0215f, t), q.y + 0.011f, q.z, 0.0140f, 0.0044f, J, m * 0.002f); }
                // an eye deep under its brow
                var c0 = V(m * 0.0310f, 0.0500f, 0.0500f); var front = Turn.Yaw(m * 0.22f) * V(0, 0, 0.0125f); L.Add(B(f, c0.x, c0.y, c0.z, 0.0122f, 0.0118f, 0.0118f, H, 0.0045f)); L.Add(Cut(B(f, c0.x + front.x, c0.y - 0.001f, c0.z + front.z, 0.0108f, 0.0056f, 0.0118f, H, 0, Turn.Yaw(m * 0.22f) * Turn.Roll(m * 0.38f)), 0.0014f * f.S)); Orb(s, b.Eye, f.P(c0.x, c0.y, c0.z), 0.0102f * f.S, f.D(m * 0.20f, -0.05f, 1), f.D(-m * 0.4f, 1, 0), H);
                if (gape > 0.7f) { var q = T(0.80f); BsDrool(b, f.P(m * 0.0125f, q.y + 0.002f, q.z), 0.040f * f.S * b.Any(0.6f, 1.5f), 0.0022f * f.S, J); if (m > 0) BsDrool(b, f.P(m * 0.0160f, 0.000f, l - 0.040f), 0.055f * f.S, 0.0020f * f.S, H); }
            }
            { var n = s.Add(b.Dark, 0.0050f * f.S); n.Lumps.Add(B(f, 0, 0.0350f, l + 0.010f, 0.0125f, 0.0100f, 0.0095f, H)); n.Lumps.Add(Cut(B(f, 0, 0.0270f, l + 0.020f, 0.0014f, 0.0080f, 0.0060f, H), 0.002f)); foreach (float m in new[] { -1f, 1 }) n.Lumps.Add(Cut(B(f, m * 0.0070f, 0.0350f, l + 0.020f, 0.0036f, 0.0040f, 0.0080f, H), 0.002f)); } // the nose
            { var i0 = s.Add(b.Mouth, 0.0070f * f.S); i0.Shy = i0.Shown = true; i0.Lumps.Add(C(f, V(0, -0.002f, 0.010f), V(0, 0.006f, l - 0.020f), 0.0215f, 0.0110f, H)); i0.Lumps.Add(C(f, V(0, -0.012f, 0.004f), T(0.86f) + V(0, 0.001f, 0), 0.0180f, 0.0080f, J)); s.Loft(b.Mouth, Curve(9, t => { var q = T(0.15f + 0.95f * t); return f.P(0.010f * Sn(t * 3.4f), q.y + 0.012f + 0.010f * Sn(t * 3.1f) - 0.030f * t * t * t, q.z); }), t => new Vector2(0.0130f * (1.05f - 0.55f * t * t), 0.0034f) * f.S, Statue.Circle8, Vector3.right, One(J), false); }
        }

        /// <summary>The way fur lies: back along the body, down the flanks and the limbs.</summary>
        private static Vector3 BsLie(Vector3 at, Vector3 up) => V(at.x * 1.2f, -0.35f - 0.9f * Math.Abs(up.x), -1);

        private static Statue BsHound(BsForm f, Coat c, int seed, float mane, Action<BsBody> more, float shag = 1)
        {
            var b = BsFour(f, c, seed); BsWolfHead(b); float nape = b.Nape.z, wy = b.Withers.y, base_ = b.H + b.Deep * 0.5f; var tail = BsTail(b, b.Hide, b.Rump + V(0, -0.02f, -0.020f), t => V(0.03f * Sn(t * 4), -f.Tail * (0.50f * Sn(t * 1.6f) - 0.25f * t * t) * (1 - f.TailUp) + f.Tail * f.TailUp * 0.7f * t, -f.Tail * 0.82f * t), f.TailThick, 9);
            // hackles from the skull to the loins, a beard at the throat, trousers on the thighs
            float Len(Vector3 at, Vector3 up) { if (at.y < b.H * 0.52f) return 0.012f; float ridge = Smooth(0.35f, 0.95f, up.y) * Smooth(-b.L * 0.9f, b.L * 0.55f, at.z), throat = Smooth(0.2f, 0.9f, -up.y) * Smooth(b.L * 0.45f, b.L * 0.9f, at.z), ham = Smooth(0.3f, 0.9f, -up.z) * Smooth(-b.L * 0.45f, -b.L * 0.7f, at.z), ruff = Smooth(b.L * 0.55f, b.L * 0.95f, at.z); return shag * (0.020f + 0.075f * mane * ridge + 0.050f * throat * mane + 0.030f * ham + 0.040f * ruff * mane); }
            BsCoat(b, b.Skin, (int)(330 * shag), Len, BsLie, 0.034f, 0.30f); for (int i = 0; i < 46; i++) { float t = i / 45f; var on = Vector3.Lerp(b.Head.P(0, 0.085f, -0.05f), b.Withers, Math.Min(1, t * 2.2f)); if (t > 0.45f) on = Vector3.Lerp(b.Withers, b.Rump, (t - 0.45f) / 0.55f); on += V(b.Any(-0.03f, 0.03f), 0.12f, 0); if (!BsHit(b.Skin, on, Vector3.down, out var at, out var up, out int bone, 0.4f)) continue; float l = mane * b.Any(0.070f, 0.120f) * (1.1f - 0.65f * t); BsLock(b, i % 2 == 0 ? b.Fur : b.Fur2, at, up, V(on.x * 3, 0, -1), l * 1.25f, 0.034f, 0.75f, bone, (byte)b.Any(150, 230), 0.12f); }
            for (int i = 0; i < 40; i++) { float t = 0.12f + 0.86f * i / 39f, a = i * 2.4f; var at = Line(tail, t); int k = Math.Min(5, (int)(t * 6)); BsLock(b, i % 2 == 0 ? b.Fur : b.Fur2, at, V(Sn(a), Cs(a), 0), Line(tail, Math.Min(1, t + 0.05f)) - at, 0.085f * shag * (1.1f - 0.3f * t), 0.028f, 0.25f, b.R.Tail[k], 210); }
            more?.Invoke(b); return b.Fire(Math.Max(b.Head.P(0, 0.12f, 0).y, wy + 0.05f) + 0.02f, f.Long * 1.25f + f.Neck + 0.06f, 9000);
        }
    }
}
