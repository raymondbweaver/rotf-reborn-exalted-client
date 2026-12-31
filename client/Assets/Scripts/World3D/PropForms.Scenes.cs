using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.World3D
{
    /// <summary>Small scenes for the open land, four to seven tiles wide, each made as one: broad low forms, a few things of size, small ones round them, bare ground between. Nothing stands higher than 0.3, one walks over all of it.</summary>
    public static partial class PropForms
    {
        /// <summary>The scenes and the grounds they suit. In snow they are built snowy.</summary>
        public static readonly (string Kind, Soil[] On)[] Scenes =
        {
            ("scene_slabs", new[] { Soil.Sand }), ("scene_agaves", new[] { Soil.Sand }), ("scene_carcass", new[] { Soil.Sand }),
            ("scene_snowshelf", new[] { Soil.Snow, Soil.Ice }), ("scene_snowwagon", new[] { Soil.Snow }), ("scene_snowfirs", new[] { Soil.Snow }),
            ("scene_shelves", new[] { Soil.Rock, Soil.Earth }), ("scene_boulders", new[] { Soil.Rock, Soil.Earth, Soil.Grass }), ("scene_roots", new[] { Soil.Earth, Soil.Grass })
        };

        private static Vector3 Side(Vector3 d) => V3(-d.z, 0, d.x).normalized;
        private static Vector3[] Winding(Rng r, float length, float bend, int n) { float a = r.F() * 6, b = r.Off(1); return Enumerable.Range(0, n).Select(i => { float t = i / (n - 1f) * 2 - 1; return V3(t * length / 2, 0, bend * (Mathf.Sin(t * 2.1f + a) - Mathf.Sin(a)) + b * bend * t * t); }).ToArray(); }
        /// <summary>Ground heaped along a line: heights across it from side to side, each with how light it is there. The ends run out.</summary>
        private static void Along(PropMaker m, Vector3[] p, float[] across, float[] high, float[] tone, float wide = 1, float rough = 0)
        {
            int n = p.Length, k = across.Length; float g = m.Ground, s = m.Snow, mo = m.Moss; m.Ground = 1; m.Snow = m.Moss = 0; m.Of(Mat.Soil, earth, 0.92f); Vector3 At(int i, int j) { Vector3 d = p[Mathf.Min(n - 1, i + 1)] - p[Mathf.Max(0, i - 1)]; float t = i / (n - 1f) * 2 - 1, f = Sure.Powf(Mathf.Clamp01(1 - t * t), 0.6f), w = wide * (0.45f + 0.55f * f) * (1 + rough * Mathf.Sin(i * 1.7f + j * 0.6f)); Vector3 q = p[i] + Side(d) * across[j] * w; q.y = (high[j] + 0.02f) * f * (1 + rough * Mathf.Sin(i * 2.3f + 1)) - 0.02f; return q; }
            m.Strip(n, k, (i, j) => { m.C = earth * tone[j]; return At(i, j); }, (i, j, q) => { Vector3 a = At(Mathf.Min(n - 1, i + 1), j) - At(Mathf.Max(0, i - 1), j), b = At(i, Mathf.Min(k - 1, j + 1)) - At(i, Mathf.Max(0, j - 1)), v = Vector3.Cross(b, a); return v.y < 0 ? -v : v; }); m.Ground = g; m.Snow = s; m.Moss = mo;
        }
        /// <summary>Sand or snow the wind has laid against something: round, darker in its own shade.</summary>
        private static void Dune(PropMaker m, Rng r, Vector3 c, float length, float wide, float high, float turn)
        {
            const int rows = 25; float bow = r.R(0.10f, 0.22f) * length * (r.Is(0.5f) ? 1 : -1), a = r.F() * 6; var q = PropMaker.Spin(turn); var p = Enumerable.Range(0, rows).Select(i => { float t = i / (rows - 1f) * 2 - 1; return c + q * V3(t * length / 2, 0, bow * t * t + 0.03f * length * Mathf.Sin(t * 4 + a)); }).ToArray();
            float[] x = { -1.0f, -0.86f, -0.70f, -0.54f, -0.38f, -0.24f, -0.12f, -0.03f, 0.04f, 0.11f, 0.19f, 0.28f, 0.38f, 0.50f, 0.62f }; float Up(float u) => u < 0 ? Sure.Powf(Mathf.Max(0, Mathf.Cos(Mathf.Clamp01(-u) * Mathf.PI / 2)), 2.2f) : Sure.Powf(Mathf.Max(0, Mathf.Cos(Mathf.Clamp01(u / 0.62f) * Mathf.PI / 2)), 1.6f); Along(m, p, x, x.Select(u => high * Up(u)).ToArray(), x.Select(u => u < 0.02f ? Mathf.Lerp(1.0f, 1.09f, Up(u)) : Mathf.Lerp(0.94f, 0.80f, Mathf.Sin(Mathf.Clamp01(u / 0.62f) * Mathf.PI))).ToArray(), wide, 0.05f);
        }
        /// <summary>The broken edge of a dry stream bed: it rises gently from outside and falls off steeply on the inner side (the line's left when side is 1).</summary>
        private static void Bank(PropMaker m, Vector3[] p, float side, float off, float high)
        {
            float[] x = { 0.95f, 0.70f, 0.45f, 0.25f, 0.10f, 0.03f, 0.0f, -0.05f, -0.09f, -0.17f }, h = { 0, 0.16f, 0.45f, 0.78f, 0.97f, 1.0f, 0.90f, 0.40f, 0.14f, 0 }, t = { 1, 1.02f, 1.05f, 1.08f, 1.10f, 1.04f, 0.72f, 0.52f, 0.58f, 0.75f }; var a = x.Select(v => side * (off + v)).ToArray(); Along(m, p, a, h.Select(v => v * high).ToArray(), t, 1, 0.09f);
        }
        /// <summary>The bed itself: clay that dried into plates, their rims curled up.</summary>
        private static void Clay(PropMaker m, Rng r, Vector3[] p, float wide)
        {
            Along(m, p, new[] { -wide * 1.15f, -wide * 0.7f, 0, wide * 0.7f, wide * 1.15f }, new[] { 0, 0.012f, 0.012f, 0.012f, 0 }, new[] { 0.8f, 0.44f, 0.40f, 0.44f, 0.8f }); int n = p.Length; var sites = new List<Vector2>(); // each plate is the ground nearer to its middle than to any other
            for (int t = 0; t < 900 && sites.Count < 95; t++) { float f = r.F() * (n - 1), z = r.Off(1); int i = Mathf.Min(n - 2, (int)f); Vector3 d = p[i + 1] - p[i]; float e = f / (n - 1) * 2 - 1, w = wide * (0.30f + 0.70f * Sure.Sqrtf(Mathf.Clamp01(1 - e * e))); Vector3 q = Vector3.Lerp(p[i], p[i + 1], f - i) + Side(d) * z * w; var at = new Vector2(q.x, q.z); float least = r.R(0.17f, 0.32f); bool free = true; foreach (var o in sites) if ((o - at).sqrMagnitude < least * least) { free = false; break; } if (free) sites.Add(at); }
            float gr = m.Ground; m.Ground = 1; foreach (var c in sites)
            {
                if (r.Is(0.05f)) continue; var cell = new List<Vector2>(); for (int i = 0; i < 9; i++) cell.Add(c + new Vector2(Mathf.Cos(i * 0.698f), Mathf.Sin(i * 0.698f)) * r.R(0.16f, 0.21f)); foreach (var o in sites) { Vector2 d = o - c; float l = d.magnitude; if (l < 1e-4f || l > 0.6f) continue; d /= l; float k = l * 0.5f - 0.011f; var cut = new List<Vector2>(); for (int i = 0; i < cell.Count; i++) { Vector2 a = cell[i], b = cell[(i + 1) % cell.Count]; float da = Vector2.Dot(a - c, d) - k, db = Vector2.Dot(b - c, d) - k; if (da <= 0) cut.Add(a); if (da < 0 != db < 0) cut.Add(a + (b - a) * (da / (da - db))); } cell = cut; if (cell.Count < 3) break; } if (cell.Count < 3) continue;
                m.Of(Mat.Soil, earth * r.R(0.94f, 1.22f), 0.9f); float y = 0.030f + r.R(0, 0.010f); int first = m.Vert(V3(c.x, y - 0.004f, c.y), Vector3.up, 0.2f), count = cell.Count; for (int i = 0; i < count; i++) { Vector2 q = cell[i], o = (q - c).normalized; m.Vert(V3(q.x - o.x * 0.012f, y + 0.006f, q.y - o.y * 0.012f), V3(-o.x * 0.25f, 1, -o.y * 0.25f), 0.2f); } for (int i = 0; i < count; i++) m.Tri(first, first + 1 + i, first + 1 + (i + 1) % count); m.C *= 0.62f; for (int i = 0; i < count; i++) { Vector2 a = cell[i], b = cell[(i + 1) % count]; Vector2 oa = (a - c).normalized, ob = (b - c).normalized; int v = m.Vert(V3(a.x - oa.x * 0.012f, y + 0.006f, a.y - oa.y * 0.012f), V3(oa.x, 0.5f, oa.y)); m.Vert(V3(b.x - ob.x * 0.012f, y + 0.006f, b.y - ob.y * 0.012f), V3(ob.x, 0.5f, ob.y)); m.Vert(V3(b.x, 0.004f, b.y), V3(ob.x, 0.2f, ob.y)); m.Vert(V3(a.x, 0.004f, a.y), V3(oa.x, 0.2f, oa.y)); m.Quad(v, v + 1, v + 2, v + 3); }
            }
            m.Ground = gr;
        }
        /// <summary>An agave or its dead brother: thick leaves in a rosette.</summary>
        private static void Agave(PropMaker m, Rng r, Vector3 at, float size, bool dead)
        {
            float s = m.Snow, mo = m.Moss; m.Snow = m.Moss = 0; Vector3 c = dead ? Hue.Rgb(0x8A7450) : Hue.Rgb(new[] { 0x5E7A5C, 0x6C8258, 0x587264 }[r.I(3)]); int n = dead ? 13 : 24; for (int i = 0; i < n; i++) { float u = i / (float)n, a = i * 2.39996f; m.Of(Mat.Blade, Vary(c, r, 0.12f) * Mathf.Lerp(0.8f, 1.1f, u), 0.5f); m.Blade(at + V3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.02f, V3(Mathf.Cos(a), Mathf.Lerp(0.25f, 2.4f, u) * (dead ? 0.5f : 1), Mathf.Sin(a)), size * Mathf.Lerp(1.05f, 0.75f, u) * r.R(0.85f, 1.1f), size * 0.20f, dead ? 95 : Mathf.Lerp(28, 5, u), 4, Vector3.Lerp(m.C * 1.25f, Hue.Rgb(0xB8A878), 0.35f), 0.30f, 0.03f, 0.40f); } m.Snow = s; m.Moss = mo;
        }
        /// <summary>Dry brush: a low tangle of thin branches.</summary>
        private static void Brush(PropMaker m, Rng r, Vector3 at, float size, Vector3 c)
        {
            for (int i = 0; i < 13; i++) { Vector3 d = (r.Around() + V3(0, r.R(0.15f, 0.9f), 0)).normalized, e = at + d * size * r.R(0.6f, 1.1f); e.y = Mathf.Min(e.y, 0.29f); Vector3 mid = Vector3.Lerp(at, e, 0.5f) + r.Ball() * size * 0.10f; m.Of(Mat.Bark, Vary(c, r, 0.2f), 0.95f); m.Tube(new[] { at, mid, e }, new[] { 0.010f, 0.007f, 0.002f }, 4); for (int k = 0; k < 4; k++) { Vector3 b = Vector3.Lerp(mid, e, k * 0.28f), w = b + (d + r.Ball()).normalized * size * r.R(0.18f, 0.36f); w.y = Mathf.Clamp(w.y, 0.01f, 0.29f); m.Stick(b, w, 0.004f, 0.0015f, 3); } }
        }
        /// <summary>A boulder of which only the back looks out of the ground.</summary>
        private static void Sunk(PropMaker m, Rng r, Vector3 at, float wide, float high, Vector3 c) { m.Of(Mat.Cliff, Vary(c, r, 0.12f), 0.9f); float deep = wide * 0.55f; m.In(at + V3(0, high - deep, 0), PropMaker.Turn(r.Around(), r.R(0, 10)), 1, () => { var k = r.F() * 0.3f + 0.75f; m.Warp = v => { v.y = Mathf.Min(v.y, deep * 0.97f); return v; }; m.Rock(Vector3.zero, V3(wide, deep * 1.12f, wide * k), r, 11, 3, 0.10f, 0.84f); m.Warp = null; }); }
        /// <summary>A rock slab that leans out of the ground.</summary>
        private static void Lean(PropMaker m, Rng r, Vector3 at, float wx, float wz, float turn, float tilt, Vector3 c)
        {
            float a = r.F() * 6, b = r.F() * 6; m.Of(Mat.Cliff, Vary(c, r, 0.12f), 0.9f); m.In(at, PropMaker.Spin(turn) * PropMaker.Turn(V3(1, 0, 0), -tilt), 1, () => { Plate(m, r, Vector3.zero, wx, wz, -0.22f, 0.10f, 15, 0.032f, -0.05f, 0, Enumerable.Range(0, 15).Select(i => { float t = i * 6.28319f / 15; return (1 + 0.13f * Mathf.Sin(t * 2 + a) + 0.10f * Mathf.Sin(t * 3 + b)) / Mathf.Max(Mathf.Abs(Mathf.Cos(t)), Mathf.Abs(Mathf.Sin(t))) * 0.86f; }).ToArray()); });
        }
        /// <summary>A ledge of flat rock along a line, in steps that go up to one side.</summary>
        private static void Shelf(PropMaker m, Rng r, Vector3[] p, int steps, float rise, float deep, Vector3 c)
        {
            float length = (p[p.Length - 1] - p[0]).magnitude; for (int s = 0; s < steps; s++) { float t = 0.06f + 0.05f * s; while (t < 0.94f - 0.05f * s) { float w = r.Is(0.3f) ? r.R(0.26f, 0.40f) : r.R(0.50f, 1.05f), u = Mathf.Min(0.97f, t + w / length); int i = Mathf.Clamp((int)(u * (p.Length - 1)), 1, p.Length - 2); Vector3 q = Vector3.Lerp(p[i - 1], p[i], 0.5f), d = (p[i + 1] - p[i - 1]).normalized, o = Side(d); float back = s * deep * 0.62f + r.Off(0.09f), z = deep * r.R(0.80f, 1.15f), top = rise * (s + 1) + r.Off(rise * 0.13f); if (r.Is(0.10f)) { t = u; continue; } float a = r.F() * 6; m.Of(Mat.Cliff, Vary(c, r, 0.14f), 0.9f); m.In(q + o * (back + z * 0.55f), PropMaker.Spin(Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg + r.Off(9)) * PropMaker.Turn(r.Around(), r.R(0, 2.5f)), 1, () => Plate(m, r, Vector3.zero, w * 1.12f, z, -0.08f, Mathf.Min(0.285f, top), 11, 0.022f, 0.01f, 0, Enumerable.Range(0, 11).Select(k => { float v = k * 6.28319f / 11; return (1 + 0.09f * Mathf.Sin(v * 3 + a) + r.Off(0.12f)) / Mathf.Max(Mathf.Abs(Mathf.Cos(v)), Mathf.Abs(Mathf.Sin(v))) * 0.86f; }).ToArray())); t = u + (w * 0.72f) / length; } }
        }
        private static void Gravel(PropMaker m, Rng r, Func<Vector3> at, int n, float least, float most, Vector3 c) { for (int i = 0; i < n; i++) { float b = Mathf.Lerp(least, most, Sure.Powf(r.F(), 2.2f)); m.Of(Mat.Stone, Vary(c, r, 0.2f), 0.9f); Pebble(m, r, at() + V3(0, b * 0.15f, 0), V3(b, b * r.R(0.5f, 0.75f), b * r.R(0.7f, 0.95f)), b > 0.07f ? 2 : 1); } }
        private static void PoolAt(PropMaker m, Rng r, Vector3 at, float turn, float wx, float wz, bool ice, bool snowy) => m.In(at, PropMaker.Spin(turn), 1, () => Basin(m, r, wx, wz, () => { m.Snow = m.Moss = 0; m.Of(ice ? Mat.Ice : Mat.Pool, ice ? Hue.Rgb(0x6F95B0) : Hue.Rgb(0x33291E), 0.08f); }, snowy, ice ? 0.05f : 0.03f, ice ? 0.42f : 0.36f));
        /// <summary>A fir's branch on the ground, its needles still on it.</summary>
        private static void FirBranch(PropMaker m, Rng r, Vector3 at, float turn, float l, bool snowy)
        {
            m.In(at, PropMaker.Spin(turn), 1, () => { m.Snow = 0; m.Of(Mat.Bark, Hue.Rgb(0x4E3C2C), 0.95f); m.Tube(Bow(V3(0, 0.03f, 0), V3(l, 0.04f, 0), V3(0, 0.03f, r.Off(0.10f)), 5), Thin(0.022f, 0.004f, 5), 5); Vector3 g = Hue.Rgb(r.Is(0.25f) ? 0x6A5A34 : 0x3E5634); m.Snow = snowy ? 0.17f : 0; for (int i = 0; i < 9; i++) { float t = 0.16f + 0.80f * i / 9f, side = i % 2 * 2 - 1; m.Of(Mat.Leaf, Vary(g, r, 0.2f), 0.6f); m.Frond(V3(l * t, 0.045f, 0), V3(0.85f, r.R(0.0f, 0.22f), side * r.R(0.6f, 0.95f)), l * 0.52f * (1.15f - t * 0.6f), l * 0.30f, 18, 3, LeafCell.Needles, 0.28f, 0.6f, 0.02f, 0.8f); } m.C = g; m.Frond(V3(l * 0.7f, 0.045f, 0), V3(1, 0.05f, 0), l * 0.45f, l * 0.30f, 14, 3, LeafCell.Needles, 0.28f, 0.7f, 0.02f, 0.7f); });
        }
        private static void Barrel(PropMaker m, Rng r, Vector3 at, float turn, float size)
        {
            m.In(at + V3(0, size * 0.32f, 0), PropMaker.Spin(turn) * PropMaker.Turn(V3(0, 0, 1), 88), 1, () => { m.Of(Mat.Wood, Vary(Hue.Rgb(0x75563C), r, 0.12f), 0.8f); float t = size * 0.36f, h = size; m.Lathe(16, 16, 0.02f, new[] { 0.001f, -h * 0.47f, t * 0.78f, -h * 0.47f, t * 0.80f, -h * 0.5f, t * 0.97f, -h * 0.22f, t, 0, t * 0.97f, h * 0.22f, t * 0.80f, h * 0.5f, t * 0.78f, h * 0.47f, 0.001f, h * 0.47f }); m.Of(Mat.Metal, Hue.Rgb(0x6A5040), 0.7f); foreach (float f in new[] { -0.38f, -0.15f, 0.15f, 0.38f }) { float e = t * (1.005f - 0.75f * f * f); m.Lathe(18, e, h * f - 0.012f, e + 0.007f, h * f, e, h * f + 0.012f); } });
        }

        private static bool Scenery(PropMaker m, Rng r, string kind, int variant, bool snowy)
        {
            Vector3 rock = Hue.Rgb(new[] { 0x8A7E6E, 0x7A7670, 0x94826A, 0x6F6C68 }[variant % 4]), dead = Hue.Rgb(new[] { 0x6A5846, 0x5E5044, 0x776552 }[variant % 3]); m.Ground = 0.6f; m.Snow = snowy ? 0.26f : 0; m.Moss = 0; float s0 = m.Snow;
            switch (kind)
            {
                case "scene_slabs":
                {
                    var bed = Winding(r, 6.4f, 0.55f, 19).Select(q => q + V3(0, 0, -1.25f)).ToArray(); Clay(m, r, bed, 0.52f); Bank(m, bed, 1, 0.56f, 0.15f); Bank(m, bed, -1, 0.56f, 0.10f);
                    float x = -2.3f; for (int i = 0; i < 5; i++) { float w = r.R(0.42f, 0.78f), z = 0.95f + 0.35f * Mathf.Sin(i * 1.3f + variant) + r.Off(0.15f); Lean(m, r, V3(x + w, 0.035f, z), w, r.R(0.42f, 0.66f), r.Off(24), r.R(6, 13), rock); Dune(m, r, V3(x + w, 0, z + 0.62f), w * 3.0f, 0.62f, r.R(0.10f, 0.16f), 180 + r.Off(14)); x += w * 1.75f + r.R(0.02f, 0.25f); }
                    Lean(m, r, V3(0.6f, 0.02f, 2.05f), 0.38f, 0.30f, 40, 9, rock); Dune(m, r, V3(-1.6f, 0, 2.2f), 2.6f, 0.75f, 0.17f, 12); Gravel(m, r, () => V3(r.Off(2.6f), 0, r.R(0.1f, 1.9f)), 26, 0.02f, 0.11f, rock); Agave(m, r, V3(-2.75f, 0, 0.55f), 0.33f, false); Agave(m, r, V3(1.15f, 0, 1.75f), 0.26f, true); Tufts(m, r, () => V3(r.Off(2.8f), 0, r.R(-0.35f, 1.8f)), 9, true); break;
                }
                case "scene_agaves":
                {
                    Vector3 c = V3(-0.35f, 0, 0.2f); Sunk(m, r, c, 0.92f, 0.29f, rock); Sunk(m, r, c + V3(1.25f, 0, -0.35f), 0.62f, 0.24f, rock); Sunk(m, r, c + V3(-1.15f, 0, -0.45f), 0.46f, 0.19f, rock); Sunk(m, r, c + V3(0.55f, 0, 0.95f), 0.42f, 0.15f, rock); Sunk(m, r, c + V3(2.15f, 0, 0.45f), 0.30f, 0.12f, rock); Dune(m, r, c + V3(0.2f, 0, 1.25f), 3.6f, 0.95f, 0.17f, 186); Dune(m, r, c + V3(-1.9f, 0, 0.6f), 2.0f, 0.65f, 0.12f, 150);
                    for (int i = 0; i < 6; i++) { float a = i * 1.05f + r.Off(0.35f), q = r.R(1.25f, 1.95f); Agave(m, r, c + V3(Mathf.Cos(a) * q * 1.2f + 0.3f, 0, Mathf.Sin(a) * q * 0.85f), r.R(0.22f, 0.40f), i % 4 == 3); } for (int i = 0; i < 4; i++) { float a = i * 1.6f + 0.6f + r.Off(0.3f); Brush(m, r, c + V3(Mathf.Cos(a) * 2.2f, 0.01f, Mathf.Sin(a) * 1.45f), r.R(0.26f, 0.40f), dead); }
                    Gravel(m, r, () => { float a = r.F() * 6.28f, q = r.R(0.9f, 2.4f); return c + V3(Mathf.Cos(a) * q, 0, Mathf.Sin(a) * q * 0.7f); }, 34, 0.018f, 0.12f, rock); Tufts(m, r, () => { float a = r.F() * 6.28f, q = r.R(0.95f, 2.2f); return c + V3(Mathf.Cos(a) * q, 0, Mathf.Sin(a) * q * 0.75f); }, 10, true); break;
                }
                case "scene_carcass":
                {
                    Landmark(m, r, "giantbones", variant, snowy); m.Snow = s0; m.Moss = 0; Dune(m, r, V3(0.7f, 0, 0.95f), 4.4f, 1.15f, 0.21f, 172); Dune(m, r, V3(-2.2f, 0, 0.75f), 1.9f, 0.6f, 0.13f, 205); Dune(m, r, V3(1.9f, 0, -1.25f), 2.6f, 0.8f, 0.13f, 8);
                    // a hide in rags over some of the ribs, spears that brought it down
                    Sheet(m, r, V3(0.05f, 0.075f, -0.30f), 12, 0.62f, 0.34f, Hue.Rgb(0x5A4434), 0.05f, 0.35f); for (int i = 0; i < 3; i++) { float a = 0.5f + i * 0.75f; Vector3 o = V3(-0.9f + i * 0.75f, 0.0f, -0.55f + r.Off(0.15f)), d = V3(Mathf.Cos(a + 2.4f), 0.10f, -Mathf.Sin(a) - 0.35f).normalized; m.Of(Mat.Wood, dead * 1.05f, 0.85f); m.Stick(o + V3(0, 0.06f, 0), o + d * r.R(0.7f, 1.05f) + V3(0, 0.04f, 0), 0.013f, 0.011f, 6); }
                    Sunk(m, r, V3(2.55f, 0, 0.35f), 0.42f, 0.17f, rock); Sunk(m, r, V3(-2.9f, 0, -0.75f), 0.34f, 0.14f, rock); Gravel(m, r, () => V3(r.Off(3.0f), 0, r.Off(1.7f)), 18, 0.02f, 0.09f, rock); Brush(m, r, V3(2.3f, 0.01f, -0.75f), 0.34f, dead); Tufts(m, r, () => V3(r.Off(2.9f), 0, r.Off(1.6f)), 7, true); break;
                }
                case "scene_snowshelf": case "scene_shelves":
                {
                    bool ice = kind == "scene_snowshelf"; m.Moss = ice ? 0 : 0.10f; var line = Winding(r, 6.0f, 0.65f, 25).Select(q => q + V3(0, 0, -0.15f)).ToArray(); Shelf(m, r, line, 3, 0.090f, 0.66f, rock); if (!ice) { var low = Winding(r, 3.8f, 0.4f, 17).Select(q => q + V3(0.9f, 0, -1.75f)).ToArray(); Shelf(m, r, low, 2, 0.080f, 0.50f, rock * 0.95f); }
                    m.Moss = 0; Dune(m, r, V3(-0.7f, 0, 1.75f), 4.8f, 1.05f, ice ? 0.24f : 0.14f, 184); if (ice) { Dune(m, r, V3(2.4f, 0, 0.9f), 2.0f, 0.7f, 0.16f, 160); PoolAt(m, r, V3(-0.55f, 0, -1.05f), 8 + r.Off(12), 1.25f, 0.46f, true, true); m.Snow = 0; for (int i = 0; i < 40; i++) { int k = 2 + r.I(21); m.Of(Mat.Ice, Hue.Rgb(0xA9CADC), 0.08f); Vector3 q = line[k] + V3(r.Off(0.12f), 0.085f + (i & 1) * 0.0f, 0.015f + r.Off(0.03f)); m.Stick(q, q - V3(0, r.R(0.04f, 0.09f), 0), 0.010f, 0.001f, 5); } m.Snow = s0; FirBranch(m, r, V3(1.6f, 0, -0.75f), r.R(-40, 20), 0.55f, true); }
                    else { PoolAt(m, r, V3(-1.35f, 0, -1.05f), r.Off(14), 0.95f, 0.38f, false, false); m.Snow = 0; }
                    m.Moss = ice ? 0 : 0.08f; Gravel(m, r, () => V3(r.Off(2.8f), 0, r.R(-1.5f, -0.35f)), 34, 0.02f, 0.13f, rock); Sunk(m, r, V3(2.5f, 0, -0.95f), 0.40f, 0.19f, rock); Sunk(m, r, V3(-2.7f, 0, -0.8f), 0.33f, 0.15f, rock); Tufts(m, r, () => V3(r.Off(2.8f), 0, r.R(-1.4f, 1.6f)), ice ? 6 : 13, ice); break;
                }
                case "scene_snowwagon":
                {
                    for (int side = -1; side <= 1; side += 2) { var rut = Enumerable.Range(0, 27).Select(i => { float t = i / 26f; return V3(0.9f + t * 3.6f, 0, side * 0.36f - 0.1f - 0.75f * t * t); }).ToArray(); Along(m, rut, new[] { -0.17f, -0.10f, -0.065f, -0.045f, 0.045f, 0.065f, 0.10f, 0.17f }, new[] { 0, 0.045f, 0.038f, 0.006f, 0.006f, 0.038f, 0.045f, 0 }, new[] { 1, 1.06f, 0.82f, 0.60f, 0.60f, 0.82f, 1.06f, 1 }, 1, 0.10f); }
                    m.In(V3(-1.1f, 0, 0.1f), Quaternion.identity, 1, () => Landmark(m, r, "wreck", variant, snowy)); m.Snow = s0 * 0.7f; m.Moss = 0; Dune(m, r, V3(-1.4f, 0, 0.75f), 3.4f, 1.0f, 0.22f, 176); Dune(m, r, V3(-2.6f, 0, -1.2f), 1.7f, 0.6f, 0.15f, 30); Barrel(m, r, V3(0.55f, 0, -1.35f), 25 + r.Off(30), 0.40f); Barrel(m, r, V3(0.95f, 0, 1.05f), 100 + r.Off(30), 0.36f);
                    // the shaft where the horses were, a lantern gone out
                    m.Of(Mat.Wood, dead, 0.88f); m.Tube(new[] { V3(0.35f, 0.10f, 0.0f), V3(1.3f, 0.07f, 0.10f), V3(2.0f, 0.03f, 0.02f) }, new[] { 0.032f, 0.030f, 0.026f }, 7); m.Tube(new[] { V3(1.9f, 0.04f, -0.42f), V3(1.93f, 0.055f, 0.0f), V3(1.9f, 0.04f, 0.44f) }, new[] { 0.020f, 0.026f, 0.020f }, 7); Gravel(m, r, () => V3(r.Off(2.8f), 0, r.Off(1.7f)), 9, 0.03f, 0.10f, rock); Tufts(m, r, () => V3(r.Off(3.0f), 0, r.Off(1.7f)), 6, true); break;
                }
                case "scene_snowfirs":
                {
                    Sunk(m, r, V3(-0.9f, 0, 0.55f), 0.78f, 0.29f, rock); Sunk(m, r, V3(0.25f, 0, 0.95f), 0.52f, 0.22f, rock); Sunk(m, r, V3(-2.0f, 0, 0.15f), 0.40f, 0.17f, rock); Sunk(m, r, V3(1.9f, 0, -0.95f), 0.36f, 0.15f, rock); Dune(m, r, V3(-0.6f, 0, 1.5f), 3.9f, 1.0f, 0.22f, 182); Dune(m, r, V3(2.1f, 0, 0.7f), 2.0f, 0.7f, 0.14f, 200);
                    // a young fir the storm laid down
                    m.Snow = s0 * 0.6f; m.Of(Mat.Bark, Hue.Rgb(0x54402F), 0.95f); Vector3 a = V3(-1.75f, 0.075f, -1.15f), b = V3(1.35f, 0.045f, -0.30f), d = (b - a).normalized, o = Side(d); var trunk = Bow(a, b, V3(0, 0.03f, 0.10f), 9); m.Tube(trunk, Thin(0.070f, 0.010f, 9), 9, 0.08f); for (int i = 0; i < 6; i++) m.Prism(a - d * 0.02f, -d + r.Ball() * 0.35f, r.R(0.06f, 0.15f), 0.016f, 4, r, 0.8f);
                    Vector3 g = Hue.Rgb(0x3A5231); for (int i = 0; i < 46; i++) { float t = 0.16f + 0.82f * (i + r.F()) / 46f, l = Mathf.Lerp(0.78f, 0.14f, t) * r.R(0.8f, 1.15f), side = i % 2 * 2 - 1; Vector3 q = trunk[Mathf.Min(8, (int)(t * 8.99f))]; q = Vector3.Lerp(q, trunk[Mathf.Min(8, (int)(t * 8.99f) + 1)], t * 8.99f % 1); m.Snow = s0 * 0.75f; m.Of(Mat.Leaf, Vary(r.Is(0.12f) ? Hue.Rgb(0x6A5434) : g, r, 0.2f), 0.6f); m.Frond(q, d * 0.75f + o * side * r.R(0.6f, 1.0f) + V3(0, r.R(-0.05f, 0.25f), 0), l, l * 0.62f, 26, 3, LeafCell.Needles, 0.3f, 0.55f, 0.03f, 0.8f); }
                    for (int i = 0; i < 5; i++) { float t = i * 1.3f + r.F(); FirBranch(m, r, V3(Mathf.Cos(t) * 2.2f, 0, Mathf.Sin(t) * 1.25f), r.F() * 360, r.R(0.35f, 0.62f), true); } m.Snow = 0; for (int i = 0; i < 9; i++) { m.Of(Mat.Bark, Hue.Rgb(0x6E4E32), 0.85f); m.Ball(V3(r.Off(2.2f), 0.018f, r.Off(1.3f)), V3(0.038f, 0.018f, 0.018f), 1); } m.Snow = s0; Gravel(m, r, () => V3(r.Off(2.5f), 0, r.Off(1.5f)), 12, 0.02f, 0.10f, rock); Tufts(m, r, () => V3(r.Off(2.6f), 0, r.Off(1.5f)), 6, true); break;
                }
                case "scene_boulders":
                {
                    m.Moss = snowy ? 0 : 0.13f; Vector3[] at = { V3(-1.1f, 0, 0.5f), V3(0.45f, 0, 0.95f), V3(1.65f, 0, 0.05f), V3(-2.25f, 0, -0.35f), V3(0.35f, 0, -1.35f) }; float[] w = { 0.86f, 0.55f, 0.70f, 0.42f, 0.38f }, h = { 0.29f, 0.22f, 0.26f, 0.17f, 0.15f }; for (int i = 0; i < 5; i++) { Sunk(m, r, at[i] + V3(r.Off(0.15f), 0, r.Off(0.15f)), w[i], h[i], rock * 0.92f); m.Ground = 0.6f; }
                    m.Moss = 0; PoolAt(m, r, V3(0.15f, 0, -0.35f), 12 + r.Off(20), 0.95f, 0.46f, snowy, snowy); PoolAt(m, r, V3(-1.9f, 0, -1.15f), r.Off(30), 0.52f, 0.27f, snowy, snowy); m.Snow = s0; m.Moss = snowy ? 0 : 0.10f;
                    for (int i = 0; i < 4; i++) { float a = i * 1.7f + r.F(); Vector3 o = V3(Mathf.Cos(a) * 1.4f + 0.2f, 0.0f, Mathf.Sin(a) * 1.0f), d = r.Around() * r.R(0.6f, 1.0f); m.Of(Mat.Bark, dead * 0.8f, 0.95f); m.Tube(new[] { o - d - V3(0, 0.05f, 0), o - d * 0.4f + V3(0, 0.045f, 0) + r.Ball() * 0.08f, o + V3(0, 0.06f, 0), o + d * 0.5f + V3(0, 0.02f, 0) + r.Ball() * 0.06f, o + d - V3(0, 0.05f, 0) }, new[] { 0.030f, 0.050f, 0.045f, 0.032f, 0.012f }, 8, 0.1f); }
                    Gravel(m, r, () => V3(r.Off(2.5f), 0, r.Off(1.6f)), 30, 0.02f, 0.12f, rock * 0.9f); m.Moss = 0; Tufts(m, r, () => { var q = at[r.I(5)]; return q + r.Around() * r.R(0.5f, 0.95f); }, 14, snowy); break;
                }
                case "scene_roots":
                {
                    Vector3 bark = dead * 0.78f; m.Moss = snowy ? 0 : 0.30f; m.O = V3(-0.6f, 0, 0.35f); m.Of(Mat.Bark, bark, 0.95f); m.Lathe(18, 9, 0.12f, new[] { 0.56f, -0.05f, 0.46f, 0.08f, 0.39f, 0.18f, 0.37f, 0.245f, 0.33f, 0.262f }); m.Of(Mat.Wood, Hue.Rgb(0x8A6C4A), 0.9f); m.Moss = snowy ? 0 : 0.12f; for (int i = 0; i < 5; i++) { m.C = Hue.Rgb(i % 2 == 0 ? 0x8E7250 : 0x6E5438); m.Lathe(18, 0.34f - i * 0.068f, 0.258f + i * 0.003f, Mathf.Max(0.001f, 0.34f - (i + 1) * 0.068f), 0.261f + i * 0.003f); } m.Home(); m.Moss = snowy ? 0 : 0.34f;
                    for (int i = 0; i < 9; i++)
                    {
                        float a = i * 0.698f + r.Off(0.33f), l = r.Is(0.3f) ? r.R(0.8f, 1.2f) : r.R(1.6f, 2.8f); Vector3 d = V3(Mathf.Cos(a), 0, Mathf.Sin(a) * 0.8f), o = V3(-0.6f, 0, 0.35f), side = Side(d); const int n = 11; float w1 = r.F() * 6, amp = r.R(0.10f, 0.22f), t0 = r.R(0.085f, 0.125f); var p = Enumerable.Range(0, n).Select(k => { float t = k / (n - 1f); return o + d * (0.36f + t * l) + side * amp * Mathf.Sin(t * 5 + w1) * t + V3(0, Mathf.Lerp(0.13f, -0.05f, t) + 0.055f * Mathf.Sin(t * 8 + w1) * (1 - t), 0); }).ToArray(); m.Of(Mat.Bark, Vary(bark, r, 0.10f), 0.95f); m.Tube(p, Enumerable.Range(0, n).Select(k => Mathf.Lerp(t0, 0.016f, Sure.Powf(k / (n - 1f), 0.8f))).ToArray(), 9, 0.10f);
                        for (int f = 0; f < 2; f++) { int k = 3 + r.I(5); Vector3 q = p[k], e = q + (d * 0.8f + side * (f * 2 - 1) * r.R(0.6f, 1.0f)) * l * 0.32f; e.y = -0.04f; m.Tube(new[] { q, Vector3.Lerp(q, e, 0.5f) + V3(0, 0.035f, 0) + r.Ball() * 0.05f, e }, new[] { t0 * 0.42f, t0 * 0.30f, 0.008f }, 7, 0.08f); }
                    }
                    m.Moss = snowy ? 0 : 0.13f; Sunk(m, r, V3(1.75f, 0, 0.85f), 0.44f, 0.20f, rock); Sunk(m, r, V3(-2.3f, 0, -0.75f), 0.36f, 0.16f, rock); Gravel(m, r, () => V3(r.Off(2.3f), 0, r.Off(1.5f)), 16, 0.02f, 0.09f, rock); m.Moss = 0;
                    if (!snowy) { for (int g = 0; g < 4; g++) { Vector3 q = V3(-0.6f, 0, 0.35f) + V3(Mathf.Cos(g * 1.6f + 0.35f), 0, Mathf.Sin(g * 1.6f + 0.35f)) * r.R(0.65f, 1.3f); for (int i = 0; i < 4; i++) { float h = r.R(0.05f, 0.12f), t = h * 0.42f; m.O = q + r.Around() * r.R(0, 0.10f); m.Of(Mat.Flesh, Hue.Rgb(0xD8CCB2), 0.7f); m.Lathe(8, h * 0.13f, -0.01f, h * 0.09f, h * 0.7f); m.Of(Mat.Flesh, Vary(Hue.Rgb(g % 2 == 0 ? 0x8A4E32 : 0xA8803E), r, 0.12f), 0.55f); m.Lathe(12, t, h * 0.66f, t * 0.82f, h * 0.84f, t * 0.45f, h * 0.96f, 0.001f, h); } } m.Home(); for (int f = 0; f < 5; f++) { Vector3 q = V3(-0.6f, 0, 0.35f) + V3(Mathf.Cos(f * 1.25f), 0, Mathf.Sin(f * 1.25f)) * r.R(0.9f, 1.7f); for (int i = 0; i < 7; i++) { float a = i * 0.9f; m.Of(Mat.Leaf, Vary(Hue.Rgb(0x4E6A30), r, 0.18f), 0.55f); m.Frond(q, V3(Mathf.Cos(a), 0.7f, Mathf.Sin(a)), r.R(0.24f, 0.34f), 0.11f, 85, 4, LeafCell.Fern, 0.22f, 0.4f, 0.1f, 0.9f); } } } Tufts(m, r, () => V3(r.Off(2.4f), 0, r.Off(1.6f)), 12, snowy); break;
                }
                default: return false;
            }
            return true;
        }
    }
}
