using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RotfReborn.Data
{
    /// <summary>One image set (AssetLibrary) or set of characters (AnimatedChars) by the name the XML uses.</summary>
    public sealed class Sheet
    {
        public string Name, File, MaskFile; public int CellW, CellH, BlockW, BlockH, FirstDir; public bool Animated;
        /// <summary>The cells' picture; of an animated sheet the drawn out frames.</summary>
        public Pixels Picture;
        /// <summary>Null for a plain sheet.</summary>
        public CharSheet Chars;
        public int Across => Picture.W / CellW;
        public int Count => Animated ? Chars.Count : Across * (Picture.H / CellH);

        /// <summary>Where cell index of a plain sheet starts; false when there is none (the AIR client throws).</summary>
        public bool Cell(int index, out int x, out int y)
        {
            x = y = 0; if (Animated || index < 0 || index >= Count) return false;
            x = index % Across * CellW; y = index / Across * CellH; return true;
        }
    }

    /// <summary>All sheets of sheets.json, in memory. Plain C#, made on a worker thread. A plain and an animated sheet may share a name.</summary>
    public sealed class Sheets
    {
        public readonly Dictionary<string, Sheet> Plain = new Dictionary<string, Sheet>(), Animated = new Dictionary<string, Sheet>();
        public readonly List<string> Errors = new List<string>();
        public Sheet Find(string name) => name != null && Plain.TryGetValue(name, out var s) ? s : null;
        public Sheet FindAnimated(string name) => name != null && Animated.TryGetValue(name, out var s) ? s : null;

        /// <summary>read gives a file of StreamingAssets by its path. step is told each picture done.</summary>
        public static Sheets Load(Func<string, byte[]> read, Action step = null)
        {
            var all = new Sheets(); var list = Parse(System.Text.Encoding.UTF8.GetString(read("Sheets/sheets.json")));
            var files = new HashSet<string>(); foreach (var s in list) { files.Add(s.File); if (s.MaskFile != null) files.Add(s.MaskFile); }
            var pictures = new Dictionary<string, Pixels>();
            Parallel.ForEach(files, f =>
            {
                Pixels p = null; string error = null;
                try { p = Pixels.FromPng(read(f)); if (p == null) error = f + ": not a PNG this reads"; } catch (Exception e) { error = f + ": " + e.Message; }
                lock (pictures) { pictures[f] = p; if (error != null) all.Errors.Add(error); }
                step?.Invoke();
            });
            Parallel.ForEach(list, s =>
            {
                s.Picture = pictures[s.File]; if (s.Picture == null || !s.Animated) return;
                s.Chars = new CharSheet(s.Picture, s.MaskFile == null ? null : pictures[s.MaskFile], s.CellW, s.CellH, s.BlockW, s.BlockH, s.FirstDir);
                s.Picture = s.Chars.Picture;
            });
            foreach (var s in list) if (s.Picture != null) (s.Animated ? all.Animated : all.Plain)[s.Name] = s;
            all.Plain["invisible"] = new Sheet { Name = "invisible", File = "invisible", CellW = 8, CellH = 8, Picture = new Pixels(8, 8) };
            return all;
        }

        // sheets.json is a flat list of flat objects, written by tools/make_sheets.py
        private static List<Sheet> Parse(string json)
        {
            var list = new List<Sheet>();
            foreach (Match o in Regex.Matches(json, @"\{[^{}]*\}"))
            {
                var v = new Dictionary<string, string>();
                foreach (Match m in Regex.Matches(o.Value, "\"(\\w+)\"\\s*:\\s*(?:\"([^\"]*)\"|([-\\d.]+)|null)"))
                    if (m.Groups[2].Success) v[m.Groups[1].Value] = m.Groups[2].Value; else if (m.Groups[3].Success) v[m.Groups[1].Value] = m.Groups[3].Value;
                int I(string k) => v.TryGetValue(k, out var t) ? int.Parse(t) : 0;
                list.Add(new Sheet { Name = v["name"], File = v["file"], MaskFile = v.TryGetValue("mask", out var mask) ? mask : null, CellW = I("cellW"), CellH = I("cellH"), Animated = v["kind"] == "animated", BlockW = I("sheetW"), BlockH = I("sheetH"), FirstDir = I("facing") });
            }
            return list;
        }

        /// <summary>The picture of a def as pixels: which picture and where in it. Characters show how they stand facing right (or down), as TextureDataConcrete.</summary>
        public bool Locate(TextureDef t, out Pixels picture, out CharSheet.Frame at)
        {
            picture = null; at = default; if (t?.Sheet == null) return false;
            if (t.Animated)
            {
                var a = FindAnimated(t.Sheet); int f = a == null ? -1 : a.Chars.Find(t.Index, 0, CharSheet.Stand, 0);
                if (f < 0) return false;
                picture = a.Picture; at = a.Chars.Frames[f]; return true;
            }
            var s = Find(t.Sheet); if (s == null || !s.Cell(t.Index, out int x, out int y)) return false;
            picture = s.Picture; at = new CharSheet.Frame { X = x, Y = y, W = s.CellW, H = s.CellH }; return true;
        }
    }
}
