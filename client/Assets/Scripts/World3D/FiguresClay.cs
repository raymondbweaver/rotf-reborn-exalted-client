using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>What a part of a figure is made of. The numbers go to Figure3D.shader.</summary>
    public enum Stuff { Cloth = 0, Leather = 1, Steel = 2, Gold = 3, Skin = 4, Hair = 5, Fur = 6, Scale = 7, Bone = 8, Wood = 9, Stone = 10, Slime = 11, Ghost = 12, Flame = 13, Crystal = 14, Chitin = 15, Flesh = 16, Eye = 17, Glow = 18, Leaf = 19, Feather = 20, /* monsters: Hide3D.cginc */ Hide = 30, Shell = 31, Rock = 32, Relic = 33, Maw = 34, Horn = 35, Orb = 36, Pelt = 37, Wing = 38, /* sculpted people: pictures of skin, of hairs on a sheet, an eyeball */ Face = 40, Card = 41, Ball = 42, Strand = 43 }

    /// <summary>A lump of clay: a shape given by how far any point is from its surface. Lumps of one part melt into each other.</summary>
    public struct Lump
    {
        public enum Kinds : byte { Cone, Ball, Box, Band, Skirt }
        public enum Ops : byte { Add, Cut, Keep }
        public Kinds Kind; public Ops Op; public Vector3 A, B, X, Y, Z, Size; public float Ra, Rb, Round, K, Taper, Folds, Deep; public byte Bone, Bone2; // Bone2: the bone at the end B
        private float len, slope, sx, cosine; private Vector3 dir; internal Vector3 Mid; internal float Ball; // a sphere round all of it

        /// <summary>Works out what every measurement needs again.</summary>
        public void Ready()
        {
            Vector3 lo = Vector3.one * 1e9f, hi = -lo; Box(ref lo, ref hi); Mid = (lo + hi) / 2; Ball = (hi - lo).magnitude / 2; if (Kind != Kinds.Cone) return; dir = B - A; len = dir.magnitude; dir = len > 1e-6f ? dir / len : Vector3.up; slope = len > 1e-6f ? Mathf.Clamp((Ra - Rb) / len, -0.98f, 0.98f) : 0; sx = Size.x > 0 ? 1 / Size.x : 1; cosine = (float)Sure.Sqrt(1 - slope * slope);
        }

        public float Along(Vector3 p) => Kind == Kinds.Cone ? Mathf.Clamp01(Vector3.Dot(p - A, dir) / Math.Max(1e-5f, len)) : Kind == Kinds.Skirt ? Mathf.Clamp01((A.y - p.y) / Math.Max(1e-5f, Size.y)) : 0;

        public float Far(Vector3 p)
        {
            float x = p.x - A.x, y = p.y - A.y, z = p.z - A.z;
            switch (Kind)
            {
                case Kinds.Cone:
                {
                    if (sx != 1) { float u = (x * X.x + y * X.y + z * X.z) * (sx - 1); x += X.x * u; y += X.y * u; z += X.z * u; } // flat sections: narrower space across X
                    float h = x * dir.x + y * dir.y + z * dir.z, rr = (float)Sure.Sqrt(Math.Max(0, x * x + y * y + z * z - h * h)), c = cosine, t = h * c - rr * slope; // round cone
                    if (t <= 0) return (float)Sure.Sqrt(h * h + rr * rr) - Ra; if (t >= len * c) { float e = h - len; return (float)Sure.Sqrt(e * e + rr * rr) - Rb; } return rr * c + h * slope - Ra;
                }
                case Kinds.Ball:
                {
                    float a = x * X.x + y * X.y + z * X.z, b = x * Y.x + y * Y.y + z * Y.z, c = x * Z.x + y * Z.y + z * Z.z; a /= Size.x; b /= Size.y; c /= Size.z; float k0 = (float)Sure.Sqrt(a * a + b * b + c * c); a /= Size.x; b /= Size.y; c /= Size.z; float k1 = (float)Sure.Sqrt(a * a + b * b + c * c);
                    return k1 < 1e-6f ? -Math.Min(Size.x, Math.Min(Size.y, Size.z)) : k0 * (k0 - 1) / k1;
                }
                case Kinds.Box:
                {
                    float a = x * X.x + y * X.y + z * X.z, b = x * Y.x + y * Y.y + z * Y.z, c = x * Z.x + y * Z.y + z * Z.z, w = 1 + Taper * b / Size.y; if (Deep != 0) c -= Deep * (1 - a * a / (Size.x * Size.x)); // bent round the body
                    a = Math.Abs(a) - Size.x * w + Round; b = Math.Abs(b) - Size.y + Round; c = Math.Abs(c) - Size.z + Round; float o = (float)Sure.Sqrt(Math.Max(a, 0) * Math.Max(a, 0) + Math.Max(b, 0) * Math.Max(b, 0) + Math.Max(c, 0) * Math.Max(c, 0));
                    return o + Math.Min(0, Math.Max(a, Math.Max(b, c))) - Round;
                }
                case Kinds.Band:
                {
                    float a = x * X.x + y * X.y + z * X.z, b = x * Y.x + y * Y.y + z * Y.z, c = x * Z.x + y * Z.y + z * Z.z; float qa = a / Size.x, qc = c / Size.z, l = (float)Sure.Sqrt(qa * qa + qc * qc), g = (float)Sure.Sqrt(qa * qa / (Size.x * Size.x) + qc * qc / (Size.z * Size.z)), dr = g < 1e-5f ? -Size.x : l * (l - 1) / g;
                    float u = Math.Abs(dr) - Ra + Round, v = Math.Abs(b) - Size.y + Round; return (float)Sure.Sqrt(Math.Max(u, 0) * Math.Max(u, 0) + Math.Max(v, 0) * Math.Max(v, 0)) + Math.Min(0, Math.Max(u, v)) - Round;
                }
                default: // a bell of cloth from A down: B.x and B.z how wide at the hem, Size.x and .z at the top
                {
                    float t = Mathf.Clamp01(-y / Size.y), s = (float)Sure.Pow(t, Taper <= 0 ? 1 : Taper), rx = Size.x + (B.x - Size.x) * s, rz = Size.z + (B.z - Size.z) * s; float l = (float)Sure.Sqrt(x * x / (rx * rx) + z * z / (rz * rz)), r = (float)Sure.Sqrt(x * x + z * z);
                    if (Folds > 0 && r > 1e-4f) { float an = (float)Math.Atan2(z, x), f = (float)Math.Cos(an * Folds + 1.7 * Math.Sin(an * 2 + 1)) * 0.65f + (float)Math.Cos(an * (Folds * 0.6f + 1) + 2) * 0.35f; l -= f * Deep * t / Math.Min(rx, rz); }
                    float d = (l - 1) * Math.Min(rx, rz) * 0.92f, e = Math.Max(-Size.y - y, y); if (Ra > 0) d = Math.Abs(d) - Ra; // a shell
                    float u = Math.Max(d + Round, 0), v = Math.Max(e + Round, 0); return (float)Sure.Sqrt(u * u + v * v) + Math.Min(0, Math.Max(d, e) + Round) - Round;
                }
            }
        }

        public void Box(ref Vector3 lo, ref Vector3 hi)
        {
            Vector3 a, b;
            if (Kind == Kinds.Cone) { float r = Math.Max(Ra, Rb) * Math.Max(1, Size.x); var e = new Vector3(r, r, r); a = Vector3.Min(A, B) - e; b = Vector3.Max(A, B) + e; }
            else if (Kind == Kinds.Skirt) { float w = Math.Max(Size.x, B.x) + Deep + Ra, d = Math.Max(Size.z, B.z) + Deep + Ra; a = A + new Vector3(-w, -Size.y, -d); b = A + new Vector3(w, 0, d); }
            else { var s = Size * (1 + Math.Abs(Kind == Kinds.Box ? Taper : 0)); if (Kind == Kinds.Box) s.z += Math.Abs(Deep); if (Kind == Kinds.Band) { s.x += Ra; s.z += Ra; } var e = new Vector3(Math.Abs(X.x) * s.x + Math.Abs(Y.x) * s.y + Math.Abs(Z.x) * s.z, Math.Abs(X.y) * s.x + Math.Abs(Y.y) * s.y + Math.Abs(Z.y) * s.z, Math.Abs(X.z) * s.x + Math.Abs(Y.z) * s.y + Math.Abs(Z.z) * s.z); a = A - e; b = A + e; }
            lo = Vector3.Min(lo, a); hi = Vector3.Max(hi, b);
        }
    }

    /// <summary>One layer of a figure: skin, a cuirass, a hood. Everything in it is of one slot (colour and stuff).</summary>
    public sealed class Part
    {
        public int Slot; public float Cell; public readonly List<Lump> Lumps = new List<Lump>(); public float Rough, RoughSize = 20; // unevenness of the surface itself
        internal Lump[] L; internal Vector3 Lo, Hi; public Func<Vector3, Vector3, float> Tint; /* a hide's second number at a place, by its normal: 0 skin, 0.5 scales, 1 belly */ public bool Shy, Unseen, Shown, Thin, Dear; // Shy: does not darken what is near it; Unseen: only does that; Shown: never counts as buried; Thin: buries nothing
        public Func<Vector3, float> Blush; /* skin only: how much blood shows, 0 to 1 */ public int Salt; /* what else a kept net depends on */ public bool Head; /* a face: keeps its corners, and what is worn over it hides it later */ public float Hip, Much, Arms; // a skirt goes with the legs (Hip: how far from the middle they are, Much: how closely), a mantle with the arms

        internal void Ready()
        {
            L = Lumps.ToArray(); Lo = Vector3.one * 1e9f; Hi = -Lo; for (int i = 0; i < L.Length; i++) { L[i].Ready(); if (L[i].Op == Lump.Ops.Add) L[i].Box(ref Lo, ref Hi); }
        }
internal float Far(Vector3 p) => Far(p, null, 0, L.Length);
        /// <summary>some: only these lumps, from..to in it; null: all.</summary>
        internal float Far(Vector3 p, int[] some, int from, int to)
        {
            float d = 1e9f; for (int i = from; i < to; i++)
            {
                ref Lump l = ref L[some == null ? i : some[i]]; float x = p.x - l.Mid.x, y = p.y - l.Mid.y, z = p.z - l.Mid.z, near = (l.Op == Lump.Ops.Cut ? -d : d) + l.K + l.Ball; if (l.Op != Lump.Ops.Keep && near < 1e8f && (near <= 0 || x * x + y * y + z * z > near * near)) continue; // too far to matter
                float e = l.Far(p); switch (l.Op) { case Lump.Ops.Add: d = Melt(d, e, l.K); break; case Lump.Ops.Cut: d = -Melt(-d, e, l.K); break; default: d = -Melt(-d, -e, l.K); break; }
            }
            if (Rough > 0) { float f = RoughSize; d += Rough * (float)(Math.Sin(p.x * f + 1.3 * Math.Sin(p.y * f * 0.7)) * Math.Sin(p.y * f * 1.1 + 1.1 * Math.Sin(p.z * f * 0.8 + 2)) * Math.Sin(p.z * f * 0.9 + 1.2 * Math.Sin(p.x * f * 0.6 + 4))); } return d;
        }
        private static float Melt(float a, float b, float k) { if (k <= 0) return Math.Min(a, b); float h = Math.Max(k - Math.Abs(a - b), 0) / k; return Math.Min(a, b) - h * h * k * 0.25f; }
        internal float Outside(Vector3 p) { float x = Math.Max(0, Math.Max(Lo.x - p.x, p.x - Hi.x)), y = Math.Max(0, Math.Max(Lo.y - p.y, p.y - Hi.y)), z = Math.Max(0, Math.Max(Lo.z - p.z, p.z - Hi.z)); return x + y + z <= 0 ? 0 : (float)Sure.Sqrt(x * x + y * y + z * z); }
    }

    /// <summary>A corner of a figure's mesh: how open the place is, whether it is an edge (above 128) or a hollow, and up to four bones that move it.</summary>
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct Corner { public Vector3 At, Normal; public byte Slot, Open, Edge, Shade, B0, B1, B2, B3, W0, W1, W2, W3; public ushort U, V; /* a 1024th and a 128th of a scale: round a body and along it; 0 where nobody said */ }

    /// <summary>A figure as modelled, before Unity has it. Plain numbers, made on other threads.</summary>
    public sealed class Statue
    {
        public readonly List<Corner> Corners = new List<Corner>(); public readonly List<int> Index = new List<int>(); public readonly List<Part> Parts = new List<Part>();
        public Rig Rig; public int Goal = 11000; public Slot[] Slots; public float High = 1, Wide = 0.5f; // of the model, in its own units
        /// <summary>Finished pieces of another statue, added as they are.</summary>
        public readonly List<Corner> Extra = new List<Corner>(); public readonly List<int> ExtraIndex = new List<int>();
        private readonly List<bool> thin = new List<bool>(); // corners of sheets, which have two sides
        internal Part Inside; internal readonly List<(int from, int to)> Kept = new List<(int, int)>(); // a sculpted head: the clay that stands for it, and which corners bring their own shade
        public int Triangles => Index.Count / 3;

        public Part Add(int slot, float cell) { var p = new Part { Slot = slot, Cell = cell }; Parts.Add(p); return p; }

        /// <summary>Turns the clay into triangles, finds the dark corners, and drops what nobody will see.</summary>
        public void Fire()
        {
            var clock = System.Diagnostics.Stopwatch.StartNew(); Bands(); foreach (var p in Parts) p.Ready(); var rings = Corners.ToArray(); var ringIndex = Index.ToArray(); Corners.Clear(); Index.Clear(); var part = new List<Part>(); foreach (var p in Parts) if (p.L.Length > 0 && !p.Unseen) { Net(p); while (part.Count < Corners.Count) part.Add(p); }
            long t1 = clock.ElapsedMilliseconds; int clay = Corners.Count, clayIndex = Index.Count; var buried = Scratch.Of<bool>(3, clay, true); for (int i = 0; i < clay; i++) { var c = Corners[i]; if (part[i].Shown || c.B0 >= 11 && c.B0 <= 16 && High == 1 && c.At.y < 0.40f) continue; foreach (var p in Parts) if (p != part[i] && !p.Shy && !p.Thin && p.L.Length > 0 && p.Outside(c.At) <= 0 && p.Far(c.At) < -High * 0.011f) { buried[i] = true; break; } }
            long t2 = clock.ElapsedMilliseconds; foreach (var c in rings) Corners.Add(c); foreach (int i in ringIndex) Index.Add(i + clay); RotfReborn.World3D.Thin.Out(Corners, Index, clay, clayIndex, Math.Max(1500, Goal - ringIndex.Length / 3), High * 0.0032f, buried, false, part); long t3 = clock.ElapsedMilliseconds; var o = Corners.ToArray(); Corners.Clear(); float s = High * 0.055f;
            for (int i = 0; i < o.Length; i++)
            {
                if (o[i].V > 0 && o[i].Open < 255 && Slots != null && Slots[o[i].Slot].Stuff == Stuff.Hair) { Corners.Add(o[i]); continue; } // locks bring their own shade
                int ring = i - o.Length + rings.Length; bool kept = false; if (ring >= 0) foreach (var k in Kept) kept |= ring >= k.from && ring < k.to; if (kept) { o[i].Open = (byte)(o[i].Open * Mathf.Clamp01(1.06f - Dark(o[i].At, o[i].Normal, s, Inside) * 0.92f)); Corners.Add(o[i]); continue; }
                float dark = Dark(o[i].At, o[i].Normal, s); if (i >= o.Length - rings.Length && i - o.Length + rings.Length < thin.Count && thin[i - o.Length + rings.Length]) dark = Math.Min(dark, Dark(o[i].At, -o[i].Normal, s)); o[i].Open = (byte)(Mathf.Clamp01(1.06f - dark * 0.92f) * 255); Corners.Add(o[i]);
            }
#if !UNITY_5_3_OR_NEWER
            foreach (var c in Corners) if (!float.IsFinite(c.At.x + c.At.y + c.At.z + c.Normal.x + c.Normal.y + c.Normal.z)) { System.Threading.Interlocked.Increment(ref Hollow); break; }
#endif
            int end = Corners.Count; Corners.AddRange(Extra); foreach (int i in ExtraIndex) Index.Add(end + i);
            Clock = $"nets {t1}, buried {t2 - t1}, thin {t3 - t2}, dark {clock.ElapsedMilliseconds - t3}; {clayIndex / 3} triangles before";
        }
        private static readonly Vector2[] strap = { new Vector2(1, 0.35f), new Vector2(0.8f, 1), new Vector2(-0.8f, 1), new Vector2(-1, 0.35f), new Vector2(-1, -1), new Vector2(1, -1) };
        /// <summary>Belts, straps and bandages thinner than their clay's cells would come out torn: they become rings with clean edges.</summary>
        private void Bands()
        {
            foreach (var p in Parts)
            {
                if (p.Unseen) continue; bool cut = false; foreach (var l in p.Lumps) cut |= l.Op != Lump.Ops.Add; if (cut) continue;
                for (int i = p.Lumps.Count - 1; i >= 0; i--) { var l = p.Lumps[i]; if (l.Kind != Lump.Kinds.Band || l.Ra > p.Cell * 1.5f) continue; p.Lumps.RemoveAt(i); int n = Math.Max(l.Size.x, l.Size.z) < 0.045f ? 14 : 24; var line = new Vector3[n + 1]; for (int k = 0; k <= n; k++) { double a = k * 2 * Math.PI / n; line[k] = l.A + l.X * (float)(Math.Cos(a) * l.Size.x) + l.Z * (float)(Math.Sin(a) * l.Size.z); } int bone = l.Bone; Loft(p.Slot, line, t => new Vector2(l.Size.y, l.Ra), strap, l.Y, t => (bone, bone, 0), false, 150); }
            }
        }
        public static string Clock;
        /// <summary>For the tests: how many had corners that are no number.</summary>
        public static int Hollow;
        /// <summary>The same with fewer triangles, for when it is small on the screen and for its shadow.</summary>
        public (Corner[] corners, int[] index) Lighter(int goal, double most = 1e9, float sag = 0) { var c = new List<Corner>(Corners); var x = new List<int>(Index.Count); bool near = sag > 0; bool Lining(int i) => !near && Corners[i].U == 65535 && Corners[i].V == 0; for (int i = 0; i + 2 < Index.Count; i += 3) if (!Lining(Index[i]) || !Lining(Index[i + 1]) || !Lining(Index[i + 2])) { x.Add(Index[i]); x.Add(Index[i + 1]); x.Add(Index[i + 2]); } /* from afar a lining would only come through its cloth, close by it hides the hem */ RotfReborn.World3D.Thin.Out(c, x, c.Count, x.Count, goal, High * 0.011f, null, true, null, Dear(Slots), most, sag * sag * High * High); return (c.ToArray(), x.ToArray()); }
        /// <summary>What goes to Unity and to the disk: the whole, a few thousand triangles for across the field (below 210 pixels: more would be finer than those), 2400 for far away and for shadows, and of who is heavy 20 000 for between near and across the field (to 430 pixels).</summary>
        internal static int Across = 6500, Closer = 20000; public Finished Finish(Plan plan, int across = 0)
        {
            var o = new Finished { Plan = plan, Rig = Rig, Slots = Slots, High = High, Wide = Wide, Corners = Corners.ToArray(), Index = Index.ToArray() }; if (across == 0) across = Across; if (Triangles > across * 3 / 2) (o.Mid, o.MidIndex) = Lighter(across); if (Triangles > Closer * 3 / 2) { (o.Half, o.HalfIndex) = Lighter(Closer, 0.0083, 0.0011f); if (o.HalfIndex.Length > Index.Count * 0.7f) { o.Half = null; o.HalfIndex = null; } } /* off by a thousandth of its height at most, half a pixel, and never sinking in where it is round: a scalp would come through its hat */ (o.Small, o.SmallIndex) = Lighter(o.Mid ?? o.Corners, o.MidIndex ?? o.Index, 2400, High, Slots); return o.Whole();
        }
        private static float[] Dear(Slot[] slots) { if (slots == null) return null; var o = new float[slots.Length]; for (int i = 0; i < o.Length; i++) o[i] = slots[i].Stuff == Stuff.Strand || slots[i].Stuff == Stuff.Hair ? 0.12f : slots[i].Stuff == Stuff.Face ? 0.5f : 1; return o; } // a hole in the hair shows the skull
        /// <summary>One lighter still, from a lighter one: it uses no corner that one has not.</summary>
        internal static (Corner[] corners, int[] index) Lighter(Corner[] corners, int[] index, int goal, float high, Slot[] slots) { var c = new List<Corner>(corners); var x = new List<int>(index); RotfReborn.World3D.Thin.Out(c, x, c.Count, x.Count, goal, high * 0.011f, null, true, null, Dear(slots)); return (c.ToArray(), x.ToArray()); }
        // How little light a place gets: three steps out from the surface, is there less room than there should be? Only parts within reach of a step count, so every box of space keeps a list of its own for each step.
        private List<Part>[] near; private Vector3 nearLow; private int nearX, nearY, nearZ; private float nearBox;
        private float Dark(Vector3 at, Vector3 n, float s, Part but = null)
        {
            if (near == null) { nearBox = High * 0.07f; Vector3 lo = Vector3.one * 1e9f, hi = -lo; foreach (var p in Parts) if (!p.Shy && p.L.Length > 0) { lo = Vector3.Min(lo, p.Lo); hi = Vector3.Max(hi, p.Hi); } if (lo.x > hi.x) lo = hi = Vector3.zero; lo -= Vector3.one * (s * 5.1f); hi += Vector3.one * (s * 5.1f); nearLow = lo; nearX = Math.Min(60, (int)((hi.x - lo.x) / nearBox) + 1); nearY = Math.Min(60, (int)((hi.y - lo.y) / nearBox) + 1); nearZ = Math.Min(60, (int)((hi.z - lo.z) / nearBox) + 1); near = new List<Part>[nearX * nearY * nearZ * 3]; }
            float dark = 0, w = 0.62f; for (int k = 1; k <= 3; k++, w *= 0.62f)
            {
                float d = s * k * (0.6f + 0.35f * k), most = 0.74f * d, f = d, least = -d * 0.2f; var q = at + n * d; int x = (int)((q.x - nearLow.x) / nearBox), y = (int)((q.y - nearLow.y) / nearBox), z = (int)((q.z - nearLow.z) / nearBox); List<Part> some;
                if (!(q.x >= nearLow.x && q.y >= nearLow.y && q.z >= nearLow.z)) continue; /* no number at all either: Mono makes a far negative index of it */ if (x >= nearX || y >= nearY || z >= nearZ) { if (nearX < 60 && nearY < 60 && nearZ < 60) continue; some = Parts; } else { int i = ((z * nearY + y) * nearX + x) * 3 + k - 1; some = near[i] ?? (near[i] = Within(nearLow + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * nearBox, d + nearBox * 0.88f)); }
                for (int i = 0; i < some.Count; i++) { var p = some[i]; if (p == but || p.Shy || p.L.Length == 0 || p.Outside(q) >= f) continue; f = Math.Min(f, p.Far(q)); if (f <= least) { f = least; break; } } if (f < most) dark += (most - f) / most * w;
            }
            return dark;
        }
        private static readonly List<Part> none = new List<Part>();
        private List<Part> Within(Vector3 mid, float reach) { List<Part> o = null; foreach (var p in Parts) if (!p.Shy && p.L.Length > 0 && p.Outside(mid) < reach) (o ?? (o = new List<Part>())).Add(p); return o ?? none; }

        // ---- surface nets: one corner in every cell the surface passes through, drawn onto the surface

        // Heads and hands are fine work and many people have the same: what was netted once is kept by the look of its clay.
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<(ulong, int), (Corner[] corners, int[] index)> netted = new System.Collections.Concurrent.ConcurrentDictionary<(ulong, int), (Corner[], int[])>();
        private void Net(Part part)
        {
            if (!part.Dear) { Netted(part); return; } ulong hash = 14695981039346656037; foreach (byte b in System.Runtime.InteropServices.MemoryMarshal.AsBytes(part.L.AsSpan())) hash = (hash ^ b) * 1099511628211; var key = (hash, part.Salt * 4096 + part.L.Length); int from = Corners.Count, at = Index.Count;
            if (netted.TryGetValue(key, out var k)) { foreach (var q in k.corners) { var c = q; c.Slot = (byte)part.Slot; Corners.Add(c); } foreach (int i in k.index) Index.Add(i + from); return; }
            Netted(part); if (netted.Count >= 48) netted.Clear(); var corners = Corners.GetRange(from, Corners.Count - from).ToArray(); var index = new int[Index.Count - at]; for (int i = 0; i < index.Length; i++) index[i] = Index[at + i] - from; netted[key] = (corners, index);
        }
        private void Netted(Part part)
        {
            float h = part.Cell; Vector3 lo = part.Lo - Vector3.one * (h * 1.6f), size = part.Hi - part.Lo + Vector3.one * (h * 3.2f); int nx = (int)(size.x / h) + 2, ny = (int)(size.y / h) + 2, nz = (int)(size.z / h) + 2; if ((long)nx * ny * nz > 3000000) { part.Cell *= 1.3f; Netted(part); return; }
            var d = Scratch.Of<float>(1, nx * ny * nz); const int B = 4; float reach = h * B * 0.87f * 1.7f; int At(int x, int y, int z) => (z * ny + y) * nx + x;
            // in a block near the surface only a few lumps count: they are listed once for all its points
            int bnx = (nx + B - 1) / B, bny = (ny + B - 1) / B, bnz = (nz + B - 1) / B, blocks = bnx * bny * bnz, count = part.L.Length, filled = 0; var first = Scratch.Of<int>(7, blocks); var last = Scratch.Of<int>(8, blocks); var some = Scratch.Of<int>(9, Math.Max(4096, blocks * 4)); float half = h * B * 0.87f, spare = h * 1.6f; int Block(int x, int y, int z) => (z / B * bny + y / B) * bnx + x / B;
            for (int bz = 0; bz < nz; bz += B) for (int by = 0; by < ny; by += B) for (int bx = 0; bx < nx; bx += B)
            {
                var mid = lo + new Vector3(bx + (B - 1) / 2f, by + (B - 1) / 2f, bz + (B - 1) / 2f) * h; float m = part.Far(mid); bool near = Math.Abs(m) < reach; int ex = Math.Min(nx, bx + B), ey = Math.Min(ny, by + B), ez = Math.Min(nz, bz + B), block = Block(bx, by, bz); first[block] = filled;
                if (near) { if (some.Length < filled + count) { var more = new int[some.Length * 2 + count]; Array.Copy(some, more, filled); some = more; } float far = Math.Abs(m) + 2 * half + 2 * spare; for (int i = 0; i < count; i++) { ref Lump l = ref part.L[i]; float r = far + Math.Max(l.K, h * 1.2f) + l.Ball; if (l.Op == Lump.Ops.Keep || (l.Mid - mid).sqrMagnitude < r * r) some[filled++] = i; } } last[block] = filled;
                for (int z = bz; z < ez; z++) for (int y = by; y < ey; y++) for (int x = bx; x < ex; x++) d[At(x, y, z)] = near ? part.Far(lo + new Vector3(x, y, z) * h, some, first[block], last[block]) : m;
            }
            var made = Scratch.Of<int>(6, nx * ny * nz, true); int from = Corners.Count; Span<float> v = stackalloc float[8];
            for (int z = 0; z + 1 < nz; z++) for (int y = 0; y + 1 < ny; y++) for (int x = 0; x + 1 < nx; x++)
            {
                int i = At(x, y, z), mask = 0; for (int k = 0; k < 8; k++) { v[k] = d[i + (k & 1) + (k >> 1 & 1) * nx + (k >> 2) * nx * ny]; if (v[k] < 0) mask |= 1 << k; } if (mask == 0 || mask == 255) continue; int block = Block(x, y, z), b0 = first[block], b1 = last[block]; int[] these = b1 > b0 ? some : null; if (these == null) { b0 = 0; b1 = count; }
                float px = 0, py = 0, pz = 0; int n = 0; for (int k = 0; k < 8; k++) for (int a = 0; a < 3; a++) { int o = k | 1 << a; if (o == k || (mask >> k & 1) == (mask >> o & 1)) continue; float t = v[k] / (v[k] - v[o]); px += (k & 1) + (a == 0 ? t : 0); py += (k >> 1 & 1) + (a == 1 ? t : 0); pz += (k >> 2) + (a == 2 ? t : 0); n++; }
                // onto the surface along the slope the eight corners show; then the true slope, and from the same four places how sharply it bends
                var g = Unit(new Vector3(v[1] - v[0] + v[3] - v[2] + v[5] - v[4] + v[7] - v[6], v[2] - v[0] + v[3] - v[1] + v[6] - v[4] + v[7] - v[5], v[4] - v[0] + v[5] - v[1] + v[6] - v[2] + v[7] - v[3]), Vector3.up); var p = lo + new Vector3(x + px / n, y + py / n, z + pz / n) * h; p -= g * Mathf.Clamp(part.Far(p, these, b0, b1), -h * 0.5f, h * 0.5f);
                float e = h * 0.55f, q0 = part.Far(new Vector3(p.x + e, p.y - e, p.z - e), these, b0, b1), q1 = part.Far(new Vector3(p.x - e, p.y - e, p.z + e), these, b0, b1), q2 = part.Far(new Vector3(p.x - e, p.y + e, p.z - e), these, b0, b1), q3 = part.Far(new Vector3(p.x + e, p.y + e, p.z + e), these, b0, b1); g = Unit(new Vector3(q0 - q1 - q2 + q3, -q0 - q1 + q2 + q3, -q0 + q1 - q2 + q3), g);
                float bend = (q0 + q1 + q2 + q3) / h * 1.3f; var c = new Corner { At = p, Normal = g, Slot = (byte)part.Slot, Open = 255, Shade = part.Tint == null ? (byte)255 : (byte)(Mathf.Clamp01(part.Tint(p, g)) * 255), Edge = (byte)Mathf.Clamp(128 + bend * 90, 0, 255) }; if (part.Blush != null) c.Shade = (byte)(255 - 255 * Mathf.Clamp01(part.Blush(p))); Bind(part, p, h, ref c, these, b0, b1); made[i] = Corners.Count + 1; Corners.Add(c);
            }
            for (int z = 1; z + 1 < nz; z++) for (int y = 1; y + 1 < ny; y++) for (int x = 1; x + 1 < nx; x++)
            {
                int i = At(x, y, z); bool a = d[i] < 0;
                if (a != d[i + 1] < 0) Quad(made[i], made[i - nx], made[i - nx - nx * ny], made[i - nx * ny], a); if (a != d[i + nx] < 0) Quad(made[i], made[i - nx * ny], made[i - nx * ny - 1], made[i - 1], a); if (a != d[i + nx * ny] < 0) Quad(made[i], made[i - 1], made[i - 1 - nx], made[i - nx], a);
            }
        }
        private void Quad(int a, int b, int c, int d, bool turn)
        {
            if (a == 0 || b == 0 || c == 0 || d == 0) return; a--; b--; c--; d--; if (turn) { int t = b; b = d; d = t; }
            if ((Corners[a].At - Corners[c].At).sqrMagnitude < (Corners[b].At - Corners[d].At).sqrMagnitude) { Index.Add(a); Index.Add(b); Index.Add(c); Index.Add(a); Index.Add(c); Index.Add(d); } else { Index.Add(b); Index.Add(c); Index.Add(d); Index.Add(b); Index.Add(d); Index.Add(a); }
        }

        /// <summary>Gives the corners made since from other bones, by where they are: the function fills in how much each bone pulls.</summary>
        public void Rebind(int from, Action<Vector3, float[]> how) { if (pull == null) pull = new float[256]; for (int i = from; i < Corners.Count; i++) { var c = Corners[i]; c.B0 = c.B1 = c.B2 = c.B3 = c.W0 = c.W1 = c.W2 = c.W3 = 0; how(c.At, pull); Four(ref c); Corners[i] = c; } }
        [ThreadStatic] private static float[] pull;
        private void Bind(Part part, Vector3 p, float h, ref Corner c, int[] some, int from, int to)
        {
            if (pull == null) pull = new float[256]; float least = 1e9f; var l = part.L; for (int k = from; k < to; k++) { int i = some == null ? k : some[k]; if (l[i].Op == Lump.Ops.Add) least = Math.Min(least, l[i].Far(p)); }
            for (int k = from; k < to; k++) { int i = some == null ? k : some[k]; if (l[i].Op != Lump.Ops.Add) continue; float w = 1 - (l[i].Far(p) - least) / Math.Max(l[i].K, h * 1.2f); if (w <= 0) continue; w *= w; float t = l[i].Bone2 != l[i].Bone ? l[i].Along(p) : 0; pull[l[i].Bone] += w * (1 - t); pull[l[i].Bone2] += w * t; }
            if (part.Hip > 0) { for (int i = 0; i < Rig.Most; i++) pull[i] = 0; float t = l[0].Along(p), leg = part.Much * Soft(t * 1.5f), hem = (1 - part.Much) * t, right = Soft(0.5f + p.x / (part.Hip * 2.6f)); pull[Motion.Hips] = Math.Max(0, 1 - leg - hem); pull[Motion.Hem] = hem; pull[Motion.RThigh] = leg * right; pull[Motion.LThigh] = leg * (1 - right); }
            else if (part.Arms > 0) { float t = part.Arms * Soft((Math.Abs(p.x) - 0.045f) / 0.11f) * Soft(l[0].Along(p) * 1.4f); pull[Motion.Chest] = 1 - t; pull[p.x > 0 ? Motion.RArm : Motion.LArm] = t; }
            Four(ref c);
        }
        private static float Soft(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        private static void Four(ref Corner c)
        {
            Span<int> b = stackalloc int[4]; Span<float> w = stackalloc float[4]; for (int i = 0; i < Rig.Most; i++) { float x = pull[i]; pull[i] = 0; if (x <= 0) continue; for (int k = 0; k < 4; k++) if (x > w[k]) { for (int m = 3; m > k; m--) { w[m] = w[m - 1]; b[m] = b[m - 1]; } w[k] = x; b[k] = i; break; } }
            float all = w[0] + w[1] + w[2] + w[3]; if (all <= 0) { c.W0 = 255; return; } int w1 = (int)(w[1] / all * 255), w2 = (int)(w[2] / all * 255), w3 = (int)(w[3] / all * 255); c.B0 = (byte)b[0]; c.B1 = (byte)b[1]; c.B2 = (byte)b[2]; c.B3 = (byte)b[3]; c.W1 = (byte)w1; c.W2 = (byte)w2; c.W3 = (byte)w3; c.W0 = (byte)(255 - w1 - w2 - w3);
        }

        /// <summary>Of length one. Unity's own gives up below a hundred thousandth, which is what the sides of small things make.</summary>
        public static Vector3 Unit(Vector3 v, Vector3 none) { float l = (float)Sure.Sqrt((double)v.x * v.x + (double)v.y * v.y + (double)v.z * v.z); return l < 1e-15f ? none : new Vector3(v.x / l, v.y / l, v.z / l); }

        // ---- things with edges: made of rings of corners, not of clay

        /// <summary>Rings along a line. Each ring is the outline (corners in its own x and y) times its size, across the way the line goes. sharp: every face flat.</summary>
        public void Loft(int slot, IList<Vector3> line, Func<float, Vector2> size, Vector2[] outline, Vector3 side, Func<float, (int a, int b, float t)> bones, bool sharp, byte edge = 128, float twist = 0, byte shade = 255, int[] sides = null)
        {
            int n = line.Count, m = outline.Length; var at = new Vector3[n * m]; var x = side;
            for (int i = 0; i < n; i++)
            {
                var z = Unit(line[Math.Min(n - 1, i + 1)] - line[Math.Max(0, i - 1)], Vector3.up); x = Unit(x - z * Vector3.Dot(x, z), Math.Abs(z.x) < 0.9f ? Vector3.right : Vector3.forward); var y = Vector3.Cross(z, x); float t = n < 2 ? 0 : i / (n - 1f); var s = size(t); float c = (float)Math.Cos(twist * t), q = (float)Math.Sin(twist * t);
                for (int k = 0; k < m; k++) { float u = outline[k].x * s.x, v = outline[k].y * s.y; at[i * m + k] = line[i] + x * (u * c - v * q) + y * (u * q + v * c); }
            }
            Corner New(Vector3 p, Vector3 normal, float t) { var c = new Corner { At = p, Normal = normal, Slot = (byte)slot, Open = 255, Edge = edge, Shade = shade }; Weigh(ref c, bones(t)); return c; }
            if (sharp)
            {
                for (int i = 0; i + 1 < n; i++) for (int k = 0; k < m; k++)
                {
                    int l = (k + 1) % m; Vector3 a = at[i * m + k], b = at[i * m + l], c = at[(i + 1) * m + l], d = at[(i + 1) * m + k]; var o = Vector3.Cross(b - d, a - c); if (o.sqrMagnitude < 1e-20f) continue; o = Unit(o, Vector3.up); int f = Corners.Count; float t0 = i / (n - 1f), t1 = (i + 1) / (n - 1f);
                    if (sides != null) slot = sides[k]; Corners.Add(New(a, o, t0)); Corners.Add(New(b, o, t0)); Corners.Add(New(c, o, t1)); Corners.Add(New(d, o, t1)); Index.Add(f); Index.Add(f + 2); Index.Add(f + 1); Index.Add(f); Index.Add(f + 3); Index.Add(f + 2);
                }
                Lid(0, true); Lid(n - 1, false);
            }
            else
            {
                int f = Corners.Count;
                for (int i = 0; i < n; i++) for (int k = 0; k < m; k++) { Vector3 a = at[i * m + (k + 1) % m] - at[i * m + (k + m - 1) % m], b = at[Math.Min(n - 1, i + 1) * m + k] - at[Math.Max(0, i - 1) * m + k], o = Vector3.Cross(b, a); if (o.sqrMagnitude < 1e-20f) o = i == 0 ? line[0] - line[1] : line[i] - line[i - 1]; Corners.Add(New(at[i * m + k], Unit(-o, Vector3.up), i / (n - 1f))); }
                for (int i = 0; i + 1 < n; i++) for (int k = 0; k < m; k++) { int l = (k + 1) % m, a = f + i * m + k, b = f + i * m + l, c = f + (i + 1) * m + l, d = f + (i + 1) * m + k; Index.Add(a); Index.Add(c); Index.Add(b); Index.Add(a); Index.Add(d); Index.Add(c); }
                Lid(0, true); Lid(n - 1, false);
            }
            void Lid(int i, bool first)
            {
                var o = first ? Unit(line[0] - line[1], Vector3.up) : Unit(line[n - 1] - line[n - 2], Vector3.up); if (((at[i * m] - at[i * m + m / 2]).sqrMagnitude) < 1e-8f) return; int f = Corners.Count; for (int k = 0; k < m; k++) Corners.Add(New(at[i * m + k], o, i / (n - 1f)));
                for (int k = 1; k + 1 < m; k++) { Index.Add(f); Index.Add(f + (first ? k : k + 1)); Index.Add(f + (first ? k + 1 : k)); }
            }
        }

        /// <summary>Cloth, a wing's skin, a leaf: a grid over u and v (0 to 1), seen from both sides.</summary>
        public void Sheet(int slot, int nu, int nv, Func<float, float, Vector3> at, Func<float, float, (int a, int b, float t)> bones, Func<float, float, float> shade = null)
        {
            int f = Corners.Count; while (thin.Count < f) thin.Add(false); for (int i = (nu + 1) * (nv + 1); i > 0; i--) thin.Add(true); const float e = 0.01f;
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
            {
                float u = i / (float)nu, v = j / (float)nv; var n = Vector3.Cross(at(u, Math.Min(1, v + e)) - at(u, Math.Max(0, v - e)), at(Math.Min(1, u + e), v) - at(Math.Max(0, u - e), v)); var c = new Corner { At = at(u, v), Normal = Unit(n, Vector3.back), Slot = (byte)slot, Open = 255, Edge = (byte)(i == 0 || i == nu || j == nv ? 190 : 128), Shade = (byte)(Mathf.Clamp01(shade == null ? 1 : shade(u, v)) * 255) };
                Weigh(ref c, bones(u, v)); Corners.Add(c);
            }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = f + j * (nu + 1) + i, b = a + 1, c = b + nu + 1, d = a + nu + 1; Index.Add(a); Index.Add(b); Index.Add(c); Index.Add(a); Index.Add(c); Index.Add(d); }
        }
        /// <summary>A flat lock: a strip along a line, lying on a head about mid. The shader draws its hairs, thins them toward the end and leaves gaps between them.</summary>
        internal void Hairs(int slot, IList<Vector3> line, float wide, Vector3 mid, Func<float, (int a, int b, float t)> bones, int seed, byte shade = 255)
        {
            int n = line.Count, f = Corners.Count; while (thin.Count < f) thin.Add(false); int part = (seed & 0x7FFFFFFF) * 7 % 16;
            for (int i = 0; i < n; i++)
            {
                var way = Unit(line[Math.Min(n - 1, i + 1)] - line[Math.Max(0, i - 1)], Vector3.down); var o = line[i] - mid; var side = Unit(Vector3.Cross(way, Unit(o, Vector3.up)), Vector3.right); var up = Unit(Vector3.Cross(side, way), Vector3.up); if (Vector3.Dot(up, o) < 0) up = -up; float t = i / (n - 1f), w = wide * 0.5f * (0.85f + 0.5f * t - 0.55f * t * t); for (int k = -1; k <= 1; k++) { var c = new Corner { At = line[i] + side * (k * w) - up * (k * k * w * 0.22f), Normal = Unit(up + side * (k * 0.45f), Vector3.up), Slot = (byte)slot, Open = (byte)(150 + 100 * Math.Min(1, t * 2.2f)), Edge = 128, Shade = shade, U = (ushort)((part + 0.02f + 0.48f * (k + 1)) * 4095), V = (ushort)(600 + 64000 * t) }; Weigh(ref c, bones(t)); Corners.Add(c); thin.Add(true); }
            }
            for (int i = 0; i + 1 < n; i++) for (int k = 0; k < 2; k++) { int a = f + i * 3 + k, b = a + 1, c = a + 3, d = a + 4; Index.Add(a); Index.Add(b); Index.Add(d); Index.Add(a); Index.Add(d); Index.Add(c); }
        }
        internal int Crooked; // a seed for Sculptor.Askew, 0 for heads that are none

        /// <summary>Cloth that has hung: all of it or a part (u and v from..to), lifted off itself by off. Its valleys lie darker, its ridges are worn.</summary>
        internal void Hung(int slot, Drape d, float u0 = 0, float u1 = 1, float v0 = 0, float v1 = 1, float off = 0, bool inside = false, int nu = 0, int nv = 0)
        {
            bool all = d.Closed && u1 - u0 > 0.999f; if (nu == 0) nu = Math.Max(1, (int)Math.Round((u1 - u0) * (d.Closed ? d.Nu : d.Nu - 1))); if (nv == 0) nv = Math.Max(1, (int)Math.Round((v1 - v0) * (d.Nv - 1))); int f = Corners.Count; while (thin.Count < f) thin.Add(false); for (int i = (nu + 1) * (nv + 1); i > 0; i--) thin.Add(true);
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) { float u = Mathf.Lerp(u0, u1, i / (float)nu), v = Mathf.Lerp(v0, v1, j / (float)nv), k = d.Folds(u, v); var n = d.Normal(u, v); Corners.Add(new Corner { At = d.At(u, v) + n * off, Normal = inside ? -n : n, Slot = (byte)slot, Open = 255, Edge = (byte)Mathf.Clamp(128 + k * 52, 40, 215), Shade = (byte)(255 * Mathf.Clamp01((inside ? 0.45f : 1) * (0.90f + 0.32f * Math.Min(0.3f, k) + (k < 0 ? 0.22f * k : 0)))), W0 = 255, U = (ushort)(inside ? 65535 : 0) }); }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = f + j * (nu + 1) + i, b = a + 1, c = b + nu + 1, e = a + nu + 1; Index.Add(a); Index.Add(b); Index.Add(c); Index.Add(a); Index.Add(c); Index.Add(e); }
        }
        /// <summary>A ball that is not seen but keeps the light from what is near: for things made of rings.</summary>
        public void Shadow(Vector3 at, float r, int bone) { var p = new Part { Slot = 0, Cell = 1, Unseen = true }; p.Lumps.Add(new Lump { Kind = Lump.Kinds.Cone, A = at, B = at + new Vector3(0, 0.001f, 0), Ra = r, Rb = r, Size = Vector3.one, X = Vector3.right, Bone = (byte)bone, Bone2 = (byte)bone }); Parts.Add(p); }
        private static void Weigh(ref Corner c, (int a, int b, float t) w) { c.B0 = (byte)w.a; c.B1 = (byte)w.b; c.W1 = (byte)(Mathf.Clamp01(w.t) * 255); c.W0 = (byte)(255 - c.W1); }

        public static readonly Vector2[] Circle6 = Circle(6), Circle8 = Circle(8), Circle10 = Circle(10), Square = { new Vector2(1, 1), new Vector2(-1, 1), new Vector2(-1, -1), new Vector2(1, -1) }, Edge4 = { new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0), new Vector2(0, -1) },
            Edge6 = { new Vector2(1, 0), new Vector2(0.45f, 1), new Vector2(-0.45f, 1), new Vector2(-1, 0), new Vector2(-0.45f, -1), new Vector2(0.45f, -1) };
        public static Vector2[] Circle(int n) { var c = new Vector2[n]; for (int i = 0; i < n; i++) c[i] = new Vector2((float)Math.Cos(i * 2 * Math.PI / n), (float)Math.Sin(i * 2 * Math.PI / n)); return c; }
    }

    /// <summary>A colour of a figure: where it is in the character's picture (so that dyes reach it), and what it is made of.</summary>
    public struct Slot
    {
        public Stuff Stuff; public int[] Pixels, Dye; public Color32 Fixed; public float Light; // no Pixels: Fixed. Light: how much brighter or darker than the picture
        public Color32 Tone; public byte Lie; /* a second colour and where it lies: 1 a beast's belly, below; 2 an upright one's belly, in front; 3 worn cloth. 0: none */ public float Glow, Size; // Size: of its pattern (scales, weave), 1 as usual
    }
}
