using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Tools for cloaks. Each cloak is one function in the space of a body (feet at 0, crown at 1, looking along +z), made twice: on somebody's shoulders, moving with them, and on nobody,
    // for the interface and the hand: there the hood is up with nothing in it. QvBare(g) tells which. What lies on the cloth is given by u (0 its right edge to 1) and v (0 the collar to 1 the hem).
    public static partial class Sculptor
    {
        private static bool QvBare(Forge g) => g.Slot < 0;
        /// <summary>Cloth that has hung, as something to sew, rivet and paint on.</summary>
        private sealed class QvCloth : QvCase
        {
            public Drape D; public Func<float, float> Hem = u => 1; public float Long = 0.74f; public Func<float, float> Wide;
            public override Vector3 At(float u, float v, float off = 0) { u = Mathf.Clamp01(u); v = Mathf.Clamp01(v) * Hem(u); return D.At(u, v) + D.Normal(u, v) * off; }
            public override Vector3 Out(float u, float v) => D.Normal(Mathf.Clamp01(u), Mathf.Clamp01(v) * Hem(Mathf.Clamp01(u)));
            public override Vector3 On(float u, float v, Vector2 o, float off = 0) => At(u + o.x / Wide(v), v - o.y / Long, off);
        }
        /// <summary>A stiff board fixed to the cloth at one place, for what must not follow its folds: At(x, y) in tiles from its middle.</summary>
        private sealed class QvBoard : QvCase
        {
            private readonly Vector3 o, x, y, n;
            public QvBoard(QvCloth c, float u, float v, float r) { o = c.At(u, v); float du = r / c.Wide(v), dv = r / c.Long; y = Statue.Unit(c.At(u, v - dv) - c.At(u, v + dv), Vector3.up); var a = c.At(u + du, v) - c.At(u - du, v); x = Statue.Unit(a - y * Vector3.Dot(a, y), Vector3.right); n = Vector3.Cross(x, y); if (Vector3.Dot(n, c.Out(u, v)) < 0) n = -n; float up = 0; for (int i = -3; i <= 3; i++) for (int j = -3; j <= 3; j++) if (i * i + j * j < 10) up = Math.Max(up, Vector3.Dot(c.At(u + du * i / 3f, v + dv * j / 3f) - o, n)); o += n * (up * 0.8f); Rx = Rz = t => 1; Y0 = 0; Y1 = 1; }
            public override Vector3 At(float a, float t, float off = 0) => o + x * a + y * t + n * off;
            public override Vector3 Out(float a, float t) => n;
            public override Vector3 On(float a, float t, Vector2 w, float off = 0) => At(a + w.x, t + w.y, off);
        }
        /// <summary>How a cloak is cut: length, width at collar and hem, how far it comes round to the front (radians from the back), stiffness.</summary>
        private sealed class QvPattern { public float Len = 0.60f, Top = 0.42f, Low = 0.80f, Round = 1.95f, Stiff = 0.2f, Gap = 0.05f; public Func<float, float> Hem; public Func<float, float, int> Paint; public int Cloth, Lining = -1, Nu = 74, Nv = 28; public bool Seams = true; }
        private static QvCloth QvHang(Forge g, QvPattern p)
        {
            bool bare = QvBare(g); const float sh = 1.12f, more = 0.013f; float round = bare ? 2.74f : p.Round, long_ = p.Len * 1.24f * (bare ? 0.86f : 1), k = g.Seed % 3; Vector3 Collar(float u) { double a = round * (1 - 2 * u); float n = bare ? 0.70f : 1; return V((float)Math.Sin(a) * (0.098f * sh + more) * n, 0.846f + more * 0.6f - 0.018f * (float)(Math.Sin(a) * Math.Sin(a)), -0.020f - (float)Math.Cos(a) * (0.058f + more)); }
            Vector3 Start(float u, float v) { var c = Collar(u); double a = round * (1 - 2 * u); float q = (float)Sure.Pow(v, 0.7), o = 0.026f * q * Ripple(a, bare ? 11 : 8, k); if (bare) return V(c.x + Sn(a) * (0.150f * q + 1.5f * o), c.y - long_ * v, c.z - Cs(a) * (0.115f * q + 1.5f * o)); return V(c.x + (float)Math.Sin(a) * (0.050f * q + o), c.y - long_ * v, Math.Min(c.z, Mathf.Lerp(c.z, -0.105f, Math.Min(1, v * 4))) - 0.055f * q - (float)Math.Cos(a) * o); }
            var body = new List<Drape.Solid>(); void Add(Vector3 a, Vector3 b, float ra, float rb, float flat = 1) => body.Add(new Drape.Solid { A = a, B = b, Ra = ra + more, Rb = rb + more, Flat = flat }); Add(V(0, 0.77f, 0), V(0, 0.62f, 0), 0.102f * sh, 0.090f, 0.80f); Add(V(0, 0.60f, 0), V(0, 0.52f, -0.004f), 0.098f, 0.108f, 0.86f); if (bare) Add(V(0, 0.60f, 0), V(0, 0.10f, 0), 0.095f, 0.178f, 0.80f); else Add(V(0, 0.52f, 0), V(0, 0.05f, 0), 0.110f, 0.120f, 0.82f); foreach (float m in new[] { -1f, 1 }) if (bare) Add(V(m * 0.03f, 0.805f, -0.014f), V(m * 0.108f, 0.775f, -0.010f), 0.030f, 0.036f); else Add(V(m * 0.03f, 0.815f, -0.014f), V(m * 0.118f * sh, 0.795f, -0.010f), 0.044f, 0.054f);
            float w0 = bare ? 0.50f : p.Top, w1 = bare ? Math.Max(1.45f, p.Low * 1.75f) : p.Low; Func<float, float> wide = v => Mathf.Lerp(w0, w1, (float)Sure.Pow(v, 0.72)); var d = Drape.Of(FormattableString.Invariant($"qv{bare}/{p.Len:F2}/{p.Top:F2}/{p.Low:F2}/{p.Round:F2}/{p.Stiff:F2}/{p.Gap:F2}/{k}"), 58, 34, false, Start, wide, long_, body.ToArray(), (j, n) => j == 0, p.Stiff, 110, g.Seed % 3 + 70, null, bare ? v => p.Gap + 0.13f * v : (Func<float, float>)null);
            var c0 = new QvCloth { D = d, Long = long_, Wide = wide, Rx = v => wide(v), Y0 = 0.846f, Y1 = 0.846f - long_ }; if (p.Hem != null) c0.Hem = p.Hem; var real = new float[9]; for (int j = 0; j <= 8; j++) { float sum = 0; for (int i = 0; i < 14; i++) sum += (d.At((i + 1) / 14f, j / 8f) - d.At(i / 14f, j / 8f)).magnitude; real[j] = sum; } /* folds eat width: what is sewn on is measured by what is seen */ c0.Wide = c0.Rx = v => { float y = Mathf.Clamp01(v) * 8; int j = Math.Min(7, (int)y); return Mathf.Lerp(real[j], real[j + 1], y - j); }; int from = g.S.Corners.Count; bool coarse = !bare || !g.Fine; int nu = coarse ? p.Nu * 5 / 8 : p.Nu * 7 / 8, nv = coarse ? p.Nv * 5 / 8 : p.Nv * 7 / 8; QvLaid(g, p.Cloth, c0, nu, nv, 0, false, p.Paint); QvLaid(g, p.Lining >= 0 ? p.Lining : p.Cloth, c0, p.Hem == null && p.Paint == null ? nu / 2 : nu * 3 / 4, nv / 2, bare ? -0.0032f : -0.0046f, true, p.Paint == null ? (Func<float, float, int>)null : (u, v) => p.Paint(u, v) < 0 ? -1 : p.Lining >= 0 ? p.Lining : p.Cloth);
            if (p.Seams) { QvLine(g, p.Cloth, c0, p.Hem == null ? 58 : nu, t => new Vector2(t, 1), t => 0.0028f, 0); foreach (int e in new[] { 0, 1 }) QvLine(g, p.Cloth, c0, 34, t => new Vector2(e, t), t => 0.0028f, 0); }
            g.S.Loft(p.Cloth, Curve(26, t => Collar(t) + V(0, 0.005f, 0)), t => new Vector2(0.0115f, 0.0090f) * (0.5f + 0.55f * Sn(t * 3.14f)) * (1 + 0.10f * Sn(t * 31 + k)), Statue.Circle8, Vector3.up, One(Chest), false); QvSway(g, from, long_); return c0;
        }
        /// <summary>The cloth as triangles. paint: a slot for any place, -1 where it is torn out.</summary>
        private static void QvLaid(Forge g, int slot, QvCloth c, int nu, int nv, float off, bool inside, Func<float, float, int> paint)
        {
            var s = g.S; Corner New(float u, float v, int sl) { float h = v * c.Hem(u), k = c.D.Folds(u, h); var n = c.D.Normal(u, h); return new Corner { At = c.D.At(u, h) + n * off, Normal = inside ? -n : n, Slot = (byte)sl, Open = 255, Edge = (byte)Mathf.Clamp(128 + k * 52, 40, 215), Shade = (byte)(255 * Mathf.Clamp01((inside ? 0.62f : 1) * (0.90f + 0.32f * Math.Min(0.3f, k) + (k < 0 ? 0.22f * k : 0)))), B0 = (byte)g.Bone, W0 = 255, U = (ushort)(inside ? 65535 : 0) }; }
            int f = s.Corners.Count; if (paint == null) for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) s.Corners.Add(New(i / (float)nu, j / (float)nv, slot)); for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a, b, d, e; if (paint == null) { a = f + j * (nu + 1) + i; b = a + 1; d = b + nu + 1; e = a + nu + 1; } else { float u = i / (float)nu, v = j / (float)nv, u1 = (i + 1f) / nu, v1 = (j + 1f) / nv; int sl = paint((u + u1) / 2, (v + v1) / 2); if (sl < 0) continue; a = s.Corners.Count; b = a + 1; d = a + 2; e = a + 3; s.Corners.Add(New(u, v, sl)); s.Corners.Add(New(u1, v, sl)); s.Corners.Add(New(u1, v1, sl)); s.Corners.Add(New(u, v1, sl)); } s.Index.Add(a); s.Index.Add(b); s.Index.Add(d); s.Index.Add(a); s.Index.Add(d); s.Index.Add(e); }
        }
        /// <summary>A stretch of another colour laid on the cloth between two lines, its edges smooth whatever they do.</summary>
        private static void QvBand(Forge g, int slot, QvCloth c, Func<float, float> top, Func<float, float> low, float off = 0.0014f, int n = 96, int rows = 4, float u0 = 0, float u1 = 1) { if (u1 - u0 > 0.5f) n = Math.Max(n, 72); n = QvBare(g) && g.Fine ? n : n * 5 / 8; int f = g.S.Corners.Count; for (int j = 0; j <= rows; j++) for (int i = 0; i <= n; i++) { float u = Mathf.Lerp(u0, u1, i / (float)n), v = Mathf.Lerp(top(u), low(u), j / (float)rows), h = Mathf.Clamp01(v) * c.Hem(u), k = c.D.Folds(u, h); var o = c.D.Normal(u, h); g.S.Corners.Add(new Corner { At = c.D.At(u, h) + o * off, Normal = o, Slot = (byte)slot, Open = 255, Edge = (byte)Mathf.Clamp(128 + k * 52, 40, 215), Shade = (byte)(255 * Mathf.Clamp01(0.90f + 0.32f * Math.Min(0.3f, k) + (k < 0 ? 0.22f * k : 0))), B0 = (byte)g.Bone, W0 = 255 }); } for (int j = 0; j < rows; j++) for (int i = 0; i < n; i++) { int a = f + j * (n + 1) + i, b = a + 1, d = b + n + 1, e = a + n + 1; g.S.Index.Add(a); g.S.Index.Add(b); g.S.Index.Add(d); g.S.Index.Add(a); g.S.Index.Add(d); g.S.Index.Add(e); } }
        /// <summary>What was made since from hangs with the cloth: three chains of bones, as a cape's.</summary>
        private static void QvSway(Forge g, int from, float long_ = 0.744f)
        {
            if (QvBare(g)) return; g.S.Rebind(from, (p, pull) => { float v = Mathf.Clamp01((0.838f - p.y) / long_), a = Mathf.Clamp(p.x / Mathf.Lerp(0.130f, 0.2f, v), -1, 1), side = Mathf.Clamp01(Math.Abs(a) * 1.25f - 0.15f); int far = a > 0 ? CapeR : CapeL; void Row(int i, float w) { pull[Cape + i] += w * (1 - side); pull[far + i] += w * side; } if (v < 0.14f) { float t = v / 0.14f; pull[Chest] = 1 - t; Row(0, t); } else if (v < 0.48f) { float t = (v - 0.14f) / 0.34f; Row(0, 1 - t); Row(1, t); } else { float t = Mathf.Clamp01((v - 0.48f) / 0.36f); Row(1, 1 - t); Row(2, t); } });
        }
        /// <summary>Sews on the cloth: everything make adds moves with it.</summary>
        private static void QvSewn(Forge g, QvCloth c, Action make) { int from = g.S.Corners.Count; make(); QvSway(g, from, c.Long); }

        /// <summary>The shoulders under a cloak as something to lay plates, fur and feathers on: angle 0 at the back, t 0 at the neck to 1 at its edge.</summary>
        private static QvCase QvShoulders(float low = 0.120f, float wide = 0.176f, float deep = 0.126f, float neck = 0.056f) => new QvCase { Y0 = 0.858f, Y1 = 0.858f - low, Mid = t => V(0, 0, -0.014f), Rx = t => Mathf.Lerp(neck, wide, (float)Sure.Pow(Mathf.Clamp01(t), 0.62)) + 0.004f, Rz = t => Mathf.Lerp(neck, deep, (float)Sure.Pow(Mathf.Clamp01(t), 0.62)) + 0.004f };
        /// <summary>A shoulder cape of cloth or hide over it all. low: how long.</summary>
        private static QvCase QvMantle(Forge g, int slot, float low = 0.120f, float folds = 9, float deep = 0.0085f, float rough = 0.0015f, float wide = 0.176f, float back = 0.126f)
        {
            var m = g.S.Add(slot, 0.0125f * Math.Max(1, g.C * 0.8f)); m.Rough = rough; m.RoughSize = 40; m.Lumps.Add(Skirt(V(0, 0.858f, -0.014f), low, new Vector2(0.056f, 0.056f), new Vector2(wide, back), folds, deep, Chest, Chest, 0.62f)); m.Lumps.Add(Cut(Skirt(V(0, 0.814f, -0.012f), low + 0.01f, new Vector2(0.045f, 0.035f), new Vector2(wide - 0.026f, back - 0.028f), 0, 0, Chest, Chest, 0.7f), 0.004f)); m.Arms = 0.6f; return QvShoulders(low, wide, back);
        }
        /// <summary>Tufts of fur standing on a case, all the same way.</summary>
        private static void QvPelt(Forge g, int slot, QvCase c, float t0, float t1, int rows, int around, float len, float r, float from = 0, float to = Tau) { if (g.C > 1.5f) { rows = Math.Max(1, rows * 2 / 3); around = around * 2 / 3; r *= 1.4f; } for (int j = 0; j < rows; j++) for (int i = 0; i < around; i++) { float a = Mathf.Lerp(from, to, (i + (j & 1) * 0.5f + 0.25f * Sn(i * 7 + j)) / around), t = Mathf.Lerp(t0, t1, (j + 0.5f) / rows); QvHair(g, slot, c.At(a, t, -0.001f), (c.Out(a, t) * 0.8f + V(0.35f * Sn(i * 3.1f + j), -0.9f, 0.2f * Cs(i * 2.3f))).normalized * (len * (0.8f + 0.35f * Sn(i * 5.3f + j * 2))), r); } }

        /// <summary>The hood standing up with nobody in it: round at the opening, drawn back to a peak. rim: its rolled edge, or -1. Returns where any place of it is: u round the opening (0 its right foot, 0.5 the crown), v from the front to the back.</summary>
        private static Func<float, float, float, Vector3> QvHood(Forge g, int cloth, int dark, int rim, float peak = 0.045f, float wide = 0.072f, float high = 0.094f, float brim = 0.020f, float droop = 0.3f, Func<float, float> edge = null, Func<float, float, int> paint = null, float deep = 0.165f)
        {
            Vector3 P(float u, float v, float off) { float a = (u * 2 - 1) * 2.62f, round = (float)Sure.Sqrt(Math.Max(0, 1 - Sure.Pow(Math.Max(0, v - 0.20f) / 0.80f, 2.6))), top = Math.Max(0, Cs(a)), e = edge == null || v > 0.3f ? 0 : edge(u) * (1 - v / 0.3f); float rx = (wide + off) * (0.90f + 0.14f * Sn(v * 3.0f)) * Math.Max(0.02f, round), ry = (high + off) * (0.96f + 0.08f * Sn(v * 2.6f)) * (1 - 0.34f * v * v * v); float fold = 0.0022f * Sn(v * 21 + a * 2) * Math.Min(1, v * 3) * (0.4f + Math.Abs(Sn(a))); float back = v * v * v; var p = V(-Sn(a) * (rx + fold) * (Math.Abs(a) > 1.9f ? 1 - 0.10f * (Math.Abs(a) - 1.9f) : 1), 0.918f + Cs(a) * (ry + fold), 0.082f - deep * (v < 0.8f ? v : 0.8f + 0.2f * Sn((v - 0.8f) * 7.854f) * (0.55f + 0.45f * top)) + brim * top * (1 - v) * (1 - v) + e); p.y += peak * back * (0.35f + 0.65f * top) * (1 - droop * v); p.z -= peak * back * (0.35f + 0.5f * top); p.y -= 0.010f * v * (1 - top); return p; }
            int nu = g.N(30), nv = g.N(20); var o = new Vector3[nv + 1][]; var i0 = new Vector3[nv + 1][]; for (int j = 0; j <= nv; j++) { o[j] = new Vector3[nu + 1]; i0[j] = new Vector3[nu + 1]; for (int i = 0; i <= nu; i++) { o[j][i] = P(i / (float)nu, j / (float)nv, 0); i0[j][i] = P(i / (float)nu, j / (float)nv * 0.88f, -0.0050f); } } QvSkin(g, cloth, o, false, false, 1, paint == null ? (Func<int, int, int>)null : (j, i) => paint((i + 0.5f) / nu, (j + 0.5f) / nv), 140); QvSkin(g, dark, i0, false, false, -1, null, 128, t => 0.8f - 0.7f * t);
            if (rim >= 0) g.Tube(rim, g.Way(34, t => P(t, 0, -0.002f)), t => 0.0046f, 8); g.Ball(g.Mat(Stuff.Cloth, 0x020203, 0.15f), V(0, 0.905f, 0.002f), 0.049f, 1.45f); return P;
        }
        /// <summary>The same hood lying on the back of somebody who has a head of their own.</summary>
        private static void QvHoodDown(Forge g, int cloth, int lining, float size = 1, float tip = 1)
        {
            int f = g.S.Corners.Count; Vector3 P(float u, float v) { float a = (u * 2 - 1) * 1.75f, w = 0.088f * size * (1 - 0.30f * v * v), s = Cs(a * 0.9f); return V(Sn(a) * w * (1 - 0.35f * v), 0.862f - 0.004f * Math.Abs(a) + size * (0.018f * Sn(v * 3.0f) - (0.110f * v * v * v + 0.020f * v) * (0.35f + 0.65f * Math.Max(0, s)) * tip), -0.022f - Cs(a) * (0.066f + 0.030f * size * Sn(v * 2.7f)) + 0.003f * Sn(u * 17 + v * 6)); } int nu = g.N(24), nv = g.N(12); var o = new Vector3[nv + 1][]; for (int j = 0; j <= nv; j++) { o[j] = new Vector3[nu + 1]; for (int i = 0; i <= nu; i++) o[j][i] = P(i / (float)nu, j / (float)nv); } QvSkin(g, cloth, o, false, false, 1, null, 140); g.Tube(lining, g.Way(26, t => P(t, 0) + V(0, 0.001f, 0)), t => 0.0075f * (0.6f + 0.5f * Sn(t * 3.14f)), 8); g.Tube(cloth, g.Way(20, t => P(t, 0.34f) + V(0, 0.002f, -0.002f)), t => 0.0095f * (0.35f + 0.7f * Sn(t * 3.14f)), 8);
        }
        /// <summary>A collar that stands: high at the back or at the sides. outline: how high at every angle from the back.</summary>
        private static void QvCollar(Forge g, int cloth, int lining, int rim, Func<float, float> high, float round = 2.35f, float flare = 0.38f) { int n = g.N(34), m = 5; Vector3 P(float u, float v, float off) { float a = (u * 2 - 1) * round, h = high(a); return V(Sn(a) * (0.070f + off + flare * h * v * v * Math.Abs(Sn(a))), 0.846f + h * v, -0.016f - Cs(a) * (0.064f + off + flare * h * v * v)); } foreach (int side in new[] { 0, 1 }) { var r = new Vector3[m + 1][]; for (int j = 0; j <= m; j++) { r[j] = new Vector3[n + 1]; for (int i = 0; i <= n; i++) r[j][i] = P(i / (float)n, j / (float)m, side == 0 ? 0.0012f : -0.0016f); } QvSkin(g, side == 0 ? cloth : lining, r, false, false, side == 0 ? 1 : -1, null, 150); } g.Tube(rim, g.Way(44, t => P(t, 1, 0)), t => 0.0026f, 6); }
        private static readonly Vector3 qvThroat = new Vector3(0, 0.818f, 0.066f);
        /// <summary>A chain or cord from shoulder to shoulder across the breast.</summary>
        private static void QvBreast(Forge g, int slot, float sag = 0.020f, float link = 0, float y = 0.812f, float x = 0.062f, float z = 0.054f) { Vector3 a = V(-x, y, z), b = V(x, y, z); Vector3 At(float t) { float u = 4 * t * (1 - t); return Vector3.Lerp(a, b, t) + V(0, -sag * u, 0.018f * u); } if (link <= 0) { g.Tube(slot, g.Way(18, At), t => 0.0030f + 0.0006f * Sn(t * 80), 6); return; } int n = Math.Max(3, (int)((0.13f + sag) / (link * 1.5f))); if (g.C > 1.5f) { g.Tube(slot, g.Way(12, At), t => link * 0.3f * (1 + 0.3f * Sn(t * 60)), 6); return; } for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n; g.Chain(slot, At(t - 0.5f / n), At(t + 0.5f / n), 0, link); } }

        /// <summary>For the interface and the hand: the cloak on nobody, turned to look at us. In the hand its corners follow the fist, the shoulder and the air (bones 0 to 3).</summary>
        private static void QvNobody(Forge g, Making how)
        {
            var t = new Statue { High = 1, Goal = g.Fine ? 3800 : 2600 }; var f = new Forge { S = t, K = g.K, F = g.F, R = g.R, Name = g.Name, Slot = -ICloak, Seed = g.Seed, Fine = g.Fine, C = g.Fine ? 1.45f : 2.0f, Bone = Chest }; how(f); t.Slots = g.K.Slots.ToArray(); t.Fire(); QvLean(t, g.Fine ? 17000 : 5500, g.Fine ? 0.00030f : 0.0014f); g.Length = 0.62f; const float size = 0.80f; int from = g.S.Extra.Count;
            foreach (var x in t.Corners) { var c = x; c.At = new Vector3(-x.At.x, x.At.y - 0.86f, -x.At.z) * size; c.Normal = new Vector3(-x.Normal.x, x.Normal.y, -x.Normal.z); float u = Mathf.Clamp01(0.5f - c.At.x / 0.30f), v = Mathf.Clamp01(-c.At.y / 0.50f), low = v * v; u = Mathf.Lerp(u, 1, Soft01((c.At.y + 0.022f) / 0.030f)); /* the hood stays on the shoulder: in our own hand it is out of sight, or somebody seems to stand before us */ c.B0 = 0; c.B1 = 1; c.B2 = 2; c.B3 = 3; c.W1 = (byte)(u * (1 - low) * 255); c.W2 = (byte)((1 - u) * low * 255); c.W3 = (byte)(u * low * 255); c.W0 = (byte)(255 - c.W1 - c.W2 - c.W3); g.S.Extra.Add(c); } foreach (int i in t.Index) g.S.ExtraIndex.Add(from + i);
        }
        private static void QvWearing(Forge g, Making how)
        {
            var s = new Statue { High = 1, Goal = 3200 }; var f = new Forge { S = s, K = g.K, F = g.F, R = g.R, Name = g.Name, Slot = ICloak, Seed = g.Seed, Fine = false, C = 1.7f, Bone = Chest }; how(f);
            // what lies on the shoulder cape goes with the arms as the cape itself does (Part.Arms)
            for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; if (c.B0 != Chest || c.W0 != 255) continue; float t = 0.6f * Soft01((Math.Abs(c.At.x) - 0.045f) / 0.11f) * Soft01((0.858f - c.At.y) / 0.11f * 1.4f); if (t < 0.01f) continue; c.B1 = (byte)(c.At.x > 0 ? RArm : LArm); c.W1 = (byte)(255 * t); c.W0 = (byte)(255 - c.W1); s.Corners[i] = c; }
            s.Slots = g.K.Slots.ToArray(); s.Fire(); QvLean(s, 7000, 0.00038f); int from = g.S.Extra.Count; g.S.Extra.AddRange(s.Corners); foreach (int i in s.Index) g.S.ExtraIndex.Add(from + i);
        }
    }
}
