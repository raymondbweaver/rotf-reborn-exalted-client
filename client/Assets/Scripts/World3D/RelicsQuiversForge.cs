using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Tools for quivers: a case with walls, a rim and a dark inside, what is sewn, riveted or grown on it, arrows, and how it is carried on a back.
    // A quiver in the hand stands along +y, its front toward -z; angles go round it from there toward +x.
    public static partial class Sculptor
    {
        /// <summary>The body of a quiver: how wide at every height, which way it bends, how high its rim stands at every angle.</summary>
        private class QvCase
        {
            public float Y0 = -0.142f, Y1 = 0.090f; public Func<float, float> Rx = t => 0.036f + 0.010f * t, Rz; public Func<float, Vector3> Mid; public Func<float, float, float> Bulge; public Func<float, float> Top; public int Sides; public float Twist; /* the wall's own lines lean so far round from floor to rim */
            public Vector3 Axis(float t) => new Vector3(0, Mathf.LerpUnclamped(Y0, Y1, t), 0) + (Mid == null ? Vector3.zero : Mid(t));
            public virtual Vector3 At(float a, float t, float off = 0)
            {
                float m = 1; if (Bulge != null) m += Bulge(a, t); if (Sides > 0) { float w = Tau / Sides, q = a / w - (float)Math.Floor(a / w) - 0.5f; m *= Cs(w / 2) / Cs(q * w); } float rx = Rx(t) * m + off, rz = (Rz ?? (x => Rx(x) * 0.84f))(t) * m + off;
                return Axis(t) + new Vector3(Sn(a) * rx, Top == null ? 0 : Top(a) * Mathf.Clamp01(t * 1.6f - 0.6f), -Cs(a) * rz);
            }
            public virtual Vector3 Out(float a, float t) => Statue.Unit(new Vector3(Sn(a) / Math.Max(1e-4f, Rx(t)), 0, -Cs(a) / Math.Max(1e-4f, (Rz ?? (x => Rx(x) * 0.84f))(t))), Vector3.back);
            /// <summary>A place given by a middle on the skin and a way from there in tiles: x round, y up.</summary>
            public virtual Vector3 On(float a, float t, Vector2 o, float off = 0) => At(a + o.x / Rx(t), t + o.y / (Y1 - Y0), off);
        }

        /// <summary>A skin over rows of points; round: the last column meets the first. sharp: flat faces. outward: +1 if it looks away from its middle line.</summary>
        private static void QvSkin(Forge g, int slot, Vector3[][] p, bool round, bool sharp, float outward, Func<int, int, int> paint = null, byte edge = 128, Func<float, float> shade = null)
        {
            var s = g.S; int rows = p.Length, n = p[0].Length; Vector3 P(int i, int k) => p[Math.Max(0, Math.Min(rows - 1, i))][round ? (k % n + n) % n : Math.Max(0, Math.Min(n - 1, k))]; var mid = new Vector3[rows]; for (int i = 0; i < rows; i++) { foreach (var q in p[i]) mid[i] += q; mid[i] /= n; }
            Vector3 Normal(int i, int k) { var o = Vector3.Cross(P(i, k + 1) - P(i, k - 1), P(i + 1, k) - P(i - 1, k)); if (o.sqrMagnitude < 1e-20f) o = i == 0 ? mid[0] - mid[Math.Min(rows - 1, 2)] : mid[i] - mid[Math.Max(0, i - 2)]; return Statue.Unit(o, Vector3.up); }
            float sum = 0; for (int i = 1; i < rows - 1 || i == 1 && rows == 2; i++) for (int k = 0; k < n; k++) sum += Vector3.Dot(Vector3.Cross(P(i, k + 1) - P(i, k - 1), P(i + 1, k) - P(i - 1, k)).normalized, (P(i, k) - mid[i]).normalized); float sign = sum * outward < 0 ? -1 : 1;
            Corner New(int i, int k, Vector3 o, int sl) => new Corner { At = P(i, k), Normal = o, Slot = (byte)sl, Open = 255, Edge = edge, Shade = (byte)(255 * Mathf.Clamp01(shade == null ? 1 : shade(i / (rows - 1f)))), B0 = (byte)g.Bone, W0 = 255 };
            void Three(int a, int b, int c, Vector3 o) { var x = s.Corners[a].At; bool ok = Vector3.Dot(Vector3.Cross(s.Corners[b].At - x, s.Corners[c].At - x), o) < 0; s.Index.Add(a); s.Index.Add(ok ? b : c); s.Index.Add(ok ? c : b); }
            int cols = round ? n : n - 1, f = s.Corners.Count; if (!sharp && paint == null) for (int i = 0; i < rows; i++) for (int k = 0; k < n; k++) s.Corners.Add(New(i, k, Normal(i, k) * sign, slot));
            for (int i = 0; i + 1 < rows; i++) for (int k = 0; k < cols; k++)
            {
                if (!sharp && paint == null) { int a = f + i * n + k, b = f + i * n + (k + 1) % n; var o = s.Corners[a].Normal + s.Corners[b + n].Normal; Three(a, b, b + n, o); Three(a, b + n, a + n, o); continue; }
                int sl = paint == null ? slot : paint(i, k); if (sl < 0) continue; var flat = Statue.Unit(Vector3.Cross(P(i, k + 1) - P(i + 1, k), P(i + 1, k + 1) - P(i, k)) * sign, Vector3.up); int at = s.Corners.Count; s.Corners.Add(New(i, k, sharp ? flat : Normal(i, k) * sign, sl)); s.Corners.Add(New(i, k + 1, sharp ? flat : Normal(i, k + 1) * sign, sl)); s.Corners.Add(New(i + 1, k + 1, sharp ? flat : Normal(i + 1, k + 1) * sign, sl)); s.Corners.Add(New(i + 1, k, sharp ? flat : Normal(i + 1, k) * sign, sl)); Three(at, at + 1, at + 2, flat); Three(at, at + 2, at + 3, flat);
            }
        }

        /// <summary>The case itself: a floor, a wall of some thickness, a rolled rim and a dark inside to look into. paint: a colour for any place (angle in turns, height), or -1 for a hole.</summary>
        private static void QvWall(Forge g, QvCase c, int skin, int inside, int rim, float wall = 0.0042f, float roll = 0.0036f, int around = 36, int along = 22, Func<float, float, int> paint = null, float deep = 0.45f)
        {
            bool sharp = c.Sides > 0; int n = sharp ? c.Sides * (paint == null ? 1 : 3) : g.N(around), m = g.N(along); Vector3[] Row(float t, float off, float scale) { var r = new Vector3[n]; var o = c.Axis(t); for (int k = 0; k < n; k++) { var q = c.At(k * Tau / n - c.Twist * t, t, off); r[k] = scale == 1 ? q : o + (q - o) * scale; } return r; }
            var rows = new List<Vector3[]> { Row(0, -0.002f, 0.02f), Row(0, -0.002f, 0.55f), Row(0, -0.0022f, 1) }; var ts = new List<float> { 0, 0, 0 }; for (int i = 0; i <= m; i++) { float t = 0.012f + 0.988f * i / m; rows.Add(Row(t, 0, 1)); ts.Add(t); } QvSkin(g, skin, rows.ToArray(), true, sharp, 1, paint == null ? (Func<int, int, int>)null : (i, k) => i < 3 ? skin : paint((k + 0.5f) / n, (ts[i] + ts[i + 1]) / 2));
            var ins = new List<Vector3[]>(); for (int i = 0; i <= 6; i++) ins.Add(Row(Mathf.Lerp(1, deep, i / 6f), -wall, 1)); ins.Add(Row(deep, -wall, 0.5f)); ins.Add(Row(deep, -wall, 0.02f)); QvSkin(g, inside, ins.ToArray(), true, sharp, -1, null, 128, t => 0.75f - 0.6f * Math.Min(1, t * 1.3f)); if (rim >= 0) QvHoop(g, rim, c, 1, roll, roll, -wall * 0.5f);
        }
        /// <summary>A hoop round the case at a height; high and thick: half its section.</summary>
        private static void QvHoop(Forge g, int slot, QvCase c, float t, float high, float thick, float off = 0, bool square = false, Func<float, float> wave = null) { int b = g.Bone, n = c.Sides > 0 ? c.Sides : g.N(36); float shift = 0; g.S.Loft(slot, Curve(n, q => c.At(q * Tau + shift, t + (wave == null ? 0 : wave(q)), off)), q => new Vector2(high, thick), square ? strap_ : Statue.Circle8, Vector3.up, One(b), false, 165); }
        private static readonly Vector2[] strap_ = { new Vector2(1, 0.4f), new Vector2(0.86f, 1), new Vector2(-0.86f, 1), new Vector2(-1, 0.4f), new Vector2(-1, -0.4f), new Vector2(-0.86f, -1), new Vector2(0.86f, -1), new Vector2(1, -0.4f) };
        /// <summary>A line lying on the case: vine, vein, seam, bolt. way: angle and height along it.</summary>
        private static void QvLine(Forge g, int slot, QvCase c, int n, Func<float, Vector2> way, Func<float, float> r, float off = 0, int sides = 6) => g.Tube(slot, Curve(Math.Max(2, g.N(n)), t => { var w = way(t); return c.At(w.x, w.y, off); }), r, sides);
        /// <summary>A plaque of any outline (corners in order round its middle) lying on the case, its edge cut slanting.</summary>
        private static void QvPlaque(Forge g, int slot, QvCase c, float a, float t, Vector2[] outline, float high, float turn = 0, float size = 1, float bevel = 0.80f, bool sharp = true, float dome = 0)
        {
            var o = new Vector2[outline.Length]; float cs = Cs(turn), sn = Sn(turn); for (int i = 0; i < o.Length; i++) o[i] = new Vector2(outline[i].x * cs - outline[i].y * sn, outline[i].x * sn + outline[i].y * cs) * size; Vector3[] Row(float k, float off) { var r = new Vector3[o.Length]; for (int i = 0; i < r.Length; i++) r[i] = c.On(a, t, o[i] * k, off); return r; }
            var rows = new[] { Row(1, -0.0015f), Row(1, high * 0.55f), Row(bevel, high), Row(0.02f, high + dome) }; var s = g.S; var out_ = c.Out(a, t); int n = o.Length; for (int i = 0; i < 3; i++) for (int k = 0; k < n; k++) { int l = (k + 1) % n; Vector3 p0 = rows[i][k], p1 = rows[i][l], p2 = rows[i + 1][l], p3 = rows[i + 1][k]; var nn = Vector3.Cross(p1 - p3, p2 - p0); if (nn.sqrMagnitude < 1e-20f) continue; nn = Statue.Unit(nn, out_); var hint = i == 0 ? (p0 + p1) / 2 - c.On(a, t, Vector2.zero) : out_; if (Vector3.Dot(nn, hint) < 0) nn = -nn; int f = s.Corners.Count; foreach (var q in new[] { p0, p1, p2, p3 }) s.Corners.Add(new Corner { At = q, Normal = sharp ? nn : i < 1 ? nn : Statue.Unit(out_ + (q - c.On(a, t, Vector2.zero)).normalized * (i == 1 ? 0.7f : 0.15f), out_), Slot = (byte)slot, Open = 255, Edge = (byte)(i == 1 ? 185 : 150), Shade = 255, B0 = (byte)g.Bone, W0 = 255 }); void Three(int x, int y, int z) { var v = s.Corners[x].At; bool ok = Vector3.Dot(Vector3.Cross(s.Corners[y].At - v, s.Corners[z].At - v), nn) < 0; s.Index.Add(x); s.Index.Add(ok ? y : z); s.Index.Add(ok ? z : y); } Three(f, f + 1, f + 2); Three(f, f + 2, f + 3); }
        }
        private static Vector2[] QvPoly(params float[] xy) { var o = new Vector2[xy.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]); return o; }
        private static Vector2[] QvRound(int n, Func<float, float> r) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = i * Tau / n; o[i] = new Vector2(Sn(a), Cs(a)) * r(a); } return o; }
        private static readonly Vector2[] qvHeart = QvHearted(), qvDiamond = QvPoly(0, 1, 0.6f, 0, 0, -1, -0.6f, 0), qvDrop = QvPoly(0, 1, 0.30f, 0.45f, 0.52f, -0.05f, 0.50f, -0.50f, 0.28f, -0.85f, 0, -1, -0.28f, -0.85f, -0.50f, -0.50f, -0.52f, -0.05f, -0.30f, 0.45f), qvBolt = QvPoly(0.25f, 1, -0.45f, 0.05f, -0.08f, 0.05f, -0.30f, -1, 0.45f, 0.20f, 0.06f, 0.20f);
        private static Vector2[] QvHearted() { var o = new Vector2[22]; for (int i = 0; i < 22; i++) { float a = i * Tau / 22; float x = Sn(a); o[i] = new Vector2(x * x * x, (13 * Cs(a) - 5 * Cs(2 * a) - 2 * Cs(3 * a) - Cs(4 * a)) / 16 + 0.12f); } return o; }
        private static Vector2[] QvStar(int points, float inner) => QvRound(points * 2, a => (int)Math.Round(a / Tau * points * 2) % 2 == 0 ? 1 : inner);
        /// <summary>A small flat thing in the air or on anything: a coin, rune, star, heart.</summary>
        private static void QvCut(Forge g, int slot, Vector3 at, Vector3 normal, Vector3 up, Vector2[] outline, float size, float thick, float bevel = 0.8f) { var o = new Vector2[outline.Length]; for (int i = 0; i < o.Length; i++) o[i] = outline[i] * size; g.Plate(slot, at, normal, up, o, thick, bevel); }
        /// <summary>Overlapping scales, feathers or shingles all over a stretch of the case. size: x half their width, y how long; lift: how far their tips stand off.</summary>
        private static void QvScales(Forge g, QvCase c, Func<int, int, int> slot, float t0, float t1, int rows, int around, Vector2 size, float lift, float point = 0.5f, float from = 0, float to = Tau, float off = 0.0008f, int fine = 4)
        {
            for (int j = 0; j < rows; j++) for (int i = 0; i < around; i++) { float a = Mathf.Lerp(from, to, (i + (j & 1) * 0.5f + 0.25f) / around), t = Mathf.Lerp(t0, t1, rows < 2 ? 0 : j / (rows - 1f)); int sl = slot(j, i); if (sl < 0) continue; float q = lift * (0.85f + 0.3f * ((i * 7 + j * 3) % 5) / 4f); g.Sheet(sl, fine, fine + 1, (u, v) => { float x = 2 * u - 1, w = v < 0.55f ? 0.86f + 0.25f * v : 1 * (float)Sure.Pow(Math.Max(0, 1 - (v - 0.55f) / 0.45f), point); return c.On(a, t, new Vector2(x * size.x * w, -v * size.y), off + q * v * v + q * 0.55f * (1 - x * x) * (0.3f + 0.7f * v)); }, (u, v) => 0.66f + 0.34f * v); }
        }
        /// <summary>Stitches across a line on the case.</summary>
        private static void QvStitch(Forge g, int slot, QvCase c, Func<float, Vector2> way, int n, float half, float r, bool cross = false) { if (g.C > 1.5f) n = Math.Max(3, n / 2); for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n; Vector2 w = way(t), d = way(Math.Min(1, t + 0.02f)) - way(Math.Max(0, t - 0.02f)); float len = c.Y1 - c.Y0, rad = c.Rx(w.y); var dd = new Vector2(d.x * rad, d.y * len).normalized; var side = new Vector2(-dd.y, dd.x); for (int k = 0; k < (cross ? 2 : 1); k++) { var o = (side + dd * (cross ? k == 0 ? 0.7f : -0.7f : 0.25f)) * half; g.Tube(slot, new[] { c.On(w.x, w.y, -o, -0.0006f), c.On(w.x, w.y, -o * 0.7f, r * 0.9f), c.On(w.x, w.y, o * 0.7f, r * 0.9f), c.On(w.x, w.y, o, -0.0006f) }, q => r, 5); } } }
        /// <summary>Rivets, pearls or thorns along a line on the case.</summary>
        private static void QvStuds(Forge g, int slot, QvCase c, Func<float, Vector2> way, int n, float r, float high = 0.7f) { for (int i = 0; i < n; i++) { var w = way((i + 0.5f) / n); Vector3 p = c.At(w.x, w.y, -r * 0.2f), o = c.Out(w.x, w.y); g.Tube(slot, new[] { p, p + o * r * high * 0.6f, p + o * r * high }, t => r * (t < 0.3f ? 1 : t < 0.8f ? 0.82f : 0.35f), 8); } }
        /// <summary>The strap that hangs at the side of a quiver nobody wears, with its buckle.</summary>
        private static void QvStrap(Forge g, int hide, int metal, QvCase c, float wide = 0.0090f, float angle = 1.75f, float slack = 0.050f, float t0 = 0.10f, float t1 = 0.93f) { if (g.Slot < 0) return; QvStrapped(g, hide, metal, c, wide, angle, slack, t0, t1); QvLean(g.S, g.Fine ? 14000 : 4800, g.Fine ? 0.00010f : 0.0005f); /* always the last thing a quiver gets */ }
        private static void QvStrapped(Forge g, int hide, int metal, QvCase c, float wide, float angle, float slack, float t0, float t1)
        {
            var o = c.Out(angle, 0.5f); Vector3 a = c.At(angle, t0, 0.002f), b = c.At(angle, t1, 0.002f); Vector3 At(float t) => Vector3.Lerp(a, b, t) + o * (slack * (float)Sure.Pow(Math.Max(0, Math.Sin(t * 3.1415)), 0.75)) + V(0, -0.028f * Sn(t * 3.1416), 0) * (1 - t); g.Loft(hide, Curve(g.N(22), At), t => new Vector2(0.0019f, wide * (t > 0.40f && t < 0.52f ? 1.10f : 1)), strap_, o); if (metal < 0) return; foreach (float t in new[] { 0.02f, 0.98f }) QvBead(g, metal, At(t) + o * 0.002f, 0.0052f); if (!g.Fine) return;
            var m = At(0.46f); var d = (At(0.48f) - At(0.44f)).normalized; var x = Vector3.Cross(d, o).normalized; g.Tube(metal, new[] { m + x * (wide * 1.35f) + d * 0.009f, m - x * (wide * 1.35f) + d * 0.009f, m - x * (wide * 1.35f) - d * 0.009f, m + x * (wide * 1.35f) - d * 0.009f, m + x * (wide * 1.35f) + d * 0.009f }, t => 0.0017f, 6); g.Tube(metal, m - d * 0.009f + o * 0.0025f, m + d * 0.009f + o * 0.0025f, 0.0012f, 0.0012f, 6); for (int i = 0; i < 4; i++) QvBead(g, metal, At(0.56f + 0.055f * i) + o * 0.0016f, 0.0013f);
        }

        /// <summary>A small ball of few faces, for the many.</summary>
        private static void QvBead(Forge g, int slot, Vector3 at, float r, float high = 1) => g.Tube(slot, Curve(5, t => at + V(0, r * high * (2 * t - 1), 0)), t => r * Bead(t), 8);

        private static void QvHair(Forge g, int slot, Vector3 at, Vector3 way, float r) => g.S.Loft(slot, new[] { at, at + way * 0.5f, at + way + V(0, -0.15f * way.magnitude, 0) }, t => Vector2.one * r * (1.03f - t), Statue.Edge4, Vector3.right, One(g.Bone), false);

        /// <summary>A shoulder piece of domes one under the other. m: +1 the right, -1 the left.</summary>
        private static void QvSpaulder(Forge g, int plate, int rim, float m, int layers, float size, float out_ = 0.128f, float y = 0.815f)
        {
            int old = g.Bone; for (int k = 0; k < layers; k++) { g.Bone = k == 0 ? Chest : m > 0 ? RArm : LArm; float r = size * (1 - 0.10f * k); var o = V(m * (out_ + 0.020f * k), y - 0.026f * k, -0.012f); Vector3 At(float u, float v) { float a = (u * 2 - 1) * 1.62f, b = Mathf.Lerp(-0.55f, 1.12f, v); return o + V(m * Cs(a) * Sn(b) * r * 1.05f, Cs(b) * r * 0.80f, Sn(a) * r * (0.55f + 0.55f * Math.Abs(Sn(b))) * 1.05f); } g.Sheet(plate, 9, 7, At, (u, v) => 0.75f + 0.25f * v); g.Tube(rim, g.Way(18, t => At(t, 1)), t => size * 0.055f, 6); } g.Bone = old;
        }

        // ---- arrows

        /// <summary>One vane of a fletching. form 0 a parabola, 1 a shield cut, 2 swept back, 3 torn, 4 a leaf, 5 notched like a wing.</summary>
        private static void QvVane(Forge g, int slot, Vector3 tip, Vector3 way, Vector3 side, float len, float wide, int form, float curl = 0.15f)
        {
            var nrm = Vector3.Cross(way, side).normalized; float W(float v) => form == 1 ? v < 0.10f ? v * 7 + 0.3f : 1.02f - 0.85f * v * v : form == 2 ? (float)Sure.Sqrt(Math.Max(0, Math.Min(1, v * 9))) * (1 - v) * 1.1f + 0.05f : form == 3 ? (0.35f + 0.65f * Sn(0.3f + v * 2.6f)) * (0.72f + 0.42f * ((int)(v * 11) * 5 % 3) / 2f) : form == 4 ? 1.15f * Sn(3.1f * (float)Sure.Pow(v, 0.8)) + 0.03f : form == 5 ? 0.45f + 0.75f * (1 - (v * 3 - (int)(v * 3))) * (1 - 0.5f * v) : Sn(0.30f + v * 2.6f);
            int n = g.N(form == 3 || form == 5 ? 11 : 7); g.Sheet(slot, 2, n, (u, v) => { float w = W(v) * wide * u, back = form == 2 ? 0.35f * w : form == 5 ? 0.3f * w : 0; return tip - way * (len * v - back) + side * w + nrm * (curl * w * (u + 0.5f * Sn(v * 3))); }, (u, v) => 0.78f + 0.22f * Sn(v * 40 + u * 6) * (g.Fine ? 1 : 0));
        }
        /// <summary>An arrow whose nock is at its upper end: shaft, painted bands, a string's notch, vanes.</summary>
        private static void QvArrow(Forge g, int shaft, int vane, int nock, Vector3 from, Vector3 to, float r = 0.0026f, float len = 0.052f, float wide = 0.0125f, int form = 0, int vanes = 3, float spin = 0, int band = -1, int odd = -1)
        {
            var d = (to - from).normalized; var t0 = Turn.Along(d, Vector3.back) * Turn.Yaw(spin); g.Tube(shaft, from, to, r, r, 7); foreach (float m in new[] { -1f, 1 }) g.Tube(nock, new[] { to - d * 0.001f, to + d * r * 2 + t0.X * (m * r * 0.72f), to + d * r * 4.4f + t0.X * (m * r * 0.80f) }, t => r * (t < 0.4f ? 1.12f : 0.48f), 6);
            for (int i = 0; i < vanes; i++) { var side = t0 * Turn.Yaw(i * Tau / vanes) * Vector3.right; QvVane(g, i == 0 && odd >= 0 ? odd : vane, to - d * 0.003f + side * r * 0.6f, d, side, len, wide, form); } if (!g.Fine) return; g.Wrap(band >= 0 ? band : nock, to - d * (len + 0.004f), to - d * (len + 0.012f), r * 1.12f, 5, 0.0010f, 0.0007f); if (band >= 0) for (int i = 0; i < 3; i++) g.Tube(band, to - d * (len + 0.017f + 0.006f * i), to - d * (len + 0.017f + 0.006f * i + 0.0030f), r * 1.18f, r * 1.18f, 7);
        }
        /// <summary>Places for n things standing in the mouth, spread evenly and leaning outward: make(i, foot, tip).</summary>
        private static void QvFill(Forge g, QvCase c, int n, float tall, float lean, float uneven, Action<int, Vector3, Vector3> make, float deep = 0.62f, float room = 0.66f, float first = 0.4f)
        {
            for (int i = 0; i < n; i++) { float a = first + i * 2.39996f, q = room * (float)Sure.Sqrt((i + 0.35f) / n); Vector3 In(float t, float k) { var o = c.Axis(t); return o + (c.At(a, t) - o - V(0, c.Top == null ? 0 : c.Top(a) * Mathf.Clamp01(t * 1.6f - 0.6f), 0)) * k; } var foot = In(deep, q * 0.9f); var top = In(1, q); var up = (c.Axis(1) - c.Axis(0.9f)).normalized; var out_ = top - c.Axis(1); make(i, foot, top + up * (tall * (1 + uneven * Sn(i * 2.7f + 1))) + out_ * lean); }
        }

        /// <summary>Takes out the corners nobody misses: in tubes, balls and hanging cloth, never at an edge.</summary>
        private static void QvLean(Statue s, int goal, float slack) { if (s.Triangles > goal) RotfReborn.World3D.Thin.Out(s.Corners, s.Index, s.Corners.Count, s.Index.Count, goal, slack, null, false, null); }

        // ---- on a back

        /// <summary>The quiver from the hand, a little coarser, slung over the right shoulder. at: its middle; lean: how far it lies over (radians); size: against the one in the hand.</summary>
        private static void QvBack(Forge g, int hide = -1, int metal = -1, float size = 0.86f, float lean = 0.52f, Vector3? at = null, float turn = 0, float coarse = 1.7f, Making how = null, int bone = Motion.Chest)
        {
            var t = new Statue { High = 0.34f, Goal = 3600 }; var f = new Forge { S = t, K = g.K, F = g.F, R = g.R, Name = g.Name, Slot = -IQuiver, Seed = g.Seed, Fine = false, C = coarse }; (how ?? relics.Value.Held[g.Name].make)(f); t.Slots = g.K.Slots.ToArray(); t.Fire(); QvLean(t, 5000, 0.00022f);
            var q = Turn.Along(V(Sn(lean), Cs(lean), -0.06f), V(0, 0, 1)) * Turn.Yaw(turn); var o = at ?? V(0.006f, 0.752f, -0.122f); int from = g.S.Extra.Count; foreach (var x in t.Corners) { var c = x; c.At = o + q * (x.At * size); c.Normal = q * x.Normal; c.B0 = (byte)bone; c.B1 = c.B2 = c.B3 = 0; c.W0 = 255; c.W1 = c.W2 = c.W3 = 0; g.S.Extra.Add(c); } foreach (int i in t.Index) g.S.ExtraIndex.Add(from + i); if (hide >= 0) QvSling(g, hide, metal);
        }
        /// <summary>The strap over the right shoulder and under the left arm, buckled on the breast.</summary>
        private static Vector3 QvAcross(float t, float off = 0) { float a = t * Tau; var side = V(0.560f, 0.828f, 0); return V(-0.012f, 0.716f, -0.006f) + side * (Cs(a) * (0.150f + off)) + V(0, 0, 1) * (Sn(a) * (0.0860f + off)); }
        private static void QvSling(Forge g, int hide, int metal, float wide = 0.0105f, int buckle = 0) { int old = g.Bone; g.Bone = Chest; g.Loft(hide, Curve(40, t => QvAcross(t)), t => new Vector2(0.0024f, wide), strap_, V(0.56f, 0.83f, 0)); if (metal >= 0) { var p = QvAcross(0.27f, 0.003f); var d = (QvAcross(0.28f) - QvAcross(0.26f)).normalized; var o = V(0, 0, 1); var x = Vector3.Cross(d, o).normalized; float w = wide * 1.35f; if (buckle == 0) g.Tube(metal, new[] { p + x * w + d * w, p - x * w + d * w, p - x * w - d * w, p + x * w - d * w, p + x * w + d * w }, t => 0.0026f, 6); foreach (float t in new[] { 0.10f, 0.16f, 0.36f, 0.42f }) QvBead(g, metal, QvAcross(t, 0.002f), 0.0042f); } g.Bone = old; }
    }
}
