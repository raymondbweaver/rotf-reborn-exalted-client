using System;
using System.Collections.Generic;
using System.Text;
using RotfReborn.Protocol;
using RotfReborn.Social;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>What floats over the world: map/mapoverlay (speech balloons, status texts) and map/partyoverlay (arrows to players and the quest).</summary>
    public sealed partial class WorldOverlay
    {
        private readonly WorldBatch batch; private readonly WorldCamera cam; private readonly WorldText text; private readonly SpriteBaker baker; private readonly WorldObjects objects; private readonly ISprites sprites; private readonly IGameData data;
        private readonly System.Random random = new System.Random(); private EmoteTable emotes; private readonly WorldText.SpriteCell cellOf;
        public IOptions Options; public ISocial Social; private World world;

        public WorldOverlay(WorldBatch batch, WorldCamera cam, WorldText text, SpriteBaker baker, WorldObjects objects, ISprites sprites, IGameData data)
        {
            this.batch = batch; this.cam = cam; this.text = text; this.baker = baker; this.objects = objects; this.sprites = sprites; this.data = data;
            cellOf = (sheet, i) => objects.CellOf(sprites.Get(sheet, i), out _);
        }

        public void Enter(World w) { world = w; shown.Clear(); queues.Clear(); members.Clear(); membersAt = int.MinValue; quest = -1; questAt = 0; foreach (var a in arrows) a.Who = null; }

        // ---- balloons and texts, drawn in the order they came

        private sealed class Element
        {
            public bool Balloon, Randomized, Hideable; public ObjectView Who; public string Text; public int Rgb, Back, Line, Start, Delay, Life; public float X, Y, Drift, Wide, High;
            public Picture Picture; public float Scale; public List<WorldText.EmoteAt> Emotes; public Queue<Element> Queue; public char Sign; public int Sum; public string After, Rest; // a number: what it has gathered
        }
        private readonly List<Element> shown = new List<Element>(); private readonly Dictionary<int, Queue<Element>> queues = new Dictionary<int, Queue<Element>>();

        private Element Status(Entity e, string s, int rgb, int life, int delay, bool randomized)
        {
            if (e == null || string.IsNullOrEmpty(s) || !objects.ById.TryGetValue(e.Id, out var v)) return null;
            return new Element
            {
                Who = v, Text = s, Rgb = rgb, Life = Math.Max(1, life), Delay = delay, Randomized = randomized,
                X = randomized ? PlusMinus(v.TextureWidth / 2f) : 0, Y = -v.TextureHeight * (v.Size / 100f) * 5 - 20, Drift = randomized ? PlusMinus(20) : 20,
            };
        }
        private float PlusMinus(float a) => (float)(random.NextDouble() * 2 - 1) * a;

        /// <summary>Map.addStatusText: CharacterStatusText.</summary>
        public void AddStatus(Entity e, string s, int rgb, int life, int delay, bool randomized) { if (Gather(e, s, rgb, delay)) return; var x = Status(e, s, rgb, life, delay, randomized); Gathered(x); if (x != null) shown.Add(x); }

        /// <summary>MapOverlay.addQueuedText: one after the other for each object.</summary>
        public void AddQueued(Entity e, string s, int rgb, int life, int delay)
        {
            var x = Status(e, s, rgb, life, delay, false); if (x == null) return;
            if (!queues.TryGetValue(e.Id, out var q)) queues[e.Id] = q = new Queue<Element>();
            x.Queue = q; q.Enqueue(x); if (q.Count == 1) shown.Add(x);
        }

        public void AddBalloon(Entity e, string s, int back, int line, int rgb, int seconds, bool hideable)
        {
            if (e == null || s == null || !objects.ById.TryGetValue(e.Id, out var v)) return;
            for (int i = 0; i < shown.Count; i++) if (shown[i].Balloon && shown[i].Who == v) { shown.RemoveAt(i); break; }
            shown.Add(new Element { Balloon = true, Who = v, Text = s, Back = back, Line = line, Rgb = rgb, Life = seconds * 1000, Hideable = hideable, Emotes = new List<WorldText.EmoteAt>() });
        }

        public void Forget(ObjectView v) { for (int i = shown.Count - 1; i >= 0; i--) if (shown[i].Who == v) shown.RemoveAt(i); queues.Remove(v.E.Id); }

        public void Draw(int now)
        {
            bool balloons = Options?.Get("textBubbles", true) ?? true, tags = objects.Tags; floats.Clear(); rowOf.Clear(); cardShown = false;
            for (int i = 0; i < shown.Count;)
            {
                var x = shown[i]; if (x.Start == 0) x.Start = now + x.Delay;
                int age = now - x.Start;
                if (age > x.Life)
                {
                    shown.RemoveAt(i);
                    if (x.Queue != null) { x.Queue.Dequeue(); if (x.Queue.Count > 0) shown.Add(x.Queue.Peek()); }
                    continue;
                }
                i++; if (age < 0 || !x.Who.Drawn || x.Balloon && x.Hideable && !balloons) continue;
                if (tags && !x.Balloon) { Rise(x, age); continue; }
                if (x.Picture == null || !x.Picture.Alive || x.Scale != text.Scale)
                {
                    x.Scale = text.Scale;
                    if (x.Balloon) { emotes ??= new EmoteTable(data.Xml("EmotesXML")); x.Picture = text.Balloon(x.Text, x.Back, x.Line, x.Rgb, emotes, cellOf, x.Emotes, out x.Wide, out x.High); }
                    else x.Picture = text.Status(x.Text, x.Rgb);
                    if (x.Picture == null) continue;
                }
                if (x.Balloon) DrawBalloon(x, now, age); else DrawStatus(x, age);
            }
        }

        private void DrawStatus(Element x, int age)
        {
            float part = age / (float)x.Life, side = 0, up = part * 20; if (x.Randomized) { float d = part * x.Drift; side = x.X > 0 ? x.X - d : x.X + d; }
            Color32 c = WorldBatch.White; c.a = (byte)(255 * Mathf.Clamp01(15 / Math.Max(0.01f, up))); var p = x.Picture;
            batch.Upright(p, x.Who.Ground.x + side - (p.UnitsWide - 2 * WorldText.StatusPad) / 2 - WorldText.StatusPad, x.Who.Ground.y + x.Y - up - (p.UnitsHigh - 2 * WorldText.StatusPad) / 2 + 2 - WorldText.StatusPad, p.UnitsHigh, c, WorldBatch.None);
        }

        private void DrawBalloon(Element x, int now, int age)
        {
            Color32 c = WorldBatch.White; c.a = (byte)(255 * Mathf.Clamp01(age / 300f)); var v = x.Who;
            float left = Snap((int)(v.Ground.x - (int)x.Wide / 2f), cam.Left), top = Snap((int)(v.Ground.y - x.High - v.TextureHeight * (v.Size / 100f) * 5 - 2), cam.Top);
            batch.Upright(x.Picture, left - WorldText.BalloonPad, top - WorldText.BalloonPad, x.Picture.UnitsHigh, c, WorldBatch.None);
            foreach (var e in x.Emotes)
            {
                var p = baker.Raw(cellOf(e.Emote.Sheet, e.Emote.Frames[now / EmoteTable.FrameTime % e.Emote.Frames.Length])); if (p == null) continue;
                batch.Turned(p, left + e.X + p.W * e.Emote.Scale / 2, top + e.Y + p.H * e.Emote.Scale / 2, e.Emote.Scale, 0, false, c);
            }
        }
        private float Snap(float x, float origin) => Mathf.Round((x - origin) * cam.PixelsPerUnit) / cam.PixelsPerUnit + origin;

        // ---- arrows

        private sealed class Arrow { public Entity Who; public Vector2 At; public float Turn; public bool Shown, Over, IsQuest; public readonly List<Entity> More = new List<Entity>(); public int Size; public Picture Picture; public int PictureTurn = int.MinValue, PictureSize; public float PictureScale; }
        private readonly Arrow[] arrows = { new Arrow(), new Arrow(), new Arrow(), new Arrow(), new Arrow(), new Arrow(), new Arrow(), new Arrow(), new Arrow { IsQuest = true } };
        private const int Most = NearbyPlayers.Shown;
        private readonly List<ObjectView> members = new List<ObjectView>(); private int membersAt = int.MinValue; private int quest = -1, questAt; private float arrowScale = 1;

        /// <summary>map/Quest: a new quest shows 200 ms later.</summary>
        public void QuestCompleted(int now) => questAt = now + 200;

        // objects/Party: the eight nearest players within 50 tiles, locked ones first and from anywhere
        private void FindMembers(int now)
        {
            if (membersAt != int.MinValue && now < membersAt + 500) return;
            membersAt = now; members.Clear(); var me = objects.Player; if (me == null) return;
            foreach (var v in objects.List)
                if (v.Kind == ObjectView.Kinds.Player && v != me && (Far(v) <= 2500 || (Social?.Locked(v.E) ?? false))) members.Add(v);
            members.Sort(nearest ??= (a, b) =>
            {
                bool la = Social?.Locked(a.E) ?? false, lb = Social?.Locked(b.E) ?? false; if (la != lb) return la ? -1 : 1;
                int c = Far(a).CompareTo(Far(b)); return c != 0 ? c : a.E.Id.CompareTo(b.E.Id);
            });
            if (members.Count > Most) members.RemoveRange(Most, members.Count - Most);
        }
        private Comparison<ObjectView> nearest;
        private float Far(ObjectView v) { float x = v.E.X - objects.Player.E.X, y = v.E.Y - objects.Player.E.Y; return x * x + y * y; }

        /// <summary>mouse in map units; panel is how much of the right side the side panel covers.</summary>
        public void DrawArrows(int now, Vector2 mouse, float panel)
        {
            if (objects.Player == null) return;
            FindMembers(now); arrowScale = Math.Min(cam.Width, cam.Height) / 600;
            for (int i = 0; i < Most; i++)
            {
                var a = arrows[i];
                if (!a.Over)
                {
                    a.Who = null; a.More.Clear();
                    if (i < members.Count && !(cam.First && Ui.Modern && !(Social?.Locked(members[i].E) ?? false) && !(Social?.PartyMember(members[i].E) ?? false)) && !members[i].Drawn && !members[i].E.Dead && members[i].Square != null)
                    {
                        a.Who = members[i].E;
                        for (int k = 0; k < i; k++) // arrows that would lie on each other become one
                        {
                            var o = arrows[k]; if (!o.Shown || (a.At - o.At).sqrMagnitude >= 64) continue;
                            if (!o.Over) o.More.Add(a.Who); a.Who = null; break;
                        }
                    }
                }
                Aim(a, mouse, panel); if (a.Shown) if (Ui.Modern) DrawArrow(a, 0x0E1014, 0x5FD08A); else DrawArrow(a, 0xFFFFFF, 0x3FC752);
            }
            var q = arrows[Most]; if (world.QuestId != quest) { if (quest == -1 && world.QuestId != -1) questAt = now + 200; quest = world.QuestId; }
            if (!q.Over) q.Who = now >= questAt && world.Entities.TryGetValue(quest, out var e) ? e : null;
            Aim(q, mouse, panel); if (q.Shown) { if (Ui.Modern) DrawArrow(q, 0x0E1014, 0xF08A3C); else DrawArrow(q, 0xF98441, 0xC52222); DrawQuestTip(q); }
            for (int i = 0; i < Most; i++) if (arrows[i].Shown && arrows[i].Over) DrawPlayersTip(arrows[i]);
        }

        // GameObjectArrow.draw
        private void Aim(Arrow a, Vector2 mouse, float panel)
        {
            a.Shown = false; if (a.Who == null || !world.Entities.ContainsKey(a.Who.Id)) { a.Who = null; a.Over = false; return; }
            Vector2 p = cam.Project(a.Who.X, a.Who.Y); float right = cam.Right - panel;
            if (!WorldCamera.Leaves(cam.Left, cam.Top, right, cam.Bottom, p.x, p.y, out a.At)) { a.Over = false; if (!a.IsQuest) a.Who = null; return; }
            a.Shown = true; a.Turn = WorldCamera.ArrowTurn(cam.Left, cam.Top, right, cam.Bottom, a.At, p.x, p.y);
            // the mouse over the triangle
            Vector2 m = (mouse - a.At) / arrowScale; float c = Mathf.Cos(a.Turn * Mathf.Deg2Rad), s = Mathf.Sin(a.Turn * Mathf.Deg2Rad), along = m.x * c + m.y * s - 3, off = Math.Abs(m.y * c - m.x * s), size = a.Over ? 11 : a.IsQuest ? 11 : 8;
            a.Over = along >= 0 && along <= size && off <= along + 1; a.Size = a.IsQuest || a.Over ? 11 : 8;
        }

        private void DrawArrow(Arrow a, int line, int fill)
        {
            int turn = Mathf.RoundToInt(a.Turn);
            if (a.Picture == null || !a.Picture.Alive || a.PictureTurn != turn || a.PictureSize != a.Size || a.PictureScale != text.Scale * arrowScale)
            { a.PictureTurn = turn; a.PictureSize = a.Size; a.PictureScale = text.Scale * arrowScale; a.Picture = ArrowPicture(turn, a.Size, line, fill, a.PictureScale, a.IsQuest); if (a.Picture == null) return; }
            batch.Upright(a.Picture, a.At.x - a.Picture.UnitsWide / 2, a.At.y - a.Picture.UnitsHigh / 2, a.Picture.UnitsHigh, WorldBatch.White, WorldBatch.None);
        }

        private readonly Dictionary<long, Picture> arrowPictures = new Dictionary<long, Picture>();
        private Picture ArrowPicture(int turn, int size, int line, int fill, float scale, bool isQuest)
        {
            long key = ((long)(scale * 1000) << 16 | (uint)(turn + 180)) << 8 | (uint)size << 1 | (isQuest ? 1u : 0);
            if (arrowPictures.TryGetValue(key, out var p) && p != null && p.Alive) return p;
            return arrowPictures[key] = text.Arrow(turn, size, arrowScale, line, fill);
        }

        /// <summary>The entity or entities under the mouse on an arrow: for the menus (setMenu). True when there is one.</summary>
        public bool Hovered(out Entity questObject, List<Entity> players)
        {
            questObject = null; players.Clear();
            if (arrows[Most].Shown && arrows[Most].Over) questObject = arrows[Most].Who;
            for (int i = 0; i < Most; i++) if (arrows[i].Shown && arrows[i].Over) { players.Add(arrows[i].Who); players.AddRange(arrows[i].More); }
            return questObject != null || players.Count > 0;
        }

        // ---- the arrows' tooltips (ToolTip, PortraitToolTip, QuestToolTip, PlayerGroupToolTip)

        private struct Tip { public Picture Box; public float W, H, Scale; public int Back; }
        private Tip portraitTip, questTip, playersTip; private readonly Dictionary<string, Picture> labels = new Dictionary<string, Picture>();

        // GameObjectArrow.positionTooltip: against the arrow's end, slid so that it leans with the arrow. Gives the content's corner.
        private Vector2 PlaceTip(Arrow a, float w, float h, float panel)
        {
            float t = a.Turn * Mathf.Deg2Rad, x = 26 * Mathf.Cos(t), y = 26 * Mathf.Sin(t), tan = Mathf.Tan(t); Vector2 at;
            if (a.Turn >= 45 && a.Turn <= 135) at = new Vector2((x + x + w / tan) / 2 - w / 2, y);
            else if (a.Turn <= -45 && a.Turn >= -135) at = new Vector2((x + x - w / tan) / 2 - w / 2, y - h);
            else if (a.Turn < 45 && a.Turn > -45) at = new Vector2(x, (y + y + h * tan) / 2 - h / 2);
            else at = new Vector2(x - w, (y + y - h * tan) / 2 - h / 2);
            return a.At + at * arrowScale;
        }

        private void DrawBox(ref Tip tip, Vector2 at, float w, float h, int back)
        {
            float s = text.Scale * arrowScale; bool ofQuest = back == 0x5C1D1D; if (Ui.Modern) back = 0x15171D;
            if (tip.Box == null || !tip.Box.Alive || tip.W != w || tip.H != h || tip.Scale != s || tip.Back != back) { tip.W = w; tip.H = h; tip.Scale = s; tip.Back = back; tip.Box = text.Box(w + 12, h + 12, back, ofQuest ? Ui.Modern ? 0xE58A45 : 0xFC8642 : Ui.Modern ? 0x59606C : 0xFFFFFF, arrowScale); }
            if (tip.Box != null) batch.Upright(tip.Box, at.x - 18 * arrowScale, at.y - 18 * arrowScale, tip.Box.UnitsHigh, WorldBatch.White, WorldBatch.None);
        }

        private void Label(string s, float size, int rgb, Vector2 at)
        {
            string key = s; if (!labels.TryGetValue(key, out var p) || p == null || !p.Alive || labelScale != text.Scale * arrowScale)
            { if (labels.Count > 64 || labelScale != text.Scale * arrowScale) labels.Clear(); labelScale = text.Scale * arrowScale; labels[key] = p = text.Label(s, size, rgb, arrowScale); if (p == null) return; }
            batch.Upright(p, at.x - 2 * arrowScale, at.y - 2 * arrowScale, p.UnitsHigh, WorldBatch.White, WorldBatch.None);
        }
        private float labelScale;

        // getPortrait: 4 px wide per texture pixel of 8, whatever the size
        private Picture Portrait(ObjectView v)
        {
            var t = v.Def.Portrait ?? v.Texture; var c = objects.CellOf(sprites.Of(t, v.E.Id), out var mask); if (!c.Valid) return null;
            return baker.Get(new Look { Cell = c, Mask = mask, Size = (int)(4f / c.W * 100), Tex1 = v.E.Int(StatType.Tex1), Tex2 = v.E.Int(StatType.Tex2), Flags = Look.Flag.Large | (Ui.Modern ? Look.Flag.Smooth : 0) });
        }

        private static int Health(float k) { k = Mathf.Clamp01(k); return (int)(255 * (1 - k)) << 16 | (int)(255 * k) << 8; }

        private void DrawQuestTip(Arrow a)
        {
            if (!objects.ById.TryGetValue(a.Who.Id, out var v)) return; if (objects.Tags) { if (a.Over || (Options?.Get("showQuestPortraits", true) ?? true)) Announce(a, v.MaxHp > 0 ? v.Hp / (float)v.MaxHp : 0); return; }
            var p = Portrait(v); if (p == null) return; float s = arrowScale, k = v.MaxHp > 0 ? v.Hp / (float)v.MaxHp : 0;
            if (!a.Over)
            {
                if (!(Options?.Get("showQuestPortraits", true) ?? true)) return;
                float w = p.W - 20, h = p.H - 20 + 7; var at = PlaceTip(a, w, h, 0); DrawBox(ref portraitTip, at, w, h, 0x5C1D1D);
                batch.Quad(p, at, at + new Vector2(w * s, 0), at + new Vector2(w, p.H - 20) * s, at + new Vector2(0, (p.H - 20) * s), new Vector2(10, 10), new Vector2(p.W - 10, 10), new Vector2(p.W - 10, p.H - 10), new Vector2(10, p.H - 10), WorldBatch.White, WorldBatch.None, WorldBatch.Clamp);
                if (Ui.Modern) { batch.Pill(at.x, at.y + (p.H - 16) * s, w * s, 3.6f * s, new Color32(60, 64, 74, 255)); if (k > 0) batch.Pill(at.x, at.y + (p.H - 16) * s, w * k * s, 3.6f * s, WorldBatch.Rgb(0xE5484D)); return; }
                batch.Rect(at.x, at.y + (p.H - 16) * s, w * s, 3 * s, WorldBatch.Rgb(0x545454)); batch.Rect(at.x, at.y + (p.H - 16) * s, w * k * s, 3 * s, WorldBatch.Rgb(Health(k)));
                return;
            }
            string name = NameOf(v); float nw = text.Width(name, 13), wide = Math.Max(90, 32 + nw), high = 32 + p.H - 4; var o = PlaceTip(a, wide, high, 0); DrawBox(ref questTip, o, wide, high, 0x5C1D1D);
            Label("Quest!", 22, 0xFC8642, o); batch.Turned(p, o.x + (p.W / 2f - 4) * s, o.y + (32 + p.H / 2f - 4) * s, s, 0, false, WorldBatch.White); Label(name, 13, 0xB3B3B3, o + new Vector2(32, 38) * s);
            float bx = o.x + (p.W - 7) * s, by = o.y + 58 * s, bw = Math.Max(20, wide - p.W + 7) * s; if (Ui.Modern) { batch.Pill(bx, by, bw, 3.6f * s, new Color32(60, 64, 74, 255)); if (k > 0) batch.Pill(bx, by, bw * k, 3.6f * s, WorldBatch.Rgb(0xE5484D)); return; }
            batch.Rect(bx, by, bw, 3 * s, WorldBatch.Rgb(0x545454)); batch.Rect(bx, by, bw * k, 3 * s, WorldBatch.Rgb(Health(k)));
        }
        private static string NameOf(ObjectView v) => string.IsNullOrEmpty(v.E.Name) ? v.Def.Name : v.E.Name;

        private void DrawPlayersTip(Arrow a)
        {
            float s = arrowScale, wide = 60; int rows = 1 + a.More.Count; for (int i = 0; i < rows; i++) if (objects.ById.TryGetValue((i == 0 ? a.Who : a.More[i - 1]).Id, out var v)) wide = Math.Max(wide, 32 + text.Width(NameOf(v), 13));
            var o = PlaceTip(a, wide, rows * 32, 0); DrawBox(ref playersTip, o, wide, rows * 32, 0x363636);
            for (int i = 0; i < rows; i++)
            {
                if (!objects.ById.TryGetValue((i == 0 ? a.Who : a.More[i - 1]).Id, out var v)) continue;
                var p = Portrait(v); if (p != null) batch.Turned(p, o.x + (p.W / 2f - 4) * s, o.y + (i * 32 + p.H / 2f - 4) * s, s, 0, false, WorldBatch.White);
                Label(NameOf(v), 13, 0xB3B3B3, o + new Vector2(32, i * 32 + 6) * s);
            }
        }
    }
}
