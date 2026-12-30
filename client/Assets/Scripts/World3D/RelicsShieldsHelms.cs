using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Helms: made once, on a skull that looks along +z with its middle at 0 (the eyes at -0.03, the chin at -0.095). ShHelm sets them on somebody's head or, turned round and larger, in the hand.
    public static partial class Sculptor
    {
        /// <summary>Somebody wears it now: what lies in its dark is their own face.</summary>
        private static bool ShOn(Forge g) => g.Bone == Motion.Head;
        private static void ShHelm(Forge g, Action make, float size = 1.32f)
        {
            bool worn = g.Bone == Motion.Chest; var c = g.S.Corners; var parts = g.S.Parts; if (worn) { g.Bone = Motion.Head; g.C = 1.80f; } else { g.Bone = 0; if (!g.Fine) g.C = 2.9f; } make(); if (worn) { var o = V(0, 0.940f, -0.006f); for (int i = 0; i < c.Count; i++) { var q = c[i]; q.At += o; c[i] = q; } foreach (var p in parts) for (int i = 0; i < p.Lumps.Count; i++) { var l = p.Lumps[i]; l.A += o; l.B += o; p.Lumps[i] = l; } return; }
            Vector3 lo = Vector3.one * 9, hi = -lo; foreach (var q in c) { lo = Vector3.Min(lo, q.At); hi = Vector3.Max(hi, q.At); } float k = Math.Min(size, 0.34f / Math.Max(hi.y - lo.y, (hi.x - lo.x) * 0.9f)); var mid = V((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, 0); Vector3 T(Vector3 v) { v = (v - mid) * k; return V(-v.x, v.y, -v.z); } Vector3 D(Vector3 v) => V(-v.x, v.y, -v.z);
            for (int i = 0; i < c.Count; i++) { var q = c[i]; q.At = T(q.At); q.Normal = D(q.Normal); c[i] = q; } foreach (var p in parts) { p.Cell *= k; p.Rough *= k; p.RoughSize /= k; for (int i = 0; i < p.Lumps.Count; i++) { var l = p.Lumps[i]; l.A = T(l.A); if (l.Kind == Lump.Kinds.Cone) { l.B = T(l.B); l.Ra *= k; l.Rb *= k; l.X = D(l.X); } else { l.Size *= k; l.Ra *= k; l.Rb *= k; l.X = D(l.X); l.Y = D(l.Y); l.Z = D(l.Z); } l.K *= k; l.Round *= k; l.Deep *= k; p.Lumps[i] = l; } }
        }

        /// <summary>The surface of a helm. x goes round it: 0 in front, to the right as one sees it from there, ShPot.Half at the back of the head; y as in the skull's space.</summary>
        internal sealed class ShPot : ShSurf
        {
            public const float A = 0.078f, Half = 3.14159f * A; public float Rx = 0.0705f, Rz = 0.0850f, H = 0.080f, Y0 = -0.002f, Round = 2, Keel, KeelWide = 0.10f, Jaw = 0.90f, Flare = 0, Snout = 0; public Func<float, float, float> Bump;
            public ShPot(Forge f) { g = f; out_ = q => V(q.x, Math.Max(-0.01f, q.y - Y0), q.z); }
            private float R(float y) => y >= Y0 ? ShPow(1 - ShPow(Math.Min(1, (y - Y0) / H), Round), 1 / Round) : Jaw + (1 - Jaw) * ShPow(1 - Math.Min(1, (Y0 - y) / 0.095f), 1.5) + Flare * ShPow(Math.Min(1.4f, (Y0 - y) / 0.095f), 2.5);
            private Vector3 Raw(float x, float y) { float a = x / A, r = R(y), f = Cs(a), d = (float)Math.IEEERemainder(a, Tau), e = (float)Math.IEEERemainder(a - 3.14159f, Tau), low = Mathf.Clamp01((Y0 - y) / 0.095f), k = Keel * (ShBell(d, KeelWide) + 0.7f * ShBell(e, KeelWide)) * Math.Min(1, r * 1.6f) + (Bump == null ? 0 : Bump(x, y)), s = Snout * (float)Math.Exp(-d * d * 2.2f) * Sn(low * 2.5f); return V(-Sn(a) * (Rx * r + k), y, f * (Rz * r + k) + s); }
            public override Vector3 N(float x, float y) { const float e = 0.0012f; if (y > Y0 + H * 0.985f) return Vector3.up; float y1 = Math.Min(Y0 + H * 0.999f, y + e), y0 = y - e; var n = Vector3.Cross(Raw(x + e, y) - Raw(x - e, y), Raw(x, y1) - Raw(x, y0)); var o = out_(Raw(x, y)); if (n.sqrMagnitude < 1e-16f) return Statue.Unit(o, Vector3.up); n = ShUnit(n); return Vector3.Dot(n, o) < 0 ? -n : n; }
            public override Vector3 P(float x, float y, float lift = 0) { y = Math.Min(y, Y0 + H); var p = Raw(x, y); return lift == 0 ? p : p + N(x, y) * lift; }
            public float S(float y) => y >= Y0 ? (float)Math.Acos(Math.Min(1, ShPow((y - Y0) / H, Round / 2))) / 1.5708f : 1 + (Y0 - y) / H; public float Y(float s) => s < 1 ? Y0 + H * ShPow(Cs(s * 1.5708f), 2 / Round) : Y0 - (s - 1) * H;
            /// <summary>A piece of the shell between two places round it, from top(x) down to bottom(x).</summary>
            public void Shell(int slot, float x0, float x1, Func<float, float> top, Func<float, float> bottom, float lift = 0, bool inner = false, int nu = 0, int nv = 0, Func<float, float, float> more = null, Func<float, float, float> shade = null)
            {
                bool ring = x1 - x0 > 2 * Half - 0.001f; if (nu == 0) nu = Math.Max(3, (int)((x1 - x0) / (2 * Half) * 60)); if (nv == 0) nv = Math.Max(3, (int)((S(bottom((x0 + x1) / 2)) - S(top((x0 + x1) / 2))) * 13)); if (inner) { nu = nu / 2 + 1; nv = nv / 2 + 1; }
                ShSkin(g, slot, g.N(nu), g.N(nv), (u, v) => { float x = Mathf.Lerp(x0, x1, u), y = Y(Mathf.Lerp(S(top(x)), S(bottom(x)), v)); return P(x, y, lift + (more == null ? 0 : more(x, y))); }, q => inner ? -out_(q) : out_(q), ring, shade);
            }
            public void Shell(int slot, float x0, float x1, float top, float bottom, float lift = 0, bool inner = false) => Shell(slot, x0, x1, x => top, x => bottom, lift, inner);
            /// <summary>All of its cap down to a line, with its lining.</summary>
            public void Cap(int slot, int lining, float brow, Func<float, float, float> more = null, Func<float, float> low = null) { var b = low ?? (x => brow); Shell(slot, -Half, Half, x => Y0 + H, b, 0, false, 0, 0, more); if (lining >= 0) Shell(lining, -Half, Half, x => Y0 + H, b, -0.0045f, true); }
            /// <summary>From one temple round the nape to the other. face: how much stays open to each side.</summary>
            public void Nape(int slot, int lining, float face, float brow, Func<float, float> low, float lift = 0) { Shell(slot, face, 2 * Half - face, x => brow, low, lift); if (lining >= 0) Shell(lining, face, 2 * Half - face, x => brow, low, lift - 0.0045f, true); }
            public void Hoop(int slot, float y, float wide, float high, float lift = 0, Vector2[] shape = null) { var p = new Vector2[36]; for (int i = 0; i < 36; i++) p[i] = P2(-Half + 2 * Half * i / 36, y); Line(slot, p, wide, high, lift, false, shape, null, false, 36); Line(slot, new[] { p[35], P2(Half, y) }, wide, high, lift, false, shape, null, false, 2); }
            /// <summary>The line over the crown from the brow (0) to the nape (1).</summary>
            public (Vector3 at, Vector3 out_) Ridge(float t, float from = 1, float to = 1.2f) { float s = Mathf.Lerp(-from, to, t); float y = Y(Math.Abs(s)); var p = P(s < 0 ? 0 : Half, y); var n = Statue.Unit(p - V(0, Y0 - 0.01f, 0), Vector3.up); return (p, n); }
            public void Both(Action<float> one) { one(-1); one(1); }
        }

        /// <summary>A brush of hair on a holder over the crown. across: from ear to ear.</summary>
        private static void ShMane(ShPot h, int hair, int hair2, int holder, float t0, float t1, Func<float, float> len, int n, float wide = 0.0080f, float back = 0.12f, bool across = false, float lift = 0.004f)
        {
            var g = h.g; (Vector3, Vector3) At(float t) { if (!across) return h.Ridge(Mathf.Lerp(t0, t1, t)); float a = Mathf.Lerp(-1.25f, 1.25f, t); var p = h.P((a < 0 ? -1 : 1) * ShPot.Half / 2, h.Y(Math.Abs(a) / 1.5708f * 1.05f)); return (p, Statue.Unit(p - V(0, h.Y0 - 0.01f, 0), Vector3.up)); }
            g.Loft(holder, Curve(g.N(16), t => { var q = At(t); return q.Item1 + q.Item2 * lift * 0.7f; }), t => new Vector2(wide * 1.10f, lift + 0.0028f), ShBar.Length > 0 ? Statue.Circle8 : null, across ? Vector3.forward : Vector3.right); if (g.C > 1.5f) n /= 2; int rows = g.C > 1.5f ? 2 : 3;
            for (int r = 0; r < rows; r++) for (int i = 0; i < n; i++) { float t = (i + 0.5f + 0.3f * (r - 1)) / n; var (p, o) = At(Mathf.Clamp01(t)); var side = across ? Vector3.forward : Vector3.right; float x = (r - (rows - 1) / 2f) / Math.Max(1, rows - 1) * 2, l = len(t) * (1 + 0.10f * Sn(i * 5.3f + r * 2)); var d = (o + side * (x * 0.16f) + V(0, 0, -back)).normalized; var way = Vector3.Cross(side, o).normalized; var a = p + o * lift + side * (x * wide * 0.62f); g.Loft((i + r) % 3 == 0 ? hair2 : hair, new[] { a, a + d * (l * 0.55f), a + d * l + V(0, -l * 0.05f, -l * back * 0.6f) }, q => new Vector2(wide * 0.42f * (1.05f - 0.45f * q), 0.150f / n * (1.15f - 0.50f * q) + 0.0010f), Statue.Edge4, side, false, 140); }
        }
        /// <summary>What was made round 0 looking along +z since these counts is set at a place, looking along look, up as near to up as it can.</summary>
        private static void ShSetAt(Forge g, int corners, int parts, Vector3 at, Vector3 look, Vector3 up)
        {
            look = ShUnit(look); var x = Statue.Unit(Vector3.Cross(up, look), Vector3.right); var y = Vector3.Cross(look, x); Vector3 D(Vector3 v) => x * v.x + y * v.y + look * v.z; var c = g.S.Corners; for (int i = corners; i < c.Count; i++) { var q = c[i]; q.At = at + D(q.At); q.Normal = D(q.Normal); c[i] = q; }
            for (int k = parts; k < g.S.Parts.Count; k++) { var p = g.S.Parts[k]; for (int i = 0; i < p.Lumps.Count; i++) { var l = p.Lumps[i]; l.A = at + D(l.A); l.B = at + D(l.B); l.X = D(l.X); l.Y = D(l.Y); l.Z = D(l.Z); p.Lumps[i] = l; } }
        }
        /// <summary>A tuft of fur or straw: a horn for little money.</summary>
        private static void ShTuft(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r) => g.Loft(slot, new[] { at, at + way * (len * 0.4f) + bend * (len * 0.16f), at + way * (len * 0.75f) + bend * (len * 0.56f), at + way * len + bend * len }, t => Vector2.one * r * (1.03f - t), Statue.Edge4, Math.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right);
        private static void ShTwo(Action<float> one) { one(-1); one(1); }
        /// <summary>A disc over the ear where cheek piece and crest strap are hung, with rings and a knob.</summary>
        private static void ShEar(ShPot h, int plate, int knob, float x, float y, float r, float high = 0.006f, int sides = 20) { h.Both(m => { h.Relief(plate, ShShift(ShRound(h.g.Fine ? sides : 8, r), m * x, y), high * 0.55f, 0.002f); h.Relief(knob, ShShift(ShRound(h.g.Fine ? sides : 8, r * 0.62f), m * x, y), high, 0.003f, 0, 0.0014f); if (h.g.Fine) h.Stud(plate, m * x, y, r * 0.24f, 0.003f, high + 0.0006f); }); }
        /// <summary>A cheek piece: pts: its outline on the right side (x, y...).</summary>
        private static void ShCheek(ShPot h, int metal, int trim, int lining, float high, float lift, params float[] pts) => h.Both(m => { var q = (float[])pts.Clone(); for (int i = 0; i < q.Length; i += 2) q[i] *= m; var o = ShEdge(26, false, q); h.Relief(metal, o, high, 0.003f, lift, 0.0008f, -1, null, false, -0.0030f); if (trim >= 0) { var n = new Vector2[o.Length]; Vector2 c = Vector2.zero; foreach (var p in o) c += p / o.Length; for (int i = 0; i < n.Length; i++) n[i] = Vector2.Lerp(o[i], c, 0.10f); h.Line(trim, n, 0.0016f, 0.0020f, lift + high * 0.8f, true, Statue.Circle6); } });
        /// <summary>The dark in an empty helm that nobody should look into for long, and what looks back. Nothing when it is worn.</summary>
        private static void ShVoid(Forge g, int light = -1, float y = -0.028f, float apart = 0.024f, float r = 0.0050f, float z = 0.055f) { if (ShOn(g)) return; int dark = g.Mat(Stuff.Leather, 0x050406, 0.6f); g.Loft(dark, Curve(g.N(12), t => V(0, -0.085f + 0.105f * t, 0.004f)), t => new Vector2(0.054f, 0.064f) * Math.Max(0.05f, Sn(0.25f + t * 2.6f)), Statue.Circle(g.N(16)), Vector3.right); if (light >= 0) foreach (float m in new[] { -1f, 1 }) g.Loft(light, new[] { V(m * apart - 0.0085f, y - m * 0.0010f, z), V(m * apart, y, z + 0.0035f), V(m * apart + 0.0085f, y + m * 0.0010f, z) }, t => new Vector2(0.002f, r * (1 - 0.8f * Math.Abs(2 * t - 1))), Statue.Edge4, Vector3.forward, true); }
    }
}
