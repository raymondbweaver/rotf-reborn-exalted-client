using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Tomes, seals and orbs: the tools they are made with. The things themselves: RelicsTomesBooks.cs (what somebody wrote), RelicsTomesSeals.cs (what is held up to a crowd), RelicsTomesOrbs.cs (what is shut in glass)
    // and RelicsTomesTiers.cs (three families that grow richer from tier to tier).
    public static partial class Sculptor
    {
        // ---- outlines, corners against the clock round their middle
        private static Vector2[] TmRound(int n, float r = 1) => Ring(n, a => r);
        /// <summary>A star, flower or cogged disc: many times between two radii. soft: 1 pointed, above rounder.</summary>
        private static Vector2[] TmRays(int many, float outer, float inner, float turn = 1.5708f) { var o = new Vector2[many * 2]; for (int i = 0; i < o.Length; i++) { float a = turn + i * Tau / o.Length, r = (i & 1) == 0 ? outer : inner; o[i] = new Vector2(Cs(a) * r, Sn(a) * r); } return o; }
        private static Vector2[] TmBox(float w, float h, float corner, int n = 3)
        {
            var o = new List<Vector2>(); for (int q = 0; q < 4; q++) { float cx = (q == 0 || q == 3 ? 1 : -1) * (w - corner), cy = (q < 2 ? 1 : -1) * (h - corner); for (int i = 0; i <= n; i++) { float a = (q + i / (float)n) * Tau / 4; o.Add(new Vector2(cx + Cs(a) * corner, cy + Sn(a) * corner)); } } return o.ToArray();
        }
        private static Vector2[] TmTo(params float[] xy) { var o = new Vector2[xy.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]); return o; }
        /// <summary>More corners on every side, so that it can be bent or gnawed.</summary>
        private static Vector2[] TmFiner(Vector2[] o, float step) { var l = new List<Vector2>(); for (int i = 0; i < o.Length; i++) { var a = o[i]; var b = o[(i + 1) % o.Length]; int n = Math.Max(1, (int)((b - a).magnitude / step + 0.5f)); for (int k = 0; k < n; k++) l.Add(a + (b - a) * (k / (float)n)); } return l.ToArray(); }
        private static Vector2[] TmMoved(Vector2[] o, float x, float y, float s = 1, float turn = 0) { var l = new Vector2[o.Length]; float c = Cs(turn), q = Sn(turn); for (int i = 0; i < l.Length; i++) l[i] = new Vector2(x + s * (o[i].x * c - o[i].y * q), y + s * (o[i].x * q + o[i].y * c)); return l; }
        private static Vector2[] TmBent(int n, Func<float, Vector2> f) { var o = new Vector2[n + 1]; for (int i = 0; i <= n; i++) o[i] = f(i / (float)n); return o; }
        private static float TmNoise(Vector3 p, float f) => Sn(p.x * f + 1.3f * Sn(p.y * f * 0.7f)) * Sn(p.y * f * 1.1f + 1.1f * Sn(p.z * f * 0.8f + 2)) + 0.5f * Sn(p.x * f * 2.3f + 1) * Sn(p.y * f * 2.1f + p.z * f * 1.9f);

        /// <summary>
        /// Anything turned, cast, cut or carved: an outline (corners round its middle, x to the right of whoever looks at it from where n points) that grows and shrinks on its way along n. prof: pairs of how large and how far along, from the back's middle round the edge to the front's middle, or
        /// back into a hollow. Bends sharper than about 40 degrees stay edges, the rest is smooth. warp: moves every corner, for wear, waves and leaning.
        /// </summary>
        private static void TmForm(Forge g, int slot, Vector3 at, Vector3 n, Vector3 up, Vector2[] o, float[] prof, Func<Vector3, Vector3> warp = null, float crease = 0.76f, byte shade = 255)
        {
            n = Statue.Unit(n, Vector3.back); var x = Statue.Unit(Vector3.Cross(n, up), Vector3.right); up = Vector3.Cross(x, n); int m = o.Length, k = prof.Length / 2; var p = new Vector3[k * m]; for (int j = 0; j < k; j++) for (int i = 0; i < m; i++) { var q = at + x * (o[i].x * prof[j * 2]) + up * (o[i].y * prof[j * 2]) + n * prof[j * 2 + 1]; p[j * m + i] = warp == null ? q : warp(q); }
            TmNet(g, slot, p, k, m, true, crease, shade);
        }
        /// <summary>A grid of corners as a skin, k rows of m; round: the last corner of a row joins its first.</summary>
        private static void TmNet(Forge g, int slot, Vector3[] p, int k, int m, bool round, float crease = 0.76f, byte shade = 255)
        {
            var s = g.S; int mm = round ? m : m - 1; var f = new Vector3[(k - 1) * mm]; for (int j = 0; j + 1 < k; j++) for (int i = 0; i < mm; i++) { int l = (i + 1) % m; f[j * mm + i] = Statue.Unit(Vector3.Cross(p[(j + 1) * m + i] - p[j * m + l], p[j * m + i] - p[(j + 1) * m + l]), Vector3.zero); }
            var made = new List<(Vector3 n, int at)>[k * m]; int Corner(int j, int i, int fj, int fi)
            {
                var own = f[fj * mm + fi]; var sum = Vector3.zero; bool sharp = false; for (int a = -1; a <= 0; a++) for (int b = -1; b <= 0; b++) { int u = j + a, v = i + b; if (round) v = (v + m) % m; if (u < 0 || u >= k - 1 || v < 0 || v >= mm) continue; var w = f[u * mm + v]; if (Vector3.Dot(w, own) > crease) sum += w; else if (w.sqrMagnitude > 0) sharp = true; }
                sum = Statue.Unit(sum, own); int c = j * m + i; if (made[c] == null) made[c] = new List<(Vector3, int)>(2); foreach (var q in made[c]) if (Vector3.Dot(q.n, sum) > 0.995f) return q.at; int at = s.Corners.Count; made[c].Add((sum, at)); s.Corners.Add(new Corner { At = p[c], Normal = sum, Slot = (byte)slot, Open = 255, Edge = (byte)(sharp ? 178 : 128), Shade = shade, B0 = (byte)g.Bone, W0 = 255 }); return at;
            }
            for (int j = 0; j + 1 < k; j++) for (int i = 0; i < mm; i++) { if (f[j * mm + i] == Vector3.zero) continue; int l = (i + 1) % m, a = Corner(j, i, j, i), b = Corner(j, l, j, i), c = Corner(j + 1, l, j, i), d = Corner(j + 1, i, j, i); s.Index.Add(a); s.Index.Add(b); s.Index.Add(c); s.Index.Add(a); s.Index.Add(c); s.Index.Add(d); }
        }
        /// <summary>A flat piece with a slanted edge, its back at at.</summary>
        private static void TmSlab(Forge g, int slot, Vector3 at, Vector3 n, Vector3 up, Vector2[] o, float thick, float bevel = 0.93f, Func<Vector3, Vector3> warp = null) => TmForm(g, slot, at, n, up, o, warp == null ? new[] { 0, 0, 1, 0, 1, thick * 0.55f, bevel, thick, 0, thick } : new[] { 0, 0, 1, 0, 1, thick * 0.55f, bevel, thick, bevel * 0.75f, thick, bevel * 0.5f, thick, bevel * 0.25f, thick, 0, thick }, warp);
        /// <summary>A lens or half a ball.</summary>
        private static void TmDome(Forge g, int slot, Vector3 at, Vector3 n, Vector3 up, Vector2[] o, float high, int steps = 5) { steps = Math.Max(2, (int)(steps / g.C)); var l = new List<float> { 0, 0 }; for (int i = 0; i <= steps; i++) { float a = i * 1.5708f / steps; l.Add(i == steps ? 0.0005f : Cs(a)); l.Add(high * Sn(a)); } TmForm(g, slot, at, n, up, o, l.ToArray()); }
        /// <summary>A stone cut in facets, set on a surface.</summary>
        private static void TmStone(Forge g, int slot, Vector3 at, Vector3 n, Vector3 up, Vector2[] o, float high) => TmForm(g, slot, at, n, up, o, new[] { 0, 0, 1, 0, 1, high * 0.35f, 0.62f, high, 0, high }, null, 0.985f);
        private static void TmQuad(Forge g, int slot, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { var s = g.S; int f = s.Corners.Count; var n = Statue.Unit(Vector3.Cross(b - a, d - a), Vector3.back); foreach (var p in new[] { a, b, c, d }) s.Corners.Add(new Corner { At = p, Normal = n, Slot = (byte)slot, Open = 255, Edge = 128, Shade = 255, B0 = (byte)g.Bone, W0 = 255 }); s.Index.Add(f); s.Index.Add(f + 1); s.Index.Add(f + 2); s.Index.Add(f); s.Index.Add(f + 2); s.Index.Add(f + 3); }
        /// <summary>A cord or a raised line along places.</summary>
        private static void TmCord(Forge g, int slot, IList<Vector3> at, float r, int sides = 6, float taper = 0) => g.Tube(slot, at, t => r * (1 - taper * t), sides);
        private static float TmR(float t) => Mathf.Clamp01(t) * Mathf.Clamp01(t) * (3 - 2 * Mathf.Clamp01(t));
        /// <summary>A little flame, soul or drop: thick below, drawn out above, swaying.</summary>
        private static void TmWisp(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, float sway = 0.1f, int sides = 8) { var side = Statue.Unit(Vector3.Cross(way, bend + V(0.01f, 0, 0.02f)), Vector3.right); g.Tube(slot, Curve(g.N(14), t => at + way * (len * t) + bend * (len * t * t) + side * (len * sway * Sn(t * 5.5f) * t)), t => r * (float)Math.Pow(Math.Max(0, 1.001f - t), 0.8) * (0.30f + 1.55f * Sn(Math.Min(1.5708f, t * 5))) * (t < 0.02f ? 0.3f : 1) * 0.6f, sides); }

        /// <summary>A small ball of few corners: pearls, snow, berries, studs.</summary>
        private static void TmBead(Forge g, int slot, Vector3 at, float r, float high = 1, int sides = 9) => g.S.Loft(slot, Curve(g.Fine ? 6 : 4, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * (float)Math.Sqrt(Math.Max(0.004, 1 - (2 * t - 1) * (2 * t - 1))), Statue.Circle(g.Fine ? sides : 6), Vector3.right, One(g.Bone), false, 140);

        /// <summary>A tube without lids: a horn's wall, a hose.</summary>
        private static void TmPipe(Forge g, int slot, IList<Vector3> at, Func<float, float> r, int sides) { int n = at.Count; if (!g.Fine) sides = Math.Max(5, sides / 2); var p = new Vector3[n * sides]; var x = Vector3.right; for (int i = 0; i < n; i++) { var d = Statue.Unit(at[Math.Min(n - 1, i + 1)] - at[Math.Max(0, i - 1)], Vector3.up); x = Statue.Unit(x - d * Vector3.Dot(x, d), Vector3.forward); var y = Vector3.Cross(d, x); float q = r(i / (n - 1f)); for (int k = 0; k < sides; k++) p[i * sides + k] = at[i] + (x * Cs(k * Tau / sides) + y * Sn(k * Tau / sides)) * q; } TmNet(g, slot, p, n, sides, true, 0.3f); }

        // ---- balls and what is in them
        /// <summary>A part of a hollow ball with a wall: from one polar angle to another (0: the axis' end), both may change on the way round; from f0 round to f1.</summary>
        private static void TmShell(Forge g, int slot, Vector3 at, Vector3 axis, float r, float wall, Func<float, float> t0, Func<float, float> t1, float f0 = 0, float f1 = Tau, int round = 40, int down = 7, float crease = 0.5f)
        {
            var t = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.back : Vector3.up); int n = g.N(round), m = Math.Max(2, g.N(down)), row = (m + 1) * 2; var p = new Vector3[(n + 1) * row]; for (int i = 0; i <= n; i++) { float f = Mathf.Lerp(f0, f1, i / (float)n), a = t0(f), b = t1(f); for (int j = 0; j <= m; j++) { float q = Mathf.Lerp(a, b, j / (float)m); var d = t * V(Sn(q) * Cs(f), Cs(q), Sn(q) * Sn(f)); p[i * row + j] = at + d * r; p[i * row + row - 1 - j] = at + d * (r - wall); } } TmNet(g, slot, p, n + 1, row, true, crease);
        }
        /// <summary>Light on clear glass: a few bent streaks, so that a ball is seen that is not there.</summary>
        private static void TmGlints(Forge g, int slot, Vector3 at, float r, int many, float wide = 0.10f, float long_ = 0.85f, int seed = 0) { for (int i = 0; i < many; i++) { float f = i * 2.4f + seed, th = 0.75f + 0.55f * ((i * 3 + seed) % 4) / 3f + (i % 3 == 2 ? 0.7f : 0); g.Sheet(slot, 2, 9, (u, v) => { float q = th + (v - 0.5f) * long_ * (i % 2 == 0 ? 1 : 0.55f), a = f + (u - 0.5f) * wide * 2 * Sn(0.1f + v * 2.95f) / Math.Max(0.3f, Sn(q)); return at + V(Sn(q) * Cs(a), Cs(q), Sn(q) * Sn(a)) * r; }, null); } }
        /// <summary>One of the lost: a head with holes for eyes and a mouth that calls, drawn out into nothing. face: where it looks, tail: where it trails.</summary>
        private static void TmGhost(Forge g, int slot, int hole, Vector3 at, Vector3 face, Vector3 tail, float r, float len, float sway = 0.35f, bool arms = false)
        {
            face = Statue.Unit(face, Vector3.back); tail = Statue.Unit(tail, Vector3.down); var x = Statue.Unit(Vector3.Cross(face, tail), Vector3.right); var up = -tail; g.Tube(slot, Curve(g.N(16), t => at + up * (r * 1.05f * (1 - Math.Min(1, t * 5))) + tail * (len * Math.Max(0, t - 0.2f) / 0.8f) + x * (len * sway * 0.3f * Sn(t * 6) * t)), t => t < 0.2f ? r * (float)Math.Sqrt(Math.Max(0.02, 1 - (1 - t * 5) * (1 - t * 5))) : r * (1.02f - t) / 0.8f * (0.92f + 0.10f * Sn(t * 14)), 10);
            foreach (float m in new[] { -1f, 1 }) { TmForm(g, hole, at + face * (r * 0.84f) + x * (m * r * 0.38f) + up * (r * 0.22f), (face + x * m * 0.4f).normalized, (up + x * m * 0.35f).normalized, TmTo(r * 0.20f, 0, r * 0.12f, r * 0.26f, -r * 0.12f, r * 0.26f, -r * 0.20f, 0, 0, -r * 0.20f), new[] { 1, 0, 0.7f, r * 0.12f, 0, r * 0.13f }); if (arms) g.Tube(slot, new[] { at + x * (m * r * 0.7f) + tail * (r * 0.9f), at + x * (m * r * 1.5f) + tail * (r * 0.7f) + face * (r * 0.7f), at + x * (m * r * 1.7f) + up * (r * 0.3f) + face * (r * 1.1f) }, t => r * 0.24f * (1.05f - 0.7f * t), 6); } TmForm(g, hole, at + face * (r * 0.88f) + tail * (r * 0.36f), (face + tail * 0.35f).normalized, up, TmTo(r * 0.18f, 0, r * 0.12f, r * 0.24f, -r * 0.12f, r * 0.24f, -r * 0.18f, 0, -r * 0.10f, -r * 0.34f, r * 0.10f, -r * 0.34f), new[] { 1, 0, 0.7f, r * 0.10f, 0, r * 0.11f });
        }
        /// <summary>A bat in flight.</summary>
        private static void TmBat(Forge g, int skin, int fur, int eye, Vector3 at, Vector3 way, Vector3 up, float span, float flap)
        {
            way = way.normalized; var x = Statue.Unit(Vector3.Cross(up, way), Vector3.right); up = Vector3.Cross(way, x); float s = span; g.Tube(fur, new[] { at - way * s * 0.16f, at - way * s * 0.05f, at + way * s * 0.06f, at + way * s * 0.13f, at + way * s * 0.19f }, t => s * (t < 0.1f ? 0.02f : t < 0.6f ? 0.075f : t < 0.8f ? 0.062f : 0.025f), 7); foreach (float m in new[] { -1f, 1 }) { TmFang(g, skin, at + way * s * 0.12f + x * (m * s * 0.035f) + up * s * 0.04f, (up + way * 0.2f + x * m * 0.35f).normalized, Vector3.zero, s * 0.11f, s * 0.032f, 5); if (g.Fine) TmBead(g, eye, at + way * s * 0.175f + x * (m * s * 0.028f) + up * s * 0.030f, s * 0.013f, 1, 5); float mm = m; Vector3 W(float u, float v) { float z = u * s * 0.5f, lift = s * flap * Sn(u * 2.0f) - s * 0.06f * u * u, back = v * s * 0.30f * (1 - 0.55f * u) * (1 - 0.30f * Math.Abs(Sn(u * 3.1416f * 3))) - s * 0.10f * Sn(u * 3.1f); return at + x * (mm * (s * 0.045f + z)) + up * (lift - s * 0.05f * v * (1 - u)) - way * back; } g.Sheet(skin, 12, 3, W, (u, v) => 1 - 0.3f * v); g.Tube(fur, Curve(g.N(8), t => W(t, 0)), t => s * 0.016f * (1.05f - 0.7f * t), 5); }
        }
        /// <summary>A soft line through places.</summary>
        private static Func<float, Vector3> TmThrough(params Vector3[] p) => t => { float q = Mathf.Clamp01(t) * (p.Length - 1); int i = Math.Min(p.Length - 2, (int)q); q -= i; var a = p[Math.Max(0, i - 1)]; var b = p[i]; var c = p[i + 1]; var d = p[Math.Min(p.Length - 1, i + 2)]; return (b * 2 + (c - a) * q + (a * 2 - b * 5 + c * 4 - d) * (q * q) + (b * 3 - a - c * 3 + d) * (q * q * q)) * 0.5f; };
        /// <summary>The back of a seal, which others see: rings and a sign of k rays.</summary>
        private static void TmReverse(Forge g, int slot, float z, float r, int k, int kind = 0) { if (!g.Fine) return; g.Ring(slot, V(0, 0, z), Vector3.forward, r, 0.0014f); g.Ring(slot, V(0, 0, z), Vector3.forward, r * 0.34f, 0.0012f); for (int i = 0; i < k; i++) { float a = i * Tau / k + 1.5708f; var d = V(Cs(a), Sn(a), 0); var o = V(0, 0, z); if (kind == 0) TmStone(g, slot, o + d * (r * 0.62f), Vector3.forward, d, TmTo(r * 0.09f, 0, 0, r * 0.28f, -r * 0.09f, 0, 0, -r * 0.18f), 0.0022f); else if (kind == 1) { TmBead(g, slot, o + d * (r * 0.84f), r * 0.060f, 1, 6); TmStone(g, slot, o + d * (r * 0.58f), Vector3.forward, d, TmTo(r * 0.07f, 0, r * 0.05f, r * 0.10f, 0, r * 0.15f, -r * 0.05f, r * 0.10f, -r * 0.07f, 0, 0, -r * 0.16f), 0.0020f); } else TmRune(g, slot, o + d * (r * 0.68f), Vector3.forward, d, r * 0.20f, i * 3 + k, 0.0011f); } }
        /// <summary>A tooth or spike of few corners.</summary>
        private static void TmFang(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, int sides = 6) => g.S.Loft(slot, Curve(g.Fine ? 4 : 2, t => at + way * (len * t) + bend * (len * t * t)), t => Vector2.one * r * (1.02f - t) * (1 + 0.25f * t), Statue.Circle(g.Fine ? sides : 4), Statue.Unit(Vector3.Cross(way, Math.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right), Vector3.right), One(g.Bone), false, 160);
        /// <summary>A piece of something, its corners where they are on the face (tiles from at); it keeps to its own middle, so it may be small and anywhere.</summary>
        private static void TmPiece(Forge g, int slot, Vector3 at, Vector3 n, float[] prof, Func<Vector3, Vector3> warp, params float[] xy) { var o = TmTo(xy); float cx = 0, cy = 0; foreach (var p in o) { cx += p.x / o.Length; cy += p.y / o.Length; } var x = Statue.Unit(Vector3.Cross(n, Vector3.up), Vector3.right); var m = TmMoved(o, -cx, -cy); if (warp != null) m = TmFiner(m, g.Fine ? 0.006f : 0.016f); TmForm(g, slot, at + x * cx + Vector3.Cross(x, n) * cy, n, Vector3.up, m, prof, warp); }

        // ---- a book

        /// <summary>
        /// A book that opens: its hinge is at x -0.076 and the front half (bone 1) swings round it, so everything that belongs to the front hangs on bone 1; two loose leaves (bones 2 and 3) turn by themselves. Shut, the front looks toward -z.
        /// What stands on a page less than Deep high is hidden while it is shut. Seen from afar it is one shut block.
        /// </summary>
        internal sealed class TmBook
        {
            public readonly Forge G; public const float X0 = -0.076f; public float H = 0.100f, W = 0.076f, Deep = 0.0165f, Thick = 0.0036f; /* half its height, half its width, the leaves of one half, a board */
            public TmBook(Forge g) { G = g; } public float Mid => X0 + W;
            /// <summary>x at a part of the way from the back of the book to its edge.</summary>
            public float X(float t) => X0 + 2 * W * t; public float Right => X0 + 2 * W; public float Out => Deep + Thick;
            /// <summary>half 0: what lies on the hand, our right when it is open; 1: the front.</summary>
            public void On(int half) => G.Bone = G.Fine ? half : 0;
            public static float Way(int half) => half == 0 ? 1 : -1;

            // ---- where things are. x from the back of the book (0) to its edge (1), y from -1 to 1; up: how far toward whoever reads or looks at it
            public Vector3 Leaf(int half, float x, float y, float up = 0) { float m = Way(half); return new Vector3(X0 + 0.004f + x * (2 * W - 0.012f), y * (H - 0.006f), m * (0.0006f + (Deep - 0.002f) * (1 - (float)Math.Pow(Math.Sin(Math.Min(1, Math.Max(0, x) * 5) * 1.5708), 0.6)) + 0.0006f * (float)Math.Sin(x * 3.1f) - up)); }
            /// <summary>On the open page as its reader sees it: x -1 (left) to 1, y -1 to 1.</summary>
            public Vector3 Page(int half, float x, float y, float up = 0.0005f) => Leaf(half, half == 0 ? 0.55f + 0.38f * x : 0.55f - 0.38f * x, y * 0.9f, up);
            /// <summary>On the board's outside, in tiles from its middle; as seen: on the front x goes away from the back of the book, on the back toward it.</summary>
            public Vector3 Cover(int half, float x, float y, float up = 0) => new Vector3(Mid + x, y, Way(half) * (Out + up));

            /// <summary>A line over the front board, for cords and inlays: f gives tiles from its middle.</summary>
            public List<Vector3> Trace(int n, Func<float, Vector2> f, float up = 0) => Curve(G.N(n), t => { var q = f(t); return Cover(1, q.x, q.y, up); });
            /// <summary>The leaves of both halves, their edges in steps, and two that turn. ragged: how torn.</summary>
            public void Leaves(int page, float ragged = 0, bool loose = true, Func<int, float, float, float> shade = null)
            {
                var g = G; if (!g.Fine) { g.Bone = 0; TmForm(g, page, new Vector3(Mid - 0.001f, 0, 0), Vector3.back, Vector3.up, TmBox(W - 0.005f, H - 0.006f, 0.003f, 1), new[] { 0, -Deep, 1, -Deep, 0.97f, 0, 1, Deep, 0, Deep }); return; }
                for (int half = 0; half < 2; half++)
                {
                    On(half); float m = Way(half); int h = half; float Tear(float x, float y) => ragged <= 0 ? 0 : ragged * (0.5f + 0.5f * (float)Math.Sin(y * 23 + h * 2)) * (0.6f + 0.4f * (float)Math.Sin(y * 61 + h)); int rows = ragged > 0 ? 36 : 8;
                    g.Sheet(page, 20, rows, (u, v) => { float x = h == 0 ? 1 - u : u; return Leaf(h, x * (1 - Tear(x, 1 - 2 * v)), (1 - 2 * v) * (ragged > 0 ? 1 - ragged * 0.35f * (0.5f + 0.5f * (float)Math.Sin(x * 31 + h)) : 1)); }, (u, v) => { float x = h == 0 ? 1 - u : u; return (0.62f + 0.38f * Math.Min(1, x * 5) - 0.12f * Math.Max(0, x - 0.92f) * 12) * (shade == null ? 1 : shade(h, x, 1 - 2 * v)); });
                    for (int i = 0; i < 8; i++) { float z = m * (0.002f + i * (Deep - 0.003f) / 8), e = 0.0009f * ((i * 5 + 1) % 3) + ragged * 0.010f * ((i * 7 + 2) % 5), x1 = Right - 0.009f - e, y1 = H - 0.007f - e; var p = new[] { new Vector3(X0 + 0.006f, -y1, z), new Vector3(x1, -y1, z), new Vector3(x1, y1, z), new Vector3(X0 + 0.006f, y1, z) }; var up = new Vector3(0, 0, m * (Deep - 0.003f) / 8 * 0.72f); for (int k = 0; k < 3; k++) { var a = p[k]; var b = p[k + 1]; TmQuad(g, page, a, b, b + up, a + up); var inw = k == 0 ? Vector3.up : k == 1 ? Vector3.left : Vector3.down; TmQuad(g, page, a + up, b + up, b + up + inw * 0.004f, a + up + inw * 0.004f); } }
                }
                if (loose) for (int leaf = 2; leaf < 4; leaf++) { g.Bone = leaf; int l = leaf; g.Sheet(page, 12, ragged > 0 ? 20 : 4, (u, v) => { float y = 1 - 2 * v, x = u * (1 - ragged * (0.5f + 0.5f * (float)Math.Sin(y * 29 + l))); return Loose(l, x, y); }, (u, v) => 0.7f + 0.3f * Math.Min(1, u * 4)); }
                g.Bone = 0;
            }
            /// <summary>A place on one of the two leaves that turn (2, 3).</summary>
            public Vector3 Loose(int leaf, float x, float y) => new Vector3(X0 + 0.004f + x * (2 * W - 0.014f), y * (H - 0.007f), 0.0004f * leaf + 0.010f * (float)Math.Sin(x * 3.0f) * (leaf == 2 ? 1 : 0.8f));

            /// <summary>Both boards of one outline (in tiles, round the board's middle; its hinge side is at x -W).</summary>
            public void Boards(int slot, Vector2[] o, float bevel = 0.95f, Func<Vector3, Vector3> warp = null, int only = -1) { for (int half = 0; half < 2; half++) { if (only >= 0 && half != only) continue; On(half); float m = Way(half); if (warp != null) o = TmFiner(o, G.Fine ? 0.007f : 0.018f); TmForm(G, slot, new Vector3(Mid, 0, m * Deep), new Vector3(0, 0, m), Vector3.up, half == 1 ? o : TmFlip(o), warp == null ? new[] { 0, 0, 1, 0, 1, Thick * 0.6f, bevel, Thick, 0, Thick } : new[] { 0, 0, 1, 0, 1, Thick * 0.6f, bevel, Thick, bevel * 0.8f, Thick, bevel * 0.6f, Thick, bevel * 0.4f, Thick, bevel * 0.2f, Thick, 0, Thick }, warp); } G.Bone = 0; }
            // an outline drawn as from the front, for a piece that looks the other way
            private static Vector2[] TmFlip(Vector2[] o) { var l = new Vector2[o.Length]; for (int i = 0; i < l.Length; i++) { var p = o[l.Length - 1 - i]; l[i] = new Vector2(-p.x, p.y); } return l; }
            /// <summary>The back of the book in two halves that part as it opens: round, or flat (round 0). bands: how many cords cross it.</summary>
            public void Spine(int slot, int band, int bands, float round = 0.007f, float high = 0, float r = 0.0022f)
            {
                var g = G; float h = high > 0 ? high : H + 0.002f; Vector3 At(float t, float y, float off, float m) { float a = t * 1.5708f; return new Vector3(X0 + 0.0015f - (float)Math.Cos(a) * (round + off) - (round <= 0 ? 0.001f : 0), y, m * (float)Math.Sin(a) * (Out + off)); } // t 0 at the hinge, 1 at the board
                for (int half = 0; half < 2; half++) { On(half); float m = Way(half); int n = g.N(8); g.Sheet(slot, n, 6, (u, v) => At(u, h * (1 - 2 * v), 0, m)); g.Sheet(slot, n, 1, (u, v) => At(u, h * (1 - 2 * v), -0.0022f, m)); for (int i = 0; i < bands; i++) { float y = h * ((i + 0.5f) / bands * 2 - 1) * 0.92f; g.Tube(band, Curve(g.N(8), t => At(t * 0.99f, y, r * 0.4f, m)), t => r, 6); } }
                // the back board has a little tooling too: a frame and a sign in its middle, never twice the same
                if (g.Fine) { On(0); float w = W * 0.72f, f = h * 0.70f; var o = TmBox(w, f, 0.012f + 0.004f * (g.Seed % 3), 3); TmCord(g, band, Curve(o.Length, t => { var q = o[(int)(t * o.Length + 0.5f) % o.Length]; return Cover(0, q.x, q.y); }), 0.0008f, 4); int k = 3 + g.Seed % 6; for (int i = 0; i < k; i++) { float a = i * Tau / k + 1.5708f; var d = new Vector3(Cs(a), Sn(a), 0); var c = Cover(0, 0, 0); if (g.Seed / 7 % 2 == 0) TmStone(g, band, c + d * 0.012f, Vector3.forward, d, TmTo(0.0036f, 0, 0, 0.011f, -0.0036f, 0, 0, -0.006f), 0.0018f); else { TmStone(g, band, c + d * 0.010f, Vector3.forward, d, TmTo(0.0030f, 0, 0.0022f, 0.0050f, 0, 0.0076f, -0.0022f, 0.0050f, -0.0030f, 0, 0, -0.0050f), 0.0016f); TmBead(g, band, c + d * 0.0225f, 0.0018f, 1, 6); } } }
                g.Bone = 0;
            }

            // ---- what is written in it
            /// <summary>Lines of writing, letter by letter. x0..x1, y0..y1 as the reader sees the page; tall: a line's height; kind 0 common hand, 1 runes, 2 picture signs, 3 a mad scrawl.</summary>
            public void Write(int ink, int half, float x0, float x1, float y1, float y0, float tall = 0.075f, int kind = 0, int seed = 1)
            {
                var g = G; if (!g.Fine) return; On(half); var rnd = new System.Random(g.Seed + half * 7 + seed); float R(float a, float b) => a + (b - a) * (float)rnd.NextDouble(); void Bar(float ax, float ay, float bx, float by, float w) { var a = Page(half, ax, ay); var b = Page(half, bx, by); var d = Statue.Unit(b - a, Vector3.up); var q = Statue.Unit(Vector3.Cross(d, Vector3.forward), Vector3.right) * w; TmQuad(g, ink, a - q, a + q, b + q, b - q); }
                float px = tall / 2; for (float y = y1; y > y0 + 0.001f; y -= tall)
                {
                    float x = x0 + (kind == 3 ? R(0, 0.06f) : 0), end = x1 - (R(0, 1) < 0.22f ? R(0.1f, 0.5f) * (x1 - x0) : R(0, 0.03f)), lean = kind == 3 ? R(-0.10f, 0.10f) : 0; while (x < end)
                    {
                        if (kind == 0 || kind == 3) { int n = 2 + rnd.Next(6); for (int i = 0; i < n && x < end; i++) { float h = R(0.30f, 0.42f) * px * (rnd.Next(4) == 0 ? 1.8f : 1), yy = y + (x - x0) * lean; Bar(x, yy, x + 0.012f * R(-1, 1.4f), yy + h, 0.00042f); if (rnd.Next(5) < 2) Bar(x, yy + (rnd.Next(2) == 0 ? 0 : h * 0.9f), x + 0.022f, yy + h * R(0, 1), 0.00034f); x += 0.034f; } x += 0.034f; }
                        else if (kind == 1) { float h = px * 1.15f; Bar(x, y, x, y + h, 0.0006f); if (rnd.Next(5) > 0) Bar(x, y + h, x + 0.045f, y + h * R(0.3f, 0.7f), 0.0006f); if (rnd.Next(5) > 1) Bar(x + (rnd.Next(2) == 0 ? 0 : 0.045f), y + h * R(0, 0.3f), x + 0.045f, y + h * R(0.5f, 0.8f), 0.0006f); if (rnd.Next(3) == 0) Bar(x + 0.05f, y, x + 0.05f, y + h, 0.0006f); x += 0.092f; if (rnd.Next(4) == 0) x += 0.05f; }
                        else { float h = px * 1.2f, w = 0.052f; switch (rnd.Next(6)) { case 0: for (int i = 0; i < 6; i++) Bar(x + w / 2 + w / 2 * Cs(i * Tau / 6), y + h / 2 + h / 2 * Sn(i * Tau / 6), x + w / 2 + w / 2 * Cs((i + 1) * Tau / 6), y + h / 2 + h / 2 * Sn((i + 1) * Tau / 6), 0.0005f); break; case 1: Bar(x + w / 2, y, x + w / 2, y + h, 0.0006f); Bar(x, y + h * 0.6f, x + w, y + h * 0.6f, 0.0006f); break; case 2: for (int i = 0; i < 4; i++) Bar(x + w * i / 4, y + h * (0.3f + 0.35f * (i & 1)), x + w * (i + 1) / 4, y + h * (0.65f - 0.35f * (i & 1)), 0.0005f); break; case 3: Bar(x, y, x + w / 2, y + h, 0.0006f); Bar(x + w / 2, y + h, x + w, y, 0.0006f); Bar(x, y, x + w, y, 0.0006f); break; case 4: Bar(x, y, x + w * 0.9f, y + h * 0.35f, 0.0011f); Bar(x + w * 0.9f, y + h * 0.35f, x + w * 0.7f, y + h, 0.0007f); Bar(x + w * 0.3f, y, x + w * 0.3f, y - h * 0.25f, 0.0005f); break; default: Bar(x, y, x + w, y, 0.0005f); Bar(x, y + h, x + w, y + h, 0.0005f); Bar(x, y, x, y + h, 0.0005f); Bar(x + w, y, x + w, y + h, 0.0005f); break; } x += w + 0.030f; }
                    }
                }
                g.Bone = 0;
            }
            /// <summary>A drawn line on a page, flat (r 0: ink, w wide) or raised.</summary>
            public void Line(int slot, int half, IList<Vector2> at, float w, bool closed = false, float up = 0.0006f) { var g = G; if (!g.Fine) return; On(half); int n = at.Count; for (int i = 0; i + 1 < n + (closed ? 1 : 0); i++) { var a = Page(half, at[i].x, at[i].y, up); var b = Page(half, at[(i + 1) % n].x, at[(i + 1) % n].y, up); var q = Statue.Unit(Vector3.Cross(b - a, Vector3.forward), Vector3.right) * w; TmQuad(g, slot, a - q, a + q, b + q, b - q); } g.Bone = 0; }
            /// <summary>A filled shape on a page, painted (high 0) or standing up from it.</summary>
            public void Shape(int slot, int half, Vector2[] o, float cx, float cy, float high = 0, float bevel = 0.9f) { var g = G; if (!g.Fine) return; On(half); var at = Page(half, cx, cy, 0); var n = new Vector3(0, 0, half == 0 ? -1 : 1); if (high <= 0) TmForm(g, slot, at, n, Vector3.up, o, new[] { 1, 0.0006f, 0, 0.0007f }); else TmSlab(g, slot, at, n, Vector3.up, o, high, bevel); g.Bone = 0; }
            /// <summary>How wide and high a page is in tiles, by one unit of Page's x and y.</summary>
            public float Ux => 0.38f * (2 * W - 0.012f); public float Uy => 0.9f * (H - 0.006f);

            // ---- its fittings
            /// <summary>Metal over the outer corners of both boards, cut in a curve.</summary>
            public void Corners(int slot, float size = 0.030f, int hinge = -1, float up = 0.0018f, int stud = -1, float w = 0, float h = 0)
            {
                if (w <= 0) w = W; if (h <= 0) h = H; for (int half = 0; half < 2; half++) { if (!G.Fine && half == 0) continue; On(half); float m = Way(half); foreach (float sx in hinge > 0 ? new[] { 1f, -1f } : new[] { 1f }) foreach (float y in new[] { -1f, 1 }) { var c = new Vector3(Mid + sx * (w + 0.0014f), y * (h + 0.0014f), m * (Deep - 0.0012f)); Vector2[] o = TmBent(6, t => { float a = t * 1.5708f; return new Vector2(size * (1 - 0.72f * Sn(a)), size * (1 - 0.72f * Cs(a))); }); var l = new List<Vector2> { new Vector2(0, 0), new Vector2(size, 0) }; l.AddRange(o); l.Add(new Vector2(0, size)); var q = new Vector2[l.Count]; for (int i = 0; i < q.Length; i++) { var p = l[i]; q[i] = new Vector2((p.x - size * 0.3f) * sx * m, -(p.y - size * 0.3f) * y); } TmForm(G, slot, new Vector3(c.x - sx * size * 0.3f, c.y - y * size * 0.3f, c.z), new Vector3(0, 0, m), Vector3.up, TmOwn(q, m), new[] { 0, 0, 1, 0, 1, Thick + up, 0.86f, Thick + up + 0.0012f, 0, Thick + up + 0.0012f }); if (stud >= 0 && G.Fine) TmDome(G, stud, new Vector3(c.x - sx * size * 0.24f, c.y - y * size * 0.24f, m * (Out + up)), new Vector3(0, 0, m), Vector3.up, TmRound(8, size * 0.13f), 0.0026f, 3); } } G.Bone = 0;
            }
            private static Vector2[] TmOwn(Vector2[] q, float m) { float a = 0; for (int i = 0; i < q.Length; i++) { var u = q[i]; var v = q[(i + 1) % q.Length]; a += u.x * v.y - v.x * u.y; } if (a < 0) Array.Reverse(q); return q; }
            /// <summary>A clasp that holds the two boards: a strap from the front round the edge; it opens with the front.</summary>
            public void Clasp(int strap, int metal, float y, float wide = 0.009f, float reach = 0.030f) { On(1); float x = Right + 0.0022f, z = Out + 0.0008f; var g = G; g.Loft(strap, new[] { new Vector3(x - reach, y, -z), new Vector3(x - 0.004f, y, -z - 0.0006f), new Vector3(x + 0.0012f, y, -z * 0.82f), new Vector3(x + 0.0022f, y, 0), new Vector3(x + 0.0012f, y, z * 0.80f) }, t => new Vector2(0.0013f, wide * (1 - 0.15f * t)), Statue.Edge6, Vector3.back, false, 160); TmSlab(g, metal, new Vector3(x - reach, y, -z), Vector3.back, Vector3.up, TmRays(4, wide * 1.7f, wide * 0.95f, 0), 0.0026f, 0.8f); g.Bone = 0; On(1); TmSlab(g, metal, new Vector3(x + 0.0008f, y, z * 0.75f), Vector3.right, Vector3.up, TmBox(0.0045f, wide * 1.12f, 0.002f, 1), 0.0030f, 0.8f); g.Bone = 0; }
            /// <summary>A ribbon that lies between the leaves and hangs out below.</summary>
            public void Ribbon(int slot, float x, float len, float wide = 0.0045f, float sway = 0.010f) { On(0); G.Sheet(slot, 2, 12, (u, v) => new Vector3(X0 + x + (u - 0.5f) * wide * 2 + sway * v * v * (float)Math.Sin(v * 4), -H + 0.02f - (len + 0.02f) * v - (v > 0.95f ? 0.004f * Math.Abs(u - 0.5f) * 2 : 0), 0.0012f + 0.004f * (float)Math.Sin(v * 5)), (u, v) => 0.85f + 0.15f * (float)Math.Sin(v * 9)); G.Bone = 0; }
        }
    }
}
