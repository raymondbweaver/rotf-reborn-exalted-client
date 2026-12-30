using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Staves and scepters, the bench: shapes they share. The things themselves are in RelicsStavesTiers.cs (the two tiered families), RelicsStavesSets.cs (ST), RelicsStavesLegends*.cs (UT) and RelicsStavesScepters.cs.
    // A staff is seen from -z: by its bearer, and in the interface. So its head stands in the plane of x and y and its face looks toward -z.
    public static partial class Sculptor
    {
        // ---- lines
        /// <summary>A smooth line through places; n: steps between two of them.</summary>
        private static List<Vector3> StWay(Forge g, int n, params Vector3[] p)
        {
            var o = new List<Vector3>(); n = Math.Max(2, (int)(n / g.C)); for (int i = 0; i + 1 < p.Length; i++) { Vector3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)]; for (int k = 0; k < n; k++) { float t = k / (float)n, u = t * t, w = u * t; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * u + (b * 3 - a - c * 3 + d) * w) * 0.5f); } } o.Add(p[p.Length - 1]); return o;
        }
        private static Vector3 StRound(float a, float r, float y) => V(Cs(a) * r, y, Sn(a) * r);
        private static Vector3 StFace(Vector3 at, float a, float r, float z = 0) => at + V(Cs(a) * r, Sn(a) * r, z);
        /// <summary>An arc in the plane of the face, from angle a to b (radians, 0 is right, up is a quarter turn).</summary>
        private static List<Vector3> StArc(Forge g, int n, Vector3 at, float r, float a, float b, float flat = 1) => g.Way(n, t => { float q = Mathf.Lerp(a, b, t); return at + V(Cs(q) * r, Sn(q) * r * flat, 0); });
        /// <summary>A curl that winds into itself: from its outer end, which looks along a, inward.</summary>
        private static List<Vector3> StCurl(Forge g, Vector3 at, float r, float a, float turns, float inner = 0.12f) => g.Way((int)(16 * Math.Abs(turns)) + 4, t => StFace(at, a + t * turns * Tau, r * Mathf.Lerp(1, inner, (float)Math.Pow(t, 0.8))));

        // ---- turned, twisted, bound
        /// <summary>Turned on a lathe: pairs of height and radius from below upward, its edges a little broken, as a smith leaves them.</summary>
        private static void StLathe(Forge g, int slot, Vector3 at, int sides, params float[] yr)
        {
            var y = new List<float>(); var r = new List<float>(); int n = yr.Length / 2; void Put(float a, float b) { if (y.Count > 0 && a <= y[y.Count - 1]) a = y[y.Count - 1] + 0.00008f; y.Add(a); r.Add(Math.Max(0.0002f, b)); }
            for (int i = 0; i < n; i++) { float a = yr[i * 2], b = yr[i * 2 + 1]; if (i == 0 || i == n - 1 || !g.Fine) { Put(a, b); continue; } foreach (int m in new[] { -1, 1 }) { float c = yr[(i + m) * 2] - a, d = yr[(i + m) * 2 + 1] - b, l = (float)Math.Sqrt(c * c + d * d), q = l < 1e-6f ? 0 : Math.Min(0.0007f / l, 0.3f); Put(a + c * q, b + d * q); } }
            var line = new Vector3[y.Count]; for (int i = 0; i < line.Length; i++) line[i] = at + V(0, y[i], 0); int last = line.Length - 1; g.Loft(slot, line, t => Vector2.one * r[Math.Min(last, (int)Math.Round(t * last))], Statue.Circle(Math.Max(6, (int)(sides / g.C))), Vector3.right, false, 168);
        }
        /// <summary>A collar round the shaft; kind 0: a plain band, 1: a bead between two rings, 2: a flared cup, 3: a stepped one.</summary>
        private static void StCollar(Forge g, int slot, float y, float r, int kind = 0, float s = 1)
        {
            float h = (kind == 0 ? 0.0046f : kind == 1 ? 0.0112f : kind == 2 ? 0.0138f : 0.0142f) * s; if (Math.Abs(y) < stFist + h) y = Math.Sign(y) * (stFist + h); if (g.Slot == IStaff && y - h < -0.079f && y + h > -0.172f) y = y > -0.110f ? -0.0785f + h : -0.173f - h; // out of the way of both hands
            switch (kind)
            {
                case 0: StLathe(g, slot, V(0, y, 0), 14, -0.0045f * s, r, -0.0040f * s, r + 0.0026f, 0.0040f * s, r + 0.0026f, 0.0045f * s, r); break;
                case 1: StLathe(g, slot, V(0, y, 0), 14, -0.0110f * s, r, -0.0105f * s, r + 0.0022f, -0.0075f * s, r + 0.0022f, -0.0070f * s, r + 0.0006f, -0.0045f * s, r + 0.0036f, 0, r + 0.0052f, 0.0045f * s, r + 0.0036f, 0.0070f * s, r + 0.0006f, 0.0075f * s, r + 0.0022f, 0.0105f * s, r + 0.0022f, 0.0110f * s, r); break;
                case 2: StLathe(g, slot, V(0, y, 0), 14, -0.0120f * s, r, -0.0115f * s, r + 0.0024f, -0.0080f * s, r + 0.0024f, -0.0076f * s, r + 0.0006f, 0, r + 0.0022f, 0.0080f * s, r + 0.0080f, 0.0120f * s, r + 0.0098f, 0.0135f * s, r + 0.0090f, 0.0136f * s, r * 0.5f); break;
                default: StLathe(g, slot, V(0, y, 0), 14, -0.0140f * s, r, -0.0138f * s, r + 0.0018f, -0.0090f * s, r + 0.0018f, -0.0088f * s, r + 0.0042f, -0.0040f * s, r + 0.0042f, -0.0036f * s, r + 0.0064f, 0.0036f * s, r + 0.0064f, 0.0040f * s, r + 0.0042f, 0.0088f * s, r + 0.0042f, 0.0090f * s, r + 0.0018f, 0.0138f * s, r + 0.0018f, 0.0140f * s, r); break;
            }
        }
        /// <summary>Strands wound round each other: from, to along y, big: how far they are from the middle, thin: how thick each.</summary>
        private static void StBraid(Forge g, int[] slots, float from, float to, float big, float thin, float turns, float swell = 0) { int m = slots.Length; for (int i = 0; i < m; i++) { float p = i * Tau / m; g.Tube(slots[i], g.Way((int)(Math.Abs(turns) * 13) + 6, t => { float r = big * (1 + swell * Sn(t * 3.14159f)); return StRound(p + t * turns * Tau, r, Mathf.Lerp(from, to, t)); }), t => thin, 9); } }
        /// <summary>A grown or whittled shaft: it wanders and has knots.</summary>
        private static void StBranch(Forge g, int slot, float from, float to, float r0, float r1, float wander, int seed = 0, int sides = 12) { float a = seed * 1.7f, b = seed * 2.9f + 1; g.Loft(slot, g.Way((int)((to - from) * 90) + 4, t => { float y = Mathf.Lerp(from, to, t), calm = Mathf.Clamp01(Math.Abs(y) * 16); return V(wander * Sn(y * 22 + a) * calm, y, wander * Cs(y * 17 + b) * calm); }), t => { float y = Mathf.Lerp(from, to, t), k = 0; for (int i = 0; i < 4; i++) { float d = (y - (from + (to - from) * ((i + 0.5f) / 4 + 0.09f * Sn(i * 7 + a)))) / 0.011f; k += 0.22f * (float)Math.Exp(-d * d); } return Vector2.one * Mathf.Lerp(r0, r1, t) * (1 + k * Mathf.Clamp01(Math.Abs(y) * 20) + 0.05f * Sn(y * 61 + b)); }, Ring(g.Fine ? sides : 6, q => 1 + 0.07f * Cs(q * 3 + a) + 0.05f * Cs(q * 5 + b)), Vector3.right, false, 145, (to - from) * 5); }
        /// <summary>One branch from foot to tip through all these places, with knots: it swells from r0 toward the bend (r1) and thins out to tip.</summary>
        private static void StGrown(Forge g, int slot, float r0, float r1, float tip, params Vector3[] p) { var line = StWay(g, 9, p); int n = line.Count - 1; g.Loft(slot, line, t => { var o = line[Math.Min(n, (int)Math.Round(t * n))]; float r = t < 0.55f ? Mathf.Lerp(r0, r1, Mathf.Clamp01((t - 0.25f) / 0.30f)) : Mathf.Lerp(r1, tip, (t - 0.55f) / 0.45f), k = 0; if (Math.Abs(o.y) > 0.055f || t > 0.5f) for (int i = 0; i < 6; i++) { float d = (t - (0.06f + 0.155f * i)) / 0.014f; k += 0.20f * (float)Math.Exp(-d * d); } return Vector2.one * r * (1 + k + 0.03f * Sn(t * 83)); }, Ring(g.Fine ? 13 : 6, q => 1 + 0.07f * Cs(q * 3) + 0.05f * Cs(q * 5 + 1)), Vector3.right, false, 145, 4); }
        /// <summary>A flat strap wound round the shaft: turns, from which angle, half its width.</summary>
        private static void StStrap(Forge g, int slot, float y0, float y1, float r, float turns, float turn, float wide) { g.Sheet(slot, 4, (int)(Math.Abs(turns) * 13) + 6, (u, v) => { float x = 2 * u - 1; return StRound(turn + v * turns * Tau, r + 0.0013f * (1 - x * x * 0.8f) + 0.0005f * (x + 1), Mathf.Lerp(y0, y1, v) + x * wide); }, (u, v) => u < 0.1f || u > 0.9f ? 0.55f : 0.92f + 0.08f * Sn(v * 40 + u * 5)); }
        /// <summary>What the fist closes on. kind 0: a round cord, 1: a broad strap overlapping itself, 2: two straps crossed, 3: rings, 4: rags.</summary>
        private static void StHold(Forge g, int core, int cord, float lo, float hi, float r, int kind)
        {
            lo = -stFist; hi = stFist; float l = hi - lo; g.Tube(core, g.Way(8, t => V(0, lo + l * t, 0)), t => g.Fine ? kind == 0 ? 0.0108f : 0.0107f : 0.0122f, 14); if (!g.Fine) return; switch (kind)
            {
                case 0: { int n = (int)(l / 0.0062f); g.Tube(cord, g.Way(n * 9, t => StRound(t * n * Tau, 0.0106f, Mathf.Lerp(lo + 0.002f, hi - 0.002f, t))), t => 0.0019f, 6); break; }
                case 1: StStrap(g, cord, lo + 0.005f, hi - 0.005f, 0.0107f, l / 0.0118f, 0.3f, 0.0062f); break;
                case 2: { float n = l / 0.034f; StStrap(g, cord, lo + 0.004f, hi - 0.004f, 0.0104f, n, 0.4f, 0.0042f); StStrap(g, cord, lo + 0.004f, hi - 0.004f, 0.0107f, -n, 0.4f, 0.0042f); break; }
                case 3: { int n = (int)(l / 0.0072f); for (int i = 0; i <= n; i++) g.Ring(cord, V(0, Mathf.Lerp(lo + 0.002f, hi - 0.002f, i / (float)n), 0), Vector3.up, 0.0106f, 0.0019f); break; }
                default: for (int i = 0; i < 3; i++) StStrap(g, cord, Mathf.Lerp(lo, hi, i / 3f) + 0.006f, Mathf.Lerp(lo, hi, i / 3f) + l * 0.36f, 0.0103f + 0.0002f * i, 2.6f, i * 2.2f, 0.0075f); if (g.Slot != IStaff) StRag(g, cord, StRound(1.1f, 0.0100f, lo - 0.005f), V(0.35f, -1, -0.45f), 0.046f, 0.0075f, 1); break;
            }
        }
        /// <summary>How far a fist reaches from the grip's middle, up and down; its hole is 0.0125 in radius.</summary>
        private const float stFist = 0.0462f;
        /// <summary>Last of all: makes the thing fit the hands. In the fist nothing is thicker than its hole; where a staff's second hand takes it (0.08 to 0.17 below) the shaft fills that hand and is smooth.</summary>
        private static void StFit(Forge g)
        {
            var c = g.S.Corners; var most = new float[8 * 10]; bool staff = g.Slot == IStaff; float R(Vector3 v) => (float)Math.Sqrt(v.x * v.x + v.z * v.z);
            if (staff) foreach (var q in c) { float r = R(q.At); if (q.At.y < -0.178f || q.At.y > -0.072f || r > 0.0135f) continue; int k = Math.Min(9, (int)((q.At.y + 0.178f) / 0.0106f)) * 8 + Math.Min(7, (int)((Math.Atan2(q.At.z, q.At.x) / Tau + 0.5) * 8)); most[k] = Math.Max(most[k], r); }
            float sum = 0; int n = 0; foreach (float m in most) if (m > 0.004f) { sum += m; n++; } float grow = n < 4 ? 1 : Mathf.Clamp(0.0114f / (sum / n), 0.95f, 1.45f);
            for (int i = 0; i < c.Count; i++) { var q = c[i]; float r = R(q.At), y = q.At.y, to = r; if (r < 1e-5f) continue; if (Math.Abs(y) < 0.0458f) to = Math.Min(r, 0.0126f); else if (Math.Abs(y) < 0.057f && r < 0.0155f) to = Mathf.Lerp(r, Math.Min(r, 0.0124f), (0.057f - Math.Abs(y)) / 0.0112f); else if (staff && y < -0.060f && y > -0.196f) { float w = Mathf.Clamp01((y + 0.196f) / 0.018f) * Mathf.Clamp01((-0.060f - y) / 0.014f); w = w * w * (3 - 2 * w); to = Mathf.Lerp(r, Math.Min(r * grow, 0.0125f), w); } if (to == r) continue; q.At = new Vector3(q.At.x * to / r, y, q.At.z * to / r); c[i] = q; }
        }
        /// <summary>A strip of cloth that hangs or flies along way.</summary>
        private static void StRag(Forge g, int slot, Vector3 at, Vector3 way, float len, float wide, int seed, float wave = 0.16f, bool torn = true) { way = way.normalized; var x = Vector3.Cross(way, Math.Abs(way.z) < 0.8f ? Vector3.forward : Vector3.up).normalized; var z = Vector3.Cross(x, way); g.Sheet(slot, 5, 14, (u, v) => { float end = torn ? 1 - 0.13f * (0.5f + 0.5f * Sn(u * 17 + seed)) : u > 0.4f && u < 0.6f ? 0.86f : 1; v *= end; return at + way * (len * v) + z * (len * wave * Sn(v * 7 + seed * 2.1f) * v) + x * ((u - 0.5f) * 2 * wide * (1 - 0.25f * v) + len * 0.05f * Sn(v * 5 + seed)); }, (u, v) => 0.78f + 0.22f * Sn(v * 13 + u * 3 + seed)); }

        // ---- cut out and cut
        /// <summary>A plate of any outline that sees its own middle: stars, shields, leaves; its rim beveled, its middle raised by dome. up: where y points, it looks along +-normal.</summary>
        private static void StSlab(Forge g, int slot, Vector3 at, Vector3 normal, Vector3 up, Vector2[] outline, float thick, float bevel = 0.86f, float dome = 0, bool sharp = true)
        {
            normal = normal.normalized; var x = Vector3.Cross(up, normal).normalized; float e = 0.02f, top = thick + dome; var d = new[] { -top - e * thick, -top, -thick, -thick * 0.45f, thick * 0.45f, thick, top, top + e * thick }; var s = new[] { 0.004f, dome > 0 ? 0.25f : 0.05f, bevel, 1, 1, bevel, dome > 0 ? 0.25f : 0.05f, 0.004f }; if (dome <= 0) { d[1] = -thick - e * thick * 0.5f; d[6] = -d[1]; }
            var line = new Vector3[8]; for (int i = 0; i < 8; i++) line[i] = at + normal * d[i]; g.Loft(slot, line, t => Vector2.one * s[(int)Math.Round(t * 7)], outline, x, sharp, 172);
        }
        private static Vector2[] StStar(int points, float r, float inner, float turn = 0.25f) { var o = new Vector2[points * 2]; for (int i = 0; i < o.Length; i++) { float a = (i / (float)o.Length + turn) * Tau, q = (i & 1) == 0 ? r : inner; o[i] = new Vector2(Cs(a) * q, Sn(a) * q); } return o; }
        private static Vector2[] StOutline(float s, params float[] xy) { var o = new Vector2[xy.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]) * s; return o; }
        private static readonly Vector2[] stBlade = { new Vector2(1, 0), new Vector2(0.52f, 0.72f), new Vector2(0.12f, 1), new Vector2(-0.12f, 1), new Vector2(-0.52f, 0.72f), new Vector2(-1, 0), new Vector2(-0.52f, -0.72f), new Vector2(-0.12f, -1), new Vector2(0.12f, -1), new Vector2(0.52f, -0.72f) };
        /// <summary>A blade along any line, flat to the face: wide is half its width, thick half its thickness; its edges of another slot.</summary>
        private static void StEdge(Forge g, int flat, int edge, IList<Vector3> line, Func<float, float> wide, float thick, Vector3? side = null) { var d = line[line.Count - 1] - line[0]; var x = side ?? Vector3.Cross(d, Vector3.forward); if (x.sqrMagnitude < 1e-10f) x = Vector3.right; g.S.Loft(flat, line, t => new Vector2(Math.Max(0.0004f, wide(t)), Math.Max(0.0003f, thick * (0.35f + 0.65f * Math.Min(1, wide(t) / Math.Max(1e-5f, wide(0.4f)))))), stBlade, x.normalized, thing, true, 172, 0, 255, new[] { edge, flat, flat, flat, edge, edge, flat, flat, flat, edge }); }
        /// <summary>A long crystal: six or eight sides, a girdle, a point above and below. waist: where it is widest, from below.</summary>
        private static void StShard(Forge g, int slot, Vector3 at, Vector3 way, float r, float high, int sides = 6, float waist = 0.38f) { way = way.normalized; var a = at - way * (high * 0.5f); float w = waist; g.Loft(slot, new[] { a, a + way * (high * w * 0.62f), a + way * (high * w), a + way * (high * (w + 0.16f)), a + way * (high * (w + (1 - w) * 0.62f)), a + way * high }, t => Vector2.one * r * (t < 0.1f ? 0.05f : t < 0.3f ? 0.74f : t < 0.5f ? 1 : t < 0.7f ? 0.97f : t < 0.9f ? 0.62f : 0.03f), Statue.Circle(sides), Math.Abs(way.x) < 0.8f ? Vector3.right : Vector3.forward, true, 165); }
        /// <summary>Petals, claws or tongues round the axis that hold a stone: they leave at y0, are widest (out) in the middle, and close to tip at y1.</summary>
        private static void StPetals(Forge g, int slot, int n, float y0, float y1, float root, float outward, float tip, float wide, float thick, float turn = 0, float twist = 0, float peak = 0.45f)
        {
            for (int i = 0; i < n; i++) { float a = turn + i * Tau / n; float R(float t) { float h = t < peak ? t / peak : (1 - t) / (1 - peak); h = h * h * (3 - 2 * h); return (t < peak ? root : tip) + (outward - (t < peak ? root : tip)) * h; } g.Loft(slot, g.Way(13, t => StRound(a + twist * t, R(t), Mathf.Lerp(y0, y1, t))), t => new Vector2(wide * (0.55f + 0.75f * Sn(Math.Min(1, t * 1.15f) * 2.9f)) * Forge.Point(t, 0.45f) + 0.0004f, thick * (1.1f - 0.8f * t)), Statue.Edge6, V(-Sn(a), 0, Cs(a)), true, 172); }
        }
        /// <summary>A true globe: finer than Ball where it is large.</summary>
        private static void StOrb(Forge g, int slot, Vector3 at, float r, float high = 1) => g.Loft(slot, g.Way(26, t => at - V(0, Cs(t * 3.14159f) * r * high, 0)), t => Vector2.one * Math.Max(0.0003f, r * Sn(t * 3.14159f)), Statue.Circle(g.Fine ? 36 : 12), Vector3.right, false, 150);
        /// <summary>A bead, as fine as its size deserves.</summary>
        private static void StDot(Forge g, int slot, Vector3 at, float r, float high = 1) { int n = r < 0.0026f ? 5 : r < 0.0052f ? 7 : 11; g.S.Loft(slot, Curve(g.Fine ? n : 5, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle(g.Fine ? (r < 0.0026f ? 7 : r < 0.0052f ? 11 : 18) : 6), Vector3.right, thing, false, 150); }
        /// <summary>A small thorn or tooth: few corners.</summary>
        private static void StThorn(Forge g, int slot, Vector3 at, Vector3 way, float len, float r) => g.Loft(slot, new[] { at, at + way * (len * 0.45f), at + way * len }, t => Vector2.one * r * (t < 0.2f ? 1 : t < 0.7f ? 0.55f : 0.02f), Statue.Circle(6), Math.Abs(way.x) < 0.8f ? Vector3.right : Vector3.forward, false, 165);
        // ---- small work
        /// <summary>Signs cut into a shaft: a few strokes each, in rows round it.</summary>
        private static void StRunes(Forge g, int slot, float y0, float y1, float r, int rows, int round = 3, float size = 0.0062f)
        {
            if (!g.Fine) return; for (int k = 0; k < rows; k++) for (int j = 0; j < round; j++) { float a = (j + 0.5f * (k & 1)) * Tau / round - 1.5708f, y = Mathf.Lerp(y0, y1, rows < 2 ? 0.5f : k / (rows - 1f)); Vector3 P(int u, int v) => StRound(a + (u - 1) * size * 0.5f / r, r, y + (v - 1) * size); int last = (int)g.Rnd(0, 2.99f); void Stroke(int u0, int v0, int u1, int v1) => g.Tube(slot, new[] { P(u0, v0), (P(u0, v0) + P(u1, v1)) * 0.5f, P(u1, v1) }, t => 0.00095f, 5); Stroke(1, 0, 1, 2); Stroke(last, 2, 1, 1); if (g.Rnd(0, 1) > 0.35f) Stroke(1, (int)g.Rnd(0, 1.99f), 2 - last, (int)g.Rnd(0, 2.99f)); }
        }
        /// <summary>A bolt from a to b.</summary>
        private static void StBolt(Forge g, int slot, Vector3 a, Vector3 b, float r, int kinks, float wild, int forks = 0) { var p = new List<Vector3> { a }; var d = b - a; var x = Vector3.Cross(d, Vector3.forward).normalized; for (int i = 1; i < kinks; i++) p.Add(Vector3.Lerp(a, b, i / (float)kinks) + x * ((i & 1) == 0 ? 1 : -1) * wild * g.Rnd(0.5f, 1.1f) + V(0, 0, g.Rnd(-0.6f, 0.6f) * wild)); p.Add(b); g.Tube(slot, p, t => r * (1.1f - 0.75f * t), 5, true); for (int i = 0; i < forks && g.Fine; i++) { var o = p[1 + i % Math.Max(1, p.Count - 2)]; StBolt(g, slot, o, o + (d * 0.32f + x * d.magnitude * 0.30f * ((i & 1) == 0 ? 1 : -1)), r * 0.6f, 3, wild * 0.6f); } }
        /// <summary>Rivets or pearls in a ring round the axis.</summary>
        private static void StPearls(Forge g, int slot, Vector3 at, float ring, int n, float r, float turn = 0) { if (!g.Fine) return; for (int i = 0; i < n; i++) StDot(g, slot, at + StRound(turn + i * Tau / n, ring, 0), r); }
        /// <summary>The foot of a staff. kind 0: a plain shoe, 1: a spike, 2: a turned knob with a point.</summary>
        private static void StFoot(Forge g, int slot, float y, float r, int kind = 0)
        {
            if (kind == 0) StLathe(g, slot, V(0, y, 0), 14, -0.014f, 0.0040f, -0.012f, r * 0.95f, -0.004f, r + 0.0022f, 0.016f, r + 0.0018f, 0.0165f, r); else if (kind == 1) StLathe(g, slot, V(0, y, 0), 8, -0.046f, 0.0004f, -0.020f, r * 0.72f, -0.012f, r * 0.62f, -0.010f, r + 0.0030f, -0.004f, r + 0.0038f, 0.002f, r + 0.0024f, 0.018f, r + 0.0018f, 0.0185f, r);
            else StLathe(g, slot, V(0, y, 0), 18, -0.040f, 0.0006f, -0.031f, 0.0050f, -0.028f, 0.0044f, -0.026f, 0.0100f, -0.018f, 0.0138f, -0.010f, 0.0104f, -0.008f, 0.0064f, -0.004f, 0.0064f, -0.003f, r + 0.0036f, 0.003f, r + 0.0036f, 0.004f, r + 0.0014f, 0.020f, r + 0.0014f, 0.0205f, r);
        }
    }
}
