using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>engine3d/Object3D: flat faces round an object's spot, x east, y south, z up, in tiles. Drawn in this order; those turned away are left out.</summary>
    public sealed class WorldShape
    {
        public sealed class Face
        {
            public Vector3[] V; public Vector2[] Uv; public Cell Texture; public bool Solid, Repeat; public float Shade = 1;
            /// <summary>The way it looks, in whole tiles: a connected wall's face toward an unseen square is black.</summary>
            public int LookX, LookY;
            /// <summary>The tops of corners and crossings are not convex: they are filled from the middle of the tile.</summary>
            public bool Star; public Vector2 MiddleUv;
        }
        public readonly List<Face> Faces = new List<Face>();
        private static readonly Vector3 light = new Vector3(1, 3, 2).normalized;

        /// <summary>
        /// uv is only read from the first, second and last corner, the rest follow from where they lie, as TextureMatrix works.
        /// The corners are turned by degrees round the object's spot. look: the face's own direction before turning, for connected walls.
        /// </summary>
        public Face Add(float degrees, Vector2 uv0, Vector2 uv1, Vector2 uvLast, Vector3? look, params Vector3[] corners)
        {
            var f = new Face { V = corners, Uv = new Vector2[corners.Length], Repeat = true }; int last = corners.Length - 1;
            Vector3 e = corners[1] - corners[0], g = corners[last] - corners[0]; float ee = Vector3.Dot(e, e), gg = Vector3.Dot(g, g), eg = Vector3.Dot(e, g), det = ee * gg - eg * eg;
            for (int i = 0; i < corners.Length; i++)
            {
                Vector3 p = corners[i] - corners[0]; float pe = Vector3.Dot(p, e), pg = Vector3.Dot(p, g);
                float s = det == 0 ? 0 : (pe * gg - pg * eg) / det, t = det == 0 ? 0 : (pg * ee - pe * eg) / det;
                f.Uv[i] = uv0 + (uv1 - uv0) * s + (uvLast - uv0) * t;
            }
            if (corners.Length > 4)
            {
                Vector3 p = new Vector3(0, 0, corners[0].z) - corners[0]; float pe = Vector3.Dot(p, e), pg = Vector3.Dot(p, g);
                f.MiddleUv = uv0 + (uv1 - uv0) * ((pe * gg - pg * eg) / det) + (uvLast - uv0) * ((pg * ee - pe * eg) / det);
            }
            float c = Whole(Mathf.Cos(degrees * Mathf.Deg2Rad)), n = Whole(Mathf.Sin(degrees * Mathf.Deg2Rad));
            Vector3 Turn(Vector3 v) => new Vector3(v.x * c - v.y * n, v.x * n + v.y * c, v.z);
            for (int i = 0; i < corners.Length; i++) corners[i] = Turn(corners[i]);
            Vector3 normal = Vector3.Cross(corners[1] - corners[0], corners[last] - corners[0]).normalized;
            f.Shade = 0.75f + 0.25f * Mathf.Max(0, Vector3.Dot(normal, light)); // Lighting3D
            if (look.HasValue) normal = Turn(look.Value);
            f.LookX = normal.x > 0.4f ? 1 : normal.x < -0.4f ? -1 : 0; f.LookY = normal.y > 0.4f ? 1 : normal.y < -0.4f ? -1 : 0;
            Faces.Add(f); return f;
        }

        // a quarter turn is exact, and corners lie on a grid of 1/256 unit: things side by side then share their edge to the last bit, with no gap between them
        private static float Whole(float v) => Mathf.Abs(v - Mathf.Round(v)) < 1e-5f ? Mathf.Round(v) : v;
        private static Vector2 Snap(Vector2 p) => new Vector2(Mathf.Round(p.x * 256) / 256, Mathf.Round(p.y * 256) / 256);

        // as WorldBatch.Face: every corner a little outward, so that faces side by side lap over each other
        private void Lap(int n, float by)
        {
            Vector2 middle = Vector2.zero; for (int i = 0; i < n; i++) middle += points[i];
            middle /= n; for (int i = 0; i < n; i++) { Vector2 d = points[i] - middle; float m = d.magnitude; if (m > by) points[i] += d * (1.41f * by / m); }
        }

        private readonly Vector2[] points = new Vector2[16];
        /// <summary>own: the object's picture, for the faces without one. black tells which faces are drawn black instead.</summary>
        public void Draw(WorldBatch batch, WorldCamera cam, SpriteBaker baker, double x, double y, Cell own, int solidRgb, Func<Face, bool> black)
        {
            foreach (var f in Faces)
            {
                int n = f.V.Length;
                for (int i = 0; i < n; i++) points[i] = Snap(cam.Project(x + f.V[i].x, y + f.V[i].y, f.V[i].z));
                Vector2 a = points[1] - points[0], b = points[n - 1] - points[0]; if (a.x * b.y - a.y * b.x < 0) continue;
                Lap(n, batch.Lap); bool dark = black != null && black(f); var p = dark || f.Solid ? null : baker.Raw(f.Texture.Valid ? f.Texture : own);
                byte shade = (byte)(f.Shade * 255);
                Color32 tint = dark ? new Color32(0, 0, 0, 255) : p != null ? new Color32(shade, shade, shade, 255) : Shaded(solidRgb, f.Shade);
                byte mode = p == null ? WorldBatch.Solid : f.Repeat ? WorldBatch.Repeat : WorldBatch.Clamp; var size = p != null ? new Vector2(p.W, p.H) : Vector2.zero;
                if (f.Star)
                {
                    Vector2 middle = cam.Project(x, y, f.V[0].z), uv = f.MiddleUv * size;
                    for (int i = 0; i < n; i += 2)
                    {
                        int k = (i + 1) % n, l = (i + 2) % n;
                        batch.Quad(p, middle, points[i], points[k], points[l], uv, f.Uv[i] * size, f.Uv[k] * size, f.Uv[l] * size, tint, WorldBatch.None, mode);
                    }
                    continue;
                }
                for (int i = 1; i + 1 < n; i += 2)
                {
                    int k = Math.Min(i + 2, n - 1);
                    batch.Quad(p, points[0], points[i], points[i + 1], points[k], f.Uv[0] * size, f.Uv[i] * size, f.Uv[i + 1] * size, f.Uv[k] * size, tint, WorldBatch.None, mode);
                }
            }
        }
        private static Color32 Shaded(int rgb, float s) => new Color32((byte)((rgb >> 16 & 255) * s), (byte)((rgb >> 8 & 255) * s), (byte)((rgb & 255) * s), 255);

        // ---- models

        /// <summary>A .obj model turned by degrees, its faces from the ground up (ModelFace3D.compare).</summary>
        public static WorldShape Model(ModelDef m, float degrees)
        {
            var faces = new List<ModelDef.Face>(m.Faces); var order = new int[faces.Count]; for (int i = 0; i < order.Length; i++) order[i] = i;
            Array.Sort(order, (a, b) => { Range(faces[a], out float a0, out float a1); Range(faces[b], out float b0, out float b1); int c = a0.CompareTo(b0); if (c == 0) c = a1.CompareTo(b1); return c != 0 ? c : a - b; });
            var shape = new WorldShape();
            foreach (int i in order)
            {
                var f = faces[i]; int n = f.Count; if (n < 3) continue;
                var v = new Vector3[n]; for (int k = 0; k < n; k++) v[k] = new Vector3(f.Corners[k * 3], f.Corners[k * 3 + 1], f.Corners[k * 3 + 2]);
                Vector2 Uv(int k) => new Vector2(f.Uv[k * 2], f.Uv[k * 2 + 1]);
                shape.Add(degrees, Uv(0), Uv(1), Uv(n - 1), null, v).Solid = f.Solid;
            }
            return shape;
        }
        private static void Range(ModelDef.Face f, out float min, out float max) { min = float.MaxValue; max = 0; for (int i = 2; i < f.Corners.Length; i += 3) { min = Math.Min(min, f.Corners[i]); max = Math.Max(max, f.Corners[i]); } }

        // ---- connected things: the server says which neighbours join (ConnectedObject.connectType_, a byte per side: 1 joined, 2 not)

        public const int Dot = 0, ShortLine = 1, L = 2, Line = 3, T = 4, Cross = 5;
        private static readonly int[] patterns = { 0x02020202, 0x01020202, 0x01010202, 0x01020102, 0x01010201, 0x01010101 };

        /// <summary>The shape for a connect type and its quarter turns, or false for a type that is none.</summary>
        public static bool Pick(int connectType, out int shape, out int turns)
        {
            uint t = (uint)connectType & 0x0F0F0F0F;
            for (shape = 0; shape < patterns.Length; shape++)
            {
                uint p = (uint)patterns[shape];
                for (turns = 0; turns < 4; turns++) { if (p == t) return true; p = p >> 8 | p << 24; }
            }
            turns = 0; return false;
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static Vector2 U(float x, float y) => new Vector2(x, y);
        private static readonly Vector3 N0 = V(-1, -1, 0), N2 = V(1, -1, 0), N3 = V(1, 0, 0), N4 = V(1, 1, 0), N6 = V(-1, 1, 0), N7 = V(-1, 0, 0);

        /// <summary>objects/ConnectedWall: fences and hedges that lean in from b (half their width at the foot) to t (at the top), h high.</summary>
        public static WorldShape ConnectedWall(int shape, int turns, float b, float t, float h, Cell top, bool wallRepeat, bool topRepeat)
        {
            var s = new WorldShape(); float turn = turns * 90;
            void Quad(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, bool left, bool right)
            {
                float n = left ? -(b - t) / (1 - (b - t) - (right ? b - t : 0)) : 0;
                s.Add(turn, U(0, 0), U(1, 0), U(n, 1), null, v0, v1, v2, v3).Repeat = wallRepeat;
            }
            void Bit(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, Vector3 look, bool indent)
            {
                if (indent) s.Add(turn, U(-0.5f + t, 0), U(0, 0), U(-0.5f + b, 1), look, v0, v1, v2, v3).Repeat = wallRepeat;
                else s.Add(turn, U(1, 0), U(1.5f - t, 0), U(1, 1), look, v0, v1, v2, v3).Repeat = wallRepeat;
            }
            void Top(Vector2 a, Vector2 c, Vector2 d, params Vector3[] v) { var f = s.Add(turn, a, c, d, null, v); f.Texture = top; f.Repeat = topRepeat; f.Star = v.Length > 4; }
            const float e = 0.5f;
            switch (shape)
            {
                case Dot:
                    Quad(V(t, -t, h), V(-t, -t, h), V(-b, -b, 0), V(b, -b, 0), true, true); Quad(V(t, t, h), V(t, -t, h), V(b, -b, 0), V(b, b, 0), true, true);
                    Quad(V(-t, -t, h), V(-t, t, h), V(-b, b, 0), V(-b, -b, 0), true, true); Quad(V(-t, t, h), V(t, t, h), V(b, b, 0), V(-b, b, 0), true, true);
                    Top(U(0.25f, 0.25f), U(0.75f, 0.25f), U(0.25f, 0.75f), V(-t, -t, h), V(t, -t, h), V(t, t, h), V(-t, t, h)); break;
                case ShortLine:
                    Quad(V(t, t, h), V(t, -e, h), V(b, -e, 0), V(b, b, 0), true, false); Quad(V(-t, -e, h), V(-t, t, h), V(-b, b, 0), V(-b, -e, 0), false, true);
                    Quad(V(-t, t, h), V(t, t, h), V(b, b, 0), V(-b, b, 0), true, true);
                    Top(U(0.25f, 0), U(0.75f, 0), U(0.25f, 0.75f), V(-t, -e, h), V(t, -e, h), V(t, t, h), V(-t, t, h)); break;
                case L:
                    Bit(V(t, -t, h), V(t, -e, h), V(b, -e, 0), V(b, -b, 0), N2, true); Bit(V(e, -t, h), V(t, -t, h), V(b, -b, 0), V(e, -b, 0), N2, false);
                    Quad(V(-t, t, h), V(e, t, h), V(e, b, 0), V(-b, b, 0), true, false); Quad(V(-t, -e, h), V(-t, t, h), V(-b, b, 0), V(-b, -e, 0), false, true);
                    Top(U(0.25f, 0), U(0.75f, 0), U(0.25f, 0.75f), V(-t, -e, h), V(t, -e, h), V(t, -t, h), V(e, -t, h), V(e, t, h), V(-t, t, h)); break;
                case Line:
                    Quad(V(t, e, h), V(t, -e, h), V(b, -e, 0), V(b, e, 0), false, false); Quad(V(-t, -e, h), V(-t, e, h), V(-b, e, 0), V(-b, -e, 0), false, false);
                    Top(U(0.25f, 0), U(0.75f, 0), U(0.25f, 1), V(-t, -e, h), V(t, -e, h), V(t, e, h), V(-t, e, h)); break;
                case T:
                    Bit(V(t, -t, h), V(t, -e, h), V(b, -e, 0), V(b, -b, 0), N2, true); Bit(V(e, -t, h), V(t, -t, h), V(b, -b, 0), V(e, -b, 0), N2, false);
                    Quad(V(-e, t, h), V(e, t, h), V(e, b, 0), V(-e, b, 0), false, false);
                    Bit(V(-t, -t, h), V(-e, -t, h), V(-e, -b, 0), V(-b, -b, 0), N0, true); Bit(V(-t, -e, h), V(-t, -t, h), V(-b, -b, 0), V(-b, -e, 0), N0, false);
                    Top(U(0.25f, 0), U(0.75f, 0), U(0.25f, 0.25f), V(-t, -e, h), V(t, -e, h), V(t, -t, h), V(e, -t, h), V(e, t, h), V(-e, t, h), V(-e, -t, h), V(-t, -t, h)); break;
                default:
                    Bit(V(t, -t, h), V(t, -e, h), V(b, -e, 0), V(b, -b, 0), N2, true); Bit(V(e, -t, h), V(t, -t, h), V(b, -b, 0), V(e, -b, 0), N2, false);
                    Bit(V(t, t, h), V(e, t, h), V(e, b, 0), V(b, b, 0), N4, true); Bit(V(t, e, h), V(t, t, h), V(b, b, 0), V(b, e, 0), N4, false);
                    Bit(V(-t, t, h), V(-t, e, h), V(-b, e, 0), V(-b, b, 0), N6, true); Bit(V(-e, t, h), V(-t, t, h), V(-b, b, 0), V(-e, b, 0), N6, false);
                    Bit(V(-t, -t, h), V(-e, -t, h), V(-e, -b, 0), V(-b, -b, 0), N0, true); Bit(V(-t, -e, h), V(-t, -t, h), V(-b, -b, 0), V(-b, -e, 0), N0, false);
                    Top(U(0.25f, 0), U(0.75f, 0), U(0.25f, 0.25f), V(-t, -e, h), V(t, -e, h), V(t, -t, h), V(e, -t, h), V(e, t, h), V(t, t, h), V(t, e, h), V(-t, e, h), V(-t, t, h), V(-e, t, h), V(-e, -t, h), V(-t, -t, h)); break;
            }
            return s;
        }

        /// <summary>objects/CaveWall: rough rock. Its corners at the sides of the tile depend only on that side, so neighbours join up.</summary>
        public static WorldShape CaveWall(int tileX, int tileY, int shape, int turns, System.Random random)
        {
            var s = new WorldShape(); float R() => (float)random.NextDouble(); float Q() => R() * 0.25f; float O() => 0.25f + R() * 0.25f;
            Vector3 E(int side, int id)
            {
                int x = tileX, y = tileY; switch ((side + turns) % 4) { case 1: x++; break; case 2: y++; break; }
                bool foot = id == 0 || id == 3; int r = foot ? 15 + (x * 1259 ^ y * 2957) % 35 : 3 + (x * 2179 ^ y * 1237) % 35; float v = (id < 2 ? -r : r) / 100f, z = foot ? 0 : 1;
                return side == 0 ? V(v, -0.5f, z) : side == 1 ? V(0.5f, v, z) : side == 2 ? V(v, 0.5f, z) : V(-0.5f, v, z);
            }
            void F(Vector3? look, params Vector3[] c)
            {
                float turn = turns * 90;
                if (c.Length == 3) s.Add(turn, U(0, 0), U(0, 1), U(1, 1), look, c);
                else if (c.Length == 4)
                {
                    Vector2 u0 = U(0, 0), u1 = U(1, 0), u2 = U(1, 1), u3 = U(0, 1); // two triangles, cut along either diagonal
                    if (R() < 0.5f) { s.Add(turn, u0, u1, u3, look, c[0], c[1], c[3]); s.Add(turn, u1, u2, u3, look, c[1], c[2], c[3]); }
                    else { s.Add(turn, u0, u2, u3, look, c[0], c[2], c[3]); s.Add(turn, u0, u1, u2, look, c[0], c[1], c[2]); }
                }
                else if (c.Length == 5) s.Add(turn, U(0.2f, 0), U(0.8f, 0), U(0, 0.8f), look, c).Star = true;
                else s.Add(turn, U(0, 0), U(0.2f, 0), U(0, 0.2f), look, c).Star = true;
            }
            switch (shape)
            {
                case Dot:
                {
                    Vector3 a = V(-O(), -O(), 0), b = V(O(), -O(), 0), c = V(O(), O(), 0), d = V(-O(), O(), 0), t = V(-0.25f + R() * 0.5f, -0.25f + R() * 0.5f, 1);
                    F(null, t, a, b); F(null, t, b, c); F(null, t, c, d); F(null, t, d, a); break;
                }
                case ShortLine:
                {
                    Vector3 v0 = E(0, 0), v1 = E(0, 3), v2 = V(O(), O(), 0), v3 = V(-O(), O(), 0), v4 = E(0, 1), v5 = E(0, 2), v6 = V(Q(), Q(), 0.5f), v7 = V(-Q(), Q(), 0.5f);
                    F(null, v4, v7, v3, v0); F(null, v7, v6, v2, v3); F(null, v6, v5, v1, v2); F(null, v4, v5, v6, v7); break;
                }
                case L:
                {
                    Vector3 v0 = E(0, 0), v1 = E(0, 3), v2 = E(1, 0), v3 = E(1, 3), v4 = V(-Q(), Q(), 0), v5 = E(0, 1), v6 = E(0, 2), v7 = E(1, 1), v8 = E(1, 2), v9 = V(Q(), -Q(), 1);
                    F(null, v5, v9, v4, v0); F(null, v9, v8, v3, v4); F(N2, v7, v6, v1, v2); F(null, v5, v6, v7, v8, v9); break;
                }
                case Line: F(N7, E(0, 1), E(2, 1), E(2, 0), E(0, 0)); F(N3, E(2, 2), E(0, 2), E(0, 3), E(2, 3)); F(null, E(0, 1), E(0, 2), E(2, 2), E(2, 1)); break;
                case T:
                    F(N2, E(1, 1), E(0, 2), E(0, 3), E(1, 0)); F(null, E(3, 2), E(1, 2), E(1, 3), E(3, 3)); F(N0, E(0, 1), E(3, 1), E(3, 0), E(0, 0));
                    F(null, E(0, 1), E(0, 2), E(1, 1), E(1, 2), E(3, 2), E(3, 1)); break;
                default:
                    F(N2, E(1, 1), E(0, 2), E(0, 3), E(1, 0)); F(N4, E(2, 2), E(1, 2), E(1, 3), E(2, 3)); F(N6, E(3, 2), E(2, 1), E(2, 0), E(3, 3)); F(N0, E(0, 1), E(3, 1), E(3, 0), E(0, 0));
                    F(null, E(0, 1), E(0, 2), E(1, 1), E(1, 2), E(2, 2), E(2, 1), E(3, 2), E(3, 1)); break;
            }
            return s;
        }

        /// <summary>objects/Stalagmite: a three-sided spike.</summary>
        public static WorldShape Stalagmite(System.Random random)
        {
            const float b = Mathf.PI / 6, c = Mathf.PI / 3; float R() => (float)random.NextDouble();
            Vector3 P(float a) => V(Mathf.Cos(a) * 0.3f, Mathf.Sin(a) * 0.3f, 0);
            Vector3 v0 = P(b + c * R()), v1 = P(2 * c + b + c * R()), v2 = P(4 * c + b + c * R()), tip = V(0, 0, 0.6f + 0.6f * R());
            Vector2 a0 = U(0, 1), a1 = U(0.5f, 1), a2 = U(1, 1), at = U(0.5f, 0); var s = new WorldShape();
            s.Add(0, a0, a1, at, null, v0, v1, tip); s.Add(0, a1, a2, at, null, v1, v2, tip); s.Add(0, a2, a0, at, null, v2, v0, tip);
            return s;
        }
    }
}
