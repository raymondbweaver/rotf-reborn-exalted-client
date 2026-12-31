using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Rings, amulets and other small treasures, first half: the goldsmith's bench. The things themselves are in RelicsRingsA1.cs and after.
    // A ring stands upright round Mid, its hole along z, its stone on top; a pendant hangs from its cord; all look toward -z and are about 0.15 high.
    // The same work is worn: RaPut makes it once more, coarser, and sets it on a bone.
    public static partial class Sculptor
    {
        /// <summary>A goldsmith's tools: hoops of any section, cut stones, claws, beads, twisted cord, runes.</summary>
        private sealed class RaBench
        {
            public Forge G; public Vector3 Mid = new Vector3(0, -0.020f, 0); public float R = 0.044f; public bool Fine => G.Fine;
            public RaBench(Forge g) { G = g; }
            // sections of a band: x along the finger, y outward
            public static readonly Vector2[] Court = { new Vector2(1, -0.35f), new Vector2(0.86f, 0.45f), new Vector2(0.45f, 0.92f), new Vector2(0, 1), new Vector2(-0.45f, 0.92f), new Vector2(-0.86f, 0.45f), new Vector2(-1, -0.35f), new Vector2(-0.80f, -0.90f), new Vector2(0, -1), new Vector2(0.80f, -0.90f) };
            public static readonly Vector2[] Flat = { new Vector2(1, -0.8f), new Vector2(1, 0.6f), new Vector2(0.86f, 1), new Vector2(-0.86f, 1), new Vector2(-1, 0.6f), new Vector2(-1, -0.8f), new Vector2(-0.86f, -1), new Vector2(0.86f, -1) };
            public static readonly Vector2[] Knife = { new Vector2(1, -0.7f), new Vector2(0.92f, 0.05f), new Vector2(0, 1), new Vector2(-0.92f, 0.05f), new Vector2(-1, -0.7f), new Vector2(-0.7f, -1), new Vector2(0.7f, -1) };
            public static readonly Vector2[] Groove = { new Vector2(1, -0.8f), new Vector2(1, 0.75f), new Vector2(0.84f, 1), new Vector2(0.62f, 1), new Vector2(0.50f, 0.42f), new Vector2(-0.50f, 0.42f), new Vector2(-0.62f, 1), new Vector2(-0.84f, 1), new Vector2(-1, 0.75f), new Vector2(-1, -0.8f), new Vector2(-0.8f, -1), new Vector2(0.8f, -1) };
            /// <summary>A place round the ring: a in turns (0 right, 0.25 top, 0.75 below), r from its middle, z along the finger.</summary>
            public Vector3 P(float a, float r, float z = 0) => Mid + V(Cs(a * Tau) * r, Sn(a * Tau) * r, z); public static Vector3 Out(float a) => V(Cs(a * Tau), Sn(a * Tau), 0); public static Vector3 On(float a) => V(-Sn(a * Tau), Cs(a * Tau), 0);
            /// <summary>How near the top a place is: 1 there, 0 from w turns away.</summary>
            public static float Top(float a, float w = 0.20f) { float d = Math.Abs(a - 0.25f); d = Math.Min(d, Math.Abs(1 - d)); float t = Mathf.Clamp01(1 - d / w); return t * t * (3 - 2 * t); }
            /// <summary>A band, all round or from..to; size: half its width along the finger and half its thickness, at each place.</summary>
            public void Hoop(int slot, Func<float, float> r, Func<float, Vector2> size, Vector2[] section, bool sharp = false, float from = -0.255f, float to = 0.755f, int n = 72, Func<float, float> z = null, byte edge = 160) => G.Loft(slot, G.Way(n, t => { float a = Mathf.Lerp(from, to, t); return P(a, r(a), z == null ? 0 : z(a)); }), t => size(Mathf.Lerp(from, to, t)), section, Vector3.forward, sharp, edge);
            public void Hoop(int slot, float r, float wide, float thick, Vector2[] section, bool sharp = false) => Hoop(slot, a => r, a => new Vector2(wide, thick), section, sharp);
            /// <summary>Something drawn round the band: a wire, a vine, a rail. at: outward and along the finger.</summary>
            public void Wire(int slot, Func<float, Vector2> at, float thick, float from = -0.255f, float to = 0.755f, int n = 90, int sides = 7, Func<float, float> swell = null) => G.Tube(slot, G.Way(n, t => { var q = at(Mathf.Lerp(from, to, t)); return P(Mathf.Lerp(from, to, t), q.x, q.y); }), t => thick * (swell == null ? 1 : swell(t)), sides);
            /// <summary>A small round bead: cheap, for many.</summary>
            public void Dot(int slot, Vector3 at, float r, float high = 1) { if (!Fine && r < 0.0016f) return; G.Loft(slot, new[] { at - V(0, r * high, 0), at - V(0, r * high * 0.72f, 0), at, at + V(0, r * high * 0.72f, 0), at + V(0, r * high, 0) }, t => Vector2.one * r * (t < 0.1f || t > 0.9f ? 0.22f : t < 0.4f || t > 0.6f ? 0.70f : 1), Fine ? Statue.Circle8 : Statue.Circle6, Vector3.right, false, 160); }
            public void Dots(int slot, Func<float, Vector3> path, int n, float r) { if (!Fine) n = Math.Max(3, n / 2); for (int i = 0; i < n; i++) Dot(slot, path((i + 0.5f) / n), r); }

            // ---- stones
            private void Face(int slot, Vector3 mid, params Vector3[] p)
            {
                var n = Vector3.Cross(p[1] - p[0], p[p.Length - 1] - p[0]); if (n.sqrMagnitude < 1e-18f) n = Vector3.Cross(p[2] - p[1], p[0] - p[1]); if (n.sqrMagnitude < 1e-18f) return; var c = Vector3.zero; foreach (var q in p) c += q; c /= p.Length; bool turn = Vector3.Dot(n, c - mid) > 0; n = n.normalized; if (!turn) n = -n; var S = G.S; int f = S.Corners.Count;
                foreach (var q in p) S.Corners.Add(new Corner { At = q, Normal = n, Slot = (byte)slot, Open = 255, Edge = 150, Shade = 255, B0 = (byte)G.Bone, W0 = 255 }); for (int i = 1; i + 1 < p.Length; i++) { S.Index.Add(f); S.Index.Add(f + (turn ? i + 1 : i)); S.Index.Add(f + (turn ? i : i + 1)); }
            }
            public void Facet(int slot, Vector3 inside, params Vector3[] p) => Face(slot, inside, p);
            /// <summary>A stone in the brilliant cut: table, stars, kites, girdle, point below. shape: its outline (turns to a place on the unit circle); high: of the crown; deep: below the girdle.</summary>
            public void Brilliant(int slot, Vector3 at, Vector3 up, Vector3 toward, float r, int n = 8, float high = 0.42f, float deep = 0.75f, Func<float, Vector2> shape = null, float table = 0.56f)
            {
                var q = Turn.Along(up, toward); Vector3 At(float a, float k, float h) { var s = shape == null ? new Vector2(Cs(a * Tau), Sn(a * Tau)) : shape(a); return at + q * V(s.x * k * r, h * r, s.y * k * r); } float e = 1f / n; var mid = at; var top = new Vector3[n]; for (int i = 0; i < n; i++) top[i] = At(i * e, table, high); Face(slot, mid, top); var low = At(0, 0, -deep);
                for (int i = 0; i < n; i++)
                {
                    Vector3 t0 = top[i], t1 = top[(i + 1) % n], m = At((i + 0.5f) * e, 0.80f, high * 0.60f), was = At((i - 0.5f) * e, 0.80f, high * 0.60f), g0 = At(i * e, 1, 0.03f), g1 = At((i + 0.5f) * e, 1, 0.03f), g2 = At((i + 1) * e, 1, 0.03f), l0 = At(i * e, 1, -0.05f), l1 = At((i + 0.5f) * e, 1, -0.05f), l2 = At((i + 1) * e, 1, -0.05f), b = At((i + 0.5f) * e, 0.50f, -deep * 0.55f), bw = At((i - 0.5f) * e, 0.50f, -deep * 0.55f);
                    Face(slot, mid, t0, t1, m); Face(slot, mid, t0, m, g0); Face(slot, mid, t0, g0, was); Face(slot, mid, m, g0, g1); Face(slot, mid, m, g1, g2); Face(slot, mid, g0, g1, l1, l0); Face(slot, mid, g1, g2, l2, l1); Face(slot, mid, b, l0, l1); Face(slot, mid, b, l1, l2); Face(slot, mid, low, b, l0); Face(slot, mid, low, l0, bw);
                }
            }
            /// <summary>A stone cut in steps, of any outline: levels are heights and how wide it is there.</summary>
            public void Step(int slot, Vector3 at, Vector3 up, Vector3 toward, Vector2[] outline, float r, params float[] levels) { var q = Turn.Along(up, toward); var o = new Vector2[outline.Length]; for (int i = 0; i < o.Length; i++) { var e = outline[o.Length - 1 - i]; o[i] = new Vector2(e.x, -e.y); } var line = new List<Vector3>(); for (int i = 0; i < levels.Length; i += 2) line.Add(at + q.Y * (levels[i] * r)); int m = line.Count - 1; G.Loft(slot, line, t => Vector2.one * r * levels[2 * (int)Math.Round(t * m) + 1], o, q.X, true, 165); }
            public static readonly Vector2[] Emerald = { new Vector2(1, -0.52f), new Vector2(1, 0.52f), new Vector2(0.78f, 0.74f), new Vector2(-0.78f, 0.74f), new Vector2(-1, 0.52f), new Vector2(-1, -0.52f), new Vector2(-0.78f, -0.74f), new Vector2(0.78f, -0.74f) };
            public static Vector2 Cushion(float a) { float c = Cs(a * Tau), s = Sn(a * Tau), k = 1 / (float)Sure.Pow(c * c * c * c + s * s * s * s, 0.25); return new Vector2(c, s) * k * 0.92f; } public static Vector2 Marquise(float a) { float c = Cs(a * Tau), s = Sn(a * Tau); return new Vector2(s * (0.60f - 0.06f * c * c) * (1 - 0.35f * c * c), c * 1.15f); } public static Vector2 Pear(float a) { float c = Cs(a * Tau), s = Sn(a * Tau); return new Vector2(s * 0.80f * (1 - 0.42f * c), c * (c > 0 ? 1.35f : 0.88f)); }
            /// <summary>A stone polished round, flat below.</summary>
            public void Cabochon(int slot, Vector3 at, Vector3 up, Vector3 toward, float r, float high = 0.7f, float oval = 1) { var q = Turn.Along(up, toward); G.Loft(slot, G.Way(8, t => at + q.Y * (r * high * Sn(t * Tau / 4))), t => new Vector2(oval, 1) * r * Math.Max(0.04f, Cs(t * Tau / 4)), Statue.Circle(Fine ? 22 : 10), q.X); }

            /// <summary>A curved plate with thickness: its outer and inner side over u and v (0 to 1).</summary>
            public void Patch(int slot, Func<float, float, Vector3> outer, Func<float, float, Vector3> inner, int nu, int nv, byte edge = 165)
            {
                if (!Fine) { nu = Math.Max(2, nu / 2); nv = Math.Max(2, nv / 2); } var S = G.S; const float e = 0.004f; void Grid(Func<float, float, Vector3> at, Func<float, float, Vector3> other)
                {
                    int f = S.Corners.Count; bool turn = false; for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) { float u = i / (float)nu, v = j / (float)nv; var n = Vector3.Cross(at(u, Math.Min(1, v + e)) - at(u, Math.Max(0, v - e)), at(Math.Min(1, u + e), v) - at(Math.Max(0, u - e), v)); if (i + j == 0) { float m = 0.5f; var n0 = Vector3.Cross(at(m, m + e) - at(m, m - e), at(m + e, m) - at(m - e, m)); turn = Vector3.Dot(n0, at(m, m) - other(m, m)) < 0; } n = Statue.Unit(n, Vector3.up); S.Corners.Add(new Corner { At = at(u, v), Normal = turn ? -n : n, Slot = (byte)slot, Open = 255, Edge = (byte)(i == 0 || i == nu || j == 0 || j == nv ? 190 : 128), Shade = 255, B0 = (byte)G.Bone, W0 = 255 }); }
                    for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = f + j * (nu + 1) + i, b = a + 1, c = b + nu + 1, d = a + nu + 1; if (turn) { S.Index.Add(a); S.Index.Add(b); S.Index.Add(c); S.Index.Add(a); S.Index.Add(c); S.Index.Add(d); } else { S.Index.Add(a); S.Index.Add(c); S.Index.Add(b); S.Index.Add(a); S.Index.Add(d); S.Index.Add(c); } }
                }
                Grid(outer, inner); Grid(inner, outer); var mid = (outer(0.5f, 0.5f) + inner(0.5f, 0.5f)) / 2; for (int i = 0; i < nu; i++) foreach (float v in new[] { 0f, 1 }) { float a = i / (float)nu, b = (i + 1f) / nu; Face(slot, mid, outer(a, v), outer(b, v), inner(b, v), inner(a, v)); } for (int j = 0; j < nv; j++) foreach (float u in new[] { 0f, 1 }) { float a = j / (float)nv, b = (j + 1f) / nv; Face(slot, mid, outer(u, a), outer(u, b), inner(u, b), inner(u, a)); }
            }
            /// <summary>A piece of a hollow ball: latitudes and longitudes in turns, up is its axis; ragged: how much its lower rim is eaten.</summary>
            public void Shell(int slot, Vector3 c, Vector3 up, float r, float thick, float lat0, float lat1, float lon0, float lon1, int n = 16, float ragged = 0, float oval = 1) { var q = Turn.Along(up, Math.Abs(up.z) < 0.9f ? Vector3.forward : Vector3.up); Func<float, float, Vector3> At(float k) => (u, v) => { float o = Mathf.Lerp(lon0, lon1, u) * Tau, low = lat0 + ragged * (0.5f + 0.5f * Sn(o * 5 + 1.3f * Sn(o * 11))) , a = Mathf.Lerp(low, lat1, v) * Tau; return c + q * V(Cs(o) * Cs(a), Sn(a) * oval, Sn(o) * Cs(a)) * k; }; Patch(slot, At(r), At(r - thick), n, Math.Max(3, n / 2)); }
            /// <summary>A crooked spark between two places.</summary>
            public void Spark(int slot, Vector3 a, Vector3 b, float wild, float thick, int n = 7) { var p = new List<Vector3>(); for (int i = 0; i <= n; i++) { float t = i / (float)n, w = wild * Sn(t * 3.1416f); p.Add(Vector3.Lerp(a, b, t) + V(G.Rnd(-w, w), G.Rnd(-w, w), G.Rnd(-w, w))); } G.Tube(slot, p, t => thick * (1.15f - 0.75f * t), 5, true); }

            // ---- settings
            /// <summary>A claw from the setting over the edge of a stone.</summary>
            public void Claw(int slot, Vector3 from, Vector3 over, Vector3 swell, float thick) { G.Tube(slot, G.Way(9, t => Vector3.Lerp(from, over, t) + swell * (4 * t * (1 - t))), t => thick * (1.15f - 0.55f * t), 7); Dot(slot, over, thick * 0.95f); }
            /// <summary>n claws round a stone whose girdle lies at at. foot: how far below they meet.</summary>
            public void Claws(int slot, Vector3 at, Vector3 up, float r, int n, float foot, float over, float thick, float turn = 0) { var q = Turn.Along(up, Math.Abs(up.z) < 0.9f ? Vector3.forward : Vector3.right); for (int i = 0; i < n; i++) { float a = (i + turn) * Tau / n; var o = q * V(Cs(a), 0, Sn(a)); Claw(slot, at - q.Y * foot + o * (r * 0.42f), at + q.Y * over + o * (r * 0.90f), o * (r * 0.26f), thick); } }
            /// <summary>A cup that holds a stone: wide above, narrow below.</summary>
            public void Cup(int slot, Vector3 at, Vector3 up, float r, float deep, float low = 0.45f, int sides = 24, bool sharp = false) => G.Loft(slot, new[] { at - up * deep, at - up * (deep * 0.55f), at - up * (deep * 0.12f), at + up * (r * 0.06f), at + up * (r * 0.09f) }, t => Vector2.one * r * (t < 0.1f ? low : t < 0.4f ? Mathf.Lerp(low, 1, 0.62f) : t < 0.7f ? 1.02f : t < 0.9f ? 1.10f : 0.98f), Statue.Circle(Fine ? sides : Math.Min(sides, 9)), Vector3.right, sharp, 170);
            /// <summary>Small letters nobody can read any more, standing out of a surface.</summary>
            public void Rune(int slot, Vector3 at, Vector3 n, Vector3 up, float size, int which, float thick = 0.10f)
            {
                if (!Fine) return; var x = Vector3.Cross(up, n).normalized; var y = Vector3.Cross(n, x).normalized; string s = "0204,0413,1322|0024,0213|0004,0422,1100|0004,2024,0220|0014,1420,0721|0004,0413,1302,0220|1014,0312,1223|0024,2004|0004,0424,2420|1014,0111,1121,0323".Split('|')[(which % 10 + 10) % 10]; foreach (var w in s.Split(',')) { Vector3 Q(int i) => at + (x * ((w[i] - '0') * 0.5f - 0.5f) * 0.72f + y * ((w[i + 1] - '0') * 0.25f - 0.5f)) * size; Vector3 a = Q(0), b = Q(2); if ((a - b).sqrMagnitude < 1e-12f) continue; G.Loft(slot, new[] { a, b }, t => Vector2.one * size * thick, Statue.Square, n, true, 170); }
            }
            /// <summary>Runes round the outside of the band (or on one of its sides: flank -1, 1).</summary>
            public void Runes(int slot, float r, float z, float size, float from, float to, int n, int first = 0, float flank = 0) { for (int i = 0; i < n; i++) { float a = Mathf.Lerp(from, to, n < 2 ? 0.5f : i / (n - 1f)); Rune(slot, P(a, r, z), flank == 0 ? Out(a) : V(0, 0, flank), flank == 0 ? Vector3.back : Out(a), size, first + i * 3 + i * i); } }

            // ---- cords
            /// <summary>Strands twisted along a path.</summary>
            public void Twine(int slot, Func<float, Vector3> path, float r, float thick, int strands, float turns, int n = 90, int second = -1, float from = 0, float to = 1)
            {
                if (!Fine) { G.Tube(slot, G.Way(n / 2, t => path(Mathf.Lerp(from, to, t))), t => r + thick * 0.8f, 6); return; }
                for (int k = 0; k < strands; k++) { float p = k * Tau / strands; G.Tube(second >= 0 && (k & 1) == 1 ? second : slot, G.Way(n, t0 => { float t = Mathf.Lerp(from, to, t0); var d = (path(t + 0.004f) - path(t - 0.004f)).normalized; var x = Vector3.Cross(d, Math.Abs(d.z) < 0.92f ? Vector3.forward : Vector3.up).normalized; var y = Vector3.Cross(d, x); float a = p + t0 * turns * Tau; return path(t) + (x * Cs(a) + y * Sn(a)) * r; }), t => thick, 6); }
            }
            /// <summary>Links along a path.</summary>
            public void Links(int slot, Func<float, Vector3> path, int n, float size, float thick, float from = 0, float to = 1)
            {
                if (!Fine) { G.Tube(slot, G.Way(16, t => path(Mathf.Lerp(from, to, t))), t => thick * 1.6f, 5); return; }
                for (int i = 0; i < n; i++) { float t = Mathf.Lerp(from, to, (i + 0.5f) / n); var d = (path(t + 0.004f) - path(t - 0.004f)).normalized; var x = Vector3.Cross(d, Vector3.forward).normalized; if ((i & 1) == 0) x = Vector3.Cross(d, x).normalized; var c = path(t); G.Loft(slot, G.Way(14, q => c + d * (Sn(q * Tau) * size) + x * (Cs(q * Tau) * size * 0.60f)), q => Vector2.one * thick, Statue.Circle6, Vector3.Cross(d, x), false, 165); }
            }
            /// <summary>How a necklace lies when somebody lets it down: a drop shape above the pendant.</summary>
            public static Func<float, Vector3> Loop(float y0, float wide, float high) => t => { float s = Sn(t * Tau), c = (1 - Cs(t * Tau)) * 0.5f; return V(s * wide * (0.55f + 0.45f * c) * (float)Sure.Sqrt(Math.Max(0.02f, c)) * 1.1f, y0 + high * c, 0.010f * c + 0.004f * Sn(t * 11)); };
            /// <summary>A small tongue of flame, drop shaped, leaning.</summary>
            public void Tongue(int slot, Vector3 at, Vector3 way, Vector3 lean, float len, float r) => G.Tube(slot, G.Way(9, t => at + way * (len * t) + lean * (len * 0.35f * Sn(t * 4.2f) * t)), t => r * (t < 0.3f ? 0.62f + 1.27f * t : 1.02f * (float)Sure.Pow(Math.Max(0, (1.02f - t) / 0.72f), 1.15)), 8);
            /// <summary>A petal or scale: broad, hollow, its end round or pointed.</summary>
            public void Petal(int slot, Vector3 at, Vector3 way, Vector3 up, float len, float wide, float curl, float point = 0.5f) { way = way.normalized; var x = Vector3.Cross(way, up).normalized; var n = Vector3.Cross(x, way).normalized; G.Sheet(slot, Fine ? 4 : 2, Fine ? 7 : 3, (u, v) => { float w = (float)Sure.Pow(Math.Max(0, Sn(Math.Min(1, 0.10f + v * 0.90f) * 3.1416f)), point) * wide * (0.45f + 0.75f * v); float s = (u - 0.5f) * 2; return at + way * (len * v) + x * (s * w * 0.5f) + n * (len * curl * v * v + wide * 0.18f * s * s); }, (u, v) => 0.72f + 0.28f * v); }
        }

        /// <summary>A stone's colour: deep, for light comes out of it anyway.</summary>
        private static int RaGem(Forge g, int rgb, float light = 0.62f, float glow = 0.10f) => g.Mat(Stuff.Crystal, rgb, light, glow);
        /// <summary>Melts corners together that lie closer than anybody can see, from corner c0 and index i0 on, until no more than most triangles are left. Edges stay sharp: only the places move, not which way a face looks.</summary>
        private static void RaMelt(Statue s, int c0, int i0, int most, float cell)
        {
            int n = s.Corners.Count - c0; if ((s.Index.Count - i0) / 3 <= most) return; var where = new int[n]; for (int round = 0; round < 16; round++, cell *= 1.22f)
            {
                var cells = new Dictionary<(int, int, int, byte), int>(); var sum = new List<Vector3>(); var many = new List<int>(); for (int i = 0; i < n; i++) { var c = s.Corners[c0 + i]; var key = ((int)Math.Floor(c.At.x / cell), (int)Math.Floor(c.At.y / cell), (int)Math.Floor(c.At.z / cell), c.Slot); if (!cells.TryGetValue(key, out int k)) { cells[key] = k = sum.Count; sum.Add(Vector3.zero); many.Add(0); } sum[k] += c.At; many[k]++; where[i] = k; }
                var keep = new List<int>(); var seen = new HashSet<(int, int, int)>(); for (int t = i0; t + 2 < s.Index.Count; t += 3) { int a = where[s.Index[t] - c0], b = where[s.Index[t + 1] - c0], d = where[s.Index[t + 2] - c0]; if (a == b || b == d || a == d) continue; var key = a < b && a < d ? (a, b, d) : b < d ? (b, d, a) : (d, a, b); if (seen.Add(key)) { keep.Add(s.Index[t]); keep.Add(s.Index[t + 1]); keep.Add(s.Index[t + 2]); } } if (keep.Count / 3 > most && round < 15) continue;
                var to = new Dictionary<int, int>(); var left = new List<Corner>(); for (int i = 0; i < keep.Count; i++) { if (!to.TryGetValue(keep[i], out int q)) { to[keep[i]] = q = left.Count; var c = s.Corners[keep[i]]; int k = where[keep[i] - c0]; c.At = sum[k] / many[k]; left.Add(c); } keep[i] = c0 + q; } s.Corners.RemoveRange(c0, n); s.Corners.AddRange(left); s.Index.RemoveRange(i0, s.Index.Count - i0); s.Index.AddRange(keep); return;
            }
        }
        /// <summary>For the largest: what nobody can see at the size of a picture goes.</summary>
        private static void RaTrim(Forge g, int most = 15200) { if (g.Fine && g.C <= 1.01f) RaMelt(g.S, 0, 0, most, 0.00045f); }
        /// <summary>Makes something once more, k times as large, at a place on a bone: its own right, up and back go where q says. Coarser and without small work unless said.</summary>
        private static void RaPut(Forge g, int bone, Vector3 at, Turn q, float k, Action<Forge> make, float coarse = 1.7f, bool fine = false, int most = 3600)
        {
            if (raNear && coarse > 1.5f) { coarse = 1.15f; fine = true; most = 20000; } int i0 = g.S.Index.Count, c0 = g.S.Corners.Count, p0 = g.S.Parts.Count, b0 = g.Bone; float was = g.C; bool f0 = g.Fine; g.Bone = bone; g.C = coarse; g.Fine = fine; make(g); g.Bone = b0; g.C = was; g.Fine = f0;
            for (int i = c0; i < g.S.Corners.Count; i++) { var c = g.S.Corners[i]; c.At = at + q * (c.At * k); c.Normal = q * c.Normal; g.S.Corners[i] = c; }
            if (coarse > 1.01f) RaMelt(g.S, c0, i0, most, 0.0007f);
            for (int i = p0; i < g.S.Parts.Count; i++) { var p = g.S.Parts[i]; p.Cell *= k; p.Rough *= k; p.RoughSize /= k; for (int j = 0; j < p.Lumps.Count; j++) { var l = p.Lumps[j]; bool cone = l.Kind == Lump.Kinds.Cone; l.A = at + q * (l.A * k); if (cone) l.B = at + q * (l.B * k); else l.B *= k; if (!cone) l.Size *= k; l.Ra *= k; l.Rb *= k; l.K *= k; l.Round *= k; l.Deep *= k; l.X = q * l.X; l.Y = q * l.Y; l.Z = q * l.Z; p.Lumps[j] = l; } }
        }
        /// <summary>For our own eyes: worn pieces are made finer.</summary>
        [ThreadStatic] private static bool raNear;
        private static readonly Vector3 raElbow = V(-0.206f, 0.665f, -0.014f), raWrist = V(-0.270f, 0.539f, 0.022f);
        /// <summary>On a finger of the left hand, its stone away from the body.</summary>
        private static void RaFinger(Forge g, Action<Forge> make, float k = 0.25f) => RaPut(g, Motion.LHand, V(-0.274f, 0.499f, 0.034f) - V(0, 0, 0), new Turn(V(0, 0, -1), V(-1, 0, 0), V(0, 1, 0)), k, make, 2.6f, false, 520);
        /// <summary>The same ring's great brother round the left forearm: along 0 elbow, 1 wrist; the stone looks outward, up and ahead.</summary>
        private static void RaArm(Forge g, Action<Forge> make, float k = 0.86f, float along = 0.80f, bool fine = false, bool right = false) { Vector3 e = M(raElbow, right ? -1 : 1), h = M(raWrist, right ? -1 : 1); var z = (e - h).normalized; var y = V(right ? 1 : -1, 0.10f, 0.35f); y = (y - z * Vector3.Dot(y, z)).normalized; var q = new Turn(Vector3.Cross(y, z), y, z); var at = Vector3.Lerp(e, h, along); RaPut(g, right ? Motion.RFore : Motion.LFore, at - q * (V(0, -0.020f, 0) * k), q, k, make, 1.8f, fine, 3000); }
        /// <summary>On the chest, outside what is worn there, looking ahead.</summary>
        private static void RaChest(Forge g, Action<Forge> make, float k = 0.80f, float y = 0.735f, float z = 0.112f, bool fine = false) => RaPut(g, Motion.Chest, V(0, y, z), Turn.Yaw(3.14159f), k, make, 1.7f, fine);
        /// <summary>The way a cord goes round the neck and down to a pendant: 0 and 1 are below, 0.5 is the nape.</summary>
        private static Func<float, Vector3> RaNeck(float low = 0.765f, float z = 0.108f) => t => { float a = t * Tau, c = (1 - Cs(a)) * 0.5f; return V(-Sn(a) * 0.060f * (0.72f + 0.28f * c), Mathf.Lerp(low, 0.852f, (float)Sure.Pow(c, 0.62)), Mathf.Lerp(z, -0.062f, (float)Sure.Pow(c, 1.05))); };
    }
}
