using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using RotfReborn; using RotfReborn.Data; using RotfReborn.World3D; using RotfReborn.WorldView; using UnityEngine;

// The bodies of all props, without Unity.
//   list: every kind that stands, with its form    draw out.png size columns above|first|both [snow] names or #Form or words:a,b ...
static class Program
{
    static Library lib; static Sheets sheets; static readonly Dictionary<Pixels, PixelSource.Sheet> sources = new Dictionary<Pixels, PixelSource.Sheet>();
    static Cell CellOf(ObjectDef d, int which, out int random)
    {
        random = 0; var t = d.Texture; if (t?.Random != null && t.Random.Length > 0) { random = which % t.Random.Length; t = t.Random[random]; } if (t == null || !sheets.Locate(t, out var pic, out var at)) return default;
        if (t.Animated) { var cs = sheets.FindAnimated(t.Sheet); int i = cs.Chars.FindDir(t.Index, CharSheet.Down, 0, 0); if (i < 0) i = cs.Chars.FindDir(t.Index, CharSheet.Right, 0, 0); if (i >= 0) at = cs.Chars.Frames[i]; }
        lock (sources) { if (!sources.TryGetValue(pic, out var s)) { var px = new Color32[pic.W * pic.H]; for (int y = 0; y < pic.H; y++) for (int x = 0; x < pic.W; x++) { uint c = pic.At(x, y); px[(pic.H - 1 - y) * pic.W + x] = new Color32((byte)c, (byte)(c >> 8), (byte)(c >> 16), (byte)(c >> 24)); } sources[pic] = s = new PixelSource.Sheet { Id = sources.Count + 1, W = pic.W, H = pic.H, Px = px }; } return new Cell(s, at.X, at.Y, at.W, at.H); }
    }
    static bool Stands(ObjectDef d) => d.Texture != null && !d.IsEnemy && !d.IsItem && !d.IsPlayer && d.Class != "Projectile" && d.Class != "Pet" && d.Class != "PetSkin" && d.Class != "Character" && d.Class != "PetAbility" && d.Class != "Skin" && d.Class != "Dye";
    static int Main(string[] a)
    {
        string root = a[0], assets = Path.Combine(root, "client/Assets/StreamingAssets"); byte[] Read(string p) => File.ReadAllBytes(Path.Combine(assets, p)); lib = Library.Load(n => Read("Data/" + n + ".xml")); sheets = Sheets.Load(Read);
        if (a[1] == "list") { foreach (var d in lib.Objects.Values.Where(Stands).OrderBy(d => d.Class).ThenBy(d => d.Id)) Console.WriteLine($"{PropStyle.Of(d)}\t{d.Class}\t{d.Id}\t{(d.Static ? "static" : "")}{(d.OccupySquare || d.FullOccupy ? " blocks" : "")}{(d.DrawOnGround ? " flat" : "")}{(d.Model != null ? " model " + d.Model : "")}\t{d.MinSize}-{d.MaxSize}\t{d.Texture.Random?.Length ?? 1}"); return 0; }
        if (a[1] == "draw") { Sheet(a); return 0; } if (a[1] == "walls") { Walls(a); return 0; } if (a[1] == "strewn") { Strewn(a); return 0; }
        return 1;
    }
    // strewn out.png size columns above|first [snow] near|far|kind...: what lies about, two variants of each
    static void Strewn(string[] a)
    {
        int size = int.Parse(a[3]), cols = int.Parse(a[4]); bool first = a[5] == "first", snow = a[6] == "snow"; var kinds = a.Skip(snow ? 7 : 6).SelectMany(k => k == "near" ? PropForms.Near : k == "wide" ? PropForms.Wide : k == "scenes" ? PropForms.Scenes.Select(q => q.Kind).ToArray() : k == "far" ? PropForms.Far : new[] { k }).SelectMany(k => k.EndsWith("*") ? Enumerable.Range(0, 6).Select(i => (k.TrimEnd((char)42), i)) : new[] { (k, 0), (k, 1) }).ToArray(); var page = new Lab.Page(cols * size, (kinds.Length + cols - 1) / cols * size); var log = new string[kinds.Length];
        Parallel.For(0, kinds.Length, i => { var m = new PropMaker(); PropForms.Strew(m, kinds[i].Item1, kinds[i].Item2, snow || kinds[i].Item1.Contains("snow")); float top = 0.02f, wide = 0.1f; foreach (var v in m.V) { top = Math.Max(top, v.P.y); wide = Math.Max(wide, Math.Max(Math.Abs(v.P.x), Math.Abs(v.P.z))); } log[i] = $"{kinds[i]}: {m.I.Count / 3} triangles, {top:0.00} high"; bool cold = snow || kinds[i].Item1.Contains("snow"); Lab.Draw(page, i % cols * size, i / cols * size, size, size, m.V, m.I, 0.3f, first ? 14 : 56, Math.Max(top * 1.3f, wide * 2.3f), top * 0.4f, cold ? new Vector3(.93f, .95f, .98f) : new Vector3(.55f, .47f, .36f)); });
        page.Save(a[2]); Console.WriteLine(string.Join("\n", log));
    }
    // walls out.png size columns above|first|plain|firstplain [snow] ids...: a small plan built of each
    static readonly string[] plan = { "#######..", "#.....#..", "#.....###", "##.....##", ".#.###..#", ".#.###...", "......#.." };
    static void Walls(string[] a)
    {
        int size = int.Parse(a[3]), cols = int.Parse(a[4]); bool first = a[5].StartsWith("first"), plain = a[5].EndsWith("plain"), snow = a[6] == "snow"; var ids = a.Skip(snow ? 7 : 6).ToArray(); int rows = (ids.Length + cols - 1) / cols; var page = new Lab.Page(cols * size, rows * size); var log = new string[ids.Length];
        Parallel.For(0, ids.Length, i =>
        {
            var d = lib.Objects.Values.First(o => o.Id == ids[i]); var side = new PropInk(CellOf(d, 0, out _)); Cell topCell = default; if (d.Top != null) { var t = d.Top.Random != null && d.Top.Random.Length > 0 ? d.Top.Random[0] : d.Top; if (sheets.Locate(t, out var pic, out var at)) { var holder = new ObjectDef { Texture = d.Top }; topCell = CellOf(holder, 0, out _); } } var top = topCell.Valid ? new PropInk(topCell) : null;
            var kind = WallStyle.Of(d.Id, side, out var part); if (d.Model != null && d.Model.StartsWith("Table")) kind = i % 2 == 0 ? WallKind.Parapet : WallKind.Table; var v = new List<PropVertex>(); var index = new List<int>(); int tiles = 0; bool At(int x, int y) => x >= 0 && y >= 0 && y < plan.Length && x < plan[0].Length && plan[y][x] == '#';
            for (int y = 0; y < plan.Length; y++) for (int x = 0; x < plan[0].Length; x++)
                {
                    if (!At(x, y)) continue; tiles++; int mask = (At(x, y + 1) ? 1 : 0) | (At(x - 1, y) ? 2 : 0) | (At(x, y - 1) ? 4 : 0) | (At(x + 1, y) ? 8 : 0) | (At(x - 1, y + 1) ? 16 : 0) | (At(x - 1, y - 1) ? 32 : 0) | (At(x + 1, y - 1) ? 64 : 0) | (At(x + 1, y + 1) ? 128 : 0); int hash = (x * 7 + y * 13) % 11;
                    bool line = (mask & 10) != 0 && (mask & 5) == 0; int slot = x % 5, hv = x / 5 * 2 + y + 1; var role = !line ? HousePart.None : slot == 2 ? HousePart.Door : slot == 4 ? HousePart.Chimney : slot == 1 ? HousePart.Shop : HousePart.Window; var m = new PropMaker(); PropWalls.Build(m, new WallSpec { House = line ? 1 + hv % 6 : 0, Role = role, Start = line && slot == 0, End = line && slot == 4, Mask = mask, Kind = kind, Part = part, Side = side, Top = top, Id = d.Id, Variant = hash % 3, Tall = first, Snowy = snow, Lamp = hash % 5 == 0, Post = (x + y) % 2 == 0, Plain = plain, Extra = line ? WallExtra.None : (WallExtra)((x * 3 + y * 5) % 8) }); int at = v.Count; foreach (var q in m.V) { var e = q; e.P += new Vector3(x - 4, 0, 3 - y); v.Add(e); } foreach (int k in m.I) index.Add(at + k);
                }
            log[i] = $"{d.Id}: {kind} {part} {index.Count / 3 / tiles} triangles a tile"; Lab.Draw(page, i % cols * size, i / cols * size, size, size, v, index, first ? 0.5f : 0, first ? 10 : 56, first ? 5.2f : 7.8f, first ? 1.2f : 0, snow ? new Vector3(.93f, .95f, .98f) : new Vector3(.55f, .47f, .36f), first ? -2 : 0);
        });
        page.Save(a[2]); Console.WriteLine(string.Join("\n", log));
    }
    static void Sheet(string[] a)
    {
        int size = int.Parse(a[3]), cols = int.Parse(a[4]); string view = a[5]; int from = 6; bool snow = a[6] == "snow"; if (snow) from++; var picks = new List<(ObjectDef d, int variant, PropForm? force)>(); var known = lib.Objects.Values.Where(d => d.Texture != null).ToList();
        foreach (string q in a.Skip(from)) { PropForm? force = null; string name = q; if (name[0] == '@') { int c0 = name.IndexOf(':'); force = Enum.Parse<PropForm>(name.Substring(1, c0 - 1)); name = name.Substring(c0 + 1); } int times = 1, star = force != null ? -1 : q.LastIndexOf('*'); if (star > 0 && int.TryParse(q.Substring(star + 1), out times)) name = q.Substring(0, star); else times = 1; if (force != null) star = -1; IEnumerable<ObjectDef> found = name[0] == '#' ? known.Where(d => Stands(d) && PropStyle.Of(d).ToString() == name.Substring(1)) : name.StartsWith("re:") ? known.Where(d => Stands(d) && System.Text.RegularExpressions.Regex.IsMatch(d.Id, name.Substring(3))) : known.Where(d => d.Id == name).Take(1); foreach (var d in found) for (int i = 0; i < times; i++) picks.Add((d, i, force)); }
        bool both = view == "both"; int n = picks.Count, rows = (n + cols - 1) / cols, high = both ? 2 : 1; var page = new Lab.Page(cols * size, rows * size * high); var log = new string[n]; var clock = System.Diagnostics.Stopwatch.StartNew();
        Parallel.For(0, n, i =>
        {
            var (d, variant, force) = picks[i]; var cell = CellOf(d, variant, out int which); if (!cell.Valid) { log[i] = d.Id + ": no picture"; return; } var form = force ?? PropStyle.Of(d.Id, d.Class, d.Class == "StarforceNPC" ? variant : which, out _); int seed = variant * 7919; foreach (char c in d.Id) seed = seed * 31 + c; var m = new PropMaker();
            var s = new PropSpec { Form = form, Id = d.Id, Ink = new PropInk(cell), R = new Rng(seed), Variant = variant % 5, Px = 0.001f * (d.MinSize + d.MaxSize) / 2, Blocks = d.OccupySquare || d.FullOccupy || d.EnemyOccupySquare }; Program2.Extra(s, snow); if (!PropForms.Build(m, s)) { log[i] = d.Id + ": " + form + " none"; return; }
            float top = 0.5f, wide = 0.5f; foreach (var v in m.V) { top = Math.Max(top, v.P.y); wide = Math.Max(wide, Math.Max(Math.Abs(v.P.x), Math.Abs(v.P.z))); } float show = Math.Max(top * 0.9f + 0.55f, wide * 2.5f); var v2 = new List<PropVertex>(); var i2 = new List<int>(); m.Coarse(v2, i2); log[i] = $"{d.Id}: {form} {m.I.Count / 3} triangles, coarse {i2.Count / 3}, {top:0.00} high";
            for (int k = 0; k < high; k++) { bool first = both ? k == 1 : view == "first"; Lab.Draw(page, i % cols * size, (i / cols * high + k) * size, size, size, m.V, m.I, first ? 0.35f : 0, first ? 6 : 56, first ? Math.Max(top * 1.15f, wide * 2.2f) : show, first ? top * 0.5f : top * 0.38f, snow ? new Vector3(.93f, .95f, .98f) : new Vector3(.55f, .47f, .36f)); }
        });
        page.Save(a[2]); Console.WriteLine(string.Join("\n", log)); Console.WriteLine($"{n} props, {clock.ElapsedMilliseconds} ms");
    }
}
static class Program2 { public static void Extra(PropSpec s, bool snow) { s.Snowy = snow; } }
