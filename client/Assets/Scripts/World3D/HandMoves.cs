using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// The motions of our own hands, all in the space of the eyes (x right, y up, z ahead, the cross at x 0 and y 0). A path says where the held thing's grip is at a moment, which way its shaft
    /// points and where its edge looks; HandRig hangs the arm on it. When one motion follows another, what was left of the way between them melts away, so nothing ever jumps.
    /// </summary>
    public sealed class HandMoves
    {
        // SlotType of the game's items
        public const int Sword = 1, Dagger = 2, Bow = 3, Tome = 4, Shield = 5, Wand = 8, Spell = 11, Seal = 12, Cloak = 13, Quiver = 15, Helm = 16, Staff = 17, Poison = 18, Skull = 19, Trap = 20, Orb = 21, Prism = 22, Scepter = 23, Katana = 24, Star = 25, Waki = 27, Lute = 28;

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        private static float Ease(float t, float from, float to) => Ease((t - from) / (to - from));
        private static float Pulse(float t, float at, float wide) { t = (t - at) / wide; return Mathf.Exp(-t * t); }
        private static Frame At(float x, float y, float z, Vector3 shaft, Vector3 edge) => new Frame(V(x, y, z), Quaternion.LookRotation(Vector3.ProjectOnPlane(edge, shaft), shaft));

        // ---- paths

        /// <summary>Places at moments, joined by a smooth curve.</summary>
        private sealed class Path
        {
            private readonly List<float> t = new List<float>(); private readonly List<Frame> f = new List<Frame>();
            public Path To(float at, float x, float y, float z, float sx, float sy, float sz, float ex, float ey, float ez) { var k = HandMoves.At(x, y, z, V(sx, sy, sz), V(ex, ey, ez)); if (f.Count > 0 && Quaternion.Dot(f[f.Count - 1].R, k.R) < 0) k.R = new Quaternion(-k.R.x, -k.R.y, -k.R.z, -k.R.w); t.Add(at); f.Add(k); return this; }
            public Frame this[float at]
            {
                get
                {
                    int n = t.Count; if (at <= t[0]) return f[0]; if (at >= t[n - 1]) return f[n - 1]; int i = 0; while (at > t[i + 1]) i++; float d = t[i + 1] - t[i], u = (at - t[i]) / d, u2 = u * u, u3 = u2 * u, h0 = 2 * u3 - 3 * u2 + 1, h1 = u3 - 2 * u2 + u, h2 = 3 * u2 - 2 * u3, h3 = u3 - u2;
                    Vector4 Q(int k) { var q = f[k].R; return new Vector4(q.x, q.y, q.z, q.w); } Vector3 Mp(int k) => k == 0 || k == n - 1 ? Vector3.zero : (f[k + 1].P - f[k - 1].P) / (t[k + 1] - t[k - 1]); Vector4 Mq(int k) => k == 0 || k == n - 1 ? Vector4.zero : (Q(k + 1) - Q(k - 1)) / (t[k + 1] - t[k - 1]);
                    var p = f[i].P * h0 + Mp(i) * (h1 * d) + f[i + 1].P * h2 + Mp(i + 1) * (h3 * d); var r = (Q(i) * h0 + Mq(i) * (h1 * d) + Q(i + 1) * h2 + Mq(i + 1) * (h3 * d)).normalized; return new Frame(p, new Quaternion(r.x, r.y, r.z, r.w));
                }
            }
        }
        private static Path New => new Path();

        // sword: over the right shoulder down to the left; back across; flat to the left; up from the left hip. Each ends where the next begins
        private static readonly Path[] swords =
        {
            New.To(0, 0.255f, -0.04f, 0.395f, 0.36f, 0.86f, -0.36f, -0.35f, 0.2f, 0.9f).To(0.05f, 0.235f, -0.035f, 0.42f, 0.34f, 0.92f, -0.1f, -0.5f, 0.1f, 0.85f).To(0.11f, 0.15f, -0.055f, 0.5f, 0.16f, 0.84f, 0.52f, -0.75f, -0.3f, 0.55f).To(0.17f, 0.03f, -0.09f, 0.54f, -0.28f, 0.58f, 0.77f, -0.75f, -0.6f, 0.2f).To(0.235f, -0.075f, -0.12f, 0.52f, -0.72f, 0.22f, 0.66f, -0.5f, -0.7f, -0.1f).To(0.32f, -0.135f, -0.135f, 0.48f, -0.93f, -0.02f, 0.36f, -0.2f, -0.6f, 0.7f).To(0.47f, -0.14f, -0.125f, 0.46f, -0.92f, 0.18f, 0.34f, 0, -0.2f, 0.95f).To(0.66f, -0.125f, -0.095f, 0.445f, -0.72f, 0.66f, 0.2f, 0.2f, 0, 0.97f).To(0.85f, -0.115f, -0.07f, 0.43f, -0.58f, 0.81f, -0.02f, 0.3f, 0, 0.95f).To(1, -0.125f, -0.055f, 0.415f, -0.62f, 0.75f, -0.22f, 0.3f, 0, 0.95f),
            New.To(0, -0.125f, -0.055f, 0.415f, -0.62f, 0.75f, -0.22f, 0.3f, 0, 0.95f).To(0.05f, -0.105f, -0.06f, 0.44f, -0.62f, 0.76f, 0.15f, 0.5f, 0, 0.85f).To(0.11f, -0.02f, -0.08f, 0.51f, -0.42f, 0.66f, 0.62f, 0.75f, 0.1f, 0.6f).To(0.17f, 0.085f, -0.095f, 0.545f, 0.05f, 0.56f, 0.83f, 0.95f, 0.1f, 0.1f).To(0.235f, 0.185f, -0.1f, 0.52f, 0.52f, 0.46f, 0.72f, 0.6f, 0, 0.7f).To(0.32f, 0.25f, -0.105f, 0.475f, 0.8f, 0.46f, 0.38f, 0.2f, 0.1f, 0.95f).To(0.47f, 0.262f, -0.11f, 0.45f, 0.78f, 0.58f, 0.22f, 0, 0.1f, 0.97f).To(0.66f, 0.262f, -0.095f, 0.435f, 0.6f, 0.79f, 0.08f, -0.2f, 0.1f, 0.95f).To(0.85f, 0.262f, -0.07f, 0.415f, 0.48f, 0.86f, -0.15f, -0.35f, 0.2f, 0.9f).To(1, 0.265f, -0.05f, 0.395f, 0.5f, 0.8f, -0.33f, -0.4f, 0.2f, 0.9f),
            New.To(0, 0.265f, -0.05f, 0.395f, 0.5f, 0.8f, -0.33f, -0.4f, 0.2f, 0.9f).To(0.05f, 0.245f, -0.05f, 0.425f, 0.5f, 0.85f, -0.05f, -0.5f, 0.1f, 0.85f).To(0.11f, 0.155f, -0.07f, 0.505f, 0.34f, 0.72f, 0.6f, -0.8f, 0, 0.55f).To(0.17f, 0.04f, -0.095f, 0.545f, -0.18f, 0.52f, 0.84f, -0.95f, -0.2f, 0.1f).To(0.235f, -0.07f, -0.11f, 0.52f, -0.68f, 0.34f, 0.65f, -0.6f, -0.3f, 0.5f).To(0.32f, -0.135f, -0.115f, 0.475f, -0.9f, 0.22f, 0.38f, -0.2f, -0.3f, 0.9f).To(0.47f, -0.14f, -0.115f, 0.455f, -0.88f, 0.36f, 0.3f, 0, -0.1f, 0.95f).To(0.66f, -0.125f, -0.12f, 0.445f, -0.8f, 0.52f, 0.3f, 0.2f, 0.1f, 0.95f).To(0.85f, -0.115f, -0.13f, 0.44f, -0.76f, 0.55f, 0.34f, 0.3f, 0.1f, 0.95f).To(1, -0.125f, -0.14f, 0.43f, -0.82f, 0.45f, 0.35f, 0.3f, 0.1f, 0.95f),
            New.To(0, -0.125f, -0.14f, 0.43f, -0.82f, 0.45f, 0.35f, 0.3f, 0.1f, 0.95f).To(0.05f, -0.105f, -0.14f, 0.45f, -0.8f, 0.42f, 0.43f, 0.5f, 0.2f, 0.85f).To(0.11f, -0.015f, -0.13f, 0.515f, -0.5f, 0.42f, 0.76f, 0.65f, 0.4f, 0.6f).To(0.17f, 0.09f, -0.095f, 0.545f, 0, 0.62f, 0.78f, 0.75f, 0.5f, 0.3f).To(0.235f, 0.18f, -0.05f, 0.51f, 0.36f, 0.82f, 0.44f, 0.4f, 0.1f, 0.85f).To(0.32f, 0.235f, -0.02f, 0.455f, 0.48f, 0.87f, 0.1f, 0, 0.1f, 0.97f).To(0.47f, 0.248f, -0.018f, 0.43f, 0.42f, 0.9f, -0.08f, -0.2f, 0.1f, 0.97f).To(0.66f, 0.25f, -0.035f, 0.425f, 0.3f, 0.95f, 0.02f, -0.3f, 0.1f, 0.95f).To(0.85f, 0.252f, -0.04f, 0.41f, 0.32f, 0.93f, -0.18f, -0.35f, 0.2f, 0.9f).To(1, 0.255f, -0.04f, 0.395f, 0.36f, 0.86f, -0.36f, -0.35f, 0.2f, 0.9f),
        };
        // dagger: a thrust, a cut to the left, a cut back
        private static readonly Path[] daggers =
        {
            New.To(0, 0.24f, -0.165f, 0.36f, -0.06f, 0.55f, 0.83f, 0.05f, -0.83f, 0.55f).To(0.08f, 0.248f, -0.17f, 0.335f, -0.04f, 0.55f, 0.83f, 0.05f, -0.83f, 0.55f).To(0.2f, 0.1f, -0.125f, 0.59f, -0.12f, 0.4f, 0.91f, 0.02f, -0.91f, 0.4f).To(0.3f, 0.088f, -0.12f, 0.61f, -0.14f, 0.38f, 0.91f, 0.02f, -0.91f, 0.38f).To(0.55f, 0.2f, -0.14f, 0.45f, 0.2f, 0.72f, 0.64f, -0.5f, -0.35f, 0.6f).To(1, 0.26f, -0.11f, 0.39f, 0.45f, 0.88f, 0.1f, -0.5f, 0.2f, 0.84f),
            New.To(0, 0.26f, -0.11f, 0.39f, 0.45f, 0.88f, 0.1f, -0.5f, 0.2f, 0.84f).To(0.08f, 0.268f, -0.1f, 0.375f, 0.52f, 0.85f, -0.05f, -0.5f, 0.2f, 0.84f).To(0.18f, 0.17f, -0.1f, 0.5f, 0.34f, 0.68f, 0.65f, -0.8f, -0.1f, 0.5f).To(0.25f, 0.045f, -0.13f, 0.55f, -0.35f, 0.5f, 0.79f, -0.9f, -0.25f, -0.1f).To(0.33f, -0.07f, -0.165f, 0.49f, -0.84f, 0.24f, 0.48f, -0.4f, -0.3f, -0.8f).To(0.46f, -0.1f, -0.18f, 0.44f, -0.92f, 0.3f, 0.22f, -0.05f, -0.3f, 0.9f).To(1, -0.07f, -0.15f, 0.41f, -0.72f, 0.68f, 0.1f, 0.25f, 0.2f, 0.95f),
            New.To(0, -0.07f, -0.15f, 0.41f, -0.72f, 0.68f, 0.1f, 0.25f, 0.2f, 0.95f).To(0.08f, -0.082f, -0.145f, 0.4f, -0.78f, 0.62f, -0.02f, 0.2f, 0.2f, 0.95f).To(0.18f, -0.01f, -0.13f, 0.51f, -0.46f, 0.56f, 0.69f, 0.72f, 0.1f, 0.6f).To(0.25f, 0.105f, -0.125f, 0.55f, 0.15f, 0.54f, 0.83f, 0.94f, 0.05f, -0.2f).To(0.33f, 0.205f, -0.13f, 0.5f, 0.62f, 0.52f, 0.58f, 0.5f, -0.05f, -0.8f).To(0.46f, 0.245f, -0.14f, 0.44f, 0.66f, 0.68f, 0.3f, 0.05f, 0.1f, 0.95f).To(1, 0.24f, -0.165f, 0.36f, -0.06f, 0.55f, 0.83f, 0.05f, -0.83f, 0.55f),
        };
        // both hands: down from over the head, across from the left, across from the right
        private static readonly Path[] katanas =
        {
            New.To(0, 0.09f, -0.04f, 0.38f, 0.14f, 0.9f, -0.4f, 0, 0.4f, 0.9f).To(0.1f, 0.092f, -0.02f, 0.36f, 0.14f, 0.82f, -0.55f, 0, 0.55f, 0.82f).To(0.19f, 0.075f, -0.06f, 0.46f, 0.1f, 0.96f, 0.24f, 0, -0.24f, 0.96f).To(0.26f, 0.055f, -0.14f, 0.495f, -0.02f, 0.66f, 0.75f, 0, -0.75f, 0.66f).To(0.33f, 0.035f, -0.205f, 0.47f, -0.2f, 0.2f, 0.96f, -0.1f, -0.96f, 0.2f).To(0.47f, 0.025f, -0.215f, 0.45f, -0.28f, 0.14f, 0.95f, -0.1f, -0.95f, 0.1f).To(0.75f, 0.01f, -0.18f, 0.415f, -0.48f, 0.66f, 0.55f, 0.2f, 0.1f, 0.95f).To(1, 0, -0.14f, 0.39f, -0.55f, 0.82f, 0.05f, 0.25f, 0.1f, 0.95f),
            New.To(0, 0, -0.14f, 0.39f, -0.55f, 0.82f, 0.05f, 0.25f, 0.1f, 0.95f).To(0.1f, -0.01f, -0.13f, 0.375f, -0.62f, 0.76f, -0.08f, 0.25f, 0.1f, 0.95f).To(0.19f, 0.03f, -0.125f, 0.46f, -0.46f, 0.62f, 0.62f, 0.72f, 0, 0.6f).To(0.26f, 0.09f, -0.14f, 0.495f, 0.1f, 0.5f, 0.86f, 0.95f, -0.1f, -0.1f).To(0.33f, 0.15f, -0.16f, 0.47f, 0.62f, 0.42f, 0.66f, 0.55f, -0.2f, -0.75f).To(0.47f, 0.175f, -0.17f, 0.435f, 0.74f, 0.48f, 0.47f, 0.2f, -0.2f, 0.9f).To(0.75f, 0.175f, -0.13f, 0.4f, 0.58f, 0.8f, 0.15f, -0.3f, 0.2f, 0.9f).To(1, 0.165f, -0.095f, 0.385f, 0.42f, 0.9f, -0.05f, -0.3f, 0.2f, 0.9f),
            New.To(0, 0.165f, -0.095f, 0.385f, 0.42f, 0.9f, -0.05f, -0.3f, 0.2f, 0.9f).To(0.1f, 0.172f, -0.085f, 0.37f, 0.5f, 0.84f, -0.2f, -0.3f, 0.3f, 0.88f).To(0.19f, 0.13f, -0.1f, 0.455f, 0.38f, 0.74f, 0.55f, -0.76f, -0.1f, 0.58f).To(0.26f, 0.06f, -0.135f, 0.495f, -0.2f, 0.52f, 0.83f, -0.9f, -0.3f, 0).To(0.33f, 0, -0.175f, 0.46f, -0.74f, 0.26f, 0.62f, -0.45f, -0.45f, -0.6f).To(0.47f, -0.01f, -0.19f, 0.43f, -0.86f, 0.24f, 0.45f, -0.1f, -0.4f, 0.8f).To(0.75f, 0.055f, -0.1f, 0.4f, -0.2f, 0.96f, 0.15f, 0, -0.1f, 0.99f).To(1, 0.09f, -0.04f, 0.38f, 0.14f, 0.9f, -0.4f, 0, 0.4f, 0.9f),
        };
        // a wand is flicked, a staff thrust toward what it aims at; both kick back when the magic leaves
        private static readonly Path[] wands =
        {
            New.To(0, 0.225f, -0.165f, 0.425f, 0.02f, 0.93f, 0.2f, 0, -0.2f, 0.93f).To(0.07f, 0.12f, -0.125f, 0.585f, -0.16f, 0.4f, 0.9f, 0, -0.9f, 0.4f).To(0.13f, 0.105f, -0.12f, 0.615f, -0.18f, 0.32f, 0.93f, 0, -0.93f, 0.32f).To(0.24f, 0.108f, -0.12f, 0.61f, -0.18f, 0.34f, 0.92f, 0, -0.92f, 0.34f).To(0.33f, 0.155f, -0.075f, 0.49f, -0.03f, 0.78f, 0.62f, 0, -0.62f, 0.78f).To(0.47f, 0.2f, -0.125f, 0.45f, 0.02f, 0.88f, 0.46f, 0, -0.46f, 0.88f).To(0.7f, 0.24f, -0.155f, 0.45f, 0.12f, 0.86f, 0.48f, 0, -0.48f, 0.86f).To(1, 0.265f, -0.15f, 0.43f, 0.34f, 0.9f, 0.2f, 0, -0.2f, 0.9f),
            New.To(0, 0.265f, -0.15f, 0.43f, 0.34f, 0.9f, 0.2f, 0, -0.2f, 0.9f).To(0.06f, 0.18f, -0.12f, 0.56f, 0.06f, 0.5f, 0.86f, 0, -0.86f, 0.5f).To(0.12f, 0.095f, -0.115f, 0.61f, -0.3f, 0.36f, 0.88f, 0, -0.88f, 0.36f).To(0.2f, 0.06f, -0.118f, 0.595f, -0.46f, 0.42f, 0.78f, 0, -0.78f, 0.42f).To(0.32f, 0.115f, -0.105f, 0.5f, -0.36f, 0.72f, 0.6f, 0, -0.6f, 0.72f).To(0.47f, 0.18f, -0.13f, 0.455f, -0.16f, 0.86f, 0.48f, 0, -0.48f, 0.86f).To(0.7f, 0.205f, -0.12f, 0.435f, -0.04f, 0.92f, 0.36f, 0, -0.36f, 0.92f).To(1, 0.205f, -0.09f, 0.4f, 0.02f, 0.97f, -0.12f, 0, 0.12f, 0.97f),
            New.To(0, 0.205f, -0.09f, 0.4f, 0.02f, 0.97f, -0.12f, 0, 0.12f, 0.97f).To(0.06f, 0.145f, -0.07f, 0.555f, -0.08f, 0.62f, 0.78f, 0, -0.78f, 0.62f).To(0.13f, 0.1f, -0.14f, 0.615f, -0.18f, 0.24f, 0.95f, 0, -0.95f, 0.24f).To(0.22f, 0.104f, -0.146f, 0.605f, -0.18f, 0.27f, 0.94f, 0, -0.94f, 0.27f).To(0.33f, 0.16f, -0.07f, 0.485f, -0.02f, 0.84f, 0.54f, 0, -0.54f, 0.84f).To(0.47f, 0.195f, -0.12f, 0.45f, -0.04f, 0.9f, 0.42f, 0, -0.42f, 0.9f).To(0.7f, 0.215f, -0.155f, 0.445f, -0.06f, 0.88f, 0.46f, 0, -0.46f, 0.88f).To(1, 0.225f, -0.165f, 0.425f, 0.02f, 0.93f, 0.2f, 0, -0.2f, 0.93f),
        };
        private static readonly Path[] staffs =
        {
            New.To(0, 0.246f, -0.225f, 0.45f, -0.1f, 0.94f, 0.32f, 0, -0.32f, 0.94f).To(0.07f, 0.15f, -0.185f, 0.58f, -0.26f, 0.56f, 0.78f, 0, -0.78f, 0.56f).To(0.13f, 0.128f, -0.178f, 0.625f, -0.29f, 0.47f, 0.83f, 0, -0.83f, 0.47f).To(0.24f, 0.132f, -0.178f, 0.618f, -0.29f, 0.49f, 0.82f, 0, -0.82f, 0.49f).To(0.34f, 0.195f, -0.14f, 0.48f, -0.08f, 0.9f, 0.42f, 0, -0.42f, 0.9f).To(0.47f, 0.225f, -0.18f, 0.455f, -0.05f, 0.96f, 0.26f, 0, -0.26f, 0.96f).To(0.7f, 0.255f, -0.206f, 0.475f, 0.02f, 0.93f, 0.36f, 0, -0.36f, 0.93f).To(1, 0.285f, -0.215f, 0.455f, 0.2f, 0.93f, 0.3f, 0, -0.3f, 0.93f),
            New.To(0, 0.285f, -0.215f, 0.455f, 0.2f, 0.93f, 0.3f, 0, -0.3f, 0.93f).To(0.06f, 0.205f, -0.165f, 0.56f, 0.02f, 0.6f, 0.8f, 0, -0.8f, 0.6f).To(0.12f, 0.125f, -0.165f, 0.615f, -0.34f, 0.48f, 0.81f, 0, -0.81f, 0.48f).To(0.2f, 0.085f, -0.17f, 0.6f, -0.52f, 0.5f, 0.69f, 0, -0.69f, 0.5f).To(0.32f, 0.13f, -0.165f, 0.51f, -0.42f, 0.78f, 0.46f, 0, -0.46f, 0.78f).To(0.47f, 0.195f, -0.19f, 0.47f, -0.2f, 0.93f, 0.3f, 0, -0.3f, 0.93f).To(0.7f, 0.232f, -0.18f, 0.46f, -0.08f, 0.95f, 0.28f, 0, -0.28f, 0.95f).To(1, 0.225f, -0.13f, 0.43f, -0.02f, 0.97f, 0.12f, 0, -0.12f, 0.97f),
            New.To(0, 0.225f, -0.13f, 0.43f, -0.02f, 0.97f, 0.12f, 0, -0.12f, 0.97f).To(0.06f, 0.165f, -0.1f, 0.56f, -0.16f, 0.68f, 0.71f, 0, -0.71f, 0.68f).To(0.13f, 0.12f, -0.185f, 0.62f, -0.26f, 0.36f, 0.9f, 0, -0.9f, 0.36f).To(0.22f, 0.122f, -0.198f, 0.61f, -0.26f, 0.38f, 0.89f, 0, -0.89f, 0.38f).To(0.33f, 0.185f, -0.11f, 0.485f, -0.06f, 0.93f, 0.34f, 0, -0.34f, 0.93f).To(0.47f, 0.215f, -0.165f, 0.45f, -0.04f, 0.97f, 0.24f, 0, -0.24f, 0.97f).To(0.7f, 0.238f, -0.205f, 0.47f, -0.12f, 0.93f, 0.34f, 0, -0.34f, 0.93f).To(1, 0.246f, -0.225f, 0.45f, -0.1f, 0.94f, 0.32f, 0, -0.32f, 0.94f),
        };
        // the left hand's own: thrown from above, thrown low, flicked from the breast, drawn from the hip, swung down
        private static readonly Path hurl = New.To(0, -0.2f, -0.09f, 0.42f, 0.1f, 0.6f, 0.79f, 0, 0.79f, -0.6f).To(0.2f, -0.195f, 0, 0.33f, 0.05f, 0.82f, 0.55f, 0, 0.55f, -0.8f).To(0.36f, -0.105f, 0.01f, 0.52f, 0.1f, 0.2f, 0.97f, 0, 0.97f, -0.2f).To(0.5f, -0.065f, -0.13f, 0.57f, 0.12f, -0.55f, 0.82f, 0, 0.82f, 0.55f).To(0.72f, -0.11f, -0.29f, 0.46f, 0.1f, -0.7f, 0.7f, 0, 0.7f, 0.7f).To(1, -0.24f, -0.56f, 0.34f, 0.1f, -0.6f, 0.8f, 0, 0.8f, 0.6f);
        private static readonly Path slide = New.To(0, -0.250f, -0.180f, 0.380f, -0.30f, 0.20f, 0.92f, 0.30f, -0.90f, 0.20f).To(0.20f, -0.290f, -0.230f, 0.280f, -0.55f, -0.10f, 0.80f, 0.30f, -0.92f, 0.15f).To(0.38f, -0.105f, -0.170f, 0.550f, 0.05f, 0.05f, 0.99f, 0.20f, -0.97f, 0.05f).To(0.50f, -0.040f, -0.120f, 0.580f, 0.30f, 0.30f, 0.90f, 0.20f, -0.92f, 0.30f).To(0.72f, -0.120f, -0.260f, 0.460f, 0.20f, 0.20f, 0.95f, 0.2f, -0.95f, 0.2f).To(1, -0.240f, -0.560f, 0.340f, 0, 0.3f, 0.95f, 0.2f, -0.9f, 0.3f);
        private static readonly Path flick = New.To(0, -0.03f, -0.17f, 0.4f, 0.7f, 0.3f, 0.64f, 0.1f, -0.9f, 0.4f).To(0.18f, 0.005f, -0.15f, 0.35f, 0.9f, 0.28f, 0.33f, 0.1f, -0.92f, 0.3f).To(0.31f, -0.09f, -0.115f, 0.53f, 0.15f, 0.2f, 0.97f, 0.1f, -0.97f, 0.2f).To(0.43f, -0.21f, -0.1f, 0.52f, -0.5f, 0.25f, 0.82f, 0.3f, -0.9f, 0.3f).To(0.64f, -0.25f, -0.19f, 0.44f, -0.45f, 0.2f, 0.87f, 0.3f, -0.9f, 0.2f).To(1, -0.26f, -0.56f, 0.34f, -0.2f, 0.3f, 0.93f, 0.2f, -0.9f, 0.3f);
        private static readonly Path draw = New.To(0, -0.160f, -0.270f, 0.360f, 0.52f, -0.62f, 0.58f, -0.20f, 0.60f, 0.80f).To(0.13f, -0.175f, -0.260f, 0.350f, 0.45f, -0.66f, 0.60f, -0.20f, 0.60f, 0.80f).To(0.28f, -0.080f, -0.150f, 0.520f, 0.72f, 0.06f, 0.70f, -0.30f, 0.90f, 0.30f).To(0.38f, -0.130f, -0.050f, 0.550f, -0.02f, 0.60f, 0.80f, -0.70f, 0.60f, -0.40f).To(0.50f, -0.250f, -0.010f, 0.450f, -0.66f, 0.74f, 0.12f, -0.40f, -0.30f, 0.80f).To(0.72f, -0.265f, -0.110f, 0.420f, -0.40f, 0.86f, 0.30f, -0.10f, -0.30f, 0.90f).To(1, -0.260f, -0.560f, 0.340f, -0.2f, 0.9f, 0.3f, 0, -0.3f, 0.9f);
        private static readonly Path smite = New.To(0, -0.2f, -0.17f, 0.42f, 0.05f, 0.97f, 0.2f, 0, -0.2f, 0.97f).To(0.24f, -0.195f, -0.04f, 0.38f, 0, 0.95f, -0.3f, 0, 0.3f, 0.95f).To(0.38f, -0.115f, -0.095f, 0.555f, 0.12f, 0.62f, 0.77f, 0, -0.77f, 0.62f).To(0.46f, -0.105f, -0.125f, 0.565f, 0.13f, 0.5f, 0.86f, 0, -0.86f, 0.5f).To(0.58f, -0.13f, -0.085f, 0.5f, 0.08f, 0.8f, 0.6f, 0, -0.6f, 0.8f).To(0.76f, -0.18f, -0.17f, 0.44f, 0.05f, 0.93f, 0.36f, 0, -0.36f, 0.93f).To(1, -0.25f, -0.56f, 0.36f, 0, 0.95f, 0.3f, 0, -0.3f, 0.95f);

        // ---- grips, worked out once on another thread

        private sealed class Shapes { public HandShape Slack = HandRig.Slack(0.1f), Open = HandRig.Slack(0.75f), Sword = HandRig.Grip(0.0112f), Haft = HandRig.Grip(0.0122f), Staff = HandRig.Grip(0.0140f, 9), Wand = HandRig.Grip(0.0112f), Katana = HandRig.Grip(0.0130f, 10), Bow = HandRig.Grip(0.0102f, 7), Rod = HandRig.Grip(0.0135f), Bar = HandRig.Grip(0.0120f, 4), Knob = HandRig.Grip(0.0085f, 5), Hem = HandRig.Grip(0.0070f, 5), Neck = HandRig.Grip(0.0135f, 4), Flask = HandRig.Cup(0.0575f, -0.003f), Skull = HandRig.Cup(0.062f, 0.003f), Orb = HandRig.Cup(0.066f, 0.002f, 0.45f), Shut = HandRig.Cup(0.030f, 0.004f), Prism = HandRig.Cup(0.034f, -0.040f), Helm = HandRig.Cup(0.110f, 0.002f), Medal = HandRig.Pinch(0.014f), Star = HandRig.Pinch(0.010f), Trap = HandRig.Pinch(0.016f), Roll = HandRig.Pinch(0.030f), Drawn = HandRig.Hook(0), Loosed = HandRig.Hook(1), Book = HandRig.Pinch(0.052f), Strum = Pick(); }
        private static HandShape Pick() { var h = HandRig.Slack(0.15f); h.Bend[0] = 38; h.Bend[1] = 48; h.Bend[3] = 30; h.Hold = new Frame(V(-0.012f, -0.055f, 0.130f), Quaternion.identity); return h; }
        private static Task<Shapes> making; private Shapes g; public bool Ready { get { if (g != null) return true; if (making == null) making = Task.Run(() => new Shapes()); if (!making.IsCompleted) return false; if (making.IsFaulted) { Debug.LogException(making.Exception); return false; } g = making.Result; return true; } }

        // ---- what the eyes see this frame

        public sealed class Side { public Frame Item; public readonly HandRig.Arm Arm = new HandRig.Arm(); public HandShape Shape; public bool Shown; internal int Act = -1; internal float From, Span; internal Vector3 OffP; internal Quaternion OffR = Quaternion.identity; internal HandShape Goal, Was, Now; internal float ShapeAt, ShapeSpan; internal Frame Last; internal bool Fresh = true; }
        public readonly Side Right = new Side(), Left = new Side();
        /// <summary>The weapon and the ability's thing: where, how alive, and whether they are there to be seen.</summary>
        public Frame Weapon, Tool; public HandInk.Way WeaponWay, ToolWay; public bool WeaponShown, ToolShown, ToolBehind; public float Fire, Gather, Landed = 1, Shine, Cut, ToolCut, ToolSolid = 1; public Vector2 Sway;

        /// <summary>What goes on: the weapon and ability in use, how long ago the last shot and use were (milliseconds) and how long a shot takes.</summary>
        public struct Now { public float Time, Step; public int Kind, Use, WeaponType, ToolType; public float Length; public Vector3 Nock; public float Shot, Period, Used, Lasts; public int Shots; public bool Walks; public float Speed, Yaw, Pitch; public float Hurt, Down; }

        private float lastShot = 1e9f, walk, stride, yaw, pitch, landed, struckAt = -9, breath, shownLeft; private int shots, cutNow; private Vector2 lag, lagSpeed; private Vector3 kick, kickSpeed; private float roll, rollSpeed; private bool fresh = true; private float drawn, twang = -9;
        /// <summary>The camera's part in it: a nod when a blow is struck or taken.</summary>
        public static float Nod { get; private set; }
        /// <summary>A shot of ours came down without hitting anybody: dust, and a small jolt when it is near.</summary>
        public static void Fell(Vector3 at, bool wall) { fell = true; fellAt = at; fellWall = wall; } private static bool fell, fellWall; private static Vector3 fellAt; public Color DustColor = Color.white;
        /// <summary>A shot of ours has hit something: the blade bites for a moment.</summary>
        public static void Struck(Vector3 at) { hit = true; hitAt = at; } private static bool hit; private static Vector3 hitAt; public Color SparkColor = Color.white;

        private static void Spring(ref float x, ref float v, float goal, float stiff, float damp, float dt) { v += ((goal - x) * stiff - v * damp) * dt; x += v * dt; }

        /// <summary>For HandsLab.</summary>
        public static HandMoves Latest;
        public void Tick(in Now n)
        {
            Latest = this; float dt = Mathf.Min(n.Step, 0.05f), time = n.Time; if (fresh) { yaw = n.Yaw; pitch = n.Pitch; fresh = false; }
            // a blow bites: the motion stands still for a moment and then catches up
            if (hit) { hit = false; if (time - landedAt > 0.05f) landedAt = time; if (time - struckAt > 0.12f) { struckAt = time; bool heavy = n.Kind == Sword || n.Kind == Katana || n.Kind == Dagger; kickSpeed += V(0.16f, -0.08f, -0.62f) * (heavy ? 1 : 0.35f); rollSpeed += heavy ? 105 : 26; nodSpeed += heavy ? 0.30f : 0.09f; HandInk.Strike(hitAt, SparkColor, time); } } float since = time - struckAt, stop = since < 0.060f ? since : 0.060f * (1 - Ease((since - 0.060f) / 0.12f)); if (n.Kind != Sword && n.Kind != Katana && n.Kind != Dagger) stop = 0;
            if (fell) { fell = false; if (time - fellTime > 0.07f) { fellTime = time; float far = (fellAt - LastEye(Vector3.zero)).magnitude, close = Mathf.Clamp01(1.5f - far / 4); if (fellWall) HandInk.Strike(fellAt, SparkColor, time); HandInk.Dust(fellAt, DustColor, time, 1); nodSpeed += 0.12f * close; kickSpeed += V(0, -0.03f, -0.20f) * close; } }
            if (n.Hurt > 0) { kickSpeed += V(-0.10f, -0.16f, -0.40f) * n.Hurt; rollSpeed -= 90 * n.Hurt; nodSpeed -= 0.34f * n.Hurt; if (n.Use == Shield && ToolShown) { bashed += n.Hurt; HandInk.Strike(LastEye(Tool * V(0.05f, 0.10f, 0.09f)), new Color(1, 0.86f, 0.62f), time); } } bashSpeed += bashed * 1.9f; bashed = 0; for (float more = dt; more > 0; more -= 0.004f) Spring(ref bash0, ref bashSpeed, 0, 260, 15, Mathf.Min(more, 0.004f)); if (n.Shot < lastShot - 5) { shots++; float turn = (shots & 1) == 0 ? -1 : 1; if (n.Kind == Staff || n.Kind == Wand) { kickSpeed += V(0.05f * turn, 0.10f, -0.38f); rollSpeed += 34 * turn; nodSpeed -= 0.05f; } else if (n.Kind == Sword || n.Kind == Katana) nodSpeed += 0.045f; } lastShot = n.Shot;
            for (float more = dt; more > 0; more -= 0.004f) { float s = Mathf.Min(more, 0.004f); Spring(ref kick.x, ref kickSpeed.x, 0, 210, 17, s); Spring(ref kick.y, ref kickSpeed.y, 0, 210, 17, s); Spring(ref kick.z, ref kickSpeed.z, 0, 210, 17, s); Spring(ref roll, ref rollSpeed, 0, 190, 15, s); Spring(ref nod, ref nodSpeed, 0, 260, 20, s); } Nod = nod;

            // the old weapon goes down before the new one comes up: Hands.cs says how far
            WeaponShown = n.WeaponType > 0; float down = n.Down;

            float ms = Mathf.Max(1, n.Period), shot = n.Shot - stop * 1000, k = n.Shot < ms && n.Shot >= 0 ? Mathf.Clamp01(Mathf.Max(0, shot) / ms) : 1; bool firing = n.Shot >= 0 && n.Shot < ms; float quick = Mathf.InverseLerp(120, 330, ms), q = n.Lasts > 0 ? n.Used / n.Lasts : 1; bool acting = n.Use > 0 && q >= 0 && q < 1;
            // a slow weapon does not cut slowly: the blow keeps its speed and the rest waits
            float blow = Mathf.Min(0.47f * ms, 215), u = !firing ? 1 : shot < blow ? Mathf.Max(0, shot) / blow * 0.47f : 0.47f + 0.53f * Mathf.Clamp01((shot - blow) / Mathf.Max(1, ms - blow));
            var way = new HandInk.Way(); ToolWay = way; ToolShown = false; ToolBehind = false; ToolSolid = 1; Fire = Gather = Shine = Cut = ToolCut = 0; Landed = Mathf.Clamp01((time - landedAt) / 0.20f); bool bow = n.Kind == Bow, lute = acting && n.Use == Lute, helm = acting && n.Use == Helm, blocks = acting && n.Use == Shield;
            Frame rest, right; HandShape grip; int act = firing ? 1000 + shots : 0; float span = firing ? Mathf.Clamp(ms * 0.17f, 34, 80) / 1000f : 0.34f; bool showLeft = false, carries = false; Frame left = At(-0.24f, -0.60f, 0.34f, V(0, 0.8f, 0.6f), V(0, -0.6f, 0.8f)); HandShape leftGrip = g.Slack; int leftAct = 0; float leftSpan = 0.22f;
            Frame Cutting(Path[] p, Vector3 mid) { cutNow = shots % p.Length; var f = p[cutNow][u]; f.P = Vector3.Lerp(mid, f.P, 0.72f + 0.28f * quick); Cut = firing ? Pulse(u, p == swords ? 0.17f : 0.265f, 0.080f) : 0; return f; }
            switch (n.Kind)
            {
                case Dagger: rest = At(0.218f, -0.190f, 0.470f, V(-0.20f, 0.76f, 0.62f), V(-0.1f, -0.66f, 0.72f)); right = firing ? Cutting(daggers, V(0.12f, -0.14f, 0.45f)) : rest; grip = g.Sword; break;
                case Katana: rest = At(0.110f, -0.200f, 0.460f, V(-0.20f, 0.80f, 0.56f), V(0, -0.56f, 0.80f)); right = firing ? Cutting(katanas, V(0.07f, -0.13f, 0.41f)) : rest; grip = g.Katana; break;
                case Wand: rest = At(0.218f, -0.185f, 0.465f, V(-0.14f, 0.82f, 0.55f), V(0, -0.55f, 0.82f)); right = firing ? wands[shots % 3][k] : rest; grip = g.Wand; Fire = firing ? Mathf.Exp(-Mathf.Max(0, shot) / 105f) + 0.72f * Mathf.Pow(Ease(k, 0.50f, 1), 2) : 0.72f * Mathf.Exp(-Mathf.Max(0, shot - ms) / 160f); Gather = firing ? Ease(k, 0.45f, 0.85f) : 0; break;
                case Staff: rest = At(0.242f, -0.205f, 0.500f, V(-0.17f, 0.92f, 0.35f), V(0, -0.35f, 0.92f)); right = firing ? staffs[shots % 3][k] : rest; grip = g.Staff; Fire = firing ? Mathf.Exp(-Mathf.Max(0, shot) / 105f) + 0.72f * Mathf.Pow(Ease(k, 0.50f, 1), 2) : 0.72f * Mathf.Exp(-Mathf.Max(0, shot - ms) / 160f); Gather = firing ? Ease(k, 0.45f, 0.85f) : 0; break;
                case Bow: right = rest = default; grip = g.Drawn; break;
                default: rest = At(0.228f, -0.190f, 0.490f, V(-0.22f, 0.86f, 0.46f), V(-0.10f, -0.46f, 0.86f)); right = firing ? n.Length > 0.71f ? Thrust(u) : Cutting(swords, V(0.10f, -0.14f, 0.44f)) : rest; grip = g.Haft; if (n.WeaponType <= 0) { grip = g.Slack; rest.P.y -= 0.35f; right = rest; } break;
            }
            Frame Thrust(float t) { Cut = 0; var f = daggers[0][Mathf.Min(t, 0.62f)]; f = Frame.Mix(rest, f, firing ? 1 - Ease(t, 0.62f, 1) : 0); f.P.x += 0.05f; return f; }

            // breathing, steps, a look round: before the hands are placed, because both share them
            stride += ((n.Walks ? Mathf.Clamp(n.Speed / 5.5f, 0.55f, 1.25f) : 0) - stride) * (1 - Mathf.Exp(-dt * (n.Walks ? 9 : 6))); if (n.Walks) landed = time; walk += dt * (n.Walks ? 5.6f + 0.75f * n.Speed : 3) * Mathf.Min(1, stride * 2.5f); breath += dt; float still = 1 - Mathf.Min(1, stride), settle = Mathf.Exp(-(time - landed) * 6) * (1 - stride) * Mathf.Sin((time - landed) * 13);
            float turnYaw = Mathf.DeltaAngle(yaw * Mathf.Rad2Deg, n.Yaw * Mathf.Rad2Deg), turnPitch = (n.Pitch - pitch) * Mathf.Rad2Deg; yaw = n.Yaw; pitch = n.Pitch; if (Mathf.Abs(turnYaw) > 40) turnYaw = 0; lag.x = Mathf.Clamp(lag.x - turnYaw * 0.55f, -9, 9); lag.y = Mathf.Clamp(lag.y - turnPitch * 0.55f, -8, 8); for (float s = dt; s > 0; s -= 0.004f) { float h = Mathf.Min(s, 0.004f); Spring(ref lag.x, ref lagSpeed.x, 0, 105, 17, h); Spring(ref lag.y, ref lagSpeed.y, 0, 105, 17, h); }
            float swing = Mathf.Sin(walk), bounce = Mathf.Abs(Mathf.Cos(walk)); var bob = V(0.0105f * swing, -0.0130f * bounce, 0.006f * Mathf.Sin(walk + 0.6f)) * stride + V(0.0016f * Mathf.Sin(breath * 0.9f), 0.0042f * Mathf.Sin(breath * 1.55f) + 0.0012f * Mathf.Sin(breath * 2.9f + 1), 0.002f * Mathf.Sin(breath * 1.55f + 0.7f)) * (0.35f + 0.65f * still) + V(0, -0.016f * settle, 0);
            var tilt = Quaternion.Euler(-lag.y * 0.55f + 1.3f * stride * bounce + 0.8f * Mathf.Sin(breath * 1.55f + 0.5f) * still, lag.x * 0.60f, -lag.x * 0.35f + 1.6f * swing * stride + roll); Vector3 drift = V(lag.x * 0.0022f, -lag.y * 0.0020f, 0) + kick; Sway = new Vector2(0.004f * bounce * stride + lag.y * 0.0006f - kickSpeed.y * 0.004f, -lag.x * 0.0009f + 0.003f * swing * stride);

            // the bow: the left arm stretched out, the right hand draws to the cheek, lets go, and fetches the next arrow
            if (bow)
            {
                bool special = acting && n.Use == Quiver; float b = firing ? k : 1, pull, open = 0; Frame hold, string0; showLeft = true; leftGrip = g.Bow; leftAct = 0; bool idle = !firing && n.Shot > ms + 650 && !special; int stage;
                float loose = firing ? Pulse(b, 0, 0.13f) : 0, low = idle ? 1 : 0; aim += (low - aim) * (1 - Mathf.Exp(-dt * (idle ? 5 : 26))); if (firing && b < 0.05f) aim = Mathf.Min(aim, 0.3f);
                // the grip lies where an arrow from the cheek past it points at the cross
                hold = Frame.Mix(At(0.132f, -0.072f, 0.690f, V(0.83f, 0.555f, 0.05f), V(-0.05f, 0, 1)), At(0.030f, -0.150f, 0.590f, V(0.82f, 0.53f, 0.20f), V(0.10f, -0.30f, 0.94f)), aim); hold.P += V(-0.010f, 0.012f, 0.032f) * loose; hold.R = Quaternion.AngleAxis(-9 * loose, Vector3.right) * Quaternion.AngleAxis(-6 * loose, Vector3.forward) * hold.R;
                float t0 = special ? q : b; if (special) { pull = q < 0.42f ? Ease(q, 0.23f, 0.41f) : 0; open = Ease(q, 0.42f, 0.45f) * (1 - Ease(q, 0.62f, 0.74f)); Shine = Pulse(q, 0.40f, 0.12f) * 1.6f; if (q > 0.42f && q < 0.5f) twang = time; stage = q < 0.10f ? 1 : q < 0.44f ? 2 : 3; }
                else if (firing) { pull = b < 0.44f ? 0 : Ease(b, 0.44f, 0.94f); open = b < 0.03f ? 0.6f : 1 - Ease(b, 0.12f, 0.22f); if (b < 0.06f) twang = time; stage = b < 0.40f ? 1 : 2; } else { pull = idle ? 0.10f : 1; stage = 2; if (n.Shot > ms && !idle) pull = Mathf.Lerp(1, 0.10f, Ease((n.Shot - ms - 250) / 400f)); }
                drawn += (pull - drawn) * (1 - Mathf.Exp(-dt * (pull < drawn - 0.3f ? 400 : 60))); var nock = n.Nock; Vector3 atRest = hold * nock, cheek = V(0.196f, -0.088f, 0.305f), fetch = V(0.235f, -0.380f, 0.330f), on = Vector3.Lerp(atRest, Vector3.Lerp(cheek, atRest - hold.R * V(0, 0, 0.09f), aim), drawn);
                float ring = (time - twang) * 1000; Vector3 quiver = ring < 260 && drawn < 0.3f ? hold.R * V(0, 0, 0.016f * Mathf.Cos(ring * 0.115f) * Mathf.Exp(-ring / 62f)) : Vector3.zero, tied = drawn > 0.02f ? on : atRest + quiver; Vector3 pass = hold * V(-0.016f, 0.020f, 0.006f);
                // the hand: on the string while it draws; flung back and open when it lets go; down to the quiver and back with an arrow
                Vector3 h1; float away = special ? q < 0.44f ? 1 - Ease(q, 0.02f, 0.14f) : 0 : firing ? b < 0.40f ? 1 : 0 : 0; if (!special && firing && b < 0.40f) { Vector3 back = cheek + V(0.026f, -0.006f, -0.030f); h1 = b < 0.05f ? Vector3.Lerp(cheek, back, Ease(b / 0.05f)) : b < 0.17f ? Vector3.Lerp(back, fetch, Ease(b, 0.02f, 0.15f)) : Vector3.Lerp(fetch, atRest, Ease(b, 0.23f, 0.40f)); } else if (special && q < 0.24f) h1 = Vector3.Lerp(fetch, atRest, Ease(q, 0.10f, 0.24f)); else if (special && q > 0.42f) h1 = Vector3.Lerp(cheek + V(0.030f, 0.004f, -0.045f) * Ease(q, 0.42f, 0.50f), atRest, Ease(q, 0.62f, 0.98f)); else h1 = on;
                Vector3 to = (pass - h1).normalized; if (aim < 0.5f && drawn > 0.5f) to = Vector3.Slerp(to, (V(0, 0, 9) - h1).normalized, 0.5f); string0 = new Frame(h1, Quaternion.LookRotation(to, hold.R * V(0.10f, 1, 0))); right = string0; right.R = string0.R * Quaternion.AngleAxis(38, Vector3.forward); grip = open > 0.5f ? g.Loosed : g.Drawn; act = special ? 7 : firing ? 5 : 0; span = 0.07f; left = hold; WeaponShown = true;
                way.Parts = true; way.Half = n.Length / 2; way.Bend = 0.165f * drawn + 0.004f; Vector3 bent = V(0, 0, -way.Bend * 0.93f); way.Part1 = Matrix4x4.Translate(hold.Back * tied - nock); bool arrow = special ? q < 0.42f : !firing || b > 0.235f; var shaft = new Frame(h1, Quaternion.LookRotation((pass - h1).normalized, hold.R * Vector3.up)); way.Part2 = arrow ? (hold.Back * shaft).Matrix * Matrix4x4.Translate(-nock) : Matrix4x4.Scale(Vector3.zero); way.Part3 = Matrix4x4.identity; way.Fire = Shine; Fire = loose * 0.8f; if (stage == 3) { }
            }
            else if (n.Kind == Katana && !acting) { showLeft = true; left = right * new Frame(V(0, -0.085f, 0), Quaternion.identity); leftGrip = g.Katana; leftAct = act; leftSpan = span; }

            // a bow changes hands: the right one takes it below the left, only then does the left let go; and back the same way
            bool takes = false; if (bow && n.Use != Quiver && n.Use != Lute && n.Use != Helm && (acting && q < 0.12f || !acting && !firing && time - carried < 0.20f)) { takes = true; if (!acting) { float back = Ease((time - carried) / 0.17f); right = Frame.Mix(Carry, left * new Frame(V(0, -0.062f, 0), Quaternion.identity), back); carries = true; act = 9; leftAct = 0; leftSpan = 0.14f; } else { right = left * new Frame(V(0, -0.062f, 0), Quaternion.identity); act = 8; } span = 0.08f; grip = g.Bow; drawn = 0; way.Part1 = Matrix4x4.identity; way.Part2 = Matrix4x4.Scale(Vector3.zero); way.Bend = 0.004f; }
            // what the ability does; a hand that was busy fetches the thing from below first
            Frame Low(Frame f) { f.P.y -= 0.42f * (1 - Ease(q, 0.05f, 0.19f)); return f; }
            Frame bowLeft = left; if (acting)
            {
                float up = Ease(q, 0, 0.22f) * (1 - Ease(q, 0.80f, 1)); if (!(bow && n.Use == Quiver)) { showLeft = true; leftAct = 100 + n.Use; leftSpan = 0.10f; ToolShown = n.Use == Shield || q > 0.055f; }
                switch (n.Use)
                {
                    case Shield:
                    {
                        float raise = Ease(q, 0, 0.20f) * (1 - Ease(q, 0.74f, 1)), bash = Pulse(q, 0.40f, 0.12f); var board = Frame.Mix(Board(0), Board(1), raise); board.P += V(0.045f, 0.015f, 0.13f) * bash - V(0, 0, 0.035f) * Pulse(q, 0.22f, 0.07f) - V(0, 0.01f, 0.05f) * Pulse(q, 0.58f, 0.07f); board.R = Quaternion.Euler(-7 * bash, 9 * bash, 0) * board.R; left = board * Handle; leftGrip = g.Bar; board = Jolted(board); left = board * Handle; Tool = board; Shine = bash * 0.35f; break;
                    }
                    case Poison: left = left0 = Low(hurl[q]); leftGrip = q < 0.37f ? g.Flask : g.Open; Fly(q, 0.37f, hurl, new Frame(V(0, 0.004f, 0), Quaternion.identity), V(0.02f, 0.10f, 1.9f), V(540, 60, 0), Quaternion.Euler(-30 + 75 * Ease(q, 0.18f, 0.37f), 20, -14)); break;
                    case Trap: left = left0 = Low(slide[q]); leftGrip = q < 0.40f ? g.Trap : g.Open; Fly(q, 0.40f, slide, new Frame(V(0, 0.070f, 0), Quaternion.Euler(90, 0, 0)), V(0.05f, 0.05f, 1.7f), V(0, 700, 0)); break;
                    case Star: left = left0 = Low(flick[q]); leftGrip = q < 0.34f ? g.Star : g.Open; Fly(q, 0.34f, flick, new Frame(V(0, 0.055f, 0), Quaternion.Euler(90, 0, 0)), V(0.12f, 0.05f, 2.6f), V(0, 1900, 0)); break;
                    case Quiver: if (bow) { ToolShown = true; float s = Pulse(q, 0.10f, 0.13f); Tool = At(0.285f, -0.50f + 0.22f * s, 0.40f, V(0.16f, 0.95f, 0.25f), V(-1, 0, 0.3f)); ToolShown = q < 0.40f; } else { left = Frame.Mix(At(-0.24f, -0.60f, 0.34f, V(0, 0.8f, 0.6f), V(0, -0.6f, 0.8f)), At(-0.150f, -0.180f, 0.470f, V(0.30f, 0.72f, 0.62f), V(0.2f, -0.6f, 0.7f)), up); left.P.z += 0.08f * Pulse(q, 0.45f, 0.10f); leftGrip = g.Rod; Tool = left; Shine = Pulse(q, 0.45f, 0.12f) * 1.4f; } break;
                    case Waki: left = Low(draw[q]); leftGrip = g.Katana; Tool = left; ToolCut = Pulse(q, 0.33f, 0.10f); break;
                    case Scepter: left = Low(smite[q]); leftGrip = g.Rod; Tool = left; Shine = (Pulse(q, 0.42f, 0.10f) * 1.9f + 0.6f * Ease(q, 0.05f, 0.30f) * (1 - Ease(q, 0.45f, 0.7f))) * (0.75f + 0.25f * Mathf.Sin(time * 70)); break;
                    case Seal:
                    {
                        float show = Ease(q, 0.05f, 0.30f), slam = Ease(q, 0.36f, 0.46f), leave = Ease(q, 0.76f, 1); left = Frame.Mix(At(-0.24f, -0.55f, 0.36f, V(0.1f, 0.95f, 0.3f), V(0.3f, -0.3f, 0.9f)), At(-0.140f, -0.030f, 0.440f, V(0.10f, 0.97f, 0.20f), V(0.35f, -0.2f, 0.92f)), show); left = Frame.Mix(left, At(-0.085f, -0.080f, 0.560f, V(0.06f, 0.90f, 0.42f), V(0.12f, -0.42f, 0.90f)), slam); left = Frame.Mix(left, At(-0.22f, -0.55f, 0.36f, V(0.1f, 0.9f, 0.4f), V(0, -0.4f, 0.9f)), leave);
                        leftGrip = g.Medal; Tool = left * new Frame(V(0, 0.052f, 0), Quaternion.identity); Shine = Pulse(q, 0.47f, 0.11f) * 2.4f + 0.5f * up; break;
                    }
                    case Tome:
                    {
                        // the book lies open on the hand and turns its own leaves
                        float open = Ease(q, 0.10f, 0.34f) * (1 - Ease(q, 0.84f, 0.96f)), lift = Pulse(q, 0.52f, 0.18f); var book = Frame.Mix(At(-0.200f, -0.600f, 0.360f, V(0.05f, 0.75f, 0.66f), V(0.1f, -0.66f, 0.75f)), At(-0.105f, -0.195f + 0.018f * lift, 0.460f, V(0.03f, 0.84f, 0.54f), V(-0.02f, -0.54f, 0.84f)), up); left = book; leftGrip = g.Book; Tool = book * new Frame(V(0.076f * open, 0.082f, 0.012f * open), Quaternion.identity); Shine = up * (0.45f + 1.5f * lift) * (0.9f + 0.1f * Mathf.Sin(time * 23)); ToolWay.Parts = true;
                        Matrix4x4 Hinge(float degrees) { var q0 = Matrix4x4.Translate(V(-0.076f, 0, 0)); return q0 * Matrix4x4.Rotate(Quaternion.Euler(0, degrees, 0)) * q0.inverse; } ToolWay.Part1 = Hinge(-158 * open); ToolWay.Part2 = Hinge(-158 * open * Ease(Mathf.Repeat(q * 7.5f, 1) * 1.15f)); ToolWay.Part3 = Hinge(-158 * open * Ease(Mathf.Repeat(q * 7.5f + 0.45f, 1) * 1.15f)); break;
                    }
                    case Spell:
                    {
                        // held by the upper rod; the lower one falls and the sheet with it; the words burn, and with a push they are gone
                        float fall = q < 0.34f ? Ease(q, 0.12f, 0.34f) + 0.05f * Mathf.Sin(Mathf.Clamp01((q - 0.28f) / 0.12f) * 3.14f) : 1 - 0.85f * Ease(q, 0.72f, 0.88f), push = Pulse(q, 0.56f, 0.10f); var hand = Frame.Mix(At(-0.300f, -0.520f, 0.380f, V(0.72f, 0.66f, 0.20f), V(0, -0.2f, 0.95f)), At(-0.205f, -0.060f, 0.515f, V(0.78f, 0.58f, 0.24f), V(-0.10f, -0.20f, 0.97f)), up); hand.P += V(0.050f, 0.020f, 0.080f) * push; left = hand; leftGrip = g.Roll;
                        var flat = Quaternion.Euler(-4 - 10 * push, 5, -3 + 2 * Mathf.Sin(time * 5)); Tool = new Frame(hand.P + flat * V(0.058f, 0, 0), flat); ToolWay.Parts = true; float shut = 1 - fall; ToolWay.Part1 = Matrix4x4.TRS(V(0, 0.186f * shut, 0.004f * Mathf.Sin(time * 9) * fall), Quaternion.Euler(3 * Mathf.Sin(time * 7) * fall - 12 * push, 0, 0), Vector3.one); Shine = up * 0.5f * fall + push * 2.4f; ToolWay.Fire = push * 1.5f; break;
                    }
                    case Skull:
                    {
                        // held out, its eyes flare, then the hand drags the life it took back to us
                        float thrust = Ease(q, 0.24f, 0.40f), drag = Ease(q, 0.52f, 0.74f), leave = Ease(q, 0.80f, 1); left = Frame.Mix(At(-0.22f, -0.52f, 0.34f, V(0, 0.95f, -0.3f), V(0, 0.3f, 0.95f)), At(-0.165f, -0.150f, 0.420f, V(0.08f, 0.97f, -0.22f), V(0.1f, 0.2f, 0.97f)), Ease(q, 0, 0.22f)); left = Frame.Mix(left, At(-0.100f, -0.125f, 0.560f, V(0.10f, 0.94f, 0.32f), V(0.05f, -0.32f, 0.94f)), thrust); left = Frame.Mix(left, At(-0.150f, -0.160f, 0.360f, V(0.05f, 0.94f, -0.33f), V(0.1f, 0.33f, 0.94f)), drag); left = Frame.Mix(left, At(-0.24f, -0.54f, 0.32f, V(0, 0.95f, -0.3f), V(0, 0.3f, 0.95f)), leave);
                        leftGrip = g.Skull; var o = left * V(0, 0.020f, 0); Tool = new Frame(o, Quaternion.Slerp(left.R, Quaternion.identity, 0.6f) * Quaternion.Euler(8, -62 - 56 * thrust * (1 - drag), 5 * Mathf.Sin(time * 31) * Pulse(q, 0.46f, 0.12f))); Shine = Pulse(q, 0.44f, 0.14f) * 2.2f + 0.8f * Ease(q, 0.5f, 0.6f) * (1 - drag) + 0.35f * up; break;
                    }
                    case Orb:
                    {
                        // floats over the spread hand, spins up, and the fist closes under it: time stands still
                        float clench = Ease(q, 0.44f, 0.53f) * (1 - Ease(q, 0.70f, 0.80f)); left = Frame.Mix(At(-0.23f, -0.54f, 0.34f, V(0, 0.98f, 0.1f), V(0, -0.1f, 0.98f)), At(-0.130f, -0.150f + 0.03f * Pulse(q, 0.42f, 0.12f), 0.470f, V(0.05f, 0.98f, 0.12f), V(0.1f, -0.12f, 0.98f)), up); leftGrip = clench > 0.5f ? g.Shut : g.Orb; spin += dt * (90 + 1400 * Ease(q, 0.1f, 0.5f) * (1 - clench)); Tool = new Frame(left * V(0, 0.034f + 0.006f * Mathf.Sin(time * 5) + 0.030f * clench, 0), Quaternion.Euler(14, spin, 9)); Shine = 0.7f * up + 2.2f * Pulse(q, 0.50f, 0.09f); ToolWay.Fire = clench; break;
                    }
                    case Prism:
                    {
                        // turned between the finger tips; it flashes, and the hand sweeps the double of us aside
                        float sweep = Ease(q, 0.46f, 0.66f); left = Frame.Mix(At(-0.22f, -0.54f, 0.34f, V(0, 0.98f, 0.1f), V(0, -0.1f, 0.98f)), At(-0.085f, -0.135f, 0.460f, V(0.05f, 0.96f, 0.22f), V(0.25f, -0.2f, 0.94f)), up); left.P += V(-0.150f, 0.020f, 0.060f) * sweep * up; left.R = Quaternion.Euler(0, -38 * sweep, 24 * sweep) * left.R; leftGrip = g.Prism; spin += dt * (160 + 1500 * Pulse(q, 0.36f, 0.16f)); Tool = new Frame(left * V(0, 0.030f, 0), left.R * Quaternion.Euler(0, spin, 0)); Shine = 0.6f * up + 2.3f * Pulse(q, 0.45f, 0.08f); break;
                    }
                    case Cloak:
                    {
                        // the cloak is thrown across, and we are gone behind it
                        float cross = Ease(q, 0.06f, 0.42f), fall = Ease(q, 0.52f, 0.92f); left = Frame.Mix(At(-0.360f, -0.200f, 0.360f, V(-0.2f, 0.9f, 0.3f), V(0, -0.3f, 0.9f)), At(0.150f, 0.075f + 0.05f * Mathf.Sin(cross * 3.14f), 0.420f, V(0.45f, 0.80f, 0.38f), V(0.5f, -0.6f, 0.6f)), cross); left = Frame.Mix(left, At(-0.150f, -0.620f, 0.330f, V(0.3f, 0.7f, 0.6f), V(0.3f, -0.6f, 0.7f)), fall); leftGrip = g.Hem; ToolBehind = true;
                        Tool = new Frame(left.P, Quaternion.identity); Vector3 shoulder = V(-0.56f, 0.17f - 0.62f * fall, 0.40f); ToolWay.Parts = true; ToolWay.Part1 = Matrix4x4.Translate(shoulder - left.P); trailing += ((left.P - trailing) * (1 - Mathf.Exp(-dt * 13))); ToolWay.Part2 = Matrix4x4.Translate(trailing - left.P + V(0, 0.03f * Mathf.Sin(cross * 3.14f), 0)); ToolWay.Part3 = Matrix4x4.Translate(shoulder - left.P + V(0.05f * Mathf.Sin(time * 5), 0, 0.02f)); ToolWay.Wave = 0.5f; Shine = Pulse(q, 0.5f, 0.12f) * 0.9f; ToolSolid = 1 - 0.55f * Ease(q, 0.40f, 0.60f); break;
                    }
                    case Helm:
                    {
                        // lifted with both hands and set on our head; a breath of dark, then a shout
                        float lift = Ease(q, 0.02f, 0.30f), on = Ease(q, 0.32f, 0.60f), off = Ease(q, 0.60f, 0.76f); Vector3 c = Vector3.Lerp(Vector3.Lerp(V(0, -0.46f, 0.44f), V(0, -0.120f, 0.430f), lift), V(0, 0.215f, 0.130f), on); var turn = Quaternion.Euler(Mathf.Lerp(18, -12, lift) - 38 * on, 180, 0); Tool = new Frame(c, turn); ToolShown = q < 0.60f; Frame Palm(float m) => new Frame(c + turn * V(-m * 0.012f, -0.028f, 0), Quaternion.LookRotation(Vector3.Slerp(V(-m * 0.10f, 0.45f, 0.88f), V(-m * 0.1f, 0.96f, 0.2f), on), V(-m, 0, 0)));
                        left = Frame.Mix(Palm(-1), At(-0.24f, -0.60f, 0.34f, V(1, 0, 0), V(0, 0.4f, 0.9f)), off); leftGrip = g.Helm; right = Frame.Mix(Palm(1), At(0.24f, -0.60f, 0.34f, V(-1, 0, 0), V(0, 0.4f, 0.9f)), off); if (q < 0.74f) { grip = g.Helm; act = 116; span = 0.12f; WeaponShown = false; } else { right = rest; act = 117; span = 0.16f; } Shine = Pulse(q, 0.68f, 0.10f) * 1.6f; if (q > 0.62f && q < 0.66f && nodSpeed > -0.05f) nodSpeed -= 0.10f; break;
                    }
                    case Lute:
                    {
                        // the left hand finds its chords along the neck, the right strums
                        float chord = Mathf.Floor(q * 4.99f), beat = q * 9, strum = Mathf.Sin(beat * 3.1416f); var body = Frame.Mix(At(0.040f, -0.560f, 0.360f, V(-0.85f, 0.45f, 0.1f), V(0, -0.75f, -0.66f)), At(0.045f, -0.160f + 0.006f * strum, 0.440f, V(-0.90f, 0.36f, 0.20f), V(0.10f, -0.62f, -0.74f)), up); body.R = Quaternion.Euler(0, 0, 2.5f * strum) * body.R; Tool = body; WeaponShown = false; reach += ((0.150f + 0.028f * ((chord * 2) % 3)) - reach) * (1 - Mathf.Exp(-dt * 16));
                        left = body * new Frame(V(0, reach, -0.004f), Quaternion.LookRotation(V(-0.10f, 0, -1), V(0, 1, 0))); left = new Frame(left.P, Quaternion.LookRotation(Vector3.ProjectOnPlane(V(0.15f, 0.80f, 0.55f), body.R * Vector3.up), body.R * Vector3.up)); leftGrip = g.Neck; Vector3 hole = body * V(0.034f * strum, -0.022f, -0.020f); right = new Frame(hole, Quaternion.LookRotation(V(-0.62f, -0.18f, 0.70f), V(0.15f, 0.90f, 0.40f)) * Quaternion.Euler(9 * strum, 0, 0)); grip = g.Strum; act = 128; span = 0.12f; Shine = up * (0.35f + 0.5f * Mathf.Abs(Mathf.Cos(beat * 3.1416f))); break;
                    }
                }
                if (ToolWay.Fire <= 0) ToolWay.Fire = Shine * 0.7f;
                // the weapon makes room
                if (blocks) { float chop = firing ? Pulse(u, 0.25f, 0.13f) : 0; var guard = At(0.275f - 0.03f * chop, -0.160f + 0.02f * chop, 0.450f + 0.09f * chop, V(0.22f - 0.24f * chop, 0.95f - 0.35f * chop, 0.12f + 0.70f * chop), V(-0.2f, -0.3f, 0.9f)); right = Frame.Mix(right, guard, Ease(q, 0, 0.10f) * (1 - Ease(q, 0.86f, 1))); Cut *= 0.4f; }
                else if (!bow && !lute && !helm) right.P += V(0.045f, -0.030f, -0.030f) * (up * 0.7f);
                if (takes) { left = bowLeft; leftGrip = g.Bow; leftAct = 0; ToolShown = false; Shine = 0; } else if (bow && n.Use != Quiver && !lute && !helm) { carried = time; right = Carry; grip = g.Bow; act = 9; span = 0.12f; carries = true; drawn = 0; way.Part1 = Matrix4x4.identity; way.Part2 = Matrix4x4.Scale(Vector3.zero); way.Bend = 0.004f; WeaponShown = true; }
            }
            else if (n.Use == Shield && !bow && n.Kind != Katana) { showLeft = true; var board = Board(0); if (firing) { float turn = (cutNow & 1) == 0 ? -1 : 1, by = Pulse(u, 0.24f, 0.17f); board.P += V(0.030f * turn - 0.012f, -0.018f, -0.030f) * by; board.R = Quaternion.Euler(5 * by, 7 * turn * by, 5 * turn * by) * board.R; } board = Jolted(board); left = board * Handle; leftGrip = g.Bar; ToolShown = true; Tool = board; leftAct = 50; leftSpan = 0.2f; }
            if (!acting) { trailing = V(-0.4f, -0.4f, 0.3f); }

            // the hands go there, by way of where they were
            right.P += V(0.05f, -0.46f, -0.05f) * down; right.R = Quaternion.AngleAxis(42 * down, Vector3.right) * Quaternion.AngleAxis(-18 * down, Vector3.forward) * right.R; if (bow || n.Kind == Katana && !acting) left.P += V(bow ? -0.05f : 0.05f, -0.46f, -0.05f) * down;
            shownLeft = Mathf.Clamp01(shownLeft + (showLeft ? 1 : -1) * dt / 0.24f); if (!showLeft && Left.Fresh == false && shownLeft > 0) { leftAct = -7; leftSpan = 0.26f; }
            Follow(Right, right, act, span, grip, time, dt); if (showLeft || shownLeft > 0) Follow(Left, left, leftAct, leftSpan, leftGrip, time, dt); else { Left.Fresh = true; Left.Act = -1; } Right.Shown = true; Left.Shown = showLeft || shownLeft > 0;
            // what is held goes with the hand that holds it
            var body0 = new Frame(bob + drift, tilt); Frame Whole(Frame f, float share) { Vector3 pivot = V(0.05f, -0.30f, 0.10f); var r = Quaternion.Slerp(Quaternion.identity, body0.R, share); return new Frame(pivot + r * (f.P - pivot) + body0.P * share, r * f.R); }
            Frame r0 = Right.Item, l0 = Left.Item; Right.Item = Whole(Right.Item, 1); Left.Item = Whole(Left.Item, bow || n.Kind == Katana && !acting || lute || helm ? 1 : 0.85f);
            Vector3 lean = V(0.15f, -0.290f, -0.02f), leanL = acting && n.Use == Spell ? V(0.19f, -0.370f, 0.02f) : bow && !carries ? V(0.27f, -0.360f, 0.02f) : lean; float reachOver = Mathf.Clamp01((0.10f - Right.Item.P.x) / 0.24f), wind = Mathf.Clamp01((Right.Item.P.y + 0.12f) / 0.16f) * Mathf.Clamp01((0.44f - Right.Item.P.z) / 0.1f); lean += V(-0.10f, 0, 0.13f) * Ease(reachOver) + V(0.03f, 0.07f, -0.06f) * wind; float overL = Mathf.Clamp01((0.10f + Left.Item.P.x) / 0.24f); leanL += V(-0.08f, 0, 0.12f) * Ease(overL) + V(0.02f, 0.06f, -0.04f) * Mathf.Clamp01((Left.Item.P.y + 0.10f) / 0.14f);
            HandRig.Reach(Right.Arm, Right.Shape, Right.Item, lean, dt, n.Kind == Sword || n.Kind == Dagger ? 70 : n.Kind == Wand || n.Kind == Staff ? 60 : n.Kind == Katana ? 45 : 0); if (Left.Shown) HandRig.Reach(Left.Arm, Left.Shape, Left.Item.Mirrored, leanL, dt, acting ? n.Use == Waki || n.Use == Scepter ? 70 : n.Use == Star || n.Use == Trap || n.Use == Poison || n.Use == Seal ? 45 : 0 : n.Kind == Katana ? 85 : 0); else Left.Arm.Swivel = float.NaN;
            var hr = Right.Arm.Hand * Right.Shape.Hold; var hl = Left.Shown ? (Left.Arm.Hand * Left.Shape.Hold).Mirrored : l0; Weapon = bow && !carries ? hl : hr; WeaponWay = way; if (carries != handed) { handed = carries; handedAt = time; handedOff = new Frame(weaponLast.P - Weapon.P, weaponLast.R * Quaternion.Inverse(Weapon.R)); } if (bow) { float gone = 1 - Ease((time - handedAt) / 0.13f); if (gone > 0) Weapon = new Frame(Weapon.P + handedOff.P * gone, Quaternion.Slerp(Quaternion.identity, handedOff.R, gone) * Weapon.R); weaponLast = Weapon; } if (bow && !carries) { /* the string and arrow were laid out for the bow as it was asked for */ var was = left; WeaponWay.Part1 = Matrix4x4.Translate(Weapon.Back * (hr.P) - n.Nock); bool joins = !firing && time - Right.From < Right.Span; if (drawn <= 0.02f || joins || acting && q > 0.42f) WeaponWay.Part1 = Matrix4x4.Translate(V(0, 0, -way.Bend * 0.93f)); else if (firing && k < 0.42f) WeaponWay.Part1 = way.Part1; if (way.Part2.m00 != 0 || way.Part2.m11 != 0) { Vector3 rest1 = Weapon * V(-0.016f, 0.020f, 0.006f); var dir = Quaternion.LookRotation((rest1 - hr.P).normalized, Weapon.R * Vector3.up); float laid = acting ? Ease(q, 0.12f, 0.23f) : firing ? Ease(k, 0.27f, 0.40f) : 1; if (laid < 1) dir = Quaternion.Slerp(Quaternion.LookRotation((V(0.27f, -0.150f, 0.80f) - hr.P).normalized, Weapon.R * Vector3.up), dir, laid); /* fetched head first and low from the right, never across the middle */ WeaponWay.Part2 = (Weapon.Back * new Frame(hr.P, dir)).Matrix * Matrix4x4.Translate(-n.Nock); } }
            if (firing && Cut >= 0 && !bow && (n.Kind == Sword || n.Kind == Dagger || n.Kind == Katana))
            {
                // the way since the last picture in small steps, along the motion's own path, so that the arc is round however few pictures a second there are
                var fix = Weapon * Right.Last.Back; int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.0028f), 1, 24); var paths = n.Kind == Sword ? swords : n.Kind == Dagger ? daggers : katanas; bool own = !(n.Kind == Sword && n.Length > 0.71f) && !blocks; if (cutFresh) fixLast = fix;
                for (int i = 1; i <= steps && own; i++) { float back = dt * (1 - i / (float)steps), ago = shot - back * 1000; if (ago < 0) continue; float uu = ago < blow ? ago / blow * 0.47f : 0.47f + 0.53f * Mathf.Clamp01((ago - blow) / Mathf.Max(1, ms - blow)); var f = paths[cutNow][uu]; f.P = Vector3.Lerp(n.Kind == Sword ? V(0.10f, -0.14f, 0.44f) : n.Kind == Dagger ? V(0.12f, -0.14f, 0.45f) : V(0.07f, -0.13f, 0.41f), f.P, 0.72f + 0.28f * quick); float melt = Right.Span <= 0 ? 0 : 1 - Ease((time - back - Right.From) / Right.Span); f = new Frame(f.P + Right.OffP * melt, Quaternion.Slerp(Quaternion.identity, Right.OffR, melt) * f.R); f = Frame.Mix(fixLast, fix, i / (float)steps) * f; HandInk.Sweep(0, f * V(0, n.Length * 0.08f, 0), f * V(0, n.Length * (n.Kind == Katana ? 0.735f : 0.835f), 0), time - back, Mathf.Clamp01(Pulse(uu, n.Kind == Sword ? 0.175f : 0.265f, 0.085f) * 1.35f - 0.12f)); } fixLast = fix; cutFresh = false;
            } else cutFresh = true;
            if (ToolShown && Left.Shown && !(bow && n.Use == Quiver)) { if (n.Use == Helm) Tool = Whole(Tool, 1); else { var keep = left.Back * Tool; Tool = Flying ? Whole(Tool, 0.5f) : hl * keep; if (n.Use == Cloak || n.Use == Orb || n.Use == Skull) Tool.R = Whole(new Frame(Vector3.zero, (left * keep).R), 1).R; } } Flying = false;
        }
        private float bashed, bash0, bashSpeed; /// <summary>From the eyes' space to the world's, as of this frame.</summary>
        public static Func<Vector3, Vector3> LastEye = p => p; private float carried = -9; private static readonly Frame Carry = At(0.215f, -0.185f, 0.470f, V(0.34f, 0.91f, 0.22f), V(-0.10f, -0.20f, 0.97f)); private Frame fixLast; private bool cutFresh = true; private float fellTime = -9, landedAt = -9, spin, aim = 1, reach = 0.17f, nod, nodSpeed; private Vector3 trailing; private bool Flying; private Frame left0; private bool handed; private float handedAt = -9; private Frame handedOff, weaponLast;
        /// <summary>A blow on the shield drives it back at us and twists it.</summary>
        private Frame Jolted(Frame f) => new Frame(f.P + V(-0.25f, 0.10f, -0.95f) * bash0, Quaternion.Euler(-190 * bash0, 130 * bash0, 90 * bash0) * f.R);
        // where the shield is held: 0 low at our side, 1 before us; and its bar, in the shield's own space
        private static Frame Board(float raised) => Frame.Mix(At(-0.330f, -0.330f, 0.400f, V(0.30f, 0.92f, 0.25f), V(-0.55f, 0.02f, 0.83f)), At(-0.115f, -0.125f, 0.440f, V(0.02f, 0.99f, 0.08f), V(-0.10f, -0.06f, 0.99f)), raised);
        private static readonly Frame Handle = new Frame(V(0.052f, 0.028f, -0.004f), Quaternion.LookRotation(V(0.80f, 0.60f, 0.06f), V(-0.60f, 0.80f, 0)));
        /// <summary>In the hand until it leaves, then on its own way for a moment.</summary>
        private void Fly(float q, float leaves, Path path, Frame inHand, Vector3 speed, Vector3 turns, Quaternion? upright = null)
        {
            if (q < leaves) { Tool = left0 * inHand; if (upright != null) Tool.R = upright.Value; return; } float t = (q - leaves) * 0.65f; if (t > 0.10f) { ToolShown = false; return; } Flying = true; var f = path[leaves] * inHand; if (upright != null) f.R = upright.Value; Tool = new Frame(f.P + speed * t, f.R * Quaternion.Euler(turns * t));
        }
        /// <summary>Toward a motion's place; what is left of the way from the last motion melts in the first moments.</summary>
        private static void Follow(Side s, Frame to, int act, float span, HandShape shape, float time, float dt)
        {
            if (s.Fresh) { s.Fresh = false; s.Act = act; s.Span = 0; s.Last = to; s.Goal = shape; s.Was = shape; s.Now = shape.Copy(); s.ShapeAt = -9; s.ShapeSpan = 0.1f; }
            if (s.Act != act) { s.Act = act; s.From = time; s.Span = span; s.OffP = s.Last.P - to.P; s.OffR = s.Last.R * Quaternion.Inverse(to.R); if (s.OffR.w < 0) s.OffR = new Quaternion(-s.OffR.x, -s.OffR.y, -s.OffR.z, -s.OffR.w); }
            float t = s.Span <= 0 ? 1 : Mathf.Clamp01((time - s.From) / s.Span), left = 1 - Ease(t); var f = new Frame(to.P + s.OffP * left, Quaternion.Slerp(Quaternion.identity, s.OffR, left) * to.R); s.Last = f; s.Item = f;
            if (s.Goal != shape) { s.Was = s.Now.Copy(); s.Goal = shape; s.ShapeAt = time; s.ShapeSpan = Mathf.Clamp(span * 1.1f, 0.035f, 0.13f); } s.Now.Become(s.Was, s.Goal, Ease((time - s.ShapeAt) / s.ShapeSpan)); s.Shape = s.Now;
        }
    }
}
