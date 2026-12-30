using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>
    /// The sleeves of our own arms. The cloth is really hung on an arm once, on another thread: a net of threads that keeps its length is laid round forearm and upper arm, too long and
    /// too wide as sleeves are, gathered at the cuff, and falls into folds while the elbow bends in four steps. Those four are kept, and the shader goes from one to the next as our elbow
    /// bends. Cuffs, bracers and plates are laid out by hand. Every corner knows its place along the arm (from the wrist, in tiles) and how far from the arm's middle line it lies there.
    /// </summary>
    public static class SleeveForge
    {
        public enum Wear { Robe, Leather, Plate }
        public const int States = 4; public static readonly float[] Bends = { 20, 55, 90, 125 }; public const float Corner = 0.050f, Before = 0.03f, Whole = 0.46f; public const int Rows = 24; // the middle line as the shader gets it: Rows places from -Before on, Whole long

        /// <summary>Along: place along the arm, angle round it, thread coordinate round it. Off: how far out, to the back of the hand's side, and toward the hand, then ridge (1) or hollow (-1).</summary>
        [StructLayout(LayoutKind.Sequential)] public struct Point { public Vector3 Along; public Color32 Kind; public Vector4 Off0, Off1, Off2, Off3; public uint N0, N1, N2, N3; }
        private static readonly VertexAttributeDescriptor[] layout = { new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord5, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord6, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord7, VertexAttributeFormat.SNorm8, 4) };
        private static readonly Mesh[] meshes = new Mesh[3]; private static readonly Task<(Point[], int[])>[] tasks = new Task<(Point[], int[])>[3]; public static string Clock = "";

        /// <summary>Null for the first second, while the cloth falls.</summary>
        public static Mesh Of(Wear w)
        {
            int i = (int)w; if (meshes[i] != null) return meshes[i]; if (tasks[i] == null) { string file = Path.Combine(Application.streamingAssetsPath, "Hands", w + ".sleeve"); tasks[i] = Task.Run(() => Load(file) ?? Make(w)); return null; } if (!tasks[i].IsCompleted) return null; if (tasks[i].IsFaulted) { Debug.LogException(tasks[i].Exception); tasks[i] = Task.FromResult((new Point[0], new int[0])); }
            var (p, t) = tasks[i].Result; return meshes[i] = HandForge.ToMesh(p, t, layout);
        }

        public static (Point[], int[]) Make(Wear w) => new Maker(w).Make();

        // ---- kept in StreamingAssets, so that nobody has to wait ten seconds for his shirt: tools/bake-sleeves

        private const int Version = 3; // one more whenever a sleeve changes
        public static void Save(string file, Point[] points, int[] index)
        {
            using (var z = new DeflateStream(File.Create(file), System.IO.Compression.CompressionLevel.Optimal)) using (var w = new BinaryWriter(z))
            {
                w.Write(Version); w.Write(points.Length); w.Write(index.Length); void Short(float f, float most) => w.Write((short)Mathf.RoundToInt(Mathf.Clamp(f / most, -1, 1) * 32767)); void All(Action<Point> one) { foreach (var p in points) one(p); } // number by number, which packs better
                All(p => Short(p.Along.x, 0.5f)); All(p => Short(p.Along.y, 7)); All(p => Short(p.Along.z, 0.5f)); All(p => { w.Write(p.Kind.r); w.Write(p.Kind.g); w.Write(p.Kind.b); w.Write(p.Kind.a); }); for (int k = 0; k < States; k++) { Vector4 O(Point p) => k == 0 ? p.Off0 : k == 1 ? p.Off1 : k == 2 ? p.Off2 : p.Off3; All(p => Short(O(p).x, 0.2f)); All(p => Short(O(p).y, 0.2f)); All(p => Short(O(p).z, 0.2f)); All(p => w.Write((sbyte)Mathf.RoundToInt(O(p).w * 127))); All(p => w.Write(k == 0 ? p.N0 : k == 1 ? p.N1 : k == 2 ? p.N2 : p.N3)); } int last = 0; foreach (int i in index) { w.Write(i - last); last = i; }
            }
        }
        private static (Point[], int[])? Load(string file)
        {
            try
            {
                if (!File.Exists(file)) return null; byte[] raw; using (var z = new DeflateStream(File.OpenRead(file), CompressionMode.Decompress)) using (var m = new MemoryStream()) { z.CopyTo(m); raw = m.ToArray(); } using (var r = new BinaryReader(new MemoryStream(raw)))
                {
                    if (r.ReadInt32() != Version) return null; var p = new Point[r.ReadInt32()]; var index = new int[r.ReadInt32()]; float Short(float most) => r.ReadInt16() / 32767f * most; int n = p.Length; for (int i = 0; i < n; i++) p[i].Along.x = Short(0.5f); for (int i = 0; i < n; i++) p[i].Along.y = Short(7); for (int i = 0; i < n; i++) p[i].Along.z = Short(0.5f); for (int i = 0; i < n; i++) p[i].Kind = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte());
                    var o = new Vector4[n]; for (int k = 0; k < States; k++) { for (int c = 0; c < 3; c++) for (int i = 0; i < n; i++) o[i][c] = Short(0.2f); for (int i = 0; i < n; i++) o[i].w = r.ReadSByte() / 127f; for (int i = 0; i < n; i++) { uint q = r.ReadUInt32(); switch (k) { case 0: p[i].Off0 = o[i]; p[i].N0 = q; break; case 1: p[i].Off1 = o[i]; p[i].N1 = q; break; case 2: p[i].Off2 = o[i]; p[i].N2 = q; break; default: p[i].Off3 = o[i]; p[i].N3 = q; break; } } } int last = 0; for (int i = 0; i < index.Length; i++) index[i] = last += r.ReadInt32(); return (p, index);
                }
            }
            catch (Exception) { return null; }
        }

        /// <summary>The arm's middle line at a place along it: the point, and which way is out at the elbow's side. side: across the plane the elbow bends in.</summary>
        public static void Spine(float s, Vector3 wrist, Vector3 elbow, Vector3 shoulder, Vector3 side, out Vector3 p, out Vector3 way, out Vector3 outward)
        {
            float l = (elbow - wrist).magnitude; Vector3 a = (elbow - wrist) / l, b = (shoulder - elbow).normalized; if (s < l - Corner) { p = wrist + a * s; way = -a; } else if (s > l + Corner) { p = elbow + b * (s - l); way = -b; } else { float t = (s - l + Corner) / (2 * Corner); Vector3 c = elbow - a * Corner, d = elbow + b * Corner; p = Vector3.Lerp(Vector3.Lerp(c, elbow, t), Vector3.Lerp(elbow, d, t), t); way = -Vector3.Lerp(a, b, t).normalized; }
            outward = Vector3.Cross(side, way);
        }
        /// <summary>How much of the wrist's turning reaches a place along the arm.</summary>
        public static float Turning(float s) { float t = Mathf.Clamp01((HandRig.ForeArm * 0.98f - s) / (HandRig.ForeArm * 0.90f)); return t * t * (3 - 2 * t); }

        private sealed class Maker
        {
            private readonly Wear wear; private readonly List<Point> points = new List<Point>(); private readonly List<int> index = new List<int>(); public Maker(Wear w) { wear = w; }
            private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

            public (Point[], int[]) Make()
            {
                var clock = System.Diagnostics.Stopwatch.StartNew(); switch (wear) { case Wear.Robe: Cloth(0.044f, 0.42f, 1.62f, 0.0345f, 0.0275f, 0.0420f, 0.0465f, 0.0500f, 13); Cuff(); break; case Wear.Leather: Cloth(0.150f, 0.42f, 1.60f, 0.0400f, 0.0365f, 0.0430f, 0.0465f, 0.0525f, 11); Bracer(); break; default: Cloth(0.190f, 0.42f, 1.50f, 0.0400f, 0.0375f, 0.0430f, 0.0465f, 0.0525f, 11); Steel(); break; } Clock += $" {wear} {clock.ElapsedMilliseconds} ms"; return (points.ToArray(), index.ToArray());
            }

            /// <summary>The arm in the sleeve: half its width at a place along it, out and to the side.</summary>
            private static void Flesh(float s, out float wide, out float high) { float t = Mathf.Clamp01(s / 0.20f), k = t * t * (3 - 2 * t); wide = Mathf.Lerp(0.0278f, 0.0350f, k); high = Mathf.Lerp(0.0195f, 0.0330f, k); }

            // ---- cloth: positions that keep their distances (Verlet, Gauss-Seidel)

            private const int Nu = 80, Nv = 100;
            private void Cloth(float from, float to, float slack, float ringWide, float ringHigh, float r0, float r1, float r2, int pleats)
            {
                int n = Nu * Nv; var p = new Vector3[n]; var old = new Vector3[n]; var held = new bool[n]; float step = (to - from) / (Nv - 1); float Along(int j) => from + j * step; float Loose(float t) => t < 0.45f ? Mathf.Lerp(r0, r1, Mathf.Sqrt(t / 0.45f)) : Mathf.Lerp(r1, r2, (t - 0.45f) / 0.55f);
                var rest = new float[Nv]; for (int j = 0; j < Nv; j++) rest[j] = 2 * Loose(j / (Nv - 1f)) * Mathf.Sin(Mathf.PI / Nu); var down = new float[Nv]; for (int j = 0; j < Nv; j++) { float x = Along(j), c = (x - from) / 0.035f, e = (x - HandRig.ForeArm) / 0.055f; down[j] = step * (1.05f + (slack - 1) * (0.75f * Mathf.Exp(-c * c) + 0.95f * Mathf.Exp(-e * e) + 0.13f + 0.10f * Mathf.Sin(x * 41 + 1))); } var states = new Vector3[States][]; var random = new System.Random(11 + (int)wear); float Any() => (float)random.NextDouble() * 2 - 1;
                Vector3 wrist = default, elbow = default, shoulder = default, side = Vector3.right; void Bend(float degrees) { float a = degrees * Mathf.Deg2Rad; elbow = Vector3.zero; wrist = V(0, 0, HandRig.ForeArm); shoulder = V(0, Mathf.Sin(a), -Mathf.Cos(a)) * HandRig.UpperArm; } // the elbow's outer side is -y
                var mid = new Vector3[Nv]; var way = new Vector3[Nv]; var outer = new Vector3[Nv]; void Lines() { for (int j = 0; j < Nv; j++) Spine(Along(j), wrist, elbow, shoulder, side, out mid[j], out way[j], out outer[j]); }
                Vector3 Ring(int i, int j) { float t = j / (Nv - 1f), a = i * 2 * Mathf.PI / Nu + 1.25f * (t - 0.3f), w = j == 0 ? ringWide : Loose(t), h = j == 0 ? ringHigh : Loose(t); return mid[j] + outer[j] * (Mathf.Cos(a) * w) + side * (Mathf.Sin(a) * h); }
                // where folds will begin: slanted ridges that change from place to place, pleats at the cuff
                float[] ph = new float[12]; for (int i = 0; i < ph.Length; i++) ph[i] = (float)random.NextDouble() * 6.28f; float Start(float a, float s) { float x = s * 1.0f, near = Mathf.Exp(-(s - from) / 0.030f); return 0.0062f * Mathf.Pow(Mathf.Abs(Mathf.Sin(x * 34 + a + 1.2f * Mathf.Sin(a + ph[0]) + 0.6f * Mathf.Sin(2 * a + ph[1] + x * 23))), 3) + 0.0048f * Mathf.Pow(Mathf.Abs(Mathf.Sin(x * 21 - a * 1.5f + 1.4f * Mathf.Sin(a + ph[2]) + ph[4])), 4) + near * 0.0034f * Mathf.Sin(a * pleats + 0.8f * Mathf.Sin(a * 3 + ph[5])); }
                Bend(Bends[0]); Lines(); for (int j = 0; j < Nv; j++) for (int i = 0; i < Nu; i++) { int k = j * Nu + i; float a = i * 2 * Mathf.PI / Nu; Vector3 q = Ring(i, j); held[k] = j == 0 || j >= Nv - 2; if (!held[k]) q += (q - mid[j]).normalized * Start(a, Along(j)) + V(Any(), Any(), Any()) * 0.0004f; p[k] = old[k] = q; }
                void Pull(int a, int b, float length, float stiff) { Vector3 d = p[b] - p[a]; float l = Mathf.Sqrt(d.x * d.x + d.y * d.y + d.z * d.z); if (l < 1e-7f) return; float k = stiff * (l - length) / l; bool ha = held[a], hb = held[b]; if (ha && hb) return; if (ha) p[b] -= d * k; else if (hb) p[a] += d * k; else { p[a] += d * (k * 0.5f); p[b] -= d * (k * 0.5f); } }
                float last = Bends[0]; for (int state = 0; state < States; state++)
                {
                    int steps = state == 0 ? 110 : 90; float goal = Bends[state]; for (int q = 0; q < steps; q++)
                    {
                        float bend = Mathf.Lerp(last, goal, Mathf.Min(1, q / (steps * 0.55f))); Bend(bend); Lines(); for (int j = 0; j < Nv; j++) for (int i = 0; i < Nu; i++) { int k = j * Nu + i; if (held[k]) { p[k] = old[k] = Ring(i, j); continue; } Vector3 v = (p[k] - old[k]) * 0.90f; old[k] = p[k]; float m = v.magnitude; if (m > 0.008f) v *= 0.008f / m; p[k] += v + V(0, -0.00042f, 0); }
                        for (int pass = 0; pass < 14; pass++)
                        {
                            for (int j = 0; j < Nv; j++) for (int i = 0; i < Nu; i++)
                                {
                                    int k = j * Nu + i, r = j * Nu + (i + 1) % Nu; if (j > 0) Pull(k, r, rest[j], 0.95f); if (j + 1 < Nv) { Pull(k, k + Nu, down[j], 0.95f); float slant = Mathf.Sqrt(rest[j] * rest[j] + down[j] * down[j]); Pull(k, r + Nu, slant, 0.25f); Pull(r, k + Nu, slant, 0.25f); }
                                    // stiffness: a fold is never sharper than cloth is thick
                                    if ((pass & 1) == 0) { if (j > 0) { Pull(k, j * Nu + (i + 2) % Nu, rest[j] * 1.98f, 0.24f); Pull(k, j * Nu + (i + 4) % Nu, rest[j] * 3.85f, 0.14f); } if (j + 2 < Nv) Pull(k, k + 2 * Nu, down[j] * 1.98f, 0.26f); if (j + 4 < Nv) Pull(k, k + 4 * Nu, down[j] * 3.85f, 0.20f); if (j + 7 < Nv) Pull(k, k + 7 * Nu, down[j] * 6.6f, 0.10f); }
                                }
                            // every ring stays near its own place on the arm, so that cloth swells into folds instead of sliding over itself; and off the arm inside
                            for (int j = 1; j < Nv - 2; j++) for (int i = 0; i < Nu; i++)
                                {
                                    int k = j * Nu + i; Vector3 x = p[k], d = x - mid[j]; float along = Vector3.Dot(d, way[j]); const float free = 0.0018f; if (along > free) x -= way[j] * (along - free); else if (along < -free) x -= way[j] * (along + free);
                                    Vector3 fore = wrist - elbow; float t = Vector3.Dot(x - elbow, fore) / fore.sqrMagnitude; Vector3 c, o; float w, h, beyond = 0; if (t > 0) { Flesh((1 - t) * HandRig.ForeArm, out w, out h); c = elbow + fore * Mathf.Min(t, 1.05f); o = V(0, -1, 0); } else { Vector3 up = shoulder - elbow; float u = Vector3.Dot(x - elbow, up) / up.sqrMagnitude; if (u < 0) beyond = u * HandRig.UpperArm; u = Mathf.Clamp01(u); c = elbow + up * u; w = h = 0.037f; o = Vector3.Cross(side, -up.normalized); }
                                    d = x - c; float da = Vector3.Dot(d, o), a = da / (w + 0.0035f), b = d.x / (h + 0.0035f), l = Mathf.Sqrt(a * a + b * b + beyond * beyond / (w * w)); if (l < 1 && l > 1e-3f) { x += (o * da + side * d.x) * Mathf.Min(1 / l - 1, 0.12f); old[k] = Vector3.Lerp(old[k], x, 0.6f); } p[k] = x;
                                }
                        }
                        if (float.IsNaN(p[Nu * 5].x)) throw new Exception("the cloth tore at " + bend);
                    }
                    last = goal; states[state] = (Vector3[])p.Clone();
                }
                // finer, along smooth curves through the threads' crossings; then into the arm's own measure
                const int cut = 2; int mu = Nu * cut, mv = (Nv - 1) * cut + 1, first = points.Count; var fine = new Vector3[States][]; Vector3 Through(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) => 0.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * (t * t) + (3 * b - a - 3 * c + d) * (t * t * t));
                for (int s = 0; s < States; s++)
                {
                    var q = states[s]; var wide = new Vector3[mu * Nv]; for (int j = 0; j < Nv; j++) for (int i = 0; i < mu; i++) { int b = i / cut; wide[j * mu + i] = Through(q[j * Nu + (b + Nu - 1) % Nu], q[j * Nu + b], q[j * Nu + (b + 1) % Nu], q[j * Nu + (b + 2) % Nu], (i % cut) / (float)cut); }
                    var o = fine[s] = new Vector3[mu * mv]; for (int j = 0; j < mv; j++) { int b = Math.Min(Nv - 2, j / cut); float t = (j - b * cut) / (float)cut; for (int i = 0; i < mu; i++) o[j * mu + i] = Through(wide[Math.Max(0, b - 1) * mu + i], wide[b * mu + i], wide[(b + 1) * mu + i], wide[Math.Min(Nv - 1, b + 2) * mu + i], t); }
                }
                for (int j = 0; j < mv; j++) for (int i = 0; i <= mu; i++)
                    {
                        float s = from + (to - from) * j / (mv - 1), a = i * 2 * Mathf.PI / mu; var x = new Point { Along = V(s, a, a * 0.055f), Kind = new Color32(HandForge.Cloth, 128, (byte)(Turning(s) * 255), 0) }; float t = j / (mv - 1f); x.Along.z = a * Loose(t);
                        for (int k = 0; k < States; k++)
                        {
                            Bend(Bends[k]); var o = fine[k]; Vector3 P(int di, int dj) => o[Mathf.Clamp(j + dj, 0, mv - 1) * mu + ((i + di) % mu + mu) % mu]; Vector3 at = P(0, 0), up = HandRig.Unit(Vector3.Cross(P(0, 1) - P(0, -1), P(1, 0) - P(-1, 0)), Vector3.up); Spine(s, wrist, elbow, shoulder, side, out var c, out var along, out var outward); Vector3 around = (P(3, 0) + P(-3, 0) + P(0, 3) + P(0, -3) + P(2, 2) + P(-2, 2) + P(2, -2) + P(-2, -2)) / 8 - at; float ridge = Mathf.Clamp(-Vector3.Dot(around, up) / 0.0032f, -1, 1);
                            Vector3 d = at - c; Set(ref x, k, new Vector4(Vector3.Dot(d, outward), Vector3.Dot(d, side), Vector3.Dot(d, along), ridge), V(Vector3.Dot(up, outward), Vector3.Dot(up, side), Vector3.Dot(up, along)));
                        } points.Add(x);
                    }
                Weave(first, mu, mv - 1);
            }
            private void Weave(int first, int nu, int nv) { for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = first + j * (nu + 1) + i, b = a + 1, c = b + nu + 1, d = a + nu + 1; index.Add(a); index.Add(b); index.Add(c); index.Add(a); index.Add(c); index.Add(d); } }
            private static uint Pack(Vector3 n) { uint B(float f) => (uint)(byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(f, -1, 1) * 127); return B(n.x) | B(n.y) << 8 | B(n.z) << 16; }
            private static void Set(ref Point x, int k, Vector4 off, Vector3 n) { switch (k) { case 0: x.Off0 = off; x.N0 = Pack(n); break; case 1: x.Off1 = off; x.N1 = Pack(n); break; case 2: x.Off2 = off; x.N2 = Pack(n); break; default: x.Off3 = off; x.N3 = Pack(n); break; } }

            // ---- what is stiff: a band round the arm by its cross-section, or any sheet laid on it

            /// <summary>at: for u round the arm (0 to 1) and v, the place along it and how far beyond the flesh.</summary>
            private void Sheet(int nu, int nv, Func<float, float, (float s, float lift)> at, byte kind, Func<float, float, byte> rub = null, float a0 = 0, float a1 = 2 * Mathf.PI, float turning = -1, Func<float, float, byte> kindOf = null)
            {
                int first = points.Count; Vector4 Off(float u, float v, out float s, out float a) { a = Mathf.Lerp(a0, a1, u); var (x, lift) = at(u, v); s = x; Flesh(s, out float w, out float h); return new Vector4(Mathf.Cos(a) * (w + lift), Mathf.Sin(a) * (h + lift), 0, 0); }
                for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
                    {
                        float u = i / (float)nu, v = j / (float)nv; const float e = 0.01f; var o = Off(u, v, out float s, out float a); Vector3 W(float uu, float vv) { var q = Off(uu, vv, out float ss, out _); return V(q.x, q.y, -ss); } var n = HandRig.Unit(Vector3.Cross(W(u, Mathf.Min(1, v + e)) - W(u, Mathf.Max(0, v - e)), W(Mathf.Min(1, u + e), v) - W(Mathf.Max(0, u - e), v)), Vector3.up);
                        byte r = rub == null ? (byte)128 : rub(u, v); o.w = (r - 128) / 127f; var x = new Point { Along = V(s, a, a * 0.034f), Kind = new Color32(kindOf == null ? kind : kindOf(u, v), r, (byte)((turning < 0 ? Turning(Mathf.Max(0, s)) : turning) * 255), 1) }; for (int k = 0; k < States; k++) Set(ref x, k, o, n); points.Add(x);
                    } Weave(first, nu, nv);
            }
            private static float Bump(float x, float at, float wide) { float d = (x - at) / wide; return Mathf.Exp(-d * d); }
            private static float Lip(float v, float[] at, float[] value) { for (int i = 0; i + 1 < at.Length; i++) if (v <= at[i + 1]) return Mathf.Lerp(value[i], value[i + 1], (v - at[i]) / (at[i + 1] - at[i])); return value[value.Length - 1]; }

            private void Cuff()
            {
                // lining from deep inside to the mouth, over the lip, and the band back up the arm to where the sleeve is gathered into it
                Sheet(64, 10, (u, v) => (Mathf.Lerp(0.060f, -0.0050f, v), 0.0032f + 0.0006f * v), HandForge.Lining, (u, v) => (byte)(30 + 60 * v), turning: 1); Sheet(64, 8, (u, v) => (-0.0050f - 0.0016f * Mathf.Sin(v * 3.14f), 0.0038f + 0.0030f * v), HandForge.Trim, (u, v) => 200, turning: 1);
                Sheet(96, 40, (u, v) => (Mathf.Lerp(-0.0050f, 0.0475f, v), 0.0068f + 0.0011f * Mathf.Sin(v * 3.14f) + 0.0013f * Bump(v, 0.10f, 0.045f) + 0.0013f * Bump(v, 0.80f, 0.045f) - 0.0040f * Mathf.Max(0, v - 0.90f) * 10 + 0.0005f * Mathf.Sin(u * 6.2832f * 3 + 1)), HandForge.Trim, (u, v) => (byte)(128 + 90 * (Bump(v, 0.10f, 0.05f) + Bump(v, 0.80f, 0.05f)) - 60 * (Bump(v, 0.19f, 0.03f) + Bump(v, 0.71f, 0.03f)) - 70 * Mathf.Clamp01((v - 0.9f) * 10)), turning: 1);
            }
            private void Strap(float s, float wide, float lift, float turning)
            {
                Sheet(72, 10, (u, v) => { float a = v * 3.1416f; return (s - Mathf.Cos(a) * wide / 2, lift + 0.0022f * Mathf.Pow(Mathf.Sin(a), 0.45f)); }, HandForge.Leather, (u, v) => (byte)(128 + 80 * (Bump(v, 0.12f, 0.08f) + Bump(v, 0.88f, 0.08f)) + 1), turning: turning);
                // its buckle: a frame, a tongue, the strap's end tucked in
                const float at = 1.05f; foreach (float m in new[] { -1f, 1 }) { Sheet(6, 8, (u, v) => { float b = v * 6.2832f; return (s + m * wide * 0.66f + Mathf.Cos(b) * 0.0015f, lift + 0.0040f + Mathf.Sin(b) * 0.0015f); }, HandForge.Gold, (u, v) => 190, at - 0.24f, at + 0.24f, turning); Sheet(8, 8, (u, v) => { float b = v * 3.1416f; return (Mathf.Lerp(s - wide * 0.70f, s + wide * 0.70f, v), lift + 0.0040f + 0.0016f * Mathf.Sin(u * 3.1416f)); }, HandForge.Gold, (u, v) => 190, at + m * 0.22f - 0.045f, at + m * 0.22f + 0.045f, turning); } Sheet(8, 6, (u, v) => (s + (v - 0.5f) * 0.0030f, lift + 0.0048f + 0.0008f * Mathf.Sin(u * 3.14f)), HandForge.Gold, (u, v) => 170, at - 0.26f, at + 0.20f, turning);
            }
            private void Bracer()
            {
                const float end = 0.158f; Sheet(56, 8, (u, v) => (Mathf.Lerp(0.050f, -0.0060f, v), 0.0032f), HandForge.Lining, (u, v) => (byte)(30 + 50 * v)); Sheet(56, 6, (u, v) => (-0.0060f - 0.0015f * Mathf.Sin(v * 3.14f), 0.0032f + 0.0030f * v), HandForge.Leather, (u, v) => 225);
                Sheet(96, 72, (u, v) => { float s = Mathf.Lerp(-0.0060f, end, v); float edge = Bump(v, 0.035f, 0.016f) + Bump(v, 0.965f, 0.016f), ring = Mathf.Abs(Mathf.DeltaAngle(u * 360, 270)); float plate = v > 0.09f && v < 0.91f && ring > 158 ? 0.0011f : 0; return (s, 0.0062f + 0.0014f * edge + 0.0009f * Mathf.Sin(v * 3.1f) + plate + 0.0004f * Mathf.Sin(u * 6.2832f * 2 + v * 9)); }, HandForge.Leather, (u, v) => (byte)Mathf.Clamp(128 + 95 * (Bump(v, 0.035f, 0.02f) + Bump(v, 0.965f, 0.02f)) - 60 * (Bump(v, 0.075f, 0.014f) + Bump(v, 0.925f, 0.014f)), 0, 255));
                Sheet(56, 6, (u, v) => (end + 0.0012f * Mathf.Sin(v * 3.14f), 0.0062f - 0.0035f * v), HandForge.Leather, (u, v) => 215); foreach (float s in new[] { 0.024f, 0.074f, 0.126f }) Strap(s, 0.0135f, 0.0068f, Turning(s));
            }
            private void Lame(float from, float to, float lift0, float lift1, float bulge, int nv, float turning, float ridge, byte kind = HandForge.Steel)
            {
                // a hoop of steel with a rolled edge at its far end and a keel along its outer side
                Sheet(84, nv, (u, v) => { float s = Mathf.Lerp(from, to, v), keel = ridge * Mathf.Exp(-Mathf.Pow(Mathf.DeltaAngle(u * 360, 90) / 11, 2)) * Mathf.Sin(v * 2.8f + 0.2f); return (s, Mathf.Lerp(lift0, lift1, v) + bulge * Mathf.Sin(v * 3.1416f) + keel + 0.0017f * Bump(v, 0.965f, 0.030f)); }, kind, (u, v) => (byte)Mathf.Clamp(128 + 110 * Bump(v, 0.965f, 0.035f) + 60 * Bump(v, 0, 0.03f) - 70 * Bump(v, 0.90f, 0.018f) + 70 * Mathf.Exp(-Mathf.Pow(Mathf.DeltaAngle(u * 360, 90) / 5, 2)), 0, 255), turning: turning);
                Sheet(84, 4, (u, v) => (to + 0.0010f * Mathf.Sin(v * 3.14f), lift1 + 0.0015f - 0.0036f * v), kind, (u, v) => 210, turning: turning);
            }
            private void Studs(float s, float lift, int n, float r, float turning) { for (int i = 0; i < n; i++) { float a = i * 6.2832f / n + 0.3f; Sheet(6, 5, (u, v) => { float b = (v - 0.5f) * 3.1416f, x = (u - 0.5f) * 2; return (s + Mathf.Sin(b) * r, lift + r * 0.75f * Mathf.Cos(b) * Mathf.Sqrt(Mathf.Max(0, 1 - x * x))); }, HandForge.Gold, (u, v) => 190, a - r / 0.036f, a + r / 0.036f, turning); } }
            private void Steel()
            {
                Sheet(56, 8, (u, v) => (Mathf.Lerp(0.050f, -0.0100f, v), 0.0034f), HandForge.Lining, (u, v) => (byte)(30 + 50 * v), turning: 1); Sheet(56, 4, (u, v) => (-0.0100f, 0.0034f + 0.0030f * v), HandForge.Steel, (u, v) => 230, turning: 1);
                Lame(-0.0100f, 0.030f, 0.0064f, 0.0074f, 0.0012f, 14, 1, 0.0010f); Lame(0.020f, 0.098f, 0.0085f, 0.0190f, 0.0004f, 26, 0.93f, 0.0030f); Studs(0.036f, 0.0116f, 9, 0.0030f, 0.93f); // the gauntlet's bell
                Lame(0.070f, 0.178f, 0.0058f, 0.0075f, 0.0010f, 26, 0.55f, 0.0024f); Lame(0.168f, 0.205f, 0.0088f, 0.0120f, 0.0010f, 10, 0.30f, 0.0024f); Studs(0.178f, 0.0100f, 11, 0.0024f, 0.30f); Strap(0.140f, 0.0120f, 0.0076f, 0.55f);
            }
        }
    }
}
