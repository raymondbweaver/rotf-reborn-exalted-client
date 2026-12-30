using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>FameView with its mediator: after a death the world fades into it and the lines count up; from the legends or the graveyard all is there at once.</summary>
    internal sealed class FameScreen : MenuScreen
    {
        private const int FadeMs = 2000;
        private FameReply reply; private bool fresh, scoring; private int fadeStart, scoreStart, finalStart, asked; private int[] lineStart; private readonly UiScrollbar bar = new UiScrollbar();

        public override void Entered()
        {
            reply = null; scoring = false; fresh = Flow.FreshDeath; fadeStart = -1; int run = ++asked, character = Flow.FameChar;
            if (Account == null) return;
            var form = new Dictionary<string, string> { ["accountId"] = Flow.FameAccount.ToString(), ["charId"] = (Flow.FameAccount == -1 ? -1 : character).ToString(), ["fakeDeath"] = Flow.FakeDeath ? "true" : "false" };
            Account.Request("/char/fame", form, 3, false, (ok, body) =>
            {
                if (run != asked || Ctx.Screen != Screen.Death) return;
                var r = ok ? FameReply.Parse(ScreensSystem.Parse(body), character) : null;
                if (r == null) { Dialogs?.Error(ok ? "Unable to load character fame data." : AccountRules.ErrorText(body)); Flow.FameClosed(); return; }
                reply = r; finalStart = Ctx.Now;
            });
        }
        public override void Left() { asked++; if (System.LastMoment != null) Object.Destroy(System.LastMoment); System.LastMoment = null; }

        private bool Faded => !fresh || fadeStart >= 0 && Ctx.Now - fadeStart >= FadeMs;

        public override void Tick(int now)
        {
            if (fresh && fadeStart < 0 && System.LastMoment != null) { fadeStart = now; Ctx.Get<IAudio>()?.Sfx("death_screen"); }
            if (scoring || reply == null || !Faded) return;
            scoring = true; scoreStart = fresh ? now : now - 1000000; lineStart = Enumerable.Repeat(fresh ? -1 : now - 1000000, reply.Lines.Count).ToArray(); bar.Pos = 1; // makeContinueButton: animateScore or showScore
        }

        public override void Draw(int age)
        {
            Menu.Base(); System.SoundIcon();
            if (reply != null) Info(Mathf.Round(Menu.Mid - 392 - 5) - 8, Mathf.Round(StageUi.Extra / 2));
            if (scoring) { Menu.BottomBar(); if (Menu.GreenButton(Menu.Mid - 52, Menu.H - 83, "Continue")) Flow.FameClosed(); }
            if (fresh && !Faded && System.LastMoment != null && Ui.Repaint)
            {
                var old = GUI.color; GUI.color = new Color(1, 1, 1, fadeStart < 0 ? 1 : 1 - (Ctx.Now - fadeStart) / (float)FadeMs); Ui.Tex(new Rect(0, 0, Menu.W, Menu.H), System.LastMoment); GUI.color = old;
            }
        }

        /// <summary>infoContainer; x, top is where its 0, 0 is: in the middle of what a tall window has to spare.</summary>
        private void Info(float x, float top)
        {
            var info = Classes.Class(reply.Type); var skin = Classes.SkinOf(reply.Type, reply.Skin); int size = skin != null && skin.Is16 ? 140 : 250; var z = Menu.CharacterSize(skin, size);
            if (Ui.Modern) { var ring = new Rect(x + 400 - 88, top + 29, 176, 176); Ui.Glow(ring, 88, 34, Ui.Accent, .35f); Ui.Panel(ring, 88, 0x2A3240, .75f, 0x0B0E14, .9f, Ui.AccentLight, .75f, 2); Ui.Glow(new Rect(x + 400 - 40, top + 84, 80, 60), 30, 44, 0xFFB56B, .30f, true); Ui.Card(new Rect(x + 4, top + 308, 792, 198), 13); }
            else Menu.Symbol("FameIconBackgroundDesign", new Rect(x + 400 - 97, top + 20, 194, 194)); Menu.Character(skin, x + 400 - z.x / 2, top + 20 + 97 - z.y / 2, size, reply.Tex1, reply.Tex2);
            Menu.Text(x + 400, top + 225, reply.Title(info?.Id ?? "?"), 38, 0xCCCCCC, true, Ui.ShadowSoft); Menu.Text(x + 400, top + 272, reply.DeathLine, 24, 0xCCCCCC, true, Ui.ShadowSoft);

            // ScoringBox: the lines come one a second and push the ones before up
            var box = new Rect(x + 8, top + 316, 784, 150); int ms = Ctx.Now - scoreStart; bool done = scoring && reply.DoneAt(ms); int shown = scoring ? reply.LinesAt(ms) : 0;
            float content = shown * 28; var frame = new Rect(box.x + 1, box.y + 1, box.width - (done ? 26 : 2), box.height - 2);
            if (Ui.Modern) Ui.Hair(x + 40, top + 468, 720); else {
            Ui.Fill(new Rect(frame.x, frame.y, frame.width, 1), 0x494949); Ui.Fill(new Rect(frame.x, frame.yMax, frame.width, 1), 0x494949); Ui.Fill(new Rect(frame.x, frame.y, 1, frame.height), 0x494949); Ui.Fill(new Rect(frame.xMax, frame.y, 1, frame.height), 0x494949); }
            if (done) bar.Draw(box.xMax - 16, box.y, 16, box.height, box.height, content, box);
            using (Ui.Clip(box))
            {
                float y = box.y + (done ? bar.Pos * (box.height - content - 15) + 5 : box.height - content - 10);
                for (int i = 0; i < shown; i++) { if (lineStart[i] < 0) lineStart[i] = Ctx.Now; Score(reply.Lines[i], 20, Menu.Grey, box.x, y + i * 28, Ctx.Now - lineStart[i], box); }
            }
            Score(new ScoreLine { Name = "Total Fame Earned", Value = reply.Total, Prefix = "", Unit = "", Fame = true }, 24, 0xCCCCCC, x + 10, top + 470, Ctx.Now - finalStart, default);
        }

        /// <summary>ScoreTextLine.</summary>
        private static void Score(ScoreLine l, float size, uint color, float x, float y, int ms, Rect window)
        {
            var m = Ui.Metrics(l.Name, size, true); Ui.Text(x + 410 - Ui.Measure(l.Name, size, true).x, y, l.Name, size, color, true, Ui.ShadowStrong);
            string n = l.Prefix + FameReply.Counted(l.Value, ms) + " " + l.Unit; Ui.Text(x + 450, y, n, size, l.Fame ? 0xFFC800u : 0x57AD62u, true, Ui.ShadowStrong);
            // the fame icon, cropped by 6 on each side
            if (l.Fame) Menu.FameIcon(x + 450 + Ui.Metrics(n, size, true).x - 4 - 6, y + (int)(m.y / 2 - 14) + 2 - 6);
            if (l.Tip != null && window.width > 0 && Ui.Over(window) && Ui.Over(new Rect(x + 200, y, 400, 28))) Menu.Tip(null, l.Tip, 150);
        }
    }

    /// <summary>LegendsView: the best of the week, the month and all time.</summary>
    internal sealed class LegendsScreen : MenuScreen
    {
        private const float RowH = 56, Pitch = 61; private static readonly (string name, string id)[] spans = { ("Week", "week"), ("Month", "month"), ("All Time", "all") };
        private readonly Dictionary<string, List<Legend>> lists = new Dictionary<string, List<Legend>>(); private int span; private readonly UiScrollbar bar = new UiScrollbar(); private int asked;

        public override void Entered() => Choose(span);
        /// <summary>LegendsMediator.destroy clears what it had.</summary>
        public override void Left() { lists.Clear(); asked++; }

        private void Choose(int i)
        {
            span = i; string id = spans[i].id; if (lists.TryGetValue(id, out var have)) { Focus(have); return; }
            if (Account == null) return;
            int run = asked; var form = new Dictionary<string, string> { ["timespan"] = id, ["accountId"] = Model.AccountId.ToString(), ["charId"] = (Flow.DeathPending && Model.AccountId != -1 ? Flow.FameChar : -1).ToString() };
            Account.Request("/fame/list", form, 0, false, (ok, body) =>
            {
                if (run != asked) return;
                var x = ok ? ScreensSystem.Parse(body) : null; if (x == null) { Debug.LogWarning("/fame/list failed"); lists[id] = new List<Legend>(); return; }
                lists[id] = Legend.ParseAll(x, Model.AccountId); if (spans[span].id == id) Focus(lists[id]);
            });
        }
        /// <summary>positionScrollbarToDisplayFocussedLegend: the character that just died in the middle.</summary>
        private void Focus(List<Legend> l) { int i = l.FindIndex(e => e.Focus); float window = Menu.H - 210, content = l.Count * Pitch - 5; bar.Pos = i < 0 || content <= window ? 0 : ((i + .5f) * RowH - window / 2) / (content - window); }

        public override void Draw(int age)
        {
            Menu.Base(); Menu.Frame("Legends"); System.SoundIcon(); Menu.Rule();
            for (int i = 0; i < spans.Length; i++) if (Menu.Tab(20 + i * 90, 70, spans[i].name, 20, span == i, 0xB2B2B2, Menu.White) && span != i) Choose(i);
            if (!lists.TryGetValue(spans[span].id, out var list)) Menu.Text(Menu.Mid, Menu.H / 2 - 13, "Loading...", 22, Menu.Grey, true, Menu.Shadow8);
            else
            {
                float window = Menu.H - 210, content = list.Count * Pitch - 5, x = Mathf.Round(Menu.Mid - 378); if (content > window) bar.Draw(x + 758, 104, 16, window, window, content, new Rect(0, 100, Menu.W, window + 10));
                using (Ui.Clip(new Rect(x, 110, 756, window)))
                    for (int i = 0; i < list.Count; i++) { float y = 110 + i * Pitch - bar.Offset(window, content); if (y > 110 - RowH && y < 110 + window) Row(list[i], x, y, new Rect(x, 110, 756, window)); }
            }
            if (Menu.GreenButton(Menu.Mid - 52, Menu.H - 83, "Done")) Flow.LegendsClosed();
        }

        /// <summary>LegendListItem.</summary>
        private void Row(Legend l, float x, float y, Rect window)
        {
            var r = new Rect(x, y, 756, RowH); bool click = Ui.Click(r, out bool over, out _);
            if (Ui.Modern) { if (Ui.Repaint) { float lit = Ui.Ease(Ui.IdOf(r, 54), over); Ui.Tile(r, 9, lit, l.Place <= 3 || l.Own ? Ui.AccentLight : Ui.Edge); if (l.Place <= 3) Ui.Panel(new Rect(x, y, 200, RowH), 9, Ui.Accent, .22f - .05f * l.Place, Ui.Accent, .10f - .02f * l.Place, corners: Corners.TL | Corners.BL); } }
            else if (over) Ui.Fill(r, 0, .4f);
            uint color = l.Own || l.Place == 1 ? Menu.White : 0xBCBCBC; var fx = Menu.Shadow8; var info = Classes.Class(l.Type); var skin = Classes.SkinOf(l.Type, l.Skin); int size = skin != null && skin.Is16 ? 50 : 100;
            Ui.Text(x + 10, y + 15, l.Place + ".", 22, color, true, fx); Menu.Character(skin, x + 47, y + 28 - Menu.CharacterSize(skin, size).y / 2 - 2, size, l.Tex1, l.Tex2); Ui.Text(x + 105, y + 15, l.Name, 22, color, true, fx);
            int slot = Menu.Worn(x + 303, y + 8, l.Equipment, info?.SlotTypes); if (slot >= 0 && slot < l.Equipment.Length && l.Equipment[slot] > 0) Ctx.Get<ITooltips>()?.Item(l.Equipment[slot], slot < l.ItemData.Length ? l.ItemData[slot] : null);
            Menu.TextTo(x + 660, y + 15, l.Fame.ToString(), 22, color, true, fx); Menu.FameIcon(x + 650, y + 10);
            if (click) Flow.ShowFame(l.AccountId, l.CharId);
        }
    }

    /// <summary>
    /// io.decagames.rotmg.fame.FameContentPopup: what a living character has done and what its death would earn. From a character's card, or in the
    /// world (the fame button beside the credits) for our own character.
    /// </summary>
    internal sealed class FameOverview : Modal
    {
        private const float Width = 362, Height = 527; private readonly ScreensSystem system; private readonly SavedChar c; private readonly bool inWorld;
        private readonly TotalFame fame; private readonly List<(TotalFame.Bonus bonus, bool locked)> bonuses; private readonly List<(string label, string value, string tip)> stats; private readonly List<(string name, string portal, int id)> dungeons;
        private readonly UiSlider slider = new UiSlider(); private bool showDungeons; private readonly int level, type, baseFame;
        public override bool OfWorld => inWorld;

        public FameOverview(ScreensSystem system, SavedChar c, Entity player = null)
        {
            this.system = system; this.c = c; inWorld = player != null; var m = system.Model;
            level = player?.Int(StatTypeOf.Level, c.Level) ?? c.Level; type = player?.Type ?? c.Type; baseFame = player?.Int(StatTypeOf.Fame, c.Fame) ?? c.Fame;
            int worn = 0; for (int i = 0; i < 4; i++) worn += X.Int(Menu.Def(player != null ? player.Item(i) : i < c.Equipment.Length ? c.Equipment[i] : -1)?.Xml, "FameBonus");
            fame = new TotalFame(baseFame, level, c.Metrics, worn, m.TotalFame, m.BestCharFame, m.GuildFameBoost); bonuses = fame.List(); stats = c.Metrics.StatLines().ToList(); dungeons = Metrics.DungeonList.OrderBy(d => d.name, global::System.StringComparer.Ordinal).ToList();
        }

        public override void Draw()
        {
            float x = Mathf.Round(StageUi.Width / 2 - Width / 2), y = Mathf.Round(17 + StageUi.Extra / 2), cx = x + 11; var info = system.Classes.Class(type);
            // ModalPopup: the background starts at the middle of the header, the content 15 below that
            const float head = 22; if (Ui.Modern) { Ui.Card(new Rect(x - 4, y - 3, Width + 8, Height + head + 18), 13, true); Ui.Hair(x + 14, y + 42, Width - 28); } else Ui.Slice("popup_background_simple", x, y + head, Width, Height + 15);
            Ui.Slice("modal_header_title", x + 9, y, Width - 18);
            var tm = Ui.Measure("Fame Overview", 14, true); if (Ui.Modern) Ui.Caps(x, y + 9, "Fame Overview", 16, Ui.Ink, Align.Center, Width, .14f); else Ui.Text(x + 9 + (Width - 18 - tm.x - 4) / 2, y + (47 - tm.y - 4) / 2, "Fame Overview", 14, 0xEAEAEA, true, Ui.Label1);
            bool help = Ui.Over(new Rect(x + 12, y + 5, 38, 35)); Ui.Slice("info_button", x + 12, y + 5, 0, 0, help ? Look.Hover : Look.Normal);
            if (Ui.SliceButton("close_button", x + 9 + Width - 18 - 38 - 3, y + 5, 0)) { Close(); return; }

            float top = y + 11 + head + 15; Ui.Slice("popup_content_decoration", cx, top + 5, 69, 80); var skin = system.Classes.SkinOf(type, c.Skin); int size = skin != null && skin.Is16 ? 50 : 100; var z = Menu.CharacterSize(skin, size);
            Menu.Character(skin, Mathf.Round(cx + (68 - z.x) / 2), Mathf.Round(top + 5 + (80 - z.y) / 2), size, c.Tex1, c.Tex2);
            Ui.Text(cx + 75, top + 8, system.Model.Name, 18, Menu.White, true, Ui.Label1); Ui.Text(cx + 75, top + 30, $"Level {level}, {info?.Id}", 12, 0x8C8C8C, true, Ui.Label1); Ui.Text(cx + 75, top + 42, "Created on " + c.CreationDate, 12, 0x8C8C8C, true, Ui.Label1);
            string now = fame.Base.ToString(); Ui.Text(cx + 75, top + 60, now, 22, 0xFFBE44, true); Icon(cx + 75 + Ui.Measure(now, 22, true).x + 7, top + 61);

            Ui.Slice("tab_inset_content_background", cx, top + 90, 340, 45); Ui.Slice("popup_content_inset", cx, top + 125, 340, 353);
            if (TabButton("Statistics", cx + 3, top + 91, !showDungeons) && showDungeons) { showDungeons = false; slider.Reset(); } if (TabButton("Dungeons", cx + 172, top + 91, showDungeons) && !showDungeons) { showDungeons = true; slider.Reset(); }
            var window = new Rect(cx, top + 127, 340, 342); float total = showDungeons ? (dungeons.Count + 1) * 27 : (stats.Count + bonuses.Count + 2) * 22, shift = slider.Draw(cx + 315, top + 132, 338, total, window);
            using (Ui.Clip(window)) { if (showDungeons) Dungeons(cx + 6, window.y - shift, window); else Statistics(cx + 6, window.y - shift, window); }

            string death = fame.OnDeath.ToString(); var dm = Ui.Measure(death, 18, true); Ui.Text(cx, top + 485, "Fame on Death:", 18, 0xEAEAEA, true); float dx = cx + 330 - dm.x - 4 - 20; Ui.Text(dx, top + 485, death, 18, 0xFFC800, true); Icon(dx + dm.x + 7, top + 485);
            if (help) Menu.Tip("Fame calculation", "Refreshes when returning to the Nexus or main menu.", 230);
            Menu.DrawTip();
        }
        private static void Icon(float x, float y) => Menu.FameIcon(x - 10, y - 10); // IconFactory.makeFame: cropped by 10

        private static bool TabButton(string label, float x, float y, bool on)
        {
            const float w = 165; bool click = Ui.Click(new Rect(x, y, w, 36)); if (on) Ui.Slice("tab_button_borderless", x, y, w); var m = Ui.Measure(label, 14, true); float dy = on ? 0 : 3;
            Ui.Text(x + (w - m.x - 4) / 2, y + dy + ((on ? 36 : 33) - m.y) / 2 - 2, label, 14, on ? 0xEAEAEAu : 0x616161u, true, on ? Ui.Label2 : null); if (click) Ui.ClickSound(); return click;
        }

        private void Statistics(float x, float y, Rect window)
        {
            int n = 0; Row(x, y, n++, 22, 20, "Statistics", "", true);
            foreach (var s in stats) { var r = Row(x, y, n++, 22, 20, s.label, s.value); if (s.tip != "" && Ui.Over(r)) Menu.Tip(null, s.tip, 200); }
            Row(x, y, n++, 22, 20, "Bonuses", "", true);
            foreach (var (b, locked) in bonuses)
            {
                var r = Row(x, y, n++, 22, 20, b.Name, locked ? null : "+" + b.Fame, false, b.Fame == 0 ? 0x8A8A8Au : 0xFFC800u); if (Ui.Over(r)) Menu.Tip(null, b.Text + "\nRequires level " + b.Level, 200);
                if (locked) Ui.Icon(Ui.Sheet("lofiInterface2", 5), x + 306 - 36 + 5, r.y - 8, 36, 0, Look.Normal, new Color(.6f, .153f, .133f), false);
            }
        }

        private void Dungeons(float x, float y, Rect window)
        {
            Row(x, y, 0, 27, 20, "Dungeons", "", true); y -= 5; // addDungeonLine moves all but the title up by 5
            for (int i = 0; i < dungeons.Count; i++)
            {
                var d = dungeons[i]; string v = c.Metrics[d.id].ToString(); var r = Row(x, y, i + 1, 27, 25, d.name, v, false, v == "0" ? 0x8A8A8Au : 0x549A2Eu, 24, 4); if (!Ui.Repaint || r.yMax < window.y || r.y > window.yMax) continue;
                var portal = d.name == "Scorched Plains" ? Menu.Def(22399) : Ctx.Get<IGameData>()?.DungeonPortal(d.portal ?? d.name); var s = Ui.Of(portal); if (s.Valid) Ui.IconAt(s, r.x + 13, r.y + 12, s.Height >= 16 ? 20 : 40);
            }
        }

        /// <summary>StatsLine.</summary>
        private static Rect Row(float x, float y, int index, float pitch, float height, string label, string value, bool title = false, uint color = 0, float labelX = 2, float labelY = 2)
        {
            var r = new Rect(x, y + index * pitch, 306, height); if (index % 2 == 1) { if (Ui.Modern) Ui.Panel(r, 5, 0x4A566A, .16f, 0x4A566A, .16f); else Ui.Cut(r, 5, 0x1E1E1E); } if (color == 0) color = value == "0" || value == "0.00%" ? 0x8A8A8Au : 0x549A2Eu;
            Ui.Text(r.x + labelX, r.y + labelY, label, title ? 15 : 13, title ? Menu.White : 0x8A8A8A, true); if (!string.IsNullOrEmpty(value)) Ui.Text(r.xMax - 4 - Ui.Measure(value, 13, true).x - 4, r.y + labelY, value, 13, color, true); return r;
        }
    }

    /// <summary>The two stats the overview reads in the world.</summary>
    internal static class StatTypeOf { public const byte Level = Protocol.StatType.Level, Fame = Protocol.StatType.CurrFame; }
}
