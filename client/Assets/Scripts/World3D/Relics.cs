using System;
using System.Collections.Generic;
using System.Reflection;
using RotfReborn.Magic;
using UnityEngine;

namespace RotfReborn.World3D
{
    // Things with a model of their own. Each is one small function in some file of the partial class Sculptor, found by its mark; the name is the object's id in the game's data, exactly. So everybody can add
    // theirs in a file of their own and nobody has to touch a list.

    /// <summary>An item in the hand and in the interface: static void X(Forge g). The grip is at (0, 0, 0), blade or shaft along +y, the cutting edge and a bow's back toward +z; one unit is a tile. What has a face stands round 0 and looks toward -z, a shield's outside toward +z, stars and traps lie flat. length: as long as it is in the hand.</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] internal sealed class RelicAttribute : Attribute { public readonly string Name; public readonly float Length; public RelicAttribute(string name, float length = 0) { Name = name; Length = length; } }
    /// <summary>An accessory, helm, cloak or quiver on somebody's body, instead of what Trinket would make: static void X(Forge g). Places and bones are the person's (feet at 0, crown at 1, looking along +z; Motion.Head, Chest, Hips...).</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] internal sealed class WornAttribute : Attribute { public readonly string Name; /* Head: it is worn on the head though its name does not say so, and takes the place of the class's own hat */ public bool Head; public WornAttribute(string name) { Name = name; } }
    /// <summary>What an armour does to its wearer's clothes, after Clothe: static void X(Person p, Gear g).</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] internal sealed class ArmourAttribute : Attribute { public readonly string Name; public ArmourAttribute(string name) { Name = name; } }
    /// <summary>Pieces an armour adds to the body, on its bones: static void X(Forge g, Person p).</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] internal sealed class PlatesAttribute : Attribute { public readonly string Name; public PlatesAttribute(string name) { Name = name; } }
    /// <summary>An enemy with a body of its own: static Statue X(Subject s, Read r). Null: the common one. forms: only for these of its forms (an enemy whose texture changes, see docs/SIDE.md); none: for all that have no body of their own, s.Form says which.</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] internal sealed class CreatureAttribute : Attribute { public readonly string Name; public readonly int[] Forms; public CreatureAttribute(string name, params int[] forms) { Name = name; Forms = forms; } }

    public static partial class Sculptor
    {
        internal delegate void Making(Forge g); internal delegate void Dressing(Person p, Gear g); internal delegate void Plating(Forge g, Person p); internal delegate Statue Growing(Subject s, Read r);
        private sealed class Book { public readonly Dictionary<string, (Making make, float length)> Held = new Dictionary<string, (Making, float)>(); public readonly Dictionary<string, Making> Worn = new Dictionary<string, Making>(); public readonly Dictionary<string, Dressing> Armours = new Dictionary<string, Dressing>(); public readonly Dictionary<string, Plating> Plates = new Dictionary<string, Plating>(); public readonly Dictionary<string, Growing> Creatures = new Dictionary<string, Growing>(); public readonly HashSet<string> OnHead = new HashSet<string>(), Names = new HashSet<string>(); /* of the creatures, without their forms */ }
        private static readonly Lazy<Book> relics = new Lazy<Book>(() =>
        {
            var b = new Book(); foreach (var m in typeof(Sculptor).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)) foreach (var a in m.GetCustomAttributes(false)) switch (a)
            {
                case RelicAttribute r: b.Held[r.Name] = ((Making)Delegate.CreateDelegate(typeof(Making), m), r.Length); break; case WornAttribute w: if (w.Head) b.OnHead.Add(w.Name); b.Worn[w.Name] = (Making)Delegate.CreateDelegate(typeof(Making), m); break; case ArmourAttribute r: b.Armours[r.Name] = (Dressing)Delegate.CreateDelegate(typeof(Dressing), m); break;
                case PlatesAttribute r: b.Plates[r.Name] = (Plating)Delegate.CreateDelegate(typeof(Plating), m); break; case CreatureAttribute r: { var grow = (Growing)Delegate.CreateDelegate(typeof(Growing), m); b.Names.Add(r.Name); if (r.Forms.Length == 0) b.Creatures[r.Name] = grow; else foreach (int f in r.Forms) b.Creatures[r.Name + "#" + f] = grow; break; }
            }
            return b;
        });
        /// <summary>Whether somebody made this enemy a body, in one form at least.</summary>
        public static bool Own(string enemy) => enemy != null && relics.Value.Names.Contains(enemy);
        /// <summary>The names somebody has made a model for: "held", "worn", "armour", "plates", "creatures".</summary>
        public static IEnumerable<string> Special(string kind) => kind == "held" ? relics.Value.Held.Keys : kind == "worn" ? relics.Value.Worn.Keys : kind == "armour" ? relics.Value.Armours.Keys : kind == "plates" ? relics.Value.Plates.Keys : (IEnumerable<string>)relics.Value.Creatures.Keys;

