using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;

namespace RotfReborn.Data
{
    /// <summary>The sheets as textures, and every lookup of a picture in them.</summary>
    public sealed class SpriteStore : ISprites
    {
        private readonly Task<Sheets> loading; private readonly Func<string, byte[]> read;
        private Sheets sheets; private List<Entry> entries; private int made; internal Sheets All => sheets;
        private readonly Dictionary<string, Entry> plain = new Dictionary<string, Entry>(), animated = new Dictionary<string, Entry>();
        private readonly Dictionary<Pixels, Texture2D> textures = new Dictionary<Pixels, Texture2D>();
        private readonly Dictionary<Texture2D, Pixels> pixels = new Dictionary<Texture2D, Pixels>();
        private readonly Dictionary<string, ModelDef> shapes = new Dictionary<string, ModelDef>();
        private readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        private readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();

        /// <summary>A sheet with one ready made SpriteRef per cell or character frame.</summary>
        private sealed class Entry { public Sheet Sheet; public SpriteRef[] Refs; }

        public SpriteStore(Task<Sheets> loading, Func<string, byte[]> read) { this.loading = loading; this.read = read; }

        /// <summary>Share of the textures made (0..1).</summary>
        public float Made => entries == null || entries.Count == 0 ? 0 : (float)made / entries.Count;

        /// <summary>Makes textures for up to ms milliseconds; true when all are there.</summary>
        public bool MakeSome(int ms)
        {
            Open(); var clock = System.Diagnostics.Stopwatch.StartNew();
            while (made < entries.Count && clock.ElapsedMilliseconds < ms) Make(entries[made++]);
            return made >= entries.Count;
        }

        private void Open()
        {
            if (sheets != null) return;
            var s = loading.Result; entries = new List<Entry>(); // waits when it is not done yet
            foreach (var x in s.Plain.Values) entries.Add(plain[x.Name] = new Entry { Sheet = x });
            foreach (var x in s.Animated.Values) entries.Add(animated[x.Name] = new Entry { Sheet = x });
            sheets = s;
        }

        private Entry Find(Dictionary<string, Entry> among, string name)
        {
            if (name == null) return null;
            if (sheets == null) Open();
            if (!among.TryGetValue(name, out var e)) return null;
            if (e.Refs == null) Make(e);
            return e;
        }

        private void Make(Entry e)
        {
            if (e.Refs != null) return;
            var s = e.Sheet; var tex = TextureOf(s.Picture, s.Name);
            if (s.Animated)
            {
                var mask = s.Chars.Mask != null ? TextureOf(s.Chars.Mask, s.Name + " mask") : null;
                e.Refs = new SpriteRef[s.Chars.Frames.Length];
                int perChar = s.Chars.Count == 0 ? 1 : e.Refs.Length / s.Chars.Count;
                for (int i = 0; i < e.Refs.Length; i++)
                {
                    var f = s.Chars.Frames[i]; e.Refs[i] = Ref(tex, s.Picture, f.X, f.Y, f.W, f.H);
                    if (mask != null && s.Chars.HasMask[i / perChar]) { e.Refs[i].Mask = mask; e.Refs[i].MaskUv = e.Refs[i].Uv; }
                }
            }
            else
            {
                e.Refs = new SpriteRef[s.Count];
                for (int i = 0; i < e.Refs.Length; i++) { s.Cell(i, out int x, out int y); e.Refs[i] = Ref(tex, s.Picture, x, y, s.CellW, s.CellH); }
            }
        }

        private static SpriteRef Ref(Texture2D t, Pixels p, int x, int y, int w, int h) =>
            new SpriteRef { Texture = t, Uv = new Rect((float)x / p.W, 1 - (float)(y + h) / p.H, (float)w / p.W, (float)h / p.H), Width = w, Height = h };

        private Texture2D TextureOf(Pixels p, string name)
        {
            if (textures.TryGetValue(p, out var t)) return t;
            t = NewTexture(p.W, p.H, name); Fill(t, p); t.Apply(false); // stays readable: the world part bakes outlines and glows from it
            textures[p] = t; pixels[t] = p; return t;
        }

        private static Texture2D NewTexture(int w, int h, string name) =>
            new Texture2D(w, h, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };

        // Unity keeps the bottom row first
        private static void Fill(Texture2D t, Pixels p)
        {
            var to = t.GetPixelData<uint>(0);
            for (int y = 0; y < p.H; y++) NativeArray<uint>.Copy(p.P, y * p.W, to, (p.H - 1 - y) * p.W, p.W);
        }

        public SpriteRef Get(string sheet, int index)
        {
            var e = Find(plain, sheet);
            return e != null && index >= 0 && index < e.Refs.Length ? e.Refs[index] : default;
        }

