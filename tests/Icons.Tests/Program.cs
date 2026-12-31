using System; using System.Collections.Generic; using System.IO; using System.IO.Compression; using System.Linq; using System.Threading.Tasks; using RotfReborn; using RotfReborn.Data; using RotfReborn.World3D; using UnityEngine;

// The interface's item pictures without Unity. "sheet out.png size columns first count slot,slot... [words]": what each item shows, with its old picture small in the corner. "time": how long they take.
static class Program
{
    static Library lib; static Sheets sheets;
    static Flat FlatOf(ObjectDef d) => IconArt.FlatOf(sheets, d); static bool Woven(ObjectDef d) => IconArt.SketchOf(sheets, d)?.Woven ?? false;
    static int Main(string[] a)
    {
        string assets = Path.Combine(a[0], "client/Assets/StreamingAssets"); byte[] Read(string p) => File.ReadAllBytes(Path.Combine(assets, p)); lib = Library.Load(n => Read("Data/" + n + ".xml")); sheets = Sheets.Load(Read);
        if (a.Length > 1 && a[1] == "sheet") { Sheet(a); return 0; }
        try { HeadBook.Load(Read("World3D/heads.bin")); MoveBook.Load(Read("World3D/moves.bin")); HairBook.Load(Read("World3D/hair.bin")); Note.Load(System.Text.Encoding.UTF8.GetString(Read("Data/Figures.tsv"))); } catch (IOException) { }
        if (a.Length > 4 && a[1] == "photo") return Photo.Run(a, lib, sheets, Png);
        // .NET turns what is no number into 0, Mono into a far negative index: a model with such a corner fails only in the game
        int hollow = 0; Parallel.ForEach(lib.Objects.Values.Where(o => o.IsItem && o.SlotType != 10 && o.SlotType != 26), new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 3) }, d =>
        {
            var f = FlatOf(d); if (f == null) return; foreach (bool fine in new[] { true, false }) { try { var st = Sculptor.Item(d.Id, d.SlotType, f, d.Type * 7919 & 0xFFFF, fine, out _); if (st == null) continue; int n = st.Corners.Count(c => !float.IsFinite(c.At.x + c.At.y + c.At.z + c.Normal.x + c.Normal.y + c.Normal.z)); if (n > 0) { System.Threading.Interlocked.Increment(ref hollow); Console.WriteLine($"NO NUMBER {d.Id} ({(fine ? "fine" : "far")}): {n} of {st.Corners.Count} corners, in " + string.Join(", ", st.Corners.Where(c => !float.IsFinite(c.At.x + c.At.y + c.At.z + c.Normal.x + c.Normal.y + c.Normal.z)).GroupBy(c => c.Slot).Select(g => $"{st.Slots[g.Key].Stuff} x{g.Count()}"))); } } catch (Exception e) { System.Threading.Interlocked.Increment(ref hollow); Console.WriteLine($"FAILED {d.Id}: {e.Message}"); } }
        }); Console.WriteLine($"{hollow} models with corners that are no number"); if (a.Length > 1 && a[1] == "numbers") return hollow == 0 ? 0 : 1;
        int bad = 0, models = 0, all = 0; long most = 0; var gate = new object(); var clock = System.Diagnostics.Stopwatch.StartNew();
        Parallel.ForEach(lib.Objects.Values.Where(o => o.IsItem && (o.SlotType != 10 || o.Type % 7 == 0)), () => new IconPainter(), (d, _, painter) =>
        {
            var f = FlatOf(d); if (f == null) return painter; var c = System.Diagnostics.Stopwatch.StartNew(); try { var px = IconArt.Make(d.Id, d.SlotType, d.Tier, f, d.Type * 7919 & 0xFFFF, 128, painter, out bool model, Woven(d)); int solid = px.Count(q => q.a > 128); lock (gate) { all++; if (model) models++; most = Math.Max(most, c.ElapsedMilliseconds); if (solid < 300 || solid > 15800) { bad++; Console.WriteLine($"{d.Id} ({d.SlotType}): {solid} points"); } } } catch (Exception e) { lock (gate) { bad++; Console.WriteLine(d.Id + ": " + e); } } return painter;
        }, _ => { });
        Console.WriteLine($"{all} items, {models} as models, {bad} bad, slowest {most} ms, all {clock.ElapsedMilliseconds} ms"); return bad + hollow == 0 ? 0 : 1;
    }

    static void Sheet(string[] a)
    {
        int size = int.Parse(a[3]), cols = int.Parse(a[4]), first = int.Parse(a[5]), count = int.Parse(a[6]); var slots = a[7].Split(',').Select(int.Parse).ToArray(); var words = a.Skip(8).ToArray(); var list = slots.SelectMany(k => lib.Objects.Values.Where(o => o.IsItem && o.SlotType == k && (words.Length == 0 || words.Any(w => o.Id.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)) && FlatOf(o) != null)).ToList(); int step = Math.Max(1, (list.Count - first) / count); list = list.Skip(first).Where((_, i) => i % step == 0).Take(count).ToList();
        int cell = size + 12, rows = (list.Count + cols - 1) / cols; int W = cols * cell, H = rows * cell; var page = new byte[W * H * 3]; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { bool line = x % cell < 2 || y % cell < 2; float t = (y % cell) / (float)cell; for (int c = 0; c < 3; c++) page[(y * W + x) * 3 + c] = (byte)(line ? 70 : new[] { 14 + 26 * t, 17 + 29 * t, 24 + 34 * t }[c]); }
        void Put(int x, int y, Color32 c) { if (c.a == 0 || x < 0 || y < 0 || x >= W || y >= H) return; int q = (y * W + x) * 3; float k = c.a / 255f; page[q] = (byte)(page[q] * (1 - k) + c.r * k); page[q + 1] = (byte)(page[q + 1] * (1 - k) + c.g * k); page[q + 2] = (byte)(page[q + 2] * (1 - k) + c.b * k); }
        Parallel.For(0, list.Count, i =>
        {
            var d = list[i]; var f = FlatOf(d); int px = i % cols * cell + 7, py = i / cols * cell + 7; var o = IconArt.Make(d.Id, d.SlotType, d.Tier, f, d.Type * 7919 & 0xFFFF, 128, new IconPainter(), out _, Woven(d));
            lock (page) { int k = 128 / size; if (size == 128) for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) Put(px + x, py + y, o[y * 128 + x]); else for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { float r = 0, g = 0, b = 0, al = 0; int n = 0; for (int v = (int)(y * 128f / size); v < (y + 1) * 128f / size && v < 128; v++) for (int u = (int)(x * 128f / size); u < (x + 1) * 128f / size && u < 128; u++) { var c = o[v * 128 + u]; r += c.r * c.a; g += c.g * c.a; b += c.b * c.a; al += c.a; n++; } if (al > 0) Put(px + x, py + y, new Color32((byte)(r / al), (byte)(g / al), (byte)(b / al), (byte)(al / n))); }
            int z = Math.Max(1, size / 4 / f.W); for (int y = 0; y < f.H * z; y++) for (int x = 0; x < f.W * z; x++) { var c = f.Px[y / z * f.W + x / z]; if (c.a > 90) Put(px + x - 4, py + y - 4, c); } }
        }); Png(a[2], W, H, page); Console.WriteLine(string.Join("; ", list.Select((d, i) => $"{i}:{d.Id}")));
    }

    static void Png(string file, int w, int h, byte[] rgb)
    {
        using var s = File.Create(file); void Chunk(string t, byte[] d) { var b = System.Text.Encoding.ASCII.GetBytes(t).Concat(d).ToArray(); s.Write(Be(d.Length)); s.Write(b); uint c = 0xFFFFFFFF; foreach (byte x in b) { c ^= x; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? c >> 1 ^ 0xEDB88320 : c >> 1; } s.Write(Be((int)~c)); } byte[] Be(int v) => new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v };
        s.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); Chunk("IHDR", Be(w).Concat(Be(h)).Concat(new byte[] { 8, 2, 0, 0, 0 }).ToArray()); using var m = new MemoryStream(); using (var z = new ZLibStream(m, System.IO.Compression.CompressionLevel.Fastest, true)) for (int y = 0; y < h; y++) { z.WriteByte(0); z.Write(rgb, y * w * 3, w * 3); } Chunk("IDAT", m.ToArray()); Chunk("IEND", new byte[0]);
    }
}
