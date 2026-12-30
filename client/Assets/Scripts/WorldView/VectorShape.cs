using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>Fills outlines with anti-aliasing, as Flash draws its vector shapes and embedded fonts: each pixel gets the share of it that lies inside.</summary>
    public sealed class VectorShape
    {
        private int w, h; private float[] area = new float[0]; private readonly List<Vector2> points = new List<Vector2>();

        public void Begin(int width, int height)
        {
            w = width; h = height; int n = (w + 2) * h;
            if (area.Length < n) area = new float[Mathf.NextPowerOfTwo(n)]; else Array.Clear(area, 0, n);
            points.Clear();
        }

        public void Point(float x, float y) => points.Add(new Vector2(x, y));
        public void Curve(float cx, float cy, float x, float y)
        {
            Vector2 a = points[points.Count - 1]; const int steps = 6;
            for (int i = 1; i <= steps; i++) { float t = i / (float)steps, u = 1 - t; Point(u * u * a.x + 2 * u * t * cx + t * t * x, u * u * a.y + 2 * u * t * cy + t * t * y); }
        }
        public void Close() { for (int i = 0; i < points.Count; i++) Edge(points[i], points[(i + 1) % points.Count]); points.Clear(); }

        // Each edge adds, on every row it crosses, how much of the row lies to its right; a running sum over the row then gives the coverage.
        private void Edge(Vector2 a, Vector2 b)
        {
            if (a.y == b.y) return;
            float dir = 1; if (a.y > b.y) { dir = -1; var t = a; a = b; b = t; }
            float slope = (b.x - a.x) / (b.y - a.y);
            for (int y = Math.Max(0, (int)a.y); y < h && y < b.y; y++)
            {
                float y0 = Math.Max(y, a.y), y1 = Math.Min(y + 1, b.y), dy = y1 - y0; if (dy <= 0) continue;
                float x0 = Mathf.Clamp(a.x + (y0 - a.y) * slope, 0, w), x1 = Mathf.Clamp(a.x + (y1 - a.y) * slope, 0, w);
                if (x0 > x1) { var t = x0; x0 = x1; x1 = t; }
                int row = y * (w + 2), first = (int)x0, last = (int)Math.Ceiling(x1);
                float d = dy * dir;
                if (last <= first + 1) { float mid = (x0 + x1) / 2 - first; area[row + first] += d * (1 - mid); area[row + first + 1] += d * mid; continue; }
                float per = d / (x1 - x0), before = 0, last0 = 0;
                for (int x = first; x < last; x++)
                {
                    float l = Math.Max(x, x0), r = Math.Min(x + 1, x1), run = per * (r - l), here = before + run * (x + 1 - (l + r) / 2);
                    area[row + x] += here - last0; last0 = here; before += run;
                }
                area[row + last] += d - last0;
            }
        }

        /// <summary>Puts what was filled into the picture in one colour.</summary>
        public void Fill(Bitmap to, int rgb, float opacity = 1)
        {
            float r = (rgb >> 16 & 255) / 255f, g = (rgb >> 8 & 255) / 255f, b = (rgb & 255) / 255f;
            for (int y = 0; y < h; y++)
            {
                float sum = 0;
                for (int x = 0, i = y * (w + 2); x < w; x++, i++) { sum += area[i]; float a = Math.Min(1, Math.Abs(sum)); if (a > 0.004f) to.Put(x, y, r, g, b, a * opacity); }
            }
        }
    }
}
