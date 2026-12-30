using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>What GameSprite puts around the panel: fame and credits, rank, guild, FPS and ping, the boss's damage share, the dungeon keys.</summary>
    [GameSystem(310)]
    public sealed class OverlaySystem : GameSystem
    {
        private int frames, second, memorySecond; private string fps = "FPS: 999", ping = "PING: 999", memory = "MEM: 999.9"; private string statText = "", statFrom, statPing, statMemory; private bool keys; private readonly bool[] key = new bool[4];
        private int fame = -1, credits = -1, stars = -1; private string fameText, creditsText, starsText;

        protected override void Init() => Ctx.Packets.On<GlobalNotification>(p =>
        {
            switch (p.Text)
            {
                case "purple": key[0] = true; break; case "green": key[1] = true; break; case "red": key[2] = true; break; case "yellow": key[3] = true; break;
                case "showKeyUI": keys = true; break;
            }
        });
        public override void EnterWorld() { keys = false; for (int i = 0; i < 4; i++) key[i] = false; }

        public override void Tick(int now, int dt)
        {
            if (now - 1000 > second) { second = now; fps = "FPS: " + frames; ping = "PING: " + (Ctx.Get<ISession>()?.PingMs ?? 0); frames = 0; }
            if (now - 5000 > memorySecond) { memorySecond = now; memory = "MEM: " + (UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() * 9.54e-7).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture); }
            frames++; if (statFrom != fps || statPing != ping || statMemory != memory) { statFrom = fps; statPing = ping; statMemory = memory; statText = fps.Substring(5) + " FPS   " + ping.Substring(6) + " ms   " + memory.Substring(5) + " MB"; }
        }

        public override void DrawUi()
        {
            var me = Ctx.World.Player; if (Ctx.Screen != Screen.Game || me == null) return;
            float s = Ui.ElementScale;
            if (HudSystem.Shown > .01f && (HudSystem.Ready || Ui.Repaint)) using (HudSystem.Fading()) using (Ui.At(Ui.PanelX - 6 * s, 0, s)) Credits(me);
            if (Ctx.World.Info.ShowDisplays && HudSystem.Shown > .01f) using (HudSystem.Fading())
            {
                using (Ui.At(8 * s, 2 * s + 4, s)) Rank(me);
                using (Ui.At(64 * s, 7 * s, s)) Guild(me.Text(StatType.GuildName), me.Int(StatType.GuildRank), 0, 0);
            }
            if (!Ui.Repaint) return;
            if (Ctx.Get<IOptions>()?.Get("showStatistics", false) ?? false) using (Ui.At(Ui.PanelX, 0, s)) Statistics();
            if (keys) using (Ui.At(4 * s, 4 * s, s)) Keys();
            float n = Ui.Native / StageUi.Scale; using (Ui.At(10, 10, n)) Boss(StageUi.Width / n);
        }

        // CreditDisplay, everything left of 0. In the Nexus with its two buttons
        private void Credits(Entity me)
        {
            int f = me.Int(StatType.Fame), c = me.Int(StatType.Credits); if (f != fame) fameText = (fame = f).ToString(); if (c != credits) creditsText = (credits = c).ToString();
            bool buttons = Ctx.World.Info.Name == "Nexus"; float extra = buttons ? 12 : 0, cw = Ui.Metrics(creditsText, 18, true).x, fw = Ui.Metrics(fameText, 18, true).x, coin = -40, icon = -40 - 40 - cw - 2 - extra;
            if (Ui.Modern)
            {
                // two pills from the right: gold, then fame; in the Nexus the fame overview's button before them
                float gw = Ui.Measure(creditsText, 17, true).x, hw = Ui.Measure(fameText, 17, true).x; var gold = new Rect(-gw - 40, 6, gw + 34, 26); var glory = new Rect(gold.x - hw - 40, 6, hw + 34, 26);
                Pill(gold, 1, creditsText); Pill(glory, 2, fameText);
                if (!buttons) return;
                if (Ui.RoundButton("info", glory.x - 16, 19, 11, out bool about)) (Ctx.Get<IInventory>() as HudSystem)?.ClickFame(); if (about) Ctx.Get<ITooltips>()?.Text("Fame", "Click to get an Overview!", 160); return;
            }
            Ui.Icon(Ui.Sheet("lofiObj3", 225), coin, 0, 40); Ui.Text(coin - cw + 8, 20 - Ui.Metrics(creditsText, 18, true).y / 2, creditsText, 18, 0xFFFFFF, true, Ui.ShadowStrong);
            Ui.Icon(Ui.Sheet("lofiObj3", 224), icon, 0, 40); Ui.Text(icon - fw + 8, 8, fameText, 18, 0xFFFFFF, true, Ui.ShadowStrong);
            if (!buttons) return;
            var a = Ui.SliceSize("tab_info_button"); float ax = icon - fw - 17, ay = a.y / 2 - 3;
            if (Ui.SliceButton("tab_info_button", ax, ay, 0)) (Ctx.Get<IInventory>() as HudSystem)?.ClickFame();
            if (Ui.Over(new Rect(ax, ay, a.x, a.y))) Ctx.Get<ITooltips>()?.Text("Fame", "Click to get an Overview!", 160);
            var b = Ui.SliceSize("resourcesAddButton"); Ui.SliceButton("resourcesAddButton", coin - cw - 17, b.y / 2 - 3, 0);
        }

        private static void Pill(Rect r, int art, string text) { Ui.Card(r, 13); Ui.Art(art, r.x + 14, r.y + 13, 20); Ui.Text(r.x + 24, Ui.MiddleY(r.y + 13, 17, true), text, 17, Ui.Ink, true, Ui.Soft); }

        private void Rank(Entity me)
        {
            int n = me.Int(StatType.NumStars); if (n != stars) starsText = (stars = n).ToString();
            RankText(0, 0, starsText, n, true, true);
        }

        /// <summary>RankText: the number and the star of its colour; large: 18 px bold and the star 1.4 times as large; back: on a dark box.</summary>
        public static float RankText(float x, float y, string text, int stars, bool large, bool back)
        {
            var m = Ui.Metrics(text, large ? 18 : 16, large); float k = large ? 1.4f : 1, star = 12 * k, sy = (int)(m.y / 2 - star / 2) + 1, sx = m.x + 2;
            if (back && Ui.Modern) Ui.Card(new Rect(x - 6, y + sy - 5, (int)(sx + star) + 14, star + 10), (star + 10) / 2); else if (back) Ui.Round(new Rect(x - 2, y + sy - 3, (int)(sx + star) + 6, star + 8), 12, 0, .4f);
            Ui.Text(x, y + 1, text, large ? 18 : 16, 0xB3B3B3, large, Ui.ShadowStrong); Ui.Star(x + sx, y + sy, Ui.StarColor(stars), k, large ? Ui.ShadowStrong : null);
            return sx + star;
        }

        /// <summary>GuildText: the rank's picture and the name.</summary>
        public static void Guild(string name, int rank, float x, float y)
        {
            if (string.IsNullOrEmpty(name)) return;
            int icon = rank == 10 ? 19 : rank == 20 ? 18 : rank == 30 ? 17 : rank == 40 ? 16 : 20;
            Ui.Icon(Ui.Sheet("lofiInterfaceBig", icon), x - 8, y - 8, 20); Ui.Text(x + 24, y + 1, name, 16, 0xFFFFFF, false, Ui.Shadow);
        }

        // GameStatistics: right aligned fields; its container is the widest text + 20 wide and ends 100 px right of its corner
        private void Statistics()
        {
            if (Ui.Modern) { string all = statText; float w = Ui.Measure(all, 12.5f, true).x + 18; var r = new Rect(-w - 6, 38, w, 21); Ui.Card(r, 10); Ui.Text(r.x + 7, Ui.MiddleY(r.center.y, 12.5f, true), all, 12.5f, Ui.Mute, true, Ui.Soft); return; }
            float right = 80 - Ui.Measure("MEM: 999.9", 17, true).x - 4, h = Ui.Measure(fps, 17, true).y + 4, y = 35 + 8;
            Ui.Text(right - 200, y, fps, 17, 0xFFFFFF, true, Ui.Outline, Align.Right, 200);
            Ui.Text(right - 200, y + h - 2, ping, 17, 0xFFFFFF, true, Ui.Outline, Align.Right, 200);
            Ui.Text(right - 200, y + 2 * (h - 2), memory, 17, 0xFFFFFF, true, Ui.Outline, Align.Right, 200);
        }

        private static readonly string[] keyArt = { "KeysView_purpleKeyPng", "KeysView_greenKeyPng", "KeysView_redKeyPng", "KeysView_yellowKeyPng" };
        private void Keys()
        {
            var art = Ctx.Get<ISprites>(); if (art == null) return;
            void Put(Texture2D t, float x, float y) { if (t != null) Ui.Tex(new Rect(x, y, t.width, t.height), t); }
            Put(art.Picture("KeysView_keyBackgroundPng"), 0, 0);
            for (int i = 0; i < 4; i++) if (key[i]) Put(art.Picture(keyArt[i]), 12 + 40 * i, 12);
        }

        // BossHealthBar: name and our share of the damage of the enemy combat last called the boss, left of the middle, in the screen's own pixels
        private static readonly Fx glow = Fx.Glow(0, 1, 3, 2); private Entity boss; private int bossDealt; private string bossText;
        public override void Start() { var o = Ctx.Get<IOptions>(); if (o != null && !o.Get("statsOffOnce", false)) { o.Set("statsOffOnce", true); o.Set("showStatistics", false); } /* settings taken over from the plain client had the readout on */ var c = Ctx.Get<ICombat>(); if (c != null) c.BossHit += e => { boss = e; bossDealt = -1; }; }
        public override void LeaveWorld() => boss = null;
        private void Boss(float width)
        {
            var e = boss; if (e == null || Ctx.World.Info.Name == "Arena" || !Ctx.World.Entities.ContainsKey(e.Id)) return;
            int dealt = Ctx.Get<ICombatHud>()?.DamageTo(e.Id) ?? 0; if (dealt <= 0 || Ctx.Get<ICombat>().HpLeft(e) <= 0) return;
            if (dealt != bossDealt) { bossDealt = dealt; bossText = Mathf.FloorToInt(Mathf.Min(dealt, e.MaxHp) * 100f / Mathf.Max(1, e.MaxHp)) + "%"; }
            string name = string.IsNullOrEmpty(e.Name) ? Ui.NameOf(e.Def) : e.Name; var m = Ui.Metrics(name, 16, true); float w = m.x + 8, x = width / 2 - w - 4;
            if (Ui.Modern) Ui.Card(new Rect(x - 6, 0, w + 12, 42), 10, false, Ui.Bad, .5f); else Ui.Round(new Rect(x, 0, w, 42), 25, 0, .45f);
            Ui.Text(x + w / 2 - m.x / 2, 2, name, 16, 0xFFFFFF, true, glow); Ui.Text(x + w / 2 - Ui.Metrics(bossText, 16, true).x / 2, 20, bossText, 16, 0xFFFFFF, true, glow);
        }
    }
}
