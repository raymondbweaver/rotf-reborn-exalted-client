using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Accessories as their wearer sees them: the item's own model fitted to our own hand. A ring's hole is looked for and laid round the thumb, the only place on the hand
    // that looks at us in every grip (measured: the other fingers show us their insides), its stone turned our way; toward the grip and the other fingers it is as thin as a ring must be there. What is worn on the forearm goes over the end of the sleeve. What hangs elsewhere on the body is not seen and not made.
    public static partial class Sculptor
    {
        /// <summary>Where on our own arm a thing sits. Finger: the space of the thumb's middle bone (HandRig.Thumb + 1; z along it, y its back), OwnRingAt along it. Wrist: the forearm's (0 the wrist, z toward the hand, y the back). Both: on both arms.</summary>
        public enum OwnPlace : byte { None, Finger, Wrist, Both } public const float OwnRingAt = 0.0125f;
        /// <summary>What it has to fit over: 0 skin and a cuff of cloth, 1 leather, 2 steel.</summary>
        public static Statue OwnJewel(string name, Flat f, int seed, int over, out OwnPlace place)
        {
            place = OwnPlace.None; bool finger = false, left = false, right = false; if (!relics.Value.Worn.TryGetValue(name, out var how)) return null;
            if (raOwn.TryGetValue(name, out var fitted)) { place = OwnPlace.Wrist; var o = new Statue { Rig = new Rig(), High = 0.2f }; for (int i = 0; i < 3; i++) o.Rig.Bone(Vector3.zero, 0); var kit = new Kit(); var g = Bench(o, kit, f, name, 9, seed, true); g.C = 1.15f; fitted(g, over); o.Slots = kit.Slots.ToArray(); o.Fire(); RaMelt(o, 0, 0, 9000, 0.0002f); return o; }
            // where is it worn? put on, but not fired: that takes no time
            { var s = new Statue(); s.Rig = new Rig(); Skeleton0(s); var g = Bench(s, new Kit(), f, name, 9, seed, true); g.Bone = Motion.Chest; how(g); void On(int b) { finger |= b == Motion.LHand || b == Motion.RHand; left |= b == Motion.LFore; right |= b == Motion.RFore; } foreach (var c in s.Corners) On(c.B0); foreach (var part in s.Parts) foreach (var l in part.Lumps) On(l.Bone); }
            if (finger) { place = OwnPlace.Finger; var own = Item(name, 9, f, seed, false, out _); return own == null ? null : RaOnFinger(own, over); } if (!left && !right) return null;
            place = left && right ? OwnPlace.Both : OwnPlace.Wrist; Statue worn; raNear = true; try { worn = Trinket(name, 9, f, seed); } finally { raNear = false; } return worn == null ? null : RaOnWrist(worn, left ? Motion.LFore : Motion.RFore, over);
        }

        /// <summary>The hole of a ring that stands upright: its middle and how wide it is.</summary>
        internal static void RaHole(Statue s, out Vector2 mid, out float r)
        {
            var p = new List<Vector2>(); void Put(Vector3 q) { if (Math.Abs(q.z) < 0.009f) p.Add(new Vector2(q.x, q.y)); } foreach (var c in s.Corners) Put(c.At); for (int t = 0; t + 2 < s.Index.Count; t += 3) for (int j = 0; j < 3; j++) { Vector3 u = s.Corners[s.Index[t + j]].At, v = s.Corners[s.Index[t + (j + 1) % 3]].At; if (s.Index[t + j] > s.Index[t + (j + 1) % 3] || (u - v).sqrMagnitude < 0.000025f) continue; for (int m = 1; m < 4; m++) Put(Vector3.Lerp(u, v, m / 4f)); } /* long edges have places between their ends too */ mid = new Vector2(0, -0.024f); r = 0.036f; float best = 0; var near = new float[16]; var bins = new int[62]; float step = 0.004f, x0 = -0.012f, x1 = 0.0121f, y0 = -0.052f, y1 = 0.0121f; for (int pass = 0; pass < 2; pass++)
            {
                for (float x = x0; x <= x1; x += step) for (float y = y0; y <= y1; y += step) {
                    // how wide it is free but for a hair: an orbit or a fish in the hole must not make it small
                    Array.Clear(bins, 0, 62); for (int i = 0; i < 16; i++) near[i] = 1; foreach (var q in p) { float dx = q.x - x, dy = q.y - y, d = dx * dx + dy * dy; if (d >= 0.0036f) continue; float l = (float)Math.Sqrt(d); bins[(int)(l * 1000)]++; int k = (int)((Math.Atan2(dy, dx) / 6.2832 + 1) * 16) & 15; if (l > 0.012f && l < near[k]) near[k] = l; }
                    int sum = 0, b = 0; while (b < 60 && (sum += bins[b]) <= p.Count * 0.015f) b++; float free = b * 0.001f; if (free <= best) continue; int closed = 0; foreach (float n in near) if (n < 0.06f) closed++; if (closed < 13) continue; best = free; mid = new Vector2(x, y); r = free;
                }
                x0 = mid.x - step; x1 = mid.x + step; y0 = mid.y - step; y1 = mid.y + step; step = 0.001f;
            }
        }
        /// <summary>Worn things whose shape on the body would not do close to our eyes: made for the forearm's space at once.</summary>
        private static readonly Dictionary<string, Action<Forge, int>> raOwn = new Dictionary<string, Action<Forge, int>> { ["2WarriorST3"] = RaHookOwn, ["Bracer of the Guardian"] = RaGuardianOwn };
        private const float raFacing = 1.30f; // how far round the arm, from its back toward the thumb, the best side of a thing is turned: that is where we look at it from
        /// <summary>The outside of the sleeve at a place along the forearm (z is less than 0 there), a little room included: SleeveForge's cuff, bracer or bell.</summary>
        private static void RaSleeve(int over, float z, out float w, out float h) { float s = Math.Max(0, -z); if (over == 0) { float puff = 0.0070f * RaSoft((s - 0.034f) / 0.020f) + 0.03f * Math.Max(0, s - 0.05f); w = 0.0376f + puff; h = 0.0294f + puff * 1.15f; } else if (over == 1) { w = 0.0378f + 0.036f * s; h = 0.0296f + 0.068f * s; } else { float bell = 0.150f * Math.Min(s, 0.10f); w = 0.0388f + bell; h = 0.0305f + bell * 1.12f; } }
        /// <summary>A place on the sleeve: a round the arm (0 the best side), off above it.</summary>
        private static Vector3 RaOnSleeve(int over, float a, float z, float off) { a += Tau * 0.25f + raFacing; RaSleeve(over, z, out float w, out float h); return V(Cs(a) * (w + off), Sn(a) * (h + off), z); } private static Vector3 RaOffSleeve(int over, float a, float z) { a += Tau * 0.25f + raFacing; RaSleeve(over, z, out float w, out float h); return V(Cs(a) / w, Sn(a) / h, 0).normalized; }
        /// <summary>A band of leather or metal round the sleeve's end: from, to along the arm, off how far from it.</summary>
        private static void RaCuff(Forge g, int slot, int over, float from, float to, float off, float thick)
        {
            Vector3 At(float a, float z, float o) => RaOnSleeve(over, a, z, off + o); var b = new RaBench(g); foreach (float m in new[] { 0f, 0.5f }) b.Patch(slot, (u, v) => At((m + u * 0.5f) * Tau, Mathf.Lerp(from, to, v), thick), (u, v) => At((m + u * 0.5f) * Tau, Mathf.Lerp(from, to, v), 0), 26, 5);
        }
        private static void RaHookOwn(Forge g, int over)
        {
            int hide = g.Mat(Stuff.Leather, 0x4A342A), gold = g.Mat(Stuff.Gold, 0xFFA020), stud = g.Mat(Stuff.Gold, 0xF0B838); RaCuff(g, hide, over, -0.088f, -0.012f, 0, 0.0034f); RaCuff(g, gold, over, -0.020f, -0.013f, 0.0030f, 0.0022f); RaCuff(g, gold, over, -0.086f, -0.079f, 0.0030f, 0.0022f); var b = new RaBench(g); for (int i = 0; i < 5; i++) foreach (float m in new[] { -1f, 1 }) b.Dot(stud, RaOnSleeve(over, m * 0.62f, -0.028f - 0.0105f * i, 0.0038f), 0.0024f);
            // the hook lies along the back of the arm, its cup strapped down, its point beyond the knuckles' side and looking away from us
            { var n = RaOffSleeve(over, 0, -0.045f); var at = RaOnSleeve(over, 0, -0.045f, 0.0180f); var up = (V(0, 0, 1) + n * 0.12f).normalized; var x = -(n - up * Vector3.Dot(n, up)).normalized; RaPut(g, 0, at, new Turn(x, up, Vector3.Cross(x, up)), 0.56f, RaHook, 1.05f, true, 9000); foreach (float z in new[] { -0.080f, -0.066f }) g.Tube(hide, g.Way(12, t => RaOnSleeve(over, -0.50f + 1.0f * t, z, 0.0035f + 0.0300f * (float)Math.Pow(Math.Max(0, Sn(t * 3.1416f)), 0.55))), t => 0.0030f, 7); }
        }
        private static void RaGuardianOwn(Forge g, int over)
        {
            // three plates that slide over each other, wide as a giant's wrist; the eye in the last one looks at whoever wears it
            var b = new RaBench(g); int bronze = g.Mat(Stuff.Chitin, 0x9A5814, 1), dull = g.Mat(Stuff.Chitin, 0x5C340E, 1), edge = g.Mat(Stuff.Gold, 0xB06820, 0.75f), eye = g.Mat(Stuff.Glow, 0xFFA428, 1, 0.1f), amber = g.Mat(Stuff.Slime, 0xD86808, 1, 0.45f), scar = g.Mat(Stuff.Steel, 0xE8C890, 1.1f); Vector3 On(float a, float z, float off) => RaOnSleeve(over, a, z, off);
            for (int i = 0; i < 3; i++) { float z1 = -0.012f - 0.044f * i, z0 = z1 - 0.050f, off = 0.0030f + 0.0040f * i; RaCuff(g, i == 1 ? dull : bronze, over, z0, z1, off, 0.0040f); RaCuff(g, edge, over, z1 - 0.0045f, z1, off + 0.0028f, 0.0032f); for (int k = 0; k < 12; k++) { float a = (k + 0.5f) * Tau / 12; b.Dot(edge, On(a, z1 - 0.030f, off + 0.0044f), 0.0026f); } } RaCuff(g, edge, over, -0.156f, -0.150f, 0.0125f, 0.0044f);
            for (int i = 0; i < 4; i++) g.Horn(edge, On(0, -0.066f - 0.0235f * i, 0.0085f + 0.0024f * i), (RaOffSleeve(over, 0, -0.07f) + V(0, 0, 0.25f)).normalized, V(0, 0, 0.6f), 0.0190f + 0.0015f * i, 0.0058f, 0, 7); foreach (float m in new[] { -1f, 1 }) for (int i = 0; i < 4; i++) { float a = m * (0.62f + 0.05f * i), z = -0.040f - 0.030f * i; var n = RaOffSleeve(over, a, z); b.Rune(eye, On(a, z, 0.0080f + 0.0030f * i), n, V(0, 0, 1), 0.0130f, i * 3 + (m > 0 ? 1 : 4), 0.085f); }
            { var n = RaOffSleeve(over, 0, -0.0355f); var c = On(0, -0.0355f, 0.0070f); var x = Vector3.Cross(n, V(0, 0, 1)).normalized; g.Ring(edge, c, n, 0.0125f, 0.0030f); b.Cabochon(amber, c, n, Vector3.forward, 0.0115f, 0.62f); g.Loft(eye, new[] { c + n * 0.0064f, c + n * 0.0078f }, t => new Vector2(0.0018f, 0.0082f), Statue.Edge4, x, true); for (int i = 0; i < 8; i++) { float a = i * Tau / 8 + 0.39f; var o = x * Cs(a) + V(0, 0, Sn(a)); g.Horn(edge, c + o * 0.0130f, (o + n * 0.15f).normalized, n * -0.3f, 0.0088f, 0.0026f, 0, 5); } }
            foreach (var (a, z, a1, z1) in new[] { (-0.9f, -0.030f, -0.65f, -0.046f), (0.9f, -0.070f, 0.6f, -0.062f), (-0.8f, -0.108f, -0.5f, -0.124f) }) g.Tube(scar, new[] { On(a, z, 0.0078f), On((a + a1) / 2, (z + z1) / 2, 0.0088f), On(a1, z1, 0.0088f) }, t => 0.0008f * (0.3f + Sn(t * 3.14f)), 4);
        }

        private static float RaSoft(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        private static float RaMost(float d, float most) => d <= 0 ? d : most * (1 - (float)Math.Exp(-d / most));

        private const float raTurned = 1.13f; // how far the stone is turned from the thumb's back toward us
        private static Statue RaOnFinger(Statue own, int over)
        {
            // how thick the thumb is there with what it wears, and how thin a ring must be where it lies on the grip and on the other fingers
            float finger = over == 2 ? 0.0159f : 0.0099f, side = 0.0017f, palm = 0.0009f; RaHole(own, out var mid, out float hole); float k = finger / hole, cs0 = Cs(raTurned), sn0 = Sn(raTurned); var at = own.Corners; var inside = new bool[at.Count];
            for (int i = 0; i < at.Count; i++)
            {
                var c = at[i]; float x = (c.At.x - mid.x) * k, y = (c.At.y - mid.y) * k, big = 1 + 0.26f * RaSoft((y / finger - 0.85f) / 0.35f) * RaSoft((y - finger * 0.8f) / (Math.Abs(x) + 1e-5f)); x *= big; y = finger + (y - finger) * (y > finger ? big : 1); float r = (float)Math.Sqrt(x * x + y * y), d = r - finger; inside[i] = d < -finger * 0.14f; if (r < 1e-5f) { x = 0; y = r = 1e-5f; } float up = RaSoft((y / r - 0.40f) / 0.34f); float hx = (x * cs0 - y * sn0) / r, hy = (x * sn0 + y * cs0) / r; /* on the thumb: right and back */
                float round = over == 2 ? Mathf.Lerp(finger, 0.0110f, RaSoft((0.10f - hy) / 0.55f)) : finger; /* the steel covers only the back of the thumb */ float thin = Mathf.Lerp(side, palm, RaSoft((Math.Max(hx, -hy) - 0.35f) / 0.35f)); d = Math.Max(d, 0); d = Mathf.Lerp(RaMost(d, thin), RaMost(d, 0.032f), up); float z = c.At.z * k * big; z = Math.Sign(z) * RaMost(Math.Abs(z), 0.016f);
                c.At = V(hx * (round + d), hy * (round + d) - 0.0004f, z); var n = c.Normal; c.Normal = V(n.x * cs0 - n.y * sn0, n.x * sn0 + n.y * cs0, n.z); c.B0 = c.B1 = c.B2 = c.B3 = 0; c.W0 = 255; c.W1 = c.W2 = c.W3 = 0; at[i] = c;
            }
            var keep = new List<int>(); for (int t = 0; t + 2 < own.Index.Count; t += 3) if (!(inside[own.Index[t]] && inside[own.Index[t + 1]] && inside[own.Index[t + 2]])) { keep.Add(own.Index[t]); keep.Add(own.Index[t + 1]); keep.Add(own.Index[t + 2]); } own.Index.Clear(); own.Index.AddRange(keep); RaMelt(own, 0, 0, 5000, 0.00025f); return own;
        }

        private static Statue RaOnWrist(Statue worn, int bone, int over)
        {
            // out of the body's arm into the arm of our own eyes: along it, and what looked outward looks up from the back of the hand
            float m = bone == Motion.LFore ? 1 : -1; Vector3 e = M(raElbow, m), h = M(raWrist, m), z = (h - e).normalized, y = V(-m, 0.10f, 0.35f); y = (y - z * Vector3.Dot(y, z)).normalized; var x = Vector3.Cross(y, z); var to = new Dictionary<int, int>(); var at = new List<Corner>(); var index = new List<int>(); for (int t = 0; t + 2 < worn.Index.Count; t += 3) { if (worn.Corners[worn.Index[t]].B0 != bone) continue; for (int j = 0; j < 3; j++) { int i = worn.Index[t + j]; if (!to.TryGetValue(i, out int q)) { to[i] = q = at.Count; var c = worn.Corners[i]; var p = c.At - h; c.At = V(Vector3.Dot(p, x), Vector3.Dot(p, y), Vector3.Dot(p, z)); c.Normal = V(Vector3.Dot(c.Normal, x), Vector3.Dot(c.Normal, y), Vector3.Dot(c.Normal, z)); c.B0 = c.B1 = c.B2 = c.B3 = 0; c.W0 = 255; c.W1 = c.W2 = c.W3 = 0; at.Add(c); } index.Add(q); } }
            var radius = new List<float>(); float near = 1, far = -1; foreach (var c in at) { float r = (float)Math.Sqrt(c.At.x * c.At.x + c.At.y * c.At.y); if (r > 0.018f && r < 0.060f) { radius.Add(r); near = Math.Min(near, c.At.z); far = Math.Max(far, c.At.z); } } if (radius.Count < 8) return null; radius.Sort(); float inner = radius[radius.Count / 25]; RaSleeve(over, -0.02f, out float wide, out float high); float k = (wide + high) * 0.5f / inner, len = (far - near) * k, from = len > 0.036f ? -0.004f - len : -0.022f - len * 0.5f, cf = Cs(raFacing), sf = Sn(raFacing);
            for (int i = 0; i < at.Count; i++) { var c = at[i]; float px = c.At.x * cf - c.At.y * sf, py = c.At.x * sf + c.At.y * cf, zz = from + (c.At.z - near) * k; RaSleeve(over, zz, out wide, out high); c.Normal = V(c.Normal.x * cf - c.Normal.y * sf, c.Normal.x * sf + c.Normal.y * cf, c.Normal.z); float r = (float)Math.Sqrt(px * px + py * py); if (r < 1e-5f) r = 1e-5f; float cs = px / r, sn = py / r, oval = wide * high / (float)Math.Sqrt(high * high * cs * cs + wide * wide * sn * sn), d = Math.Max(0, r - inner) * k; d = RaMost(d, 0.075f); c.At = V(cs * (oval + d), sn * (oval + d), zz); at[i] = c; }
            var o = new Statue { Rig = worn.Rig, Slots = worn.Slots, High = worn.High }; o.Corners.AddRange(at); o.Index.AddRange(index); RaMelt(o, 0, 0, 8000, 0.00015f); return o;
        }
    }
}
