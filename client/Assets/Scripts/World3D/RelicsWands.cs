using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Wands and spells, each with a model of its own: the tools they share. RelicsWandsA, B, C...: the wands; RelicsWandsS, T...: the spells; RelicsWandsTiers: the two families that grow from tier to tier.
    // A wand: grip at 0, foot at -0.068, its head's heart about 0.21. A spell hangs from the hand by its upper edge: y 0 down to -0.20, the reader at -z, the hand closes about (-0.058, 0, 0).
    public static partial class Sculptor
    {
        /// <summary>A smooth way through all the given places.</summary>
        private static List<Vector3> WnWay(Forge g, int n, params Vector3[] p)
        {
            Vector3 At(int i) => i < 0 ? p[0] * 2 - p[1] : i >= p.Length ? p[p.Length - 1] * 2 - p[p.Length - 2] : p[i];
            return Curve(g.N(n), t => { float q = t * (p.Length - 1); int i = Math.Min(p.Length - 2, (int)q); float u = q - i; Vector3 a = At(i - 1), b = At(i), c = At(i + 1), d = At(i + 2); return (b * 2 + (c - a) * u + (a * 2 - b * 5 + c * 4 - d) * (u * u) + (b * 3 - a - c * 3 + d) * (u * u * u)) * 0.5f; });
        }
        private static List<Vector3> WnHelix(Forge g, float y0, float y1, Func<float, float> r, float turns, float phase = 0, int per = 14) => Curve(g.N((int)(per * Math.Abs(turns)) + 3), t => { float a = phase + t * turns * Tau; return V(Cs(a) * r(t), Mathf.Lerp(y0, y1, t), Sn(a) * r(t)); });
        /// <summary>Turned on a lathe: pairs of a height along axis and a radius. soft: rounded between them.</summary>
        private static void WnLathe(Forge g, int slot, Vector3 at, Vector3 axis, float[] hr, int sides = 18, bool sharp = false, bool soft = false, Func<float, float> round = null, float twist = 0)
        {
            int n = hr.Length / 2, k = soft && g.Fine ? 3 : 1, m = (n - 1) * k + 1; var line = new Vector3[m]; var rad = new float[m]; float H(int i) => hr[2 * Mathf.Clamp(i, 0, n - 1)]; float R(int i) => hr[2 * Mathf.Clamp(i, 0, n - 1) + 1]; float Mix(float a, float b, float c, float d, float u) => 0.5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u);
            for (int i = 0; i < m; i++) { int j = Math.Min(n - 1, i / k); float u = i % k / (float)k; line[i] = at + axis * (k == 1 ? H(j) : Mix(H(j - 1), H(j), H(j + 1), H(j + 2), u)); rad[i] = Math.Max(0.0002f, k == 1 ? R(j) : Mix(R(j - 1), R(j), R(j + 1), R(j + 2), u)); if (i > 0 && (line[i] - line[i - 1]).sqrMagnitude < 1e-10f) line[i] += axis * 0.00002f; }
            // its own surface, not a Loft: a profile may turn back into itself (cups, crowns, recesses), and where it breaks sharply the metal has an edge
            int s = g.Fine ? sides : Math.Max(5, sides / 2); var x = Statue.Unit(V(1, 0, 0) - axis * axis.x, Vector3.forward); if (Math.Abs(axis.x) > 0.9f) x = Statue.Unit(V(0, 0, 1) - axis * axis.z, Vector3.up); var y = Vector3.Cross(axis, x); var ring = new Vector3[m * s]; for (int i = 0; i < m; i++) for (int q = 0; q < s; q++) { float a = q * Tau / s, w = a + twist * i / Math.Max(1, m - 1), e = rad[i] * (round == null ? 1 : round(a)); ring[i * s + q] = line[i] + x * (Cs(w) * e) + y * (Sn(w) * e); }
            byte bone = (byte)g.Bone; int Put(Vector3 p, Vector3 o) { g.S.Corners.Add(new Corner { At = p, Normal = o, Slot = (byte)slot, Open = 255, Edge = 160, Shade = 255, B0 = bone, B1 = bone, W0 = 255 }); return g.S.Corners.Count - 1; } Vector2 Way(int i) { var d = new Vector2(Vector3.Dot(line[i + 1] - line[i], axis), rad[i + 1] - rad[i]); float l = d.magnitude; return l > 1e-9f ? d / l : new Vector2(1, 0); }
            for (int i = 0; i + 1 < m; i++)
            {
                var d = Way(i); Vector2 Meet(int j) { if (j < 0 || j + 1 >= m) return d; var o = Way(j); return o.x * d.x + o.y * d.y > 0.60f ? (o + d) * 0.5f : d; } Vector2 d0 = Meet(i - 1), d1 = Meet(i + 1); Vector3 Out(int j, int q, Vector2 way) { var round_ = ring[j * s + (q + 1) % s] - ring[j * s + (q + s - 1) % s]; var radial = Statue.Unit(ring[j * s + q] - line[j], x); if (rad[j] < 0.0003f) round_ = Vector3.Cross(axis, radial); return Statue.Unit(Vector3.Cross(round_, axis * way.x + radial * way.y), axis); }
                if (sharp) for (int q = 0; q < s; q++) { int r = (q + 1) % s; Vector3 a = ring[i * s + q], b = ring[i * s + r], c = ring[(i + 1) * s + r], e = ring[(i + 1) * s + q]; var o = Vector3.Cross(b - e, a - c); if (o.sqrMagnitude < 1e-22f) continue; o = Statue.Unit(o, axis); int f = Put(a, o); Put(b, o); Put(c, o); Put(e, o); g.S.Index.AddRange(new[] { f, f + 2, f + 1, f, f + 3, f + 2 }); }
                else { int f = g.S.Corners.Count; for (int q = 0; q < s; q++) Put(ring[i * s + q], Out(i, q, d0)); for (int q = 0; q < s; q++) Put(ring[(i + 1) * s + q], Out(i + 1, q, d1)); for (int q = 0; q < s; q++) { int r = (q + 1) % s; if (rad[i] > 0.00045f) g.S.Index.AddRange(new[] { f + q, f + s + r, f + r }); if (rad[i + 1] > 0.00045f) g.S.Index.AddRange(new[] { f + q, f + s + q, f + s + r }); } }
            }
            float up = Vector3.Dot(line[m - 1] - line[0], axis) < 0 ? -1 : 1; for (int side = 0; side < 2; side++) { int i = side == 0 ? 0 : m - 1; if (rad[i] < 0.0006f) continue; var o = axis * (side == 0 ? -up : up); int f = g.S.Corners.Count; for (int q = 0; q < s; q++) Put(ring[i * s + q], o); bool turn = (side == 0) == (up > 0); for (int q = 1; q + 1 < s; q++) g.S.Index.AddRange(turn ? new[] { f, f + q, f + q + 1 } : new[] { f, f + q + 1, f + q }); }
        }
        /// <summary>A flat piece of any outline that its middle can see all of: stars, hearts, leaves. bevel: how far in the face begins; peak: how much the middle stands above the face.</summary>
        private static void WnSlab(Forge g, int slot, Vector3 at, Vector3 normal, Vector3 up, Vector2[] outline, float size, float thick, float bevel = 0.86f, float peak = 0, bool sharp = true)
        {
            normal = normal.normalized; var x = Vector3.Cross(up, normal).normalized; float d = thick * 0.5f; var h = new[] { -d - peak, -d, -d * 0.45f, d * 0.45f, d, d + peak }; if (peak <= 0) { h[0] -= 0.00004f; h[5] += 0.00004f; } var w = new[] { 0.001f, bevel, 1, 1, bevel, 0.001f }; var line = new Vector3[6]; for (int i = 0; i < 6; i++) line[i] = at + normal * h[i]; g.Loft(slot, line, t => Vector2.one * (size * w[Mathf.Clamp((int)Math.Round(t * 5), 0, 5)]), outline, x, sharp, 170);
        }
        /// <summary>A small flat stone or star, a point in its middle: for many of them.</summary>
        private static void WnChip(Forge g, int slot, Vector3 at, Vector3 normal, Vector3 up, Vector2[] outline, float size, float high) { normal = normal.normalized; g.Loft(slot, new[] { at, at + normal * (high * 0.35f), at + normal * high }, t => Vector2.one * size * (t < 0.7f ? 1 : 0.02f), outline, Vector3.Cross(up, normal).normalized, true, 165); }
        /// <summary>A thin ring for small things.</summary>
        private static void WnHoop(Forge g, int slot, Vector3 at, Vector3 axis, float radius, float thick, float flat = 1) { var t0 = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right); g.Loft(slot, Curve(g.N(20), t => at + t0 * V(Cs(t * Tau) * radius, 0, Sn(t * Tau) * radius)), t => new Vector2(thick * flat, thick), Statue.Edge4, axis, false, 165); }
        private static Vector2[] WnStar(int points, float inner, float turn = 0) { var o = new Vector2[points * 2]; for (int i = 0; i < o.Length; i++) { float a = Tau / 4 + turn + i * Tau / o.Length; o[i] = V2(a) * ((i & 1) == 0 ? 1 : inner); } return o; }
        private static Vector2 V2(float a) => new Vector2(Cs(a), Sn(a));
        private static Vector2[] WnHeart(int n) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = i * Tau / n + Tau / 4; float s = Cs(a); o[i] = new Vector2(16 * s * s * s, 13 * Sn(a) - 5 * Cs(2 * (a - Tau / 4) + 3.1416f) * -1 - 2 * Cs(3 * (Tau / 4 - a)) - Cs(4 * (Tau / 4 - a))) / 17f; } return o; }
        private static Vector2[] WnShape(params float[] xy) { var o = new Vector2[xy.Length / 2]; for (int i = 0; i < o.Length; i++) o[i] = new Vector2(xy[2 * i], xy[2 * i + 1]); return o; }
        /// <summary>The right half of an outline from its top to its bottom, the left one is its mirror.</summary>
        private static Vector2[] WnTwin(params float[] xy) { var o = new List<Vector2>(); for (int i = xy.Length / 2 - 1; i >= 0; i--) o.Add(new Vector2(xy[2 * i], xy[2 * i + 1])); for (int i = 0; i < xy.Length / 2; i++) if (Math.Abs(xy[2 * i]) > 1e-4f) o.Add(new Vector2(-xy[2 * i], xy[2 * i + 1])); return o.ToArray(); }

        /// <summary>A shaft that is not plain: r along its way, flutes round it, a twist, a way it sways.</summary>
        private static void WnRod(Forge g, int slot, float y0, float y1, Func<float, float> r, int flutes = 0, float deep = 0.12f, float twist = 0, Func<float, Vector3> sway = null, int n = 24, int sides = 14) => g.Loft(slot, Rise(g.N(n), y0, y1, sway), t => Vector2.one * r(t), flutes > 0 && g.Fine ? Ring(Math.Max(sides, flutes * 4), a => 1 + deep * Cs(a * flutes)) : Statue.Circle(g.Fine ? sides : 6), Vector3.right, false, 145, twist);
        /// <summary>Rings with a bead between two fillets.</summary>
        private static void WnBands(Forge g, int slot, float r, params float[] ys) { foreach (float y in ys) WnLathe(g, slot, V(0, y, 0), Vector3.up, new[] { -0.0052f, r * 0.94f, -0.0048f, r + 0.0010f, -0.0032f, r + 0.0010f, -0.0026f, r + 0.0006f, 0, r + 0.0030f, 0.0026f, r + 0.0006f, 0.0032f, r + 0.0010f, 0.0048f, r + 0.0010f, 0.0052f, r * 0.94f }, 20); }
        /// <summary>A grip as thick as the hole in a fist (0.0125), from near and from far; nothing else may stick out between -0.045 and 0.045.</summary>
        private static void WnGrip(Forge g, int core, int cord, float from, float to, float r, float flat = 1) { g.Handle(core, cord, from, to, r, flat); if (!g.Fine) g.Tube(cord, V(0, from, 0), V(0, to, 0), 0.0118f, 0.0118f, 8); }
        /// <summary>The place a fist closes about, between two rings.</summary>
        private static void WnHold(Forge g, int core, int cord, int metal, float r = 0.0086f, float half = 0.036f) { WnGrip(g, core, cord, -half, half, r); if (metal >= 0) WnBands(g, metal, r, -half - 0.003f, half + 0.003f); }
        /// <summary>A strip wound flat round the shaft, each turn half over the last: linen, hide, ribbon.</summary>
        private static void WnBind(Forge g, int slot, Vector3 a, Vector3 b, float r, float turns, float wide, float thick = 0.0010f) { int o = g.Bone; g.S.Sheet(slot, g.Fine ? 3 : 1, g.N((int)(turns * 13)), (u, v) => { float q = v * turns * Tau, e = r + thick * (0.25f + 1.0f * u) + 0.0004f * Sn(q * 2.3f + u * 3); return V(a.x + Cs(q) * e, Mathf.Lerp(a.y, b.y, v) + (u - 0.5f) * wide * (1 + 0.12f * Sn(q * 1.7f)), a.z + Sn(q) * e); }, (u, v) => (o, o, 0), (u, v) => 0.62f + 0.38f * u); }
        /// <summary>A chain of cones that melt into each other: fingers, claws, roots of clay.</summary>
        private static void WnLimb(Part p, float r0, float r1, float k, params Vector3[] at) { for (int i = 0; i + 1 < at.Length; i++) { float a = Mathf.Lerp(r0, r1, i / (at.Length - 1f)), b = Mathf.Lerp(r0, r1, (i + 1) / (at.Length - 1f)); p.Lumps.Add(Cone(at[i], at[i + 1], a, b, 0, k)); } }
        private static void WnDots(Forge g, int slot, IList<Vector3> at, float r) { foreach (var p in at) if (g.Fine) g.Loft(slot, new[] { p - V(0, r, 0), p, p + V(0, r, 0) }, t => Vector2.one * r * (t > 0.1f && t < 0.9f ? 1 : 0.02f), Statue.Circle6, Vector3.right, true, 170); }
        /// <summary>A ball for small things.</summary>
        private static void WnBead(Forge g, int slot, Vector3 at, float r, float high = 1) => g.Loft(slot, Curve(g.Fine ? 6 : 3, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), g.Fine ? Statue.Circle10 : Statue.Circle6, Vector3.right);
        /// <summary>A thorn with few faces, for where there are many.</summary>
        private static void WnThorn(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, int sides = 5) => g.Loft(slot, Curve(g.Fine ? 4 : 2, t => at + way * (len * t) + bend * (len * t * t)), t => Vector2.one * r * (1.02f - t), Statue.Circle(sides), Math.Abs(way.x) > 0.8f ? Vector3.forward : Vector3.right);
        /// <summary>A snake along a way, its head at the end: scales above, two eyes, a tongue.</summary>
        private static void WnSnake(Forge g, int skin, int eye, int tongue, IList<Vector3> way, float r, Vector3 up)
        {
            float Body(float t) => r * (t < 0.30f ? 0.25f + 2.5f * t : 1 - 0.18f * Math.Max(0, (t - 0.6f) / 0.3f) * (t < 0.92f ? 1 : 0)); g.Tube(skin, way, Body, 10); var tip = way[way.Count - 1]; var d = (tip - way[way.Count - 2]).normalized; var side = Vector3.Cross(up, d).normalized; up = Vector3.Cross(d, side).normalized;
            g.Loft(skin, Curve(g.N(10), t => tip + d * (r * (-0.6f + 5.2f * t)) + up * (r * 0.35f * Sn(t * 3))), t => new Vector2(r * (0.95f + 0.75f * Sn(Math.Min(1, t * 1.9f) * 2.2f)) * (t > 0.7f ? 1.35f - t * 1.05f : 1) * (t > 0.99f ? 0.25f : 1), r * (0.85f + 0.10f * Sn(t * 3)) * (t > 0.6f ? 1.5f - 0.95f * t : 1) * (t > 0.99f ? 0.25f : 1)), Statue.Circle(g.Fine ? 12 : 6), side); if (!g.Fine) return;
            foreach (float m in new[] { -1f, 1 }) { g.Ball(eye, tip + d * (r * 2.1f) + side * (m * r * 1.10f) + up * (r * 0.85f), r * 0.40f); g.Tube(tongue, WnWay(g, 6, tip + d * (r * 4.2f), tip + d * (r * 6.0f), tip + d * (r * 7.6f) + side * (m * r * 0.9f)), t => r * 0.16f * (1.1f - 0.7f * t), 5); }
        }
        /// <summary>A bat's wing: fingers from a wrist, skin between them that sags. way: where its longest finger goes; m: which side.</summary>
        private static void WnBat(Forge g, int skin, int bone, Vector3 at, float m, float size, float back = 0.12f)
        {
            Vector3 P(float x, float y) => at + V(m * x, y, back * x) * size; var wrist = P(0.34f, 0.42f); g.Tube(bone, WnWay(g, 8, at, P(0.20f, 0.20f), wrist), t => size * 0.036f * (1.1f - 0.35f * t), 7); g.Horn(bone, wrist, V(m * 0.1f, 1, 0).normalized, V(m * 0.4f, 0, 0), size * 0.17f, size * 0.024f, 0, 6);
            var tips = new[] { P(1.02f, 0.62f), P(1.00f, 0.06f), P(0.72f, -0.34f), P(0.36f, -0.46f), P(0.02f, -0.34f) }; Vector3 F(int i, float t) => i == 4 ? Vector3.Lerp(Vector3.Lerp(at, wrist, 0.3f * (1 - t)), tips[4], t) : Vector3.Lerp(wrist, tips[i], t) + V(m * 0.05f, 0.10f - 0.02f * i, 0) * (size * Sn(t * 3.14f) * 0.8f);
            for (int i = 0; i < 4; i++) { int k = i; g.Tube(bone, Curve(g.N(8), t => F(k, t)), t => size * 0.022f * (1.12f - 0.95f * t), 6); g.Sheet(skin, 6, 8, (u, v) => Vector3.Lerp(F(k, v * (1 - 0.20f * Sn(u * 3.14f))), F(k + 1, v * (1 - 0.20f * Sn(u * 3.14f))), u) + V(0, 0, size * 0.05f * Sn(u * 3.14f) * v), (u, v) => 0.62f + 0.38f * Math.Abs(u - 0.5f) * 2); }
        }
        /// <summary>What was made since from and would come out behind the page is pressed flat against it.</summary>
        private static void WnPress(Forge g, int from, Func<float, float, Vector3> on, float w, float y0, float y1) { for (int i = from; i < g.S.Corners.Count; i++) { var c = g.S.Corners[i]; if (Math.Abs(c.At.x) >= w * 0.985f || c.At.y > y0 || c.At.y < y1) continue; float z = on(c.At.x, c.At.y).z; if (c.At.z > z && c.At.z < z + 0.05f) { c.At.z = z; g.S.Corners[i] = c; } } }
        /// <summary>Everything made so far of rings hangs: what lies h below the hand belongs to the lower rod, so that a sheet unrolls.</summary>
        private static void WnHang(Forge g, float h, int from = 0) { for (int i = from; i < g.S.Corners.Count; i++) { var c = g.S.Corners[i]; float t = Mathf.Clamp01(-c.At.y / h); c.B0 = 0; c.B1 = 1; c.B2 = c.B3 = c.W2 = c.W3 = 0; c.W1 = (byte)(t * 255); c.W0 = (byte)(255 - c.W1); g.S.Corners[i] = c; } }
        /// <summary>How a sheet hangs from its roll: u from -1 to 1 across, v from 0 to 1 down; it bellies and ripples a little.</summary>
        private static Func<float, float, Vector3> WnDrape(float w, float h, float p = 0, float z = -0.0145f, float ripple = 1) => (u, v) => V(u * w * (1 - 0.02f * Sn(v * 9 + u + p)) + 0.0012f * Sn(v * 31 + p) * u, -v * h, z * (1 - 1.6f * v * (1 - v)) + 0.0032f * ripple * Sn(u * 4 + v * 5 + p));
        /// <summary>The same as a place on the page: x and y from the middle of its upper edge, a little in front of it.</summary>
        private static Func<float, float, Vector3> WnOn(Func<float, float, Vector3> at, float w, float h, float lift = 0.0009f) => (x, y) => at(x / w, -y / h) + V(0, 0, -lift);
        private static void WnPage(Forge g, int slot, Func<float, float, Vector3> at, int nu = 18, int nv = 30, Func<float, float, float> shade = null) { int b = g.Bone; g.S.Sheet(slot, g.N(nu), g.N(nv), (u, v) => at(1 - 2 * u, v), (u, v) => (b, b, 0), (u, v) => shade == null ? 0.86f + 0.12f * Sn(v * 21 + u * 5) - 1.4f * Math.Max(0, Math.Abs(u - 0.5f) * 2 - 0.88f) : shade(1 - 2 * u, v)); }
        /// <summary>What is still rolled up.</summary>
        private static void WnRoll(Forge g, int slot, float w, float y, float r) => g.Loft(slot, Curve(g.N(8), t => V(Mathf.Lerp(-w, w, t), y, 0)), t => Vector2.one * r, Ring(g.Fine ? 20 : 8, a => 1 - 0.10f * a / Tau), Vector3.up, false, 140);
        private static float WnRag(float x, float p) => 0.5f * Sn(x * 5.1f + p) + 0.3f * Sn(x * 11.7f + p * 2.3f) + 0.2f * Sn(x * 27 + p * 3.1f);
        /// <summary>A hill of height 1 at (x, y), rx and ry wide.</summary>
        private static float WnHill(float u, float v, float x, float y, float rx, float ry) { float a = (u - x) / rx, b = (v - y) / ry; return (float)Math.Exp(-a * a - b * b); }
        /// <summary>A line of ink on something: xy are places on it, on tells where they lie in the world (a little above the surface).</summary>
        private static void WnInk(Forge g, int slot, Func<float, float, Vector3> on, float wide, params float[] xy) => WnInk(g, slot, on, wide, 0.009f, xy);
        private static void WnInk(Forge g, int slot, Func<float, float, Vector3> on, float wide, float step, float[] xy)
        {
            for (int i = 0; i + 3 < xy.Length; i += 2) { float x0 = xy[i], y0 = xy[i + 1], x1 = xy[i + 2], y1 = xy[i + 3], l = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)); if (l < 1e-6f) continue; float dx = (x1 - x0) / l, dy = (y1 - y0) / l, e = wide * 0.35f; x0 -= dx * e; y0 -= dy * e; x1 += dx * e; y1 += dy * e; int b = g.Bone; g.S.Sheet(slot, 1, Math.Max(1, (int)(l / (step * g.C))), (u, v) => on(Mathf.Lerp(x0, x1, v) - dy * (u - 0.5f) * wide, Mathf.Lerp(y0, y1, v) + dx * (u - 0.5f) * wide), (u, v) => (b, b, 0)); }
        }
        private static void WnCircle(Forge g, int slot, Func<float, float, Vector3> on, float wide, float x, float y, float r, float from = 0, float to = Tau) { int n = Math.Max(6, g.N((int)(9 + 420 * r))); var p = new float[2 * n + 2]; for (int i = 0; i <= n; i++) { float a = Mathf.Lerp(from, to, i / (float)n); p[2 * i] = x + Cs(a) * r; p[2 * i + 1] = y + Sn(a) * r; } WnInk(g, slot, on, wide, p); }
        /// <summary>A sign of no tongue anybody knows.</summary>
        private static void WnRune(Forge g, int slot, Func<float, float, Vector3> on, float x, float y, float size, float turn = 0, float bold = 0.16f)
        {
            float c = Cs(turn), s = Sn(turn); Vector2 P(int i) { var q = new Vector2(i % 3 - 1, i / 3 - 1) * 0.42f; q.x *= 0.8f; return new Vector2(x + (q.x * c - q.y * s) * size, y + (q.x * s + q.y * c) * size); } int at = (int)g.Rnd(0, 8.99f), n = 2 + (int)g.Rnd(0, 2.6f); for (int i = 0; i < n; i++) { int to = (at + 1 + (int)g.Rnd(0, 7.99f)) % 9; if (to == 4 && i == n - 1) to = 1; var a = P(at); var b = P(to); WnInk(g, slot, on, size * bold, a.x, a.y, b.x, b.y); at = to; }
        }
        private static void WnRow(Forge g, int slot, Func<float, float, Vector3> on, float x0, float x1, float y, float size, float gaps = 0.14f) { if (g.Fine) for (float x = x0 + size * 0.5f; x < x1; x += size * 1.08f) if (g.Rnd(0, 1) > gaps) WnRune(g, slot, on, x, y, size); }
    }
}
