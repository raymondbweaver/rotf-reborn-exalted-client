using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>
    /// -vendordemo market|buy|sell|runes|slots|tree|maxed|ship|book|skin|name|shop|stand, with -replay: opens a vendor's window without walking to it.
    /// stand puts a shop stand under the player instead. -vendorclicks "x,y x,y tText" then clicks (stage units, on a stand the panel's) and types, one step
    /// per frame, through the same code a real mouse goes through; the replay server lists what was sent.
    /// With -shot file.png ms (UiDemo) it makes a picture to lay beside the video. Nothing here runs without the switch.
    /// </summary>
    [GameSystem(6)]
    public sealed class VendorDemo : GameSystem
    {
        private static string Arg(string name) => Environment.GetCommandLineArgs() is string[] a && Array.IndexOf(a, name) is int i && i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        private static readonly string what = Arg("-vendordemo"); private readonly Queue<string> clicks = new Queue<string>((Arg("-vendorclicks") ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)); private int wait; private bool pressed;
        private int at = -1, step; private Entity stand; private VendorSystem vendors;

        public override void Tick(int now, int dt)
        {
            if (what == null || step > 1 || !(Ctx.Get<ISession>()?.InWorld ?? false) || Ctx.Screen != Screen.Game || Ctx.World.Player == null) return;
            if (at < 0) at = now + 1500; if (now < at) return;
            vendors = Ctx.Get<VendorSystem>(); var me = Ctx.World.Player; var data = Ctx.Get<IGameData>(); me.Def ??= data.Object(me.Type);
            if (step++ == 0)
            {
                at = now + 700;
                if (what == "maxed" || what == "ship") foreach (var s in Maxed(me)) me.Set(s);
                string cls = what == "market" || what == "sell" || what == "buy" ? "MarketNPC" : what == "runes" || what == "slots" ? "RunemasterNPC" : what == "tree" || what == "maxed" ? "SkilltreeNPC" : what == "ship" ? "StarforceNPC" : what == "book" ? "Book" : what == "skin" ? "ReskinVendor" : null;
                if (what == "sell") for (int i = 4; i < 12; i++) me.Set(new StatValue { Type = (byte)(StatType.Inventory0 + i), Int = new[] { 306, 2594, 0x24a, 0x221c, -1, 0x243, 0x24e, -1 }[i - 4] });
                if (cls != null) vendors.Interact(new Entity { Id = -5, Def = data.Objects.First(d => d.Class == cls) });
                if (what == "name") vendors.Open(new NameWindow());
                if (what == "stand")
                {
                    var e = new Entity { Id = -5, Def = data.Objects.First(d => d.Class == "Merchant"), X = me.X, Y = me.Y, ServerX = me.X, ServerY = me.Y };
                    foreach (var (t, v) in new[] { (StatType.MerchandiseType, 0x24a), (StatType.MerchandisePrice, 1250), (StatType.MerchandiseCurrency, 1) }) e.Set(new StatValue { Type = t, Int = v });
                    Ctx.World.Add(e);
                }
                if (what == "shop") { stand = new Entity { Id = -5, Def = data.Objects.First(d => d.Class == "Merchant") }; foreach (var (t, v) in new[] { (StatType.MerchandiseType, 0x24a), (StatType.MerchandisePrice, 1250), (StatType.MerchandiseCurrency, 1) }) stand.Set(new StatValue { Type = t, Int = v }); }
                return;
            }
            (vendors.Window as MarketWindow)?.Demo(what == "sell", what == "buy"); (vendors.Window as RuneWindow)?.Demo(what == "slots"); (vendors.Window as SkillTreeWindow)?.Demo(what == "maxed");
        }

        /// <summary>Press in one repaint, release in the next: GUI.GetControlID counts from the start of each event.</summary>
        private void Click()
        {
            string s = clicks.Peek(); var real = Event.current;
            try
            {
                if (s[0] == 't') { foreach (char c in s.Substring(1)) { Event.current = new Event { type = EventType.KeyDown, character = c }; Pass(); } clicks.Dequeue(); return; }
                float[] at = s.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                Event.current = new Event { type = pressed ? EventType.MouseUp : EventType.MouseDown, mousePosition = new Vector2(at[0], at[1]) }; Pass();
                if (pressed) clicks.Dequeue(); else wait = 19; pressed = !pressed;
            }
            finally { Event.current = real; }
        }
        private void Pass()
        {
            if (Ctx.Get<IDialogs>() is Screens.Dialogs d && d.Open) { d.Input(); return; }
            if (vendors.Window != null) vendors.Show(); else (Ctx.Get<IPanels>() as GameSystem)?.DrawUi();
        }

        private static StatValue[] Maxed(Entity me)
        {
            int Max(string tag) => As3.Attr(me.Def.Xml.Element(tag), "max");
            return new[] { (StatType.MaxHp, Max("MaxHitPoints")), (StatType.MaxMp, Max("MaxMagicPoints")), (StatType.Attack, Max("Attack")), (StatType.Defense, Max("Defense")), (StatType.Speed, Max("Speed")), (StatType.Dexterity, Max("Dexterity")),
                (StatType.Vitality, Max("HpRegen")), (StatType.Wisdom, Max("MpRegen")), (StatType.Skillpoints, 12), (StatType.Fuel, 3000) }.Select(s => new StatValue { Type = s.Item1, Int = s.Item2 }).ToArray();
        }

        /// <summary>The shop's panel, and three more below it: too few stars, guild shop, name changer.</summary>
        public override void DrawUi()
        {
            if (step > 1 && clicks.Count > 0 && Ui.Repaint && ++wait % 20 == 0) Click();
            if (stand == null) return; var data = Ctx.Get<IGameData>();
            Ui.Fill(new Rect(300, 100, 220, 420), 0x363636); vendors.DrawPanel(stand, new Rect(316, 110, 188, 84));
            var dear = new Entity { Id = -6, Def = stand.Def }; foreach (var (t, v) in new[] { (StatType.MerchandiseType, 0x132), (StatType.MerchandisePrice, 51), (StatType.MerchandiseCurrency, 0), (StatType.MerchandiseRankReq, 60) }) dear.Set(new StatValue { Type = t, Int = v });
            vendors.DrawPanel(dear, new Rect(316, 210, 188, 84)); vendors.DrawPanel(new Entity { Id = -7, Def = data.Objects.First(d => d.Class == "GuildMerchant") }, new Rect(316, 310, 188, 84)); vendors.DrawPanel(new Entity { Id = -8, Def = data.Objects.First(d => d.Class == "NameChanger") }, new Rect(316, 410, 188, 84));
        }
    }
}
