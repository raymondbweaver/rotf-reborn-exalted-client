using System;
using System.Collections.Generic;
using System.IO;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>What the drawing keeps for one standing prop.</summary>
    public sealed class PropView { public Props.Model Model; public TextureDef Texture; public int Size; public float X, Y, Turn; public bool First, Snowy; public Matrix4x4 At; public Quaternion Facing; public Vector2 Grown; public float Scale; public Vector3 Hue; }

    /// <summary>Trees, stones and things as real bodies instead of poured sprites.</summary>
    public sealed partial class WorldObjects
    {
        public readonly Props Props = new Props(); private readonly Dictionary<ObjectView, PropView> propViews = new Dictionary<ObjectView, PropView>(); private readonly List<ObjectView> gone = new List<ObjectView>(); private int swept, told; private readonly HashSet<int> told2 = new HashSet<int>();

        /// <summary>True: it stands there as a model, or will in a moment.</summary>
        private bool SolidProp(ObjectView v, int size, float ghost)
        {
            if (v.Kind == ObjectView.Kinds.Merchant) return Wares(v, ghost); bool visitor = v.Def.Class == "StarforceNPC", chest = v.Def.Class == "ClosedVaultChest" || v.Def.Class == "ClosedGiftChest";
            if (v.Kind == ObjectView.Kinds.Player || v.Kind >= ObjectView.Kinds.Wall && v.Kind <= ObjectView.Kinds.CaveWall || v.Kind == ObjectView.Kinds.Web || v.Def.IsEnemy && !visitor || hallucinating || size <= 0 || !(v.Def.Static || visitor || chest || v.Def.Class == "GameObject" && !v.Flying || v.Def.Model != null || v.Kind == ObjectView.Kinds.Portal || v.Kind == ObjectView.Kinds.Container) || v.Hp <= 0 && v.Death != null) return false; bool flat = v.Def.DrawOnGround, modelled = v.Def.Model != null || v.Kind == ObjectView.Kinds.Stalagmite; if ((flat || modelled) && !PropStyle.Instead(PropStyle.Of(v.Def), flat)) return false;
            if (!propViews.TryGetValue(v, out var p)) propViews[v] = p = new PropView(); int id = v.E.Id & int.MaxValue; uint mix = (uint)id * 2654435761u;
            bool snowy = InSnow((int)v.E.X, (int)v.E.Y); if (p.Model == null || p.Texture != v.Texture || p.Snowy != snowy || !Props.Alive(p.Model))
            {
                p.Snowy = snowy;
                var cell = CellOf(sprites.Of(v.Texture, v.E.Id), out _); if (!cell.Valid) return false; int which = v.Def.Texture?.Random == null ? 0 : Math.Max(0, Array.IndexOf(v.Def.Texture.Random, v.Texture)); if (visitor) which = Math.Max(1, (v.Texture?.Index ?? 11) - 10); float middle = v.Kind == ObjectView.Kinds.Plain && v.Def.MaxSize > 0 ? (v.Def.MinSize + v.Def.MaxSize) / 2f : size;
                if (flat) middle = size = 1000 / cell.W; p.Texture = v.Texture; p.Model = Props.Of(v.Def, cell, which, (int)(mix >> 8) % Props.Variants, 0.001f * middle, snowy); p.Scale = 1 / middle; p.Size = -1; float a = (mix >> 4 & 255) / 255f - 0.5f, b = (mix >> 14 & 255) / 255f - 0.5f; p.Hue = p.Model.Form < PropForm.Rock ? new Vector3(1 + a * 0.26f + b * 0.22f, 1 + a * 0.20f, 1 + a * 0.20f - b * 0.16f) : p.Model.Form == PropForm.Chest ? Vector3.one * (1 + a * 0.30f) + new Vector3(b * 0.10f, 0, -b * 0.10f) : p.Model.Form == PropForm.Rock ? Vector3.one * (1 + a * 0.24f) : Vector3.one; // no two trees of quite the same green
            }
            if (flat) size = Mathf.RoundToInt(1 / p.Scale);
            var m = p.Model; if (m.Poured) return false; if (!m.Ready) return true; bool first = Scene.First; if (first && (m.Form == PropForm.Stall || m.Form == PropForm.Alchemy || m.Form == PropForm.SnowGlobe || m.Form == PropForm.Gate || m.Form == PropForm.Doors || m.Form == PropForm.Oval)) { float ex = v.E.X - (float)cam.X, ey = v.E.Y - (float)cam.Y; ghost *= Mathf.Clamp01((Mathf.Sqrt(ex * ex + ey * ey) - 0.72f) * 6); if (ghost < 0.02f) return true; } // who stands in it looks out of it
            float yaw = !m.Faces ? 0 : !first ? cam.Angle * Mathf.Rad2Deg : p.First ? p.Turn : Mathf.Round(Mathf.Atan2(v.E.X - (float)cam.X, (float)cam.Y - v.E.Y) / Mathf.PI * 2) * 90; // who walks round it sees its back
            if (p.First != first || p.Size != size || p.X != v.E.X || p.Y != v.E.Y || p.Turn != yaw) // it hardly ever moves: work out its place once
            {
                p.First = first; p.Size = size; p.X = v.E.X; p.Y = v.E.Y; p.Turn = yaw; bool grows = m.Form <= PropForm.Rock || m.Form == PropForm.Crystal; float big = size * p.Scale * (grows ? 0.92f + (mix >> 20 & 255) / 255f * 0.17f : 1), turn = m.Faces ? yaw : m.Form == PropForm.Fence || m.Form == PropForm.Crate || m.Form == PropForm.Column || m.Form == PropForm.Bars || m.Form == PropForm.Branch || m.Form == PropForm.Log || flat || m.Form == PropForm.Stand || m.Form == PropForm.StreetLamp || m.Form == PropForm.Candle || m.Form == PropForm.Pillar ? 0 : (mix >> 11 & 1023) * 0.3516f;
                if (m.Form == PropForm.Chest) turn += ((mix >> 11 & 255) / 255f - 0.5f) * 7; p.Facing = PropMaker.Spin(turn); if (m.Form == PropForm.Gate || m.Form == PropForm.Oval || m.Form == PropForm.Doors || m.Form == PropForm.Statue || m.Form == PropForm.Vortex) p.Facing *= PropMaker.Turn(Vector3.right, first ? 0 : 9); Vector2 grown = first ? PropStyle.Grown(m.Form) : Vector2.one; p.Grown = grown; p.At = Matrix4x4.TRS(Scene3D.At(v.E.X, v.E.Y, v.Z), p.Facing, new Vector3(big * grown.x, big * grown.y, big * grown.x));
            }
            float scale = size * p.Scale * p.Grown.x, high = scale / p.Grown.x * p.Grown.y, s = cam.ScaleAt(v.E.X, v.E.Y); Vector2 head = cam.Project(v.E.X, v.E.Y, v.Z + m.High * high); float wide = m.Wide * scale * WorldCamera.Tile * s; v.Sprite = new Rect(v.Foot.x - wide / 2, head.y, wide, v.Foot.y - head.y);
            if (!InView(v, first)) return true; Color32 t = WorldBatch.White, add = WorldBatch.None; Flash(v, ref t, ref add); Vector4 flash = default; if (t.r < 255) { float k = 1 - t.r / 255f; flash = new Vector4(add.r / 255f / k, add.g / 255f / k, add.b / 255f / k, k); } Props.Draw(m, p.At, new Vector4(p.Hue.x, p.Hue.y, p.Hue.z, ghost), flash, Scene.Detail > 1 || s * cam.PixelsPerUnit < (Scene.Detail == 1 ? 1.1f : 0.8f));
            if (m.Flames.Length > 0) { float beat = now / 1000f + id * 1.7f, flicker = 1 + 0.10f * Mathf.Sin(beat * 11) + 0.07f * Mathf.Sin(beat * 23.7f + 1) + 0.08f * Mathf.Sin(beat * 4.3f); Vector3 sum = Vector3.zero; float fire = 0; foreach (var f in m.Flames) { sum += f.At; fire = Mathf.Max(fire, f.Size); } var lamp = m.Flames[0]; bool burns = fire > 0; Vector3 at = p.At.MultiplyPoint3x4(sum / m.Flames.Length) + Scene.Facing() * Vector3.back * (burns ? 0.15f : 0.05f) + Vector3.up * (burns ? 0.22f : 0.15f); if (burns) at += Sway(beat); Scene.Lights.Add(new Light3 { At = at, Reach = burns ? 6.6f + 7 * fire : 4, Color = burns ? Warm(lamp.Color) * (5.2f * flicker) : lamp.Color * 1.7f }); }
            if (m.Form == PropForm.Stall || m.Form == PropForm.Alchemy) Keeper(v, p, ghost); return true;
        }
        /// <summary>A flame never stands still, and with it the light and the shaded sides round it.</summary>
        private static Vector3 Sway(float beat) => new Vector3(0.10f * Mathf.Sin(beat * 7.1f) + 0.05f * Mathf.Sin(beat * 17.3f), 0.07f * Mathf.Sin(beat * 9.7f + 2), 0.10f * Mathf.Sin(beat * 6.3f + 4) + 0.05f * Mathf.Sin(beat * 15.1f)); private static Color Warm(Color c) => c.r > c.b * 1.5f ? new Color(c.r, c.g * 0.86f, c.b * 0.62f) : c;
        /// <summary>Whether it or its shadow can be on the screen.</summary>
        private bool InView(ObjectView v, bool first)
        {
            if (first) { float dx = v.E.X - (float)cam.X, dy = v.E.Y - (float)cam.Y; return dx * dx + dy * dy < 9 || cam.FarAt(v.E.X, v.E.Y) > -1.5f; } float s = cam.ScaleAt(v.E.X, v.E.Y); return v.Foot.x > cam.Left - 170 * s && v.Foot.x < cam.Right + 170 * s && v.Foot.y > cam.Top - 80 * s && v.Foot.y < cam.Bottom + 175 * s;
        }
        /// <summary>The flames of a prop in view, in the world: for each one its place, its size in tiles, its colour.</summary>
        public int FlamesOf(ObjectView v, List<PropFlame> to)
        {
            if (!propViews.TryGetValue(v, out var p) || p.Model == null || !p.Model.Ready) return 0; int n = 0; foreach (var f in p.Model.Flames) if (f.Size > 0) { to.Add(new PropFlame { At = p.At.MultiplyPoint3x4(f.At), Size = f.Size * p.Grown.x, Color = f.Color }); n++; } return n;
        }

        /// <summary>After everything that stands was shown.</summary>
        private void PropsEnd()
        {
            Slow.Part("bodies"); Quays(); if (!Slow.Off("wild")) Wild(); Slow.Part("wild"); Props.Flush(now); Slow.Part("props"); if (names != null && now - told > 500) { told = now; foreach (var v in List) if (told2.Add(v.E.Type)) Debug.Log($"kind \"{v.Def.Id}\" {v.Kind} class {v.Def.Class} form {PropStyle.Of(v.Def)}{(v.Def.Static ? " static" : "")}{(v.Def.IsEnemy ? " enemy" : "")}{(v.Def.Model != null ? " model " + v.Def.Model : "")}{(v.Def.DrawOnGround ? " flat" : "")}"); }
            if (now - swept < 5000 && now >= swept) return; swept = now; gone.Clear(); foreach (var p in propViews) if (!ById.TryGetValue(p.Key.E.Id, out var v) || v != p.Key) gone.Add(p.Key); if (showcase == null) foreach (var v in gone) propViews.Remove(v); gone.Clear(); foreach (var p in wallViews) if (!ById.TryGetValue(p.Key.E.Id, out var v) || v != p.Key) gone.Add(p.Key); foreach (var v in gone) wallViews.Remove(v);
        }

        // ---- development: "-props list-or-page folder [zoom]" stands kinds in rows round the player and saves a picture of each page

        private List<ObjectView> showcase; private List<ObjectDef> kinds; private int page = -1, pages, pageAt, perRow, rows; private string shotFolder; public static float ShowcaseZoom = Showcase();
        private static float Showcase() { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-props"); return i >= 0 && i + 3 < a.Length && float.TryParse(a[i + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float z) ? z : i >= 0 ? 1 : 0; }
        private bool ShowProps()
        {
            if (ShowcaseZoom <= 0 || Player == null || !Solid) return false;
            if (ShowStrewn()) return true;
            if (kinds == null)
            {
                var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-props"); string what = a[i + 1]; shotFolder = a[i + 2]; Directory.CreateDirectory(shotFolder); kinds = new List<ObjectDef>(); perRow = Mathf.Max(3, Mathf.RoundToInt(13 / ShowcaseZoom)); rows = Mathf.Max(2, Mathf.RoundToInt(8 / ShowcaseZoom)); int from = 0;
                bool all = what[0] == '#'; if (all) { var ends = what.Substring(1).Split('-'); from = int.Parse(ends[0]); pages = ends.Length > 1 ? int.Parse(ends[1]) - from + 1 : 1; } var picks = what.Split(',');
                if (all) { foreach (var d in Kinds()) kinds.Add(d); kinds = kinds.GetRange(Math.Min(kinds.Count, from * perRow * rows), Math.Min(pages * perRow * rows, Math.Max(0, kinds.Count - from * perRow * rows))); } else foreach (string q in picks) { int times = 1, star = q.LastIndexOf('*'); string name = q; if (star > 0 && int.TryParse(q.Substring(star + 1), out times)) name = q.Substring(0, star); foreach (var d in Kinds()) if (d.Id == name) { for (int k = 0; k < times; k++) kinds.Add(d); break; } }
                int all1 = 0, real = 0; foreach (var d in data.Objects) if (d.Texture != null && !d.IsEnemy && !d.IsItem && !d.IsPlayer && (d.Static && d.Class == "GameObject" || d.Class == "Portal" || d.Class == "Container") && !d.DrawOnGround && d.Model == null) { all1++; if (PropStyle.Of(d) != PropForm.None) real++; } int more = 0; foreach (var d in data.Objects) if ((d.DrawOnGround || d.Model != null) && !d.IsEnemy && PropStyle.Instead(PropStyle.Of(d), d.DrawOnGround)) more++; Debug.Log($"props: {real} of {all1} standing kinds have a model of their own, and {more} that were flat or boxes");
                pages = (kinds.Count + perRow * rows - 1) / (perRow * rows); page = from - 1; pageAt = now - 100000; Debug.Log("props: " + kinds.Count + " kinds, " + pages + " pages of " + perRow + " x " + rows + ", first " + from); pages += from; firstPage = from;
            }
            if (now - pageAt > hold)
            {
                page++; pageAt = now; shot = false; if (page >= pages) { Application.Quit(); return true; } showcase = new List<ObjectView>(); float c = Mathf.Cos(cam.Angle), s = Mathf.Sin(cam.Angle);
                var row = new System.Text.StringBuilder(); for (int k = 0; k < perRow * rows; k++) { int n = (page - firstPage) * perRow * rows + k; if (n >= kinds.Count) break; row.Append(k % perRow == 0 ? "\nprop page " + page + " row " + k / perRow + ": " : ", ").Append(kinds[n].Id); float x = (k % perRow - (perRow - 1) / 2f) * 1.62f, y = (k / perRow - (rows - 1) / 2f) * 1.95f; var e = new Entity { Id = 500000000 + n * 97, Type = kinds[n].Type, Def = kinds[n], X = x * c - y * s, Y = x * s + y * c }; showcase.Add(new ObjectView(e, sprites, data) { Square = Player.Square }); }
                Debug.Log(row);
            }
            foreach (var v in showcase) { if (shownAt != (cam.X, cam.Y) || v.E.ServerX == 0) { if (v.E.ServerX == 0) { v.E.ServerX = v.E.X + 1000; v.E.ServerY = v.E.Y + 1000; } v.E.X = (float)cam.X + v.E.ServerX - 1000; v.E.Y = (float)cam.Y + v.E.ServerY - 1000; } v.Ground = v.Foot = cam.Project(v.E.X, v.E.Y); v.UpdateTexture(); Draw(v); } shownAt = (cam.X, cam.Y);
            if (!shot && now - pageAt > 2600) { shot = true; ScreenCapture.CaptureScreenshot(Path.Combine(shotFolder, "p" + page.ToString("00") + ".png")); } return true;
        }
        /// <summary>"-props ~fartower*3,ledge! folder 8": what is strewn over the land, ! in snow; seen from the ground in a half circle so many tiles away, from above so much enlarged.</summary>
        private List<(string, int, bool)> samples;
        private bool ShowStrewn()
        {
            if (samples == null)
            {
                var a = Environment.GetCommandLineArgs(); int at = Array.IndexOf(a, "-props"); samples = new List<(string, int, bool)>(); if (a[at + 1][0] != '~') return false; shotFolder = a[at + 2]; Directory.CreateDirectory(shotFolder); pageAt = now;
                foreach (string q in a[at + 1].Substring(1).Split(',')) { var w = q.Split('*'); int n = w.Length > 1 ? int.Parse(w[1]) : 1; for (int i = 0; i < n; i++) samples.Add((w[0].TrimEnd('!'), i, w[0].EndsWith("!"))); }
            }
            if (samples.Count == 0) return false; float c = Mathf.Cos(cam.Angle), s = Mathf.Sin(cam.Angle), gap = Scene.First ? ShowcaseZoom : 4.6f; if (samples[0].Item1.StartsWith("scene")) gap = Scene.First ? gap : 6.6f; int row = Scene.First ? samples.Count : gap > 6 ? 3 : 4;
            for (int i = 0; i < samples.Count; i++) { float x, y; if (Scene.First) { float g = (i - (row - 1) / 2f) * 1.25f / row; x = Mathf.Sin(g) * gap; y = -Mathf.Cos(g) * gap; } else { x = (i % row - (row - 1) / 2f) * gap; y = (i / row - 0.5f) * gap; } float px = (float)cam.X + x * c - y * s, py = (float)cam.Y + x * s + y * c; Props.Strew(samples[i].Item1, samples[i].Item2, Matrix4x4.TRS(Scene3D.At(px, py), Quaternion.Euler(0, cam.Angle * Mathf.Rad2Deg + i * 47, 0), Vector3.one), Vector4.one, samples[i].Item3); }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-shots") >= 0) return true; /* the replay takes the pictures */ if (!shot && now - pageAt > 6000) { shot = true; ScreenCapture.CaptureScreenshot(Path.Combine(shotFolder, "p00.png")); } if (now - pageAt > 7500) Application.Quit(); return true;
        }
        private bool shot; private int firstPage; private static readonly int hold = Array.IndexOf(Environment.GetCommandLineArgs(), "-hold") >= 0 ? 24000 : 3200; private (double, double) shownAt;
        private IEnumerable<ObjectDef> Kinds() { foreach (var d in data.Objects) { if (d.IsEnemy || d.IsPlayer || d.IsItem || d.Texture == null || (d.DrawOnGround || d.Model != null || d.Class == "Stalagmite") && !PropStyle.Instead(PropStyle.Of(d), d.DrawOnGround)) continue; bool special = d.Class == "Portal" || d.Class == "GuildHallPortal" || d.Class == "Container"; if (!d.Static && !special && d.Model == null || d.Class == "Wall" || d.Class == "DoubleWall" || d.Class == "ConnectedWall" || d.Class == "CaveWall" || d.Class == "SpiderWeb") continue; yield return d; } }
    }
}
