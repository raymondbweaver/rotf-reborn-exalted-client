using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // The leather armours: tools. Every armour is sewn once, on the body (feet at 0, looking along +z), by its [Plates]; LtStand puts the same piece on a stand for the interface.
    // Angles go round the trunk from the breast (0) toward its own right (+), the back is at +-3.14; heights are the body's: hem 0.42, belt 0.59, breast 0.72, neck 0.84.
    public static partial class Sculptor
    {
        /// <summary>Armours with so many small things on them that a body wears them a little coarser; the first eight the most.</summary>
        private static readonly string[] ltBusy = { "Leviathan Armor", "Wyrmhide Armor", "Bonemail of the Fallen", "Coral Silk Armor", "Leather Armor of the Asgard Guardian", "Hydra Skin Armor", "Acid Armor", "Griffon Hide Armor", "HArcherST2", "Harlequin Armor", "Cupid's Garments", "Studded Leather Armor", "AssassinST2", "EH Red Bee Armor" };
        [ThreadStatic] private static bool ltStanding; private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, LtCase> ltCases = new System.Collections.Concurrent.ConcurrentDictionary<string, LtCase>();

        /// <summary>The skin of a trunk as it really is, measured from its clay: everything of QvCase can be laid on it.</summary>
        private sealed class LtCase : QvCase
        {
            private const int A = 72, H = 60; private readonly Vector3[] at = new Vector3[A * (H + 1)], n = new Vector3[A * (H + 1)];
            public LtCase(Part body, float grow, float hem)
            {
                Y0 = 0.40f; Y1 = 0.86f; body.Ready(); var row = new float[H + 1]; for (int j = 0; j <= H; j++) for (int i = 0; i < A; i++)
                {
                    float a = i * Tau / A, y = Mathf.Lerp(Y0, Y1, j / (float)H), sn = Sn(a), cs = Cs(a), r = 0.27f; var d = V(sn, 0, cs); var o = V(0, y, -0.004f); for (int k = 0; k < 60 && r > 0.012f; k++) { float f = body.Far(o + d * r) - grow; if (f < 0.0003f) break; r -= Math.Max(0.0004f, f * 0.85f); }
                    float down = Mathf.Clamp01((0.605f - y) / 0.19f), q = (float)Sure.Pow(down, 0.80), rx = Mathf.Lerp(0.084f, hem, q) + grow, rz = Mathf.Lerp(0.066f, hem * 0.86f, q) + grow; if (down > 0) r = Math.Max(r, 1 / (float)Sure.Sqrt(sn * sn / (rx * rx) + cs * cs / (rz * rz))); at[j * A + i] = o + d * r; row[j] += r / A;
                }
                for (int j = 0; j <= H; j++) for (int i = 0; i < A; i++) { var u = at[j * A + (i + 1) % A] - at[j * A + (i + A - 1) % A]; var v = at[Math.Min(H, j + 1) * A + i] - at[Math.Max(0, j - 1) * A + i]; var o = Statue.Unit(Vector3.Cross(v, u), Vector3.forward); if (Vector3.Dot(o, at[j * A + i] - V(0, at[j * A + i].y, -0.004f)) < 0) o = -o; n[j * A + i] = o; }
                Rx = t => { float q = Mathf.Clamp01(t) * H; int j = Math.Min(H - 1, (int)q); return Mathf.Lerp(row[j], row[j + 1], q - j); }; Rz = Rx; Mid = t => V(0, 0, -0.004f);
            }
            private Vector3 Look(Vector3[] f, float a, float t) { a = a / Tau; a = (a - (float)Math.Floor(a)) * A; t = Mathf.Clamp01(t) * H; int i = (int)a % A, k = (i + 1) % A, j = Math.Min(H - 1, (int)t); float u = a - (int)a, v = t - j; return Vector3.Lerp(Vector3.Lerp(f[j * A + i], f[j * A + k], u), Vector3.Lerp(f[(j + 1) * A + i], f[(j + 1) * A + k], u), v); }
            public override Vector3 At(float a, float t, float off = 0) { var p = Look(at, a, t); return off == 0 ? p : p + Look(n, a, t).normalized * off; }
            public override Vector3 Out(float a, float t) => Look(n, a, t).normalized;
            public override Vector3 On(float a, float t, Vector2 o, float off = 0) { float w = (Look(at, a + 0.06f, t) - Look(at, a - 0.06f, t)).magnitude / 0.12f; return At(a + o.x / Math.Max(0.02f, w), t + o.y / (Y1 - Y0), off); }
        }

        /// <summary>Somebody to be dressed: where his limbs are, how wide he is, the skin of his clothes (C) and that of a cowl over them (O).</summary>
        private sealed class LtBody
        {
            public Forge G; public Person P; public float Sh, D, Limb, W, R; public bool Hooded, Stand; public LtCase C, O; private readonly Vector3 arm, elbow, hand, thigh, knee, foot; public Statue S => G.S;
            public LtBody(Forge g, Person p)
            {
                G = g; P = p; Stand = ltStanding; float b = p.Bulk; Sh = (p.Woman ? 0.90f : 1) * (0.55f + 0.45f * b); D = 0.55f + 0.45f * b; Limb = 0.8f + 0.2f * b; W = p.Woman ? 0.80f : 0.93f + 0.25f * p.Belly; Hooded = !Stand && (p.Hat == Hat.Hood || p.Hat == Hat.Cowl || p.Mantle); if (!Stand) g.C = Array.IndexOf(ltBusy, g.Name) is int busy && busy >= 0 ? busy < 8 ? 2.0f : 1.6f : 1.35f;
                arm = V(0.118f * Sh, 0.795f, -0.010f); elbow = arm + V(0.088f, -0.130f, -0.004f); hand = elbow + V(0.064f, -0.126f, 0.036f); thigh = V(0.056f * (0.6f + 0.4f * b), 0.505f, 0); knee = V(thigh.x + 0.008f, 0.275f, 0.014f); foot = V(thigh.x + 0.012f, 0.048f, -0.012f); R = Hooded ? 0.0640f : p.Woman ? 0.0480f : 0.0520f;
                string key = FormattableString.Invariant($"{Sh:F3}/{D:F3}/{W:F3}/{p.Bulk:F2}/{p.Woman}/{Hooded}"); C = ltCases.GetOrAdd(key + "c", k => new LtCase(Clay(0.72f), 0.0015f, 0.128f)); O = ltCases.GetOrAdd(key + "o", k => new LtCase(Clay(1), Hooded ? 0.0205f : 0.0035f, 0.128f));
            }
            /// <summary>The trunk's lumps, as Body has them. reach: how far out to the arms its shoulders go.</summary>
            private Part Clay(float reach)
            {
                var q = new Part { Cell = 0.0125f }; var L = q.Lumps; Trunk(L, reach); L.Add(Cone(V(0, 0.79f, -0.014f), V(0, 0.875f, -0.006f), 0.038f, 0.036f, Neck, 0.02f)); return q;
            }
            public void Trunk(List<Lump> L, float reach = 1) { float b = P.Bulk; L.Add(Ball(V(0, 0.742f, -0.004f), V(0.094f * Sh, 0.080f, 0.064f * D), Chest, 0.03f)); L.Add(Cone(V(0, 0.700f, 0), V(0, 0.590f, 0.002f), 0.064f * D, 0.056f * D * W, Chest, 0.04f, Spine, 1.38f)); L.Add(Ball(V(0, 0.545f, -0.002f), V(0.084f * (0.7f + 0.3f * b), 0.052f, 0.063f * D), Hips, 0.04f)); foreach (float m in new[] { -1f, 1 }) { var from = V(m * 0.030f, 0.815f, -0.014f); L.Add(Cone(from, Vector3.Lerp(from, Arm(m) + V(m * -0.010f, -0.006f, 0), reach), 0.028f * D, 0.0385f * D, Chest, 0.035f, m > 0 ? RArm : LArm)); if (P.Woman) L.Add(Ball(V(m * 0.036f, 0.735f, 0.044f), V(0.032f, 0.030f, 0.028f), Chest, 0.02f)); } }
            public Vector3 Arm(float m) => M(arm, m); public Vector3 Elbow(float m) => M(elbow, m); public Vector3 Hand(float m) => M(hand, m); public Vector3 Knee(float m) => M(knee, m); public Vector3 Foot(float m) => M(foot, m);
            public static float T(float y) => (y - 0.40f) / 0.46f;

            // ---- what a piece goes with
            /// <summary>Lies on the trunk: the breast above, the belly below.</summary>
            public void OnTrunk(Action how) { int f = S.Corners.Count; G.Bone = Chest; how(); S.Rebind(f, (q, w) => { float c = Soft01((q.y - 0.615f) / 0.10f), h = Soft01((0.615f - q.y) / 0.05f); w[Chest] = c; w[Hips] = (1 - c) * h; w[Spine] = (1 - c) * (1 - h); }); }
            /// <summary>Lies on the shoulders like a mantle: its sides follow the arms.</summary>
            public void OnMantle(Action how) { int f = S.Corners.Count; G.Bone = Chest; how(); float sh = Sh; S.Rebind(f, (q, w) => { float down = Mathf.Clamp01((0.838f - q.y) / 0.05f), t = 0.80f * Soft01((Math.Abs(q.x) - 0.060f * sh) / 0.085f) * down * (1 - 0.45f * Soft01((-0.005f - q.z) / 0.07f)); w[q.x > 0 ? RArm : LArm] = t; w[Chest] = 1 - t; }); }
            /// <summary>Hangs from the belt with the skirt.</summary>
            public void OnSkirt(Action how)
            {
                int f = S.Corners.Count; G.Bone = Hips; how(); if (!Stand) for (int i = f; i < S.Corners.Count; i++) // behind, what stands off is drawn in: a cloak hangs there
                { var c = S.Corners[i]; float a = (float)Math.Atan2(c.At.x, c.At.z + 0.004f); if (Cs(a) > -0.25f) continue; float far = C.At(a, T(Math.Max(0.402f, c.At.y))).z - c.At.z, k = Mathf.Clamp01((-0.25f - Cs(a)) / 0.35f); if (far <= 0.005f) continue; c.At = V(c.At.x, c.At.y, c.At.z + (far - 0.005f) * 0.80f * k); S.Corners[i] = c; }
                Hang(S, f);
            }
            public void OnShoulder(float m, Action how) { int f = S.Corners.Count, A = m > 0 ? RArm : LArm; G.Bone = A; how(); Shouldered(S, f, A, Arm(m)); G.Bone = Chest; }
            public void OnBone(int bone, Action how) { if (Stand && (bone == RFore || bone == LFore || bone >= RHand && bone != LArm)) return; /* a stand has no limbs */ G.Bone = bone; how(); G.Bone = Chest; }

            // ---- places
            /// <summary>On a ball round the shoulder: g round it (0 outward, + forward), h from its top down (1.57: level, beyond that straight down the arm), r from its middle.</summary>
            public Vector3 Sho(float m, float g, float h, float r) { float up = Cs(Math.Min(h, 1.5708f)), side = Sn(Math.Min(h, 1.5708f)), down = Math.Max(0, h - 1.5708f); return Arm(m) + V(m * 0.002f, -0.008f, 0.001f) + V(m * (Cs(g) * side * r + down * r * 0.42f), up * r * 0.92f - down * r, Sn(g) * side * r * 1.05f); }
            private static Vector3 Limb_(Vector3 a, Vector3 b, float m, float u, float v, float r) { var y = (b - a).normalized; var z = Statue.Unit(V(m, 0, 0) - y * (y.x * m), Vector3.right); var x = Vector3.Cross(y, z) * m; return Vector3.Lerp(a, b, v) + (z * Cs(u) + x * Sn(u)) * r; }
            /// <summary>On an upper arm, forearm or shin: u round it from its outer side (+: forward), v down it.</summary>
            public Vector3 Upper(float m, float u, float v, float off = 0) => Limb_(Arm(m), Elbow(m), m, u, v, 0.0350f * Limb * (P.Woman ? 0.9f : 1) + off); public Vector3 Fore(float m, float u, float v, float off = 0) => Limb_(Elbow(m), Hand(m), m, u, v, (0.0375f - 0.0105f * v) * Limb * (P.Woman ? 0.9f : 1) + off); public Vector3 Shin(float m, float u, float v, float off = 0) => Limb_(Knee(m), Foot(m), m, u, v, (0.0400f - 0.0080f * v) * Limb + off);

            // ---- pieces
            /// <summary>A plate that follows the trunk: from a0 to a1, its upper and lower edge at every place (0 to 1) along it, off from the clothes, high: how far its surface swells. rim: its rolled edge, or -1.</summary>
            public Func<float, float, float, Vector3> Shell(int slot, int rim, float a0, float a1, Func<float, float> top, Func<float, float> low, float off = 0.005f, Func<float, float, float> high = null, int nu = 22, int nv = 12, float roll = 0.0028f, QvCase on = null, Func<float, float, float> shade = null)
            {
                var c = on ?? C; Vector3 At(float u, float v, float more) => c.At(Mathf.LerpUnclamped(a0, a1, u), T(Mathf.LerpUnclamped(top(u), low(u), v)), off + more + (high == null ? 0 : high(u, v))); G.Sheet(slot, nu, nv, (u, v) => At(u, v, 0), shade ?? ((u, v) => 0.84f + 0.16f * Sn(v * 3.1f)));
                if (rim >= 0) { G.Tube(rim, G.Way(nu, t => At(t, 0, 0)), t => roll, 6); G.Tube(rim, G.Way(nu, t => At(t, 1, 0)), t => roll, 6); if (Math.Abs(a1 - a0) < 6.2f) { G.Tube(rim, G.Way(nv, t => At(0, t, 0)), t => roll, 6); G.Tube(rim, G.Way(nv, t => At(1, t, 0)), t => roll, 6); } } return At;
            }
            /// <summary>Scales, leaves or shingles over a stretch of anything given as a surface.</summary>
            public void Scale(int slot, Vector3 at, Vector3 way, Vector3 up, float wide, float len, float point = 0.5f, float ridge = 0.25f, float curl = 0.12f)
            {
                way = way.normalized; var x = Vector3.Cross(way, up).normalized; var o = Vector3.Cross(x, way); int b = G.Bone; int nu = Stand ? 4 : 2, nv = Stand ? 6 : 4; S.Sheet(slot, nu, nv, (u, v) => { float q = 2 * u - 1, w = v < 0.45f ? 0.72f + 0.62f * v : (float)Sure.Pow(Math.Max(0, 1 - (v - 0.45f) / 0.55f), point); return at + way * (len * v) + x * (q * wide * w) + o * (wide * ridge * (1 - Math.Abs(q)) * (0.4f + 0.6f * v) * (v > 0.98f ? 0 : 1) + len * curl * v * v); }, (u, v) => (b, b, 0), (u, v) => 0.62f + 0.38f * v);
            }
            /// <summary>Rows of them on the trunk, each row over the one below. slot(row, place): -1 leaves one out.</summary>
            public void Scales(Func<int, int, int> slot, float y0, float y1, int rows, int around, float wide, float len, float a0 = 0, float a1 = Tau, float off = 0.004f, float point = 0.5f, float ridge = 0.25f, float curl = 0.12f, QvCase on = null, Func<float, float> dip = null)
            {
                var c = on ?? C; for (int j = rows - 1; j >= 0; j--) for (int i = 0; i < around; i++) { int s = slot(j, i); if (s < 0) continue; float a = Mathf.Lerp(a0, a1, (i + (j & 1) * 0.5f + 0.25f) / around), y = Mathf.Lerp(y0, y1, rows < 2 ? 0 : j / (rows - 1f)) - (dip == null ? 0 : dip(a)); Vector3 p = c.At(a, T(y), off), q = c.At(a, T(y - len), off); Scale(s, p, q - p, c.Out(a, T(y - len * 0.5f)), wide, len, point, ridge, curl); }
            }
            /// <summary>The same over a shoulder: rows from the top down.</summary>
            public void ShoulderScales(float m, Func<int, int, int> slot, float h0, float h1, int rows, int around, float wide, float len, float r = 0, float spread = 2.7f, float point = 0.5f, float ridge = 0.25f, float curl = 0.12f)
            {
                if (r <= 0) r = R; for (int j = rows - 1; j >= 0; j--) for (int i = 0; i < around; i++) { int s = slot(j, i); if (s < 0) continue; float g = ((i + (j & 1) * 0.5f + 0.25f) / around - 0.5f) * spread, h = Mathf.Lerp(h0, h1, rows < 2 ? 0 : j / (rows - 1f)); Vector3 p = Sho(m, g, h, r), q = Sho(m, g, h + len / r, r); Scale(s, p, q - p, (Sho(m, g, h + len / r * 0.5f, r) - Arm(m)).normalized, wide, len, point, ridge, curl); }
            }
            /// <summary>A pad over a shoulder: g0..g1 round it, from its upper edge to its lower one; r: how far out at every place.</summary>
            public Func<float, float, float, Vector3> Pad(int slot, int rim, float m, float round, Func<float, float> top, Func<float, float> low, Func<float, float, float> r = null, int nu = 16, int nv = 8, float roll = 0.0026f, Func<float, float, float> shade = null)
            {
                Vector3 At(float u, float v, float more) => Sho(m, (u - 0.5f) * round, Mathf.LerpUnclamped(top(u), low(u), v), R + more + (r == null ? 0 : r(u, v))); G.Sheet(slot, nu, nv, (u, v) => At(m > 0 ? 1 - u : u, v, 0), shade ?? ((u, v) => 0.78f + 0.22f * v)); if (rim >= 0) G.Tube(rim, G.Way(nu * 2 + nv, t => t < 0.12f ? At(0, t / 0.12f, 0) : t < 0.88f ? At((t - 0.12f) / 0.76f, 1, 0) : At(1, (1 - t) / 0.12f, 0)), t => roll, 6); return At;
            }
            /// <summary>A piece hanging from the belt: a: where round it, wide: half its width in tiles, from y0 to y1; shape: how wide along the way; end(x): how much longer at a place across.</summary>
            public Func<float, float, float, Vector3> Flap(int slot, int rim, float a, float wide, float y0, float y1, Func<float, float> shape = null, Func<float, float> end = null, float off = 0.008f, Func<float, float, float> high = null, float roll = 0.0022f, int nu = 5, int nv = 9, Func<float, float, float> shade = null)
            {
                Vector3 At(float x, float v, float more) { float y = Mathf.Lerp(y0, y1, v) - (end == null ? 0 : end(x) * v), w = wide * (shape == null ? 1 : shape(v)); return C.On(a, T(Math.Max(0.402f, y)), new Vector2(x * w, 0), off + more + (high == null ? 0 : high(x, v))) - V(0, Math.Max(0, 0.402f - y), 0); }
                G.Sheet(slot, nu, nv, (u, v) => At(2 * u - 1, v, 0), shade ?? ((u, v) => 0.80f + 0.20f * v)); if (rim >= 0) { G.Tube(rim, G.Way(nv, t => At(-1, t, 0)), t => roll, 6); G.Tube(rim, G.Way(nv, t => At(1, t, 0)), t => roll, 6); G.Tube(rim, G.Way(nu + 2, t => At(2 * t - 1, 1, 0)), t => roll, 6); } return At;
            }
            /// <summary>A line on the trunk through places (angle, height).</summary>
            public void Line(int slot, float r, float off, int n, Func<float, Vector2> way, QvCase on = null, int sides = 6, Func<float, float> thick = null) { var c = on ?? C; G.Tube(slot, G.Way(n, t => { var w = way(t); return c.At(w.x, T(w.y), off); }), t => r * (thick == null ? 1 : thick(t)), sides); }
            /// <summary>A flat strap on the trunk.</summary>
            public void Strap(int slot, float wide, float off, int n, Func<float, Vector2> way, float thick = 0.0020f, QvCase on = null) { var c = on ?? C; var at = G.Way(n, t => { var w = way(t); return c.At(w.x, T(w.y), off); }); int b = G.Bone, k = at.Count; for (int side = 0; side < 1; side++) { var o = new Vector3[2][]; int f = S.Corners.Count; Vector3 N(int i) { var w = way(i / (k - 1f)); return c.Out(w.x, T(w.y)); } S.Sheet(slot, 2, k - 1, (u, v) => { float q = v * (k - 1); int i = Math.Min(k - 2, (int)q); var p = Vector3.Lerp(at[i], at[i + 1], q - i); var d = (at[Math.Min(k - 1, i + 1)] - at[i]).normalized; var x = Vector3.Cross(d, N(i)).normalized; return p + x * ((2 * u - 1) * wide) + N(i) * (thick * (1 - Math.Abs(2 * u - 1) * 0.6f)); }, (u, v) => (b, b, 0)); foreach (float m in new[] { -1f, 1 }) G.Tube(slot, Curve(k - 1, t => { int i = Math.Min(k - 1, (int)(t * (k - 1) + 0.5f)); var d = (at[Math.Min(k - 1, i + 1)] - at[Math.Max(0, i - 1)]).normalized; return at[i] + Vector3.Cross(d, N(i)).normalized * (m * wide); }), t => thick * 0.8f, 5); } }
            /// <summary>Something of an outline on the trunk.</summary>
            public void Plaque(int slot, float a, float y, Vector2[] outline, float high, float turn = 0, float size = 1, float bevel = 0.80f, bool sharp = true, float dome = 0, QvCase on = null) => QvPlaque(G, slot, on ?? C, a, T(y), outline, high, turn, size, bevel, sharp, dome);
            public void Stud(int slot, Vector3 at, Vector3 out_, float r, float high = 0.7f) => G.Tube(slot, new[] { at - out_ * r * 0.2f, at + out_ * r * high * 0.6f, at + out_ * r * high }, t => r * (t < 0.3f ? 1 : t < 0.8f ? 0.82f : 0.35f), 7);
            public void Studs(int slot, float r, float off, int n, Func<float, Vector2> way, QvCase on = null) { var c = on ?? C; for (int i = 0; i < n; i++) { var w = way(n < 2 ? 0.5f : i / (n - 1f)); Stud(slot, c.At(w.x, T(w.y), off), c.Out(w.x, T(w.y)), r); } }
            /// <summary>A lump on the trunk: a boss, a fruit, a stone.</summary>
            public Vector3 At(float a, float y, float off = 0, QvCase on = null) => (on ?? C).At(a, T(y), off); public Vector3 Out(float a, float y) => C.Out(a, T(y));
            /// <summary>A collar round the neck: high at every angle, flaring outward; the back stays low by itself.</summary>
            public void Collar(int slot, int rim, Func<float, float> high, float flare = 0.5f, float r = 0, float y = 0.828f, float roll = 0.0026f, int n = 34, float open = 0) { float q = r > 0 ? r : Hooded ? 0.0640f : 0.0500f; Vector3 P(float u, float v) { float a = open + (Tau - 2 * open) * u, h = high(a); return V(Sn(a) * (q * 1.05f + flare * h * v), y + 0.010f * Sn(v * 1.57f) * 0 + h * v * 0.86f - 0.010f * Cs(a), -0.012f + Cs(a) * (q + flare * h * v)); } OnMantle(() => { G.Sheet(slot, n, 4, P); if (rim >= 0) G.Tube(rim, G.Way(n + 8, t => P(t, 1)), t => roll, 6); }); }
            /// <summary>A lump of fur or cloth rolled round the shoulders. Clay.</summary>
            public Part Roll(int slot, float rough, float size, float cell = 0.0095f) { var m = S.Add(slot, cell); m.Rough = rough; m.RoughSize = size; return m; }
            /// <summary>The waist's belt again, wider or of another stuff, over the common one.</summary>
            public void Belt(int slot, int rim, float y = 0.592f, float high = 0.015f, float off = 0.0085f) => OnTrunk(() => { Vector3 At(float u, float v) => C.At(u * Tau, T(y + high * (1 - 2 * v)), off); G.Sheet(slot, 34, 3, (u, v) => At(u, v)); if (rim >= 0) foreach (float v in new[] { 0f, 1 }) G.Tube(rim, G.Way(34, t => At(t, v)), t => 0.0024f, 6); });
            public void Bracer(float m, int slot, int rim, float v0, float v1, float off = 0.0045f, Func<float, float, float> high = null, float round = Tau) => OnBone(m > 0 ? RFore : LFore, () => { Vector3 At(float u, float v) => Fore(m, (u - 0.5f) * round, Mathf.Lerp(v0, v1, v), off + (high == null ? 0 : high(u, v))); G.Sheet(slot, 14, 6, (u, v) => At(m > 0 ? 1 - u : u, v)); if (rim >= 0) foreach (float v in new[] { 0f, 1 }) G.Tube(rim, G.Way(14, t => At(t, v)), t => 0.0022f, 6); });
            /// <summary>A yoke over the shoulders and round the neck, over any cowl: low: where it ends at every angle. The back stays close.</summary>
            public void Yoke(int slot, int rim, Func<float, float> low, float off = 0.0035f, Func<float, float, float> high = null, float top = 0.826f, int nu = 40, int nv = 7, float roll = 0.0026f, Func<float, float, float> shade = null) => OnMantle(() => { Vector3 At(float u, float v) { float a = u * Tau; return O.At(a, T(Mathf.Lerp(top, low(a), v)), off + (high == null ? 0 : high(a, v))); } G.Sheet(slot, nu, nv, At, shade ?? ((u, v) => 0.80f + 0.20f * v)); if (rim >= 0) G.Tube(rim, G.Way(nu + 8, t => At(t, 1)), t => roll, 6); });
            /// <summary>A sleeve over the upper arm, from the shoulder toward the elbow.</summary>
            public void Sleeve(float m, int slot, int rim, float v0, float v1, float off = 0.0065f, Func<float, float, float> high = null) => OnBone(m > 0 ? RArm : LArm, () => { Vector3 At(float u, float v) => Upper(m, u * Tau, Mathf.Lerp(v0, v1, v), off + (high == null ? 0 : high(u, v))); G.Sheet(slot, 18, 8, (u, v) => At(m > 0 ? 1 - u : u, v)); if (rim >= 0) G.Tube(rim, G.Way(18, t => At(t, 1)), t => 0.0028f, 6); });
            /// <summary>A whole sleeve, shoulder to wrist: it bends with the elbow.</summary>
            public void LongSleeve(float m, int slot, int rim, float end = 0.80f, float off = 0.0068f) { int A = m > 0 ? RArm : LArm; Vector3 a = Arm(m), e = Elbow(m), h = Vector3.Lerp(Elbow(m), Hand(m), end); float half = (e - a).magnitude / ((e - a).magnitude + (h - e).magnitude), wide = Limb * (P.Woman ? 0.9f : 1); Vector3 Mid(float v) => v < half ? Vector3.Lerp(a, e, v / half) : Vector3.Lerp(e, h, (v - half) / (1 - half)); Vector3 At(float u, float v) { var y = Statue.Unit(Mid(Math.Min(1, v + 0.09f)) - Mid(Math.Max(0, v - 0.09f)), Vector3.down); var z = Statue.Unit(V(m, 0, 0) - y * (y.x * m), Vector3.right); var x = Vector3.Cross(y, z) * m; float q = u * Tau, r = Mathf.Lerp(0.0375f, 0.0300f, v) * wide + off + 0.0022f * Sn(v * 21 + q) * Bell(v, half, 0.16f) + 0.0010f * Sn(v * 13 + q * 2); return Mid(v) + (z * Cs(q) + x * Sn(q)) * r; } (int, int, float) Hold(float v) => (A, A + 1, Soft01((v - half + 0.10f) / 0.20f)); S.Sheet(slot, 16, Stand ? 20 : 14, (u, v) => At(m > 0 ? 1 - u : u, (Stand ? 0.52f : 1) * v), (u, v) => Hold((Stand ? 0.52f : 1) * v)); if (!Stand && rim >= 0) S.Loft(rim, Curve(16, t => At(t, 1)), t => Vector2.one * 0.0030f, Statue.Circle6, Vector3.up, One(A + 1), false, 160); }
            /// <summary>A skull of clay that looks along look, its crown toward up.</summary>
            public void Skull(int bone, int light, Vector3 at, Vector3 look, Vector3 up, float size) { int f = S.Corners.Count, k = S.Parts.Count; G.Skull(bone, light, Vector3.zero, size); look = look.normalized; up = Statue.Unit(up - look * Vector3.Dot(up, look), Vector3.up); var q = new Turn(Vector3.Cross(up, look), up, look); for (int i = f; i < S.Corners.Count; i++) { var c = S.Corners[i]; c.At = at + q * c.At; c.Normal = q * c.Normal; S.Corners[i] = c; } for (int i = k; i < S.Parts.Count; i++) { var L = S.Parts[i].Lumps; for (int j = 0; j < L.Count; j++) { var l = L[j]; l.A = at + q * l.A; if (l.Kind == Lump.Kinds.Cone) l.B = at + q * l.B; l.X = q * l.X; l.Y = q * l.Y; l.Z = q * l.Z; L[j] = l; } } }
            /// <summary>A plate on each shin and over the knee.</summary>
            public void Greave(float m, int slot, int rim, float v0 = 0.12f, float v1 = 0.80f, float round = 2.6f, Func<float, float, float> high = null, float off = 0.0050f) => OnBone(m > 0 ? RShin : LShin, () => { Vector3 At(float u, float v) => Shin(m, 1.5708f + (u - 0.5f) * round, Mathf.Lerp(v0, v1, v), off + (high == null ? 0 : high(u, v))); G.Sheet(slot, 10, 8, (u, v) => At(m > 0 ? 1 - u : u, v)); if (rim >= 0) G.Tube(rim, G.Way(30, t => t < 0.3f ? At(t / 0.3f, 0) : t < 0.5f ? At(1, (t - 0.3f) / 0.2f) : t < 0.8f ? At(1 - (t - 0.5f) / 0.3f, 1) : At(0, 1 - (t - 0.8f) / 0.2f)), t => 0.0022f, 6); });
            public static float Front(float a) => Math.Max(0, Cs(a)); public static float Side(float a) => Math.Abs(Sn(a));
            /// <summary>Turned on a lathe: pairs of (how far along the axis, how wide there).</summary>
            public void Lathe(int slot, Vector3 at, Vector3 axis, int sides, bool sharp, params float[] hr) { axis = axis.normalized; int n = hr.Length / 2; var line = new Vector3[n]; for (int i = 0; i < n; i++) line[i] = at + axis * (hr[i * 2] + i * 1e-5f); int b = G.Bone; S.Loft(slot, line, t => Vector2.one * Math.Max(0.0003f, hr[Math.Min(n - 1, (int)(t * (n - 1) + 0.5f)) * 2 + 1]), Statue.Circle(Math.Max(6, Stand ? sides : sides * 2 / 3)), Math.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right, t => (b, b, 0), sharp, 165); }
            /// <summary>A flat thing with an outline in the air: coin, tag, card, leaf. Its face looks along look.</summary>
            public void Cutout(int slot, Vector3 at, Vector3 look, Vector3 up, Vector2[] outline, float size, float thick, float bevel = 0.85f) => QvCut(G, slot, at, look.normalized, Statue.Unit(up - look.normalized * Vector3.Dot(up, look.normalized), Vector3.right), outline, size, thick, bevel);
            /// <summary>Links or a thread hanging between two places of the skirt or trunk.</summary>
            public void Swag(int slot, float a0, float y0, float a1, float y1, float sag, float r, float off, int n = 12) => Line(slot, r, off, n, t => new Vector2(Mathf.Lerp(a0, a1, t), Mathf.Lerp(y0, y1, t) - sag * 4 * t * (1 - t)));
        }
        private static readonly float[] ltSides = { 1f, -1f };
        /// <summary>A skirt's bones pull by where a thing is; what stands on a belt goes with the hips alone.</summary>
        private static LtBody LtOn(Forge g, Person p) => new LtBody(g, p);

        /// <summary>What an armour is cut from: the stuff and colours of coat, trim, trousers, boots and belts (-1: as they were). Its own pieces are all there is.</summary>
        private static void LtCut(Person p, Stuff stuff, int top, int trim, int legs = -1, int boots = -1, int belt = -1, int rich = 1) { Swatch As(int rgb, Swatch own) { var c = Read.Plain(rgb); c.Dye = own.Dye; return c; } p.Plain = true; p.Cape = p.Mantle = false; p.Rich = rich; p.Weave = p.Dress == Dress.Robe ? (Stuff?)null : stuff; p.Top = As(top, p.Top); p.Trim = As(trim, p.Trim); if (legs >= 0) p.Legs = As(legs, p.Legs); if (boots >= 0) p.Boots = As(boots, p.Boots); if (belt >= 0) p.Belt = As(belt, p.Belt); }

        /// <summary>The armour on nobody: the coat with its skirt and belt, cut off at the neck and arms, and all its pieces, turned to look at us.</summary>
        private static void LtStand(Forge g)
        {
            var p = new Person { Dress = Dress.Tunic, Face = Face.None, Hat = Hat.None, Seed = 11, Skin = Read.Plain(0x202020), Top = Read.Plain(0x6A5038), Trim = Read.Plain(0x8A6A40), Belt = Read.Plain(0x3A2618), Legs = Read.Plain(0x3A3028), Boots = Read.Plain(0x3A2A1C), Metal = Read.Plain(0xB09050) }; var t = new Statue { High = 1, Goal = 6500, Rig = new Rig() }; while (t.Rig.Count < Free) t.Rig.Bone(Vector3.zero, 0); var k = g.K; bool old = ltStanding; ltStanding = true; try
            {
                Clothe(p, new Gear { Slot = 6, Tier = g.Tier, Picture = g.F, Name = g.Name }); var f = new Forge { S = t, K = k, F = g.F, R = g.R, Name = g.Name, Slot = g.Slot, Seed = g.Seed, Bone = Chest, C = 1, Fine = true }; var b = new LtBody(f, p); int top = k.Of(p.Weave ?? Stuff.Leather, p.Top, 1, 0, p.Weave == Stuff.Scale ? 0.34f : 1), trim = k.Of(Stuff.Cloth, p.Trim), belt = k.Of(Stuff.Leather, p.Belt, 0.9f), rivet = k.Of(Stuff.Gold, Read.Plain(0xC79A45)), dark = k.Of(Stuff.Cloth, Read.Plain(0x050506), 0.3f);
                var c = t.Add(top, 0.0085f); b.Trunk(c.Lumps); foreach (float m in ltSides) { Vector3 at = b.Arm(m), end = Vector3.Lerp(at, b.Elbow(m), 0.60f), d = (end - at).normalized, x = Vector3.Cross(d, Vector3.forward).normalized; Vector3 On(float u, float v, float off) { float q = u * Tau; return Vector3.Lerp(at - d * 0.012f, end, v) + (x * Cs(q) + Vector3.forward * Sn(q)) * (0.0375f + 0.0035f * v + off + 0.0013f * Sn(q * 3 + v * 9) * v); } t.Sheet(top, 24, 10, (u, v) => On(u, v, 0), (u, v) => (Chest, Chest, 0), (u, v) => 0.85f + 0.15f * v); t.Sheet(dark, 16, 4, (u, v) => On(u, 1 - 0.5f * v, -0.0025f - 0.036f * v * v), (u, v) => (Chest, Chest, 0), (u, v) => 0.5f - 0.5f * v); t.Loft(trim, Curve(24, q => On(q, 1, 0.0004f)), q => new Vector2(0.0050f, 0.0030f), Statue.Circle6, d, One(Chest), false, 160); } c.Lumps.Add(Cut(Ball(V(0, 0.862f, -0.004f), V(0.050f, 0.048f, 0.050f), Chest), 0.008f)); var h = t.Add(dark, 0.012f); h.Lumps.Add(Ball(V(0, 0.800f, -0.006f), V(0.052f, 0.022f, 0.044f), Chest)); h.Shy = true; h.Shown = true;
                TunicOf(t, k, p, FormOf(p, b.Sh, b.D, p.Bulk, b.Limb, b.W, b.Arm(1), b.Elbow(1), b.Hand(1), V(0.056f, 0.505f, 0), b.Knee(1), b.Foot(1)), top, trim, rivet); if (relics.Value.Armours[g.Name].Method.Name == nameof(LtHunterCut)) Belts(t, belt, rivet, 1, 1, b.W, 1); else t.Add(belt, 0.0095f).Lumps.Add(Band(V(0, 0.592f, 0), 0.0880f * b.W, 0.0690f, 0.0125f, 0.0058f, Hips)); /* a special one brings its own buckle */ t.Add(trim, 0.0095f).Lumps.Add(Band(V(0, 0.827f, -0.012f), 0.0470f, 0.0460f, 0.0110f, 0.0070f, Chest, 0.004f, Turn.Nod(0.18f)));
                if (relics.Value.Plates.TryGetValue(g.Name, out var plates)) plates(f, p); t.Slots = k.Slots.ToArray(); t.Fire(); QvLean(t, 17000, 0.00022f);
            } finally { ltStanding = old; }
            int from = g.S.Extra.Count; foreach (var x in t.Corners) { var c = x; c.At = V(-x.At.x, x.At.y - 0.630f, -x.At.z); c.Normal = V(-x.Normal.x, x.Normal.y, -x.Normal.z); c.B0 = c.B1 = c.B2 = c.B3 = c.W1 = c.W2 = c.W3 = 0; c.W0 = 255; g.S.Extra.Add(c); } foreach (int i in t.Index) g.S.ExtraIndex.Add(from + i);
        }
    }
}
