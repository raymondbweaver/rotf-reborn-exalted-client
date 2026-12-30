using System;
using System.Collections.Generic;
using RotfReborn.Hud;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    // Names, health bars, signs and rising numbers of the 3D views, drawn by the interface so that they are sharp, and laid out together so that a crowd stays readable:
    // from above below the feet, in first person above the head. What matters most is placed first, the rest is pushed aside or left out.
    public sealed partial class WorldObjects
    {
        /// <summary>One entity's label: what it shows this frame, and how far it has faded in and moved.</summary>
        private sealed class Tag { public ObjectView V; public uint Plate; public string Name, Known0; public int Rgb, Stars, Seen; public bool Bar, Signs, Known, Looked, Quest; public float Near, On, Shift, Order, Far, Alpha, NameOn; public Vector2 At; public bool Fits, Named; public float Goal; }
        private readonly Dictionary<int, Tag> tagOf = new Dictionary<int, Tag>(); private readonly List<Tag> tags = new List<Tag>(); private readonly List<int> lapsed = new List<int>(); private readonly List<Rect> taken = new List<Rect>(); private int tagFrame;
        internal bool Tags => Solid && Ui.Modern;

        private Tag TagOf(ObjectView v)
        {
            if (tagFrame != Time.frameCount) { tagFrame = Time.frameCount; tags.Clear(); if (tagOf.Count > 300) { lapsed.Clear(); foreach (var p in tagOf) if (Time.frameCount - p.Value.Seen > 300) lapsed.Add(p.Key); foreach (int i in lapsed) tagOf.Remove(i); } }
            if (!tagOf.TryGetValue(v.E.Id, out var t) || t.V != v) tagOf[v.E.Id] = t = new Tag { V = v }; if (t.Seen != tagFrame) { if (t.Seen < tagFrame - 2) t.On = t.NameOn = 0; t.Seen = tagFrame; t.Name = null; t.Plate = 0; t.Bar = t.Signs = false; tags.Add(t); } return t;
        }
        private void TagName(ObjectView v, string name, int rgb, int stars) { var t = TagOf(v); t.Name = name; t.Rgb = rgb; t.Stars = stars; }

        /// <summary>How tall somebody stands there, in tiles.</summary>
        internal float Tall(ObjectView v) { var f = v.Figure; if (f?.Body != null && f.Body.Mesh != null) return Mathf.Clamp(f.Body.High * f.Scale, 0.3f, 6) * 1.07f; return v.TextureHeight * 0.1f * v.Size / 100 * (v.Kind == ObjectView.Kinds.Portal ? 1.75f : 1.08f); }
        internal Vector2 HeadOf(ObjectView v) => cam.Project(v.E.X, v.E.Y, v.Z + Tall(v));

        private static readonly Comparison<Tag> byOrder = (a, b) => { int c = a.Order.CompareTo(b.Order); return c != 0 ? c : a.V.E.Id.CompareTo(b.V.E.Id); };
        /// <summary>From the middle of a picture frame to its end: called while the interface is drawn, below the panels. mouse: stage units.</summary>
        internal void DrawTags(Vector2 mouse)
        {
            if (!Tags || Player == null) return; if (!cam.First && Player.Drawn && !Player.E.Dead && (Options?.Get("heroRing", true) ?? true)) { float px0 = StageUi.Scale * 600, tile = WorldCamera.Tile * cam.StagePerUnit(px0) * cam.ScaleAt(Player.E.X, Player.E.Y); var at0 = cam.ToStage(Player.Ground, px0); Ui.Ring(at0.x, at0.y, tile * .60f, .83f, 0xD8FFF0, .78f); }
            DrawLoot(mouse, StageUi.Scale * 600, cam.First); if (tagFrame < Time.frameCount - 1) return; bool first = cam.First; float px = StageUi.Scale * 600, unit = text.Scale / StageUi.Scale, dt = Mathf.Min(0.05f, Time.unscaledDeltaTime); if (first) unit = 0.72f; taken.Clear(); int plain = 0;
            float right = StageUi.Width - (HudSystem.Ready ? StageUi.PanelWidth * Ui.PanelScale : 0);
            int crowd = 0; Tag closest = null; foreach (var t in tags)
            {
                var v = t.V; float dx = v.E.X - Player.E.X, dy = v.E.Y - Player.E.Y; t.Far = Mathf.Sqrt(dx * dx + dy * dy); t.Quest = v.E.Id == world.QuestId || v.Def.IsQuest && v.Def.IsEnemy; t.Known = v == Player || v.Kind == ObjectView.Kinds.Player && (PartyMember(v) || (Social?.Locked(v.E) ?? false));
                Vector2 foot = cam.ToStage(v.Ground, px), head = cam.ToStage(HeadOf(v), px); t.At = first ? head : t.Plate != 0 ? cam.ToStage(cam.Project(v.E.X, v.E.Y, v.Z + 2.1), px) : foot; float near = 34 + (foot.y - head.y) * 0.3f; var body = new Vector2(Mathf.Clamp(mouse.x, head.x - near * 0.4f, head.x + near * 0.4f), Mathf.Clamp(mouse.y, head.y, Mathf.Max(head.y, foot.y))); t.Near = Mathf.Min((body - mouse).sqrMagnitude / 0.3f, (t.At - mouse).sqrMagnitude / 0.6f) / (near * near); t.Looked = false; if (t.Near < 1 && !(first && t.Far > 14) && v != Player && (closest == null || t.Near + t.Far * 0.02f < closest.Near + closest.Far * 0.02f)) closest = t; if (v.Kind == ObjectView.Kinds.Player && v != Player) crowd++;
            }
            if (closest != null) closest.Looked = true; // one at a time
            foreach (var t in tags)
            {
                var v = t.V;
                bool enemy = v.Def.IsEnemy, player = v.Def.IsPlayer, hurt = v.Hp < v.MaxHp; if (first && enemy && t.Name == null && (t.Looked || t.Quest)) { t.Name = string.IsNullOrEmpty(v.E.Name) ? Ui.NameOf(v.Def) : v.E.Name; t.Rgb = t.Quest ? 0xFFB070 : 0xE8E2DA; t.Stars = -1; }
                if (t.Bar && !t.Looked && !t.Quest && (first && !hurt || player && v != Player && !hurt && !t.Known)) t.Bar = false;
                t.Alpha = !first ? 1 : t.Looked || t.Known ? 1 : t.Quest ? 0.95f : 1 - Mathf.Clamp01((t.Far - 5) / 4.5f); if (first && !t.Known && !t.Quest && t.Alpha > 0 && Behind(t)) t.Alpha = 0;
                if (crowd > 6 && v.Kind == ObjectView.Kinds.Player && !t.Looked && !t.Known) t.Alpha *= Mathf.Lerp(1, 0.64f, Mathf.Clamp01(t.Near - 1.2f)); // among many the others' names step back, except round the pointer
                t.Order = (t.Looked ? 0 : t.Quest || v == Player ? 100 : t.Known ? 200 : enemy && hurt ? 300 : enemy ? 400 : 500) + Mathf.Min(99, t.Far * 3) - (t.On > 0.5f ? 12 : 0);
            }
            tags.Sort(byOrder); int fresh0 = 0; // no more than one new name a frame: its letters may have to be drawn
            foreach (var t in tags)
            {
                if (t.Name != null && t.Name != t.Known0) { if (++fresh0 > 1) { t.On = Mathf.MoveTowards(t.On, 0, dt * 7); t.NameOn = 0; continue; } t.Known0 = t.Name; }
                bool wants = t.Alpha > 0.03f && (t.Name != null || t.Bar || t.Signs) && t.At.x > -80 && t.At.x < right + 60 && t.At.y > -40 && t.At.y < StageUi.Height + 40, many = first && !t.Looked && !t.Known && !t.Quest && !t.V.Def.IsEnemy && ++plain > 6; t.Fits = false; t.Named = false; float size = NameSize(t, first, unit), nw = t.Name == null ? 0 : Ui.Measure(t.Name, size, true).x + (t.Stars >= 0 ? size : 0) + (t.Plate != 0 ? 14 : 0), bw = t.Bar ? BarWide(t, first, unit) : 0;
                if (wants && !many) for (int pass = t.Name != null ? 0 : 1; pass < 2 && !t.Fits; pass++) // with its name; else the bar alone
                {
                    if (pass == 1 && !t.Bar && !t.Signs) break; float h = (pass == 0 ? size * 1.02f : 0) + (t.Bar ? 5 * unit + 1.5f : 0) + 1, w = Mathf.Max(pass == 0 ? nw : 0, bw) + 5; int tries = t.Looked || t.Known || t.Quest ? 5 : first ? 1 : 2; float air = pass == 0 ? size * .62f : 1, side = pass == 0 ? size * .7f : 2; // a name needs room round it: no two within a line of each other
                    for (int i = 0; i < tries && !t.Fits; i++)
                    {
                        float shift = i * (first ? -1 : 1) * Mathf.Max(6, h * 0.72f); var r = first ? new Rect(t.At.x - w / 2, t.At.y - 5 - h + shift, w, h) : new Rect(t.At.x - w / 2, t.At.y + 2 * unit + shift, w, h); bool free = true; var room = new Rect(r.x - side, r.y - air, r.width + 2 * side, r.height + 2 * air); for (int k = 0; k < taken.Count && free; k++) free = !taken[k].Overlaps(room); if (!free && !(t.Looked && i == tries - 1)) continue; t.Fits = true; t.Named = pass == 0; t.Goal = shift; taken.Add(r);
                    }
                }
                bool fresh = t.On <= 0.02f; t.On = Mathf.MoveTowards(t.On, t.Fits ? t.Alpha : 0, dt * 7); t.NameOn = Mathf.MoveTowards(t.NameOn, t.Named ? 1 : 0, dt * 7); t.Shift = fresh ? t.Goal : Mathf.Lerp(t.Shift, t.Goal, 1 - Mathf.Exp(-dt * 12));
            }
            for (int i = tags.Count - 1; i >= 0; i--) if (tags[i].On > 0.02f) Show(tags[i], first, unit);
        }
        private static float NameSize(Tag t, bool first, float unit) => Mathf.Round((first ? t.Looked || t.Far < 3 ? 14 : t.Far < 6 ? 12.5f : 11 : 16 * unit) * 2) / 2;
        private static float BarWide(Tag t, bool first, float unit) { float w = Mathf.Clamp(20 * Mathf.Sqrt(t.V.Size / 100f * t.V.SizeMult), 18, 44) * 2 * unit; if (!first) return w; w *= Mathf.Clamp(1.5f - t.Far * 0.07f, 0.75f, 1.35f); return t.Quest ? w * 1.5f : w; }

        // ---- loot: a shaft of light over a bag, in the colour of the best thing in it, and that thing's name when we are near
        private readonly List<ObjectView> loot = new List<ObjectView>(); private int lootFrame = -1;
        private static int Worth(ObjectDef d) { if (d == null) return -1; int tier = d.Tier; switch (ItemTier.Rarity(d.Xml)) { case "Primal": return 900; case "Legendary": return 800; case "Heroic": return 700; case "Galactic": return 650; case "Artifact": return 600; case "Unique": return 500; } if (d.SlotType == 10) return d.Id.IndexOf("Potion of", StringComparison.Ordinal) == 0 ? 40 : 2; return 10 + Math.Max(0, tier) * 5; }
        private void DrawLoot(Vector2 mouse, float px, bool first)
        {
            if (lootFrame < Time.frameCount - 1) return; foreach (var v in loot)
            {
                ObjectDef best = null; int count = 0; for (int i = 0; i < 8; i++) { int item = v.E.Item(i); if (item <= 0) continue; count++; var d = data.Object(item); if (Worth(d) > Worth(best)) best = d; }
                float dx = v.E.X - Player.E.X, dy = v.E.Y - Player.E.Y, far = Mathf.Sqrt(dx * dx + dy * dy); if (first && (far > 15 || cam.FarAt(v.E.X, v.E.Y) < 0.3f || Walled(v, far))) continue; int worth = Worth(best); uint own = (uint)sprites.CommonColor(sprites.Of(v.Def, v.E.Id)), rare = Ui.Rarity(best), rgb = Bright(rare != 0 ? rare : own); float strong = worth >= 500 ? 1 : worth >= 65 ? .72f : worth >= 40 ? .6f : .42f, seed = (v.E.Id & 63) * 0.37f;
                Vector2 foot = cam.ToStage(cam.Project(v.E.X, v.E.Y, v.Z + 0.05), px), top = cam.ToStage(cam.Project(v.E.X, v.E.Y, v.Z + (first ? 2.2 : 3.0) * (0.75f + 0.35f * strong)), px); float tile = WorldCamera.Tile * cam.StagePerUnit(px) * cam.ScaleAt(v.E.X, v.E.Y), high = foot.y - top.y, near = first ? Mathf.Clamp01((far - 0.6f) / 1.2f) * Mathf.Clamp01((15 - far) / 4) : 1; if (foot.y < -20 || top.y > StageUi.Height || high < 4) continue;
                Ui.Glow(new Rect(foot.x - tile * .16f, foot.y - tile * .10f, tile * .32f, tile * .12f), tile * .06f, tile * .28f, rgb, .55f * strong * near, true); Ui.Beam(foot.x, foot.y + tile * .02f, tile * (.30f + .12f * strong), high, rgb, (.42f + .5f * strong) * near, seed);
                float t = Mathf.Repeat(Time.unscaledTime * .55f + seed, 1.7f), glint = t < .5f ? Mathf.Sin(t * 6.283f) : 0; if (glint > 0) { float s = tile * .16f * glint, gx = foot.x + tile * .07f * Mathf.Sin(seed * 9), gy = foot.y - tile * .20f; Ui.Beam(gx, gy + s, s * .22f, 2 * s, 0xFFFFFF, .95f * near, 0); Ui.Glow(new Rect(gx - s * .8f, gy - .5f, s * 1.6f, 1), .5f, s * .22f, 0xFFFFFF, .9f * glint * near, true); }
                bool over = (new Vector2(foot.x, foot.y - tile * .15f) - mouse).sqrMagnitude < tile * tile * .16f; if (best != null && (far < 2.6f || over)) { if (!lootText.TryGetValue(v.E.Id, out var l) || l.best != best || l.count != count) lootText[v.E.Id] = l = (best, count, Ui.NameOf(best) + (best.Tier >= 0 ? "  T" + best.Tier : "") + (count > 1 ? "  +" + (count - 1) : "")); var plate = TagOf(v); plate.Name = l.text; plate.Rgb = 0xF2EADB; plate.Stars = -1; plate.Plate = Bright(rare != 0 ? rare : TierColor(best)); }
            }
            if (lootText.Count > 60) lootText.Clear();
        }
        private static uint TierColor(ObjectDef d) => d.Tier >= 10 ? 0xE8AE4Au : d.Tier >= 7 ? 0x5AA9F0u : d.Tier >= 4 ? 0x6CC776u : 0xA9B2C0u;
        private readonly Dictionary<int, (ObjectDef best, int count, string text)> lootText = new Dictionary<int, (ObjectDef, int, string)>();
        private static uint Bright(uint c) { Color.RGBToHSV(Ui.Rgb(c), out float h, out float s, out float v); Color32 o = Color.HSVToRGB(h, Mathf.Min(s, .78f), Mathf.Max(v, .92f)); return (uint)(o.r << 16 | o.g << 8 | o.b); }
        private bool Walled(ObjectView v, float far) { float x = Player.E.X, y = Player.E.Y, dx = v.E.X - x, dy = v.E.Y - y; int n = (int)(far * 2); for (int i = 1; i < n; i++) { float k = i / (float)n; var s = ground.At((int)(x + dx * k), (int)(y + dy * k)); if (s?.Object != null && s.Object.IsWall && s.Object != v) return true; } return false; }

        // whether somebody nearer stands before the place of a label
        private bool Behind(Tag t)
        {
            var at = HeadOf(t.V); foreach (var o in tags) { if (o == t || o.Far > t.Far - 0.8f || o.V == Player || !(o.V.Def.IsEnemy || o.V.Def.IsPlayer)) continue; var r = o.V.Sprite; r.xMin += r.width * 0.18f; r.xMax -= r.width * 0.18f; if (r.Contains(at)) return true; }
            // or a wall between us
            return Walled(t.V, t.Far);
        }

        private void Show(Tag t, bool first, float unit)
        {
            var v = t.V; float a = t.On, x = t.At.x, size = NameSize(t, first, unit), bar = t.Bar ? 5 * unit : 0, y = first ? t.At.y - 5 + t.Shift - bar : t.At.y + 2 * unit + t.Shift + (t.Name != null ? size * 1.02f * t.NameOn : 0) + 1; var old = GUI.color; GUI.color = new Color(1, 1, 1, a);
            if (t.Bar)
            {
                int hp = v.Hp, max = v.MaxHp; float w = BarWide(t, first, unit), k = max > 0 ? Mathf.Clamp01(hp / (float)max) : 0, h = Mathf.Max(3, 4.4f * unit); v.ShownHp = v.ShownHp < 0 || v.ShownHp < k ? k : Mathf.MoveTowards(v.ShownHp, k, Time.unscaledDeltaTime * 0.6f); bool friend = v.Def.IsPlayer; uint full = !friend ? 0xE5484Du : k > 0.5f ? 0x46D07Au : k > 0.25f ? 0xF2A33Au : 0xE5484Du;
                Ui.Panel(new Rect(x - w / 2 - 1, y - 1, w + 2, h + 2), h, 0x06070A, .78f, 0x06070A, .78f); if (v.ShownHp > k + 0.004f) Ui.Panel(new Rect(x - w / 2, y, w * v.ShownHp, h), h / 2, 0xFFE2AA, .92f, 0xFFE2AA, .92f); if (k > 0) Ui.Panel(new Rect(x - w / 2, y, Mathf.Max(h, w * k), h), h / 2, Lighter(full), 1, full, 1);
            }
            if (t.Name != null && t.NameOn > 0.02f)
            {
                float ny = first ? y - size * 1.12f : t.At.y + 2 * unit + t.Shift, w = Ui.Measure(t.Name, size, true).x, star = t.Stars >= 0 ? size * 0.86f : 0, left = x - (w + star) / 2; if (t.Plate != 0) { var r = new Rect(left - 8, ny - 1.5f, w + 14, size + 5); using (Alpha(t.NameOn)) { Ui.Glow(r, 4, 5, 0, .45f, false, 1); Ui.Panel(r, 4, 0x17151A, .86f, 0x0B0A0D, .90f, t.Plate, .75f); Ui.Panel(new Rect(r.x + 1, r.y + 1, r.width - 2, r.height - 2), 3, t.Plate, .30f, t.Plate, .06f); Ui.Panel(new Rect(r.x + 2.5f, r.y + 3, 2.2f, r.height - 6), 1.1f, t.Plate, 1, t.Plate, 1); } left += 1; ny += .8f; } if (star > 0) { using (Alpha(t.NameOn)) Ui.Star(left - 1, ny + size * 0.12f, Ui.StarColor(t.Stars), star * 0.9f / 12, Ui.Thin); left += star; } Ui.Text(left - 2, Ui.MiddleY(ny + size * 0.52f, size, true), t.Name, size, (uint)t.Rgb, true, Ui.Thin, alpha: t.NameOn);
            }
            if (t.Signs)
            {
                signs.Clear(); Signs(v.Conditions0, v.Conditions1, now, signs); float s = (smallIcons ? 8 : 12) * (first ? Mathf.Clamp(1.25f - t.Far * 0.06f, 0.6f, 1.1f) : unit * 1.3f), sy = (first ? y - (t.Name != null ? size * 1.15f * t.NameOn : 0) : cam.ToStage(HeadOf(v), StageUi.Scale * 600).y) - s * 0.75f; int n = Math.Min(signs.Count, 6); for (int i = 0; i < n; i++) Ui.IconWhole(Ui.Sheet(signs[i].sheet, signs[i].index), x + (i - (n - 1) / 2f) * s * 1.15f, sy, s);
            }
            GUI.color = old;
        }
        /// <summary>Room for a rising text beside the names: a little higher if need be; false when there is none and it is nobody's we must see.</summary>
        internal bool Room(Rect r, ref float y, bool must) { for (int i = 0; i < 3; i++) { bool free = true; for (int k = 0; k < taken.Count && free; k++) free = !taken[k].Overlaps(r); if (free) { taken.Add(r); y = r.y; return true; } r.y -= r.height; } return must; }
        private static HudSystem.Fade Alpha(float a) => new HudSystem.Fade(a);
        private static uint Lighter(uint c) => c == 0xE5484D ? 0xFF7A70u : c == 0x46D07A ? 0x86F0A8u : 0xFFCB7Au;
        private readonly List<(string sheet, int index)> signs = new List<(string, int)>();

        /// <summary>The cells of ConditionEffect's icons for two condition words, at this moment.</summary>
        internal static void Signs(uint a, uint b, int now, List<(string sheet, int index)> to)
        {
            int turn = now / 500; for (int i = 0; i < 32 && a >> i != 0; i++) if ((a >> i & 1) != 0 && icons0[i] != null) to.Add(("lofiInterface2", icons0[i][turn % icons0[i].Length]));
            for (int i = 0; i < 32 && b >> i != 0; i++) if ((b >> i & 1) != 0 && icons1[i] != 99) to.Add(icons1[i] < 0 ? ("lofiInterfaceBig", -1 - icons1[i]) : ("lofiInterface2", icons1[i]));
        }
    }

    // The overlay's side: numbers are gathered instead of piling up, and the far quest is a card of the interface.
    public sealed partial class WorldOverlay
    {
        private struct Float { public Element X; public float Alpha, Up; public int Row; }
        private readonly List<Float> floats = new List<Float>(); private readonly Dictionary<ObjectView, int> rowOf = new Dictionary<ObjectView, int>(); private static readonly System.Text.RegularExpressions.Regex number = new System.Text.RegularExpressions.Regex("^([+-])(\\d+)( [^\\[]*)?( ?\\[-?\\d+\\])?$");
        private struct Card { public Vector2 At, Size; public Entity Who; public float Share, Turn; public bool Over; } private Card card; private bool cardShown;

        /// <summary>A number that joins the one still rising from the same being: "+100" and "+100" is "+200".</summary>
        private bool Gather(Entity e, string s, int rgb, int delay)
        {
            if (!objects.Tags || delay > 0 || e == null || string.IsNullOrEmpty(s) || !objects.ById.TryGetValue(e.Id, out var v)) return false; var m = number.Match(s); if (!m.Success) return false;
            for (int i = shown.Count - 1; i >= 0; i--)
            {
                var x = shown[i]; if (x.Who != v || x.Sign != m.Groups[1].Value[0] || x.After != m.Groups[3].Value || x.Balloon || x.Start != 0 && GameApp.Context.Now - x.Start > 600) continue; x.Sum += int.Parse(m.Groups[2].Value); x.Rest = m.Groups[4].Value.Trim(); x.Rgb = rgb; x.Text = x.Sign.ToString() + x.Sum + x.After; if (x.Start != 0) x.Start = Math.Max(x.Start, GameApp.Context.Now - 160); return true;
            }
            return false;
        }
        private void Gathered(Element x) { if (x == null) return; var m = number.Match(x.Text); if (!m.Success || !objects.Tags) return; x.Sign = m.Groups[1].Value[0]; x.Sum = int.Parse(m.Groups[2].Value); x.After = m.Groups[3].Value; x.Rest = m.Groups[4].Value.Trim(); x.Text = x.Sign.ToString() + x.Sum + x.After; }

        private void Rise(Element x, int age) { rowOf.TryGetValue(x.Who, out int row); rowOf[x.Who] = row + 1; if (row > 4) return; float part = age / (float)x.Life; floats.Add(new Float { X = x, Up = part, Alpha = Mathf.Clamp01(age / 70f) * Mathf.Clamp01((1 - part) * 3), Row = row }); }

        internal void DrawFloats()
        {
            float px = StageUi.Scale * 600; int left = 26; for (int i = floats.Count - 1; i >= 0 && left > 0; i--)
            {
                var f = floats[i]; var x = f.X; var v = x.Who; bool mine = v == objects.Player, foe = v.Def.IsEnemy, count = x.Sign != 0; float far = cam.First ? Vector2.Distance(new Vector2(v.E.X, v.E.Y), new Vector2(objects.Player.E.X, objects.Player.E.Y)) : 0, a = f.Alpha * (mine || foe ? 1 : .72f) * (1 - Mathf.Clamp01((far - 10) / 5)); if (a <= .02f) continue; left--;
                Vector2 at = mine && cam.First ? new Vector2(StageUi.Width / 2 + 96, StageUi.Height * .60f) : cam.ToStage(objects.HeadOf(v), px); float size = count ? mine ? 14 : foe ? 12.5f : 10 : mine ? 13.5f : 11.5f; if (cam.First && far > 7) size -= 1.5f; float y = at.y - (cam.First && !mine ? 26 : 12) - f.Row * size * 1.02f - 16 * (1 - (1 - f.Up) * (1 - f.Up)) - size;
                float w = Ui.Measure(x.Text, size, true).x; if (!mine && !objects.Room(new Rect(at.x - w / 2, y, w, size * 1.2f), ref y, foe)) continue; float rw = string.IsNullOrEmpty(x.Rest) || !(mine || foe) ? 0 : Ui.Measure(x.Rest, size * .72f, true).x + 3; Ui.Text(at.x - (w + rw) / 2 - 2, y, x.Text, size, mine && x.Sign == '-' ? 0xFF6A5Au : Calm((uint)x.Rgb), true, Ui.Thin, alpha: a); if (rw > 0) Ui.Text(at.x + (w - rw) / 2 + 1, Ui.MiddleY(y + 2 + size * .62f, size * .72f, true), x.Rest, size * .72f, Ui.Mute, true, Ui.Thin, alpha: a * .8f);
            }
        }

        /// <summary>The numbers' pure screen colours, less loud.</summary>
        private static uint Calm(uint c) { uint One(int s) { uint v = c >> s & 255; return (uint)(v * .80f + 46) << s; } return One(16) | One(8) | One(0); }

        internal void DrawCard()
        {
            if (!cardShown || !objects.ById.TryGetValue(card.Who.Id, out var v)) return; float k = card.Share; Vector2 c = card.At; var s = Ui.PortraitOf(card.Who); string name = NameOf(v); if (name.Length > 0 && name[0] == '{') name = Ui.NameOf(v.Def);
            var r = new Rect(c.x - card.Size.x / 2, c.y - card.Size.y / 2, card.Size.x, card.Size.y); Ui.Glow(r, 9, 8, 0, .45f, false, 2); Ui.Panel(r, 9, 0x1D2430, .75f, 0x0B0E14, .85f, 0xF08A3C, .85f, 1.3f, .06f, true);
            // head and shoulders before an ember's light, the shoulders running out of the frame
            float p = 34, px = card.Over ? r.x + 23 : r.center.x; var f = new Rect(px - 17.5f, r.y + 3.5f, 35, 34); Ui.Panel(f, 6, 0xC4582A, .85f, 0x3A130C, .95f); Ui.Glow(new Rect(px - 6, r.y + 14, 12, 8), 5, 15, 0xFFB46A, .55f, true); bool taken; using (Ui.Clip(f)) taken = Portraits.Draw(card.Who.Type, px, r.y + 21.5f, 44, new Color(1, .90f, .80f), sinks: false); if (!taken && s.Valid) Ui.IconWhole(s, px, r.y + 21, p * .86f * s.Width / Mathf.Max(s.Width, s.Height));
            if (card.Over) { Ui.Caps(r.x + 44, r.y + 6, "Quest", 9.5f, 0xF6A860); Ui.Text(r.x + 42, r.y + 17, name, 13, Ui.Ink, true, Ui.Soft); } Ui.Bar(new Rect(card.Over ? r.x + 45 : r.x + 6, r.yMax - 8.5f, card.Over ? r.width - 52 : r.width - 12, 4), k, 0xFF7A70, 0xE5484D);
        }
        private void Announce(Arrow a, float share)
        {
            float unit = cam.StagePerUnit(StageUi.Scale * 600); Vector2 at = cam.ToStage(a.At, StageUi.Scale * 600); string name = objects.ById.TryGetValue(a.Who.Id, out var v) ? NameOf(v) : ""; if (name.Length > 0 && name[0] == '{') name = Ui.NameOf(v.Def); card = new Card { Who = a.Who, Share = share, Turn = a.Turn, Over = a.Over, Size = a.Over ? new Vector2(56 + Mathf.Max(60, Ui.Measure(name, 13, true).x), 47) : new Vector2(42, 48) };
            float t = a.Turn * Mathf.Deg2Rad, away = 17 * arrowScale * unit; var way = new Vector2(Mathf.Cos(t), Mathf.Sin(t)); float reach = Mathf.Min(card.Size.x / 2 / Mathf.Max(.01f, Mathf.Abs(way.x)), card.Size.y / 2 / Mathf.Max(.01f, Mathf.Abs(way.y))); card.At = at + way * (away + reach); card.At.y = Mathf.Clamp(card.At.y, card.Size.y / 2 + 4, StageUi.Height - card.Size.y / 2 - 4); cardShown = true;
        }
    }

    /// <summary>Draws the labels right after the world and before every panel.</summary>
    [GameSystem(285)]
    public sealed class WorldLabelSystem : GameSystem
    {
        private WorldViewSystem view; private IInput input;
        public override void Start() { view = Ctx.Get<IWorldView>() as WorldViewSystem; input = Ctx.Get<IInput>(); }
        private readonly float[] sizes = new float[7]; private float unit;
        /// <summary>The sizes names and numbers come in, prepared while the menus and the gate are shown.</summary>
        private void Prepare()
        {
            if (!Ui.Modern) return; float u = StageUi.WorldPixels / StageUi.Scale * Mathf.Clamp(Ctx.Get<IOptions>()?.Get("mscale", 1f) ?? 1, .5f, 8); if (u != unit) { unit = u; float name = Mathf.Round(32 * u) / 2; new[] { name, 12.5f, 14, 11, 10, 9, 13 }.CopyTo(sizes, 0); } Ui.Prepare(sizes, Ctx.Screen == Screen.Game ? .8 : 4);
        }
        public override void DrawUi() { if (Ui.Repaint) Prepare(); if (!Ui.Repaint || Ctx.Screen != Screen.Game || view?.Objects == null || !view.Objects.Tags || Ctx.World?.Player == null) return; view.Objects.DrawTags(Ui.FakeMouse ?? input.StageMouse); view.Overlay.DrawFloats(); view.Overlay.DrawCard(); }
    }
}
