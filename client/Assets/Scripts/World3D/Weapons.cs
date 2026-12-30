using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// The items as real things, made of their pictures by WeaponsForge.cs. The grip is at (0, 0, 0), blade, shaft or limbs along +y, the cutting edge and a bow's back
    /// toward +z, one unit is a tile. What has a face (tome, scroll, seal, helm, skull, lute) stands round 0 and looks toward -z; a shield's outside looks toward +z;
    /// a throwing star and a trap lie flat, y up. The first call for an item starts making it on another thread: until it is there, and for the odd joke whose picture says
    /// it better (a mango, a chicken leg), the answer is false and the caller shows the picture.
    /// </summary>
    public static class Weapons
    {
        private sealed class Entry { public Mesh Mesh; public Slot[] Slots; public Color32[] Colors; public Vector3 Nock; public float Length; public int Used, Painted = -1, Row; }
        private static readonly Dictionary<(int, bool), Entry> entries = new Dictionary<(int, bool), Entry>(); private static readonly ConcurrentQueue<(Entry, Statue, Color32[], float)> ready = new ConcurrentQueue<(Entry, Statue, Color32[], float)>(); private static int uploaded = -1, begunAt = -1, begun; private static readonly List<(int, bool)> old = new List<(int, bool)>();

        /// <summary>fine: for our own hand close to the eye, else for somebody's across the field.</summary>
        public static bool Ready(ObjectDef item, Cell cell, bool fine, out float length) { var e = Of(item, cell, fine); length = e?.Length ?? 0; return e?.Mesh != null; }

        /// <summary>Draws it; false: show its picture instead. drawn: how far a bow's string is pulled back, 0 to 1 (0.24 tiles at 1). scale: for whoever is larger than a man.</summary>
        public static bool Draw(ObjectDef item, Cell cell, in Matrix4x4 at, in Scene3D.Skin skin, float drawn = 0, bool fine = true, float scale = 1, Color32[] dyed = null)
        {
            var e = Of(item, cell, fine); if (e?.Mesh == null) return false; int bones = FigureInk.Room(9); if (e.Painted != FigureInk.Epoch) { e.Painted = FigureInk.Epoch; e.Row = FigureInk.Room(e.Slots.Length * FigureInk.PerColor); FigureInk.Colors(FigureInk.Rows, e.Row, e.Slots, e.Colors); } var r = FigureInk.Rows;
            for (int i = 0; i < 2; i++) { r[bones + i * 3] = new Vector4(1, 0, 0, 0); r[bones + i * 3 + 1] = new Vector4(0, 1, 0, 0); r[bones + i * 3 + 2] = new Vector4(0, 0, 1, i == 0 ? 0 : -0.24f * drawn); }
            { float on = drawn > 0.04f ? Mathf.Clamp01(drawn * 6) : 0; var n = e.Nock; r[bones + 6] = new Vector4(on, 0, 0, n.x * (1 - on)); r[bones + 7] = new Vector4(0, on, 0, n.y * (1 - on)); r[bones + 8] = new Vector4(0, 0, on, n.z * (1 - on) - 0.24f * drawn); }
            FigureInk.Draw(e.Mesh, at, bones, e.Row, scale, (item.Type * 37 & 255) / 255f, skin.Tint, skin.Flash); return true;
        }
        /// <summary>For our own hands: the finished model and its colours, or false while it is made and for what only its picture will do. nock: where a bow's string is when nobody pulls it.</summary>
        public static bool Held(ObjectDef item, Cell cell, out Mesh mesh, out Slot[] slots, out Color32[] colors, out Vector3 nock, out float length) { var e = Of(item, cell, true); mesh = e?.Mesh; slots = e?.Slots; colors = e?.Colors; nock = e?.Nock ?? Vector3.zero; length = e?.Length ?? 0; return mesh != null; }
        /// <summary>Where a bow's string is held when it is pulled so far, in the bow's space.</summary>
        public static Vector3 Nock(ObjectDef item, Cell cell, bool fine, float drawn) { var e = Of(item, cell, fine); return (e?.Nock ?? Vector3.zero) + new Vector3(0, 0, -0.24f * drawn); }

        private static Entry Of(ObjectDef item, Cell cell, bool fine)
        {
            if (item == null || !cell.Valid) return null; if (uploaded != Time.frameCount && ready.TryDequeue(out var q)) { uploaded = Time.frameCount; /* one a frame: a crowd's weapons must not stop the game */ var s = q.Item2; q.Item1.Slots = s.Slots; q.Item1.Colors = q.Item3; q.Item1.Nock = s.Rig.Joint[1]; q.Item1.Length = q.Item4; q.Item1.Mesh = FigureInk.ToMesh(s.Corners.ToArray(), s.Index.ToArray(), new Bounds(new Vector3(0, 0.1f, 0), Vector3.one * 1.6f)); }
            var key = (item.Type, fine); if (entries.TryGetValue(key, out var e)) { e.Used = Time.frameCount; return e; } if (begunAt != Time.frameCount) { begunAt = Time.frameCount; begun = 0; } if (!fine && ++begun > 3) return null; /* the others next frame */ if (entries.Count > 260) Forget();
            entries[key] = e = new Entry { Used = Time.frameCount }; Start(item, cell, fine, e); return e;
        }
        // apart, since a lambda's captures are allocated where the method begins, found or not
        private static void Start(ObjectDef item, Cell cell, bool fine, Entry to)
        {
            var flat = FigureInk.FlatOf(cell); string name = item.Id; int slot = item.SlotType, seed = item.Type * 7919 & 0xFFFF;
            Task.Run(() => { try { var s = Sculptor.Item(name, slot, flat, seed, fine, out float length); if (s == null) return; var c = new Color32[s.Slots.Length]; for (int i = 0; i < c.Length; i++) { c[i] = Planner.Of(s.Slots[i], flat.Px); if (fine) c[i] = Sober(s.Slots[i].Stuff, c[i], slot == 1 || slot == 2 || slot == 24 || slot == 27); } ready.Enqueue((to, s, c, length)); } catch (Exception x) { Debug.LogException(x); } });
        }
        /// <summary>Close to the eye no metal, hide or cloth is as loud as a sprite's pixel: only stones and what glows keep that.</summary>
        private static Color32 Sober(Stuff stuff, Color32 c, bool blade)
        {
            if (blade && stuff == Stuff.Steel) { Color.RGBToHSV(c, out float h0, out float s0, out float v0); return Color.HSVToRGB(s0 < 0.08f ? 0.6f : h0, s0 > 0.32f ? Mathf.Min(0.12f + (s0 - 0.32f) * 0.62f, 0.46f) : Mathf.Min(s0 * 0.16f, 0.12f), Mathf.Clamp(0.55f + v0 * 0.30f, 0.60f, 0.84f)); } // steel first: the item's colour stays in fuller and stones
            if (stuff == Stuff.Crystal || stuff == Stuff.Glow || stuff == Stuff.Flame || stuff == Stuff.Slime) return c; Color.RGBToHSV(c, out float h, out float s, out float v); float most = stuff == Stuff.Steel ? 0.46f : stuff == Stuff.Gold ? 0.62f : stuff == Stuff.Scale || stuff == Stuff.Feather || stuff == Stuff.Hair ? 0.70f : 0.58f; if (s > most * 0.7f) s = most * 0.7f + (s - most * 0.7f) * 0.42f; if (stuff == Stuff.Steel) v = Mathf.Max(v, 0.62f); /* black steel would mirror nothing */ return Color.HSVToRGB(h, stuff == Stuff.Steel ? Mathf.Min(s, 0.40f) : s, Mathf.Min(v, stuff == Stuff.Steel ? 0.88f : 0.80f));
        }
        private static void Forget() { old.Clear(); foreach (var p in entries) if (Time.frameCount - p.Value.Used > 3000) old.Add(p.Key); foreach (var k in old) { FigureInk.Forget(entries[k].Mesh); entries.Remove(k); } }
    }
}
