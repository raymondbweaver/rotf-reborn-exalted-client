using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Gods, demons and bosses with a body of their own. Here is the bench they are made on: a skeleton that FiguresMonsterMoves.cs can move, and what makes a body frightening: wounds, veins, teeth, spittle, thorns,
    // rags, chains, trophies. The creatures themselves are in CreaturesGods<Something>.cs, one function each.
    public static partial class Sculptor
    {
        /// <summary>How somebody stands: heights and places of the joints before he moves. Arms are given for the right side, x away from the body; the left has its own.</summary>
        private sealed class GdPose
        {
            public float Up = 0.455f, HipZ = -0.035f, WaistZ = -0.022f, WaistUp = 0.095f, ChestUp = 0.150f, Fore = 0.045f, Lean = 0.40f, Yaw = -0.06f, Tilt = -0.04f, Scale = 1.02f, B = 1.1f; // hips, waist over them, chest over the waist and how far ahead; B: how broad
            public Vector3 Neck = V(0, 0.088f, 0.026f), Head = V(0, 0.112f, 0.092f); public float Size = 1.12f, Nod = -0.02f, HeadYaw = 0, HeadTilt = -0.03f; // in the chest's own space
            public float Sh = 0.130f, ShY = 0.056f, ShZ = -0.006f, Big = 1.3f, BigL = 0; /* the left hand, if it is of another size */ public Vector3 ER = V(0.085f, -0.165f, -0.055f), HR = V(0, -0.090f, 0.155f), EL = V(0.095f, -0.155f, -0.030f), HL = V(-0.030f, -0.120f, 0.130f), PR = V(-0.55f, -0.65f, 0.25f), PL = V(-0.60f, -0.65f, 0.20f);
            public int Legs = 1; public float Stance = 0.072f, KneeOut = 0.034f, Step = 0.035f, KneeZ = 0.040f; // 0 none, 1 on the soles, 2 on the toes as beasts do
            public float Stride = 0.44f, Hover = 0; public bool Heavy = true, Floats; public Hold Hold = Hold.Claws;
        }

        private sealed class GdBody
        {
            public readonly Statue S = new Statue(); public readonly Rig R; public readonly Kit K = new Kit(); public readonly Forge G; public readonly GdPose P; public readonly Note N; public readonly int Seed; private readonly System.Random random; private readonly List<int> hang = new List<int>();
            public Seat C, H; public Vector3 Hips, Waist, NeckAt, HeadAt; public readonly Vector3[] A = new Vector3[2], E = new Vector3[2], W = new Vector3[2], Palm = new Vector3[2], Thigh = new Vector3[2], Knee = new Vector3[2], Foot = new Vector3[2]; public int Spine, Chest; public float B => P.B; public float Eb => 0.5f + 0.5f * P.B;
            public int Head => R.Head; public int Jaw => R.Jaw; public int Arm(int i) => R.Hands[i * 5]; public int Fore(int i) => R.Hands[i * 5 + 1]; public int Hand(int i) => R.Hands[i * 5 + 2];
            public float BigOf(int i) => i == 1 && P.BigL > 0 ? P.BigL : P.Big;
            public float Rnd(float a, float b) => a + (float)random.NextDouble() * (b - a);

            public GdBody(Subject sub, GdPose p)
            {
                P = p; Seed = sub.Seed; random = new System.Random(sub.Seed * 31 + 5); N = Note.Of(sub.Name); G = Bench(S, K, sub.Front, sub.Name, 0, sub.Seed, true); R = S.Rig = new Rig { Gait = Gait.Fiend, Hold = p.Hold, Stride = p.Stride, Heavy = p.Heavy, Hunched = true, Floats = p.Floats, Hover = p.Hover };
                Hips = V(0, p.Up, p.HipZ); Waist = V(0, p.Up + p.WaistUp, p.WaistZ); var at = V(0, Waist.y + p.ChestUp, p.Fore); C = new Seat(at, Turn.Euler(p.Lean, p.Yaw, p.Tilt), p.Scale); NeckAt = C.P(p.Neck.x, p.Neck.y, p.Neck.z); HeadAt = C.P(p.Head.x, p.Head.y, p.Head.z); H = new Seat(HeadAt, Turn.Euler(p.Nod, p.HeadYaw, p.HeadTilt), p.Size);
                R.Bone(Hips, 0); Spine = R.Bone(Waist, 0); Chest = R.Bone(C.P(0, -0.05f, 0), Spine); R.Spine = new[] { Spine, Chest }; R.Neck = R.Bone(NeckAt, Chest); R.Head = R.Bone(HeadAt, R.Neck); R.Jaw = R.Bone(H.P(0, 0.002f, 0.004f), R.Head); R.Hands = new int[10];
                for (int i = 0; i < 2; i++)
                {
                    float m = i == 0 ? 1 : -1; Vector3 e = i == 0 ? p.ER : p.EL, h = i == 0 ? p.HR : p.HL, q = i == 0 ? p.PR : p.PL; A[i] = C.P(m * p.Sh * p.B, p.ShY - (i == 0 ? 0 : 0.007f), p.ShZ); E[i] = A[i] + M(e, m); W[i] = E[i] + M(h, m); Palm[i] = M(q, m); ArmBones(R, R.Hands, i * 5, Chest, A[i], E[i], W[i], Palm[i], BigOf(i));
                }
                if (p.Legs == 0) return; bool bent = p.Legs == 2; R.Legs = new Leg[2]; float sx = p.Stance * (0.35f + 0.65f * p.B), k = p.Up / 0.455f; for (int i = 0; i < 2; i++) { float m = i == 0 ? 1 : -1; var o = V(0, 0, m * -p.Step); Thigh[i] = V(m * sx, p.Up - 0.018f, -0.010f); Knee[i] = V(m * (sx + p.KneeOut), (bent ? 0.275f : 0.255f) * k, bent ? p.KneeZ + 0.040f : p.KneeZ) + o * 0.5f; Foot[i] = V(m * (sx + p.KneeOut * 0.75f), bent ? 0.125f * k : 0.055f, bent ? -0.075f : -0.026f) + o; int a = R.Bone(Thigh[i], 0), n = R.Bone(Knee[i], a), f = R.Bone(Foot[i], n); R.Legs[i] = new Leg { Hip = a, Knee = n, Foot = f, Home = Foot[i], Pole = V(m * 0.35f, 0, 1), Phase = i * 0.5f, Lift = 1 }; }
            }

            /// <summary>Only the bench, for bodies of another shape: its bones are up to the caller.</summary>
            public GdBody(Subject sub, Rig rig) { P = new GdPose(); Seed = sub.Seed; random = new System.Random(sub.Seed * 31 + 5); N = Note.Of(sub.Name); G = Bench(S, K, sub.Front, sub.Name, 0, sub.Seed, true); R = S.Rig = rig; }

            /// <summary>For bodies without a neck: where the head would be.</summary>
            public void Head_(Vector3 at) { H = new Seat(at, Turn.Euler(0, 0, 0), 1); }
            /// <summary>Lets a second face be made with the same functions, on the breast: until the next call H is there and its jaw does not move.</summary>
            public void Elsewhere(Seat at, Action make) { var was = H; int h = R.Head, j = R.Jaw; H = at; R.Head = R.Jaw = Chest; make(); H = was; R.Head = h; R.Jaw = j; }

            // ---- what things are made of
            public int Of(Stuff s, int rgb, float light = 1, float glow = 0, float size = 1) => K.Of(s, Read.Plain(rgb), light, glow, size);
            /// <summary>A hide of two colours: scales or fur of the first, bare skin and belly of the second.</summary>
            public int Hide(int main, int bare, float light = 1, float size = 1, Stuff s = Stuff.Hide) => HideOf(K, s, Read.Plain(main), Read.Plain(bare).Color, light, size);
            private int black = -1, bone = -1, wet = -1; public int Black => black >= 0 ? black : black = Of(Stuff.Leather, 0x050303, 0.6f); public int Bone => bone >= 0 ? bone : bone = Of(Stuff.Bone, 0xA08E66, 0.85f); public int Wet => wet >= 0 ? wet : wet = Of(Stuff.Slime, 0xB8B49A, 0.9f, 0, 1);
            public Part Clay(int slot, float cell = 0.0105f, Func<Vector3, Vector3, float> tint = null) { var p = S.Add(slot, cell); p.Tint = tint; return p; }

            // ---- the body
            public Part Torso(int slot, float starved, float belly = 0, float cell = 0.0110f, Func<Vector3, Vector3, float> tint = null)
            {
                var t = Clay(slot, cell, tint); Trunk(t, C, Waist, Hips, B, starved, belly, 0, Spine, Chest); float w = 0.40f + 0.60f * B, thick = 1 - 0.40f * starved; t.Lumps.Add(Cone(C.P(0, 0.062f, 0.002f), HeadAt + H.D(0, 0.022f, -0.020f), 0.062f * w * thick, 0.036f * (0.5f + 0.5f * P.Size), Chest, 0.034f, R.Neck));
                foreach (float m in new[] { -1f, 1 }) { t.Lumps.Add(Cone(C.P(m * 0.013f, 0.086f, 0.052f), H.P(m * 0.044f, 0.014f, -0.010f), 0.0085f, 0.0100f, R.Neck, 0.009f)); t.Lumps.Add(Cone(C.P(m * 0.050f * B, 0.092f, -0.020f), H.P(m * 0.034f, 0.020f, -0.040f), 0.0210f * w * thick, 0.0150f, R.Neck, 0.014f)); } t.Lumps.Add(Cone(C.P(0, 0.082f, 0.056f), H.P(0, -0.012f, 0.012f), 0.0085f, 0.0110f, R.Neck, 0.010f)); // sinews and windpipe
                if (P.Legs > 0) t.Lumps.Add(Ball(Hips + V(0, -0.012f, 0), V(0.088f * w, 0.056f, 0.072f), 0, 0.03f)); return t;
            }
            /// <summary>An arm on its own clay and a hand on another, so that hands can be of another colour.</summary>
            public Vector3 Limb(Part arm, Part hand, int claw, int i, float thick, float long_ = 1.1f, int fingers = 4, bool fist = false, float bony = 0.5f) => ArmOf(S, arm, hand, claw, i == 0 ? 1 : -1, A[i], E[i], W[i], Palm[i], thick, BigOf(i), R.Hands, i * 5, fingers, long_, fist, bony);
            public void Legs(Part legs, int claw, float thick, bool hoof = false) { for (int i = 0; i < R.Legs.Length; i++) LegBent(S, legs, claw, i == 0 ? 1 : -1, Thigh[i], Knee[i], Foot[i], R.Legs[i], thick, P.Legs == 2, hoof); }

            /// <summary>Legs in cloth or leather and boots with soles, for those who still dress as people do.</summary>
            public void Boots(int leg, int boot, int trim, float w)
            {
                var l = Clay(leg, 0.0125f); var o = Clay(boot, 0.0100f); o.Rough = 0.0010f; o.RoughSize = 60; for (int i = 0; i < 2; i++)
                {
                    float m = i == 0 ? 1 : -1; Vector3 a = Thigh[i], k = Knee[i], f = Foot[i]; var g = R.Legs[i]; l.Lumps.Add(Cone(a, k, 0.052f * w, 0.033f * w, g.Hip, 0.03f)); l.Lumps.Add(Cone(k, f, 0.032f * w, 0.022f * w, g.Knee, 0.02f)); l.Lumps.Add(Ball(Vector3.Lerp(k, f, 0.30f) - V(0, 0, 0.012f * w), V(0.028f, 0.050f, 0.030f) * w, g.Knee, 0.02f)); var top = Vector3.Lerp(k, f, 0.22f); o.Lumps.Add(Cone(top, f + V(0, 0.01f, 0), 0.0385f * w, 0.0285f * w, g.Knee, 0.012f)); for (int j = 0; j < 3; j++) o.Lumps.Add(Cone(Vector3.Lerp(top, f, 0.35f + 0.2f * j) + V(-0.02f, 0.004f * m, 0.012f), Vector3.Lerp(top, f, 0.38f + 0.2f * j) + V(0.02f, -0.004f * m, 0.012f), 0.0190f * w, 0.0190f * w, g.Knee, 0.006f)); // creases
                    var h = V(f.x, 0.030f, f.z - 0.014f); var t = V(f.x + m * 0.012f, 0.026f, f.z + 0.078f * w); o.Lumps.Add(Ball(h + V(0, 0.006f, 0), V(0.028f, 0.032f, 0.034f) * w, g.Foot, 0.012f)); o.Lumps.Add(Cone(h + V(0, 0.008f, 0.014f), t, 0.0270f * w, 0.0245f * w, g.Foot, 0.014f)); o.Lumps.Add(Cut(Box(V(f.x, -0.045f, f.z), V(0.2f, 0.050f, 0.3f), 0.001f, g.Foot), 0.002f)); S.Loft(Black, new[] { h - V(0, 0.022f, 0.022f), Vector3.Lerp(h, t, 0.45f) - V(-m * 0.002f, 0.022f, 0), t - V(0, 0.019f, -0.020f) }, x => new Vector2((0.026f + 0.008f * x) * w * (x > 0.9f ? 0.7f : 1), 0.0055f), Statue.Square, Vector3.right, One(g.Foot), true, 140); if (trim >= 0) { var ax = Turn.Along(k - f, Vector3.forward); S.Loft(trim, Curve(16, x => top + ax * V(Sn(x * Tau) * 0.041f * w, 0, Cs(x * Tau) * 0.041f * w)), x => new Vector2(0.0045f, 0.0075f), Statue.Circle6, ax.Y, One(g.Knee), false, 175); S.Loft(trim, Curve(10, x => f + V(Sn(x * Tau) * 0.030f * w, 0.006f, Cs(x * Tau) * 0.030f * w + 0.004f)), x => Vector2.one * 0.0042f, Statue.Circle6, Vector3.up, One(g.Foot), false, 170); }
                }
            }

            // ---- what has been done to it
            /// <summary>Takes the skin off a place: what lies under it is of another stuff and a little deeper. Call it when all of the part's clay is there.</summary>
            public Part Flay(Part from, int raw, Lump where, float deep = 0.004f, bool cut = true) => GdFlay(S, from, raw, where, deep, cut);
            /// <summary>A line drawn over a surface, pressed onto it from a side: veins, scars, stitches, ropes.</summary>
            public List<Vector3> Along(Part on, Vector3 a, Vector3 b, Vector3 way, int n, float wander, float off) { on.Ready(); var o = new List<Vector3>(); var side = Statue.Unit(Vector3.Cross(b - a, way), Vector3.right); float p = Rnd(0, 6), q = Rnd(3.5f, 6.5f); way = way.normalized; for (int i = 0; i <= n; i++) { float t = i / (float)n; var c = Vector3.Lerp(a, b, t) + side * (wander * (Sn(t * q + p) + 0.5f * Sn(t * q * 2.3f + p))); if (Onto(on, c - way * 0.14f, way, 0.30f, out var at, out var nn)) o.Add(at + nn * off); } return o; }
            public void Vein(Part on, int slot, Vector3 a, Vector3 b, Vector3 way, float r, int bone, float wander = 0.010f) { var k = Along(on, a, b, way, 10, wander, r * 0.25f); if (k.Count < 4) return; var l = Curve(26, t => Line(k, t)); S.Loft(slot, l, t => Vector2.one * r * (1.1f - 0.75f * t), Statue.Circle6, Vector3.right, One(bone), false, 150); }
            /// <summary>A wound sewn shut with cord.</summary>
            public void Stitch(Part on, int slot, Vector3 a, Vector3 b, Vector3 way, int n, float wide, int bone) { var l = Along(on, a, b, way, n, 0.002f, 0.001f); for (int i = 0; i + 1 < l.Count; i++) { var d = (l[i + 1] - l[i]).normalized; var x = Statue.Unit(Vector3.Cross(d, way), Vector3.right); float k = Rnd(0.8f, 1.2f); S.Loft(slot, new[] { l[i] - x * wide * k + way * 0.004f, l[i] - x * wide * 0.5f - way * 0.0025f, l[i] + x * wide * 0.5f + d * 0.003f - way * 0.0025f, l[i] + x * wide * k + d * 0.004f + way * 0.004f }, t => Vector2.one * 0.0022f, Statue.Edge4, Vector3.up, One(bone), false, 150); } if (l.Count > 2) S.Loft(Black, l, t => Vector2.one * 0.0026f, Statue.Edge4, Vector3.up, One(bone), false, 90); }
            /// <summary>Thorns that grow out of a surface along a line; lean: which way they are bent.</summary>
            public void Thorns(Part on, int slot, Vector3 a, Vector3 b, Vector3 way, int n, Func<float, float> len, float r, Vector3 lean, int bone, float jitter = 0.006f, float ridges = 0) { on.Ready(); way = way.normalized; for (int i = 0; i < n; i++) { float t = n < 2 ? 0.5f : i / (n - 1f); var c = Vector3.Lerp(a, b, t) + V(Rnd(-1, 1), Rnd(-1, 1), Rnd(-1, 1)) * jitter; if (!Onto(on, c - way * 0.16f, way, 0.32f, out var at, out var o)) continue; float l = len(t) * Rnd(0.8f, 1.15f); Spike(S, slot, at - o * r * 0.6f, at + o * l * 0.55f, at + o * l * 0.8f + lean * l, r * (0.55f + 0.45f * Math.Min(1, l / Math.Max(0.001f, len(0.5f)))), bone, 6, 7, ridges); } }
            /// <summary>Shaggy hair along a limb or a trunk: tufts that stand off the surface and hang; fall: how much they hang.</summary>
            public void Shag(Part on, int slot, Vector3 a, Vector3 b, float reach, int n, float len, float r, int bone, float fall = 0.8f, Func<Vector3, bool> keep = null)
            {
                on.Ready(); var ax = Statue.Unit(b - a, Vector3.up); var x = Statue.Unit(Vector3.Cross(ax, Math.Abs(ax.z) < 0.9f ? Vector3.forward : Vector3.up), Vector3.right); var z = Vector3.Cross(ax, x); int from = S.Corners.Count; for (int i = 0; i < n; i++) { float an = i * 2.39996f + Rnd(-0.3f, 0.3f), t = (i + Rnd(0, 1)) / n; var c = Vector3.Lerp(a, b, t); var o = x * Cs(an) + z * Sn(an); if (!Onto(on, c + o * reach, -o, reach, out var at, out var nn) || keep != null && !keep(at)) continue; float l = len * Rnd(0.6f, 1.15f); var d = (nn * 0.55f - V(0, fall, 0) + ax * 0.35f + V(Rnd(-0.25f, 0.25f), 0, Rnd(-0.25f, 0.25f))).normalized; Spike(S, slot, at - nn * r * 0.7f, at + (nn * 0.7f + d * 0.5f).normalized * l * 0.5f, at + d * l + nn * l * 0.12f, r * Rnd(0.75f, 1.2f), bone, 2, 4); }
                for (int i = from; i < S.Corners.Count; i++) { var q = S.Corners[i]; q.Shade = 128; q.Edge = 150; S.Corners[i] = q; }
            }
            /// <summary>Boils, warts, barnacles and the like, strewn over a place.</summary>
            public void Boils(Part on, int slot, Vector3 mid, float spread, Vector3 way, int n, float r, int bone) { on.Ready(); way = way.normalized; for (int i = 0; i < n; i++) { var c = mid + V(Rnd(-1, 1), Rnd(-1, 1), Rnd(-1, 1)) * spread; if (Onto(on, c - way * 0.16f, way, 0.32f, out var at, out var o)) { float q = r * Rnd(0.45f, 1.2f); Stud(slot, at + o * q * 0.2f, q, bone, 0.85f); } } }
            /// <summary>Bare ribs of one side, bent round the chest; which: from the top.</summary>
            public void Ribs(int slot, float m, int from, int to, float r = 0.0062f, float open = 0) { for (int i = from; i < to; i++) { float y = 0.040f - 0.026f * i, w = i < 4 ? 1 : 1 - 0.07f * (i - 3); int k = i; S.Loft(slot, Curve(12, t => { float a = 0.15f + t * (2.85f - open); return C.P(m * Sn(a) * 0.110f * B * w, y + 0.014f - 0.046f * t * (1 + 0.1f * k), -Cs(a) * 0.083f * Eb * w); }), t => new Vector2(r, r * 0.72f) * (1.05f - 0.25f * t), Statue.Circle6, Vector3.up, One(Chest), false, 165); } }

            // ---- mouths and eyes, in the head's own space
            /// <summary>The line on which a row of teeth stands, from one corner of the mouth (-1) round the front (0) to the other.</summary>
            public Func<float, Vector3> Arch(float y, float z0, float deep, float wide, float curve = 0) => t => { float a = t * 1.50f; return V(Sn(a) * wide, y + curve * (1 - Cs(a)), z0 + Cs(a) * deep); };
            public void Teeth(int slot, Func<float, Vector3> arch, int n, Func<float, float> len, float r, bool up, int bone, float flare = 0.15f, float wild = 0.35f) { float s = H.S; for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n * 2 - 1 + Rnd(-0.3f, 0.3f) / n; var p = arch(t); var o = V(p.x, 0, 0.02f).normalized; float l = len(Math.Abs(t)) * Rnd(1 - wild, 1 + wild * 0.6f), y = up ? 1 : -1, k = r * (0.75f + 0.30f * Math.Min(2.2f, l / 0.013f)); var d = V(o.x * flare + Rnd(-0.12f, 0.12f), y, o.z * flare); Spike(S, slot, H.P(p.x - d.x * l * 0.15f, p.y - y * l * 0.18f, p.z - d.z * l * 0.15f), H.P(p.x + d.x * l * 0.7f, p.y + y * l * 0.5f, p.z + d.z * l * 0.7f), H.P(p.x + d.x * l * 0.6f, p.y + y * l, p.z + d.z * l * 0.35f), k * s, bone, 4, 6); } }
            public void Gums(int slot, Func<float, Vector3> arch, float r, int bone) => S.Loft(slot, Curve(16, t => { var p = arch(t * 2 - 1); return H.P(p.x, p.y, p.z); }), t => Vector2.one * r * H.S, Statue.Circle6, Vector3.up, One(bone), false, 130);
            public void Tongue(int slot, Vector3 a, Vector3 b, Vector3 c, float wide, bool fork = false) { int j = Jaw; Vector3 At(float t) { var p = (1 - t) * (1 - t) * a + 2 * t * (1 - t) * b + t * t * c; return H.P(p.x, p.y, p.z); } S.Loft(slot, Curve(9, At), t => new Vector2(wide * (1.08f - (fork ? 0.62f : 0.80f) * t * t), wide * 0.36f * (1.05f - 0.6f * t)) * H.S, Statue.Circle8, H.D(1, 0, 0), One(j), false, 120); if (fork) foreach (float m in new[] { -1f, 1 }) { var d = (At(1) - At(0.9f)).normalized; S.Loft(slot, Curve(4, t => At(1) + d * (0.026f * t * H.S) + H.D(m * 0.013f * t * t + m * 0.002f, 0.006f * t * t, 0) * H.S), t => Vector2.one * wide * 0.26f * (1.05f - t) * H.S, Statue.Circle6, H.D(1, 0, 0), One(j), false, 120); } }
            /// <summary>Spittle between the jaws; it stretches with them.</summary>
            public void Drool(Func<float, Vector3> up, Func<float, Vector3> low, int n, int slot = -1) { if (slot < 0) slot = Wet; for (int i = 0; i < n; i++) { float t = Rnd(-0.85f, 0.85f), q = t + Rnd(-0.15f, 0.15f); Vector3 a = up(t), b = low(q); bool hangs = i % 3 == 2; Vector3 A0 = H.P(a.x, a.y - 0.004f, a.z), B0 = hangs ? H.P(b.x, b.y - 0.012f, b.z + 0.010f) + V(0, -Rnd(0.02f, 0.06f), 0) : H.P(b.x, b.y + 0.004f, b.z); if (hangs) A0 = H.P(b.x, b.y - 0.006f, b.z + 0.008f); int h = hangs ? Jaw : Head, j = Jaw; S.Loft(slot, Curve(6, v => Vector3.Lerp(A0, B0, v) + V(0, 0, 0.004f * Sn(v * 3.1f))), v => Vector2.one * (hangs ? 0.0008f + 0.0018f * v * v : 0.0016f - 0.0022f * v * (1 - v) * 2) * H.S, Statue.Circle6, Vector3.right, v => (h, j, v), false, 120); } }
            /// <summary>An eye deep in a black hole. look: against the head's own direction.</summary>
            public void Eye(int slot, Vector3 at, float r, Vector3 look, float slant = 0, bool hole = true) { if (hole) Knob(S, Black, H.P(at.x, at.y, at.z - r * 0.9f), r * 1.55f * H.S, 1.6f, 0.85f, Head); Orb(S, slot, H.P(at.x, at.y, at.z), r * H.S, H.D(look.x, look.y, look.z), H.D(slant, 1, 0), Head); }
            public void Horn(int slot, Vector3 a, Vector3 b, Vector3 c, float r, float ridges = 7, int bone = -1) => Spike(S, slot, H.P(a.x, a.y, a.z), H.P(b.x, b.y, b.z), H.P(c.x, c.y, c.z), r * H.S, bone < 0 ? Head : bone, 16, 9, ridges);

            /// <summary>A small cube, for what falls into pieces.</summary>
            public void Bit(int slot, Vector3 at, float r, Turn t, int bone) => S.Loft(slot, new[] { at - t.Y * r, at + t.Y * r }, x => Vector2.one * r, Statue.Square, t.X, One(bone), true, 190);
            /// <summary>A pharaoh's headcloth in stripes, its band and the snake on the brow; in the head's own space.</summary>
            public void Nemes(int gold, int cloth, int glow, float wide = 1)
            {
                Seat f = H; int h = Head, nk = R.Neck; for (int i = 0; i < 17; i++) { float a0 = 1.00f + i * 0.262f; S.Sheet(i % 2 == 0 ? gold : cloth, 1, 8, (u, v) => { float a = a0 + 0.262f * u, w = (0.0580f + 0.032f * Sn(v * 2.0f) + (v > 0.4f ? 0.014f * (v - 0.4f) : 0)) * wide; bool side = Math.Abs(a - 3.1416f) > 0.9f; return f.P(Sn(a) * w, 0.096f - (side ? 0.170f : 0.150f) * v, Cs(a) * (0.064f + 0.012f * v) - 0.008f + (side ? 0.032f * v : 0)); }, (u, v) => (h, nk, v * 0.55f), (u, v) => 0.8f + 0.2f * v); }
                for (int i = 0; i < 9; i++) { float a = i * 0.7f; S.Sheet(cloth, 2, 2, (u, v) => { float aa = a + 0.7f * u, w = 0.056f * wide * (1 - v); return f.P(Sn(aa) * w, 0.096f + 0.026f * (float)Math.Sqrt(v), Cs(aa) * w * 1.1f - 0.010f); }, (u, v) => (h, h, 0)); } S.Loft(gold, Curve(20, x => { float a = -1.3f + x * 2.6f; return f.P(Sn(a) * 0.0540f * wide, 0.0840f + 0.004f * Cs(a), Cs(a) * 0.0600f - 0.002f); }), x => new Vector2(0.004f, 0.0095f) * f.S, Statue.Square, Vector3.up, One(h), true, 180);
                S.Loft(gold, Curve(10, t => f.P(0, 0.088f + 0.045f * Sn(t * 2.2f), 0.060f + 0.018f * Sn(t * 4.4f))), t => new Vector2(0.0085f * (0.6f + 0.8f * Sn(t * 2.8f)), 0.0040f) * f.S, Statue.Circle6, Vector3.right, One(h), false, 180); Stud(glow, f.P(0, 0.124f, 0.066f), 0.0050f * f.S, h);
            }

            // ---- what hangs on it
            /// <summary>Its own bone for something that swings; parent: what it hangs on.</summary>
            public int Hang(Vector3 at, int parent) { int b = R.Bone(at, parent); hang.Add(b); return b; }
            /// <summary>Old cloth: top is its upper rim, way where it stands off to, len how long at a place along it, rag how torn its end is.</summary>
            public void Drape(int slot, Func<float, Vector3> top, Func<float, Vector3> way, Func<float, float> len, int nu, int nv, float pleats, float deep, float flare, float rag, Func<float, float, (int, int, float)> bones, float dark = 0.45f)
            {
                var tear = new float[nu + 1]; for (int i = 0; i <= nu; i++) tear[i] = Rnd(0, 1); float ph = Rnd(0, 6); float Fold(float u) => Sn(u * pleats * Tau + ph) * 0.65f + Sn(u * pleats * 1.63f * Tau + ph * 2) * 0.35f; S.Sheet(slot, nu, nv, (u, v) => { float x = u * nu; int i = Math.Min(nu - 1, (int)x); float l = len(u) * (1 - rag * Mathf.Lerp(tear[i], tear[i + 1], x - i) * v * v), f = Fold(u); var o = way(u); return top(u) + o * (flare * v * v + deep * f * (0.25f + v) + 0.012f * Sn(v * 5 + ph + u * 9) * v) - V(0, l * v, 0); }, bones, (u, v) => dark + (1 - dark) * (0.5f + 0.5f * Fold(u)) * (1 - 0.25f * v));
            }
            /// <summary>Cloth round the hips that goes with the legs: from one angle to another, 0 before, pi behind.</summary>
            public void Skirt(int slot, float from, float to, float rx, float rz, float y, float len, float flare, float rag, int nu = 12, float pleats = 3, float deep = 0.010f) { int R0 = R.Legs.Length > 0 ? R.Legs[0].Hip : 0, L0 = R.Legs.Length > 0 ? R.Legs[1].Hip : 0; float A0(float u) => Mathf.Lerp(from, to, u); Drape(slot, u => V(Sn(A0(u)) * rx, y, Hips.z + Cs(A0(u)) * rz), u => V(Sn(A0(u)), 0, Cs(A0(u))), u => len, nu, 9, pleats, deep, flare, rag, (u, v) => { float s = Sn(A0(u)); int leg = s > 0 ? R0 : L0; return (0, leg, Mathf.Clamp01(v * 1.1f) * Smooth(0.0f, 0.45f, Math.Abs(s)) * 0.85f); }); }
            /// <summary>A cloak of three bones from the shoulders.</summary>
            public void Cape(int slot, float wide, float len, float flare, float rag, float y = 0.092f, float z = -0.074f, int nu = 16, float pleats = 3.5f, float deep = 0.016f)
            {
                var a = C.P(0, y, z); int a0 = R.Extra = R.Bone(a, Chest), b0 = R.Bone(a + V(0, -0.33f * len, -0.06f), a0), c0 = R.Bone(a + V(0, -0.66f * len, -0.09f), b0), ch = Chest; Drape(slot, u => { float x = u * 2 - 1; return C.P(x * wide, y - 0.020f * x * x, z + 0.070f * x * x); }, u => V((u - 0.5f) * 0.9f, 0, -1).normalized, u => len * (1 - 0.10f * Math.Abs(u * 2 - 1)), nu, 16, pleats, deep, flare, rag, (u, v) => v < 0.30f ? (ch, a0, v / 0.30f) : v < 0.62f ? (a0, b0, (v - 0.30f) / 0.32f) : (b0, c0, (v - 0.62f) / 0.38f));
            }
            /// <summary>A tail of mist or rags instead of legs, on bones of its own, and strips of a shroud round it. first, second: its stuffs by turns.</summary>
            public void Shroud(int first, int second, int n, float len, float wide, Vector3 end, float rag = 0.7f, float spread = 1)
            {
                var line = new List<Vector3> { Hips + V(0, 0.03f, 0), Vector3.Lerp(Hips, end, 0.30f) + V(end.x * -0.4f, 0, 0.01f), Vector3.Lerp(Hips, end, 0.62f) + V(end.x * -0.3f, -0.02f, 0), end }; R.Tail = Bones(R, line, 4, 0); var T = R.Tail; for (int i = 0; i < n; i++)
                {
                    float a = i * Tau / n + 0.2f, l = len * Rnd(0.70f, 1.05f), half = wide * Rnd(0.7f, 1.2f), tear = Rnd(0, 6), pull = Rnd(0.2f, 0.9f); var o = V(Sn(a), 0, Cs(a) * 0.78f); var side = V(Cs(a), 0, -Sn(a)); var top = Waist + V(0, 0.05f, 0); S.Sheet(i % 3 == 1 ? second : first, 3, 11, (u, v) => { var q = Line(line, v * 0.98f * l / len); float t = v * l / len, w = (0.074f + 0.055f * Sn(v * 2.2f) * spread) * (1 - 0.55f * v * v), y = Mathf.Lerp(top.y, end.y, t); float rip = v > 0.99f ? 0.05f * Sn(u * 17 + tear) : 0; return V(q.x * v, y + rip, Mathf.Lerp(top.z, q.z, v)) + o * (w + 0.016f * Sn(v * 8 + tear)) + side * ((u - 0.5f) * 2 * half * (1.05f - pull * v * v)) + V(0.03f * Sn(v * 5 + tear) * v, 0, 0.02f * Cs(v * 6 + tear) * v); }, (u, v) => v < 0.2f ? (Spine, 0, v * 5) : v < 0.45f ? (0, T[0], (v - 0.2f) * 4) : v < 0.7f ? (T[0], T[1], (v - 0.45f) * 4) : (T[1], T[2], (v - 0.7f) * 3.3f), (u, v) => 0.62f + 0.38f * Sn(u * 3.1f));
                }
            }
            public void Chain(int slot, Vector3 a, Vector3 b, float sag, float link, int bone, int bone2 = -1) { float len = (b - a).magnitude + sag * 1.5f; int n = Math.Max(3, (int)(len / (link * 2.1f))); ChainOf(S, slot, t => Vector3.Lerp(a, b, t) - V(0, sag * 4 * t * (1 - t), 0), n, link, t => (bone, bone2 < 0 ? bone : bone2, t)); }
            /// <summary>A skull on a chain, or on none.</summary>
            public void Trophy(int chain, Vector3 at, int parent, float drop, float size, int skull = -1) { int h = Hang(at, parent); if (drop > 0.01f) ChainOf(S, chain, t => at - V(0, drop * t, 0), Math.Max(2, (int)(drop / 0.017f)), 0.0080f, One(h)); Death(S, skull < 0 ? Bone : skull, Black, at - V(0, drop + size * 0.70f, -0.004f), size, 1.6f, false, h); }

            // ---- armour of single plates, and what is held
            /// <summary>One plate bent round an axis: at is the middle of its upper rim, t.Y the axis (it runs down it), angles from t.Z; dome: how far its top closes; its lower rim is beaded with trim.</summary>
            public void Lame(int slot, int trim, Vector3 at, Turn t, float rx, float rz, float from, float to, float len, float flare, float dome, int bone, int nu = 14, float rim = 0.0034f, float point = 0)
            {
                Vector3 P(float u, float v) { float a = Mathf.Lerp(from, to, u), k = Mathf.Lerp(1 - dome, 1, (float)Math.Sqrt(v)) * (1 + flare * v), c = 1 - Math.Abs(u * 2 - 1); return at + t * V(Sn(a) * rx * k, -len * v * (1 + point * c), Cs(a) * rz * k); }
                nu = Math.Max(5, nu * 3 / 4); S.Sheet(slot, nu, 3, P, (u, v) => (bone, bone, 0), (u, v) => 0.65f + 0.35f * v); if (trim >= 0) S.Loft(trim, Curve(nu, u => P(u, 1)), x => Vector2.one * rim, Statue.Edge4, t.Y, One(bone), false, 200);
            }
            /// <summary>A shoulder of plates, one under the other down the arm, with rivets.</summary>
            public void Pauldron(int i, int slot, int trim, float size, int n, float flare = 0.10f, int rivet = -1)
            {
                float m = i == 0 ? 1 : -1; int u = Arm(i); var down = (E[i] - A[i]).normalized; for (int j = 0; j < n; j++) { float q = j / (float)n; var y = Statue.Unit(V(m * (0.62f - 0.30f * q), 0.80f, -0.05f) * (1 - 0.55f * q) - down * 0.55f * q, Vector3.up); var t = Turn.Along(y, V(m, -0.3f, 0)); float r = size * (1 - 0.13f * j); var at = A[i] + V(m * 0.004f, 0.034f * size / 0.066f, 0) + down * (0.024f * j) + V(m * 0.010f, 0, 0) * j; Lame(slot, trim, at, t, r * 1.10f, r, -2.25f, 2.25f, size * (j == 0 ? 0.80f : 0.55f), flare, j == 0 ? 0.80f : 0.24f, u, 16); if (rivet >= 0) for (int k = 0; k < 5; k++) { float a = -1.5f + 0.75f * k; Stud(rivet, at + t * V(Sn(a) * r * 1.07f, -size * (j == 0 ? 0.66f : 0.42f), Cs(a) * r * 1.0f), 0.0042f, u); } }
            }
            public void Vambrace(int i, int slot, int trim, float r, int fins = 3, int spike = -1)
            {
                Vector3 e = E[i], w = W[i]; int f = Fore(i); float m = i == 0 ? 1 : -1; var t = Turn.Along(e - w, V(m, 0.5f, 0)); for (int j = 0; j < fins; j++) { float q = j / (float)fins; Lame(slot, trim, Vector3.Lerp(e, w, 0.08f + 0.84f * q), t, r * (1.12f - 0.22f * q), r * (1.12f - 0.22f * q), -2.9f, 2.9f, (e - w).magnitude * 0.92f / fins, 0.14f, 0.10f, f, 14, 0.0028f, 0.12f); if (spike >= 0) { var o = t.Z; var at = Vector3.Lerp(e, w, 0.20f + 0.80f * q) + o * r; Spike(S, spike, at, at + o * 0.022f - t.Y * -0.004f, at + o * 0.036f + t.Y * 0.034f, 0.0085f, f, 5, 6); } }
            }
            public void Greave(int i, int slot, int trim, float r, int spike = -1)
            {
                Vector3 k = Knee[i], f = Foot[i]; int kn = R.Legs[i].Knee, ft = R.Legs[i].Foot, hp = R.Legs[i].Hip; float m = i == 0 ? 1 : -1; var t = Turn.Along(k - f, Vector3.forward); Lame(slot, trim, Vector3.Lerp(k, f, 0.10f), t, r * 1.05f, r * 1.12f, -2.9f, 2.9f, (k - f).magnitude * 0.80f, -0.18f, 0.12f, kn, 16, 0.0030f, 0.05f); for (int j = 0; j < 3; j++) Lame(slot, trim, k + V(0, 0.034f - 0.020f * j, 0.004f), t, r * (0.95f + 0.05f * j), r * (1.10f + 0.06f * j), -1.7f, 1.7f, 0.030f, 0.10f, j == 0 ? 0.6f : 0.15f, kn, 10, 0.0026f, 0.3f); if (spike >= 0) Spike(S, spike, k + V(0, 0.006f, r), k + V(0, 0.030f, r + 0.034f), k + V(0, 0.072f, r + 0.040f), 0.0125f, kn, 6, 7);
                var a = Turn.Along(V(0, 0.55f, -1), Vector3.up); for (int j = 0; j < 4; j++) Lame(slot, trim, V(f.x + m * 0.006f, 0.046f - 0.008f * j, f.z + 0.006f + 0.024f * j), Turn.Along(V(0, 0.35f, -1), Vector3.up), 0.036f - 0.002f * j, 0.030f - 0.002f * j, -1.75f, 1.75f, 0.034f, 0.05f, 0.05f, ft, 10, 0.0024f, 0.15f); Vector3 h = Thigh[i]; var u = Turn.Along(h - k, V(m * 0.6f, 0, 1)); for (int j = 0; j < 2; j++) Lame(slot, trim, Vector3.Lerp(h, k, 0.18f + 0.30f * j), u, r * (1.55f - 0.18f * j), r * (1.60f - 0.18f * j), -1.7f, 1.7f, (h - k).magnitude * 0.36f, -0.06f, 0.06f, hp, 12, 0.0030f, 0.10f);
            }
            /// <summary>Plates round the belly and over the hips.</summary>
            public void Fauld(int slot, int trim, float r, int n = 4, int tassets = 6)
            {
                for (int j = 0; j < n; j++) { float q = j / (float)n; var p = Vector3.Lerp(C.P(0, -0.070f, 0), Hips + V(0, 0.070f, 0), q); Lame(slot, trim, p + V(0, 0.018f, 0), Turn.Nod(P.Lean * 0.5f * (1 - q)), r * 1.12f, r * 0.98f, -3.1416f, 3.1416f, 0.042f, 0.08f, 0.06f, q < 0.4f ? Chest : Spine, 24, 0.0028f); }
                for (int j = 0; j < tassets; j++) { float a = (j + 0.5f) * Tau / tassets, s = Sn(a); int leg = R.Legs.Length == 0 ? 0 : s > 0 ? R.Legs[0].Hip : R.Legs[1].Hip; var t = Turn.Euler(-0.20f * Cs(a), 0, 0.20f * s) * Turn.Yaw(a); for (int k = 0; k < 2; k++) Lame(slot, trim, Hips + V(s * r * 0.35f, 0.066f - 0.044f * k, Cs(a) * r * 0.30f), t, r * (0.86f + 0.05f * k), r * (0.86f + 0.05f * k), -Tau * 0.42f / tassets, Tau * 0.42f / tassets, 0.066f, 0.10f, 0.02f, Math.Abs(s) > 0.35f ? leg : 0, 6, 0.0028f, 0.35f); }
            }
            /// <summary>A breastplate; ribs: ridges like bones, else one keel.</summary>
            public Part Cuirass(int slot, float grow = 1, bool ribs = true, bool flat = false)
            {
                float b = B, e = Eb; var p = Clay(slot, 0.0088f); p.Dear = true; var L = p.Lumps; Seat f = C; L.Add(B_(0, 0.006f, 0.000f, 0.120f * b * grow, 0.116f, 0.096f * e * grow)); if (flat) L.Add(Ball(f.P(0, 0.030f, 0.036f * e * grow), V(0.104f * b, 0.066f, 0.062f * e) * f.S, Chest, 0.030f, f.T)); foreach (float m in new[] { -1f, 1 }) { if (!flat) L.Add(Ball(f.P(m * 0.052f * b, 0.034f, 0.056f * e * grow), V(0.060f * b, 0.044f, 0.042f * e) * f.S, Chest, 0.006f, f.T * Turn.Roll(m * 0.28f))); L.Add(Ball(f.P(m * 0.058f * b, 0.040f, -0.058f * e), V(0.056f * b, 0.052f, 0.038f * e) * f.S, Chest, 0.012f, f.T)); if (ribs) for (int i = 0; i < 4; i++) { L.Add(Cone(f.P(m * 0.004f, -0.018f - 0.021f * i, 0.100f * e * grow - 0.003f * i), f.P(m * 0.070f * b, -0.004f - 0.024f * i, 0.076f * e * grow), 0.0070f, 0.0062f, Chest, 0.004f)); L.Add(Cone(f.P(m * 0.070f * b, -0.004f - 0.024f * i, 0.076f * e * grow), f.P(m * 0.114f * b * grow, 0.012f - 0.024f * i, 0.018f), 0.0062f, 0.0045f, Chest, 0.004f)); } }
                L.Add(Cone(f.P(0, 0.078f, 0.090f * e * grow), f.P(0, -0.105f, 0.090f * e * grow), 0.0085f, 0.0060f, Chest, 0.006f)); L.Add(Cut(Box(f.P(0, -0.182f, 0), V(0.3f, 0.080f, 0.3f), 0.01f, Chest, 0, f.T), 0.003f)); L.Add(Cut(Ball(f.P(0, 0.126f, 0.050f), V(0.058f, 0.044f, 0.080f), Chest, 0, f.T), 0.004f)); foreach (float m in new[] { -1f, 1 }) L.Add(Cut(Ball(f.P(m * 0.150f * b * grow, 0.046f, 0), V(0.046f, 0.062f, 0.070f), Chest, 0, f.T), 0.004f)); return p;
                Lump B_(float x, float y, float z, float rx, float ry, float rz) => Ball(f.P(x, y, z), V(rx, ry, rz) * f.S, Chest, 0.02f, f.T);
            }
            public void Gorget(int slot, int trim, int n = 3, float r = 0.066f) { for (int j = 0; j < n; j++) Lame(slot, trim, C.P(0, 0.118f - 0.017f * j, 0.014f - 0.002f * j), C.T * Turn.Nod(-0.25f), r * (0.86f + 0.16f * j) * Eb, r * (0.84f + 0.15f * j) * Eb, -3.1416f, 3.1416f, 0.030f, 0.12f, 0.02f, Chest, 22, 0.0030f, 0.2f); }
            /// <summary>Places on what is held in a hand: l along it, o across it, z out of its flat side. d and across: where it points, in the world.</summary>
            public Func<float, float, float, Vector3> Grip(int i, Vector3 d, Vector3 across, out Vector3 flat) { var g = W[i] + (W[i] - E[i]).normalized * (0.030f * BigOf(i) / 1.2f) + M(P.PR, i == 0 ? 1 : -1).normalized * 0.006f; d = d.normalized; var x = Statue.Unit(across - d * Vector3.Dot(across, d), Vector3.right); var z = Vector3.Cross(d, x); flat = z; return (l, o, k) => g + d * l + x * o + z * k; }
            public void Haft(int slot, Func<float, float, float, Vector3> at, float a, float b, float r, int bone, float knots = 0) => S.Loft(slot, Curve(12, t => at(Mathf.Lerp(a, b, t), 0, 0)), t => Vector2.one * r * (1 + knots * Sn(t * 40)), Statue.Circle8, Vector3.right, One(bone), false, 145);
            public void Edge(int slot, Func<float, float, float, Vector3> at, Vector3 flat, (float, float)[] rim, float thick, int bone) => Blade(S, slot, (l, o) => at(l, o, 0), flat, rim, 1, thick, bone);
            /// <summary>A crown that lost its head.</summary>
            public void Crown(int gold, int gem, Vector3 at, Turn t, float r, float high, int n, int bone) { S.Loft(gold, Curve(20, x => at + t * V(Sn(x * Tau) * r, 0, Cs(x * Tau) * r)), x => new Vector2(r * 0.10f, r * 0.24f), Statue.Square, t.Y, One(bone), true, 175); for (int i = 0; i < n; i++) { float a = i * Tau / n; var o = t * V(Sn(a), 0, Cs(a)); float l = high * (i % 2 == 0 ? 1 : 0.62f); Spike(S, gold, at + o * r + t.Y * r * 0.1f, at + o * r * 1.06f + t.Y * l * 0.6f, at + o * r * 1.18f + t.Y * l, r * 0.20f, bone, 3, 4); if (gem >= 0 && i % 2 == 0) Stud(gem, at + o * r * 1.10f, r * 0.13f, bone); } }
            /// <summary>A rivet, a boil, a pearl: few corners, for there are many.</summary>
            public void Stud(int slot, Vector3 at, float r, int bone, float high = 1) => S.Loft(slot, Curve(4, t => at + V(0, r * high * (2 * t - 1), 0)), t => Vector2.one * r * Math.Max(0.12f, Bead(t)), Statue.Circle6, Vector3.right, One(bone), false, 160);
            public Statue Done(float high, float wide, int clay = 15000) { if (Environment.GetEnvironmentVariable("GDLOG") != null) Console.WriteLine("rings " + S.Index.Count / 3); R.Hang = hang.ToArray(); Even(S, K); S.Slots = K.Slots.ToArray(); S.High = high; S.Wide = wide; S.Goal = S.Index.Count / 3 + clay; S.Fire(); return S; }
        }

        private static Part GdFlay(Statue s, Part from, int raw, Lump where, float deep, bool cut)
        {
            var q = s.Add(raw, cut ? Math.Min(from.Cell, 0.0095f) : from.Cell * 1.35f); q.Shown = true; float reach = cut ? Math.Max(where.Size.x, Math.Max(where.Size.y, where.Size.z)) * (where.Kind == Lump.Kinds.Box ? 1.75f : 1.05f) : 99; foreach (var l0 in from.Lumps) { var l = l0; l.Ready(); if ((l.Mid - where.A).magnitude > l.Ball + l.K + reach + 0.02f) continue; /* only the clay that is near */ if (l.Op == Lump.Ops.Add) { l.Ra = Math.Max(0.001f, l.Ra - deep); l.Rb = Math.Max(0.001f, l.Rb - deep); if (l.Kind != Lump.Kinds.Cone) l.Size = V(Math.Max(0.002f, l.Size.x - deep), Math.Max(0.002f, l.Size.y - deep), Math.Max(0.002f, l.Size.z - deep)); l.K *= 0.7f; } q.Lumps.Add(l); }
            var keep = where; keep.Op = Lump.Ops.Keep; keep.K = 0.002f; q.Lumps.Add(keep); if (cut) from.Lumps.Add(Cut(where, 0.0035f)); return q;
        }
        /// <summary>What a hard life has done to a common monster, each by its own number: skin torn off the ribs with the bones showing, a wound sewn shut, veins, warts.</summary>
        private static void GdHurt(Statue s, Kit k, Part t, in Seat c, Vector3 waist, float b, int chest, int seed, int dark, int bone, bool skin)
        {
            var rnd = new System.Random(seed * 17 + 3); float R(float a, float z) => a + (float)rnd.NextDouble() * (z - a); Seat f = c; float m = (seed & 1) == 0 ? 1 : -1, e = 0.5f + 0.5f * b; int raw = k.Of(Stuff.Maw, Read.Plain(0x7A1814)), what = seed / 3 % 4;
            if (what < 2) { GdFlay(s, t, raw, Ball(f.P(m * 0.070f * b, -0.030f - 0.02f * what, 0.050f * e), V(0.040f, 0.046f + 0.012f * what, 0.060f), chest), 0.006f, true); for (int i = 2; i < 5; i++) { int n = i; s.Loft(bone, Curve(9, x => { float a = 0.35f + x * 1.75f; return f.P(m * Sn(a) * 0.108f * b, 0.050f - 0.026f * n - 0.034f * x, Cs(3.1416f - a - 0.3f) * -0.001f + 0.079f * e * -Cs(a + 0.55f)); }), x => new Vector2(0.0058f, 0.0042f) * (1.05f - 0.3f * x), Statue.Circle6, Vector3.up, One(chest), false, 165); } }
            t.Ready(); if (what > 0) { Vector3 a = f.P(-m * 0.085f * b, 0.060f, 0.05f), z = f.P(m * 0.020f, -0.095f, 0.06f); var way = f.D(0, 0, -1); Vector3? was = null; for (int i = 0; i <= 9; i++) { var q = Vector3.Lerp(a, z, i / 9f); if (!Onto(t, q - way * 0.14f, way, 0.3f, out var at, out var n)) continue; if (was is Vector3 v) { var d = Statue.Unit(at - v, Vector3.down); var x = Statue.Unit(Vector3.Cross(d, n), Vector3.right); s.Loft(dark, new[] { v, at }, _ => Vector2.one * 0.0028f, Statue.Edge4, x, One(chest), false, 90); s.Loft(dark, new[] { at - x * 0.012f + n * 0.003f, at + n * 0.0015f, at + x * 0.012f + n * 0.003f }, _ => Vector2.one * 0.0021f, Statue.Edge4, d, One(chest), false, 150); } was = at; } }
            if (!skin) return; int wart = k.Of(Stuff.Flesh, Read.Plain(0x8A5A4C)); for (int i = 0; i < 9 + seed % 9; i++) { float an = R(0, 6.28f); var q = f.P(Sn(an) * 0.3f, R(-0.10f, 0.09f), Cs(an) * 0.3f); if (Onto(t, q, f.D(-Sn(an), 0, -Cs(an)), 0.4f, out var at, out var n)) { float r = R(0.003f, 0.0085f); s.Loft(wart, Curve(4, x => at + V(0, r * (2 * x - 1), 0)), x => Vector2.one * r * Math.Max(0.12f, Bead(x)), Statue.Circle6, Vector3.right, One(chest), false, 160); } }
        }

        // ---- heads that more than one of them wears, each with its own changes

        /// <summary>A devil's head: hardly more than a skull with skin on it, cheeks torn open to the ears, a jaw that hangs on sinews. long: its snout.</summary>
        private static Part GdDevil(GdBody b, int skin, int eye, int tooth, int maw, float snout = 0, Func<Vector3, Vector3, float> tint = null, float eyes = 0.0085f, float jaw = 1)
        {
            var p = b.Clay(skin, 0.0056f * b.H.S, tint); p.Dear = true; p.Rough = 0.0009f; p.RoughSize = 150; var L = p.Lumps; Seat f = b.H; int h = b.Head, j = b.Jaw; float z = snout; L.Add(B(f, 0, 0.060f, -0.020f, 0.0480f, 0.0520f, 0.0640f, h)); L.Add(B(f, 0, 0.074f, -0.060f, 0.0340f, 0.0320f, 0.0460f, h, 0.03f)); L.Add(C(f, V(0, 0.032f, 0.028f), V(0, 0.015f, 0.064f + z), 0.0320f, 0.0180f, h, 0.022f, -1, 1.12f)); L.Add(C(f, V(0, 0.054f, 0.056f), V(0, 0.028f, 0.076f + z), 0.0060f, 0.0052f, h, 0.007f)); L.Add(C(f, V(0, 0.108f, -0.030f), V(0, 0.070f, 0.050f), 0.0070f, 0.0060f, h, 0.012f)); // a seam along the skull
            foreach (float m in new[] { -1f, 1 })
            {
                L.Add(C(f, V(m * 0.020f, 0.100f, 0.004f), V(m * 0.030f, 0.078f, 0.044f), 0.0095f, 0.0080f, h, 0.012f)); L.Add(Cut(B(f, m * 0.0590f, 0.0560f, 0.0180f, 0.0150f, 0.0250f, 0.0320f, h), 0.013f * f.S)); // knobs of the forehead, sunken temples
                L.Add(C(f, V(m * 0.0060f, 0.0510f, 0.0660f), V(m * 0.0260f, 0.0610f, 0.0620f), 0.0085f, 0.0090f, h, 0.009f)); L.Add(C(f, V(m * 0.0260f, 0.0610f, 0.0620f), V(m * 0.0500f, 0.0660f, 0.0300f), 0.0088f, 0.0050f, h, 0.009f)); // the brow, low in the middle
                L.Add(C(f, V(m * 0.0180f, 0.0240f, 0.0620f), V(m * 0.0400f, 0.0240f, 0.0420f), 0.0070f, 0.0085f, h, 0.007f)); L.Add(C(f, V(m * 0.0400f, 0.0240f, 0.0420f), V(m * 0.0520f, 0.0340f, 0.0040f), 0.0082f, 0.0060f, h, 0.007f)); L.Add(Cut(B(f, m * 0.0255f, 0.0425f, 0.0680f, 0.0180f, 0.0125f, 0.0260f, h, 0, Turn.Roll(m * 0.30f)), 0.006f * f.S)); L.Add(Cut(B(f, m * 0.0440f, -0.0020f, 0.0340f, 0.0150f, 0.0240f, 0.0280f, h), 0.008f * f.S));
                L.Add(Cut(C(f, V(m * 0.0040f, 0.0300f, 0.0840f + z), V(m * 0.0080f, 0.0150f, 0.0860f + z), 0.0048f, 0.0034f, h), 0.002f * f.S)); L.Add(C(f, V(m * 0.0470f, 0.0060f, -0.0040f), V(m * 0.0410f, -0.0330f * jaw, 0.0120f), 0.0080f, 0.0088f, j, 0.005f)); L.Add(C(f, V(m * 0.0410f, -0.0330f * jaw, 0.0120f), V(m * 0.0110f, -0.0540f * jaw, 0.0580f + z * 0.8f), 0.0085f, 0.0088f, j, 0.005f)); Spike(b.S, tooth, f.P(m * 0.040f, -0.034f * jaw, 0.012f), f.P(m * 0.054f, -0.046f * jaw, -0.002f), f.P(m * 0.060f, -0.050f * jaw, -0.026f), 0.0070f * f.S, j, 5, 6);
                for (int i = 0; i < 4; i++) L.Add(C(f, V(m * (0.0080f + 0.0062f * i), 0.0290f - 0.0035f * i, 0.0740f + z - 0.0075f * i), V(m * (0.0140f + 0.0066f * i), 0.0055f, 0.0690f + z - 0.0090f * i), 0.0030f, 0.0026f, h, 0.0022f)); // the lip is drawn up in folds
                for (int i = 0; i < 3; i++) L.Add(Cut(C(f, V(m * 0.0030f, 0.0660f + 0.0100f * i, 0.0660f - 0.004f * i), V(m * 0.0300f, 0.0780f + 0.0090f * i, 0.0480f - 0.006f * i), 0.0016f, 0.0010f, h), 0.0022f)); for (int i = 0; i < 2; i++) L.Add(Cut(C(f, V(m * 0.0140f, 0.0290f - 0.0050f * i, 0.0700f), V(m * 0.0400f, 0.0190f - 0.0080f * i, 0.0500f), 0.0014f, 0.0010f, h), 0.0020f)); // furrows over the brow and under the eyes
                for (int i = 0; i < 4; i++) { float x = 0.0370f - 0.0035f * i, zz = 0.006f + 0.012f * i; b.S.Loft(maw, Curve(5, t => f.P(m * (x + 0.003f * Sn(t * 3.1f)), Mathf.Lerp(0.010f, -0.032f * jaw, t), zz + 0.004f * Sn(t * 3.1f))), t => Vector2.one * (0.0046f - 0.0110f * t * (1 - t)) * f.S, Statue.Circle6, Vector3.right, t => (h, j, t), false, 130); } // sinews in the torn cheek
                b.Eye(eye, V(m * 0.0250f, 0.0420f, 0.0470f), eyes * 0.78f, V(m * 0.10f, -0.10f, 1), -m * 0.5f);
            }
            L.Add(B(f, 0, -0.0560f * jaw, 0.0620f + z * 0.8f, 0.0150f, 0.0110f, 0.0130f, j, 0.012f)); L.Add(Cut(B(f, 0, -0.0190f, 0.0680f + z * 0.5f, 0.0255f, 0.0200f, 0.0400f + z * 0.6f, h), 0.004f * f.S)); var inside = b.S.Add(maw, 0.0085f * f.S); inside.Shy = inside.Shown = true; inside.Lumps.Add(B(f, 0, -0.012f, 0.026f, 0.0300f, 0.0260f, 0.0340f + z * 0.5f, h));
            var up = b.Arch(0.0040f, 0.0300f, 0.0500f + z, 0.0290f, 0.004f); var low = b.Arch(-0.0430f * jaw, 0.0160f, 0.0500f + z * 0.8f, 0.0270f, 0.006f); b.Gums(maw, up, 0.0058f, h); b.Gums(maw, low, 0.0056f, j); b.Teeth(tooth, up, 17, t => t > 0.36f && t < 0.52f ? 0.0310f : 0.0125f + 0.004f * (1 - t), 0.0036f, false, h); b.Teeth(tooth, low, 15, t => t > 0.30f && t < 0.48f ? 0.0290f : 0.0125f, 0.0036f, true, j); b.Tongue(maw, V(0, -0.024f, 0.010f), V(0.004f, -0.030f, 0.060f + z), V(0.008f, -0.052f * jaw, 0.088f + z), 0.0115f); b.Drool(up, low, 6); return p;
        }

        /// <summary>A face that was a woman's or a man's: skin drawn over the bone, a nose eaten away, the mouth slit from ear to ear and full of needles. gape: how far the jaw hangs.</summary>
        private static Part GdHag(GdBody b, int skin, int eye, int tooth, int maw, Func<Vector3, Vector3, float> tint = null, float gape = 1, bool nose = false, float eyes = 0.0072f)
        {
            var p = b.Clay(skin, 0.0054f * b.H.S, tint); p.Dear = true; p.Rough = 0.0006f; p.RoughSize = 170; var L = p.Lumps; Seat f = b.H; int h = b.Head, j = b.Jaw; float g = gape; L.Add(B(f, 0, 0.066f, -0.016f, 0.0480f, 0.0540f, 0.0620f, h)); L.Add(B(f, 0, 0.030f, 0.024f, 0.0350f, 0.0440f, 0.0380f, h, 0.024f)); L.Add(C(f, V(0, 0.010f, 0.044f), V(0, 0.006f, 0.052f), 0.0190f, 0.0160f, h, 0.014f, -1, 1.2f)); if (nose) { L.Add(C(f, V(0, 0.044f, 0.058f), V(0, 0.021f, 0.071f), 0.0048f, 0.0072f, h, 0.007f)); }
            foreach (float m in new[] { -1f, 1 })
            {
                L.Add(Cut(B(f, m * 0.0580f, 0.0580f, 0.0160f, 0.0130f, 0.0240f, 0.0280f, h), 0.012f * f.S)); L.Add(C(f, V(m * 0.0050f, 0.0540f, 0.0580f), V(m * 0.0240f, 0.0630f, 0.0540f), 0.0070f, 0.0072f, h, 0.008f)); L.Add(C(f, V(m * 0.0240f, 0.0630f, 0.0540f), V(m * 0.0440f, 0.0620f, 0.0280f), 0.0072f, 0.0050f, h, 0.008f)); L.Add(C(f, V(m * 0.0180f, 0.0270f, 0.0540f), V(m * 0.0380f, 0.0290f, 0.0360f), 0.0072f, 0.0088f, h, 0.007f)); L.Add(C(f, V(m * 0.0380f, 0.0290f, 0.0360f), V(m * 0.0480f, 0.0380f, 0.0000f), 0.0080f, 0.0060f, h, 0.007f)); L.Add(Cut(B(f, m * 0.0215f, 0.0440f, 0.0620f, 0.0145f, 0.0105f, 0.0210f, h, 0, Turn.Roll(m * 0.18f)), 0.006f * f.S)); L.Add(Cut(B(f, m * 0.0400f, 0.0040f, 0.0300f, 0.0140f, 0.0200f, 0.0240f, h), 0.008f * f.S));
                if (!nose) L.Add(Cut(C(f, V(m * 0.0028f, 0.0330f, 0.0660f), V(m * 0.0056f, 0.0180f, 0.0680f), 0.0034f, 0.0040f, h), 0.002f * f.S)); else L.Add(Cut(B(f, m * 0.0044f, 0.0175f, 0.0760f, 0.0022f, 0.0030f, 0.0050f, h), 0.002f));
                L.Add(C(f, V(m * 0.0430f, 0.0080f, -0.0040f), V(m * 0.0360f, -0.0260f * g, 0.0120f), 0.0068f, 0.0072f, j, 0.004f)); L.Add(C(f, V(m * 0.0360f, -0.0260f * g, 0.0120f), V(m * 0.0080f, -0.0460f * g, 0.0480f), 0.0074f, 0.0082f, j, 0.004f)); for (int i = 0; i < 3; i++) { L.Add(Cut(C(f, V(m * 0.0040f, 0.0700f + 0.0085f * i, 0.0520f - 0.004f * i), V(m * 0.0260f, 0.0760f + 0.0080f * i, 0.0380f - 0.006f * i), 0.0012f, 0.0008f, h), 0.0018f)); L.Add(Cut(C(f, V(m * (0.0100f + 0.006f * i), 0.0190f, 0.0610f - 0.005f * i), V(m * (0.0180f + 0.007f * i), 0.0020f, 0.0550f - 0.007f * i), 0.0012f, 0.0008f, h), 0.0018f)); }
                for (int i = 0; i < 5; i++) { float zz = 0.002f + 0.0095f * i, x = 0.0385f - 0.0030f * i; b.S.Loft(maw, Curve(5, t => f.P(m * (x + 0.002f * Sn(t * 3.1f)), Mathf.Lerp(0.012f, -0.026f * g, t), zz + 0.003f * Sn(t * 3.1f))), t => Vector2.one * (0.0036f - 0.0090f * t * (1 - t)) * f.S, Statue.Circle6, Vector3.right, t => (h, j, t), false, 130); }
                b.Eye(eye, V(m * 0.0215f, 0.0435f, 0.0430f), eyes, V(m * 0.08f, -0.08f, 1), -m * 0.35f);
            }
            L.Add(B(f, 0, -0.0480f * g, 0.0500f, 0.0120f, 0.0100f, 0.0100f, j, 0.010f)); L.Add(Cut(B(f, 0, -0.0140f * g, 0.0540f, 0.0250f, 0.0170f * g, 0.0340f, h), 0.004f * f.S)); var ins = b.S.Add(maw, 0.0080f * f.S); ins.Shy = ins.Shown = true; ins.Lumps.Add(B(f, 0, -0.008f * g, 0.018f, 0.0280f, 0.0240f * g, 0.0300f, h)); var up = b.Arch(0.0050f, 0.0180f, 0.0440f, 0.0290f, 0.005f); var low = b.Arch(-0.0340f * g, 0.0100f, 0.0420f, 0.0260f, 0.007f); b.Gums(maw, up, 0.0044f, h); b.Gums(maw, low, 0.0042f, j); b.Teeth(tooth, up, 21, t => t > 0.26f && t < 0.42f ? 0.0290f : 0.0110f, 0.0026f, false, h, 0.12f, 0.45f); b.Teeth(tooth, low, 19, t => t > 0.28f && t < 0.42f ? 0.0200f : 0.0115f, 0.0026f, true, j, 0.12f, 0.45f); b.Drool(up, low, 5); return p;
        }
    }
}
