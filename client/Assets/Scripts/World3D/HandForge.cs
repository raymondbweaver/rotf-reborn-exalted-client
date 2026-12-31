using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Sculpts our own hands for first person: bones, pads, tendons and knuckles that melt into one skin, a surface laid over them (surface nets), nails, and by armour a
    /// leather glove without finger ends or a steel gauntlet over a glove. The skin hangs on the bones of HandRig, so that fingers can be bent. What the skin looks like up close is
    /// Hand3D.shader's work; it is told how far a place is from the joints. Works on other threads.
    /// </summary>
    public static class HandForge
    {
        public enum Wear { Bare, Glove, Gauntlet }
        /// <summary>What a place is made of, as Hand3D.cginc numbers it.</summary>
        public const byte Skin = 0, Leather = 1, Steel = 2, Gold = 3, Cloth = 4, Lining = 5, Trim = 6, Linen = 7, Nail = 8;

        /// <summary>Kind: material, redness, wear (128 plain, more an edge, less a hollow), how much it is a finger. Place: from the nearest joints along the finger, toward the back, to the side.</summary>
        [StructLayout(LayoutKind.Sequential)] public struct Point { public Vector3 At, Normal; public Color32 Kind; public Vector4 Place; public Color32 Bones, Weights; }
        private static readonly VertexAttributeDescriptor[] layout = { new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UInt8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4) };
        private static readonly Mesh[] meshes = new Mesh[3]; private static readonly Task<(Point[], int[])>[] tasks = new Task<(Point[], int[])>[3];

        /// <summary>Null for the first moments, while it is made.</summary>
        public static Mesh Of(Wear w)
        {
            int i = (int)w; if (meshes[i] != null) return meshes[i]; if (tasks[i] == null) { Bind(); tasks[i] = Task.Run(() => { var clock = System.Diagnostics.Stopwatch.StartNew(); var o = new Maker(w).Make(); SleeveForge.Clock += $" hand {w} {clock.ElapsedMilliseconds} ms, {o.Item2.Length / 3} triangles"; return o; }); return null; } if (!tasks[i].IsCompleted) return null; if (tasks[i].IsFaulted) { Debug.LogException(tasks[i].Exception); tasks[i] = Task.FromResult((new Point[0], new int[0])); }
            var (p, t) = tasks[i].Result; return meshes[i] = ToMesh(p, t, layout);
        }
        public static Mesh ToMesh<T>(T[] points, int[] index, VertexAttributeDescriptor[] layout) where T : struct
        {
            var m = new Mesh { hideFlags = HideFlags.HideAndDontSave }; const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices; m.SetVertexBufferParams(points.Length, layout); m.SetVertexBufferData(points, 0, 0, points.Length, 0, quiet); m.SetIndexBufferParams(index.Length, IndexFormat.UInt32); m.SetIndexBufferData(index, 0, 0, index.Length, quiet); m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, index.Length), quiet); m.bounds = new Bounds(Vector3.zero, Vector3.one * 60); m.UploadMeshData(true); return m;
        }

        // ---- the pose it is modelled in: half bent, so that no joint has far to go

        private static HandShape bind; private static readonly Frame[] bound = new Frame[HandRig.Bones]; private static readonly Frame[] unbound = new Frame[HandRig.Bones];
        private static void Bind()
        {
            if (bind != null) return; bind = HandRig.Slack(); for (int i = 0; i < 4; i++) { bind.Bend[i * 3] = 30; bind.Bend[i * 3 + 1] = 42; bind.Bend[i * 3 + 2] = 22; bind.Spread[i] = new[] { -9f, -1.5f, 6, 15 }[i]; } bind.Thumb = new Vector3(-0.62f, -0.34f, 0.70f).normalized; bind.Thumb2 = 14; bind.Thumb3 = 18; HandRig.Pose(bind, bound); for (int i = 0; i < bound.Length; i++) unbound[i] = bound[i].Back;
        }
        /// <summary>What carries the modelled hand into a pose.</summary>
        public static Frame Skinned(int bone, in Frame posed) { Bind(); return posed * unbound[bone]; }

        private struct Clay { public Vector3 A, B; public float Ra, Rb, K; public int Group; }
        private sealed class Maker
        {
            private readonly Wear wear; private readonly List<Clay> clay = new List<Clay>(); private Clay[] c; private readonly List<Point> points = new List<Point>(); private readonly List<int> index = new List<int>(); private const float Cell = 0.00140f;
            private readonly Vector3[] turn1 = new Vector3[5], turn2 = new Vector3[5]; // at a finger's two outer joints: the plane between the bones
            public Maker(Wear w) { wear = w; }
            private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            private void Add(int group, Vector3 a, Vector3 b, float ra, float rb, float k) => clay.Add(new Clay { A = a, B = b, Ra = ra, Rb = rb, K = k, Group = group });
            private static int BoneOf(int finger, int j) => finger == 4 ? HandRig.Thumb + j : HandRig.Index + finger * 3 + j;

            public (Point[], int[]) Make()
            {
                for (int i = 0; i < 4; i++) Finger(i); Palm(); Thumb(); c = clay.ToArray();
                for (int i = 0; i < 5; i++) { turn1[i] = (bound[BoneOf(i, 0)].R * Vector3.forward + bound[BoneOf(i, 1)].R * Vector3.forward).normalized; turn2[i] = (bound[BoneOf(i, 1)].R * Vector3.forward + bound[BoneOf(i, 2)].R * Vector3.forward).normalized; }
                Net(); if (wear != Wear.Gauntlet) for (int i = 0; i < 5; i++) NailOf(i); else Plates(); return (points.ToArray(), index.ToArray());
            }

            private void Finger(int i)
            {
                int g = i + 1; float r = HandRig.Thick[i]; Frame a = bound[BoneOf(i, 0)], b = bound[BoneOf(i, 1)], d = bound[BoneOf(i, 2)]; float l0 = HandRig.Long[i, 0], l1 = HandRig.Long[i, 1], l2 = HandRig.Long[i, 2]; const float k = 0.0045f;
                Add(g, a * V(0, 0.0004f, 0), a * V(0, 0, l0), r * 1.05f, r * 0.90f, k); Add(g, a * V(0, -0.0024f, 0.012f), a * V(0, -0.0017f, l0 - 0.009f), r * 0.93f, r * 0.84f, k); // the bone's side and the pad under it
                Add(g, b * V(-0.0013f, 0.0003f, 0), b * V(0.0013f, 0.0003f, 0), r * 0.93f, r * 0.93f, k); Add(g, b.P, b * V(0, 0, l1), r * 0.88f, r * 0.77f, k); Add(g, b * V(0, -0.0018f, 0.006f), b * V(0, -0.0012f, l1 - 0.006f), r * 0.84f, r * 0.74f, k);
                Add(g, d * V(-0.0011f, 0.0002f, 0), d * V(0.0011f, 0.0002f, 0), r * 0.79f, r * 0.79f, k); Add(g, d.P, d * V(0, 0, l2), r * 0.76f, r * 0.60f, k); Add(g, d * V(0, -0.0013f, l2 * 0.40f), d * V(0, -0.0010f, l2 * 0.92f), r * 0.74f, r * 0.62f, k);
            }
            private void Thumb()
            {
                float[] r = HandRig.ThumbThick; Frame a = bound[HandRig.Thumb], b = bound[HandRig.Thumb + 1], d = bound[HandRig.Thumb + 2]; float l0 = HandRig.ThumbLong[0], l1 = HandRig.ThumbLong[1], l2 = HandRig.ThumbLong[2]; const float k = 0.0055f;
                Add(0, a * V(0, 0, -0.002f), a * V(0, 0.0004f, l0), 0.0125f, r[1] * 1.03f, 0.013f); Add(0, a * V(0.004f, -0.0075f, 0), a * V(0.003f, -0.0050f, 0.032f), 0.0148f, 0.0112f, 0.012f); // the ball of the thumb
                Add(5, a * V(0, 0.0002f, l0 - 0.006f), b.P, r[1] * 0.98f, r[1], k); Add(5, b * V(-0.0012f, 0.0006f, 0), b * V(0.0012f, 0.0006f, 0), r[1], r[1], k); Add(5, b.P, b * V(0, 0, l1), r[1] * 0.95f, r[2] * 0.95f, k); Add(5, b * V(0, -0.0018f, 0.006f), b * V(0, -0.0014f, l1 - 0.008f), r[1] * 0.90f, r[2] * 0.88f, k);
                Add(5, d * V(-0.0016f, 0.0002f, 0), d * V(0.0016f, 0.0002f, 0), r[2] * 0.95f, r[2] * 0.95f, k); Add(5, d.P, d * V(0, 0, l2), r[2] * 0.93f, r[3] * 0.90f, k); Add(5, d * V(0, -0.0016f, l2 * 0.35f), d * V(0, -0.0012f, l2 * 0.90f), r[2] * 0.93f, r[3] * 0.92f, k);
            }
            private void Palm()
            {
                float[] back = { 0.0124f, 0.0126f, 0.0120f, 0.0112f }, front = { 0.0106f, 0.0106f, 0.0102f, 0.0094f };
                for (int i = 0; i < 4; i++)
                {
                    Vector3 k = HandRig.Knuckle[i], from = V(k.x * 0.46f, -0.0012f, 0.008f); Add(0, from, k + V(0, -0.0012f, 0), back[i], front[i], 0.0100f); Add(0, V(k.x * 0.55f, -0.0080f, 0.022f), k + V(0, -0.0062f, -0.0100f), 0.0100f, 0.0088f, 0.0120f);
                    Add(0, k + V(0, 0.0036f, 0.0005f), k + V(0, 0.0036f, 0.0005f), 0.0082f - 0.0005f * i, 0.0082f - 0.0005f * i, 0.0050f); // knuckle
                    Add(0, V(k.x * 0.36f, 0.0106f, 0.014f), k + V(0, 0.0086f, -0.005f), 0.0014f, 0.0021f, 0.0042f); // tendon
                }
                Add(0, V(0.0205f, -0.0085f, 0.014f), V(0.0290f, -0.0088f, 0.062f), 0.0126f, 0.0104f, 0.0120f); Add(0, V(-0.024f, -0.0035f, 0.070f), V(-0.040f, -0.0110f, 0.050f), 0.0056f, 0.0068f, 0.0140f); // the little finger's ball; the web beside the thumb
                Add(0, V(-0.0090f, -0.0020f, 0.012f), V(0.0105f, -0.0020f, 0.012f), 0.0158f, 0.0155f, 0.0120f); foreach (float m in new[] { -1f, 1 }) Add(0, V(m * 0.0100f, -0.0010f, 0.006f), V(m * 0.0120f, -0.0010f, -0.095f), 0.0168f, 0.0200f, 0.0120f); Add(0, V(0.0190f, 0.0085f, -0.014f), V(0.0185f, 0.0075f, -0.020f), 0.0078f, 0.0070f, 0.0080f); // the wrist and its bump
                foreach (float m in new[] { -0.0035f, 0.0035f }) Add(0, V(m, -0.0165f, -0.004f), V(m * 0.9f, -0.0185f, -0.060f), 0.0016f, 0.0018f, 0.0045f); // two cords inside the wrist
            }

            private static float Cone(in Clay b, Vector3 p) { float dx = b.B.x - b.A.x, dy = b.B.y - b.A.y, dz = b.B.z - b.A.z, x = p.x - b.A.x, y = p.y - b.A.y, z = p.z - b.A.z, dd = dx * dx + dy * dy + dz * dz, h = dd > 1e-12f ? Mathf.Clamp01((x * dx + y * dy + z * dz) / dd) : 0; x -= dx * h; y -= dy * h; z -= dz * h; return (float)Sure.Sqrt(x * x + y * y + z * z) - b.Ra - (b.Rb - b.Ra) * h; }
            private static float Melt(float a, float b, float k) { float h = Mathf.Max(k - Mathf.Abs(a - b), 0) / k; return Mathf.Min(a, b) - h * h * k * 0.25f; }
            /// <summary>The bare hand. finger: the nearest one, 0 to 4, and by how much it is nearer than the palm.</summary>
            private float Bare(Vector3 p, out int finger, out float own, out float second)
            {
                float palm = 1; Span<float> f = stackalloc float[6]; for (int i = 1; i < 6; i++) f[i] = 1; for (int i = 0; i < c.Length; i++) { float d = Cone(c[i], p); if (c[i].Group == 0) palm = Melt(palm, d, c[i].K); else f[c[i].Group] = Melt(f[c[i].Group], d, c[i].K); }
                finger = 0; float best = 1; second = 1; for (int i = 1; i < 6; i++) if (f[i] < best) { second = best; best = f[i]; finger = i - 1; } else if (f[i] < second) second = f[i]; own = best - palm; second -= best; return Melt(best, palm, finger == 4 ? 0.0100f : 0.0085f);
            }
            private float Field(Vector3 p) => Field(p, out _, out _, out _, out _);
            private float Field(Vector3 p, out int finger, out float own, out float second, out bool glove)
            {
                float d = Bare(p, out finger, out own, out second); glove = false; if (wear == Wear.Bare) return d; float thick = wear == Wear.Glove ? 0.0013f : 0.0016f, end = 1;
                if (wear == Wear.Glove) { if (own < 0) { float s = Vector3.Dot(p - bound[BoneOf(finger, 1)].P, turn1[finger]) + (finger == 4 ? -0.004f : 0.011f); end = -s; thick += 0.0008f * Mathf.Exp(-(s + 0.0012f) * (s + 0.0012f) / 0.0000022f); } end = Mathf.Min(end, p.z + 0.046f); }
                float g = d - thick; if (end < 0.004f) g = Mathf.Max(g, -end); if (g < d) { glove = true; return g; } return d;
            }

            // ---- which bones a place hangs on, and where on the finger it is

            private static float Soft(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
            private Point At(Vector3 p, Vector3 n, int finger, float own, float second, byte kind)
            {
                int b0 = BoneOf(finger, 0); float r = finger == 4 ? HandRig.ThumbThick[1] : HandRig.Thick[finger]; var a = bound[b0]; var b = bound[b0 + 1]; var d = bound[b0 + 2]; float d1 = Vector3.Dot(p - b.P, turn1[finger]), d2 = Vector3.Dot(p - d.P, turn2[finger]);
                float is1 = Soft(0.5f + d1 / (r * 1.7f)), is2 = Soft(0.5f + d2 / (r * 1.5f)), root; if (finger == 4) { Vector3 q = p - a.P, way = a.R * Vector3.forward; float t = Vector3.Dot(q, way); float off = (q - way * t).magnitude; root = Soft((t + 0.006f) / 0.022f) * Soft((0.027f - off) / 0.013f); if (own < 0) root = Mathf.Max(root, Soft((0.004f - own) / 0.006f)); }
                else { var way = (a.R * Vector3.forward + Vector3.forward).normalized; root = Soft(0.5f + Vector3.Dot(p - a.P, way) / (r * 2.4f)) * Soft((0.0065f - own) / 0.0085f); } if (own > 0.002f) { is1 *= Soft((0.012f - own) / 0.010f); is2 = 0; }
                float w3 = is2 * root * is1, w2 = is1 * root - w3, w1 = root - w3 - w2, w0 = 1 - root, fore = Soft(0.5f - (p.z + 0.004f) / 0.030f); if (p.z < 0.03f) { w0 *= 1 - fore; } else fore = 0; if (w0 + w1 + w2 + w3 + fore < 0.5f) w0 = 1;
                float all = w0 + w1 + w2 + w3 + fore; if (fore > 0) { w2 = 0; w3 = 0; } var o = new Point { At = p, Normal = n };
                if (fore > 0) { o.Bones = new Color32(HandRig.Hand, HandRig.Fore, (byte)b0, (byte)b0); o.Weights = new Color32(0, (byte)(fore / all * 255), (byte)(w1 / all * 255), 0); }
                else { o.Bones = new Color32(HandRig.Hand, (byte)b0, (byte)(b0 + 1), (byte)(b0 + 2)); o.Weights = new Color32(0, (byte)(w1 / all * 255), (byte)(w2 / all * 255), (byte)(w3 / all * 255)); } o.Weights.r = (byte)(255 - o.Weights.g - o.Weights.b - o.Weights.a);
                // on the finger: from its axis toward the back and to the side
                var f = d1 < 0 ? a : d2 < 0 ? b : d; Vector3 l = Quaternion.Inverse(f.R) * (p - f.P); float len = Mathf.Max(1e-4f, Sure.Sqrtf(l.x * l.x + l.y * l.y)); o.Place = new Vector4(d1, d2, l.y / len, l.x / len);
                float isFinger = Soft((0.0015f - own) / 0.004f), red = 0; for (int i = 0; i < 4; i++) red = Mathf.Max(red, Soft(1.25f - (p - HandRig.Knuckle[i] - V(0, 0.010f, 0.001f)).magnitude / 0.011f) * 0.8f); if (isFinger > 0.3f) { red = Mathf.Max(red, Mathf.Max(Soft(1.1f - Mathf.Abs(d1) / 0.0080f), Soft(1.1f - Mathf.Abs(d2) / 0.0060f) * 0.7f) * (0.45f + 0.40f * l.y / len)); if (d2 > 0) red = Mathf.Max(red, Soft((d2 - 0.007f) / 0.010f) * 0.75f); }
                if (n.y < -0.3f && own > 0) red = Mathf.Max(red, 0.45f * Soft((p - V(-0.030f, -0.02f, 0.035f)).magnitude < 0.022f ? 1 : 0) + 0.40f * Soft(1.3f - Mathf.Abs(p.z - 0.080f) / 0.012f)); o.Kind = new Color32(kind, (byte)(Mathf.Clamp01(red) * 255), 128, (byte)(isFinger * 255)); return o;
            }

            private void Net()
            {
                Vector3 lo = Vector3.one, hi = -Vector3.one; foreach (var b in c) { float r = Mathf.Max(b.Ra, b.Rb) + 0.0045f; lo = Vector3.Min(lo, Vector3.Min(b.A, b.B) - Vector3.one * r); hi = Vector3.Max(hi, Vector3.Max(b.A, b.B) + Vector3.one * r); } lo.z = -0.086f; // open behind, inside the sleeve
                const float h = Cell; int nx = (int)((hi.x - lo.x) / h) + 2, ny = (int)((hi.y - lo.y) / h) + 2, nz = (int)((hi.z - lo.z) / h) + 2; var f = new float[nx * ny * nz]; const int B = 5; int I(int x, int y, int z) => (z * ny + y) * nx + x;
                Parallel.For(0, (nz + B - 1) / B, zb => { for (int by = 0; by < ny; by += B) for (int bx = 0; bx < nx; bx += B) { int bz = zb * B; float m = Field(lo + V(bx + 2, by + 2, bz + 2) * h); bool near = Math.Abs(m) < h * B * 1.6f; for (int z = bz; z < Math.Min(nz, bz + B); z++) for (int y = by; y < Math.Min(ny, by + B); y++) for (int x = bx; x < Math.Min(nx, bx + B); x++) f[I(x, y, z)] = near ? Field(lo + V(x, y, z) * h) : m; } });
                var at = new int[f.Length]; var spots = new List<Vector3>(); var corner = new float[8];
                for (int z = 0; z + 1 < nz; z++) for (int y = 0; y + 1 < ny; y++) for (int x = 0; x + 1 < nx; x++)
                        {
                            int i = I(x, y, z), mask = 0; at[i] = -1; for (int k = 0; k < 8; k++) { corner[k] = f[i + (k & 1) + (k >> 1 & 1) * nx + (k >> 2) * nx * ny]; if (corner[k] < 0) mask |= 1 << k; } if (mask == 0 || mask == 255) continue; float sx = 0, sy = 0, sz = 0; int n = 0;
                            for (int k = 0; k < 8; k++) for (int a = 0; a < 3; a++) { int o = k | 1 << a; if (o == k || (mask >> k & 1) == (mask >> o & 1)) continue; float t = corner[k] / (corner[k] - corner[o]); sx += (k & 1) + (a == 0 ? t : 0); sy += (k >> 1 & 1) + (a == 1 ? t : 0); sz += (k >> 2) + (a == 2 ? t : 0); n++; } at[i] = spots.Count; spots.Add(lo + V(x + sx / n, y + sy / n, z + sz / n) * h);
                        }
                void Quad(int p, int q, int r, int s, bool a) { if (p < 0 || q < 0 || r < 0 || s < 0) return; if (a) { index.Add(p); index.Add(q); index.Add(r); index.Add(p); index.Add(r); index.Add(s); } else { index.Add(p); index.Add(r); index.Add(q); index.Add(p); index.Add(s); index.Add(r); } }
                for (int z = 1; z + 1 < nz; z++) for (int y = 1; y + 1 < ny; y++) for (int x = 1; x + 1 < nx; x++)
                        {
                            bool a = f[I(x, y, z)] < 0; if (a != f[I(x + 1, y, z)] < 0) Quad(at[I(x, y - 1, z - 1)], at[I(x, y, z - 1)], at[I(x, y, z)], at[I(x, y - 1, z)], a); if (a != f[I(x, y + 1, z)] < 0) Quad(at[I(x - 1, y, z - 1)], at[I(x - 1, y, z)], at[I(x, y, z)], at[I(x, y, z - 1)], a); if (a != f[I(x, y, z + 1)] < 0) Quad(at[I(x - 1, y - 1, z)], at[I(x, y - 1, z)], at[I(x, y, z)], at[I(x - 1, y, z)], a);
                        }
                var made = new Point[spots.Count]; Parallel.For(0, made.Length, i =>
                {
                    Vector3 p = spots[i]; const float e = 0.0008f; float d = Field(p, out int finger, out float own, out float second, out bool glove); var g = V(Field(p + V(e, 0, 0)) - Field(p - V(e, 0, 0)), Field(p + V(0, e, 0)) - Field(p - V(0, e, 0)), Field(p + V(0, 0, e)) - Field(p - V(0, 0, e))); g = HandRig.Unit(g, Vector3.up); p -= g * Mathf.Clamp(d, -h, h);
                    float w = 0.0022f, bend = 0; foreach (var o in new[] { V(1, 0, 0), V(-1, 0, 0), V(0, 1, 0), V(0, -1, 0), V(0, 0, 1), V(0, 0, -1) }) bend += Field(p + o * w); byte kind = glove ? Leather : Skin; made[i] = At(p, g, finger, own, second, kind); made[i].Kind.b = (byte)Mathf.Clamp(128 + (bend / w - 0.45f) * 90, 0, 255);
                }); points.AddRange(made);
            }

            // ---- nails and plates: laid out as grids over a finger

            private void Grid(int nu, int nv, Func<float, float, Vector3> at, byte kind, int bone, Func<float, float, byte> wear2, bool turn = false)
            {
                int from = points.Count; const float e = 0.004f; for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
                    {
                        float u = i / (float)nu, v = j / (float)nv; Vector3 p = at(u, v), n = HandRig.Unit(Vector3.Cross(at(u, Mathf.Min(1, v + e)) - at(u, Mathf.Max(0, v - e)), at(Mathf.Min(1, u + e), v) - at(Mathf.Max(0, u - e), v)), Vector3.up); if (turn) n = -n; var f = bound[bone]; points.Add(new Point { At = f * p, Normal = f.R * n, Kind = new Color32(kind, 0, wear2(u, v), 255), Place = new Vector4(u, v, 0, 0), Bones = new Color32((byte)bone, 0, 0, 0), Weights = new Color32(255, 0, 0, 0) });
                    }
                for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = from + j * (nu + 1) + i, b = a + 1, c2 = b + nu + 1, d = a + nu + 1; index.Add(a); index.Add(b); index.Add(c2); index.Add(a); index.Add(c2); index.Add(d); }
            }
            private void NailOf(int finger)
            {
                bool big = finger == 4; float r = big ? HandRig.ThumbThick[3] * 1.06f : HandRig.Thick[finger] * 0.70f, l = big ? HandRig.ThumbLong[2] : HandRig.Long[finger, 2], half = r * (big ? 0.80f : 0.78f), from = l * (big ? 0.34f : 0.36f), len = big ? 0.0150f : 0.0112f * HandRig.Thick[finger] / 0.0091f; int bone = BoneOf(finger, 2);
                // a plate bent over the finger's end: rooted under the skin, its free edge a little beyond the tip
                var f = bound[bone]; float Height(float z) { float y = r * 0.6f; for (int i = 0; i < 40; i++) { if (Bare(f * V(0, y, Mathf.Min(z, l + r * 0.35f)), out _, out _, out _) > 0) break; y += 0.0003f; } return y; }
                var line = new float[13]; for (int j = 0; j <= 12; j++) line[j] = Height(from + len * j / 12f); // looked up once
                float Top(float z) { float t = Mathf.Clamp((z - from) / len * 12, 0, 11.999f); int k = (int)t; return Mathf.Lerp(line[k], line[k + 1], t - k); } Vector3 Plate(float u, float v, float lift) { float x = u * 2 - 1, w = half * (0.90f + 0.10f * Mathf.Sin(v * 2.6f)), z = from + len * (v - (v > 0.75f ? 0.45f * x * x * (v - 0.75f) : 0) + (v < 0.3f ? 0.30f * x * x * (0.3f - v) : 0)), a = x * 0.98f; float y = Top(z) + 0.0004f - (v < 0.12f ? 0.0010f * (0.12f - v) / 0.12f : 0); return V(Mathf.Sin(a) / 0.83f * w, y - (1 - Mathf.Cos(a)) * half * 1.02f + lift, z); }
                Grid(10, 12, (u, v) => Plate(u, v, 0), Nail, bone, (u, v) => 128, true); Grid(10, 1, (u, v) => Plate(u, 1, -0.0006f * v), Nail, bone, (u, v) => 150, true);
            }
            /// <summary>A bent plate over a bone's back: an outer face, and a rim down to the glove. from, to along the bone; r how far from its axis; round: half its angle in degrees.</summary>
            private void Shell(int bone, float from, float to, float r0, float r1, float round, float flare, byte kind, float lift = 0, float side = 0, float point = 0)
            {
                Vector3 On(float u, float v, float inside) { float a = ((u * 2 - 1) * round) * Mathf.Deg2Rad, tip = point * Mathf.Cos(a * 90 / round), z = Mathf.Lerp(from, to + tip, v), r = Mathf.Lerp(r0, r1, v) + flare * v * v * v + 0.0007f * Mathf.Sin(v * 3.14f) - inside; return V(Mathf.Sin(a) * r + side, Mathf.Cos(a) * r + lift, z); }
                byte Rub(float u, float v) { float e = Mathf.Min(Mathf.Min(u, 1 - u) * round / 90f, Mathf.Min(v, 1 - v)); return (byte)(128 + 100 * Mathf.Clamp01(1 - e * 14)); } const float thick = 0.0013f;
                Grid(12, 8, (u, v) => On(u, v, 0), kind, bone, Rub, true); Grid(12, 1, (u, v) => On(u, 1, thick * v), kind, bone, (u, v) => 235, true); Grid(12, 1, (u, v) => On(1 - u, 0, thick * v), kind, bone, (u, v) => 215, true); Grid(1, 8, (u, v) => On(0, v, thick * (1 - u)), kind, bone, (u, v) => 215, true); Grid(1, 8, (u, v) => On(1, v, thick * u), kind, bone, (u, v) => 215, true);
            }
            private void Rivet(int bone, Vector3 at, float r) => Grid(8, 3, (u, v) => { float a = -u * 6.2832f, b = v * 1.5f; return at + V(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Sin(b) * 0.7f, Mathf.Cos(a) * Mathf.Cos(b)) * r; }, Gold, bone, (u, v) => (byte)(150 + 70 * v), true);
            private void Plates()
            {
                for (int i = 0; i < 4; i++)
                {
                    float r = HandRig.Thick[i] * 1.06f + 0.0044f; int b = BoneOf(i, 0); Shell(b, 0.004f, HandRig.Long[i, 0] * 0.52f, r * 1.05f, r * 1.02f, 96, 0.0008f, Steel); Shell(b, HandRig.Long[i, 0] * 0.44f, HandRig.Long[i, 0] + 0.001f, r * 0.97f, r * 0.98f, 98, 0.0006f, Steel, 0, 0, 0.003f); Shell(b + 1, 0.001f, HandRig.Long[i, 1] * 0.98f, r * 0.94f, r * 0.86f, 98, 0.0006f, Steel, 0, 0, 0.002f); Shell(b + 2, 0.001f, HandRig.Long[i, 2] + 0.004f, r * 0.84f, r * 0.60f, 92, -0.0010f, Steel);
                    Rivet(b, V(0, r * 1.06f + 0.0006f, 0.010f), 0.0016f); Rivet(b + 1, V(0, r * 0.93f + 0.0006f, 0.007f), 0.0013f);
                }
                { float[] t = HandRig.ThumbThick; int b = HandRig.Thumb; Shell(b, 0.012f, 0.045f, 0.0178f, 0.0162f, 84, 0.0008f, Steel); Shell(b + 1, 0.000f, 0.030f, 0.0156f, 0.0146f, 98, 0.0006f, Steel, 0, 0, 0.002f); Shell(b + 2, 0.000f, 0.025f, 0.0145f, 0.0118f, 96, -0.0008f, Steel); Rivet(b + 1, V(0, 0.0162f, 0.008f), 0.0015f); }
                // the back of the hand: three lames that overlap toward the wrist, arched over all four bones, and a ridge over the knuckles
                Vector3 Back(float u, float v, float from, float to, float up) { float x = u * 2 - 1, z = Mathf.Lerp(from, to, v), wide = Mathf.Lerp(0.0320f, 0.0425f, Mathf.Clamp01(z / 0.09f)), slant = -0.010f * x * Mathf.Clamp01(z / 0.09f) + 0.002f; return V(x * wide + 0.003f, up + 0.0190f + 0.0012f * Mathf.Sin(v * 3.1f) - 0.0145f * Sure.Powf(Mathf.Abs(x), 2.6f) - 0.002f * x * x, z + slant * v); }
                float[] cut = { 0.004f, 0.036f, 0.062f, 0.088f }; for (int k = 0; k < 3; k++) { float from = cut[k] - 0.004f, to = cut[k + 1], up = 0.0018f * k * 0.4f; Grid(26, 8, (u, v) => Back(u, v, from, to, up + 0.0010f * v), Steel, HandRig.Hand, (u, v) => (byte)(128 + 100 * Mathf.Clamp01(1 - Mathf.Min(Mathf.Min(u, 1 - u) * 3, Mathf.Min(v, 1 - v)) * 12)), true); Grid(26, 1, (u, v) => Back(u, 1, from, to, up + 0.0010f) - V(0, 0.0016f * v, 0), Steel, HandRig.Hand, (u, v) => 235, true); foreach (float x in new[] { 0.10f, 0.90f }) { Vector3 q = Back(x, 0.5f, from, to, up + 0.0012f); Rivet(HandRig.Hand, q, 0.0019f); } }
                Grid(40, 8, (u, v) => { float x = u * 2 - 1, a = v * 3.1416f, bump = 0.0030f * Sure.Powf(Mathf.Abs(Mathf.Cos((x * 0.5f + 0.5f) * 3.1416f * 4 - 1.5708f)), 0.7f); Vector3 q = Back(u, 1, 0, 0.0905f, 0.0005f); return q + V(0, Mathf.Sin(a) * (0.0034f + bump), -Mathf.Cos(a) * -0.0075f); }, Steel, HandRig.Hand, (u, v) => (byte)(150 + 80 * Mathf.Sin(v * 3.14f)), true);
            }
        }
    }
}
