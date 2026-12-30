using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static RotfReborn.World3D.Motion;

namespace RotfReborn.World3D
{
    // Enemies who are people, and those who were: the sculpted heads of the players, bent by rule into orcs, goblins, elves, dwarves and vampires, with what life and death did to them carved in.
    // A head's net is made finer only where something is cut into it. The shader knows a face by Stuff.Face and leaves three numbers of every corner to us: Edge above 128 lays the slot's second colour over the skin
    // (a beard's shadow, war paint, soot, blood), Shade below 255 makes it paler (scars), Open below 255 darker (hollows).

    internal enum PeKin : byte { Man, Elf, Dwarf, Orc, Goblin, Ogre, Vampire, Ghoul, Zombie, Mummy, Skull, Hobbit }
    internal enum PeEye : byte { Plain, Blank, Ember, Socket, Sewn, Patch, Black }

    /// <summary>What a mark does to the skin at a place: higher or lower in millimetres, painted, paler, darker, of another stuff, or not there at all.</summary>
    internal struct PeTouch { public float High, Paint, Light, Dark; public bool Gone, Raw; }
    internal delegate void PeFill(Vector3 q, ref PeTouch t);
    /// <summary>A scar, a tattoo, a hole: how fine the net must be at a place, and what it does there. Places are those of the unbent face in millimetres from between the eyes.</summary>
    internal sealed class PeMark { public Func<Vector3, float> Cell; public PeFill Fill; public Color32 Tone; /* what its paint looks like */ public bool Flat; /* only colour */ }

    /// <summary>What an enemy's face looks like: his people, what is wrong with him, and what else hangs on him.</summary>
    internal sealed class PeMien
    { public string Who = ""; /* the enemy's name, for its story */
        public PeKin Kin; public int Look = -1, Skin = -1; /* which face of the book and which picture of skin; -1: by the seed */ public float Gaunt, Snarl, Gape, Frown = 0.5f, Rot, Old; public bool Teeth, Needles, Broken /* a nose */; public int Gaps; /* which teeth are missing, a bit each */
        public PeEye Right, Left; public Color32 Iris; public bool Coloured, Slit; public float Lit = 1.4f; public readonly List<Func<PeNet, PeMark>> Marks = new List<Func<PeNet, PeMark>>(); public Hat Under; /* what presses the hair, when the hat is a piece of ours */ public bool NoBrows; public float Tusk, Fang; public Color32 Bone = new Color32(206, 190, 150, 255);
        public Action<Sculptor.Forge, Person> More; /* pieces for the whole body, added before it is fired */ public bool Noseless, Sea, Honest; /* a sailor; a keeper of a shop */ public int Hairdo = -1, Beard = -1; public bool Dried; public Color32 DriedTone; /* a face of another colour than the rest: a mummy's under its linen */
    }

    /// <summary>A head's net while it is worked on.</summary>
    internal sealed class PeNet
    {
        public struct Knot { public Vector3 At, Normal; public float U, V, Open, Beard; public float W0, W1, W2, W3, W4, W5; public byte Kind; public float Jaw => W1; }
        public readonly List<Knot> Knots = new List<Knot>(); public List<int> Index = new List<int>(); public Vector3 Eye; public float Ball, Shut; public int Skin, Seed; private readonly System.Random random;
        public float Rnd(float a, float b) => a + (float)random.NextDouble() * (b - a);

        public PeNet(HeadBook book, HeadBook.One h, int seed)
        {
            Eye = h.Eye; Ball = h.Ball; Shut = h.Shut; Skin = h.Skin; Seed = seed; random = new System.Random(seed * 13 + 5); for (int i = 0; i < book.Kind.Length; i++) { var p = h.Pull; int k = i * 6; float all = Math.Max(1, p[k] + p[k + 1] + p[k + 2] + p[k + 3] + p[k + 4] + p[k + 5]); Knots.Add(new Knot { At = h.At[i], Normal = h.Normal[i], U = book.U[i], V = book.V[i], Open = h.Open[i] / 255f, Beard = book.Beard[i] / 255f, Kind = book.Kind[i], W0 = p[k] / all, W1 = p[k + 1] / all, W2 = p[k + 2] / all, W3 = p[k + 3] / all, W4 = p[k + 4] / all, W5 = p[k + 5] / all }); }
            Index.AddRange(book.Index);
        }

        /// <summary>Where the skin is, seen from in front.</summary>
        public float Front(float x, float y)
        {
            float best = -200; for (int t = 0; t + 2 < Index.Count; t += 3) { var a = Knots[Index[t]]; if (a.Kind != 0) continue; Vector3 p = a.At, q = Knots[Index[t + 1]].At, r = Knots[Index[t + 2]].At; if (Math.Min(p.x, Math.Min(q.x, r.x)) > x || Math.Max(p.x, Math.Max(q.x, r.x)) < x || Math.Min(p.y, Math.Min(q.y, r.y)) > y || Math.Max(p.y, Math.Max(q.y, r.y)) < y) continue; float area = (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x); if (Math.Abs(area) < 1e-6f) continue; float u = ((q.x - x) * (r.y - y) - (q.y - y) * (r.x - x)) / area, v = ((r.x - x) * (p.y - y) - (r.y - y) * (p.x - x)) / area, w = 1 - u - v; if (u < -0.001f || v < -0.001f || w < -0.001f) continue; best = Math.Max(best, p.z * u + q.z * v + r.z * w); }
            return best;
        }
        public Vector3 On(float x, float y) => new Vector3(x, y, Front(x, y));
        public Vector3[] Line(params float[] xy) { var l = new Vector3[xy.Length / 2]; for (int i = 0; i < l.Length; i++) l[i] = On(xy[i * 2], xy[i * 2 + 1]); return l; }

