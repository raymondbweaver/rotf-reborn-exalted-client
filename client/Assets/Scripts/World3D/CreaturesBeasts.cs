using System;
using System.Collections.Generic;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Tools for beasts: places found on a finished surface, and what grows, bleeds and hangs there.</summary>
    public static partial class Sculptor
    {
        /// <summary>A beast on the bench: its parts and the places others hang things on.</summary>
        private sealed class BsBody
        {
            public readonly Statue S = new Statue(); public readonly Rig R = new Rig(); public readonly Kit K = new Kit(); public Part Skin, Hind; public Coat C; public int Seed, Chest, Hide, Claw, Tooth, Mouth, Eye, Fur, Fur2, Wound, Wet, Dark; public Seat Head; public Vector3 Nape, Withers, Rump, Mid; public float L, H, Deep, Wide, TailThick = 0.03f; public List<Vector3> Arch; /* the line inside the neck, from its root to the skull */ public System.Random Rnd;
            public BsBody(Coat c, int seed) { C = c; Seed = seed; Rnd = new System.Random(seed * 7 + 3); S.Rig = R; }
            public float Any(float a, float b) => a + (float)Rnd.NextDouble() * (b - a);
            public bool Sea; /* its shell has lain in water */ public Statue Fire(float high, float wide, int goal) { Even(S, K); if (!Sea) for (int i = 0; i < K.Slots.Count; i++) if (K.Slots[i].Stuff == Stuff.Shell && K.Slots[i].Size > 0.9f) { var q = K.Slots[i]; q.Size = 0.9f; K.Slots[i] = q; } /* below 0.95: no barnacles, once Hide3D.cginc looks at it */ S.Slots = K.Slots.ToArray(); S.High = high; S.Wide = wide; S.Goal = S.Index.Count / 3 + goal; S.Fire(); return S; }
        }

        // ---- places on a surface

        /// <summary>From outside inward along dir until the skin: where, which way it faces, which bone holds it.</summary>
        private static bool BsHit(Part p, Vector3 from, Vector3 dir, out Vector3 at, out Vector3 n, out int bone, float far = 1.2f)
        {
            if (p.L == null || p.L.Length != p.Lumps.Count) p.Ready(); dir = Statue.Unit(dir, Vector3.down); at = from; float gone = 0; for (int i = 0; i < 90 && gone < far; i++) { float d = p.Far(at); if (d < 0.0008f) break; d = Math.Max(0.0012f, d * 0.85f); at += dir * d; gone += d; }
            n = BsUp(p, at); bone = BsBone(p, at); return gone < far;
        }
        private static Vector3 BsUp(Part p, Vector3 at) { const float e = 0.004f; return Statue.Unit(V(p.Far(at + V(e, 0, 0)) - p.Far(at - V(e, 0, 0)), p.Far(at + V(0, e, 0)) - p.Far(at - V(0, e, 0)), p.Far(at + V(0, 0, e)) - p.Far(at - V(0, 0, e))), Vector3.up); }
        private static int BsBone(Part p, Vector3 at) { float best = 1e9f; int bone = 0; foreach (var l in p.L) if (l.Op == Lump.Ops.Add) { float d = l.Far(at); if (d < best) { best = d; bone = l.Along(at) > 0.5f ? l.Bone2 : l.Bone; } } return bone; }
        /// <summary>Any place on the body, chosen by lot: from is asked first whether the place is wanted.</summary>
        private static void BsStrew(BsBody b, Part p, int n, Func<Vector3, Vector3, bool> want, Action<Vector3, Vector3, int, int> put)
        {
            p.Ready(); var adds = new List<int>(); float all = 0; for (int i = 0; i < p.L.Length; i++) if (p.L[i].Op == Lump.Ops.Add) { adds.Add(i); all += p.L[i].Ball; } int done = 0; for (int tries = 0; tries < n * 9 && done < n; tries++)
            {
                float t = b.Any(0, all); int k = 0; foreach (int i in adds) { k = i; t -= p.L[i].Ball; if (t <= 0) break; } var o = V(b.Any(-1, 1), b.Any(-1, 1), b.Any(-1, 1)); if (o.sqrMagnitude > 1 || o.sqrMagnitude < 0.01f) continue; o = o.normalized; ref var l = ref p.L[k]; var mid = Vector3.Lerp(l.A, l.Kind == Lump.Kinds.Cone ? l.B : l.A, b.Any(0, 1)); if (!BsHit(p, mid + o * (l.Ball + 0.10f), -o, out var at, out var up, out int bone, l.Ball * 2 + 0.2f) || !want(at, up)) continue; put(at, up, bone, done++);
            }
        }

        // ---- what grows

        /// <summary>A lock of fur: hairs that rise from the skin, bend with their way and end where they like. stiff: 1 stands up, 0 lies flat.</summary>
        private static void BsLock(BsBody b, int slot, Vector3 at, Vector3 up, Vector3 way, float len, float wide, float stiff, int bone, byte shade = 255, float sag = 0.25f)
        {
            way = Statue.Unit(way - up * Vector3.Dot(way, up), V(0, -1, 0)); var d = way * (1 - 0.55f * stiff) + up * (0.25f + 0.85f * stiff); const int n = 3; var line = new Vector3[n + 1]; var p = at - up * 0.006f; for (int i = 0; i <= n; i++) { line[i] = p; p += d.normalized * (len / n); d += way * 0.22f + V(0, -sag, 0) * (0.5f + 0.3f * i); } b.S.Hairs(slot, line, wide, at - up * 0.12f, One(bone), b.Rnd.Next(1, 9999), shade);
        }
        /// <summary>A clump of matted fur with a body of its own: flat, bent, pointed.</summary>
        private static void BsClump(BsBody b, int slot, Vector3 at, Vector3 up, Vector3 way, float len, float r, int bone, float stiff = 0.4f)
        {
            way = Statue.Unit(way - up * Vector3.Dot(way, up), V(0, -1, 0)); int from = b.S.Corners.Count; var mid = at + (up * (0.30f + 0.5f * stiff) + way * (0.55f - 0.25f * stiff)) * len; Spike(b.S, slot, at - up * r * 0.7f, mid, at + (up * (0.12f + 0.75f * stiff) + way * (1 - 0.35f * stiff)) * len, r, bone, 3, 5); for (int i = from; i < b.S.Corners.Count; i++) { var q = b.S.Corners[i]; q.Shade = 128; q.Edge = 140; b.S.Corners[i] = q; }
        }
        /// <summary>A coat over a body: which way it lies, how long it is there.</summary>
        private static void BsCoat(BsBody b, Part p, int n, Func<Vector3, Vector3, float> len, Func<Vector3, Vector3, Vector3> way, float wide = 0.030f, float stiff = 0.25f, float cards = 1)
        {
            BsStrew(b, p, n, (at, up) => at.y > 0.05f && len(at, up) > 0.012f, (at, up, bone, i) => { float l = len(at, up) * b.Any(0.75f, 1.3f); var w = way(at, up) + V(b.Any(-0.3f, 0.3f), b.Any(-0.2f, 0.2f), b.Any(-0.2f, 0.2f)); if (b.Any(0, 1) < cards) BsLock(b, i % 3 == 0 ? b.Fur2 : b.Fur, at, up, w, l * 1.35f, wide * b.Any(0.8f, 1.35f), stiff, bone, (byte)b.Any(150, 255)); else BsClump(b, b.Hide, at, up, w, l, wide * 0.42f, bone, stiff); });
        }

        // ---- what hurts

        /// <summary>A tooth of its own: length, lean and wear differ from its neighbours; some are broken off.</summary>
        private static void BsTooth(BsBody b, in Seat f, float x, float y, float z, float len, float r, int bone, float side = 0, float ahead = 0, float broken = 0.12f)
        {
            float l = len * b.Any(0.72f, 1.25f), a = b.Any(-0.0035f, 0.0035f), c = b.Any(-0.004f, 0.004f); bool stump = b.Any(0, 1) < broken; if (stump) l *= 0.45f; var top = f.P(x + side + a, y + l, z + ahead * 0.5f + c); Spike(b.S, b.Tooth, f.P(x, y - Math.Sign(len) * 0.004f, z), f.P(x + side * 0.45f, y + l * 0.55f, z + ahead + c * 0.3f), top, r * f.S * (stump ? 1.15f : 1), bone, stump ? 2 : 3, 5);
        }
        /// <summary>Spittle: a thread that thins in the middle and ends in a drop.</summary>
        private static void BsDrool(BsBody b, Vector3 at, float len, float r, int bone, float swing = 0)
        {
            b.S.Loft(b.Wet, Curve(6, t => at + V(swing * t * t, -len * t, 0.004f * Sn(t * 7))), t => Vector2.one * r * (t < 0.15f ? 1.1f : 0.34f + 1.05f * Smooth(0.72f, 0.94f, t) * (t > 0.99f ? 0.3f : 1)), Statue.Circle6, Vector3.right, One(bone), false);
        }
        /// <summary>A web between two threads or a thread alone, sagging.</summary>
        private static void BsThread(BsBody b, int slot, Vector3 a, Vector3 e, float sag, float r, int bone, int other = -1) => b.S.Loft(slot, Curve(6, t => Vector3.Lerp(a, e, t) - V(0, sag * 4 * t * (1 - t), 0)), t => Vector2.one * r, Statue.Edge4, V(0.3f, 0.9f, 0.1f), t => (bone, other < 0 ? bone : other, t), false);
        /// <summary>An open wound: a hollow in the skin with wet flesh in it and lips round it. Before Fire; the part must be Ready no more after.</summary>
        private static void BsGash(BsBody b, Part p, Vector3 from, Vector3 dir, Vector3 along, float len, float wide)
        {
            if (!BsHit(p, from, dir, out var at, out var n, out int bone)) return; along = Statue.Unit(along - n * Vector3.Dot(along, n), Vector3.forward); var x = Vector3.Cross(n, along); var t = new Turn(x, n, along); p.Lumps.Add(Ball(at, V(wide * 1.7f, wide * 0.55f, len * 1.15f), bone, 0.010f, t)); p.Lumps.Add(Cut(Ball(at + n * wide * 0.35f, V(wide, wide * 0.95f, len), bone, 0, t), 0.004f)); var w = b.S.Add(b.Wound, 0.0075f); w.Shy = w.Shown = true; w.Rough = 0.002f; w.RoughSize = 140; w.Lumps.Add(Ball(at - n * wide * 0.34f, V(wide * 1.05f, wide * 0.60f, len * 1.02f), bone, 0, t)); for (int i = 0; i < 3; i++) w.Lumps.Add(Cone(at - n * wide * 0.05f + x * wide * (i - 1) * 0.5f - along * len * 0.7f, at - n * wide * 0.05f + x * wide * (i - 1) * 0.4f + along * len * 0.7f, wide * 0.16f, wide * 0.12f, bone, 0.004f)); // sinews across it
        }
        /// <summary>Blisters, warts and boils in a heap.</summary>
        private static void BsBoils(BsBody b, Part p, int slot, int n, Func<Vector3, Vector3, bool> want, float small, float big) => BsStrew(b, p, n, want, (at, up, bone, i) => { float r = b.Any(small, big); b.S.Loft(slot, Curve(5, t => at + up * (r * (1.5f * t - 0.5f))), t => Vector2.one * r * (t > 0.98f ? 0.12f : Bead(0.25f + 0.75f * t)), Statue.Circle8, Vector3.right, One(bone), false, 150, 0, 255); });

        /// <summary>The slots every beast needs, in the colours of its picture.</summary>
        private static void BsPaint(BsBody b, Stuff hide, in Swatch main, Color32 second, float light = 1, int tooth = 0xCDBB8C, int claw = 0x6A5A48, float size = 1)
        {
            var k = b.K; b.Hide = HideOf(k, hide, hide == Stuff.Hide ? BsVivid(main, 1.55f) : main, second, light, size); b.Claw = k.Of(Stuff.Horn, Read.Plain(claw)); b.Tooth = k.Of(Stuff.Horn, Read.Plain(tooth), 1.1f); b.Mouth = k.Of(Stuff.Maw, Read.Plain(0x7A1A1C)); b.Eye = k.Of(Stuff.Orb, b.C.Lit ? b.C.Eye : Read.Plain(0xFFB030), 1, 1.7f); b.Fur = k.Of(Stuff.Hair, main, light * (Read.Light(main.Color) > 0.5f ? 1.25f : 0.85f)); b.Fur2 = k.Of(Stuff.Hair, main, light * (Read.Light(main.Color) > 0.5f ? 1.5f : 1.25f)); b.Wound = k.Of(Stuff.Maw, Read.Plain(0x9A2018)); b.Wet = k.Of(Stuff.Slime, Read.Plain(0x5E665C), 0.8f); b.Dark = k.Of(Stuff.Leather, Read.Plain(0x14100F));
        }
        /// <summary>A ball with no more corners than its size deserves.</summary>
        private static void BsBead(Statue s, int slot, Vector3 at, float r, int bone, float high = 1) { int sides = r < 0.007f ? 5 : r < 0.013f ? 6 : 9, rings = r < 0.007f ? 3 : r < 0.013f ? 5 : 7; s.Loft(slot, Curve(rings, t => at + V(0, r * high * -Cs(t * 3.1416f), 0)), t => Vector2.one * Math.Max(0.0004f, r * Sn(t * 3.1416f)), Statue.Circle(sides), Vector3.right, One(bone), false); }
        /// <summary>The same colour stronger: the shader of scales takes much of it away, and players know their beasts by colour.</summary>
        private static Swatch BsVivid(in Swatch w, float by) { var c = w.Color; float l = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f; byte Q(float v) => (byte)Mathf.Clamp(l + (v - l) * by, 0, 255); return new Swatch { Color = new Color32(Q(c.r), Q(c.g), Q(c.b), 255), Count = 1 }; }
        private static Swatch BsRgb(int rgb) => Read.Plain(rgb);
        /// <summary>Straight down onto a part; the given height where it is missed.</summary>
        private static Vector3 BsOn(Part p, float x, float z, float up, float none) => BsHit(p, V(x, 1.1f, z), Vector3.down, out var at, out var n, out _, 1.3f) ? at + n * up : V(x, none, z);
        private static Vector3 BsWave(Vector3 a, Vector3 b, float t, Vector3 off) => Vector3.Lerp(a, b, t) + off * Sn(t * 3.1416f);
    }
}
