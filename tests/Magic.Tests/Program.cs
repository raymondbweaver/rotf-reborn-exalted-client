using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RotfReborn;
using RotfReborn.Data;
using RotfReborn.Magic;

// The rules that decide how a shot looks, run over every projectile of the game. "list" as second argument prints them all.
static class Program
{
    static int failed;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }
    static int Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : ".", assets = Path.Combine(root, "client/Assets/StreamingAssets"); byte[] Read(string p) => File.ReadAllBytes(Path.Combine(assets, p));
        var lib = Library.Load(n => Read("Data/" + n + ".xml")); var sheets = Sheets.Load(Read);
        var slots = new Dictionary<string, int>(); var used = new HashSet<string>();
        foreach (var d in lib.Objects.Values) foreach (var p in d.Projectiles.Values) if (p.ObjectId != null) { used.Add(p.ObjectId); if (d.IsItem && !slots.ContainsKey(p.ObjectId)) slots[p.ObjectId] = d.SlotType; }
        var all = new List<(string id, ShotStyle style, SpriteStats s)>(); int blank = 0;
        foreach (string id in used.OrderBy(x => x, StringComparer.Ordinal))
        {
            if (!lib.ObjectsById.TryGetValue(id, out var d)) continue;
            if (!sheets.Locate(d.Texture?.Pick(0), out var pic, out var at)) { blank++; continue; }
            var px = new uint[at.W * at.H]; for (int y = 0; y < at.H; y++) for (int x = 0; x < at.W; x++) { uint c = pic.At(at.X + x, at.Y + y); px[y * at.W + x] = (c & 0xFF00FF00) | (c & 255) << 16 | c >> 16 & 255; }
            var s = ShotStyle.Measure(px, at.W, at.H, -d.AngleCorrection); all.Add((id, ShotStyle.Of(id, s, slots.TryGetValue(id, out int slot) ? slot : 0, d.Texture.Random != null && d.Texture.Random.Length > 1), s));
        }
        Console.WriteLine($"{all.Count} kinds, {blank} without a picture");
        foreach (var g in all.GroupBy(a => a.style.Element).OrderByDescending(g => g.Count())) Console.WriteLine($"  {g.Key,-10}{g.Count(),5}   " + string.Join(", ", g.GroupBy(a => a.style.Form).OrderByDescending(f => f.Count()).Select(f => f.Key + " " + f.Count())));
        if (args.Length > 2 && args[1] == "things") { using var w = new StreamWriter(args[2]); foreach (var a in all.Where(q => q.style.Form == Form.Thing)) { var d = lib.ObjectsById[a.id]; int n = 0; var t = d.Texture; foreach (var one in t.Random != null && t.Random.Length > 0 ? t.Random : new[] { t }) { if (!sheets.Locate(one.Pick(0), out var pic, out var at)) continue; var line = new System.Text.StringBuilder(); for (int y = 0; y < at.H; y++) for (int x = 0; x < at.W; x++) { uint c = pic.At(at.X + x, at.Y + y); line.Append((c >> 24) > 90 ? $"{c & 255:X2}{c >> 8 & 255:X2}{c >> 16 & 255:X2}" : "......"); } w.WriteLine($"{a.id}\t{n++}\t{d.AngleCorrection:F2}\t{d.Rotation}\t{at.W}x{at.H}\t{line}"); } } return 0; } // the pictures of what stays a thing
        if (args.Length > 1) foreach (var a in all) Console.WriteLine($"{a.style.Element,-10}{a.style.Form,-6} #{a.style.Rgb:X6} {a.s.Length:F0}x{a.s.Width:F0} {a.id}");
        ShotStyle Named(string id, int slot = 0, int rgb = 0xFF0000, float l = 6, float w = 6) => ShotStyle.Of(id, new SpriteStats { Length = l, Width = w, Rgb = rgb, Saturation = 1, Value = 1 }, slot);
        Check("fire", Named("Red Fireball").Element == Element.Fire && Named("Molten Rock").Element == Element.Fire); Check("ice", Named("Ice Shard").Element == Element.Ice && Named("Ice Shard").Form == Form.Shard);
        Check("a dark fire slash is a fire slash", Named("Dark Fire Slash").Element == Element.Fire && Named("Dark Fire Slash").Form == Form.Slash);
        Check("swords and daggers cut whatever the name", Named("Green Thing Shot", 2).Form == Form.Slash || Named("Green Bolt", 1).Form == Form.Slash); Check("a plain blade is steel", Named("Steel Slash", 1).Element == Element.Steel);
        Check("a wand's bolt is arcane and keeps its colour", Named("Wand Bolt", 8, 0x20FF40, 8, 3).Element == Element.Arcane && Named("Wand Bolt", 8, 0x20FF40, 8, 3).Form == Form.Bolt && Named("Wand Bolt", 8, 0x20FF40).Rgb == 0x20FF40);
        Check("grown words", Named("Iceblast Missile").Element == Element.Ice && Named("Wildfire").Element == Element.Fire && Named("Red Wave").Element == Element.Arcane); Check("a fairy's blast is magic, not a thing", Named("Cyan Fairy Blast").Form != Form.Thing); Check("a card stays a card", Named("Playing Card").Form == Form.Thing); Check("words", string.Join(" ", ShotStyle.Words("RedFireball 2Shot")) == "red fireball shot");
        var red = new uint[64]; for (int x = 1; x < 7; x++) { red[3 * 8 + x] = 0xFFC01010; red[4 * 8 + x] = 0xFF300000; } var m = ShotStyle.Measure(red, 8, 8, 0); Check("measures", m.Length == 6 && m.Width == 2 && (m.Rgb >> 16) == 255 && (m.Rgb & 255) < 40, $"{m.Length}x{m.Width} {m.Rgb:X6}");
        Check("no kind is left without a colour", all.All(a => Math.Max(a.style.Rgb >> 16 & 255, Math.Max(a.style.Rgb >> 8 & 255, a.style.Rgb & 255)) >= 60));
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }
}
