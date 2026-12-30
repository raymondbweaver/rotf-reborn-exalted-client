using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RotfReborn;
using RotfReborn.Data;
using RotfReborn.Protocol;

// The game XML and sheets as the client loads them, against the AIR client's rules and everything the two captures show.
// dotnet run --project tests/Data.Tests [folder that has _local] [folder for lists]
// The lists are for RotfReborn.exe -contactsheet out.png list.txt (names of real players: keep them out of the repository).
static class Program
{
    static int failed; static string listTo;
    static void Check(string name, bool ok, string more = "") { if (!ok) failed++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name} {more}"); }
    static Library lib; static Sheets sheets;

    static int Main(string[] args)
    {
        string assets = Path.Combine(Up("client"), "client", "Assets", "StreamingAssets");
        byte[] Read(string f) => System.IO.File.ReadAllBytes(Path.Combine(assets, f));
        var clock = Stopwatch.StartNew(); lib = Library.Load(n => Read("Data/" + n + ".xml")); long xml = clock.ElapsedMilliseconds;
        sheets = Sheets.Load(Read); Console.WriteLine($"XML {xml} ms, sheets {clock.ElapsedMilliseconds - xml} ms; {lib.Objects.Count} objects, {lib.Grounds.Count} tiles, {lib.Skins.Count} skins, {lib.SkillNodes.Count} skill nodes, {sheets.Plain.Values.Concat(sheets.Animated.Values).Select(s => s.Picture).Distinct().Sum(p => (long)p.P.Length) / 1000000.0:0.0} M pixels");
        Check("every file read", lib.Errors.Count == 0 && sheets.Errors.Count == 0, string.Join("; ", lib.Errors.Concat(sheets.Errors)));

        Rules(); Defs(); Frames(Read); Dyes(); Animations(); Models(Read); AllPictures();
        string root = args.Length > 0 ? args[0] : Up("_local"); listTo = args.Length > 1 ? args[1] : null;
        foreach (string f in Directory.GetFiles(Path.Combine(root, "_local"), "*.frames")) Capture(f);
        Console.WriteLine(failed == 0 ? "ALL PASS" : failed + " FAILED"); return failed;
    }

