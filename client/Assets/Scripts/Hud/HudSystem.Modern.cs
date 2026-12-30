using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    // The Modern side panel: separate glass cards over the world instead of one grey column. Slots, tabs and potions stay where the Classic one has them.
    public sealed partial class HudSystem
    {
        private const float Side = 8, CardW = 184;

        // portrait, name, class and level, the Nexus or options button, the active boosts' button
        private void ModernDetails(Entity me)
        {
            Ui.Pane(new Rect(Side, 200, CardW, 148));
            var face = new Rect(12, 204, 25, 25); Ui.Panel(face, 7, 0x3A4456, .9f, 0x10141C, .95f, Ui.AccentLight, .55f); PortraitIn(me, face.center.x, face.center.y, 21);
            bool boosted = dropEnd > Ctx.Now || me.Int(StatType.XpBoosted) != 0; float room = boosted ? 107 : 125;
            using (Ui.Clip(new Rect(41, 200, room, 30))) Ui.Text(41, 200, me.Name, Ui.Fit(me.Name, 16, room - 6, 11), Ui.Ink, true, Ui.Soft);
            int level = me.Int(StatType.Level); string kind = me.Def == null ? "" : Ui.NameOf(me.Def); if (kind != subKind || level != subLevel) { subKind = kind; subLevel = level; subText = kind + "  \u2022  Level " + level; } // •
            Ui.Text(41, 214.5f, subText, 11.5f, Ui.Mute, false, Ui.Soft);
            bool nexus = Ctx.World.Info.Name == "Nexus";
            if (Ui.RoundButton(nexus ? "gear" : "nexus", 181, 216.5f, 10.5f, out bool over)) { if (nexus) Ctx.Get<IOptions>()?.OpenOptions(); else Ctx.Get<ISession>()?.Nexus(); }
            if (over) Ctx.Get<ITooltips>()?.Text(nexus ? "Options" : "Nexus", "Hotkey: " + (Ctx.Get<IOptions>()?.KeyName(nexus ? "options" : "escapeToNexus") ?? ""));
            if (!boosted) return;
            Ui.RoundButton("teleport", 158, 216.5f, 9, out over, 0xFFD27A); if (over) boostFrame = Time.frameCount;
            if (boostFrame >= Time.frameCount - 1) Boosts(me, 146, 170);
        }
        private string subText, subKind; private int subLevel = -1;
        private static void PortraitIn(Entity e, float cx, float cy, float size) { if (Ui.PortraitPicture(e, cx, cy, size * 1.12f)) return; var s = Ui.PortraitOf(e); if (s.Valid) Ui.IconWhole(s, cx, cy, size * s.Width / Mathf.Max(s.Width, s.Height)); }

        private void ModernBars(Entity me)
        {
            int level = me.Int(StatType.Level); var max = ClassMax.Of(me.Def); bool pact = InventoryRules.HasRune(me, 12);
            if (level != 20) StatusBar.Draw(12, 234, me.Int(StatType.Exp), me.Int(StatType.NextLevelExp), 0, StatusBar.Exp, Label(level), size: 11, h: 10.5f);
            else StatusBar.Draw(12, 234, me.Int(StatType.CurrFame), me.Int(StatType.NextClassQuestFame), 0, StatusBar.Fame, "Fame", size: 11, h: 10.5f);
            StatusBar.Draw(12, 250, me.Hp, me.MaxHp, me.Int(StatType.MaxHpBoost), StatusBar.Hp, "HP", max.Hp, level, 176, pact ? 41 : 17.5f, 14);
            if (!pact) StatusBar.Draw(12, 274, me.Mp, me.MaxMp, me.Int(StatType.MaxMpBoost), StatusBar.Mp, "MP", max.Mp, level, 176, 17.5f, 14);
        }

        private static readonly string[] tabSigns = { "bag", "stats", "pack" }, tabNames = { "Inventory", "Stats", "Backpack" };
        private void ModernTabs(Entity me)
        {
            bool backpack = InventoryRules.HasBackpack(me); int n = backpack ? 3 : 2; const float X = 7, Y = 346; Ui.Pane(new Rect(Side, 352, CardW, 146));
            for (int i = 0; i < n; i++)
            {
                var r = new Rect(X + 4 + i * 27, Y + 9.5f, 25, 18); if (Ui.Click(r, out bool over, out _)) tab = i; if (!Ui.Repaint) continue;
                float on = Ui.Ease(Ui.IdOf(r, 21), tab == i, 14), lit = Ui.Ease(Ui.IdOf(r, 22), over); Ui.Panel(r, 5, 0xF0973C, on * .95f + .10f * lit, 0xB04A17, on * .95f + .10f * lit, tab == i ? 0xFFE3B8 : Ui.Edge, .12f + .3f * Mathf.Max(on, lit)); Ui.Glyph(tabSigns[i], r.center.x, r.center.y, 13, tab == i || over ? Ui.Ink : Ui.Mute);
                if (over) Ctx.Get<ITooltips>()?.Text(null, tabNames[i]);
            }
            Ui.Caps(X + 90, Y + 11.5f, tabNames[tab], 11, Ui.Mute, Align.Right, 92, .10f);
            if (Ui.Repaint) { var a = ItemGrids.Pixels(new Rect(X, Y + 27, 186, 126)); a.yMin -= 19 * Ui.Scale; grids.Strip = a; }
            if (tab == 1) { ModernStats(me, X, Y + 31); return; }
            grids.Inventory(X + 7, Y + 32, me, tab == 2 ? 12 : 4, true);
            ModernPotion(me, X + 7, Y + 33 + 88, InventoryRules.HealthPotion, "useHealthPotion", 0xFF6A5E); ModernPotion(me, X + 7 + 88, Y + 33 + 88, InventoryRules.MagicPotion, "useMagicPotion", 0x7DA6FF);
        }

        private void ModernPotion(Entity me, float x, float y, int type, string key, uint color)
        {
            var r = new Rect(x, y, 84, 27); bool shift = Event.current.shift;
            if (Ui.Click(r, out bool over, out bool down))
            {
                bool twice = potionClicked == type && Time.realtimeSinceStartup - potionClick < .25f;
                if (shift || twice) { potionClicked = -1; rules.DrinkPotion(me, type, me.X, me.Y); } else { potionClicked = type; potionClick = Time.realtimeSinceStartup; }
            }
            if (!Ui.Repaint) return;
            int have = InventoryRules.PotionCount(me, type); float lit = Ui.Ease(Ui.IdOf(r, 23), over); if (lit > .01f) Ui.Glow(r, 6, 7, color, .5f * lit);
            Ui.Panel(r, 6, 0x0B0E14, .78f, 0x242B38, .82f, over ? color : Ui.Edge, .20f + .6f * lit); Ui.Panel(new Rect(x + 1, y + 1, 30, 25), 5, color, .02f, color, .26f, corners: Corners.TL | Corners.BL);
            if (Ui.ArtSheet != null) Ui.Art(type == InventoryRules.HealthPotion ? 3 : 4, x + 16, y + 13, down ? 26 : 28, have > 0 ? (Color?)null : new Color(.45f, .45f, .5f, .8f)); else Ui.Icon(Ui.Of(rules.Def(type)), x + 5, y - 11, 58);
            string n = Numbers.Pair(have, InventoryRules.MaxPotions); Ui.Text(x + 32, Ui.MiddleY(y + 13.5f, 14, true), n, 14, have > 0 ? Ui.Ink : Ui.Bad, true, Ui.Soft);
            string cap = Ctx.Get<IOptions>()?.KeyName(key); if (!string.IsNullOrEmpty(cap) && cap.Length < 3) { var k = new Rect(x + 65, y + 6.5f, 14, 14); Ui.Panel(k, 3.5f, 0x3A4454, .9f, 0x222936, .9f, Ui.Edge, .3f); Ui.Text(k.x - 2, Ui.MiddleY(k.center.y, 10, true), cap, 10, Ui.Mute, true, null, Align.Center, 18); }
        }

        // name, value and how much of the class's most it is
        private static readonly string[] statNames = { "ATT", "DEF", "SPD", "DEX", "VIT", "WIS" }; private static readonly uint[] statInk = { 0xE58BE8, 0xB4BDCC, 0x7FE09A, 0xFFAE5E, 0xFF6F66, 0x86BEFF };
        private void ModernStats(Entity me, float x, float y)
        {
            var max = ClassMax.Of(me.Def);
            for (int i = 0; i < 6; i++)
            {
                var s = stats[i]; int v = me.Int(s.stat), b = me.Int(s.boost); if (statText[i] == null || statValue[i] != v || statBoost[i] != b) { statText[i] = StatLine(v, b, max.Stat(i), s.red, out statColor[i]); statValue[i] = v; statBoost[i] = b; }
                var r = new Rect(x + 5 + i % 2 * 89, y + i / 2 * 39.5f, 86, 36); bool over = Ui.Over(r); if (over) Ctx.Get<ITooltips>()?.Text(s.full, s.about); if (!Ui.Repaint) continue;
                Ui.Tile(r, 6, Ui.Ease(Ui.IdOf(r, 24), over)); Ui.Text(r.x + 4, r.y + 2.5f, statNames[i], 11, statInk[i], true, Ui.Soft, spacing: .06f);
                string text = statText[i]; float size = 14; while (size > 10 && Ui.Measure(text, size, true).x > 78) size -= .5f; Ui.Text(r.x + 4, Ui.MiddleY(r.y + 20.5f, size, true), text, size, statColor[i], true, Ui.Soft);
                Ui.Bar(new Rect(r.x + 6, r.yMax - 6.5f, r.width - 12, 3.5f), max.Stat(i) > 0 ? (v - b) / (float)max.Stat(i) : 1, statInk[i], statInk[i]);
            }
        }
    }
}
