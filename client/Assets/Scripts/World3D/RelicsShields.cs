using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What shields and helms are made with: a surface that is bent (a board, a skull cap) and things that lie on it: lines, raised plates, studs, dents.
    public static partial class Sculptor
    {
        private static float ShBell(float x, float w) => (float)Math.Exp(-(x / w) * (x / w)); private static float ShPow(double a, double b) => (float)Sure.Pow(Math.Max(0, a), b); private static Vector2 P2(float x, float y) => new Vector2(x, y);
        private static Vector3 ShUnit(Vector3 v) => v / (float)Sure.Sqrt(Math.Max(1e-30, (double)v.x * v.x + (double)v.y * v.y + (double)v.z * v.z)); // Vector3.normalized gives nothing for what is shorter than a hundred thousandth
        private static readonly Vector2[] ShBar = { new Vector2(1, -0.70f), new Vector2(1, 0.70f), new Vector2(0.35f, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(0.35f, -1) }, ShRoof = { new Vector2(1, 0), new Vector2(-0.4f, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(-0.4f, -1) };

        /// <summary>A closed outline through places (x, y, x, y...); a place named twice is a sharp corner. mirror: only the right half is given, from the top to the bottom.</summary>
        private static Vector2[] ShEdge(int n, bool mirror, params float[] xy)
        {
            var p = new List<Vector2>(); for (int i = 0; i + 1 < xy.Length; i += 2) p.Add(new Vector2(xy[i], xy[i + 1])); if (mirror) for (int i = p.Count - 1; i >= 0; i--) if (p[i].x > 0.0004f) p.Add(new Vector2(-p[i].x, p[i].y));
            float all = 0; int m = p.Count; for (int i = 0; i < m; i++) all += (p[(i + 1) % m] - p[i]).magnitude; var o = new List<Vector2>();
            for (int i = 0; i < m; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % m], d = b - a; float l = d.magnitude; if (l < 1e-5f) continue; Vector2 e = p[(i + m - 1) % m], f = p[(i + 2) % m]; var ma = (a - e).magnitude < 1e-5f ? d : (b - e).normalized * l; var mb = (f - b).magnitude < 1e-5f ? d : (f - a).normalized * l; int k = Math.Max(1, (int)Math.Round(n * l / all));
                for (int j = 0; j < k; j++) { float t = j / (float)k, t2 = t * t, t3 = t2 * t; o.Add(a * (2 * t3 - 3 * t2 + 1) + ma * (t3 - 2 * t2 + t) + b * (-2 * t3 + 3 * t2) + mb * (t3 - t2)); }
            }
            return o.ToArray();
        }
        private static Vector2[] ShRound(int n, float r, float ry = 0, Func<float, float> more = null) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = -i * Tau / n; o[i] = new Vector2(Sn(a) * r, Cs(a) * (ry > 0 ? ry : r)) * (more == null ? 1 : more(a)); } return o; }
        private static Vector2[] ShShift(Vector2[] p, float x, float y, float turn = 0, float size = 1, bool flip = false) { var o = new Vector2[p.Length]; float c = Cs(turn), s = Sn(turn); for (int i = 0; i < p.Length; i++) { float a = p[i].x * size * (flip ? -1 : 1), b = p[i].y * size; o[i] = new Vector2(x + a * c - b * s, y + a * s + b * c); } return o; }

        /// <summary>A grid of corners with true normals. away: which way is outside at a place. sharp: every quad flat.</summary>
        private static void ShSkin(Forge g, int slot, int nu, int nv, Func<float, float, Vector3> at, Func<Vector3, Vector3> away, bool closed = false, Func<float, float, float> shade = null, byte edge = 128, bool sharp = false)
        {
            nu = Math.Max(1, nu); nv = Math.Max(1, nv); var p = new Vector3[(nu + 1) * (nv + 1)]; for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) p[j * (nu + 1) + i] = at(i / (float)nu, j / (float)nv); byte b = (byte)g.Bone; var c = g.S.Corners; var x = g.S.Index;
            Corner New(Vector3 q, Vector3 n, float u, float v) => new Corner { At = q, Normal = n, Slot = (byte)slot, Open = 255, Edge = edge, Shade = (byte)(255 * (shade == null ? 1 : Mathf.Clamp01(shade(u, v)))), B0 = b, B1 = b, W0 = 255 };
            if (sharp)
            {
                for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { Vector3 a = p[j * (nu + 1) + i], d = p[j * (nu + 1) + i + 1], e = p[(j + 1) * (nu + 1) + i + 1], f = p[(j + 1) * (nu + 1) + i], n = Vector3.Cross(e - a, f - d); if (n.sqrMagnitude < 1e-18f) continue; n = Statue.Unit(n, Vector3.back); if (Vector3.Dot(n, away((a + d + e + f) / 4)) < 0) n = -n; int o = c.Count; float u = (i + 0.5f) / nu, v = (j + 0.5f) / nv; c.Add(New(a, n, u, v)); c.Add(New(d, n, u, v)); c.Add(New(e, n, u, v)); c.Add(New(f, n, u, v)); x.Add(o); x.Add(o + 1); x.Add(o + 2); x.Add(o); x.Add(o + 2); x.Add(o + 3); }
                return;
            }
            int s = c.Count; for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
            {
                int l = closed && i == 0 ? nu - 1 : Math.Max(0, i - 1), r = closed && i == nu ? 1 : Math.Min(nu, i + 1), d = Math.Max(0, j - 1), h = Math.Min(nv, j + 1); var q = p[j * (nu + 1) + i]; var n = Vector3.Cross(p[j * (nu + 1) + r] - p[j * (nu + 1) + l], p[h * (nu + 1) + i] - p[d * (nu + 1) + i]); var o = away(q); n = n.sqrMagnitude < 1e-16f ? Statue.Unit(o, Vector3.back) : ShUnit(n); if (Vector3.Dot(n, o) < 0) n = -n; c.Add(New(q, n, i / (float)nu, j / (float)nv));
            }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = s + j * (nu + 1) + i; x.Add(a); x.Add(a + 1); x.Add(a + nu + 2); x.Add(a); x.Add(a + nu + 2); x.Add(a + nu + 1); }
        }
        /// <summary>A dome or button that stands on n.</summary>
        private static void ShDome(Forge g, int slot, Vector3 at, Vector3 n, float r, float high, int sides = 10, bool sharp = false, int rings = 5) => g.Loft(slot, Curve(g.C > 1.5f ? 3 : rings, t => at + n * (high * Sn(t * 1.5708f))), t => Vector2.one * Math.Max(r * 0.04f, r * Cs(t * 1.5708f)), Statue.Circle(g.C > 1.5f ? 6 : sides), Math.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right, sharp, 165);
        private static void ShBead(Forge g, int slot, Vector3 at, float r, float high = 1) => g.Loft(slot, Curve(g.C > 1.5f ? 3 : 6, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), g.C > 1.5f ? Statue.Circle6 : Statue.Circle8, Vector3.right, false, 150);
        /// <summary>A cut stone that looks along n: girdle, slanting crown, table.</summary>
        private static void ShCut(Forge g, int slot, Vector3 at, Vector3 n, Vector3 up, float r, float ry, float high, int sides = 8) => g.Loft(slot, new[] { at - n * (high * 0.2f), at + n * (high * 0.25f), at + n * (high * 0.72f), at + n * high }, t => new Vector2(ry, r) * (t < 0.5f ? 1 : t < 0.8f ? 0.84f : 0.50f), Statue.Circle(sides), up, true, 170);

        /// <summary>A bent surface and everything that can lie on it. x to the right as one sees it from outside, y up.</summary>
        internal abstract class ShSurf
        {
            public Forge g; public abstract Vector3 N(float x, float y); public abstract Vector3 P(float x, float y, float lift = 0); protected Func<Vector3, Vector3> out_;
            public Vector3 P(Vector2 p, float lift = 0) => P(p.x, p.y, lift);
            private static Vector2 Along(IList<Vector2> p, float t, bool ring) { int n = ring ? p.Count : p.Count - 1; t = Mathf.Clamp01(t) * n; int i = Math.Min(n - 1, (int)t); return Vector2.Lerp(p[i], p[(i + 1) % p.Count], t - i); }
            /// <summary>A bar, wire or groove along a line.</summary>
            public void Line(int slot, IList<Vector2> p, float wide, float high, float lift = 0, bool ring = false, Vector2[] shape = null, Func<float, float> taper = null, bool sharp = false, int n = 0, byte edge = 165, bool deep = false)
            {
                shape = shape ?? (g.C > 1.5f ? Statue.Edge4 : ShBar); if (!deep) { float k = Math.Min(1, 0.0022f / Math.Max(1e-5f, high)); var o = new Vector2[shape.Length]; for (int i = 0; i < o.Length; i++) o[i] = new Vector2(shape[i].x < 0 ? shape[i].x * k : shape[i].x, shape[i].y); shape = o; } // it must not come out behind
                if (n == 0) { float len = 0; for (int i = 0; i + (ring ? 0 : 1) < p.Count; i++) len += (p[(i + 1) % p.Count] - p[i]).magnitude; n = Mathf.Clamp((int)(len / 0.007f), 2, 90); } n = ring ? Math.Max(n, g.N(p.Count)) : g.N(n); if (!ring && p.Count == 2 && n < 3) n = 3; if (!ring && p.Count > 2) n = Math.Max(n, p.Count - 1);
                var at = new List<Vector3>(n + 1); for (int i = 0; i <= n; i++) at.Add(P(Along(p, i / (float)n, ring), lift)); var m = P(Along(p, 0.5f, ring)); var s = N(Along(p, 0, ring).x, Along(p, 0, ring).y);
                g.Loft(slot, at, t => new Vector2(high, wide) * (taper == null ? 1 : Math.Max(0.05f, taper(t))), shape, s, sharp, edge);
            }
            public void Line(int slot, float wide, float high, params float[] xy) { var p = new Vector2[xy.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new Vector2(xy[2 * i], xy[2 * i + 1]); Line(slot, p, wide, high); }
            /// <summary>A smooth line: at: from 0 to 1 in x and y.</summary>
            public void Curl(int slot, Func<float, Vector2> at, float wide, float high, float lift = 0, Func<float, float> taper = null, int n = 18, Vector2[] shape = null) { var p = new Vector2[g.N(n) + 1]; for (int i = 0; i < p.Length; i++) p[i] = at(i / (p.Length - 1f)); Line(slot, p, wide, high, lift, false, shape ?? (g.C > 1.5f ? Statue.Edge4 : Statue.Circle6), taper, false, p.Length - 1); }
            /// <summary>A scroll: a stem that rolls itself up. dir: where it sets out (radians, 0 up), turn: how it rolls (sign: which way).</summary>
            public void Scroll(int slot, float x, float y, float dir, float len, float turn, float wide, float high) { int n = g.N(22); var p = new Vector2[n + 1]; var q = new Vector2(x, y); for (int i = 0; i <= n; i++) { p[i] = q; float t = i / (float)n, a = dir + turn * t * t; q += new Vector2(Sn(a), Cs(a)) * (len / n * (1.25f - 0.75f * t)); } Line(slot, p, wide, high, 0, false, Statue.Circle6, t => 1.05f - 0.55f * t, false, n); if (g.Fine) Stud(slot, p[n].x, p[n].y, wide * 1.15f, high * 1.2f); }
            /// <summary>A raised plate of any outline (seen whole from its middle), bent with the surface; bevel: how broad its slope is; belly: how much it swells.</summary>
            public void Relief(int slot, Vector2[] o, float high, float bevel = 0.003f, float lift = 0, float belly = 0, int side = -1, Vector2? mid = null, bool sharp = false, float low = -0.001f, Func<float, float, float> more = null, int rings = 3)
            {
                Vector2 m = Vector2.zero; if (mid != null) m = mid.Value; else { float a = 0; for (int i = 0; i < o.Length; i++) { var p = o[i]; var q = o[(i + 1) % o.Length]; float k = p.x * q.y - q.x * p.y; a += k; m += (p + q) * k; } m = Math.Abs(a) < 1e-9f ? o[0] : m / (3 * a); }
                int n = o.Length; var i1 = new Vector2[n]; for (int i = 0; i < n; i++) { var d = o[i] - m; float l = d.magnitude; i1[i] = m + d * (l < 1e-6f ? 1 : Math.Max(0.12f, 1 - bevel / l)); } if (g.C > 1.5f && !sharp && n > 14) { var o2 = new Vector2[n / 2]; var i2 = new Vector2[n / 2]; for (int i = 0; i < n / 2; i++) { o2[i] = o[2 * i]; i2[i] = i1[2 * i]; } o = o2; i1 = i2; n /= 2; }
                Vector3 Place(Vector2 q, float h) => P(q.x, q.y, lift + h + (more == null ? 0 : more(q.x, q.y))); Vector2 R(Vector2[] w, float u) => w[(int)Math.Round(u * n) % n]; Vector3 Side(Vector3 q) => out_(q); var c = P(m.x, m.y, lift - 0.02f);
                ShSkin(g, side < 0 ? slot : side, n, 1, (u, v) => v < 0.5f ? Place(R(o, u), low) : Place(R(o, u), high * 0.45f), q => q - c, true, null, 150, sharp); ShSkin(g, slot, n, 1, (u, v) => v < 0.5f ? Place(R(o, u), high * 0.45f) : Place(R(i1, u), high), q => (q - c) + Side(q) * 0.05f, true, null, 190, sharp);
                float wide_ = 0; foreach (var q in o) wide_ = Math.Max(wide_, (q - m).sqrMagnitude); int k0 = g.C > 1.5f ? 1 : Math.Min(rings, 1 + (int)((float)Sure.Sqrt(wide_) / 0.022f)); /* small ones need no rings to bend */ ShSkin(g, slot, n, k0, (u, v) => { var q = Vector2.Lerp(R(i1, u), m, v); return Place(q, high + belly * Sn(v * 1.5708f)); }, Side, true, null, 128, sharp);
            }
            public void Stud(int slot, float x, float y, float r, float high = 0, float lift = 0, int sides = 8, bool sharp = false) => ShDome(g, slot, P(x, y, lift - 0.0005f), N(x, y), r, high > 0 ? high : r * 0.75f, sides, sharp, 3);
            /// <summary>Studs along a line, evenly.</summary>
            public void Studs(int slot, IList<Vector2> p, int n, float r, bool ring = false, float lift = 0, float high = 0, int sides = 8) { if (!g.Fine) return; float all = 0; int m = ring ? p.Count : p.Count - 1; for (int i = 0; i < m; i++) all += (p[(i + 1) % p.Count] - p[i]).magnitude; for (int k = 0; k < n; k++) { float want = all * (ring ? (k + 0.5f) / n : n < 2 ? 0.5f : k / (n - 1f)), run = 0; for (int i = 0; i < m; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; float l = (b - a).magnitude; if (run + l >= want - 1e-6f) { var q = Vector2.Lerp(a, b, l < 1e-6f ? 0 : (want - run) / l); Stud(slot, q.x, q.y, r, high, lift, sides); break; } run += l; } } }
            /// <summary>A stone in a setting with claws.</summary>
            public void Jewel(int hold, int gem, float x, float y, float r, float ry, float high, int sides = 8, float lift = 0) { var n = N(x, y); var p = P(x, y, lift); g.Loft(hold, new[] { p - n * 0.002f, p + n * (high * 0.30f), p + n * (high * 0.42f) }, t => new Vector2(ry, r) * (t < 0.8f ? 1.32f : 1.12f), Statue.Circle(g.C > 1.5f ? 8 : sides * 2), Vector3.up, false, 180); ShCut(g, gem, p + n * (high * 0.25f), n, Vector3.up, r, ry, high, sides); if (g.Fine) for (int i = 0; i < 4; i++) { float a = i * 1.5708f + 0.785f; var t0 = Turn.Along(n, Vector3.up); var q = p + (t0.X * (Cs(a) * r) + t0.Z * (Sn(a) * ry)) * 1.05f; ShDome(g, hold, q + n * (high * 0.3f), (n * 1.6f - (q - p).normalized).normalized, Math.Min(r, ry) * 0.22f, high * 0.5f, 6); } }
            /// <summary>A cut or scratch: a dark furrow with a bright lip.</summary>
            public void Scar(int dark, int bright, float x0, float y0, float x1, float y1, float wide) { if (!g.Fine) return; var a = new Vector2(x0, y0); var b = new Vector2(x1, y1); var s = b - a; s = new Vector2(-s.y, s.x).normalized * wide * 0.9f; float T(float t) => Sn(0.15f + t * 2.85f); Line(dark, new[] { a, b }, wide, 0.0008f, 0.0003f, false, Statue.Edge4, T); Line(bright, new[] { a + s, b + s }, wide * 0.45f, 0.0011f, 0.0003f, false, Statue.Edge4, T); }
            /// <summary>Signs: strokes from one place to the next on a grid; "0,0 1,2" is one stroke, ; between strokes.</summary>
            public void Rune(int slot, string strokes, float x, float y, float size, float wide, float high, float turn = 0) { float c = Cs(turn), s = Sn(turn); foreach (string one in strokes.Split(';')) { var w = one.Trim().Split(' '); var p = new Vector2[w.Length]; for (int i = 0; i < w.Length; i++) { var q = w[i].Split(','); float a = float.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture) * size, b = float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture) * size; p[i] = new Vector2(x + a * c - b * s, y + a * s + b * c); } for (int i = 0; i + 1 < p.Length; i++) Line(slot, new[] { p[i], p[i + 1] }, wide, high, 0, false, g.C > 1.5f ? Statue.Edge4 : ShBar, null, true, 3); } }
        }

        /// <summary>A shield's board: an outline, seen whole from Mid, and how it bends (z). Its outside looks toward +z.</summary>
        internal sealed class ShBoard : ShSurf
        {
            public Vector2[] E; public Vector2 Mid; public Func<float, float, float> Z; public float Thick = 0.009f; private readonly float bow = -1, sink; private readonly List<(float x, float y, float r, float d)> dents = new List<(float, float, float, float)>();
            public ShBoard(Forge f, Vector2[] edge, float bend = 0.036f, float nod = 0.012f, Func<float, float, float> z = null) { g = f; if (!g.Fine) g.C = 2.9f; E = edge; float w = 0, h = 0; foreach (var e in E) { w = Math.Max(w, Math.Abs(e.x)); h = Math.Max(h, Math.Abs(e.y)); } if (z == null) { bow = bend; sink = nod; } Z = z ?? ((x, y) => 0.046f + bend * (1 - 0.92f * x * x / (w * w)) - nod * y * y / (h * h)); out_ = q => Vector3.forward; }
            public ShBoard Dent(float x, float y, float r, float deep) { dents.Add((x, y, r, deep)); return this; }
            private float Z1(float x, float y) { float z = Z(x, y); foreach (var d in dents) { float q = ((x - d.x) * (x - d.x) + (y - d.y) * (y - d.y)) / (d.r * d.r); if (q < 5) z -= d.d * (float)Math.Exp(-q); } return z; }
            public override Vector3 N(float x, float y) { const float e = 0.003f; return new Vector3((Z1(x + e, y) - Z1(x - e, y)) / (2 * e), -(Z1(x, y + e) - Z1(x, y - e)) / (2 * e), 1).normalized; }
            public override Vector3 P(float x, float y, float lift = 0) { var p = new Vector3(-x, y, Z1(x, y)); return lift == 0 ? p : p + N(x, y) * lift; }
            public Vector2 Edge(float u) { float t = (u - (float)Math.Floor(u)) * E.Length; int i = (int)t % E.Length; return Vector2.Lerp(E[i], E[(i + 1) % E.Length], t - (int)t); }
            /// <summary>The outline, set in by so much.</summary>
            public Vector2[] In(float by) { int n = E.Length; var o = new Vector2[n]; for (int i = 0; i < n; i++) { var d = (E[(i + 1) % n] - E[(i + n - 1) % n]).normalized; var v = new Vector2(d.y, -d.x); if (Vector2.Dot(v, Mid - E[i]) < 0) v = -v; o[i] = E[i] + v * by; } return o; }
            /// <summary>The face from q0 to q1 of the way to the edge.</summary>
            public void Face(int slot, float lift = 0, float q0 = 0, float q1 = 1, int rings = 9, Func<Vector2, float> shade = null, bool sharp = false, Func<float, float, float> more = null) => ShSkin(g, slot, g.C > 1.5f ? Math.Min(E.Length, 30) : E.Length, g.N(rings), (u, v) => { var q = Vector2.Lerp(Mid, Edge(u), Mathf.Lerp(q0, q1, v)); return P(q.x, q.y, lift + (more == null ? 0 : more(q.x, q.y))); }, q => lift < -0.004f ? Vector3.back : Vector3.forward, true, shade == null ? (Func<float, float, float>)null : (u, v) => shade(Vector2.Lerp(Mid, Edge(u), Mathf.Lerp(q0, q1, v))), 128, sharp);
            public void Rim(int slot, float wide, float high, float inset = 0, float lift = 0, Vector2[] shape = null, bool sharp = false) => Line(slot, In(inset), wide, high, lift, true, shape ?? (g.C > 1.5f ? Statue.Circle6 : Statue.Circle8), null, sharp, 0, 175, inset < 0.012f);
            /// <summary>How far down and up the board reaches at x.</summary>
            public (float lo, float hi) Span(float x) { float lo = 9, hi = -9; for (int i = 0; i < E.Length; i++) { var a = E[i]; var b = E[(i + 1) % E.Length]; if ((a.x - x) * (b.x - x) > 0 || Math.Abs(a.x - b.x) < 1e-6f) continue; float y = Mathf.Lerp(a.y, b.y, (x - a.x) / (b.x - a.x)); lo = Math.Min(lo, y); hi = Math.Max(hi, y); } return lo > hi ? (0, 0) : (lo, hi); }
            public (float lo, float hi) Across(float y) { float lo = 9, hi = -9; for (int i = 0; i < E.Length; i++) { var a = E[i]; var b = E[(i + 1) % E.Length]; if ((a.y - y) * (b.y - y) > 0 || Math.Abs(a.y - b.y) < 1e-6f) continue; float x = Mathf.Lerp(a.x, b.x, (y - a.y) / (b.y - a.y)); lo = Math.Min(lo, x); hi = Math.Max(hi, x); } return lo > hi ? (0, 0) : (lo, hi); }
            /// <summary>Upright planks between the places cuts; back: seen from behind.</summary>
            public void Planks(int[] wood, float[] cuts, bool back, float lift, float round = 0.0016f, float gap = 0.0012f, float short_ = 0.004f)
            {
                for (int i = 0; i + 1 < cuts.Length; i++) { float a = cuts[i] + gap, b = cuts[i + 1] - gap, un = 0.0009f * ((i * 7 + 3) % 5 - 2); ShSkin(g, wood[i % wood.Length], g.N(4), g.N(16), (u, v) => { float x = Mathf.Lerp(a, b, u); var s = Span(Mathf.Clamp(x, cuts[0] + 0.002f, cuts[cuts.Length - 1] - 0.002f)); float y = Mathf.Lerp(s.lo + short_, s.hi - short_, v), e = Math.Min(u, 1 - u); return P(x, y, (back ? -1 : 1) * (lift + un + round * ShPow(Math.Min(1, e * 5), 0.5) - round)); }, q => back ? Vector3.back : Vector3.forward, false, (u, v) => 0.55f + 0.45f * Math.Min(1, Math.Min(u, 1 - u) * 7)); }
            }
            /// <summary>Behind it. how: 0 planks on iron bars, 1 quilted leather, 2 its own metal beaten hollow with ribs, 3 nothing but the straps. wood: planks, hide or metal.</summary>
            public void Back(int how, int wood, int wood2, int iron, int pad, int grip, float bars = 0.055f)
            {
                Shut(); float w = 0; foreach (var e in E) w = Math.Max(w, Math.Abs(e.x)); if (how != 3) Face(wood, -Thick, 0, 1, 7, how == 1 ? (Func<Vector2, float>)(p => 0.72f + 0.28f * Math.Min(1, 6 * Math.Abs(Sn((p.x + p.y) * 62) * Sn((p.x - p.y) * 62)))) : null, false, how == 1 && g.Fine ? (Func<float, float, float>)((x, y) => -0.0022f * ShPow(Math.Abs(Sn((x + y) * 62) * Sn((x - y) * 62)), 0.5)) : null);
                if (g.Fine && how == 0) { int n = Math.Max(4, (int)(w * 2 / 0.047f)); var c = new float[n + 1]; for (int i = 0; i <= n; i++) c[i] = -w * 0.985f + 2 * w * 0.985f * i / n; Planks(new[] { wood, wood2 }, c, true, Thick + 0.0022f); }
                if (g.Fine && how == 1) for (int i = -4; i <= 4; i++) for (int j = -5; j <= 5; j++) { if (((i + j) & 1) != 0) continue; var q = new Vector2(i, j) * 0.02533f * 1.0f; var s = Span(q.x); if (q.y > s.hi - 0.018f || q.y < s.lo + 0.018f || Math.Abs(q.x) > w * 0.86f) continue; ShDome(g, iron, P(q.x, q.y, -Thick - 0.0006f), -N(q.x, q.y), 0.0026f, 0.0016f, 6, false, 2); }
                if (g.Fine && how != 3) foreach (float y in new[] { bars, -bars * 1.15f }) { var s = Across(y); float a = s.lo * 0.93f, b = s.hi * 0.93f; Line(iron, new[] { P2(a, y), P2(b, y) }, 0.0078f, 0.0016f, -Thick - (how == 0 ? 0.0034f : 0.0022f), false, Statue.Square, null, true, 18); for (int i = 0; i < 6; i++) { float x = Mathf.Lerp(a * 0.92f, b * 0.92f, i / 5f); ShDome(g, iron, P(x, y, -Thick - (how == 0 ? 0.0046f : 0.0034f)), -N(x, y), 0.0044f, 0.0026f, 8, false, 3); } }
                Arms(iron, pad, grip);
            }
            /// <summary>What was sunk into the board from outside must not come out behind.</summary>
            public void Shut()
            {
                var o = In(0.010f); int n = o.Length; bool Within(float x, float y) { bool i = false; for (int a = 0, c = n - 1; a < n; c = a++) if (o[a].y > y != o[c].y > y && x < (o[c].x - o[a].x) * (y - o[a].y) / (o[c].y - o[a].y) + o[a].x) i = !i; return i; }
                var all = g.S.Corners; for (int i = 0; i < all.Count; i++) { var c = all[i]; float x = -c.At.x, y = c.At.y, z = Z1(x, y) - 0.0020f; if (c.At.z < z && Within(x, y)) { c.At.z = z; all[i] = c; } }
                if (bow < 0) return; float w = 0; foreach (var e in E) w = Math.Max(w, Math.Abs(e.x)); foreach (var p in g.S.Parts) if (p.Lumps.Count > 0) p.Lumps.Add(Cut(Box(V(0, 0, 0.046f - sink * 0.4f - 0.0030f - 0.060f), V(w * 1.04f, 0.3f, 0.060f), 0.001f, 0, 0.001f, null, 0, bow), 0.001f));
            }
            private static readonly Dictionary<char, string> letters = new Dictionary<char, string> { ['A'] = "0,0 0.5,2 1,0;0.2,0.8 0.8,0.8", ['B'] = "0,0 0,2 0.8,1.6 0,1 0.9,0.5 0,0", ['E'] = "1,2 0,2 0,0 1,0;0,1 0.8,1", ['H'] = "0,0 0,2;1,0 1,2;0,1 1,1", ['I'] = "0.5,0 0.5,2", ['L'] = "0,2 0,0 0.9,0", ['M'] = "0,0 0.1,2 0.5,0.9 0.9,2 1,0", ['N'] = "0,0 0,2 1,0 1,2", ['O'] = "0.2,0 0,1 0.2,2 0.8,2 1,1 0.8,0 0.2,0", ['P'] = "0,0 0,2 0.9,1.6 0,1", ['R'] = "0,0 0,2 0.9,1.6 0,1 1,0", ['+'] = "0.5,0.5 0.5,1.5;0,1 1,1", ['|'] = "0.5,0 0.5,2", ['/'] = "-3,0.4 0.6,1.6" };
            /// <summary>Lines on its back; x to the right as one sees it from behind. lift: how far off the board.</summary>
            public void Behind(int slot, float wide, float high, float lift, params float[] xy) { var p = new Vector2[xy.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new Vector2(-xy[2 * i], xy[2 * i + 1]); Line(slot, p, wide, -high, -Thick - lift, false, Statue.Edge4); }
            /// <summary>What somebody wrote or cut into its back.</summary>
            public void Say(int slot, string text, float x, float y, float size, float wide, float lift, float step = 1.6f) { if (!g.Fine) return; x -= (text.Length - 1) * step * size / 2 + size / 2; for (int i = 0; i < text.Length; i++) if (letters.TryGetValue(text[i], out var l)) foreach (string one in l.Split(';')) { var w = one.Split(' '); var q = new float[w.Length * 2]; for (int k = 0; k < w.Length; k++) { var c = w[k].Split(','); q[2 * k] = x + i * step * size + size * float.Parse(c[0], System.Globalization.CultureInfo.InvariantCulture); q[2 * k + 1] = y + size * (float.Parse(c[1], System.Globalization.CultureInfo.InvariantCulture) + 0.12f * Sn(i * 2.3f)); } Behind(slot, wide, 0.0012f, lift, q); } }
            public float Reach = 1; // smaller: the strap sits closer to the hand, for a small shield
            /// <summary>What holds it: a bar for the hand, aslant, and a strap for the arm, where the hands of the first person look for them.</summary>
            public void Arms(int iron, int pad, int grip)
            {
                if (!g.Fine) { g.Loft(pad, Curve(8, t => V(0, -0.045f + 0.090f * t, 0.026f - 0.022f * (1 - (2 * t - 1) * (2 * t - 1)))), t => new Vector2(0.0110f, 0.0045f), Statue.Circle6, Vector3.right); return; }
                Vector3 mid = V(0.052f, 0.028f, -0.004f), d = V(-0.60f, 0.80f, 0), x0 = V(0.80f, 0.60f, 0); float f0 = Math.Max(0.010f, Z1(-0.0916f, -0.025f) - Thick - 0.003f), f1 = Math.Max(0.010f, Z1(-0.0124f, 0.081f) - Thick - 0.003f); Vector3 Bar(float t) { float x = t * 2 - 1; return mid + d * (0.066f * x) + V(0, 0, x * x * x * x * (x < 0 ? f0 : f1)); }
                g.Loft(grip, Curve(18, Bar), t => new Vector2(0.0118f, 0.0112f) * (0.92f + 0.10f * Sn(t * 3.14f)), Statue.Circle(12), Vector3.right, false, 135); g.Loft(pad, Curve(84, t => { float a = t * 58; return Bar(0.17f + 0.66f * t) + x0 * (Cs(a) * 0.0122f) + V(0, 0, Sn(a) * 0.0116f); }), t => Vector2.one * 0.0021f, Statue.Edge4, Vector3.up, false, 150);
                foreach (float t0 in new[] { 0.01f, 0.99f }) { var q = Bar(t0); g.Loft(iron, new[] { q + V(0, 0, 0.007f), q, q - V(0, 0, 0.004f) }, t => new Vector2(0.0150f, 0.0190f) * (1 - 0.25f * t), Statue.Circle(10), d, true, 180); }
                { var o = In(0.020f); int n = o.Length; bool Within(Vector3 v) { float x = -v.x, y = v.y; bool i = false; for (int a = 0, c = n - 1; a < n; c = a++) if (o[a].y > y != o[c].y > y && x < (o[c].x - o[a].x) * (y - o[a].y) / (o[c].y - o[a].y) + o[a].x) i = !i; return i; } while (Reach > 0.56f && !(Within(mid - x0 * (0.175f * Reach) + d * (0.053f * Reach)) && Within(mid - x0 * (0.175f * Reach) - d * (0.053f * Reach)))) Reach -= 0.04f; }
                Vector3 m = mid + V(0, 0, 0.004f) - x0 * (0.175f * Reach); float z1 = Math.Max(0.018f, Z1(-m.x, m.y) - Thick - 0.004f); g.Sheet(pad, 6, 22, (u, v) => { float a = Mathf.Lerp(-1.75f, 1.75f, v); return m + d * (Sn(a) * 0.054f * Reach) + V(0, 0, 0.012f - Cs(a) * 0.058f) + x0 * ((u - 0.5f) * 0.036f); }, (u, v) => 0.7f + 0.3f * Math.Min(1, Math.Min(u, 1 - u) * 7)); foreach (float k in new[] { -1f, 1 }) { var q = m + d * (k * 0.053f * Reach); g.Loft(pad, new[] { q + V(0, 0, 0.016f), V(q.x, q.y, z1 + 0.004f) }, t => new Vector2(0.0150f, 0.0030f), Statue.Square, x0, true); g.Loft(iron, new[] { V(q.x, q.y, z1 + 0.003f), V(q.x, q.y, z1 - 0.004f) }, t => new Vector2(0.0170f, 0.0070f), Statue.Square, x0, true, 180); }
            }
        }
    }
}
