using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Large arrays that a thread uses again for its next figure: what is thrown away here would make the whole game stop for the garbage. Longer than asked, and full of old numbers unless clear.</summary>
    internal static class Scratch
    {
        private static class Kept<T> { [ThreadStatic] public static T[][] All; }
        public static T[] Of<T>(int which, int n, bool clear = false) { var all = Kept<T>.All ?? (Kept<T>.All = new T[10][]); var a = all[which]; if (a == null || a.Length < n) return all[which] = new T[Mathf.NextPowerOfTwo(Math.Max(1024, n))]; if (clear) Array.Clear(a, 0, n); return a; }
    }

    /// <summary>
    /// Takes the triangles away that nobody sees: first those buried in another layer, then, edge by edge, those whose loss changes the surface least
    /// (quadric errors, Garland and Heckbert). A corner is only ever moved onto its neighbour, so its normal, colour and bones stay true.
    /// </summary>
    public static class Thin
    {
        private struct Quadric
        {
            public double A, B, C, D, E, F, G, H, I, J; // of a plane's 4 x 4: aa ab ac ad bb bc bd cc cd dd
            public Quadric(Vector3 n, double d, double w) { A = n.x * n.x * w; B = n.x * n.y * w; C = n.x * n.z * w; D = n.x * d * w; E = n.y * n.y * w; F = n.y * n.z * w; G = n.y * d * w; H = n.z * n.z * w; I = n.z * d * w; J = d * d * w; }
            public void Add(in Quadric o) { A += o.A; B += o.B; C += o.C; D += o.D; E += o.E; F += o.F; G += o.G; H += o.H; I += o.I; J += o.J; }
            /// <summary>How far off its planes a place is, squared.</summary>
            public double Off(Vector3 p) => At(p) / (1e-9 + A + E + H);
            public double At(Vector3 p) { double x = p.x, y = p.y, z = p.z; return A * x * x + 2 * B * x * y + 2 * C * x * z + 2 * D * x + E * y * y + 2 * F * y * z + 2 * G * y + H * z * z + 2 * I * z + J; }
        }

        /// <summary>from: where the clay ends in corners and indices; what follows (rings and sheets) is thrifty already. slack: how far the surface may move. dear: by slot, below 1 for what must keep more. farthest: never beyond this part of slack squared, goal or not. sag: how deep a straight edge may cut through what is round.</summary>
        public static void Out(List<Corner> corners, List<int> index, int cornersEnd, int indexEnd, int goal, float slack, bool[] buried, bool rough, List<Part> part, float[] dear = null, double farthest = 1e9, float sag = 0)
        {
            int n = cornersEnd, all = corners.Count; var c = Scratch.Of<Corner>(0, all); corners.CopyTo(c); var tri = Scratch.Of<int>(0, indexEnd); int t = 0; for (int i = 0; i < indexEnd; i += 3) { int a = index[i], b = index[i + 1], d = index[i + 2]; if (buried != null && buried[a] && buried[b] && buried[d]) continue; tri[t] = a; tri[t + 1] = b; tri[t + 2] = d; t += 3; } int live = t / 3;
            var q = Scratch.Of<Quadric>(0, n, true); var worth = Scratch.Of<float>(0, n); for (int i = 0; i < n; i++) worth[i] = part == null ? dear == null ? 1 : dear[c[i].Slot] : part[i].Head ? 0.012f : part[i].Dear ? 0.035f : Mathf.Clamp(part[i].Cell * part[i].Cell / 0.000225f, 0.08f, 1); /* fine work is kept longer */ var gone = Scratch.Of<bool>(0, t / 3 + 1, true); var dead = Scratch.Of<bool>(1, n, true); var edge = Scratch.Of<bool>(2, n, true); // at the rim of an open piece
            // every corner's triangles as a chain through their three places: joining two corners joins their chains
            var head = Scratch.Of<int>(1, n); var tail = Scratch.Of<int>(2, n); var link = Scratch.Of<int>(3, t); for (int i = 0; i < n; i++) head[i] = tail[i] = -1; for (int i = 0; i < t; i++) { int v = tri[i]; link[i] = -1; if (head[v] < 0) head[v] = i; else link[tail[v]] = i; tail[v] = i; } for (int i = 0; i < n; i++) dead[i] = head[i] < 0;
            for (int f = 0; f < t; f += 3) { Vector3 a = c[tri[f]].At, b = c[tri[f + 1]].At, d = c[tri[f + 2]].At, o = Vector3.Cross(b - a, d - a); float l = o.magnitude; if (l < 1e-12f) continue; o /= l; var k = new Quadric(o, -Vector3.Dot(o, a), l * 0.5f); q[tri[f]].Add(k); q[tri[f + 1]].Add(k); q[tri[f + 2]].Add(k); }
            for (int f = 0; f < t; f += 3) for (int k = 0; k < 3; k++) { int a = tri[f + k], b = tri[f + (k + 1) % 3], met = 0; for (int m = head[a]; m >= 0; m = link[m]) { int o = m / 3 * 3; if (tri[o] == b || tri[o + 1] == b || tri[o + 2] == b) met++; } if (met == 1) { edge[a] = true; edge[b] = true; if (rough) Rim(c, tri, f, a, b, q); } }

            if (rough) Tips(c, tri, t, n, q);
            // passes with a rising limit: cheap collapses first, no queue needed
            double max = (double)slack * slack; int many = rough ? 30 : 9; /* for afar in small steps, so that everywhere goes first what shows least; in large ones the parts first in line lose all and the last nothing */ for (int pass = 0; pass < many && live > goal; pass++)
            {
                double limit = rough ? max * 2e-4 * Sure.Pow(1.55, pass) : max * (pass < 5 ? Sure.Pow((pass + 1) / 5.0, 2.6) : (pass - 4) * (pass - 4) * 1.6); if (rough && limit > max * farthest) break; int before = live;
                for (int f = 0; f < t / 3 && live > goal; f++)
                {
                    if (gone[f]) continue; for (int k = 0; k < 3; k++)
                    {
                        int a = tri[f * 3 + k], b = tri[f * 3 + (k + 1) % 3]; double most = limit * worth[a]; if (q[a].Off(c[b].At) > most && q[b].Off(c[a].At) > most) continue; if (edge[a] && !edge[b]) { int s = a; a = b; b = s; } if (edge[a] && !(rough && edge[b])) continue; if (!Fits(c, head, link, tri, gone, a, b, q, most, rough, sag)) { if (edge[b] && !(rough && edge[a]) || !Fits(c, head, link, tri, gone, b, a, q, most, rough, sag)) continue; int s = a; a = b; b = s; }
                        // a goes onto b
for (int e = head[a]; e >= 0; e = link[e]) { int g = e / 3; if (gone[g]) continue; int o = g * 3; if (tri[o] == b || tri[o + 1] == b || tri[o + 2] == b) { gone[g] = true; live--; continue; } for (int m = 0; m < 3; m++) if (tri[o + m] == a) tri[o + m] = b; }
                        if (head[a] >= 0) { if (head[b] < 0) head[b] = head[a]; else link[tail[b]] = head[a]; tail[b] = tail[a]; } head[a] = tail[a] = -1; q[b].Add(q[a]); dead[a] = true; int last = -1; for (int e = head[b]; e >= 0; e = link[e]) { if (gone[e / 3]) continue; if (last < 0) head[b] = e; else link[last] = e; last = e; } if (last < 0) head[b] = -1; else link[last] = -1; tail[b] = last; break;
                    }
                }
                if (pass > (rough ? 24 : 6) && before - live < 20) break;
            }
            // close the ranks
            var to = Scratch.Of<int>(4, all); corners.Clear(); for (int i = 0; i < all; i++) if (i >= n || !dead[i] && head[i] >= 0) { to[i] = corners.Count; corners.Add(c[i]); }
            int rest = index.Count; var tail3 = Scratch.Of<int>(5, rest - indexEnd); for (int i = indexEnd; i < rest; i++) tail3[i - indexEnd] = to[index[i]]; index.Clear(); for (int f = 0; f < t / 3; f++) if (!gone[f]) { index.Add(to[tri[f * 3]]); index.Add(to[tri[f * 3 + 1]]); index.Add(to[tri[f * 3 + 2]]); } for (int i = 0; i < rest - indexEnd; i++) index.Add(tail3[i]);
        }

        // Planes alone let a cuff slide along its arm into nothing and a horn sink into its root, since all their planes run along them. So a rim is held by a plane that stands on it, and a tip by its place.
        private static void Rim(Corner[] c, int[] tri, int f, int a, int b, Quadric[] q)
        {
            Vector3 p = c[a].At, way = c[b].At - p, n = Vector3.Cross(Vector3.Cross(c[tri[f + 1]].At - c[tri[f]].At, c[tri[f + 2]].At - c[tri[f]].At), way); float l = n.magnitude; if (l < 1e-18f) return; n /= l; var k = new Quadric(n, -Vector3.Dot(n, p), way.sqrMagnitude * 1.5f); q[a].Add(k); q[b].Add(k);
        }
        private static void Tips(Corner[] c, int[] tri, int t, int n, Quadric[] q)
        {
            var sum = Scratch.Of<Vector3>(0, n, true); var all = Scratch.Of<float>(3, n, true); for (int f = 0; f < t; f += 3) { Vector3 a = c[tri[f]].At, o = Vector3.Cross(c[tri[f + 1]].At - a, c[tri[f + 2]].At - a) * 0.5f; float l = o.magnitude; for (int k = 0; k < 3; k++) { int v = tri[f + k]; sum[v] += o; all[v] += l; } }
            for (int i = 0; i < n; i++) { if (all[i] <= 0) continue; float sharp = 1 - sum[i].magnitude / all[i]; if (sharp < 0.35f) continue; double w = sharp * all[i] * 2; var p = c[i].At; q[i].Add(new Quadric { A = w, E = w, H = w, D = -p.x * w, G = -p.y * w, I = -p.z * w, J = (double)p.sqrMagnitude * w }); }
        }

        /// <summary>How deep an edge between two corners lies under the bow that their normals tell of (squared): an eighth of its length times the angle between them.</summary>
        private static float Deep(Corner[] c, int a, int b) => (c[a].At - c[b].At).sqrMagnitude * (1 - Vector3.Dot(c[a].Normal, c[b].Normal)) / 32;
        private static bool Fits(Corner[] c, int[] head, int[] link, int[] tri, bool[] gone, int a, int b, Quadric[] q, double limit, bool rough, float sag)
        {
            var to = c[b].At; double cost = q[a].Off(to); if (cost > limit) return false; if (c[a].Slot != c[b].Slot || Vector3.Dot(c[a].Normal, c[b].Normal) < (rough ? 0.1f : 0.55f)) return false; int bend = c[a].Edge - c[b].Edge; if (!rough && (bend > 70 || bend < -70) && cost > limit * 0.1) return false;
            int shared = 0; for (int e = head[a]; e >= 0; e = link[e]) { int g = e / 3; if (gone[g]) continue; int o = g * 3, x = tri[o], y = tri[o + 1], z = tri[o + 2]; if (x == b || y == b || z == b) { shared++; continue; } Vector3 p = c[x].At, r = c[y].At, s = c[z].At, n0 = Vector3.Cross(r - p, s - p); if (sag > 0) { int u = x == a ? y : x, w = z == a ? y : z; if (Deep(c, b, u) > sag || Deep(c, b, w) > sag) return false; } if (x == a) p = to; else if (y == a) r = to; else s = to; var n1 = Vector3.Cross(r - p, s - p); if (Vector3.Dot(n0, n1) < 0.35f * n0.magnitude * n1.magnitude || n1.sqrMagnitude < 1e-16f) return false; } return shared == 2 || rough && shared == 1;
        }
    }
}
