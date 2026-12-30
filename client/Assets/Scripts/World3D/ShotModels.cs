using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Shots as solid bodies in the 3D world, as their designs say (ShotDesign), with what they shed, what circles them and what flies from where they hit. Each body is modelled once, on another thread; until then the energy shape alone is seen.
    /// Where a shot is and what it hits stay the game's own.
    /// </summary>
    public static class ShotModels
    {
        private sealed class Entry { public Mesh Mesh; public Slot[] Slots; public Color32[] Colors; public Flight How; public int Used, Painted = -1, Row; }
        private struct Placed { public Entry Of; public Vector3 X, Y, Z, At; /* the model's axes in the world, as long as it is large, and its place */ public float Seed, Shown; public Vector4 Under; /* where on the ground it is, how large: its shadow */ }
        private struct Piece { public Entry Of; public Vector3 At, Way, Axis; public float Pull, Size, Turn, Seed, Drag; public int Born, Life; }
        private static readonly Dictionary<ShotDesign, Entry> bodies = new Dictionary<ShotDesign, Entry>(); private static readonly Dictionary<long, Entry> bits = new Dictionary<long, Entry>(); private static readonly ConcurrentQueue<(Entry to, Statue s, Color32[] c, Flight how)> ready = new ConcurrentQueue<(Entry, Statue, Color32[], Flight)>(); private static readonly List<ShotDesign> old = new List<ShotDesign>();
        private static readonly Placed[] placed = new Placed[900]; private static int many; private static readonly Piece[] pieces = new Piece[1100]; private static int count, uploaded = -1; private static readonly System.Random random = new System.Random(); private static float In(float a, float b) => a + (float)random.NextDouble() * (b - a);
        internal static int Triangles; internal static string Stats => $"{bodies.Count} shot bodies, {bits.Count} kinds of bits, {count} pieces";

        /// <summary>Puts a shot's body where it is now. False: it has none yet. at: in the 3D world; way: where it flies, level; long_: how long it is, in tiles; age in ms.</summary>
        internal static bool Fly(ShotDesign d, Vector3 at, Vector3 way, float long_, int age, float seed, float shown)
        {
            var e = Body(d); if (e.Mesh == null) return false; float t = age / 1000f, q = seed * 360, big = long_ * d.Size; var under = new Vector4(at.x, -at.z, Mathf.Clamp(big * 0.42f, 0.12f, 0.8f), 0.46f); var ahead = Quaternion.identity; bool turned = false;
            // the two commonest by hand, hundreds of times a frame; a, b: right and up as seen along its way, which is level
            if (e.How == Flight.Straight) { float a = (q + t * 360 * (d.Spin == 0 ? 0.7f : Mathf.Max(0, d.Spin))) * Mathf.Deg2Rad, c = Mathf.Cos(a) * big, s = Mathf.Sin(a) * big; Put(e, new Vector3(way.z * c, s, -way.x * c), new Vector3(way.x * big, 0, way.z * big), new Vector3(way.z * s, -c, -way.x * s), at, seed, shown, under); }
            else if (e.How == Flight.Disc && d.Spin >= 0)
            {
                float a = (q + t * 360 * (d.Spin == 0 ? 2.2f : d.Spin)) * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), tilt = 9 * Mathf.Sin(q) * Mathf.Deg2Rad, tc = Mathf.Cos(tilt), ts = Mathf.Sin(tilt); // it leans a little about its way
                Put(e, Lean(new Vector3(c, 0, -s), way, tc, ts) * big, Lean(new Vector3(s, 0, c), way, tc, ts) * big, Lean(Vector3.down, way, tc, ts) * big, at, seed, shown, under);
            }
            else { ahead = Quaternion.LookRotation(way, Vector3.up); turned = true; Quaternion turn; switch (e.How) // models: straight things fly toward +y; discs lie in x and y; what stands is upright and looks toward -z
            {
                case Flight.Disc: if (d.Spin < 0) turn = ahead * Quaternion.AngleAxis(10 * Mathf.Sin(q + t * 4), Vector3.forward) * Quaternion.Euler(90, 0, 0); /* a blade or wave keeps its edge forward */ else turn = Quaternion.AngleAxis(9 * Mathf.Sin(q), way) * Quaternion.AngleAxis(q + t * 360 * (d.Spin == 0 ? 2.2f : d.Spin), Vector3.up) * Quaternion.Euler(90, 0, 0); break;
                case Flight.Tumble: turn = ahead * Quaternion.AngleAxis(q + t * 360 * (d.Spin == 0 ? 1.1f : d.Spin), new Vector3(1, 0.35f * Mathf.Sin(q), 0.25f).normalized) * Quaternion.AngleAxis(q * 2, Vector3.up); break;
                case Flight.Stand: turn = Quaternion.AngleAxis(9 * Mathf.Sin(t * 5 + q), way) * ahead * Quaternion.AngleAxis(180 + t * 360 * Mathf.Max(0, d.Spin), Vector3.up); break;
                default: turn = ahead * Quaternion.AngleAxis(q + t * 360 * (d.Spin == 0 ? 0.7f : Mathf.Max(0, d.Spin)), Vector3.forward) * Quaternion.Euler(90, 0, 0); break;
            }
            Put(e, Matrix4x4.TRS(at, turn, Vector3.one * big), seed, shown, under); }
            if (d.Round.Count > 0 && !turned) ahead = Quaternion.LookRotation(way, Vector3.up); foreach (var s in d.Round) { var b = Of(s.What, s.Rgb, 0); if (b?.Mesh == null) continue; for (int i = 0; i < s.Many; i++) { float a = (t * s.Speed + seed + i / (float)s.Many) * Mathf.PI * 2; var o = s.Flat ? new Vector3(Mathf.Cos(a), 0.12f * Mathf.Sin(a * 2), Mathf.Sin(a)) : ahead * new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); bool ring = s.What == Bit.Ring; Put(b, Matrix4x4.TRS(at + (ring ? Vector3.zero : o * (long_ * s.Away)), ring ? (s.Flat ? Quaternion.Euler(12 * Mathf.Sin(a), 0, 14) : ahead * Quaternion.Euler(90 + 24 * Mathf.Sin(a), 0, 24 * Mathf.Cos(a))) : Quaternion.LookRotation(o + way * 0.01f) * Quaternion.AngleAxis(a * 57, Vector3.up), Vector3.one * (ring ? long_ * s.Size * 2 : Mathf.Max(0.05f, s.Size))), seed + i * 0.31f, shown); } }
            return true;
        }
        private static Vector3 Lean(Vector3 v, Vector3 axis, float c, float s) => v * c + Vector3.Cross(axis, v) * s + axis * (Vector3.Dot(axis, v) * (1 - c));
        private static void Put(Entry e, in Matrix4x4 at, float seed, float shown, Vector4 under = default) => Put(e, new Vector3(at.m00, at.m10, at.m20), new Vector3(at.m01, at.m11, at.m21), new Vector3(at.m02, at.m12, at.m22), new Vector3(at.m03, at.m13, at.m23), seed, shown, under);
        private static void Put(Entry e, Vector3 x, Vector3 y, Vector3 z, Vector3 at, float seed, float shown, Vector4 under) { if (many == placed.Length) return; ref var p = ref placed[many++]; p.Of = e; p.X = x; p.Y = y; p.Z = z; p.At = at; p.Seed = seed % 1; p.Shown = shown; p.Under = under; }

        /// <summary>Throws off solid bits. False: this kind is of light and vapour, which MagicView draws. spread: how far from the place they begin.</summary>
        internal static bool Throw(in Shed s, Vector3 at, Vector3 way, int many, float spread, int now)
        {
            if (s.What < Bit.Petal) return false; for (int i = 0; i < many && count < pieces.Length; i++)
            {
                var b = Of(s.What, s.Rgb, random.Next(4)); if (b?.Mesh == null) return true; float a = In(0, 6.2832f), f = s.Force * In(0.35f, 1.1f); var to = new Vector3(Mathf.Cos(a) * f, s.Rise * In(0.6f, 1.2f), Mathf.Sin(a) * f) + way * (s.Force * 0.25f);
                pieces[count++] = new Piece { Of = b, At = at + new Vector3(In(-spread, spread), In(-spread, spread) * 0.6f, In(-spread, spread)), Way = to, Axis = new Vector3(In(-1, 1), In(-1, 1), In(-1, 1)).normalized, Pull = s.Pull, Size = s.Size * In(0.75f, 1.25f), Turn = In(-540, 540), Seed = In(0, 1), Drag = s.Pull < 3 ? 1.6f : 0.6f, Born = now, Life = (int)(s.Life * 1000 * In(0.75f, 1.2f)) };
            }
            return true;
        }

        // ---- things thrown by abilities, and notes in the air
        private struct Thrown { public ObjectDef Item; public Cell Cell; public Matrix4x4 At; } private static readonly List<Thrown> thrown = new List<Thrown>();
        /// <summary>A flask, trap or skull on its way through the air. False: it has no model (yet), show its picture. turned: how far it has rolled, in radians.</summary>
        internal static bool Hurl(ObjectDef item, Cell cell, double x, double y, double z, float turned)
        {
            if (item == null || !item.IsItem || !cell.Valid || !Weapons.Ready(item, cell, false, out float length) || length <= 0) return false; float big = 0.42f / Mathf.Max(0.12f, length); thrown.Add(new Thrown { Item = item, Cell = cell, At = Matrix4x4.TRS(Scene3D.At(x, y, z), Quaternion.AngleAxis(turned * Mathf.Rad2Deg, new Vector3(0.85f, 0.25f, 0.45f).normalized), Vector3.one * Mathf.Min(3, big)) }); return true;
        }
        /// <summary>A bit that hangs or flies where an effect puts it.</summary>
        internal static bool Hang(Bit what, int rgb, double x, double y, double z, float size, float turned) { var e = Of(what, rgb, 0); if (e?.Mesh == null) return false; Put(e, Matrix4x4.TRS(Scene3D.At(x, y, z), Quaternion.Euler(0, turned * Mathf.Rad2Deg, 12 * Mathf.Sin(turned * 3)), Vector3.one * size), turned % 1, 1); return true; }

        /// <summary>In the world's own frame, once: everything that was put somewhere since the last, and the bits in the air.</summary>
        internal static void Draw(int now, Scene3D scene)
        {
            if (uploaded != Time.frameCount) { uploaded = Time.frameCount; for (int i = 0; i < 3 && ready.TryDequeue(out var q); i++) { q.to.Slots = q.s.Slots; q.to.Colors = q.c; q.to.How = q.how; q.to.Mesh = FigureInk.ToMesh(q.s.Corners.ToArray(), q.s.Index.ToArray(), new Bounds(Vector3.zero, Vector3.one * 1.8f)); } }
            if (Slow.Off("bodies")) { thrown.Clear(); many = 0; return; } foreach (var h in thrown) Weapons.Draw(h.Item, h.Cell, h.At, Scene3D.Figure, 0, false); thrown.Clear(); if (many == 0 && count == 0) return; int bones = FigureInk.Room(9); var r = FigureInk.Rows; for (int i = 0; i < 3; i++) { r[bones + i * 3] = new Vector4(1, 0, 0, 0); r[bones + i * 3 + 1] = new Vector4(0, 1, 0, 0); r[bones + i * 3 + 2] = new Vector4(0, 0, 1, 0); }
            int shadows = 0, before = FigureInk.Triangles; for (int i = 0; i < many; i++) { ref var f = ref placed[i]; Ink(f.Of, f.X, f.Y, f.Z, f.At, bones, f.Seed, f.Shown); if (f.Under.w > 0 && shadows < 220) { shadows++; scene.Under(f.Under.x, f.Under.y, f.Under.z, f.Under.w); } } many = 0; // seen from above, the shadow says where a shot really is
            for (int i = 0; i < count; i++)
            {
                ref Piece p = ref pieces[i]; int age = now - p.Born; if (age >= p.Life || age < 0) { pieces[i--] = pieces[--count]; continue; } float t = age / 1000f, left = 1 - age / (float)p.Life, slow = (1 - Mathf.Exp(-p.Drag * t)) / p.Drag; var at = p.At + p.Way * slow - new Vector3(0, p.Pull * t * t / 2, 0); if (at.y < 0.03f) at.y = 0.03f;
                float a = (p.Seed * 360 + p.Turn * slow) * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), k = 1 - c, big = p.Size * Mathf.Min(1, left * 3.2f) * Mathf.Min(1, 0.4f + t * 8); var u = p.Axis;
                Ink(p.Of, new Vector3(c + u.x * u.x * k, u.y * u.x * k + u.z * s, u.z * u.x * k - u.y * s) * big, new Vector3(u.x * u.y * k - u.z * s, c + u.y * u.y * k, u.z * u.y * k + u.x * s) * big, new Vector3(u.x * u.z * k + u.y * s, u.y * u.z * k - u.x * s, c + u.z * u.z * k) * big, at, bones, p.Seed, 1);
            }
            Triangles = FigureInk.Triangles - before;
        }
        private static void Ink(Entry e, Vector3 x, Vector3 y, Vector3 z, Vector3 at, int bones, float seed, float shown) { if (e.Painted != FigureInk.Epoch) { e.Painted = FigureInk.Epoch; e.Row = FigureInk.Room(e.Slots.Length * FigureInk.PerColor); FigureInk.Colors(FigureInk.Rows, e.Row, e.Slots, e.Colors); } FigureInk.Draw(e.Mesh, x, y, z, at, bones, e.Row, seed, shown, !Slow.Off("shotshadow")); }

        private static Entry Body(ShotDesign d) { if (bodies.TryGetValue(d, out var e)) { e.Used = Time.frameCount; return e; } if (bodies.Count > 320) Forget(); bodies[d] = e = new Entry { Used = Time.frameCount }; Start(d, e); return e; }
        private static void Start(ShotDesign d, Entry to) => Task.Run(() => { try { var s = Sculptor.ShotBody(d, out var how); Ready(to, s, d.Picture.Px, how); } catch (Exception x) { Debug.LogException(x); } });
        private static Entry Of(Bit b, int rgb, int which) { if (b < Bit.Petal) return null; long key = (long)b << 32 | (long)which << 28 | (uint)(rgb & 0xF8F8F8) >> 3; if (bits.TryGetValue(key, out var e)) return e; if (bits.Count > 500) return null; bits[key] = e = new Entry(); Begin(b, rgb, which, e); return e; }
        private static void Begin(Bit b, int rgb, int which, Entry to) => Task.Run(() => { try { Ready(to, Sculptor.BitBody(b, rgb, which), new Color32[1], Flight.Tumble); } catch (Exception x) { Debug.LogException(x); } });
        private static void Ready(Entry to, Statue s, Color32[] px, Flight how) { if (s == null || s.Index.Count == 0) return; var c = new Color32[s.Slots.Length]; for (int i = 0; i < c.Length; i++) c[i] = Planner.Of(s.Slots[i], px); ready.Enqueue((to, s, c, how)); }
        private static void Forget() { old.Clear(); foreach (var p in bodies) if (Time.frameCount - p.Value.Used > 3000) old.Add(p.Key); foreach (var k in old) { if (bodies[k].Mesh != null) FigureInk.Forget(bodies[k].Mesh); bodies.Remove(k); } }
        internal static void Clear() { thrown.Clear(); many = 0; count = 0; }
    }
}