        public SpriteRef Of(ObjectDef def, int seed = 0) => def == null ? default : Of(def.Texture, seed);

        public SpriteRef Of(TextureDef t, int seed = 0)
        {
            if (t == null) return default;
            t = t.Pick(seed);
            var r = t.Animated ? Character(t.Sheet, t.Index, 0, CharAction.Stand, 0, out _) : Get(t.Sheet, t.Index);
            if (t.MaskSheet != null) { var m = Get(t.MaskSheet, t.MaskIndex); r.Mask = m.Texture; r.MaskUv = m.Uv; }
            return r;
        }

        public SpriteRef Character(string sheet, int index, float facing, CharAction action, float phase, out bool flip)
        {
            flip = false;
            var e = Find(animated, sheet); if (e == null) return default;
            int i = e.Sheet.Chars.Find(index, facing, (int)action, phase);
            return i < 0 ? default : e.Refs[i];
        }

        public SpriteRef Character(string sheet, int index, float facing, CharAction action, float phase, int tex1, int tex2) =>
            Dye(Character(sheet, index, facing, action, phase, out _), tex1, tex2);

        public bool HasCharacter(string sheet, int index) { var e = Find(animated, sheet); return e != null && index >= 0 && index < e.Sheet.Chars.Count; }

        // Where a SpriteRef lies in its picture, the top row first
        private static void Place(Rect uv, Pixels p, out int x, out int y, out int w, out int h)
        {
            x = Mathf.RoundToInt(uv.x * p.W); w = Mathf.RoundToInt(uv.width * p.W); h = Mathf.RoundToInt(uv.height * p.H);
            y = p.H - Mathf.RoundToInt(uv.y * p.H) - h;
        }

        // ---- dyes: each dyed frame is made once and kept on a page of 512 x 512; the oldest page is used again when there are many

        private readonly struct Key : IEquatable<Key>
        {
            private readonly Texture2D texture, mask; private readonly float x, y, mx, my; private readonly int tex1, tex2;
            public Key(in SpriteRef s, int tex1, int tex2) { texture = s.Texture; mask = s.Mask; x = s.Uv.x; y = s.Uv.y; mx = s.MaskUv.x; my = s.MaskUv.y; this.tex1 = tex1; this.tex2 = tex2; }
            public bool Equals(Key o) => ReferenceEquals(texture, o.texture) && ReferenceEquals(mask, o.mask) && x == o.x && y == o.y && mx == o.mx && my == o.my && tex1 == o.tex1 && tex2 == o.tex2;
            public override bool Equals(object o) => o is Key k && Equals(k);
            public override int GetHashCode() { unchecked { return ((((texture.GetHashCode() * 31 + x.GetHashCode()) * 31 + y.GetHashCode()) * 31 + mx.GetHashCode()) * 31 + tex1) * 31 + tex2; } }
        }

        private sealed class Page { public Texture2D Texture; public readonly Pixels Pixels = new Pixels(PageSize, PageSize); public readonly List<Key> Keys = new List<Key>(); public int X, Y, RowH; }

        private const int PageSize = 512, MaxPages = 48;
        private readonly Dictionary<Key, SpriteRef> dyed = new Dictionary<Key, SpriteRef>();
        private readonly Dictionary<int, DyeMixer.Cloth> cloths = new Dictionary<int, DyeMixer.Cloth>();
        private readonly List<Page> pages = new List<Page>(); private int page = -1;

        public SpriteRef Dye(SpriteRef s, int tex1, int tex2)
        {
            if (s.Mask == null || s.Texture == null || tex1 == 0 && tex2 == 0) return s;
            var key = new Key(s, tex1, tex2);
            if (dyed.TryGetValue(key, out var r)) return r;
            if (!pixels.TryGetValue(s.Texture, out var from) || !pixels.TryGetValue(s.Mask, out var mask)) return s;
            Place(s.Uv, from, out int x, out int y, out int w, out int h); Place(s.MaskUv, mask, out int mx, out int my, out _, out _);
            int dw = w * DyeMixer.Scale, dh = h * DyeMixer.Scale;
            if (dw > PageSize || dh > PageSize) return s;
            var p = Room(dw, dh);
            DyeMixer.Draw(from, x, y, w, h, mask, mx, my, ClothOf(tex1), ClothOf(tex2), p.Pixels, p.X, p.Y);
            var to = p.Texture.GetPixelData<uint>(0);
            for (int j = p.Y; j < p.Y + dh; j++) NativeArray<uint>.Copy(p.Pixels.P, j * PageSize + p.X, to, (PageSize - 1 - j) * PageSize + p.X, dw);
            p.Texture.Apply(false);
            r = Ref(p.Texture, p.Pixels, p.X, p.Y, dw, dh); r.Width = w; r.Height = h;
            p.X += dw + 1; p.RowH = Math.Max(p.RowH, dh);
            p.Keys.Add(key); dyed[key] = r; return r;
        }

