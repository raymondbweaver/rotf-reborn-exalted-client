using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;
using RotfReborn.Data;
using RotfReborn.World3D;
using Unity.Collections;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// The painted icons (Scripts/Icons) of items, and of small pictures that have no model: worked out on two quiet threads, the last asked for first, kept on this PC, and laid
    /// into one texture a few a frame. Until one is there the caller draws what it drew before.
    /// </summary>
    internal static class IconStore
    {
        private const int Version = 6; // one more whenever an icon would look different
        private const int Px = 128, Room = 136, Side = 2048, Across = Side / Room, Slots = Across * Across, PerFrame = 5, Most = 6000;
        private sealed class Entry { public int Slot = -1, Used; public bool Asked; public Func<IconPainter, Color32[]> Make; public string Name; public Texture2D Big; public int Size; }
        private static readonly Dictionary<ObjectDef, Entry> items = new Dictionary<ObjectDef, Entry>(); private static readonly Dictionary<(ulong, int), Entry> pictures = new Dictionary<(ulong, int), Entry>(); private static readonly Dictionary<int, ObjectDef> hints = new Dictionary<int, ObjectDef>();
        private static readonly Entry[] owner = new Entry[Slots]; private static readonly List<Entry> large = new List<Entry>();
        private static readonly List<Entry> asked = new List<Entry>(); private static readonly Queue<(Entry e, byte[] px)> ready = new Queue<(Entry, byte[])>(); private static readonly SemaphoreSlim bell = new SemaphoreSlim(0); private static Thread[] hands; private static string folder; private static int frame = -1, turn; private static volatile bool over;
        private static readonly Texture2D[] carry = new Texture2D[8];
        public static Texture2D Atlas { get; private set; }
        /// <summary>For -stats.</summary>
        public static int Made, Kept;

        /// <summary>Where an item's icon lies in the atlas; false: not yet.</summary>
        public static bool Item(ObjectDef d, out Rect uv)
        {
            uv = default; if (d == null) return false; if (!items.TryGetValue(d, out var e))
            {
                var sheets = (GameApp.Context.Get<ISprites>() as SpriteStore)?.All; if (sheets == null) return false; string name = d.Id; int slot = d.SlotType, tier = d.Tier, seed = d.Type * 7919 & 0xFFFF; e = new Entry { Size = Px }; var to = e;
                e.Make = p => { var s = IconArt.SketchOf(sheets, d); if (s == null) return null; to.Name = NameOf(name, slot, tier, s.Flat, Px); return p == null ? null : IconArt.Make(name, slot, tier, s.Flat, seed, Px, p, out _, s.Woven); }; items[d] = e;
            }
            return Look(e, out uv);
        }

        /// <summary>The icon of a small picture that is no item (portraits, pets, signs). size: 128, or 256 for one shown large, which has a texture of its own.</summary>
        public static bool Picture(SpriteRef s, int size, out Rect uv, out Texture2D own)
        {
            uv = default; own = null; var t = s.Texture; if (t == null || !t.isReadable || s.Width > 32 || s.Height > 32) return false; int sx = Mathf.RoundToInt(s.Uv.x * t.width), sw = Mathf.RoundToInt(s.Uv.width * t.width), sh = Mathf.RoundToInt(s.Uv.height * t.height), sy = Mathf.RoundToInt(s.Uv.y * t.height), fine = Mathf.Max(1, sw / Mathf.Max(1, s.Width)); var page = t.GetPixelData<Color32>(0); ulong h = 14695981039346656037UL ^ (ulong)(s.Width * 64 + s.Height);
            for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++) { var c = page[(sy + (s.Height - 1 - y) * fine + fine / 2) * t.width + sx + x * fine + fine / 2]; h = unchecked((h ^ (c.a < 90 ? 0u : (uint)(c.r | c.g << 8 | c.b << 16 | 1 << 24))) * 1099511628211UL); }
            if (!pictures.TryGetValue((h, size), out var e))
            {
                var f = new Flat { W = s.Width, H = s.Height, Px = new Color32[s.Width * s.Height] }; for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++) f.Px[y * s.Width + x] = page[(sy + (s.Height - 1 - y) * fine + fine / 2) * t.width + sx + x * fine + fine / 2];
                pictures[(h, size)] = e = new Entry { Size = size }; var to = e; e.Make = p => { to.Name = NameOf("", -1, 0, f, size); return p == null ? null : IconRelief.Make(f, size, p); };
            }
            if (size == Px) return Look(e, out uv); e.Used = Time.frameCount; uv = new Rect(0, 0, 1, 1); own = e.Big; if (own == null) Ask(e); return own != null;
        }

        /// <summary>A plain item of a slot's type, whose outline shows what goes into the empty slot.</summary>
        public static ObjectDef Hint(int slotType)
        {
            if (hints.TryGetValue(slotType, out var d)) return d; var data = GameApp.Context.Get<IGameData>(); if (data == null || !data.Ready) return null; int best = 99; foreach (var o in data.Objects) if (o.IsItem && o.SlotType == slotType && o.Tier >= 0 && (o.Tier < best || o.Tier == best && o.Type < d.Type)) { d = o; best = o.Tier; } return hints[slotType] = d;
        }

        private static bool Look(Entry e, out Rect uv)
        {
            Work(); e.Used = Time.frameCount; if (e.Slot < 0) { uv = default; Ask(e); return false; }
            float x = e.Slot % Across * Room, y = e.Slot / Across * Room; uv = new Rect(x / Side, y / Side, Px / (float)Side, Px / (float)Side); return true;
        }

        private static void Ask(Entry e)
        {
            Work(); if (e.Asked) return; e.Asked = true; if (hands == null) Start(); lock (asked) asked.Add(e); bell.Release();
        }

        // ---- the other threads

        private static void Start()
        {
            folder = Path.Combine(RotfReborn.World3D.People.Shelf, "icons"); hands = new Thread[Math.Max(1, Math.Min(5, Environment.ProcessorCount / 4))];
            for (int i = 0; i < hands.Length; i++) { hands[i] = new Thread(Hand) { IsBackground = true, Priority = System.Threading.ThreadPriority.BelowNormal, Name = "Icons" }; hands[i].Start(); }
        }
        private static void Hand()
        {
            var painter = new IconPainter(); while (!over)
            {
                bell.Wait(); Entry e; lock (asked) { if (asked.Count == 0) continue; e = asked[asked.Count - 1]; asked.RemoveAt(asked.Count - 1); }
                try
                {
                    if (e.Name == null) e.Make(null); if (e.Name == null) continue; var px = Load(e.Name, e.Size); if (px == null) { var clock = System.Diagnostics.Stopwatch.StartNew(); var c = e.Make(painter); if (c == null) continue; px = Pressed(c, e.Size); Save(e.Name, px); Interlocked.Increment(ref Made); if (UiDemo.Stats) Debug.Log($"icon {e.Size}: {clock.ElapsedMilliseconds} ms"); } else Interlocked.Increment(ref Kept); lock (ready) ready.Enqueue((e, px));
                }
                catch (Exception x) { Debug.LogException(x); }
            }
        }
        /// <summary>As the graphics card wants it: the lowest row first, colours times their cover.</summary>
        private static byte[] Pressed(Color32[] c, int size)
        {
            var o = new byte[c.Length * 4]; for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { var p = c[(size - 1 - y) * size + x]; int q = (y * size + x) * 4; o[q] = (byte)((p.r * p.a + 127) / 255); o[q + 1] = (byte)((p.g * p.a + 127) / 255); o[q + 2] = (byte)((p.b * p.a + 127) / 255); o[q + 3] = p.a; } return o;
        }

        private static string NameOf(string name, int slot, int tier, Flat f, int size)
        {
            using (var m = new MemoryStream()) using (var w = new BinaryWriter(m)) using (var h = SHA1.Create())
            {
                w.Write(Version); w.Write(name); w.Write(slot); w.Write(tier); w.Write(size); w.Write(f.W); w.Write(f.H); foreach (var c in f.Px) { w.Write(c.r); w.Write(c.g); w.Write(c.b); w.Write(c.a); } w.Flush(); var o = new System.Text.StringBuilder(); foreach (byte b in h.ComputeHash(m.ToArray())) o.Append(b.ToString("x2")); return o.ToString();
            }
        }
        private static byte[] Load(string name, int size)
        {
            string file = Path.Combine(folder, name); if (!File.Exists(file)) return null;
            try { var o = new byte[size * size * 4]; using (var z = new DeflateStream(File.OpenRead(file), CompressionMode.Decompress)) { int at = 0, n; while (at < o.Length && (n = z.Read(o, at, o.Length - at)) > 0) at += n; if (at < o.Length) return null; } return o; } catch (Exception) { return null; }
        }
        private static bool swept;
        private static void Save(string name, byte[] px)
        {
            try
            {
                Directory.CreateDirectory(folder); string file = Path.Combine(folder, name), half = file + "." + Guid.NewGuid().ToString("N").Substring(0, 6); using (var z = new DeflateStream(File.Create(half), System.IO.Compression.CompressionLevel.Fastest)) z.Write(px, 0, px.Length); if (File.Exists(file)) File.Delete(half); else File.Move(half, file);
                if (swept) return; swept = true; var all = new DirectoryInfo(folder).GetFiles(); if (all.Length <= Most) return; Array.Sort(all, (a, b) => a.LastWriteTimeUtc.CompareTo(b.LastWriteTimeUtc)); for (int i = 0; i < all.Length - Most * 3 / 4; i++) try { all[i].Delete(); } catch (IOException) { }
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }

        // ---- to the graphics card, a few a frame

        private static void Work()
        {
            if (frame == Time.frameCount) return; frame = Time.frameCount;
            for (int i = 0; i < PerFrame; i++)
            {
                Entry e; byte[] px; lock (ready) { if (ready.Count == 0) return; (e, px) = ready.Dequeue(); }
                if (e.Size != Px)
                {
                    if (large.Count >= 24) { large.Sort((a, b) => a.Used.CompareTo(b.Used)); var old = large[0]; UnityEngine.Object.Destroy(old.Big); old.Big = null; old.Asked = false; large.RemoveAt(0); }
                    e.Big = New(e.Size, true); e.Big.SetPixelData(px, 0); e.Big.Apply(true, true); large.Add(e); return;
                }
                if (Atlas == null) { Atlas = new Texture2D(Side, Side, TextureFormat.RGBA32, 4, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave, mipMapBias = -.55f }; var none = new byte[Side * Side * 4]; for (int m = 0; m < 4; m++) Atlas.SetPixelData(none, m); Atlas.Apply(false, true); }
                int at = -1, least = Time.frameCount - 2; for (int k = 0; k < Slots; k++) { if (owner[k] == null) { at = k; break; } if (owner[k].Used < least) { least = owner[k].Used; at = k; } } if (at < 0) { e.Asked = false; continue; }
                if (owner[at] != null) { owner[at].Slot = -1; owner[at].Asked = false; } owner[at] = e; e.Slot = at;
                ref var c = ref carry[turn = (turn + 1) % carry.Length]; if (c == null) c = New(Px, true); c.SetPixelData(px, 0); c.Apply(true, false); int x = at % Across * Room, y = at / Across * Room; for (int m = 0; m < 4; m++) Graphics.CopyTexture(c, 0, m, 0, 0, Px >> m, Px >> m, Atlas, 0, m, x >> m, y >> m);
            }
        }
        private static Texture2D New(int size, bool mips) => new Texture2D(size, size, TextureFormat.RGBA32, mips, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        public static void Quit() { over = true; for (int i = 0; i < 4; i++) bell.Release(); }
    }
}
