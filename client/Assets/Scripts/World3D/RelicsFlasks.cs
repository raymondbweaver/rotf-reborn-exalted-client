using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Poisons, skulls, traps and prisms: what their models are put together from. All of it starts with Fl.
    public static partial class Sculptor
    {
        /// <summary>The side of a turned body: height and radius from below upward, smooth between the places given and never beyond them. Round: how far it reaches at an angle (0: toward the front, -z), Flat: how deep.</summary>
        private sealed class FlForm
        {
            public readonly List<float> Y = new List<float>(), R = new List<float>(); public Func<float, float> Round = a => 1; public float Flat = 1;
            public FlForm(int per, params float[] p)
            {
                int n = p.Length / 2; var d = new float[n]; float Rise(int i) => (p[i * 2 + 3] - p[i * 2 + 1]) / Math.Max(1e-5f, p[i * 2 + 2] - p[i * 2]);
                for (int i = 0; i < n; i++) { if (i == 0) d[i] = Rise(0); else if (i == n - 1) d[i] = Rise(n - 2); else { float a = Rise(i - 1), b = Rise(i); d[i] = a * b <= 0 ? 0 : 2 * a * b / (a + b); } }
                for (int i = 0; i + 1 < n; i++) for (int k = 0; k < per; k++) { float t = k / (float)per, h = p[i * 2 + 2] - p[i * 2], t2 = t * t, t3 = t2 * t; Y.Add(p[i * 2] + h * t); R.Add(Math.Max(0.0004f, (2 * t3 - 3 * t2 + 1) * p[i * 2 + 1] + (t3 - 2 * t2 + t) * h * d[i] + (3 * t2 - 2 * t3) * p[i * 2 + 3] + (t3 - t2) * h * d[i + 1])); }
                Y.Add(p[n * 2 - 2]); R.Add(p[n * 2 - 1]);
            }
            public float At(float y) { if (y <= Y[0]) return R[0]; for (int i = 1; i < Y.Count; i++) if (y <= Y[i]) return Mathf.Lerp(R[i - 1], R[i], (y - Y[i - 1]) / Math.Max(1e-6f, Y[i] - Y[i - 1])); return R[R.Count - 1]; }
            /// <summary>A place on its side, off: away from it.</summary>
            public Vector3 On(float a, float y, float off = 0) { float r = At(y) * Round(a) + off; return V(Sn(a) * r, y, -Cs(a) * r * Flat); }
            public Vector3 Out(float a) => Statue.Unit(V(Sn(a), 0, -Cs(a) / Flat), Vector3.back);
        }
        private static Func<float, float> FlSquare(float how, int sides = 4) => a => { float w = Tau / sides, x = (float)(a / w - Math.Round(a / w)) * w; return Mathf.Lerp(1, Cs(w / 2) / Cs(x) * 1.12f, how); };
        private static Vector2[] FlRound(FlForm f, int n) { var o = new Vector2[n]; for (int i = 0; i < n; i++) { float a = -i * Tau / n; o[i] = new Vector2(Sn(a), Cs(a) * f.Flat) * f.Round(a); } return o; }
        /// <summary>The part of a turned body between two heights, grown by a little.</summary>
        private static void FlBody(Forge g, int slot, FlForm f, float y0, float y1, float grow = 0, int sides = 26, bool sharp = false, byte edge = 145)
        {
            var at = new List<Vector3> { V(0, y0, 0) }; var r = new List<float> { f.At(y0) + grow }; int skip = g.Fine ? 1 : 2; for (int i = 0; i < f.Y.Count; i += skip) if (f.Y[i] > y0 + 1e-4f && f.Y[i] < y1 - 1e-4f) { at.Add(V(0, f.Y[i], 0)); r.Add(f.R[i] + grow); } at.Add(V(0, y1, 0)); r.Add(f.At(y1) + grow);
            g.Loft(slot, at, t => Vector2.one * r[(int)Math.Round(t * (r.Count - 1))], FlRound(f, g.Fine || sharp ? sides : Math.Max(8, sides / 2)), Vector3.right, sharp, edge);
        }
        private static void FlTurned(Forge g, int slot, int sides, bool sharp, params float[] p) { var f = new FlForm(sharp ? 1 : 3, p); FlBody(g, slot, f, p[0], p[p.Length - 2], 0, sides, sharp); }
        /// <summary>A bottle: the brew below its level, clear glass above, and the bright line where they meet.</summary>
        private static void FlBottle(Forge g, int glass, int brew, int line, FlForm f, float level, int sides = 26, bool sharp = false) { float lo = f.Y[0], hi = f.Y[f.Y.Count - 1]; FlBody(g, brew, f, lo, level, -0.0006f, sides, sharp); FlBody(g, glass, f, level, hi, 0, sides, sharp); if (line >= 0) FlHoop(g, line, f, level, 0.0013f, 0.0004f); }
        /// <summary>A hoop round a turned body.</summary>
        private static void FlHoop(Forge g, int slot, FlForm f, float y, float thick, float off = 0.001f, float high = 1) => g.Loft(slot, Curve(g.N(36), t => f.On(t * Tau, y, off)), t => new Vector2(thick * high, thick), Statue.Circle6, Vector3.up, false, 170);
        /// <summary>A band that runs up its side.</summary>
        private static void FlStrap(Forge g, int slot, FlForm f, float a, float y0, float y1, float wide, float thick, float lean = 0) => g.Loft(slot, Curve(g.N(16), t => f.On(a + lean * t, Mathf.Lerp(y0, y1, t), thick * 0.4f)), t => new Vector2(wide, thick), Statue.Circle6, V(Cs(a), 0, Sn(a)), false, 170);
        private static void FlBubbles(Forge g, int slot, FlForm f, int n, float y0, float y1, float r) { if (!g.Fine) n = n / 3; for (int i = 0; i < n; i++) { float a = i * 2.4f, y = Mathf.Lerp(y0, y1, g.Rnd(0, 1)); FlDot(g, slot, f.On(a, y, -r * 0.35f), r * g.Rnd(0.45f, 1)); } }
        /// <summary>A ball with as many corners as its size deserves.</summary>
        private static void FlDot(Forge g, int slot, Vector3 at, float r, float high = 1) { if (!g.Fine && r < 0.0024f) return; int n = Mathf.Clamp((int)((6 + r * 900) / (g.Fine ? 1 : 1.7f)), 5, 22), m = Mathf.Clamp((int)(n * 0.55f), 3, 12); g.S.Loft(slot, Curve(m, t => at - V(0, r * high * Cs(t * 3.14159f), 0)), t => Vector2.one * r * Math.Max(0.03f, Sn(t * 3.14159f)), Statue.Circle(n), Vector3.right, One(g.Bone), false, 150); }
        /// <summary>Clay that is coarser still for those across the field.</summary>
        private static Part FlClay(Forge g, int slot, float cell) => g.Clay(slot, g.Fine ? cell : cell * 1.8f);
        /// <summary>A horn, tooth or thorn with as many rings as its length deserves.</summary>
        private static void FlHorn(Forge g, int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, float rings = 0, int sides = 9) { if (!g.Fine && (len < 0.0125f || r < 0.0017f)) return; int n = rings > 0 ? g.N(14) : bend.sqrMagnitude < 1e-6f ? 2 : g.N(len < 0.012f ? 4 : len < 0.030f ? 6 : 10); g.Tube(slot, Curve(n, t => at + way * (len * t) + bend * (len * t * t)), t => r * (1.03f - t) * (1 + (rings > 0 ? 0.10f * Sn(t * rings) : 0)), sides); }
        /// <summary>A small skull that looks toward -z: lighter than the Forge's own, for those that come in numbers.</summary>
        private static void FlMini(Forge g, int bone, int light, Vector3 at, float size, bool front = true)
        {
            float q = size / 0.075f; Vector3 P(float x, float y, float d) => at + V(x, y - 0.925f, -d) * q; Vector3 R(float x, float y, float d) => V(x, y, d) * q; var L = g.Clay(bone, (g.Fine ? 0.0064f : 0.0082f) * q).Lumps; int b = g.Bone; L.Add(Ball(P(0, 0.940f, -0.006f), R(0.060f, 0.064f, 0.072f), b)); L.Add(Ball(P(0, 0.895f, 0.030f), R(0.039f, 0.034f, 0.040f), b, 0.02f * q)); L.Add(Box(P(0, 0.853f, 0.036f), R(0.029f, 0.012f, 0.026f), 0.010f * q, b, 0.004f * q));
            foreach (float m in new[] { -1f, 1 }) { L.Add(Ball(P(m * 0.041f, 0.897f, 0.034f), R(0.017f, 0.010f, 0.022f), b, 0.01f * q)); L.Add(Ball(P(m * 0.026f, 0.937f, 0.058f), R(0.021f, 0.008f, 0.014f), b, 0.01f * q)); L.Add(Cut(Ball(P(m * 0.0245f, 0.915f, 0.068f), R(0.0185f, 0.0175f, 0.026f), b), 0.005f * q)); L.Add(Cut(Ball(P(m * 0.066f, 0.915f, 0.030f), R(0.012f, 0.022f, 0.026f), b), 0.012f * q)); FlDot(g, light, P(m * 0.0245f, 0.914f, 0.050f), 0.0100f * q); }
            L.Add(Cut(Cone(P(0, 0.900f, 0.080f), P(0, 0.888f, 0.076f), 0.0035f * q, 0.0090f * q, b), 0.003f * q)); L.Add(Cut(Box(P(0, 0.8700f, 0.06f), R(0.034f, 0.0040f, 0.03f), 0.001f * q, b), 0.002f * q)); if (g.Fine) for (int i = -2; i <= 2; i++) { float x = i * 0.0100f, d = 0.0665f - 0.0016f * i * i; g.Tube(bone, new[] { P(x, 0.8820f, d), P(x, 0.8590f, d - 0.002f) }, t => 0.0042f * q, 5); }
        }
        /// <summary>A small eye without lids.</summary>
        private static void FlLook(Forge g, int white, int iris, int pupil, Vector3 at, Vector3 look, float r, bool slit = false) { var x = Turn.Along(look, Math.Abs(look.y) < 0.9f ? Vector3.up : Vector3.forward).X; FlDot(g, white, at, r); g.Loft(iris, new[] { at + look * (r * 0.84f), at + look * (r * 1.02f) }, t => Vector2.one * r * (0.60f - 0.12f * t), Statue.Circle10, x); g.Loft(pupil, new[] { at + look * (r * 0.98f), at + look * (r * 1.07f) }, t => new Vector2(r * (slit ? 0.10f : 0.24f), r * (slit ? 0.42f : 0.24f)), Statue.Circle8, x); }
        /// <summary>A cut stone of any outline: heights and widths from below upward, faces in turn of the colours given.</summary>
        private static void FlCut(Forge g, int[] colours, int sides, float turn, float flat, Vector3 at, Turn t0, params float[] p) { int n = p.Length / 2; var o = new Vector2[sides]; var s = new int[sides]; for (int i = 0; i < sides; i++) { float a = i * Tau / sides + turn; o[i] = new Vector2(Cs(a), Sn(a) * flat); s[i] = colours[i % colours.Length]; } var line = new Vector3[n]; for (int i = 0; i < n; i++) line[i] = at + t0 * V(0, p[i * 2], 0); g.S.Loft(s[0], line, t => Vector2.one * p[(int)Math.Round(t * (n - 1)) * 2 + 1], o, t0.X, One(g.Bone), true, 180, 0, 255, s); }
        private static void FlCork(Forge g, int slot, float y, float r, float high) => FlTurned(g, slot, 12, true, y, r * 0.9f, y + high * 0.45f, r * 1.02f, y + high * 0.88f, r * 1.13f, y + high, r * 1.02f);

        /// <summary>How much there is so far; FlMove turns, sizes and moves all that came after it.</summary>
        private static (int c, int p) FlHere(Forge g) => (g.S.Corners.Count, g.S.Parts.Count);
        private static void FlMove(Forge g, (int c, int p) from, Turn t, Vector3 by, float size = 1)
        {
            var c = g.S.Corners; for (int i = from.c; i < c.Count; i++) { var q = c[i]; q.At = t * q.At * size + by; q.Normal = t * q.Normal; c[i] = q; }
            for (int i = from.p; i < g.S.Parts.Count; i++) { var p = g.S.Parts[i]; p.Cell *= size; p.Rough *= size; p.RoughSize /= size; for (int k = 0; k < p.Lumps.Count; k++) { var l = p.Lumps[k]; l.A = t * l.A * size + by; l.B = l.Kind == Lump.Kinds.Cone ? t * l.B * size + by : l.B * size; l.X = t * l.X; l.Y = t * l.Y; l.Z = t * l.Z; l.Ra *= size; l.Rb *= size; l.Round *= size; l.K *= size; l.Deep *= size; if (l.Kind != Lump.Kinds.Cone) l.Size *= size; p.Lumps[k] = l; } }
        }
        /// <summary>Where a line from outside meets the clay.</summary>
        private static Vector3 FlTouch(Part p, Vector3 from, Vector3 way) { p.Ready(); way = Statue.Unit(way, Vector3.down); var at = from; var best = from; float least = 9; for (int i = 0; i < 60; i++) { float d = p.Far(at); if (d < least) { least = d; best = at; } if (d < 0.0004f) return at; at += way * Math.Min(d * 0.8f + 0.0001f, 0.02f); } return best; }
        /// <summary>A line over the clay as seen from outside toward mid: cracks, veins, seams, war paint. jag: how much it wanders.</summary>
        private static void FlOver(Forge g, int slot, Part p, Vector3 mid, Vector3 a, Vector3 b, float r, float jag = 0, int n = 9, float sink = 0.4f, bool taper = true)
        {
            var at = new List<Vector3>(); p.Ready(); n = g.N(n); for (int i = 0; i <= n; i++) { float t = i / (float)n; var o = Vector3.Lerp(a, b, t); if (jag > 0 && i > 0 && i < n) o += V(g.Rnd(-jag, jag), g.Rnd(-jag, jag), g.Rnd(-jag, jag)); var d = Statue.Unit(o - mid, Vector3.back); var from = mid + d * 0.16f; float left = 0.16f; for (int k = 0; k < 48; k++) { float e = p.Far(from - Vector3.zero); if (e < 0.0004f || left <= 0) break; float s = Math.Min(e * 0.85f + 0.0001f, 0.02f); from -= d * s; left -= s; } if (left > 0) at.Add(from - d * (r * sink)); }
            if (at.Count > 2) g.Tube(slot, at, t => r * (taper ? 1.15f - 0.85f * t : 1), 6, false, 128);
        }
        /// <summary>A crack with branches.</summary>
        private static void FlCrack(Forge g, int slot, Part p, Vector3 mid, Vector3 a, Vector3 b, float r, float jag = 0.006f) { FlOver(g, slot, p, mid, a, b, r, jag, 10, 0.2f); if (!g.Fine) return; var x = Vector3.Cross(b - a, a - mid).normalized * (b - a).magnitude; FlOver(g, slot, p, mid, Vector3.Lerp(a, b, 0.35f), Vector3.Lerp(a, b, 0.62f) + x * 0.32f, r * 0.7f, jag * 0.6f, 5, 0.2f); FlOver(g, slot, p, mid, Vector3.Lerp(a, b, 0.6f), Vector3.Lerp(a, b, 0.85f) - x * 0.28f, r * 0.6f, jag * 0.6f, 5, 0.2f); }
        /// <summary>A piece of flat glass or metal cut round: n corners.</summary>
        private static Vector2[] FlStarOf(int n, float r, float inner, float turn = 0) { var o = new Vector2[n * 2]; for (int i = 0; i < o.Length; i++) { float a = i * Tau / o.Length + turn; o[i] = new Vector2(Cs(a), Sn(a)) * ((i & 1) == 0 ? r : inner); } return o; }
        private static Vector2[] FlTurnedOutline(Vector2[] o, float s) { var q = new Vector2[o.Length]; for (int i = 0; i < o.Length; i++) q[i] = o[i] * s; return q; }
        /// <summary>Lightning: a broken line with a glowing heart.</summary>
        private static void FlBolt(Forge g, int slot, Vector3 a, Vector3 b, float r, float jag, int n) { var at = new List<Vector3> { a }; for (int i = 1; i < n; i++) at.Add(Vector3.Lerp(a, b, i / (float)n) + V(((i & 1) * 2 - 1) * jag * g.Rnd(0.6f, 1.1f), g.Rnd(-0.3f, 0.3f) * jag, g.Rnd(-0.7f, 0.7f) * jag)); at.Add(b); for (int i = 0; i < n; i++) g.Tube(slot, at[i], at[i + 1], r * (1.1f - 0.6f * i / n), r * (1.1f - 0.6f * (i + 1) / n), 5); }
        /// <summary>A leaf with thorns at its edge, as holly has.</summary>
        private static void FlHolly(Forge g, int slot, Vector3 at, Vector3 way, Vector3 up, float size) { way = way.normalized; var x = Vector3.Cross(way, up).normalized; var n = Vector3.Cross(x, way).normalized; if (Vector3.Dot(n, up) < 0) n = -n; g.Sheet(slot, 4, 13, (u, v) => { float s = (u - 0.5f) * 2, k = v * 4 - (float)Math.Floor(v * 4 - 1e-4f), w = 0.30f * Sn(Math.Min(1, v * 1.02f + 0.02f) * 3.1f) * (0.72f + 0.55f * k); return at + way * (size * v) + x * (s * size * w) + n * (size * (0.10f * s * s + 0.16f * Sn(v * 3.1f) + (Math.Abs(s) > 0.9f ? 0.07f * k : 0))); }); g.Tube(slot, Curve(5, t => at + way * (size * t) + n * (size * 0.17f * Sn(t * 3.1f))), t => size * 0.025f * (1.1f - t), 5); }
        /// <summary>Teeth, spikes or beads all round a turned body.</summary>
        private static void FlStuds(Forge g, int slot, FlForm f, float y, int n, float r, float turn = 0) { if (!g.Fine) n = n / 2; for (int i = 0; i < n; i++) FlDot(g, slot, f.On(turn + i * Tau / n, y, 0), r, 0.9f); }
        private static Vector3 FlTo(Vector3 a, Vector3 b) => Statue.Unit(b - a, Vector3.up);
    }
}
