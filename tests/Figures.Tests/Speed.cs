using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using RotfReborn; using RotfReborn.World3D; using UnityEngine;

// "speed [degree] [n]": what making people and enemies costs and which part of it, one after the other or so many at once.
static class Speed
{
    public static void Run(List<Subject> all, int degree)
    {
        var parts = new System.Collections.Concurrent.ConcurrentDictionary<string, long>(); long T() => System.Diagnostics.Stopwatch.GetTimestamp(); double Ms(long t) => t * 1000.0 / System.Diagnostics.Stopwatch.Frequency; Sculptor.Make(all[0], out _); long begun = T(), d0 = Drape.Spent; int n = 0; long tri = 0, bytes = 0;
        Parallel.ForEach(all, new ParallelOptions { MaxDegreeOfParallelism = degree }, s =>
        {
            try
            {
                long a = T(); var m = Sculptor.Make(s, out _); long b = T(); if (m == null) return; var small = m.Lighter(2400); long c = T(); var mid = m.Triangles > 14000 ? m.Lighter(9000) : (null, null); long d = T(); System.Threading.Interlocked.Increment(ref n); System.Threading.Interlocked.Add(ref tri, m.Triangles); System.Threading.Interlocked.Add(ref bytes, m.Corners.Count * 36L + m.Index.Count * 4L);
                parts.AddOrUpdate("make", b - a, (_, x) => x + b - a); parts.AddOrUpdate("small", c - b, (_, x) => x + c - b); parts.AddOrUpdate("mid", d - c, (_, x) => x + d - c); if (Statue.Clock != null && degree == 1) foreach (var q in Statue.Clock.Split(';')[0].Split(',')) { var w = q.Trim().Split(' '); long v = long.Parse(w[1]) * System.Diagnostics.Stopwatch.Frequency / 1000; parts.AddOrUpdate("  " + w[0], v, (_, x) => x + v); }
            }
            catch (Exception e) { Console.WriteLine(s.Name + ": " + e.Message); }
        });
        Console.WriteLine($"{n} made in {Ms(T() - begun):F0} ms, {degree} at once, {tri / Math.Max(1, n)} triangles each, cloth {(Drape.Spent - d0) / (double)Math.Max(1, n):F0} ms each"); foreach (var p in parts.OrderByDescending(p => p.Value)) Console.WriteLine($"   {p.Key}: {Ms(p.Value) / Math.Max(1, n):F1} ms each");
    }

    // "sizes": what the models take on the disk in the new form, that they come back whole, and how fast
    public static void Sizes(List<Subject> all)
    {
        long[] sum = new long[8]; int n = 0; double took = 0, order = 0; float off = 0, bent = 1; int wrong = 0; foreach (var s in all)
        {
            var m = Sculptor.Make(s, out _); if (m == null) continue; n++; var mid = m.Triangles > 14000 ? m.Lighter(9000) : (m.Corners.ToArray(), m.Index.ToArray()); var small = m.Lighter(2400); int k = 0; foreach (var (c, x) in new[] { (m.Corners.ToArray(), m.Index.ToArray()), mid, small })
            {
                var raw = new MemoryStream(); var w = new BinaryWriter(raw); var clock = System.Diagnostics.Stopwatch.StartNew(); Net.Put(w, c, c.Length, x, x.Length); w.Flush(); order += clock.Elapsed.TotalMilliseconds; byte[] Zip(bool brotli) { var to = new MemoryStream(); using (Stream z = brotli ? new System.IO.Compression.BrotliStream(to, System.IO.Compression.CompressionLevel.Optimal) : new System.IO.Compression.DeflateStream(to, System.IO.Compression.CompressionLevel.SmallestSize)) z.Write(raw.GetBuffer(), 0, (int)raw.Length); return to.ToArray(); }
                sum[k] += Zip(false).Length; sum[k + 3] += Zip(true).Length; if (k == 0) { sum[6] += c.Length; sum[7] += x.Length / 3; } var p = raw.GetBuffer(); int at = 0; clock.Restart(); Net.Get(p, ref at, out var c2, out int many, out var x2, out int n2); took += clock.Elapsed.TotalMilliseconds; if (at != raw.Length || n2 != x.Length) wrong++;
                // the same triangles, in whatever order: their middles, one by one
                Net.Order(c, c.Length, x, x.Length, out var c1, out var x1); if (many != c1.Length) wrong++; for (int i = 0; i < n2; i += 3) { var a = (c1[x1[i]].At + c1[x1[i + 1]].At + c1[x1[i + 2]].At) / 3; var b = (c2[x2[i]].At + c2[x2[i + 1]].At + c2[x2[i + 2]].At) / 3; off = Math.Max(off, (a - b).magnitude / m.High); } for (int i = 0; i < Math.Min(many, c1.Length); i++) { bent = Math.Min(bent, Vector3.Dot(c1[i].Normal, c2[i].Normal)); if (c1[i].Slot != c2[i].Slot || c1[i].U != c2[i].U || c1[i].V != c2[i].V || c1[i].B0 != c2[i].B0 || Math.Abs(c1[i].Open - c2[i].Open) > 5 || Math.Abs(c1[i].W1 - c2[i].W1) > 8 || Math.Abs(c1[i].Edge - c2[i].Edge) > 5) wrong++; } k++;
            }
        }
        Console.WriteLine("cloth comes back: " + Drape.Proof()); Console.WriteLine($"{n} models, {sum[7] / n} triangles, {sum[6] / n} corners each; KB each fine {sum[0] / n / 1024}, mid {sum[1] / n / 1024.0:F0}, small {sum[2] / n / 1024.0:F0} (brotli {sum[3] / n / 1024}, {sum[4] / n / 1024.0:F0}, {sum[5] / n / 1024.0:F0}); wrong {wrong}, farthest {off * 1000:F3} thousandths of its height, normals {Math.Acos(Math.Min(1, bent)) * 57.3:F2} degrees; put {order / n:F1} ms, get {took / n:F1} ms");
    }