        /// <summary>As fine as the marks wish, but never more triangles than many: then all of it a little coarser.</summary>
        public void Carve(Func<Vector3, float> cell, int many)
        {
            int knots = Knots.Count; var index = Index; wish.Clear(); foreach (var k0 in Knots) wish.Add(k0.Kind == 0 ? cell(k0.At) : 99); for (float k = 1.15f; ; k *= 1.35f) { Refine(cell, k, 4, many * 3); if (Index.Count <= many * 3 || k > 4) return; Knots.RemoveRange(knots, Knots.Count - knots); wish.RemoveRange(knots, wish.Count - knots); Index = index; }
        }
        /// <summary>Halves every edge that is longer than the wish of its middle, round after round; neighbours agree, so nothing tears.</summary>
        private readonly List<float> wish = new List<float>(); // what every knot itself wishes; a wish never grows by more than 1.1 mm a millimetre, so most edges need not ask
        private void Refine(Func<Vector3, float> cell, float by, int rounds, int most)
        {
            for (int round = 0; round < rounds; round++)
            {
                var half = new Dictionary<long, int>(); int many = 0; int Half(int a, int b)
                {
                    long key = a < b ? (long)a << 32 | (uint)b : (long)b << 32 | (uint)a; if (half.TryGetValue(key, out int m)) return m; var p = Knots[a]; var q = Knots[b]; if (p.Kind != 0) return half[key] = -1; var mid = (p.At + q.At) / 2; float len = (p.At - q.At).magnitude, least = Math.Max(wish[a], wish[b]) - 0.55f * len; if (len <= least * by * 1.35f) return half[key] = -1; float own = cell(mid); if (len <= own * by * 1.35f) return half[key] = -1; many++; wish.Add(own);
                    var c = p; c.At = mid; c.Normal = Statue.Unit(p.Normal + q.Normal, p.Normal); c.U = (p.U + q.U) / 2; c.V = (p.V + q.V) / 2; c.Open = (p.Open + q.Open) / 2; c.Beard = (p.Beard + q.Beard) / 2; c.W0 = (p.W0 + q.W0) / 2; c.W1 = (p.W1 + q.W1) / 2; c.W2 = (p.W2 + q.W2) / 2; c.W3 = (p.W3 + q.W3) / 2; c.W4 = (p.W4 + q.W4) / 2; c.W5 = (p.W5 + q.W5) / 2;
                    // a little out along the normals, or a finer net would show the old one's flat sides
                    c.At += (p.Normal * Vector3.Dot(p.Normal, p.At - mid) + q.Normal * Vector3.Dot(q.Normal, q.At - mid)) * 0.25f; Knots.Add(c); return half[key] = Knots.Count - 1;
                }
                var to = new List<int>(Index.Count * 2); void Tri(int a, int b, int c) { to.Add(a); to.Add(b); to.Add(c); }
                for (int t = 0; t + 2 < Index.Count; t += 3)
                {
                    int a = Index[t], b = Index[t + 1], c = Index[t + 2], ab = Half(a, b), bc = Half(b, c), ca = Half(c, a), n = (ab >= 0 ? 1 : 0) + (bc >= 0 ? 1 : 0) + (ca >= 0 ? 1 : 0); if (n == 0) { Tri(a, b, c); continue; }
                    if (n == 3) { Tri(a, ab, ca); Tri(ab, b, bc); Tri(ca, bc, c); Tri(ab, bc, ca); continue; }
                    // turned so that one kind of each is enough
                    if (n == 1) { if (bc >= 0) { int s = a; a = b; b = c; c = s; ab = bc; } else if (ca >= 0) { int s = c; c = b; b = a; a = s; ab = ca; } Tri(a, ab, c); Tri(ab, b, c); continue; }
                    if (ab < 0) { int s = a; a = b; b = c; c = s; ab = bc; bc = ca; } else if (bc < 0) { int s = c; c = b; b = a; a = s; bc = ab; ab = ca; } Tri(a, ab, c); Tri(ab, bc, c); Tri(ab, b, bc);
                }
                Index = to; if (many == 0 || to.Count > most) return;
            }
        }
    }

    public static partial class Sculptor
    {
        private static readonly ConditionalWeakTable<Person, PeMien> peMiens = new ConditionalWeakTable<Person, PeMien>();
        /// <summary>How somebody looks who is no player; null: like everybody.</summary>
        internal static PeMien PeOf(Person p) => peMiens.TryGetValue(p, out var m) ? m : null;
        internal static PeMien PeSet(Person p, PeMien m) { peMiens.Remove(p); peMiens.Add(p, m); return m; }

        // ---- small sums

