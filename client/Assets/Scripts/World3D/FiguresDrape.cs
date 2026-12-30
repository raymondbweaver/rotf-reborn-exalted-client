using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Cloth that has really hung: a net of points falls over the body, the boots and the floor until it rests, so that its folds start at the belt or the shoulders and break where they meet something.
    /// Done once for every cut and build and kept. Units and axes are the figure's.
    /// </summary>
    internal sealed class Drape
    {
        public struct Solid { public Vector3 A, B; public float Ra, Rb, Flat; /* Flat: how much narrower from front to back, 1 round */ }
        public readonly int Nu, Nv; public readonly bool Closed; public Vector3[] P, N; public float[] Fold; // Fold: -1 in a valley to 1 on a ridge
        private Drape(int nu, int nv, bool closed) { Nu = nu; Nv = nv; Closed = closed; P = new Vector3[nu * nv]; N = new Vector3[nu * nv]; Fold = new float[nu * nv]; }
        public static long Spent; // milliseconds in all, for -stats
        private static readonly ConcurrentDictionary<string, Drape> kept = new ConcurrentDictionary<string, Drape>();

        /// <summary>start: where the net begins (u 0 to 1 across, v down). wide: how long row v is in all when flat; high: the way from the first to the last row. pinned rows stay. stiff: 0 silk to 1 felt.</summary>
        public static Drape Of(string key, int nu, int nv, bool closed, Func<float, float, Vector3> start, Func<float, float> wide, float high, Solid[] body, Func<int, int, bool> pinned, float stiff, int steps, int seed, Drape under = null, Func<float, float> gap = null, float gather = 0)
        {
            under?.Reach(); if (kept.TryGetValue(key, out var d)) return d; if (kept.Count > Most) kept.Clear(); if (shipped.Value.TryGetValue(key, out int place)) return kept[key] = Read(book, place); var clock = System.Diagnostics.Stopwatch.StartNew();
            // a coarse net first finds the large folds, the fine one the small
            var coarse = new Drape(Math.Max(12, nu / 2), Math.Max(6, nv / 2), closed); for (int j = 0; j < coarse.Nv; j++) for (int i = 0; i < coarse.Nu; i++) coarse.P[j * coarse.Nu + i] = start(coarse.U(i), j / (coarse.Nv - 1f)); coarse.Fall(wide, high, body, pinned, stiff, steps, seed, 0.00030f, under, gap, gather);
            d = new Drape(nu, nv, closed); for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) d.P[j * nu + i] = pinned(j, nv) ? start(d.U(i), j / (nv - 1f)) : coarse.At(d.U(i), j / (nv - 1f)); d.Fall(wide, high, body, pinned, stiff, steps * 2 / 5, seed + 1, 0.00012f, under, gap, gather); d.Smooth(); System.Threading.Interlocked.Add(ref Spent, clock.ElapsedMilliseconds); return kept[key] = d;
        }
        // ---- how cloth hangs comes with the game (Shipped), since finding it out is half the work of making a person: places to an 8191st of the net's box
        internal static int Most = 120; private const int Fine = 8191; private static int Guess(int[] q, int i, int nu) => i == 0 ? 0 : i < nu ? q[i - 1] : i % nu == 0 ? q[i - nu] : q[i - 1] + q[i - nu] - q[i - nu - 1]; private static byte[] book; private static readonly Lazy<Dictionary<string, int>> shipped = new Lazy<Dictionary<string, int>>(Index);
        private static Dictionary<string, int> Index() { var o = new Dictionary<string, int>(); try { var b = Shipped.Cloth(); if (b == null) return o; int n = BitConverter.ToInt32(b, 0), at = 4; for (int i = 0; i < n; i++) { int l = BitConverter.ToUInt16(b, at), size = BitConverter.ToInt32(b, at + 2); o[System.Text.Encoding.UTF8.GetString(b, at + 6, l)] = at + 6 + l; at += 6 + l + size; } book = b; } catch (Exception) { o.Clear(); } return o; }
        private static Drape Read(byte[] b, int at)
        {
            int U() { int v = b[at] | b[at + 1] << 8; at += 2; return v; } float F() { float v = BitConverter.ToSingle(b, at); at += 4; return v; } int nu = U(), nv = U(); var d = new Drape(nu, nv, U() == 1); int n = nu * nv; Vector3 low = new Vector3(F(), F(), F()), span = new Vector3(F(), F(), F()) / Fine; var q = new int[n]; // each number is what its neighbours to the left and above did not tell
            for (int k = 0; k < 3; k++, at += n * 2) for (int i = 0; i < n; i++) { int z = b[at + i] | b[at + n + i] << 8; q[i] = (z >> 1 ^ -(z & 1)) + Guess(q, i, nu); float v = low[k] + q[i] * span[k]; if (k == 0) d.P[i].x = v; else if (k == 1) d.P[i].y = v; else d.P[i].z = v; }
            for (int i = 0; i < n; i++) { q[i] = (sbyte)(byte)(b[at + i] + Guess(q, i, nu)); d.Fold[i] = q[i] / 100f; } d.Normals(); return d;
        }
        /// <summary>How far a book's cloth lies from what was written into it: places in thousandths of a body, and folds.</summary>
        internal static (float place, float fold, int many) Proof() { var b = Book(); int n = BitConverter.ToInt32(b, 0), at = 4; float far = 0, fold = 0; for (int i = 0; i < n; i++) { int l = BitConverter.ToUInt16(b, at), size = BitConverter.ToInt32(b, at + 2); var was = kept[System.Text.Encoding.UTF8.GetString(b, at + 6, l)]; var now = Read(b, at + 6 + l); for (int k = 0; k < was.P.Length; k++) { far = Math.Max(far, (was.P[k] - now.P[k]).magnitude); fold = Math.Max(fold, Math.Abs(was.Fold[k] - now.Fold[k])); } at += 6 + l + size; } return (far * 1000, fold, n); }
        /// <summary>All that hung since the program began, for the stock.</summary>
        internal static byte[] Book()
        {
            var m = new System.IO.MemoryStream(); var w = new System.IO.BinaryWriter(m); var all = new SortedDictionary<string, Drape>(StringComparer.Ordinal); foreach (var p in kept) all[p.Key] = p.Value; w.Write(all.Count); foreach (var p in all)
            {
                var d = p.Value; var name = System.Text.Encoding.UTF8.GetBytes(p.Key); w.Write((ushort)name.Length); w.Write(30 + d.P.Length * 7); w.Write(name); w.Write((ushort)d.Nu); w.Write((ushort)d.Nv); w.Write((ushort)(d.Closed ? 1 : 0)); Vector3 low = Vector3.one * 1e9f, high = -low; foreach (var c in d.P) { low = Vector3.Min(low, c); high = Vector3.Max(high, c); } var span = Vector3.Max(high - low, Vector3.one * 1e-6f); w.Write(low.x); w.Write(low.y); w.Write(low.z); w.Write(span.x); w.Write(span.y); w.Write(span.z);
                int n = d.P.Length; var q = new int[n]; var lo = new byte[n]; var hi = new byte[n]; for (int k = 0; k < 3; k++) { for (int i = 0; i < n; i++) { q[i] = Mathf.Clamp((int)((d.P[i][k] - low[k]) / span[k] * Fine + 0.5f), 0, Fine); int m2 = q[i] - Guess(q, i, d.Nu); m2 = m2 << 1 ^ m2 >> 31; lo[i] = (byte)m2; hi[i] = (byte)(m2 >> 8); } w.Write(lo); w.Write(hi); } for (int i = 0; i < n; i++) { q[i] = Mathf.Clamp(Mathf.RoundToInt(d.Fold[i] * 100), -100, 100); lo[i] = (byte)(q[i] - Guess(q, i, d.Nu)); } w.Write(lo);
            }
            w.Flush(); return m.ToArray();
        }
        private float U(int i) => Closed ? i / (float)Nu : i / (Nu - 1f);
        private int Wrap(int i) => Closed ? (i % Nu + Nu) % Nu : Math.Max(0, Math.Min(Nu - 1, i));
        private static T Mix<T>(Func<int, T> at, Func<T, T, float, T> lerp, int a, int b, float t) => lerp(at(a), at(b), t);
        /// <summary>The cloth between its points.</summary>
        public Vector3 At(float u, float v) { Split(u, v, out int a, out int b, out int c, out int d, out float s, out float t); return Vector3.Lerp(Vector3.Lerp(P[a], P[b], s), Vector3.Lerp(P[c], P[d], s), t); }
        public Vector3 Normal(float u, float v) { Split(u, v, out int a, out int b, out int c, out int d, out float s, out float t); return Statue.Unit(Vector3.Lerp(Vector3.Lerp(N[a], N[b], s), Vector3.Lerp(N[c], N[d], s), t), Vector3.up); }
        public float Folds(float u, float v) { Split(u, v, out int a, out int b, out int c, out int d, out float s, out float t); return Mathf.Lerp(Mathf.Lerp(Fold[a], Fold[b], s), Mathf.Lerp(Fold[c], Fold[d], s), t); }
        private void Split(float u, float v, out int a, out int b, out int c, out int d, out float s, out float t) { float x = Closed ? u * Nu : Mathf.Clamp01(u) * (Nu - 1), y = Mathf.Clamp01(v) * (Nv - 1); int i = (int)Math.Floor(x), j = Math.Min(Nv - 2, (int)y); s = x - i; t = y - j; int i0 = Wrap(i), i1 = Wrap(i + 1); a = j * Nu + i0; b = j * Nu + i1; c = a + Nu; d = b + Nu; }

        private void Fall(Func<float, float> wide, float high, Solid[] body, Func<int, int, bool> pinned, float stiff, int steps, int seed, float pull, Drape under, Func<float, float> gap, float gather)
        {
            // plain numbers side by side: Mono is slow with vectors, and this runs a hundred thousand times
            int n = Nu * Nv, w = Nu, rows = Nv; var x = new float[n]; var y = new float[n]; var z = new float[n]; var ox = new float[n]; var oy = new float[n]; var oz = new float[n]; var held = new bool[rows]; var across = new float[rows]; for (int j = 0; j < rows; j++) { held[j] = pinned(j, rows); across[j] = wide(j / (rows - 1f)) / (Closed ? w : w - 1); } float down = high / (rows - 1); var rnd = new System.Random(seed);
            for (int i = 0; i < n; i++) { var q = P[i]; if (!held[i / w]) { q.x += ((float)rnd.NextDouble() - 0.5f) * 0.0016f; q.z += ((float)rnd.NextDouble() - 0.5f) * 0.0016f; } /* nothing hangs quite even */ ox[i] = P[i].x; oy[i] = P[i].y; oz[i] = P[i].z; x[i] = q.x; y[i] = q.y; z[i] = q.z; }
            // the threads that hold it together: from, to, length, how hard, whether they only push apart
            var ta = new List<int>(n * 8); var tb = new List<int>(n * 8); var rest = new List<float>(n * 8); var pullA = new List<float>(n * 8); var pullB = new List<float>(n * 8); var kind = new List<float>(n * 8);
            void Tie(int a, int b, float l, float how, float push, bool fa, bool fb) { if (fa && fb) return; ta.Add(a); tb.Add(b); rest.Add(l); pullA.Add(fa ? 0 : fb ? how : how * 0.5f); pullB.Add(fb ? 0 : fa ? how : how * 0.5f); kind.Add(push); }
            for (int j = 0; j < rows; j++)
            {
                bool h = held[j], h1 = j + 1 < rows && held[j + 1], h2 = j + 2 < rows && held[j + 2]; int at = j * w; float diag = (float)Math.Sqrt(across[j] * across[j] + down * down);
                for (int i = 0; i < w; i++) { int a = at + i, r = i + 1 < w ? a + 1 : Closed ? at : -1, r2 = i + 2 < w ? a + 2 : Closed ? at + i + 2 - w : -1; if (r >= 0) Tie(a, r, across[j], 0.9f, 0.50f, h, h); if (r2 >= 0) Tie(a, r2, across[j] * 2, 0.10f + 0.35f * stiff, -1, h, h); if (j + 1 < rows) { Tie(a, a + w, down, 0.95f, 1, h, h1); if (r >= 0) { Tie(a, r + w, diag, 0.22f, 0.15f, h, h1); Tie(r, a + w, diag, 0.22f, 0.15f, h, h1); } } if (j + 2 < rows) Tie(a, a + w * 2, down * 2, 0.08f + 0.25f * stiff, -1, h, h2); }
            }
            if (gap != null && !Closed) for (int j = 0; j < rows; j++) Tie(j * w, j * w + w - 1, gap(j / (rows - 1f)), 0.5f, 1, held[j], held[j]); // the two front edges do not part farther than this
            int[] A = ta.ToArray(), B = tb.ToArray(); float[] L = rest.ToArray(), KA = pullA.ToArray(), KB = pullB.ToArray(), S = kind.ToArray(); int m = A.Length;
            for (int step = 0; step < steps; step++)
            {
                float drag = step < steps * 3 / 4 ? 0.965f : 0.80f; for (int j = 0; j < rows; j++) if (!held[j]) for (int i = j * w, e = i + w; i < e; i++) { float qx = x[i], qy = y[i], qz = z[i]; x[i] = qx + (qx - ox[i]) * drag; y[i] = qy + (qy - oy[i]) * drag - pull; z[i] = qz + (qz - oz[i]) * drag; if (gather > 0) { x[i] -= qx * gather; z[i] -= qz * gather; } /* a skirt falls in on itself: so its width becomes folds */ ox[i] = qx; oy[i] = qy; oz[i] = qz; }
                for (int it = 0; it < 4; it++) for (int t = 0; t < m; t++)
                {
                    int a = A[t], b = B[t]; float dx = x[b] - x[a], dy = y[b] - y[a], dz = z[b] - z[a], ll = dx * dx + dy * dy + dz * dz, l0 = L[t], k = 1; if (ll < l0 * l0) { k = S[t]; if (k < 0) k = 1; } else if (S[t] < 0) continue; if (ll < 1e-14f) continue; float l = (float)Math.Sqrt(ll); k *= (l - l0) / l; float ka = k * KA[t], kb = k * KB[t]; x[a] += dx * ka; y[a] += dy * ka; z[a] += dz * ka; x[b] -= dx * kb; y[b] -= dy * kb; z[b] -= dz * kb; // cloth can be pulled, hardly pushed
                }
                for (int j = 0; j < rows; j++) if (!held[j]) for (int i = j * w, e = i + w; i < e; i++) { var q = new Vector3(x[i], y[i], z[i]); for (int o = 0; o < body.Length; o++) Out(body[o], ref q); if (under != null) under.Off(ref q); if (q.y < 0.004f) { q.y = 0.004f; ox[i] += (q.x - ox[i]) * 0.6f; oy[i] += (q.y - oy[i]) * 0.6f; oz[i] += (q.z - oz[i]) * 0.6f; } x[i] = q.x; y[i] = q.y; z[i] = q.z; }
            }
            for (int i = 0; i < n; i++) P[i] = new Vector3(x[i], y[i], z[i]);
        }
        private static void Out(in Solid s, ref Vector3 q)
        {
            float hi = Math.Max(s.A.y + s.Ra, s.B.y + s.Rb), lo = Math.Min(s.A.y - s.Ra, s.B.y - s.Rb); if (q.y > hi || q.y < lo) return; var d = s.B - s.A; float ll = d.x * d.x + d.y * d.y + d.z * d.z, t = ll < 1e-9f ? 0 : Mathf.Clamp01(((q.x - s.A.x) * d.x + (q.y - s.A.y) * d.y + (q.z - s.A.z) * d.z) / ll), r = s.Ra + (s.Rb - s.Ra) * t; float x = q.x - s.A.x - d.x * t, y = q.y - s.A.y - d.y * t, z = (q.z - s.A.z - d.z * t) / s.Flat, l2 = x * x + y * y + z * z; if (l2 >= r * r || l2 < 1e-10f) return; float k = r / (float)Math.Sqrt(l2); q.x += x * (k - 1); q.y += y * (k - 1); q.z += z * (k - 1) * s.Flat;
        }
        // how far out this cloth reaches, by the way round and the height: what the next layer lies on
        private const int Round = 48, Rows = 14; private const double Tau = Math.PI * 2; private volatile float[] far; private float top, low;
        private void Reach()
        {
            if (far != null) return; var r = new float[(Round + 1) * (Rows + 1)]; float hi = 0, lo = 9; foreach (var q in P) { hi = Math.Max(hi, q.y); lo = Math.Min(lo, q.y); } for (int j = 0; j <= Rows; j++) for (int i = 0; i < Round; i++) { float best = 0; for (int k = -1; k <= 1; k++) for (int h = -1; h <= 1; h++) { float u = (i + k * 0.5f) / Round; var q = At(u - (float)Math.Floor(u), Mathf.Clamp01((j + h * 0.5f) / Rows)); best = Math.Max(best, (float)Math.Sqrt(q.x * q.x + q.z * q.z)); } r[j * (Round + 1) + i] = best; } for (int j = 0; j <= Rows; j++) r[j * (Round + 1) + Round] = r[j * (Round + 1)]; top = hi; low = lo; far = r;
        }
        private void Off(ref Vector3 q)
        {
            var f = far; float y = (top - q.y) / (top - low) * Rows; if (y < 0 || y > Rows + 0.5f) return; float x = (float)(Math.Atan2(q.x, q.z) / Tau) * Round; if (x < 0) x += Round; int i = Math.Min(Round - 1, (int)x), j = Math.Min(Rows - 1, (int)y), a = j * (Round + 1) + i; x -= i; y = Math.Min(1, y - j); float r = Mathf.Lerp(Mathf.Lerp(f[a], f[a + 1], x), Mathf.Lerp(f[a + Round + 1], f[a + Round + 2], x), y) + 0.0115f, l = (float)Math.Sqrt(q.x * q.x + q.z * q.z); if (l >= r || l < 1e-5f) return; q.x *= r / l; q.z *= r / l;
        }
        private void Normals()
        {
            for (int j = 0; j < Nv; j++) for (int i = 0; i < Nu; i++) { int a = j * Nu + i; var x = P[j * Nu + Wrap(i + 1)] - P[j * Nu + Wrap(i - 1)]; var y = P[Math.Min(Nv - 1, j + 1) * Nu + i] - P[Math.Max(0, j - 1) * Nu + i]; N[a] = Statue.Unit(Vector3.Cross(y, x), Vector3.up); }
        }
        private void Smooth()
        {
            Normals();
            for (int j = 0; j < Nv; j++) for (int i = 0; i < Nu; i++) { int a = j * Nu + i; float wide = 0; var mid = Vector3.zero; for (int k = 1; k <= 3; k++) { var l = P[j * Nu + Wrap(i - k)]; var r = P[j * Nu + Wrap(i + k)]; mid += l + r; wide += (l - r).magnitude; } Fold[a] = Mathf.Clamp(Vector3.Dot(P[a] - mid / 6, N[a]) / (wide / 6 + 1e-6f) * 2.4f, -1, 1); }
            for (int turn = 0; turn < 3; turn++) { var f = (float[])Fold.Clone(); for (int j = 0; j < Nv; j++) for (int i = 0; i < Nu; i++) { int up = Math.Max(0, j - 1) * Nu, on = j * Nu, low = Math.Min(Nv - 1, j + 1) * Nu, l = Wrap(i - 1), r = Wrap(i + 1); Fold[on + i] = f[on + i] * 0.3f + (f[on + l] + f[on + r]) * 0.13f + (f[up + i] + f[low + i]) * 0.22f; } } // folds run long: smoothed most along them
        }
    }
}
