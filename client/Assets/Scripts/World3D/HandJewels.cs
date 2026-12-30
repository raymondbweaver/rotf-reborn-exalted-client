using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Rings, bracers and the like as we wear them ourselves in first person. Each is made once, on another thread, for what the hand has on (skin, glove, gauntlet), and kept; until it is there,
    /// and for what is worn where we cannot see it, the answer is false and nothing is drawn. So a changed ring is gone at once and the new one there a moment later.
    /// </summary>
    public static class HandJewels
    {
        private sealed class Entry { public Mesh Mesh; public Slot[] Slots; public Color32[] Colors; public Sculptor.OwnPlace Place; public int Used; }
        private static readonly Dictionary<(int, int), Entry> entries = new Dictionary<(int, int), Entry>(); private static readonly ConcurrentQueue<(Entry, Statue, Color32[], Sculptor.OwnPlace)> ready = new ConcurrentQueue<(Entry, Statue, Color32[], Sculptor.OwnPlace)>(); private static readonly List<(int, int)> old = new List<(int, int)>(); private const int Most = 32; // colours the shader has room for

        /// <summary>over: 0 skin, 1 a glove, 2 a gauntlet (HandForge.Wear).</summary>
        public static bool Of(ObjectDef item, Cell cell, int over, out Mesh mesh, out Slot[] slots, out Color32[] colors, out Sculptor.OwnPlace place)
        {
            while (ready.TryDequeue(out var q)) { var s = q.Item2; q.Item1.Slots = s.Slots; q.Item1.Colors = q.Item3; q.Item1.Place = q.Item4; q.Item1.Mesh = FigureInk.ToMesh(s.Corners.ToArray(), s.Index.ToArray(), new Bounds(Vector3.zero, Vector3.one * 60)); }
            mesh = null; slots = null; colors = null; place = Sculptor.OwnPlace.None; if (item == null || !cell.Valid) return false; var key = (item.Type, over); if (!entries.TryGetValue(key, out var e)) { if (entries.Count > 40) Forget(); entries[key] = e = new Entry(); Start(item, cell, over, e); }
            e.Used = Time.frameCount; mesh = e.Mesh; slots = e.Slots; colors = e.Colors; place = e.Place; return mesh != null;
        }
        private static void Start(ObjectDef item, Cell cell, int over, Entry to)
        {
            var flat = FigureInk.FlatOf(cell); string name = item.Id; int seed = item.Type * 7919 & 0xFFFF; Task.Run(() =>
            {
                try { var s = Sculptor.OwnJewel(name, flat, seed, over, out var place); if (s == null || s.Index.Count == 0) return; var c = new Color32[s.Slots.Length]; for (int i = 0; i < c.Length; i++) { c[i] = Sober(s.Slots[i].Stuff, Planner.Of(s.Slots[i], flat.Px)); if (s.Slots[i].Stuff == Stuff.Crystal) { Color.RGBToHSV(c[i], out float h, out float t, out float v); c[i] = Color.HSVToRGB(h, t, Mathf.Max(v, 0.94f)); s.Slots[i].Glow = Mathf.Max(s.Slots[i].Glow, 0.80f); } } /* Held3D lets a stone shine only by its glow: a dim one would be a black one */ Fewer(s, ref c); ready.Enqueue((to, s, c, place)); } catch (Exception x) { Debug.LogException(x); }
            });
        }
        /// <summary>Close to the eye cloth, hide and metal are quieter than a sprite's pixels, as Weapons has it; stones and enamel keep their colour.</summary>
        private static Color32 Sober(Stuff stuff, Color32 c)
        {
            if (stuff == Stuff.Crystal || stuff == Stuff.Glow || stuff == Stuff.Flame || stuff == Stuff.Slime || stuff == Stuff.Eye || stuff == Stuff.Chitin) return c; Color.RGBToHSV(c, out float h, out float s, out float v); float most = stuff == Stuff.Steel ? 0.46f : stuff == Stuff.Gold ? 0.66f : stuff == Stuff.Leaf || stuff == Stuff.Feather ? 0.74f : 0.62f; if (s > most * 0.7f) s = most * 0.7f + (s - most * 0.7f) * 0.45f; if (stuff == Stuff.Steel) v = Mathf.Clamp(v, 0.45f, 0.88f); return Color.HSVToRGB(h, s, Mathf.Min(v, 0.90f));
        }
        /// <summary>No more colours than there is room for: those beyond become the nearest of the others.</summary>
        private static void Fewer(Statue s, ref Color32[] c)
        {
            if (c.Length <= Most) return; var to = new byte[c.Length]; for (int i = 0; i < c.Length; i++) { to[i] = (byte)i; if (i < Most) continue; int best = int.MaxValue; for (int j = 0; j < Most; j++) { int d = Math.Abs(c[i].r - c[j].r) + Math.Abs(c[i].g - c[j].g) + Math.Abs(c[i].b - c[j].b) + (s.Slots[i].Stuff == s.Slots[j].Stuff ? 0 : 120); if (d < best) { best = d; to[i] = (byte)j; } } }
            for (int i = 0; i < s.Corners.Count; i++) { var q = s.Corners[i]; q.Slot = to[q.Slot]; s.Corners[i] = q; } Array.Resize(ref c, Most); var few = new Slot[Most]; Array.Copy(s.Slots, few, Most); s.Slots = few;
        }
        private static void Forget() { old.Clear(); foreach (var p in entries) if (Time.frameCount - p.Value.Used > 1200) old.Add(p.Key); foreach (var k in old) { if (entries[k].Mesh != null) UnityEngine.Object.Destroy(entries[k].Mesh); entries.Remove(k); } }
    }
}