    static string Up(string folder) { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !Directory.Exists(Path.Combine(d.FullName, folder))) d = d.Parent; return d?.FullName ?? throw new Exception("No " + folder + " folder; pass the root"); }

    static void Rules()
    {
        Check("numbers as Flash reads them", Xml.ToInt("0x4dfd") == 0x4dfd && Xml.ToInt(" 12.9 ") == 12 && Xml.ToInt("-1.5") == -1 && Xml.ToInt("") == 0 && Xml.ToInt("abc") == 0 && Xml.ToInt("0xFFFFFFFF") == -1 && Xml.ToInt("4278190080") == unchecked((int)0xFF000000));
        var o = DefReader.Object(XElement.Parse(@"<Object type='0x10' id='T'><Class>Character</Class><Size>80</Size><Size>90</Size><AngleCorrection>1</AngleCorrection>
            <Texture><File>lofiObj</File><Index>0x1f</Index></Texture><AltTexture id='2'><AnimatedTexture><File>chars8x8rLow1</File><Index>3</Index></AnimatedTexture></AltTexture>
            <Projectile id='1'><ObjectId>B</ObjectId><Speed>95.5</Speed><LifetimeMS>1000</LifetimeMS><Damage>12</Damage><ConditionEffect duration='1'>Slowed</ConditionEffect><ConditionEffect>Armor Broken</ConditionEffect>
            <SpeedProfile><Point t='0.5' m='1'/><Point t='1' m='3'/></SpeedProfile></Projectile></Object>"));
        Check("object fields", o.Type == 16 && o.Name == "T" && o.MinSize == 0 && Math.Abs(o.AngleCorrection - Math.PI / 4) < 1e-6 && o.Sheet == "lofiObj" && o.SheetIndex == 31 && o.Texture.AltOrSelf(2).Animated && o.Texture.AltOrSelf(1) == null && o.HitSound == "monster/default_hit" && o.SlotType == -1 && o.Tier == -1);
        var p = o.Projectiles[1];
        Check("projectile fields", p.Speed == 95 && p.MinDamage == 12 && p.MaxDamage == 12 && p.Size == -1 && p.Magnitude == 3 && p.Frequency == 1 && p.Effects.SequenceEqual(new[] { 4, 27 }));
        // speed 1 for the first half, then rising to 3: 0.5 + 0.5 * 2 at the end
        Check("speed profile", Math.Abs(p.Progress(0.25) - 0.25) < 1e-9 && Math.Abs(p.Progress(1) - 1.5) < 1e-9 && Math.Abs(p.Progress(0.75) - (0.5 + 0.25 * 1.5)) < 1e-9);
        Check("easing", Enumerable.Range(0, 13).All(e => Math.Abs(ProjectileDef.Ease(e, 0)) < 1e-9 && Math.Abs(ProjectileDef.Ease(e, 1) - 1) < 1e-9));
    }

    static void Defs()
    {
        var w = lib.ObjectsById["Wizard"];
        Check("classes", lib.Classes.Count == 14 && lib.Classes.Contains(w) && w.IsPlayer && w.SlotTypes.Length >= 4 && w.Sheet == "players", string.Join(", ", lib.Classes.Select(c => c.Id)));
        Check("a later file wins", lib.Objects.Values.All(d => lib.Objects[d.Type] == d) && lib.Hexable.Count > 0, lib.Hexable.Count + " hexable");
        Check("every skin has its character", lib.Skins.All(s => s.Object != null && sheets.FindAnimated(s.Sheet)?.Count > s.SheetIndex));
        Console.WriteLine($"      skins of a class this game lacks: {lib.Skins.Count(s => !lib.Objects.ContainsKey(s.ClassType))}");
        Check("skill tree", lib.SkillNodes.Any(n => n.IsMain && n.MainBoosts.Count > 0) && lib.SkillNodes.All(n => n.Id > 0));
        Check("portals, sets, regions, particles", lib.DungeonPortals.Count > 0 && lib.EquipmentSets.Count > 0 && lib.Regions.Count > 0 && lib.Particles.Count > 0, $"{lib.DungeonPortals.Count}, {lib.EquipmentSets.Count}, {lib.Regions.Count}, {lib.Particles.Count}");
        var staff = lib.Objects.Values.First(d => d.IsItem && d.SlotType == w.SlotTypes[0]);
        Check("usable by", lib.UsableBy(staff).Contains(w));
    }

    static void Frames(Func<string, byte[]> read)
    {
        // Every frame of every character against the word for word port, pictures and masks
        int frames = 0, wrong = 0; string first = null;
        foreach (var s in sheets.Animated.Values)
        {
            foreach (bool mask in new[] { false, true })
            {
                if (mask && s.MaskFile == null) continue;
                var file = Pixels.FromPng(read(mask ? s.MaskFile : s.File)); int across = file.W / s.BlockW;
                var art = mask ? Pixels.FromPng(read(s.File)) : file;
                for (int c = 0; c < s.Count; c++)
                {
                    if (mask && !s.Chars.HasMask[c]) continue;
                    // which frames there are is always the picture's word, so masks are only compared where that agrees
                    var air = new AirChar(AirChar.Cut(file, c % across * s.BlockW, c / across * s.BlockH, s.BlockW, s.BlockH), s.CellW, s.CellH, s.FirstDir);
                    for (int a = 0; a < 16; a++)
                        for (int action = 0; action < 3; action++)
                            for (int half = 0; half < 2; half++)
                            {
                                double angle = -Math.PI + a * Math.PI / 8 + 0.01, phase = half * 0.6; frames++;
                                var f = s.Chars.Frames[s.Chars.Find(c, angle, action, phase)]; var want = air.FromAngle(angle, action, phase);
                                if (mask && (action != 0 || want.W != f.W)) continue;
                                var got = AirChar.Cut(mask ? s.Chars.Mask : s.Picture, f.X, f.Y, f.W, f.H);
                                if (want.W != got.W || !want.P.SequenceEqual(got.P)) { wrong++; first ??= $"{s.Name} {c} angle {angle:0.00} action {action} phase {phase} mask {mask}"; }
                            }
                }
            }
        }
        Check("character frames as AnimatedChar makes them", wrong == 0, $"{frames} frames, {wrong} wrong {first}");
        Check("every sheet can be a texture", sheets.Plain.Values.Concat(sheets.Animated.Values).All(x => x.Picture.W > 0 && x.Picture.H > 0 && x.Picture.W <= 16384 && x.Picture.H <= 16384), "without a character: " + string.Join(", ", sheets.Animated.Values.Where(x => x.Count == 0).Select(x => x.Name)));
        var chars = sheets.FindAnimated("players").Chars;
        Check("facing", chars.Find(0, 0.1, 0, 0) == chars.FindDir(0, CharSheet.Right, 0, 0) && chars.Find(0, Math.PI, 0, 0) == chars.FindDir(0, CharSheet.Left, 0, 0) && chars.Find(0, -3 * Math.PI + 0.1, 0, 0) == chars.FindDir(0, CharSheet.Left, 0, 0)
            && chars.Find(0, Math.PI / 2, 0, 0) == chars.FindDir(0, CharSheet.Down, 0, 0) && chars.Find(0, -Math.PI / 2, 0, 0) == chars.FindDir(0, CharSheet.Up, 0, 0) && chars.Find(99999, 0, 0, 0) == -1);
        long before = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 10000; i++) chars.Find(i % 14, i * 0.01, i % 3, 0.5);
        Check("no garbage in a lookup", GC.GetAllocatedBytesForCurrentThread() == before);
    }

    static void Dyes()
    {
        var art = new Pixels(2, 1); art.P[0] = 0xFF010203; art.P[1] = 0; var mask = new Pixels(2, 1); mask.P[0] = 0xFF0000FF; mask.P[1] = 0xFF008000; // full red, half green
        var to = new Pixels(10, 5);
        DyeMixer.Draw(art, 0, 0, 2, 1, mask, 0, 0, DyeMixer.Find(sheets, 0x01FF8040), DyeMixer.Find(sheets, 0x01FFFFFF), to, 0, 0);
        Check("plain dyes", to.P[0] == 0xFF4080FF && to.P[5] == 0xFF808080);
        DyeMixer.Draw(art, 0, 0, 2, 1, mask, 0, 0, default, default, to, 0, 0); Check("no dye leaves the picture", to.P[0] == 0xFF010203 && to.P[5] == 0);
        var cloth = DyeMixer.Find(sheets, 0x04000002); var t = sheets.Find("textile4x4"); t.Cell(2, out int x, out int y);
        DyeMixer.Draw(art, 0, 0, 2, 1, mask, 0, 0, cloth, default, to, 0, 0);
        Check("cloth repeats every 4 of 5 pixels", to.P[0] == (t.Picture.At(x, y) | 0xFF000000) && to.P[4] == to.P[0] && to.P[1] == (t.Picture.At(x + 1, y) | 0xFF000000));
        var bad = lib.Objects.Values.Where(d => d.Tex1 != 0 && DyeMixer.Find(sheets, d.Tex1).Picture == null || d.Tex2 != 0 && DyeMixer.Find(sheets, d.Tex2).Picture == null).Select(d => d.Id).ToList();
        Check("every dye of the XML exists", bad.Count == 0, string.Join(", ", bad));
    }

    static void Animations()
    {
        TextureDef A = new TextureDef { Index = 1 }, B = new TextureDef { Index = 2 };
        var run = new ObjectAnimation(new[] { new AnimationDef { Period = 1000, Sync = true, Times = new[] { 100, 200 }, Frames = new[] { A, B } } });
        Check("synced animation", run.At(5000, out _) == null && run.At(5050, out _) == A && run.At(5150, out _) == B && run.At(5350, out _) == null && run.At(6010, out _) == A);
        var death = new ObjectAnimation(new[] { new AnimationDef { Period = 1000, Sync = true, Times = new[] { 100, 200 }, Frames = new[] { A, B } } }); death.AtDeath(5050, out _); death.AtDeath(5150, out _);
        Check("death stays on its last frame", death.AtDeath(5900, out _) == B);
    }

    static void Models(Func<string, byte[]> read)
    {
        var bad = new List<string>();
        foreach (var m in DataFiles.Models) { var d = ObjModel.Parse(m.Key, System.Text.Encoding.UTF8.GetString(read("Models/" + m.Value + ".obj"))); if (d.Faces.Length == 0 || d.Faces.Any(f => f.Count < 3 || f.Corners.Any(float.IsNaN))) bad.Add(m.Key); }
        Check("models", bad.Count == 0, DataFiles.Models.Count + " read " + string.Join(", ", bad));
        var gone = lib.Objects.Values.Where(d => d.Model != null && !DataFiles.Models.ContainsKey(d.Model)).Select(d => d.Model).Distinct().ToList();
        Console.WriteLine("      models the XML names that the AIR client lacks too: " + (gone.Count == 0 ? "none" : string.Join(", ", gone)));
    }

    static IEnumerable<TextureDef> Every(TextureDef t)
    {
        if (t == null) yield break;
        if (t.Random != null) foreach (var r in t.Random) foreach (var x in Every(r)) yield return x; else if (t.Sheet != null) yield return t;
        if (t.Alt != null) foreach (var a in t.Alt.Values) foreach (var x in Every(a)) yield return x;
    }

    static IEnumerable<TextureDef> Every(ObjectDef d) => Every(d.Texture).Concat(Every(d.Top)).Concat(Every(d.Portrait)).Concat((d.Animations ?? new AnimationDef[0]).Concat(d.DeathAnimations ?? new AnimationDef[0]).SelectMany(a => a.Frames).SelectMany(Every));
    static bool Exists(TextureDef t) => sheets.Locate(t, out _, out _) && (t.MaskSheet == null || sheets.Find(t.MaskSheet)?.Cell(t.MaskIndex, out _, out _) == true);
    static string Say(TextureDef t) => $"{t.Sheet}:0x{t.Index:x}{(t.Animated ? " (character)" : "")}{(t.MaskSheet != null ? " mask " + t.MaskSheet + ":" + t.MaskIndex : "")}";

    // Whole libraries: what is missing here the AIR client cannot show either, so this only lists
    static void AllPictures()
    {
        var o = lib.Objects.Values.SelectMany(d => Every(d).Where(t => !Exists(t)).Select(t => $"{d.Id} {Say(t)}")).Distinct().ToList();
        var g = lib.Grounds.Values.SelectMany(d => new[] { d.Texture, d.Top, d.Edge, d.Corner, d.InnerCorner }.SelectMany(Every).Where(t => !Exists(t)).Select(t => $"{d.Id} {Say(t)}")).Distinct().ToList();
        Console.WriteLine($"      pictures that do not exist, of all the XML: {o.Count} of objects, {g.Count} of tiles"); foreach (string s in o.Concat(g).Take(40)) Console.WriteLine("        " + s);
    }

    static void Capture(string file)
    {
        var objects = new SortedSet<int>(); var tiles = new SortedSet<int>(); var items = new SortedSet<int>(); var looks = new HashSet<(int type, int alt)>(); var dyes = new SortedSet<int>(); var skins = new SortedSet<int>(); var shots = new HashSet<(int, int)>();
        var types = new Dictionary<int, int>();
        var people = new Dictionary<int, (string name, int skin, int tex1, int tex2)>();
        void Stats(int id, StatValue[] stats)
        {
            people.TryGetValue(id, out var who);
            foreach (var v in stats) { if (v.Type == StatType.Name) who.name = v.Text; else if (v.Type == StatType.Texture) who.skin = v.Int; else if (v.Type == StatType.Tex1) who.tex1 = v.Int; else if (v.Type == StatType.Tex2) who.tex2 = v.Int; }
            people[id] = who;
            types.TryGetValue(id, out int type); lib.Objects.TryGetValue(type, out var d);
            foreach (var v in stats)
            {
                if (v.Type >= StatType.Inventory0 && v.Type < StatType.Inventory0 + 12 || v.Type >= StatType.Backpack0 && v.Type < StatType.Backpack0 + 8) { if (v.Int > 0) items.Add(v.Int); }
                else if (v.Type == StatType.Tex1 || v.Type == StatType.Tex2) { if (v.Int != 0) dyes.Add(v.Int); }
                else if (v.Type == StatType.AltTexture) looks.Add((type, v.Int));
                else if (v.Type == StatType.Texture && d != null && d.IsPlayer) { if (v.Int > 0) skins.Add(v.Int); }
                else if (v.Type == StatType.MerchandiseType && v.Int > 0) items.Add(v.Int);
            }
        }
        var r = new BinaryReader(System.IO.File.OpenRead(file));
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            r.ReadInt32(); r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32());
            var p = dir == 'S' ? PacketFactory.Incoming(f[0]) : null; if (p == null) continue;
            p.Read(new WireReader(f, 1, f.Length - 1));
            if (p is Update u)
            {
                foreach (var t in u.Tiles) tiles.Add(t.Type);
                foreach (var n in u.NewObjects) { objects.Add(n.ObjectType); types[n.Status.ObjectId] = n.ObjectType; Stats(n.Status.ObjectId, n.Status.Stats); }
            }
            else if (p is NewTick k) foreach (var s in k.Statuses) Stats(s.ObjectId, s.Stats);
        }
        string name = Path.GetFileName(file);
        void Sure(string what, IEnumerable<int> all, Func<int, string> fault) { var l = all.Select(t => (t, why: fault(t))).Where(x => x.why != null).ToList(); Check($"{name}: {all.Count()} {what}", l.Count == 0, string.Join("; ", l.Select(x => $"0x{x.t:x} {x.why}"))); }
        string Object(int t)
        {
            if (!lib.Objects.TryGetValue(t, out var d)) return "no def";
            var bad = Every(d).Where(x => !Exists(x)).ToList(); if (bad.Count > 0) return d.Id + " " + Say(bad[0]);
            if (!Every(d.Texture).Any()) return d.Id + " has no picture";
            return d.Model != null && !DataFiles.Models.ContainsKey(d.Model) ? d.Id + " model " + d.Model : null;
        }
        Sure("object types", objects, Object); Sure("items", items, Object);
        Sure("tile types", tiles, t => !lib.Grounds.TryGetValue(t, out var g) ? "no def" : new[] { g.Texture, g.Top, g.Edge, g.Corner, g.InnerCorner }.SelectMany(Every).Where(x => !Exists(x)).Select(x => g.Id + " " + Say(x)).FirstOrDefault() ?? (Every(g.Texture).Any() ? null : g.Id + " has no picture"));
        Sure("dyes", dyes, t => DyeMixer.Find(sheets, t).Picture == null ? "no cloth" : null);
        Sure("skins", skins, t => !lib.Objects.TryGetValue(t, out var d) ? "no def" : !Every(d.Texture).All(Exists) ? d.Id : null);
        var alt = looks.Where(l => l.alt != 0 && lib.Objects.TryGetValue(l.type, out var d) && d.Texture.AltOrSelf(l.alt) == null).ToList();
        Check($"{name}: {looks.Count} alternative looks", alt.Count == 0, string.Join("; ", alt.Select(l => $"{lib.Objects[l.type].Id} {l.alt}")));
        if (listTo == null) return;
        var players = people.Where(p => types.TryGetValue(p.Key, out int t) && lib.Objects.TryGetValue(t, out var d) && d.IsPlayer).GroupBy(p => p.Value.name).Select(g => g.Last());
        System.IO.File.WriteAllLines(Path.Combine(listTo, name + ".txt"), players.Select(p => $"player\t{types[p.Key]} {p.Value.skin} {p.Value.tex1} {p.Value.tex2}\t{p.Value.name}")
            .Concat(tiles.Select(t => "tile\t" + t)).Concat(objects.Where(t => !lib.Objects[t].IsPlayer).Select(t => "object\t" + t)).Concat(items.Select(t => "item\t" + t)));
    }
}