        /// <summary>The smith's bench: the model that grows, its colours, the item's picture, and shapes to put together. Bone: what the next pieces hang on (0 for a thing in the hand).</summary>
        internal sealed partial class Forge
        {
            public Statue S; public Kit K; public Flat F; public Read R; public string Name = ""; public int Slot, Tier = -1, Seed, Bone; public float C = 1; /* how coarse: 1 near, 2.1 across the field */ public bool Fine = true; public float Length; private Grain line;
            /// <summary>A long thing's picture along its own line: Line.Color(from, to) is the colour there is most of between two places, 0 at the grip's end, 1 at the tip.</summary>
            internal Grain Line => line ?? (line = new Grain(F, Slot == ISword || Slot == IDagger || Slot == IKatana || Slot == IWaki)); private System.Random random; public float Rnd(float a, float b) => a + (float)(random ?? (random = new System.Random(Seed))).NextDouble() * (b - a);
            public int N(int fine) => Math.Max(3, (int)(fine / C)); private Func<float, (int, int, float)> On { get { int b = Bone; return t => (b, b, 0); } }

            // ---- colours: Mat(what, 0xRRGGBB) or a colour of the picture. light: brighter or darker; glow: how much it shines by itself; size: of its pattern
            public int Mat(Stuff what, int rgb, float light = 1, float glow = 0, float size = 1) => K.Of(what, Read.Plain(rgb), light, glow, size); public int Mat(Stuff what, in Swatch w, float light = 1, float glow = 0, float size = 1) => K.Of(what, w, light, glow, size);
            /// <summary>The picture's rank-th most frequent colour, of those that fit; rgb where there is none.</summary>
            public Swatch Ink(int rank, int rgb, Func<Color32, bool> which = null) => Or(R.All(rank, which), rgb); public Swatch Loud(int rgb) => Or(R.All(0, Strong), rgb); public Swatch Dark(int rgb) => Or(R.All(0, c => Read.Light(c) < 0.25f), rgb); public Swatch Pale(int rgb) => Or(R.All(0, c => Read.Light(c) > 0.7f), rgb);

