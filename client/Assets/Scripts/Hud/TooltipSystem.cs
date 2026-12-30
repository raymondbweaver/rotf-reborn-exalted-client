using System;
using System.Collections.Generic;
using RotfReborn.Data;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>com...ui.tooltip.ToolTip and its kinds. Asked for while drawing, drawn last, beside the mouse, in the screen's own pixels (the AIR client puts them straight on the stage).</summary>
    [GameSystem(990)]
    public sealed class TooltipSystem : GameSystem, ITooltips
    {
        private Action draw; private Vector2 size; private uint back, line; private float backAlpha; private int frame = -10;
        private const uint Grey = 0xB3B3B3, Back = 0x363636, Edge = 0x9B9B9B;

        protected override void Init() => Ctx.Provide<ITooltips>(this);

        public void Custom(float width, float height, Action how, uint back = Back, uint line = 0xFFFFFF, float backAlpha = 1)
        {
            if (!Ui.Repaint) return;
            size = new Vector2(width, height); draw = how; this.back = back; this.line = line; this.backAlpha = backAlpha; frame = Time.frameCount;
        }

        public override void DrawUi()
        {
            if (!Ui.Repaint) return;
            (Ctx.Get<IInventory>() as HudSystem)?.DrawDragged();
            if (frame != Time.frameCount || draw == null) return;
            // ToolTip.position: right and below of the mouse in the left half and top third, else left and above
            float k = Ui.Native / StageUi.Scale; Vector2 mouse = Ui.RealMouse, outer = (size + new Vector2(14, 14)) * k; float x, y;
            if (mouse.x < StageUi.Width / 2) x = mouse.x + 12 * k; else x = mouse.x - outer.x - k;
            if (mouse.y < StageUi.Height / 3) y = mouse.y + 12 * k; else y = mouse.y - outer.y - k;
            // never over the side panel: beside it, level with the mouse
            if (Ui.Modern && Ctx.Screen == Screen.Game && HudSystem.Ready && x + outer.x > Ui.PanelX - 2) { x = Ui.PanelX - outer.x + 1 * k; if (mouse.x < Ui.PanelX && mouse.x > x) y = mouse.y - outer.y - k > 0 ? mouse.y - outer.y - k : mouse.y + 14 * k; else y = mouse.y - outer.y * .4f; }
            y = Mathf.Max(12 * k, Mathf.Min(y, StageUi.Height - outer.y)); x = Mathf.Max(7 * k, x);
            using (Ui.At(x, y, k))
            {
                float w = size.x + 12, h = size.y + 12;
                if (Ui.Modern) { bool plain = line == 0xFFFFFF || line == Edge; Ui.Hide(new Rect(-10, -9, w + 8, h + 6), plain ? 0 : line == 0xA7502F ? 0xC03A2Au : line); draw(); return; }
                Ui.BoxShadow(new Rect(-7, -7, w + 2, h + 2), 4.5f, 16); // DropShadowFilter(0, 0, 0, 1, 16, 16)
                Ui.Cut(new Rect(-6, -6, w, h), 4, back, backAlpha); Ui.CutFrame(new Rect(-7, -7, w + 2, h + 2), 4.5f, 2, line);
                draw();
            }
        }

        // ---- TextToolTip

        public void Text(string title, string body) => Text(title, body, 200, Back, Edge);
        public void Text(string title, string body, int width, uint back = Back, uint line = Edge)
        {
            if (!Ui.Repaint) return;
            float y = 0, w = 0;
            if (title != null) { y = Ui.Metrics(title, 20, true, width).y + 8; w = width; }
            // the text's field keeps its width; its height is the text's own
            float h = body == null ? y - 8 : y + Ui.Measure(body, 14, false, width).y + 4; if (body != null) w = width;
            Custom(w, h, () =>
            {
                if (title != null) Ui.Text(0, 0, title, 20, 0xFFFFFF, true, Ui.Shadow, Align.Left, width, true);
                if (body != null) Ui.Text(0, y, body, 14, Grey, false, Ui.Shadow, Align.Left, width, true);
            }, back, line);
        }

        // ---- EquipmentToolTip

        private (int type, string data, int owner, int player, int state, int slot) shown; private EquipmentText text; private Dictionary<ObjectDef, List<string>> users = new Dictionary<ObjectDef, List<string>>();
        private InventoryRules rules; private const int Width = 230;

        public void Item(int type, string itemData, Entity owner = null) => Item(type, itemData, owner, -1);
        /// <summary>slot: which of the owner's it is, -1 when nobody says.</summary>
        internal void Item(int type, string itemData, Entity owner, int slot)
        {
            if (!Ui.Repaint) return;
            var data = Ctx.Get<IGameData>(); var def = data?.Object(type); if (def == null) return;
            rules ??= new InventoryRules(t => data.Object(t), Ctx.Send, null, null);
            var me = Ctx.Screen == Screen.Game ? Ctx.World.Player : null; var key = (type, itemData, owner?.Id ?? -1, me?.Id ?? -1, State(me) * 2 + (Ui.Modern ? 1 : 0), slot);
            if (text == null || !shown.Equals(key)) { shown = key; text = Build(def, itemData, owner, me, slot); }
            Equipment(def, text);
        }

        // whatever of the player changes the text
        private static int State(Entity me)
        {
            if (me == null) return 0; int h = me.Int(StatType.Wisdom) * 31 + me.Int(StatType.Level);
            for (int i = 0; i < 20; i++) h = h * 31 + me.Item(i);
            for (byte s = StatType.Attack; s <= StatType.Dexterity; s++) h = h * 31 + me.Int(s);
            return h;
        }

        private EquipmentText Build(ObjectDef def, string itemData, Entity owner, Entity me, int slot)
        {
            var data = Ctx.Get<IGameData>(); var r = new EquipmentText.Reader { Name = Ui.NameOf(def), Owns = owner != null && owner == me, AbilityKey = Ctx.Get<IOptions>()?.KeyName("useSpecial") ?? "Space", Rich = Ui.Modern, Equipped = owner != null && owner == me && slot >= 0 && slot < 4 };
            if (me?.Def != null)
            {
                r.Def = me.Def; r.Wisdom = me.Int(StatType.Wisdom); r.Stat = s => me.Int((byte)s); r.Worn = new ObjectDef[4]; r.Full = true;
                for (int i = 0; i < 4; i++) { int t = me.Item(i); r.Worn[i] = t < 0 ? null : data.Object(t); }
                for (int i = 4; i < Mathf.Min(20, me.Def.SlotTypes?.Length ?? 20); i++) if (me.Item(i) <= 0) r.Full = false;
            }
            if (!users.TryGetValue(def, out var names)) { var by = data.UsableBy(def); users[def] = names = by?.ConvertAll(Ui.NameOf); }
            return new EquipmentText(def, ItemDataText.Read(itemData), r, owner?.Def, names, rules);
        }

        // a large picture, the name in the colour of its rarity, what it is, then the texts
        private void EquipmentModern(ObjectDef def, EquipmentText t)
        {
            const float Pic = 74; bool tagged = ItemTier.Tag(def, out string tag, out uint tagColor); uint rare = t.Usable ? Ui.Rarity(def) : 0; string rarity = ItemTier.Rarity(def.Xml); if (rare == 0 && tagged && def.Tier >= 10) rare = 0xD9A24E; string kind = def.SlotType == 10 ? "Consumable" : ItemGrids.SlotName(def.SlotType); if (kind == "Any" || kind == "Invalid Type!") kind = "Item"; if (rarity != "Normal" && rarity != "Uncommon") kind = rarity + " " + kind; if (tagged) kind += def.Tier >= 0 ? ", Tier " + def.Tier : "  " + tag;
            float Tall(string s, float font, float wrap, bool bold = false, bool html = true, float leading = -2) => string.IsNullOrEmpty(s) ? 0 : Ui.Measure(s, font, bold, wrap, html, leading).y + 4;
            float titleW = Width - Pic - 8, size = 17, titleH = Tall(t.Title, size, titleW, true, false, -1); while (titleH > 62 && size > 13) { size -= 1; titleH = Tall(t.Title, size, titleW, true, false, -1); } float textH = titleH + 15, titleY = Mathf.Max(0, (Pic - textH) / 2 - 1), bottom = Mathf.Max(Pic, titleY + textH) + 3; uint name = !t.Usable ? 0xFF8A7Au : rare != 0 ? Pale(rare) : 0xF4E8D4;
            float descH = Tall(t.Description, 13.5f, Width), descY = bottom + 4, end = descH > 0 ? descY + descH : bottom, attrH = Tall(t.Attributes, 14, Width - 10), line1 = 0, attrY = 0; if (attrH > 0) { line1 = end + 7; attrY = line1 + 6; end = attrY + attrH; } float restH = Tall(t.Restrictions, 13, Width), line2 = 0, restY = 0; if (restH > 0) { line2 = end + 7; restY = line2 + 6; end = restY + restH; }
            Custom(Width + 4, end, () =>
            {
                var r = new Rect(0, 0, Pic, Pic); Ui.SlotBox(r, t.Usable ? 0 : 1, rare); Ui.Glow(new Rect(Pic / 2 - 8, Pic / 2 - 8, 16, 16), 8, 30, rare != 0 ? rare : 0xC79A62, .22f, true); if (!Ui.ItemIcon(def, Pic / 2, Pic / 2, Pic - 6)) Ui.ItemAt(def, Pic / 2, Pic / 2, 140);
                Ui.Text(Pic + 6, titleY, t.Title, size, name, true, Ui.Soft, Align.Left, titleW, true, leading: -1); Ui.Text(Pic + 6, titleY + titleH - 1, kind, 12, rare != 0 ? rare : 0xC9A877, false, Ui.Soft);
                if (descH > 0) Ui.Text(2, descY, t.Description, 13.5f, 0xC9BDAC, false, Ui.Soft, Align.Left, Width, true, true, 1, -2); if (attrH > 0) { Ui.Hair(4, line1, Width - 8, .4f); Ui.Text(2, attrY, t.Attributes, 14, 0xC9BDAC, false, Ui.Soft, Align.Left, Width - 10, true, true, 1, -2); } if (restH > 0) { Ui.Hair(4, line2, Width - 8, .4f); Ui.Text(2, restY, t.Restrictions, 13, 0xA89C8C, false, Ui.Soft, Align.Left, Width, true, true, 1, -2); }
            }, Back, !t.Usable ? 0xA7502Fu : rare != 0 ? rare : Edge);
        }

        private void Equipment(ObjectDef def, EquipmentText t)
        {
            if (Ui.Modern) { EquipmentModern(def, t); return; }
            // alignUI: icon 40 high for an 8 px picture (redrawn at 60 with 4 px cut off all round), then each block 2 below the other
            var sprite = Ui.Of(def); int z = sprite.Height == 16 ? 30 : 60; var icon = Ui.IconSize(sprite, z) - new Vector2(8, 8); if (!sprite.Valid) icon = new Vector2(40, 40);
            var fx = (Ctx.Get<IOptions>()?.Get("itemDataOutlines", 0) ?? 0) == 1 ? Ui.ShadowSoft : Ui.Outline; bool tagged = ItemTier.Tag(def, out string tag, out uint tagColor);
            float Tall(string s, float font, float wrap, bool bold = false, bool html = true, float leading = -2) => string.IsNullOrEmpty(s) ? 0 : Ui.Measure(s, font, bold, wrap, html, leading).y + 4;
            float titleW = Width - icon.x - 4 - 30, titleH = Tall(t.Title, 16, titleW, true, false, 0), titleY = icon.y / 2 - titleH / 2, bottom = Mathf.Max(icon.y, titleY + titleH);
            float tagH = tagged ? Ui.Measure(tag, 16, true).y + 4 : 0, tagY = icon.y / 2 - tagH / 2; if (tagged) bottom = Mathf.Max(bottom, tagY + tagH);
            float descH = Tall(t.Description, 14, Width), descY = bottom + 2, end = descH > 0 ? descY + descH : bottom;
            float attrH = Tall(t.Attributes, 14, Width - 10), line1 = 0, attrY = 0; if (attrH > 0) { line1 = end + 6; attrY = line1 + 6; end = attrY + attrH; }
            float restH = Tall(t.Restrictions, 14, Width), line2 = 0, restY = 0; if (restH > 0) { line2 = end + 6; restY = line2 + 6; end = restY + restH; }
            uint name = 0xFFFFFF, rim = Edge; if (Ui.Modern && t.Usable && Ui.Rarity(def) is uint rare && rare != 0) { name = Pale(rare); rim = rare; }
            Custom(Width + 4, end, () =>
            {
                if (Ui.Modern) Ui.SlotBox(new Rect(0, 0, icon.x - 4, icon.y - 4), t.Usable ? 0 : 1, t.Usable ? Ui.Rarity(def) : 0);
                Ui.Item(def, -4, -4, 60); Ui.Text(icon.x + 4, titleY, t.Title, 16, t.Usable ? name : Ui.Modern ? 0xFF8A7A : 0xA7502Fu, true, fx, Align.Left, titleW, true);
                if (tagged) Ui.Text(Width - 30, tagY, tag, 16, tagColor, true, fx);
                if (descH > 0) Ui.Text(4, descY, t.Description, 14, Grey, false, fx, Align.Left, Width, true, true, 1, -2);
                if (attrH > 0) { Ui.LineBreak(8, line1, Width - 15, 0x151515); Ui.Text(4, attrY, t.Attributes, 14, Grey, false, fx, Align.Left, Width - 10, true, true, 1, -2); }
                if (restH > 0) { Ui.LineBreak(8, line2, Width - 15, 0x151515); Ui.Text(4, restY, t.Restrictions, 14, Grey, false, fx, Align.Left, Width, true, true, 1, -2); }
            }, t.Usable ? Back : 0x5C1D1Du, t.Usable ? rim : 0xA7502Fu);
        }
        private static uint Pale(uint c) { uint One(int s) => (uint)((c >> s & 255) * .7f + 255 * .3f) << s; return One(16) | One(8) | One(0); }

        // ---- players

        /// <summary>GameObjectListItem, long: portrait, name, class and level.</summary>
        private float ListItem(Entity e, float x, float y, bool details)
        {
            var social = Ctx.Get<ISocial>(); uint color = Grey;
            if (e.IsPlayer) color = social != null && social.PartyMember(e) ? 0xD98EFFu : social != null && social.GuildMate(e) ? 0xA6FF5Du : e.Int(StatType.NameChosen) != 0 ? 0xFCDF00u : Grey;
            string name = e.Name, kind = Ui.NameOf(e.Def), s; int level = e.Int(StatType.Level);
            if (string.IsNullOrEmpty(name)) s = "<b>" + kind + "</b>";
            else { s = "<b>" + name + "</b> (" + kind + (level < 1 ? ")" : " " + level + ")\n"); if (details) s += "<b>AccID: " + e.Int(StatType.AccountId) + " Fame: " + e.Int(StatType.Fame) + "</b>"; }
            Ui.Portrait(e, x - 4, y + (details ? -2 : -4)); Ui.Text(x + 32, y + 6, s, 13, color, false, Ui.Shadow, Align.Left, 0, false, true);
            return 32 + Ui.Metrics(s, 13, false, 0, true).x;
        }

        private float ListWidth(Entity e, bool details)
        {
            string name = e.Name, kind = Ui.NameOf(e.Def); int level = e.Int(StatType.Level);
            float w = string.IsNullOrEmpty(name) ? Ui.Measure(kind, 13, true).x : Ui.Measure(name, 13, true).x + Ui.Measure(" (" + kind + (level < 1 ? ")" : " " + level + ")"), 13).x;
            if (details) w = Mathf.Max(w, Ui.Measure("AccID: " + e.Int(StatType.AccountId) + " Fame: " + e.Int(StatType.Fame), 13, true).x);
            return 32 + w + 4;
        }

        private static readonly string Click = "(Click to open menu)";
        private static void ClickLine(float width, float y) => Ui.Text(width / 2 - Ui.Metrics(Click, 12).x / 2, y, Click, 12, Grey, false, Ui.Shadow);

        public void Player(Entity p)
        {
            if (!Ui.Repaint || p?.Def == null) return;
            bool guild = p.Text(StatType.GuildName) != ""; int tf = p.Int(StatType.Tf); float w = Mathf.Max(184, ListWidth(p, true)), h = 40 + 30 + (guild ? 30 : 0) + 30 + (tf > 0 ? 30 : 0) + 24 + 24 + 52 + 48 + 20;
            var grids = Ctx.Get<IInventory>()?.Tiles; var max = ClassMax.Of(p.Def);
            Custom(w, h, () =>
            {
                ListItem(p, 0, 0, true); float y = 40; var m = Ui.Metrics("Rank: ", 16, true);
                Ui.Text(6, y, "Rank: ", 16, Grey, true, Ui.Shadow); OverlaySystem.RankText(6 + m.x, y, p.Int(StatType.NumStars).ToString(), p.Int(StatType.NumStars), false, false); y += 30;
                if (guild) { OverlaySystem.Guild(p.Text(StatType.GuildName), p.Int(StatType.GuildRank), 6, y - 2); y += 30; }
                Legion(p.Int(StatType.Legion), 4, y - 2); y += 30;
                if (tf > 0) { Shield(tf, 4, y - 2); y += 30; }
                StatusBar.Draw(6, y, p.Hp, p.MaxHp, p.Int(StatType.MaxHpBoost), StatusBar.Hp, "HP", max.Hp); y += 24;
                StatusBar.Draw(6, y, p.Mp, p.MaxMp, p.Int(StatType.MaxMpBoost), StatusBar.Mp, "MP", max.Mp); y += 24;
                grids?.Equipped(8, y, p, false); y += 52; Runes(p.Text(StatType.Corerunes), 8, y); y += 48; ClickLine(w, y);
            }, Back, 0xFFFFFF, .5f);
        }

        // LegionText
        private static void Legion(int legion, float x, float y)
        {
            var s = LegionIcon(legion); if (s.Valid) Ui.Icon(s, x - 15, y - 13, 60);
            Ui.Text(x + 22, y, "Legion (" + legion + ")", 16, 0xFFFFFF, false, Ui.Shadow);
        }

        /// <summary>LegionUtil.legionToIcon's picture.</summary>
        public static SpriteRef LegionIcon(int legion) => Ui.Sheet("custom8x8", legion <= 15 ? 36 : legion <= 47 ? 39 : legion <= 87 ? 40 : legion <= 143 ? 41 : legion <= 207 ? 42 : 43);

        // TfText: a shield from red to green at 120 %
        private static void Shield(int tf, float x, float y)
        {
            var c = Color.Lerp(Ui.Rgb(0xFF0000), Ui.Rgb(0x00FF00), tf / 120f); const float a = .86f;
            Ui.Icon(Ui.Sheet("lofiObj6", 112), x + 2 - 10, y + 3 - 10, 40, 0, Look.Normal, new Color(1 - a + c.r * a, 1 - a + c.g * a, 1 - a + c.b * a)); Ui.Text(x + 22, y, tf + "%", 16, 0xFFFFFF, false, Ui.Shadow);
        }

        // PlayerRunesDisplay: the four core runes
        private static readonly uint[] runeColors = { 0xFC6508, 0x08D10F, 0x5C6CF1, 0xF8EE15 };
        private static void Runes(string runes, float x, float y)
        {
            var list = runes.Split(','); var data = GameApp.Context.Get<IGameData>();
            for (int i = 0; i < 4; i++)
            {
                float cx = x + 22 + i * 44, cy = y + 22; int rune = i < list.Length && int.TryParse(list[i], out int r) ? r : 0;
                if (Ui.Modern) { Ui.Glow(new Rect(cx - 19, cy - 19, 38, 38), 19, 5, runeColors[i], rune > 0 ? .5f : .15f); Ui.Panel(new Rect(cx - 19, cy - 19, 38, 38), 19, 0x0B0E14, .9f, 0x232A36, .9f, runeColors[i], .85f, 1.6f); }
                else { Ui.Disc(cx, cy, 21, 0xAAAAAA); Ui.Disc(cx, cy, 19, 0x1F1F1F); Ui.Disc(cx, cy, 18.25f, runeColors[i]); Ui.Disc(cx, cy, 16.75f, 0x1F1F1F); }
                if (rune >= 1 && rune <= 18) Ui.ItemAt(data?.Object(20741 + rune), cx, cy - 1, 76); // RuneUtil.getCoreRuneId
            }
        }

        public void Players(IReadOnlyList<Entity> players)
        {
            if (!Ui.Repaint || players.Count == 0) return;
            float w = Ui.Metrics(Click, 12).x; foreach (var p in players) w = Mathf.Max(w, ListWidth(p, false));
            int n = players.Count; Custom(w, n * 32 + 18, () => { for (int i = 0; i < n && i < players.Count; i++) ListItem(players[i], 0, i * 32, false); ClickLine(w, n * 32); }, Back, 0xFFFFFF, .5f);
        }

        public void Quest(Entity q)
        {
            if (!Ui.Repaint || q == null) return;
            float w = Mathf.Max(Ui.Metrics(Click, 12).x, ListWidth(q, false)); Custom(w, 50, () => { ListItem(q, 0, 0, false); ClickLine(w, 32); }, Back, 0xFFFFFF, .5f);
        }

        // ---- RankToolTip

        public void Rank(int stars)
        {
            if (!Ui.Repaint) return;
            int classes = Ctx.Get<IGameData>()?.Classes.Count ?? 14; string earned = "You have earned " + stars, how = "You can earn more by completing Class Quests."; var top = Ui.Metrics(earned, 13, true); float textH = Ui.Metrics(how, 13, false, 174).y;
            float w = Mathf.Max(180, top.x + 19), line = 30 + textH + 10, h = line + 4 + 6 * 17 + 6;
            Custom(w, h, () =>
            {
                Ui.Text(6, 2, earned, 13, Grey, true, Ui.Shadow); Ui.Star(top.x + 7, 6, Grey); Ui.Text(6, 30, how, 13, Grey, false, Ui.Shadow, Align.Left, 174, true);
                Ui.LineBreak(6, line, w - 10, 0x1C1C1C); float y = line + 4;
                for (int i = 0; i <= 5; i++, y += 17)
                {
                    int from = i * classes, to = (i + 1) * classes - 1; string s = i == 5 ? ": " + from : ": " + from + " - " + to; float tw = Ui.Metrics(s, 13, true).x;
                    Ui.Star(6, y + 4, i == 5 ? 0xFFFFFF : Ui.StarColor(from)); Ui.Text(18, y, s, 13, Grey, true, Ui.Shadow); Ui.Star(18 + tw + 2, y + 4, Grey);
                }
            });
        }
    }
}
