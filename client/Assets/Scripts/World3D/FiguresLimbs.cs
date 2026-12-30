using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>What people and beasts share: wings, tails, a snake's coils.</summary>
    public static partial class Sculptor
    {
        /// <summary>A pair of wings of two bones each: an arm with its elbow, a hand of four long fingers with skin between them, torn at the hem; or feathers: a bird's or an angel's.</summary>
        private static void WingsOf(Statue s, Rig r, int skin, int bone, Vector3 at, int body, float span, bool feathers)
        {
            r.Wings = new int[4]; var rnd = new System.Random(s.Corners.Count * 7 + (int)(span * 1000)); float Any(float x, float z) => x + (float)rnd.NextDouble() * (z - x); for (int k = 0; k < 2; k++)
            {
                float m = k == 0 ? 1 : -1; var root = M(at, m); var mid = root + V(m * span * 0.36f, span * 0.30f, -span * 0.16f); int a = r.Wings[k * 2] = r.Bone(root, body), b = r.Wings[k * 2 + 1] = r.Bone(mid, a); var tip = mid + V(m * span * 0.64f, span * 0.02f, -span * 0.30f); var elbow = root + V(m * span * 0.20f, span * 0.075f, -span * 0.20f);
                s.Loft(bone, Curve(8, t => t < 0.5f ? Vector3.Lerp(root, elbow, t * 2) : Vector3.Lerp(elbow, mid, t * 2 - 1)), t => new Vector2(0.040f + 0.020f * Sn(Math.Min(1, t * 2) * 3.1f) - 0.012f * t + 0.012f * Sn(Mathf.Clamp01(t * 2 - 1) * 2.4f), 0.040f - 0.012f * t) * span, Statue.Circle8, Vector3.forward, t => (a, b, t > 0.9f ? 0.5f : 0), false);
                if (feathers)
                {
                    s.Loft(bone, new[] { mid, Vector3.Lerp(mid, tip, 0.4f) + V(0, span * 0.03f, 0), Vector3.Lerp(mid, tip, 0.72f) }, t => Vector2.one * span * (0.026f - 0.018f * t), Statue.Circle8, Vector3.forward, One(b), false);
                    for (int row = 0; row < 4; row++) { int n = row == 0 ? 17 : 15 - row * 2; for (int i = 0; i < n; i++) { if (row == 0 && rnd.Next(9) == 0) continue; float t = (i + 0.5f) / n; bool outer = t > 0.42f; var q = outer ? Vector3.Lerp(mid, tip, (t - 0.42f) / 0.58f * 0.86f) : t < 0.21f ? Vector3.Lerp(root, elbow, t / 0.21f) : Vector3.Lerp(elbow, mid, (t - 0.21f) / 0.21f); float len = span * (0.30f + 0.50f * t) * (row == 0 ? Any(0.88f, 1.06f) : row == 1 ? 0.66f : row == 2 ? 0.42f : 0.22f), fan = 0.12f + 1.12f * t; var dir = V(m * Sn(fan) * 0.8f, -Cs(fan) * 0.75f + Any(-0.05f, 0.05f), -0.62f).normalized; var side = Vector3.Cross(dir, V(0, 0.5f, 1)).normalized; var lift = V(0, 0.004f * row, 0.011f * row) * span * 1.6f; int j = outer ? b : a; float half = span * (row == 0 ? 0.030f : 0.036f), split = rnd.Next(4) == 0 ? Any(0.55f, 0.85f) : 2; s.Sheet(skin, 2, 5, (u, v) => q + lift + dir * (len * v) + side * ((u - 0.5f) * 2 * half * (float)Math.Sqrt(Math.Max(0.004, 1 - Math.Pow(v * 1.01, 5))) * (0.62f + 0.38f * v) * (v > split && u > 0.6f ? 0.35f : 1)) + V(0, -0.12f * len * v * v, 0.016f * span * (1 - Math.Abs(u - 0.5f) * 2)), (u, v) => (j, j, 0), (u, v) => (0.60f + 0.40f * v) * (row == 0 ? 1 : 0.92f - 0.04f * row)); } }
                }
                else
                {
                    var ends = new Vector3[5]; var knuckle = new Vector3[4]; for (int i = 0; i < 5; i++) ends[i] = i == 0 ? tip : i == 4 ? root + V(m * span * 0.05f, -span * 0.34f, -span * 0.16f) : mid + V(m * span * (0.56f - 0.24f * i + 0.02f * i * i), -span * (0.12f + 0.17f * i), -span * (0.36f + 0.02f * i));
                    for (int i = 0; i < 4; i++) { var e = ends[i]; var n0 = knuckle[i] = Vector3.Lerp(mid, e, 0.46f) + V(0, span * 0.060f, span * 0.015f); float th = i == 0 ? 0.021f : 0.0155f; s.Loft(bone, new[] { mid, Vector3.Lerp(mid, n0, 0.5f) + V(0, span * 0.012f, 0), n0, Vector3.Lerp(n0, e, 0.5f) + V(0, span * 0.012f, 0), e }, q => Vector2.one * span * (th * (1.05f - 0.75f * q) + (Math.Abs(q - 0.5f) < 0.01f ? 0.006f : 0)), Statue.Circle6, Vector3.forward, One(b), false); var o = Statue.Unit(e - n0, Vector3.down); Spike(s, bone, e - o * span * 0.02f, e + o * span * 0.03f, e + o * span * 0.055f - V(0, span * 0.02f, 0), span * 0.010f, b, 3, 5); }
                    Spike(s, bone, mid - V(0, span * 0.01f, 0), mid + V(m * span * 0.03f, span * 0.075f, span * 0.030f), mid + V(m * span * 0.075f, span * 0.085f, span * 0.085f), span * 0.019f, b, 5, 6); Spike(s, bone, elbow, elbow + V(0, span * 0.02f, -span * 0.05f), elbow + V(0, span * 0.05f, -span * 0.09f), span * 0.016f, a, 3, 5); // the thumb's hook, the elbow's
                    for (int i = 0; i < 4; i++) { bool last = i == 3; Vector3 e = ends[i], f = ends[i + 1], g0 = knuckle[i], g1 = last ? Vector3.Lerp(elbow, f, 0.5f) : knuckle[i + 1]; float t0 = Any(0.2f, 0.8f), deep = Any(0.10f, 0.42f), t1 = Any(0.15f, 0.85f), deep1 = Any(0.04f, 0.18f); s.Sheet(skin, 9, 7, (u, v) =>
                    {
                        float notch = Math.Max(deep * Math.Max(0, 1 - Math.Abs(u - t0) * 9), Math.Max(deep1 * Math.Max(0, 1 - Math.Abs(u - t1) * 7), 0.035f * Math.Abs(Sn(u * 31 + i))) * (u > 0.02f && u < 0.98f ? 1 : 0)), w = v * (1 - notch), sag = Sn(u * 3.1416f); var top = last ? Vector3.Lerp(mid, elbow, u) : mid; if (last && u > 0.75f) top = Vector3.Lerp(elbow, root, (u - 0.75f) * 4 * 0.6f); Vector3 along(Vector3 g, Vector3 z) => w < 0.46f ? Vector3.Lerp(top, g, w / 0.46f) : Vector3.Lerp(g, z, (w - 0.46f) / 0.54f); var p = Vector3.Lerp(along(g0, e), along(g1, f), u); var hub = last ? Vector3.Lerp(mid, elbow, 0.5f) : mid; p = Vector3.Lerp(p, hub + (p - hub) * 0.70f, sag * w * w * 0.62f); return p + V(0, -span * 0.050f * sag * w, -span * 0.055f * sag * w);
                    }, (u, v) => last ? (b, a, Mathf.Clamp01(u * 1.6f)) : (b, b, 0), (u, v) => 0.45f + 0.55f * Math.Abs(u - 0.5f) * 2 - 0.25f * Math.Max(0, v - 0.8f)); }
                    s.Sheet(skin, 4, 3, (u, v) => Vector3.Lerp(Vector3.Lerp(root, mid, u), u < 0.5f ? Vector3.Lerp(root, elbow, u * 2) : Vector3.Lerp(elbow, mid, u * 2 - 1), v) + V(0, 0, span * 0.03f * Sn(u * 3.1416f) * (1 - v)), (u, v) => (a, b, u > 0.95f ? 0.5f : 0), (u, v) => 0.7f); // the skin before the elbow
                }
            }
        }

        private static void TailOf(Statue s, Rig r, int slot, Vector3 at, int body, float len, float thick, bool tuft = false, int tuftSlot = 0)
        {
            const int n = 5; r.Tail = new int[n]; var p = new Vector3[n + 1]; for (int i = 0; i <= n; i++) { float t = i / (float)n; p[i] = at + V(0, -len * 0.62f * (float)Math.Sin(t * 1.7f) + len * 0.30f * t * t, -len * 0.80f * t); } for (int i = 0; i < n; i++) r.Tail[i] = r.Bone(p[i], i == 0 ? body : r.Tail[i - 1]); var b = r.Tail;
            s.Loft(slot, Curve(16, t => Line(p, t)), t => Vector2.one * thick * (1.05f - 0.9f * t), Statue.Circle8, Vector3.right, t => { float k = t * n; int i = Math.Min(n - 1, (int)k); return (b[i], b[Math.Min(n - 1, i + 1)], Math.Max(0, k - i - 0.5f)); }, false); if (tuft) { var c = s.Add(tuftSlot, thick * 0.55f); c.Lumps.Add(Cone(p[n - 1], p[n] + (p[n] - p[n - 1]) * 0.4f, thick * 1.0f, thick * 0.5f, b[n - 1])); c.Rough = thick * 0.12f; c.RoughSize = 3 / thick; }
        }
        private static Vector3 Line(IList<Vector3> p, float t) // a smooth line through the points
        {
            float k = Mathf.Clamp01(t) * (p.Count - 1); int i = Math.Min(p.Count - 2, (int)k); float u = k - i; Vector3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Count - 1, i + 2)]; return 0.5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * (u * u) + (3 * b - a - 3 * c + d) * (u * u * u));
        }

        /// <summary>From the hips down a snake: medusas, djinns, nagas.</summary>
        private static void Coils(Statue s, Rig r, Kit kit, Person p, Stuff hide)
        {
            var q = new List<Vector3>(); for (int i = 0; i <= 26; i++) { float t = i / 26f, a = -1.2f + t * 8.6f, w = 0.05f + 0.165f * (float)Math.Sin(Math.Min(1, t * 1.55f) * 1.5708f) * (1 - 0.18f * t); q.Add(t < 0.16f ? Vector3.Lerp(V(0, 0.545f, 0), V(-0.02f, 0.300f, 0.055f), t / 0.16f) : V((float)Math.Sin(a) * w, 0.300f - 0.235f * Mathf.Clamp01((t - 0.16f) / 0.34f) - 0.045f * t, (float)Math.Cos(a) * w * 0.95f - 0.03f)); }
            var end = q[26]; for (int i = 1; i <= 6; i++) q.Add(end + V(0.055f * i, 0.0f + 0.006f * i * i, 0.02f * i - 0.012f * i * i)); int n = 6; r.Tail = new int[n]; for (int i = 0; i < n; i++) r.Tail[i] = r.Bone(Line(q, (i + 1f) / (n + 1)), i == 0 ? Hips : r.Tail[i - 1]); var b = r.Tail; int body = kit.Of(p.Ghost ? Stuff.Ghost : Stuff.Scale, p.Legs.Any ? p.Legs : p.Skin), belly = kit.Of(p.Ghost ? Stuff.Ghost : Stuff.Scale, p.Skin, 1.1f, 0, 2);
            Func<float, (int, int, float)> bones = t => { float k = t * (n + 1); int i = (int)k; return i <= 0 ? (Hips, b[0], Math.Max(0, k - 0.4f)) : (b[Math.Min(n - 1, i - 1)], b[Math.Min(n - 1, i)], Mathf.Clamp01(k - i)); }; Func<float, Vector2> size = t => new Vector2(0.074f * Mathf.Clamp01(1.18f - t * 1.16f) + 0.006f, 0.066f * Mathf.Clamp01(1.18f - t * 1.16f) + 0.005f) * (0.95f + 0.15f * (float)Math.Sin(Math.Min(1, t * 3) * 3.14159f));
            s.Loft(body, Curve(64, t => Line(q, t)), size, Statue.Circle(14), Vector3.right, bones, false); for (int i = 0; i < 9; i++) s.Shadow(q[Math.Min(q.Count - 1, 1 + i * 3)], 0.06f * (1.1f - i * 0.1f), Hips); if (!p.Ghost) return; // smoke rather than a tail: nothing more to show
        }
    }
}