            // ---- plain shapes
            /// <summary>A round or many-sided rod along a line; r: its radius along the way, 0 to 1.</summary>
            public void Tube(int slot, IList<Vector3> at, Func<float, float> r, int sides = 10, bool sharp = false, byte edge = 140) => S.Loft(slot, at, t => Vector2.one * r(t), Statue.Circle(Math.Max(4, C > 1.5f ? sides / 2 + 1 : sides)), Side(at), On, sharp, edge);
            public void Tube(int slot, Vector3 a, Vector3 b, float ra, float rb, int sides = 10, bool sharp = false) => Tube(slot, new[] { a, Vector3.Lerp(a, b, 0.5f), b }, t => Mathf.Lerp(ra, rb, t), sides, sharp);
            /// <summary>The same with an oval or any other section: outline in its own x and y, side: where x points.</summary>
            public void Loft(int slot, IList<Vector3> at, Func<float, Vector2> size, Vector2[] outline, Vector3 side, bool sharp = false, byte edge = 150, float twist = 0) => S.Loft(slot, at, size, outline, side, On, sharp, edge, twist);
            private static Vector3 Side(IList<Vector3> at) { var d = at[at.Count - 1] - at[0]; return Math.Abs(d.x) > Math.Abs(d.y) + Math.Abs(d.z) ? Vector3.forward : Vector3.right; }
            public List<Vector3> Way(int n, Func<float, Vector3> f) => Curve(N(n), f); public void Ball(int slot, Vector3 at, float r, float high = 1) => Knob(S, slot, at, r, C, high, Bone); public void Gem(int slot, Vector3 at, float r, float high, int sides = 6) => Stone(S, slot, at, r, high, sides, 0.5f, Bone);
            /// <summary>A ring round at, its hole along axis.</summary>
            public void Ring(int slot, Vector3 at, Vector3 axis, float radius, float thick, float flat = 1) { var t0 = Turn.Along(axis, Math.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right); S.Loft(slot, Curve(N(28), t => at + t0 * V(Cs(t * Tau) * radius, 0, Sn(t * Tau) * radius)), t => new Vector2(thick * flat, thick), C > 1.5f ? Statue.Circle6 : Statue.Circle8, axis, On, false, 165); }
            /// <summary>A flat piece cut out along an outline (corners in order round its middle; stars and crescents too), lying across normal; up: where the outline's y points.</summary>
            public void Plate(int slot, Vector3 at, Vector3 normal, Vector3 up, Vector2[] outline, float thick, float bevel = 0.75f, bool sharp = true) { var x = Vector3.Cross(up, normal).normalized; S.Loft(slot, new[] { at - normal * thick, at - normal * thick * 0.55f, at + normal * thick * 0.55f, at + normal * thick }, t => Vector2.one * (t < 0.1f || t > 0.9f ? bevel : 1), outline, x, On, sharp, 175); }
            /// <summary>Clay: lumps that melt into each other (Ball, Cone, Box, Band, Cut... of Sculptor) for what has no edges. cell: how fine, 0.004 for a thing in the hand.</summary>
            public Part Clay(int slot, float cell) => S.Add(slot, cell * C); public void Sheet(int slot, int nu, int nv, Func<float, float, Vector3> at, Func<float, float, float> shade = null) { int b = Bone; S.Sheet(slot, N(nu), N(nv), at, (u, v) => (b, b, 0), shade); }

            // ---- blades and grips
            /// <summary>A blade of any outline along y: how far it reaches to the edge (+z) and to the back (-z) along its way, how thick it is; lean moves its middle line. groove: a fuller's slot, or -1.</summary>
            public void Blade(int flat, int edge, float y0, float y1, Func<float, float> front, Func<float, float> back, Func<float, float> thick, Func<float, float> lean = null, int groove = -1, bool both = true, int n = 34)
            {
                int g = groove < 0 ? flat : groove, b = both ? edge : flat; float deep = groove < 0 ? 1 : 0.42f; var o = new[] { new Vector2(1, 0), new Vector2(0.62f, 0.86f), new Vector2(0.24f, 1), new Vector2(0.13f, deep), new Vector2(-0.13f, deep), new Vector2(-0.24f, 1), new Vector2(-0.62f, both ? 0.86f : 1), new Vector2(-1, both ? 0 : 0.6f), new Vector2(-1, both ? 0 : -0.6f), new Vector2(-0.62f, both ? -0.86f : -1), new Vector2(-0.24f, -1), new Vector2(-0.13f, -deep), new Vector2(0.13f, -deep), new Vector2(0.24f, -1), new Vector2(0.62f, -0.86f) };
                var sides = new[] { edge, flat, flat, g, flat, flat, b, b, b, flat, flat, g, flat, flat, edge }; S.Loft(flat, Rise(N(n), y0, y1, t => V(0, 0, (front(t) - back(t)) * 0.5f + (lean == null ? 0 : lean(t)))), t => new Vector2(Math.Max(0.0006f, (front(t) + back(t)) * 0.5f), Math.Max(0.0005f, thick(t))), o, Vector3.forward, On, true, 160, 0, 255, sides);
            }
            /// <summary>Narrows to a point over the last part of the way.</summary>
            public static float Point(float t, float last = 0.16f) => t < 1 - last ? 1 : (float)Sure.Sqrt(Math.Max(0, (1 - t) / last)) * (0.35f + 0.65f * (1 - t) / last);
            public void Handle(int core, int cord, float from, float to, float r, float flat = 1) => Grip(S, core, cord, from, to, r, C, flat);
            /// <summary>A strip wound round a line: bandage, ribbon, wire.</summary>
            public void Wrap(int slot, Vector3 a, Vector3 b, float r, float turns, float wide, float thick = 0.0016f) // lies flat on what it is wound round
            {
                var t0 = Turn.Along(b - a, Math.Abs((b - a).normalized.z) < 0.9f ? Vector3.forward : Vector3.right); int n = Math.Max(6, N((int)(Math.Abs(turns) * 14))), f = S.Corners.Count; for (int i = 0; i <= n; i++) { float t = i / (float)n, q = t * turns * Tau, ca = Cs(q), sa = Sn(q); var o = Vector3.Lerp(a, b, t); foreach (var (h, up, nr, ny, e) in new[] { (0f, -wide, 0.4f, -1f, (byte)120), (thick, -wide * 0.80f, 0.8f, -0.6f, (byte)165), (thick, wide * 0.80f, 0.8f, 0.6f, (byte)165), (0f, wide, 0.4f, 1f, (byte)120) }) SwCorner(this, slot, o + t0 * V(ca * (r + h), up, sa * (r + h)), t0 * V(ca * nr, ny, sa * nr), e); }
                for (int i = 0; i < n; i++) for (int k = 0; k < 3; k++) { int c = f + i * 4 + k; SwQuad(this, c, c + 1, c + 5, c + 4); }
            }