        internal static float PeSoft(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        /// <summary>How far a place is from a line of points, and how far along it (0 to 1).</summary>
        internal static float PeFar(Vector3 q, Vector3[] line, out float along)
        {
            float best = 1e9f, run = 0, at = 0, all = 0; for (int i = 0; i + 1 < line.Length; i++) { var d = line[i + 1] - line[i]; float l = d.magnitude; if (l < 1e-5f) continue; float t = Mathf.Clamp01(Vector3.Dot(q - line[i], d) / (l * l)), far = (q - line[i] - d * t).magnitude; if (far < best) { best = far; at = run + l * t; } run += l; } all = Math.Max(1e-4f, run); along = at / all; return best;
        }
        /// <summary>Smooth noise from -1 to 1; the same for the same seed.</summary>
        internal static float PeNoise(Vector3 p, float size, int seed)
        {
            p = p / size + new Vector3(seed * 1.37f % 97, seed * 2.11f % 89, seed * 0.73f % 83); int i = (int)Math.Floor(p.x), j = (int)Math.Floor(p.y), k = (int)Math.Floor(p.z); float x = p.x - i, y = p.y - j, z = p.z - k; x = x * x * (3 - 2 * x); y = y * y * (3 - 2 * y); z = z * z * (3 - 2 * z); float H(int a, int b, int c) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263 + c * 1274126177); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 0xFFFF) / 32767.5f - 1; } } float L(float a, float b, float t) => a + (b - a) * t;
            return L(L(L(H(i, j, k), H(i + 1, j, k), x), L(H(i, j + 1, k), H(i + 1, j + 1, k), x), y), L(L(H(i, j, k + 1), H(i + 1, j, k + 1), x), L(H(i, j + 1, k + 1), H(i + 1, j + 1, k + 1), x), y), z);
        }
        internal static Vector3 PePush(Vector3 q, float x, float y, float z, float r, Vector3 by) { float m = q.x < 0 ? -1 : 1, dx = (Math.Abs(q.x) - x) / r, dy = (q.y - y) / r, dz = (q.z - z) / r, k = (float)Math.Exp(-(dx * dx + dy * dy + dz * dz)); if (x == 0) { by.x = 0; } return q + new Vector3(by.x * m * k, by.y * k, by.z * k); }
        internal static Color32 PeRgb(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);

        // ---- each people's way of being bent. q: where the skin is, w: how much it goes with the jaw

        private delegate Vector3 PeBend(Vector3 q, float w);
        private static PeBend PeShape(PeMien m, PeNet net, Person p, bool hair = false /* it does not grow out with the ears */)
        {
            bool tucked = hair || p.Hat == Hat.Hood || p.Hat == Hat.Cowl || p.Hat == Hat.Helm || p.Hat == Hat.Great || p.Hat == Hat.Turban || p.Hat == Hat.Nemes || p.Hat == Hat.Samurai || p.Hat == Hat.Horned || m.Under == Hat.Hood || m.Kin == PeKin.Vampire && !p.Bald && p.LongHair; var steps = new List<PeBend>(); var eye = net.Eye; float eyeK = 1, slant = 0; int s = net.Seed; float side = (s & 1) == 0 ? 1 : -1; Vector3 v3(float x, float y, float z) => new Vector3(x, y, z);
            // the wide sweep of a skull or jaw: how much of a height belongs to it
            float Low(float y, float from, float to) => PeSoft((from - y) / (from - to)); float Up(float y, float from, float to) => PeSoft((y - from) / (to - from)); float Fore(Vector3 q) => PeSoft((q.z - 5) / 55);
            Vector3 Ears(Vector3 q, float lng, float up, float back, float thick) { float a = Math.Abs(q.x); if (a < 67 || q.y < -46 || q.y > 34 || q.z > 24 || q.z < -44) return q; if (tucked) { q.x = Math.Sign(q.x) * (67 + (a - 67) * 0.35f); return q; } float m0 = Math.Sign(q.x), k = PeSoft((a - 67) / 14) * PeSoft((q.y + 46) / 14), t = PeSoft((q.y + 34) / 52); return q + v3(m0 * lng * k * t * t, up * k * t * t + (q.y + 10) * thick * k, -back * k * t * t); }
            switch (m.Kin)
            {
                case PeKin.Orc: case PeKin.Ogre:
                {
                    bool big = m.Kin == PeKin.Ogre; eyeK = 0.88f; float wide = big ? 0.40f : 0.32f;
                    steps.Add((q, w) => { float l = Low(q.y, -20, -78), neck = Low(q.y, -112, -150), f = Fore(q); q.x *= 1 + wide * l * (1 - 0.35f * neck) + 0.10f * Low(q.y, 30, -10); q.z += 9 * l * f * (1 - neck) + (big ? 5 : 0) * l * f * (1 - neck); q.y -= 9 * l * (1 - neck) * f; return q; }); // a jaw like a shovel
                    steps.Add((q, w) => { float h = Up(q.y, 22, 100), f = Fore(q); q.z -= 26 * h * f; q.y -= (big ? 26 : 16) * h; q.x *= 1 - (big ? 0.12f : 0.05f) * h; return q; }); // low, sloping forehead
                    steps.Add((q, w) => { q = PePush(q, 20, 17, 88, 17, v3(1, -3.5f, 12)); q = PePush(q, 46, 16, 70, 18, v3(6, -1.5f, 9)); return PePush(q, 0, 12, 94, 12, v3(0, -2, 8)); }); // the brow hangs over the eyes
                    steps.Add((q, w) => { if (q.z > 88 && q.y < -8 && q.y > -56 && Math.Abs(q.x) < 30) { float k = PeSoft((q.z - 88) / 10) * PeSoft((q.y + 56) / 8) * PeSoft((-8 - q.y) / 10); q.z = Mathf.Lerp(q.z, 92 + (q.z - 92) * 0.58f, k); q.x *= 1 + 0.62f * k; q.y += 6.5f * k; } return q; }); // a flat, wide snout
                    steps.Add((q, w) => { q = PePush(q, 52, -22, 58, 22, v3(7, 3, 6)); q = PePush(q, 13, -82, 96, 15, v3(4, 2, 8)); return PePush(q, 26, -106, 74, 22, v3(8, -4, 6)); }); steps.Add((q, w) => Ears(q, big ? 10 : 26, big ? 0 : 14, 20, big ? -0.1f : 0.25f)); steps.Add((q, w) => { float n = Low(q.y, -96, -150); q.x *= 1 + 0.34f * n; if (q.z < 0) q.z *= 1 + 0.22f * n; return q; }); break;
                }
                case PeKin.Goblin:
                    eyeK = 1.20f; slant = 0.16f;
                    steps.Add((q, w) => { float l = Low(q.y, -30, -100), f = Fore(q); q.x *= 1 - 0.30f * l * f + 0.10f * Up(q.y, -10, 40); q.z -= 5 * l * f * (1 - Low(q.y, -112, -150)); return q; });
                    steps.Add((q, w) => PePush(q, 0, -104, 90, 16, v3(0, -13, 15))); // a chin like a shoe's toe
                    steps.Add((q, w) => { if (q.z > 86 && q.y < 6 && q.y > -58 && Math.Abs(q.x) < 26) { float k = PeSoft((q.z - 86) / 26) * PeSoft((q.y + 58) / 12) * PeSoft((6 - q.y) / 22); q.z += 30 * k; q.y -= 15 * k * k; q.x *= 1 + 0.16f * k; } return PePush(q, 0, -8, 98, 9, v3(0, 0, 6)); }); // the nose, long and hooked
                    steps.Add((q, w) => { q = PePush(q, 48, -18, 66, 15, v3(7, 3, 7)); q = PePush(q, 44, -52, 56, 18, v3(-10, 0, -9)); return PePush(q, 26, 18, 84, 14, v3(1, 1, 7)); }); steps.Add((q, w) => q.z < 50 || q.y > -50 || q.y < -96 ? q : PePush(q, 28, -72, 82, 13, v3(9, 6, -2))); steps.Add((q, w) => Ears(q, 128, 26, 34, 0.55f)); steps.Add((q, w) => { float n = Low(q.y, -110, -150); q.x *= 1 - 0.16f * n; return q; }); break;
                case PeKin.Elf:
                    eyeK = 1.05f; slant = 0.20f; steps.Add((q, w) => { float l = Low(q.y, -28, -104), f = Fore(q); q.x *= 1 - 0.17f * l * f - 0.05f; q.y *= q.y > -112 ? 1.045f : 1; q = PePush(q, 47, -14, 66, 15, v3(4, 3, 5)); q = PePush(q, 42, -48, 60, 17, v3(-6, 0, -6)); return PePush(q, 34, 20, 82, 13, v3(2, 5, 1)); }); steps.Add((q, w) => { if (q.z > 92 && q.y < 0 && q.y > -54) { float k = PeSoft((q.z - 92) / 14) * PeSoft((q.y + 54) / 10); q.x *= 1 - 0.20f * k; } return q; }); steps.Add((q, w) => Ears(q, 30, 58, 26, 0.10f)); break;
                case PeKin.Dwarf:
                    steps.Add((q, w) => { float n = Low(q.y, -108, -150); q.x *= 1.13f + 0.08f * Low(q.y, 10, -60) + 0.10f * n; q.y *= q.y > -112 ? 0.95f : 1; return q; }); steps.Add((q, w) => { if (q.z > 90 && q.y < -10 && q.y > -56 && Math.Abs(q.x) < 26) { float k = PeSoft((q.z - 90) / 18) * PeSoft((q.y + 56) / 9) * PeSoft((-10 - q.y) / 18); q.x *= 1 + 0.55f * k; q.z += 8 * k; q.y -= 3 * k; } return q; }); steps.Add((q, w) => { q = PePush(q, 22, 17, 88, 16, v3(1, -2.5f, 8)); q = PePush(q, 48, 15, 70, 16, v3(4, -1, 5)); return PePush(q, 46, -24, 64, 17, v3(5, 3, 7)); }); steps.Add((q, w) => Ears(q, 5, 0, 0, 0.18f)); break;
                case PeKin.Hobbit: eyeK = 1.08f; steps.Add((q, w) => { q.x *= 1.05f; q.y *= q.y > -112 ? 0.95f : 1; q = PePush(q, 40, -38, 66, 18, v3(5, 0, 5)); return q; }); steps.Add((q, w) => Ears(q, 12, 18, 6, 0.05f)); break;
                case PeKin.Vampire:
                    slant = 0.10f; steps.Add((q, w) => { float h = Up(q.y, 30, 108), f = Fore(q); q.y += 13 * h; q.z -= 6 * h * f; q.x *= 1 - 0.10f * Low(q.y, -30, -100) * f; return q; }); steps.Add((q, w) => { q = PePush(q, 26, 17, 86, 14, v3(0, 1, 7)); q = PePush(q, 0, 8, 94, 9, v3(0, -2, 4)); return q; }); steps.Add((q, w) => { if (q.z > 94 && q.y < 2 && q.y > -54) { float k = PeSoft((q.z - 94) / 16) * PeSoft((q.y + 54) / 12); q.x *= 1 - 0.24f * k; q.z += 5 * k; q.y -= 3 * k; } return q; }); steps.Add((q, w) => Ears(q, 26, 40, 16, 0.22f)); break;
            }
            // hunger draws the cheeks in, sinks the temples and the eyes, and leaves the bones standing
            float g = m.Gaunt; if (g > 0) steps.Add((q, w) => { q = PePush(q, 46, -46, 62, 19, v3(-11, 0, -11) * g); q = PePush(q, 58, -58, 34, 20, v3(-6, 1, -2) * g); q = PePush(q, 66, 16, 46, 20, v3(-9, 0, -3) * g); q = PePush(q, 48, -14, 68, 11, v3(1.5f, 1, 3) * g); q = PePush(q, 30, -17, 84, 10, v3(0, 0, -5.5f) * g); q = PePush(q, 17, 4, 90, 7, v3(0, 0, -3.5f) * g); float n = Low(q.y, -112, -140); q.x *= 1 - 0.14f * g * n; if (q.z > -20) q.z -= 6 * g * n * PeSoft((q.z + 20) / 40); return q; });
            if (m.Noseless) steps.Add((q, w) => { if (q.z < 88 || q.y > 8 || q.y < -58 || Math.Abs(q.x) > 26) return q; float k = PeSoft((8 - q.y) / 14) * PeSoft((q.y + 58) / 9); q.z = Mathf.Lerp(q.z, 88 + (q.z - 88) * 0.22f, k); return q; }); // only its root still stands
            // a brow drawn down over the nose
            float frown = m.Frown; steps.Add((q, w) => { q = PePush(q, 11, 16, 92, 12, v3(-2.4f, -5.2f, 3.0f) * frown); return PePush(q, 42, 20, 80, 14, v3(0.5f, 2.4f, 0.5f) * frown); });
            if (m.Broken) { float off = side * net.Rnd(4.5f, 7.5f); steps.Add((q, w) => { if (q.z < 84 || q.y > 6 || q.y < -54 || Math.Abs(q.x) > 26) return q; float t = (-q.y) / 50, k = PeSoft((q.z - 84) / 14); q.x += off * k * (float)Math.Sin(Mathf.Clamp01(t) * 3.1f) * (t < 0.5f ? 1 : 0.55f); q.z -= 4.5f * k * Hill(q.y, -20, 9); q.x *= 1 + 0.10f * k; return q; }); }
            // the mouth: lips drawn from the teeth, the jaw let down
            float snarl = m.Snarl; if (snarl > 0) steps.Add((q, w) => { if (q.z < 66 || q.y > -44 || q.y < -116) return q; float x = Math.Abs(q.x), upper = w > 0.30f ? 0 : 1; float k = PeSoft((36 - x) / 20), b = 0.55f + 0.45f * Hill(x, 15, 9); if (upper > 0) { q.y += snarl * 7.5f * k * b * PeSoft((-46 - q.y) / 16); q.z -= snarl * 1.5f * k; } else q.y -= snarl * 5.5f * k * PeSoft((q.y + 118) / 26); return PePush(q, 28, -46, 84, 12, v3(3, 3.5f, 2.5f) * snarl); });
            float gape = m.Gape; if (gape > 0) steps.Add((q, w) => PeJaw(q, gape * Math.Min(1, w * 1.16f)));
            if (m.Noseless) steps.Add((q, w) => { if (q.y < 0 && q.y > -63 && Math.Abs(q.x) < 20 && w < 0.2f) { float most = 88.5f + 13 * PeSoft((-45 - q.y) / 14); if (q.z > most) q.z = most; } return q; }); // nothing sticks out where it was
            // whatever is bent, the ball must still fit its lids: round it the skin only goes with it, grows with it and turns with it
            Vector3 All(Vector3 q, float w) { foreach (var step in steps) q = step(q, w); return q; } var to = All(eye, 0); if (g > 0 || m.Rot > 0) to.z -= 3.5f * Math.Max(g, m.Rot); peEye = to; peEyeK = eyeK; float cs = (float)Math.Cos(slant), sn = (float)Math.Sin(slant);
            return (q, w) => { var o = All(q, w); float mm = q.x < 0 ? -1 : 1; var e = v3(eye.x * mm, eye.y, eye.z); float far = (q - e).magnitude, k = 1 - PeSoft((far - 14.5f) / 13); if (k <= 0) return o; var d = (q - e) * eyeK; d = v3(d.x * cs - d.y * sn * mm, d.y * cs + d.x * sn * mm, d.z); return Vector3.Lerp(o, v3(to.x * mm, to.y, to.z) + d, k); };
        }
        [ThreadStatic] private static Vector3 peEye; [ThreadStatic] private static float peEyeK; // where PeShape put the eyes, and how large they became
        private static Vector3 PeJaw(Vector3 q, float turn) { const float y0 = -14, z0 = 4; float c = (float)Math.Cos(turn), s = (float)Math.Sin(turn), y = q.y - y0, z = q.z - z0; return new Vector3(q.x, y0 + y * c - z * s, z0 + z * c + y * s); }
        /// <summary>The normal after bending: from what becomes of two small steps along the skin.</summary>
        private static Vector3 PeTurned(Vector3 n, Func<Vector3, Vector3> f, Vector3 q) { const float e = 0.7f; var a = Statue.Unit(Vector3.Cross(n, Math.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right), Vector3.right); var b = Vector3.Cross(n, a); var o = Vector3.Cross(f(q + a * e) - f(q - a * e), f(q + b * e) - f(q - b * e)); if (Vector3.Dot(Vector3.Cross(a, b), n) < 0) o = -o; return Statue.Unit(o, n); }

        // ---- the head

        private static bool PeHead(Statue s, Kit kit, Person p, PeMien m)
        {
            var book = HeadBook.Book; if (book == null) return false; int seed = p.Seed & 0x7FFFFFFF, kinds = p.Woman ? women.Length : men.Length, which = m.Look >= 0 ? m.Look % kinds : p.Look >= 0 ? p.Look % kinds : seed / 3 % kinds; which += p.Woman ? men.Length : 0; if (which >= book.All.Length) return false; if (m.Kin == PeKin.Skull) { PeSkull(s, kit, p, m, true); PeFinish(s, kit, p, m); return true; }
            var h = book.All[which]; var net = new PeNet(book, h, seed); var r = s.Rig; var bend = PeShape(m, net, p); Vector3 eye = peEye; float ball = net.Ball * peEyeK; r.Eyes = r.Count; foreach (float e in new[] { 1f, -1 }) r.Bone(P(e * eye.x, eye.y, eye.z), Head); foreach (float e in new[] { 1f, -1 }) r.Bone(P(e * eye.x, eye.y, eye.z), Head); r.Shut = h.Shut;
            for (int i = 0; i < kit.Slots.Count; i++) { var q = kit.Slots[i]; if (q.Stuff == Stuff.Skin && !Read.Skinlike(q.Fixed)) { q.Lie = 3; q.Light *= 0.80f; q.Tone = PeRgb(0x3A2E20); kit.Slots[i] = q; } } // a hide without a beast's pale belly
            var clay = s.Add(kit.Of(Stuff.Skin, p.Skin), 0.01f); clay.Unseen = true; clay.Lumps.Add(Ball(P(0, 24, -12), R3(68, 74, 84), Head)); clay.Lumps.Add(Ball(P(0, -42, 32), R3(44, 54, 44), Head, 0.02f)); clay.Lumps.Add(Cone(P(0, -90, -18), P(0, -200, -26), 46 * Mm, 50 * Mm, Neck, 0.014f)); s.Inside = clay;

            var marks = new List<PeMark>(); foreach (var make in m.Marks) { var mark = make(net); if (mark != null) marks.Add(mark); } if (marks.Count > 0) net.Carve(q => { float c = 99; foreach (var mark in marks) c = Math.Min(c, mark.Cell(q)); return c; }, 19000);
            // colours: the skin as it is, once more for every paint, and raw flesh
            var tone = Read.Plain(0); tone.Color = PeSkinTone(m.Dried ? m.DriedTone : p.Skin.Color); int layer = 1 + (m.Skin >= 0 ? m.Skin : h.Skin); int Skinned(Color32 second) { int k = kit.Of(Stuff.Face, tone, 1, 0, layer); var q = kit.Slots[k]; q.Tone = second; kit.Slots[k] = q; return k; } int skin = Skinned(Beardy(p)); var inks = new int[marks.Count]; for (int i = 0; i < inks.Length; i++) inks[i] = -1; int raw = -1, hair = m.NoBrows ? -1 : Shade(kit, p, 1), lash = m.NoBrows ? -1 : kit.Of(Stuff.Card, Read.Plain(0x0E0A08), 1, 0, 2, true);
            bool hair0 = !p.Woman && m.Kin != PeKin.Elf && m.Kin != PeKin.Goblin && m.Kin != PeKin.Vampire && m.Kin != PeKin.Orc; float shadow = !hair0 ? 0 : p.Beard ? 118 : 22 + 60 * ((p.Seed >> 2 & 0xFF) / 255f); // robbers shave seldom

            int n = net.Knots.Count; var at = new Vector3[n]; var normal = new Vector3[n]; var touch = new PeTouch[n]; var paint = new float[Math.Max(1, marks.Count) * n]; bool shut = p.Hat == Hat.Great; var sewn = new[] { m.Right == PeEye.Sewn || m.Right == PeEye.Patch, m.Left == PeEye.Sewn || m.Left == PeEye.Patch };
            PeTouch Touch(Vector3 q, int store) { var all = default(PeTouch); for (int i = 0; i < marks.Count; i++) { var one = default(PeTouch); if (store < 0 && marks[i].Flat) continue; marks[i].Fill(q, ref one); all.High += one.High; all.Light = Math.Max(all.Light, one.Light); all.Dark = 1 - (1 - all.Dark) * (1 - one.Dark); all.Gone |= one.Gone; all.Raw |= one.Raw; if (store >= 0) paint[store * marks.Count + i] = one.Paint; } return all; }
            for (int i = 0; i < n; i++)
            {
                var k = net.Knots[i]; if (k.Kind == 0) { touch[i] = Touch(k.At, i); if (Math.Abs(touch[i].High) < 0.02f) touch[i].High = 0; } var o = k.Normal; float w = k.Jaw; int lid = k.W4 > 0.01f ? 0 : k.W5 > 0.01f ? 1 : -1; float closed = lid >= 0 && sewn[lid] ? h.Shut * (lid == 0 ? k.W4 : k.W5) : 0; var c0 = new Vector3((lid == 0 ? 1 : -1) * net.Eye.x, net.Eye.y, net.Eye.z);
                Vector3 Place(Vector3 q) { float high = k.Kind == 0 && marks.Count > 0 && touch[i].High != 0 ? Touch(q, -1).High : 0; if (closed > 0) { q = c0 + Turn.Nod(closed) * (q - c0); q.z -= 2.5f * closed; } return bend(q + o * high, w); }
                at[i] = Place(k.At); normal[i] = PeTurned(o, Place, k.At); if (touch[i].Gone) touch[i].Raw = false; var a = at[i]; if (a.y < -128 && p.Dress != Dress.Bare) { float s0 = Mathf.Clamp01((-128 - a.y) / 50); a.x *= 1 - 0.62f * s0; a.z = Mathf.Lerp(a.z, -24 + (a.z + 24) * 0.50f, s0); } if (shut) { if (a.z > 96) a.z = 96 + (a.z - 96) * 0.25f; float over = Math.Abs(a.x) - 72; if (over > 0 && a.y > -90) a.x = Math.Sign(a.x) * (72 + over * 0.2f); } at[i] = a;
            }
            // corners come out once for every colour they are part of
            var made = new Dictionary<long, int>(); int from = s.Corners.Count; int Emit(int i, int slot, float second)
            {
                long key = (long)i << 9 | (uint)slot; if (made.TryGetValue(key, out int got)) return got; var k = net.Knots[i]; var t = touch[i]; var c = new Corner { At = P(at[i].x, at[i].y, at[i].z), Normal = normal[i], Slot = (byte)slot, Open = (byte)(255 * Mathf.Clamp01(k.Open * (1 - t.Dark))), Edge = (byte)(128 + 127 * Mathf.Clamp01(second)), Shade = (byte)(255 * (1 - Mathf.Clamp01(t.Light))), U = (ushort)k.U, V = (ushort)k.V }; float w4 = sewn[0] ? 0 : k.W4, w5 = sewn[1] ? 0 : k.W5; PeWeigh(ref c, (Head, k.W0 + (k.W4 - w4) + (k.W5 - w5)), (Jaw, k.W1), (Neck, k.W2), (Chest, k.W3), (r.Eyes + 2, w4), (r.Eyes + 3, w5)); s.Corners.Add(c); return made[key] = s.Corners.Count - 1;
            }
            for (int t = 0; t + 2 < net.Index.Count; t += 3)
            {
                int a = net.Index[t], b = net.Index[t + 1], c = net.Index[t + 2]; byte kind = net.Knots[a].Kind; if (kind != 0) { int card = kind == 1 ? hair : lash; if (card >= 0) { s.Index.Add(Emit(a, card, 0)); s.Index.Add(Emit(b, card, 0)); s.Index.Add(Emit(c, card, 0)); } continue; }
                int gone = (touch[a].Gone ? 1 : 0) + (touch[b].Gone ? 1 : 0) + (touch[c].Gone ? 1 : 0); if (gone >= 2) continue; int rawly = (touch[a].Raw ? 1 : 0) + (touch[b].Raw ? 1 : 0) + (touch[c].Raw ? 1 : 0); if (rawly >= 2) { if (raw < 0) raw = kit.Of(Stuff.Flesh, Read.Plain(m.Kin == PeKin.Zombie || m.Kin == PeKin.Ghoul ? 0x5A2620 : 0x7A2018)); s.Index.Add(Emit(a, raw, 0)); s.Index.Add(Emit(b, raw, 0)); s.Index.Add(Emit(c, raw, 0)); continue; }
                int best = -1; float much = 0.02f; for (int i = 0; i < marks.Count; i++) { float v = paint[a * marks.Count + i] + paint[b * marks.Count + i] + paint[c * marks.Count + i]; if (v > much) { much = v; best = i; } }
                if (best < 0) { float B(int i) => shadow * net.Knots[i].Beard / 127f; s.Index.Add(Emit(a, skin, B(a))); s.Index.Add(Emit(b, skin, B(b))); s.Index.Add(Emit(c, skin, B(c))); }
                else { if (inks[best] < 0) inks[best] = Skinned(marks[best].Tone); int k = inks[best]; s.Index.Add(Emit(a, k, paint[a * marks.Count + best])); s.Index.Add(Emit(b, k, paint[b * marks.Count + best])); s.Index.Add(Emit(c, k, paint[c * marks.Count + best])); }
            }
            // the inside of the cheeks, dark: else the far one shines through an open mouth
            if (m.Snarl > 0.25f || m.Gape > 0 || m.Rot > 0.4f || m.Teeth)
            {
                int inside = kit.Of(Stuff.Cloth, Read.Plain(0x140506), 1, 0, 1, true); var lined = new Dictionary<int, int>(); int In(int i) { if (lined.TryGetValue(i, out int got)) return got; var c = s.Corners[Emit(i, skin, 0)]; c.At -= c.Normal * (1.6f * Mm); c.Normal = -c.Normal; c.Slot = (byte)inside; c.Edge = 128; c.Shade = 120; c.Open = 60; c.U = c.V = 0; s.Corners.Add(c); return lined[i] = s.Corners.Count - 1; }
                for (int t = 0; t + 2 < net.Index.Count; t += 3) { int a = net.Index[t], b = net.Index[t + 1], c = net.Index[t + 2]; if (net.Knots[a].Kind != 0) continue; var q = net.Knots[a].At; if (q.y > -22 || q.y < -108 || q.z < 18 || Math.Abs(q.x) < 25 && q.y < -58 && q.y > -86) continue; if (touch[a].Gone || touch[b].Gone || touch[c].Gone) continue; s.Index.Add(In(a)); s.Index.Add(In(c)); s.Index.Add(In(b)); }
            }
            PeEyes(s, kit, p, m, eye, ball, r.Eyes); s.Kept.Add((from, s.Corners.Count));
            if (m.Rot > 0.4f) PeSkull(s, kit, p, m, false); PeMouth(s, kit, p, m, bend, net);
            // hair and beard are bent as the head is
            if (p.Hat != Hat.Great) { var hat = p.Hat; if (m.Under != Hat.None) p.Hat = m.Under; int first = s.Corners.Count, hair1 = s.Index.Count, style = p.Style; if (m.Hairdo >= 0) p.Style = m.Hairdo; if (m.Rot > 0.4f) { if (!p.Bald && (p.Hat == Hat.None || p.Hat == Hat.Band || p.Hat == Hat.Crown)) PeWisps(s, kit, p, 46); } else HairPiece(s, kit, p, which); p.Style = style; if (p.Beard && !p.Woman) { if (m.Beard >= 0 && HairBook.Book?.Beards[m.Beard].At[which] != null && !p.Mask) Strands(s, kit, p, HairBook.Book.Beards[m.Beard], which, p.Hair.Any ? p.Hair : p.Trim, 1.02f, true); else BeardPiece(s, kit, p, which); } p.Hat = hat; bend = PeShape(m, net, p, true); for (int i = first; i < s.Corners.Count; i++) { var c = s.Corners[i]; var q = PeMm(c.At); float w = ((c.B0 == Jaw ? c.W0 : 0) + (c.B1 == Jaw ? c.W1 : 0) + (c.B2 == Jaw ? c.W2 : 0) + (c.B3 == Jaw ? c.W3 : 0)) / 255f; if (q.y < -190) continue; float keep = PeSoft((q.y + 190) / 60); var to = Vector3.Lerp(q, bend(q, w), keep); c.At = P(to.x, to.y, to.z); s.Corners[i] = c; } }
            PeFinish(s, kit, p, m); return true;
        }
        private static void PeFinish(Statue s, Kit kit, Person p, PeMien m) { if (m.More == null && m.Honest) return; for (int i = 0; i < kit.Slots.Count; i++) { var q = kit.Slots[i]; if (q.Stuff != Stuff.Cloth && q.Stuff != Stuff.Leather || q.Pixels == null && Read.Light(q.Fixed) < 0.05f) continue; q.Light *= 1.42f; kit.Slots[i] = q; } /* from above, on dark grass, he must still be seen by his colours */ var g = new Forge { S = s, K = kit, F = new Flat { W = 1, H = 1, Px = new Color32[1] }, Seed = p.Seed, Bone = Head }; int first = kit.Slots.Count; if (m.More != null) m.More(g, p); else PeCommon(g, p, m); for (int i = first; i < kit.Slots.Count; i++) { var q = kit.Slots[i]; if (q.Stuff != Stuff.Fur && q.Stuff != Stuff.Feather && q.Stuff != Stuff.Flesh && q.Stuff != Stuff.Scale && q.Stuff != Stuff.Slime || q.Lie != 0) continue; q.Lie = 3; q.Tone = PeRgb(0x3A2E20); kit.Slots[i] = q; } /* a fur collar has no belly: Planner.Tones leaves these alone */ }
        internal static Vector3 PeMm(Vector3 v) => new Vector3(v.x / Mm, (v.y - EyeLine) / Mm, v.z / Mm);

        /// <summary>The same colour on a face as Stuff.Skin gives the hands, whatever its hue.</summary>
        private static Color32 PeSkinTone(Color32 c) { if (Read.Skinlike(c)) return Natural(c); float l = Read.Light(c) * 255; return new Color32((byte)((c.r + (l - c.r) * 0.28f) * 0.94f), (byte)((c.g + (l - c.g) * 0.28f) * 0.94f), (byte)((c.b + (l - c.b) * 0.28f) * 0.94f), 255); }
        internal static void PeWeigh(ref Corner c, params (int bone, float w)[] pull)
        {
            Span<int> b = stackalloc int[4]; Span<float> w = stackalloc float[4]; foreach (var (bone, much) in pull) for (int k = 0; k < 4; k++) if (much > w[k]) { for (int i = 3; i > k; i--) { w[i] = w[i - 1]; b[i] = b[i - 1]; } w[k] = much; b[k] = bone; break; } float all = Math.Max(1e-5f, w[0] + w[1] + w[2] + w[3]); c.B0 = (byte)b[0]; c.B1 = (byte)b[1]; c.B2 = (byte)b[2]; c.B3 = (byte)b[3]; c.W1 = (byte)(w[1] / all * 255); c.W2 = (byte)(w[2] / all * 255); c.W3 = (byte)(w[3] / all * 255); c.W0 = (byte)(255 - c.W1 - c.W2 - c.W3);
        }

        /// <summary>What hair is left on a dead head: thin wet locks from here and there.</summary>
        private static void PeWisps(Statue s, Kit kit, Person p, int many)
        {
            var rnd = new System.Random(p.Seed * 7 + 5); int a = kit.Of(Stuff.Hair, p.Hair, 0.9f), b = kit.Of(Stuff.Hair, p.Hair, 0.55f); for (int i = 0; i < many; i++) { double g = rnd.NextDouble() * Tau, h = 0.35 + 1.1 * Math.Sqrt(rnd.NextDouble()); if (Math.Cos(g) > 0.35 && h < 0.75) continue; if (PeNoise(new Vector3((float)Math.Sin(g), (float)h, (float)Math.Cos(g)), 0.6f, p.Seed) < -0.25f) continue; double c = Math.Cos(h); var at = new Vector3((float)(Math.Sin(g) * c) * 73, 34 + (float)Math.Sin(h) * 78, -8 + (float)(Math.Cos(g) * c) * 91); Lock(s, rnd.Next(3) == 0 ? b : a, at, new Vector3(at.x * 0.012f, -0.35f, at.z * 0.008f - 0.2f), 60 + 130 * (float)rnd.NextDouble(), 6 + 8 * (float)rnd.NextDouble(), 0.30f, 2, 0.09f, rnd.Next(99), Head, Neck, 0.8f); }
        }

        // ---- eyes

        private static void PeEyes(Statue s, Kit kit, Person p, PeMien m, Vector3 eye, float r, int bones)
        {
            int iris = -1, blank = -1, black = -1, glow = -1, hole = -1; void Bowl(int slot, Vector3 at, float q, int bone, float side) { const int A = 22, B = 11; int f = s.Corners.Count; for (int j = 0; j <= B; j++) for (int a = 0; a <= A; a++) { double t = 1.75 * j / B, u = a * Tau / A; var d = V((float)(Math.Sin(t) * Math.Cos(u)), (float)(Math.Sin(t) * Math.Sin(u)), (float)Math.Cos(t)); s.Corners.Add(new Corner { At = at + d * q, Normal = d, Slot = (byte)slot, Open = 255, Edge = 128, Shade = 255, B0 = (byte)bone, W0 = 255, U = (ushort)(side < 0 ? 65535 : 0), V = 65535 }); } for (int j = 0; j < B; j++) for (int a = 0; a < A; a++) { int q0 = f + j * (A + 1) + a; s.Index.Add(q0); s.Index.Add(q0 + A + 1); s.Index.Add(q0 + A + 2); s.Index.Add(q0); s.Index.Add(q0 + A + 2); s.Index.Add(q0 + 1); } }
            for (int e = 0; e < 2; e++)
            {
                float x = e == 0 ? 1 : -1; var kind = e == 0 ? m.Right : m.Left; Vector3 at = P(x * eye.x, eye.y, eye.z); float q = (r - 0.25f) * Mm; int bone = bones + e; switch (kind)
                {
                    case PeEye.Sewn: case PeEye.Patch: break;
                    case PeEye.Blank: if (blank < 0) blank = kit.Of(Stuff.Eye, Read.Plain(0xA9A894), 1, 0, 1, true); Bowl(blank, at, q, bone, x); break;
                    case PeEye.Black: if (black < 0) black = kit.Of(Stuff.Eye, Read.Plain(0x050406), 1, 0, 1, true); Bowl(black, at, q, bone, x); break;
                    case PeEye.Socket: if (hole < 0) hole = kit.Of(Stuff.Flesh, Read.Plain(0x24090A), 1, 0, 1, true); Bowl(hole, at - V(0, 0, 9 * Mm), q * 0.92f, Head, x); break;
                    case PeEye.Ember:
                    {
                        // a dead black ball with something burning in its middle
                        if (black < 0) black = kit.Of(Stuff.Eye, Read.Plain(0x0B0708), 1, 0, 1, true); if (glow < 0) glow = kit.Of(Stuff.Glow, Read.Plain(m.Iris.r << 16 | m.Iris.g << 8 | m.Iris.b), 1, m.Lit * 0.42f, 1, true); Bowl(black, at, q, bone, x); Vector3 On(double a, double d, float o) { double sx = Math.Sin(d) * Math.Cos(a), sy = Math.Sin(d) * Math.Sin(a); return at + V((float)sx, (float)sy, (float)Math.Sqrt(Math.Max(0, 1 - sx * sx - sy * sy))) * (q + o); }
                        s.Sheet(glow, 20, 3, (u, v) => On(u * Tau, 0.06 + 0.34 * v, 0.0002f), (u, v) => (bone, bone, 0)); if (m.Slit) s.Sheet(black, 2, 8, (u, v) => { double sy = (v - 0.5) * 0.72, sx = (u - 0.5) * 0.17 * Math.Cos((v - 0.5) * 3); return at + V((float)sx, (float)sy, (float)Math.Sqrt(1 - sx * sx - sy * sy)) * (q + 0.0005f); }, (u, v) => (bone, bone, 0)); else s.Sheet(black, 14, 1, (u, v) => On(u * Tau, 0.13 * v, 0.0005f), (u, v) => (bone, bone, 0)); break;
                    }
                    default: if (iris < 0) iris = kit.Of(Stuff.Ball, m.Coloured ? Read.Plain(m.Iris.r << 16 | m.Iris.g << 8 | m.Iris.b) : Read.Plain(irises[(p.Seed >> 2 & 0xFFFF) % irises.Length]), 1, 0, 1, true); Bowl(iris, at, q, bone, x); break;
                }
            }
        }

        // ---- mouths

        /// <summary>The dark behind the lips, a tongue, and two rows of teeth that somebody never cleaned. Seen only where the lips are open.</summary>
        private static void PeMouth(Statue s, Kit kit, Person p, PeMien m, PeBend bend, PeNet net)
        {
            bool open = m.Snarl > 0 || m.Gape > 0 || m.Teeth || m.Rot > 0.4f || m.Fang > 0; if (!open && m.Tusk <= 0) return; float gape = m.Gape, broad = m.Kin == PeKin.Orc ? 1.18f : m.Kin == PeKin.Ogre ? 1.26f : m.Kin == PeKin.Goblin ? 0.82f : 1; int bone = kit.Of(Stuff.Bone, Read.Plain(m.Bone.r << 16 | m.Bone.g << 8 | m.Bone.b), 0.92f, 0, 1, true);
            Vector3 Lower(Vector3 q) => PeJaw(q, gape); float fore = bend(net.On(0, -64), 0).z - 11.5f, low = bend(new Vector3(0, -84, 90), 1).y - PeJaw(new Vector3(0, -84, 90), gape).y; // how far the bent lips stand forward and hang lower
            Vector3 Arch(float a, float y, bool under) { float x = 24.5f * broad * (float)Math.Sin(a), z = fore - 27 * (1 - (float)Math.Cos(a)) - (under ? 2.6f : 0); return new Vector3(x * (under ? 0.94f : 1), y, z); }
            if (open)
            {
                int dark = kit.Of(Stuff.Cloth, Read.Plain(0x140506), 1, 0, 1, true), gum = kit.Of(Stuff.Flesh, Read.Plain(m.Kin == PeKin.Zombie || m.Kin == PeKin.Ghoul || m.Kin == PeKin.Mummy ? 0x3A2420 : 0x6E2A28), 1, 0, 1, true); var bag = s.Add(dark, 0.0042f); bag.Shy = true; bag.Shown = true; var c = new Vector3(0, -72, fore - 32); bag.Lumps.Add(Ball(P(c.x, c.y + 4, c.z), R3(27 * broad, 15, 22), Head)); var d = Lower(new Vector3(0, -80, fore - 34)); bag.Lumps.Add(Ball(P(d.x, d.y, d.z), R3(25 * broad, 13, 21), Jaw, 0.01f)); if (gape > 0.12f) { s.Loft(gum, Curve(8, t => { var q = Lower(new Vector3(3 * (float)Math.Sin(t * 4), -82 + 5 * (float)Math.Sin(t * 2.6f), fore - 42 + 34 * t)); return P(q.x, q.y, q.z); }), t => new Vector2(11, 4.5f) * Mm * (1.05f - 0.75f * t * t * t), Statue.Circle8, Vector3.right, One(Jaw), false); }
                foreach (bool under in new[] { false, true }) { bool u = under; float y = u ? -84.5f + low : -61; s.Loft(gum, Curve(16, t => { var q = Arch((2 * t - 1) * 1.32f, y, u); q.z -= 1.2f; if (u) q = Lower(q); return P(q.x, q.y, q.z); }), t => new Vector2(4.2f, 3.4f) * Mm, Statue.Circle6, Vector3.up, One(u ? Jaw : Head), false); }
                // each tooth on its own: worn, crooked, some gone
                float[] wide = m.Needles ? new[] { 0.13f, 0.13f, 0.13f, 0.13f, 0.14f, 0.15f, 0.15f, 0.16f } : new[] { 0.17f, 0.14f, 0.16f, 0.15f, 0.16f, 0.21f, 0.22f }; for (int half = 0; half < 4; half++)
                {
                    bool under = half > 1; float side = (half & 1) == 0 ? 1 : -1, a = under ? 0 : 0.004f; for (int i = 0; i < wide.Length && a < 1.26f; i++)
                    {
                        float w = wide[i] * (under && i == 0 && !m.Needles ? 0.72f : 1), mid = a + w / 2; a += w; if ((m.Gaps >> (half * 7 + i) & 1) != 0) continue; bool canine = i == 2; float len = m.Needles ? net.Rnd(8, 12) : canine ? 11 + (under ? 0 : m.Fang) : net.Rnd(8.2f, 10), lean = net.Rnd(-0.10f, 0.10f), chip = net.Rnd(0, 1) < 0.12f ? 0.6f : 1; if (under) len = Math.Min(len, m.Needles ? 11 : 9.2f); float root = under ? -84 + low : -61.5f, way = under ? 1 : -1, x = side; var o = Arch(x * mid, root, under); var tip = Arch(x * (mid + lean * 0.3f), root + way * len * chip, under); bool fang = canine && !under && m.Fang > 0; if (fang) tip.z += 1; float half0 = 24.5f * broad * w * 0.5f * (float)Math.Max(0.55, Math.Cos(mid) + 0.25); if (under) { o = Lower(o); tip = Lower(tip); }
                        s.Loft(bone, new[] { P(o.x, o.y, o.z), P(Mathf.Lerp(o.x, tip.x, 0.45f), Mathf.Lerp(o.y, tip.y, 0.45f), Mathf.Lerp(o.z, tip.z, 0.45f) + 0.9f), P(Mathf.Lerp(o.x, tip.x, 0.86f), Mathf.Lerp(o.y, tip.y, 0.86f), Mathf.Lerp(o.z, tip.z, 0.86f) + 0.4f), P(tip.x, tip.y, tip.z) }, t => new Vector2(half0 * (m.Needles || fang ? 1.02f - 0.93f * t * t : canine ? 1.02f - 0.62f * t * t : t > 0.9f ? 0.78f : 0.94f + 0.10f * t), (m.Needles ? 2 : 2.8f) * (1.05f - (m.Needles || fang ? 0.85f : 0.5f) * t)) * Mm, Statue.Circle6, new Vector3((float)Math.Cos(x * mid), 0, -(float)Math.Sin(x * mid) * 1.1f), One(under ? Jaw : Head), false, 150, 0, (byte)(200 + 55 * net.Rnd(0, 1)));
                    }
                }
            }
            if (m.Tusk > 0) foreach (float x in new[] { -1f, 1 }) { float len = m.Tusk * net.Rnd(0.85f, 1.1f); var root = bend(new Vector3(x * 21, -80, 84), 1); if (x < 0 && (net.Seed & 6) == 2) len *= 0.45f; /* broken off */ s.Loft(bone, Curve(9, t => P(root.x + x * (6 * t + 5 * t * t) * len / 30, root.y + len * t, root.z + (7 * (float)Math.Sin(t * 2.4f)) - 4)), t => Vector2.one * 5.4f * Mm * (len < 18 ? 1 - 0.35f * t : 1.03f - 0.92f * t * t) * (0.7f + 0.3f * len / 30), Statue.Circle8, Vector3.right, One(Jaw), false, 150); }
        }
    }
}
