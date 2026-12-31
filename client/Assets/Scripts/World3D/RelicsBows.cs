using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Bows and lutes with models of their own: slots 3 and 28. Here is the bowyer's bench; the bows stand in RelicsBows*.cs.
    //   A bow's limbs lie in the plane x 0: up and down along y, its back toward +z, the string behind it. The arrow lies at the grip's side, x below 0: that side looks up in our own hand.
    //   Bone 0 is the bow and bends by how far a corner is from its middle (Held3D.shader), bone 1 the middle of the string, bone 2 the arrow. A string has two rings and no more: one that goes with the
    //   limb, one with the nock; so its ends stay tied however far the limbs bend.
    public static partial class Sculptor
    {
        /// <summary>A bow in the making. Upper and lower limb are smooth lines through a few places (y, z), from the grip to the tip; the lower one is the upper one's mirror if it is not given.</summary>
        private sealed class BwBow
        {
            public readonly Forge G; private readonly Vector3[] up, down; public Vector3 Nock; public float Tie = 0.965f; public bool Whole = true; private float shaft = 0.545f; /// <summary>How long the arrow is without the piece that must show beyond our own hand when the bow is drawn.</summary>
            public float Shaft { get => shaft; set => shaft = value + 0.045f; }
            private readonly bool straight; /* corners stay corners */ public BwBow(Forge g, float[] upper, float[] lower = null, bool straight = false) { G = g; this.straight = straight; up = Pairs(upper, 1); down = Pairs(lower ?? upper, -1); Vector3 a = P(Tie, 1), b = P(Tie, -1); Nock = V(-0.013f, 0.018f, (a.z + b.z) / 2); }
            private static Vector3[] Pairs(float[] f, float m) { var o = new Vector3[f.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = V(0, f[i * 2] * m, f[i * 2 + 1]); return o; }
            /// <summary>A place on a limb: t from the grip, 0, to the tip, 1; m: 1 the upper, -1 the lower. x: sideways; off: out from its back, or in toward the string.</summary>
            public Vector3 P(float t, float m, float x = 0, float off = 0) { var q = At(m > 0 ? up : down, t); return x == 0 && off == 0 ? q : q + V(x, 0, 0) + N(t, m) * off; }
            public Vector3 D(float t, float m) { var l = m > 0 ? up : down; return Statue.Unit(At(l, Math.Min(1, t + 0.01f)) - At(l, Math.Max(0, t - 0.01f)), V(0, m, 0)); }
            private Vector3 At(Vector3[] l, float t) { if (!straight) return BwThrough(l, t); float x = Mathf.Clamp01(t) * (l.Length - 1); int i = Math.Min(l.Length - 2, (int)x); return Vector3.Lerp(l[i], l[i + 1], x - i); }
            /// <summary>Out from the back of a limb.</summary>
            public Vector3 N(float t, float m) { var d = D(t, m); return V(0, -d.z * m, d.y * m); }
            public List<Vector3> Way(float m, float from = 0, float to = 1, int n = 26, float x = 0, float off = 0) => Curve(G.N(n), t => P(Mathf.Lerp(from, to, t), m, x, off)); public List<Vector3> Way(float m, float from, float to, int n, Func<float, Vector2> at) => Curve(G.N(n), t => { float q = Mathf.Lerp(from, to, t); var o = at(q); return P(q, m, o.x, o.y); });
            /// <summary>A limb's wood: half its width and half its depth along the way.</summary>
            public void Limb(int slot, float m, Func<float, Vector2> size, Vector2[] section = null, bool sharp = false, float from = 0, float to = 1, int n = 26, byte edge = 150) { G.Loft(slot, Way(m, from, to, n), t => size(Mathf.Lerp(from, to, t)), section ?? Statue.Circle(G.Fine ? 12 : 6), Vector3.right, sharp, edge); }
            /// <summary>A ring round a limb.</summary>
            public void Band(int slot, float t, float m, Vector2 r, float high = 0.006f, bool sharp = false) { Vector3 p = P(t, m), d = D(t, m); G.Loft(slot, new[] { p - d * high, p - d * high * 0.7f, p + d * high * 0.7f, p + d * high }, q => r * (q < 0.1f || q > 0.9f ? 0.86f : 1), Statue.Circle(G.Fine ? 14 : 6), Vector3.right, sharp, 170); }
            /// <summary>The string from tip to tip over the nock, and the thread wound round its middle. Two: how far apart, for a second string beside it.</summary>
            public void String(int slot, float r = 0.0015f, int serving = -1, Vector3? upper = null, Vector3? lower = null)
            {
                var s = G.S; if (G.Length == 0) G.Length = 2 * Math.Max(Math.Abs(P(Tie, 1).y), Math.Abs(P(Tie, -1).y)) / 0.964f; if (Whole) { s.Rig.Joint[1] = Nock; s.Rig.Joint[2] = Nock; } var o = G.Fine ? Statue.Circle6 : Statue.Edge4; if (!G.Fine) r = Math.Max(r, 0.0021f);
                foreach (float m in new[] { -1f, 1 }) { var tip = m > 0 ? upper ?? P(Tie, 1) : lower ?? P(Tie, -1); s.Loft(slot, new[] { tip, Nock }, t => Vector2.one * r, o, Vector3.right, t => (0, 1, t), false); }
                if (serving >= 0 && G.Fine) s.Loft(serving, new[] { Nock - V(0, 0.024f, 0), Nock - V(0, 0.012f, 0), Nock + V(0, 0.012f, 0), Nock + V(0, 0.024f, 0) }, t => Vector2.one * r * 1.75f, Statue.Circle6, Vector3.right, t => (1, 1, 0), false);
            }
            /// <summary>Loops of string round a tip.</summary>
            public void Knots(int slot, float r, int turns = 4, float t = -1) { if (!G.Fine) return; if (t < 0) t = Tie; foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < turns; i++) { float q = t - i * 0.009f; BwHoop(G, slot, P(q, m), D(q, m), r * (1 + 0.1f * i), 0.0014f, 1, 12); } }
            /// <summary>The arrow: bone 2. head: what is at its tip, given the place where it begins; without it a broad steel head. How long it is all together: Shaft.</summary>
            public void Arrow(int shaft, int tip, int fin, Action<Vector3> head = null, float r = 0.0042f, float fins = 0.085f, float high = 0.020f, int many = 3, int cord = -1)
            {
                int was = G.Bone; G.Bone = 2; var n = Nock; float len = G.Fine ? Shaft : 0.44f, neck = len - 0.075f; if (!G.Fine) r = Math.Max(r, 0.0040f); if (shaft >= 0) G.Tube(shaft, n - V(0, 0, 0.004f), n + V(0, 0, neck + 0.004f), r, r * 0.92f, 8);
                if (head != null) head(n + V(0, 0, neck)); else G.Loft(tip, new[] { n + V(0, 0, neck - 0.012f), n + V(0, 0, neck + 0.004f), n + V(0, 0, neck + 0.018f), n + V(0, 0, len) }, t => new Vector2(t < 0.1f ? r * 1.2f : t < 0.4f ? r * 1.4f : t < 0.7f ? 0.0165f : 0.0004f, t < 0.4f ? r * 1.3f : t < 0.7f ? 0.0046f : 0.0004f), Statue.Edge4, Vector3.up, true, 180);
                if (fin >= 0) for (int i = 0; i < many; i++) { float a = i * Tau / many + (many == 3 ? 0 : 0.785f); var side = V(Sn(a), Cs(a), 0); var o = n; G.Sheet(fin, G.Fine ? 2 : 1, G.Fine ? 8 : 3, (u, v) => o + V(0, 0, 0.014f + fins * v - 0.014f * u * (1 - v)) + side * (r + u * high * (v < 0.12f ? 0.75f + 2 * v : Sure.Powf(1.0001f - v, 0.6f) * 1.09f)), (u, v) => 0.80f + 0.20f * Sn(v * 60 + u * 9)); }
                if (cord >= 0 && G.Fine) { foreach (float z in new[] { 0.010f, 0.018f + fins }) G.Wrap(cord, n + V(0, 0, z), n + V(0, 0, z + 0.009f), r * 1.05f, 5, 0.0011f, 0.0011f); } G.Bone = was;
            }
            /// <summary>What hangs on the arrow, or is one.</summary>
            public void OnArrow(Action<Vector3> make) { int was = G.Bone; G.Bone = 2; make(Nock); G.Bone = was; }
            public void OnString(Action<Vector3> make) { int was = G.Bone; G.Bone = 1; make(Nock); G.Bone = was; }
            public void Both(Action<float> make) { make(1); make(-1); }
            /// <summary>The last word: somebody's across the field is smaller, as all their weapons are.</summary>
            public void Done() { if (!Own) BwFit(G, Over, Guard, Style >= 0 ? Style : G.Seed / 5 % 4, Ahead, Alone); if (!G.Fine) BwShrink(G, 0.86f); }
            /// <summary>How it meets the hand: see BwFit. Own: it has seen to that itself.</summary>
            public float Over; public int Guard = -1, Style = -1; public bool Own, Ahead, Alone; /* Ahead: a guard although nothing had to move; Alone: only what is right before the grip moves, not what touches it */
        }

        /// <summary>A smooth line through places.</summary>
        private static Vector3 BwThrough(Vector3[] p, float t) { float x = Mathf.Clamp01(t) * (p.Length - 1); int i = Math.Min(p.Length - 2, (int)x); float q = x - i; Vector3 a = i > 0 ? p[i - 1] : p[0] * 2 - p[1], b = p[i], c = p[i + 1], d = i + 2 < p.Length ? p[i + 2] : c * 2 - b; return (b * 2 + (c - a) * q + (a * 2 - b * 5 + c * 4 - d) * (q * q) + (b * 3 - a - c * 3 + d) * (q * q * q)) * 0.5f; }
        private static List<Vector3> BwLine(Forge g, int n, params Vector3[] p) => Curve(g.N(n), t => BwThrough(p, t));
        /// <summary>All that is made so far grows away from the top of the hand: for the guns, whose grip, made after it, stays as the hand wants it.</summary>
        private static Vector3 BwBig(Vector3 p, float k, float up) => V(p.x * k, 0.030f + (p.y - 0.030f) * k + up, p.z * k);
        private static void BwGrow(Forge g, float k, float up) { var s = g.S; for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; c.At = BwBig(c.At, k, up); s.Corners[i] = c; } }
        private static void BwShrink(Forge g, float k)
        {
            var s = g.S; for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; c.At *= k; s.Corners[i] = c; } for (int i = 0; i < 3; i++) s.Rig.Joint[i] *= k; g.Length *= k;
            foreach (var p in s.Parts) { p.Cell *= k; p.Rough *= k; p.RoughSize /= k; for (int i = 0; i < p.Lumps.Count; i++) { var l = p.Lumps[i]; l.A *= k; l.B *= k; l.Ra *= k; l.Rb *= k; l.K *= k; l.Round *= k; l.Deep *= k; if (l.Kind != Lump.Kinds.Cone) l.Size *= k; p.Lumps[i] = l; } }
        }
        /// <summary>A crossbow's stock: along z under the bolt, which lies on its side x below 0; size: half its width in x and y on the way from the butt to the nose. A groove for the bolt.</summary>
        private static void BwTiller(Forge g, int wood, int groove, float back, float front, Func<float, Vector2> size, float bend = 0, bool sharp = true) { var o = new[] { new Vector2(-0.80f, -1), new Vector2(0.75f, -1), new Vector2(1, -0.6f), new Vector2(1, 0.6f), new Vector2(0.75f, 1), new Vector2(-0.80f, 1), new Vector2(-1, 0.75f), new Vector2(-1, -0.75f) }; Vector3 At(float t) => V(0.0045f + bend * (1 - t) * (1 - t), 0.018f, Mathf.Lerp(back, front, t)); g.Loft(wood, Curve(g.N(18), At), size, o, Vector3.right, sharp, 170); if (groove >= 0) { float from = 0.45f; g.Loft(groove, Curve(g.N(4), t => At(Mathf.Lerp(from, 0.995f, t)) - V(size(Mathf.Lerp(from, 1, t)).x - 0.0004f, 0, 0)), t => new Vector2(0.0011f, 0.0030f), Statue.Square, Vector3.right, true, 160); } }
        /// <summary>A flat piece of any outline that its middle sees whole (stars, hearts, flakes): unlike Plate its faces are fans from the middle. n: where it looks; up: where the outline's y points.</summary>
        private static void BwSlab(Forge g, int slot, Vector3 at, Vector3 n, Vector3 up, Vector2[] outline, float thick, float bevel = 0.80f, int rim = -1)
        {
            n = Statue.Unit(n, Vector3.right); var x = Statue.Unit(Vector3.Cross(up, n), Vector3.forward); var z = new[] { -1f, -0.98f, -0.45f, 0.45f, 0.98f, 1f }; int[] sides = null; if (rim >= 0) { g.S.Loft(rim, new[] { at - n * thick * 0.98f, at - n * thick * 0.45f, at + n * thick * 0.45f, at + n * thick * 0.98f }, t => Vector2.one * (t < 0.1f || t > 0.9f ? bevel : 1), outline, x, One(g.Bone), true, 180, 0, 255, sides); }
            if (rim >= 0) { foreach (float m in new[] { -1f, 1 }) g.S.Loft(slot, new[] { at + n * (m * thick * 0.96f), at + n * (m * thick * 0.985f), at + n * (m * thick) }, t => Vector2.one * (t < 0.6f ? bevel * 0.995f : 0.001f), outline, x * m, One(g.Bone), true, 160); return; }
            var line = new Vector3[6]; for (int i = 0; i < 6; i++) line[i] = at + n * (thick * z[i]); g.S.Loft(slot, line, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.001f : t < 0.3f || t > 0.7f ? bevel : 1), outline, x, One(g.Bone), true, 170);
        }
        /// <summary>A vine that keeps to its limb. flat: how far it stands off at the sides, as a part of how far before and behind.</summary>
        private static void BwClimb(BwBow b, int slot, float m, float from, float to, float r, float thin, float turns, int leaf = -1, float flat = 1) { var g = b.G; Vector3 At(float t) { float a = t * turns * Tau + m, q = r * (1.05f - 0.35f * t); return b.P(Mathf.Lerp(from, to, t), m, q * flat * Sn(a), q * Cs(a)); } g.Tube(slot, Curve(g.N((int)(turns * 11)), At), t => thin * (1.1f - 0.6f * t), 6); if (leaf >= 0 && g.Fine) for (int i = 0; i < 6; i++) { float t = (i + 0.6f) / 6.4f; var o = At(t); g.Leaf(leaf, o, (o - b.P(Mathf.Lerp(from, to, t), m)).normalized + b.D(t, m) * 0.7f, thin * 8); } }
        // small things that come in dozens, with few corners
        private static void BwDot(Forge g, int slot, Vector3 at, float r, float high = 1) => g.S.Loft(slot, Curve(g.Fine ? 5 : 3, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), g.Fine ? Statue.Circle8 : Statue.Edge4, Vector3.right, One(g.Bone), false, 150);
        private static void BwSpike(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, int sides = 5, int n = 5, bool sharp = false) => g.S.Loft(slot, Curve(g.Fine ? n : Math.Max(2, n / 2), t => at + way * (len * t) + bend * (len * t * t)), t => Vector2.one * r * (1.03f - t), Statue.Circle(g.Fine ? sides : 4), Vector3.right, One(g.Bone), sharp, 165);
        private static void BwHoop(Forge g, int slot, Vector3 at, Vector3 axis, float radius, float thick, float flat = 1, int n = 16) { var o = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right); g.S.Loft(slot, Curve(g.Fine ? n : Math.Max(6, n / 2), t => at + o * V(Cs(t * Tau) * radius, 0, Sn(t * Tau) * radius)), t => new Vector2(thick * flat, thick), g.Fine ? Statue.Circle6 : Statue.Edge4, axis, One(g.Bone), false, 165); }
        private static Vector2[] BwRays(int points, float big, float small) { var o = new Vector2[points * 2]; for (int i = 0; i < o.Length; i++) { float a = i * Tau / o.Length; o[i] = new Vector2(Sn(a), Cs(a)) * ((i & 1) == 0 ? big : small); } return o; }
        private static Vector2[] BwHeart(float size, int n = 28) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = i * Tau / n, s = Sn(a); o[i] = new Vector2(16 * s * s * s, 13 * Cs(a) - 5 * Cs(2 * a) - 2 * Cs(3 * a) - Cs(4 * a)) * (size / 16); } return o; }
        /// <summary>Short strokes that shine on both sides of a limb: runes.</summary>
        private static void BwRunes(BwBow b, int slot, float m, float from, float to, int n, Func<float, float> wide, float size) { var g = b.G; if (!g.Fine) return; for (int i = 0; i < n; i++) { float t = Mathf.Lerp(from, to, (i + 0.5f) / n); int k = (g.Seed / 7 + i * 5 + (m > 0 ? 0 : 3)) % 6; Vector3 p = b.P(t, m), d = b.D(t, m) * size, q = b.N(t, m) * size * 0.62f; foreach (float x in new[] { -1f, 1 }) { var o = p + V(x * wide(t), 0, 0); void Stroke(float a0, float b0, float a1, float b1) => g.Tube(slot, o + d * a0 + q * b0, o + d * a1 + q * b1, size * 0.13f, size * 0.10f, 5, true); Stroke(-1, k < 3 ? 0 : -0.6f, 1, k < 3 ? 0 : -0.6f); if (k == 0) { Stroke(1, 0, 0.3f, 0.9f); Stroke(0.3f, 0.9f, -0.2f, 0); } else if (k == 1) { Stroke(0.9f, 0, 0.3f, 0.9f); Stroke(0.4f, 0, -0.2f, 0.9f); } else if (k == 2) { Stroke(0, 0, 1, 0.9f); Stroke(0, 0, 1, -0.9f); } else if (k == 3) { Stroke(1, -0.6f, 0, 0.6f); Stroke(0, 0.6f, -1, -0.6f); } else if (k == 4) { Stroke(1, 0.6f, -1, 0.6f); Stroke(1, 0.6f, -0.2f, -0.6f); } else { Stroke(1, -0.6f, 0.2f, 0.7f); Stroke(-1, -0.6f, -0.2f, 0.7f); } } } }
        /// <summary>A grip for the hand, wound with a strap, with a ring at each end.</summary>
        private static void BwGrip(Forge g, int core, int cord, int ring, float r = 0.0125f, float half = 0.042f) { g.Handle(core, cord, -half, half, r); if (ring >= 0) foreach (float m in new[] { -1f, 1 }) g.Ring(ring, V(0, m * half, 0), Vector3.up, r * 1.02f, 0.0030f, 1.3f); }
    }
}