            // ---- what makes a thing itself
            /// <summary>A horn, claw, fang or thorn: from at along way, bent toward bend.</summary>
            public void Horn(int slot, Vector3 at, Vector3 way, Vector3 bend, float len, float r, float rings = 0, int sides = 9) => Tube(slot, Curve(N(12), t => at + way * (len * t) + bend * (len * t * t)), t => r * (1.03f - t) * (1 + (rings > 0 ? 0.10f * Sn(t * rings) : 0)), sides);
            /// <summary>Tongues of fire or shadow licking along way.</summary>
            public void Flames(int slot, Vector3 at, Vector3 way, float size, int n, float wide) { var side = Vector3.Cross(way, Math.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized; var deep = Vector3.Cross(side, way).normalized; for (int i = 0; i < n; i++) { float a = i * 2.4f, q = wide * (float)Sure.Sqrt((i + 0.5f) / n), l = size * Rnd(0.55f, 1.1f), p = Rnd(0, 6); var o = at + side * (Cs(a) * q) + deep * (Sn(a) * q); Tube(slot, Curve(N(8), t => o + way * (l * t) + side * (size * 0.13f * Sn(t * 5 + p) * t) + deep * (size * 0.10f * Cs(t * 4 + p) * t)), t => size * 0.15f * (1.02f - t) * (0.6f + 0.9f * Sn(Math.Min(1, t * 1.6f) * 2.2f)), 6); } }
            /// <summary>Crystals bursting from a place, the longest along way.</summary>
            public void Crystals(int slot, Vector3 at, Vector3 way, float size, int n, float spread = 0.7f) { for (int i = 0; i < n; i++) { float a = i * 2.4f, q = i == 0 ? 0 : spread * (0.4f + 0.6f * i / n), l = size * (i == 0 ? 1 : Rnd(0.35f, 0.75f)); var side = Vector3.Cross(way, Math.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized; var d = (way + side * (Cs(a) * q) + Vector3.Cross(side, way) * (Sn(a) * q)).normalized; S.Loft(slot, new[] { at - d * (l * 0.08f), at + d * (l * 0.15f), at + d * (l * 0.72f), at + d * l }, t => Vector2.one * l * (t < 0.2f ? 0.13f : t < 0.5f ? 0.17f : t < 0.8f ? 0.13f : 0.004f), Statue.Circle6, side, On, true, 170); } }
            /// <summary>Links between two places, sagging.</summary>
            public void Chain(int slot, Vector3 a, Vector3 b, float sag, float link) { float len = (b - a).magnitude + sag * 1.4f; int n = Math.Max(3, (int)(len / (link * 1.5f))); if (C > 1.5f) { Tube(slot, Curve(8, t => Vector3.Lerp(a, b, t) - V(0, sag * 4 * t * (1 - t), 0)), t => link * 0.28f, 5); return; } for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n; Vector3 At(float q) => Vector3.Lerp(a, b, q) - V(0, sag * 4 * q * (1 - q), 0); var d = (At(t + 0.02f) - At(t - 0.02f)).normalized; var x = Vector3.Cross(d, (i & 1) == 0 ? Vector3.forward : Vector3.up + V(0.01f, 0, 0)).normalized; var c = At(t); S.Loft(slot, Curve(12, q => c + d * (Sn(q * Tau) * link) + x * (Cs(q * Tau) * link * 0.58f)), q => Vector2.one * link * 0.20f, Statue.Circle6, Vector3.Cross(d, x), On, false, 165); } }
            /// <summary>A feathered wing from a shoulder: span is where its tip goes, fall which way the feathers hang.</summary>
            public void Wing(int feather, int bone, Vector3 at, Vector3 span, Vector3 fall, int n, float wide) { Vector3 Arm(float t) => at + span * t + fall.normalized * (-span.magnitude * 0.22f * Sn(t * 3.1f)); Tube(bone, Curve(N(8), Arm), t => span.magnitude * 0.045f * (1.1f - 0.8f * t), 7); var normal = Vector3.Cross(span, fall).normalized; for (int i = 0; i < n; i++) { float t = (i + 0.6f) / n, l = fall.magnitude * (0.55f + 0.45f * Sn(0.6f + t * 2.0f)); var o = Arm(t); var d = (fall.normalized * (1.15f - 0.55f * t) + span.normalized * (0.15f + 0.95f * t)).normalized; float lift = 0.002f * (i & 1); S.Loft(feather, Curve(N(6), q => o + d * (l * q) + normal * (lift + 0.05f * l * q * q)), q => new Vector2(wide * (q < 0.75f ? 0.75f + 0.35f * q : 1.01f * (float)Sure.Sqrt(Math.Max(0, (1 - q) / 0.25f))), wide * 0.10f), Statue.Edge4, Vector3.Cross(d, normal), On, true, 165); } }
            /// <summary>An eye that looks along look, in two lids.</summary>
            public void Eye(int white, int iris, int pupil, int lid, Vector3 at, Vector3 look, float r, bool slit = false) { Ball(white, at, r); var t0 = Turn.Along(look, Math.Abs(look.y) < 0.9f ? Vector3.up : Vector3.forward); Loft(iris, new[] { at + look * (r * 0.86f), at + look * (r * 1.02f) }, t => Vector2.one * r * (0.58f - 0.10f * t), Statue.Circle(14), t0.X); Loft(pupil, new[] { at + look * (r * 0.98f), at + look * (r * 1.06f) }, t => new Vector2(r * (slit ? 0.09f : 0.24f), r * (slit ? 0.44f : 0.24f)), Statue.Circle(12), t0.X); if (lid < 0) return; foreach (float m in new[] { -1f, 1 }) Tube(lid, Curve(N(12), t => at + t0 * V(r * 1.12f * Cs(t * 3.1416f), r * (0.50f - 0.28f * Cs((t - 0.5f) * 3)), 0) + t0 * V(0, r * 0.12f, m * r * (0.35f + 0.42f * Sn(t * 3.1416f)))), t => r * 0.20f * (0.5f + 0.6f * Sn(t * 3.14f)), 7); }
            /// <summary>A skull that looks along +z, or -z; light: what burns in its sockets.</summary>
            public void Skull(int bone, int light, Vector3 at, float size, bool back = false) => Death(S, bone, light, at, size, C, back, Bone);
            /// <summary>Roots, vines, veins or tentacles winding along a line. thin: how thick each is.</summary>
            public void Vines(int slot, Vector3 a, Vector3 b, float r, float thin, int many, float turns, int leaf = -1) { var t0 = Turn.Along(b - a, Math.Abs((b - a).normalized.z) < 0.9f ? Vector3.forward : Vector3.right); for (int i = 0; i < many; i++) { float p = i * Tau / many, w = Rnd(0.8f, 1.2f); Vector3 At(float t) { float q = p + t * turns * Tau * w; return Vector3.Lerp(a, b, t) + t0 * V(Cs(q), 0, Sn(q)) * (r * (1 + 0.18f * Sn(t * 9 + p))); } Tube(slot, Curve(N((int)(14 * Math.Max(1, turns))), At), t => thin * (1.1f - 0.75f * t), 6); if (leaf >= 0) for (int k = 0; k < 4; k++) { float t = (k + 0.7f) / 4.4f; var o = At(t); Leaf(leaf, o, (o - Vector3.Lerp(a, b, t)).normalized + (b - a).normalized * 0.6f, thin * 7); } } }
            public void Leaf(int slot, Vector3 at, Vector3 way, float size) { way = way.normalized; var x = Vector3.Cross(way, Math.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized; var n = Vector3.Cross(x, way); Sheet(slot, 4, 6, (u, v) => at + way * (size * v) + x * ((u - 0.5f) * size * 0.62f * Sn(Math.Min(1, v * 1.02f) * 3.1f)) - n * (size * (0.16f * v * v + 0.10f * Math.Abs(u - 0.5f)))); }
            /// <summary>A toothed wheel with a hole and spokes.</summary>
            public void Gear(int slot, Vector3 at, Vector3 axis, float r, int teeth, float thick) { var o = new Vector2[teeth * 4]; for (int i = 0; i < o.Length; i++) { float a = (i + 0.5f) * Tau / o.Length; o[i] = new Vector2(Cs(a), Sn(a)) * r * ((i & 3) < 2 ? 1.16f : 0.94f); } var up = Turn.Along(axis, Math.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.forward).Z; Plate(slot, at, axis, up, o, thick, 0.96f); }
            /// <summary>Spikes along a line, standing away from its middle toward way.</summary>
            public void Spikes(int slot, IList<Vector3> line, Vector3 way, int n, float len, float r) { for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n * (line.Count - 1); int k = Math.Min(line.Count - 2, (int)t); Horn(slot, Vector3.Lerp(line[k], line[k + 1], t - k), way, Vector3.zero, len * (0.7f + 0.3f * Sn((i + 0.5f) / n * 3.14f)), r, 0, 6); } }
            /// <summary>Drops that hang and fall: blood, slime, water.</summary>
            public void Drips(int slot, IList<Vector3> under, int n, float len, float r) { for (int i = 0; i < n; i++) { float t = (i + Rnd(0.2f, 0.8f)) / n * (under.Count - 1); int k = Math.Min(under.Count - 2, (int)t); var o = Vector3.Lerp(under[k], under[k + 1], t - k); float l = len * Rnd(0.35f, 1); Tube(slot, Curve(N(6), q => o - V(0, l * q, 0)), q => r * (q < 0.7f ? 0.55f - 0.2f * q : 0.42f + 1.6f * (q - 0.7f)) * (q > 0.97f ? 0.1f : 1), 7); } }
        }

