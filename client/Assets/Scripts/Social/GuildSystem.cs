using System;
using System.Collections.Generic;
using System.Xml.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>The guild's windows: the chronicle (GuildChronicleScreen with GuildPlayerList: members and upgrades), the board (GuildBoardWindow) and CreateGuildFrame.</summary>
    [GameSystem(890)]
    public sealed class GuildSystem : GameSystem
    {
        private enum Window { None, Chronicle, Board, Create }
        private Window open; private int openedAt;
        private Action<GuildResult> onResult; // the one GuildResult a window waits for (GUILDRESULTEVENT)
        /// <summary>Counts the windows opened, so a late reply of the app engine finds out that its window is gone.</summary>
        private int visit;

        protected override void Init() { Ctx.Provide(this); Ctx.Packets.On<GuildResult>(p => { var f = onResult; onResult = null; f?.Invoke(p); }); }
        public override void LeaveWorld() => Close();
        public override void Tick(int now, int dt) { if (open != Window.None && Ctx.Screen != Screen.Game) Close(); }

        private void Open(Window w)
        {
            Close(); open = w; openedAt = Ctx.Now; visit++; Ui.Cover(this, _ => true);
            var i = Ctx.Get<IInput>(); if (i != null) { i.Clear(); i.PlayerEnabled = i.HotKeysEnabled = false; }
        }
        private void Close()
        {
            if (open == Window.None) return;
            open = Window.None; Ui.Uncover(this); onResult = null; visit++; guildName.Focused = false; editor.Blur();
            var i = Ctx.Get<IInput>(); if (i != null) i.PlayerEnabled = i.HotKeysEnabled = true;
        }

        public override void DrawUi() { if (SocialInput.Drawing) ShowWindow(); }
        internal void ShowWindow()
        {
            if (open == Window.None || Ctx.Screen != Screen.Game) return;
            using (Ui.Window(this))
            {
                switch (open) { case Window.Chronicle: DrawChronicle(); break; case Window.Board: DrawBoard(); break; case Window.Create: DrawCreate(); break; }
                if (open != Window.None) Ui.Block(new Rect(0, 0, StageUi.Width, StageUi.Height));
            }
        }

        internal void Demo(XElement xml, bool members) { Open(Window.Chronicle); hideList = false; Read(xml); showMembers = members; }
        internal void Demo(string text) { Open(Window.Board); editing = false; boardNote = null; board = text; bar.Pos = 0; }

        internal bool IsOpen => open != Window.None; internal string Board => board;
        internal void DemoEdit() { editing = true; editor.Start(board ?? ""); }
        internal void DemoSave() => Save();
        internal void DemoClose() => Close();

        // ================ chronicle
        private const float MemberHeight = 64, ListTop = 110, ListHeight = 430, ListWidth = 756;
        private sealed class Member { public string Name; public int Rank, Fame; public string Seen; }
        private readonly List<Member> members = new List<Member>(); private readonly int[] boosts = new int[3];
        private XElement guild; private bool showMembers = true, hideList; private int guildFame, listAt; private readonly UiSlider slider = new UiSlider();
        private static readonly Fx Shadow8 = Fx.Shadow(0, 0, 0, 1, 8);

        internal void OpenChronicle() { Open(Window.Chronicle); LoadMembers(); }

        private void LoadMembers()
        {
            guild = null; hideList = false; showMembers = true; slider.Reset(); int mine = visit;
            Ctx.Get<IAccount>()?.Request("/guild/listMembers", new Dictionary<string, string> { ["num"] = "50", ["offset"] = "0" }, (ok, body) =>
            {
                if (!ok || mine != visit || open != Window.Chronicle) return; // the AIR client goes on saying "Loading..."
                try { Read(XElement.Parse(body)); } catch (System.Xml.XmlException e) { Debug.LogWarning("guild/listMembers: " + e.Message); }
            });
        }

        private static int Int(XElement x, string name) => int.TryParse((string)x.Element(name), out int v) ? v : 0;
        private void Read(XElement xml)
        {
            guild = xml; guildFame = Int(xml, "CurrentFame"); listAt = Ctx.Now; members.Clear();
            boosts[0] = Int(xml, "LootBoost"); boosts[1] = Int(xml, "FameBoost"); boosts[2] = Int(xml, "SlotBoost");
            string me = Ctx.World.Player?.Name; var now = DateTime.Now;
            foreach (var m in xml.Elements("Member"))
            {
                string name = (string)m.Element("Name") ?? ""; long.TryParse((string)m.Element("LastSeen"), out long seen);
                members.Add(new Member { Name = name, Rank = Int(m, "Rank"), Fame = Int(m, "Fame"), Seen = GuildRules.LastSeen(DateTimeOffset.FromUnixTimeSeconds(seen).LocalDateTime, now, name == me) });
            }
        }

        private void DrawChronicle()
        {
            float w = StageUi.Width, left = StageUi.MenuX; Color old = GUI.color;
            GUI.color = new Color(1, 1, 1, Mathf.Clamp01((Ctx.Now - openedAt) / 300f));
            if (Ui.Modern) { Ui.Scene(4, .82f); Ui.Hair(0, 100, w, .4f); } else { Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0x2B2B2B, .9f); Ui.Fill(new Rect(0, 100, w, StageUi.Height - 100), 0, .3f); Ui.Fill(new Rect(0, 99, w, 2), 0x5E5E5E); }
            Ui.Slice("new_popup_header", 0, -58.5f, w); Ui.Slice("popup_content_decoration2", left + 300, -17, 200, 75);
            if (!hideList)
            {
                if (Tab(left + 5, "Members", showMembers)) showMembers = true;
                if (Tab(left + 85, "Manage", !showMembers)) showMembers = false;
                if (guild == null) { var m = Ui.Measure("Loading...", 22, true); Ui.Text(left + 400 - (m.x + 4) / 2, StageUi.Height / 2 - (m.y + 4) / 2, "Loading...", 22, Draw.Grey, true, Shadow8); }
                else
                {
                    string name = (string)guild.Attribute("name") ?? "", fame = guildFame.ToString();
                    Ui.Text(left + 400 - (Ui.Measure(name, 24, true).x + 4) * .5f, 13, name, 24, Draw.White, true, Shadow8);
                    var f = Ui.Measure(fame, 22); Ui.Text(w - 32 - f.x - 4, 16 - (f.y + 4) / 2, fame, 22, Draw.White, false, Shadow8); FameIcon(w - 40, 16 - 20);
                    if (showMembers) DrawMembers(left); else DrawManage(left);
                }
            }
            Ui.Slice("popup_header_title", Mathf.Min(0, left), StageUi.Height - 85, Mathf.Max(800, w));
            bool done = Ui.SliceButton("generic_green_button", left + 350, StageUi.Height - 68, 100, "Done", 18, 0xFFFFFF, Ui.Label1, false);
            GUI.color = old;
            if (done) Close();
        }

        /// <summary>GuildUtil.guildFameIcon(40): the bitmap is 40 large, the picture 16.</summary>
        private static void FameIcon(float x, float y) => Ui.Icon(Ui.Sheet("lofiObj3", 226), x, y, 40);

        private static bool Tab(float x, string title, bool selected)
        {
            if (Ui.Modern) return ModernTab(x, title, selected);
            var m = Ui.Metrics(title, 16, true); bool click = Ui.Click(new Rect(x + 2, 76, m.x, m.y), out bool over, out bool down); bool dim = selected || down && !over;
            Ui.Text(x + 2, 76, title, 16, over && !selected ? 0xFCCB19 : dim ? 0xB2B2B2 : 0xFFFFFFu, true, null, alpha: dim ? .2f : 1);
            if (click) Ui.ClickSound(); return click;
        }
        private static bool ModernTab(float x, string title, bool selected)
        {
            var m = Ui.Metrics(title, 17, true); var r = new Rect(x + 2, 72, m.x, m.y + 4); bool click = Ui.Click(r, out bool over, out _); float on = Ui.Ease(Ui.IdOf(r, 95), selected, 14); Ui.Text(r.x, r.y, title, 17, selected ? Ui.Ink : over ? 0xDDE4F0 : Ui.Faint, true, Ui.Soft);
            if (on > .01f) { var line = new Rect(r.x + 2 + m.x / 2 * (1 - on), 98.5f, (m.x - 4) * on, 2.5f); Ui.Glow(line, 1, 5, Ui.Accent, .6f * on); Ui.Panel(line, 1.2f, Ui.AccentLight, 1, Ui.Accent, 1); }
            if (click) Ui.ClickSound(); return click;
        }

        private void DrawMembers(float left)
        {
            float extra = StageUi.Extra, seen = 400 + extra; // a taller window shows more members
            var window = new Rect(left + 10, ListTop, ListWidth, ListHeight + extra); float total = members.Count * MemberHeight + 30, shift = 0;
            if (total > seen) shift = slider.Draw(left + 796 - 19, 104, seen, total, new Rect(left, 100, 800, 415 + extra));
            int myRank = Ctx.World.Player?.Int(StatType.GuildRank) ?? 0;
            using (Ui.Clip(window))
            {
                for (int i = 0; i < members.Count; i++)
                {
                    float y = ListTop + i * MemberHeight - shift; if (y > window.yMax || y < window.y - MemberHeight) continue;
                    Color old = GUI.color; GUI.color = old * new Color(1, 1, 1, Mathf.Clamp01((Ctx.Now - listAt) / (300f + (i + 1 < 8 ? 250f * (i + 1) : 0))));
                    DrawMember(members[i], i + 1, window.x, y, myRank); GUI.color = old;
                    if (hideList) return;
                }
                string slots = GuildRules.MaxMembers + boosts[2] - members.Count + " open slots"; float width = Ui.Measure(slots, 22).x + 4;
                Ui.Text(window.x + ListWidth / 2 - width / 2, ListTop + members.Count * MemberHeight - shift, slots, 22, Draw.Grey, false, Shadow8);
            }
        }

        private void DrawMember(Member m, int place, float x, float y, int myRank)
        {
            uint color = m.Name == Ctx.World.Player?.Name ? 0xBCBCBCu : Draw.Grey;
            if (Ui.Modern)
            {
                bool mine = m.Name == Ctx.World.Player?.Name; var r = new Rect(x + 2, y + 2, ListWidth - 6, MemberHeight - 5); if (Ui.Repaint) Ui.Tile(r, 8, Ui.Ease(Ui.IdOf(r, 96), Ui.Over(r)), mine ? Ui.AccentLight : Ui.Edge); float my = r.center.y; bool here = m.Seen == "Online";
                Ui.Text(x + 6, Ui.MiddleY(my, 16, true), place + ".", 16, Ui.Mute, true, Ui.Soft, Align.Right, 36); Ui.Text(x + 58, r.y + 3, m.Name, 18, mine ? Ui.AccentLight : Ui.Ink, true, Ui.Soft); Ui.Mark(5, x + 63, r.yMax - 10.5f, 2.6f, here ? Ui.Good : 0x566276); Ui.Text(x + 68, r.yMax - 19, m.Seen, 13, here ? Ui.Good : Ui.Mute, false, Ui.Soft);
                string own = m.Fame.ToString(); Ui.Text(x + 400, Ui.MiddleY(my, 18, true), own, 18, 0xFFD9A0, true, Ui.Soft, Align.Right, 104); FameIcon(x + 500, my - 20); int sign = GuildRules.RankIcon(m.Rank); if (sign >= 0) Ui.Icon(Ui.Sheet("lofiInterfaceBig", sign), x + 548, my - 20, 20); Ui.Text(x + 582, Ui.MiddleY(my, 17), GuildRules.RankName(m.Rank), 17, 0xD5DBE6, false, Ui.Soft);
            }
            else
            {
            void Line(string text, float at, float top, bool right = false) => Ui.Text(right ? at - Ui.Measure(text, 22).x - 4 : at, top, text, 22, color, false, Shadow8);
            Line(place + ".", x + 20, y + 16, true); Line(m.Name, x + 60, y + 4); Line(m.Seen, x + 60, y + 24); Line(m.Fame.ToString(), x + 508, y + 13, true);
            FameIcon(x + 500, y + 8); int icon = GuildRules.RankIcon(m.Rank); if (icon >= 0) Ui.Icon(Ui.Sheet("lofiInterfaceBig", icon), x + 548, y + 8, 20);
            Line(GuildRules.RankName(m.Rank), x + 580, y + 11);
            }
            if (GuildRules.CanPromote(myRank, m.Rank) && Arrow(x + 676, y + 28, true)) Change(m, GuildRules.Promoted(m.Rank), "promote", "Promote");
            if (GuildRules.CanDemote(myRank, m.Rank) && Arrow(x + 706, y + 28, false)) Change(m, GuildRules.Demoted(m.Rank), "demote", "Demote");
            if (GuildRules.CanRemove(myRank, m.Rank) && Ui.SliceButton("close_button", x + 727, y + 18, 0))
                Ask("Remove " + m.Name, "Are you sure you want to remove " + m.Name + " from the guild?", "Remove", new GuildRemove { Name = m.Name });
        }
        private static readonly float[] UpArrow = { 0, 12, 8, 0, 16, 12 }, DownArrow = { 0, 0, 16, 0, 8, 12 };
        private static bool Arrow(float x, float y, bool up)
        {
            bool click = Ui.Click(new Rect(x - 8, y - 6, 16, 12), out bool over, out _);
            Ui.Shape(up ? 0x50D1 : 0x50D2, x - 8, y - 6, 16, 12, up ? UpArrow : DownArrow, over ? Draw.Over : Draw.White); return click;
        }
        private void Change(Member m, int rank, string verb, string button) =>
            Ask(button + " " + m.Name, "Are you sure you want to " + verb + " " + m.Name + " to " + GuildRules.RankName(rank) + "?", button, new ChangeGuildRank { Name = m.Name, GuildRank = rank });

        /// <summary>Sends after a yes; the list is hidden until GuildResult, then read again.</summary>
        private void Ask(string title, string text, string yes, OutPacket send) => Ctx.Get<IDialogs>()?.Ask(title, text, yes, "Cancel", () =>
        {
            if (open != Window.Chronicle) return;
            hideList = true;
            onResult = r => { if (r.Success) LoadMembers(); else { var d = Ctx.Get<IDialogs>(); if (d != null) d.Message("Error", r.ErrorText, "Ok", LoadMembers); else LoadMembers(); } };
            Ctx.Send(send);
        });

        // ---- upgrades (GuildStatNode)
        private static readonly string[] BoostNames = { "Loot Boost", "Fame Boost", "Bonus Slots" };
        private static readonly (string sheet, int index)[] BoostIcons = { ("custom8x8", 29), ("lofiObj3", 224), ("customspecial8x8", 19) };
        private void DrawManage(float left)
        {
            const float icon = 84; // IconFactory at 200: 80 units and a line of 2 about them
            float x = left + 36, y = 100;
            if (Ui.Modern) x += 14; if (Ui.Modern) y += 14;
            for (int i = 0; i < 3; i++)
            {
                int level = boosts[i]; if (Ui.Modern && Ui.Repaint) { var card = new Rect(x - 30, y - 4, 164, 252); Ui.Card(card, 12); Ui.Glow(new Rect(x + 20, y + 62, 44, 34), 16, 30, 0xFFB56B, .28f, true); } string name = BoostNames[i], now = "Now: +" + level + (i < 2 ? "%" : ""), price = GuildRules.UpgradeCost(level).ToString();
                Ui.Icon(Ui.Sheet(BoostIcons[i].sheet, BoostIcons[i].index), x - 10, y + 35 - 10, 200);
                float nameX = x + icon / 2 - Ui.Metrics(name, 20, true).x / 2, nowHeight = Ui.Metrics(now, 20, true).y, fameY = y + 35 + icon + nowHeight - 10;
                Ui.Text(nameX, y + 6, name, 20, Draw.White, true, Shadow8); Ui.Text(x - 15, y + 35 + icon, now, 20, Draw.White, true, Shadow8);
                FameIcon(x - 24, fameY); Ui.Text(x - 24 + 30, fameY + 9, price, 16, Draw.White, true, Shadow8);
                // The node's own width and height: from its leftmost to its rightmost part, from the title to the fame icon's end.
                float width = Mathf.Max(x + icon, nameX + Ui.Metrics(name, 20, true).x) - (x - 24), height = fameY + 40 - (y + 6);
                if (Ui.SliceButton("generic_gray_button", x - 8, y + height, 120, "Upgrade", 18, 0xFFFFFF, Ui.Label1, false, GuildRules.CanUpgrade(guildFame, level)))
                {
                    Ctx.Send(new GuildUpgrade { UpgradeId = i }); guildFame -= GuildRules.UpgradeCost(level); boosts[i]++;
                }
                x += Ui.Modern ? 180 : width + 40;
            }
        }

        // ================ board
        private const float BoardSize = 400; private string board, boardNote; private bool editing; private readonly BoardEditor editor = new BoardEditor(); private readonly UiScrollbar bar = new UiScrollbar();
        private static bool CanEdit(GameContext c) => (c.World.Player?.Int(StatType.GuildRank) ?? 0) >= GuildRules.Officer;

        internal void OpenBoard()
        {
            if (Ctx.World.Player == null) return;
            Open(Window.Board); editing = false; BoardRequest("Loading...", "/guild/getBoard", new Dictionary<string, string>());
        }
        private void BoardRequest(string note, string path, Dictionary<string, string> form)
        {
            boardNote = note; board = null; bar.Pos = 0; int mine = visit;
            Ctx.Get<IAccount>()?.Request(path, form, (ok, body) =>
            {
                if (mine != visit || open != Window.Board) return;
                // The AIR client's error handlers are empty: its "Loading..." box would stay for good. Close and say why instead.
                if (ok) { board = body.Replace("\r\n", "\n").Replace('\r', '\n'); boardNote = null; } else { Close(); Ctx.Get<IChat>()?.Line("*Error*", body); }
            });
        }

        private void DrawBoard()
        {
            float w = StageUi.Width, mid = StageUi.Height / 2;
            if (boardNote != null) { Box(w / 2 - 150, mid - 20, 300, 34, 1); Ui.Text(w / 2 - 130, mid - 16, boardNote, 14, Draw.Grey, false, Fx6, Align.Center, 260); return; }
            Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0, .8f);
            string text = editing ? editor.Text : board; float content = Ui.Measure(text, 16, false, BoardSize).y + 4; bool scrolls = editing || content > BoardSize;
            float buttonHeight = Ui.TextButtonSize("Close", 14, 120).y, bw = BoardSize + (scrolls ? 26 : 0), bh = BoardSize + buttonHeight + 8, x = w / 2 - Mathf.Floor(bw / 2), y = mid - Mathf.Floor(bh / 2);
            Box(x - 6, y - 6, bw + 12, bh + 12, 2); var area = new Rect(x, y, BoardSize, BoardSize); if (Ui.Modern) Ui.Well(new Rect(x - 1, y - 1, BoardSize + 2, BoardSize + 2), 7, .6f); else Ui.Fill(area, 0);
            if (scrolls) bar.Draw(x + BoardSize + 6, y, 16, BoardSize - 4, BoardSize, content, area);
            if (editing) editor.Draw(area, bar, content, 16, Draw.Grey);
            else using (Ui.Clip(area)) DrawLinks(area, bar.Pos * Mathf.Max(0, content - BoardSize));
            float by = y + BoardSize + 4;
            if (editing)
            {
                if (Ui.TextButton(x + 4, by, 14, "Cancel", 120)) { editing = false; editor.Blur(); bar.Pos = 0; }
                if (Ui.TextButton(x + bw - 124, by, 14, "Save", 120)) Save();
                return;
            }
            if (CanEdit(Ctx) && Ui.TextButton(x + 4, by, 14, "Edit", 120)) { editing = true; bar.Pos = 0; editor.Start(board); }
            if (Ui.TextButton(x + bw - 124, by, 14, "Close", 120)) Close();
        }
        private void Save() { editing = false; editor.Blur(); BoardRequest("Saving...", "/guild/setBoard", new Dictionary<string, string> { ["board"] = editor.Text }); }
        private static readonly Fx Fx6 = Fx.Shadow(0, 0, 0, 1, 6);
        private static void Box(float x, float y, float w, float h, float line) { var r = new Rect(x, y, w, h); if (Ui.Modern) { Ui.Card(r, 10, true); return; } Ui.Cut(r, 4, 0x333333); Ui.CutFrame(r, 4, line, Draw.White); }

        /// <summary>ViewBoard: web links are blue and open in the browser.</summary>
        private void DrawLinks(Rect area, float shift)
        {
            string html = Links.Replace(board.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;"), "<font color=\"#7777EE\">$1</font>");
            Ui.Text(area.x, area.y - shift, html, 16, Draw.Grey, false, null, Align.Left, BoardSize, true, true);
            var e = Event.current; if (e.type != EventType.MouseDown || e.button != 0 || !area.Contains(e.mousePosition)) return;
            int at = BoardEditor.At(board, 16, new Vector2(e.mousePosition.x - area.x, e.mousePosition.y - area.y + shift), true);
            foreach (System.Text.RegularExpressions.Match m in Links.Matches(board)) if (at >= m.Index && at < m.Index + m.Length) { e.Use(); Application.OpenURL(m.Value); return; }
        }
        // the AIR client also makes ftp links; only web pages are opened here
        private static readonly System.Text.RegularExpressions.Regex Links = new System.Text.RegularExpressions.Regex(@"(https?://[\w:#@%/;$()~?+\-=\\.&]*)");

        // ================ create a guild
        private readonly UiInput guildName = new UiInput { MaxLength = 20, Allow = c => c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z' || c == ' ' }; private string nameError = "", typed = ""; private bool waiting;
        internal void OpenCreate() { Open(Window.Create); nameError = ""; waiting = false; guildName.Text = typed = ""; guildName.Focused = true; }

        /// <summary>Frame with one TextInputField and three lines of text: 288 wide, its corner at (-6,-6) from its place.</summary>
        private void DrawCreate()
        {
            const float w = 288, h = 100 + 88 + 3 * 20; float x = StageUi.Width / 2 - (w - 6) / 2, y = StageUi.Height / 2 - h / 2;
            Ui.Fill(new Rect(0, 0, StageUi.Width, StageUi.Height), 0, .8f);
            var r = new Rect(x - 6, y - 6, w, h); if (Ui.Modern) { Ui.Card(r, 10, true); Ui.Hair(r.x + 6, r.y + 31, w - 12); } else { Ui.Cut(r, 4, 0x363636); Ui.Cut(new Rect(r.x, r.y, w, 32), 4, 0x4D4D4D, 1, Corners.TL | Corners.TR); Ui.CutFrame(r, 4, 1, Draw.White); };
            Ui.Text(x + (Ui.Modern ? 9 : 5), y + (Ui.Modern ? 2 : 0), "Create a new Guild", Ui.Modern ? 14 : 12, Ui.Modern ? Draw.White : Draw.Grey, Ui.Modern, Ui.ShadowSoft);
            float fx = x + 17, fy = y + 40;
            Ui.Text(fx, fy, "Guild Name", 18, Draw.Grey, true, Ui.Shadow);
            var field = new Rect(fx, fy + 30, 238, 30); if (Ui.Modern) Ui.Well(field, 6, .6f, Ui.Edge, .3f); else { Ui.Fill(field, 0x363636); Ui.CutFrame(new Rect(field.x - 1, field.y - 1, field.width + 2, field.height + 2), 0, 2, 0x454545); }
            GUI.enabled = !waiting; bool enter = guildName.Draw(new Rect(fx + 6, fy + 30, 230, 30), 20, Draw.Grey); GUI.enabled = true;
            if (guildName.Text != typed) { typed = guildName.Text; nameError = ""; }
            Ui.Text(fx, fy + 62, nameError, 12, 0xFC8642, false, Ui.Shadow);
            string[] notes = { "Maximum 20 characters", "No numbers or punctuation", "Racism or profanity gets your guild banned" };
            for (int i = 0; i < notes.Length; i++) Ui.Text(fx, y + 188 - 66 + i * 20, notes[i], 12, Draw.White, false, Ui.Shadow);
            float by = y + h - 52;
            if (Ui.ClickText(x + 109, by, "Cancel", 18, true, 0xFFFFFF, Align.Left, !waiting)) { Close(); return; }
            if (!Ui.ClickText(x + w - Ui.Metrics("Create", 18, true).x - 26, by, "Create", 18, true, 0xFFFFFF, Align.Left, !waiting) && !(enter && !waiting)) return;
            waiting = true;
            onResult = p => { waiting = false; if (p.Success) Close(); else nameError = p.ErrorText; };
            Ctx.Send(new CreateGuild { Name = guildName.Text });
        }
    }

    /// <summary>EditBoard's text: several lines, wrapped, with a caret. Keys as in Flash's multiline input field.</summary>
    internal sealed class BoardEditor
    {
        public string Text { get; private set; } = ""; private int caret, anchor; private bool focused; private bool follow;

        public void Start(string text) { Text = text; caret = anchor = 0; Focus(true); }
        public void Blur() { if (focused) Focus(false); }
        private void Focus(bool on) { focused = on; var i = GameApp.Context.Get<IInput>(); if (i != null) i.Captured = on; }

        /// <summary>The letter under a point (from the text's corner); between letters the nearer gap unless exact.</summary>
        public static int At(string text, float size, Vector2 p, bool exact)
        {
            int start = 0; var layout = Ui.Layout(text, size, false, 396, false);
            foreach (var line in layout.Lines)
            {
                int n = line.Glyphs.Length;
                if (p.y - 2 < line.Y + line.Height || line == layout.Lines[layout.Lines.Count - 1])
                {
                    if (exact && (p.x - 2 > line.Width || p.y - 2 >= line.Y + line.Height)) return -1;
                    for (int i = 0; i < n; i++)
                    {
                        float next = i + 1 < n ? line.Glyphs[i + 1].X : line.Width;
                        if (p.x - 2 < (exact ? next : (line.Glyphs[i].X + next) / 2)) return start + i;
                    }
                    return start + n - (n > 0 && start + n < text.Length && text[start + n] != '\n' ? 1 : 0); // a wrapped line ends before its last space
                }
                start += n; if (start < text.Length && text[start] == '\n') start++;
            }
            return text.Length;
        }

        private static void Place(string text, float size, int index, out float x, out float y, out float height)
        {
            int start = 0; x = y = 0; height = 0; var lines = Ui.Layout(text, size, false, 396, false).Lines;
            for (int l = 0; l < lines.Count; l++)
            {
                var line = lines[l]; int n = line.Glyphs.Length; y = line.Y; height = line.Height; bool feed = start + n < text.Length && text[start + n] == '\n';
                if (index < start + n || index == start + n && (feed || l == lines.Count - 1)) { x = index - start < n ? line.Glyphs[index - start].X : n == 0 ? 0 : line.Width; return; }
                start += n + (feed ? 1 : 0);
            }
        }

        public void Draw(Rect area, UiScrollbar bar, float content, float size, uint color)
        {
            var e = Event.current; float shift = bar.Pos * Mathf.Max(0, content - area.height);
            if (e.type == EventType.MouseDown && e.button == 0) { if (area.Contains(e.mousePosition)) { Focus(true); Go(At(Text, size, e.mousePosition - area.position + new Vector2(0, shift), false), e.shift); e.Use(); } else Blur(); }
            else if (e.type == EventType.MouseDrag && focused && area.Contains(e.mousePosition)) { Go(At(Text, size, e.mousePosition - area.position + new Vector2(0, shift), false), true); e.Use(); }
            else if (focused && e.type == EventType.KeyDown) { Key(e, size); follow = true; }
            if (!Ui.Repaint) return;
            Place(Text, size, caret, out float cx, out float cy, out float ch);
            if (follow) // keep the caret in sight
            {
                follow = false; float room = content - area.height;
                if (room > 0) { if (cy < shift) shift = cy; else if (cy + ch + 4 > shift + area.height) shift = cy + ch + 4 - area.height; bar.Pos = shift / room; }
            }
            using (Ui.Clip(area))
            {
                float x = area.x, y = area.y - shift;
                if (caret != anchor) Selection(x, y, size);
                Ui.Text(x, y, Text, size, color, false, null, Align.Left, area.width, true);
                if (focused && Time.unscaledTime % 1 < .5f) Ui.Fill(new Rect(x + 2 + cx, y + 2 + cy, 1, ch), color);
            }
        }

        private void Selection(float x, float y, float size)
        {
            int lo = Math.Min(caret, anchor), hi = Math.Max(caret, anchor), start = 0;
            foreach (var line in Ui.Layout(Text, size, false, 396, false).Lines)
            {
                int n = line.Glyphs.Length, a = Math.Max(lo, start) - start, b = Math.Min(hi, start + n) - start;
                if (a < b) { float x0 = line.Glyphs[a].X, x1 = b < n ? line.Glyphs[b].X : line.Width; Ui.Fill(new Rect(x + 2 + x0, y + 2 + line.Y, x1 - x0, line.Height), 0x3A6EA5); }
                start += n; if (start < Text.Length && Text[start] == '\n') start++;
            }
        }

        private void Go(int to, bool select) { caret = Mathf.Clamp(to, 0, Text.Length); if (!select) anchor = caret; }
        private void Put(string s)
        {
            int lo = Math.Min(caret, anchor), hi = Math.Max(caret, anchor); var ok = new System.Text.StringBuilder();
            foreach (char c in s.Replace("\r\n", "\n").Replace('\r', '\n')) if (c == '\n' || c >= ' ' && c != 127) ok.Append(c);
            Text = Text.Remove(lo, hi - lo).Insert(lo, ok.ToString()); caret = anchor = lo + ok.Length;
        }
        private void Key(Event e, float size)
        {
            bool ctrl = (e.control || e.command) && !e.alt;
            void Line(float step) { Place(Text, size, caret, out float x, out float y, out float h); float to = y + h / 2 + step * h; Go(to < 0 ? 0 : At(Text, size, new Vector2(x + 2, to + 2), false), e.shift); }
            switch (e.keyCode)
            {
                case KeyCode.Escape: case KeyCode.Tab: return;
                case KeyCode.LeftArrow: Go(caret - 1, e.shift); break;
                case KeyCode.RightArrow: Go(caret + 1, e.shift); break;
                case KeyCode.UpArrow: Line(-1); break;
                case KeyCode.DownArrow: Line(1); break;
                case KeyCode.Home: Go(caret == 0 ? 0 : Text.LastIndexOf('\n', caret - 1) + 1, e.shift); break;
                case KeyCode.End: { int end = Text.IndexOf('\n', caret); Go(end < 0 ? Text.Length : end, e.shift); break; }
                case KeyCode.Return: case KeyCode.KeypadEnter: Put("\n"); break;
                case KeyCode.Backspace: if (caret == anchor) anchor = Math.Max(0, caret - 1); Put(""); break;
                case KeyCode.Delete: if (caret == anchor) anchor = Math.Min(Text.Length, caret + 1); Put(""); break;
                case KeyCode.A when ctrl: anchor = 0; caret = Text.Length; break;
                case KeyCode.C when ctrl: case KeyCode.X when ctrl:
                    if (caret != anchor) { GUIUtility.systemCopyBuffer = Text.Substring(Math.Min(caret, anchor), Math.Abs(caret - anchor)); if (e.keyCode == KeyCode.X) Put(""); }
                    break;
                case KeyCode.V when ctrl: Put(GUIUtility.systemCopyBuffer ?? ""); break;
                default: if (!ctrl && e.character != 0 && e.character != '\n' && e.character != '\t') Put(e.character.ToString()); break;
            }
            e.Use();
        }
    }
}
