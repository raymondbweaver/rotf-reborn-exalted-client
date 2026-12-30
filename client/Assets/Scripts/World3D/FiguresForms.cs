using System;
using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>
    /// What a changed texture (AltTexture) means for the body. Many bosses take another form in the middle of a fight; other pictures are only the next step of a movement of the form they have, or nothing at all: then it has vanished.
    /// Every picture belongs to a form: 0 is how the enemy looks at first, and a picture unlike all forms before it begins a new one, named after its own id. One body is made for each form, not for each picture.
    /// </summary>
    public sealed class Forms
    {
        public const int Gone = -1;
        /// <summary>The form each picture belongs to; pictures: by id, 0 the first look. Null or blank ones are Gone.</summary>
        public static Dictionary<int, int> Of(IEnumerable<KeyValuePair<int, Flat>> pictures)
        {
            var to = new Dictionary<int, int>(); var roots = new List<(int id, Color32[] px)>(); var list = new List<KeyValuePair<int, Flat>>(pictures); list.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var q in list)
            {
                if (q.Value == null || Blank(q.Value)) { to[q.Key] = Gone; continue; } var px = Stand(q.Value); int best = -1; float most = 0; for (int i = 0; i < roots.Count; i++) { Alike(roots[i].px, px, out float outline, out float colours); if (!Same(outline, colours)) continue; float all = outline * 0.5f + colours * 0.5f; if (all > most) { most = all; best = i; } }
                if (best < 0) { roots.Add((q.Key, px)); to[q.Key] = q.Key; } else to[q.Key] = roots[best].id;
            }
            return to;
        }
        /// <summary>The same creature in another posture: its colours stay, or its outline does and most of its colours.</summary>
        public static bool Same(float outline, float colours) => colours > 0.62f && outline > 0.12f || outline > 0.62f && colours > 0.45f;
        public static bool Blank(Flat f) { int n = 0; foreach (var c in f.Px) if (c.a > 90 && ++n > 3) return false; return true; }
        private const int N = 32;
        /// <summary>A picture at its own size, its feet on the same ground in the middle of a larger one.</summary>
        private static Color32[] Stand(Flat f) { var o = new Color32[N * N]; int low = 0; for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) if (f.At(x, y).a > 90) low = y; int dx = (N - f.W) / 2, dy = N - 2 - low; for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) { int i = x + dx, j = y + dy; if (i >= 0 && j >= 0 && i < N && j < N) o[j * N + i] = f.At(x, y); } return o; }
        private static void Alike(Color32[] x, Color32[] y, out float outline, out float colours)
        {
            outline = 0; for (int dy = -1; dy <= 1; dy++) for (int dx = -3; dx <= 3; dx++) { int both = 0, any = 0; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { bool p = x[j * N + i].a > 90, q = i + dx >= 0 && i + dx < N && j + dy >= 0 && j + dy < N && y[(j + dy) * N + i + dx].a > 90; if (p && q) both++; if (p || q) any++; } if (any > 0) outline = Math.Max(outline, both / (float)any); }
            Span<float> h = stackalloc float[64], k = stackalloc float[64]; h.Clear(); k.Clear(); float s = 0, t = 0; foreach (var c in x) if (c.a > 90) { h[(c.r >> 6) << 4 | (c.g >> 6) << 2 | c.b >> 6]++; s++; } foreach (var c in y) if (c.a > 90) { k[(c.r >> 6) << 4 | (c.g >> 6) << 2 | c.b >> 6]++; t++; } colours = 0; if (s > 0 && t > 0) for (int i = 0; i < 64; i++) colours += Math.Min(h[i] / s, k[i] / t);
        }
        public static void Alike(Flat a, Flat b, out float outline, out float colours) => Alike(Stand(a), Stand(b), out outline, out colours);
        /// <summary>How high a picture stands beside the first of its form, 0 to 1 and more: below 1 it kneels, sinks or is only just coming up.</summary>
        public static float Stature(Flat form, Flat now) { int High(Flat f) { int a = f.H, b = -1; for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++) if (f.At(x, y).a > 90) { a = Math.Min(a, y); b = y; } return b - a + 1; } int h = High(form); return h <= 0 ? 1 : High(now) / (float)h; }
    }
}
