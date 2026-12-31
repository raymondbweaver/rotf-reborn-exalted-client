using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The place where a bow is held. A fist closes round the handle from 0.027 below to 0.027 above its middle, the hole in it is 0.0092 wide from its middle, the knuckles reach 0.034 ahead. So every bow, when it is
    // finished, is fitted to it: the handle fills the hole, limbs grow out of it above and below, and what stood before the grip stands before the knuckles, on a guard.
    public static partial class Sculptor
    {
        private const float BwHole = 0.0092f, BwFree = 0.045f, BwAhead = 0.0425f;
        /// <summary>One piece of a model: corners that hang together.</summary>
        private sealed class BwPiece { public readonly List<int> At = new List<int>(); public Vector3 Lo = Vector3.one * 9, Hi = Vector3.one * -9, Sum; public float Far; public bool Inside, Grip, Front; public Vector3 Mid => Sum / At.Count; }
        private static List<BwPiece> BwPieces(Statue s)
        {
            int n = s.Corners.Count; var root = new int[n]; for (int i = 0; i < n; i++) root[i] = i; int Root(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; } var same = new Dictionary<(int, int, int, int), int>(); for (int i = 0; i < n; i++) { var c = s.Corners[i]; var key = ((int)Math.Round(c.At.x * 50000), (int)Math.Round(c.At.y * 50000), (int)Math.Round(c.At.z * 50000), c.B0 * 4 + (c.W1 > 0 ? 1 : 0)); if (same.TryGetValue(key, out int k)) root[Root(i)] = Root(k); else same[key] = i; } for (int i = 0; i + 2 < s.Index.Count; i += 3) { int a = Root(s.Index[i]); root[Root(s.Index[i + 1])] = a; root[Root(s.Index[i + 2])] = a; }
            var by = new Dictionary<int, BwPiece>(); var all = new List<BwPiece>(); for (int i = 0; i < n; i++) { var c = s.Corners[i]; if (c.B0 != 0 || c.W1 > 0) continue; int r = Root(i); if (!by.TryGetValue(r, out var p)) { by[r] = p = new BwPiece(); all.Add(p); } p.At.Add(i); p.Lo = Vector3.Min(p.Lo, c.At); p.Hi = Vector3.Max(p.Hi, c.At); p.Sum += c.At; float q = Sure.Sqrtf(c.At.x * c.At.x + c.At.z * c.At.z); p.Far = Math.Max(p.Far, q); p.Inside |= Math.Abs(c.At.y) < BwFree && q > BwHole; } return all;
        }
        /// <summary>Fits a bow to the fist. over: how far all but the handle is lifted, for a crossbow, whose stock lies on the hand. guard: what the guard is made of, or -1 to choose; style: how it is made.</summary>
        private static void BwFit(Forge g, float over, int guard, int style, bool ahead, bool alone)
        {
            var s = g.S; var all = BwPieces(s); float hole = g.Fine ? BwHole : BwHole / 0.86f, free = g.Fine ? BwFree : 0.049f, widest = 0; int ring = -1; foreach (var p in all) { var m = p.Mid; p.Grip = p.Far < 0.0245f && p.Lo.y > -0.064f && p.Hi.y < 0.064f && m.x * m.x + m.z * m.z < 0.0035f * 0.0035f && (p.Hi.x - p.Lo.x) > 0.013f && (p.Hi.z - p.Lo.z) > 0.013f; if (!p.Grip) continue; if (p.Lo.y < BwFree && p.Hi.y > -BwFree) widest = Math.Max(widest, p.Far); if (p.Hi.y - p.Lo.y < 0.016f && Math.Abs(m.y) > 0.030f) ring = s.Corners[p.At[0]].Slot; }
            void Move(BwPiece p, Func<Vector3, Vector3> f) { foreach (int i in p.At) { var c = s.Corners[i]; c.At = f(c.At); s.Corners[i] = c; } } void Shift(Part p, Vector3 d) { for (int i = 0; i < p.Lumps.Count; i++) { var l = p.Lumps[i]; l.A += d; if (l.Kind == Lump.Kinds.Cone) l.B += d; p.Lumps[i] = l; } }
            if (widest > 0) { float k = (hole - 0.0002f) / widest; foreach (var p in all) if (p.Grip) Move(p, v => V(v.x * k, v.y, v.z * k)); }
            if (over > 0)
            {
                var up = V(0, over, 0); var held = new HashSet<int>(); foreach (var p in all) if (p.Grip) held.UnionWith(p.At); for (int i = 0; i < s.Corners.Count; i++) if (!held.Contains(i)) { var c = s.Corners[i]; c.At += up; s.Corners[i] = c; } foreach (var p in s.Parts) Shift(p, up); for (int i = 1; i < 3; i++) s.Rig.Joint[i] += up; if (ring < 0) ring = guard; if (ring >= 0) { g.Bone = 0; g.Tube(ring, V(0, BwFree - 0.002f, 0), V(0.003f, over + 0.012f, 0), hole * 1.05f, hole * 1.35f, 12); } return;
            }
            // what stands before the grip, with all that hangs on it
            foreach (var p in all) p.Front = !p.Grip && p.Inside && Math.Abs(p.Mid.y) < 0.030f && p.Lo.z > 0.0095f && p.Hi.y < 0.085f && p.Lo.y > -0.085f; for (int round = alone ? 3 : 0; round < 3; round++) foreach (var p in all) if (!p.Grip && !p.Front && p.Lo.z > 0.0095f && Math.Abs(p.Mid.y) < 0.055f && p.Hi.y < 0.10f && p.Lo.y > -0.10f) foreach (var q in all) if (q.Front && Math.Abs(q.Mid.y) < 0.040f && p.Lo.x < q.Hi.x + 0.001f && q.Lo.x < p.Hi.x + 0.001f && p.Lo.y < q.Hi.y + 0.001f && q.Lo.y < p.Hi.y + 0.001f && p.Lo.z < q.Hi.z + 0.001f && q.Lo.z < p.Hi.z + 0.001f) { p.Front = true; break; }
            float near = 9; var clay = new List<Part>(); foreach (var p in s.Parts) { if (p.Lumps.Count == 0 || p.Lumps[0].Bone != 0) continue; Vector3 lo = Vector3.one * 9, hi = -lo; foreach (var l0 in p.Lumps) if (l0.Op == Lump.Ops.Add) { var l = l0; l.Box(ref lo, ref hi); } var m = (lo + hi) / 2; if (Math.Abs(m.y) < 0.030f && m.z > 0.012f && hi.y - lo.y < 0.12f) { clay.Add(p); near = Math.Min(near, lo.z); } } foreach (var p in all) if (p.Front) near = Math.Min(near, p.Lo.z);
            float push = near < 9 ? Math.Max(0, BwAhead - near) : 0; if (push > 0) { foreach (var p in all) if (p.Front) Move(p, v => v + V(0, 0, push)); foreach (var p in clay) Shift(p, V(0, 0, push)); }
            // limbs and all else grow out of the handle: near it they are no wider than it is
            foreach (var p in all) if (!p.Grip && !p.Front && p.Lo.y < 0.066f && p.Hi.y > -0.066f) Move(p, v => { float r = Sure.Sqrtf(v.x * v.x + v.z * v.z), y = Math.Abs(v.y); if (r > 0.040f || y > 0.066f) return v; float t = Mathf.Clamp01((y - free) / 0.021f), most = hole * 0.96f + 0.034f * t * t, q = r / most; if (q < 0.45f) return v; float k = 0.45f + 0.55f * (1 - (float)Math.Exp(-(q - 0.45f) / 0.55f)); /* what lay over another thing still does */ k = Mathf.Lerp(k, q, t * t) * most / r; return V(v.x * k, v.y, v.z * k); });
            if (near < 9 && (push > 0 || ahead)) BwGuard(g, guard >= 0 ? guard : ring >= 0 ? ring : 0, style);
        }
        /// <summary>The guard before the knuckles: from the handle's ends round to the front. style 0: a bar; 1: two thin ones; 2: a flat strap with beads; 3: two that wind about each other.</summary>
        private static void BwGuard(Forge g, int slot, int style)
        {
            g.Bone = 0; foreach (float m in new[] { -1f, 1 }) { var w = new[] { V(0, m * 0.056f, 0.002f), V(0, m * 0.055f, 0.022f), V(0, m * 0.040f, 0.041f), V(0, m * 0.018f, 0.0465f), V(0, 0, 0.0475f) }; var line = Curve(g.N(16), t => BwThrough(w, t)); if (!g.Fine) style = 0; if (style == 0) g.Tube(slot, line, t => 0.0042f - 0.0010f * t, 9); else if (style == 1) foreach (float x in new[] { -1f, 1 }) g.Tube(slot, Curve(g.N(16), t => BwThrough(w, t) + V(x * 0.0085f * Sn(t * 3.1416f * 0.8f), 0, 0)), t => 0.0026f - 0.0006f * t, 7); else if (style == 2) { g.Loft(slot, line, t => new Vector2(0.0078f - 0.0030f * t, 0.0018f), Statue.Edge6, Vector3.right, true, 185); foreach (float t in new[] { 0.28f, 0.50f, 0.70f }) BwDot(g, slot, BwThrough(w, t) + V(0, m * 0.0010f, 0.0016f), 0.0030f); } else foreach (float p in new[] { 0f, 3.1416f }) g.Tube(slot, Curve(g.N(30), t => BwThrough(w, t) + V(0.0030f * Sn(p + t * 13), 0, 0.0030f * Cs(p + t * 13))), t => 0.0024f, 6); BwDot(g, slot, w[0], 0.0062f); }
        }
    }
}
