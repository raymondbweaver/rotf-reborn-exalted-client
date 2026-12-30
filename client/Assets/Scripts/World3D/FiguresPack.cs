using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// A net of triangles as few bytes that unpack fast. Triangles are put in an order in which each hangs on an edge of one shortly before, so most cost a byte, and a new corner is guessed from
    /// its neighbours: only what the guess missed is written. The card likes this order as well. Places keep a 16383rd of the body's box and normals a quarter of a degree in the fine net, what is only seen from afar a little less: no eye sees the difference.
    /// </summary>
    internal static class Net
    {
        private const int Edges = 16, Lately = 13;

        // ---- the order

        /// <summary>Puts triangles in an order where each shares an edge or a corner with one just before, and numbers the corners as they come.</summary>
        internal static void Order(Corner[] c, int many, int[] x, int n, out Corner[] corners, out int[] index)
        {
            int t = n / 3; var first = Scratch.Of<int>(0, many + 1, true); var of = Scratch.Of<int>(1, n); for (int i = 0; i < n; i++) first[x[i] + 1]++; for (int i = 0; i < many; i++) first[i + 1] += first[i]; var fill = Scratch.Of<int>(2, many); Array.Copy(first, fill, many); for (int i = 0; i < n; i++) of[fill[x[i]]++] = i / 3;
            var done = Scratch.Of<bool>(0, t, true); var to = Scratch.Of<int>(3, many); for (int i = 0; i < many; i++) to[i] = -1; var put = index = new int[n]; var order = Scratch.Of<int>(4, many); int next = 0, at = 0, seed = 0; var hot = new Queue<(int a, int b)>();
            void Take(int f, int turn) { done[f] = true; for (int k = 0; k < 3; k++) { int v = x[f * 3 + (k + turn) % 3]; if (to[v] < 0) { to[v] = next; order[next++] = v; } put[at++] = to[v]; } int a = x[f * 3 + turn], b = x[f * 3 + (turn + 1) % 3], d = x[f * 3 + (turn + 2) % 3]; hot.Enqueue((d, b)); hot.Enqueue((a, d)); }
            while (at < n)
            {
                bool found = false; while (hot.Count > 0 && !found)
                {
                    var (a, b) = hot.Peek(); for (int i = first[a]; i < first[a + 1]; i++) { int f = of[i]; if (done[f]) continue; for (int k = 0; k < 3; k++) if (x[f * 3 + k] == a && x[f * 3 + (k + 1) % 3] == b) { hot.Dequeue(); Take(f, k); found = true; break; } if (found) break; }
                    if (!found) hot.Dequeue(); if (hot.Count > 12) { var keep = hot.ToArray(); hot.Clear(); for (int i = keep.Length - 10; i < keep.Length; i++) hot.Enqueue(keep[i]); }
                }
                if (found) continue; while (seed < t && done[seed]) seed++; if (seed < t) { Take(seed, 0); var (a, b) = (x[seed * 3], x[seed * 3 + 1]); hot.Enqueue((b, a)); }
            }
            corners = new Corner[next]; for (int i = 0; i < next; i++) corners[i] = c[order[i]];
        }

        // ---- triangles

        // a triangle: high half the edge it hangs on (15: none), low half its third corner: 0 a new one, 1 to 13 one met lately, 14 as far back as is written behind, 15 with edge 15: three corners follow
        private struct Memory { public int[] A, B, C, V; public int E, N; public static Memory New() => new Memory { A = new int[Edges], B = new int[Edges], C = new int[Edges], V = new int[16] }; public void Edge(int a, int b, int c) { int i = E++ & Edges - 1; A[i] = a; B[i] = b; C[i] = c; } public void Met(int v) => V[N++ & 15] = v; }
        private static void Behind(Stream s, int v) { while (v >= 128) { s.WriteByte((byte)(v & 127 | 128)); v >>= 7; } s.WriteByte((byte)v); }

        /// <summary>guess: for every corner the two it hangs between and the one opposite, -1 where there is none.</summary>
        private static void PutIndex(int[] x, int n, MemoryStream codes, MemoryStream more, int[] guess)
        {
            var m = Memory.New(); int next = 0; void Fresh(int v, int a, int b, int c) { guess[v * 3] = a; guess[v * 3 + 1] = b; guess[v * 3 + 2] = c; }
            for (int i = 0; i < n; i += 3)
            {
                int a = x[i], b = x[i + 1], c = x[i + 2], edge = -1; for (int k = 0; k < Edges - 1 && k < m.E && edge < 0; k++) { int e = m.E - 1 - k & Edges - 1; int p = m.A[e], q = m.B[e]; if (p == a && q == b) edge = k; else if (p == b && q == c) { edge = k; int t = a; a = b; b = c; c = t; } else if (p == c && q == a) { edge = k; int t = a; a = c; c = b; b = t; } }
                if (edge >= 0)
                {
                    int e = m.E - 1 - edge & Edges - 1, opposite = m.C[e]; if (c == next) { codes.WriteByte((byte)(edge << 4)); Fresh(c, a, b, opposite); next++; m.Met(c); } else { int late = -1; for (int k = 0; k < Lately && k < m.N; k++) if (m.V[m.N - 1 - k & 15] == c) { late = k; break; } if (late >= 0) codes.WriteByte((byte)(edge << 4 | late + 1)); else { codes.WriteByte((byte)(edge << 4 | 14)); Behind(more, next - c); m.Met(c); } }
                    m.Edge(c, b, a); m.Edge(a, c, b);
                }
                else { codes.WriteByte(0xFF); int was = i == 0 ? -1 : next - 1; foreach (int v in new[] { a, b, c }) { if (v == next) { Behind(more, 0); Fresh(v, was, -1, -1); next++; } else Behind(more, next - v); was = v; m.Met(v); } m.Edge(b, a, c); m.Edge(c, b, a); m.Edge(a, c, b); }
            }
        }
        private static void GetIndex(byte[] p, int codes, ref int more, int n, int[] x, int[] guess)
        {
            var m = Memory.New(); int[] A = m.A, B = m.B, C = m.C, V = m.V; int next = 0, E = 0, N = 0; for (int i = 0; i < n; i += 3)
            {
                int code = p[codes++], a, b, c, e; if (code != 0xFF)
                {
                    e = E - 1 - (code >> 4) & Edges - 1; a = A[e]; b = B[e]; int w = code & 15; if (w == 0) { c = next++; int f = c * 3; guess[f] = a; guess[f + 1] = b; guess[f + 2] = C[e]; V[N++ & 15] = c; } else if (w < 14) c = V[N - w & 15]; else { c = next - Number(p, ref more); V[N++ & 15] = c; }
                    e = E++ & Edges - 1; A[e] = c; B[e] = b; C[e] = a; e = E++ & Edges - 1; A[e] = a; B[e] = c; C[e] = b;
                }
                else
                {
                    a = One(p, ref more, ref next, i == 0 ? -1 : next - 1, guess); b = One(p, ref more, ref next, a, guess); c = One(p, ref more, ref next, b, guess); V[N++ & 15] = a; V[N++ & 15] = b; V[N++ & 15] = c; e = E++ & Edges - 1; A[e] = b; B[e] = a; C[e] = c; e = E++ & Edges - 1; A[e] = c; B[e] = b; C[e] = a; e = E++ & Edges - 1; A[e] = a; B[e] = c; C[e] = b;
                }
                x[i] = a; x[i + 1] = b; x[i + 2] = c;
            }
        }
        private static int Number(byte[] p, ref int at) { int v = 0, s = 0; while (true) { int q = p[at++]; v |= (q & 127) << s; if (q < 128) return v; s += 7; } }
        private static int One(byte[] p, ref int more, ref int next, int before, int[] guess) { int r = Number(p, ref more); if (r > 0) return next - r; int v = next++; guess[v * 3] = before; guess[v * 3 + 1] = guess[v * 3 + 2] = -1; return v; }

        // ---- corners

        // a normal as a place on an eight-sided die folded flat
        private static void Fold(Vector3 n, int Turn, out int u, out int v) { float l = Math.Abs(n.x) + Math.Abs(n.y) + Math.Abs(n.z); if (l < 1e-9f) { u = v = Turn / 2; return; } float x = n.x / l, y = n.y / l; if (n.z < 0) { float t = x; x = (1 - Math.Abs(y)) * (t >= 0 ? 1 : -1); y = (1 - Math.Abs(t)) * (y >= 0 ? 1 : -1); } u = (int)((x * 0.5f + 0.5f) * Turn + 0.5f); v = (int)((y * 0.5f + 0.5f) * Turn + 0.5f); }
        /// <summary>A corner as whole numbers: x y z u v slot open edge shade b0-3 w1-3 U V.</summary>
        private const int Fields = 18; private static readonly int[] wide = { 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 2, 2 };
        private static void Whole(in Corner q, Vector3 low, Vector3 span, int Far, int Turn, int Tones, int[] o, int at)
        {
            o[at] = Mathf.Clamp((int)((q.At.x - low.x) / span.x * Far + 0.5f), 0, Far); o[at + 1] = Mathf.Clamp((int)((q.At.y - low.y) / span.y * Far + 0.5f), 0, Far); o[at + 2] = Mathf.Clamp((int)((q.At.z - low.z) / span.z * Far + 0.5f), 0, Far); Fold(q.Normal, Turn, out o[at + 3], out o[at + 4]);
            int Q(int w) => Tones == 6 ? Math.Min(63, w + 2 >> 2) : Math.Min(31, w + 4 >> 3) * 2; int w1 = Q(q.W1), w2 = Q(q.W2), w3 = Q(q.W3); o[at + 5] = q.Slot; o[at + 6] = Tones == 6 ? Q(q.Open) : Math.Min(15, q.Open + 8 >> 4) * 4; o[at + 7] = Q(q.Edge); o[at + 8] = Q(q.Shade); o[at + 9] = q.B0; o[at + 10] = w1 == 0 && q.B1 == 0 ? q.B0 : q.B1; o[at + 11] = w2 == 0 ? 0 : q.B2; o[at + 12] = w3 == 0 ? 0 : q.B3; o[at + 13] = w1; o[at + 14] = w2; o[at + 15] = w3; o[at + 16] = q.U; o[at + 17] = q.V;
        }
        /// <summary>Writes a net.</summary>
        internal static void Put(BinaryWriter w, Corner[] c, int many, int[] x, int n, int places = 14, int turns = 10)
        {
            Order(c, many, x, n, out var corners, out var index); Put(w, corners, index, n, places, turns);
        }
        /// <summary>The same for a net that Order has put in order.</summary>
        internal static void Put(BinaryWriter w, Corner[] corners, int[] index, int n, int places, int turns)
        {
            int Far = (1 << places) - 1, Turn = (1 << turns) - 1, many; w.Write((byte)places); w.Write((byte)turns); many = corners.Length; Vector3 low = Vector3.one * 1e9f, high = -low; foreach (var q in corners) { low = Vector3.Min(low, q.At); high = Vector3.Max(high, q.At); } var span = Vector3.Max(high - low, Vector3.one * 1e-6f); w.Write(many); w.Write(n); w.Write(low.x); w.Write(low.y); w.Write(low.z); w.Write(span.x); w.Write(span.y); w.Write(span.z);
            var guess = new int[many * 3]; var codes = new MemoryStream(); var more = new MemoryStream(); PutIndex(index, n, codes, more, guess); w.Write((int)more.Length); w.Write(codes.GetBuffer(), 0, (int)codes.Length); w.Write(more.GetBuffer(), 0, (int)more.Length); if (many == 0) return;
            var o = new int[many * Fields]; for (int i = 0; i < many; i++) Whole(corners[i], low, span, Far, Turn, turns > 8 ? 6 : 5, o, i * Fields); var low8 = new byte[many]; var high8 = new byte[many];
            for (int f = 0; f < Fields; f++) { for (int i = 0; i < many; i++) { int d = o[i * Fields + f] - Guess(o, guess, i, f); int z = d << 1 ^ d >> 31; low8[i] = (byte)z; high8[i] = (byte)(z >> 8); if (f >= 16) { z = (ushort)(short)d; z = (short)z << 1 ^ (short)z >> 15; low8[i] = (byte)z; high8[i] = (byte)(z >> 8); } } w.Write(low8); if (wide[f] == 2) w.Write(high8); }
        }
        private static int Guess(int[] o, int[] guess, int i, int f)
        {
            int a = guess[i * 3], b = guess[i * 3 + 1], c = guess[i * 3 + 2]; if (a < 0) return 0; int x = o[a * Fields + f]; if (b < 0) return x; int y = o[b * Fields + f]; if (f < 3) return c < 0 ? x + y >> 1 : x + y - o[c * Fields + f]; return f < 5 || f > 5 && f < 9 || f > 12 && f < 16 ? x + y >> 1 : x;
        }
        /// <summary>Reads what Put wrote, from place at in p on, which moves behind it.</summary>
        internal static void Get(byte[] p, ref int at, out Corner[] corners, out int many, out int[] index, out int n)
        {
            int k = at; int I() { int v = BitConverter.ToInt32(p, k); k += 4; return v; } float F() { float v = BitConverter.ToSingle(p, k); k += 4; return v; } int Far = (1 << p[k]) - 1, Turn = (1 << p[k + 1]) - 1; k += 2; int top = Turn > 255 ? 63 : 62; int m = many = I(); n = I(); float lx = F(), ly = F(), lz = F(), sx = F() / Far, sy = F() / Far, sz = F() / Far; int extra = I(), codes = k, more = k + n / 3; k = more + extra; corners = Finished.SomeCorners(m); index = Finished.SomeInts(n); at = k; if (m == 0) return;
            var g = Scratch.Of<int>(0, m * 3); GetIndex(p, codes, ref more, n, index, g); var o = Scratch.Of<int>(1, m * 5); var cs = corners; var by = Scratch.Of<int>(2, m * 11);
            for (int f = 0; f < 5; f++, k += m * 2) for (int i = 0, h = 0, q = f * m; i < m; i++, h += 3) { int z = p[k + i] | p[k + m + i] << 8, d = z >> 1 ^ -(z & 1), a = g[h]; if (a >= 0) { int x = o[q + a], b = g[h + 1]; if (b >= 0) { int c = g[h + 2]; x = f < 3 && c >= 0 ? x + o[q + b] - o[q + c] : x + o[q + b] >> 1; } d += x; } o[q + i] = d; }
            for (int f = 5; f < 16; f++, k += m) { bool mean = f != 5 && !(f > 8 && f < 13); for (int i = 0, h = 0, q = (f - 5) * m; i < m; i++, h += 3) { int z = p[k + i], d = z >> 1 ^ -(z & 1), a = g[h]; if (a >= 0) { int x = by[q + a], b = g[h + 1]; if (mean && b >= 0) x = x + by[q + b] >> 1; d += x; } by[q + i] = d & 255; } }
            for (int i = 0; i < m; i++)
            {
                ref Corner c = ref cs[i]; c.At.x = lx + o[i] * sx; c.At.y = ly + o[m + i] * sy; c.At.z = lz + o[2 * m + i] * sz; float x = o[3 * m + i] * (2f / Turn) - 1, y = o[4 * m + i] * (2f / Turn) - 1, z = 1 - (x < 0 ? -x : x) - (y < 0 ? -y : y); if (z < 0) { float t = x; x = (1 - (y < 0 ? -y : y)) * (t >= 0 ? 1 : -1); y = (1 - (t < 0 ? -t : t)) * (y >= 0 ? 1 : -1); } float l = 1 / (float)Math.Sqrt(x * x + y * y + z * z); c.Normal.x = x * l; c.Normal.y = y * l; c.Normal.z = z * l;
                c.Slot = (byte)by[i]; c.Open = Full(by[m + i], top == 63 ? 63 : 60); c.Edge = Full(by[2 * m + i], top); c.Shade = Full(by[3 * m + i], top); c.B0 = (byte)by[4 * m + i]; c.B1 = (byte)by[5 * m + i]; c.B2 = (byte)by[6 * m + i]; c.B3 = (byte)by[7 * m + i]; int w1 = Full(by[8 * m + i], top), w2 = Full(by[9 * m + i], top), w3 = Full(by[10 * m + i], top), over = w1 + w2 + w3 - 255; if (over > 0) w1 -= over; c.W1 = (byte)w1; c.W2 = (byte)w2; c.W3 = (byte)w3; c.W0 = (byte)(255 - w1 - w2 - w3);
                int a = g[i * 3], u = p[k + i] | p[k + m + i] << 8, v = p[k + 2 * m + i] | p[k + 3 * m + i] << 8; u = u >> 1 ^ -(u & 1); v = v >> 1 ^ -(v & 1); if (a >= 0) { u += cs[a].U; v += cs[a].V; } c.U = (ushort)u; c.V = (ushort)v;
            }
            at = k + m * 4;
        }
        /// <summary>A net that uses only corners of another one, c; c as Order left them.</summary>
        internal static void PutPart(BinaryWriter w, Corner[] c, Corner[] part, int[] x, int n)
        {
            Order(part, part.Length, x, n, out var corners, out var index); var where = new Dictionary<Corner, int>(c.Length, new Same()); for (int i = c.Length - 1; i >= 0; i--) where[c[i]] = i; var codes = new MemoryStream(); var more = new MemoryStream(); var guess = new int[corners.Length * 3]; PutIndex(index, n, codes, more, guess); int was = 0; foreach (var q in corners) { int i = where[q], d = i - was; Behind(more, d << 1 ^ d >> 31); was = i; }
            w.Write(corners.Length); w.Write(n); w.Write((int)more.Length); w.Write(codes.GetBuffer(), 0, (int)codes.Length); w.Write(more.GetBuffer(), 0, (int)more.Length);
        }
        private sealed class Same : IEqualityComparer<Corner> { public bool Equals(Corner a, Corner b) => a.At == b.At && a.Slot == b.Slot && a.U == b.U && a.V == b.V && a.Normal == b.Normal && a.Open == b.Open && a.Shade == b.Shade && a.B0 == b.B0 && a.W0 == b.W0 && a.B1 == b.B1; public int GetHashCode(Corner c) => (c.At.x.GetHashCode() * 31 + c.At.y.GetHashCode()) * 31 + c.At.z.GetHashCode(); }
        internal static void GetPart(byte[] p, ref int at, Corner[] c, out Corner[] corners, out int many, out int[] index, out int n)
        {
            many = BitConverter.ToInt32(p, at); n = BitConverter.ToInt32(p, at + 4); int extra = BitConverter.ToInt32(p, at + 8), codes = at + 12, more = codes + n / 3; at = more + extra; corners = Finished.SomeCorners(many); index = Finished.SomeInts(n); GetIndex(p, codes, ref more, n, index, Scratch.Of<int>(0, many * 3 + 3)); int was = 0; for (int i = 0; i < many; i++) { int z = Number(p, ref more); was += z >> 1 ^ -(z & 1); corners[i] = c[was]; }
        }
        private static byte Full(int q, int top) => (byte)(q >= top ? 255 : q << 2);
    }
}
