using System;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// The parts of Flash's BitmapData the AIR client bakes its sprites with: nearest scaling, GlowFilter, colour matrix. Rows go down.
    /// Colours are premultiplied floats, 4 to a pixel. One is reused for every bake, so baking makes no garbage.
    /// </summary>
    public sealed class Bitmap
    {
        public int W, H; public float[] Px = new float[0];
        private float[] alpha = new float[0], blurred = new float[0];

        public void Reset(int w, int h)
        {
            W = w; H = h; int n = w * h * 4;
            if (Px.Length < n) Px = new float[Mathf.NextPowerOfTwo(n)]; else Array.Clear(Px, 0, n);
        }

        public void Put(int x, int y, float r, float g, float b, float a)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            int i = (y * W + x) * 4; float keep = 1 - a;
            Px[i] = r * a + Px[i] * keep; Px[i + 1] = g * a + Px[i + 1] * keep; Px[i + 2] = b * a + Px[i + 2] * keep; Px[i + 3] = a + Px[i + 3] * keep;
        }

        /// <summary>
        /// GlowFilter(color, alpha, blur, blur, strength, 1): the shape's alpha, box blurred and made stronger, under the picture. A blur of 1.4 at
        /// strength 255 is the hard one pixel outline.
        /// </summary>
        public void Glow(int rgb, float opacity, float blur, float strength)
        {
            int n = W * H; if (alpha.Length < n) { alpha = new float[Mathf.NextPowerOfTwo(n)]; blurred = new float[alpha.Length]; }
            for (int i = 0; i < n; i++) alpha[i] = Px[i * 4 + 3];
            for (int y = 0; y < H; y++) Box(alpha, blurred, y * W, 1, W, blur);
            for (int x = 0; x < W; x++) Box(blurred, alpha, x, W, H, blur);
            float r = (rgb >> 16 & 255) / 255f, g = (rgb >> 8 & 255) / 255f, b = (rgb & 255) / 255f;
            for (int i = 0; i < n; i++)
            {
                float a = Math.Min(1, alpha[i] * strength) * opacity * (1 - Px[i * 4 + 3]);
                if (a <= 0.002f) continue; // Flash's 8 bit alpha has nothing smaller
                Px[i * 4] += r * a; Px[i * 4 + 1] += g * a; Px[i * 4 + 2] += b * a; Px[i * 4 + 3] += a;
            }
        }

        // One line of a box blur whose width need not be whole: the two end pixels count for the fraction.
        private static void Box(float[] from, float[] to, int start, int step, int count, float size)
        {
            float radius = (Math.Max(1, size) - 1) / 2; int whole = (int)radius; float part = radius - whole, scale = 1 / Math.Max(1, size), sum = 0;
            for (int k = 0; k < whole && k < count; k++) sum += from[start + k * step];
            for (int i = 0; i < count; i++)
            {
                if (i + whole < count) sum += from[start + (i + whole) * step];
                if (i - whole - 1 >= 0) sum -= from[start + (i - whole - 1) * step];
                float ends = 0;
                if (part > 0)
                {
                    if (i + whole + 1 < count) ends += from[start + (i + whole + 1) * step];
                    if (i - whole - 1 >= 0) ends += from[start + (i - whole - 1) * step];
                }
                to[start + i * step] = Math.Max(0, (sum + ends * part) * scale);
            }
        }

        /// <summary>MoreColorUtil's greyscaleFilterMatrix (paused, stasis, petrified) and redFilterMatrix (cursed).</summary>
        public void Grey(bool red)
        {
            for (int i = 0, n = W * H * 4; i < n; i += 4)
            {
                float v = Px[i] * 0.3f + Px[i + 1] * 0.59f + Px[i + 2] * 0.11f;
                Px[i] = v; Px[i + 1] = Px[i + 2] = red ? 0 : v;
            }
        }

        /// <summary>ColorTransform's offsets (0..1), as the red blinking of a player with little health.</summary>
        public void Add(float r, float g, float b)
        {
            for (int i = 0, n = W * H * 4; i < n; i += 4)
            {
                float a = Px[i + 3];
                Px[i] = Clamp(Px[i] + r * a, a); Px[i + 1] = Clamp(Px[i + 1] + g * a, a); Px[i + 2] = Clamp(Px[i + 2] + b * a, a);
            }
        }
        private static float Clamp(float v, float max) => v < 0 ? 0 : v > max ? max : v;

        public Color32 At(int x, int y)
        {
            int i = (y * W + x) * 4;
            return new Color32(Byte(Px[i]), Byte(Px[i + 1]), Byte(Px[i + 2]), Byte(Px[i + 3]));
        }
        private static byte Byte(float v) => v <= 0 ? (byte)0 : v >= 1 ? (byte)255 : (byte)(v * 255 + 0.5f);
    }
}
