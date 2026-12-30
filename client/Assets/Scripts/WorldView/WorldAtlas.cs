using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>A picture in the atlas. Dead once its place was given to another; whoever holds one asks Alive before using it.</summary>
    public sealed class Picture
    {
        public ushort X, Y, W, H; public bool Alive; internal WorldAtlas.Shelf Shelf; internal uint Sum; /* of its pixels, only while the atlas is being checked */
        /// <summary>Its size in map units where that differs from its pixels (text is baked at the screen's resolution).</summary>
        public float UnitsWide, UnitsHigh;
    }

    /// <summary>
    /// Every picture of the world in one texture, so the whole world is one draw call. Shelves of equal height, one below the other without a gap; when it is
    /// full, those unused for the longest time are given away.
    /// </summary>
    public sealed class WorldAtlas
    {
        public sealed class Shelf { public int Y, Height, Right, LastUse; public readonly List<Picture> Pictures = new List<Picture>(); }
        public const int Size = 4096; private const int Stage = 512, Rest = 4; // frames until the GPU has surely read a staging texture
        private readonly List<Shelf> shelves = new List<Shelf>(); private int bottom;
        private readonly List<Texture2D> staging = new List<Texture2D>(); private readonly List<int> sent = new List<int>(); private int stage, stageX, stageY, stageRow;
        private struct Copy { public int From, X, Y, W, H, ToX, ToY; }
        private readonly List<Copy> copies = new List<Copy>();
        public Texture2D Texture { get; }
        public int Frame; public int Baked { get; private set; } public int Evicted { get; private set; }

        public WorldAtlas()
        {
            Texture = New(Size); Texture.Apply(false, true);
            Fresh();
        }
        private static Texture2D New(int size) => new Texture2D(size, size, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };

        public void Use(Picture p) => p.Shelf.LastUse = Frame;

        /// <summary>Copies a picture in; null when it does not fit (everything is in use this frame).</summary>
        public Picture Add(Bitmap b)
        {
            int w = b.W, h = b.H; if (w > Size || h > Size || w <= 0 || h <= 0) return null;
            var s = Place(w, h); if (s == null) { Refused++; return null; }
            var p = new Picture { X = (ushort)s.Right, Y = (ushort)s.Y, W = (ushort)w, H = (ushort)h, UnitsWide = w, UnitsHigh = h, Alive = true, Shelf = s };
            s.Right += w; s.LastUse = Frame; s.Pictures.Add(p); Baked++; if (checking) p.Sum = Sum(b);
            if (w > Stage || h > Stage) { AddLarge(b, p); return p; }
            if (stageX + w > Stage) { stageX = 0; stageY = stageRow; }
            if (stageY + h > Stage) Flush();
            NativeArray<Color32> px = staging[stage].GetRawTextureData<Color32>();
            for (int y = 0; y < h; y++) for (int x = 0, i = (stageY + y) * Stage + stageX; x < w; x++, i++) px[i] = b.At(x, y);
            copies.Add(new Copy { X = stageX, Y = stageY, W = w, H = h, ToX = p.X, ToY = p.Y });
            stageX += w; stageRow = Math.Max(stageRow, stageY + h);
            return p;
        }

        private void AddLarge(Bitmap b, Picture p) // a few huge bosses: a texture of their own on the way
        {
            var t = new Texture2D(b.W, b.H, TextureFormat.RGBA32, false, true); var px = t.GetRawTextureData<Color32>();
            for (int y = 0, i = 0; y < b.H; y++) for (int x = 0; x < b.W; x++) px[i++] = b.At(x, y);
            t.Apply(false, true); Graphics.CopyTexture(t, 0, 0, 0, 0, b.W, b.H, Texture, 0, 0, p.X, p.Y); UnityEngine.Object.Destroy(t);
        }

        /// <summary>The next staging texture: one that was sent long enough ago, or a new one. Written to again too early, it would bring other pictures to the places of the first.</summary>
        private void Fresh()
        {
            for (int i = 0; i < staging.Count; i++) if (Time.frameCount - sent[i] > Rest) { stage = i; return; }
            staging.Add(New(Stage)); sent.Add(-1000000); stage = staging.Count - 1;
        }

        /// <summary>Sends what was added to the GPU. Once a frame before drawing, or when a staging texture is full.</summary>
        public void Flush()
        {
            if (copies.Count > 0)
            {
                var from = staging[stage]; from.Apply(false, false);
                foreach (var c in copies) Graphics.CopyTexture(from, 0, 0, c.X, c.Y, c.W, c.H, Texture, 0, 0, c.ToX, c.ToY);
                copies.Clear(); sent[stage] = Time.frameCount; Fresh();
            }
            stageX = stageY = stageRow = 0;
        }

        // For development: "-atlas 1024" leaves it that much of its size, so that it is full soon; "-atlascheck" reads it back now and then and compares every picture with what was put in.
        private static readonly bool checking = Array.IndexOf(Environment.GetCommandLineArgs(), "-atlascheck") >= 0; private static readonly int limit = Narrow();
        private static int Narrow() { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-atlas"); return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out int n) ? Mathf.Clamp(n, 128, Size) : Size; }
        public int Refused { get; private set; } private int checkedAt, looks, wrongs; private bool lost;
        private static uint Sum(Bitmap b) { uint h = 2166136261; for (int y = 0; y < b.H; y++) for (int x = 0; x < b.W; x++) { var c = b.At(x, y); h = (h ^ (uint)(c.r | c.g << 8 | c.b << 16 | c.a << 24)) * 16777619; } return h; }
        /// <summary>After Flush: every picture that is alive, as the GPU has it.</summary>
        public void Check()
        {
            if (!checking || Math.Abs(Frame - checkedAt) < 90) return; checkedAt = Frame; var got = UnityEngine.Rendering.AsyncGPUReadback.Request(Texture, 0); got.WaitForCompletion(); if (got.hasError) { Debug.Log("atlas: cannot be read back"); return; }
            var px = got.GetData<Color32>(); int all = 0, bad = 0; string first = ""; foreach (var s in shelves) foreach (var p in s.Pictures) { all++; uint h = 2166136261; for (int y = 0; y < p.H; y++) for (int x = 0, i = (p.Y + y) * Size + p.X; x < p.W; x++, i++) { var c = px[i]; h = (h ^ (uint)(c.r | c.g << 8 | c.b << 16 | c.a << 24)) * 16777619; } if (h != p.Sum) { bad++; if (first == "") first = $", first {p.W}x{p.H} at {p.X} {p.Y}"; } }
            looks++; if (bad > 0) wrongs++; if (bad > 0 || looks % 10 == 1) Debug.Log($"atlas: look {looks}, {all} pictures, {bad} wrong{first}; {Baked} baked, {Evicted} dropped, {Refused} refused, laid out anew {Emptied} times, {staging.Count} stages, {shelves.Count} shelves, {bottom} rows used, {wrongs} looks with faults");
        }

        private Shelf Place(int w, int h)
        {
            int height = h <= 8 ? 8 : h <= 16 ? 16 : h <= 64 ? (h + 7) / 8 * 8 : h <= 128 ? (h + 15) / 16 * 16 : (h + 63) / 64 * 64;
            foreach (var s in shelves) if (s.Height == height && s.Right + w <= limit) return s;
            if (bottom + height <= limit) { var s = new Shelf { Y = bottom, Height = height }; bottom += height; shelves.Add(s); return s; }
            if (bottom < limit) { shelves.Add(new Shelf { Y = bottom, Height = limit - bottom, LastUse = Never }); bottom = limit; }
            return Reclaim(height);
        }

        private const int Never = int.MinValue; private bool full; private int emptiedAt = -1000000; public int Emptied { get; private set; }

        /// <summary>
        /// It is full: the shelves beside each other that together are high enough and were not used for the longest time become one of this height; what is
        /// left of them stays free. A tall picture takes several low ones that way, and a low one does not use up a tall one.
        /// </summary>
        private Shelf Reclaim(int height)
        {
            int from = -1, to = -1, age = 0, waste = 0;
            for (int i = 0; i < shelves.Count; i++)
            {
                int sum = 0, last = Never;
                for (int j = i; j < shelves.Count && shelves[j].LastUse < Frame - 1; j++)
                {
                    sum += shelves[j].Height; last = Math.Max(last, shelves[j].LastUse); if (sum < height) continue;
                    if (from < 0 || last < age || last == age && sum - height < waste) { from = i; to = j; age = last; waste = sum - height; }
                    break;
                }
            }
            if (checking && !lost && !shelves.Exists(q => q.Height >= height && q.LastUse < Frame - 1)) { lost = true; Debug.Log($"atlas: full after {Baked} pictures; one of {height} rows finds no single shelf"); } // until 2026-12-30 such a picture was not drawn at all
            if (from < 0) { full = true; return null; }
            for (int k = from; k <= to; k++) { foreach (var p in shelves[k].Pictures) p.Alive = false; Evicted += shelves[k].Pictures.Count; }
            var s = new Shelf { Y = shelves[from].Y, Height = height }; shelves.RemoveRange(from, to - from + 1); shelves.Insert(from, s);
            if (waste > 0) shelves.Insert(from + 1, new Shelf { Y = s.Y + height, Height = waste, LastUse = Never });
            return s;
        }

        /// <summary>After a frame is drawn: if something found no place in it because what is in use lies scattered, everything is laid out anew. Nothing stays unseen for longer than a frame.</summary>
        public void Tidy()
        {
            if (!full) return; full = false; if (Frame - emptiedAt < 60) return; emptiedAt = Frame; Emptied++;
            foreach (var s in shelves) { foreach (var p in s.Pictures) p.Alive = false; Evicted += s.Pictures.Count; } shelves.Clear(); bottom = 0;
        }
    }

    /// <summary>The pixels of the data part's textures, read once. Rows go down here, up in Unity.</summary>
    public sealed class PixelSource
    {
        private sealed class ByReference : IEqualityComparer<Texture2D> { public bool Equals(Texture2D a, Texture2D b) => ReferenceEquals(a, b); public int GetHashCode(Texture2D t) => RuntimeHelpers.GetHashCode(t); }
        public sealed class Sheet { public int Id, W, H; public Color32[] Px; public Color32 At(int x, int yDown) => x < 0 || yDown < 0 || x >= W || yDown >= H ? default : Px[(H - 1 - yDown) * W + x]; }
        private readonly Dictionary<Texture2D, Sheet> sheets = new Dictionary<Texture2D, Sheet>(new ByReference());

        public Sheet Of(Texture2D t)
        {
            if (sheets.TryGetValue(t, out var s)) return s;
            long t0 = Slow.Add("", 0); s = sheets[t] = new Sheet { Id = sheets.Count + 1, W = t.width, H = t.height, Px = t.isReadable ? t.GetPixels32() : ReadBack(t) }; Slow.Add("sheet read", t0); return s;
        }

        private static Color32[] ReadBack(Texture2D t)
        {
            var rt = RenderTexture.GetTemporary(t.width, t.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear); var old = RenderTexture.active;
            Graphics.Blit(t, rt); RenderTexture.active = rt;
            var copy = new Texture2D(t.width, t.height, TextureFormat.RGBA32, false, true); copy.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0);
            RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt);
            var px = copy.GetPixels32(); UnityEngine.Object.Destroy(copy); return px;
        }
    }

    /// <summary>A cell of a sheet, rows down. A value: comparing two makes no garbage.</summary>
    public readonly struct Cell : IEquatable<Cell>
    {
        public readonly PixelSource.Sheet Sheet; public readonly short X, Y, W, H;
        public Cell(PixelSource.Sheet s, int x, int y, int w, int h) { Sheet = s; X = (short)x; Y = (short)y; W = (short)w; H = (short)h; }
        public bool Valid => Sheet != null && W > 0 && H > 0;
        public Color32 At(int x, int y) => Sheet.At(X + x, Y + y);
        public bool Equals(Cell o) => ReferenceEquals(Sheet, o.Sheet) && X == o.X && Y == o.Y && W == o.W && H == o.H;
        public override bool Equals(object o) => o is Cell c && Equals(c);
        public override int GetHashCode() => ((((Sheet?.Id ?? 0) * 397 ^ X) * 397 ^ Y) * 397 ^ W) * 397 ^ H;

        public static Cell Of(PixelSource source, Texture2D t, Rect uv, int w, int h)
        {
            if (t == null) return default;
            var s = source.Of(t);
            return new Cell(s, Mathf.RoundToInt(uv.x * s.W), Mathf.RoundToInt((1 - uv.yMax) * s.H), w > 0 ? w : Mathf.RoundToInt(uv.width * s.W), h > 0 ? h : Mathf.RoundToInt(uv.height * s.H));
        }
    }
}