        private DyeMixer.Cloth ClothOf(int id)
        {
            if (id == 0) return default;
            if (!cloths.TryGetValue(id, out var c)) cloths[id] = c = DyeMixer.Find(sheets, id);
            return c;
        }

        private Page Room(int w, int h)
        {
            if (page >= 0)
            {
                var p = pages[page];
                if (p.X + w > PageSize) { p.X = 0; p.Y += p.RowH + 1; p.RowH = 0; }
                if (p.Y + h <= PageSize) return p;
            }
            if (pages.Count < MaxPages)
            {
                var t = NewTexture(PageSize, PageSize, "dyed " + pages.Count);
                pages.Add(new Page { Texture = t }); pixels[t] = pages[pages.Count - 1].Pixels; page = pages.Count - 1;
                Fill(t, pages[page].Pixels); return pages[page];
            }
            page = (page + 1) % pages.Count; var old = pages[page];
            foreach (var k in old.Keys) dyed.Remove(k);
            old.Keys.Clear(); old.X = old.Y = old.RowH = 0; Array.Clear(old.Pixels.P, 0, old.Pixels.P.Length); Fill(old.Texture, old.Pixels);
            return old;
        }

        // ---- other things made of a picture

        private readonly Dictionary<Key, int> commonColors = new Dictionary<Key, int>();
        private readonly Dictionary<Key, Texture2D> alone = new Dictionary<Key, Texture2D>();

        public int CommonColor(SpriteRef s)
        {
            if (s.Texture == null || !pixels.TryGetValue(s.Texture, out var p)) return 0;
            var key = new Key(s, 0, 0); if (commonColors.TryGetValue(key, out int c)) return c;
            Place(s.Uv, p, out int x, out int y, out int w, out int h);
            return commonColors[key] = p.CommonColor(x, y, w, h);
        }

        public Texture2D Alone(SpriteRef s)
        {
            if (s.Texture == null || !pixels.TryGetValue(s.Texture, out var p)) return null;
            var key = new Key(s, s.Width, s.Height); if (alone.TryGetValue(key, out var t)) return t;
            Place(s.Uv, p, out int x, out int y, out int w, out int h);
            var cut = new Pixels(w, h); cut.Copy(p, x, y, w, h, 0, 0);
            t = NewTexture(w, h, s.Texture.name + " " + x + "," + y); t.wrapMode = TextureWrapMode.Repeat;
            Fill(t, cut); t.Apply(false); pixels[t] = cut;
            return alone[key] = t;
        }

        public Texture2D Picture(string name)
        {
            if (name == null) return null;
            if (pictures.TryGetValue(name, out var t)) return t;
            foreach (string file in new[] { name, name + ".png", name + ".jpg" })
            {
                byte[] bytes; try { bytes = read("Sheets/" + file); } catch (IOException) { continue; } catch (UnauthorizedAccessException) { continue; }
                t = NewTexture(2, 2, name); t.LoadImage(bytes); break;
            }
            return pictures[name] = t;
        }

        public ModelDef Shape(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (shapes.TryGetValue(name, out var m)) return m;
            if (DataFiles.Models.TryGetValue(name, out string file)) m = ObjModel.Parse(name, System.Text.Encoding.UTF8.GetString(read("Models/" + file + ".obj")));
            return shapes[name] = m;
        }

        public Mesh Model(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (meshes.TryGetValue(name, out var mesh)) return mesh;
            var shape = Shape(name);
            if (shape != null)
            {
                var v = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new[] { new List<int>(), new List<int>() };
                foreach (var f in shape.Faces)
                {
                    int at = v.Count;
                    for (int i = 0; i < f.Count; i++) { v.Add(new Vector3(f.Corners[i * 3], f.Corners[i * 3 + 1], f.Corners[i * 3 + 2])); uv.Add(new Vector2(f.Uv[i * 2], 1 - f.Uv[i * 2 + 1])); }
                    for (int i = 1; i + 1 < f.Count; i++) { var t = tris[f.Solid ? 1 : 0]; t.Add(at); t.Add(at + i); t.Add(at + i + 1); }
                }
                mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave, subMeshCount = tris[1].Count > 0 ? 2 : 1 };
                mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tris[0], 0); if (tris[1].Count > 0) mesh.SetTriangles(tris[1], 1);
                mesh.RecalculateNormals(); mesh.RecalculateBounds();
            }
            return meshes[name] = mesh;
        }
    }
}
