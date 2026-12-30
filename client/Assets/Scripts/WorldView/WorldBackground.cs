using System;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>background/Background, behind the ground: 1 stars that turn with the camera, 2 drifting dark clouds (NexusBackground), else nothing.</summary>
    public sealed class WorldBackground
    {
        private struct Star { public float X, Y, Scale; public int Cell; }
        private readonly SpriteBaker baker; private readonly Func<string, int, Cell> cellOf; private readonly System.Random random = new System.Random();
        private int kind; private Star[] stars; private Cell clouds; private System.Threading.Tasks.Task<Cell> painting;

        public WorldBackground(SpriteBaker baker, Func<string, int, Cell> cellOf) { this.baker = baker; this.cellOf = cellOf; }

        public void Enter(int background)
        {
            kind = background;
            if (kind == 1)
            {
                int cells = 0; while (cells < 256 && cellOf("stars", cells).Valid) cells++;
                stars = new Star[cells == 0 ? 0 : 100]; float R() => (float)random.NextDouble();
                for (int i = 0; i < stars.Length; i++) stars[i] = new Star { X = R() * 1000 - 500, Y = R() * 1000 - 500, Scale = 4 * (0.5f + 0.5f * R()), Cell = random.Next(cells) };
            }
        }

        /// <summary>The clouds, painted on another thread when a flat view first wants them: it takes 75 ms, and the 3D views never show them. Until then the ground stands before black.</summary>
        private bool Clouds()
        {
            if (clouds.Valid) return true; if (painting == null) { float ox = random.Next(100), oy = random.Next(100); painting = System.Threading.Tasks.Task.Run(() => Paint(ox, oy)); } if (!painting.IsCompleted) return false; if (painting.IsFaulted) { Debug.LogException(painting.Exception); kind = 0; painting = null; return false; } clouds = painting.Result; painting = null; return true;
        }
        private static Cell Paint(float ox, float oy)
        {
            // perlinNoise(1024, 1024, 8 octaves, blue channel, fractal) at a quarter of the size: it has no detail finer than that worth seeing
            const int n = 256; var s = new PixelSource.Sheet { Id = int.MinValue, W = n, H = n, Px = new Color32[n * n] };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float v = 0, size = 0.5f; int f = 1;
                    for (int o = 0; o < 7; o++, f *= 2, size /= 2) v += size * Tiled(x * f / (float)n, y * f / (float)n, f, ox + o * 17, oy);
                    s.Px[y * n + x] = new Color32(0, 0, (byte)(Mathf.Clamp01(v) * 255), 255);
                }
            return new Cell(s, 0, 0, n, n);
        }

        private static float Tiled(float x, float y, int period, float ox, float oy)
        {
            float u = x / period, v = y / period; float P(float a, float b) => Mathf.PerlinNoise(ox + a + 0.37f, oy + b + 0.61f); // blended with itself a period away, so it repeats
            return P(x, y) * (1 - u) * (1 - v) + P(x - period, y) * u * (1 - v) + P(x, y - period) * (1 - u) * v + P(x - period, y - period) * u * v;
        }

        public void Draw(WorldBatch batch, WorldCamera cam, int now)
        {
            float c = Mathf.Cos(-cam.Angle), s = Mathf.Sin(-cam.Angle);
            if (kind == 1)
                foreach (var t in stars)
                {
                    var p = baker.Raw(cellOf("stars", t.Cell)); if (p == null) continue;
                    batch.Turned(p, t.X * c - t.Y * s, t.X * s + t.Y * c, t.Scale, 0, false, WorldBatch.White);
                }
            else if (kind == 2 && Clouds())
            {
                var p = baker.Raw(clouds); if (p == null) return;
                Vector2 U(float x, float y) => new Vector2((x * c + y * s - now * 0.01f) / 4, (-x * s + y * c - now * 0.01f) / 4); // the inverse of translate, then rotate
                Vector2 a = new Vector2(cam.Left, cam.Top), b = new Vector2(cam.Right, cam.Top), d = new Vector2(cam.Right, cam.Bottom), e = new Vector2(cam.Left, cam.Bottom);
                batch.Quad(p, a, b, d, e, U(a.x, a.y), U(b.x, b.y), U(d.x, d.y), U(e.x, e.y), WorldBatch.White, WorldBatch.None, WorldBatch.Repeat);
            }
        }
    }
}
