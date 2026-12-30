using System;
using System.Collections.Generic;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// What lies about in the wild: bones, logs, stones, herbs, all of it flat enough to walk over, in clusters with empty land between. And, seen from the ground,
    /// woods, rocks and ruins on the hills beyond what the server shows, where nobody ever comes. Its place follows from the map alone, so it is always there again.
    /// </summary>
    public sealed partial class WorldObjects
    {
        private struct Strewn { public string Kind; public int Variant; public Matrix4x4 At; public Vector4 Tint; public bool Snowy, Far; public float X, Y; }
        private readonly List<Strewn> strewn = new List<Strewn>(); private int strewnFor = -1, strewnX, strewnY; private bool strewnFirst;
        private static readonly string[] inSnow = { "branch", "stones", "drygrass", "drygrass", "stones", "log", "drygrass", "slab" }, inSand = { "drygrass", "stones", "ribs", "drygrass", "skull", "bones", "stones", "drygrass", "wheel" }, onRock = { "stones", "slab", "drygrass", "stones", "bone", "drygrass", "thistle", "bones", "stones", "sword" }, onEarth = { "stones", "drygrass", "branch", "thistle", "log", "stones", "grass", "arrows" }, inGrass = { "grass", "fern", "stones", "grass", "mushrooms", "branch", "fern", "log", "grass" },
            farSnow = { "farfir", "farfir", "farfir", "boulder", "farfir", "outcrop", "fardeadtree" }, farSand = { "boulder", "outcrop", "farcolumns", "outcrop", "fararch" }, farRock = { "outcrop", "boulder", "fardeadtree", "boulder", "fartower", "outcrop", "farcolumns" }, farGrass = { "farfir", "farfir", "boulder", "farfir", "farfir", "fartower" };
        private static readonly string[] markSnow = { "icesheet", "deadtree", "campfire", "giantbones", "icesheet", "wreck" }, markSand = { "wreck", "giantbones", "ruinfloor", "ledge", "campfire" }, markRock = { "ledge", "puddle", "giantbones", "ruinfloor", "ledge", "campfire", "puddle", "wreck" }, markGreen = { "deadtree", "puddle", "ruinfloor", "campfire", "ledge", "puddle" };
        private static uint Mix(int x, int y, int k) { uint h = (uint)(x * 374761393 + y * 668265263 + k * 1274126177); h = (h ^ h >> 13) * 1274126177; return h ^ h >> 16; }
        private static float Part(uint h, int k) => (Mix((int)h, k, 7) & 0xffff) / 65535f;

        private void Wild()
        {
            if (!Scene.Outside || Scene.Detail > 1) return; int cx = Mathf.FloorToInt((float)cam.X), cy = Mathf.FloorToInt((float)cam.Y);
            if (strewnFor != Scene.LandVersion && Math.Abs(now - strewnAt) > 400 || strewnFirst != Scene.First || Math.Abs(cx - strewnX) + Math.Abs(cy - strewnY) > 5) { strewnAt = now; strewnFor = Scene.LandVersion; strewnFirst = Scene.First; strewnX = cx; strewnY = cy; Strew(cx, cy); }
            if (now - huddledAt > 700 || now < huddledAt) { huddledAt = now; int stand = 0; foreach (var v in List) if (v.Def.Static) stand++; if (stand != huddledFor || strewnFor != huddledLand) { huddledFor = stand; huddledLand = strewnFor; Huddle(); } }
            foreach (var s in huddled) Props.Strew(s.Kind, s.Variant, s.At, s.Tint, s.Snowy);
            foreach (var s in strewn)
            {
                if (!s.Far) { Props.Strew(s.Kind, s.Variant, s.At, s.Tint, s.Snowy); continue; }
                float dx = s.X - (float)cam.X, dy = s.Y - (float)cam.Y, far = Mathf.Sqrt(dx * dx + dy * dy), solid = Mathf.Clamp01((far - 19.5f) / 3); if (solid <= 0 || far > 62) continue; var at = s.At; at.m13 += Scene3D.Beyond(s.X, s.Y, far) - Mathf.Clamp01((far - 21) / 5) * 0.75f; /* the hills are coarser than their sum: stand well in them */ var tint = s.Tint; tint.w = solid; Props.Strew(s.Kind, s.Variant, at, tint, s.Snowy, far > 30);
            }
        }
        private readonly List<Strewn> huddled = new List<Strewn>(); private int strewnAt = -100000, huddledAt = -100000, huddledFor = -1, huddledLand = -1;
        /// <summary>Round what the map plants: stones and dry stalks at its foot, so that a cactus is no lone peg on a plain.</summary>
        private void Huddle()
        {
            huddled.Clear(); foreach (var v in List)
            {
                if (!v.Def.Static || v.Def.IsEnemy || huddled.Count > 260) continue; var form = PropStyle.Of(v.Def); if (form == PropForm.None || form > PropForm.Rock) continue; float px = (float)v.E.X, py = (float)v.E.Y; var soil = Scene.LandAt(Mathf.FloorToInt(px), Mathf.FloorToInt(py), out _, out bool wild); if (!wild || GroundStyle.Liquid(soil)) continue;
                uint h = Mix(Mathf.FloorToInt(px * 2), Mathf.FloorToInt(py * 2), 9); if (Part(h, 1) > (soil == Soil.Sand ? 0.62f : 0.35f)) continue; int many = 1 + (int)(Part(h, 2) * 4.5f); float lean = Part(h, 3) * 6.283f;
                for (int i = 0; i < many; i++)
                {
                    float a = lean + (Part(h, 10 + i * 4) - 0.5f) * 2.6f, d = 0.42f + 0.75f * Part(h, 11 + i * 4), x = px + Mathf.Cos(a) * d, y = py + Mathf.Sin(a) * d; if (Scene.LandAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), out _, out bool w2) != soil || !w2) continue; bool stone = Part(h, 12 + i * 4) < 0.5f; float tone = 0.82f + 0.25f * Part(h, 13 + i * 4), big = 0.55f + 0.6f * Part(h, 13 + i * 4);
                    huddled.Add(new Strewn { Kind = stone ? "stones" : soil == Soil.Grass ? "grass" : "drygrass", Variant = (int)(h >> 5 & 63) + i, Snowy = stone && soil == Soil.Snow, X = x, Y = y, Tint = new Vector4(tone, tone, tone * 0.94f, 1), At = Matrix4x4.TRS(Scene3D.At(x, y), Quaternion.Euler(0, Part(h, 12 + i * 4) * 720, 0), Vector3.one * big) });
                }
            }
        }
        private static readonly Dictionary<Soil, string[]> scenes = new Dictionary<Soil, string[]>();
        private static string[] ScenesOn(Soil soil) { if (scenes.TryGetValue(soil, out var l)) return l; var n = new List<string>(); foreach (var (kind, on) in Props.ScatterScenes) if (Array.IndexOf(on, soil) >= 0) n.Add(kind); return scenes[soil] = n.ToArray(); }

        private void Strew(int cx, int cy)
        {
            strewn.Clear(); const int cell = 6;
            for (int gy = Mathf.FloorToInt((cy - 20) / (float)cell); gy <= (cy + 20) / cell; gy++)
                for (int gx = Mathf.FloorToInt((cx - 20) / (float)cell); gx <= (cx + 20) / cell; gx++)
                {
                    uint h = Mix(gx, gy, 1); if (Part(h, 1) > 0.62f) continue; float mx = (gx + 0.15f + 0.7f * Part(h, 2)) * cell, my = (gy + 0.15f + 0.7f * Part(h, 3)) * cell; int theme = (int)(h >> 8 & 1023), many = 3 + (int)(Part(h, 4) * 7);
                    for (int i = 0; i < many; i++)
                    {
                        float a = Part(h, 10 + i * 5) * Mathf.PI * 2, d = 1.9f * Part(h, 11 + i * 5) * (0.35f + 0.65f * Part(h, 12 + i * 5)), x = mx + Mathf.Cos(a) * d, y = my + Mathf.Sin(a) * d; var soil = Scene.LandAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), out _, out bool wild); if (!wild) continue;
                        var from = soil == Soil.Snow || soil == Soil.Ice ? inSnow : soil == Soil.Sand ? inSand : soil == Soil.Rock ? onRock : soil == Soil.Earth ? onEarth : soil == Soil.Grass ? inGrass : null; if (from == null) continue;
                        string kind = i == 0 ? from[theme % from.Length] : from[(theme + (i < many / 2 ? 0 : 1) + (Part(h, 13 + i * 5) > 0.75f ? 2 : 0)) % from.Length]; if (i > 0 && (kind == "wheel" || kind == "skull" || kind == "ribs" || kind == "log" || kind == "sword")) kind = soil == Soil.Grass ? "grass" : i % 2 == 0 ? "stones" : "drygrass";
                        bool herb = kind == "grass" || kind == "drygrass" || kind == "fern" || kind == "thistle"; float big = (0.7f + 0.6f * Part(h, 14 + i * 5)) * (kind == "stones" || kind == "slab" ? 0.8f : 1); float v = 0.82f + 0.30f * Part(h, 15 + i * 5); bool snowy = soil == Soil.Snow && !herb;
                        strewn.Add(new Strewn { Kind = kind, Variant = (int)(h >> 4 & 63) + i, Snowy = snowy, X = x, Y = y, Tint = new Vector4(v, v, v * (herb ? 0.9f : 1), 1), At = Matrix4x4.TRS(Scene3D.At(x, y) + Vector3.up * (snowy ? -0.01f : 0), Quaternion.Euler(0, Part(h, 16 + i * 5) * 360, 0), Vector3.one * big) });
                    }
                }
            // one or two landmarks to a screen: low enough to walk over
            int marksFrom = strewn.Count;
            const int mark = 13; for (int gy = Mathf.FloorToInt((cy - 24) / (float)mark); gy <= (cy + 24) / mark; gy++)
                for (int gx = Mathf.FloorToInt((cx - 24) / (float)mark); gx <= (cx + 24) / mark; gx++)
                {
                    uint h = Mix(gx, gy, 5); if (Part(h, 1) > 0.80f) continue; for (int t = 0; t < 4; t++)
                    {
                        float x = (gx + 0.15f + 0.7f * Part(h, 2 + t * 2)) * mark, y = (gy + 0.15f + 0.7f * Part(h, 3 + t * 2)) * mark; var soil = Scene.LandAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), out bool known, out bool wild); if (!wild || !known) continue; bool free = true;
                        for (int k = 0; k < 8 && free; k++) { float a = k * Mathf.PI / 4; var o = Scene.LandAt(Mathf.FloorToInt(x + Mathf.Cos(a) * 2.2f), Mathf.FloorToInt(y + Mathf.Sin(a) * 2.2f), out _, out bool w2); if (!w2 || o != soil) free = false; } if (!free) continue;
                        var from = soil == Soil.Snow || soil == Soil.Ice ? markSnow : soil == Soil.Sand ? markSand : soil == Soil.Rock ? markRock : markGreen; string kind = from[(int)(h >> 7 & 1023) % from.Length]; float v = 0.85f + 0.2f * Part(h, 12), big = 0.85f + 0.35f * Part(h, 13);
                        strewn.Add(new Strewn { Kind = kind, Variant = (int)(h >> 3 & 63), Snowy = soil == Soil.Snow, X = x, Y = y, Tint = soil == Soil.Sand && (kind == "ledge" || kind == "ruinfloor") ? new Vector4(v * 1.22f, v, v * 0.76f, 1) : new Vector4(v, v, v, 1), At = Matrix4x4.TRS(Scene3D.At(x, y), Quaternion.Euler(0, Part(h, 14) * 360, 0), Vector3.one * big) }); break;
                    }
                }
            // whole scenes, wider apart than one is wide, never on a landmark
            const int stage = 11; var taken = strewn.GetRange(marksFrom, strewn.Count - marksFrom); for (int gy = Mathf.FloorToInt((cy - 24) / (float)stage); gy <= (cy + 24) / stage; gy++)
                for (int gx = Mathf.FloorToInt((cx - 24) / (float)stage); gx <= (cx + 24) / stage; gx++)
                {
                    uint h = Mix(gx, gy, 6); if (Part(h, 1) > 0.86f) continue; for (int t = 0; t < 10; t++)
                    {
                        float x = (gx + 0.12f + 0.76f * Part(h, 2 + t * 2)) * stage, y = (gy + 0.12f + 0.76f * Part(h, 3 + t * 2)) * stage; var soil = Scene.LandAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), out bool known, out bool wild); if (!wild || !known) continue; var from = ScenesOn(soil); if (from.Length == 0) continue; bool free = true;
                        for (int k = 0; k < 16 && free; k++) { float a = k * Mathf.PI / 4, d = k < 8 ? 1.6f : 3.1f; var o = Scene.LandAt(Mathf.FloorToInt(x + Mathf.Cos(a) * d), Mathf.FloorToInt(y + Mathf.Sin(a) * d), out _, out bool w2); if (!w2 || o != soil) free = false; } if (!free) continue;
                        for (int k = 0; k < taken.Count && free; k++) { float dx = taken[k].X - x, dy = taken[k].Y - y; if (dx * dx + dy * dy < 25) free = false; } if (!free) continue;
                        string kind = from[(int)(h >> 7 & 1023) % from.Length]; float v = 0.90f + 0.16f * Part(h, 24); strewn.RemoveAll(o => !o.Far && o.Kind.IndexOf('_') < 0 && Array.IndexOf(Props.ScatterWide, o.Kind) < 0 && (o.X - x) * (o.X - x) + (o.Y - y) * (o.Y - y) < 11); strewn.Add(new Strewn { Kind = kind, Variant = (int)(h >> 3 & 63), Snowy = soil == Soil.Snow || soil == Soil.Ice, X = x, Y = y, Tint = new Vector4(v, v, v, 1), At = Matrix4x4.TRS(Scene3D.At(x, y), Quaternion.Euler(0, Part(h, 25) * 360, 0), Vector3.one * (0.86f + 0.14f * Part(h, 26))) }); break;
                    }
                }
            // herbs in patches of their own, dry ones where it is cold or barren
            const int patch = 3; for (int gy = Mathf.FloorToInt((cy - 18) / (float)patch); gy <= (cy + 18) / patch; gy++)
                for (int gx = Mathf.FloorToInt((cx - 18) / (float)patch); gx <= (cx + 18) / patch; gx++)
                {
                    uint h = Mix(gx, gy, 3); float lush = Mathf.PerlinNoise(gx * 0.31f + 400, gy * 0.31f + 400); if (lush < 0.52f || Part(h, 1) > (lush - 0.42f) * 3.2f) continue; int many = 1 + (int)(Part(h, 2) * 3.4f);
                    for (int i = 0; i < many; i++)
                    {
                        float x = (gx + Part(h, 10 + i * 4)) * patch, y = (gy + Part(h, 11 + i * 4)) * patch; var soil = Scene.LandAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), out _, out bool wild); if (!wild) continue; bool green = soil == Soil.Grass; if (!green && soil != Soil.Snow && soil != Soil.Sand && soil != Soil.Rock && soil != Soil.Earth) continue; if (soil == Soil.Rock && Part(h, 12 + i * 4) > 0.45f) continue;
                        float v = 0.72f + 0.35f * Part(h, 13 + i * 4), big = (0.55f + 0.65f * Part(h, 12 + i * 4)) * (green ? 1.1f : 0.95f); strewn.Add(new Strewn { Kind = green ? Part(h, 12 + i * 4) > 0.8f ? "fern" : "grass" : "drygrass", Variant = (int)(h >> 6 & 63) + i, X = x, Y = y, Tint = new Vector4(v, v * 0.98f, v * 0.86f, 1), At = Matrix4x4.TRS(Scene3D.At(x, y), Quaternion.Euler(0, Part(h, 13 + i * 4) * 720, 0), Vector3.one * big) });
                    }
                }
            if (!Scene.First) return; const int wide = 9;
            for (int gy = Mathf.FloorToInt((cy - 62) / (float)wide); gy <= (cy + 62) / wide; gy++)
                for (int gx = Mathf.FloorToInt((cx - 62) / (float)wide); gx <= (cx + 62) / wide; gx++)
                {
                    uint h = Mix(gx, gy, 2); if (Part(h, 1) > 0.66f) continue; float mx = (gx + Part(h, 2)) * wide, my = (gy + Part(h, 3)) * wide, off = (mx - cx) * (mx - cx) + (my - cy) * (my - cy); if (off < 14 * 14 || off > 64 * 64) continue; var ground = Scene.LandAt(Mathf.FloorToInt(mx), Mathf.FloorToInt(my), out _, out _); bool woods = ground == Soil.Snow || ground == Soil.Grass; if (!woods && Part(h, 5) > 0.55f) continue; int many = 1 + (int)(Part(h, 4) * (woods ? 6.5f : 2.6f));
                    for (int i = 0; i < many; i++)
                    {
                        float a = Part(h, 10 + i * 5) * Mathf.PI * 2, d = 4.5f * Part(h, 11 + i * 5), x = mx + Mathf.Cos(a) * d, y = my + Mathf.Sin(a) * d; var soil = Scene.LandAt(Mathf.FloorToInt(x), Mathf.FloorToInt(y), out bool seen, out _); if (seen) continue; if (GroundStyle.Liquid(soil)) continue;
                        var from = soil == Soil.Snow || soil == Soil.Ice ? farSnow : soil == Soil.Sand ? farSand : soil == Soil.Grass ? farGrass : farRock; string kind = from[((int)(h >> 8 & 1023) + (Part(h, 12 + i * 5) > 0.7f ? 1 : 0)) % from.Length]; if (i > 0 && (kind == "fartower" || kind == "fararch" || kind == "farcolumns")) kind = "boulder";
                        float big = (woods ? 0.8f : 0.55f) + 0.85f * Part(h, 13 + i * 5) * (woods ? 1 : Part(h, 17 + i * 5)), v = 0.78f + 0.3f * Part(h, 14 + i * 5); strewn.Add(new Strewn { Kind = kind, Variant = (int)(h >> 5 & 63) + i, Snowy = soil == Soil.Snow, Far = true, X = x, Y = y, Tint = soil == Soil.Sand ? new Vector4(v * 1.25f, v, v * 0.76f, 1) : new Vector4(v, v, v, 1), At = Matrix4x4.TRS(Scene3D.Flat(x, y) + Vector3.down * 0.1f, Quaternion.Euler(0, Part(h, 15 + i * 5) * 360, 0), Vector3.one * big) });
                    }
                }
        }
    }
}
