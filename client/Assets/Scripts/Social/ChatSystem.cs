using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>The chat at the bottom left: the AIR client's TextBox (600 x 600 at 0,0; lines grow up from the bottom) and what the packets write into it.</summary>
    [GameSystem(510)]
    public sealed class ChatSystem : GameSystem, IChat
    {
        private const float FieldWidth = 600, Left = 2, Indent = 20, RowHeight = 16, BlockSpacing = 4, FontSize = 14, EmoteSpace = 5, Ascent = .75f * FontSize;
        private const string Client = "*Client*", Connected = "Connected!", Label = "release: " + Hello.Build;
        private static readonly Fx Outline = Fx.Glow(0, 1, 3, 2);

        private readonly ChatLog log = new ChatLog();
        private readonly UiInput input = new UiInput { MaxLength = 128 };
        private readonly List<ChatPiece> laid = new List<ChatPiece>();
        private EmoteTable emotes = new EmoteTable();
        private float laidFor; private bool typing; private int openedFrame;
        private Func<ChatPiece, float> measure;

        protected override void Init()
        {
            Ctx.Provide<IChat>(this);
            measure = Measure;
            Ctx.Packets.On<Text>(p => Add(new ChatLine { Name = p.Name, ObjectId = p.ObjectId, Stars = p.NumStars, Recipient = p.Recipient, Text = p.Message, NameColor = p.NameColor, TextColor = p.TextColor }));
            Ctx.Packets.On<GuildResult>(p => Line("*Error*", p.ErrorText));
            Ctx.Packets.On<TradeRequested>(p => Line("", p.Name + " wants to trade with you.  Type \"/trade " + p.Name + "\" to trade."));
            Ctx.Packets.On<TradeDone>(p => Line("", p.Description));
            Ctx.Packets.On<InvitedToGuild>(p => Line("", "You have been invited by " + p.Name + " to join the guild " + p.GuildName + ".\n  If you wish to join type \"/join " + p.GuildName + "\""));
            Ctx.Packets.On<InvitedToParty>(p => Line("", "You have been invited by " + p.Name + " to join to his Party!\n If you wish to join type /paccept " + p.PartyId));
            string xml = Path.Combine(Application.streamingAssetsPath, "Data", "EmotesXML.xml");
            if (System.IO.File.Exists(xml)) emotes = new EmoteTable(XElement.Load(xml));
        }

        // ---- IChat
        public void Line(string name, string text, Color? color = null)
        {
            // TextBoxMediator writes the build's label when a world's TextBox is made, which is just before the connection stands.
            if (name == Client && text == Connected) { log.NewWorld(); Add(new ChatLine { Name = Client, Text = Label }); }
            Color32 c = color ?? Color.black;
            Add(new ChatLine { Name = name ?? "", Text = text ?? "", TextColor = c.r << 16 | c.g << 8 | c.b });
        }
        public void Open(string prefix = "") { typing = input.Focused = true; input.Set(prefix); openedFrame = Time.frameCount; log.ResetTeller(); }
        public void Say(string text) => Ctx.Send(new PlayerText { Text = text });

        private void Add(ChatLine line) { if (Off(line.Channel)) return; line.Time = Ctx.Now; log.Add(line, Me); }
        private bool Off(string channel) => channel != null && !(Ctx.Get<IOptions>()?.Get(channel, true) ?? true);
        private string Me => Ctx.Get<IAccount>()?.Name is string n && n != "" ? n : Ctx.World.Player?.Name;

        // ---- keys (TextBox.onKeyUp; the input part raises these seven when the key goes up)
        public override void Tick(int now, int dt)
        {
            var keys = Ctx.Get<IInput>();
            if (Ctx.Screen != Screen.Game) { if (typing) Close(); return; }
            if (keys == null || !keys.HotKeysEnabled) return; // a full screen window is open
            bool free = !keys.Captured;
            if (free && keys.Pressed("chatCommand")) Open("/");
            else if (free && keys.Pressed("chat")) Open();
            else if (free && keys.Pressed("guildChat")) Open("/g ");
            else if (free && keys.Pressed("partyChat")) Open("/p ");
            if ((free || typing && input.Focused) && keys.Pressed("tell"))
            {
                if (free) Open();
                input.Set(log.TellPrefix(UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift)));
            }
            if (keys.Pressed("scrollChatUp")) log.ScrollUp();
            if (keys.Pressed("scrollChatDown")) log.ScrollDown();
        }

        internal bool Typing => typing;
        private void Close() { typing = input.Focused = false; input.Text = ""; }

        private void Submit()
        {
            string text = input.Text; Close();
            if (text.Length == 0) return;
            if (!ChatCommands.IsLocal(text)) { if (Ctx.World.Player != null) Say(text); return; }
            var options = Ctx.Get<IOptions>();
            string answer = ChatCommands.Run(text, options == null ? "1" : options.Get("mscale", 1f).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture), out float? scale);
            if (scale != null) options?.Set("mscale", scale.Value);
            if (answer != null) Line("*Help*", answer);
        }

        // ---- drawing
        public override void DrawUi()
        {
            // While connecting the lines stand on the black window ("Connecting to...", "Connected!"); typing and the menu need a world.
            if (Ctx.Screen != Screen.Game && !(Ctx.Screen == Screen.Connecting && Ui.Repaint)) return;
            float scale = Ctx.Get<IOptions>()?.Get("chatScale", 1f) ?? 1;
            using (Ui.At(0, StageUi.Height * (1 - scale), scale)) { if (typing && Ctx.Screen == Screen.Game) DrawInput(); DrawLines(); }
        }

        private void DrawInput()
        {
            var e = Event.current;
            if (input.Focused)
            {
                // Sent when Return goes down, so the next key plays already. Its way up would open the field again (Unity tells the GUI first, then Tick): it is spent.
                if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) && Time.frameCount > openedFrame)
                { e.Use(); Ctx.Get<IInput>()?.Spend(13); Submit(); return; }
                if (e.type == EventType.KeyUp && e.keyCode == KeyCode.PageUp) { log.ScrollUp(); e.Use(); }
                if (e.type == EventType.KeyUp && e.keyCode == KeyCode.PageDown) { log.ScrollDown(); e.Use(); }
            }
            var r = new Rect(0, StageUi.Height - 20, FieldWidth - 2, 18);
            if (Ui.Modern)
            {
                r = new Rect(6, StageUi.Height - 26, FieldWidth - 180, 21); Ui.Card(r, 7, true, Ui.Accent, input.Focused ? .7f : .25f); if (input.Text == "" && Ui.Repaint) Ui.Text(r.x + 6, r.y + .5f, "Say something, or / for a command", FontSize, Ui.Faint);
                input.Draw(new Rect(r.x + 5, r.y + .5f, r.width - 10, r.height - 1), FontSize, Draw.White, true, Ui.Soft); return;
            }
            Ui.CutFrame(r, 0, 1, Draw.White);
            // A press elsewhere takes the focus: the text stays, the keys move the player again.
            input.Draw(r, FontSize, Draw.White, true, Outline);
        }

        private void DrawLines()
        {
            var e = Event.current; bool menu = e.type == EventType.MouseDown && e.button == 1;
            if (e.type != EventType.Repaint && !menu) return;
            // in first person the row at the bottom needs the middle: shorter lines
            float field = World3D.FirstPerson.Folded ? Mathf.Max(260, (StageUi.Width - 372) / 2 / Mathf.Max(.1f, GUI.matrix.m11 / StageUi.Scale)) : FieldWidth; if (field != laidFor) { laidFor = field; foreach (var l in log.Lines) l.Laid = null; }
            log.Range(out int first, out int end); float height = 0;
            for (int i = first; i < end; i++)
            {
                var l = log.Lines[i]; if (!Seen(l)) continue;
                if (l.Laid == null) { l.Laid = new List<ChatPiece>(); l.Rows = ChatFormat.Wrap(ChatFormat.Pieces(l, emotes.Has), field - 4, Indent, measure, l.Laid); if (l.Laid.Count == 0) l.Rows = 0; }
                height += l.Rows * RowHeight + (height == 0 ? 0 : BlockSpacing);
            }
            if (Ui.Modern && !menu && Ctx.Screen == Screen.Game) Backing(first, end, height);
            float y = StageUi.Height - (typing ? 8 + 18 : 4) - height, left = Left; bool modern = Ui.Modern; if (modern) { left = 8; y -= typing ? 6 : 5; }
            for (int i = first; i < end; i++)
            {
                var l = log.Lines[i]; if (!Seen(l)) continue;
                if (menu) { if ((!modern || Fresh(l) > .1f) && Hit(l, left, y, e.mousePosition)) { e.Use(); PlayerMenu(l); return; } }
                else if (!modern) foreach (var p in l.Laid) DrawPiece(l, p, Left + p.X, y + p.Row * RowHeight);
                else
                {
                    // new lines come in from the left, old ones fade
                    float age = Ctx.Now - l.Time, on = Mathf.Clamp01(age / 180f), shown = on * (Ctx.Screen == Screen.Game ? Fresh(l) : 1); var old = GUI.color; GUI.color = new Color(old.r, old.g, old.b, old.a * shown);
                    foreach (var p in l.Laid) DrawPiece(l, p, left + p.X - 10 * (1 - on) * (1 - on), y + p.Row * RowHeight); GUI.color = old;
                }
                y += l.Rows * RowHeight + BlockSpacing;
            }
        }

        /// <summary>One even pane behind the lines that are still fresh, gone with them.</summary>
        private void Backing(int first, int end, float height)
        {
            float wide = 0, tall = 0, on = 0; for (int i = end - 1; i >= first; i--)
            {
                var l = log.Lines[i]; if (!Seen(l)) continue; float age = Ctx.Now - l.Time, k = Fresh(l); if (k <= 0) break; on = Mathf.Max(on, k * Mathf.Clamp01(age / 200f)); tall += l.Rows * RowHeight + (tall == 0 ? 0 : BlockSpacing); foreach (var p in l.Laid) wide = Mathf.Max(wide, p.X + p.Width);
            }
            float step = 1 - Mathf.Exp(-Time.unscaledDeltaTime * 12); if (on <= .01f || tall <= 0) { backW = backH = 0; return; } if (backH <= 0) { backW = wide; backH = tall; } backW = Mathf.Lerp(backW, wide, step); backH = Mathf.Lerp(backH, tall, step); float bottom = StageUi.Height - (typing ? 32 : 5) + 1; var r = new Rect(4, bottom - backH - 3, backW + 10, backH + 5); Ui.Glow(r, 8, 16, 0x07080C, .50f * on, true); // even inside, soft at its edges
        }
        private float backW, backH;
        /// <summary>How much of a line is still there: after a quarter of a minute it goes, unless somebody types or scrolls back.</summary>
        private float Fresh(ChatLine l) => log.ShowAll || typing ? 1 : Mathf.Clamp01((15000 - (Ctx.Now - l.Time)) / 2000f);
        private bool Seen(ChatLine l) => log.Visible(l, Ctx.Now) || Ui.Modern && typing;

        private void DrawPiece(ChatLine line, ChatPiece p, float x, float y)
        {
            if (p.Kind == ChatPieceKind.Text) { ChatFont.Draw(x, y, p.Text, FontSize, (uint)p.Color); return; }
            if (p.Kind == ChatPieceKind.Star)
            {
                // FameUtil.numStarsToIcon: the star at 2,1 on a dark disc of radius 8. A picture stands on the line's baseline; this one is 3 lower.
                float top = y + Ascent - 16 + 3;
                // The lines' black glow (strength 2) lies under the disc of 0.4 as well: together it is nearly black, with a soft rim.
                if (Ui.Modern) { Ui.Star(x + 2, top + 1.5f, Draw.StarColor(line.Stars), 1, Ui.SoftWorld); return; }
                Ui.Round(new Rect(x - .7f, top - .7f, 17.4f, 17.4f), 17.4f, 0, .4f); Ui.Round(new Rect(x, top, 16, 16), 16, 0, .8f); Draw.Star(x + 2, top + 1, line.Stars); return;
            }
            var emote = emotes.Find(p.Text); var sprites = Ctx.Get<ISprites>(); if (emote == null || sprites == null) return;
            var s = sprites.Get(emote.Sheet, emote.Frames[emote.Animated ? Ctx.Now / EmoteTable.FrameTime % emote.Frames.Length : 0]); if (!s.Valid) return;
            float h = Mathf.Floor(s.Height * emote.Scale);
            Draw.Picture(s, new Rect(x, y + Ascent - (h - EmoteSpace) - 2, Mathf.Floor(s.Width * emote.Scale), h));
        }

        private float Measure(ChatPiece p)
        {
            if (p.Kind == ChatPieceKind.Text) return ChatFont.Width(p.Text, FontSize);
            if (p.Kind == ChatPieceKind.Star) return 16 + 2;
            var emote = emotes.Find(p.Text); var s = Ctx.Get<ISprites>()?.Get(emote.Sheet, emote.Frames[0]) ?? default;
            return Mathf.Floor((s.Valid ? s.Width : 16) * emote.Scale);
        }

        // ---- right click on a line: the menu of the player who wrote it, if he is here
        private static bool Hit(ChatLine l, float left, float y, Vector2 m)
        {
            foreach (var p in l.Laid) if (new Rect(left + p.X, y + p.Row * RowHeight, p.Width, RowHeight).Contains(m)) return true;
            return false;
        }
        private void PlayerMenu(ChatLine l)
        {
            if (Ctx.World.Entities.TryGetValue(l.ObjectId, out var e) && e.IsPlayer && e != Ctx.World.Player) Ctx.Get<SocialSystem>()?.ChatPlayerMenu(e);
        }
    }
}