        private static Forge Bench(Statue s, Kit k, Flat f, string name, int slot, int seed, bool fine) => new Forge { S = s, K = k, F = f, R = new Read(f), Name = name, Slot = slot, Seed = seed, Fine = fine, C = fine ? 1 : 2.1f };
        /// <summary>The item's own model, if somebody made one.</summary>
        private static Statue Crafted(string name, int slot, Flat f, int seed, bool fine, out float length)
        {
            length = 0; if (!relics.Value.Held.TryGetValue(name, out var how)) return null; var s = new Statue { Rig = new Rig { Gait = Gait.Soft } }; for (int i = 0; i < 3; i++) s.Rig.Bone(Vector3.zero, 0); var k = new Kit(); var g = Bench(s, k, f, name, slot, seed, fine); how.make(g); length = g.Length > 0 ? g.Length : how.length > 0 ? how.length : Usual(slot); s.Slots = k.Slots.ToArray(); s.High = length; s.Wide = length * 0.5f; s.Goal = 14000; s.Fire(); return s;
        }
        private static float Usual(int slot) => slot switch { ISword => 0.64f, IDagger => 0.29f, IKatana => 0.62f, IWaki => 0.42f, IStaff => 0.70f, IWand => 0.31f, IScepter => 0.40f, IBow => 0.62f, IShield => 0.36f, ITome => 0.20f, ISpell => 0.22f, ISeal => 0.15f, IQuiver => 0.34f, IHelm => 0.24f, IPoison => 0.17f, ISkull => 0.17f, ITrap => 0.17f, IOrb => 0.15f, IPrism => 0.18f, IStar => 0.16f, ILute => 0.50f, ICloak => 0.50f, _ => 0.5f };
    }
}
