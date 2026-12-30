using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.WorldView;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Colours as sRGB vectors, 0 to 1.</summary>
    public static class Hue
    {
        public static Vector3 Rgb(int hex) => new Vector3((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f);
        public static float Lum(Vector3 c) => c.x * 0.3f + c.y * 0.59f + c.z * 0.11f;
        /// <summary>Hue in degrees, saturation, value.</summary>
        public static Vector3 Hsv(Vector3 c)
        {
            float hi = Mathf.Max(c.x, Mathf.Max(c.y, c.z)), lo = Mathf.Min(c.x, Mathf.Min(c.y, c.z)), d = hi - lo, h = 0; if (d > 1e-5f) h = hi == c.x ? (c.y - c.z) / d : hi == c.y ? 2 + (c.z - c.x) / d : 4 + (c.x - c.y) / d; return new Vector3((h * 60 + 360) % 360, hi > 0 ? d / hi : 0, hi);
        }
        public static Vector3 From(float h, float s, float v) { h = (h % 360 + 360) % 360 / 60; float c = v * s, x = c * (1 - Mathf.Abs(h % 2 - 1)), m = v - c; Vector3 r = h < 1 ? new Vector3(c, x, 0) : h < 2 ? new Vector3(x, c, 0) : h < 3 ? new Vector3(0, c, x) : h < 4 ? new Vector3(0, x, c) : h < 5 ? new Vector3(x, 0, c) : new Vector3(c, 0, x); return r + Vector3.one * m; }
        public static float Apart(float a, float b) { float d = Mathf.Abs(a - b) % 360; return d > 180 ? 360 - d : d; }
        /// <summary>Paint green to leaf green: less poison, more sun. Other hues only lose a little strength.</summary>
        public static Vector3 Leafy(Vector3 c)
        {
            var h = Hsv(c); if (h.y > 0.25f && h.x > 65 && h.x < 185) { h.x = Mathf.Lerp(h.x, 86, h.x > 150 ? 0.25f : h.z > 0.7f ? 0.62f : 0.45f); h.y = Mathf.Min(0.66f, h.y * 0.80f); h.z = Mathf.Min(0.64f, 0.26f + h.z * 0.54f); } else { h.y *= h.y > 0.75f && h.z > 0.6f ? 0.80f : 0.92f; h.z = Mathf.Max(h.z, 0.10f); } return From(h.x, h.y, h.z);
        }
        /// <summary>Lights and enamel: as strong as it goes.</summary>
        public static Vector3 Vivid(Vector3 c, float least = 0.75f) { var h = Hsv(c); return From(h.x, h.y < 0.12f ? h.y : Mathf.Max(h.y, least), Mathf.Max(h.z, 0.9f)); }
        public static Color ToColor(Vector3 c) => new Color(c.x, c.y, c.z);
    }

    /// <summary>What a sprite tells: its outline and its colours by place.</summary>
    public sealed class PropInk
    {
        public struct Dot { public Vector3 C, H; public float U, V; } // place from 0 to 1, v up from the foot
        public readonly int W, H, X0, Y0, Wide, High; public readonly Dot[] Dots; public readonly Vector3 Main; private readonly Color32[] px;
        public PropInk(Cell c)
        {
            W = c.W; H = c.H; px = new Color32[W * H]; int x0 = W, x1 = -1, y0 = H, y1 = -1; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var p = px[y * W + x] = c.At(x, y); if (p.a <= 90) continue; x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
            if (x1 < 0) { x0 = y0 = 0; x1 = y1 = 0; } X0 = x0; Y0 = y0; Wide = x1 - x0 + 1; High = y1 - y0 + 1; var d = new List<Dot>(); var count = new Dictionary<int, int>();
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { var p = px[y * W + x]; if (p.a <= 90) continue; var v = new Vector3(p.r, p.g, p.b) / 255f; d.Add(new Dot { C = v, H = Hue.Hsv(v), U = (x - x0 + 0.5f) / Wide, V = 1 - (y - y0 + 0.5f) / High }); int k = p.r << 16 | p.g << 8 | p.b; count.TryGetValue(k, out int n); count[k] = n + 1; }
            Dots = d.ToArray(); Main = count.Count == 0 ? Vector3.one * 0.5f : Hue.Rgb(count.OrderByDescending(p => p.Value).ThenBy(p => p.Key).First().Key);
        }
        public bool Empty => Dots.Length == 0;
        public Vector3[] Pick(Func<Dot, bool> f) => Dots.Where(f).Select(d => d.C).ToArray();
        public Vector3 Mean(Func<Dot, bool> f, Vector3 none) { Vector3 s = Vector3.zero; int n = 0; foreach (var d in Dots) if (f(d)) { s += d.C; n++; } return n == 0 ? none : s / n; }
        public Vector3 All => Mean(d => true, Vector3.one * 0.5f);
        public float Share(Func<Dot, bool> f) => Dots.Length == 0 ? 0 : Dots.Count(f) / (float)Dots.Length;
        /// <summary>The colour nearest to a place, 0 to 1, v up.</summary>
        public Vector3 At(float u, float v) { float best = 1e9f; Vector3 c = Main; foreach (var d in Dots) { float q = (d.U - u) * (d.U - u) * Wide * Wide + (d.V - v) * (d.V - v) * High * High; if (q < best) { best = q; c = d.C; } } return c; }
        public Vector3 Dark => ByLight(0.12f); public Vector3 Light => ByLight(0.88f); public Vector3 Middle => ByLight(0.55f);
        private Vector3 ByLight(float at) => Dots.Length == 0 ? Main : Dots.OrderBy(d => Hue.Lum(d.C)).ElementAt((int)(at * (Dots.Length - 1))).C;
        /// <summary>The strongest colour: lights, paint, jewels.</summary>
        public Vector3 Strong => Dots.Length == 0 ? Main : Dots.OrderByDescending(d => d.H.y * d.H.z).First().C;
        /// <summary>Distinct colours of another hue than c's, the most frequent first.</summary>
        public Vector3[] Others(Vector3 c, float apart = 50, float strong = 0.4f) { float h = Hue.Hsv(c).x; return Dots.Where(d => d.H.y > strong && d.H.z > 0.35f && Hue.Apart(d.H.x, h) > apart).GroupBy(d => d.C).OrderByDescending(g => g.Count()).Select(g => g.Key).ToArray(); }
        public static bool White(Dot d) => d.H.z > 0.80f && d.H.y < 0.22f;
        public static bool Brown(Dot d) => d.H.z < 0.72f && (d.H.x < 48 || d.H.x > 335) && d.H.y > 0.18f || d.H.z < 0.16f;

        /// <summary>The sprite's colour at a place in its cell (0 to 1 with a margin of clear pixels), softly between the pixels; clear ones have no say.</summary>
        public Vector3 Soft(float u, float v, int margin)
        {
            float x = u * (W + 2 * margin) - margin - 0.5f, y = v * (H + 2 * margin) - margin - 0.5f; int bx = Mathf.FloorToInt(x), by = Mathf.FloorToInt(y); Vector3 s = Vector3.zero; float all = 0;
            for (int j = by - 1; j <= by + 2; j++) for (int i = bx - 1; i <= bx + 2; i++) { if (i < 0 || j < 0 || i >= W || j >= H) continue; var p = px[j * W + i]; if (p.a <= 90) continue; float g = Mathf.Exp(-((i - x) * (i - x) + (j - y) * (j - y)) * 2.6f); s += new Vector3(p.r, p.g, p.b) / 255f * g; all += g; }
            return all < 1e-6f ? Main : s / all;
        }
        public bool[] Solid() { var s = new bool[W * H]; for (int i = 0; i < s.Length; i++) s[i] = px[i].a > 90; return s; }
    }

    /// <summary>One prop to build: everything the forms look at.</summary>
    public sealed class PropSpec
    {
        public PropForm Form; public string Id = ""; public PropInk Ink; public Rng R; public int Variant; public float Px = 0.1f; /* tiles a pixel */ public bool Free; /* an enemy's: as large as its picture, whatever tile it stands on */ public bool Blocks, Snowy; // nobody can walk or shoot through its tile; it stands in the snow
        private HashSet<string> words; public bool Has(string any) { if (words == null) words = new HashSet<string>(Magic.ShotStyle.Words(Id)); foreach (string w in any.Split(' ')) if (words.Contains(w)) return true; return false; }
        /// <summary>The picture's own size in tiles.</summary>
        public float Wide => Ink.Wide * Px; public float High => Ink.High * Px;
    }
}
