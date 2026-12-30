using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    /// <summary>Clothes, cut and sewn: skirts, open coats, tunics, mantles, hoods and capes that were hung on the body by Drape, and sleeves creased where an arm bends. What hangs has bones of its own, which knees push and the way drags (Motion.Loose).</summary>
    public static partial class Sculptor
    {
        /// <summary>The body as the cloth feels it, and the measure of its waist.</summary>
        private sealed class Form { public Drape.Solid[] Body; public Vector2 Waist; public string Key; public float Sh, D; public bool Woman; }
        private static Form FormOf(Person p, float sh, float d, float b, float limb, float waist, Vector3 arm, Vector3 elbow, Vector3 hand, Vector3 thigh, Vector3 knee, Vector3 foot)
        {
            var l = new List<Drape.Solid>(); void Add(Vector3 a, Vector3 e, float ra, float rb, float flat = 1) => l.Add(new Drape.Solid { A = a, B = e, Ra = ra, Rb = rb, Flat = flat }); float lean = p.Dress == Dress.Robe ? 0.78f : 0.95f; Add(V(0, 0.770f, -0.004f), V(0, 0.735f, -0.002f), 0.088f * sh, 0.098f * sh, 0.70f * d / sh); Add(V(0, 0.735f, -0.002f), V(0, 0.610f, 0.001f), 0.098f * sh, 0.084f * (0.7f + 0.3f * b) * waist, 0.74f); Add(V(0, 0.600f, 0), V(0, 0.545f, -0.004f), 0.083f * (0.7f + 0.3f * b) * waist, 0.093f * (0.7f + 0.3f * b), 0.78f); Add(V(0, 0.90f, -0.012f), V(0, 0.80f, -0.014f), 0.036f, 0.046f);
            foreach (float m in new[] { -1f, 1 }) { Add(V(m * 0.030f, 0.812f, -0.014f), M(arm, m) + V(0, -0.006f, 0), 0.031f * d, 0.036f * d); Add(M(arm, m), M(elbow, m), 0.037f * limb, 0.033f * limb); Add(M(elbow, m), M(hand, m), 0.032f * limb, 0.024f * limb); var kn = M(knee, m); if (p.Dress == Dress.Robe && m < 0) kn += V(0.004f, 0.006f, 0.040f); /* one leg forward, its knee shows in the cloth */ float full = p.Dress == Dress.Robe && m < 0 ? 1.02f : lean; Add(M(thigh, m), kn, 0.056f * limb * full, 0.043f * limb * full); Add(kn, M(foot, m) + V(0, 0, p.Dress == Dress.Robe ? -0.014f : 0), 0.043f * limb * full, 0.034f * limb); Add(M(foot, m) + V(0, -0.010f, -0.016f), M(foot, m) + V(m * 0.006f, -0.022f, 0.076f), 0.032f * limb, 0.026f * limb); if (p.Woman) Add(V(m * 0.036f, 0.735f, 0.040f), V(m * 0.036f, 0.734f, 0.041f), 0.034f, 0.034f); }
            return new Form { Body = l.ToArray(), Waist = new Vector2(0.080f * (0.7f + 0.3f * b) * waist, 0.060f * d), Key = FormattableString.Invariant($"{(p.Woman ? 'w' : 'm')}{b:F2}/{waist:F2}/{lean:F1}/"), Sh = sh, D = d, Woman = p.Woman };
        }

        private static Drape.Solid[] Wider(Drape.Solid[] body, float more) { var l = (Drape.Solid[])body.Clone(); for (int i = 0; i < l.Length; i++) { l[i].Ra += more; l[i].Rb += more; } return l; }
        /// <summary>A pleat to begin with: the fall makes it a fold.</summary>
        private static float Ripple(double a, int n, float seed) => (float)(0.6 * Math.Sin(a * n + seed + 1.1 * Math.Sin(a * 2 + seed)) + 0.4 * Math.Sin(a * (n * 0.62) + seed * 2.3));

        /// <summary>A skirt gathered at the belt. length: from the belt to the hem; full: the hem's length; open: half the gap in front (radians), 0 closed.</summary>
        private static Drape Hanging(Form f, string name, float top, float length, float full, int nu, int nv, int folds, float open, float seed, Drape under, float grow, Drape.Solid[] body = null, float gather = 0)
        {
            bool closed = open <= 0; float waist = (float)(Math.PI * (f.Waist.x + f.Waist.y)) * grow * (closed ? 1 : 1 - open / Mathf.PI); Vector3 Start(float u, float v) { double a = closed ? u * Tau : open + (Tau - 2 * open) * u; float k = (float)Math.Pow(v, 0.8), reach = full / Tau * 0.62f, rx = Mathf.Lerp(f.Waist.x * grow, reach * 1.04f, k), rz = Mathf.Lerp(f.Waist.y * grow, reach * 0.98f, k), o = 0.004f * grow + 0.034f * k * Ripple(a, folds, seed); if (v < 0.06f) o = 0.0010f * Ripple(a, folds * 2, seed); return V((float)Math.Sin(a) * (rx + o), top - length * v * (1 + 0.016f * (float)Math.Sin(a * 2 + seed * 3) + 0.010f * (float)Math.Sin(a * 5 + seed)), (float)Math.Cos(a) * (rz + o)); }
            return Drape.Of(FormattableString.Invariant($"{name}{f.Key}{top:F3}/{length:F3}/{full:F2}/{open:F2}/{seed:F1}/{grow:F2}"), nu, nv, closed, Start, v => Mathf.Lerp(waist * 1.06f, full, (float)Math.Pow(v, 0.62)), length, body ?? f.Body, (j, n) => j == 0 || j == 1 && n > 20, 0.14f, 130, (int)(seed * 10), under, closed ? null : (Func<float, float>)(v => Mathf.Lerp(open * 0.16f, 0.105f + 0.05f * open, v)), gather);
        }

        /// <summary>A rolled edge, a seam, a thread: a line drawn on hung cloth.</summary>
        private static void Seam(Statue s, int slot, Drape d, Func<float, Vector2> uv, int n, float r, float off, bool ring = false, byte edge = 150) => s.Loft(slot, Curve(n, t => { var q = uv(t); return d.At(q.x, q.y) + d.Normal(q.x, q.y) * off; }), t => Vector2.one * r, r < 0.0014f ? Statue.Edge4 : Statue.Circle6, Vector3.up, One(0), false, edge);
        /// <summary>Hem and front edges with a border sewn on: its seam, a row of stitches and, on fine clothes, a vine in thread.</summary>
        private static void Bordered(Statue s, Drape d, int cloth, int trim, int thread, int vine, float hem, bool front)
        {
            s.Hung(cloth, d); s.Hung(cloth, d, 0, 1, 0.35f, 1, -0.0024f, true, d.Nu); // the lining in the same net, or it would come through the folds
            float v0 = 1 - hem, side = front ? 0.052f : 0; s.Hung(trim, d, 0, 1, v0, 1, 0.0021f, false, d.Nu, 3); Seam(s, trim, d, t => new Vector2(t, 1), d.Nu, 0.0032f, 0.0004f); Seam(s, thread, d, t => new Vector2(t, v0), d.Nu, 0.0012f, 0.0026f); Seam(s, thread, d, t => new Vector2(t, 1 - hem * 0.14f), d.Nu, 0.0008f, 0.0028f);
            if (front) foreach (int e in new[] { 0, 1 }) { float a = e, b = e == 0 ? side : 1 - side; s.Hung(trim, d, Math.Min(a, b), Math.Max(a, b), 0, v0, 0.0021f, false, 4, d.Nv - 2); Seam(s, trim, d, t => new Vector2(a, t), d.Nv, 0.0032f, 0.0004f); Seam(s, thread, d, t => new Vector2(b, t * v0), d.Nv, 0.0012f, 0.0026f); }
            if (vine < 0) return; float mid = 1 - hem * 0.56f, amp = hem * 0.24f; int waves = Math.Max(8, d.Nu / 4); Seam(s, vine, d, t => new Vector2(t, mid + amp * Mathf.Sin(t * waves * Tau)), waves * 7, 0.0013f, 0.0030f, false, 175); Seam(s, vine, d, t => new Vector2(t, mid - amp * Mathf.Sin(t * waves * Tau)), waves * 7, 0.0009f, 0.0028f, false, 175);
            if (front) foreach (int e in new[] { 0, 1 }) { float c = e == 0 ? side * 0.5f : 1 - side * 0.5f; Seam(s, vine, d, t => new Vector2(c + side * 0.22f * Mathf.Sin(t * 19 * Tau), 0.03f + t * (v0 - 0.03f)), 133, 0.0011f, 0.0030f, false, 175); Seam(s, vine, d, t => new Vector2(c - side * 0.22f * Mathf.Sin(t * 19 * Tau), 0.03f + t * (v0 - 0.03f)), 133, 0.0009f, 0.0028f, false, 175); }
        }

        /// <summary>Everything added since a corner hangs from the hips: by where it is round the body and how far down, it follows the front, the back or the sides.</summary>
        private static void Hang(Statue s, int from) => s.Rebind(from, (p, pull) =>
        {
            float q = (float)Math.Sqrt(p.x * p.x + p.z * p.z) + 1e-5f, c = p.z / q, n = p.x / q, f = c > 0 ? (float)Math.Pow(c, 1.4) : 0, b = c < 0 ? (float)Math.Pow(-c, 1.4) : 0, r = n > 0 ? (float)Math.Pow(n, 1.6) : 0, l = n < 0 ? (float)Math.Pow(-n, 1.6) : 0, all = f + b + r + l, down = Mathf.Clamp01((0.60f - p.y) / 0.16f), low = Mathf.Clamp01((0.36f - p.y) / 0.20f); down = down * down * (3 - 2 * down); low = low * low * (3 - 2 * low);
            pull[Hips] = 1 - down; down /= all; pull[Front] = f * down * (1 - low); pull[Front2] = f * down * low; pull[Back] = b * down * (1 - low); pull[Back2] = b * down * low; pull[SideR] = r * down; pull[SideL] = l * down;
        });

        /// <summary>A robe: a gown to the boots, and over it a coat that stands open in front.</summary>
        private static void RobeOf(Statue s, Kit kit, Person p, Form f, int top, int trim, int gold)
        {
            int from = s.Corners.Count; float seed = p.Seed % 3; int inner = kit.Of(Stuff.Cloth, Read.Near(p.Trim.Color, p.Top.Color, 50) ? p.Top : p.Trim, 0.60f), thread = kit.Of(Stuff.Cloth, p.Trim, 0.72f), vine = p.Rich > 1 ? gold : -1; var gown = Hanging(f, "gown", 0.606f, 0.545f, 0.82f, 90, 34, 7, 0, seed + 1, null, 0.99f, null, 0.0011f); s.Hung(inner, gown); s.Hung(inner, gown, 0, 1, 0.8f, 1, -0.0024f, true); Seam(s, inner, gown, t => new Vector2(t, 1), 84, 0.0030f, 0); Seam(s, thread, gown, t => new Vector2(t, 0.965f), 84, 0.0009f, 0.0012f);
            var coat = Hanging(f, "coat", 0.612f, 0.560f, p.Woman ? 1.02f : 1.10f, 120, 36, 9, p.Woman ? 0.42f : 0.52f, seed, gown, 1.05f, null, 0.0004f); Bordered(s, coat, top, trim, thread, vine, 0.060f, true); Hang(s, from);
        }
        private static void TunicOf(Statue s, Kit kit, Person p, Form f, int top, int trim, int gold) { int from = s.Corners.Count; var d = Hanging(f, "tunic", 0.606f, p.Woman ? 0.150f : 0.185f, 0.82f, 80, 15, 10, (p.Seed & 8) == 0 ? 0.10f : 0, p.Seed % 3, null, 1.03f, Wider(f.Body, 0.010f)); Bordered(s, d, top, trim, kit.Of(Stuff.Cloth, p.Trim, 0.72f), p.Rich > 1 ? gold : -1, 0.14f, false); Hang(s, from); }

        /// <summary>A capelet over the shoulders, from a ring round the neck.</summary>
        private static void Capelet(Statue s, Kit kit, Person p, Form f, int cloth, int trim, int gold, Vector2 neck, float y, float length, float full, string name)
        {
            int from = s.Corners.Count; float seed = p.Seed % 3; Vector3 Start(float u, float v) { double a = u * Tau; float k = (float)Math.Pow(v, 0.72), rx = Mathf.Lerp(neck.x, 0.185f * f.Sh, k), rz = Mathf.Lerp(neck.y, 0.135f, k), o = 0.012f * k * Ripple(a, 8, seed); return V((float)Math.Sin(a) * (rx + o), y + 0.012f * (1 - v) - length * 0.62f * k * k, -0.012f + (float)Math.Cos(a) * (rz + o)); }
            float ring = (float)Math.PI * (neck.x + neck.y); var d = Drape.Of(FormattableString.Invariant($"{name}{f.Key}{neck.x:F3}/{y:F3}/{length:F3}/{full:F2}/{seed}"), 84, 17, true, Start, v => Mathf.Lerp(ring * 1.02f, full, (float)Math.Pow(v, 0.80)), length, Wider(f.Body, 0.0125f), (j, n) => j == 0, 0.35f, 130, (int)seed + 40); Bordered(s, d, cloth, trim, kit.Of(Stuff.Cloth, p.Trim, 0.72f), p.Rich > 1 ? gold : -1, 0.13f, false);
            s.Rebind(from, (q, pull) => { float down = Mathf.Clamp01((y - q.y) / 0.05f), t = 0.80f * Soft01((Math.Abs(q.x) - 0.060f * f.Sh) / 0.085f) * down * (1 - 0.45f * Soft01((-0.005f - q.z) / 0.07f)); /* the back stays with the back */ pull[Neck] = (1 - down) * 0.6f; pull[Chest] = 1 - t - pull[Neck]; pull[q.x > 0 ? RArm : LArm] = t; });
        }
        private static float Soft01(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }

        /// <summary>A hood: one piece from the neck over the crown, its rolled rim well before the brow, lined, creased where it bends at the neck. low: with a cloth over the mouth it closes farther.</summary>
        private static void HoodOf(Statue s, Kit kit, Person p, Form f, int cloth, int trim, int gold, bool low)
        {
            int lining = kit.Of(Stuff.Cloth, p.Cap, 0.42f); float seed = p.Seed % 5; Vector3 On(float u, float v)
            {
                // v from the neck (0) to the crown (1); u from the right rim round the back to the left one
                float y = Mathf.Lerp(0.824f, 1.013f, 1 - (float)Math.Pow(1 - v, 1.25)), h = Mathf.Clamp01((y - 0.824f) / 0.189f), dome = (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow(Mathf.Clamp01((h - 0.46f) / 0.54f), 2.3))), neckIn = (0.86f + 0.14f * Soft01(h / 0.34f)) * (1 - 0.34f * (1 - Soft01(h / 0.16f))) /* its ends go down inside the collar */, gap = (low ? 0.62f : 0.74f) * (h < 0.62f ? 0.62f + 0.38f * Soft01(h / 0.30f) : (float)Math.Sqrt(Math.Max(0, 1 - Math.Pow((h - 0.62) / 0.235, 2)))); if (h > 0.855f) gap = 0; double a = gap + (Tau - 2 * gap) * u; float front = (float)Math.Pow(Math.Max(0, Math.Cos(a)), 1.5), back = (float)Math.Max(0, -Math.Cos(a)), rx = 0.0705f * dome * neckIn, rz = (0.0815f + 0.020f * front * Soft01(h / 0.4f) + 0.012f * back * Soft01((h - 0.3f) / 0.4f)) * dome * neckIn;
                float crease = 0.0042f * (float)(Math.Sin(h * 26 + 2.2 * Math.Cos(a) + seed) * back * Math.Exp(-Math.Pow((h - 0.26) / 0.20, 2))) + (0.0036f * (float)Math.Sin(a * 4 + seed + h * 3) + 0.0020f * (float)Math.Sin(a * 9 + seed * 2 - h * 5)) * (1 - 0.35f * h) * Soft01(h * 4), rim = (float)Math.Exp(-Math.Pow(Math.Min(u, 1 - u) / 0.034, 2)) * (gap > 0 ? 1 : 0), way = u < 0.5f ? 1 : -1, wave = rim * (0.0045f * (float)Math.Sin(h * 9 + seed + way) + 0.0028f * (float)Math.Sin(h * 19 + seed * 2 + way * 2)), brow = front * Soft01((h - 0.52f) / 0.22f);
                float cap = Soft01(dome * 2.2f); crease *= cap; /* at the crown all of it meets in one point: no slit */ return V((float)Math.Sin(a) * (rx + crease + 0.0030f * rim) + wave * (float)Math.Sin(a) + way * 0.0016f * rim, y - Mathf.Lerp(0.006f, 0.014f * back * h * h + 0.0045f * brow * (1 + 0.5f * (float)Math.Sin(a * 3 + seed)), cap), -0.004f + (float)Math.Cos(a) * (rz + crease) + 0.006f * rim + wave + Mathf.Lerp(0.010f, 0.012f * front * h * h + 0.011f * brow, cap));
            }
            (int, int, float) Hold(float u, float v) => v < 0.30f ? (Neck, Head, Soft01(v / 0.30f)) : (Head, Hood, 0.30f * Soft01((v - 0.55f) / 0.4f) * Math.Max(0, 1 - Math.Abs(u - 0.5f) * 4)); s.Sheet(cloth, 60, 34, On, Hold, (u, v) => 0.86f + 0.14f * (float)Math.Sin(v * 30)); s.Sheet(lining, 40, 26, (u, v) => { var q = On(u, v); var c = V(0, 0.915f, 0); float k = Math.Min(u, 1 - u) < 0.012f ? 0.999f : 0.955f; return V(q.x * k, c.y + (q.y - c.y) * k, q.z * k); }, Hold, (u, v) => 0.45f + 0.4f * (1 - Math.Min(1, Math.Min(u, 1 - u) * 14)));
            foreach (int e in new[] { 0, 1 }) { float u = e; s.Loft(cloth, Curve(34, t => On(u, t * 0.787f)), t => new Vector2(0.0050f, 0.0038f) * (1 + 0.16f * (float)Math.Sin(t * 21 + seed)), Statue.Circle6, Vector3.right, t => Hold(u, t * 0.787f), false, 165); s.Loft(trim, Curve(34, t => { var q = On(e == 0 ? 0.030f : 0.970f, t * 0.765f); return V(q.x * 1.018f, q.y, q.z + 0.0006f); }), t => Vector2.one * 0.0011f, Statue.Edge4, Vector3.right, t => Hold(u, t * 0.765f), false, 160); }
            s.Loft(cloth, Curve(30, t => { double a = t * Tau; return V((float)Math.Sin(a) * 0.047f, 0.842f - 0.004f * (float)Math.Cos(a) + 0.002f * (float)Math.Sin(a * 5 + seed), -0.008f + (float)Math.Cos(a) * 0.049f); }), t => new Vector2(0.0130f, 0.0110f) * (1 + 0.12f * (float)Math.Sin(t * 31 + seed)), Statue.Circle8, Vector3.up, t => (Neck, Chest, 0.5f), false, 140); // closed at the throat
            if (p.Cloaked) Capelet(s, kit, p, f, cloth, cloth, -1, new Vector2(0.0560f, 0.0600f), 0.838f, 0.055f, 0.47f, "collar"); /* a cloak lies over the shoulders: the hood ends in a short collar under it */
            else Capelet(s, kit, p, f, cloth, p.Mantle ? trim : cloth, p.Mantle ? gold : -1, new Vector2(0.0600f, 0.0640f), 0.838f, p.Mantle ? 0.185f : 0.135f, p.Mantle ? 1.02f : 0.86f, "cowl");
        }

        /// <summary>A sleeve: smooth over the upper arm, creased in the bend of the elbow and pushed up at the wrist; wide ones open toward the hand. bell: its radius there.</summary>
        private static void Sleeve(Statue s, int slot, int trim, Vector3 a, Vector3 e, Vector3 h, float r, float bell, int A, float seed, float end, bool under = false)
        {
            var stop = Vector3.Lerp(e, h, end); bool wide = bell > r * 1.02f; var bow = Statue.Unit((a + stop) / 2 - e, Vector3.forward); // toward the inside of the bend
            float len0 = (e - a).magnitude, len1 = (stop - e).magnitude, half = len0 / (len0 + len1); Vector3 Mid(float v) { float k = v < half ? v / half : (v - half) / (1 - half); var q = v < half ? Vector3.Lerp(a, e, k) : Vector3.Lerp(e, stop, k); float n = (v - half) / 0.07f; return q + bow * (0.0075f * (float)Math.Exp(-n * n)); }
            var rnd = new System.Random((int)(seed * 7) + 3); const int many = 9; var c = new float[many * 5]; for (int i = 0; i < many; i++) { bool elbow = i < 5; c[i * 5] = elbow ? half + (i - 2) * 0.034f + 0.010f * (float)rnd.NextDouble() : i < 7 ? 0.10f + 0.11f * (i - 5) : (wide ? 0.72f : 0.86f) + 0.055f * (i - 7); c[i * 5 + 1] = elbow ? 0 : (float)rnd.NextDouble() * Tau; c[i * 5 + 2] = elbow ? 0.0052f : i < 7 ? 0.0026f : wide ? 0.0028f : 0.0042f; c[i * 5 + 3] = 0.012f + 0.008f * (float)rnd.NextDouble(); c[i * 5 + 4] = ((float)rnd.NextDouble() - 0.5f) * 0.05f; }
            Vector3 On(float u, float v)
            {
                double g = u * Tau; var dir = Statue.Unit(Mid(Math.Min(1, v + 0.02f)) - Mid(Math.Max(0, v - 0.02f)), Vector3.down); var x = Statue.Unit(bow - dir * Vector3.Dot(bow, dir), Vector3.forward); var y = Vector3.Cross(dir, x); float low = Mathf.Clamp01((v - 0.52f) / 0.48f), arm = v < half ? 1.05f - 0.12f * v / half + 0.05f * (float)Math.Sin(v / half * 3.1) : 0.93f, q = Mathf.Lerp(r * arm, bell, low * low) * (0.45f + 0.55f * (float)Math.Sqrt(Mathf.Clamp01(v / 0.11f))) * (bell < r * 0.8f ? 1 - 0.34f * Soft01((v - half - 0.07f) / 0.08f) : 1) * (under ? 0.72f + 0.28f * Soft01((v - half * 0.55f) / (half * 0.5f)) : 1); float o = 0; for (int i = 0; i < many; i++) { float n = (v - c[i * 5] - c[i * 5 + 4] * (float)Math.Sin(g + seed)) / c[i * 5 + 3], mask = 0.5f + 0.5f * (float)Math.Cos(g - c[i * 5 + 1]); if (n > 3 || n < -3) continue; o += c[i * 5 + 2] * mask * ((float)Math.Exp(-(n - 0.9f) * (n - 0.9f)) - 0.9f * (float)Math.Exp(-n * n * 1.6f)); }
                float hang = wide ? low * low * 0.20f : 0; var below = Statue.Unit(Vector3.down - dir * Vector3.Dot(Vector3.down, dir), y); return Mid(v) + (x * (float)Math.Cos(g) + y * (float)Math.Sin(g)) * (q + o) + below * (hang * q);
            }
            (int, int, float) Hold(float u, float v) => v < half - 0.09f ? (A, A, 0) : v > half + 0.09f ? (A + 1, A + 1, 0) : (A, A + 1, Soft01((v - half + 0.09f) / 0.18f)); s.Sheet(slot, 24, 46, On, Hold, (u, v) => { var q = On(u, v); float r0 = (q - Mid(v)).magnitude; return Mathf.Clamp01(0.94f + (r0 - Mathf.Lerp(r, bell, v)) * 26); });
            // the cuff: turned back once, its edge rolled, dark inside
            float cuff = wide ? 0.93f : 0.955f; s.Sheet(trim, 24, 3, (u, v) => { float at = Mathf.Lerp(cuff, 1, v); var q = On(u, at); var m = Mid(at); return m + (q - m) * 1.045f; }, (u, v) => Hold(u, Mathf.Lerp(cuff, 1, v))); s.Loft(trim, Curve(24, t => { var q = On(t, 1); return Mid(1) + (q - Mid(1)) * 1.02f; }), t => Vector2.one * 0.0026f, Statue.Circle6, Vector3.up, One(A + 1), false, 160); if (wide) s.Sheet(slot, 24, 4, (u, v) => { float at = 1 - 0.16f * v; var q = On(u, at); var m = Mid(at); return m + (q - m) * (0.94f - 0.5f * v); }, (u, v) => (A + 1, A + 1, 0), (u, v) => 0.35f * (1 - v));
        }

        /// <summary>A cape on three chains of bones, hung from the shoulders under a rolled collar.</summary>
        private static void CapeOf(Statue s, Kit kit, int slot, float sh, float len, int seed, bool clasps = true, bool thick = false)
        {
            float k = seed % 3; int from = s.Corners.Count, edge = kit.Of(Stuff.Gold, Read.Plain(0xA8843C), 0.9f, 0, 1, true); float long_ = len * 1.24f; const float round = 1.95f; float more = thick ? 0.013f : 0; /* over a cowl */ Vector3 Collar(float u) { double a = round * (1 - 2 * u); return V((float)Math.Sin(a) * (0.098f * sh + more), 0.846f + more * 0.6f - 0.018f * (float)(Math.Sin(a) * Math.Sin(a)), -0.020f - (float)Math.Cos(a) * (0.058f + more)); }
            Vector3 Start(float u, float v) { var c = Collar(u); double a = round * (1 - 2 * u); float q = (float)Math.Pow(v, 0.7), o = 0.026f * q * Ripple(a, 8, k); return V(c.x + (float)Math.Sin(a) * (0.050f * q + o), c.y - long_ * v, Math.Min(c.z, Mathf.Lerp(c.z, -0.105f, Math.Min(1, v * 4))) - 0.055f * q - (float)Math.Cos(a) * o); }
            var body = new List<Drape.Solid>(); void Add(Vector3 a, Vector3 b, float ra, float rb, float flat = 1) => body.Add(new Drape.Solid { A = a, B = b, Ra = ra + more, Rb = rb + more, Flat = flat }); Add(V(0, 0.77f, 0), V(0, 0.62f, 0), 0.102f * sh, 0.090f, 0.80f); Add(V(0, 0.60f, 0), V(0, 0.52f, -0.004f), 0.098f, 0.108f, 0.86f); Add(V(0, 0.52f, 0), V(0, 0.05f, 0), 0.110f, 0.120f, 0.82f); foreach (float m in new[] { -1f, 1 }) Add(V(m * 0.03f, 0.815f, -0.014f), V(m * 0.118f * sh, 0.795f, -0.010f), 0.044f, 0.054f);
            var d = Drape.Of(FormattableString.Invariant($"cape{sh:F2}/{len:F2}/{k}/{more}"), 58, 34, false, Start, v => Mathf.Lerp(0.36f, 0.74f, (float)Math.Pow(v, 0.72)), long_, body.ToArray(), (j, n) => j == 0, 0.20f, 150, seed % 3 + 70); int lining = kit.Of(Stuff.Cloth, new Swatch { Color = kit.Slots[slot].Fixed, At = kit.Slots[slot].Pixels, Dye = kit.Slots[slot].Dye, Count = 1 }, 0.55f);
            s.Hung(slot, d); s.Hung(lining, d, 0, 1, 0, 1, -0.0024f, true); Seam(s, slot, d, t => new Vector2(t, 1), 58, 0.0030f, 0); foreach (int e in new[] { 0, 1 }) Seam(s, slot, d, t => new Vector2(e, t), 34, 0.0030f, 0); Seam(s, lining, d, t => new Vector2(t, 0.955f), 58, 0.0010f, 0.0012f);
            s.Loft(slot, Curve(22, t => Collar(t) + V(0, 0.005f, 0)), t => new Vector2(0.0115f, 0.0090f) * (0.5f + 0.55f * Sn(t * 3.14f)) * (1 + 0.10f * Sn(t * 31 + k)), Statue.Circle8, Vector3.up, One(Chest), false);
            s.Rebind(from, (p, pull) =>
            {
                float v = Mathf.Clamp01((0.838f - p.y) / long_), a = Mathf.Clamp(p.x / Mathf.Lerp(0.116f * sh, 0.2f, v), -1, 1), side = Mathf.Clamp01(Math.Abs(a) * 1.25f - 0.15f); int far = a > 0 ? CapeR : CapeL; void Row(int i, float w) { pull[Cape + i] += w * (1 - side); pull[far + i] += w * side; } if (v < 0.14f) { float t = v / 0.14f; pull[Chest] = 1 - t; Row(0, t); } else if (v < 0.48f) { float t = (v - 0.14f) / 0.34f; Row(0, 1 - t); Row(1, t); } else { float t = Mathf.Clamp01((v - 0.48f) / 0.36f); Row(1, 1 - t); Row(2, t); }
            });
            if (!clasps) return; foreach (float m in new[] { -1f, 1 }) { var c = V(m * 0.056f, 0.812f, 0.050f); s.Loft(edge, new[] { c - V(0, 0, 0.004f), c + V(0, 0, 0.001f), c + V(0, 0, 0.004f) }, t => Vector2.one * (0.0125f - 0.006f * t * t), Statue.Circle10, Vector3.right, One(Chest), false, 180); }
            s.Loft(edge, Curve(14, t => V(0.054f * (2 * t - 1), 0.808f - 0.014f * (1 - (2 * t - 1) * (2 * t - 1)), 0.054f + 0.012f * (1 - (2 * t - 1) * (2 * t - 1)))), t => Vector2.one * (0.0024f + 0.0008f * Sn(t * 70)), Statue.Circle6, Vector3.up, One(Chest), false, 170);
        }
    }
}
