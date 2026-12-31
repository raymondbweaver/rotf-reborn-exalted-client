using System;
using System.Collections.Generic;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Heavy armour: 33 special ones, each after its own story, and the fifteen of the smiths' ranks. This file is the smithy: a smith who knows where the wearer's steel lies, with a breast, a back, shoulders and limbs one
    // can lay plates, lines, rivets and stones on. An armour on its stand is the same armour on somebody who is not there, so what the interface shows is what is worn.
    public static partial class Sculptor
    {
        private delegate void HvWork(HvSmith h);

        /// <summary>On somebody: the pieces are forged apart, thinned a little and then given to the body. goal: how many triangles they may have.</summary>
        private static void HvWear(Forge g, Person p, HvWork work, int goal = 11000)
        {
            p.Plain = true; var whose = g.S; var own = new Statue { Rig = whose.Rig, High = 1 }; g.S = own; g.C = 1.5f; var h = new HvSmith(g, p, false, whose); work(h); g.S = whose; if (p.Dress == Dress.Plate) { var k = g.K.Slots[6]; k.Light *= 0.92f; g.K.Slots[3] = k; } /* the pouches of the common belt: bosses of the plate */ QvLean(own, goal * 3 / 4, 0.00022f); h.Whole(); RaMelt(own, 0, 0, goal, 0.0008f);
            int f = whose.Corners.Count; whose.Corners.AddRange(own.Corners); foreach (int i in own.Index) whose.Index.Add(f + i); whose.Parts.AddRange(own.Parts);
        }
        /// <summary>On its stand: a body of dark cloth, the common plates under it, and the same pieces; then turned to look at us.</summary>
        private static void HvStand(Forge g, HvWork work, float high = 0.700f, int goal = 30000)
        {
            var p = new Person { Job = "Knight", Bulk = 1.12f, Seed = 9, Plain = true, Top = Read.Plain(0x6A6258), Trim = Read.Plain(0x8A7A62), Belt = Read.Plain(0x5A3A20), Legs = Read.Plain(0x3A342E), Boots = Read.Plain(0x3A2A20), Metal = Read.Plain(0x9A9FA8), Skin = Read.Plain(0xB58A70), Hair = Read.Plain(0x3A2616) }; Clothe(p, new Gear { Slot = 7, Tier = g.Tier, Picture = g.F, Name = g.Name });
            var s = g.S; bool plate = p.Dress == Dress.Plate; g.Mat(Stuff.Skin, p.Skin); g.Mat(plate ? Stuff.Scale : p.Weave ?? Stuff.Cloth, plate ? Read.Plain(0x83868C) : p.Top, plate ? 0.7f : 1, 0, plate ? 0.22f : p.Weave == Stuff.Scale ? 0.34f : 1); g.Mat(Stuff.Cloth, p.Trim); g.Mat(Stuff.Leather, p.Belt, 0.9f); g.Mat(Stuff.Cloth, p.Legs, 0.75f); g.Mat(Stuff.Leather, p.Boots, 0.85f); g.Mat(Metal(p.Metal.Color), p.Metal); bool warm = Warm(p.Metal.Color); g.Mat(warm ? Stuff.Steel : Stuff.Gold, warm ? 0xB0B4BC : 0xC79A45);
            var h = new HvSmith(g, p, true, s); h.Nobody(); work(h); QvLean(s, goal, 0.00012f);
            for (int i = 0; i < s.Corners.Count; i++) { var c = s.Corners[i]; c.At = V(-c.At.x, c.At.y - high, -c.At.z); c.Normal = V(-c.Normal.x, c.Normal.y, -c.Normal.z); c.B0 = c.B1 = c.B2 = c.B3 = 0; c.W0 = 255; c.W1 = c.W2 = c.W3 = 0; s.Corners[i] = c; }
            foreach (var q in s.Parts) { q.Hip = q.Arms = 0; for (int i = 0; i < q.Lumps.Count; i++) { var l = q.Lumps[i]; l.A = V(-l.A.x, l.A.y - high, -l.A.z); if (l.Kind == Lump.Kinds.Cone) l.B = V(-l.B.x, l.B.y - high, -l.B.z); l.X = V(-l.X.x, l.X.y, -l.X.z); l.Y = V(-l.Y.x, l.Y.y, -l.Y.z); l.Z = V(-l.Z.x, l.Z.y, -l.Z.z); l.Bone = l.Bone2 = 0; q.Lumps[i] = l; } }
        }
        /// <summary>The metal all common plates of this armour are made of.</summary>
        private static void HvDress(Person p, int metal, int trim, int cape = -1, bool tabard = false, int legs = 0x46403A) { p.Metal = new Swatch { Color = Read.Plain(metal).Color, Count = 1 }; p.Trim = Read.Plain(trim); p.Cape = cape >= 0; if (cape >= 0) p.CapeColor = Read.Plain(cape); p.Tabard = tabard; p.Legs = Read.Plain(legs); p.Rich = 1; }
        /// <summary>Cloth or mail under it instead of plates; metal: what a skin's own helm is made of.</summary>
        private static void HvSoft(Person p, Stuff weave, int top, int trim, int belt, int legs, int boots, int metal) { p.Dress = Dress.Tunic; p.Weave = weave; p.Top = Read.Plain(top); p.Trim = Read.Plain(trim); p.Belt = Read.Plain(belt); p.Legs = Read.Plain(legs); p.Boots = Read.Plain(boots); p.Metal = new Swatch { Color = Read.Plain(metal).Color, Count = 1 }; p.Cape = p.Tabard = p.Mantle = false; p.Rich = 1; }
        /// <summary>A shape with straight edges, cut into short pieces so that it bends with what it lies on.</summary>
        private static Vector2[] HvFine(params float[] xy) { var l = new List<Vector2>(); int n = xy.Length / 2; for (int i = 0; i < n; i++) { var a = P2(xy[2 * i], xy[2 * i + 1]); int j = (i + 1) % n; var b = P2(xy[2 * j], xy[2 * j + 1]); int k = Math.Max(1, (int)((b - a).magnitude / 0.013f)); for (int q = 0; q < k; q++) l.Add(Vector2.Lerp(a, b, q / (float)k)); } return l.ToArray(); }
        private static readonly float[] HvSides = { 1, -1 };

        private sealed class HvSmith
        {
            public readonly Forge G; public readonly Person P; public readonly bool Stand; public readonly float B, Sh, D, W, Limb; public readonly Vector3 Arm, Elbow, Hand, Thigh, Knee, Foot; public readonly HvTrunk Front, Back; private readonly Statue body; public bool Woman => P.Woman;
            public Statue S => G.S; public int Now => G.S.Corners.Count; private readonly System.Random rnd = new System.Random(77); public float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); // the same on everybody
            public HvSmith(Forge g, Person p, bool stand, Statue whose)
            {
                G = g; P = p; Stand = stand; body = whose; B = p.Bulk; Sh = (p.Woman ? 0.90f : 1) * (0.55f + 0.45f * B); D = 0.55f + 0.45f * B; W = 0.7f + 0.3f * B; Limb = 0.8f + 0.2f * B; Arm = V(0.118f * Sh, 0.795f, -0.010f); Elbow = Arm + V(0.088f, -0.130f, -0.004f); Hand = Elbow + V(0.064f, -0.126f, 0.036f); Thigh = V(0.056f * (0.6f + 0.4f * B), 0.505f, 0); Knee = V(Thigh.x + 0.008f, 0.275f, 0.014f); Foot = V(Thigh.x + 0.012f, 0.048f, -0.012f); Front = new HvTrunk(this, false); Back = new HvTrunk(this, true); if (p.Cape) Back.Off = 0.0004f; /* a cape lies close */ g.Bone = Chest;
            }

            // ---- the common plates
            /// <summary>What a common part is made of. 1 mail or cloth, 2 trim, 3 belt, 4 legs, 5 boots, 6 plates, 7 rims and rivets.</summary>
            public void Base(int what, Stuff stuff, int rgb, float light = 1, float size = 1, float glow = 0) => G.K.Slots[what] = new Slot { Stuff = stuff, Fixed = Read.Plain(rgb).Color, Light = light, Size = size, Glow = glow };
            /// <summary>Takes the common shoulder plates off: this armour brings its own.</summary>
            public void BareShoulder(float m)
            {
                int arm = m > 0 ? RArm : LArm; var x = body.Index; int k = 0; for (int i = 0; i + 2 < x.Count; i += 3) { bool off = true; for (int j = 0; j < 3 && off; j++) { var c = body.Corners[x[i + j]]; off = (c.Slot == 6 || c.Slot == 7) && (c.B0 == arm || c.B0 == Chest) && (c.W1 == 0 || c.B1 == arm || c.B1 == Chest) && c.At.x * m > 0.03f && c.At.y > 0.70f && c.At.y < 0.90f && (c.B0 == arm || c.B1 == arm); } if (off) continue; x[k] = x[i]; x[k + 1] = x[i + 1]; x[k + 2] = x[i + 2]; k += 3; }
                x.RemoveRange(k, x.Count - k);
            }
            public void BareShoulders() { foreach (float m in HvSides) BareShoulder(m); }
            /// <summary>Somebody who is not there: chest and short sleeves of dark cloth or mail, and the plates everybody's armour has.</summary>
            public void Nobody()
            {
                bool plate = P.Dress == Dress.Plate; var c = S.Add(1, 0.0105f); var L = c.Lumps; L.Add(Ball(V(0, 0.742f, -0.004f), V(0.094f * Sh, 0.080f, 0.064f * D), Chest, 0.03f)); L.Add(Cone(V(0, 0.700f, 0), V(0, 0.590f, 0.002f), 0.064f * D, 0.056f * D * 0.93f, Chest, 0.04f, Spine, 1.38f)); L.Add(Ball(V(0, 0.550f, -0.002f), V(0.084f * W, 0.050f, 0.063f * D), Hips, 0.04f)); L.Add(Cone(V(0, 0.80f, -0.014f), V(0, 0.860f, -0.010f), 0.044f, 0.042f, Chest, 0.02f)); L.Add(Cut(Cone(V(0, 0.848f, -0.010f), V(0, 0.90f, -0.010f), 0.036f, 0.040f, Chest), 0.003f));
                foreach (float m in HvSides) { L.Add(Cone(V(m * 0.030f, 0.815f, -0.014f), M(Arm, m) + V(m * -0.010f, -0.006f, 0), 0.028f * D, 0.0385f * D, Chest, 0.035f)); L.Add(Cone(M(Arm, m) + V(m * -0.006f, 0, 0), Vector3.Lerp(M(Arm, m), M(Elbow, m), 0.62f), 0.036f, 0.034f, RArm, 0.02f)); L.Add(Cut(Cone(Vector3.Lerp(M(Arm, m), M(Elbow, m), 0.56f), Vector3.Lerp(M(Arm, m), M(Elbow, m), 0.95f), 0.026f, 0.034f, RArm), 0.003f)); }
                L.Add(Cut(Box(V(0, 0.44f, 0), V(0.3f, 0.066f, 0.3f), 0.002f, Hips), 0.004f)); var dark = S.Add(G.Mat(Stuff.Leather, 0x0E0C0B), 0.012f); dark.Lumps.Add(Cone(V(0, 0.80f, -0.012f), V(0, 0.845f, -0.010f), 0.037f, 0.037f, Chest)); foreach (float m in HvSides) dark.Lumps.Add(Cone(M(Arm, m), Vector3.Lerp(M(Arm, m), M(Elbow, m), 0.57f), 0.030f, 0.030f, RArm)); dark.Shy = true; foreach (float m in HvSides) { var o = Upper(m, 0.60f); var d = (Upper(m, 1) - Upper(m, 0)).normalized; G.Ring(plate ? 7 : 2, o, d, 0.0335f, 0.0034f); G.Ring(1, o - d * 0.004f, d, 0.0330f, 0.0050f); }
                if (!plate) return; foreach (float m in HvSides) { int from = Now, A = m > 0 ? RArm : LArm; Sculptor.Lames(S, 6, 7, M(Arm, m) + V(m * -0.014f, -0.004f, -0.001f), m, A, 0.0690f * W, 5, 0.95f, 0.28f, 3.1f, 0.0024f); Shouldered(S, from, A, M(Arm, m)); }
                Cuirass(S, 6, 7, Sh, D, W, P.Rich); { var q = S.Add(3, 0.0095f); q.Lumps.Add(Band(V(0, 0.592f, 0), 0.0880f * (0.7f + 0.3f * B * 1.12f), 0.0690f * D * 1.10f, 0.0125f, 0.0058f, Hips)); Buckle(S, 7, V(0, 0.592f, 0.0690f * D * 1.10f + 0.0055f), 0.0150f, Hips); }
                foreach (float m in HvSides) foreach (float turn in new[] { 0.42f, 1.5708f, 2.72f })
                {
                    float a0 = m * turn; Vector3 Plate(float u, float v) { float a = a0 + (u - 0.5f) * 0.92f, r = (0.088f + 0.030f * v) * W + 0.004f * Sn(v * 9.4f), drop = 0.118f - 0.030f * (2 * u - 1) * (2 * u - 1); return V(Sn(a) * r, 0.578f - drop * v, Cs(a) * r * 0.80f * (0.6f + 0.4f * D)); }
                    S.Sheet(6, 8, 8, Plate, (u, v) => (Hips, Hips, 0), (u, v) => 0.86f + 0.14f * Sn(v * 9.4f + 1)); S.Loft(7, Curve(24, t => t < 0.25f ? Plate(0, t * 4) : t < 0.75f ? Plate((t - 0.25f) * 2, 1) : Plate(1, (1 - t) * 4)), t => Vector2.one * 0.0042f, Statue.Circle6, Vector3.up, One(Hips), false, 180);
                }
                if (P.Tabard) S.Sheet(G.Mat(Stuff.Cloth, P.Trim), 6, 9, (u, v) => V((u - 0.5f) * (0.080f + 0.030f * v), 0.600f - 0.130f * v, 0.083f * D + 0.030f * v + 0.004f * Sn(u * 9 + v * 3)), (u, v) => (Hips, Hips, 0), (u, v) => 0.9f + 0.1f * Sn(u * 14));
            }

            // ---- where the body is
            /// <summary>The common breast and back plates: a the way round (0 in front, a quarter turn to his own right), y the height, off how far outside.</summary>
            public Vector3 On(double a, float y, float off = 0)
            {
                float t = Mathf.Clamp01((y - 0.612f) / 0.133f), up = Mathf.Clamp01((y - 0.752f) / 0.075f); t = t * t * (3 - 2 * t); float rx = Mathf.Lerp(0.0845f * W, 0.1030f * Sh, t) * (1 - 0.30f * up * up), rz = Mathf.Lerp(0.0680f * D, 0.0850f * D, t) * (1 - 0.40f * up * up), c = (float)Math.Cos(a), low = Math.Max(0, 0.630f - y); if (P.Cape && c < -0.35f) { off = Math.Min(off, 0.005f); low *= 0.45f; } if (P.Cape && low > 0) off = Math.Min(off, 0.0145f); off += 0.0035f + low * (P.Cape ? 0.20f : 0.37f); // a cape lies close behind
                return V((float)Math.Sin(a) * (rx + off), y, c * (rz + off + low * 0.10f + (c > 0 ? 0.0060f * Bell((float)Math.Sin(a), 0, 0.30f) * (1 - 0.5f * up) : 0)));
            }
            public Vector3 Out(double a, float y) { var q = Vector3.Cross(On(a, y + 0.01f) - On(a, y - 0.01f), On(a + 0.05, y) - On(a - 0.05, y)); var o = V((float)Math.Sin(a), 0, (float)Math.Cos(a)); return Statue.Unit(Vector3.Dot(q, o) < 0 ? -q : q, o); }
            public Vector3 Fore(float m, float t) => M(Vector3.Lerp(Elbow, Hand, t), m); public Vector3 Upper(float m, float t) => M(Vector3.Lerp(Arm, Elbow, t), m);

            // ---- surfaces to work on
            /// <summary>A shoulder: r how far from the joint, el how high its middle looks (0 sideways, half pi up), flare: how much it opens downward.</summary>
            public HvPad Pad(float m, float r = 0.0745f, float el = 0.80f, float flare = 0) => new HvPad(this, m, r, el, flare);
            public HvLimb Bracer(float m, float r = 0.0375f, float r1 = 0.0300f, float t0 = 0.05f, float t1 = 0.96f) => new HvLimb(G, Fore(m, t0), Fore(m, t1), V(m, 0, 0.25f), r * Limb, r1 * Limb, m);
            public HvLimb Greave(float m, float r = 0.0430f, float r1 = 0.0330f) => new HvLimb(G, M(Knee, m) + V(0, -0.024f, -0.002f), M(Foot, m) + V(0, 0.030f, 0.001f), Vector3.forward, r * Limb, r1 * Limb, m);
            public HvLimb Cuisse(float m, float r = 0.0575f, float r1 = 0.0500f) => new HvLimb(G, Vector3.Lerp(M(Thigh, m), M(Knee, m), 0.30f), Vector3.Lerp(M(Thigh, m), M(Knee, m), 0.90f), V(m * 0.35f, 0, 1), r * Limb, r1 * Limb, m);

            // ---- what moves with what: make the pieces inside one of these
            public void Do(Action make, Action<Vector3, float[]> how) { int from = Now, clay = S.Parts.Count; make(); Bake(clay); S.Rebind(from, how); }
            /// <summary>Fires the clay made since then at once, so that it moves with whatever it hangs on, like everything else.</summary>
            private void Bake(int from) { var all = S.Parts; if (all.Count <= from) return; var t = new Statue { Rig = S.Rig, High = 1, Goal = Stand ? 6500 : 2600, Slots = G.K.Slots.ToArray() }; for (int i = from; i < all.Count; i++) t.Parts.Add(all[i]); all.RemoveRange(from, all.Count - from); t.Fire(); int f = S.Corners.Count; S.Corners.AddRange(t.Corners); foreach (int i in t.Index) S.Index.Add(f + i); }
            /// <summary>On the trunk: chest, waist, hips by height.</summary>
            public void Trunk(Action make) => Do(make, (p, pull) => { float h = Soft01((0.625f - p.y) / 0.05f), t = Mathf.Clamp01((0.72f - p.y) / 0.11f) * 0.75f; pull[Chest] = (1 - t) * (1 - h); pull[Spine] = t * (1 - h); pull[Hips] = h; });
            /// <summary>On a shoulder: what is above stays with the chest, what is below follows the arm.</summary>
            public void Shoulder(float m, Action make) { int from = Now, clay = S.Parts.Count; make(); Bake(clay); Shouldered(S, from, m > 0 ? RArm : LArm, M(Arm, m)); }
            public void Shoulders(Action<float> make) { foreach (float m in HvSides) { float x = m; Shoulder(x, () => make(x)); } }
            /// <summary>Plates over hips and thighs.</summary>
            private bool bends; private readonly List<Corner> whole = new List<Corner>(); private readonly List<int> wholeIndex = new List<int>();
            /// <summary>What bends with the thighs was kept from the thinner: gives it back.</summary>
            public void Whole() { int f = S.Corners.Count; S.Corners.AddRange(whole); foreach (int i in wholeIndex) S.Index.Add(f + i); whole.Clear(); wholeIndex.Clear(); }
            public void Skirt(Action make) { int from = Now, first = S.Index.Count; Hips_(make); if (Stand) return; for (int i = from; i < Now; i++) { var c = S.Corners[i]; if (c.B0 != Hips && c.B1 == Hips && c.W1 > 0) { byte q = c.B0, w = c.W0; c.B0 = c.B1; c.W0 = c.W1; c.B1 = q; c.W1 = w; S.Corners[i] = c; } } /* the hips first, as the common hip plates have it: they are no legs */ int f = whole.Count; whole.AddRange(S.Corners.GetRange(from, Now - from)); for (int i = first; i < S.Index.Count; i++) wholeIndex.Add(S.Index[i] - from + f); S.Corners.RemoveRange(from, Now - from); S.Index.RemoveRange(first, S.Index.Count - first); }
            private void Hips_(Action make) => Do(() => { bends = true; make(); bends = false; }, (p, pull) => { float t = Mathf.Clamp01((0.590f - p.y) / 0.150f), on = t * 0.85f, r = Soft01(0.5f + p.x / 0.09f); if (P.Cape) on *= 1 - 0.80f * Soft01((0.050f - p.z) / 0.065f); /* behind, under a cape, they stay with the hips */ pull[Hips] = 1 - on; pull[RThigh] = on * r; pull[LThigh] = on * (1 - r); });
            /// <summary>Cloth and strips that hang from the waist.</summary>
            public void Hangs(Action make) { int from = Now, clay = S.Parts.Count; make(); Bake(clay); if (!Stand) Hang(S, from); }
            /// <summary>Cloth down the back from the shoulders.</summary>
            public void Capes(Action make, float length = 0.62f) { int from = Now, clay = S.Parts.Count; make(); Bake(clay); if (!Stand) QvSway(G, from, length); }
            public void Bone(int bone, Action make) => Do(make, (p, pull) => pull[bone] = 1);
            public void Both(Action<float> make) { foreach (float m in HvSides) make(m); }
            /// <summary>Bracers and greaves are only there where arms and legs are.</summary>
            public void Arms(Action<float> make) { if (Stand) return; foreach (float m in HvSides) { float x = m; Bone(m > 0 ? RFore : LFore, () => make(x)); } }
            public void Shins(Action<float> make) { if (Stand) return; foreach (float m in HvSides) { float x = m; Bone(m > 0 ? RShin : LShin, () => make(x)); } }
            public void Thighs(Action<float> make) { if (Stand) return; foreach (float m in HvSides) { float x = m; Bone(m > 0 ? RThigh : LThigh, () => make(x)); } }

            // ---- shapes
            /// <summary>Turns, scales and moves what is made: made round 0, looking toward +z, y up.</summary>
            public void In(Vector3 at, Turn q, float k, Action make)
            {
                int c0 = Now, p0 = S.Parts.Count; make(); for (int i = c0; i < S.Corners.Count; i++) { var c = S.Corners[i]; c.At = at + q * (c.At * k); c.Normal = q * c.Normal; S.Corners[i] = c; }
                for (int i = p0; i < S.Parts.Count; i++) { var p = S.Parts[i]; p.Cell *= k; for (int j = 0; j < p.Lumps.Count; j++) { var l = p.Lumps[j]; l.A = at + q * (l.A * k); if (l.Kind == Lump.Kinds.Cone) l.B = at + q * (l.B * k); else l.Size *= k; l.X = q * l.X; l.Y = q * l.Y; l.Z = q * l.Z; l.Ra *= k; l.Rb *= k; l.K *= k; l.Round *= k; l.Deep *= k; l.Bone = l.Bone2 = (byte)G.Bone; p.Lumps[j] = l; } }
            }
            /// <summary>A frame at a place on a surface: z away from it, y as near to up as can be.</summary>
            public static Turn Face(Vector3 n, Vector3 up) { var z = Statue.Unit(n, Vector3.forward); var y = Statue.Unit(up - z * Vector3.Dot(up, z), Math.Abs(z.y) < 0.9f ? Vector3.up : Vector3.forward); return new Turn(Vector3.Cross(y, z), y, z); }
            /// <summary>A skin over a grid with a thickness and a rolled rim: lames, tassets, collars, cloth. away: a place inside, from which it is seen from outside.</summary>
            public void Skin(int slot, int nu, int nv, Func<float, float, Vector3> at, Vector3 inside, int rim = -1, float thick = 0.0024f, float r = 0.0022f, bool closed = false, Func<float, float, float> shade = null, bool top = false, int lining = -1, bool sharp = false)
            {
                nu = G.N(nu); nv = G.N(nv); if (!Stand && thick > 0) thick = Math.Max(thick, sharp ? 0.0070f : 0.0036f); /* corners are moved a little on a body: the lining must not come through */ if (sharp) { ShSkin(G, slot, nu, nv, at, q => q - inside, closed, shade, 150, true); } else ShSkin(G, slot, nu, nv, at, q => q - inside, closed, shade, 140);
                if (thick > 0) ShSkin(G, lining < 0 ? slot : lining, nu, nv, (u, v) => { var q = at(u, v); return q + (inside - q).normalized * thick; }, q => inside - q, closed, (u, v) => 0.45f, 128, sharp || bends && !Stand); /* what bends with a thigh keeps every corner, or a straight lining would cut through a bent plate */
                if (rim < 0) return; if (closed) { S.Loft(rim, Curve(nu, t => at(t, 1)), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(G.Bone), false, 190); if (top) S.Loft(rim, Curve(nu, t => at(t, 0)), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(G.Bone), false, 190); return; }
                float a = top ? 0.27f : 0.33f; int n = nu + 2 * nv; S.Loft(rim, Curve(n, t => { float q = t * n; return q < nv ? at(0, q / nv) : q < nv + nu ? at((q - nv) / nu, 1) : at(1, 1 - (q - nv - nu) / nv); }), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(G.Bone), false, 190); if (top) S.Loft(rim, Curve(nu, t => at(t, 0)), t => Vector2.one * r, Statue.Circle6, Vector3.up, One(G.Bone), false, 190);
            }
            /// <summary>A collar round the neck: from r0 at y0 to r1 at y1; from..to: which way round it goes (0 the front, pi behind; whole when they are a turn apart).</summary>
            public void Collar(int slot, int rim, float y0, float y1, float r0, float r1, float from = 0, float to = 6.2832f, Func<float, float> high = null, float thick = 0.0030f, float back = 0, int n = 40, int lining = -1, float bulge = 0)
            {
                bool whole = to - from > 6.28f; float k = to - from; Skin(slot, n, 6, (u, v) => { float a = from + k * u, t = 1 - v, h = (y1 - y0) * (high == null ? 1 : high(u)), q = Mathf.Lerp(r0, r1, t) + bulge * Sn(t * 3.1416f); return V(Sn(a) * q * 1.06f, y0 + h * t, -0.012f + Cs(a) * q - back * t * Math.Max(0, -Cs(a))); }, V(0, (y0 + y1) / 2 + 0.01f, -0.012f), -1, thick, 0, whole, null, false, lining);
                if (rim >= 0) S.Loft(rim, Curve(G.N(n), t => { float a = from + k * t, h = (y1 - y0) * (high == null ? 1 : high(t)); return V(Sn(a) * r1 * 1.06f, y0 + h, -0.012f + Cs(a) * r1 - back * Math.Max(0, -Cs(a))); }), t => Vector2.one * 0.0030f, Statue.Circle6, Vector3.up, One(G.Bone), false, 190);
            }
            /// <summary>Overlapping plates over the shoulder, from the top down: y along the pad from y0 to y1, half as wide as wide says at that place.</summary>
            public void Lames(HvPad p, int slot, int rim, int many, float y0, float y1, Func<float, float> wide, float lift = 0, float step = 0.0022f, float tooth = 0, float over = 0.35f, float r = 0.0018f, Func<float, float> dip = null)
            {
                for (int i = many - 1; i >= 0; i--) { float a = Mathf.Lerp(y0, y1, i / (float)many), b = Mathf.Lerp(y0, y1, (i + 1 + over) / many); if (i == many - 1) b = y1; float l = lift + step * (many - i) * 0.35f; int k = i; Skin(slot, 18, 5, (u, v) => { float x = 2 * u - 1, y = Mathf.Lerp(a, b, v), w = wide((k + v) / many); return p.P(x * w, y - (dip == null ? 0.012f * (1 - x * x) * v : dip(x) * v) - tooth * v * Math.Abs(Sn(x * 9.42f)), l + step * (1.3f * v)); }, p.C, rim, 0.0022f, r); }
            }
            /// <summary>The same as Skin with exactly so many cells round, for pleats and flutes that must meet them.</summary>
            public void Exact(Action make) { float c = G.C; G.C = 1; make(); G.C = c; }
            /// <summary>A strap or ribbon along a line, lying flat: up says where its face looks.</summary>
            public void Ribbon(int slot, IList<Vector3> line, Func<float, float> wide, float thick, Vector3 face) => G.Loft(slot, line, t => new Vector2(thick, wide(t)), Statue.Edge6, face);
            /// <summary>A torn or whole sheet of cloth hanging down from a line; way(u): how far each thread falls and where.</summary>
            public void Cloth(int slot, int nu, int nv, Func<float, float, Vector3> at, Vector3 inside, int hem = -1, float thick = 0.0022f, int lining = -1) => Skin(slot, nu, nv, at, inside, hem, thick, 0.0020f, false, (u, v) => 0.86f + 0.14f * Sn(u * 19 + v * 3), false, lining);
            /// <summary>A cut stone in a setting on any place.</summary>
            public void Jewel(int hold, int gem, Vector3 at, Vector3 n, float r, float high, int sides = 8, float ry = 0) { if (ry <= 0) ry = r; G.Loft(hold, new[] { at - n * 0.002f, at + n * (high * 0.30f), at + n * (high * 0.42f) }, t => new Vector2(ry, r) * (t < 0.8f ? 1.30f : 1.12f), Statue.Circle(sides * 2), Vector3.up, false, 180); ShCut(G, gem, at + n * (high * 0.25f), n, Vector3.up, r, ry, high, sides); }
            /// <summary>A petal, leaf or feather with a body: from at along way, its face toward face, curling up by curl.</summary>
            public void Petal(int slot, Vector3 at, Vector3 way, Vector3 face, float len, float wide, float curl = 0.25f, float cup = 0.25f, float point = 0.5f, int vein = -1, int nu = 6, int nv = 7, float thick = 0.0014f)
            {
                way = Statue.Unit(way, Vector3.up); var x = Statue.Unit(Vector3.Cross(face, way), Vector3.right); var n = Vector3.Cross(way, x); float Wide(float v) => wide * (float)Sure.Pow(Math.Max(0, Sn(0.10f + 3.04f * (float)Sure.Pow(v, 0.8f + 0.7f * (1 - point)))), 0.75f); Vector3 At(float u, float v) { float q = 2 * u - 1; return at + way * (len * v) + x * (q * Wide(v)) + n * (len * curl * v * v + wide * cup * q * q); }
                ShSkin(G, slot, G.N(nu), G.N(nv), At, q => n, false, (u, v) => 0.80f + 0.20f * v, 150); if (thick > 0) ShSkin(G, slot, G.N(nu), G.N(nv), (u, v) => At(u, v) - n * thick, q => -n, false, (u, v) => 0.6f); if (vein >= 0) G.Loft(vein, Curve(G.N(6), t => At(0.5f, 0.03f + 0.9f * t) + n * 0.0004f), t => Vector2.one * wide * 0.055f * (1.1f - 0.8f * t), Statue.Edge4, x);
            }
            /// <summary>Stitches along a line on a surface.</summary>
            public void Stitch(ShSurf f, int slot, IList<Vector2> p, int n, float len, float r, float lift = 0) { for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n * (p.Count - 1); int k = Math.Min(p.Count - 2, (int)t); var q = Vector2.Lerp(p[k], p[k + 1], t - k); var d = (p[k + 1] - p[k]).normalized; var s = P2(-d.y, d.x) * len; f.Line(slot, new[] { q - s, q + s }, r, r * 1.2f, lift, false, Statue.Edge4, null, false, 3); } }
            public void Rivet(int slot, Vector3 at, Vector3 n, float r) => ShDome(G, slot, at - n * 0.0004f, n, r, r * 0.8f, 8, false, 3);
            /// <summary>A flat-faced rock or shard round 0: points on a ball, pressed flat here and there.</summary>
            public void Rock(int slot, Vector3 at, Vector3 size, int seed, Turn? turn = null)
            {
                var r = new System.Random(seed); var q = turn ?? Turn.None; int nu = 7, nv = 5; var k = new float[(nu + 1) * (nv + 1)]; for (int i = 0; i < k.Length; i++) k[i] = 0.78f + 0.36f * (float)r.NextDouble(); ShSkin(G, slot, nu, nv, (u, v) => { int i = (int)Math.Round(u * nu) % nu, j = (int)Math.Round(v * nv); float a = (i + 0.4f * (j & 1)) * Tau / nu, b = v * 3.1416f, m = j == 0 || j == nv ? 0.92f : k[j * (nu + 1) + i]; var d = V(Sn(b) * Cs(a) * m, Cs(b) * (j == 0 || j == nv ? 0.9f : m), Sn(b) * Sn(a) * m); return at + q * V(d.x * size.x, d.y * size.y, d.z * size.z); }, p => p - at, true, null, 170, true);
            }
            /// <summary>A hewn block with worn edges.</summary>
            public void Block(int slot, Vector3 at, Vector3 half, Turn q, float bevel = 0.12f) { float b = bevel * Math.Min(half.x, Math.Min(half.y, half.z)); var o = new[] { P2(half.x, half.z - b), P2(half.x - b, half.z), P2(-half.x + b, half.z), P2(-half.x, half.z - b), P2(-half.x, -half.z + b), P2(-half.x + b, -half.z), P2(half.x - b, -half.z), P2(half.x, -half.z + b) }; float kx = 1 - b / Math.Min(half.x, half.z); var up = q.Y; ShSkin(G, slot, 8, 5, (u, v) => { int i = (int)Math.Round(u * 8) % 8, j = (int)Math.Round(v * 5); float k = j == 0 || j == 5 ? 0.0001f : j == 1 || j == 4 ? kx : 1, y = j <= 1 ? half.y : j == 2 ? half.y - b : j == 3 ? -half.y + b : -half.y; return at + q * V(o[i].x * k, y, o[i].y * k); }, p => p - at, true, null, 180, true); }
            /// <summary>An edged shard along a way: blade ends, thorns, crystals, splinters. flat: how thin.</summary>
            public void Shard(int slot, Vector3 at, Vector3 way, Vector3 wide, float len, float r, float flat = 0.5f, float mid = 0.35f, int sides = 6, float root = 0.6f) => G.Loft(slot, new[] { at, at + way * (len * mid), at + way * (len * (0.55f + 0.45f * mid)), at + way * len }, t => new Vector2(r, r * flat) * (t < 0.2f ? root : t < 0.5f ? 1 : t < 0.8f ? 0.62f : 0.02f), sides == 6 ? Statue.Edge6 : sides == 4 ? Statue.Edge4 : Statue.Circle(sides), wide, true, 185);
            /// <summary>Links along any line.</summary>
            public void Links(int slot, Vector3 a, Vector3 b, float sag, float link) { float c = G.C; G.C = 1.2f; G.Chain(slot, a, b, sag, link); G.C = c; }
            /// <summary>A round thing turned on a lathe: along n from at, (how far, how wide) pairs.</summary>
            public void Turned(int slot, Vector3 at, Vector3 n, int sides, bool sharp, params float[] yr) { int k = yr.Length / 2; var line = new Vector3[k]; for (int i = 0; i < k; i++) line[i] = at + n * yr[2 * i]; G.Loft(slot, line, t => Vector2.one * Math.Max(0.0002f, yr[2 * (int)Math.Round(t * (k - 1)) + 1]), Statue.Circle(sides), Math.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right, sharp, 165); }
        }

        /// <summary>Breast or back: x to the right as one sees it from outside, y the height above the ground (0.60 the waist, 0.81 the collarbones). Form: what the plate itself does (muscles, a ridge).</summary>
        private sealed class HvTrunk : ShSurf
        {
            private const float Round_ = 0.095f; private readonly HvSmith h; private readonly bool behind; public float Off = 0.0072f; public Func<float, float, float> Form;
            public HvTrunk(HvSmith s, bool back) { h = s; g = s.G; behind = back; out_ = q => V(q.x, 0, q.z); }
            private double Angle(float x) => behind ? Math.PI - x / Round_ : -x / Round_; private float Deep(float x, float y) => Off + (Form == null ? 0 : Form(x, y));
            public override Vector3 P(float x, float y, float lift = 0) => h.On(Angle(x), y, Deep(x, y) + lift);
            public override Vector3 N(float x, float y) { const float e = 0.003f; var q = Vector3.Cross(P(x, y + e) - P(x, y - e), P(x + e, y) - P(x - e, y)); var o = h.On(Angle(x), y); o.y = 0; return Statue.Unit(Vector3.Dot(q, o) < 0 ? -q : q, o); }
            /// <summary>A plate of the usual cut: neck and arms free, down to low. wide: how far round it goes.</summary>
            public static Vector2[] Cut(int n = 64, float low = 0.606f, float wide = 0.136f, float neck = 0.790f, float point = 0) => ShEdge(n, true, 0, neck, 0.030f, neck + 0.006f, 0.052f, 0.815f, 0.076f, 0.812f, 0.082f, 0.778f, 0.094f, 0.745f, wide, 0.724f, wide, 0.700f, wide * 0.97f, low + 0.030f, wide * 0.93f, low + 0.004f, 0.050f, low - point * 0.45f, 0, low - point);
            /// <summary>The whole plate with a rim.</summary>
            public void Plate(int slot, int rim, Vector2[] o = null, float high = 0.0034f, float wide = 0.0030f, float lip = 0.0042f, int side = -1) { o = o ?? Cut(); Relief(slot, o, high, 0.0034f, 0, 0, side < 0 ? slot : side, P2(0, 0.700f), false, -0.004f, null, 9); if (rim >= 0) Line(rim, o, wide, lip, 0, true, Statue.Circle6); }
        }
        /// <summary>A shoulder seen from outside: x toward the front, y toward the neck; 0 is the middle of the pad.</summary>
        private sealed class HvPad : ShSurf
        {
            public readonly Vector3 C; public readonly float M, R; private readonly Vector3 axis, up; private readonly float flare; public Func<float, float, float> Form; public Vector3 Scale = Vector3.one;
            public HvPad(HvSmith h, float m, float r, float el, float fl) { g = h.G; M = m; R = r * (0.4f + 0.6f * h.W); flare = fl; C = Sculptor.M(h.Arm, m) + V(m * -0.014f, -0.004f, -0.001f); axis = V(m * Cs(el), Sn(el), 0); up = V(-m * Sn(el), Cs(el), 0); out_ = q => q - C; }
            public override Vector3 P(float x, float y, float lift = 0) { float l = (float)Sure.Sqrt(x * x + y * y), t = l / R, s = l < 1e-6f ? 0 : Sn(t) / l; var d = axis * Cs(t) + Vector3.forward * (x * s) + up * (y * s); float r = R + lift + (Form == null ? 0 : Form(x, y)) + (y < 0 ? flare * y * y / R : 0); return C + new Vector3(d.x * Scale.x, d.y * Scale.y, d.z * Scale.z) * r; }
            public override Vector3 N(float x, float y) { const float e = 0.003f; var q = Vector3.Cross(P(x, y + e) - P(x, y - e), P(x + e, y) - P(x - e, y)); var o = P(x, y) - C; return Statue.Unit(Vector3.Dot(q, o) < 0 ? -q : q, o); }
        }
        /// <summary>A limb: x round it (0 its front), y from its lower end upward.</summary>
        private sealed class HvLimb : ShSurf
        {
            public readonly Vector3 A, B_; public readonly float Long; private readonly Vector3 y0, x0, z0; private readonly float ra, rb; public Func<float, float, float> Form;
            public HvLimb(Forge f, Vector3 a, Vector3 b, Vector3 front, float r0, float r1, float m) { g = f; A = a; B_ = b; Long = (a - b).magnitude; y0 = (a - b) / Long; z0 = Statue.Unit(front - y0 * Vector3.Dot(front, y0), Vector3.forward); x0 = Vector3.Cross(y0, z0) * -1; ra = r0; rb = r1; out_ = q => { var o = q - B_; return o - y0 * Vector3.Dot(o, y0); }; }
            public override Vector3 P(float x, float y, float lift = 0) { float t = Mathf.Clamp(y / Long, -0.3f, 1.3f), r = Mathf.Lerp(rb, ra, t), a = x / (0.5f * (ra + rb)); r += lift + (Form == null ? 0 : Form(x, y)); return B_ + y0 * y + (z0 * Cs(a) + x0 * Sn(a)) * r; }
            public override Vector3 N(float x, float y) { const float e = 0.003f; var q = Vector3.Cross(P(x, y + e) - P(x, y - e), P(x + e, y) - P(x - e, y)); var o = out_(P(x, y)); return Statue.Unit(Vector3.Dot(q, o) < 0 ? -q : q, o); }
            /// <summary>A plate all round, from y0 to y1.</summary>
            public void Tube(int slot, int rim, float a, float b, float lift = 0) { float half = 3.1416f * 0.5f * (ra + rb); ShSkin(g, slot, g.N(22), g.N(7), (u, v) => P(half * (2 * u - 1), Mathf.Lerp(b, a, v), lift), out_, true); if (rim >= 0) foreach (float y in new[] { a, b }) g.S.Loft(rim, Curve(g.N(22), t => P(half * (2 * t - 1), y, lift)), t => Vector2.one * 0.0026f, Statue.Circle6, Vector3.up, One(g.Bone), false, 190); }
        }
    }
}
