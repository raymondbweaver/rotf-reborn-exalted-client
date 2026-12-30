using System;
using System.Collections.Generic;
using RotfReborn.WorldView;
using Unity.Collections;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Tiles drawn anew at 32 pixels: every fine pixel lets the coarse ones round it vote for its colour, so patterns get clean curves instead of steps.
    /// Kept per picture, laid into the big map on the graphics card a few squares at a time. Drawn beside the game: until one is done its coarse pixels lie there.
    /// </summary>
    public sealed class FineTiles
    {
        public const int Px = 32; private const int Map = 64, Stage = 512, Across = Stage / Px;
        /// <summary>Places whose finer picture has just come.</summary>
        public readonly List<int> Renewed = new List<int>();
        public readonly RenderTexture Colors; private readonly Texture2D[] stages = new Texture2D[4]; private int stage, used; private readonly int[] to = new int[Across * Across];
        private readonly Dictionary<(Cell, int, int), Color32[]> made = new Dictionary<(Cell, int, int), Color32[]>(); private readonly Dictionary<int, (Cell, int, int)> waiting = new Dictionary<int, (Cell, int, int)>(); private readonly List<int> ready = new List<int>();
        private readonly System.Collections.Concurrent.ConcurrentQueue<((Cell, int, int) key, Color32[] px)> done = new System.Collections.Concurrent.ConcurrentQueue<((Cell, int, int), Color32[])>();

        public FineTiles()
        {
            Colors = new RenderTexture(Map * Px, Map * Px, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat, hideFlags = HideFlags.HideAndDontSave }; Colors.Create();
            for (int i = 0; i < stages.Length; i++) stages[i] = new Texture2D(Stage, Stage, TextureFormat.RGBA32, false, true) { hideFlags = HideFlags.HideAndDontSave };
        }

        public void Lay(int slot, Cell face, Cell under, int dx, int dy)
        {
            if (made.Count > 4000) made.Clear(); var key = (face, dx, dy); waiting.Remove(slot);
            if (!made.TryGetValue(key, out var px)) { made[key] = null; System.Threading.ThreadPool.QueueUserWorkItem(_ => done.Enqueue((key, Draw(face, under, dx, dy)))); }
            if (px == null) { waiting[slot] = key; if (!rough.TryGetValue(key, out px)) { if (rough.Count > 300) rough.Clear(); rough[key] = px = new Color32[Px * Px]; for (int y = 0; y < Px; y++) for (int x = 0; x < Px; x++) px[y * Px + x] = At(face, under, x * face.W / Px, y * face.H / Px, dx, dy); } } // on entering a map a thousand squares come at once, of a few dozen kinds
            Put(slot, px);
        }
        private readonly Dictionary<(Cell, int, int), Color32[]> rough = new Dictionary<(Cell, int, int), Color32[]>();
        private void Put(int slot, Color32[] px)
        {
            if (used == to.Length) Send();
            var raw = stages[stage].GetRawTextureData<Color32>(); int x0 = used % Across * Px, y0 = used / Across * Px; for (int y = 0; y < Px; y++) NativeArray<Color32>.Copy(px, y * Px, raw, (y0 + y) * Stage + x0, Px); to[used++] = slot;
        }

        /// <summary>Before the frame is drawn: what was laid goes to the card.</summary>
        public void Flush()
        {
            bool any = false; while (done.TryDequeue(out var d)) { made[d.key] = d.px; any = true; }
            if (any) { ready.Clear(); foreach (var w in waiting) if (made.TryGetValue(w.Value, out var px) && px != null) { Put(w.Key, px); ready.Add(w.Key); } foreach (int i in ready) { waiting.Remove(i); Renewed.Add(i); } }
            Send();
        }
        private void Send()
        {
            if (used == 0) return; var from = stages[stage]; from.Apply(false, false);
            for (int i = 0; i < used; i++) Graphics.CopyTexture(from, 0, 0, i % Across * Px, i / Across * Px, Px, Px, Colors, 0, 0, to[i] % Map * Px, to[i] / Map * Px);
            used = 0; stage = (stage + 1) % stages.Length;
        }

                private static Color32[] Draw(Cell c, Cell under, int dx, int dy)
        {
            var near = new Vector3[16]; var weight = new float[16]; var o = new Color32[Px * Px]; int w = c.W, h = c.H; if (w > Px || h > Px) { for (int y = 0; y < Px; y++) for (int x = 0; x < Px; x++) o[y * Px + x] = At(c, under, x * w / Px, y * h / Px, dx, dy); return o; }
            for (int y = 0; y < Px; y++)
                for (int x = 0; x < Px; x++)
                {
                    float px = (x + 0.5f) * w / Px, py = (y + 0.5f) * h / Px; int bx = Mathf.FloorToInt(px - 0.5f), by = Mathf.FloorToInt(py - 0.5f);
                    for (int i = 0; i < 16; i++) { int qx = bx + (i & 3) - 1, qy = by + (i >> 2) - 1; Color32 p = At(c, under, Mathf.Clamp(qx, 0, w - 1), Mathf.Clamp(qy, 0, h - 1), dx, dy); near[i] = new Vector3(p.r, p.g, p.b) / 255; float ex = px - qx - 0.5f, ey = py - qy - 0.5f; weight[i] = Mathf.Exp(-(ex * ex + ey * ey) * 1.45f); }
                    Vector3 sum = Vector3.zero; float all = 0;
                    for (int i = 0; i < 16; i++) { float s = 0.04f; for (int j = 0; j < 16; j++) { float k = (near[i] - near[j]).sqrMagnitude * 90; s += weight[j] / (1 + k * k); } float g = weight[i] * s * s * s; sum += near[i] * g; all += g; }
                    sum /= all; o[y * Px + x] = new Color32((byte)(sum.x * 255 + 0.5f), (byte)(sum.y * 255 + 0.5f), (byte)(sum.z * 255 + 0.5f), 255);
                }
            return o;
        }
        private static Color32 At(Cell c, Cell under, int x, int y, int dx, int dy) { var p = c.At(((x + dx) % c.W + c.W) % c.W, ((y + dy) % c.H + c.H) % c.H); return p.a >= 128 || !under.Valid ? p : under.At(x * under.W / c.W, y * under.H / c.H); }
        public void Dispose() => Colors.Release();
    }
}
