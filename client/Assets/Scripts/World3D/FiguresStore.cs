using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>A finished figure on its way to Unity or the disk. Coarse: how others are seen across the field (Mid) and from far (Small, and every shadow). Fine: the whole of it, for who stands close, and Half, about 20 000 triangles, for who does not stand quite so close. Either may be missing.</summary>
    public sealed class Finished
    {
        public Plan Plan; public Rig Rig; public Slot[] Slots; public float High, Wide; public bool One; /* Mid is all there is: no finer net is worth making */ public Corner[] Corners, Half, Mid, Small; public int[] Index, HalfIndex, MidIndex, SmallIndex; public int Many, ManyIndex, Halves, HalvesIndex, Some, SomeIndex, Few, FewIndex; /* how much of the arrays is meant */
        public Finished Whole() { if (Corners != null) { Many = Corners.Length; ManyIndex = Index.Length; } if (Mid == null) { Mid = Corners; MidIndex = Index; Corners = null; Index = null; One = true; } if (Half != null) { Halves = Half.Length; HalvesIndex = HalfIndex.Length; } Some = Mid.Length; SomeIndex = MidIndex.Length; Few = Small.Length; FewIndex = SmallIndex.Length; return this; }
        /// <summary>Indices as the card likes them, half as long: written on the helper's thread, not on the game's.</summary>
        internal ushort[] Narrow, HalfNarrow, MidNarrow, SmallNarrow; private static readonly ConcurrentBag<ushort[]> shorts = new ConcurrentBag<ushort[]>(); private static ushort[] Press(int[] x, int n, int many) { if (x == null || many >= 65536) return null; var o = n > 4500 && shorts.TryTake(out var a) && a.Length >= n ? a : new ushort[n > 4500 ? Math.Max(49152, n) : n]; for (int i = 0; i < n; i++) o[i] = (ushort)x[i]; return o; }
        internal Finished Pressed() { Narrow = Press(Index, ManyIndex, Many); HalfNarrow = Press(HalfIndex, HalvesIndex, Halves); MidNarrow = Press(MidIndex, SomeIndex, Some); SmallNarrow = Press(SmallIndex, FewIndex, Few); return this; }
        private static readonly ConcurrentBag<Corner[]> corners = new ConcurrentBag<Corner[]>(); private static readonly ConcurrentBag<int[]> ints = new ConcurrentBag<int[]>();
        internal static Corner[] SomeCorners(int n) => n > 1500 && corners.TryTake(out var a) && a.Length >= n ? a : new Corner[n > 1500 ? Math.Max(16384, n) : n]; internal static int[] SomeInts(int n) => n > 4500 && ints.TryTake(out var a) && a.Length >= n ? a : new int[n > 4500 ? Math.Max(49152, n) : n];
        /// <summary>The meshes are made: the arrays may serve again, unless they are somebody else's (Lent: just modelled and still on their way to the disk).</summary>
        internal bool Lent; public void Spent() { if (Lent) { Corners = Half = Mid = Small = null; Index = HalfIndex = MidIndex = SmallIndex = null; } void C(Corner[] a) { if (a != null && a.Length >= 16384 && corners.Count < 12) corners.Add(a); } void I(int[] a) { if (a != null && a.Length >= 49152 && ints.Count < 12) ints.Add(a); } C(Corners); C(Half); C(Mid); C(Small); I(Index); I(HalfIndex); I(MidIndex); I(SmallIndex); void S(ushort[] a) { if (a != null && a.Length >= 49152 && shorts.Count < 12) shorts.Add(a); } S(Narrow); S(HalfNarrow); S(MidNarrow); S(SmallNarrow); Narrow = HalfNarrow = MidNarrow = SmallNarrow = null; Corners = Half = Mid = Small = null; Index = HalfIndex = MidIndex = SmallIndex = null; }
    }

    /// <summary>
    /// Finished figures: those that come with the game (Shipped, made by tools/side/stock.ps1) and those this PC made itself, so that each is modelled once and is there at once the next time.
    /// A figure is two files, coarse and fine. The longest unused go when there are many.
    /// </summary>
    public static class FigureStore
    {
        private const long Room = 384L << 20; // bytes on disk at most, the longest unused go first
        public const int Version = 180; // one more whenever a model changes; then the shipped ones must be made anew as well
        private const int Most = 4000, SweepEvery = 200; public static string Folder; private static int saved; [ThreadStatic] private static MemoryStream page; [ThreadStatic] private static byte[] packed;
        public const string Coarse = ".c", Fine = ".f";

        public static string Name(Subject s)
        {
            using (var m = new MemoryStream()) using (var w = new BinaryWriter(m)) using (var h = SHA1.Create())
            {
                void Flat(Flat f) { if (f == null) { w.Write(0); return; } w.Write(f.W); w.Write(f.H); foreach (var c in f.Px) { w.Write(c.r); w.Write(c.g); w.Write(c.b); w.Write(c.a); } }
                w.Write(Version); w.Write(s.Form); w.Write(s.Name ?? ""); w.Write(s.Job ?? ""); w.Write(s.Seed); w.Write((byte)(s.As ?? Plan.Thing)); w.Write(s.Job == null && s.Size >= 100 && s.Front != null && s.Front.H > 9 && Planner.KindOf(s, new Read(s.Front)).Plan == Plan.Human); /* the one place where the size tells */ w.Write(s.Flying); w.Write(s.Skin && s.Job != null); w.Write(s.Dummy); w.Write(s.HeadTaken); w.Write(s.BackTaken); w.Write(s.Cloaked); w.Write(s.Keeper); w.Write(s.Arms == null ? -1 : (int)s.Arms.Value.Hold); Flat(s.Front); if (s.Gear != null) { w.Write(s.Gear.Slot); w.Write(s.Gear.Tier); w.Write(s.Gear.Name); Flat(s.Gear.Picture); } w.Flush(); return string.Concat(h.ComputeHash(m.ToArray()).Select(b => b.ToString("x2")));
            }
        }

        /// <summary>What a name is made of, to find out why the stock has it not.</summary>
        public static string Why(Subject s) { uint h = 17; if (s.Front != null) foreach (var c in s.Front.Px) h = (h * 31 + c.r) * 31 + (uint)(c.g << 8 | c.b) + c.a * 7919u; return $"{s.Name}/{s.Job} form {s.Form} seed {s.Seed} as {s.As} size {s.Size}{(s.Flying ? " flying" : "")}{(s.Skin ? " skin" : "")}{(s.HeadTaken ? " head" : "")}{(s.BackTaken ? " back" : "")}{(s.Cloaked ? " cloak" : "")}{(s.Keeper ? " keeper" : "")} hold {s.Arms?.Hold.ToString() ?? "-"} front {s.Front?.W}x{s.Front?.H} {h:x8} gear {(s.Gear == null ? "-" : s.Gear.Slot + "/" + s.Gear.Tier + "/" + s.Gear.Name)}"; }

        public static bool Has(string name, string kind) => Folder == null || Shipped.Has(name, kind) || File.Exists(Path.Combine(Folder, name + kind));
        /// <summary>A figure's coarse or fine half, null when nobody has made it yet.</summary>
        public static Finished Load(string name, string kind)
        {
            int size = 0; if (!Shipped.Take(name, kind, ref packed, ref size)) { if (Folder == null) return null; string file = Path.Combine(Folder, name + kind); if (!File.Exists(file)) return null; try { using (var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1)) { size = (int)f.Length; if (packed == null || packed.Length < size) packed = new byte[Mathf.NextPowerOfTwo(size)]; for (int at = 0; at < size;) { int got = f.Read(packed, at, size - at); if (got <= 0) return null; at += got; } } if ((DateTime.UtcNow - File.GetLastWriteTimeUtc(file)).TotalHours > 12) File.SetLastWriteTimeUtc(file, DateTime.UtcNow); } catch (Exception x) when (x is IOException || x is UnauthorizedAccessException) { return null; } }
            try { int n = Open(packed, 0, size, out var raw); return Read(raw, n, kind); } catch (Exception) { return null; } // half written, or of another make
        }
        private static int Open(byte[] from, int at, int size, out byte[] raw) { int n = 0; raw = Scratch.Of<byte>(0, 1 << 20); using (var z = new DeflateStream(new MemoryStream(from, at, size), CompressionMode.Decompress)) while (true) { int got = z.Read(raw, n, raw.Length - n); if (got == 0) break; n += got; if (n < raw.Length) continue; var old = raw; raw = Scratch.Of<byte>(0, n * 2); Array.Copy(old, raw, n); } return n; }

        private static Finished Read(byte[] raw, int size, string kind)
        {
            var o = new Finished(); int at; if (kind == Fine) { if (BitConverter.ToInt32(raw, 0) != Version) return null; at = 4; Net.Get(raw, ref at, out o.Corners, out o.Many, out o.Index, out o.ManyIndex); if (raw[at++] == 1) Net.GetPart(raw, ref at, o.Corners, out o.Half, out o.Halves, out o.HalfIndex, out o.HalvesIndex); return o; }
            using (var m = new MemoryStream(raw, 0, size)) using (var r = new BinaryReader(m))
            {
                if (r.ReadInt32() != Version) return null; Vector3 V() => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); int[] Ints() { var a = new int[r.ReadUInt16()]; for (int i = 0; i < a.Length; i++) a[i] = r.ReadInt32(); return a; } int[] Some() => r.ReadBoolean() ? Ints() : null;
                o.One = r.ReadBoolean(); o.Plan = (Plan)r.ReadByte(); o.High = r.ReadSingle(); o.Wide = r.ReadSingle(); var g = o.Rig = new Rig(); int bones = r.ReadInt32(); for (int i = 0; i < bones; i++) { var j = V(); g.Bone(j, r.ReadInt32()); }
                g.Gait = (Gait)r.ReadByte(); g.Hold = (Hold)r.ReadByte(); g.Shield = r.ReadBoolean(); g.Robe = r.ReadBoolean(); g.Hunched = r.ReadBoolean(); g.Heavy = r.ReadBoolean(); g.Floats = r.ReadBoolean(); g.Undead = r.ReadBoolean(); g.Tail = Ints(); g.Spine = Ints(); g.Wings = Ints(); g.Locks = Ints(); g.Head = r.ReadInt32(); g.Neck = r.ReadInt32(); g.Jaw = r.ReadInt32(); g.Weapon = r.ReadInt32(); g.Off = r.ReadInt32(); g.Stride = r.ReadSingle(); g.Bob = r.ReadSingle(); g.Wave = r.ReadSingle(); g.Flap = r.ReadSingle(); g.Hover = r.ReadSingle(); g.LongArm = r.ReadSingle(); g.WeaponBind = V(); g.GripAlong = V(); g.GripAhead = V(); g.HandDown = V(); g.Wide = r.ReadSingle(); g.Low = r.ReadSingle(); g.Stoop = r.ReadSingle(); g.Side = r.ReadSingle(); g.Shift = r.ReadSingle(); g.Hands = Ints(); g.Hang = Ints(); g.Extra = r.ReadInt32(); g.Eyes = r.ReadInt32(); g.Shut = r.ReadSingle(); g.Acts = r.ReadBoolean();
                g.Legs = new Leg[r.ReadInt32()]; for (int i = 0; i < g.Legs.Length; i++) g.Legs[i] = new Leg { Hip = r.ReadInt32(), Knee = r.ReadInt32(), Foot = r.ReadInt32(), Home = V(), Pole = V(), Phase = r.ReadSingle(), Lift = r.ReadSingle(), Reach = r.ReadSingle() };
                o.Slots = new Slot[r.ReadInt32()]; for (int i = 0; i < o.Slots.Length; i++) { var s = new Slot { Stuff = (Stuff)r.ReadByte(), Fixed = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255), Light = r.ReadSingle(), Glow = r.ReadSingle(), Size = r.ReadSingle(), Tone = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255), Lie = r.ReadByte() }; s.Pixels = Some(); s.Dye = Some(); o.Slots[i] = s; }
                at = (int)m.Position; Net.Get(raw, ref at, out o.Mid, out o.Some, out o.MidIndex, out o.SomeIndex); Net.GetPart(raw, ref at, o.Mid, out o.Small, out o.Few, out o.SmallIndex, out o.FewIndex); return o;
            }
        }

        /// <summary>One half of a figure, as Statue.Finish made it, the way it lies on the disk.</summary>
        public static byte[] Packed(Finished o, string kind, System.IO.Compression.CompressionLevel how)
        {
            var m = page ?? (page = new MemoryStream(1 << 20)); m.SetLength(0); using (var w = new BinaryWriter(m, Encoding.UTF8, true)) { w.Write(Version); if (kind == Fine) { Net.Order(o.Corners, o.Many, o.Index, o.ManyIndex, out var all, out var index); Net.Put(w, all, index, o.ManyIndex, 14, 10); w.Write(o.Half != null); if (o.Half != null) Net.PutPart(w, all, o.Half, o.HalfIndex, o.HalvesIndex); } else Write(w, o); }
            var to = new MemoryStream(); using (var z = new DeflateStream(to, how, true)) z.Write(m.GetBuffer(), 0, (int)m.Length); return to.ToArray();
        }
        private static void Write(BinaryWriter w, Finished o)
        {
            void V(Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); } void Ints(int[] a) { w.Write((ushort)a.Length); foreach (int i in a) w.Write(i); } void Some(int[] a) { w.Write(a != null); if (a != null) Ints(a); } var g = o.Rig;
            w.Write(o.One); w.Write((byte)o.Plan); w.Write(o.High); w.Write(o.Wide); w.Write(g.Count); for (int i = 0; i < g.Count; i++) { V(g.Joint[i]); w.Write(g.Parent[i]); }
            w.Write((byte)g.Gait); w.Write((byte)g.Hold); w.Write(g.Shield); w.Write(g.Robe); w.Write(g.Hunched); w.Write(g.Heavy); w.Write(g.Floats); w.Write(g.Undead); Ints(g.Tail); Ints(g.Spine); Ints(g.Wings); Ints(g.Locks); w.Write(g.Head); w.Write(g.Neck); w.Write(g.Jaw); w.Write(g.Weapon); w.Write(g.Off); w.Write(g.Stride); w.Write(g.Bob); w.Write(g.Wave); w.Write(g.Flap); w.Write(g.Hover); w.Write(g.LongArm); V(g.WeaponBind); V(g.GripAlong); V(g.GripAhead); V(g.HandDown); w.Write(g.Wide); w.Write(g.Low); w.Write(g.Stoop); w.Write(g.Side); w.Write(g.Shift); Ints(g.Hands); Ints(g.Hang); w.Write(g.Extra); w.Write(g.Eyes); w.Write(g.Shut); w.Write(g.Acts);
            w.Write(g.Legs.Length); foreach (var l in g.Legs) { w.Write(l.Hip); w.Write(l.Knee); w.Write(l.Foot); V(l.Home); V(l.Pole); w.Write(l.Phase); w.Write(l.Lift); w.Write(l.Reach); }
            w.Write(o.Slots.Length); foreach (var s in o.Slots) { w.Write((byte)s.Stuff); w.Write(s.Fixed.r); w.Write(s.Fixed.g); w.Write(s.Fixed.b); w.Write(s.Light); w.Write(s.Glow); w.Write(s.Size); w.Write(s.Tone.r); w.Write(s.Tone.g); w.Write(s.Tone.b); w.Write(s.Lie); Some(s.Pixels); Some(s.Dye); }
            Net.Order(o.Mid, o.Some, o.MidIndex, o.SomeIndex, out var mid, out var index); Net.Put(w, mid, index, o.SomeIndex, o.One ? 14 : 10, o.One ? 10 : 6); /* what is all there is must hold close up as well */ Net.PutPart(w, mid, o.Small, o.SmallIndex, o.FewIndex);
        }

        public static void Save(string name, Finished o)
        {
            if (Folder == null) return; try
            {
                Directory.CreateDirectory(Folder); if (!Has(name, Coarse)) File_(name + Coarse, Packed(o, Coarse, System.IO.Compression.CompressionLevel.Fastest)); if (!o.One && !Has(name, Fine)) File_(name + Fine, Packed(o, Fine, System.IO.Compression.CompressionLevel.Fastest));
                if (System.Threading.Interlocked.Increment(ref saved) % SweepEvery == 1) Sweep();
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        private static void File_(string name, byte[] what) { string file = Path.Combine(Folder, name), half = file + "." + Guid.NewGuid().ToString("N").Substring(0, 6); File.WriteAllBytes(half, what); if (File.Exists(file)) File.Delete(half); else File.Move(half, file); } // another client may have been quicker
        /// <summary>Now and then, however long the game runs: the longest unused go, and what older versions of the game left.</summary>
        private static void Sweep()
        {
            var all = new DirectoryInfo(Folder).GetFiles().Where(f => f.Name != "worlds.txt").ToList(); long bytes = all.Sum(f => f.Length); int left = all.Count; bool Old(FileInfo f) => f.Name.Length == 40 || f.Name.Length > 42 && (DateTime.UtcNow - f.LastWriteTimeUtc).TotalHours > 1; bool full = left > Most || bytes > Room;
            foreach (var f in all.OrderBy(f => Old(f) ? 0 : 1).ThenBy(f => f.LastWriteTimeUtc)) { if (!Old(f) && (!full || left <= Most * 3 / 4 && bytes <= Room * 3 / 4)) break; try { long size = f.Length; f.Delete(); bytes -= size; left--; } catch (IOException) { } catch (UnauthorizedAccessException) { } }
        }
    }

    /// <summary>
    /// The figures that come with the game, in one file (StreamingAssets/World3D/figures.stock): almost every enemy, every skin and every class in every armour coarse, what is met first fine as well, and how cloth hangs.
    /// Of another version than the models it is simply not used. Without it everything is made on the player's PC, as before.
    /// </summary>
    public static class Shipped
    {
        private const int Magic = 0x53465852; private static FileStream file; private static ulong[] keys; private static long[] places; private static readonly object door = new object();
        public static int Count => keys?.Length ?? 0; public static int Taken;
        private static ulong Key(string name, string kind) => Convert.ToUInt64(name.Substring(0, 16), 16) & ~3ul | (kind == FigureStore.Fine ? 1ul : kind == FigureStore.Coarse ? 0ul : 2ul);
        private static readonly string cloth = new string('0', 40);

        public static void Open(string path)
        {
            try
            {
                if (keys != null || !File.Exists(path)) return; var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1); var head = new byte[16]; if (Fill(f, head, 16) && BitConverter.ToInt32(head, 0) == Magic && BitConverter.ToInt32(head, 4) == FigureStore.Version) { int n = BitConverter.ToInt32(head, 8); var b = new byte[n * 16 + 8]; if (Fill(f, b, b.Length)) { var k = new ulong[n]; var p = new long[n + 1]; for (int i = 0; i < n; i++) { k[i] = BitConverter.ToUInt64(b, i * 16); p[i] = BitConverter.ToInt64(b, i * 16 + 8); } p[n] = BitConverter.ToInt64(b, n * 16); file = f; places = p; keys = k; return; } }
                f.Dispose(); Debug.Log("figures: the shipped stock is of another version and stays unused");
            }
            catch (Exception x) when (x is IOException || x is UnauthorizedAccessException) { }
        }
        private static bool Fill(Stream s, byte[] b, int n) { for (int at = 0; at < n;) { int got = s.Read(b, at, n - at); if (got <= 0) return false; at += got; } return true; }
        public static bool Has(string name, string kind) => keys != null && Array.BinarySearch(keys, Key(name, kind)) >= 0;
        internal static bool Take(string name, string kind, ref byte[] to, ref int size)
        {
            if (keys == null) return false; int i = Array.BinarySearch(keys, Key(name, kind)); if (i < 0) return false; int n = (int)(places[i + 1] - places[i]); if (to == null || to.Length < n) to = new byte[Mathf.NextPowerOfTwo(n)]; try { lock (door) { file.Position = places[i]; if (!Fill(file, to, n)) return false; } } catch (IOException) { return false; } size = n; System.Threading.Interlocked.Increment(ref Taken); return true;
        }
        /// <summary>How cloth hangs, as Drape wrote it; null without a stock.</summary>
        internal static byte[] Cloth() { byte[] b = null; int n = 0; if (!Take(cloth, "", ref b, ref n)) return null; var o = new MemoryStream(); using (var z = new DeflateStream(new MemoryStream(b, 0, n), CompressionMode.Decompress)) z.CopyTo(o); return o.ToArray(); }

        /// <summary>Writes the file. what: a figure's name, its half and the packed bytes.</summary>
        public static void Write(string path, IEnumerable<(string name, string kind, byte[] what)> what, byte[] drapes)
        {
            var all = new SortedDictionary<ulong, byte[]>(); foreach (var (name, kind, b) in what) all[Key(name, kind)] = b; { var o = new MemoryStream(); using (var z = new DeflateStream(o, System.IO.Compression.CompressionLevel.Optimal, true)) z.Write(drapes, 0, drapes.Length); all[Key(cloth, "")] = o.ToArray(); }
            Directory.CreateDirectory(Path.GetDirectoryName(path)); using (var w = new BinaryWriter(File.Create(path))) { w.Write(Magic); w.Write(FigureStore.Version); w.Write(all.Count); w.Write(0); long at = 16 + all.Count * 16 + 8; foreach (var p in all) { w.Write(p.Key); w.Write(at); at += p.Value.Length; } w.Write(at); foreach (var p in all) w.Write(p.Value); }
        }

        // ---- who a player is before his own clothes are known or made: the same words here and in the tool that makes the stock, or nothing is found

        private const int Bow = 3, Wand = 8, Staff = 17, Katana = 24, Cloak = 13, Quiver = 15, Helm = 16;
        public static Hold HoldOf(int slot) => slot == 1 ? Hold.Sword : slot == 2 ? Hold.Dagger : slot == Bow ? Hold.Bow : slot == Wand ? Hold.Wand : slot == Staff ? Hold.Staff : slot == Katana ? Hold.Katana : Hold.None;
        /// <summary>A class or a skin with the weapon and the kind of ability the class carries; gear null: in whatever its picture shows.</summary>
        public static Subject Of(string job, bool skin, Flat front, int type, int[] slots, Gear gear) { int w = slots != null && slots.Length > 0 ? slots[0] : 0, a = slots != null && slots.Length > 1 ? slots[1] : 0; return new Subject { Name = job, Job = job, Skin = skin, Front = front, Seed = type * 7919 & 0xFFFF, Size = 100, HeadTaken = a == Helm, BackTaken = a == Cloak || a == Quiver, Cloaked = a == Cloak, Arms = new Arming { Hold = HoldOf(w), Apart = true }, Gear = gear }; }
    }
}
