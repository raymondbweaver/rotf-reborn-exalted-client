using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Robes: 38 special ones, each after its own story, and the fifteen of the mage's ranks. This file is the workshop: a tailor who knows where the cloth of the common robe lies on this wearer, and cuts, hangs, sews
    // and fastens things over it. A robe on its stand is the same robe on somebody who is not there, so what the interface shows is what is worn.
    public static partial class Sculptor
    {
        /// <summary>Cuts cloth over a body and fastens things to it. Every group of pieces is bound to the bones after it is made: from = Now; ...; Settle(from).</summary>
        private sealed class RoTailor
        {
            public readonly Forge G; public readonly Person P; public readonly Form F; public readonly float Sh, D, Seed; public readonly Vector3 Arm, Elbow, Hand; public readonly bool Hooded; public Drape Coat, Gown, Outer; private string outer = "";
            private const int Na = 72, Ny = 50; private const float Y0 = 0.012f, Y1 = 0.850f; private readonly float[] reach = new float[Na * Ny];
            private readonly Statue whose, S0; public int Now => G.S.Corners.Count; public Statue S => G.S; public bool Woman => P.Woman;
            public RoTailor(Forge g, Person p)
            {
                G = g; P = p; whose = g.S; g.S = S0 = new Statue { Rig = whose.Rig }; float b = p.Bulk; Sh = (p.Woman ? 0.90f : 1) * (0.55f + 0.45f * b); D = 0.55f + 0.45f * b; Seed = p.Seed % 3; float limb = 0.8f + 0.2f * b, waist = p.Woman ? 0.80f : 0.93f + 0.25f * p.Belly; Arm = V(0.118f * Sh, 0.795f, -0.010f); Elbow = Arm + V(0.088f, -0.130f, -0.004f); Hand = Elbow + V(0.064f, -0.126f, 0.036f); var thigh = V(0.056f * (0.6f + 0.4f * b), 0.505f, 0); var knee = V(thigh.x + 0.008f, 0.275f, 0.014f); var foot = V(thigh.x + 0.012f, 0.048f, -0.012f);
                Hooded = p.Hat == Hat.Hood || p.Hat == Hat.Cowl; F = FormOf(p, Sh, D, b, limb, waist, Arm, Elbow, Hand, thigh, knee, foot);
                for (int j = 0; j < Ny; j++) { float y = Yof(j); for (int i = 0; i < Na; i++) reach[j * Na + i] = y > 0.575f ? Math.Max(Trunk(i * Tau / Na, y), Oval(i * Tau / Na, 0.090f * (0.7f + 0.3f * b) * waist * Bell(y, 0.600f, 0.05f), 0.074f * D * Bell(y, 0.600f, 0.05f))) : 0.06f; }
                if (p.Dress == Dress.Robe) { Gown = Hanging(F, "gown", 0.606f, 0.545f, 0.82f, 90, 34, 7, 0, Seed + 1, null, 0.99f, null, 0.0011f); Coat = Hanging(F, "coat", 0.612f, 0.560f, p.Woman ? 1.02f : 1.10f, 120, 36, 9, p.Woman ? 0.42f : 0.52f, Seed, Gown, 1.05f, null, 0.0004f); Lay(Gown); Lay(Coat); Outer = Coat; }
                else Lay(Hanging(F, "tunic", 0.606f, p.Woman ? 0.150f : 0.185f, 0.82f, 80, 15, 10, (p.Seed & 8) == 0 ? 0.10f : 0, p.Seed % 3, null, 1.03f, Wider(F.Body, 0.010f)));
                if (Hooded) Lay(Capes("cowl", 0.838f, p.Mantle ? 0.185f : 0.135f, p.Mantle ? 1.02f : 0.86f, new Vector2(0.0600f, 0.0640f), 0));
            }
            /// <summary>A sheet whose lit side is away from the body: its shade is measured on that side only, and one that looks inward would be black.</summary>
            public void Sheet(int slot, int nu, int nv, Func<float, float, Vector3> at, Func<float, float, (int a, int b, float t)> bones, Func<float, float, float> shade = null)
            {
                int f = Now; S.Sheet(slot, nu, nv, at, bones, shade); float way = 0; for (int i = f; i < Now; i++) { var c = S.Corners[i]; var o = c.At - (Math.Abs(c.At.x) > 0.075f && c.At.y > 0.73f ? V(c.At.x > 0 ? Arm.x - 0.02f : 0.02f - Arm.x, 0.770f, Arm.z) : V(0, c.At.y, -0.006f)); way += Vector3.Dot(c.Normal, o.normalized); } if (way >= 0) return; for (int i = f; i < Now; i++) { var c = S.Corners[i]; c.Normal = -c.Normal; S.Corners[i] = c; }
            }
            private readonly List<(int inside, float under)> lined = new List<(int, float)>();
            /// <summary>Takes out the corners nobody would miss and gives everything to the person. Cloth is thinned by much, small things (arrows, thorns, chains) by a hair: they would be eaten.</summary>
            public void Done(int goal = 4200)
            {
                RoThin(S.Corners, S.Index, goal, 0.00030f, 0.00026f); int all = S0.Corners.Count, tris = S0.Index.Count; if (lined.Count > 0)
                {
                    // the inside is made of the thinned outside, corner for corner: so neither comes through the other
                    var to = new int[all]; for (int i = 0; i < all; i++) { var c = S0.Corners[i]; if (c.U < 1000 || c.U == 65535 || c.V != 0) continue; var (inside, under) = lined[c.U - 1000]; float fold = Mathf.Clamp01((c.Edge - 128) / 52f * 1.6f); roLined.Add(c.Slot); roLined.Add(inside); c.U = 0; S0.Corners[i] = c; c.At -= c.Normal * (under * (1 - 0.85f * fold)); c.Normal = -c.Normal; c.Slot = (byte)inside; c.Shade = (byte)(c.Shade * 0.58f); c.U = 65535; to[i] = S0.Corners.Count; S0.Corners.Add(c); }
                    for (int i = 0; i + 2 < tris; i += 3) if (to[S0.Index[i]] > 0 && to[S0.Index[i + 1]] > 0 && to[S0.Index[i + 2]] > 0) for (int k = 0; k < 3; k++) S0.Index.Add(to[S0.Index[i + k]]);
                }
                G.S = whose; int f = whose.Corners.Count; whose.Corners.AddRange(S0.Corners); foreach (int i in S0.Index) whose.Index.Add(f + i);
            }
            private static float Yof(int j) => Y0 + (Y1 - Y0) * j / (Ny - 1f); private static float Oval(float a, float x, float z) => x < 1e-4f ? 0 : 1 / (float)Sure.Sqrt(Sn(a) * Sn(a) / (x * x) + Cs(a) * Cs(a) / (z * z));
            /// <summary>How far the body itself reaches at a height, in one direction.</summary>
            private float Trunk(float a, float y)
            {
                float far = 0.030f; for (int k = 0; k < F.Body.Length; k++) { var s = F.Body[k]; bool side = k > 3 && (k - 4) % (P.Woman ? 7 : 6) is int q && (q != 0 && q != 6); if (side) continue; for (float r = 0.19f; r > far; r -= 0.004f) { var p = V(Sn(a) * r, y, Cs(a) * r); var d = s.B - s.A; float ll = d.sqrMagnitude, t = ll < 1e-9f ? 0 : Mathf.Clamp01(Vector3.Dot(p - s.A, d) / ll), rr = s.Ra + (s.Rb - s.Ra) * t; var o = p - s.A - d * t; o.z /= s.Flat; if (o.sqrMagnitude < rr * rr) { far = r; break; } } } return far + 0.004f;
            }
            /// <summary>What is hung now lies over this cloth too.</summary>
            public void Lay(Drape d)
            {
                var got = new float[Na * Ny]; int nu = 300, nv = 90; for (int i = 0; i < nu; i++) for (int j = 0; j <= nv; j++) { var q = d.At(i / (nu - (d.Closed ? 0f : 1f)), j / (float)nv); double a = Math.Atan2(q.x, q.z) / Tau; if (a < 0) a += 1; int x = (int)Math.Round(a * Na) % Na, y = (int)Math.Round((q.y - Y0) / (Y1 - Y0) * (Ny - 1)); if (y < 0 || y >= Ny) continue; got[y * Na + x] = Math.Max(got[y * Na + x], (float)Sure.Sqrt(q.x * q.x + q.z * q.z)); }
                for (int j = Ny - 2; j >= 0; j--) if (Yof(j) < 0.11f) for (int i = 0; i < Na; i++) if (got[j * Na + i] <= 0) got[j * Na + i] = got[(j + 1) * Na + i];
                for (int j = 0; j < Ny; j++) for (int i = 0; i < Na; i++) { float l = got[j * Na + (i + Na - 1) % Na], m = got[j * Na + i], r = got[j * Na + (i + 1) % Na], up = j + 1 < Ny ? got[(j + 1) * Na + i] : m, lo = j > 0 ? got[(j - 1) * Na + i] : m, most = Math.Max(m, Math.Max(l, r)); if (m <= 0 && most <= 0) continue; float mid = (Math.Max(l, m) + most + Math.Max(r, m) + Math.Max(up, m) + Math.Max(lo, m)) / 5; reach[j * Na + i] = Math.Max(reach[j * Na + i], mid * 0.6f + most * 0.4f); }
            }
            public float Reach(float a, float y) { a /= (float)Tau; a -= (float)Math.Floor(a); float x = a * Na, h = Mathf.Clamp((y - Y0) / (Y1 - Y0) * (Ny - 1), 0, Ny - 1.001f); int i = (int)x % Na, j = (int)h, k = (i + 1) % Na; x -= (int)x; h -= j; return Mathf.Lerp(Mathf.Lerp(reach[j * Na + i], reach[j * Na + k], x), Mathf.Lerp(reach[j * Na + Na + i], reach[j * Na + Na + k], x), h); }

            // ---- places: a is the way round the body (0 in front, a quarter turn to its own right), y the height, off how far outside the clothes
            public Vector3 On(float a, float y, float off = 0.003f) { float r = Reach(a, y) + off; return V(Sn(a) * r, y, Cs(a) * r); }
            public Vector3 Out(float a, float y) { const float e = 0.02f; var n = Vector3.Cross(On(a, y + e, 0) - On(a, y - e, 0), On(a + 0.12f, y, 0) - On(a - 0.12f, y, 0)); if (n.x * Sn(a) + n.z * Cs(a) < 0) n = -n; return Statue.Unit(n, V(Sn(a), 0, Cs(a))); }
            /// <summary>The same by how far it is from the middle, in front or behind.</summary>
            public Vector3 At(float x, float y, float off = 0.003f, bool back = false) { float a = 0; for (int i = 0; i < 4; i++) a = (float)Sure.Asin(Mathf.Clamp(x / (Reach(back ? (float)Math.PI - a : a, y) + off), -0.98f, 0.98f)); return On(back ? (float)Math.PI - a : a, y, off); }
            public Vector3 Shoulder(float m, float x, float y, float z) => V(m * (Arm.x + x), Arm.y + y + (Hooded ? 0.010f : 0), Arm.z + z);
            public Vector3 Fore(float m, float t) => M(Vector3.Lerp(Elbow, Hand, t), m);

            // ---- binding
            /// <summary>Things on the trunk and the skirts: above the belt they go with chest and waist, below with what hangs there.</summary>
            public void Settle(int from) => S.Rebind(from, (p, pull) =>
            {
                float h = Soft01((0.625f - p.y) / 0.05f), t = Mathf.Clamp01((0.72f - p.y) / 0.11f); pull[Chest] = (1 - t) * (1 - h); pull[Spine] = t * (1 - h); if (h <= 0) return;
                float q = (float)Sure.Sqrt(p.x * p.x + p.z * p.z) + 1e-5f, c = p.z / q, n = p.x / q, f = c > 0 ? (float)Sure.Pow(c, 1.4) : 0, b = c < 0 ? (float)Sure.Pow(-c, 1.4) : 0, r = n > 0 ? (float)Sure.Pow(n, 1.6) : 0, l = n < 0 ? (float)Sure.Pow(-n, 1.6) : 0, all = f + b + r + l, down = Soft01((0.60f - p.y) / 0.16f), low = Soft01((0.36f - p.y) / 0.20f); pull[Hips] = (1 - down) * h; down *= h / all; pull[Front] = f * down * (1 - low); pull[Front2] = f * down * low; pull[Back] = b * down * (1 - low); pull[Back2] = b * down * low; pull[SideR] = r * down; pull[SideL] = l * down;
            });
            public void OnShoulder(int from, float m) => Shouldered(S, from, m > 0 ? RArm : LArm, M(Arm, m)); public void OnBone(int from, int bone) => S.Rebind(from, (p, pull) => pull[bone] = 1);
            public void OnCapelet(int from, float y) => S.Rebind(from, (q, pull) => { float down = Mathf.Clamp01((y - q.y) / 0.05f), t = 0.80f * Soft01((Math.Abs(q.x) - 0.060f * F.Sh) / 0.085f) * down * (1 - 0.45f * Soft01((-0.005f - q.z) / 0.07f)); pull[Chest] = 1 - t; pull[q.x > 0 ? RArm : LArm] = t; });
            public void OnCape(int from, float length) => S.Rebind(from, (p, pull) =>
            {
                float v = Mathf.Clamp01((0.838f - p.y) / length), a = Mathf.Clamp(p.x / Mathf.Lerp(0.116f * Sh, 0.2f, v), -1, 1), side = Mathf.Clamp01(Math.Abs(a) * 1.25f - 0.15f); int far = a > 0 ? CapeR : CapeL; void Row(int i, float w) { pull[Cape + i] += w * (1 - side); pull[far + i] += w * side; } if (v < 0.14f) { float t = v / 0.14f; pull[Chest] = 1 - t; Row(0, t); } else if (v < 0.48f) { float t = (v - 0.14f) / 0.34f; Row(0, 1 - t); Row(1, t); } else { float t = Mathf.Clamp01((v - 0.48f) / 0.36f); Row(1, 1 - t); Row(2, t); }
            });
            /// <summary>Hangs from a forearm.</summary>
            public void OnSleeve(int from, float m) { int A = m > 0 ? RArm : LArm; S.Rebind(from, (p, pull) => { float x = Math.Abs(p.x), t = Soft01((x - Elbow.x + 0.012f) / 0.03f), along = Mathf.Clamp01((x - Elbow.x) / (Hand.x - Elbow.x)), drop = Mathf.Lerp(Elbow.y, Hand.y, along) - p.y; float deep = Soft01((drop - 0.024f) / 0.12f); /* its depth lags behind: rigid on the hand it would point like a blade */ pull[Chest] = 0.46f * deep; pull[A + 1] = t * (1 - 0.58f * deep); pull[A] = Math.Max(0, 1 - pull[Chest] - pull[A + 1]); }); }

            /// <summary>A great round of cloth over shoulders and arms that comes down before and behind.</summary>
            public void OnRound(int from, float y) => S.Rebind(from, (q, pull) => { float down = Mathf.Clamp01((y - q.y) / 0.05f), arm = 0.74f * Soft01((Math.Abs(q.x) - 0.060f * Sh) / 0.085f) * down * Soft01((q.y - 0.42f) / 0.18f), low = Soft01((0.61f - q.y) / 0.22f), deep = Soft01((0.35f - q.y) / 0.2f); bool back = q.z < 0; pull[q.x > 0 ? RArm : LArm] = arm; pull[back ? Back : Front] = low * (1 - arm) * 0.8f * (1 - 0.4f * deep); pull[back ? Back2 : Front2] = low * (1 - arm) * 0.32f * deep; pull[Hips] = low * (1 - arm) * 0.2f; pull[Chest] = (1 - low) * (1 - arm); });

            // ---- cloth that hangs
            /// <summary>A skirt over the robe, from the belt.</summary>
            public Drape Skirts(string name, float top, float length, float full, int folds, float open = 0, int nu = 84, int nv = 26, float seed = 0, float gather = 0.0004f) { var d = Hanging(F, "ro" + name, top, length, full, nu, nv, folds, open, Seed + seed, Coat, 1.13f, null, gather); if (length > 0.34f) { Outer = d; outer = name; } return d; }
            /// <summary>A capelet round the shoulders. lift: how much it lies over what is there.</summary>
            public Drape Capes(string name, float y, float length, float full, Vector2 neck, float lift, int nu = 84, int nv = 17)
            {
                bool own = name != "cowl"; float seed = P.Seed % 3; if (own && Hooded) { lift += 0.012f; neck += new Vector2(0.016f, 0.016f); } Vector3 Start(float u, float v) { double a = u * Tau; float k = (float)Sure.Pow(v, 0.72), rx = Mathf.Lerp(neck.x, 0.185f * Sh + lift, k), rz = Mathf.Lerp(neck.y, 0.135f + lift, k), o = 0.012f * k * Ripple(a, 8, seed); return V((float)Math.Sin(a) * (rx + o), y + 0.012f * (1 - v) - length * 0.62f * k * k, -0.012f + (float)Math.Cos(a) * (rz + o)); }
                float ring = (float)Math.PI * (neck.x + neck.y); return Drape.Of(FormattableString.Invariant($"{(own ? "ro" : "")}{name}{F.Key}{neck.x:F3}/{y:F3}/{length:F3}/{full:F2}/{seed}{(own ? $"/{lift:F3}/{nu}" : "")}"), nu, nv, true, Start, v => Mathf.Lerp(ring * 1.02f, full, (float)Sure.Pow(v, 0.80)), length, Wider(F.Body, 0.0125f + lift), (j, n) => j == 0, 0.35f, 130, (int)seed + 40);
            }
            /// <summary>A cape down the back on the cape's own chains of bones: how long it is, how wide at the collar and at the hem. round: how far its collar comes to the front.</summary>
            public Drape Behind(string name, float length, float top = 0.36f, float full = 0.74f, float lift = 0, float round = 1.95f, int folds = 8, int nu = 50, int nv = 30)
            {
                float k = P.Seed % 3, more = (Hooded ? 0.013f : 0.005f) + lift, sh = Sh; Vector3 Start(float u, float v) { double a = round * (1 - 2 * u); var c = CapeTop(u, more, round); float q = (float)Sure.Pow(v, 0.7), o = 0.026f * q * Ripple(a, folds, k); float down = Math.Min(length * v, c.y - 0.008f), lies = length * v - down; /* what is too long lies on the floor behind */ return V(c.x * (1 + lies * 1.6f) + (float)Math.Sin(a) * (0.050f * q + o), c.y - down, Math.Min(c.z, Mathf.Lerp(c.z, -0.105f, Math.Min(1, v * 4))) - 0.055f * q - (float)Math.Cos(a) * o - lies * 0.92f); }
                var body = new List<Drape.Solid>(); void Add(Vector3 a, Vector3 b, float ra, float rb, float flat = 1) => body.Add(new Drape.Solid { A = a, B = b, Ra = ra + more, Rb = rb + more, Flat = flat }); Add(V(0, 0.77f, 0), V(0, 0.62f, 0), 0.102f * sh, 0.090f, 0.80f); Add(V(0, 0.60f, 0), V(0, 0.52f, -0.004f), 0.098f, 0.108f, 0.86f); Add(V(0, 0.52f, 0), V(0, 0.05f, 0), 0.118f, 0.134f, 0.90f); foreach (float m in new[] { -1f, 1 }) Add(V(m * 0.03f, 0.815f, -0.014f), V(m * 0.118f * sh, 0.795f, -0.010f), 0.044f, 0.054f);
                return Drape.Of(FormattableString.Invariant($"ro{name}{F.Key}{outer}/{sh:F2}/{length:F2}/{k}/{more:F3}/{top:F2}/{full:F2}/{round:F2}/{nu}"), nu, nv, false, Start, v => Mathf.Lerp(top, full, (float)Sure.Pow(v, 0.72)), length, body.ToArray(), (j, n) => j == 0, 0.20f, 140, P.Seed % 3 + 70, Outer);
            }
            public Vector3 CapeTop(float u, float more = 0, float round = 1.95f) { double a = round * (1 - 2 * u); return V((float)Math.Sin(a) * (0.098f * Sh + more), 0.846f + more * 0.6f - 0.018f * (float)(Math.Sin(a) * Math.Sin(a)), -0.020f - (float)Math.Cos(a) * (0.058f + more)); }

            // ---- cutting: a part of hung cloth between two lines, so hems can be torn, pointed, waved or cut to leaves
            public void Cut(int slot, Drape d, Func<float, float> high, Func<float, float> low, float off = 0, int nu = 0, int nv = 0, float u0 = 0, float u1 = 1, bool lining = false)
            {
                if (nu == 0) nu = d.Closed ? d.Nu : d.Nu - 1; if (nv == 0) nv = (d.Nv - 1) * 3 / 4; int f = Now; Vector2 Uv(float u, float t) { float x = Mathf.Lerp(u0, u1, u); return new Vector2(x, Mathf.Lerp(high == null ? 0 : high(x), low == null ? 1 : low(x), t)); }
                Sheet(slot, nu, nv, (u, t) => { var q = Uv(u, t); return d.At(q.x, q.y) + d.Normal(q.x, q.y) * (lining ? off * (1 - 0.88f * Mathf.Clamp01(d.Folds(q.x, q.y) * 1.6f)) : off); }, (u, t) => (0, 0, 0), (u, t) => { var q = Uv(u, t); float k = d.Folds(q.x, q.y); return Mathf.Clamp01((lining ? 0.55f : 1) * (0.90f + 0.32f * Math.Min(0.3f, k) + (k < 0 ? 0.22f * k : 0))); });
                for (int i = f; i < Now; i++) { var c = S.Corners[i]; int col = (i - f) % (nu + 1), row = (i - f) / (nu + 1); var q = Uv(col / (float)nu, row / (float)nv); var n = d.Normal(q.x, q.y); c.Normal = lining ? -n : n; c.Edge = (byte)Mathf.Clamp(128 + d.Folds(q.x, q.y) * 52, 40, 215); if (lining) c.U = 65535; S.Corners[i] = c; }
            }
            /// <summary>The same with another colour inside.</summary>
            public void Lined(int slot, int inside, Drape d, Func<float, float> high, Func<float, float> low, int nu, int nv, float off = 0, float under = 0.0042f) { int f = Now; Cut(slot, d, high, low, off, nu, nv); lined.Add((inside, under)); for (int i = f; i < Now; i++) { var c = S.Corners[i]; c.U = (ushort)(999 + lined.Count); S.Corners[i] = c; } }
            /// <summary>A hem's line: v by u. Rags of uneven length.</summary>
            public static Func<float, float> Rag(int n, float deep, int seed, float at = 1) => u => { float x = u * n, k = (float)Math.Floor(x), t = x - k; float H(float i) { double s = Math.Sin((((int)i % n + n) % n) * 12.9898 + seed * 78.233) * 43758.5453; return (float)(s - Math.Floor(s)); } return at - deep * (0.15f + 0.85f * Mathf.Lerp(H(k), H(k + 1), t)) - deep * 0.5f * (float)Math.Abs(((x * 2.6) % 1) - 0.5) * H(k + 7); };
            /// <summary>n points hanging down; round: 0 sharp to 1 scallops.</summary>
            public static Func<float, float> Points(int n, float deep, float round = 0, float at = 1) => u => { float t = u * n; t -= (float)Math.Floor(t); float s = Math.Abs(2 * t - 1); return at - deep * Mathf.Lerp(s, 1 - (float)Sure.Sqrt(Math.Max(0, 1 - s * s)), round); };
            public static Func<float, float> Waves(float n, float deep, float at = 1) => u => at - deep * (0.5f + 0.5f * Sn(u * n * Tau + 1.2 * Sn(u * n * Tau)));
            /// <summary>A line of the cloth: a rolled hem, a cord, a thread, a glowing vein.</summary>
            public void Line(int slot, Drape d, Func<float, Vector2> uv, int n, float r, float off = 0.0006f, bool sharp = false) => S.Loft(slot, Curve(sharp ? n : Math.Max(2, (int)(n * 0.72f)), t => { var q = uv(t); return d.At(q.x, q.y) + d.Normal(q.x, q.y) * off; }), t => Vector2.one * r, r < 0.0040f ? Statue.Edge4 : Statue.Circle6, Vector3.up, One(0), sharp, 165);
            public void Hem(int slot, Drape d, Func<float, float> low, int n, float r, float u0 = 0, float u1 = 1, float off = 0.0006f) => Line(slot, d, t => { float u = Mathf.Lerp(u0, u1, t); return new Vector2(u, low == null ? 1 : low(u)); }, n, r, off);

            // ---- sewing: flat work that follows the cloth it lies on. on: a place by how far it is to the right (as others see it) and up from the middle of the thing
            public Func<float, float, Vector3> Near(float a, float y, float off = 0.004f) { float r = Reach(a, y); return (x, h) => On(a - x / r, y + h, off); }
            public static Func<float, float, Vector3> Near(Drape d, float u, float v, float wide, float high, float off = 0.004f) => (x, h) => { float a = u - x / wide, b = Mathf.Clamp01(v - h / high); return d.At(a, b) + d.Normal(a, b) * off; };
            /// <summary>A patch with this outline, closed from its middle.</summary>
            public void Sew(int slot, Func<float, float, Vector3> on, Vector2[] o, float size, int fine = 2, float puff = 0, float turn = 0)
            {
                float c0 = Cs(turn), s0 = Sn(turn); int n = o.Length * fine, f = Now; Vector3 Of(Vector2 q) { float x = (q.x * c0 - q.y * s0) * size, y = (q.x * s0 + q.y * c0) * size; return on(x, y); } var n0 = Statue.Unit(Vector3.Cross(on(0, size * 0.3f) - on(0, -size * 0.3f), on(size * 0.3f, 0) - on(-size * 0.3f, 0)), Vector3.forward); var at = on(0, 0); if (n0.x * at.x + n0.z * at.z < 0) n0 = -n0;
                void Put(Vector3 q) => S.Corners.Add(new Corner { At = q, Normal = n0, Slot = (byte)slot, Open = 255, Edge = 150, Shade = 255, W0 = 255 }); Put(at + n0 * puff); for (int ring = 0; ring < 2; ring++) for (int i = 0; i < n; i++) { var q = Vector2.Lerp(o[i / fine], o[(i / fine + 1) % o.Length], i % fine / (float)fine) * (ring == 0 ? 0.55f : 1); Put(Of(q) + n0 * (ring == 0 ? puff * 0.7f : 0)); }
                bool flip = false; { var a = S.Corners[f + 1].At - at; var b = S.Corners[f + 1 + n / 3].At - at; flip = Vector3.Dot(Vector3.Cross(a, b), n0) > 0; } void Tri(int a, int b, int c) { S.Index.Add(a); if (flip) { S.Index.Add(c); S.Index.Add(b); } else { S.Index.Add(b); S.Index.Add(c); } }
                for (int i = 0; i < n; i++) { int j = (i + 1) % n; Tri(f, f + 1 + i, f + 1 + j); Tri(f + 1 + i, f + 1 + n + i, f + 1 + n + j); Tri(f + 1 + i, f + 1 + n + j, f + 1 + j); }
            }
            /// <summary>A line of thread, cord or light through points given in the same way.</summary>
            public void Stitch(int slot, Func<float, float, Vector3> on, IList<Vector2> path, float r, bool ring = false, int fine = 3) { int n = path.Count - (ring ? 0 : 1); if (n < 1) return; S.Loft(slot, Curve(Math.Max(2, n * fine), t => { float x = Math.Min(t * n, n - 0.0001f); int i = (int)x; var q = Vector2.Lerp(path[i], path[(i + 1) % path.Count], x - i); return on(q.x, q.y); }), t => Vector2.one * r, r < 0.0022f ? Statue.Edge4 : Statue.Circle6, Vector3.up, One(0), false, 165); }
            /// <summary>A panel before or behind: a stole, tabard, apron. wide: half its width along the way down.</summary>
            public void Panel(int slot, float x, Func<float, float> wide, float top, float low, float off = 0.005f, bool back = false, int nu = 6, int nv = 22, int rim = -1, float r = 0.0022f, Func<float, float> end = null)
            {
                Vector3 On(float u, float v) { float w = wide(v) * (2 * u - 1), y = Mathf.Lerp(top, low - (end == null ? 0 : end(u)), v); return At(x + w, y, off + 0.0012f * Sn(u * 8 + v * 6), back); } Sheet(slot, nu, nv, On, (u, v) => (0, 0, 0), (u, v) => 0.92f + 0.08f * Sn(u * 11 + v * 4)); if (rim < 0) return; foreach (float e in new[] { 0f, 1 }) S.Loft(rim, Curve(nv, t => On(e, t)), t => Vector2.one * r, Statue.Circle6, Vector3.right, One(0), false, 170); S.Loft(rim, Curve(nu * 2, t => On(t, 1)), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(0), false, 170);
            }
            /// <summary>A girdle, sash or band round the waist, or any band round the clothes. a0, a1: only so far round.</summary>
            public void Girdle(int slot, Func<float, float> high, Func<float, float> low, float off, int nu = 48, int nv = 4, float a0 = 0, float a1 = 6.28319f, float puff = 0.003f, int rim = -1, float r = 0.0020f)
            {
                Vector3 Of(float u, float v) { float a = Mathf.Lerp(a0, a1, u); return On(a, Mathf.Lerp(high(a), low(a), v), off + puff * Sn(v * Math.PI)); } Sheet(slot, nu, nv, Of, (u, v) => (0, 0, 0), (u, v) => 0.80f + 0.20f * Sn(v * Math.PI)); if (rim >= 0) foreach (float e in new[] { 0f, 1 }) S.Loft(rim, Curve(nu, t => Of(t, e)), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(0), false, 170);
            }
            /// <summary>A collar that stands round the neck, open in front by gap to each side; height and flare along the way round (0 the right edge, 0.5 behind, 1 the left).</summary>
            public Func<float, float, Vector3> Collar(int slot, float gap, Func<float, float> high, float flare, int lining = -1, int nu = 40, int nv = 6, int rim = -1, float r = 0.0026f, float at = 0, float curl = 0.3f)
            {
                float more = (Hooded ? 0.026f : 0) + at; Vector3 Of(float u, float v) { double a = gap + (Tau - 2 * gap) * u; float h = high(u) * (Hooded ? 0.80f : 1), o = more + flare * h * (float)Sure.Pow(v, 1 + curl * 2); return V((float)Math.Sin(a) * (0.057f + o), 0.826f + (Hooded ? 0.004f : 0) - 0.010f * (float)Math.Cos(a) + h * v, -0.010f + (float)Math.Cos(a) * (0.056f + o)); }
                Sheet(slot, nu, nv, Of, (u, v) => (Chest, Chest, 0), (u, v) => 0.82f + 0.18f * v); if (lining >= 0) { int f = Now; Sheet(lining, nu, nv, (u, v) => { var q = Of(u, v); double a = gap + (Tau - 2 * gap) * u; return q - V((float)Math.Sin(a), 0.1f * v, (float)Math.Cos(a)) * 0.0026f; }, (u, v) => (Chest, Chest, 0), (u, v) => 0.65f + 0.35f * v); } if (rim >= 0) S.Loft(rim, Curve(nu * 2, t => t < 0.12f ? Of(0, t / 0.12f) : t > 0.88f ? Of(1, (1 - t) / 0.12f) : Of((t - 0.12f) / 0.76f, 1)), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(Chest), false, 175); return Of;
            }
            /// <summary>A long sleeve that hangs from the forearm: where along it it begins and ends (0 elbow, 1 wrist), how deep it falls by the way along.</summary>
            public void Sleeves(int slot, float m, float t0, float t1, Func<float, float> deep, float wide = 0.036f, int trim = -1, int lining = -1, float r = 0.0026f)
            {
                int from = Now; var way = (M(Hand, m) - M(Elbow, m)).normalized; var side = Statue.Unit(Vector3.Cross(way, Vector3.up), Vector3.forward) * -m; Vector3 Of(float u, float v, float k) { float t = Mathf.Lerp(t0, t1, u), w = wide * (1 - 0.30f * v) * (float)Sure.Sqrt(Math.Max(0, 1 - v * v * v * v * v * v)) * k; return Fore(m, t) + side * (w * Sn(Math.Min(1, v * 1.15f) * 1.5708f + 0.10f)) * 1 + V(0, 0.028f * (1 - v) * (1 - v) - 0.82f * deep(u) * v, 0) + V(0, 0, 0.004f * Sn(u * 9) * v); }
                foreach (float k in new[] { -1f, 1 }) { Sheet(slot, 10, 12, (u, v) => Of(u, v, k), (u, v) => (0, 0, 0), (u, v) => 0.88f + 0.12f * Sn(u * 14)); if (lining >= 0) Sheet(lining, 4, 10, (u, v) => Of(0.86f + 0.13f * u, v, k * 0.90f), (u, v) => (0, 0, 0), (u, v) => 0.6f); if (trim >= 0) { S.Loft(trim, Curve(16, t => Of(1, t, k)), t => Vector2.one * r, Statue.Circle6, Vector3.right, One(0), false, 170); if (k > 0) S.Loft(trim, Curve(14, t => Of(t, 1, k)), t => Vector2.one * r, Statue.Circle6, Vector3.right, One(0), false, 170); } } OnSleeve(from, m);
            }
            /// <summary>A stiff cuff round the forearm.</summary>
            public void Cuff(int slot, float m, float t0, float t1, float r0, float r1, int rim = -1, Func<float, float> cut = null)
            {
                int F = m > 0 ? RFore : LFore; var a = Fore(m, t0); var b = Fore(m, t1); var t2 = Turn.Along(b - a, Vector3.forward); Vector3 Of(float u, float v) { float k = v * (cut == null ? 1 : cut(u)); return Vector3.Lerp(a, b, k) + t2 * V(Cs(u * Tau), 0, Sn(u * Tau)) * Mathf.Lerp(r0, r1, k); } Sheet(slot, 20, 5, Of, (u, v) => (F, F, 0), (u, v) => 0.8f + 0.2f * v); if (rim >= 0) S.Loft(rim, Curve(40, t => Of(t, 1)), t => Vector2.one * 0.0022f, Statue.Circle6, Vector3.up, One(F), false, 175);
            }

            // ---- fastening
            public void Dot(int slot, Vector3 at, float r, float high = 1, int bone = 0) => S.Loft(slot, new[] { at - V(0, r * high, 0), at - V(0, r * high * 0.6f, 0), at + V(0, r * high * 0.6f, 0), at + V(0, r * high, 0) }, t => Vector2.one * r * (t < 0.1f || t > 0.9f ? 0.25f : 0.86f), r < 0.004f ? Statue.Circle6 : Statue.Circle10, Vector3.right, One(bone), false, 175);
            /// <summary>A ball and a ring of few triangles.</summary>
            public void Bulb(int slot, Vector3 at, float r, float high = 1) => S.Loft(slot, Curve(7, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), r < 0.02f ? Statue.Circle10 : Statue.Circle(16), Vector3.right, One(0), false, 150);
            public void Hoop(int slot, Vector3 at, Vector3 axis, float radius, float thick, float flat = 1) { var t0 = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right); S.Loft(slot, Curve(radius < 0.015f ? 10 : radius < 0.05f ? 18 : 32, t => at + t0 * V(Cs(t * Tau) * radius, 0, Sn(t * Tau) * radius)), t => new Vector2(thick * flat, thick), radius < 0.015f ? Statue.Edge4 : Statue.Circle6, axis, One(0), false, 165); }
            /// <summary>A flat thing on the clothes, seen from outside: brooch, plaque, button.</summary>
            public void Badge(int slot, Vector3 at, Vector3 n, Vector2[] o, float size, float thick, float dome = 0) { n = n.normalized; var up = Statue.Unit(Vector3.up - n * n.y, Vector3.forward); var x = Vector3.Cross(up, n); Badge(slot, at, x, up, n, o, size, thick, dome); }
            public void Badge(int slot, Vector3 at, Vector3 x, Vector3 up, Vector3 n, Vector2[] o, float size, float thick, float dome = 0)
            {
                int f = Now, k = o.Length; Vector3 P3(Vector2 q, float z) => at + x * (q.x * size) + up * (q.y * size) + n * z; void Put(Vector3 q, Vector3 nn, byte e) => S.Corners.Add(new Corner { At = q, Normal = nn, Slot = (byte)slot, Open = 255, Edge = e, Shade = 255, W0 = 255 }); void Tri(int a, int b, int c, Vector3 way) { var o3 = Vector3.Cross(S.Corners[b].At - S.Corners[a].At, S.Corners[c].At - S.Corners[a].At); S.Index.Add(a); if (Vector3.Dot(o3, way) > 0) { S.Index.Add(c); S.Index.Add(b); } else { S.Index.Add(b); S.Index.Add(c); } }
                Put(P3(Vector2.zero, thick + dome), n, 140); foreach (var q in o) Put(P3(q * 0.93f, thick), Statue.Unit(n + (x * q.x + up * q.y) * (0.3f + dome / size), n), 170); foreach (var q in o) Put(P3(q, 0), Statue.Unit(x * q.x + up * q.y, n), 190); for (int i = 0; i < k; i++) { int j = (i + 1) % k; Tri(f, f + 1 + i, f + 1 + j, n); var w = x * (o[i].x + o[j].x) + up * (o[i].y + o[j].y); Tri(f + 1 + i, f + 1 + k + i, f + 1 + k + j, w + n); Tri(f + 1 + i, f + 1 + k + j, f + 1 + j, w + n); }
            }
            /// <summary>A cut stone in a rim.</summary>
            public void Jewel(int gem, int rim, Vector3 at, Vector3 n, float r, int sides = 8, float high = 0.75f) { n = n.normalized; var x = Statue.Unit(Vector3.Cross(Math.Abs(n.y) < 0.9f ? Vector3.up : Vector3.forward, n), Vector3.right); S.Loft(gem, new[] { at, at + n * (r * high * 0.5f), at + n * (r * high) }, t => Vector2.one * r * (t < 0.6f ? 1 : 0.55f), Statue.Circle(sides), x, One(0), true, 165); if (rim >= 0) { var y = Vector3.Cross(n, x); S.Loft(rim, Curve(sides * 2, t => at + n * (r * 0.12f) + (x * Cs(t * Tau) + y * Sn(t * Tau)) * (r * 1.12f)), t => Vector2.one * r * 0.20f, Statue.Circle6, n, One(0), false, 175); } }
            /// <summary>A thick soft edge of fur, or a roll of anything along a line.</summary>
            public void Roll(int slot, IList<Vector3> at, float r, float rough = 0.22f, int sides = 8) { float p = at.Count; S.Loft(slot, at, t => Vector2.one * r * (1 + rough * (0.6f * Sn(t * p * 2.1f) + 0.4f * Sn(t * p * 3.7f + 1))), Statue.Circle(sides), Vector3.up, One(0), false, 120); }
            public void Spike(int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, int sides = 6, bool sharp = false, int n = 5) => S.Loft(slot, Curve(n, t => at + way * (len * t) + bend * (len * t * t)), t => Vector2.one * r * (1.02f - t), Statue.Circle(sides), Math.Abs(way.normalized.y) < 0.8f ? Vector3.up : Vector3.right, One(0), sharp, 170);
            /// <summary>A crystal standing along way.</summary>
            public void Shard(int slot, Vector3 at, Vector3 way, float len, float r, int sides = 6) => S.Loft(slot, new[] { at - way * (len * 0.1f), at + way * (len * 0.12f), at + way * (len * 0.70f), at + way * len }, t => Vector2.one * r * (t < 0.2f ? 0.75f : t < 0.5f ? 1 : t < 0.8f ? 0.78f : 0.03f), Statue.Circle(sides), Math.Abs(way.y) < 0.8f ? Vector3.up : Vector3.right, One(0), true, 170);
            /// <summary>A feather or long leaf: from its quill along way, flat across normal, bending toward bend.</summary>
            public void Plume(int slot, Vector3 at, Vector3 way, Vector3 normal, Vector3 bend, float len, float wide, int nv = 5) { way = way.normalized; var x = Statue.Unit(Vector3.Cross(way, normal), Vector3.right); Sheet(slot, 2, nv, (u, v) => at + way * (len * v) + bend * (len * v * v) + x * ((u - 0.5f) * wide * Sn(0.35f + 2.6f * v)) + normal * (wide * 0.18f * (1 - 4 * (u - 0.5f) * (u - 0.5f))), (u, v) => (0, 0, 0), (u, v) => 0.72f + 0.28f * v); }
        }

        [ThreadStatic] private static HashSet<int> roLinedOf; private static HashSet<int> roLined => roLinedOf ?? (roLinedOf = new HashSet<int>()); // the slots of cloth with another colour inside, of the last one made on this thread
        /// <summary>Thins what is large and leaves what is small nearly as it was: pieces are told apart by which corners hang together.</summary>
        private static void RoThin(List<Corner> corners, List<int> index, int goal, float cloth, float small, HashSet<int> leave = null)
        {
            int n = corners.Count; var root = new int[n]; for (int i = 0; i < n; i++) root[i] = i; int Find(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; } for (int i = 0; i + 2 < index.Count; i += 3) { int a = Find(index[i]), b = Find(index[i + 1]), c = Find(index[i + 2]); root[b] = a; root[Find(c)] = a; }
            var lo = new Vector3[n]; var hi = new Vector3[n]; var many = new int[n]; for (int i = 0; i < n; i++) { lo[i] = Vector3.one * 9; hi[i] = -lo[i]; } for (int i = 0; i < n; i++) { int r = Find(i); lo[r] = Vector3.Min(lo[r], corners[i].At); hi[r] = Vector3.Max(hi[r], corners[i].At); many[r]++; } bool Large(int i) { int r = Find(i); return many[r] > 700; }
            var part = new[] { new List<Corner>(), new List<Corner>(), new List<Corner>() }; var tri = new[] { new List<int>(), new List<int>(), new List<int>() }; bool Left(int i) => leave != null && leave.Contains(corners[i].Slot); var to = new int[n]; for (int i = 0; i < n; i++) { int k = Left(i) ? 2 : Large(i) ? 0 : 1; to[i] = part[k].Count; part[k].Add(corners[i]); } for (int i = 0; i + 2 < index.Count; i += 3) { int k = Left(index[i]) ? 2 : Large(index[i]) ? 0 : 1; for (int j = 0; j < 3; j++) tri[k].Add(to[index[i + j]]); }
            corners.Clear(); index.Clear(); for (int k = 0; k < 3; k++) { if (tri[k].Count == 0) continue; if (k < 2) RotfReborn.World3D.Thin.Out(part[k], tri[k], part[k].Count, tri[k].Count, k == 0 ? goal : 600, k == 0 ? cloth : small, null, k == 0, null); int f = corners.Count; corners.AddRange(part[k]); foreach (int i in tri[k]) index.Add(f + i); }
        }

        // ---- outlines
        private static Vector2[] RoStar(int n, float inner, float turn = 0) { var o = new Vector2[n * 2]; for (int i = 0; i < o.Length; i++) { double a = Math.PI / 2 + turn + i * Math.PI / n; o[i] = new Vector2((float)Math.Cos(a), (float)Math.Sin(a)) * ((i & 1) == 0 ? 1 : inner); } return o; }
        private static readonly Vector2[] RoRound = Statue.Circle(14), RoDiamond = { new Vector2(0, 1), new Vector2(-0.62f, 0), new Vector2(0, -1), new Vector2(0.62f, 0) }, RoHeart = RoPath(16, t => new Vector2(0.95f * (float)Sure.Pow(Math.Sin(t), 3), (13 * Cs(t) - 5 * Cs(2 * t) - 2 * Cs(3 * t) - Cs(4 * t)) / 16f + 0.1f)), RoDrop = RoPath(12, t => new Vector2(0.62f * Sn(t) * (float)Sure.Pow(Math.Sin(t / 2), 1.3), Cs(t))), RoCross = { new Vector2(0.20f, 1), new Vector2(-0.20f, 1), new Vector2(-0.20f, 0.42f), new Vector2(-0.66f, 0.42f), new Vector2(-0.66f, 0.06f), new Vector2(-0.20f, 0.06f), new Vector2(-0.20f, -1), new Vector2(0.20f, -1), new Vector2(0.20f, 0.06f), new Vector2(0.66f, 0.06f), new Vector2(0.66f, 0.42f), new Vector2(0.20f, 0.42f) };
        private static Vector2[] RoPath(int n, Func<float, Vector2> f) { var o = new Vector2[n]; for (int i = 0; i < n; i++) o[i] = f(i * 6.28319f / n); return o; }
        private static readonly Vector2[] RoSquare = { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) }, RoHex = Statue.Circle(6);

        // ---- what it makes of the clothes
        /// <summary>The robe's own colours for the common cut under it; dyes still reach them. hood: what a hood or mantle becomes that the class wears anyway.</summary>
        private static void RoCloth(Person p, int top, int trim, int hood, int belt = 0x3A2618, int metal = 0x8A8E96, int rich = 1, int legs = 0x2A2622, int boots = 0x2E241C)
        {
            Swatch C(int rgb, Swatch own) => new Swatch { Color = Read.Plain(rgb).Color, Count = 1, Dye = own.Dye ?? own.At }; p.Top = C(top, p.Top); p.Trim = C(trim, p.Trim); if (p.Hat == Hat.Hood || p.Hat == Hat.Cowl || p.Hat == Hat.None || p.Hat == Hat.Band) p.Cap = C(hood, p.Cap); p.Belt = Read.Plain(belt); p.Metal = Read.Plain(metal); p.Legs = Read.Plain(legs); p.Boots = Read.Plain(boots); p.CapeColor = C(top, p.CapeColor); p.Rich = rich; p.Plain = true; p.Mantle = p.Cape = false; p.Weave = null;
        }

        // ---- on a stand
        /// <summary>The robe on nobody, over a stand: the same clothes and pieces as on a body, its arms held out a little, turned to face the viewer. A post, a neck and feet carry it.</summary>
        private static void RoStand(Forge g, Stuff what = Stuff.Wood, int rgb = 0x4A3020, int foot = 3, Hat hat = Hat.None)
        {
            const float size = 0.64f; var plain = Read.Plain(0x3A3430); var p = new Person { Job = "Stand", Seed = 4, Face = Face.None, Hat = hat, Dress = Dress.Robe, Skin = plain, Hair = plain, Cap = plain, Top = plain, Trim = plain, Belt = plain, Legs = plain, Boots = plain, Metal = plain, Rich = 1 }; var gear = new Gear { Slot = 14, Tier = g.Tier, Name = g.Name, Picture = g.F }; Clothe(p, gear); bool robe = p.Dress == Dress.Robe; roLined.Clear(); var st = Human(p); int slots = g.K.Slots.Count; foreach (var s in st.Slots) { var q = s; q.Pixels = q.Dye = null; g.K.Slots.Add(q); }
            bool Gone(Corner c) => c.Slot == 0 || c.B0 == RHand || c.B0 == LHand || c.B0 == Weapon || c.B0 == Off || c.B0 == RFoot || c.B0 == LFoot || robe && c.B0 >= RThigh && c.B0 <= LFoot; var corners = new List<Corner>(); var index = new List<int>(); var map = new int[st.Corners.Count]; for (int i = 0; i + 2 < st.Index.Count; i += 3) { if (Gone(st.Corners[st.Index[i]]) || Gone(st.Corners[st.Index[i + 1]]) || Gone(st.Corners[st.Index[i + 2]])) continue; for (int k = 0; k < 3; k++) { int j = st.Index[i + k]; if (map[j] == 0) { corners.Add(st.Corners[j]); map[j] = corners.Count; } index.Add(map[j] - 1); } }
            for (int i = 0; i < corners.Count; i++) { var c = corners[i]; c.At = V(-c.At.x, c.At.y - 0.45f, -c.At.z) * size; c.Normal = V(-c.Normal.x, c.Normal.y, -c.Normal.z); c.Slot = (byte)(c.Slot + slots); c.B0 = c.B1 = c.B2 = c.B3 = c.W1 = c.W2 = c.W3 = 0; c.W0 = 255; corners[i] = c; }
            RoThin(corners, index, g.Fine ? 6500 : 2200, size * (g.Fine ? 0.0004f : 0.0014f), size * (g.Fine ? 0.00040f : 0.0010f), roLined); g.S.Extra.AddRange(corners); g.S.ExtraIndex.AddRange(index);
            int wood = g.Mat(what, rgb), dark = g.Mat(Stuff.Cloth, 0x0C0A0C); float Y(float y) => (y - 0.45f) * size; g.Tube(wood, V(0, Y(-0.055f), 0), V(0, Y(0.30f), 0), 0.0085f, 0.0075f, 10); g.Gem(wood, V(0, Y(0.045f), 0), 0.0135f, 0.020f, 10); for (int i = 0; i < foot; i++) { float a = (i + 0.5f) * (float)Tau / foot; var d = V(Sn(a), 0, -Cs(a)); g.Tube(wood, g.Way(8, t => V(0, Y(0.020f), 0) + d * (0.078f * t) - V(0, 0.040f * t * t - 0.012f * Sn(t * 3.14f), 0)), t => 0.0075f - 0.002f * t, 8); g.Gem(wood, V(0, Y(0.020f) - 0.040f, 0) + d * 0.080f, 0.0085f, 0.015f, 8); }
            if (hat == Hat.None) { g.Tube(dark, new[] { V(0, Y(0.78f), 0.004f), V(0, Y(0.815f), 0.005f), V(0, Y(0.832f), 0.006f) }, t => 0.030f - 0.002f * t, 14); g.Tube(wood, g.Way(10, t => V(0, Y(0.825f) + 0.052f * t, 0.006f)), t => t < 0.15f ? 0.0215f : 0.0125f + 0.0100f * Sn(Sure.Pow(Mathf.Clamp01((t - 0.2f) / 0.8f), 0.8) * 3.0f), 14); }
        }
    }
}
