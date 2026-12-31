using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What a surface is made of, by Prop3D.shader's numbers.</summary>
    public enum Mat : byte { Plain, Leaf, Bark, Wood, Stone, Metal, Cloth, Skin, Snow, Crystal, Glass, Gate, Bulb, Flesh, Blade, Liquid, Coal, Smoke, Masonry, Cliff, Ice, Pool, Soil }

    /// <summary>N: normal and how far it follows the wind. C: colour and how open the place is. M: material, rough, glow (255: 4 times its colour), cover (0 to 127 snow, 128 to 255 moss).</summary>
    [StructLayout(LayoutKind.Sequential)] public struct PropVertex { public Vector3 P; public Color32 N, C, M; public Vector2 Uv; }

    /// <summary>A place for real fire: metres are tiles, from the object's foot, x to its right, y up, z away from who looks at its front.</summary>
    public struct PropFlame { public Vector3 At; public float Size; public Color Color; }

    /// <summary>Always the same row for the same seed, on every PC.</summary>
    public sealed class Rng
    {
        private uint s; public Rng(int seed) { s = (uint)seed * 2654435761u ^ 0x9E3779B9u; if (s == 0) s = 1; for (int i = 0; i < 4; i++) Next(); }
        private uint Next() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public float F() => (Next() >> 8) / 16777216f; public float R(float a, float b) => a + (b - a) * F(); public int I(int n) => (int)(F() * n); public bool Is(float p) => F() < p; public float Off(float a) => R(-a, a);
        public Vector3 Ball() { while (true) { var v = new Vector3(Off(1), Off(1), Off(1)); float q = v.sqrMagnitude; if (q < 1 && q > 0.01f) return v / Sure.Sqrtf(q); } }
        public Vector3 Around(float up = 0) { float a = F() * 6.2832f; return new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)); }
        public T Of<T>(T[] a) => a[I(a.Length)];
    }

    /// <summary>Builds a prop's mesh from tubes, turned shapes, boxes, stones, leaves. Units are tiles, y up, the foot at 0, the front toward -z. Runs on any thread.</summary>
    public sealed class PropMaker
    {
        public readonly List<PropVertex> V = new List<PropVertex>(2048); public readonly List<int> I = new List<int>(6144); public readonly List<PropFlame> Flames = new List<PropFlame>();
        /// <summary>What was built, piece by piece, for the coarse twin. Grids: rows of columns, each a strip that may lose some of both.</summary>
        private struct Piece { public int V, I, Rows, Cols; public bool Card; } private readonly List<Piece> pieces = new List<Piece>();
        private void Next(int rows = 0, int cols = 0, bool card = false) => pieces.Add(new Piece { V = V.Count, I = I.Count, Rows = rows, Cols = cols, Card = card });
        // what the next shape is made of
        public Mat Mat; public Vector3 C = Vector3.one; public float Rough = 0.8f, Glow, Snow, Moss, Sway, SwayFrom, SwayHigh = 1, Ao = 1, Ground = 0.5f;
        // where the next shape goes
        public Vector3 O; public Quaternion Q = Quaternion.identity; public float S = 1; public Func<Vector3, Vector3> Warp;

        public PropMaker Of(Mat mat, Vector3 c, float rough = 0.8f, float glow = 0) { Mat = mat; C = c; Rough = rough; Glow = glow; return this; }
        public PropMaker At(Vector3 o, Quaternion q, float s = 1) { O = o; Q = q; S = s; return this; }
        public PropMaker At(float x, float y, float z, float turn = 0, float s = 1) { O = new Vector3(x, y, z); Q = Spin(turn); S = s; return this; }
        /// <summary>Builds something in a place of its own within the present one.</summary>
        public void In(Vector3 o, Quaternion q, float s, Action build) { var (o0, q0, s0) = (O, Q, S); O = o0 + q0 * o * s0; Q = q0 * q; S = s0 * s; build(); O = o0; Q = q0; S = s0; }
        public PropMaker Home() { O = Vector3.zero; Q = Quaternion.identity; S = 1; Warp = null; return this; }
        public static Quaternion Spin(float degrees) { float a = degrees * 0.00872665f; return new Quaternion(0, Mathf.Sin(a), 0, Mathf.Cos(a)); }
        public static Quaternion Turn(Vector3 axis, float degrees) { float a = degrees * 0.00872665f, k = Mathf.Sin(a); axis = axis.normalized; return new Quaternion(axis.x * k, axis.y * k, axis.z * k, Mathf.Cos(a)); }

        private static byte U(float f) => (byte)(Mathf.Clamp01(f) * 255 + 0.5f); private static byte Sn(float f) => unchecked((byte)(sbyte)Mathf.Round(Mathf.Clamp(f, -1, 1) * 127));
        public int Vert(Vector3 p, Vector3 n, float u = 0, float v = 0, float ao = 1, float sway = 0)
        {
            if (Warp != null) p = Warp(p); p = O + Q * (p * S); n = Q * n; float l = n.magnitude; if (l > 1e-6f) n /= l; float up = Mathf.Clamp01((p.y - SwayFrom) / SwayHigh);
            V.Add(new PropVertex { P = p, N = new Color32(Sn(n.x), Sn(n.y), Sn(n.z), Sn(Sway * up * (0.4f + 0.6f * up) + sway)), C = new Color32(U(C.x), U(C.y), U(C.z), U(Ao * ao * Mathf.Lerp(Ground, 1, p.y * 3.5f))), M = new Color32((byte)Mat, U(Rough), U(Glow / 4), (byte)(Moss > 0 ? 128 + (int)(Mathf.Clamp01(Moss) * 127) : (int)(Mathf.Clamp01(Snow) * 127))), Uv = new Vector2(u, v) });
            return V.Count - 1;
        }
        public void Tri(int a, int b, int c) { I.Add(a); I.Add(b); I.Add(c); }
        public void Quad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }
        public void Flame(Vector3 at, float size, Color color) => Flames.Add(new PropFlame { At = O + Q * (at * S), Size = size * S, Color = color });
        public static readonly Color Fire = new Color(1, 0.52f, 0.17f);

        // ---- round things

        /// <summary>A branch, a rope, a horn: a tube along points with a radius at each.</summary>
        public void Tube(Vector3[] p, float[] r, int sides, float lump = 0, float sway = 0)
        {
            Next(p.Length, sides + 1); Vector3 side = Vector3.zero; int first = V.Count, n = p.Length; float along = 0;
            for (int i = 0; i < n; i++)
            {
                Vector3 t = (p[Math.Min(n - 1, i + 1)] - p[Math.Max(0, i - 1)]).normalized; if (i == 0) side = Vector3.Cross(t, Mathf.Abs(t.y) > 0.9f ? Vector3.right : Vector3.up).normalized; else { side = (side - t * Vector3.Dot(side, t)).normalized; along += (p[i] - p[i - 1]).magnitude; }
                Vector3 over = Vector3.Cross(t, side); float slope = i + 1 < n ? (r[i] - r[i + 1]) / Mathf.Max(1e-4f, (p[i + 1] - p[i]).magnitude) : 0;
                for (int k = 0; k <= sides; k++)
                {
                    float a = k % sides * 6.28319f / sides; Vector3 d = side * Mathf.Cos(a) + over * Mathf.Sin(a); float q = r[i] * (lump == 0 ? 1 : 1 + lump * Mathf.Sin(a * 3 + along * 9) * Mathf.Cos(a * 2 + 1.3f + along * 4));
                    Vert(p[i] + d * q, d + t * slope, along, k * 6.28319f / sides * Mathf.Max(r[0], 0.02f), 1, sway * i / (n - 1f));
                }
            }
            for (int i = 0; i + 1 < n; i++) for (int k = 0; k < sides; k++) { int a = first + i * (sides + 1) + k; Quad(a, a + 1, a + sides + 2, a + sides + 1); }
            if (r[n - 1] > 0.004f) { Next(); Lid(p[n - 1], (p[n - 1] - p[n - 2]).normalized, first + (n - 1) * (sides + 1), sides); }
        }
        public void Stick(Vector3 a, Vector3 b, float r0, float r1, int sides = 6) => Tube(new[] { a, b }, new[] { r0, r1 }, sides);
        private void Lid(Vector3 at, Vector3 n, int ring, int sides) { int c = V.Count; Vert(at, n); for (int k = 0; k <= sides; k++) { var v = V[ring + k]; v.N = V[c].N; V.Add(v); } for (int k = 0; k < sides; k++) Tri(c, c + 1 + k, c + 2 + k); }

        /// <summary>Turned on a lathe: pairs of radius and height from below to above. Corners sharper than 40 degrees stay sharp. flutes: grooves round it.</summary>
        public void Lathe(int sides, params float[] ry) => Lathe(sides, 0, 0, ry);
        public void Lathe(int sides, int flutes, float deep, float[] ry)
        {
            Next(); int n = ry.Length / 2; var slope = new Vector2[n - 1]; for (int i = 0; i + 1 < n; i++) slope[i] = new Vector2(ry[i * 2 + 3] - ry[i * 2 + 1], ry[i * 2] - ry[i * 2 + 2]).normalized; float along = 0;
            for (int i = 0; i + 1 < n; i++)
            {
                Vector2 low = i > 0 && Vector2.Dot(slope[i], slope[i - 1]) > 0.76f ? (slope[i] + slope[i - 1]).normalized : slope[i], high = i + 2 < n && Vector2.Dot(slope[i], slope[i + 1]) > 0.76f ? (slope[i] + slope[i + 1]).normalized : slope[i];
                float r0 = ry[i * 2], y0 = ry[i * 2 + 1], r1 = ry[i * 2 + 2], y1 = ry[i * 2 + 3], len = new Vector2(r1 - r0, y1 - y0).magnitude; if (len < 1e-5f) continue; int first = V.Count;
                if (sides <= 8) { for (int k = 0; k < sides; k++) { float a = k * 6.28319f / sides, b = (k + 1) * 6.28319f / sides, c = (a + b) / 2; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), e = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)), lo = new Vector3(Mathf.Cos(c) * low.x, low.y, Mathf.Sin(c) * low.x), hi = new Vector3(Mathf.Cos(c) * high.x, high.y, Mathf.Sin(c) * high.x); int q = Vert(d * r0 + Vector3.up * y0, lo, along, a * r0); Vert(e * r0 + Vector3.up * y0, lo, along, b * r0); Vert(e * r1 + Vector3.up * y1, hi, along + len, b * r1); Vert(d * r1 + Vector3.up * y1, hi, along + len, a * r1); Quad(q, q + 1, q + 2, q + 3); } along += len; continue; }
                for (int k = 0; k <= sides; k++)
                {
                    float a = k * 6.28319f / sides, x = Mathf.Cos(a), z = Mathf.Sin(a), g = 1, tilt = 0; if (flutes > 0) { g = 1 - deep * Mathf.Abs(Mathf.Sin(a * flutes / 2)); tilt = -deep * flutes / 2 * Mathf.Cos(a * flutes / 2) * Mathf.Sign(Mathf.Sin(a * flutes / 2)); }
                    Vector3 side = new Vector3(-z, 0, x) * -tilt; Vert(new Vector3(x * r0 * g, y0, z * r0 * g), new Vector3(x * low.x, low.y, z * low.x) + side, along, a * Mathf.Max(r0, r1)); Vert(new Vector3(x * r1 * g, y1, z * r1 * g), new Vector3(x * high.x, high.y, z * high.x) + side, along + len, a * Mathf.Max(r0, r1));
                }
                for (int k = 0; k < sides; k++) { int a = first + k * 2; Quad(a, a + 2, a + 3, a + 1); } along += len;
            }
        }
        public void Ball(Vector3 c, Vector3 r, int detail = 2, float ao = 1)
        {
            Next(); Ico(detail, out var p, out var t); int first = V.Count; foreach (var d in p) Vert(c + Vector3.Scale(d, r), new Vector3(d.x / r.x, d.y / r.y, d.z / r.z), d.x, d.y, ao); foreach (int i in t) I.Add(first + i);
        }
        public void Ball(Vector3 c, float r, int detail = 2) => Ball(c, Vector3.one * r, detail);
        /// <summary>A ring lying flat, turned by the place it is put at.</summary>
        public void Ring(Vector3 c, Vector3 axis, float radius, float thick, int around = 24, int sides = 8, float from = 0, float to = 360)
        {
            axis = axis.normalized; Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized, w = Vector3.Cross(axis, u); var p = new Vector3[around + 1]; var r = new float[around + 1];
            for (int i = 0; i <= around; i++) { float a = Mathf.Lerp(from, to, i / (float)around) * Mathf.Deg2Rad; p[i] = c + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * radius; r[i] = thick; } Tube(p, r, sides);
        }

        // ---- things with edges

        /// <summary>A box with rounded edges; its grain runs along the longest side. half: half its size.</summary>
        public void Box(Vector3 c, Vector3 half, float bevel = 0.012f)
        {
            Next(); bevel = Mathf.Min(bevel, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.8f); int first = V.Count, main = half.x >= half.y && half.x >= half.z ? 0 : half.y >= half.z ? 1 : 2;
            for (int i = 0; i < 8; i++) for (int a = 0; a < 3; a++)
                {
                    var s = new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2 & 1) * 2 - 1); var p = Vector3.Scale(s, half); var n = Vector3.zero; n[a] = s[a]; for (int b = 0; b < 3; b++) if (b != a) p[b] -= s[b] * bevel;
                    int across = a != 0 && main != 0 ? 0 : a != 1 && main != 1 ? 1 : 2; Vert(c + p, n, p[main] + c[(main + 1) % 3] * 3, p[across] + c[across] + a * 0.37f);
                }
            int K(int i, int a) => first + i * 3 + a;
            for (int a = 0; a < 3; a++)
            {
                int b = 1 << (a + 1) % 3, d = 1 << (a + 2) % 3, w = 1 << a; for (int s = 0; s < 2; s++) Quad(K(s * w, a), K(s * w + b, a), K(s * w + b + d, a), K(s * w + d, a));
                int e = (a + 1) % 3, f = (a + 2) % 3; for (int s = 0; s < 4; s++) { int o = (s & 1) * b + (s >> 1) * d; Quad(K(o, e), K(o + w, e), K(o + w, f), K(o, f)); } // the edges along a
            }
            for (int i = 0; i < 8; i++) Tri(K(i, 0), K(i, 1), K(i, 2));
        }
        public void Box(float x, float y, float z, float wide, float high, float deep, float bevel = 0.012f) => Box(new Vector3(x, y + high / 2, z), new Vector3(wide, high, deep) / 2, bevel);

        /// <summary>One flat piece with its corners in a row round it.</summary>
        public void Flat(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n) { Next(); float w = (b - a).magnitude, h = (d - a).magnitude; int k = Vert(a, n, a.x, 0); Vert(b, n, a.x + w, 0); Vert(c, n, a.x + w, h); Vert(d, n, a.x, h); Quad(k, k + 1, k + 2, k + 3); }
        /// <summary>An upright face that looks to -z.</summary>
        public void Wall(float x0, float x1, float y0, float y1, float z, bool boards) { if (x1 - x0 < 1e-4f || y1 - y0 < 1e-4f) return; int n = boards ? 3 : 1; for (int i = 0; i < n; i++) { float a = Mathf.Lerp(y0, y1, i / (float)n), b = Mathf.Lerp(y0, y1, (i + 1f) / n); Flat(new Vector3(x0, a, z), new Vector3(x1, a, z), new Vector3(x1, b, z), new Vector3(x0, b, z), Vector3.back); } }
        /// <summary>A grid of points; rows first. n: the normal at a place.</summary>
        public void Strip(int rows, int cols, Func<int, int, Vector3> at, Func<int, int, Vector3, Vector3> n) { Next(rows, cols); int k = V.Count; for (int i = 0; i < rows; i++) for (int j = 0; j < cols; j++) { var p = at(i, j); Vert(p, n(i, j, p), p.x, p.z); } for (int i = 0; i + 1 < rows; i++) for (int j = 0; j + 1 < cols; j++) { int q = k + i * cols + j; Quad(q, q + 1, q + cols + 1, q + cols); } }
        /// <summary>A flat board of any four corners, its top at their height, its grain from a to b.</summary>
        public void Plank(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float thick, float bevel)
        {
            Next(); Vector3 mid = (a + b + c + d) / 4; Vector3[] p = { a, b, c, d }; int k = V.Count; Vector3 In(Vector3 q) { Vector3 e = mid - q; float l = e.magnitude; return q + e * Mathf.Min(0.8f, bevel * 1.4f / Mathf.Max(0.01f, l)); } for (int i = 0; i < 4; i++) Vert(In(p[i]), Vector3.up, p[i].x, p[i].z); Quad(k, k + 1, k + 2, k + 3);
            for (int i = 0; i < 4; i++) { Vector3 e = p[i], f = p[(i + 1) & 3], t = f - e; if (t.sqrMagnitude < 1e-6f) continue; Vector3 n = Vector3.Cross(t, Vector3.up).normalized; if (Vector3.Dot(n, (e + f) / 2 - mid) < 0) n = -n; Vector3 low = Vector3.down * bevel, s = (n + Vector3.up).normalized; int q = Vert(In(e), s, e.x, e.z); Vert(In(f), s, f.x, f.z); Vert(f + low, s, f.x, f.z); Vert(e + low, s, e.x, e.z); Quad(q, q + 1, q + 2, q + 3); q = Vert(e + low, n, e.x + e.z, 0); Vert(f + low, n, f.x + f.z, 0); Vert(f + Vector3.down * thick, n, f.x + f.z, thick); Vert(e + Vector3.down * thick, n, e.x + e.z, thick); Quad(q, q + 1, q + 2, q + 3); }
        }
        /// <summary>A shingle: lower edge a b, upper edge d c, and the thickness that shows below.</summary>
        public void Shingle(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, float thick) { Next(); float len = ((d + c) - (a + b)).magnitude / 2, u = a.x * 0.7f + a.z * 3; int k = Vert(a, n, 0, a.x + u); Vert(b, n, 0, b.x + u); Vert(c, n, len, c.x + u); Vert(d, n, len, d.x + u); Quad(k, k + 1, k + 2, k + 3); Vector3 f = Vector3.back, down = Vector3.down * thick; float g = Ao; Ao *= 0.7f; k = Vert(a, f, 0, a.x + u); Vert(b, f, 0, b.x + u); Vert(b + down, f, 0.02f, b.x + u); Vert(a + down, f, 0.02f, a.x + u); Quad(k, k + 1, k + 2, k + 3); Ao = g; }

        /// <summary>A flat shape given a thickness: the outline (x, y) round its middle, which must see every corner.</summary>
        public void Slab(Vector2[] line, float deep, float bevel = 0.015f, float z = 0)
        {
            Next(); int n = line.Length; Vector2 mid = Vector2.zero; foreach (var p in line) mid += p / n;
            for (int side = -1; side <= 1; side += 2)
            {
                int c = Vert(new Vector3(mid.x, mid.y, z + side * deep / 2), new Vector3(0, 0, side), mid.x, mid.y), ring = V.Count; for (int i = 0; i < n; i++) { Vector2 d = line[i] - mid, p = mid + d * Mathf.Max(0, 1 - bevel / Mathf.Max(0.01f, d.magnitude)); Vert(new Vector3(p.x, p.y, z + side * deep / 2), new Vector3(0, 0, side), p.x, p.y); }
                for (int i = 0; i < n; i++) Tri(c, ring + i, ring + (i + 1) % n);
                int rim = V.Count; for (int i = 0; i < n; i++) { Vector2 a = line[i], b = line[(i + 1) % n], t = b - a, o = new Vector2(t.y, -t.x); if (Vector2.Dot(o, a - mid) < 0) o = -o; Vector3 q = new Vector3(o.x, o.y, 0).normalized, m = (q + new Vector3(0, 0, side)).normalized; float len = t.magnitude;
                    Vector2 da = a - mid, db = b - mid, ia = mid + da * Mathf.Max(0, 1 - bevel / Mathf.Max(0.01f, da.magnitude)), ib = mid + db * Mathf.Max(0, 1 - bevel / Mathf.Max(0.01f, db.magnitude)); float zo = z + side * deep / 2, zi = z + side * Mathf.Max(0, deep / 2 - bevel);
                    int k = Vert(new Vector3(ia.x, ia.y, zo), m, 0, 0); Vert(new Vector3(ib.x, ib.y, zo), m, len, 0); Vert(new Vector3(b.x, b.y, zi), m, len, bevel); Vert(new Vector3(a.x, a.y, zi), m, 0, bevel); Quad(k, k + 1, k + 2, k + 3);
                    if (side < 0) { k = Vert(new Vector3(a.x, a.y, zi), q, 0, 0); Vert(new Vector3(b.x, b.y, zi), q, len, 0); Vert(new Vector3(b.x, b.y, 2 * z - zi), q, len, deep); Vert(new Vector3(a.x, a.y, 2 * z - zi), q, 0, deep); Quad(k, k + 1, k + 2, k + 3); } }
            }
        }
        public static Vector2[] Star(int points, float outer, float inner, float y = 0) { var p = new Vector2[points * 2]; for (int i = 0; i < p.Length; i++) { float a = i * Mathf.PI / points + Mathf.PI / 2, r = i % 2 == 0 ? outer : inner; p[i] = new Vector2(Mathf.Cos(a) * r, y + Mathf.Sin(a) * r); } return p; }
        /// <summary>A door's or gravestone's outline: straight sides, a round head.</summary>
        public static Vector2[] Arch(float wide, float high, float head, int n = 10) { var p = new List<Vector2> { new Vector2(-wide / 2, 0), new Vector2(wide / 2, 0) }; for (int i = 0; i <= n; i++) { float a = i * Mathf.PI / n; p.Add(new Vector2(Mathf.Cos(a) * wide / 2, high - head + Mathf.Sin(a) * head)); } return p.ToArray(); }

        /// <summary>Triangles with their own points; edges flatter than crease (a cosine) are smooth, others sharp. shade: a facet's own brightness.</summary>
        public void Facets(List<Vector3> p, int[] t, float crease, float shade = 0, Rng r = null)
        {
            Next(); int f = t.Length / 3; var n = new Vector3[f]; var at = new List<int>[p.Count]; for (int i = 0; i < f; i++) { Vector3 c = Vector3.Cross(p[t[i * 3 + 1]] - p[t[i * 3]], p[t[i * 3 + 2]] - p[t[i * 3]]); n[i] = c.sqrMagnitude > 1e-14f ? c.normalized : Vector3.zero; for (int k = 0; k < 3; k++) (at[t[i * 3 + k]] ?? (at[t[i * 3 + k]] = new List<int>(6))).Add(i); }
            var made = new Dictionary<(int, int), int>(); Vector3 old = C;
            for (int i = 0; i < f; i++)
            {
                if (n[i] == Vector3.zero) continue; int a = 0, b = 0;
                for (int k = 0; k < 3; k++)
                {
                    int q = t[i * 3 + k]; Vector3 sum = Vector3.zero; foreach (int j in at[q]) if (Vector3.Dot(n[j], n[i]) > crease) sum += n[j]; sum.Normalize(); int key = (int)(sum.x * 40 + 50) | (int)(sum.y * 40 + 50) << 8 | (int)(sum.z * 40 + 50) << 16;
                    if (!made.TryGetValue((q, key), out int at2)) { if (shade > 0) { float h = Mathf.Abs(Mathf.Sin(Mathf.Round(sum.x * 3) * 12.9f + Mathf.Round(sum.y * 3) * 78.2f + Mathf.Round(sum.z * 3) * 37.7f) * 437.5f) % 1; C = old * (1 + shade * (h - 0.5f) * 2); } at2 = made[(q, key)] = Vert(p[q], sum, p[q].x, p[q].y); }
                    if (k == 0) a = at2; else if (k == 1) b = at2; else Tri(a, b, at2);
                }
            }
            C = old;
        }

        /// <summary>A stone: a ball from which flat pieces were struck off.</summary>
        public void Rock(Vector3 c, Vector3 r, Rng rng, int cuts = 14, int detail = 3, float rough = 0.10f, float crease = 0.86f)
        {
            Ico(detail, out var d, out var t); var p = new List<Vector3>(d.Length); var n = new Vector3[cuts]; var off = new float[cuts]; for (int i = 0; i < cuts; i++) { n[i] = (rng.Ball() + Vector3.up * rng.R(-0.1f, 0.5f)).normalized; off[i] = rng.R(0.58f, 0.93f); }
            float a = rng.R(0, 9), b = rng.R(0, 9); var turn = Spin(rng.R(0, 360));
            foreach (var q in d) { var v = q * (1 + rough * (Mathf.Sin(q.x * 3.1f + a) * Mathf.Cos(q.z * 2.7f + b) + 0.5f * Mathf.Sin(q.y * 6.3f + b + q.x * 4))); for (int i = 0; i < cuts; i++) { float k = Vector3.Dot(v, n[i]) - off[i]; if (k > 0) v -= n[i] * k * 0.96f; } p.Add(c + turn * Vector3.Scale(v, r)); }
            Facets(p, t, crease, 0.10f);
        }

        /// <summary>A grown crystal: a prism that ends in a slanted point.</summary>
        public void Prism(Vector3 foot, Vector3 dir, float len, float r, int sides, Rng rng, float tip = 0.28f)
        {
            dir = dir.normalized; Vector3 u = Vector3.Cross(dir, Mathf.Abs(dir.y) > 0.9f ? Vector3.right : Vector3.up).normalized, w = Vector3.Cross(dir, u); var p = new List<Vector3>(); var t = new List<int>(); float turn = rng.F() * 6; Vector3 end = foot + dir * len + (u * rng.Off(1) + w * rng.Off(1)) * r * 0.45f; var rr = new float[sides]; for (int i = 0; i < sides; i++) rr[i] = r * rng.R(0.78f, 1.12f);
            for (int ring = 0; ring < 2; ring++) for (int i = 0; i < sides; i++) { float a = turn + i * 6.28319f / sides; p.Add(foot + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * rr[i] * (ring == 0 ? 0.8f : 1) + dir * (ring == 0 ? 0 : len * (1 - tip) + rng.Off(len * 0.06f))); }
            p.Add(end); for (int i = 0; i < sides; i++) { int j = (i + 1) % sides; t.AddRange(new[] { i, j, sides + j, i, sides + j, sides + i, sides + i, sides + j, sides * 2 }); } Facets(p, t.ToArray(), 0.985f, 0.12f);
        }

        // ---- leaves

        /// <summary>One card of leaves, blossoms or needles from the leaf picture, laid across n. shade: the normal it is lit with, for a soft crown.</summary>
        public void Card(Vector3 c, Vector3 n, Vector3 up, float size, LeafCell cell, Vector3 shade, float ao = 1, float flutter = 0.12f)
        {
            Next(0, 0, true); Vector3 x = Vector3.Cross(up, n).normalized * (size / 2), y = Vector3.Cross(n, x).normalized * (size / 2); PropLeaves.Uv(cell, out float u, out float v, out float w); int k = V.Count; shade = shade.normalized; Vector3 lift = n.normalized * (size * 0.12f);
            Vert(c - x - y - lift, shade - (x + y) / size * 0.7f, u, v, ao, flutter * 0.4f); Vert(c + x - y + lift, shade + (x - y) / size * 0.7f, u + w, v, ao, flutter * 0.5f); Vert(c + x + y - lift, shade + (x + y) / size * 0.7f, u + w, v + w, ao, flutter); Vert(c - x + y + lift, shade - (x - y) / size * 0.7f, u, v + w, ao, flutter); Quad(k, k + 1, k + 2, k + 3);
        }
        /// <summary>A frond: a strip of the leaf picture along a bow, folded at its rib. droop: how far it turns down over its length, in degrees.</summary>
        public void Frond(Vector3 foot, Vector3 dir, float len, float wide, float droop, int parts, LeafCell cell, float fold = 0.25f, float ao0 = 0.6f, float flutter = 0.25f, float taper = 1)
        {
            Next(parts + 1, 3); PropLeaves.Uv(cell, out float u, out float v, out float w); dir = dir.normalized; Vector3 side = Vector3.Cross(Vector3.up, dir); side = side.sqrMagnitude < 1e-4f ? Vector3.right : side.normalized; var turn = Turn(side, droop / parts); Vector3 p = foot; int first = V.Count;
            for (int i = 0; i <= parts; i++)
            {
                float t = i / (float)parts, h = wide / 2 * Mathf.Lerp(1, taper, t); Vector3 up = Vector3.Cross(dir, side); float ao = Mathf.Lerp(ao0, 1, t * 1.6f), s = flutter * t * t;
                Vert(p - side * h - up * h * fold, up - side * 0.5f, u, v + w * t, ao, s); Vert(p, up, u + w / 2, v + w * t, ao * 0.92f, s); Vert(p + side * h - up * h * fold, up + side * 0.5f, u + w, v + w * t, ao, s);
                if (i < parts) { int k = first + i * 3; Quad(k, k + 1, k + 4, k + 3); Quad(k + 1, k + 2, k + 5, k + 4); } p += dir * (len / parts); dir = turn * dir;
            }
        }
        /// <summary>A blade of grass, a petal, a leaf of its own: a strip that narrows to a point. belly: where it is widest.</summary>
        public void Blade(Vector3 foot, Vector3 dir, float len, float wide, float droop, int parts = 3, Vector3? tip = null, float belly = 0, float flutter = 0.35f, float ao0 = 0.45f)
        {
            Next(parts + 1, 2); dir = dir.normalized; Vector3 side = Vector3.Cross(Vector3.up, dir); side = side.sqrMagnitude < 1e-3f ? Vector3.right : side.normalized; var turn = Turn(side, droop / parts); Vector3 p = foot, c = C, end = tip ?? c * 1.25f; int first = V.Count;
            for (int i = 0; i <= parts; i++)
            {
                float t = i / (float)parts, h = wide / 2 * (belly > 0 ? Mathf.Sin(Mathf.PI * Sure.Powf(Mathf.Clamp(t, 0.04f, 0.995f), Mathf.Log(0.5f) / Mathf.Log(belly))) : 1 - t * t * 0.97f); Vector3 up = Vector3.Cross(dir, side); C = Vector3.Lerp(c, end, t); float ao = Mathf.Lerp(ao0, 1, t * 1.5f), s = flutter * t * t;
                Vert(p - side * h, up - side * 0.45f, 0, t, ao, s); Vert(p + side * h, up + side * 0.45f, 1, t, ao, s); if (i < parts) { int k = first + i * 2; Quad(k, k + 1, k + 3, k + 2); } p += dir * (len / parts); dir = turn * dir;
            }
            C = c;
        }

        /// <summary>A poured body from Mould set into this mesh, each point with the picture's colour there. scale: tiles a pixel.</summary>
        public void Relief(Cast c, float scale, float deep, Func<float, float, Vector3> color)
        {
            Next(); int first = V.Count; Vector3 old = C; for (int i = 0; i < c.Shade.Length; i++) { C = color(c.Uv[i * 2], c.Uv[i * 2 + 1]); Vert(new Vector3(c.Position[i * 3] * scale, c.Position[i * 3 + 1] * scale, -c.Position[i * 3 + 2] * scale * deep), new Vector3(c.Normal[i * 3] * deep, c.Normal[i * 3 + 1] * deep, -c.Normal[i * 3 + 2]), c.Position[i * 3] * scale, c.Position[i * 3 + 1] * scale); }
            foreach (int i in c.Index) I.Add(first + i); C = old;
        }

        // ---- the coarse twin

        /// <summary>The same body with a third of its triangles, for shadows and for afar: half the leaf cards, larger; tubes with fewer sides and rings; nothing smaller than small.</summary>
        public void Coarse(List<PropVertex> v, List<int> t, float small = 0.075f)
        {
            int cards = 0; int[] rows = new int[64], cols = new int[128];
            for (int k = 0; k < pieces.Count; k++)
            {
                var p = pieces[k]; bool last = k + 1 == pieces.Count; int v1 = last ? V.Count : pieces[k + 1].V, i1 = last ? I.Count : pieces[k + 1].I, from = p.V, start = p.I, at = v.Count; if (v1 <= p.V) continue;
                if (p.Card) { if ((cards++ & 1) == 0) { Vector3 mid = (V[p.V].P + V[p.V + 2].P) / 2; for (int i = 0; i < 4; i++) { var q = V[p.V + i]; q.P = mid + (q.P - mid) * 1.40f; v.Add(q); } for (int i = 0; i < 6; i++) t.Add(I[p.I + i] - p.V + at); } from += 4; start += 6; }
                else if (p.Rows > 1 && p.Rows < 64 && p.Cols < 128)
                {
                    from += p.Rows * p.Cols; start += (p.Rows - 1) * (p.Cols - 1) * 6; if (Span(p.V, from) >= small)
                    {
                        int n = 0, m = 0, step = p.Rows > 3 ? 2 : p.Cols == 2 ? p.Rows - 1 : 1, wide = p.Cols > 5 ? p.Cols > 12 ? 3 : 2 : 1; for (int i = 0; i < p.Rows - 1; i += step) rows[n++] = i; rows[n++] = p.Rows - 1; for (int i = 0; i < p.Cols - 1; i += wide) cols[m++] = i; cols[m++] = p.Cols - 1;
                        for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) v.Add(V[p.V + rows[i] * p.Cols + cols[j]]); for (int i = 0; i + 1 < n; i++) for (int j = 0; j + 1 < m; j++) { int q = at + i * m + j; t.Add(q); t.Add(q + 1); t.Add(q + m + 1); t.Add(q); t.Add(q + m + 1); t.Add(q + m); }
                    }
                }
                if (from >= v1 || Span(from, v1) < small) continue; at = v.Count; for (int i = from; i < v1; i++) v.Add(V[i]); // the rest as it is
                for (int i = start; i + 2 < i1; i += 3) { int x = I[i] - from, y = I[i + 1] - from, z = I[i + 2] - from, n = v1 - from; if (x >= 0 && y >= 0 && z >= 0 && x < n && y < n && z < n) { t.Add(x + at); t.Add(y + at); t.Add(z + at); } }
            }
        }
        private float Span(int a, int b) { Vector3 lo = V[a].P, hi = lo; for (int i = a + 1; i < b; i++) { lo = Vector3.Min(lo, V[i].P); hi = Vector3.Max(hi, V[i].P); } return (hi - lo).magnitude; }

        // ---- spheres of triangles, made once

        private static readonly Vector3[][] icoP = new Vector3[5][]; private static readonly int[][] icoT = new int[5][];
        public static void Ico(int detail, out Vector3[] p, out int[] t)
        {
            lock (icoP)
            {
                if (icoP[0] == null)
                {
                    const float g = 1.618034f; var v = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
                    for (int i = 0; i < 12; i++) v[i] = v[i].normalized; icoP[0] = v; icoT[0] = new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
                }
                for (int d = 1; d <= detail; d++)
                {
                    if (icoP[d] != null) continue; var v = new List<Vector3>(icoP[d - 1]); var o = icoT[d - 1]; var n = new List<int>(o.Length * 4); var half = new Dictionary<long, int>(); int Mid(int a, int b) { long k = a < b ? (long)a << 32 | (uint)b : (long)b << 32 | (uint)a; if (half.TryGetValue(k, out int m)) return m; v.Add((v[a] + v[b]).normalized); return half[k] = v.Count - 1; }
                    for (int i = 0; i < o.Length; i += 3) { int a = Mid(o[i], o[i + 1]), b = Mid(o[i + 1], o[i + 2]), c = Mid(o[i + 2], o[i]); n.AddRange(new[] { o[i], a, c, o[i + 1], b, a, o[i + 2], c, b, a, b, c }); } icoP[d] = v.ToArray(); icoT[d] = n.ToArray();
                }
                p = icoP[detail]; t = icoT[detail];
            }
        }
    }
}
