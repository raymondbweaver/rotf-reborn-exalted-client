using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using RotfReborn.Hud;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn
{
    /// <summary>How an icon or slice is recoloured.</summary>
    public enum Look
    {
        Normal,
        /// <summary>ItemTileSprite.DIM_FILTER.</summary>
        Dim,
        /// <summary>GreyScale.setGreyScale: disabled buttons.</summary>
        Grey,
        /// <summary>singleColorFilterMatrix(0x363636), no outline: the empty equipment slots.</summary>
        Silhouette,
        /// <summary>Tint.add(65535, 0.1): a hovered SliceScalingButton.</summary>
        Hover,
    }

    public static partial class Ui
    {
        // ---- icons: TextureRedrawer.redraw(image, size, padBottom, glow)

        private static readonly Dictionary<(Texture2D tex, int x, int y, int w, int h, int pw, int ph, uint glow, Look look, bool outline, int dyed), Texture2D> redrawn
            = new Dictionary<(Texture2D, int, int, int, int, int, int, uint, Look, bool, int), Texture2D>();
        private static readonly Dictionary<Texture2D, (Color32[] pixels, int width)> sources = new Dictionary<Texture2D, (Color32[], int)>();

        /// <summary>The size of the bitmap TextureRedrawer.redraw makes: 12 px of margin on each side; without padBottom only 1 below.</summary>
        public static Vector2 IconSize(SpriteRef s, int size, bool padBottom = true, float factor = 5)
            => new Vector2((int)(factor * (size / 100f) * s.Width) + 24, (int)(factor * (size / 100f) * s.Height) + (padBottom ? 12 : 1) + 12);

        /// <summary>
        /// Draws TextureRedrawer.redraw(image, size, true, glow) with its top left corner at x, y (its 12 px margin included, so an AIR bitmap's x, y goes in as it is).
        /// Black outline of one unit; glow: 0 none, else the GlowRedrawer colour. The picture is made once at the screen's own pixel size.
        /// </summary>
        public static void Icon(SpriteRef s, float x, float y, int size = 100, uint glow = 0, Look look = Look.Normal, Color? tint = null, bool outline = true, float factor = 5)
        {
            if (!Repaint || !s.Valid) return;
            float k = Scale; int w = (int)(factor * (size / 100f) * s.Width), h = (int)(factor * (size / 100f) * s.Height);
            if (w <= 0 || h <= 0) return;
            if (Modern) { ModernIcon(s, x + 12 + w / 2f, y + 12 + h / 2f, w, h, glow, look, tint); return; }
            if (look == Look.Silhouette) outline = false;
            int pw = Mathf.Max(1, Mathf.RoundToInt(w * k)), ph = Mathf.Max(1, Mathf.RoundToInt(h * k)), margin = Mathf.RoundToInt(12 * k);
            var tex = Redraw(s, pw, ph, margin, k, glow, look, outline);
            var p = PixelOf(new Vector2(x, y)); var m = GUI.matrix; float px = Mathf.Round(p.x), py = Mathf.Round(p.y);
            var old = GUI.color; if (tint.HasValue) GUI.color = old * tint.Value;
            GUI.DrawTexture(new Rect((px - m.m03) / m.m00, (py - m.m13) / m.m11, tex.width / m.m00, tex.height / m.m11), tex);
            GUI.color = old;
        }

        /// <summary>For our own layouts: the picture about units wide with its middle at x, y, every art pixel the same whole number of screen pixels, so it is even at any window size.</summary>
        public static void IconWhole(SpriteRef s, float x, float y, float units, Look look = Look.Normal, Color? tint = null)
        {
            if (!Repaint || !s.Valid) return;
            if (Modern) { ModernIcon(s, x, y, units, units * s.Height / s.Width, 0, look, tint); return; }
            float k = Scale; int n = Mathf.Max(1, Mathf.RoundToInt(units * k / s.Width)), margin = Mathf.CeilToInt(2 * k); var tex = Redraw(s, n * s.Width, n * s.Height, margin, k, 0, look, true);
            var p = PixelOf(new Vector2(x, y)); var m = GUI.matrix; float px = Mathf.Round(p.x - tex.width / 2f), py = Mathf.Round(p.y - tex.height / 2f); var old = GUI.color; if (tint.HasValue) GUI.color = old * tint.Value;
            GUI.DrawTexture(new Rect((px - m.m03) / m.m00, (py - m.m13) / m.m11, tex.width / m.m00, tex.height / m.m11), tex); GUI.color = old;
        }

        /// <summary>The same, with the middle of the bitmap at x, y (ItemTileSprite).</summary>
        public static void IconAt(SpriteRef s, float x, float y, int size = 100, uint glow = 0, Look look = Look.Normal, Color? tint = null, bool outline = true)
        {
            var z = IconSize(s, size); Icon(s, x - z.x / 2, y - z.y / 2, size, glow, look, tint, outline);
        }

        private static Texture2D Redraw(SpriteRef s, int pw, int ph, int margin, float k, uint glow, Look look, bool outline)
        {
            var uv = s.Uv; int sx = Mathf.RoundToInt(uv.x * s.Texture.width), sw = Mathf.Max(1, Mathf.RoundToInt(uv.width * s.Texture.width)), sh = Mathf.Max(1, Mathf.RoundToInt(uv.height * s.Texture.height)), sy = Mathf.RoundToInt(uv.y * s.Texture.height);
            // ISprites uses the pages of dyed pictures again: those textures stay readable, so what is in them now is part of the key
            bool dyed = s.Texture.isReadable; /* or any other texture kept in memory: a few pixels to look at */ var page = dyed ? s.Texture.GetPixelData<Color32>(0) : default; int hash = 0;
            if (dyed) for (int y = sy; y < sy + sh; y++) for (int x = y * s.Texture.width + sx, end = x + sw; x < end; x++) { var c = page[x]; hash = unchecked(hash * 31 + (c.r | c.g << 8 | c.b << 16 | c.a << 24)); }
            var key = (s.Texture, sx, sy, sw, sh, pw, ph, glow, look, outline, unchecked(hash * 31 + margin));
            if (redrawn.TryGetValue(key, out var t) && t != null) return t;
            if (redrawn.Count > 2500) { foreach (var o in redrawn.Values) UnityEngine.Object.Destroy(o); redrawn.Clear(); }
            var src = dyed ? default : Pixels(s.Texture); int across = s.Texture.width, down = s.Texture.height, w = pw + 2 * margin, h = ph + 2 * margin; var px = new Color32[w * h];
            Color32 At(int i) => dyed ? page[i] : src.pixels[i];
            for (int y = 0; y < ph; y++)
                for (int x = 0; x < pw; x++) // rows from the bottom, as both textures have them
                    px[(y + margin) * w + x + margin] = Recolour(At(Mathf.Clamp(sy + y * sh / ph, 0, down - 1) * across + Mathf.Clamp(sx + x * sw / pw, 0, across - 1)), look);
            if (outline)
            {
                // OUTLINE_FILTER: GlowFilter(0, 0.8, 1.4, 1.4, 255) reaches exactly one pixel of the bitmap in all eight directions
                int r = Mathf.Max(1, Mathf.RoundToInt(k)); const byte dark = 204; var solid = new bool[w * h];
                for (int i = 0; i < px.Length; i++) solid[i] = px[i].a > 0;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x; if (px[i].a == 255) continue;
                        bool near = false;
                        for (int dy = -r; dy <= r && !near; dy++) for (int dx = -r; dx <= r && !near; dx++)
                            { int xx = x + dx, yy = y + dy; near = xx >= 0 && yy >= 0 && xx < w && yy < h && solid[yy * w + xx]; }
                        if (near) px[i] = Over(px[i], new Color32(0, 0, 0, dark));
                    }
            }
            if (glow != 0 && glow != 0xFFFFFFFF)
            {
                Glow(px, w, h, glow, .5f, 16 * k, 3); Glow(px, w, h, glow, .3f, 12 * k, 2); // GLOW_FILTER_OUTLINE, then GLOW_FILTER
            }
            t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            t.SetPixels32(px); t.Apply(false, true); redrawn[key] = t; return t;
        }

        private static void Glow(Color32[] px, int w, int h, uint rgb, float alpha, float blur, float strength)
        {
            var a = new byte[px.Length]; for (int i = 0; i < a.Length; i++) a[i] = px[i].a;
            a = UiRaster.Blur(a, w, h, blur, 1, strength); Color32 c = Rgb(rgb);
            for (int i = 0; i < a.Length; i++) { if (px[i].a == 255) continue; c.a = (byte)(a[i] * alpha); px[i] = Over(px[i], c); }
        }

        private static Color32 Over(Color32 top, Color32 under)
        {
            float a = top.a / 255f, b = under.a / 255f * (1 - a), sum = a + b; if (sum <= 0) return default;
            return new Color32((byte)((top.r * a + under.r * b) / sum), (byte)((top.g * a + under.g * b) / sum), (byte)((top.b * a + under.b * b) / sum), (byte)(sum * 255 + .5f));
        }

        private static Color32 Recolour(Color32 c, Look look)
        {
            switch (look)
            {
                case Look.Dim: return new Color32((byte)(c.r * .4f), (byte)(c.g * .4f), (byte)(c.b * .4f), c.a);
                case Look.Grey: { byte g = (byte)Mathf.Min(255, c.r * .2225f + c.g * .7169f + c.b * .0606f); return new Color32(g, g, g, c.a); }
                case Look.Silhouette: return new Color32(0x36, 0x36, 0x36, c.a);
                case Look.Hover: return new Color32((byte)(c.r * .9f), (byte)Mathf.Min(255, c.g * .9f + 25.5f), (byte)Mathf.Min(255, c.b * .9f + 25.5f), c.a);
                default: return c;
            }
        }

        // the sheets' textures are on the graphics card only: read each back once
        private static (Color32[] pixels, int width) Pixels(Texture2D t)
        {
            if (sources.TryGetValue(t, out var p)) return p;
            var rt = RenderTexture.GetTemporary(t.width, t.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear); var old = RenderTexture.active;
            Graphics.Blit(t, rt); RenderTexture.active = rt;
            var c = new Texture2D(t.width, t.height, TextureFormat.RGBA32, false); c.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0);
            p = (c.GetPixels32(), t.width); RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); UnityEngine.Object.Destroy(c);
            return sources[t] = p;
        }

        /// <summary>A picture as it is, w x h units.</summary>
        public static void Picture(SpriteRef s, Rect r, Color? tint = null)
        {
            if (!Repaint || !s.Valid) return; if (Modern && s.Width <= 32) { ModernIcon(s, r.center.x, r.center.y, r.width, r.height, 0, Look.Normal, tint); return; }
            Tex(r, s.Texture, s.Uv, tint);
        }

        /// <summary>
        /// GameObject.getPortrait: 20 px for an 8 px picture plus the margin, its corner at x, y. A player in its skin and dyes, as the def's portrait else.
        /// scale 100 is that size; Player.getFamePortrait has others.
        /// </summary>
        public static void Portrait(Entity e, float x, float y, int scale = 100, Color? tint = null)
        {
            var s = PortraitOf(e); if (Modern && Repaint && PortraitPicture(e, x + 22, y + 22, 26 * scale / 100f, tint)) return; if (s.Valid) Icon(s, x, y, (int)(4f / s.Width * scale), 0, Look.Normal, tint);
        }
        /// <summary>The picture taken of somebody's figure, size units large; false while there is none.</summary>
        public static bool PortraitPicture(Entity e, float cx, float cy, float size, Color? tint = null) => e?.Def != null && (e.IsPlayer || e.Def.IsEnemy || e.Def.Class == "Pet") && Portraits.Draw(Portraits.TypeOf(e), cx, cy, size, tint);
        public static SpriteRef PortraitOf(Entity e)
        {
            var art = GameApp.Context.Get<ISprites>(); if (art == null || e?.Def == null) return default;
            int tex1 = e.Has(StatType.Tex1) ? e.Int(StatType.Tex1) : e.Def.Tex1, tex2 = e.Has(StatType.Tex2) ? e.Int(StatType.Tex2) : e.Def.Tex2;
            if (!e.IsPlayer) return art.Dye(art.Of(e.Def.Portrait ?? e.Def.Texture, e.Id), tex1, tex2);
            int skin = e.Int(StatType.Texture);
            if (skin != 0 && Skins().TryGetValue(skin, out var look) && look.Sheet != null && (look.MultiClass || look.ClassType == e.Type)) // CharacterSkins.getSkin: another class's skin is the default one
                return art.Character(look.Sheet, look.SheetIndex, 0, CharAction.Stand, 0, tex1, tex2);
            return art.Dye(art.Of(e.Def.Texture, e.Id), tex1, tex2);
        }
        private static Dictionary<int, SkinDef> skins;
        private static Dictionary<int, SkinDef> Skins()
        {
            if (skins != null) return skins;
            skins = new Dictionary<int, SkinDef>(); foreach (var k in GameApp.Context.Get<IGameData>().Skins) skins[k.Type] = k;
            return skins;
        }

        /// <summary>A def's name. 260 things, most of them cloths, have a language key for one ("{textiles.Large_Red_Cloth}"); the AIR client shows it raw, we show what it stands for.</summary>
        public static string NameOf(ObjectDef def)
        {
            string s = def?.Name ?? ""; if (s.Length < 3 || s[0] != '{' || s[s.Length - 1] != '}') return s;
            string key = s.Substring(1, s.Length - 2), text = GameApp.Context.Get<IAccount>()?.Text(key); return string.IsNullOrEmpty(text) || text == key ? def.Id : text;
        }

        // ---- items
        /// <summary>ObjectLibrary.getRedrawnTextureFromType: a 16 px picture gets half the size. x, y is the bitmap's corner.</summary>
        public static void Item(ObjectDef def, float x, float y, int size = 80, uint glow = 0, Look look = Look.Normal, Color? tint = null)
        { var s = Of(def); if (Modern && Repaint && s.Valid && glow == 0) { var z = IconSize(s, ItemSize(s, size)); if (ItemIcon(def, x + z.x / 2, y + z.y / 2, (z.y - 24) * 1.16f, look, tint)) return; } Icon(s, x, y, ItemSize(s, size), glow, look, tint); }
        /// <summary>The same with the bitmap's middle at x, y: how an item sits in a 40 x 40 slot (x + 20, y + 20, size 80).</summary>
        public static void ItemAt(ObjectDef def, float x, float y, int size = 80, uint glow = 0, Look look = Look.Normal, Color? tint = null)
        { var s = Of(def); if (Modern && Repaint && s.Valid && glow == 0 && ItemIcon(def, x, y, .4f * size * 1.16f, look, tint)) return; IconAt(s, x, y, ItemSize(s, size), glow, look, tint); }
        /// <summary>The def's picture, a masked one (cloths, dyes) in its own Tex1 and Tex2, as ObjectLibrary.getRedrawnTextureFromType.</summary>
        public static SpriteRef Of(ObjectDef def) { var art = GameApp.Context.Get<ISprites>(); return def == null || art == null ? default : art.Dye(art.Of(def), def.Tex1, def.Tex2); }
        private static int ItemSize(SpriteRef s, int size) => s.Height == 16 ? (int)(size * .5f) : size;
        /// <summary>AssetLibrary.getImageFromSet.</summary>
        public static SpriteRef Sheet(string sheet, int index) => GameApp.Context.Get<ISprites>()?.Get(sheet, index) ?? default;

        /// <summary>
        /// A whole item tile: picture, amount and tier text, in the 40 x 40 square at x, y (ItemTile). The caller draws the slot behind it.
        /// amount: the item data's Stack, 0 without one.
        /// </summary>
        public static void ItemTile(ObjectDef def, float x, float y, int amount = 0, Look look = Look.Normal, bool tier = true)
        {
            if (def == null || !Repaint) return; if (Modern) { ModernItem(def, x, y, amount, look, tier); return; }
            ItemAt(def, x + 20, y + 20, 80, 0, look);
            string count = amount > 0 && def.Xml?.Element("QuantityLimit") != null ? amount.ToString() : def.Xml?.Element("Doses")?.Value ?? def.Xml?.Element("Quantity")?.Value;
            // DOSE_MATRIX moves it 10, 5 inside the 56 px bitmap, whose corner is at -8, -8 of the tile
            if (count != null) Text(x + 2, y - 3, count, 12, 0xFFFFFF);
            if (tier && ItemTier.Tag(def, out string tag, out uint color)) TierTag(tag, color, x + 40, y + 24);
        }

        /// <summary>TierUtil.getTierTag's label, 12 px bold with the hard outline, its right edge at right.</summary>
        public static void TierTag(string tag, uint color, float right, float y, float size = 12)
        {
            if (Modern) { if (!Repaint) return; float s = size * .70f, w = Measure(tag, s, true).x + 5, h = s + 1.5f; var r = new Rect(right - 2.5f - w, y + 13.5f - h, w, h); Panel(r, 2.5f, 0x0A0B0F, .86f, 0x0A0B0F, .90f, color == 0xFFFFFF ? 0x9A7B50u : color, .70f); Text(r.x - 2, MiddleY(r.center.y, s, true), tag, s, color == 0xFFFFFF ? 0xE9DCC4u : color, true, null, Align.Center, w + 4); return; }
            Text(right - Measure(tag, size, true).x - 4, y, tag, size, color, true, Outline);
        }

        // ---- the decagames UI sheet (UIAssets.UI): TextureParser and SliceScalingBitmap
        private sealed class SliceArt { public int X, Y, W, H, GX, GY, GW, GH, Kind; } // Kind 0 none, 3, 9
        private static Dictionary<string, SliceArt> slices; private static readonly Texture2D[] sliceSheets = new Texture2D[5]; private static Color32[] slicePixels; private static int sliceW, sliceH;

        private static SliceArt SliceOf(string name)
        {
            if (slices == null)
            {
                slices = new Dictionary<string, SliceArt>(); string dir = Application.streamingAssetsPath;
                int I(Match m, string k) => int.Parse(Regex.Match(m.Groups[2].Value, "\"" + k + "\"\\s*:\\s*(-?\\d+)").Groups[1].Value);
                foreach (Match m in Regex.Matches(File.ReadAllText(Path.Combine(dir, "Misc/UIAssets_UI_CONFIG.bin")), "\"([^\"]+)\\.png\"\\s*:\\s*\\{\\s*\"frame\"\\s*:\\s*(\\{[^}]*\\})"))
                    slices[m.Groups[1].Value] = new SliceArt { X = I(m, "x"), Y = I(m, "y"), W = I(m, "w"), H = I(m, "h") };
                string cuts = File.ReadAllText(Path.Combine(dir, "Misc/UIAssets_UI_SLICE_CONFIG.bin"));
                var heads = Regex.Matches(cuts, "\"([^\"]+)\\.png\"\\s*:");
                for (int i = 0; i < heads.Count; i++)
                {
                    int from = heads[i].Index; string part = cuts.Substring(from, (i + 1 < heads.Count ? heads[i + 1].Index : cuts.Length) - from);
                    var kind = Regex.Match(part, "\"type\"\\s*:\\s*\"(\\w+)\""); var grid = Regex.Match(part, "(\"rectangle\")\\s*:\\s*(\\{[^}]*\\})");
                    if (!kind.Success || !grid.Success || !slices.TryGetValue(heads[i].Groups[1].Value, out var s)) continue;
                    s.Kind = kind.Groups[1].Value == "9grid" ? 9 : kind.Groups[1].Value == "3grid" ? 3 : 0; s.GX = I(grid, "x"); s.GY = I(grid, "y"); s.GW = I(grid, "w"); s.GH = I(grid, "h");
                }
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(Path.Combine(dir, "Sheets/UIAssets_UI.png")));
                slicePixels = t.GetPixels32(); sliceW = t.width; sliceH = t.height; UnityEngine.Object.Destroy(t);
            }
            if (!slices.TryGetValue(name, out var a)) { Debug.LogWarning("Ui.Slice: no picture " + name); slices[name] = a = new SliceArt(); }
            return a;
        }

        /// <summary>The picture's own size.</summary>
        public static Vector2 SliceSize(string name) { var a = SliceOf(name); return new Vector2(a.W, a.H); }

        /// <summary>
        /// TextureParser.getSliceScalingBitmap("UI", name) at x, y with its width and height set (0: its own size). As there, a 3grid picture
        /// stretches in one direction only and a picture without a grid not at all.
        /// </summary>
        public static void Slice(string name, float x, float y, float width = 0, float height = 0, Look look = Look.Normal, float alpha = 1, float scale = 1)
        {
            if (!Repaint) return;
            var a = SliceOf(name); if (a.W == 0) return; if (Modern) { ModernSlice(name, new Rect(x, y, (width > 0 ? width : a.W) * scale, (height > 0 ? height : a.H) * scale), look, alpha); return; }
            if (sliceSheets[(int)look] == null)
            {
                var p = look == Look.Normal ? slicePixels : Array.ConvertAll(slicePixels, c => Recolour(c, look));
                var n = new Texture2D(sliceW, sliceH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                n.SetPixels32(p); n.Apply(false, true); sliceSheets[(int)look] = n;
            }
            var tex = sliceSheets[(int)look]; var old = GUI.color; if (alpha < 1) GUI.color = new Color(old.r, old.g, old.b, old.a * alpha);
            float w = a.Kind == 9 || a.Kind == 3 && a.GY == 0 ? (width > 0 ? width : a.W) : a.W, h = a.Kind == 9 || a.Kind == 3 && a.GY != 0 ? (height > 0 ? height : a.H) : a.H;
            bool across = w != a.W, down = h != a.H; int xs = across ? 3 : 1, ys = down ? 3 : 1;
            for (int i = 0; i < xs; i++)
            {
                Span3(i, xs, a.GX, a.GW, a.W, w, out float sx, out float sw, out float dx, out float dw);
                for (int j = 0; j < ys; j++)
                {
                    Span3(j, ys, a.GY, a.GH, a.H, h, out float sy, out float sh, out float dy, out float dh);
                    Px(new Rect(x + dx * scale, y + dy * scale, dw * scale, dh * scale), out float x0, out float y0, out float x1, out float y1); if (x1 <= x0 || y1 <= y0) continue;
                    var m = GUI.matrix;
                    GUI.DrawTextureWithTexCoords(new Rect((x0 - m.m03) / m.m00, (y0 - m.m13) / m.m11, (x1 - x0) / m.m00, (y1 - y0) / m.m11), tex,
                        new Rect((a.X + sx) / sliceW, 1 - (a.Y + sy + sh) / sliceH, sw / sliceW, sh / sliceH));
                }
            }
            GUI.color = old;
        }

        private static void Span3(int i, int of, int grid, int gridSize, int source, float size, out float from, out float length, out float to, out float drawn)
        {
            if (of == 1) { from = to = 0; length = source; drawn = size; return; }
            int end = source - grid - gridSize;
            if (i == 0) { from = to = 0; length = drawn = grid; }
            else if (i == 1) { from = to = grid; length = gridSize; drawn = size - grid - end; }
            else { from = grid + gridSize; to = size - end; length = drawn = end; }
        }
    }
}
