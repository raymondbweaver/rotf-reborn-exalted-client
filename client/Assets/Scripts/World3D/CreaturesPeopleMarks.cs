using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // What life did to a face: cuts, burns, soot, war paint, needles and ink; and what death does: holes, bone, teeth. Each mark is a rule over places on the unbent face; CreaturesPeopleNet.cs carves it in.
    public static partial class Sculptor
    {
        /// <summary>Many lines, each in a ball that tells quickly whether it can be near.</summary>
        private sealed class PeStrokes
        {
            private readonly List<(Vector3[] line, Vector3 mid, float r)> all = new List<(Vector3[], Vector3, float)>(); public void Add(Vector3[] l) { Vector3 lo = l[0], hi = l[0]; foreach (var v in l) { lo = Vector3.Min(lo, v); hi = Vector3.Max(hi, v); } all.Add((l, (lo + hi) / 2, (hi - lo).magnitude / 2)); }
            public float Far(Vector3 q) { float d = 60; foreach (var (l, mid, r) in all) { float x = q.x - mid.x, y = q.y - mid.y, z = q.z - mid.z, far = d + r; if (x * x + y * y + z * z > far * far) continue; d = Math.Min(d, PeFar(q, l, out _)); } return d; }
        }

        // ---- the living

        /// <summary>An old cut along a line of points (x, y in millimetres): a swollen pale ridge with a dark red seam. sewn: with the thread still in it.</summary>
        private static Func<PeNet, PeMark> PeScar(float wide, bool sewn, params float[] xy) => net =>
        {
            var line = net.Line(xy); for (int i = 1; i + 1 < line.Length; i++) line[i] += new Vector3(net.Rnd(-1.2f, 1.2f), net.Rnd(-1.2f, 1.2f), 0); float all = 0; for (int i = 0; i + 1 < line.Length; i++) all += (line[i + 1] - line[i]).magnitude; int stitches = Math.Max(2, (int)(all / 6)); return new PeMark
            {
                Tone = sewn ? PeRgb(0x1A0C0A) : PeRgb(0xA83A34), Cell = q => Math.Max(sewn ? 0.85f : 1.05f, (PeFar(q, line, out _) - wide * 1.8f) * 1.1f), Fill = (Vector3 q, ref PeTouch t) =>
                {
                    float d = PeFar(q, line, out float u) / wide; if (d > 3.4f) return; float end = PeSoft(Math.Min(u, 1 - u) * 9 + 0.25f), w = d / (0.6f + 0.4f * end); t.High = end * (1.0f * (float)Math.Exp(-(w - 0.9f) * (w - 0.9f) * 2.2f) - 1.1f * (float)Math.Exp(-w * w * 5)) * Math.Min(1.5f, wide * 0.8f); t.Light = 0.42f * end * (float)Math.Exp(-(w - 1) * (w - 1) * 1.4f); t.Paint = 0.72f * end * (float)Math.Exp(-w * w * 3.2f); t.Dark = 0.35f * end * (float)Math.Exp(-w * w * 5);
                    if (sewn) { float k = u * stitches, n = Math.Abs(k - (float)Math.Floor(k) - 0.5f) * all / stitches; if (d < 2.4f && n < 1.1f) { float on = PeSoft((1.1f - n) * 2) * PeSoft((2.4f - d) * 3); t.High += 1.1f * on; t.Paint = Math.Max(t.Paint, on); t.Light *= 1 - on; } }
                }
            };
        };

        /// <summary>Colour laid on in a shape: inside is below 0, in millimetres. worn: how much of it has rubbed off; sharp: how soft its edge is.</summary>
        private static Func<PeNet, PeMark> PePaint(int rgb, float strong, float worn, Func<Vector3, float> shape, float soft = 1.2f) => net => new PeMark { Flat = true, Tone = PeRgb(rgb), Cell = q => Math.Max(1.7f, (Math.Abs(shape(q)) - 1.5f) * 0.9f), Fill = (Vector3 q, ref PeTouch t) => { float d = shape(q) + 1.6f * PeNoise(q, 5, net.Seed); if (d > soft) return; float on = PeSoft((soft - d) / (2 * soft)), rub = worn <= 0 ? 1 : 1 - worn * PeSoft(0.5f + 1.3f * PeNoise(q, 7, net.Seed + 3) + 0.8f * PeNoise(q, 2.6f, net.Seed + 9)); t.Paint = strong * on * rub; } };
        /// <summary>Dirt, soot, dried blood: blotches that gather in the hollows, more where at says so (0 to 1).</summary>
        private static Func<PeNet, PeMark> PeSoil(int rgb, float strong, Func<Vector3, float> at) => net => new PeMark { Flat = true, Tone = PeRgb(rgb), Cell = q => 99, Fill = (Vector3 q, ref PeTouch t) => { float k = at(q); if (k <= 0.02f) return; float n = 0.5f + 0.8f * PeNoise(q, 17, net.Seed) + 0.5f * PeNoise(q, 7, net.Seed + 1); t.Paint = strong * Mathf.Clamp01(k * (0.25f + n)); } };
        private static readonly Func<Vector3, float> peGrimy = q => Mathf.Clamp01(0.25f + 0.5f * Hill(Math.Abs(q.x), 50, 18) + 0.5f * Hill(q.y, 44, 16) + 0.4f * Hill(q.y, -96, 20)) * (q.y < -150 ? 0.4f : 1), peSunken = q => Mathf.Clamp01(1.3f * (float)Math.Exp(-((Math.Abs(q.x) - 29) * (Math.Abs(q.x) - 29) / 330 + (q.y + 3) * (q.y + 3) / 230)) * PeSoft((q.z - 40) / 20));

        /// <summary>Skin that has burned and healed badly: drawn, blotched, shining.</summary>
        private static Func<PeNet, PeMark> PeBurn(float x, float y, float r) => net => { var at = net.On(x, y); at.z -= 6; return new PeMark { Tone = PeRgb(0xA24A40), Cell = q => (q - at).magnitude < r * 1.1f ? 2.4f : Math.Max(2.4f, ((q - at).magnitude - r * 1.05f) * 1.1f), Fill = (Vector3 q, ref PeTouch t) => { float d = (q - at).magnitude + 6 * PeNoise(q, 11, net.Seed); if (d > r) return; float on = PeSoft((r - d) / 7), a = PeNoise(q, 6, net.Seed + 5), b = PeNoise(new Vector3(q.x, q.y * 0.4f, q.z), 3.4f, net.Seed + 6); t.High = on * (1.5f * a + 0.9f * b - 0.8f); t.Paint = on * Mathf.Clamp01(0.42f + 0.45f * a); t.Light = on * Mathf.Clamp01(0.30f * b + 0.12f); t.Dark = on * Mathf.Clamp01(-0.7f * a - 0.3f * b) * 0.6f; } }; };
        /// <summary>Warts and boils.</summary>
        private static Func<PeNet, PeMark> PeWarts(int many, float big, int rgb = 0x7A4434) => net => { var l = new List<(Vector3 at, float r)>(); for (int i = 0; i < many; i++) { float x = net.Rnd(-54, 54), y = net.Rnd(-104, 58); if (Math.Abs(Math.Abs(x) - 29) < 19 && Math.Abs(y) < 15 || Math.Abs(x) < 24 && y > -84 && y < -58) continue; float z = net.Front(x, y); if (z < 10) continue; l.Add((new Vector3(x, y, z), big * net.Rnd(0.5f, 1.2f))); } return new PeMark { Tone = PeRgb(rgb), Cell = q => { float c = 99; foreach (var (at, r) in l) c = Math.Min(c, Math.Max(r * 0.5f, ((q - at).magnitude - r) * 1.1f)); return Math.Max(1.1f, c); }, Fill = (Vector3 q, ref PeTouch t) => { foreach (var (at, r) in l) { float d = (q - at).magnitude / r; if (d > 1.5f) continue; t.High += r * 0.62f * (float)Math.Exp(-d * d * 2.2f); t.Paint = Math.Max(t.Paint, 0.40f * (float)Math.Exp(-d * d * 2)); } } }; };
        /// <summary>Lines pricked into the skin: every pair of numbers a point, NaN between two lines. both: on either side of the face.</summary>
        private static Func<PeNet, PeMark> PeInk(int rgb, float wide, bool both, params float[] xy) => net =>
        {
            var lines = new PeStrokes(); var one = new List<float>(); void Close() { if (one.Count >= 4) { for (int m = both ? -1 : 1; m <= 1; m += 2) { var c = one.ToArray(); for (int i = 0; i < c.Length; i += 2) c[i] *= m; lines.Add(net.Line(c)); } } one.Clear(); } foreach (float v in xy) { if (float.IsNaN(v)) Close(); else one.Add(v); } Close(); return new PeMark { Flat = true, Tone = PeRgb(rgb), Cell = q => Math.Max(1.0f, (lines.Far(q) - wide) * 1.0f), Fill = (Vector3 q, ref PeTouch t) => { float d = lines.Far(q); if (d > wide + 1) return; t.Paint = 0.86f * PeSoft(wide + 0.8f - d) * (1 - 0.35f * PeSoft(PeNoise(q, 4, net.Seed))); } };
        };
        internal const float PeGap = float.NaN; // between two lines of PeInk
        /// <summary>Lines that a snarl or hate cuts into a face: over the nose, beside it, between the brows.</summary>
        private static Func<PeNet, PeMark> PeLines(float deep) => net =>
        {
            var l = new PeStrokes(); foreach (float m in new[] { -1f, 1 }) { l.Add(net.Line(m * 18, -36, m * 27, -50, m * 33, -66, m * 33, -80)); l.Add(net.Line(m * 5, 26, m * 4, 12)); l.Add(net.Line(m * 3, -2, m * 11, -9)); l.Add(net.Line(m * 4, -9, m * 13, -17)); l.Add(net.Line(m * 40, -20, m * 22, -15)); l.Add(net.Line(m * 48, 0, m * 58, 5)); l.Add(net.Line(m * 48, -5, m * 58, -8)); } for (int i = 0; i < 3; i++) l.Add(net.Line(-30 + 4 * i, 37 + 11 * i, -12, 34 + 11 * i, 12, 34 + 11 * i, 30 - 4 * i, 38 + 11 * i)); return new PeMark { Cell = q => Math.Max(1.7f, (l.Far(q) - 3) * 1.2f), Fill = (Vector3 q, ref PeTouch t) => { float d = l.Far(q); if (d > 7) return; float k = q.y > 28 ? 0.6f : 1; t.High = deep * k * (0.8f * (float)Math.Exp(-(d - 4.2f) * (d - 4.2f) / 6) - 1.5f * (float)Math.Exp(-d * d / 4.5f)); t.Dark = deep * k * 0.34f * (float)Math.Exp(-d * d / 6); } };
        };
        /// <summary>Blood under dead skin: dark threads that branch from the temples, the throat and the eyes.</summary>
        private static Func<PeNet, PeMark> PeVeins(int rgb, float strong, int many) => net =>
        {
            var l = new PeStrokes(); for (int i = 0; i < many; i++) { float m = (i & 1) == 0 ? 1 : -1, x = m * net.Rnd(44, 60), y = net.Rnd(-60, 48); if (i % 3 == 2) { x = m * net.Rnd(16, 44); y = net.Rnd(-24, -16); } float a = i % 3 == 2 ? net.Rnd(-2.2f, -0.9f) : (m > 0 ? 3.14f : 0) + net.Rnd(-1.1f, 1.1f); void Grow(float x0, float y0, float a0, int n, int deep) { var c = new List<Vector3>(); for (int k = 0; k <= n; k++) { float z = net.Front(x0, y0); if (z < 8 || Math.Abs(Math.Abs(x0) - 29) < 15 && Math.Abs(y0 + 1) < 11 || Math.Abs(x0) < 27 && y0 > -82 && y0 < -62) break; c.Add(new Vector3(x0, y0, z)); if (deep < 2 && k > 1 && net.Rnd(0, 1) < 0.35f) Grow(x0, y0, a0 + (net.Rnd(0, 1) < 0.5f ? 0.8f : -0.8f), n - k, deep + 1); a0 += net.Rnd(-0.55f, 0.55f); x0 += 4.6f * (float)Math.Cos(a0); y0 += 4.6f * (float)Math.Sin(a0); } if (c.Count > 1) l.Add(c.ToArray()); } Grow(x, y, a, 9, 0); }
            return new PeMark { Tone = PeRgb(rgb), Cell = q => Math.Max(1.25f, (l.Far(q) - 1) * 1.0f), Fill = (Vector3 q, ref PeTouch t) => { float d = l.Far(q); if (d > 2.6f) return; float on = (float)Math.Exp(-d * d / 0.9f); t.Paint = strong * on; t.High = 0.35f * (float)Math.Exp(-d * d / 1.6f); } };
        };

        // ---- the dead

        /// <summary>Flesh gone: the skin ends in a ragged black rim, below it lies raw meat, and where through says so nothing at all. shape: below 0 inside, in millimetres.</summary>
        private static Func<PeNet, PeMark> PeHole(Func<Vector3, float> shape, bool through, float ragged = 4, float deep = 2.6f) => net => new PeMark
        {
            Tone = PeRgb(0x2A0E0A), Cell = q => { float d = shape(q); return d < -9 ? 5 : Math.Max(1.35f, (Math.Abs(d) - ragged) * 1.0f); }, Fill = (Vector3 q, ref PeTouch t) =>
            {
                float d = shape(q); if (d > 12 + ragged) return; d += ragged * (0.8f * PeNoise(q, 8, net.Seed + 21) + 0.5f * PeNoise(q, 3.2f, net.Seed + 22)); if (d > 8) return; if (d > 0) { t.High = 0.9f * (float)Math.Exp(-(d - 1.4f) * (d - 1.4f) / 2); t.Paint = 0.95f * (float)Math.Exp(-d * d / 5) + 0.35f * PeSoft((8 - d) / 8); t.Dark = 0.4f * (float)Math.Exp(-d * d / 4); return; }
                float into = PeSoft(-d / 1.7f); t.High = -deep * into + 0.7f * into * PeNoise(q, 3, net.Seed + 23); t.Dark = 0.5f * (float)Math.Exp(-(d + 1) * (d + 1) / 3); if (d < -0.5f) t.Raw = true; if (through && d < -1.8f) t.Gone = true;
            }
        };
        private static Func<Vector3, float> PeOval(float x, float y, float z, float rx, float ry, float rz) => q => { float a = (q.x - x) / rx, b = (q.y - y) / ry, c = (q.z - z) / rz, k = (float)Sure.Sqrt(a * a + b * b + c * c); return (k - 1) * Math.Min(rx, Math.Min(ry, rz)); };
        /// <summary>The colour of rot: green, blue and black where the blood has settled.</summary>
        private static Func<PeNet, PeMark> PeRotten(int rgb, float strong) => PeSoil(rgb, strong, q => Mathf.Clamp01(0.45f + 0.5f * Hill(Math.Abs(q.x), 44, 16) * Hill(q.y, -40, 26) + 0.5f * peSunken(q)));
        /// <summary>No lips: the skin has drawn back from both rows of teeth.</summary>
        private static Func<PeNet, PeMark> PeLipless(float wide = 1) => PeHole(q => q.z < 48 ? 20 : PeOval(0, -72, 92, 31 * wide, 12.5f, 60)(q), true, 2.4f, 1.6f);
        private static void PeCutNose(PeMien m) { m.Noseless = true; m.Marks.Add(PeNoseless()); }
        /// <summary>The nose has fallen in: only the hole in the bone is left.</summary>
        private static Func<PeNet, PeMark> PeNoseless() => PeHole(q => q.z < 80 ? 20 : PeOval(0, -31, 100, 15.5f, 17, 40)(q), true, 2.2f, 2.0f);

        // ---- the skull

        /// <summary>A skull to true measure in millimetres: brow, sockets, the hole of the nose, cheekbones that stand free, jaw and teeth. alone: nothing covers it, and something burns in it; else it lies under torn skin.</summary>
        private static void PeSkull(Statue s, Kit kit, Person p, PeMien m, bool alone)
        {
            int tint = m.Bone.r << 16 | m.Bone.g << 8 | m.Bone.b, bone = kit.Of(Stuff.Bone, Read.Plain(tint), 1, 0, 1, true); float slim = alone ? 1 : 0.90f, near = alone ? 0 : -5; var rnd = new System.Random(p.Seed * 5 + 3); var f = s.Add(bone, alone ? 0.0017f : 0.0022f); f.Dear = true; f.Head = alone; f.Salt = alone ? 9 : 8; if (!alone) f.Shy = true; var L = f.Lumps; Vector3 Y(float x, float y, float z) => P(x * slim, y, (z > 0 ? z + near : alone ? z : z * 0.90f)); void Both(Func<float, Lump> make) { L.Add(make(-1)); L.Add(make(1)); }
            // the vault, long behind; forehead and temples
            L.Add(Ball(Y(0, alone ? 38 : 34, -14), R3(68, 68, alone ? 84 : 77) * slim, Head)); L.Add(Ball(Y(0, 40, 34), R3(56, 42, 47) * slim, Head, 0.014f)); if (alone) L.Add(Ball(Y(0, 4, -52), R3(50, 36, 42), Head, 0.012f)); Both(k => Cut(Ball(Y(k * 82, 6, 42), R3(19, 34, 30), Head), 0.010f)); if (alone) Both(k => Cone(Y(k * 53, 22, 60), Y(k * 66, 48, -6), 2.6f * Mm, 1.8f * Mm, Head, 0.006f));
            // brow, the rims of the sockets, cheekbones with their arches
            Both(k => Cone(Y(k * 9, 14, 83), Y(k * 30, 18.5f, 80), 5.6f * Mm, 5.4f * Mm, Head, 0.008f)); Both(k => Cone(Y(k * 30, 18.5f, 80), Y(k * 50, 8, 62), 5.4f * Mm, 5.6f * Mm, Head, 0.007f)); Both(k => Cone(Y(k * 50, 8, 62), Y(k * 49, -17, 60), 5.0f * Mm, 6.4f * Mm, Head, 0.006f)); Both(k => Cone(Y(k * 49, -18, 60), Y(k * 22, -21, 74), 6.6f * Mm, 5.0f * Mm, Head, 0.008f)); Both(k => Cone(Y(k * 50, -19, 58), Y(k * 65, -16, 26), 6.2f * Mm, 4.2f * Mm, Head, 0.005f)); Both(k => Cone(Y(k * 65, -16, 26), Y(k * 64, -10, -6), 4.2f * Mm, 4.6f * Mm, Head, 0.005f));
            // the upper jaw
            L.Add(Ball(Y(0, -36, 56), R3(31, 24, 27), Head, 0.010f)); L.Add(Ball(Y(0, -54, 63), R3(27, 11, 25), Head, 0.008f)); L.Add(Cone(Y(0, 8, 83), Y(0, -11, 94), 5.4f * Mm, 3.2f * Mm, Head, 0.006f)); Both(k => Cone(Y(k * 9, 4, 81), Y(k * 15, -30, 82), 4.4f * Mm, 4.0f * Mm, Head, 0.006f)); Both(k => Cut(Ball(Y(k * 46, -44, 66), R3(13, 15, 15), Head), 0.010f)); // drawn in under the cheekbones
            // sockets, deep and a little slanted, and the nose
            Both(k => Cut(Ball(Y(k * 30, -1, 82), R3(17.8f, 15.6f, 25), Head, 0, Turn.Roll(k * -0.16f)), 0.0045f)); Both(k => Cut(Cone(Y(k * 28, -1, 66), Y(k * 19, 1, 34), 13.5f * Mm, 6 * Mm, Head), 0.004f)); Both(k => Cut(Cone(Y(k * 2.6f, -15, 96), Y(k * 6.2f, -30, 94), 4.2f * Mm, 7.6f * Mm, Head), 0.0025f)); L.Add(Cut(Ball(Y(0, -27, 76), R3(9.5f, 13, 20), Head), 0.003f)); L.Add(Cone(Y(0, -14, 72), Y(0, -37, 80), 1.3f * Mm, 1.3f * Mm, Head, 0.002f)); Both(k => Cone(Y(k * 7, -22, 62), Y(k * 6, -31, 74), 1.7f * Mm, 1.4f * Mm, Head, 0.003f)); // what is left inside it
            L.Add(Cut(Box(P(0, -76, -30), R3(80, 34, 62), 0.01f, Head), 0.012f)); // open below, where the neck comes in
            // the lower jaw: chin, body, and the branch up to the ear
            float drop = m.Gape; Vector3 J(float x, float y, float z) { if (!alone) { y += 4 * PeSoft((-80 - y) / 20); z -= 7 * PeSoft((z - 40) / 30); x *= 0.92f; } var q = PeJaw(new Vector3(x, y, z), drop); return Y(q.x, q.y, q.z); } var jaw = s.Add(bone, alone ? 0.0018f : 0.0022f); jaw.Dear = true; jaw.Head = alone; jaw.Salt = 7; if (!alone) jaw.Shy = true; var K = jaw.Lumps; void Two(Func<float, Lump> make) { K.Add(make(-1)); K.Add(make(1)); }
            K.Add(Ball(J(0, -103, 78), R3(15, 8.5f, 8), Jaw, 0.008f)); Two(k => Ball(J(k * 10, -106, 78), R3(8, 6.5f, 7), Jaw, 0.006f)); Two(k => Cone(J(k * 12, -101, 74), J(k * 33, -92, 50), 8 * Mm, 8 * Mm, Jaw, 0.008f)); Two(k => Cone(J(k * 33, -92, 50), J(k * 49, -76, 16), 8 * Mm, 8.4f * Mm, Jaw, 0.008f, -1, 0.75f)); Two(k => Cone(J(k * 49, -76, 16), J(k * 56, -30, 4), 9 * Mm, 5.4f * Mm, Jaw, 0.008f, -1, 0.55f)); Two(k => Cone(J(k * 53, -52, 12), J(k * 53, -27, 24), 5.6f * Mm, 3.2f * Mm, Jaw, 0.006f, -1, 0.55f)); Two(k => Cone(J(k * 8, -89, 78), J(k * 26, -84, 60), 5.2f * Mm, 5.0f * Mm, Jaw, 0.007f)); K.Add(Cone(J(-8, -89, 78), J(8, -89, 78), 5.2f * Mm, 5.2f * Mm, Jaw, 0.007f));
            // teeth with long roots, brown between
            for (int half = 0; half < 4; half++)
            {
                bool under = half > 1; float side = (half & 1) == 0 ? 1 : -1, a = 0.004f; float[] wide = { 0.17f, 0.14f, 0.16f, 0.15f, 0.16f, 0.20f, 0.21f }; for (int i = 0; i < wide.Length; i++)
                {
                    float w = wide[i] * (under && i == 0 ? 0.74f : 1), mid = a + w / 2; a += w; float luck = (float)rnd.NextDouble(), more = (float)rnd.NextDouble(); if ((m.Gaps >> (half * 7 + i) & 1) != 0 || luck < 0.07f) continue; float r = under ? 23.5f : 25, x = side * r * (float)Math.Sin(mid), z = 57 + (under ? -2.2f : 0) + 28 * (float)Math.Cos(mid), y0 = under ? -87 : -57, len = (i == 2 ? 15.5f + (under ? 0 : m.Fang) : 13.5f) * (more < 0.12f ? 0.6f : 1), way = under ? 1 : -1; var o = new Vector3(x * 0.97f, y0, z - 1.5f); var e = new Vector3(x * (0.99f + 0.05f * (more - 0.5f)), y0 + way * len, z + 0.6f); if (under) { o = PeJaw(o, drop); e = PeJaw(e, drop); } bool fang = i == 2 && !under && m.Fang > 0; float hw = 25 * w * 0.5f * (float)Math.Max(0.6, Math.Cos(mid) + 0.25);
                    s.Loft(bone, new[] { Y(o.x, o.y, o.z), Y(Mathf.Lerp(o.x, e.x, 0.4f), Mathf.Lerp(o.y, e.y, 0.4f), Mathf.Lerp(o.z, e.z, 0.4f) + 1.4f), Y(Mathf.Lerp(o.x, e.x, 0.85f), Mathf.Lerp(o.y, e.y, 0.85f), Mathf.Lerp(o.z, e.z, 0.85f) + 0.7f), Y(e.x, e.y, e.z) }, t => new Vector2(hw * (fang ? 1.05f - 0.95f * t * t : t < 0.1f ? 0.62f : t > 0.9f ? 0.74f : 0.93f), (fang ? 3 : 3.2f) * (1.05f - (fang ? 0.9f : 0.45f) * t)) * Mm, Statue.Circle6, new Vector3((float)Math.Cos(side * mid), 0, -(float)Math.Sin(side * mid) * 1.1f), One(under ? Jaw : Head), false, 150, 0, (byte)(190 + 60 * more));
                }
            }
            if (!alone) { var inside = s.Add(kit.Of(Stuff.Cloth, Read.Plain(0x120506), 1, 0, 1, true), 0.006f); inside.Shy = inside.Shown = true; inside.Lumps.Add(Ball(P(0, -34, 26), R3(34, 34, 34), Head)); inside.Lumps.Add(Ball(P(0, -70, 22), R3(31, 26, 34), Head, 0.01f)); return; }
            // the dark inside, and what looks out of it
            int dark = kit.Of(Stuff.Cloth, Read.Plain(0x060405), 1, 0, 1, true); foreach (float k in new[] { -1f, 1 }) { var at = Y(k * 24, 0, 48); s.Loft(dark, Curve(5, t => at + V(0, 15 * Mm * (2 * t - 1), 0)), t => Vector2.one * 14 * Mm * Bead(t), Statue.Circle8, Vector3.right, One(Head), false, 128, 0, 60); }
            var hollow = Y(0, -26, 58); s.Loft(dark, Curve(4, t => hollow + V(0, 13 * Mm * (2 * t - 1), 0)), t => Vector2.one * 10 * Mm * Bead(t), Statue.Circle8, Vector3.right, One(Head), false, 128, 0, 60); for (int e = 0; e < 2; e++) { float k = e == 0 ? 1 : -1; var kind = e == 0 ? m.Right : m.Left; if (kind != PeEye.Ember && kind != PeEye.Plain) continue; int glow = kit.Of(Stuff.Glow, Read.Plain(m.Iris.r << 16 | m.Iris.g << 8 | m.Iris.b), 1, m.Lit * 0.5f, 1, true); var at = Y(k * 28, -2, 66); s.Loft(glow, Curve(6, t => at + V(0, 4.6f * Mm * (2 * t - 1), 0)), t => Vector2.one * 4.6f * Mm * Bead(t), Statue.Circle8, Vector3.right, One(Head), false); }
            // cracks run over the vault from where something once struck it
            int seam = kit.Of(Stuff.Bone, Read.Plain(tint), 0.22f, 0, 1, true); f.Ready(); float Out(Vector3 d) { float r = 40; while (r < 120 && f.Far(P(d.x * r, 36 + d.y * r, -8 + d.z * r)) < 0) r += 1; return r; } for (int c = 0; c < 3; c++) { double a0 = rnd.NextDouble() * 6.28, h0 = 0.5 + rnd.NextDouble() * 0.8; for (int b = 0; b < 3; b++) { double a = a0, h = h0, way = b * 2.1 + rnd.NextDouble(); var line = new List<Vector3>(); for (int i = 0; i < 9; i++) { var d = new Vector3((float)(Math.Sin(a) * Math.Cos(h)), (float)Math.Sin(h), (float)(Math.Cos(a) * Math.Cos(h))); if (h < 0.28) break; float r = Out(d) + 0.1f; line.Add(P(d.x * r, 36 + d.y * r, -8 + d.z * r)); way += (rnd.NextDouble() - 0.5) * 1.5; a += Math.Cos(way) * 0.085; h += Math.Sin(way) * 0.075; } if (line.Count > 3) s.Loft(seam, line, t => new Vector2(1.1f, 0.5f) * Mm * (1.1f - t), Statue.Edge4, Vector3.up, One(Head), false, 60); } }
            // the neck, bead by bead
            for (int i = 0; i < 6; i++) { float y = -62 - 25 * i, k = i; s.Loft(bone, Curve(4, t => P(0, y - 20 * t, -26 - 1.2f * k)), t => new Vector2(17, 14) * Mm * (t < 0.1f || t > 0.9f ? 1.12f : 0.86f), Statue.Circle8, Vector3.right, t => (Neck, i < 2 ? Head : i > 4 ? Chest : Neck, i < 2 ? 0.6f - 0.3f * k : i > 4 ? 0.7f : 0), false); foreach (float w in new[] { -1f, 0, 1 }) { float x = w; s.Loft(bone, new[] { P(x * 11, y - 9, -34 - 1.2f * k), P(x * 27, y - 13, -44 - (x == 0 ? 14 : 0)) }, t => new Vector2(4.6f, 6.5f) * Mm * (1.05f - 0.5f * t), Statue.Circle6, Vector3.forward, One(i < 2 ? Head : Neck), false); } }
        }
    }
}
