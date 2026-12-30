using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>One of the big windows a vendor opens (AIR: a Sprite in gs_.forceScaledLayer or a dialog). Only one is open at a time.</summary>
    internal abstract class VendorWindow
    {
        internal VendorSystem Owner; internal float OpenedAt;
        protected static GameContext Ctx => GameApp.Context;
        /// <summary>mui_.setEnablePlayerInput(false) and setEnableHotKeysInput(false) while open. The skin and name dialogs do not do that.</summary>
        public virtual bool StopsInput => true;
        /// <summary>What of the stage the window covers, for clicks and tooltips below it.</summary>
        public virtual bool Covers(Vector2 stage) => true;
        /// <summary>Every OnGUI event. w is the stage's width; the height is 600.</summary>
        public abstract void Draw(float w);
        protected void Close() => Owner.Close();

        protected static readonly Fx Wide = Fx.Shadow(0, 0, 0, 1, 8);
        /// <summary>DefaultLabelFormat.defaultModalTitle on a SliceScalingButton.</summary>
        protected static bool Button(string art, string label, float x, float y, float width, float size = 19, bool enabled = true, Fx fx = null) => Ui.SliceButton(art, x, y, width, label, size, 0xFFFFFF, fx ?? Ui.Label1, true, enabled);
        /// <summary>A SliceScalingButton with mouseEnabled false: no hover, and its colours as they are.</summary>
        protected static void DeadButton(string art, string label, float x, float y, float width, float size)
        {
            Ui.Slice(art, x, y, width); var m = Ui.Measure(label, size, true); Ui.Text(x + (width - m.x - 4) / 2, y + (Ui.SliceSize(art).y - m.y) / 2 - 2, label, size, 0xFFFFFF, true, Ui.Label1);
        }
        /// <summary>A sheet picture with its black outline, w x h around cx, cy, at any size (Ui.Icon rounds to its percent sizes).</summary>
        protected static void Stretched(SpriteRef s, float cx, float cy, float w, float h, float alpha = 1)
        {
            if (!Ui.Repaint || !s.Valid) return;
            var r = new Rect(cx - w / 2, cy - h / 2, w, h); float sx = w / h;
            using (Alpha(alpha))
            {
                if (alpha == 1 && !Ui.Modern) for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++) if (dx != 0 || dy != 0) Ui.Picture(s, new Rect(r.x + dx * sx, r.y + dy, w, h), Color.black);
                Ui.Picture(s, r);
            }
        }
        protected static void Sound(string name) => Ctx.Get<IAudio>()?.Sfx(name);
        protected static void Say(string title, string text) => Ctx.Get<IDialogs>()?.Message(title, text, "Close");
        protected static void AskFirst(string text, Action yes) => Ctx.Get<IDialogs>()?.Ask("Verification", text, "Yes", "No", yes, yesLeft: true);
        protected static ObjectDef Def(int type) => type <= 0 ? null : Ctx.Get<IGameData>()?.Object(type);
        /// <summary>An EquipmentToolTip while r is under the mouse. True then.</summary>
        protected static bool Tip(Rect r, int type, string data = null)
        {
            if (!GUI.enabled || !Ui.Over(r)) return false;
            if (Ui.Repaint) Ctx.Get<ITooltips>()?.Item(type, string.IsNullOrEmpty(data) ? null : data);
            return true;
        }
        /// <summary>Everything drawn until the end of the using block gets this much more transparent: a Sprite's alpha.</summary>
        protected static Fade Alpha(float a) => new Fade(a);
        /// <summary>
        /// The same for something that lies on one plain colour: draw it solid, then this over it. A Sprite's alpha works on the finished picture;
        /// GUI.color works on each letter and shadow by itself, and then the shadows show through the letters.
        /// </summary>
        protected static void Veil(Rect r, uint behind, float alpha) { if (alpha >= 1) return; if (Ui.Modern) Ui.Panel(r, 8, 0x0D1118, 1 - alpha, 0x0D1118, 1 - alpha); else Ui.Fill(r, behind, 1 - alpha); }
        internal readonly struct Fade : IDisposable
        {
            private readonly Color old; internal Fade(float a) { old = GUI.color; GUI.color = new Color(old.r, old.g, old.b, old.a * a); }
            public void Dispose() => GUI.color = old;
        }
    }

    /// <summary>Shops, the panels of everything that sells or opens a window, those windows, and the packets behind them.</summary>
    [GameSystem(620)]
    public sealed class VendorSystem : GameSystem, IPanelProvider
    {
        private VendorWindow window; private ShopModel shop; private MarketModel market;
        internal VendorWindow Window => window;
        internal MarketModel Market => market;

        protected override void Init()
        {
            Ctx.Provide(this); shop = new ShopModel(Ctx.Send); market = new MarketModel(Ctx.Send, (title, text) => Ctx.Get<IDialogs>()?.Message(title, text, "Close"));
            Ctx.Packets.On<BuyResult>(p =>
            {
                if (shop.Answer(p, out string sender)) Ctx.Get<IDialogs>()?.Message("Purchase Error", p.Message, "Close"); else Ctx.Get<IChat>()?.Line(sender, p.Message);
            });
            // The AIR client's market signals only reach an open tab.
            Ctx.Packets.On<MarketSearchResult>(p => { if (window is MarketWindow w && w.Buying) market.On(p, Fame); });
            Ctx.Packets.On<MarketBuyResult>(p => { if (window is MarketWindow w && w.Buying) market.On(p); });
            Ctx.Packets.On<MarketAddResult>(p => { if (window is MarketWindow w && !w.Buying) market.On(p); });
            Ctx.Packets.On<MarketRemoveResult>(p => { if (window is MarketWindow w && !w.Buying) market.On(p); });
            Ctx.Packets.On<MarketMyOffersResult>(p => { if (window is MarketWindow w && !w.Buying) market.On(p); });
            Ctx.Packets.On<NameResult>(p => (window as NameWindow)?.Answer(p));
        }

        public override void Start() => Ctx.Get<IPanels>()?.Register(this, "Merchant", "GuildMerchant", "ClosedVaultChest", "MarketNPC", "RunemasterNPC", "SkilltreeNPC", "StarforceNPC", "Book", "ReskinVendor", "MoneyChanger", "NameChanger");

        internal int Fame => Ctx.World.Player?.Int(StatType.Fame) ?? 0;

        // ---- windows
        internal void Open(VendorWindow w)
        {
            if (window != null || Ctx.World.Player == null) return;
            window = w; w.Owner = this; w.OpenedAt = Time.realtimeSinceStartup; Ui.Cover(this, w.Covers); Input(!w.StopsInput);
        }
        internal void Close() { if (window == null) return; window = null; Ui.Uncover(this); Input(true); }
        private void Input(bool on) { var i = Ctx.Get<IInput>(); if (i == null) return; i.PlayerEnabled = on; i.HotKeysEnabled = on; if (!on) i.Clear(); }

        public override void EnterWorld() { shop.Reset(); Close(); }
        public override void LeaveWorld() { shop.Reset(); Close(); }

        public override void DrawUi() { if (VendorInput.Painting) Show(); }

        internal void Show()
        {
            if (window == null) return;
            if (Ctx.Screen != Screen.Game || Ctx.World.Player == null) { Close(); return; }
            var color = GUI.color; var w = window;
            GUI.color = new Color(1, 1, 1, Mathf.Clamp01((Time.realtimeSinceStartup - w.OpenedAt) / .2f)); // GTween 0.2 s
            using (Ui.Window(this)) w.Draw(StageUi.Width);
            GUI.color = color;
            var e = Event.current; if ((e.type == EventType.MouseDown || e.type == EventType.ScrollWheel) && w.Covers(e.mousePosition)) e.Use();
        }

        // ---- panels, 188 x 84 (AIR ButtonPanel, SellableObjectPanel, NameChangerPanel)
        private const float W = 188, H = 84;
        public void PanelShown(Entity e, bool shown) { }

        public void Interact(Entity e)
        {
            if (window != null) return;
            switch (e.Def?.Class)
            {
                case "Merchant": case "GuildMerchant": case "ClosedVaultChest": Buy(e); break;
                case "MarketNPC": Open(new MarketWindow(market)); break;
                case "RunemasterNPC": Open(new RuneWindow()); break;
                case "SkilltreeNPC": Open(new SkillTreeWindow()); break;
                case "StarforceNPC": Open(new StarforceWindow()); break;
                case "Book": Open(new BookWindow(e)); break;
                case "ReskinVendor": Open(new SkinWindow()); break;
                // MoneyChanger: the AIR client's "Buy" does nothing. NameChanger has no key, only its button.
            }
        }

        private void Buy(Entity e) { if (Ctx.World.Player != null && Ctx.World.Entities.ContainsKey(e.Id)) shop.Buy(e.Id); }

        public void DrawPanel(Entity e, Rect a)
        {
            switch (e.Def?.Class)
            {
                case "Merchant": case "GuildMerchant": case "ClosedVaultChest": Sellable(e, a); break;
                case "MarketNPC": Plain(e, a, "Auction", "Open"); break;
                case "RunemasterNPC": Plain(e, a, "Rune Master", "Enter"); break;
                case "SkilltreeNPC": Plain(e, a, "Skill Tree", "View"); break;
                case "StarforceNPC": Plain(e, a, "Spaceship", "Enter"); break;
                case "Book": Plain(e, a, "Book: " + BookWindow.Attribute(e, "Name"), "Read"); break;
                case "ReskinVendor": Plain(e, a, "Change Skin", "Choose", 0); break;
                case "MoneyChanger": Plain(e, a, "Buy Realm Gold", "Buy"); break;
                case "NameChanger": Name(e, a); break;
            }
        }

        private static void Title(Rect a, string text, float y) => Ui.Text(a.x, a.y + y, text, 18, 0xFFFFFF, true, Ui.Shadow, Align.Center, W, true);
        private void Plain(Entity e, Rect a, string title, string button, float y = 6)
        {
            Title(a, title, y); var s = Ui.TextButtonSize(button, 16);
            if (Ui.TextButton(a.x + W / 2 - s.x / 2, a.y + H - s.y - 4, 16, button)) Interact(e);
        }

        private void Sellable(Entity e, Rect a)
        {
            var me = Ctx.World.Player; var data = Ctx.Get<IGameData>(); if (me == null || data == null) return;
            bool stand = e.Def.Class == "Merchant", vault = e.Def.Class == "ClosedVaultChest";
            var sold = stand ? data.Object(ShopRules.Merchandise(e)) : vault ? data.Object(ShopRules.VaultChest) : e.Def; if (sold == null) return;
            string name = vault ? ShopRules.VaultChest : sold.Name;
            Ui.Item(sold, a.x - 4, a.y - 8, vault ? 55 : 80);
            string amount = stand ? sold.Xml?.Element("Doses")?.Value ?? sold.Xml?.Element("Quantity")?.Value : null;
            if (amount != null) Ui.Text(a.x + 6, a.y - 3, amount, 12, 0xFFFFFF);
            const float nameWidth = W - 44;
            Ui.Text(a.x + 44, a.y + (Ui.Measure(name, 16, true, nameWidth).y + 4 > 30 ? 0 : 12), name, 16, 0xFFFFFF, true, Ui.Shadow, Align.Center, nameWidth, true);
            switch (ShopRules.Blocked(e, me))
            {
                case ShopRules.Block.Stars: Stars(a, e.Int(StatType.MerchandiseRankReq)); break;
                case ShopRules.Block.GuildRank:
                    string need = ShopRules.GuildRank(ShopRules.GuildRankNeeded(e)) + " Rank Required"; var z = Ui.Measure(need, 16, true);
                    Ui.Text(a.x + (W - z.x - 4) / 2, a.y + H - (z.y + 4) / 2 - 20, need, 16, 0xFF0000, true, Ui.Shadow); break;
                default: if (PriceButton(a, 17, "", ShopRules.Price(e, me.Int(StatType.Rank)), ShopRules.Currency(e), !shop.Waiting)) Buy(e); break;
            }
            if (!Ui.Repaint || window != null || !Ui.Over(a)) return;
            if (stand) Ctx.Get<ITooltips>()?.Item(sold.Type, null); else Ctx.Get<ITooltips>()?.Text(name, vault ? ShopRules.VaultText : e.Def.Xml?.Element("Description")?.Value ?? "");
        }

        private void Name(Entity e, Rect a)
        {
            var me = Ctx.World.Player; if (me == null) return; int stars = e.Int(StatType.RankRequired);
            if (me.Int(StatType.NameChosen) != 0)
            {
                Title(a, "Your name is: \n" + me.Name, 0);
                if (PriceButton(a, 17, "Change ", 100, ShopRules.Gold, true)) Open(new NameWindow());
            }
            else if (me.Int(StatType.NumStars) < stars) { Title(a, "Choose Account Name", 0); Stars(a, stars); }
            else
            {
                Title(a, "Choose Account Name", 6); var s = Ui.TextButtonSize("Choose", 16);
                if (Ui.TextButton(a.x + W / 2 - s.x / 2, a.y + H - s.y - 4, 16, "Choose")) Open(new NameWindow());
            }
        }

        /// <summary>SellableObjectPanel.createRankReqText: "Rank Required:", the number and its star.</summary>
        private static void Stars(Rect a, int stars)
        {
            const string text = "Rank Required:"; var t = Ui.Metrics(text, 16, true); var n = Ui.Metrics(stars.ToString(), 16);
            float width = t.x + 4 + n.x + 2 + 12, x = a.x + W / 2 - width / 2, y = a.y + H - t.y / 2 - 20;
            Ui.Text(x, y, text, 16, 0xFFFFFF, true, Ui.Shadow); x += t.x + 4;
            Ui.Text(x, y + 1, stars.ToString(), 16, 0xB3B3B3, false, Ui.ShadowStrong);
            Ui.Shape(StarShape, x + n.x + 2, y + (int)(n.y / 2 - 6) + 1, 12, 12, Star, StarColor(stars));
        }
        private const int StarShape = 0x50C1; private static readonly float[] Star = { 0, 4.55f, 4.1f, 3.95f, 6, 0, 7.85f, 3.95f, 12, 4.55f, 9, 7.65f, 9.7f, 12, 6, 9.9f, 2.25f, 12, 3, 7.65f };
        private static uint StarColor(int stars)
        {
            int n = GameApp.Context.Get<IGameData>()?.Classes.Count ?? 14;
            return stars < n ? 0x8A98DEu : stars < n * 2 ? 0x314DDBu : stars < n * 3 ? 0xC1272Du : stars < n * 4 ? 0xF7931Eu : stars < n * 5 ? 0xFFFF00u : 0xFFFFFF;
        }

        private static bool PriceButton(Rect a, float up, string prefix, int price, int currency, bool enabled)
        {
            var z = BuyButtonSize(prefix, price, currency); return BuyButton(a.x + W / 2 - z.x / 2, a.y + H - z.y / 2 - up, prefix, price, currency, enabled);
        }

        /// <summary>kabam util/components/LegacyBuyButton: a white cut-edge button with a price and the currency's coin.</summary>
        internal static Vector2 BuyButtonSize(string prefix, int price, int currency, float width = 0)
        {
            string t = prefix + price; return new Vector2(Mathf.Max(width, Ui.Metrics(t, 16, true).x + (currency >= 0 && currency <= 2 ? 20 : 0) + 15), Ui.Measure(t, 16, true).y + 8);
        }
        internal static bool BuyButton(float x, float y, string prefix, int price, int currency, bool enabled = true, float width = 0)
        {
            string t = prefix + price; var z = BuyButtonSize(prefix, price, currency, width); var r = new Rect(x, y, z.x, z.y); float icon = currency >= 0 && currency <= 2 ? 20 : 0, text = Ui.Measure(t, 16, true).x;
            bool click = Ui.Click(r, out bool over, out _, enabled); Ui.Plate(r, over, enabled);
            float at = x + (z.x - icon - text - 5) * .5f; Ui.Text(at, y + 1, t, 16, 0x363636, true);
            if (icon > 0) Ui.IconAt(Ui.Sheet("lofiObj3", currency == ShopRules.Gold ? 225 : currency == ShopRules.Fame ? 224 : 226), at + text + 5 + 10, y + z.y / 2, 40);
            return click;
        }
    }

    /// <summary>
    /// Gives an open window its mouse and keys before the HUD: IMGUI hands an event to whoever draws first, and the window is painted late, to lie on top.
    /// Dialogs and social's menus come before it (DialogInput, SocialInput).
    /// </summary>
    [GameSystem(7)]
    public sealed class VendorInput : GameSystem
    {
        internal static bool Painting => Event.current.type == EventType.Repaint || Event.current.type == EventType.Layout;
        public override void DrawUi() { if (!Painting && Event.current.type != EventType.Used) Ctx.Get<VendorSystem>()?.Show(); }
    }
}
