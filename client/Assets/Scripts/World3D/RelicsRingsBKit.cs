using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The jeweller's bench for rings and accessories: closed bands, cut stones, claws, chains, plates of any outline, and places on a body. All of it only adds to the Forge; every name starts with Rb.
    // A ring stands upright round 0: its hole along z, its stone up (y), its face toward -z. A band's middle radius is about 0.042.
    public static partial class Sculptor
    {
        internal sealed partial class Forge
        {
            // ---- corners and faces

            private int RbNew(Vector3 at, Vector3 n, int slot, byte edge, float shade = 1) { S.Corners.Add(new Corner { At = at, Normal = n, Slot = (byte)slot, Open = 255, Edge = edge, Shade = (byte)(Mathf.Clamp01(shade) * 255), B0 = (byte)Bone, W0 = 255 }); return S.Corners.Count - 1; }
            /// <summary>A flat many-sided face; corners in order round o, which looks outward.</summary>
            private void RbFacet(int slot, IList<Vector3> p, Vector3 o, byte edge = 175) { int f = S.Corners.Count; for (int i = 0; i < p.Count; i++) RbNew(p[i], o, slot, edge); for (int i = 1; i + 1 < p.Count; i++) { S.Index.Add(f); S.Index.Add(f + i + 1); S.Index.Add(f + i); } }
            /// <summary>A surface over u and v (0 to 1), seen from outside, which is where du x dv points. wrap: it closes on itself. flat: every face for itself.</summary>
            public void RbSkin(int slot, int nu, int nv, Func<float, float, Vector3> at, bool wrapU = false, bool wrapV = false, bool flat = false, byte edge = 140, Func<float, float, float> shade = null)
            {
                nu = Math.Max(3, (int)(nu / C)); nv = Math.Max(1, (int)(nv / C)); int w = nu + 1, h = nv + 1; var p = new Vector3[w * h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) p[j * w + i] = at(wrapU && i == nu ? 0 : i / (float)nu, wrapV && j == nv ? 0 : j / (float)nv); float Shade(int i, int j) => shade == null ? 1 : shade(i / (float)nu, j / (float)nv);
                if (flat) { for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { Vector3 a = p[j * w + i], b = p[j * w + i + 1], c = p[(j + 1) * w + i + 1], d = p[(j + 1) * w + i], o = Vector3.Cross(b - a + c - d, d - a + c - b); if (o.sqrMagnitude < 1e-22f) continue; o = Statue.Unit(o, Vector3.up); int f = RbNew(a, o, slot, edge, Shade(i, j)); RbNew(b, o, slot, edge, Shade(i + 1, j)); RbNew(c, o, slot, edge, Shade(i + 1, j + 1)); RbNew(d, o, slot, edge, Shade(i, j + 1)); RbQuad(f, f + 1, f + 2, f + 3); } return; }
                int first = S.Corners.Count; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
                {
                    int l = i > 0 ? i - 1 : wrapU ? nu - 1 : 0, r = i < nu ? i + 1 : wrapU ? 1 : nu, b = j > 0 ? j - 1 : wrapV ? nv - 1 : 0, t = j < nv ? j + 1 : wrapV ? 1 : nv; var o = Vector3.Cross(p[j * w + r] - p[j * w + l], p[t * w + i] - p[b * w + i]);
                    if (o.sqrMagnitude < 1e-22f) { int jj = j == 0 ? Math.Min(1, nv) : j == nv ? Math.Max(0, nv - 1) : j; o = Vector3.Cross(p[jj * w + r] - p[jj * w + l], p[Math.Min(nv, jj + 1) * w + i] - p[Math.Max(0, jj - 1) * w + i]); } RbNew(p[j * w + i], Statue.Unit(o, Vector3.up), slot, edge, Shade(i, j));
                }
                for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) RbQuad(first + j * w + i, first + j * w + i + 1, first + (j + 1) * w + i + 1, first + (j + 1) * w + i);
            }
            private void RbQuad(int a, int b, int c, int d) { S.Index.Add(a); S.Index.Add(c); S.Index.Add(b); S.Index.Add(a); S.Index.Add(d); S.Index.Add(c); }

            /// <summary>Makes something and then turns, scales and moves all of it: y up and z back become the turn's.</summary>
            public void RbIn(Vector3 at, Turn turn, float scale, Action make)
            {
                int corner = S.Corners.Count, part = S.Parts.Count; make(); Vector3 P(Vector3 v) => at + turn * (v * scale);
                for (int i = corner; i < S.Corners.Count; i++) { var c = S.Corners[i]; c.At = P(c.At); c.Normal = turn * c.Normal; S.Corners[i] = c; }
                for (int k = part; k < S.Parts.Count; k++) { var q = S.Parts[k]; q.Cell *= scale; q.Rough *= scale; q.RoughSize /= scale; for (int i = 0; i < q.Lumps.Count; i++) { var l = q.Lumps[i]; bool cone = l.Kind == Lump.Kinds.Cone; l.A = P(l.A); if (cone) { l.B = P(l.B); l.X = turn * l.X; } else { l.X = turn * l.X; l.Y = turn * l.Y; l.Z = turn * l.Z; l.Size *= scale; } l.Ra *= scale; l.Rb *= scale; l.Round *= scale; l.K *= scale; if (l.Kind == Lump.Kinds.Box) l.Deep *= scale; q.Lumps[i] = l; } }
            }
            /// <summary>A turn whose face (-z) looks along look, with its y as near to up as can be.</summary>
            public static Turn RbLook(Vector3 look, Vector3 up) { look = Statue.Unit(look, Vector3.back); var y = up - look * Vector3.Dot(up, look); if (y.sqrMagnitude < 1e-8f) y = Math.Abs(look.y) < 0.9f ? Vector3.up : Vector3.forward; y = Statue.Unit(y - look * Vector3.Dot(y, look), Vector3.up); return new Turn(Vector3.Cross(y, -look), y, -look); }
            /// <summary>A turn whose y points along way.</summary>
            public static Turn RbUp(Vector3 way) => Turn.Along(way, Math.Abs(way.normalized.z) < 0.9f ? Vector3.forward : Vector3.up);

            // ---- bands

            // a band's section: x along the hole, y outward
            public static readonly Vector2[] RbFlat = { new Vector2(1, -0.6f), new Vector2(1, 0.45f), new Vector2(0.78f, 1), new Vector2(-0.78f, 1), new Vector2(-1, 0.45f), new Vector2(-1, -0.6f), new Vector2(-0.6f, -1), new Vector2(0.6f, -1) }, RbKnife = { new Vector2(1, -0.7f), new Vector2(0.9f, -0.1f), new Vector2(0, 1), new Vector2(-0.9f, -0.1f), new Vector2(-1, -0.7f), new Vector2(0, -1) }, RbDee = RbHalf(), RbRound = Statue.Circle(12), RbSlabs = { new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1) }, RbGroove = { new Vector2(1, -0.8f), new Vector2(1, 0.8f), new Vector2(0.8f, 1), new Vector2(0.55f, 1), new Vector2(0.45f, 0.45f), new Vector2(-0.45f, 0.45f), new Vector2(-0.55f, 1), new Vector2(-0.8f, 1), new Vector2(-1, 0.8f), new Vector2(-1, -0.8f), new Vector2(-0.7f, -1), new Vector2(0.7f, -1) };
            private static Vector2[] RbHalf() { var o = new List<Vector2>(); for (int i = 0; i <= 8; i++) { float a = i / 8f * Tau / 2; o.Add(new Vector2(Cs(a), -0.35f + 1.35f * Sn(a))); } o.Add(new Vector2(-0.8f, -1)); o.Add(new Vector2(0.8f, -1)); return o.ToArray(); }
            /// <summary>Where the band is at a turn a (radians; 0 the right, a quarter the top), out from its middle line and along the hole.</summary>
            public static Vector3 RbAt(float a, float r, float z = 0) => V(Cs(a) * r, Sn(a) * r, z);
            public const float RbTop = 1.5708f;
            /// <summary>A closed band round the z axis. r: its middle radius, wide and thick: half its size along the hole and outward, all by the angle; sway: how far it leaves its plane; twist: turns of its section, whole ones.</summary>
            public void RbBand(int slot, Func<float, float> r, Func<float, float> wide, Func<float, float> thick, Vector2[] section = null, bool flat = false, Func<float, float> sway = null, int n = 72, float twist = 0, byte edge = 160)
            {
                section = section ?? RbDee; int m = section.Length; int k = Math.Max(14, (int)(n / C)); var ring = new Vector3[k * m]; for (int i = 0; i < k; i++) { float a = i * Tau / k - RbTop, R = r(a), w = wide(a), h = thick(a), q = twist * i * Tau / k, c = Cs(q), s = Sn(q), z = sway == null ? 0 : sway(a); var o = V(Cs(a), Sn(a), 0); for (int j = 0; j < m; j++) { float x = section[j].x * w, y = section[j].y * h; ring[i * m + j] = o * (R + x * s + y * c) + V(0, 0, z + x * c - y * s); } }
                RbTubeOf(slot, ring, k, m, true, flat, edge);
            }
            public void RbBand(int slot, float r, float wide, float thick, Vector2[] section = null, bool flat = false, int n = 72) => RbBand(slot, a => r, a => wide, a => thick, section, flat, null, n);
            /// <summary>Corners in rings of m, wound into a hose; closed: the last ring meets the first.</summary>
            private void RbTubeOf(int slot, Vector3[] p, int k, int m, bool closed, bool flat, byte edge)
            {
                int f = S.Corners.Count; if (!flat) for (int i = 0; i < k; i++) for (int j = 0; j < m; j++) { var o = Vector3.Cross(p[i * m + (j + 1) % m] - p[i * m + (j + m - 1) % m], p[(closed ? (i + 1) % k : Math.Min(k - 1, i + 1)) * m + j] - p[(closed ? (i + k - 1) % k : Math.Max(0, i - 1)) * m + j]); RbNew(p[i * m + j], Statue.Unit(o, Vector3.up), slot, edge); }
                for (int i = 0; i < (closed ? k : k - 1); i++) for (int j = 0; j < m; j++) { int i1 = (i + 1) % k, j1 = (j + 1) % m, a = i * m + j, b = i * m + j1, c = i1 * m + j1, d = i1 * m + j; if (!flat) { RbQuad(f + a, f + b, f + c, f + d); continue; } var o = Vector3.Cross(p[b] - p[a] + p[c] - p[d], p[d] - p[a] + p[c] - p[b]); if (o.sqrMagnitude < 1e-22f) continue; RbFacet(slot, new[] { p[a], p[b], p[c], p[d] }, Statue.Unit(o, Vector3.up), edge); }
            }
            /// <summary>Any closed or open line as a round hose, the same on both ends.</summary>
            public void RbHose(int slot, Func<float, Vector3> way, Func<float, float> r, int n, int sides = 9, bool closed = false, byte edge = 145)
            {
                n = Math.Max(closed ? 8 : 3, (int)(n / C)); sides = Math.Max(sides < 5 || C > 2.3f ? 4 : 5, C > 2.3f ? sides / 2 : C > 1.5f ? sides * 2 / 3 : sides); int k = closed ? n : n + 1; var p = new Vector3[k * sides]; Vector3 At(int i) => way(closed ? (i % n + n) % n / (float)n : Mathf.Clamp01(i / (float)n)); var x = Vector3.zero; for (int i = 0; i < k; i++) { var c = At(i); var d = Statue.Unit(At(i + 1) - At(i - 1), Vector3.up); if (i == 0) x = Vector3.Cross(d, Math.Abs(d.y) < 0.9f ? Vector3.up : Vector3.right); x = Statue.Unit(x - d * Vector3.Dot(x, d), Math.Abs(d.x) < 0.9f ? Vector3.right : Vector3.up); var y = Vector3.Cross(d, x); float q = r(i / (float)n); for (int j = 0; j < sides; j++) p[i * sides + j] = c + x * (Cs(j * Tau / sides) * q) + y * (Sn(j * Tau / sides) * q); }
                RbTubeOf(slot, p, k, sides, closed, false, edge); if (closed) return; foreach (int e in new[] { 0, k - 1 }) { var d = Statue.Unit(e == 0 ? p[0] - p[sides] + p[sides / 2] - p[sides + sides / 2] : p[e * sides] - p[(e - 1) * sides] + p[e * sides + sides / 2] - p[(e - 1) * sides + sides / 2], Vector3.up); var l = new List<Vector3>(); for (int j = 0; j < sides; j++) l.Add(p[e * sides + (e == 0 ? sides - 1 - j : j)]); RbFacet(slot, l, d, edge); }
            }
            /// <summary>A smooth line through places.</summary>
            public static Vector3 RbThrough(IList<Vector3> k, float t) { float q = Mathf.Clamp01(t) * (k.Count - 1); int i = Math.Min(k.Count - 2, (int)q); float f = q - i; Vector3 a = k[Math.Max(0, i - 1)], b = k[i], c = k[i + 1], d = k[Math.Min(k.Count - 1, i + 2)]; return (b * 2 + (c - a) * f + (a * 2 - b * 5 + c * 4 - d) * (f * f) + (b * 3 - a - c * 3 + d) * (f * f * f)) * 0.5f; }
            public void RbLine(int slot, Func<float, float> r, int sides, params Vector3[] k) => RbHose(slot, t => RbThrough(k, t), r, Math.Max(4, (k.Length - 1) * 6), sides);
            /// <summary>Strands wound round each other into a band.</summary>
            public void RbTwist(int[] slots, float R, float off, float thick, int turns, float flat = 1) { for (int i = 0; i < slots.Length; i++) { float p = i * Tau / slots.Length; RbHose(slots[i], t => { float a = t * Tau - RbTop, q = p + t * turns * Tau; return RbAt(a, R + off * Cs(q) * flat, off * Sn(q)); }, t => thick, 26 * Math.Max(3, turns / 2), 8, true); } }

            // ---- stones

            /// <summary>A stone's colours: its facets do not all catch the same light.</summary>
            public int[] RbStone(int rgb, float glow = 0.25f, float light = 1) { int Mix(int a, int b, float t) { int o = 0; for (int s = 0; s < 24; s += 8) o |= (int)Mathf.Lerp(a >> s & 255, b >> s & 255, t) << s; return o; } return new[] { Mat(Stuff.Crystal, rgb, light, glow), Mat(Stuff.Crystal, rgb, light * 0.62f, glow * 0.55f), Mat(Stuff.Crystal, Mix(rgb, 0xFFFFFF, 0.13f), light * 1.15f, glow * 1.25f), Mat(Stuff.Crystal, rgb, light * 0.82f, glow * 0.8f) }; }
            /// <summary>The least body round some points, with flat faces: cut stones, crystals, shards, rocks. Up to about 45 points.</summary>
            public void RbHull(int[] slots, IList<Vector3> p, byte edge = 178)
            {
                int n = p.Count; Vector3 lo = p[0], hi = p[0], mid = Vector3.zero; foreach (var q in p) { lo = Vector3.Min(lo, q); hi = Vector3.Max(hi, q); mid += q / n; } float big = (hi - lo).magnitude, eps = big * 2e-4f; var seen = new List<Vector4>(); int face = 0;
                for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) for (int k = j + 1; k < n; k++)
                {
                    var o = Vector3.Cross(p[j] - p[i], p[k] - p[i]); if (o.sqrMagnitude < big * big * big * big * 1e-9f) continue; o = Statue.Unit(o, Vector3.up); float d = Vector3.Dot(o, p[i]); if (Vector3.Dot(o, mid) > d) { o = -o; d = -d; } bool good = true; for (int q = 0; q < n && good; q++) good = Vector3.Dot(o, p[q]) <= d + eps; if (!good) continue; foreach (var s in seen) if (s.x * o.x + s.y * o.y + s.z * o.z > 0.99995f && Math.Abs(s.w - d) < eps * 2) { good = false; break; } if (!good) continue; seen.Add(new Vector4(o.x, o.y, o.z, d));
                    var on = new List<Vector3>(); foreach (var q in p) if (Math.Abs(Vector3.Dot(o, q) - d) <= eps * 1.5f) on.Add(q); var c = Vector3.zero; foreach (var q in on) c += q / on.Count; var x = Statue.Unit(on[0] - c, Vector3.right); var y = Vector3.Cross(o, x); on.Sort((a, b) => Math.Atan2(Vector3.Dot(a - c, y), Vector3.Dot(a - c, x)).CompareTo(Math.Atan2(Vector3.Dot(b - c, y), Vector3.Dot(b - c, x)))); int pick = (int)(Math.Abs(o.x * 7.3f + o.y * 3.1f + o.z * 5.7f + face++ * 0.37f) * 3) % slots.Length; RbFacet(slots[pick], on, o, edge);
                }
            }
            /// <summary>A cut stone: y is its axis, its table up. outline: how far its girdle reaches by the angle; sides: of its girdle; h: crown and pavilion together.</summary>
            public void RbCut(int[] slots, Vector3 at, Vector3 up, float r, float h, int sides = 8, Func<float, float> outline = null, float table = 0.56f, bool step = false)
            {
                if (C > 1.5f && sides > 6) sides = Math.Max(6, sides * 3 / 4); outline = outline ?? (a => 1); var l = new List<Vector3>(); void Row(float y, float k, float turn, int many) { for (int i = 0; i < many; i++) { float a = (i + turn) * Tau / many, q = r * k * outline(a); l.Add(V(Cs(a) * q, y * h, Sn(a) * q)); } }
                if (step) { Row(0.40f, table, 0.5f, sides); Row(0.26f, (table + 1) * 0.5f + 0.06f, 0.5f, sides); Row(0.06f, 1, 0.5f, sides); Row(-0.04f, 1, 0.5f, sides); Row(-0.40f, 0.62f, 0.5f, sides); Row(-0.60f, 0.12f, 0.5f, sides); } else { Row(0.40f, table, 0.5f, sides); Row(0.25f, (table + 1) * 0.52f + 0.03f, 0, sides); Row(0.05f, 1, 0.5f, sides); Row(-0.03f, 1, 0.5f, sides); Row(-0.34f, 0.60f, 0, sides); l.Add(V(0, -0.60f * h, 0)); }
                RbIn(at, RbUp(up), 1, () => RbHull(slots, l));
            }
            // outlines of stones, by the angle; z is the front
            public static Func<float, float> RbOval(float x, float z, float power = 2) => a => 1 / (float)Math.Pow(Math.Pow(Math.Abs(Cs(a)) / x, power) + Math.Pow(Math.Abs(Sn(a)) / z, power), 1 / power);
            public static Func<float, float> RbDrop(float narrow = 0.55f) => a => 1 / (float)Math.Sqrt(Cs(a) * Cs(a) + Sn(a) * Sn(a) / (Sn(a) > 0 ? 2.6f : 1)) * (Sn(a) > 0 ? 1 - (1 - narrow) * (float)Math.Pow(Math.Abs(Cs(a)) * Sn(a) * 2, 2) : 1);
            /// <summary>A crystal as it grew: six-sided, pointed.</summary>
            public void RbSpar(int[] slots, Vector3 at, Vector3 way, float len, float r, int sides = 6, float point = 0.3f, float foot = 0.8f) { var l = new List<Vector3>(); for (int i = 0; i < sides; i++) { float a = i * Tau / sides, k = Rnd(0.86f, 1.12f); l.Add(V(Cs(a) * r * foot, 0, Sn(a) * r * foot)); l.Add(V(Cs(a) * r * k, len * (1 - point) * Rnd(0.90f, 1.06f), Sn(a) * r * k)); } l.Add(V(r * Rnd(-0.3f, 0.3f), len, r * Rnd(-0.3f, 0.3f))); RbIn(at, RbUp(way), 1, () => RbHull(slots, l)); }
            /// <summary>A broken lump: points on an egg, none like another.</summary>
            public void RbRough(int[] slots, Vector3 at, Vector3 size, int n, float wild = 0.18f) { var l = new List<Vector3>(); for (int i = 0; i < n; i++) { float y = 1 - 2 * (i + 0.5f) / n, q = (float)Math.Sqrt(1 - y * y), a = i * 2.39996f, k = Rnd(1 - wild, 1 + wild); l.Add(at + V(Cs(a) * q * size.x, y * size.y, Sn(a) * q * size.z) * k); } RbHull(slots, l); }
            /// <summary>A round thing with as many corners as its size deserves.</summary>
            public void RbDot(int slot, Vector3 at, float r, int n = 8, float high = 1) => RbSkin(slot, n * (C > 1.5f ? 2 : 1) * 1, Math.Max(3, n * 2 / 3) * (C > 1.5f ? 2 : 1), (u, v) => at + V(Sn(v * Tau / 2) * Cs(-u * Tau), -Cs(v * Tau / 2) * high, Sn(v * Tau / 2) * Sn(-u * Tau)) * r, true, false, false, 150);
            /// <summary>A round thing pressed, stretched and turned.</summary>
            public void RbEgg(int slot, Vector3 at, Turn turn, Vector3 size, int n = 16, byte edge = 140) => RbIn(at, turn, 1, () => RbSkin(slot, n, Math.Max(4, n * 2 / 3), (u, v) => V(Sn(v * Tau / 2) * Cs(-u * Tau) * size.x, -Cs(v * Tau / 2) * size.y, Sn(v * Tau / 2) * Sn(-u * Tau) * size.z), true, false, false, edge));

            /// <summary>A claw that grows from the setting and closes over a stone's edge.</summary>
            public void RbClaw(int slot, Vector3 from, Vector3 over, Vector3 bulge, float r, float tip = 0.55f) => RbHose(slot, t => { float u = 1 - t; return from * (u * u) + bulge * (2 * u * t) + over * (t * t); }, t => r * (1.15f - (1.15f - tip) * t) * (t > 0.86f ? 1.15f : 1), 9, 7);
            /// <summary>Claws all round a stone that stands on at.</summary>
            public void RbClaws(int slot, Vector3 at, Vector3 up, float low, float wide, float high, int n, float r, float turn = 0.5f, float over = 0.80f, Func<float, float> outline = null) { var t0 = RbUp(up); for (int i = 0; i < n; i++) { float a = (i + turn) * Tau / n, k = outline == null ? 1 : outline(a); var d = V(Cs(a), 0, Sn(a)); RbClaw(slot, at + t0 * (d * (wide * k * 0.45f) + V(0, low, 0)), at + t0 * (d * (wide * k * over) + V(0, high, 0)), at + t0 * (d * (wide * k * 1.38f) + V(0, low + (high - low) * 0.62f, 0)), r); } }

            // ---- plates, turned things, chains

            /// <summary>A flat piece of any outline (corners counter-clockwise as seen), facing -z, z from -thick to thick. bevel: how far its edge is cut in; dome: how far its face swells.</summary>
            public void RbSlab(int slot, Vector2[] o, float thick, float bevel = 0.0012f, int rim = -1, bool back = true)
            {
                int n = o.Length; if (rim < 0) rim = slot; float area = 0; for (int i = 0; i < n; i++) { var a = o[i]; var b = o[(i + 1) % n]; area += a.x * b.y - b.x * a.y; } if (area < 0) { o = (Vector2[])o.Clone(); Array.Reverse(o); } var inn = new Vector2[n]; var side = new Vector2[n]; for (int i = 0; i < n; i++) { Vector2 a = o[(i + n - 1) % n], b = o[i], c = o[(i + 1) % n], d1 = (b - a).normalized, d2 = (c - b).normalized, n1 = new Vector2(-d1.y, d1.x), n2 = new Vector2(-d2.y, d2.x), m = (n1 + n2); m = m.sqrMagnitude < 1e-6f ? n1 : m.normalized; float k = Math.Max(0.45f, Vector2.Dot(m, n1)); inn[i] = b + m * (bevel / k); side[i] = -m; }
                var tri = RbEars(inn); foreach (float s in back ? new[] { -1f, 1 } : new[] { -1f }) { int f = S.Corners.Count; for (int i = 0; i < n; i++) RbNew(V(inn[i].x, inn[i].y, s * thick), V(0, 0, s), slot, 135); for (int i = 0; i < tri.Count; i += 3) { S.Index.Add(f + tri[i]); S.Index.Add(f + tri[s < 0 ? i + 1 : i + 2]); S.Index.Add(f + tri[s < 0 ? i + 2 : i + 1]); } }
                for (int i = 0; i < n; i++) { int j = (i + 1) % n; Vector2 d = (o[j] - o[i]).normalized; var w = V(d.y, -d.x, 0); float q = Math.Max(0, thick - bevel); foreach (float s in new[] { -1f, 1 }) { if (s > 0 && !back) continue; var l = new List<Vector3> { V(o[i].x, o[i].y, s * q), V(o[j].x, o[j].y, s * q), V(inn[j].x, inn[j].y, s * thick), V(inn[i].x, inn[i].y, s * thick) }; if (s < 0) l.Reverse(); if (s > 0) { } RbFacet(rim, l, Statue.Unit(w + V(0, 0, s), w), 190); } if (q > 0) RbFacet(rim, new[] { V(o[i].x, o[i].y, -q), V(o[j].x, o[j].y, -q), V(o[j].x, o[j].y, back ? q : 0), V(o[i].x, o[i].y, back ? q : 0) }, w, 150); }
            }
            private static List<int> RbEars(Vector2[] p) { var l = new List<int>(); for (int i = 0; i < p.Length; i++) l.Add(i); var t = new List<int>(); float X(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); int guard = p.Length * p.Length; while (l.Count > 3 && guard-- > 0) { bool cut = false; for (int i = 0; i < l.Count; i++) { int a = l[(i + l.Count - 1) % l.Count], b = l[i], c = l[(i + 1) % l.Count]; if (X(p[a], p[b], p[c]) <= 1e-14f) continue; bool ear = true; foreach (int q in l) { if (q == a || q == b || q == c) continue; if (X(p[a], p[b], p[q]) >= 0 && X(p[b], p[c], p[q]) >= 0 && X(p[c], p[a], p[q]) >= 0) { ear = false; break; } } if (!ear) continue; t.Add(a); t.Add(b); t.Add(c); l.RemoveAt(i); cut = true; break; } if (!cut) l.RemoveAt(0); } if (l.Count == 3) t.AddRange(l); return t; }
            /// <summary>An outline from numbers x, y, x, y..., times k; mirrored: the right half given from the top down, the left is made.</summary>
            public static Vector2[] RbShape(float k, bool mirrored, params float[] xy) { var o = new List<Vector2>(); for (int i = 0; i + 1 < xy.Length; i += 2) o.Add(new Vector2(xy[i], xy[i + 1]) * k); if (mirrored) for (int i = xy.Length / 2 - 1; i >= 0; i--) if (Math.Abs(o[i].x) > k * 1e-4f) o.Add(new Vector2(-o[i].x, o[i].y)); return o.ToArray(); }
            /// <summary>An outline by the angle.</summary>
            public static Vector2[] RbPolar(int n, Func<float, float> r) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = i * Tau / n; o[i] = new Vector2(Cs(a), Sn(a)) * r(a); } return o; }
            public static Vector2[] RbHeart(float k, int n = 28) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = i * Tau / n + 0.0001f, s = Sn(a); o[i] = new Vector2(s * s * s, (13 * Cs(a) - 5 * Cs(2 * a) - 2 * Cs(3 * a) - Cs(4 * a)) / 16f + 0.12f) * k; } return o; }
            public static Vector2[] RbStar(int points, float r, float inner, float turn = RbTop) { var o = new Vector2[points * 2]; for (int i = 0; i < o.Length; i++) { float a = turn + i * Tau / o.Length; o[i] = new Vector2(Cs(a), Sn(a)) * ((i & 1) == 0 ? r : inner); } return o; }
            /// <summary>Turned on a lathe round y: radius and height by turns, from below upward.</summary>
            public void RbLathe(int slot, Vector3 at, int sides, bool flat, params float[] ry) { int m = ry.Length / 2; float old = C; int nv = m - 1; int n = Math.Max(6, (int)(sides / C)); C = 1; RbSkin(slot, n, nv, (u, v) => { int i = Math.Min(m - 1, (int)Math.Round(v * nv)); return at + V(Cs(-u * Tau) * ry[i * 2], ry[i * 2 + 1], Sn(-u * Tau) * ry[i * 2]); }, true, false, flat, 155); C = old; }
            /// <summary>The same, smooth between its places.</summary>
            public void RbVase(int slot, Vector3 at, int sides, int n, params float[] ry) { var k = new Vector3[ry.Length / 2]; for (int i = 0; i < k.Length; i++) k[i] = V(ry[i * 2], ry[i * 2 + 1], 0); RbSkin(slot, sides, n, (u, v) => { var q = RbThrough(k, v); return at + V(Cs(-u * Tau) * Math.Max(0, q.x), q.y, Sn(-u * Tau) * Math.Max(0, q.x)); }, true); }
            /// <summary>Real links along a line; from afar a cord.</summary>
            public void RbLinks(int slot, Func<float, Vector3> way, float link, float thick = 0.20f, bool closed = false)
            {
                if (Bone != 0) link *= 1.22f; if (C > 1.5f) { RbHose(slot, way, t => link * 0.36f, 46, 5, closed); return; } float len = 0; for (int i = 0; i < 60; i++) len += (way((i + 1) / 60f) - way(i / 60f)).magnitude; int n = Math.Max(3, (int)(len / (link * 1.42f))); float s = 0; int seg = 0; var at = way(0); float walked = 0; var line = new List<Vector3> { at }; for (int i = 1; i <= 600; i++) { var p = way(i / 600f); walked += (p - at).magnitude; at = p; while (line.Count <= n && walked >= line.Count * len / n - 1e-6f) line.Add(p); } s += seg;
                var side = Vector3.zero; for (int i = 0; i + 1 < line.Count; i++) { var c = (line[i] + line[i + 1]) * 0.5f; var d = Statue.Unit(line[i + 1] - line[i], Vector3.up); if (i == 0) side = Vector3.Cross(d, Math.Abs(d.z) < 0.9f ? Vector3.forward : Vector3.up); side = Statue.Unit(side - d * Vector3.Dot(side, d), Vector3.right); var x = (i & 1) == 0 ? side : Vector3.Cross(d, side); x = Statue.Unit(x, Vector3.right); RbHose(slot, q => c + d * (Sn(q * Tau) * link) + x * (Cs(q * Tau) * link * 0.60f), q => link * thick, Bone != 0 ? 8 : 11, Bone != 0 ? 4 : 5, true); }
            }
            /// <summary>Beads on a line.</summary>
            public void RbBeads(int[] slots, Func<float, Vector3> way, int n, Func<float, float> r, int fine = 9, bool closed = false) { for (int i = 0; i < n; i++) { float t = closed ? i / (float)n : i / (n - 1f); RbDot(slots[i % slots.Length], way(t), r(t), fine); } }
            /// <summary>Signs of a tongue nobody speaks: a few strokes each, on the face of a place; size: how high.</summary>
            public void RbRune(int slot, Vector3 at, Vector3 look, Vector3 up, float size, int kind, float thick = 0.09f)
            {
                var signs = new[] { "0,-1,0,1;0,1,.6,.4;0,.4,.6,-.2", "-.5,-1,-.5,1;.5,-1,.5,1;-.5,.3,.5,-.3", "0,-1,0,1;-.6,.4,0,1;.6,.4,0,1", "-.5,-1,-.5,1;-.5,1,.5,.3;.5,.3,-.5,-.1;-.5,-.1,.6,-1", "-.5,-1,.5,1;-.5,1,.5,-1;0,-1,0,1", "-.5,1,.5,.4;.5,.4,-.5,-.3;-.5,-.3,.5,-1", "0,-1,0,1;-.5,0,.5,.5;-.5,-.5,.5,0", "-.5,-1,0,1;0,1,.5,-1;-.25,0,.25,0" }; var t0 = RbLook(look, up); foreach (string q in signs[(kind % signs.Length + signs.Length) % signs.Length].Split(';')) { var n = q.Split(','); float F(int i) => float.Parse(n[i], System.Globalization.CultureInfo.InvariantCulture) * size * 0.5f; Vector3 a = at + t0 * V(F(0), F(1), 0), b = at + t0 * V(F(2), F(3), 0); RbHose(slot, t => Vector3.Lerp(a, b, t), t => size * thick, 1, 5); }
            }

            /// <summary>A cushion of any outline that sees its middle: swollen front and back; edge: how sharp its rim is (1 round, 2 a blade).</summary>
            public void RbPillow(int slot, Vector2[] o, float thick, float round = 1, bool flat = false, int rows = 7, Func<Vector2, float> more = null, float back = 1, Vector2 mid = default)
            {
                int n = o.Length; float area = 0; for (int i = 0; i < n; i++) { var a = o[i]; var b = o[(i + 1) % n]; area += a.x * b.y - b.x * a.y; } if (area < 0) { o = (Vector2[])o.Clone(); Array.Reverse(o); } rows = Math.Max(3, (int)(rows / C)); int k = rows * 2 + 1; var p = new Vector3[k * n]; for (int j = 0; j < k; j++) { float q = j / (k - 1f) * 2 - 1, w = (float)Math.Cos(q * Tau / 4), z = (float)Math.Sin(q * Tau / 4) * thick; w = (float)Math.Pow(Math.Max(0.0004f, w), 1 / round); for (int i = 0; i < n; i++) { var u = mid + (o[i] - mid) * w; p[j * n + i] = V(u.x, u.y, (z < 0 ? z : z * back) * (1 + (more == null ? 0 : more(u)))); } }
                RbTubeOf(slot, p, k, n, false, flat, 150);
            }
            /// <summary>The cord of a necklace as it lies on a table: t from below round and back; its lowest place is (0, 0, 0).</summary>
            public static Vector3 RbNeck(float t, float wide = 0.036f, float high = 0.088f) => V(Sn(t * Tau) * wide * (1 - 0.16f * Cs(t * Tau)), high * 0.5f * (1 - Cs(t * Tau)), 0.004f * Cs(t * Tau * 2));

            // ---- places on a body

            /// <summary>A ring's model on the ring finger of the left hand, its stone away from the body. scale: a band of 0.042 round a finger of 0.0095 is about a quarter.</summary>
            public void RbFinger(Action ring, float scale = 0.30f, float near = 2.2f) { float c = C; bool f = Fine; C = near; Fine = false; Bone = Motion.LHand; RbIn(RbHand + V(-0.004f, 0, 0), new Turn(V(0, 0, -1), V(-1, 0, 0), V(0, 1, 0)), scale, ring); C = c; Fine = f; }
            public static readonly Vector3 RbHand = V(-0.274f, 0.499f, 0.034f);
            private static readonly Vector3 rbElbow = V(-0.206f, 0.665f, -0.014f), rbWrist = V(-0.270f, 0.539f, 0.022f);
            /// <summary>A place on the left forearm: t from elbow (0) to wrist (1), a round it (0: outside, a quarter: in front), lift: above the sleeve.</summary>
            public Vector3 RbArm(float t, float a, float lift, out Vector3 away, out Vector3 along) { along = (rbWrist - rbElbow).normalized; var x = Statue.Unit(V(-1, 0, 0) - along * -along.x, Vector3.left); var y = Vector3.Cross(along, x); away = x * Cs(a) + y * Sn(a); return Vector3.Lerp(rbElbow, rbWrist, t) + away * (0.0390f - 0.0130f * Math.Max(0, t - 0.4f) / 0.6f + lift); }
            public Vector3 RbArm(float t, float a, float lift) => RbArm(t, a, lift, out _, out _);
            /// <summary>A shell round the left forearm; from: how far round it goes (1: all).</summary>
            public void RbCuff(int slot, float t0, float t1, float lift, float thick = 0.0035f, Func<float, float, float> more = null, bool flat = false, int nu = 20, int nv = 5) { Bone = Motion.LFore; RbSkin(slot, nu, nv + 2, (u, v) => { float q = Mathf.Clamp01((v * (nv + 2) - 1) / nv); bool lip = v < 0.5f / (nv + 2) || v > 1 - 0.5f / (nv + 2); return RbArm(Mathf.Lerp(t0, t1, q), u * Tau, lip ? lift - thick : lift + (more == null ? 0 : more(u, q))); }, true, false, flat, 165); }
            /// <summary>Round the neck and down the breast to a pendant at (0, 0.735, 0.110): t from the left of the nape round to the right. low: how deep it hangs, out: before the breast.</summary>
            public static Vector3 RbCollar(float t, float low = 0.735f, float outward = 0.108f, float wide = 0.060f) { float a = (t - 0.5f) * 2, s = Math.Abs(a); if (s > 0.80f) { float q = (s - 0.80f) / 0.20f; return V(Math.Sign(a) * wide * (1 - q * q), 0.852f + 0.012f * q, 0.004f - 0.056f * q); } float k = s / 0.80f; return V(Math.Sign(a) * wide * (float)Math.Pow(k, 0.86f), Mathf.Lerp(low, 0.852f, (float)Math.Pow(k, 1.12f)), Mathf.Lerp(outward, 0.004f, k * k * 0.75f + k * 0.25f)); }
            /// <summary>On the skull: a its way round (0 ahead, a quarter the own right), e how high (0 the brow, a quarter the crown), lift: off the hair.</summary>
            public static Vector3 RbHead(float a, float e, float lift = 0) => V(0, 0.932f, -0.006f) + V(Sn(a) * Cs(e) * (0.0720f + lift), Sn(e) * (0.0800f + lift), Cs(a) * Cs(e) * (0.0820f + lift));
            /// <summary>The same, but straight down below the brow, as a helmet goes; e there: how far down.</summary>
            public static Vector3 RbHelm(float a, float e, float lift = 0) { if (e >= 0) return RbHead(a, e, lift); float k = 1 + e * e * 0.06f; return V(Sn(a) * (0.0720f + lift) * k, 0.932f + e * 0.080f, -0.006f + Cs(a) * (0.0820f + lift) * k); }
            /// <summary>A shell on the head: from its lower edge, by the way round, up to the crown. from and to: which part of the way round (a), 0 ahead.</summary>
            public void RbShell(int slot, float lift, Func<float, float> low, float from = -3.1416f, float to = 3.1416f, Func<float, float, float> more = null, int nu = 40, int nv = 12, bool flat = false, float top = 1.5708f, bool inside = false) => RbSkin(slot, nu, nv, (u, v) => { float a = Mathf.Lerp(from, to, inside ? 1 - u : u), e = Mathf.Lerp(low(a), top, v); return RbHelm(a, e, lift + (more == null ? 0 : more(a, e))); }, to - from > 6.2f, false, flat, 160);
            /// <summary>Makes what was built on a head stand by itself, for the interface: about 0.15 high, looking ahead.</summary>
            public void RbStand(Action worn, float scale = 0.62f, float y = 0.95f) { int b = Bone; float c0 = C; Bone = 0; if (Fine) C = 0.80f; RbIn(V(0, -y * scale, 0), new Turn(V(-1, 0, 0), Vector3.up, V(0, 0, -1)), scale, worn); Bone = b; C = c0; for (int i = 0; i < S.Corners.Count; i++) { var c = S.Corners[i]; c.B0 = c.B1 = c.B2 = c.B3 = 0; c.W0 = 255; c.W1 = c.W2 = c.W3 = 0; S.Corners[i] = c; } foreach (var q in S.Parts) for (int i = 0; i < q.Lumps.Count; i++) { var l = q.Lumps[i]; l.Bone = l.Bone2 = 0; q.Lumps[i] = l; } }
            /// <summary>A pendant before the breast, facing ahead.</summary>
            public void RbPendant(Vector3 at, float scale, Action make, float near = 1.6f) { float c = C; bool f = Fine; C = near; Fine = false; Bone = Motion.Chest; RbIn(at, new Turn(V(-1, 0, 0), Vector3.up, V(0, 0, -1)), scale, make); C = c; Fine = f; }
        }
    }
}
