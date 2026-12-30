using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using RotfReborn.Hud;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>CharacterSelectionAndNewsScreen: the cards of the living, the graveyard, slots for sale.</summary>
    internal sealed class CharactersScreen : MenuScreen
    {
        private const float CardW = 155, CardH = 185, PitchX = 163, PitchY = 197, Top = 105;
        private readonly UiScrollbar bar = new UiScrollbar(), graveBar = new UiScrollbar();
        private bool graveyard, asking; private List<NewsItem> graves; private string graveError; private readonly List<int> shades = new List<int>(); private readonly System.Random random = new System.Random();

        public override void Entered() { graveyard = false; bar.Pos = 0; shades.Clear(); }

        public override void Draw(int age)
        {
            bool hero = Ui.Modern && !graveyard; if (hero) { HeroStage.Ground(); DrawHero(); } else Menu.Base(); System.Header(Model.Name, 13, true, true); Menu.Credits(Ui.Modern ? Menu.W - 10 : Menu.W, 66, Model.Credits, Model.Fame); if (!hero) Menu.Rule();
            if (Menu.Tab(32, 74, "Characters", 18, !graveyard, Menu.Grey, Menu.Grey)) graveyard = false;
            if (Menu.Tab(148, 74, "Graveyard", 18, graveyard, Menu.Grey, Menu.Grey) ) { graveyard = true; AskGraveyard(); }
            // The AIR client has the frame for it but nothing in its menus opens it any more.
            if (Account != null && Account.LoggedIn && !Model.NameChosen && Ui.ClickText(Menu.Mid, 62, "choose name", 16, true, Menu.White, Align.Center)) Dialogs?.Show(new NameFrame());
            if (graveyard) DrawGraves(); else if (Ui.Modern) DrawList(); else DrawCards();
            const float w = 100, gap = 32; float y = Menu.H - 83, play = Menu.Mid - w / 2 - 2;
            if (Menu.GreyButton(play - w - gap, y + 1, "Main")) Flow.Title();
            if (Menu.GreyButton(play + w + gap, y + 1, "Classes")) Flow.Classes();
            if (Menu.GreenButton(play, y, "Play")) { if (Model.Chars.Count == 0) Flow.Classes(); else Play(Ui.Modern && Chosen != null ? Chosen : Model.Chars[0]); }
        }

        internal void Play(SavedChar c)
        {
            if (!HasServers) { NoServers(); return; }
            Classes.Select(c.Type, c.Skin); System.PlayedChar = c.Id; System.Session.EnterGame(c.Id);
        }

        // ---- the Modern page: who we have on the left, the one chosen large before the burning plain, what it is and wears on the right

        private const float ListX = 28, ListY = 112, RowH = 74, Pitch = 80; private int chosen = -1; private float ListW => Menu.W < 960 ? 262 : 306; private bool Wide => Menu.W >= 960;
        private SavedChar Chosen => Model.Chars.Find(c => c.Id == chosen) ?? (Model.Chars.Count > 0 ? Model.Chars[0] : null);
        private float HeroX => Wide ? (ListX + ListW + Menu.W - 264) / 2 : (ListX + ListW + Menu.W) / 2;

        private void DrawHero()
        {
            var c = Chosen; if (c == null) return; float foot = Menu.H - 116, height = foot - 74; HeroStage.Draw(Classes.Class(c.Type), Classes.SkinOf(c.Type, c.Skin), c.Tex1, c.Tex2, c.Equipment, HeroX, foot, height); if (Wide) Sheet(c, new Rect(Menu.W - 28 - 236, ListY, 236, 334));
        }

        private void DrawList()
        {
            int living = Model.Chars.Count, free = Model.FreeSlots, all = living + free + 1; float window = Menu.H - ListY - 104, content = all * Pitch - (Pitch - RowH); if (content > window) bar.Draw(ListX + ListW + 4, ListY, 14, window, window, content, new Rect(0, ListY, ListX + ListW + 20, window)); else bar.Pos = 0;
            using (Ui.Clip(new Rect(ListX - 10, ListY - 4, ListW + 20, window + 8))) { float y = ListY - bar.Offset(window, content); for (int i = 0; i < all; i++, y += Pitch) if (y + RowH > ListY - 4 && y < ListY + window) Row(i, living, free, new Rect(ListX, y, ListW, RowH)); }
        }

        private void Row(int i, int living, int free, Rect r)
        {
            if (i >= living)
            {
                bool sale = i >= living + free, click = Ui.Click(r, out bool on, out _); if (Ui.Repaint) { Ui.Tile(r, 6, .4f * Ui.Ease(Ui.IdOf(r, 54), on)); Ui.Panel(new Rect(r.x + 14, r.center.y - 18, 36, 36), 18, 0x2A3342, .8f, 0x10141C, .85f, Ui.AccentLight, .5f, 1.4f); Ui.Glyph("plus", r.x + 32, r.center.y, 19, Ui.AccentLight); Ui.Text(r.x + 64, r.y + 14, sale ? "Additional slot" : "New character", 15.5f, on ? Ui.Ink : 0xD5DBE6, true, Ui.Soft); if (!sale) Ui.Text(r.x + 64, r.y + 36, "Choose a class", 12.5f, Ui.Mute, false, Ui.Soft); else { Ui.Art(Model.SlotCostsFame ? 2 : 1, r.x + 74, r.y + 48, 17); Ui.Text(r.x + 82, Ui.MiddleY(r.y + 48, 14, true), Model.SlotPrice.ToString(), 14, Ui.AccentLight, true, Ui.Soft); } }
                if (click) { Ui.ClickSound(); if (sale) BuySlot(); else Flow.Classes(); } return;
            }
            var c = Model.Chars[i]; var info = Classes.Class(c.Type); var skin = Classes.SkinOf(c.Type, c.Skin); bool picked = Chosen == c, small = false; float bx = r.xMax - 17;
            bool over = Ui.Over(r); if (Ui.Repaint) Entry(c, info, skin, r, picked, over);
            if (Ui.RoundButton("close", bx, r.y + 17, 9, out bool o1, 0xFF8A80)) AskDelete(c, info); if (Ui.RoundButton("info", bx, r.center.y, 9, out bool o2)) Dialogs?.Show(new FameOverview(System, c)); if (Ui.RoundButton(c.Favorite ? "starred" : "star", bx, r.yMax - 17, 9, out bool o3, Ui.AccentLight)) Favorite(c); small = o1 || o2 || o3;
            if (o1) Menu.Tip("Delete", "Click to delete this Character!"); if (o2) Menu.Tip("Fame", "Click to get an Overview!"); if (o3) Menu.Tip(c.Favorite ? "Un-star" : "Star", c.Favorite ? "Click to un-star this Character!" : "Click to star this Character!");
            bool hit = !small && Ui.Click(r, out _, out _); if (hit) { Ui.ClickSound(); if (picked && Time.unscaledTime - pickedAt < .35f) { Play(c); return; } chosen = c.Id; pickedAt = Time.unscaledTime; } if (over && !small && !Wide) CharacterTip.Show(Model, info, skin, c);
        }
        private void Entry(SavedChar c, ClassInfo info, Skin skin, Rect r, bool picked, bool over)
        {
            float lit = Ui.Ease(Ui.IdOf(r, 55), over), sel = Ui.Ease(Ui.IdOf(r, 56), picked); if (sel > .01f) Ui.Glow(r, 6, 9, Ui.Accent, .35f * sel); Ui.Tile(r, 6, Mathf.Max(lit * .7f, sel), picked ? Ui.AccentLight : Ui.Edge); if (sel > .01f) Ui.Panel(new Rect(r.x, r.y + 10, 3, r.height - 20), 1.5f, Ui.AccentLight, sel, Ui.Accent, sel);
            if (skin == null || !Portraits.Draw(skin.File, skin.Index, r.x + 37, r.center.y, 54)) Menu.Character(skin, r.x + 10, r.y + 10, skin != null && skin.Is16 ? 55 : 110, c.Tex1, c.Tex2); int maxed = c.MaxedStats(info); float x = r.x + 72;
            Ui.Text(x, r.y + 7, info?.Id ?? "?", 17, Ui.Ink, true, Ui.Soft); Ui.Text(x, r.y + 28, "Level " + c.Level + "   \u2022   " + maxed + "/8 maxed", 12.5f, maxed == 8 ? Ui.AccentLight : Ui.Mute, false, Ui.Soft); int stars = FameUtil.NumStars(Model.BestFame(c.Type)); for (int k = 0; k < 5; k++) Menu.Star(x + 2 + k * 13, r.y + 51, k < stars ? Ui.AccentLight : 0x3A4352, .95f, false); Ui.Art(2, x + 86, r.y + 57, 17); Ui.Text(x + 94, Ui.MiddleY(r.y + 57, 13.5f, true), c.Fame.ToString(), 13.5f, 0xFFC978, true, Ui.Soft);
        }
        private float pickedAt = -1;

        /// <summary>What the chosen one is: bars, stats, gear, runes and the next goal.</summary>
        private void Sheet(SavedChar c, Rect r)
        {
            var info = Classes.Class(c.Type); if (info == null) return; float x = r.x + 14, w = r.width - 28, y = r.y + 10; if (Ui.Repaint) { Ui.Card(r, 11); Ui.Caps(r.x, y, info.Id, 19, Ui.Ink, Align.Center, r.width, .14f); Ui.Text(r.x, y + 24, "Level " + c.Level, 13, Ui.Mute, false, Ui.Soft, Align.Center, r.width); Ui.Hair(x, y + 50, w); }
            y += 60; StatusBar.Draw(x, y, X.Int(c.Xml, "HitPoints"), c.Stats[0], 0, StatusBar.Hp, "HP", w: w, h: 15, size: 13, always: true); StatusBar.Draw(x, y + 20, X.Int(c.Xml, "MagicPoints"), c.Stats[1], 0, StatusBar.Mp, "MP", w: w, h: 15, size: 13, always: true); y += 46;
            if (Ui.Repaint) for (int i = 0; i < 6; i++) { int have = c.Stats[2 + i], max = info.Max[2 + i]; float sx = x + i % 2 * (w / 2 + 4), sy = y + i / 2 * 25; Ui.Text(sx - 2, sy, names[i], 11.5f, Ui.Mute, true, Ui.Soft, spacing: .06f); string s = have >= max ? have.ToString() : have + " / " + max; Ui.Text(sx, sy - 1, s, 13, have >= max ? 0xFFDB73 : Ui.Ink, true, Ui.Soft, Align.Right, w / 2 - 4); Ui.Bar(new Rect(sx, sy + 17, w / 2 - 6, 3), max > 0 ? have / (float)max : 1, have >= max ? 0xFFDB73u : 0x9FB0C8u, have >= max ? 0xD9912Eu : 0x64748Bu); }
            y += 82; Ui.Hair(x, y, w); y += 9; float gx = r.center.x - 86; int over = Menu.Worn(gx, y, c.Equipment, info.SlotTypes); if (over >= 0 && over < c.Equipment.Length && c.Equipment[over] > 0) GameApp.Context.Get<ITooltips>()?.Item(c.Equipment[over], null); y += 48;
            for (int i = 0; i < c.Runes.Length && i < 4; i++) { var at = new Vector2(gx + 20 + i * 44, y + 15); if (Ui.Repaint) Ui.Panel(new Rect(at.x - 14, at.y - 14, 28, 28), 14, 0x0B0E14, .7f, 0x1A202B, .7f, Ui.Edge, .22f); if (c.Runes[i] > 0) Ui.ItemAt(Menu.Def(c.Runes[i] <= 18 ? 20741 + c.Runes[i] : 1), at.x, at.y, 56); }
            y += 39; int next = FameUtil.NextStar(Model.BestFame(c.Type), 0); if (next > 0) Ui.Text(x, y, "Next goal: earn " + next + " fame with a " + info.Id, 12, 0xE9C08A, false, Ui.Soft, Align.Center, w, true);
        }
        private static readonly string[] names = { "ATT", "DEF", "SPD", "DEX", "VIT", "WIS" };

        // ---- cards (CharacterRectList)

        private void DrawCards()
        {
            int living = Model.Chars.Count, free = Model.FreeSlots, all = living + free + 1; float rows = (all + 3) / 4, window = Menu.H - 210, content = rows * PitchY - (PitchY - CardH), left = Menu.Mid - 365 + 43;
            if (content > window + 10) bar.Draw(Menu.Mid - 365 + 735, 113, 16, 399 + StageUi.Extra, window, content, new Rect(0, Top, Menu.W, window)); else bar.Pos = 0;
            using (Ui.Clip(new Rect(Menu.Mid - 365, Top, 730, window)))
            {
                float y = Top - bar.Offset(window, content);
                for (int i = 0; i < all; i++)
                {
                    float cx = left + i % 4 * PitchX, cy = y + i / 4 * PitchY; if (cy + CardH < Top || cy > Top + window) continue;
                    if (i < living) Living(Model.Chars[i], cx, cy); else if (i < living + free) Empty(i - living, cx, cy); else ForSale(cx, cy);
                }
            }
        }

        /// <summary>CharacterRect.</summary>
        private static void Card(float x, float y, string title, bool black = false)
        {
            if (Ui.Modern) { if (!Ui.Repaint) return; var r = new Rect(x, y, CardW, CardH); float lit = Ui.Ease(Ui.IdOf(r, 51), Ui.Over(r)); Ui.Card(r, 11, false, lit > .5f ? Ui.AccentLight : Ui.Edge, .22f + .4f * lit); if (lit > .01f) Ui.Glow(r, 11, 12, Ui.Accent, .32f * lit); Menu.Text(x + CardW / 2, y + 4, title, 14.5f, Menu.White, true, Ui.Soft); return; }
            Ui.Slice(black ? "new_black_popup_background_simple" : "new_popup_background_simple", x, y, CardW, CardH); Ui.Slice("shop_title_background", x, y, CardW); Ui.Slice("shop_box_button_background", x, y + 129, CardW);
            Menu.Text(x + CardW / 2, y + 1, title, 14, Menu.White, false, Menu.Shadow8);
        }

        private void Living(SavedChar c, float x, float y)
        {
            var info = Classes.Class(c.Type); float mid = x + CardW / 2; int best = Model.BestFame(c.Type); bool skilled = c.SkillPoints >= 82;
            Card(x, y, (info?.Id ?? "?") + " " + c.Level);
            var skin = Classes.SkinOf(c.Type, c.Skin); int size = skin != null && skin.Is16 ? 50 : 100; var z = Menu.CharacterSize(skin, size);
            if (Ui.Modern) LivingModern(c, info, skin, x, y, best);
            else
            {
            Menu.Character(skin, x + (int)(CardW / 4 + z.x / 4 - 1), y + (int)((CardH + 4) / 2) - z.y + 5, size, c.Tex1, c.Tex2);
            string fame = c.Fame.ToString(); var fm = Ui.Metrics(fame, 15, true); Ui.Text(mid - fm.x / 2 - 1, y + 119 - fm.y, fame, 15, Menu.White, true, Menu.Shadow8);
            int maxed = c.MaxedStats(info); bool full = maxed == 8;
            Menu.Text(mid, y + (full ? 25 : 32), maxed + "/8", 15, full ? 0xFCDF00 : Menu.Grey, true, Menu.Shadow8); if (full) Menu.Text(mid, y + 39, c.SkillPoints + "/82", 15, skilled ? 0xBB48F5 : Menu.Grey, true, Menu.Shadow8);
            for (int i = 0; i < 5; i++) Menu.Star(x + 47 + i * 12, y + 115, best < FameUtil.Stars[i] ? 0x666666 : Menu.White);
            }
            for (int i = 0; i < c.Runes.Length; i++) if (c.Runes[i] > 0) Ui.Item(Menu.Def(c.Runes[i] <= 18 ? 20741 + c.Runes[i] : 1), i % 2 == 0 ? x + 4 : x + CardW - 68, y + (i < 2 ? 20 : 59), 80); // RuneUtil.getCoreRuneId

            var play = new Rect(x + 16, y + (skilled ? 134 : 133), 123, 35);
            if (Ui.SliceButton(skilled ? "generic_yellow_button" : "generic_green_button", play.x, play.y, play.width, "Play")) Play(c);
            else if (Small("fame_char_button", x + 4, y + 1, "Fame", "Click to get an Overview!")) Dialogs?.Show(new FameOverview(System, c));
            else if (Small("delete_char_button", x + 129, y + 1, "Delete", "Click to delete this Character!")) AskDelete(c, info);
            else if (Small(c.Favorite ? "star_red_button" : "star_yellow_button", x, y + 126, c.Favorite ? "Un-star" : "Star", c.Favorite ? "Click to un-star this Character!" : "Click to star this Character!")) Favorite(c);
            else if (Ui.Over(new Rect(x, y, CardW, CardH)) && !overSmall) CharacterTip.Show(Model, info, skin, c);
            overSmall = false;
        }
        private bool overSmall;

        /// <summary>The figure on a lit stage, fame to its left, maxed stats to its right, the class quests' stars below.</summary>
        private static void LivingModern(SavedChar c, ClassInfo info, Skin skin, float x, float y, int best)
        {
            if (!Ui.Repaint) return; float mid = x + CardW / 2; Stage(skin, mid, y + 63, c.Tex1, c.Tex2, null); int maxed = c.MaxedStats(info); bool full = maxed == 8;
            Ui.Art(2, x + 21, y + 38, 19); Menu.Text(x + 21, y + 46, c.Fame.ToString(), 13, 0xFFC978, true, Ui.Soft); Menu.Text(x + CardW - 21, y + 28, maxed + "/8", 15, full ? 0xFFC978 : Ui.Ink, true, Ui.Soft); Menu.Text(x + CardW - 21, y + 46, "maxed", 11, Ui.Mute, false, Ui.Soft);
            if (full) Menu.Text(x + CardW - 21, y + 62, c.SkillPoints + "/82", 12, c.SkillPoints >= 82 ? 0xC98BFFu : Ui.Mute, true, Ui.Soft); for (int i = 0; i < 5; i++) Menu.Star(x + 47 + i * 12.5f, y + 112, best < FameUtil.Stars[i] ? 0x3A4352 : Ui.AccentLight, .95f, false);
        }
        /// <summary>A figure 58 units high on a pool of light.</summary>
        internal static void Stage(Skin skin, float mid, float y, int tex1, int tex2, Color? tint)
        {
            if (!Ui.Repaint || skin == null || Menu.Sprites == null) return; Ui.Glow(new Rect(mid - 20, y - 14, 40, 36), 18, 26, 0xFFB56B, .26f, true); Ui.Glow(new Rect(mid - 17, y + 29, 34, 2), 1, 13, 0xFFD9A8, .34f, true);
            if (Ui.Modern && Ui.Repaint && Hud.Portraits.Draw(skin.File, skin.Index, mid, y, 72, tint)) return; Ui.IconWhole(Menu.Sprites.Character(skin.File, skin.Index, 0, CharAction.Stand, 0, tex1, tex2), mid, y, 58, Look.Normal, tint);
        }
        private bool Small(string art, float x, float y, string title, string text)
        {
            bool click = Ui.Click(new Rect(x, y, 22, 22), out bool over, out _); Ui.Slice(art, x, y, 0, 0, over ? Look.Hover : Look.Normal);
            if (over) { overSmall = true; Menu.Tip(title, text); } if (click) Ui.ClickSound(); return click;
        }

        /// <summary>CreateNewCharacterRect: the shape of a class picked at random.</summary>
        private void Empty(int slot, float x, float y)
        {
            while (shades.Count <= slot) shades.Add(random.Next(Classes.Classes.Count));
            Card(x, y, "New Character"); var c = Classes.Classes[shades[slot]]; var skin = Classes.SkinOf(c.Type, 0); var z = Menu.CharacterSize(skin, 100);
            if (Ui.Modern) Stage(skin, x + CardW / 2, y + 66, 0, 0, new Color(.03f, .04f, .06f, .8f)); else Menu.Character(skin, x + (int)(CardW / 4 + z.x / 4 - 1), y + (int)((CardH + 4) / 2) - z.y + 5, 100, 0, 0, new Color(0, 0, 0, .5f));
            if (Ui.SliceButton("generic_green_button", x + 16, y + 133, 123, "Create")) Flow.Classes();
        }

        /// <summary>BuyCharacterRect.</summary>
        private void ForSale(float x, float y)
        {
            Card(x, y, "Additional Slot", true); float cx = x + (int)(CardW / 2 - 19.5f), cy = y + (int)((CardH + 4) / 2) - 39 + 5;
            if (Ui.Modern) { Ui.Panel(new Rect(cx - 4, cy - 14, 46, 46), 23, 0x2A3342, .8f, 0x10141C, .85f, Ui.AccentLight, .5f, 1.4f); Ui.Glyph("plus", cx + 19, cy + 9, 24, Ui.AccentLight); }
            else { Ui.Round(new Rect(cx - .5f, cy - .5f, 39, 39), 39, 0x463E41); Ui.Round(new Rect(cx + .5f, cy + .5f, 37, 37), 37, 0x3B3536); Ui.Fill(new Rect(cx + 11, cy + 17, 16, 4), 0x1F1F1F); Ui.Fill(new Rect(cx + 17, cy + 11, 4, 16), 0x1F1F1F); }
            Menu.Text(x + CardW / 2, y + 109, "Next: " + (Model.MaxChars + 1), 15, Menu.White, false, Menu.Shadow8);
            bool click = Ui.SliceButton("generic_gray_button", x + 16, y + 133, 123, Model.SlotPrice.ToString(), 20, Menu.White, null, false);
            if (Model.SlotCostsFame) Menu.FameIcon(x + 95 - 10, y + 140 - 10); else Ui.Icon(Ui.Sheet("lofiObj3", 225), x + 95 - 10, y + 140 - 10, 60);
            if (click) BuySlot();
        }

        /// <summary>BuyCharacterSlotCommand.</summary>
        private void BuySlot()
        {
            if (Account == null) return;
            if (!Account.LoggedIn) { Dialogs?.Ask("Not Registered", "In order to have more than one character slot, you must be a registered user.", "Register", "Cancel", () => Dialogs.Show(new LoginFrame())); return; }
            if (Model.SlotFunds < Model.SlotPrice) { Dialogs?.Message("Not Enough " + (Model.SlotCostsFame ? "Fame" : "Gold"), "Insufficient funds when trying to buy a slot.", "Close"); return; }
            Dialogs?.Progress("Buying Character Slot...");
            Account.Request("/account/purchaseCharSlot", null, 2, true, (ok, body) =>
            {
                if (!ok) { Dialogs?.Progress(null); Dialogs?.Error("Unable to complete character slot purchase"); return; }
                Account.Refresh(_ => Dialogs?.Progress(null)); // the next slot's price comes with it
            });
        }

        /// <summary>ConfirmDeleteCharacterDialog and DeleteCharacterCommand.</summary>
        private void AskDelete(SavedChar c, ClassInfo info) => Dialogs?.Ask("Verify Deletion", $"Are you really sure you want to delete {Model.Name} the {info?.Id}?", "Delete", "Cancel", () =>
        {
            Dialogs.Progress("Deleting Character...");
            Account.Request("/char/delete", new Dictionary<string, string> { ["charId"] = c.Id.ToString(), ["reason"] = "1" }, 2, true, (ok, body) =>
            {
                Dialogs.Progress(null);
                if (ok) { if (c.Xml.Parent != null) c.Xml.Remove(); System.Read(); } else Dialogs.Error("Unable to delete character");
            });
        });

        /// <summary>FavoriteCharacterCommand.</summary>
        private void Favorite(SavedChar c)
        {
            Dialogs?.Progress("Setting character favorite...");
            Account?.Request("/char/favorite", new Dictionary<string, string> { ["charId"] = c.Id.ToString() }, 2, true, (ok, body) =>
            { if (ok) Account.Refresh(_ => Dialogs?.Progress(null)); else { Dialogs?.Progress(null); Dialogs?.Error("Unable to favorite character"); } });
        }

        // ---- graveyard (GraveyardView, GraveyardLine)

        private void AskGraveyard()
        {
            graves = null; graveError = null; graveBar.Pos = 0; if (asking || Account == null) return;
            asking = true;
            Account.Request("/fame/getGraveyard", new Dictionary<string, string> { ["accountId"] = Model.AccountId.ToString() }, 0, false, (ok, body) =>
            {
                asking = false; if (!ok) { graveError = "Unable to load graveyard."; return; }
                var x = ScreensSystem.Parse(body); if (x == null) { graveError = "Invalid graveyard response."; return; }
                graves = NewsItem.ParseAll(x).Where(g => g.IsDeath).ToList(); if (graves.Count == 0) graveError = "No graveyard entries found.";
            });
        }

        private void DrawGraves()
        {
            float window = Menu.H - 210, left = Menu.Mid - 378;
            if (graveError != null) { Menu.Text(Menu.Mid, Top + (window - 26) / 2, graveError, 18, Menu.Grey, true, null); return; }
            if (graves == null) { Menu.Text(Menu.Mid, Top + (window - 31) / 2, "Loading...", 22, Menu.Grey, true, null); return; }
            float content = graves.Count * 57 - 5; if (content > window) graveBar.Draw(left + 758, Top, 16, window, window, content, new Rect(0, Top, Menu.W, window)); else graveBar.Pos = 0;
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            using (Ui.Clip(new Rect(left, Top, 756, window)))
                for (int i = 0; i < graves.Count; i++)
                {
                    var g = graves[i]; float x = left + 163, y = Top + i * 57 - graveBar.Offset(window, content); if (y < Top - 57 || y > Top + window) continue;
                    bool click = Ui.Click(new Rect(x + 12, y - 5, 418, 52), out bool over, out _); uint color = over ? 0xFFC800 : Menu.Grey;
                    Menu.FameIcon(x + 12, y - 5, 80); Ui.Text(x + 73, y, g.Title, 18, color, false, Menu.Shadow8); Ui.Text(x + 73, y + 24, g.Tagline, 14, color, false, Menu.Shadow8);
                    Menu.TextTo(x + 430, y, g.Age(now), 16, color, false, Menu.Shadow8); Menu.TextTo(x + 430, y + 24, "ID: " + g.CharId, 14, color, false, Menu.Shadow8);
                    if (click) Flow.ShowFame(Model.AccountId, g.CharId);
                }
        }
    }

    /// <summary>MyPlayerToolTip and ClassToolTip.</summary>
    internal static class CharacterTip
    {
        private static readonly string[] names = { "ATT", "DEF", "SPD", "DEX", "VIT", "WIS" }; private static readonly int[] order = { 2, 3, 4, 5, 6, 7 }; // indices into SavedChar.Stats

        public static void Show(AccountModel m, ClassInfo info, Skin skin, SavedChar c)
        {
            if (!Ui.Repaint || info == null) return;
            bool pack = X.Int(c.Xml, "HasBackpack") == 1; float grids = pack ? 368 : 276, below = grids + 8; int next = FameUtil.NextStar(m.BestFame(info.Type), 0);
            string quests = Quests(m, info), goal = next > 0 ? Goal(next, info) : null; float qh = Ui.Metrics(quests, 14).y;
            Menu.Tip(196, below + qh + (goal != null ? Ui.Metrics(goal, 13).y : 0), r =>
            {
                float x = r.x, y = r.y; Menu.Character(skin, x + 2, y + 4, skin != null && skin.Is16 ? 25 : 50, c.Tex1, c.Tex2);
                Ui.Text(x + 32, y + 6, $"<b>{m.Name}</b> ({info.Id} {c.Level})<br/><b>AccID: {m.AccountId} Fame: {m.Fame}</b>", 13, m.NameChosen ? 0xFCDF00 : Menu.Grey, false, Ui.Shadow, Align.Left, 0, false, true);
                Bar(x + 6, y + 42, "HP", X.Int(c.Xml, "HitPoints"), c.Stats[0], 0xE03434); Bar(x + 6, y + 64, "MP", X.Int(c.Xml, "MagicPoints"), c.Stats[1], 0x6084E0);
                for (int i = 0; i < 6; i++)
                {
                    int have = c.Stats[order[i]], max = info.Max[order[i]]; float sx = x + 6 + 40 + i % 2 * 94, sy = y + 85 + i / 2 * 15;
                    Menu.TextTo(sx, sy, names[i] + " -", 13, Menu.Grey, false, Ui.Shadow); Ui.Text(sx, sy, have >= max ? have.ToString() : $"{have}|{max - have} ", 13, have >= max ? 0xFCDF00 : have <= 0 && i != 1 ? 0xFF3838 : Menu.Grey, true, Ui.Shadow);
                }
                Menu.Worn(x + 8, y + 136, c.Equipment, info.SlotTypes); Menu.Bag(x + 8, y + 184, c.Equipment, 4); if (pack) Menu.Bag(x + 8, y + 276, c.Equipment, 12);
                Menu.Break(x + 7, y + below - 7, 175); Lines(x + 6, y + below - 3, quests, 14, Menu.Green); if (goal != null) Lines(x + 8, y + below - 3 + qh - 2, goal, 13, Menu.Orange);
            });
        }

        public static void Show(AccountModel m, ClassInfo info, Skin look)
        {
            if (!Ui.Repaint) return;
            bool locked = !m.Unlocked(info); int next = FameUtil.NextStar(m.BestFame(info.Type), 0);
            string more = locked ? string.Join("\n", info.Unlocks.Where(u => m.BestLevel(u.type) < u.level).Select(u => $"Reach Level {u.level} with {u.id}")) : Quests(m, info), goal = locked || next <= 0 ? null : Goal(next, info);
            float dh = Ui.Metrics(info.Description, 13, false, 174).y, line = 40 + dh + 4, first = locked ? 18 : 0, mh = Ui.Metrics(more, locked ? 13 : 14).y;
            Menu.Tip(188, line + 4 + first + mh + (goal != null ? Ui.Metrics(goal, 13).y - 2 : 0), r =>
            {
                Menu.Character(look, r.x + 2, r.y + 2, 50, 0, 0, locked ? new Color(0, 0, 0, .5f) : (Color?)null); Ui.Text(r.x + 32, r.y + 6, info.Id, 13, Menu.Grey, true, Ui.Shadow);
                Ui.Text(r.x + 8, r.y + 40, info.Description, 13, Menu.Grey, false, Ui.Shadow, Align.Left, 174, true); Menu.Break(r.x + 6, r.y + line, r.width - 10);
                if (locked) Ui.Text(r.x + 8, r.y + line + 2, "To Unlock:", 13, Menu.Grey, true, Ui.Shadow);
                Lines(r.x + (locked ? 12 : 8), r.y + line + 2 + first, more, locked ? 13 : 14, locked ? Menu.Orange : Menu.Green); if (goal != null) Lines(r.x + 8, r.y + line + 2 + first + mh - 2, goal, 13, Menu.Orange);
            });
        }

        private static string Quests(AccountModel m, ClassInfo c) => $"{FameUtil.NumStars(m.BestFame(c.Type))} of 5 Class Quests Completed\nBest Level Achieved: {m.BestLevel(c.Type)}\nBest Fame Achieved: {m.BestFame(c.Type)}";
        private static string Goal(int next, ClassInfo c) => $"Next Goal: Earn {next} Fame\n  with a {c.Id}";
        private static void Lines(float x, float y, string text, float size, uint color) => Ui.Text(x, y, text, size, color, false, Ui.Shadow);
        /// <summary>StatusBar, 176 x 16.</summary>
        private static void Bar(float x, float y, string name, int value, int max, uint color)
        {
            if (Ui.Modern) { StatusBar.Draw(x, y, value, max, 0, color, name, always: true); return; }
            Ui.Fill(new Rect(x, y, 176, 16), Menu.Line); Ui.Fill(new Rect(x, y, max > 0 ? 176 * Mathf.Clamp01((float)value / max) : 176, 16), color);
            string t = value + "/" + max; var m = Ui.Metrics(t, 14, true); Ui.Text(x, y + (16 - m.y) / 2, name, 14, Menu.White, true, Ui.Shadow); Ui.Text(x + (176 - m.x) / 2, y + (16 - m.y) / 2, t, 14, Menu.White, true, Ui.Shadow);
        }
    }

    /// <summary>NewCharacterScreen (the classes), then CharacterSkinView (the class chosen and its skins).</summary>
    internal sealed class NewCharacterScreen : MenuScreen
    {
        private const float Item = 65; private float scroll, grab; private bool dragging;
        private Skin focus; private int focusSince; private List<Skin> skins;

        public override void Entered() { scroll = 0; dragging = false; focus = null; skins = Flow.ChoosingSkin ? Classes.Skins(Classes.SelectedClass).Where(s => !s.Hidden).ToList() : null; }
        public override void Draw(int age) { if (Flow.ChoosingSkin) DrawSkins(); else DrawClasses(); }

        // ---- classes

        private void DrawClasses()
        {
            if (Ui.Modern) { ClassesModern(); return; }
            Menu.Base(); System.Header("Classes", 17); Menu.Credits(Menu.W, 32, Model.Credits, Model.Fame); Menu.Rule();
            float left = Menu.Mid - 319.75f; int n = 0; // the first box is at -10 in its container
            foreach (var c in Classes.Classes)
            {
                if (Model.Unavailable(c)) continue;
                Box(c, left + n % 5 * 129, 129 + n / 5 * 129); n++;
            }
            if (Menu.GreenButton(Menu.Mid - 50, Menu.H - 83, "Done")) Flow.BackFromClasses();
        }

        private ClassInfo looked; private bool Wide => Menu.W >= 960; private const float GridX = 28, GridY = 104;
        /// <summary>All classes in a small grid; the one under the mouse stands beside it, large, with what it does.</summary>
        private void ClassesModern()
        {
            HeroStage.Ground(); if (looked == null) looked = Classes.Class(Classes.SelectedClass); float gw = Wide ? 88 : 76, gh = Mathf.Min(94, (Menu.H - GridY - 100) / 4 - 6), grid = 4 * (gw + 6) - 6, heroX = Wide ? (GridX + grid + Menu.W - 264) / 2 : (GridX + grid + Menu.W) / 2, foot = Menu.H - 116; bool open = looked != null && Model.Unlocked(looked);
            if (looked != null) { HeroStage.Draw(looked, Classes.SkinOf(looked.Type, 0), 0, 0, HeroStage.Show(looked), heroX, foot, foot - 74, !open); if (Wide) About(looked, open, new Rect(Menu.W - 28 - 236, 112, 236, 0)); } System.Header("Classes", 17); Menu.Credits(Ui.Modern ? Menu.W - 10 : Menu.W, 66, Model.Credits, Model.Fame); int n = 0;
            foreach (var c in Classes.Classes)
            {
                if (Model.Unavailable(c)) continue; var r = new Rect(GridX + n % 4 * (gw + 6), GridY + n / 4 * (gh + 6), gw, gh); n++; bool own = Model.Unlocked(c), click = Ui.Click(r, out bool over, out _); if (over) looked = c; if (over && !Wide) CharacterTip.Show(Model, c, Classes.SkinOf(c.Type, 0));
                if (Ui.Repaint) { bool on = looked == c; float lit = Ui.Ease(Ui.IdOf(r, 57), on); if (lit > .01f) Ui.Glow(r, 6, 8, Ui.Accent, .35f * lit); Ui.Tile(r, 6, lit, on ? Ui.AccentLight : Ui.Edge); var look = Classes.SkinOf(c.Type, 0); var tint = own ? (Color?)null : new Color(.05f, .06f, .08f, .9f); if (look == null || !Portraits.Draw(look.File, look.Index, r.center.x, r.y + 30, 50, tint)) CharactersScreen.Stage(look, r.center.x, r.y + 30, 0, 0, tint); if (!own) Ui.Glyph("lock", r.center.x, r.y + 31, 20, Ui.Mute); Menu.Text(r.center.x, r.y + 56, c.Id, Ui.Fit(c.Id, 13, gw - 6), own ? Ui.Ink : Ui.Faint, true, Ui.Soft); if (own) HeroStage.Stars(r.center.x, r.y + 76, FameUtil.NumStars(Model.BestFame(c.Type)), .75f); }
                if (click && own) { Ui.ClickSound(); Classes.Select(c.Type, 0); Flow.ClassChosen(); }
            }
            if (Menu.GreyButton(Menu.Mid - 116, Menu.H - 82, "Back")) Flow.BackFromClasses(); if (Menu.GreenButton(Menu.Mid + 12, Menu.H - 83, "Choose", 104, open) && open) { Classes.Select(looked.Type, 0); Flow.ClassChosen(); }
        }

        /// <summary>A class in words: what it does, what we did with it, or what it takes to have it.</summary>
        private void About(ClassInfo c, bool open, Rect r, Skin skin = null)
        {
            if (!Ui.Repaint) return; float w = r.width - 28, x = r.x + 14, dh = Ui.Measure(c.Description, 13.5f, false, w).y; int best = Model.BestFame(c.Type), next = FameUtil.NextStar(best, 0); var unlock = open ? null : string.Join("\n", c.Unlocks.Where(u => Model.BestLevel(u.type) < u.level).Select(u => $"Reach level {u.level} with {u.id}")); float uh = unlock == null ? 0 : Ui.Measure(unlock, 13, false, w).y + 24; string goal = open && next > 0 ? $"Next goal: earn {next} fame with a {c.Id}" : null; float goalH = goal == null ? 0 : Ui.Measure(goal, 12.5f, false, w).y + 8;
            r.height = (skin != null ? 60 : 42) + dh + 24 + (open ? 78 : uh) + goalH; Ui.Card(r, 11); float y = r.y + 10; Ui.Caps(r.x, y, c.Id, 19, Ui.Ink, Align.Center, r.width, .14f); y += 26; if (skin != null) { Ui.Text(r.x, y, skin.Name, 13, 0xE9C08A, false, Ui.Soft, Align.Center, r.width); y += 18; } Ui.Hair(x, y + 4, w); y += 10; Ui.Text(x - 2, y, c.Description, 13.5f, 0xD5DBE6, false, Ui.Soft, Align.Center, w + 4, true); y += dh + 12; Ui.Hair(x, y, w); y += 8;
            if (!open) { Ui.Text(x, y, "To unlock", 13, Ui.Bad, true, Ui.Soft); Ui.Text(x, y + 18, unlock, 13, Ui.Mute, false, Ui.Soft, Align.Left, w, true); return; }
            void Line(string a, string b, uint ink) { Ui.Text(x - 2, y, a, 13, Ui.Mute, false, Ui.Soft); Ui.Text(x, y - 1, b, 14, ink, true, Ui.Soft, Align.Right, w); y += 23; }
            Ui.Text(x - 2, y, "Class quests", 13, Ui.Mute, false, Ui.Soft); HeroStage.Stars(r.xMax - 14 - 35, y + 4, FameUtil.NumStars(best)); y += 23; Line("Highest level", Model.BestLevel(c.Type).ToString(), Ui.Ink); Line("Most fame", best.ToString(), 0xFFC978); if (goal != null) Ui.Text(x, y, goal, 12.5f, 0xE9C08A, false, Ui.Soft, Align.Center, w, true);
        }

        /// <summary>CharacterBox.</summary>
        private void Box(ClassInfo c, float x, float y)
        {
            bool open = Model.Unlocked(c), click = Ui.Click(new Rect(x - 2, y - 2, 104, 104), out bool over, out _); var look = Classes.SkinOf(c.Type, 0); bool lit = open && over;
            uint Lit(uint rgb) => lit ? Mul(rgb, 1.2f) : rgb;
            if (Ui.Modern)
            {
                if (Ui.Repaint)
                {
                    var r = new Rect(x - 8, y - 8, 116, 118); float on = Ui.Ease(Ui.IdOf(r, 52), lit); Ui.Card(r, 11, false, on > .5f ? Ui.AccentLight : Ui.Edge, .22f + .45f * on); if (on > .01f) Ui.Glow(r, 11, 12, Ui.Accent, .4f * on);
                    CharactersScreen.Stage(look, x + 50, y + 32 - 2 * on, 0, 0, open ? (Color?)null : new Color(.03f, .04f, .06f, .85f)); if (!open) Ui.Glyph("lock", x + 50, y + 34, 24, Ui.Mute); Menu.Text(x + 50, y + 66, c.Id, 14.5f, open ? Ui.Ink : Ui.Faint, true, Ui.Soft);
                    int stars = FameUtil.NumStars(Model.BestFame(c.Type)); if (open) for (int i = 0; i < 5; i++) Menu.Star(x + 20.5f + i * 12.5f, y + 89, i < stars ? Ui.AccentLight : 0x3A4352, .9f, false); else Menu.Text(x + 50, y + 85, "Locked", 12, Ui.Bad, true, Ui.Soft);
                }
                if (over) CharacterTip.Show(Model, c, look); if (click && open) { Classes.Select(c.Type, 0); Flow.ClassChosen(); } return;
            }
            Ui.Cut(new Rect(x - 1.75f, y - 1.75f, 103.5f, 103.5f), 7, Lit(0x4B4E4B)); Ui.Cut(new Rect(x + 1.75f, y + 1.75f, 96.5f, 96.5f), 5, Lit(0x1E1E1E));
            if (Ui.Repaint && Menu.Sprites != null)
            {
                // the AIR class can swing its weapon, but never starts to: nothing adds its onEnterFrame
                var s = Menu.Sprites.Character(look.File, look.Index, Mathf.PI / 2, CharAction.Stand, 0, 0, 0);
                Ui.Icon(s, x + 50 - Ui.IconSize(s, 100, false).x / 2, y, 100, 0, Look.Normal, open ? new Color(.75f, .75f, .75f) : new Color(0, 0, 0, .5f)); // SavedCharacter.dimCT, notAvailableCT
            }
            if (open) { int stars = FameUtil.NumStars(Model.BestFame(c.Type)); for (int i = 0; i < 5; i++) Menu.Star(x + 20 + i * 12, y + 56, Lit(i < stars ? 0xCCCCCCu : 0x333333)); }
            else { Ui.Icon(Ui.Sheet("lofiInterface2", 5), x + 4 - 12, y + 8 - 12, 40, 0, Look.Normal, null, false); Menu.Text(x + 50, y + 58, "Locked", 14, 0xFF0000, true, Menu.Shadow4); }
            Menu.Text(x + 50, y + (open ? 70 : 78), c.Id, 14, Menu.White, true, Menu.Shadow4);
            if (over) CharacterTip.Show(Model, c, look);
            if (click && open) { Classes.Select(c.Type, 0); Flow.ClassChosen(); }
        }
        private static uint Mul(uint rgb, float k) => (uint)Mathf.Min(255, (rgb >> 16) * k) << 16 | (uint)Mathf.Min(255, (rgb >> 8 & 255) * k) << 8 | (uint)Mathf.Min(255, (rgb & 255) * k);

        // ---- skins

        private void DrawSkins()
        {
            var c = Classes.Class(Classes.SelectedClass); if (c == null) { Flow.Classes(); return; } bool modern = Ui.Modern;
            if (modern) { HeroStage.Ground(); var s = focus ?? Classes.SkinOf(c.Type, Classes.SelectedSkin); float foot = Menu.H - 116; HeroStage.Draw(c, s, 0, 0, HeroStage.Show(c), Wide ? (444 + Menu.W - 264) / 2 : (444 + Menu.W) / 2, foot, foot - 74); if (Wide) About(c, true, new Rect(Menu.W - 28 - 236, 112, 236, 0), s); } else Menu.Base();
            System.Header("Skins", 17); Menu.Credits(modern ? Menu.W - 10 : Menu.W, modern ? 66 : 32, Model.Credits, Model.Fame); if (!modern) Menu.Rule();
            Skin under = null; float x = modern ? 18 : Menu.Mid - 45, y = 110, window = 410 + Menu.H - 620, content = skins.Count * Item - 5; if (!Ui.Modern) Ui.Fill(new Rect(x - 5, y - 10, 2, window + 16), Menu.Line);
            if (content > window) Scroll(x + 422, y, window, content); else scroll = 0;
            using (Ui.Clip(new Rect(x, y, 422, window)))
                for (int i = 0; i < skins.Count; i++) { float iy = y + i * Item - Mathf.Round(scroll * (content - window)); if (iy + 60 > y && iy < y + window) Row(skins[i], x, iy, ref under, new Rect(x, y, 422, window)); }
            if (modern) { if (Ui.Repaint) { var want = under ?? Classes.SkinOf(c.Type, Classes.SelectedSkin); if (focus == null) focus = want; if (want == focus) focusSince = Ctx.Now; else if (Ctx.Now - focusSince >= 120) focus = want; } }
            else Details(c, under ?? Classes.SkinOf(c.Type, Classes.SelectedSkin), Mathf.Round(Menu.Mid - 400), y);

            if (Menu.GreyButton(Menu.Mid - 308.5f, Menu.H - 81, "Back")) // 91.5 on the 800 wide stage
                { Flow.BackFromClasses(); return; }
            // CharacterSkinMediator listens to Play only while a slot is free
            if (Menu.GreenButton(Menu.Mid - 50, Menu.H - 82.5f, "Play") && Model.FreeSlots > 0) { if (HasServers) { System.PlayedChar = -1; System.Session.CreateCharacter(Classes.SelectedClass, Classes.SelectedSkin); } else NoServers(); }
        }

        /// <summary>CharacterSkinListItem.</summary>
        private void Row(Skin s, float x, float y, ref Skin under, Rect window)
        {
            if (Ui.Modern) { if (Ui.Repaint) { var t0 = new Rect(x + 4, y + 2, 409, 56); Ui.Tile(t0, 8, Ui.Ease(Ui.IdOf(t0, 53), Ui.Over(t0) && Ui.Over(window)), Classes.SelectedSkin == s.Id ? Ui.AccentLight : Ui.Edge); } }
            else { Ui.Cut(new Rect(x + 4 - 1.75f, y + 2 - 1.75f, 412.5f, 59.5f), 7, 0x484848); Ui.Cut(new Rect(x + 4 + 1.75f, y + 2 + 1.75f, 409 - 3.5f, 52.5f), 5, 0x1F1F1F); }
            Menu.Character(s, x + 8, y + 4, s.Is16 ? 50 : 100); Ui.Text(x + 75, y + 15, s.Name, 18, Menu.White, true, Menu.Shadow8);
            var r = new Rect(x, y, 420, 60); if (Ui.Over(r)) under = s;
            switch (s.State)
            {
                case SkinState.Owned:
                    var b = new Rect(x + 372, y + 16, 28, 28); if (Ui.Modern) Ui.Radio(b.center.x, b.center.y, Classes.SelectedSkin == s.Id); else Ui.CutFrame(new Rect(b.x - 1, b.y - 1, 30, 30), 4, 2, 0xFFFFFF); if (Classes.SelectedSkin == s.Id && !Ui.Modern) Ui.Cut(new Rect(b.x + 4, b.y + 4, 20, 20), 2, 0xFFFFFF);
                    if (Ui.Click(r)) Classes.SelectedSkin = s.Id;
                    break;
                case SkinState.Purchasable:
                    // LegacyBuyButton: "Buy for", price, coin, 120 wide
                    string t = "Buy for " + s.Cost; var m = Ui.Measure(t, 16, true); var buy = new Rect(x + 284, y + 30 - (m.y + 8) / 2, 120, m.y + 8); bool click = Ui.Click(buy, out bool over, out _);
                    Ui.Plate(buy, over); float tx = buy.x + (120 - 20 - m.x - 5) / 2; Ui.Text(tx, buy.y + 1, t, 16, 0x363636, true); Ui.Icon(Ui.Sheet("lofiObj3", 225), tx + m.x + 5 - 10, y + 20 - 10, 40);
                    if (click) Buy(s);
                    break;
                default:
                    string why = s.State == SkinState.Purchasing ? "Purchasing..." : "Unlock at Level " + s.UnlockLevel; var w = Ui.Metrics(why, 14); Ui.Text(x + 405 - w.x, y + 30 - w.y / 2, why, 14, Menu.White);
                    if (s.State == SkinState.Locked) Ui.Icon(Ui.Sheet("lofiInterface2", 5), x + 405 - w.x - 21 - 12, y + 26 - 12, 40, 0, Look.Normal, null, false);
                    break;
            }
        }

        /// <summary>BuyCharacterSkinCommand and BuySkinTask.</summary>
        private void Buy(Skin s)
        {
            Ui.ClickSound(); if (Account == null) return;
            if (Model.Credits < s.Cost) { Dialogs?.Message("Not Enough Gold", "You do not have enough Gold for this item.", "Cancel"); return; }
            var model = Model; int type = Classes.SelectedClass; s.State = SkinState.Purchasing; model.Credits -= s.Cost;
            Account.Request("/account/purchaseSkin", new Dictionary<string, string> { ["skinType"] = s.Id.ToString() }, 0, true, (ok, body) =>
            {
                if (ok) { s.State = SkinState.Owned; if (Classes.SelectedClass == type) Classes.SelectedSkin = s.Id; Account.Invalidate(); return; }
                Dialogs?.Error(AccountRules.ErrorText(body)); s.State = SkinState.Purchasable; model.Credits += s.Cost;
            });
        }

        /// <summary>VerticalScrollbar: a plain groove and bar, 20 wide.</summary>
        private void Scroll(float x, float y, float window, float content)
        {
            var e = Event.current; float size = Mathf.Max(20, (int)(window * window / content)), room = window - size; var knob = new Rect(x, y + room * scroll, 20, size); var groove = new Rect(x, y, 20, window);
            if (e.type == EventType.MouseDown && e.button == 0 && Ui.Over(groove)) { if (Ui.Over(knob)) { dragging = true; grab = Ui.Mouse.y - knob.y; } else scroll = Mathf.Clamp01((Ui.Mouse.y - y - size / 2) / room); e.Use(); }
            else if (e.type == EventType.MouseUp) dragging = false;
            else if (e.type == EventType.MouseDrag && dragging) { scroll = Mathf.Clamp01((Ui.Mouse.y - grab - y) / room); e.Use(); }
            else if (e.type == EventType.ScrollWheel && Ui.Over(new Rect(x - 422, y, 442, window))) { scroll = Mathf.Clamp01(scroll + Mathf.Sign(e.delta.y) * Item / (content - window)); e.Use(); }
            if (Ui.Modern) { Ui.Panel(new Rect(x + 6, y, 8, window), 4, 0x05070A, .6f, 0x05070A, .6f); bool on = Ui.Over(knob) || dragging; Ui.Panel(new Rect(x + 6, knob.y, 8, size), 4, on ? Ui.AccentLight : 0x8793A8, 1, on ? Ui.Accent : 0x5F6A7F, 1); return; }
            Ui.Cut(groove, 4, Menu.Line); Ui.Cut(knob, 4, Ui.Over(knob) || dragging ? 0xFFDC85u : 0xCCCCCC);
        }

        /// <summary>ClassDetailView, 344 wide. The skin under the mouse takes over after a quarter second.</summary>
        private void Details(ClassInfo c, Skin s, float x, float y)
        {
            if (!Ui.Repaint) return;
            if (focus == null) focus = s; if (s == focus) focusSince = Ctx.Now; else if (Ctx.Now - focusSince >= 250) { focus = s; focusSince = Ctx.Now; }
            var fx = Menu.Shadow8; float mid = x + 172; if (Ui.Modern) { Ui.Card(new Rect(x + 34, y - 6, 276, Mathf.Min(410, Menu.H - 212)), 12); Ui.Glow(new Rect(mid - 34, y + 30, 68, 40), 20, 40, 0xFFB56B, .28f, true); Ui.Glow(new Rect(mid - 26, y + 96, 52, 2), 1, 18, 0xFFD9A8, .4f, true); }
            Menu.Walking(focus, x + 120, y, focus.Is16 ? 100 : 200);
            Menu.Text(mid, y + 110, c.Id, 20, Menu.White, true, fx); float ty = y + 110 + Ui.Measure(c.Id, 20, true).y + 5;
            Ui.Text(mid - 94, ty, c.Description, 14, Menu.White, false, fx, Align.Center, 188, true); ty += Ui.Measure(c.Description, 14, false, 188).y + 20;
            int best = Model.BestFame(c.Type), stars = FameUtil.NumStars(best); float right = x + 205, value = x + 223, step = Ui.Metrics("X", 14, true).y + 5;
            Menu.TextTo(right, ty, "Class Quests Completed", 14, Menu.White, true, fx); Ui.Round(new Rect(value, ty, 68, 20), 15, 0x252525); for (int i = 0; i < 5; i++) Menu.Star(value + 4 + i * 12, ty + 4, i < stars ? Menu.White : 0x838383, 1, false); ty += step;
            Menu.TextTo(right, ty, "Highest Level Achieved", 14, Menu.White, true, fx); Ui.Text(value, ty, Model.BestLevel(c.Type).ToString(), 16, Menu.White, true, fx); ty += step;
            Menu.TextTo(right, ty, "Most Fame Achieved", 14, Menu.White, true, fx); Ui.Text(value, ty, best.ToString(), 16, 0xEACC6C, true, fx); Menu.FameIcon(value + Ui.Measure(best.ToString(), 16, true).x - 3, ty - 7); ty += step + 12;
            int next = FameUtil.NextStar(best, 0); if (next < 0) return;
            Menu.Text(mid, ty, "Next Goal:", 14, Menu.White, true, fx); Menu.Text(mid, ty + step - 5, $"Earn {next} Fame with a {c.Id}", 14, Menu.White, false, fx);
        }
    }
}
