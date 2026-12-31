using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Daggers: the small tools their smiths share, and the fifteen of the tiers. They are one house's work: an eight-sided collar under every blade, a turned pommel with a stone; from tier to tier the
    // blade is made of something rarer and the hilt says more.
    public static partial class Sculptor
    {
        private static readonly float[] DgTwo = { -1f, 1 };
        private static Vector2 Dg2(float a, float b) => new Vector2(a, b);

        // ---- tools

        /// <summary>A turned piece round the y axis: corners (height, radius). flat: how thin across x.</summary>
        private static void DgTurned(Forge g, int slot, int sides, bool sharp, float flat, params Vector2[] p)
        {
            if (!g.Fine) sides = Math.Max(5, sides * 2 / 3); var line = new Vector3[p.Length]; for (int i = 0; i < p.Length; i++) line[i] = V(0, p[i].x, 0); int n = p.Length - 1;
            g.Loft(slot, line, t => { float r = p[Mathf.Clamp(Mathf.RoundToInt(t * n), 0, n)].y; return Dg2(r * flat, r); }, Statue.Circle(sides), Vector3.right, sharp, 165);
        }
        /// <summary>A line drawn on both cheeks of a blade through corners (y, z), standing x away from the middle.</summary>
        private static void DgInlay(Forge g, int slot, float x, float r, params Vector2[] yz)
        {
            foreach (float m in DgTwo) { var at = new Vector3[yz.Length]; for (int i = 0; i < at.Length; i++) at[i] = V(m * x, yz[i].x, yz[i].y); g.Loft(slot, at, t => Dg2(r, r), Statue.Edge4, Vector3.right, true, 150); }
        }
        /// <summary>A rune on both cheeks: three strokes on a grid.</summary>
        private static void DgRune(Forge g, int slot, float x, float y, float z, float size, int kind, float r = 0.0009f)
        {
            // strokes: from (a, b) to (c, d), a and c across, b and d up
            int[][] all = { new[] { 0, 0, 0, 4, 0, 4, 2, 3, 2, 3, 0, 2 }, new[] { 0, 0, 2, 4, 2, 0, 0, 4, 1, 0, 1, 4 }, new[] { 0, 0, 0, 4, 0, 4, 2, 2, 2, 2, 2, 0 }, new[] { 1, 0, 1, 4, 1, 4, 0, 2, 1, 4, 2, 2 }, new[] { 0, 4, 0, 1, 0, 1, 2, 3, 2, 3, 2, 0 }, new[] { 1, 0, 1, 4, 0, 1, 2, 3, 0, 3, 2, 1 }, new[] { 0, 0, 1, 2, 1, 2, 0, 4, 1, 2, 2, 2 }, new[] { 0, 2, 1, 4, 1, 4, 2, 2, 2, 2, 1, 0 } };
            var k = all[(kind % 8 + 8) % 8]; for (int i = 0; i < k.Length; i += 4) { Vector2 P(int j) => Dg2(y + (k[i + j + 1] / 4f - 0.5f) * size, z + (k[i + j] / 2f - 0.5f) * size * 0.62f); DgInlay(g, slot, x, r, P(0), P(2)); }
        }
        private static void DgRunes(Forge g, int slot, float x, float y0, float y1, int n, float size, float z = 0, int from = 0) { if (!g.Fine) { DgInlay(g, slot, x, 0.0016f, Dg2(y0, z), Dg2((y0 + y1) / 2, z), Dg2(y1, z)); return; } for (int i = 0; i < n; i++) DgRune(g, slot, x, Mathf.Lerp(y0, y1, n < 2 ? 0.5f : i / (n - 1f)), z, size, from + i * 3); }
        /// <summary>Both arms of a guard: reach toward the edges, lifted by lift at the end (to the power p), thick r0 to r1. Gives the ends' height.</summary>
        private static float DgArms(Forge g, int slot, float y, float reach, float lift, float r0, float r1, float p = 2, int sides = 10, bool sharp = false, float flat = 1)
        {
            foreach (float m in DgTwo) g.Loft(slot, Curve(g.N(12), t => V(0, y + lift * (float)Sure.Pow(t, p), m * reach * t)), t => { float r = Mathf.Lerp(r0, r1, t); return Dg2(r, r * flat); }, Statue.Circle(g.Fine ? sides : Math.Max(4, sides / 2)), Vector3.right, sharp, 165); return y + lift;
        }
        /// <summary>The house's collar: eight-sided, between guard and blade.</summary>
        private static void DgCollar(Forge g, int slot, float y, float wide, float thick, float high = 0.012f) => g.Loft(slot, new[] { V(0, y, 0), V(0, y + high * 0.2f, 0), V(0, y + high * 0.75f, 0), V(0, y + high, 0) }, t => Dg2(wide, thick) * (t < 0.1f ? 0.86f : t > 0.9f ? 0.72f : 1), new[] { Dg2(1, 0.4f), Dg2(0.7f, 1), Dg2(-0.7f, 1), Dg2(-1, 0.4f), Dg2(-1, -0.4f), Dg2(-0.7f, -1), Dg2(0.7f, -1), Dg2(1, -0.4f) }, Vector3.forward, true, 175);
        /// <summary>A grip along any line, a cord wound round it.</summary>
        private static void DgBound(Forge g, int core, int cord, Func<float, Vector3> way, float r, float turns, float wide = 0.0030f, float flat = 0.86f, Func<float, float> swell = null)
        {
            float R(float t) => r * (swell == null ? 0.94f + 0.10f * Sn(t * 3.1416f) : swell(t)); g.Loft(core, Curve(g.N(12), way), t => Dg2(R(t) * flat, R(t)), Statue.Circle(g.Fine ? 12 : 6), Vector3.right, false, 140); if (!g.Fine || turns <= 0) return;
            g.Loft(cord, Curve((int)(turns * 11), t => { float a = t * turns * Tau; var d = Unit3(way(Math.Min(1, t + 0.02f)) - way(Math.Max(0, t - 0.02f))); var n = Vector3.Cross(Vector3.right, d); return way(t) + (Vector3.right * (Cs(a) * flat) + n * Sn(a)) * R(t) * 1.02f; }), t => Dg2(wide, wide * 1.15f), Statue.Circle6, Vector3.up, false, 150);
            Vector3 Unit3(Vector3 v) => Statue.Unit(v, Vector3.up);
        }
        /// <summary>A flat ito that crosses itself over ray skin, and what lies under it.</summary>
        private static void DgIto(Forge g, int skin, int ito, float from, float to, float r, int turns, float flat = 0.68f)
        {
            float R(float t) => r * (1 - 0.07f * Sn(t * 3.1416f)); g.Loft(skin, Rise(g.N(8), from, to), t => Dg2(R(t) * flat, R(t)), Statue.Circle(g.Fine ? 14 : 7), Vector3.right, false, 140);
            if (!g.Fine) { g.Loft(ito, Rise(4, from, to), t => Dg2(R(t) * flat, R(t)) * 1.06f, Statue.Circle8, Vector3.right); return; }
            foreach (float m in DgTwo) g.Loft(ito, Curve(turns * 14, t => { float a = m * t * turns * Tau + (m > 0 ? 0 : 3.14159f), q = R(t) * 1.06f; return V(Sn(a) * q * flat, Mathf.Lerp(from, to, t), Cs(a) * q); }), t => Dg2(0.0052f, 0.0017f), Statue.Circle6, Vector3.up, false, 140);
        }
        /// <summary>A curved blade, claw or fang along any line in the plane of y and z: how wide (half) and how thick (half) along its way; the edge looks toward +z.</summary>
        private static void DgFang(Forge g, int flat, int edge, Func<float, Vector3> way, Func<float, float> wide, Func<float, float> thick, int n = 30, bool sharp = true, bool both = false)
        {
            var o = both ? new[] { Dg2(1, 0), Dg2(0.45f, 0.72f), Dg2(0, 1), Dg2(-0.45f, 0.72f), Dg2(-1, 0), Dg2(-0.45f, -0.72f), Dg2(0, -1), Dg2(0.45f, -0.72f) } : new[] { Dg2(1, 0), Dg2(0.40f, 0.66f), Dg2(-0.25f, 1), Dg2(-0.80f, 0.72f), Dg2(-1, 0), Dg2(-0.80f, -0.72f), Dg2(-0.25f, -1), Dg2(0.40f, -0.66f) };
            for (int i = 0; i < 8; i++) o[i] = Dg2(o[i].y, -o[i].x); // turned: x across the cheeks, so that a hook may point anywhere
            g.S.Loft(flat, Curve(g.N(n), way), t => Dg2(Math.Max(0.0004f, thick(t)), Math.Max(0.0005f, wide(t))), o, Vector3.right, One(g.Bone), sharp, 160, 0, 255, both ? new[] { edge, flat, flat, edge, edge, flat, flat, edge } : new[] { edge, flat, flat, flat, flat, flat, flat, edge });
        }
        /// <summary>A line in the plane of y and z that turns as it goes: head is its direction, 0 up, a quarter turn (1.57) toward the edge.</summary>
        private static Func<float, Vector3> DgCurl(Vector3 from, float len, Func<float, float> head) { const int n = 80; var at = new Vector3[n + 1]; at[0] = from; for (int i = 0; i < n; i++) { float a = head((i + 0.5f) / n); at[i + 1] = at[i] + V(0, Cs(a), Sn(a)) * (len / n); } return t => { float x = Mathf.Clamp01(t) * n; int k = Math.Min(n - 1, (int)x); return Vector3.LerpUnclamped(at[k], at[k + 1], x - k); }; }
        /// <summary>Tufts of fur or feathers standing round a place, along way and outward.</summary>
        private static void DgTufts(Forge g, int slot, Vector3 at, Vector3 way, float round, int n, float len, float open, float thick, float flat = 0.8f)
        {
            if (!g.Fine) n = Math.Max(5, n / 2); var t0 = Turn.Along(way, Math.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right); for (int i = 0; i < n; i++) { float a = i * 2.39996f, l = len * g.Rnd(0.65f, 1.15f), up = g.Rnd(-0.25f, 0.25f) * len; var d = t0 * V(Cs(a) * flat, 0, Sn(a)); var x = t0 * V(-Sn(a), 0, Cs(a)); g.Loft(slot, Curve(g.N(5), t => at + d * (round * 0.75f + l * open * Sn(t * 1.7f)) + way * (up + l * t) + x * (l * 0.12f * Sn(t * 3 + i))), t => Dg2(thick, thick * 0.55f) * (g.Fine ? 1 : 1.5f) * (1.03f - t) * (0.6f + 0.9f * Sn(Math.Min(1, t + 0.15f) * 2.4f)), Statue.Circle6, x, false); }
        }
        /// <summary>Which way the edge looks at a place of a line in the plane of y and z.</summary>
        private static Vector3 DgOut(Func<float, Vector3> way, float t) { var d = way(Math.Min(1, t + 0.02f)) - way(Math.Max(0, t - 0.02f)); return Statue.Unit(V(0, -d.z, d.y), Vector3.forward); }
        /// <summary>A bezier's place: from a by b to c.</summary>
        private static Vector3 DgBow(Vector3 a, Vector3 b, Vector3 c, float t) => a * ((1 - t) * (1 - t)) + b * (2 * t * (1 - t)) + c * (t * t);
        /// <summary>A cut stone in a claw setting on both cheeks.</summary>
        private static void DgStud(Forge g, int gem, int metal, float x, float y, float z, float r)
        {
            foreach (float m in DgTwo) { g.Loft(gem, new[] { V(m * (x - r * 0.5f), y, z), V(m * (x + r * 0.15f), y, z), V(m * (x + r * 0.5f), y, z) }, t => Vector2.one * r * (t < 0.7f ? 1 : 0.52f), Statue.Circle8, Vector3.up, true, 160); if (metal >= 0) g.Ring(metal, V(m * x, y, z), Vector3.right, r * 1.12f, r * 0.24f); }
        }
        /// <summary>A line that swings to and fro: corners for DgInlay.</summary>
        private static Vector2[] DgWave(float y0, float y1, float wide, float turns, int n, float start = 0) { var o = new Vector2[n + 1]; for (int i = 0; i <= n; i++) { float t = i / (float)n; o[i] = Dg2(Mathf.Lerp(y0, y1, t), wide * Sn(start + t * turns * Tau) * (1.05f - 0.6f * t)); } return o; }
        private static float DgDip(float t, float at, float wide) { float d = (t - at) / wide; return (float)Math.Exp(-d * d); }
        /// <summary>Teeth of a saw, steep on one side: 0 to 1.</summary>
        private static float DgSaw(float t, float n) { float a = t * n; a -= (float)Math.Floor(a); return a; }

        /// <summary>
        /// Fits the finished thing to a fist: between fingers and thumb there is a round hole about the grip, 0.0092 in radius for a dagger and 0.0125 for a wakizashi. The hilt is stretched till guard and pommel lie outside the hand, a bent grip is
        /// brought to the middle, and all that would sink into a finger is drawn in. What stands off by more than a finger's thickness, a knuckle bow or a ribbon, stays where it is.
        /// </summary>
        private static void DgSeat(Forge g, bool waki = false, float low = 0)
        {
            float hole = waki ? 0.0123f : 0.0091f, zone = waki ? 0.0455f : 0.0355f, far = waki ? 0.0270f : 0.0230f, pommel = waki ? -0.0610f : -0.0340f, guard = low != 0 ? low : waki ? 0.0455f : 0.0210f; const float step = 0.002f; const int bins = 70; int Bin(float y) => Mathf.Clamp((int)((y + 0.070f) / step), 0, bins - 1);
            var s = g.S; s.High = waki ? 0.43f : 0.30f; s.Goal = 14000; s.Fire(); s.Parts.Clear(); var c = s.Corners; // the clay is needed as it will be
            // where the guard begins: the first height above the middle where most of the round is wider than the grip
            var reach = new float[bins, 8]; for (int i = 0; i < c.Count; i++) { var v = c[i].At; float r = (float)Sure.Sqrt(v.x * v.x + v.z * v.z); if (v.y < -0.069f || v.y > 0.069f || r > 0.06f) continue; int q = (int)((Math.Atan2(v.z, v.x) / Tau + 1) * 8) & 7, k = Bin(v.y); reach[k, q] = Math.Max(reach[k, q], r); } float Round(int k) { var o = new float[8]; for (int q = 0; q < 8; q++) o[q] = reach[k, q]; Array.Sort(o); return o[3]; }
            var usual = new List<float>(); for (int k = Bin(waki ? -0.045f : -0.022f); k <= Bin(waki ? 0.012f : 0.004f); k++) if (Round(k) > 0) usual.Add(Round(k)); usual.Sort(); float wide = Math.Max(waki ? 0.0185f : 0.0145f, (usual.Count > 0 ? usual[usual.Count / 2] : 0) * 1.22f); for (int k = Bin(waki ? 0.012f : 0.004f); k < Bin(guard); k++) if (Round(k) > wide) { guard = k * step - 0.070f; break; }
            float top = Math.Max(zone + 0.001f, guard), foot = Math.Min(-zone - 0.001f, pommel); float High(float y) => y >= guard ? y + top - guard : y <= pommel ? y + foot - pommel : Mathf.Lerp(foot, top, (y - pommel) / (guard - pommel)); for (int i = 0; i < c.Count; i++) { var q = c[i]; q.At.y = High(q.At.y); c[i] = q; }
            // its middle line, and how thick it is
            var xs = new List<float>[bins]; var zs = new List<float>[bins]; for (int k = 0; k < bins; k++) { xs[k] = new List<float>(); zs[k] = new List<float>(); } for (int i = 0; i < c.Count; i++) { var v = c[i].At; if (Math.Abs(v.y) > 0.068f || v.x * v.x + v.z * v.z > far * far) continue; xs[Bin(v.y)].Add(v.x); zs[Bin(v.y)].Add(v.z); }
            var mid = new Vector2[bins]; var much = new float[bins]; for (int k = 0; k < bins; k++) if (xs[k].Count > 7) { xs[k].Sort(); zs[k].Sort(); int n = xs[k].Count; mid[k] = Dg2(xs[k][n / 10] + xs[k][n - 1 - n / 10], zs[k][n / 10] + zs[k][n - 1 - n / 10]) * 0.5f; much[k] = 1; } Vector2 Mid(float y) { int at = Bin(y); Vector2 sum = Vector2.zero; float all = 0; for (int k = Math.Max(0, at - 4); k <= Math.Min(bins - 1, at + 4); k++) { float w = much[k] * (5 - Math.Abs(k - at)); sum += mid[k] * w; all += w; } return all > 0 ? sum / all : Vector2.zero; }
            var thick = new List<float>(); for (int i = 0; i < c.Count; i++) { var v = c[i].At; if (Math.Abs(v.y) > zone - 0.004f) continue; var m = Mid(v.y); float r = (Dg2(v.x, v.z) - m).magnitude; if (r < far * 0.8f) thick.Add(r); } if (thick.Count == 0) return; thick.Sort(); float fit = Mathf.Clamp(hole / Math.Max(0.004f, thick[(int)(thick.Count * 0.95f)]), 0.55f, 1.25f);
            for (int i = 0; i < c.Count; i++)
            {
                var q = c[i]; float w = Mathf.Clamp01((zone + 0.009f - Math.Abs(q.At.y)) / 0.009f); if (w <= 0) continue; w = w * w * (3 - 2 * w); var flat = Dg2(q.At.x, q.At.z); if (flat.magnitude > far) continue; var m = Mid(q.At.y); var d = flat - m; float r = d.magnitude, to = r * fit; if (to > hole) to = hole + Math.Min(0.0004f, (to - hole) * 0.05f); var goal = r > 1e-6f ? d * (to / r) : d; var o = Vector2.Lerp(flat, goal, w); q.At.x = o.x; q.At.z = o.y; c[i] = q;
            }
            s.Kept.Add((0, c.Count)); // it has its shadows already
        }
        /// <summary>A star of thin points round a place, its face along normal. inner: how fat they are.</summary>
        private static void DgStar(Forge g, int slot, Vector3 at, Vector3 normal, Vector3 up, float r, int points, float inner = 0.20f, float thick = 0.0012f, float every2 = 1)
        {
            var x = Vector3.Cross(normal, up).normalized; for (int i = 0; i < points; i++) { float a = i * Tau / points, l = (i & 1) == 0 ? r : r * every2; var d = up * Cs(a) + x * Sn(a); g.Loft(slot, new[] { at - d * (r * inner * 0.6f), at + d * (r * inner * 0.7f), at + d * l }, t => Dg2(thick, r * inner) * (t < 0.6f ? 1 : 0.03f), Statue.Edge4, normal, true, 150); }
        }
        /// <summary>A small thing with few corners: a seed, a kernel, a rivet, a tooth's stump. way: where it bulges.</summary>
        private static void DgBead(Forge g, int slot, Vector3 at, Vector3 way, float r, float high, int sides = 6) { var x = Math.Abs(way.y) > 0.8f ? Vector3.right : Vector3.up; g.Loft(slot, new[] { at - way * (high * 0.5f), at + way * (high * 0.35f), at + way * (high * 0.8f), at + way * high }, t => Vector2.one * r * (t < 0.4f ? 1 : t < 0.8f ? 0.80f : 0.30f), Statue.Circle(sides), x, false, 150); }
        /// <summary>A lump of broken stone: rings of uneven corners.</summary>
        private static void DgRock(Forge g, int slot, Vector3 from, Vector3 to, float thick, float wide, int seed, float point = 0.45f)
        {
            float N(int i) => 0.80f + 0.36f * (((seed * 31 + i * 17) * 7919 & 1023) / 1023f); var o = new Vector2[7]; for (int i = 0; i < 7; i++) { float a = (i + 0.5f * N(i + 9) - 0.4f) * Tau / 7; o[i] = Dg2(Cs(a), Sn(a)) * N(i); } var side = Vector3.Cross(to - from, Vector3.right); if (side.sqrMagnitude < 1e-8f) side = Vector3.up; g.Loft(slot, new[] { from, Vector3.Lerp(from, to, 0.14f) + V(0, 0, wide * 0.08f * (N(3) - 1)), Vector3.Lerp(from, to, 0.55f) + V(0, 0, wide * 0.2f * (N(5) - 1)), Vector3.Lerp(from, to, 0.88f), to }, t => Dg2(thick, wide) * (t < 0.1f ? 0.72f : t < 0.3f ? 1 : t < 0.6f ? 0.96f * N(4) : t < 0.8f ? 0.5f + 0.5f * point : point * 0.7f), o, Vector3.right, true, 190);
        }

        // ---- the tiers

        /// <summary>What every dagger of the house begins with. Gives its slots.</summary>
        private static (int core, int cord, int metal, int stone) DgHouse(Forge g, int leather, Stuff metal, int color, int gem, float glow, float light = 1)
        {
            return (g.Mat(Stuff.Leather, leather, 0.62f), g.Mat(Stuff.Leather, leather, 1.05f), g.Mat(metal, color, light), g.Mat(Stuff.Crystal, gem, 1, glow * 0.5f));
        }

        /// <summary>Tier 0: a soldier's dagger. A leaf of steel, a plain disc, a cord; the smith's three punch marks are all its ornament.</summary>
        [Relic("Steel Dagger", 0.27f)]
        private static void DgSteel(Forge g)
        {
            var (core, cord, brass, _) = DgHouse(g, 0x6B4425, Stuff.Gold, 0xC9A24A, 0x9A1A22, 0); int steel = g.Mat(Stuff.Steel, 0xA9ABB0, 0.9f, 0, 3), edge = g.Mat(Stuff.Steel, 0xE2E4E8, 1.25f, 0, 4), dark = g.Mat(Stuff.Steel, 0x55585E, 0.7f);
            g.Blade(steel, edge, 0.036f, 0.222f, t => 0.0148f * Forge.Point(t, 0.30f) * (1.02f - 0.10f * t), t => 0.0148f * Forge.Point(t, 0.30f) * (1.02f - 0.10f * t), t => 0.0044f * (1.05f - 0.45f * t));
            DgTurned(g, brass, 18, true, 0.62f, Dg2(0.024f, 0.012f), Dg2(0.026f, 0.0235f), Dg2(0.030f, 0.0245f), Dg2(0.032f, 0.013f)); DgCollar(g, brass, 0.031f, 0.0165f, 0.0072f, 0.010f);
            g.Handle(core, cord, -0.034f, 0.025f, 0.0094f, 0.86f); DgTurned(g, brass, 16, true, 0.8f, Dg2(-0.047f, 0.006f), Dg2(-0.044f, 0.0135f), Dg2(-0.037f, 0.0140f), Dg2(-0.033f, 0.0100f));
            if (g.Fine) for (int i = 0; i < 3; i++) foreach (float m in DgTwo) g.Ball(dark, V(m * 0.0041f, 0.056f + i * 0.007f, 0), 0.0014f); DgSeat(g);
        }

        /// <summary>Tier 1: somebody's broken short sword, ground to a new point and set in a dagger's hilt: too broad for it, held by two bolted straps.</summary>
        [Relic("Dirk", 0.28f)]
        private static void DgDirk(Forge g)
        {
            var (core, cord, iron, _) = DgHouse(g, 0x6E4A22, Stuff.Steel, 0x9A9EA6, 0x9A1A22, 0, 0.75f); int steel = g.Mat(Stuff.Steel, 0xBFD8E6, 0.9f, 0, 3), edge = g.Mat(Stuff.Steel, 0xF0F6FA, 1.25f, 0, 4), fuller = g.Mat(Stuff.Steel, 0x5E707C, 0.6f), brass = g.Mat(Stuff.Gold, 0xB8893A);
            g.Blade(steel, edge, 0.040f, 0.232f, t => t < 0.70f ? 0.0205f - 0.0015f * t : 0.0195f * (1 - (t - 0.70f) / 0.30f) + 0.0004f, t => t < 0.80f ? 0.0205f - 0.0015f * t : 0.0193f * (1 - (t - 0.80f) / 0.20f) + 0.0004f, t => 0.0050f * (1.05f - 0.40f * t), null, fuller, true, 40);
            g.Loft(iron, new[] { V(0, 0.026f, -0.034f), V(0, 0.030f, -0.032f), V(0, 0.030f, 0.032f), V(0, 0.026f, 0.034f) }, t => Dg2(0.0088f, 0.0062f), Statue.Square, Vector3.right, true, 175); foreach (float m in DgTwo) { g.Ball(iron, V(0, 0.028f, m * 0.034f), 0.0080f, 0.9f); foreach (float x in DgTwo) { g.Loft(iron, new[] { V(x * 0.0052f, 0.030f, m * 0.008f), V(x * 0.0066f, 0.044f, m * 0.0078f), V(x * 0.0062f, 0.064f, m * 0.0066f) }, t => Dg2(0.0012f, 0.0034f * (1.1f - 0.4f * t)), Statue.Square, Vector3.right, true, 170); if (g.Fine) foreach (float y in new[] { 0.043f, 0.058f }) g.Ball(brass, V(x * 0.0076f, y, m * 0.0074f), 0.0022f); } }
            g.Handle(core, cord, -0.036f, 0.024f, 0.0098f, 0.88f); DgTurned(g, iron, 8, true, 0.85f, Dg2(-0.053f, 0.007f), Dg2(-0.050f, 0.0140f), Dg2(-0.041f, 0.0150f), Dg2(-0.036f, 0.0100f)); g.Ball(brass, V(0, -0.054f, 0), 0.0044f, 0.7f); DgSeat(g);
        }

        /// <summary>Tier 2: blued in hot sand till it had the colour of evening; only the edge was ground bright again. The guard turns up one way and down the other.</summary>
        [Relic("Blue Steel Dagger", 0.285f)]
        private static void DgBlueSteel(Forge g)
        {
            var (core, cord, brass, stone) = DgHouse(g, 0x7A4E22, Stuff.Gold, 0xD8B04C, 0x4A6CE0, 0.35f); int blue = g.Mat(Stuff.Chitin, 0x4A4E96, 0.95f), edge = g.Mat(Stuff.Steel, 0xD8DCF4, 1.25f, 0, 4), deep = g.Mat(Stuff.Crystal, 0x3C46B8, 0.8f, 0.10f);
            g.Blade(blue, edge, 0.040f, 0.236f, t => (0.0165f - 0.0035f * Sn(t * 3.1f)) * Forge.Point(t, 0.26f) * (1 - 0.12f * t), t => (0.0165f - 0.0035f * Sn(t * 3.1f)) * Forge.Point(t, 0.26f) * (1 - 0.12f * t), t => 0.0050f * (1.05f - 0.45f * t), null, deep, true, 40);
            foreach (float m in DgTwo) { g.Tube(brass, Curve(g.N(16), t => V(0, 0.030f + m * 0.020f * (float)Sure.Pow(t, 1.8f), m * 0.036f * Sn(Math.Min(1.35f, t * 1.5f)))), t => 0.0064f - 0.0024f * t, 9); g.Ball(brass, V(0, 0.030f + m * 0.021f, m * 0.0352f), 0.0066f); }
            DgCollar(g, brass, 0.029f, 0.0180f, 0.0078f, 0.013f); DgStud(g, stone, brass, 0.0080f, 0.0355f, 0, 0.0044f);
            g.Handle(core, cord, -0.036f, 0.027f, 0.0096f, 0.86f); DgTurned(g, brass, 14, false, 0.9f, Dg2(-0.056f, 0.002f), Dg2(-0.055f, 0.0070f), Dg2(-0.050f, 0.0126f), Dg2(-0.044f, 0.0130f), Dg2(-0.039f, 0.0090f), Dg2(-0.037f, 0.0115f), Dg2(-0.034f, 0.0105f)); DgSeat(g);
        }

        /// <summary>Tier 3: rose-tinted steel for a lady who gave no second warning. Two buds for a guard, a stem with thorns for a grip, a rose at the end.</summary>
        [Relic("Dusky Rose Dagger", 0.285f)]
        private static void DgRose(Forge g)
        {
            var (core, cord, gold, stone) = DgHouse(g, 0x5A3820, Stuff.Gold, 0xD8B04C, 0xD0506A, 0.35f); int rose = g.Mat(Stuff.Chitin, 0xB8604E, 1), edge = g.Mat(Stuff.Steel, 0xF2B4A4, 1.2f, 0, 4), petal = g.Mat(Stuff.Crystal, 0xC04858, 0.9f, 0.08f), leaf = g.Mat(Stuff.Gold, 0xA8923E, 0.8f), groove = g.Mat(Stuff.Crystal, 0xA83C48, 0.85f, 0.10f);
            g.Blade(rose, edge, 0.042f, 0.238f, t => (0.0110f + 0.0085f * Sn(Math.Min(1, t * 1.05f) * 3.0f)) * Forge.Point(t, 0.22f), t => (0.0110f + 0.0085f * Sn(Math.Min(1, t * 1.05f) * 3.0f)) * Forge.Point(t, 0.22f), t => 0.0050f * (1.05f - 0.45f * t), null, groove, true, 40);
            DgArms(g, gold, 0.030f, 0.030f, 0.010f, 0.0052f, 0.0034f); foreach (float m in DgTwo) DgBud(g, petal, leaf, V(0, 0.040f, m * 0.030f), V(0, 0.55f, m).normalized, 0.0135f); DgCollar(g, gold, 0.028f, 0.0165f, 0.0078f, 0.015f); foreach (float x in DgTwo) foreach (float m in DgTwo) g.Leaf(leaf, V(x * 0.0068f, 0.040f, m * 0.004f), V(0, 1, m * 0.35f), 0.020f);
            if (g.Fine) { DgInlay(g, leaf, 0.0044f, 0.0009f, DgWave(0.058f, 0.182f, 0.0058f, 2.5f, 22)); for (int i = 0; i < 5; i++) foreach (float x in DgTwo) g.Leaf(leaf, V(x * 0.0050f, 0.068f + i * 0.023f, 0), V(0, 0.8f, (i & 1) == 0 ? 1 : -1), 0.0085f); }
            g.Handle(core, cord, -0.036f, 0.027f, 0.0094f, 0.86f); if (g.Fine) for (int i = 0; i < 6; i++) g.Horn(gold, V(Cs(i * 2.4f) * 0.0085f, -0.028f + i * 0.0095f, Sn(i * 2.4f) * 0.0095f), V(Cs(i * 2.4f), 0.5f, Sn(i * 2.4f)).normalized, Vector3.zero, 0.0062f, 0.0019f, 0, 6);
            DgTurned(g, gold, 12, true, 1, Dg2(-0.040f, 0.0085f), Dg2(-0.037f, 0.0112f), Dg2(-0.033f, 0.0100f)); DgBud(g, petal, leaf, V(0, -0.040f, 0), Vector3.down, 0.0150f); DgSeat(g);
        }
        /// <summary>A rosebud: three rings of petals in a calyx.</summary>
        private static void DgBud(Forge g, int petal, int leaf, Vector3 at, Vector3 way, float size)
        {
            var t0 = Turn.Along(way, Math.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right); g.Tube(petal, new[] { at, at + way * size * 0.35f, at + way * size * 0.8f, at + way * size * 1.1f }, t => size * (t < 0.1f ? 0.25f : t < 0.5f ? 0.46f : t < 0.8f ? 0.36f : 0.10f), 10); if (!g.Fine) return;
            for (int k = 0; k < 2; k++) for (int i = 0; i < 5; i++) { float a = (i + k * 0.5f) * Tau / 5, open = k == 0 ? 0.62f : 0.46f; var d = t0 * V(Cs(a), 0, Sn(a)); var x = t0 * V(-Sn(a), 0, Cs(a)); g.Sheet(petal, 5, 5, (u, v) => { float s = (u - 0.5f) * 2, r = size * open * Sn(0.35f + v * 1.45f); return at + way * (size * (0.05f + 1.02f * v * (1 - 0.18f * s * s))) + d * (r * (1 - 0.30f * s * s) + size * 0.10f * v * v * v) + x * (s * size * 0.42f * Sn(0.5f + v * 1.7f)); }, (u, v) => 0.72f + 0.28f * v); }
            for (int i = 0; i < 5; i++) { float a = i * Tau / 5; g.Leaf(leaf, at - way * size * 0.05f, way * 0.75f + t0 * V(Cs(a), 0, Sn(a)) * 0.75f, size * 0.8f); }
        }

        /// <summary>Tier 4: silver over steel, two narrow fullers, the moon's sickle for a guard and her full face for a pommel.</summary>
        [Relic("Silver Dagger", 0.29f)]
        private static void DgSilver(Forge g)
        {
            var (core, cord, silver, stone) = DgHouse(g, 0x2E2E34, Stuff.Steel, 0xD8DCE4, 0xCFE4FF, 0.45f, 1.05f); int body = g.Mat(Stuff.Steel, 0xB4B8C0, 1, 0, 3), edge = g.Mat(Stuff.Steel, 0xFFFFFF, 1.3f, 0, 4), black = g.Mat(Stuff.Steel, 0x3A3C44, 0.55f);
            Func<float, float> w = t => (0.0170f - 0.0040f * t) * Forge.Point(t, 0.34f) * (t < 0.10f ? 0.72f + 2.8f * t : 1); g.Blade(body, edge, 0.040f, 0.242f, w, w, t => 0.0054f * (1.05f - 0.45f * t), null, -1, true, 44);
            foreach (float z in DgTwo) DgInlay(g, black, 0.0048f, 0.0012f, Dg2(0.066f, z * 0.0036f), Dg2(0.120f, z * 0.0032f), Dg2(0.176f, z * 0.0018f)); if (g.Fine) { DgInlay(g, black, 0.0056f, 0.0008f, Dg2(0.050f, 0), Dg2(0.057f, 0.0065f), Dg2(0.064f, 0), Dg2(0.057f, -0.0065f), Dg2(0.050f, 0)); }
            // the sickle
            foreach (float m in DgTwo) g.Loft(silver, Curve(g.N(18), t => V(0, 0.026f + 0.032f * (1 - Cs(t * 1.75f)), m * 0.034f * Sn(t * 1.75f))), t => Dg2(0.0046f * (1.05f - 0.8f * t), 0.0080f * (1.03f - t)), Statue.Edge6, Vector3.right, true, 175);
            DgCollar(g, silver, 0.026f, 0.0170f, 0.0085f, 0.016f); DgStud(g, stone, silver, 0.0086f, 0.034f, 0, 0.0046f);
            g.Handle(core, cord, -0.036f, 0.025f, 0.0094f, 0.86f); if (g.Fine) g.Wrap(silver, V(0, -0.034f, 0), V(0, 0.024f, 0), 0.0102f, 6.5f, 0.0009f, 0.0009f);
            DgTurned(g, silver, 12, true, 1, Dg2(-0.040f, 0.0075f), Dg2(-0.038f, 0.0116f), Dg2(-0.033f, 0.0104f)); g.Loft(silver, new[] { V(-0.0062f, -0.052f, 0), V(-0.0046f, -0.052f, 0), V(0.0046f, -0.052f, 0), V(0.0062f, -0.052f, 0) }, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.0105f : 0.0135f), Statue.Circle(18), Vector3.up, true, 175); DgStud(g, stone, -1, 0.0062f, -0.052f, 0, 0.0056f);
            if (g.Fine) for (int i = 0; i < 8; i++) foreach (float m in DgTwo) g.Ball(silver, V(m * 0.0064f, -0.052f + 0.0088f * Sn(i * Tau / 8), 0.0088f * Cs(i * Tau / 8)), 0.0013f); DgSeat(g);
        }

        /// <summary>Tier 5: plated with gold, and somebody who could write wished its owner's enemies no good: the runes still smoulder. Black hilt, horns turned to the holder.</summary>
        [Relic("Golden Dagger", 0.295f)]
        private static void DgGolden(Forge g)
        {
            var (core, cord, gold, stone) = DgHouse(g, 0x201C1E, Stuff.Gold, 0xF0B63C, 0xD02018, 0.7f); int body = g.Mat(Stuff.Gold, 0xF0A030, 1, 0, 2), edge = g.Mat(Stuff.Gold, 0xFFE890, 1.35f, 0, 2), black = g.Mat(Stuff.Chitin, 0x1C181C, 0.9f), rune = g.Mat(Stuff.Glow, 0xE0301A, 1, 0.9f);
            Func<float, float> w = t => (0.0130f + 0.0085f * Sn(Math.Min(1, 0.15f + t * 1.1f) * 3.0f) * (0.4f + t)) * Forge.Point(t, 0.36f); g.Blade(body, edge, 0.042f, 0.246f, w, w, t => 0.0056f * (1.05f - 0.45f * t), null, black, true, 44); DgRunes(g, rune, 0.0034f, 0.066f, 0.186f, 8, 0.0105f);
            DgArms(g, black, 0.031f, 0.036f, -0.018f, 0.0074f, 0.0026f, 2.2f); if (g.Fine) foreach (float m in DgTwo) for (int i = 1; i < 5; i++) { float t = i * 0.20f; g.Ring(gold, V(0, 0.031f - 0.018f * (float)Sure.Pow(t, 2.2f), m * 0.036f * t), V(0, -0.35f * t, m).normalized, 0.0078f - 0.0046f * t, 0.0011f); }
            DgCollar(g, gold, 0.029f, 0.0185f, 0.0092f, 0.017f); DgStud(g, stone, gold, 0.0094f, 0.0375f, 0, 0.0050f);
            g.Handle(core, cord, -0.036f, 0.027f, 0.0095f, 0.86f); if (g.Fine) g.Wrap(gold, V(0, -0.034f, 0), V(0, 0.026f, 0), 0.0104f, 6.5f, 0.0011f, 0.0010f);
            DgTurned(g, gold, 8, true, 1, Dg2(-0.040f, 0.0080f), Dg2(-0.038f, 0.0122f), Dg2(-0.033f, 0.0108f)); foreach (float m in DgTwo) g.Horn(black, V(0, -0.040f, m * 0.006f), V(0, -0.35f, m).normalized, V(0, -0.75f, -m * 0.55f), 0.021f, 0.0046f); g.Gem(stone, V(0, -0.050f, 0), 0.0074f, 0.020f); DgSeat(g);
        }

        /// <summary>Tier 6: volcanic glass, struck to shape and never ground. Every bite of the hammer still shows; gold wire holds what would crack.</summary>
        [Relic("Obsidian Dagger", 0.295f)]
        private static void DgObsidian(Forge g)
        {
            var (core, cord, gold, stone) = DgHouse(g, 0x7A4E20, Stuff.Gold, 0xE0B850, 0xE05A20, 0.7f); int glass = g.Mat(Stuff.Chitin, 0x0A0E14, 0.9f), shard = g.Mat(Stuff.Chitin, 0x1E2A38, 1.1f), ember = g.Mat(Stuff.Glow, 0xE8501A, 0.9f, 0.7f);
            float Bite(float t, float n, float p) => 0.0028f * Math.Abs(Sn(t * n + p)) + 0.0014f * Math.Abs(Sn(t * n * 2.3f + p * 2)); g.Blade(glass, shard, 0.040f, 0.246f, t => (0.0205f - 0.0035f * t) * Forge.Point(t, 0.42f) - Bite(t, 25, 0.4f) * (1 - t), t => (0.0195f - 0.0030f * t) * Forge.Point(t, 0.34f) - Bite(t, 21, 1.9f) * (1 - t), t => (0.0066f + 0.0010f * Sn(t * 23)) * (1.05f - 0.55f * t), null, -1, true, 40);
            foreach (float m in DgTwo) for (int i = 0; i < (g.Fine ? 9 : 0); i++) { float t = 0.08f + i * 0.095f; foreach (float x in DgTwo) g.Loft(shard, new[] { V(x * 0.0040f, 0.044f + 0.196f * t, m * 0.0085f * (1.1f - t)), V(x * 0.0058f, 0.048f + 0.196f * t, m * 0.0075f * (1.1f - t)), V(x * 0.0054f, 0.056f + 0.196f * t, m * 0.0045f * (1.1f - t)) }, q => Dg2(0.0056f, 0.0022f) * (1.02f - 0.95f * q), Statue.Edge4, V(0, 0.3f, m), true, 175); }
            if (g.Fine) DgInlay(g, ember, 0.0064f, 0.0008f, Dg2(0.058f, -0.001f), Dg2(0.074f, 0.002f), Dg2(0.088f, -0.002f), Dg2(0.108f, 0.0015f), Dg2(0.122f, -0.001f)); foreach (float y in new[] { 0.050f, 0.056f, 0.062f }) g.Loft(gold, new[] { V(0, y, 0), V(0, y + 0.0032f, 0) }, t => Dg2(0.0212f, 0.0082f), Statue.Edge6, Vector3.forward, true, 170);
            DgArms(g, gold, 0.030f, 0.037f, 0.004f, 0.0072f, 0.0050f, 2, 6, true); foreach (float m in DgTwo) g.Loft(glass, new[] { V(0, 0.034f, m * 0.032f), V(0, 0.036f, m * 0.038f), V(0, 0.043f, m * 0.052f) }, t => Dg2(0.0068f, 0.0068f) * (t < 0.1f ? 0.7f : 1.02f - t * 0.98f), Statue.Edge6, Vector3.up, true, 175);
            DgCollar(g, gold, 0.028f, 0.0190f, 0.0094f, 0.018f); DgStud(g, stone, gold, 0.0096f, 0.037f, 0, 0.0052f); g.Handle(core, cord, -0.036f, 0.026f, 0.0096f, 0.86f); DgTurned(g, gold, 8, true, 1, Dg2(-0.045f, 0.0100f), Dg2(-0.042f, 0.0128f), Dg2(-0.036f, 0.0122f), Dg2(-0.033f, 0.0104f)); g.Gem(glass, V(0, -0.050f, 0), 0.0106f, 0.026f, 7); DgSeat(g);
        }

        /// <summary>Tier 7: mithril, blue as deep ice and light as a feather, with a river of gold let into it. Wings for a guard, since it wants to fly.</summary>
        [Relic("Mithril Dagger", 0.305f)]
        private static void DgMithril(Forge g)
        {
            var (core, cord, gold, stone) = DgHouse(g, 0x5A3A1C, Stuff.Gold, 0xF2CC3C, 0xE82020, 0.8f); int blue = g.Mat(Stuff.Chitin, 0x2A78D0, 1.05f), edge = g.Mat(Stuff.Steel, 0xBFE4FF, 1.3f, 0, 4), deep = g.Mat(Stuff.Crystal, 0x1C58B0, 1, 0.2f), feather = g.Mat(Stuff.Gold, 0xF6DA70, 1.05f);
            Func<float, float> w = t => (0.0150f - 0.0030f * Sn(t * 3.1f) + 0.0040f * DgDip(t, 0.66f, 0.16f)) * Forge.Point(t, 0.32f); g.Blade(blue, edge, 0.044f, 0.258f, w, w, t => 0.0052f * (1.05f - 0.5f * t), null, deep, true, 46);
            DgInlay(g, gold, 0.0040f, 0.0012f, DgWave(0.062f, 0.222f, 0.0050f, 3, g.Fine ? 36 : 12)); if (g.Fine) { DgInlay(g, gold, 0.0040f, 0.0008f, DgWave(0.062f, 0.222f, 0.0050f, 3, 36, 3.14159f)); for (int i = 0; i < 5; i++) DgStud(g, stone, -1, 0.0036f, 0.0755f + i * 0.0268f, 0, 0.0020f); }
            foreach (float m in DgTwo) g.Wing(feather, gold, V(0, 0.032f, m * 0.008f), V(0, 0.026f, m * 0.034f), V(0, -0.020f, m * 0.014f), g.Fine ? 8 : 4, 0.0046f);
            DgCollar(g, gold, 0.026f, 0.0170f, 0.0092f, 0.022f); DgStud(g, stone, gold, 0.0094f, 0.037f, 0, 0.0056f); g.Handle(core, cord, -0.036f, 0.026f, 0.0094f, 0.86f); if (g.Fine) g.Wrap(gold, V(0, -0.034f, 0), V(0, 0.025f, 0), 0.0103f, 6.5f, 0.0012f, 0.0010f);
            DgTurned(g, gold, 16, false, 1, Dg2(-0.043f, 0.0060f), Dg2(-0.040f, 0.0120f), Dg2(-0.036f, 0.0126f), Dg2(-0.033f, 0.0102f)); g.Ball(stone, V(0, -0.050f, 0), 0.0082f); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.785f; g.Horn(gold, V(Cs(a) * 0.0080f, -0.041f, Sn(a) * 0.0080f), V(Cs(a) * 0.35f, -1, Sn(a) * 0.35f).normalized, V(-Cs(a), 0, -Sn(a)) * 0.6f, 0.018f, 0.0024f, 0, 6); } DgSeat(g);
        }

        /// <summary>Tier 8: the blade is the flame. A tongue of red steel with fire for an edge, standing in a black brazier.</summary>
        [Relic("Fire Dagger", 0.30f)]
        private static void DgFire(Forge g)
        {
            var (core, cord, black, stone) = DgHouse(g, 0x6A4018, Stuff.Chitin, 0x201A1C, 0xFFB030, 1.1f); int red = g.Mat(Stuff.Crystal, 0x9A1014, 1, 0.12f), hot = g.Mat(Stuff.Glow, 0xF07A18, 0.9f, 0.3f), flame = g.Mat(Stuff.Glow, 0xF0A030, 0.95f, 0.35f), gold = g.Mat(Stuff.Gold, 0xF0C050);
            Func<float, float> lean = t => 0.0075f * Sn(t * 9.0f) * (1 - 0.5f * t); g.Blade(red, hot, 0.046f, 0.252f, t => (0.0185f - 0.0060f * t + 0.0030f * Sn(t * 9 + 0.8f)) * Forge.Point(t, 0.40f), t => (0.0185f - 0.0060f * t - 0.0030f * Sn(t * 9 + 0.8f)) * Forge.Point(t, 0.40f), t => 0.0060f * (1.05f - 0.55f * t), lean, -1, true, 48);
            if (g.Fine) { DgInlay(g, hot, 0.0058f, 0.0011f, DgWave(0.060f, 0.200f, 0.0070f, 1.3f, 20)); }
            for (int i = 0; i < (g.Fine ? 9 : 5); i++) { float m = (i & 1) == 0 ? 1 : -1, t = 0.05f + 0.085f * i; g.Loft(flame, Curve(g.N(9), q => V(0.001f * m, 0.048f + 0.206f * t + 0.034f * q, m * (0.0145f - 0.005f * t) + lean(t) + m * (0.0115f * Sn(q * 2.4f)) * (1 - 0.3f * t))), q => Dg2(0.0042f, 0.0022f) * (1.03f - q) * (0.5f + 1.3f * Sn(Math.Min(1, q * 1.5f + 0.2f) * 2.4f)), Statue.Circle6, Vector3.forward, false); }
            // a brazier's claws
            for (int i = 0; i < 6; i++) { float a = i * Tau / 6; g.Tube(black, Curve(g.N(10), t => V(Cs(a) * (0.008f + 0.012f * Sn(t * 2.3f)) * 0.62f, 0.026f + 0.036f * t, Sn(a) * (0.008f + 0.019f * Sn(t * 2.3f)))), t => 0.0036f * (1.12f - 0.85f * t), 7); } DgArms(g, black, 0.032f, 0.038f, 0.022f, 0.0066f, 0.0012f, 2.6f); foreach (float m in DgTwo) g.Ring(gold, V(0, 0.0335f, m * 0.020f), Vector3.forward, 0.0062f, 0.0014f);
            DgTurned(g, black, 8, true, 0.8f, Dg2(0.022f, 0.0110f), Dg2(0.026f, 0.0165f), Dg2(0.032f, 0.0180f), Dg2(0.037f, 0.0125f)); DgStud(g, stone, gold, 0.0132f, 0.0295f, 0, 0.0044f); g.Handle(core, cord, -0.036f, 0.023f, 0.0096f, 0.86f); DgTurned(g, black, 8, true, 1, Dg2(-0.043f, 0.0090f), Dg2(-0.040f, 0.0132f), Dg2(-0.034f, 0.0108f)); g.Flames(flame, V(0, -0.041f, 0), Vector3.down, 0.023f, g.Fine ? 6 : 3, 0.0052f); g.Ball(stone, V(0, -0.044f, 0), 0.0068f); DgSeat(g);
        }

        /// <summary>Tier 9: a druid's talon out of some raging thing, grown into antler and ivy, which are still alive.</summary>
        [Relic("Ragetalon Dagger", 0.30f)]
        private static void DgRagetalon(Forge g)
        {
            var (core, cord, gold, stone) = DgHouse(g, 0x6A4520, Stuff.Gold, 0xDDB24A, 0xE050F0, 1.0f); int claw = g.Mat(Stuff.Crystal, 0x7C1690, 1.05f, 0.08f), edge = g.Mat(Stuff.Crystal, 0xD058E4, 1.1f, 0.25f), horn = g.Mat(Stuff.Bone, 0xC8A878, 0.95f), vine = g.Mat(Stuff.Wood, 0x5A6A2A, 1), leaf = g.Mat(Stuff.Leaf, 0x6E9A34, 1.1f), rune = g.Mat(Stuff.Glow, 0xF090FF, 0.9f, 0.7f);
            Vector3 Way(float t) => V(0, 0.040f + 0.212f * t, -0.010f * Sn(t * 3.1f) - 0.004f + 0.034f * t * t * t); DgFang(g, claw, edge, Way, t => 0.0205f * (1 - 0.45f * t) * Forge.Point(t, 0.50f), t => 0.0076f * (1.03f - 0.9f * t), 40);
            foreach (float m in DgTwo) if (g.Fine) for (int i = 0; i < 3; i++) g.Tube(rune, Curve(10, t => { var p = Way(0.16f + 0.19f * i + 0.13f * t); return p + V(m * (0.0074f - 0.0062f * (0.16f + 0.19f * i + 0.13f * t)), 0, -0.004f + 0.0045f * Sn(t * 6.28f)); }), t => 0.0011f * Sn(0.2f + t * 2.7f), 5);
            // antlers and what climbs on them
            foreach (float m in DgTwo) { g.Tube(horn, Curve(g.N(12), t => V(0, 0.030f + 0.030f * t * t, m * (0.006f + 0.036f * Sn(t * 1.5f)))), t => 0.0066f - 0.0044f * t, 8); g.Horn(horn, V(0, 0.034f, m * 0.024f), V(0, 0.35f, m).normalized, V(0, 0.5f, 0), 0.018f, 0.0036f); g.Horn(horn, V(0, 0.032f, m * 0.018f), V(0, -0.6f, m * 0.8f).normalized, V(0, 0.4f, m * 0.3f), 0.014f, 0.0032f); }
            DgCollar(g, gold, 0.026f, 0.0180f, 0.0096f, 0.018f); DgStud(g, stone, gold, 0.0098f, 0.035f, 0, 0.0056f); if (g.Fine) { DgInlay(g, vine, 0.0078f, 0.0012f, DgWave(0.044f, 0.112f, 0.0085f, 1.4f, 20)); for (int i = 0; i < 6; i++) foreach (float x in DgTwo) g.Leaf(leaf, V(x * 0.0080f, 0.046f + i * 0.0115f, 0.006f * Sn(i * 1.5f)), V(x * 0.35f, 0.8f, (i & 1) == 0 ? 1 : -1), 0.0125f); }
            g.Handle(core, cord, -0.036f, 0.025f, 0.0096f, 0.86f); if (g.Fine) g.Vines(vine, V(0, -0.040f, 0), V(0, 0.028f, 0), 0.0112f, 0.0015f, 1, 2.2f, leaf); DgTurned(g, horn, 10, false, 1, Dg2(-0.047f, 0.0100f), Dg2(-0.044f, 0.0138f), Dg2(-0.039f, 0.0126f), Dg2(-0.034f, 0.0100f)); for (int i = 0; i < 5; i++) { float a = i * Tau / 5; g.Horn(horn, V(Cs(a) * 0.009f, -0.043f, Sn(a) * 0.009f), V(Cs(a) * 0.5f, -1, Sn(a) * 0.5f).normalized, V(-Cs(a), 0, -Sn(a)) * 0.7f, 0.018f, 0.0030f); } g.Ball(stone, V(0, -0.050f, 0), 0.0066f); DgSeat(g);
        }

        /// <summary>Tier 10: no blade was made here. A smith split one emerald until it cut, and let the splinters stay where they stood.</summary>
        [Relic("Emeraldshard Dagger", 0.305f)]
        private static void DgEmerald(Forge g)
        {
            var (core, cord, gold, stone) = DgHouse(g, 0x6A4520, Stuff.Gold, 0xE8C050, 0x30E070, 0.8f); int deep = g.Mat(Stuff.Crystal, 0x128A44, 1.05f, 0.18f), light = g.Mat(Stuff.Crystal, 0x3CE080, 1.1f, 0.40f);
            void Shard(int slot, float y0, float z0, float y1, float z1, float r, float flat) => g.Loft(slot, new[] { V(0, y0, z0), Vector3.Lerp(V(0, y0, z0), V(0, y1, z1), 0.10f), Vector3.Lerp(V(0, y0, z0), V(0, y1, z1), 0.62f), Vector3.Lerp(V(0, y0, z0), V(0, y1, z1), 0.84f), V(0, y1, z1) }, t => Dg2(r, r * flat) * (t < 0.1f ? 0.7f : t < 0.3f ? 1 : t < 0.6f ? 0.94f : t < 0.8f ? 0.56f : 0.01f), new[] { Dg2(1, 0), Dg2(0.45f, 0.8f), Dg2(-0.2f, 1), Dg2(-1, 0.15f), Dg2(-0.55f, -0.8f), Dg2(0.3f, -1) }, Vector3.forward, true, 180);
            Shard(deep, 0.034f, 0, 0.262f, 0.004f, 0.0170f, 0.62f); Shard(light, 0.040f, 0.010f, 0.190f, 0.0165f, 0.0085f, 0.85f); Shard(light, 0.036f, -0.011f, 0.152f, -0.0215f, 0.0088f, 0.85f); Shard(deep, 0.036f, 0.014f, 0.122f, 0.031f, 0.0066f, 0.9f); Shard(light, 0.036f, -0.013f, 0.096f, -0.036f, 0.0056f, 0.9f);
            if (g.Fine) { foreach (float x in DgTwo) { g.Loft(light, new[] { V(x * 0.006f, 0.042f, -0.003f), V(x * 0.0115f, 0.056f, -0.003f), V(x * 0.0125f, 0.094f, -0.002f), V(x * 0.0085f, 0.118f, -0.001f) }, t => Vector2.one * 0.0042f * (t < 0.7f ? 1 : 0.05f), Statue.Circle6, Vector3.forward, true, 180); g.Loft(deep, new[] { V(x * 0.006f, 0.042f, 0.006f), V(x * 0.0115f, 0.050f, 0.007f), V(x * 0.0130f, 0.070f, 0.008f), V(x * 0.0110f, 0.084f, 0.009f) }, t => Vector2.one * 0.0036f * (t < 0.7f ? 1 : 0.05f), Statue.Circle6, Vector3.forward, true, 180); } }
            // golden claws hold them
            for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; g.Tube(gold, Curve(g.N(8), t => V(Cs(a) * (0.0085f + 0.006f * Sn(t * 2.6f)), 0.026f + 0.032f * t, Sn(a) * (0.011f + 0.012f * Sn(t * 2.6f)))), t => 0.0032f * (1.1f - 0.8f * t), 6); }
            DgArms(g, gold, 0.029f, 0.038f, -0.008f, 0.0070f, 0.0036f, 2, 8, true); foreach (float m in DgTwo) { g.Ring(gold, V(0, 0.0215f, m * 0.0375f), Vector3.right, 0.0070f, 0.0020f); g.Gem(stone, V(0, 0.0215f, m * 0.0375f), 0.0056f, 0.017f); } DgTurned(g, gold, 12, true, 0.8f, Dg2(0.021f, 0.0110f), Dg2(0.024f, 0.0175f), Dg2(0.030f, 0.0185f), Dg2(0.034f, 0.0130f)); DgStud(g, stone, gold, 0.0136f, 0.0275f, 0, 0.0044f);
            g.Handle(core, cord, -0.036f, 0.022f, 0.0096f, 0.86f); if (g.Fine) g.Wrap(gold, V(0, -0.034f, 0), V(0, 0.021f, 0), 0.0105f, 6, 0.0012f, 0.0010f); DgTurned(g, gold, 12, true, 1, Dg2(-0.044f, 0.0070f), Dg2(-0.041f, 0.0128f), Dg2(-0.036f, 0.0132f), Dg2(-0.033f, 0.0106f)); g.Crystals(light, V(0, -0.041f, 0), Vector3.down, 0.024f, g.Fine ? 6 : 3, 0.6f); DgSeat(g);
        }

        /// <summary>Tier 11: agate in its bands, cut along them into a claw, and a hand of gold and silver that has no intention of letting go.</summary>
        [Relic("Agateclaw Dagger", 0.305f)]
        private static void DgAgate(Forge g)
        {
            var (core, cord, silver, stone) = DgHouse(g, 0x3A2A50, Stuff.Steel, 0xC8CCD8, 0x7A40FF, 1.2f); int[] band = { g.Mat(Stuff.Crystal, 0x3A1494, 1.05f, 0.18f), g.Mat(Stuff.Crystal, 0x7C58E0, 1.1f, 0.30f), g.Mat(Stuff.Crystal, 0x50209C, 1, 0.12f), g.Mat(Stuff.Crystal, 0xB8A0F4, 1.1f, 0.35f) }; int gold = g.Mat(Stuff.Gold, 0xE8C050), dark = g.Mat(Stuff.Glow, 0x7A40FF, 1, 0.8f);
            // the claw: slices of stone, each its own colour
            Vector3 Way(float t) => V(0, 0.040f + 0.216f * t, -0.016f * Sn(t * 2.9f) + 0.030f * t * t); float W(float t) => 0.0215f * (1 - 0.40f * t) * Forge.Point(t, 0.55f); int n = g.Fine ? 17 : 8; var cuts = new float[n + 1]; for (int i = 1; i <= n; i++) cuts[i] = cuts[i - 1] + (i % 4 == 0 ? 0.5f : i % 2 == 0 ? 0.8f : 1.35f); for (int i = 0; i < n; i++) { float a = cuts[i] / cuts[n], b = cuts[i + 1] / cuts[n]; DgFang(g, band[i % 4], band[i % 4], t => Way(Mathf.Lerp(a, b, t)), t => W(Mathf.Lerp(a, b, t)) * (i % 4 == 3 ? 1.025f : 1), t => 0.0088f * (1.03f - 0.88f * Mathf.Lerp(a, b, t)) * (i % 4 == 3 ? 1.05f : 1), g.Fine ? 3 : 2, false); }
            // the hand
            foreach (float m in DgTwo) { g.Tube(gold, Curve(g.N(14), t => V(0, 0.029f + 0.040f * t * t, m * (0.007f + 0.030f * Sn(t * 1.9f)))), t => 0.0066f * (1.05f - 0.88f * t), 8); g.Horn(silver, V(0, 0.028f, m * 0.012f), V(0, -0.55f, m).normalized, V(0, 0.75f, m * 0.1f), 0.028f, 0.0044f); if (g.Fine) foreach (float t in new[] { 0.3f, 0.55f }) g.Ring(silver, V(0, 0.029f + 0.040f * t * t, m * (0.007f + 0.030f * Sn(t * 1.9f))), V(0, 0.6f * t, m).normalized, 0.0066f - 0.0042f * t, 0.0013f); }
            foreach (float x in DgTwo) foreach (float z in new[] { -0.010f, 0.004f }) g.Tube(silver, Curve(g.N(9), t => V(x * (0.0070f + 0.0060f * Sn(t * 2.6f)), 0.028f + 0.038f * t, z + 0.003f * t)), t => 0.0032f * (1.1f - 0.85f * t), 7);
            DgCollar(g, gold, 0.022f, 0.0180f, 0.0110f, 0.016f); DgStud(g, stone, silver, 0.0112f, 0.030f, 0, 0.0052f); g.Handle(core, cord, -0.036f, 0.022f, 0.0096f, 0.86f); if (g.Fine) g.Wrap(silver, V(0, -0.034f, 0), V(0, 0.021f, 0), 0.0105f, 6, 0.0012f, 0.0010f);
            DgTurned(g, silver, 10, true, 1, Dg2(-0.043f, 0.0080f), Dg2(-0.040f, 0.0130f), Dg2(-0.035f, 0.0124f), Dg2(-0.033f, 0.0104f)); for (int i = 0; i < 4; i++) { float a = i * Tau / 4 + 0.785f; g.Tube(gold, Curve(g.N(8), t => V(Cs(a), 0, Sn(a)) * (0.0060f + 0.0075f * Sn(t * 2.7f)) - V(0, 0.038f + 0.026f * t, 0)), t => 0.0027f * (1.1f - 0.85f * t), 6); } g.Ball(band[1], V(0, -0.050f, 0), 0.0088f); g.Ring(dark, V(0, -0.050f, 0), V(0.3f, 1, 0.2f).normalized, 0.0089f, 0.0008f); DgSeat(g);
        }

        /// <summary>Tier 12: felsteel, red all the way through. It hates; it has an eye to pick out whom. White metal keeps the hand off it.</summary>
        [Relic("Dagger of Foul Malevolence", 0.315f)]
        private static void DgFoul(Forge g)
        {
            var (core, cord, white, stone) = DgHouse(g, 0x3A3236, Stuff.Steel, 0xE8E4E4, 0xFF3028, 1.2f, 1.05f); int fel = g.Mat(Stuff.Chitin, 0xD8181C, 1.1f), edge = g.Mat(Stuff.Steel, 0xF4A09C, 1.25f, 0, 4), vein = g.Mat(Stuff.Glow, 0xFF3420, 1, 0.9f), dark = g.Mat(Stuff.Chitin, 0x2A1214, 1), ball = g.Mat(Stuff.Eye, 0xF0D8B8), iris = g.Mat(Stuff.Glow, 0xE02018, 1, 0.8f), black = g.Mat(Stuff.Chitin, 0x080404);
            float Barb(float t, float n, float p) { float a = DgSaw(t + p, n); return 0.0075f * a * a * a * (1 - 0.55f * t); } Func<float, float> bas = t => (0.0150f + 0.0035f * Sn(t * 6.0f)) * Forge.Point(t, 0.36f); g.Blade(fel, edge, 0.050f, 0.268f, t => bas(t) + (t < 0.76f ? Barb(t, 5.3f, 0) : 0), t => bas(t) + (t < 0.76f ? Barb(t, 5.3f, 0.09f) : 0), t => 0.0062f * (1.05f - 0.5f * t), null, dark, true, 84);
            if (g.Fine) { DgInlay(g, vein, 0.0040f, 0.0012f, DgWave(0.072f, 0.224f, 0.0026f, 4, 32)); for (int i = 0; i < 6; i++) { float y = 0.084f + 0.022f * i, m = (i & 1) == 0 ? 1 : -1; DgInlay(g, vein, 0.0052f, 0.0008f, Dg2(y, 0), Dg2(y + 0.006f, m * 0.0045f), Dg2(y + 0.012f, m * 0.0078f)); } } else DgInlay(g, vein, 0.0046f, 0.0018f, Dg2(0.072f, 0), Dg2(0.150f, 0), Dg2(0.226f, 0));
            // lids and lashes of white metal round the eye
            foreach (float m in DgTwo) { g.Tube(white, Curve(g.N(16), t => V(0, 0.034f + 0.030f * t * t - 0.006f * Sn(t * 3.1f), m * 0.046f * (float)Sure.Pow(t, 0.85f))), t => 0.0078f * (1.03f - 0.93f * t), 8, true); g.Horn(white, V(0, 0.032f, m * 0.016f), V(0, -0.8f, m * 0.9f).normalized, V(0, 0.35f, 0.25f * m), 0.027f, 0.0048f); g.Horn(white, V(0, 0.040f, m * 0.010f), V(0, 1, m * 0.55f).normalized, V(0, 0, -m * 0.3f), 0.030f, 0.0042f); }
            var body = g.Clay(white, 0.0022f); body.Lumps.Add(Ball(V(0, 0.036f, 0), V(0.0115f, 0.0165f, 0.0180f), 0)); foreach (float x in DgTwo) body.Lumps.Add(Cut(Ball(V(x * 0.0125f, 0.036f, 0), V(0.0065f, 0.0080f, 0.0120f), 0), 0.002f)); foreach (float x in DgTwo) g.Eye(ball, iris, black, g.Fine ? white : -1, V(x * 0.0058f, 0.036f, 0), V(x, 0, 0), 0.0078f, true);
            g.Handle(core, cord, -0.038f, 0.022f, 0.0098f, 0.86f); if (g.Fine) g.Wrap(vein, V(0, -0.036f, 0), V(0, 0.021f, 0), 0.0100f, 6, 0.0009f, 0.0008f); DgTurned(g, white, 8, true, 1, Dg2(-0.047f, 0.0080f), Dg2(-0.043f, 0.0134f), Dg2(-0.037f, 0.0128f), Dg2(-0.034f, 0.0106f)); for (int i = 0; i < 3; i++) { float a = i * Tau / 3 + 0.5f; g.Horn(white, V(Cs(a) * 0.010f, -0.041f, Sn(a) * 0.010f), V(Cs(a) * 0.55f, -1, Sn(a) * 0.55f).normalized, V(-Cs(a), 0, -Sn(a)) * 0.95f, 0.026f, 0.0038f); } g.Gem(stone, V(0, -0.052f, 0), 0.0072f, 0.022f); DgSeat(g);
        }

        /// <summary>Tier 13: moonsteel, orange as the moon when something is wrong with it. She stands in the guard, eclipsed; the spells that turned her run round the blade.</summary>
        [Relic("Dagger of Sinister Deeds", 0.325f)]
        private static void DgSinister(Forge g)
        {
            var (core, cord, white, stone) = DgHouse(g, 0x34302E, Stuff.Steel, 0xF0EEEA, 0xFF8A20, 1.2f, 1.05f); int moon = g.Mat(Stuff.Chitin, 0xF87A10, 1.12f), edge = g.Mat(Stuff.Steel, 0xFFD8B0, 1.3f, 0, 4), rune = g.Mat(Stuff.Glow, 0xFFA038, 1, 1.0f), dark = g.Mat(Stuff.Chitin, 0x2A160A, 1), black = g.Mat(Stuff.Crystal, 0x100A0C, 1);
            // crescents bitten out of the blade
            Func<float, float> bas = t => (0.0215f - 0.0050f * t) * Forge.Point(t, 0.42f), bite = t => 0.0095f * DgDip(t, 0.16f, 0.085f) + 0.0060f * DgDip(t, 0.46f, 0.075f); g.Blade(moon, edge, 0.064f, 0.276f, t => bas(t) - bite(t), t => bas(t) - bite(t), t => 0.0064f * (1.05f - 0.5f * t), null, dark, true, 64); DgRunes(g, rune, 0.0046f, 0.096f, 0.222f, 7, 0.0110f, 0, 2);
            // the eclipse
            var o = V(0, 0.046f, 0); g.Loft(black, new[] { o - V(0.0074f, 0, 0), o - V(0.0050f, 0, 0), o + V(0.0050f, 0, 0), o + V(0.0074f, 0, 0) }, t => Vector2.one * (t < 0.1f || t > 0.9f ? 0.0110f : 0.0142f), Statue.Circle(g.Fine ? 24 : 12), Vector3.up, true, 170); g.Ring(rune, o, Vector3.right, 0.0150f, 0.0015f);
            foreach (float m in DgTwo) { g.Loft(white, Curve(g.N(24), t => o + V(0, -0.0215f * Cs(t * 2.55f), m * 0.0215f * Sn(t * 2.55f)) + V(0, 0.010f * t * t, m * 0.006f * t)), t => Dg2(0.0056f * (1.03f - t), 0.0070f * (1.03f - 0.9f * t)), Statue.Edge6, Vector3.right, true, 180); g.Tube(white, Curve(g.N(12), t => V(0, 0.028f - 0.014f * t * t, m * (0.008f + 0.038f * t))), t => 0.0066f * (1.03f - 0.94f * t), 6, true); g.Horn(white, V(0, 0.026f, m * 0.022f), V(0, 0.8f, m).normalized, V(0, 0.6f, 0), 0.024f, 0.0036f); }
            if (g.Fine) for (int i = 0; i < 9; i++) { float a = (i + 0.5f) * Tau / 9; foreach (float x in DgTwo) DgBead(g, white, o + V(x * 0.0068f, Sn(a) * 0.0118f, Cs(a) * 0.0118f), V(x, 0, 0), 0.0014f, 0.0014f, 6); }
            DgTurned(g, white, 8, true, 0.8f, Dg2(0.018f, 0.0110f), Dg2(0.021f, 0.0155f), Dg2(0.028f, 0.0150f), Dg2(0.032f, 0.0110f)); g.Handle(core, cord, -0.040f, 0.019f, 0.0098f, 0.86f); if (g.Fine) g.Wrap(white, V(0, -0.038f, 0), V(0, 0.018f, 0), 0.0107f, 6, 0.0012f, 0.0010f);
            DgTurned(g, white, 8, true, 1, Dg2(-0.047f, 0.0090f), Dg2(-0.044f, 0.0130f), Dg2(-0.038f, 0.0126f), Dg2(-0.036f, 0.0106f)); g.Skull(white, rune, V(0.001f, -0.056f, 0), 0.0165f, true); foreach (float m in DgTwo) g.Horn(white, V(0, -0.050f, m * 0.011f), V(0, 0.15f, m).normalized, V(0, -1.0f, -0.35f * m), 0.022f, 0.0036f); g.Ball(stone, V(0, -0.047f, 0), 0.0060f); DgSeat(g);
        }

        /// <summary>Tier 14: a feud of many generations made of one jagged blue bolt. It has broken with rage and will not lie down; its own barbs hold it together, chains hold it to the hilt.</summary>
        [Relic("Dagger of Dire Hatred", 0.335f)]
        private static void DgDire(Forge g)
        {
            var (core, cord, white, stone) = DgHouse(g, 0x26262E, Stuff.Steel, 0xF2F4FA, 0x4060FF, 1.4f, 1.05f); int blue = g.Mat(Stuff.Chitin, 0x2A48E0, 1.1f), edge = g.Mat(Stuff.Steel, 0xB8C8FF, 1.35f, 0, 4), rage = g.Mat(Stuff.Glow, 0x5A80FF, 1.05f, 1.2f), dark = g.Mat(Stuff.Chitin, 0x0C1030, 1), black = g.Mat(Stuff.Chitin, 0x20222C, 1);
            // three pieces of a bolt, each set a little beside the last
            float[] y0 = { 0.052f, 0.124f, 0.190f }, y1 = { 0.130f, 0.196f, 0.284f }, off = { -0.003f, 0.0045f, -0.001f }, tilt = { 0.010f, -0.012f, 0.006f }; for (int i = 0; i < 3; i++) { int k = i; float big = 1.12f - 0.17f * i; g.Blade(blue, edge, y0[i], y1[i], t => 0.0178f * big * (k == 2 ? Forge.Point(t, 0.85f) : 1 - 0.22f * t + 0.25f * t * t) + 0.0110f * big * (float)Sure.Pow(DgSaw(t + 0.15f * k, k == 2 ? 2.4f : 2.0f), 3) * (1 - 0.8f * t * (k == 2 ? 1 : 0)), t => 0.0170f * big * (k == 2 ? Forge.Point(t, 0.85f) : 1 - 0.25f * t + 0.25f * t * t) + 0.0120f * big * (float)Sure.Pow(DgSaw(t + 0.45f + 0.1f * k, k == 2 ? 2.2f : 1.8f), 3) * (1 - 0.8f * t * (k == 2 ? 1 : 0)), t => 0.0070f * big * (k == 2 ? 1.05f - 0.75f * t : 1), t => off[k] + tilt[k] * (t - 0.5f), dark, true, g.Fine ? 44 : 30); }
            foreach (float x in DgTwo) for (int i = 0; i < 2; i++) g.Tube(rage, new[] { V(x * 0.0058f, y1[i] - 0.008f, -0.016f), V(x * 0.0072f, y1[i] - 0.001f, -0.006f), V(x * 0.0074f, y1[i] - 0.009f, 0.002f), V(x * 0.0070f, y1[i] - 0.002f, 0.009f), V(x * 0.0058f, y1[i] - 0.007f, 0.017f) }, t => 0.0014f, 5, true); DgRunes(g, rage, 0.0046f, 0.074f, 0.236f, 8, 0.0120f, 0, 5);
            // a guard of six blades and an angry brow
            foreach (float m in DgTwo) { DgFang(g, white, white, t => DgBow(V(0, 0.032f, m * 0.008f), V(0, 0.026f, m * 0.044f), V(0, 0.076f, m * 0.050f), t), t => 0.0078f * (1.03f - t), t => 0.0062f * (1.03f - 0.85f * t), 18, true, true); DgFang(g, white, white, t => DgBow(V(0, 0.034f, m * 0.006f), V(0, 0.046f, m * 0.028f), V(0, 0.082f, m * 0.026f), t), t => 0.0062f * (1.03f - t), t => 0.0056f * (1.03f - 0.85f * t), 14, true, true); DgFang(g, white, white, t => DgBow(V(0, 0.026f, m * 0.008f), V(0, 0.020f, m * 0.034f), V(0, 0.004f, m * 0.038f), t), t => 0.0058f * (1.03f - t), t => 0.0050f * (1.03f - 0.85f * t), 14, true, true); }
            var brow = g.Clay(white, 0.0023f); brow.Lumps.Add(Ball(V(0, 0.038f, 0), V(0.0120f, 0.0190f, 0.0165f), 0)); foreach (float x in DgTwo) foreach (float m in DgTwo) { brow.Lumps.Add(Cone(V(x * 0.0085f, 0.040f, m * 0.0015f), V(x * 0.0075f, 0.052f, m * 0.0150f), 0.0042f, 0.0026f, 0, 0.003f)); brow.Lumps.Add(Cut(Ball(V(x * 0.0125f, 0.037f, m * 0.0068f), V(0.0050f, 0.0040f, 0.0052f), 0), 0.0015f)); } foreach (float x in DgTwo) foreach (float m in DgTwo) g.Ball(rage, V(x * 0.0092f, 0.037f, m * 0.0066f), 0.0032f);
            if (g.Fine) foreach (float m in DgTwo) g.Chain(black, V(0.0090f, 0.050f, m * 0.018f), V(0.0080f, 0.100f, -m * 0.012f), 0.002f, 0.0048f); if (g.Fine) foreach (float m in DgTwo) g.Chain(black, V(-0.0090f, 0.050f, m * 0.018f), V(-0.0080f, 0.100f, -m * 0.012f), 0.002f, 0.0048f);
            g.Handle(core, cord, -0.040f, 0.022f, 0.0100f, 0.86f); if (g.Fine) g.Wrap(rage, V(0, -0.038f, 0), V(0, 0.021f, 0), 0.0102f, 6, 0.0009f, 0.0008f); DgTurned(g, white, 8, true, 1, Dg2(-0.050f, 0.0080f), Dg2(-0.046f, 0.0142f), Dg2(-0.039f, 0.0134f), Dg2(-0.036f, 0.0108f)); foreach (float m in DgTwo) DgFang(g, white, white, t => DgBow(V(0, -0.042f, m * 0.008f), V(0, -0.050f, m * 0.028f), V(0, -0.074f, m * 0.006f), t), t => 0.0056f * (1.03f - t), t => 0.0050f * (1.03f - 0.85f * t), 12, true, true); g.Gem(stone, V(0, -0.057f, 0), 0.0080f, 0.024f); DgSeat(g, false, 0.017f);
        }
    }
}