    // "lod": where the triangles of the lighter nets go
    public static void Lod(List<Subject> all)
    {
        foreach (var s in all)
        {
            var m = Sculptor.Make(s, out _); if (m == null) continue; var clock = System.Diagnostics.Stopwatch.StartNew(); var mid = m.Lighter(Statue.Across); var o2 = m.Finish(Plan.Human); Console.WriteLine($"half {(o2.HalfIndex?.Length ?? 0) / 3} of {m.Triangles}"); double ms = clock.Elapsed.TotalMilliseconds; Console.WriteLine($"{s.Name} in {s.Gear?.Name}: {m.Triangles} -> {mid.index.Length / 3}, {ms:F0} ms"); var a = new Dictionary<Stuff, int>(); var b = new Dictionary<Stuff, int>(); foreach (var (c, x, d) in new[] { (m.Corners.ToArray(), m.Index.ToArray(), a), (mid.corners, mid.index, b) }) for (int i = 0; i < x.Length; i += 3) { var u = m.Slots[c[x[i]].Slot].Stuff; d.TryGetValue(u, out int n); d[u] = n + 1; }
            Console.WriteLine("   " + string.Join(", ", a.OrderByDescending(p => p.Value).Select(p => $"{p.Key} {p.Value}>{(b.TryGetValue(p.Key, out int n) ? n : 0)}"))); int[] Pieces(Corner[] c, int[] x) { var up = Enumerable.Range(0, c.Length).ToArray(); int Top(int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; } for (int i = 0; i < x.Length; i += 3) { up[Top(x[i])] = Top(x[i + 1]); up[Top(x[i])] = Top(x[i + 2]); } var n = new Dictionary<int, int>(); for (int i = 0; i < x.Length; i += 3) { int q = Top(x[i]); n.TryGetValue(q, out int k); n[q] = k + 1; } return n.Values.OrderByDescending(v => v).ToArray(); }
            var pa = Pieces(m.Corners.ToArray(), m.Index.ToArray()); var pb = Pieces(mid.corners, mid.index); Console.WriteLine($"   pieces {pa.Length} > {pb.Length}; largest {string.Join(" ", pa.Take(8))} > {string.Join(" ", pb.Take(8))}; pieces under 13 triangles hold {pa.Where(v => v < 13).Sum()} > {pb.Where(v => v < 13).Sum()}");
        }
    }

    // "streams": which numbers of a coarse net take the room
    public static void Streams(List<Subject> all)
    {
        var sum = new long[24]; long many = 0, tris = 0; int n = 0; string[] name = { "codes", "more", "x", "y", "z", "u", "v", "slot", "open", "edge", "shade", "b0", "b1", "b2", "b3", "w1", "w2", "w3", "U", "V", "small", "all" }; long Zip(byte[] b, int at, int len) { var to = new MemoryStream(); using (var z = new System.IO.Compression.DeflateStream(to, System.IO.Compression.CompressionLevel.SmallestSize, true)) z.Write(b, at, len); return to.Length; }
        foreach (var s in all) { var m = Sculptor.Make(s, out var plan); if (m == null) continue; var o = m.Finish(plan); n++; var ms = new MemoryStream(); var w = new BinaryWriter(ms); Net.Put(w, o.Mid, o.MidIndex, o.SomeIndex, 11, 7); w.Flush(); var b = ms.ToArray(); int c = BitConverter.ToInt32(b, 2), x = BitConverter.ToInt32(b, 6), extra = BitConverter.ToInt32(b, 34), at = 38; many += c; tris += x / 3; sum[0] += Zip(b, at, x / 3); at += x / 3; sum[1] += Zip(b, at, extra); at += extra; int[] wide = { 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 2, 2 }; for (int f = 0; f < 18; f++) { sum[f + 2] += Zip(b, at, c * wide[f]); at += c * wide[f]; } ms.SetLength(0); Net.PutPart(w, o.Mid, o.Small, o.SmallIndex, o.FewIndex); w.Flush(); sum[20] += Zip(ms.ToArray(), 0, (int)ms.Length); sum[21] += FigureStore.Packed(o, FigureStore.Coarse, System.IO.Compression.CompressionLevel.SmallestSize).Length; }
        Console.WriteLine($"{n}: {tris / n} triangles, {many / n} corners; bytes each: " + string.Join(", ", name.Select((q, i) => $"{q} {sum[i] / n}")));
    }

}
