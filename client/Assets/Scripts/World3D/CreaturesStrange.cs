using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // The strange ones: what has no legs to stand on, or never lived. This file is the bench they are made at: eyes with veins and lids, skulls and helmets of those it has eaten, faces that
    // scream through a skin, torn vessels, ropes. The bodies are in CreaturesStrangeEyes.cs, ...Slimes.cs, ...Ghosts.cs, ...Fires.cs, ...Trees.cs, ...Golems.cs and ...Things.cs.
    public static partial class Sculptor
    {
        private enum SgPupil { Round, Slit, Goat, Cross, Ragged }

        /// <summary>The bench: a statue that grows, its bones and colours, and pieces to put on it. Bone: what the next pieces hang on. A place is given in the body's own space, a direction as a Turn whose z looks outward.</summary>
        private sealed class SgBench
        {
            public readonly Statue S = new Statue(); public readonly Rig R; public readonly Kit K = new Kit(); public readonly Subject Sub; public readonly Read Rd; public readonly Coat C; public readonly System.Random Dice; public int Bone;

            public SgBench(Subject s, Read r, Gait gait = Gait.Soft, float hover = 0, int salt = 0)
            {
                Sub = s; Rd = r; Dice = new System.Random(s.Seed * 31 + salt); R = S.Rig = new Rig { Gait = gait, Stride = 0.4f, Floats = hover > 0, Hover = hover }; C = SgCoat(s, r);
            }
            /// <summary>For the bodies many share: only colours and a number are known.</summary>
            public SgBench(in Coat c, int seed, Gait gait = Gait.Soft, float hover = 0) { Dice = new System.Random(seed); R = S.Rig = new Rig { Gait = gait, Stride = 0.4f, Floats = hover > 0, Hover = hover }; C = c; }
            public float Rnd(float a, float b) => a + (float)Dice.NextDouble() * (b - a);
            public int Mat(Stuff what, int rgb, float light = 1, float glow = 0, float size = 1) => K.Of(what, Read.Plain(rgb), light, glow, size);
            public int Mat(Stuff what, in Swatch w, float light = 1, float glow = 0, float size = 1) => K.Of(what, w, light, glow, size);
            /// <summary>A hide with a second colour: shade 0 bare skin in the second, 0.5 scales in the first, 1 belly plates.</summary>
            public int Hide(in Swatch w, int second, float light = 1, float size = 1, Stuff what = Stuff.Hide, float glow = 0) => HideOf(K, what, w, Hex(second), light, size, glow);
            public int Hide(int rgb, int second, float light = 1, float size = 1, Stuff what = Stuff.Hide, float glow = 0) => Hide(Read.Plain(rgb), second, light, size, what, glow);
            public static Color32 Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            private Func<float, (int, int, float)> On { get { int b = Bone; return t => (b, b, 0); } }

            public Part Clay(int slot, float cell, float rough = 0, float size = 22, float tint = -1) { var p = S.Add(slot, cell); p.Rough = rough; p.RoughSize = size; if (tint >= 0) p.Tint = (a, b) => tint; return p; }
            /// <summary>The dark inside of something: seen through its holes, never thrown away and never darkening its surroundings.</summary>
            public Part Inside(int slot, float cell) { var p = S.Add(slot, cell); p.Shy = p.Shown = true; return p; }
            public Statue Done(float high, float wide, int clay) { Sculptor.Even(S, K); S.Slots = K.Slots.ToArray(); S.High = high; S.Wide = wide; S.Goal = S.Index.Count / 3 + clay; S.Fire(); return S; }

            // ---- rods

            public void Tube(int slot, IList<Vector3> at, Func<float, float> r, int sides = 8, Func<float, (int, int, float)> bones = null, byte edge = 128) { var d = at[at.Count - 1] - at[0]; S.Loft(slot, at, t => Vector2.one * r(t), sides == 6 ? Statue.Circle6 : sides == 8 ? Statue.Circle8 : Statue.Circle(sides), Math.Abs(d.x) > Math.Abs(d.y) + Math.Abs(d.z) ? Vector3.forward : Vector3.right, bones ?? On, false, edge); }
            public void Rod(int slot, Vector3 a, Vector3 b, float ra, float rb, int sides = 8) => Tube(slot, new[] { a, Vector3.Lerp(a, b, 0.5f), b }, t => Mathf.Lerp(ra, rb, t), sides);
            public void Knob(int slot, Vector3 at, float r, float high = 1) { int n = r < 0.022f ? 4 : r < 0.05f ? 6 : 10; S.Loft(slot, Curve(n, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Sculptor.Bead(t), r < 0.022f ? Statue.Circle6 : r < 0.05f ? Statue.Circle8 : Statue.Circle(14), Vector3.right, On, false); }
            public void Thorn(int slot, Vector3 a, Vector3 b, Vector3 c, float r, int rings = 4, int sides = 6) => Spike(S, slot, a, b, c, r, Bone, rings, sides);
            /// <summary>A thread of slime or spit between two lips.</summary>
            public void Strand(int slot, Vector3 a, Vector3 b, float sag, float r) => Tube(slot, Curve(7, t => Vector3.Lerp(a, b, t) - V(0, sag * 4 * t * (1 - t), 0)), t => r * (1 - 0.62f * Sn(t * 3.1416f)), 6);
            /// <summary>What drips: a thread with a drop at its end.</summary>
            public void Drip(int slot, Vector3 at, float len, float r) => Tube(slot, Curve(9, t => at + V(0, r * 0.6f - len * t, 0)), t => r * (t < 0.70f ? 0.95f - 0.95f * t : 0.30f + 0.62f * Sn((t - 0.70f) / 0.30f * 3.0f)), 6);

            // ---- skins that no clay is needed for

            /// <summary>A closed skin round a middle: how far it is from there in every direction (a unit vector), and how light it lies there. Finer than clay for wrinkles and folds.</summary>
            public void Hull(int slot, Vector3 at, int around, int up, Func<Vector3, Vector3> skin, Func<Vector3, float> shade = null, Func<float, float, (int, int, float)> bones = null)
            {
                int b = Bone; Vector3 Way(float u, float v) { float a = u * Tau, e = Mathf.Lerp(-1.5697f, 1.5697f, v); return V(Sn(a) * Cs(e), Sn(e), Cs(a) * Cs(e)); } S.Sheet(slot, around, up, (u, v) => at + skin(Way(u, v)), bones ?? ((u, v) => (b, b, 0)), shade == null ? (Func<float, float, float>)null : (u, v) => shade(Way(u, v)));
            }
            /// <summary>Waves of one length from everywhere at once, about -1 to 1: where they cross 0 run winding lines like the furrows of a brain.</summary>
            public Func<Vector3, float> Waves(float often, int n = 7)
            {
                var d = new Vector3[n]; var ph = new float[n]; for (int i = 0; i < n; i++) { float h = 1 - (i + 0.5f) * 2 / n, a = i * 2.4f + Rnd(-0.4f, 0.4f), q = (float)Sure.Sqrt(Math.Max(0, 1 - h * h)); d[i] = V(Sn(a) * q, h, Cs(a) * q) * often; ph[i] = Rnd(0, Tau); } float k = 1.5f / (float)Sure.Sqrt(n); return p => { float s = 0; for (int i = 0; i < n; i++) s += Sn(Vector3.Dot(d[i], p) + ph[i]); return s * k; };
            }

            // ---- eyes

            /// <summary>An eyeball: bloodshot, an iris of rays under a dome, a pupil. It hangs on bone; put that on Rig.Head and it finds one.</summary>
            public void Eye(Vector3 at, float r, Vector3 look, int iris, SgPupil pupil = SgPupil.Round, float glow = 0.5f, int white = 0xD9CDB6, float wide = 0.50f, int veins = 10, int blood = 0x8E1A16, float open = 0.42f)
            {
                var T0 = SgLook(look); int w = Mat(Stuff.Eye, white), ir = Mat(Stuff.Crystal, iris, 1, glow), rim = Mat(Stuff.Eye, iris, 0.16f), hole = Mat(Stuff.Leather, 0x020202), b = Bone; bool small = r < 0.045f; float ph = Rnd(0, 6);
                Vector3 On(float a, float d, float o) => at + T0 * V(Sn(a) * Sn(d), Cs(a) * Sn(d), Cs(d)) * (r * (1 + o));
                float Dome(float v) => 0.046f * (1 - v * v) + 0.022f; // how far the clear front stands out over the white
                S.Loft(w, Curve(small ? 8 : 16, t => at + V(0, r * (2 * t - 1), 0)), t => Vector2.one * r * Bead(t), Statue.Circle(small ? 12 : 24), Vector3.right, One(b), false);
                S.Sheet(ir, small ? 12 : 48, small ? 2 : 6, (u, v) => On(u * Tau, wide * v, Dome(v)), (u, v) => (b, b, 0), (u, v) => Mathf.Clamp01((0.62f + 0.17f * Sn(u * Tau * 11 + 2.6f * Sn(u * Tau * 3 + ph)) + 0.21f * Sn(u * Tau * 23 + 1.7f * Sn(u * Tau * 7 + ph) + v * 2)) * (v < 0.45f ? 0.35f + 1.2f * v : 1.12f - 0.95f * (v - 0.3f) * (v - 0.3f) * 2)));
                S.Sheet(rim, small ? 12 : 32, 1, (u, v) => On(u * Tau, wide * (0.93f + 0.16f * v), 0.034f - 0.022f * v), (u, v) => (b, b, 0));
                if (pupil == SgPupil.Slit || pupil == SgPupil.Goat) { bool up = pupil == SgPupil.Slit; S.Sheet(hole, 4, small ? 6 : 12, (u, v) => { float l = v * 2 - 1, w = 0.20f * (float)Sure.Pow(Math.Max(0, 1 - l * l), 0.7) * (u * 2 - 1); l *= 0.88f; float x = up ? w : l, y = up ? l : w, q = (float)Sure.Sqrt(x * x + y * y); return On((float)Math.Atan2(x, y), wide * q, Dome(q) + 0.012f); }, (u, v) => (b, b, 0)); }
                else S.Sheet(hole, small ? 12 : 32, 2, (u, v) => { float a = u * Tau, q = pupil == SgPupil.Cross ? 0.20f + 0.62f * (float)Sure.Pow(Math.Abs(Cs(2 * a)), 5) : pupil == SgPupil.Ragged ? open * (1 + 0.30f * Sn(a * 7 + ph) + 0.18f * Sn(a * 12)) : open; return On(a, wide * q * v, Dome(q * v) + 0.012f); }, (u, v) => (b, b, 0));
                if (veins <= 0) return; int red = Mat(Stuff.Flesh, blood); for (int i = 0; i < veins; i++)
                {
                    float a = i * Tau / veins + Rnd(-0.2f, 0.2f), from = Rnd(1.35f, 1.7f), to = wide * Rnd(1.12f, 1.55f), s0 = Rnd(0, 6), th = r * Rnd(0.012f, 0.024f); Vector3 At(float t, float off) => On(a + (0.14f * Sn(t * 6 + s0) + 0.07f * Sn(t * 15 + s0)) + off * t, Mathf.Lerp(from, to, t), 0.004f);
                    Tube(red, Curve(9, t => At(t, 0)), t => th * (1.15f - t), 6); if (small || i % 2 != 0) continue; float fork = Rnd(0.35f, 0.55f); Tube(red, Curve(6, t => On(a + 0.14f * Sn(fork * 6 + s0) + 0.07f * Sn(fork * 15 + s0) + (i % 4 == 0 ? 0.42f : -0.42f) * t, Mathf.Lerp(Mathf.Lerp(from, to, fork), to * 1.1f, t), 0.004f)), t => th * 0.62f * (1.1f - t), 6);
                }
            }

            /// <summary>Room for an eyeball in a clay body: a swelling, the hollow, an almond opening and swollen lids round it. high and wide: how far it stands open, in its own radius.</summary>
            public void Socket(Part p, Vector3 at, float r, Vector3 look, float high = 0.62f, float wide = 0.92f, float roll = 0, float swell = 1.20f)
            {
                var T0 = SgLook(look) * Turn.Roll(roll); var L = p.Lumps; int b = Bone; if (swell > 0) L.Add(Ball(at, Vector3.one * r * swell, b, r * 0.45f)); L.Add(Cut(Ball(at, Vector3.one * r * 1.035f, b), r * 0.05f)); L.Add(Cut(Ball(at + T0.Z * (r * 1.05f), V(r * wide, r * high, r * 1.02f), b, 0, T0), r * 0.10f));
                const int n = 14; Vector3 Rim(float a, float o, float far) { float x = Cs(a) * wide * o, y = Sn(a) * high * o, q = x * x + y * y, z = (float)Sure.Sqrt(Math.Max(0.10, far * far - q)); return at + T0 * V(x, y, z) * r; }
                for (int i = 0; i < n; i++) { float a = i * Tau / n, c = (i + 1) * Tau / n; L.Add(Cone(Rim(a, 1.02f, 1.12f), Rim(c, 1.02f, 1.12f), r * 0.085f, r * 0.085f, b, r * 0.05f)); L.Add(Cone(Rim(a, 1.24f, 1.20f), Rim(c, 1.24f, 1.20f), r * (0.050f + 0.030f * (i & 1)), r * (0.080f - 0.030f * (i & 1)), b, r * 0.07f)); }
            }

            // ---- the dead

            /// <summary>A skull; size: half its height. jaw: how far it hangs open in radians, below 0: it has none. crack: a hole broken into its crown.</summary>
            public void Skull(int bone, int dark, Vector3 at, Turn way, float size, float jaw = 0.35f, int light = -1, bool crack = false, float fine = 1)
            {
                var f = new Seat(at, way, size / 0.075f); int b = Bone; var L = S.Add(bone, 0.0068f * f.S / fine).Lumps; L.Add(B(f, 0, 0.015f, -0.008f, 0.060f, 0.064f, 0.074f, b)); L.Add(B(f, 0, -0.030f, 0.034f, 0.037f, 0.030f, 0.034f, b, 0.018f));
                foreach (float m in new[] { -1f, 1 })
                {
                    L.Add(C(f, V(m * 0.004f, 0.012f, 0.066f), V(m * 0.046f, 0.016f, 0.042f), 0.0100f, 0.0090f, b, 0.010f)); L.Add(C(f, V(m * 0.034f, -0.027f, 0.044f), V(m * 0.056f, -0.018f, 0.002f), 0.0095f, 0.0060f, b, 0.007f)); L.Add(Cut(B(f, m * 0.0255f, -0.0060f, 0.0700f, 0.0195f, 0.0175f, 0.0320f, b, 0, Turn.Roll(m * -0.22f)), 0.006f * f.S)); L.Add(Cut(B(f, m * 0.0670f, -0.0080f, 0.0260f, 0.0130f, 0.0240f, 0.0260f, b), 0.012f * f.S));
                    if (light >= 0) Bead(S, light, f.P(m * 0.0250f, -0.0065f, 0.0500f), 0.0070f * f.S, b);
                }
                L.Add(Cut(C(f, V(0, -0.0190f, 0.0800f), V(0, -0.0330f, 0.0760f), 0.0040f, 0.0095f, b), 0.003f * f.S)); if (crack) { L.Add(Cut(B(f, 0.030f, 0.066f, 0.004f, 0.026f, 0.026f, 0.032f, b, 0, Turn.Roll(-0.4f)), 0.002f * f.S)); L.Add(Cut(C(f, V(0.026f, 0.055f, 0.030f), V(0.006f, 0.030f, 0.066f), 0.0040f, 0.0015f, b), 0.002f * f.S)); }
                var I = Inside(dark, 0.0100f * f.S).Lumps; I.Add(B(f, 0, 0.004f, 0.006f, 0.050f, 0.046f, 0.044f, b)); void Tooth(Seat q, float x, float y, float z, float len) => S.Loft(bone, new[] { q.P(x, y - len * 0.4f, z), q.P(x, y + len * 0.5f, z + 0.001f), q.P(x, y + len, z) }, t => new Vector2(0.0040f, 0.0034f) * q.S * (1.05f - 0.45f * t), Statue.Circle6, q.D(1, 0, 0), One(b), false, 160);
                for (int i = -3; i <= 3; i++) if (i != 2 || !crack) Tooth(f, i * 0.0082f, -0.050f, 0.0640f - 0.0014f * i * i, -0.0135f); if (jaw < 0) return;
                var j = new Seat(f.P(0, -0.030f, 0.006f), way * Turn.Nod(jaw), f.S); L.Add(B(j, 0, -0.0360f, 0.0480f, 0.0200f, 0.0110f, 0.0120f, b, 0.008f)); foreach (float m in new[] { -1f, 1 }) { L.Add(C(j, V(m * 0.0430f, 0.002f, 0.002f), V(m * 0.0370f, -0.0290f, 0.012f), 0.0070f, 0.0085f, b, 0.004f)); L.Add(C(j, V(m * 0.0370f, -0.0290f, 0.012f), V(m * 0.0100f, -0.0350f, 0.052f), 0.0085f, 0.0095f, b, 0.006f)); } for (int i = -3; i <= 3; i++) if (i != -1 || !crack) Tooth(j, i * 0.0078f, -0.0290f, 0.0560f - 0.0016f * i * i, 0.0130f);
            }

            /// <summary>A knight's helmet that something has been digesting: a slit for eyes, breathing holes, a crest, its rim eaten away.</summary>
            public void Helmet(int steel, int dark, Vector3 at, Turn way, float size, float eaten = 0.5f, int trim = -1)
            {
                int b = Bone; float ph = Rnd(0, 6); Vector3 P(float a, float y, float o) { float dome = y > 0.35f ? (float)Sure.Sqrt(Math.Max(0.0006, 1 - Sure.Pow((y - 0.35f) / 0.66f, 2.4))) : 1 - 0.10f * (0.35f - y); float x = Sn(a) * 0.72f * dome, z = Cs(a) * 0.86f * dome; if (z > 0) z += 0.10f * (float)Sure.Pow(Math.Max(0, Cs(a)), 6) * dome; return at + way * V(x * (1 + o), y, z * (1 + o)) * size; }
                float Hem(float a) => -0.95f + eaten * (0.45f + 0.55f * Sn(a * 2 + ph) + 0.28f * Sn(a * 5 + ph * 2)) * 0.62f; S.Sheet(steel, 28, 12, (u, v) => { float a = u * Tau; return P(a, Mathf.Lerp(1.0f, Hem(a), v), 0); }, (u, v) => (b, b, 0), (u, v) => 0.62f + 0.38f * Sn(u * 17 + v * 9)); S.Sheet(dark, 12, 6, (u, v) => { float a = u * Tau; return P(a, Mathf.Lerp(0.9f, Math.Max(-0.7f, Hem(a) - 0.02f), v), -0.07f); }, (u, v) => (b, b, 0));
                foreach (float m in new[] { -1f, 1 }) { float x = m; S.Loft(dark, Curve(5, t => P(x * (0.10f + 0.62f * t), 0.14f + 0.03f * t, 0.012f)), t => new Vector2(0.050f, 0.02f) * size, Statue.Edge4, way.Y, One(b), false); for (int i = 0; i < 4; i++) { float a = m * (0.20f + 0.16f * i); if (Hem(a) < -0.42f) S.Loft(dark, new[] { P(a, -0.16f - 0.02f * i, 0.012f), P(a, -0.36f, 0.012f) }, t => new Vector2(0.026f, 0.02f) * size, Statue.Edge4, way.X, One(b), false); } }
                int t0 = trim < 0 ? steel : trim; S.Loft(t0, Curve(12, t => P(t < 0.5f ? 0 : 3.1416f, t < 0.5f ? 0.02f + 1.0f * Sn(t * 3.1416f) : Mathf.Lerp(1.02f, -0.2f, (t - 0.5f) * 2), 0.03f)), t => new Vector2(0.045f, 0.045f) * size, Statue.Edge4, way.X, One(b), false, 165); S.Loft(t0, Curve(20, t => P((t - 0.5f) * 2.4f, 0.27f, 0.02f)), t => new Vector2(0.05f, 0.03f) * size, Statue.Edge4, way.Y, One(b), false, 165);
            }

            /// <summary>What is left of a chest: a crooked spine and ribs, some of them broken.</summary>
            public void Ribs(int bone, Vector3 at, Turn way, float size, int n = 6, float gone = 0.2f)
            {
                int b = Bone; Vector3 P(float x, float y, float z) => at + way * V(x, y, z) * size; for (int i = 0; i <= n; i++) { float y = 1 - 2f * i / n; Bead(S, bone, P(0.05f * Sn(i * 1.3f), y, -0.55f - 0.12f * (1 - y * y)), 0.115f * size, b, 0.8f); Spike(S, bone, P(0, y, -0.62f), P(0, y - 0.02f, -0.80f), P(0, y - 0.12f, -0.88f), 0.05f * size, b, 2, 5); }
                for (int i = 0; i < n; i++) foreach (float m in new[] { -1f, 1 }) { float x = m, y = 0.90f - 1.7f * i / n, wide = 0.62f + 0.22f * Sn(0.5f + 2.2f * i / n), end = Rnd(0, 1) < gone ? Rnd(0.35f, 0.65f) : 1; Tube(bone, Curve(9, t => { float a = t * end * 2.75f; return P(x * wide * Sn(a), y - 0.30f * t * end, -0.52f - 0.10f * (1 - y * y) + 0.62f * (1 - Cs(a)) * 0.88f); }), t => size * 0.058f * (1.05f - 0.35f * t), 6); }
                Tube(bone, Curve(4, t => P(0, 0.62f - 0.95f * t, 0.62f)), t => size * 0.075f * (1 - 0.4f * t), 6);
            }
            /// <summary>One long bone with its knuckles.</summary>
            public void Bones(int bone, Vector3 a, Vector3 b, float r) => Tube(bone, Curve(10, t => Vector3.Lerp(a, b, t)), t => { float e = Math.Min(t, 1 - t); return r * (e < 0.02f ? 0.75f : e < 0.13f ? 1.75f : 0.92f); }, 8);
            /// <summary>The bones of a hand that still reaches for something. way: z along the fingers, y the back of the hand.</summary>
            public void Fingers(int bone, Vector3 at, Turn way, float size, float curl = 0.6f, float arm = 0.9f)
            {
                Vector3 P(float x, float y, float z) => at + way * V(x, y, z) * size; if (arm > 0) foreach (float m in new[] { -1f, 1 }) Bones(bone, P(m * 0.14f, 0, -0.12f), P(m * 0.18f, -0.05f, -0.12f - arm), 0.075f * size); Knob(bone, P(0, 0, 0), 0.20f * size, 0.6f);
                for (int i = 0; i < 5; i++) { bool thumb = i == 4; float x = thumb ? -0.24f : (i - 1.5f) * 0.145f, len = thumb ? 0.62f : 1 - 0.14f * Math.Abs(i - 1.3f), c = curl * (0.75f + 0.12f * (i * 3 % 5)), sp = thumb ? -0.8f : (i - 1.5f) * 0.22f; Vector3 q = P(x * 0.6f, 0, 0.05f), d = way * V(sp * 0.8f, 0, 1).normalized; for (int j = 0; j < 4; j++) { float l = size * len * (j == 0 ? 0.42f : 0.32f - 0.05f * j), a = c * j * 0.75f; var w = d * Cs(a) - way.Y * Sn(a); var e = q + w * l; Tube(bone, new[] { q, Vector3.Lerp(q, e, 0.18f), Vector3.Lerp(q, e, 0.82f), e }, t => size * 0.062f * (1 - 0.10f * j) * (t < 0.1f || t > 0.9f ? 1.05f : 0.72f), 6); q = e; } }
            }
            /// <summary>A sword that nobody pulled out: from the hilt at at along way.Y.</summary>
            public void Sword(int steel, int grip, Vector3 at, Turn way, float len)
            {
                S.Loft(steel, new[] { at, at + way.Y * len * 0.88f, at + way.Y * len }, t => new Vector2(0.050f * (t < 0.7f ? 1 - 0.25f * t : 0.02f), 0.010f) * len, Statue.Edge4, way.X, On, true, 170); Rod(steel, at - way.X * len * 0.17f, at + way.X * len * 0.17f, 0.022f * len, 0.022f * len, 6); Rod(grip, at, at - way.Y * len * 0.20f, 0.018f * len, 0.018f * len, 6); Knob(steel, at - way.Y * len * 0.225f, 0.032f * len);
            }
            /// <summary>A broken arrow or spear that stuck.</summary>
            public void Arrow(int wood, int feather, Vector3 at, Vector3 way, float len) { way = way.normalized; Rod(wood, at, at + way * len, 0.0065f, 0.0060f, 6); var x = Statue.Unit(Vector3.Cross(way, V(0.2f, 1, 0.1f)), Vector3.right); var y = Vector3.Cross(way, x); foreach (var d in new[] { x, -x, y }) S.Sheet(feather, 1, 2, (u, v) => at + way * (len * (0.72f + 0.26f * v)) + d * (u * 0.024f * (0.5f + v)), (u, v) => (Bone, Bone, 0)); }

            /// <summary>A face that screams through a skin, a sheet or bark: put into a clay body before its cuts. q looks outward; its size is half the face's height.</summary>
            public void Wail(Part p, in Seat q, int dark, float gape = 1, float k = 0.22f, int bone2 = -1, bool eyes = true)
            {
                int b = Bone; var L = p.Lumps; L.Add(B(q, 0, -0.02f, -0.16f, 0.56f, 0.80f, 0.38f, b, k)); L.Add(B(q, 0, -0.70f - 0.08f * gape, 0.10f, 0.22f, 0.14f, 0.15f, b, k)); L.Add(C(q, V(0, 0.26f, 0.20f), V(0, 0.00f, 0.34f), 0.060f, 0.090f, b, 0.08f));
                foreach (float m in new[] { -1f, 1 }) { L.Add(C(q, V(m * 0.05f, 0.36f, 0.20f), V(m * 0.46f, 0.18f, 0.06f), 0.105f, 0.075f, b, 0.09f)); L.Add(C(q, V(m * 0.40f, -0.02f, 0.10f), V(m * 0.20f, -0.10f, 0.22f), 0.105f, 0.060f, b, 0.09f)); L.Add(C(q, V(m * 0.40f, -0.04f, 0.04f), V(m * 0.24f, -0.66f, 0.10f), 0.070f, 0.080f, b, 0.10f)); if (eyes) L.Add(Cut(B(q, m * 0.215f, 0.145f, 0.36f, 0.150f, 0.105f, 0.26f, b, 0, Turn.Roll(m * -0.38f)), 0.05f * q.S)); }
                L.Add(Cut(B(q, 0, -0.36f - 0.03f * gape, 0.36f, 0.150f + 0.03f * gape, 0.130f + 0.150f * gape, 0.30f, b), 0.06f * q.S)); var I = Inside(dark, Math.Max(0.010f, 0.13f * q.S)).Lumps; I.Add(B(q, 0, -0.10f, 0.00f, 0.38f, 0.56f, 0.20f, b));
            }

            /// <summary>Vessels creeping over a body: on gives the surface for a direction (round and up, in radians).</summary>
            public void Vessels(int slot, Func<float, float, Vector3> on, int n, float r, float from = -0.9f, float to = 1.2f, float long_ = 0.9f)
            {
                for (int i = 0; i < n; i++) { float a = i * 2.4f + Rnd(-0.3f, 0.3f), e = Rnd(from, to), da = Rnd(-1, 1) * long_, de = Rnd(-1, 1) * long_ * 0.8f, ph = Rnd(0, 6), th = r * Rnd(0.6f, 1.2f); Vector3 At(float t) => on(a + da * t + 0.16f * Sn(t * 7 + ph), e + de * t + 0.13f * Sn(t * 9 + ph * 2)); Tube(slot, Curve(12, At), t => th * (1.1f - 0.85f * t), 6); float f = Rnd(0.3f, 0.6f); Tube(slot, Curve(7, t => on(a + da * f + 0.16f * Sn(f * 7 + ph) - 0.45f * da * t + 0.10f * Sn(t * 6), e + de * f + 0.13f * Sn(f * 9 + ph * 2) + 0.55f * de * t)), t => th * 0.65f * (1.1f - 0.9f * t), 6); }
            }

            // ---- limbs without bones

            /// <summary>A tentacle, feeler or root of three bones that joins Rig.Tail and so sways, gathers and lashes. suck: the slot of its suckers, or -1.</summary>
            public Vector3[] Limb(int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float thick, float curl, int parent, int suck = -1, float tip = 0.10f, float ringed = 0.05f, int rings = 18)
            {
                way = way.normalized; float ph = Rnd(0, 6); var side = Statue.Unit(Vector3.Cross(way, V(0.13f, 1, 0.21f)), Vector3.right); var line = Curve(10, t => at + way * (len * t) + bend * (len * t * t) + side * (curl * len * 0.20f * Sn(t * 4.6f + ph) * t)).ToArray(); var b = Sculptor.Bones(R, line, 3, parent); var all = new List<int>(R.Tail); all.AddRange(b); R.Tail = all.ToArray(); var on = Chain(parent, b);
                Tube(slot, Curve(rings, t => Line(line, t)), t => thick * (1.04f - (1 - tip) * (float)Sure.Pow(t, 0.85)) * (1 + ringed * Sn(t * 52)), 9, on);
                if (suck >= 0) for (int i = 0; i < 7; i++) for (int m = -1; m <= 1; m += 2) { float t = 0.18f + 0.105f * i, w = thick * (1.04f - (1 - tip) * (float)Sure.Pow(t, 0.85)); var p = Line(line, t); var z = Statue.Unit(Line(line, t + 0.02f) - Line(line, t - 0.02f), Vector3.up); var x = Statue.Unit(Vector3.Cross(z, V(0.05f, 1, 0.02f)), Vector3.right); var dn = Statue.Unit(Vector3.Cross(z, x), Vector3.down); if (dn.y > 0) dn = -dn; var o = (dn + x * (m * 0.55f)).normalized; S.Loft(suck, new[] { p + o * w * 0.80f, p + o * w * 1.18f }, u => Vector2.one * w * (0.38f - 0.12f * u), Statue.Circle6, z, _ => on(t), false, 150); }
                return line;
            }

            // ---- fire

            /// <summary>Tongues of fire from a place along way: broad below, licking, the longest in the middle. bones: what carries them (their Tail bones sway).</summary>
            public void Blaze(int slot, Vector3 at, Vector3 way, float wide, float len, int n, Func<float, (int, int, float)> bones = null, float curl = 0.10f)
            {
                way = way.normalized; var x = Statue.Unit(Vector3.Cross(way, Math.Abs(way.y) < 0.9f ? Vector3.up : Vector3.forward), Vector3.right); var y = Vector3.Cross(x, way); for (int i = 0; i < n; i++) { float a = i * 2.4f, d = (float)Sure.Sqrt((i + 0.3f) / n), l = len * (1.05f - 0.55f * d) * Rnd(0.65f, 1.15f), w = wide * (0.42f - 0.12f * i / n), ph = Rnd(0, 6), c = Rnd(0.7f, 1.4f); var o = at + x * (Sn(a) * d * wide) + y * (Cs(a) * d * wide); S.Loft(slot, Curve(11, t => o + way * (l * t) + x * (Sn(t * 5.4f * c + ph) * curl * len * t - Sn(a) * d * wide * 0.5f * t) + y * (Cs(t * 4.7f * c + ph * 2) * curl * len * t - Cs(a) * d * wide * 0.5f * t)), t => new Vector2(1, 0.62f) * w * (0.35f + 1.25f * t) * (float)Sure.Pow(Math.Max(0.0004, 1 - t), 1.3) * 1.65f, Statue.Circle8, x * Cs(i) + y * Sn(i), bones ?? On, false, 128, 1.1f); }
            }
            /// <summary>Three bones along a line that join Rig.Tail, for hair, flames or a trail.</summary>
            public Func<float, (int, int, float)> Swaying(Vector3 a, Vector3 b, int parent) { var B0 = Sculptor.Bones(R, new[] { a, Vector3.Lerp(a, b, 0.5f), b }, 3, parent); var all = new List<int>(R.Tail); all.AddRange(B0); R.Tail = all.ToArray(); return Chain(parent, B0); }

            // ---- ropes and rags

            public void Rope(int slot, IList<Vector3> at, float r) { Tube(slot, Curve(at.Count * 5, t => Line(at, t)), t => r * (1 + 0.16f * Sn(t * at.Count * 34)), 6); }
            /// <summary>A noose under at with, if bone is given, what still hangs in it.</summary>
            public void Noose(int rope, Vector3 at, float len, float size, int bone = -1, int dark = -1, int rag = -1)
            {
                var e = at - V(0, len, 0); Rope(rope, new[] { at + V(0, 0.01f, 0), at - V(0.004f, len * 0.5f, 0), e }, size * 0.13f); for (int i = 0; i < 4; i++) Knob(rope, e - V(0, size * 0.16f * i, 0), size * 0.24f, 0.55f); var o = e - V(0, size * 1.5f, 0); Tube(rope, Curve(16, t => o + V(Sn(t * Tau) * size * 0.62f, Cs(t * Tau) * size * 0.92f, 0)), t => size * 0.11f, 6); if (bone < 0) return;
                Skull(bone, dark, o + V(0, size * 0.55f, size * 0.15f), Turn.Euler(0.35f, 0.3f, 0.45f), size * 0.62f, 0.5f); Ribs(bone, o - V(0, size * 1.45f, 0), Turn.Euler(0.05f, 0.35f, 0.04f), size * 0.85f, 4, 0.3f); foreach (float m in new[] { -1f, 1 }) { Bones(bone, o + V(m * size * 0.66f, -size * 0.75f, 0), o + V(m * size * 0.80f, -size * 2.2f, size * 0.1f), size * 0.09f); if (m < 0) Bones(bone, o + V(m * size * 0.25f, -size * 2.6f, 0), o + V(m * size * 0.30f, -size * 4.1f, 0.0f), size * 0.10f); } if (rag >= 0) Rag(rag, o - V(0, size * 1.1f, -size * 0.05f), V(size * 1.3f, 0, 0), size * 2.6f, 0.4f);
            }
            /// <summary>A torn piece of cloth hanging from a line: middle, how it lies, how long.</summary>
            public void Rag(int slot, Vector3 mid, Vector3 across, float len, float sway = 0.3f, int bone2 = -1) { int b = Bone, c = bone2 < 0 ? Bone : bone2; float ph = Rnd(0, 6); var o = Statue.Unit(Vector3.Cross(across, Vector3.up), Vector3.forward); S.Sheet(slot, 6, 7, (u, v) => { float tear = 0.62f + 0.38f * Sn(u * 11 + ph) * Sn(u * 23 + ph * 2); return mid + across * ((u - 0.5f) * (1 - 0.25f * v)) - V(0, len * v * tear, 0) + o * (len * (0.10f * Sn(u * 9 + v * 3 + ph) * v + sway * 0.2f * v * v)); }, (u, v) => (b, c, v), (u, v) => 0.55f + 0.45f * Sn(u * 9 + ph) * Sn(u * 9 + ph)); }
        }

        /// <summary>A place's directions from where it looks: z that way, y as near up as it can be.</summary>
        private static Turn SgLook(Vector3 look) { look = Statue.Unit(look, Vector3.forward); var x = Statue.Unit(Vector3.Cross(Math.Abs(look.y) < 0.98f ? Vector3.up : Vector3.back, look), Vector3.right); return new Turn(x, Vector3.Cross(look, x), look); }
        /// <summary>A creature's colours: its picture's, and before them what is known of it.</summary>
        private static Coat SgCoat(Subject s, Read r)
        {
            var c = CoatOf(r, 0x1A1210); var note = Note.Of(s.Name); if (note == null) return c; if (note.Colors.Count > 0) c.Main = note.Colors[0]; if (note.Colors.Count > 1) c.Second = note.Colors[1]; if (note.Colors.Count > 2) c.Third = note.Colors[2]; if (note.Glow.Any && Strong(note.Glow.Color)) { c.Eye = note.Glow; c.Lit = true; } return c;
        }
        /// <summary>A subject for bodies that are asked for by their plan alone.</summary>
        private static Subject SgSome(string name, int seed) => new Subject { Name = name, Seed = seed, Front = SgBlank().F };
        private static Read SgBlank() => new Read(new Flat { W = 2, H = 2, Px = new[] { new Color32(120, 110, 100, 255), new Color32(120, 110, 100, 255), new Color32(120, 110, 100, 255), new Color32(120, 110, 100, 255) } });
        private static int SgRgb(in Swatch w) => w.Color.r << 16 | w.Color.g << 8 | w.Color.b;
        private static Swatch SgMix(in Swatch w, int rgb, float t) => new Swatch { Color = Color32.Lerp(w.Color, SgBench.Hex(rgb), t), Count = 1 };
    }
}
