using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What walks on eight legs: crabs, spiders, scorpions. Two crossed sets of four take turns, as they do in life.</summary>
    public static partial class Sculptor
    {
        private static float EightPhase(int i) => ((i / 2 + i % 2) % 2 * 0.5f + i / 2 * 0.05f) % 1; // left and right, front and back in turns
        /// <summary>A leg of a hard skin: a flat thigh, a thinner shank, a dark point, thorns along it.</summary>
        private static void Shank(Statue s, Rig r, int i, int shell, int dark, Vector3 hip, Vector3 knee, Vector3 foot, float thick, int thorns, int body, int seed, bool hairy = false)
        {
            int A = r.Bone(hip, body), K = r.Bone(knee, A), F = r.Bone(foot, K); var d = V(foot.x - hip.x, 0, foot.z - hip.z).normalized; r.Legs[i] = new Leg { Hip = A, Knee = K, Foot = F, Home = foot, Pole = V(d.x * 0.35f, 1, d.z * 0.35f), Phase = EightPhase(i), Lift = 1.25f };
            var over = Statue.Unit(Vector3.Cross(Vector3.Cross(knee - hip, foot - hip), knee - hip), Vector3.up); if (over.y < 0) over = -over; var mid = Vector3.Lerp(knee, foot, 0.46f) + d * 0.030f + V(0, 0.026f, 0);
            Tube(s, shell, Curve(6, t => Vector3.Lerp(hip, knee, t) + over * (0.012f * Sn(t * 3.1f))), _ => over, (t, a) => thick * (0.72f + 0.62f * Sn(0.35f + t * 2.5f)) * (1 - 0.34f * Math.Abs(Sn(a))), 8, 9, One3(A), (t, a) => 1, (t, a) => 0.35f * Smooth(0.6f, 1, Cs(a)));
            Tube(s, shell, Curve(4, t => Vector3.Lerp(knee, mid, t)), _ => over, (t, a) => thick * (0.95f - 0.32f * t + 0.16f * Sn(t * 3.1f)) * (1 - 0.28f * Math.Abs(Sn(a))), 8, 9, One3(K), (t, a) => 1, (t, a) => 0.35f * Smooth(0.6f, 1, Cs(a))); Tube(s, dark, Curve(5, t => Vector3.Lerp(mid, foot, t) + d * (0.014f * Sn(t * 3.1f))), _ => over, (t, a) => thick * 0.68f * (1.03f - t * 0.97f), 6, 6, One3(K), (t, a) => 0.9f - 0.75f * t);
            Bead(s, shell, knee, thick * 1.05f, K); for (int j = 0; j < thorns; j++) { float t = (j + 0.6f) / thorns; bool up = j % 2 == 0; var p = up ? Vector3.Lerp(hip, knee, 0.35f + 0.6f * t) : Vector3.Lerp(knee, mid, t); var o = Statue.Unit(over + d * (up ? 0.5f : -0.2f) + V(0.3f * Sn(j * 3 + i), 0, 0.3f * Cs(j * 5 + i)), over); float l = thick * (hairy ? 1.7f : 0.95f) * (0.8f + 0.4f * ((j * 3 + seed) % 3) / 2f); Spike(s, dark, p + o * thick * 0.5f, p + o * (thick * 0.6f + l * 0.6f), p + o * (thick * 0.6f + l) + d * l * 0.35f, thick * (hairy ? 0.11f : 0.24f), up ? A : K, 2, 4); }
        }
        private static Func<float, (int, int, float)> One3(int bone) => _ => (bone, bone, 0);

        private static Statue CrabOf(Coat c, int seed, bool big) => BsCrab(c, seed, (seed & 1) == 0 ? 1.45f : 1.0f, (seed & 1) == 0 ? 1.0f : 1.45f, big ? 1.2f : 0.9f);

        /// <summary>One arm with a pincer: five bones, the last but one the finger that shuts.</summary>
        private static void Pincer(Statue s, Rig r, int i, int shell, int limb, int claw, float y, float g)
        {
                float m = i == 0 ? 1 : -1; Vector3 a = V(m * 0.165f, y + 0.006f, 0.105f), e = V(m * 0.315f, y + 0.060f, 0.200f), h = V(m * 0.235f, y + 0.085f, 0.325f); int B0 = i * 5; r.Hands[B0] = r.Bone(a, 0); r.Hands[B0 + 1] = r.Bone(e, r.Hands[B0]); r.Hands[B0 + 2] = r.Bone(h, r.Hands[B0 + 1]); var way = V(-m * 0.22f, 0.02f, 1).normalized; var xs = Vector3.Cross(Vector3.up, way); int H = r.Hands[B0 + 2], D = r.Hands[B0 + 3] = r.Bone(h + (way * 0.082f + xs * (m * 0.030f)) * g, H); r.Hands[B0 + 4] = r.Bone(h + way * 0.02f + V(0, -0.012f, 0), H);
                Tube(s, limb, Curve(6, t => Vector3.Lerp(a, e, t) + V(0, 0.016f * Sn(t * 3), 0)), _ => Vector3.up, (t, an) => 0.036f * (0.75f + 0.5f * Sn(0.3f + t * 2.4f)), 8, 9, One3(r.Hands[B0]), (t, an) => 1, (t, an) => 0.3f * Cs(an)); Tube(s, limb, Curve(6, t => Vector3.Lerp(e, h + way * 0.012f, t) + V(0, 0.010f * Sn(t * 3), 0)), _ => Vector3.up, (t, an) => 0.040f * (0.85f + 0.35f * Sn(0.4f + t * 2.2f)), 8, 9, One3(r.Hands[B0 + 1]), (t, an) => 1, (t, an) => 0.3f * Cs(an)); Bead(s, limb, e, 0.040f, r.Hands[B0 + 1]);
                var pm = s.Add(shell, 0.0120f); pm.Rough = 0.0020f; pm.RoughSize = 60; pm.Tint = (q, n) => 1 - 0.8f * Smooth(0.2f, 0.9f, -n.y); var f = new Seat(h, new Turn(xs, Vector3.Cross(way, xs), way), g); pm.Lumps.Add(B(f, 0, 0, 0.056f, 0.052f, 0.046f, 0.070f, H, 0.02f)); pm.Lumps.Add(B(f, -m * 0.012f, -0.006f, 0.094f, 0.036f, 0.034f, 0.046f, H, 0.025f)); for (int j = 0; j < 4; j++) pm.Lumps.Add(B(f, m * (0.030f - 0.010f * j), 0.040f - 0.002f * j, 0.030f + 0.024f * j, 0.0110f, 0.0110f, 0.0110f, H, 0.012f));
                // the fixed finger and the one that shuts, each with blunt teeth
                float mm = m; Vector3 Fix(float t) => f.P(-mm * (0.022f - 0.004f * Sn(t * 3.1f) - 0.014f * t), -0.004f, 0.108f + 0.112f * t); Vector3 Mov(float t) => f.P(mm * (0.026f + 0.026f * Sn(t * 2.6f) - 0.030f * t * t), 0.004f, 0.092f + 0.130f * t); Tube(s, shell, Curve(8, Fix), _ => f.D(0, 1, 0), (t, an) => g * 0.0290f * (1.04f - 0.92f * t * t) * (1 - 0.15f * Math.Abs(Cs(an))), 8, 8, One3(H), (t, an) => 1 - 0.0f * t, (t, an) => 0.4f * t); Tube(s, shell, Curve(8, Mov), _ => f.D(0, 1, 0), (t, an) => g * 0.0260f * (1.04f - 0.92f * t * t) * (1 - 0.10f * Math.Abs(Cs(an))), 8, 8, One3(D), (t, an) => 1, (t, an) => 0.4f * t);
                for (int j = 0; j < 5; j++) { float t = 0.18f + 0.15f * j, w = g * 0.0085f * (1.2f - 0.6f * t); Bead(s, claw, Fix(t) + f.D(mm, 0, 0) * g * 0.022f * (1.05f - 0.8f * t * t), w, H); Bead(s, claw, Mov(t + 0.05f) - f.D(mm, 0, 0) * g * 0.020f * (1.05f - 0.8f * t * t), w, D); } Spike(s, claw, Fix(0.86f), Fix(0.95f), Fix(1.05f) + f.D(mm * 0.012f, 0, 0) * g, 0.0110f * g, H, 3, 6); Spike(s, claw, Mov(0.86f), Mov(0.95f), Mov(1.05f) - f.D(mm * 0.010f, 0, 0) * g, 0.0105f * g, D, 3, 6);
        }

        private static Statue SpiderOf(Coat c, int seed, bool queen, bool scarab)
        {
            if (scarab) return BsBeetle(c, seed, 0.8f, 1); int k = seed / 3 % 4; return BsSpider(new BsSpin { Queen = queen, Eggs = queen, Hairy = k != 3, Shape = k == 1 ? BsHind.Long : k == 3 ? BsHind.Thorned : BsHind.Round, Hind = V(0.150f, 0.130f, 0.185f) * (queen ? 1.25f : 1), Thick = k == 1 ? 0.0185f : 0.0215f, Fang = k == 2 ? 1.25f : 1 }, c, seed);
        }

        private static Statue ScorpionOf(Coat c, int seed, bool queen) => BsScorpion(new BsSting { Claw = queen ? 1.1f : 0.92f, Bulb = queen ? 1.15f : 1, Thin = (seed & 3) == 2, Hair = (seed & 1) * 0.8f }, c, seed, c.Second);
    }
}
