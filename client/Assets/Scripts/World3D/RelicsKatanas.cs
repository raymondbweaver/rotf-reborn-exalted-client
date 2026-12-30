using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Katanas and throwing stars, one by one: this file has what their smith uses again and again, RelicsKatanasTiers.cs the two families, RelicsKatanasSets.cs and RelicsKatanasLone.cs what there is one of, RelicsKatanasStars.cs the stars.
    // Two fists hold every katana, one at 0 and one 0.08 below, each round a hole of 0.0125: from 0.045 above to 0.125 below a grip is plain, round and no thicker than that. Caps, tassels and charms begin after it.
    public static partial class Sculptor
    {
        private const float KtFoot = -0.130f, KtTop = 0.063f, KtEnd = 0.530f; private static readonly Vector2 KtHalf = new Vector2(0.0110f, 0.0103f);

        // ---- skins of rings whose outline may change along the way

        /// <summary>A skin over rings of corners, one material a side; flat faces that Soften rounds where they hardly bend.</summary>
        private static void KtSkin(Forge g, Vector3[][] rings, int[] sides, bool closed, float soft = 34, Func<int, byte> edge = null)
        {
            var s = g.S; int from = s.Corners.Count, n = rings.Length, m = rings[0].Length; void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int slot, byte e)
            {
                var o = Vector3.Cross(b - d, a - c); if (o.sqrMagnitude < 1e-20f) return; o = Statue.Unit(o, Vector3.up); int f = s.Corners.Count; Corner C(Vector3 p) => new Corner { At = p, Normal = o, Slot = (byte)slot, Open = 255, Edge = e, Shade = 255, B0 = (byte)g.Bone, W0 = 255 }; s.Corners.Add(C(a)); s.Corners.Add(C(b)); s.Corners.Add(C(c)); s.Corners.Add(C(d));
                if ((a - b).sqrMagnitude > 1e-14f) { s.Index.Add(f); s.Index.Add(f + 2); s.Index.Add(f + 1); } if ((c - d).sqrMagnitude > 1e-14f) { s.Index.Add(f); s.Index.Add(f + 3); s.Index.Add(f + 2); }
            }
            for (int i = 0; i + 1 < n; i++) for (int k = 0; k < (closed ? m : m - 1); k++) { int l = (k + 1) % m; Face(rings[i][k], rings[i][l], rings[i + 1][l], rings[i + 1][k], sides[k % sides.Length], edge == null ? (byte)160 : edge(k)); }
            KtSoften(s, from, soft);
        }
        /// <summary>Rounds the skin made since from, wherever its faces meet in less than angle degrees.</summary>
        private static void KtSoften(Statue s, int from, float angle)
        {
            float least = (float)Math.Cos(angle * 0.0174533f); var at = new Dictionary<(int, int, int), List<int>>(); for (int i = from; i < s.Corners.Count; i++) { var p = s.Corners[i].At; var q = ((int)Math.Round(p.x * 40000), (int)Math.Round(p.y * 40000), (int)Math.Round(p.z * 40000)); if (!at.TryGetValue(q, out var l)) at[q] = l = new List<int>(6); l.Add(i); }
            foreach (var l in at.Values) { if (l.Count < 2) continue; var flat = new Vector3[l.Count]; for (int i = 0; i < flat.Length; i++) flat[i] = s.Corners[l[i]].Normal; for (int i = 0; i < flat.Length; i++) { var sum = Vector3.zero; foreach (var o in flat) if (Vector3.Dot(o, flat[i]) > least) sum += o; var c = s.Corners[l[i]]; c.Normal = Statue.Unit(sum, flat[i]); s.Corners[l[i]] = c; } }
        }

        // ---- blades

        /// <summary>How the common katana bends: a little forward, then back.</summary>
        private static Func<float, float> KtBend(float much) => t => much * (0.9f * t - 1.75f * t * t);
        /// <summary>The edge's side of a blade: wide, a little less toward the point, which sweeps up to the back at -back over the last part of the way.</summary>
        private static Func<float, float> KtEdge(float wide, float back, float last = 0.075f, float less = 0.2f) => t => { float w = wide * (1 - less * t); if (t < 1 - last) return w; float q = (t - 1 + last) / last; return Mathf.Lerp(w, -back * (1 - less) * 0.96f, q * q * (0.55f + 0.45f * q)); };
        private static Func<float, float> KtSpine(float wide, float less = 0.2f) => t => wide * (1 - less * t);

        /// <summary>
        /// A forged blade along +y, edge toward +z: tempered edge, the line where its hardening ends, side, ridge, a groove along the back if groove is a colour, back.
        /// temper: how far the bright hardened part reaches from the edge, along the way (a wavy one is what smiths sign with); 0 to 1 of the way to the ridge. x: how far the whole blade is pushed aside.
        /// </summary>
        private static void KtBlade(Forge g, int body, int hard, int back, float y0, float y1, Func<float, float> front, Func<float, float> spine, Func<float, float> thick, Func<float, float> lean, Func<float, float> temper = null, int groove = -1, int n = 60, float ridge = 0.30f, float soft = 9, Func<float, float> x = null, (float from, float to)? cut = null)
        {
            n = g.N(n); var rings = new Vector3[n + 1][]; var gut = cut ?? (0.08f, 0.80f); for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, f = front(t), b = Math.Max(-f + 0.0002f, spine(t)), h = Math.Max(0.0003f, thick(t)), z = lean == null ? 0 : lean(t), y = Mathf.Lerp(y0, y1, t), all = f + b, r = -b + all * ridge * 1.15f, m = temper == null ? 0.35f : Mathf.Clamp(temper(t), 0.03f, 0.97f), deep = groove >= 0 && t > gut.Item1 && t < gut.Item2 ? 0.45f : 0.93f, o = x == null ? 0 : x(t); h *= Mathf.Clamp01(all / 0.006f);
                float q = Mathf.Lerp(f, r, m), hq = h * m * 0.98f; float g0 = Mathf.Lerp(r, -b, 0.22f), g1 = Mathf.Lerp(r, -b, 0.70f); Vector3 P(float side, float along) => V(o + side, y, z + along);
                rings[i] = new[] { P(0, f), P(hq, q), P(h, r), P(h * 0.96f, g0), P(h * deep, Mathf.Lerp(g0, g1, 0.25f)), P(h * deep, Mathf.Lerp(g0, g1, 0.75f)), P(h * 0.85f, g1), P(h * 0.62f, -b), P(0, -b - all * 0.035f), P(-h * 0.62f, -b), P(-h * 0.85f, g1), P(-h * deep, Mathf.Lerp(g0, g1, 0.75f)), P(-h * deep, Mathf.Lerp(g0, g1, 0.25f)), P(-h * 0.96f, g0), P(-h, r), P(-hq, q) };
            }
            foreach (int i in new[] { 0, n }) { var ends = new Vector3[16]; var mid = Vector3.zero; foreach (var p in rings[i]) mid += p / 16; for (int k = 0; k < 16; k++) ends[k] = mid; KtSkin(g, i == 0 ? new[] { ends, rings[0] } : new[] { rings[n], ends }, new[] { body }, true, 60); }
            int u = groove < 0 ? body : groove; KtSkin(g, rings, new[] { hard, body, body, body, u, body, body, back, back, body, body, u, body, body, body, hard }, true, soft, k => k == 0 || k == 15 ? (byte)190 : k == 1 || k == 14 ? (byte)150 : (byte)165);
        }
        /// <summary>A tempered edge in small waves; kind 0 straight, 1 gentle waves, 2 clove buds, 3 teeth, 4 clouds.</summary>
        private static Func<float, float> KtTemper(int kind, float mean, float much, float often) => t => { float a = t * often * Tau; switch (kind) { case 0: return mean; case 1: return mean + much * Sn(a) + much * 0.4f * Sn(a * 2.3f + 1); case 2: return mean + much * (float)Math.Abs(Math.Sin(a)) * (0.7f + 0.3f * Sn(a * 0.37f)); case 3: { float q = t * often - (float)Math.Floor(t * often); return mean + much * (q < 0.7f ? q / 0.7f : (1 - q) / 0.3f); } default: return mean + much * (0.5f * Sn(a) + 0.3f * Sn(a * 1.9f + 2) + 0.25f * Sn(a * 3.7f)); } };

        // ---- what stands between blade and hand

        /// <summary>The collar the blade sits in, the washers under and over the guard, and the grip's ferrule.</summary>
        private static void KtCollar(Forge g, int gold, int dark, float wide = 1, float y = KtTop, float high = 0.020f)
        {
            var o = new[] { new Vector2(1, 0), new Vector2(0.45f, 0.62f), new Vector2(-0.35f, 1), new Vector2(-1, 0.62f), new Vector2(-1.08f, 0), new Vector2(-1, -0.62f), new Vector2(-0.35f, -1), new Vector2(0.45f, -0.62f) }; g.Loft(gold, Rise(3, y + 0.008f, y + 0.010f + high), t => new Vector2(0.0158f * wide, 0.0066f) * (1.04f - 0.06f * t), o, Vector3.forward, true, 175);
            if (g.Fine) foreach (float q in new[] { 0.55f, 0.75f }) g.Loft(dark, Rise(1, y + 0.010f + high * q, y + 0.0112f + high * q), t => new Vector2(0.0160f * wide, 0.0068f), o, Vector3.forward, true, 120);
            g.Loft(gold, Rise(1, y + 0.0064f, y + 0.0085f), t => new Vector2(0.0185f, 0.0125f), Statue.Circle(g.N(22)), Vector3.forward, true, 185); g.Loft(gold, Rise(1, y - 0.0022f, y), t => new Vector2(0.0185f, 0.0125f), Statue.Circle(g.N(22)), Vector3.forward, true, 185);
            g.Loft(gold, Rise(4, y - 0.0165f, y - 0.0015f), t => new Vector2(0.0158f, 0.0112f) * (t < 0.1f || t > 0.9f ? 0.97f : 1), Statue.Circle(g.N(18)), Vector3.forward, false, 160);
        }
        /// <summary>The cap at the grip's end.</summary>
        private static void KtCap(Forge g, int gold, float y = KtFoot, float size = 1) => g.Loft(gold, Rise(6, y - 0.012f, y + 0.008f), t => new Vector2(0.0168f, 0.0122f) * size * (t < 0.1f ? 0.62f : t < 0.25f ? 0.90f : t > 0.95f ? 0.97f : 1), Statue.Circle(g.N(20)), Vector3.forward, false, 165);
        private static float KtWaist(float t) => 1 - 0.03f * Sn(t * 3.14159f);
        /// <summary>The grip: skin of a ray under flat silk that crosses itself, over and under in turn; charm: a small ornament on both sides of the cap, where no palm lies, or -1. how: 0 crossed silk, 1 a strap wound round, 2 crossed twice as close, 3 bare core with rings.</summary>
        private static void KtGrip(Forge g, int core, int cord, int how = 0, int charm = -1, float from = KtFoot, float to = KtTop - 0.012f, float thick = 1)
        {
            var h = KtHalf * thick; g.Loft(core, Rise(8, from, to), t => h * KtWaist(t), Statue.Circle(g.N(16)), Vector3.forward); if (!g.Fine) { g.Loft(cord, Rise(4, from, to), t => new Vector2(h.x * 1.10f, h.y * 1.12f), Statue.Circle8, Vector3.forward); return; }
            if (how == 0 || how == 2)
            {
                float wide = how == 2 ? 0.0036f : 0.0050f, half = (float)Math.Max(3, Math.Round((to - from) / (how == 2 ? 0.0130f : 0.0185f))); // they cross on the flat sides, a diamond of the core between two crossings
                foreach (float m in new[] { -1f, 1 }) KtWind(g, cord, (int)(half * 9), t => (m * t * half + 0.5f) * 3.14159f, t => Mathf.Lerp(from + 0.004f, to - 0.004f, t), t => (1.015f + 0.035f * m * Cs(t * half * 3.14159f)) * KtWaist(t) * thick, wide, 0.0012f);
                if (g.C < 1.5f) { int rows = (int)((to - from) / 0.0062f); for (int i = 0; i < rows; i++) for (int k = 0; k < 4; k++) { float y = Mathf.Lerp(from, to, (i + 0.5f) / rows), a = (k + 0.5f * (i & 1)) * 0.36f - 0.6f; foreach (float m in new[] { -1f, 1 }) g.Loft(core, new[] { V(m * Cs(a) * h.y * 0.92f, y, Sn(a) * h.x * 0.92f), V(m * Cs(a) * h.y * 1.045f, y, Sn(a) * h.x * 1.035f) }, t => Vector2.one * (t < 0.5f ? 0.0014f : 0.0006f), Statue.Edge4, Vector3.up, false, 170); } }
            }
            else if (how == 1) { float turns = (to - from) / 0.0105f; KtWind(g, cord, (int)(turns * 14), t => t * turns * Tau, t => Mathf.Lerp(from + 0.004f, to - 0.003f, t), t => KtWaist(t) * thick, 0.0043f, 0.0014f); } else for (int i = 0; i < 8; i++) { float y = Mathf.Lerp(from + 0.012f, to - 0.008f, i / 7f); g.Loft(cord, Rise(2, y - 0.0022f, y + 0.0022f), t => h * 1.07f, Statue.Circle(16), Vector3.forward, true, 175); }
            if (charm >= 0) foreach (float m in new[] { -1f, 1 }) g.Loft(charm, Curve(16, t => V(m * 0.0122f, KtFoot - 0.0095f + 0.0150f * t, 0.0016f * Sn(t * 6.3f))), t => new Vector2(0.0036f * Bead(t) * (0.75f + 0.35f * (float)Math.Abs(Math.Cos(t * 4.7))), 0.0024f * Bead(t)), Statue.Circle8, Vector3.forward, false, 170);
        }
        /// <summary>A strap wound round an oval grip, lying flat: hide, bandage, vine.</summary>
        private static void KtStrap(Forge g, int slot, float from, float to, float turns, float wide, float over = 1.08f, float thick = 0.0016f, float loose = 0) { bool held = Math.Min(from, to) < 0.045f; KtWind(g, slot, g.N((int)(turns * 14) + 4), t => t * turns * Tau, t => Mathf.Lerp(from, to, t), t => held ? 1 + (over - 1) * 0.35f + loose * 0.4f * Sn(t * 31) : over + loose * Sn(t * 31), wide, held ? Math.Min(thick, 0.0013f) : thick); }
        /// <summary>A band that lies on the grip and bends with it: its middle goes round by angle and up by height, lift is how far out it lies (1: on the grip).</summary>
        private static void KtWind(Forge g, int slot, int n, Func<float, float> angle, Func<float, float> height, Func<float, float> lift, float wide, float thick)
        {
            float mean = (KtHalf.x + KtHalf.y) / 2; var rings = new Vector3[n + 1][]; for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, t0 = Math.Max(0, t - 0.5f / n), t1 = Math.Min(1, t + 0.5f / n), du = (angle(t1) - angle(t0)) * mean, dv = height(t1) - height(t0), l = (float)Math.Sqrt(du * du + dv * dv), q = lift(t), end = Mathf.Clamp01(Math.Min(t, 1 - t) * n * 0.7f + 0.55f); du /= l; dv /= l;
                Vector3 P(float w, float up) { float a = angle(t) - dv * w * wide * end / mean, y = height(t) + du * w * wide * end; return V(Sn(a) * (KtHalf.y * q + up), y, Cs(a) * (KtHalf.x * q + up)); } rings[i] = new[] { P(-1, -0.0006f), P(-0.92f, thick * 0.62f), P(-0.35f, thick), P(0.35f, thick), P(0.92f, thick * 0.62f), P(1, -0.0006f) };
            }
            var one = new[] { slot }; KtSkin(g, rings, one, false, 50, k => k == 0 || k == 4 ? (byte)165 : (byte)140);
        }

        /// <summary>An outline from a radius that depends on the direction, 0 toward the edge.</summary>
        private static Vector2[] KtRound(int n, Func<float, float> r) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = i * Tau / n; o[i] = new Vector2(Sn(a), Cs(a)) * r(a); } return o; }
        /// <summary>A guard: a plate with a rim, between y and y + high; r: how far it reaches by direction (0 toward the edge); hole: how far its openwork is cut out, or null.</summary>
        private static void KtGuard(Forge g, int plate, int rim, Func<float, float> r, float y = KtTop, float high = 0.0062f, Func<float, float> hole = null, int n = 72, float raised = 0.0012f)
        {
            n = g.N(n); var rings = new Vector3[n + 1][]; for (int i = 0; i <= n; i++) { float a = i * Tau / n, q = r(a), w = Math.Min(0.0040f, q * 0.14f), c = hole == null ? 0.004f : Mathf.Clamp(hole(a), 0.004f, q - w * 1.6f); Vector3 P(float rad, float h) => V(Sn(a) * rad, y + h, Cs(a) * rad); rings[i] = new[] { P(c, 0.0008f), P(c, high - 0.0008f), P(q - w, high - 0.0008f), P(q - w, high + raised), P(q - w * 0.3f, high + raised), P(q, high * 0.5f + raised * 0.5f), P(q, high * 0.5f - raised * 0.5f), P(q - w * 0.3f, -raised), P(q - w, -raised), P(q - w, 0.0008f) }; }
            KtSkin(g, rings, new[] { plate, plate, rim, rim, rim, rim, rim, rim, plate, plate }, true, 30, k => k >= 3 && k <= 6 ? (byte)185 : (byte)150);
        }

        // ---- small things

        /// <summary>A ball with as many faces as its size deserves.</summary>
        private static void KtBall(Forge g, int slot, Vector3 at, float r, float high = 1) { int n = !g.Fine ? 5 : r < 0.003f ? 6 : r < 0.006f ? 9 : 14; g.S.Loft(slot, Curve(n * 2 / 3 + 1, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle(n), Vector3.right, One(g.Bone), false, 150); }
        private static void KtRing(Forge g, int slot, Vector3 at, Vector3 axis, float radius, float thick) { var t0 = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right); int n = !g.Fine ? 10 : radius < 0.006f ? 14 : 24; g.S.Loft(slot, Curve(n, t => at + t0 * V(Cs(t * Tau) * radius, 0, Sn(t * Tau) * radius)), t => Vector2.one * thick, Statue.Circle6, axis, One(g.Bone), false, 165); }

        /// <summary>A length of ribbon, silk or paper blown along a line, seen from both sides; way: across what it lies.</summary>
        private static void KtRibbon(Forge g, int slot, int n, Func<float, Vector3> line, Vector3 across, float wide, float torn = 0) => g.Sheet(slot, 2, n, (u, v) => line(v) + across * ((u - 0.5f) * wide * (1 - torn * v * (0.5f + 0.5f * Sn(v * 40 + u * 9)))) + V(0, 0, 0), (u, v) => 0.82f + 0.18f * Sn(v * 20));
        /// <summary>A silk tassel on its cord: knot, head and threads, hanging from at.</summary>
        private static void KtTassel(Forge g, int silk, int band, Vector3 at, Vector3 hang, float size) { hang = hang.normalized; g.Tube(silk, at, at + hang * size * 0.35f, 0.0011f, 0.0011f, 6); var o = at + hang * size * 0.35f; KtBall(g, band, o, size * 0.075f); g.Tube(silk, new[] { o, o + hang * size * 0.10f, o + hang * size * 0.18f }, t => size * (0.045f + 0.03f * t), 10); var x = Vector3.Cross(hang, Vector3.forward).normalized; var z = Vector3.Cross(x, hang); int n = g.Fine ? 14 : 5; for (int i = 0; i < n; i++) { float a = i * 2.4f, q = (float)Math.Sqrt((i + 0.5f) / n); var d = x * Cs(a) + z * Sn(a); g.Tube(silk, new[] { o + hang * size * 0.15f + d * size * 0.05f * q, o + hang * size * 0.40f + d * size * 0.085f * q, o + hang * size * g.Rnd(0.60f, 0.68f) + d * size * 0.10f * q }, t => size * 0.017f, 5); } }
        /// <summary>Lines let into both sides of something flat: runes, inlay, cracks. Points are (along y, toward z); x: how far out they lie at a place.</summary>
        private static void KtInlay(Forge g, int slot, float thick, Func<float, float, float> x, params Vector2[] at) { var l = new List<Vector3>(); foreach (float m in new[] { -1f, 1 }) { l.Clear(); foreach (var p in at) l.Add(V(m * x(p.x, p.y), p.x, p.y)); g.S.Loft(slot, l, t => new Vector2(thick, thick * 0.7f), Statue.Edge4, Vector3.right, One(g.Bone), true, 170); } }
        /// <summary>Metal that keeps its colour in the hand, where bare steel is polished to silver: black, burnt or lacquered blades.</summary>
        private static int KtTint(Forge g, int rgb, float light = 1, float glow = 0) => g.Mat(Stuff.Chitin, rgb, light, glow);
        private static Vector2[] KtPart(Vector2[] o, int from, int count) { var r = new Vector2[count]; Array.Copy(o, from, r, 0, count); return r; }
        private static Vector2 KtP(float x, float y) => new Vector2(x, y);

        // ---- stars: flat, y up

        /// <summary>
        /// A forged star: its outline is outer by direction, its flat part ends at inner, it has a hole; swirl turns what is farther out. Both sides alike. thick: half its height in the middle.
        /// </summary>
        private static void KtStar(Forge g, int flat, int bevel, Func<float, float> hole, Func<float, float> inner, Func<float, float> outer, float thick, int n, Func<float, float> swirl = null, int rim = -1, float y = 0, float soft = 24, float fall = 0.45f)
        {
            if (!g.Fine) n = g.C > 2.8f ? Math.Max(24, (int)Math.Round(n / 36f) * 12) : n / 2; var rings = new Vector3[n + 1][]; if (rim < 0) rim = flat; for (int i = 0; i <= n; i++)
            {
                float a = i * Tau / n, o = outer(a), h = Math.Max(0.0006f, hole(a)), p = Mathf.Clamp(inner(a), h + 0.0015f, o - 0.0004f), c = Math.Min(0.0022f, (p - h) * 0.3f); Vector3 P(float r, float up) { float b = a + (swirl == null ? 0 : swirl(r)); return V(Sn(b) * r, y + up, Cs(b) * r); } float H(float r) => thick * (1 - fall * r / 0.08f);
                rings[i] = new[] { P(o, 0), P(Mathf.Lerp(o, p, 0.5f), H(p) * 0.56f), P(p, H(p)), P(h + c, thick), P(h, thick * 0.55f), P(h, -thick * 0.55f), P(h + c, -thick), P(p, -H(p)), P(Mathf.Lerp(o, p, 0.5f), -H(p) * 0.56f) };
            }
            KtSkin(g, rings, new[] { bevel, bevel, flat, rim, rim, rim, flat, bevel, bevel }, true, soft, k => k < 2 || k > 6 ? (byte)185 : (byte)150);
        }
        /// <summary>The outline of a star of n points: from low between them to high at their tips; sharp above 1 makes them slim.</summary>
        private static Func<float, float> KtPoints(int n, float low, float high, float sharp = 1.6f, float turn = 0) => a => { float q = (a + turn) * n / Tau; q -= (float)Math.Floor(q); q = Math.Abs(q - 0.5f) * 2; return low + (high - low) * (float)Math.Pow(q, sharp); };
        /// <summary>One curved blade lying flat: along a line, edge on the side of its bend; wide and thick along the way.</summary>
        private static void KtSickle(Forge g, int flat, int edge, IList<Vector3> line, Func<float, float> wide, float thick, bool both = false) { int n = line.Count; var rings = new Vector3[n][]; for (int i = 0; i < n; i++) { float t = i / (n - 1f); var d = Statue.Unit(line[Math.Min(n - 1, i + 1)] - line[Math.Max(0, i - 1)], Vector3.forward); var up = Vector3.up; var x = Statue.Unit(Vector3.Cross(up, d), Vector3.right); up = Vector3.Cross(d, x); float w = Math.Max(0.0002f, wide(t)), h = thick * Mathf.Clamp01(w / 0.006f) * (1 - 0.3f * t); var o = line[i]; rings[i] = new[] { o + x * w, o + x * (w * 0.42f) + up * h, o - x * (w * 0.55f) + up * h, o - x * w + up * (both ? 0 : h * 0.45f), o - x * w - up * (both ? 0 : h * 0.45f), o - x * (w * 0.55f) - up * h, o + x * (w * 0.42f) - up * h }; } KtSkin(g, rings, new[] { edge, flat, both ? edge : flat, flat, both ? edge : flat, flat, edge }, true, 28, k => k == 0 || k == 6 ? (byte)190 : (byte)150); }
    }
}
