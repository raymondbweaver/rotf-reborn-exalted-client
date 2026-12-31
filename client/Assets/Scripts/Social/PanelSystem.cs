using System;
using System.Collections.Generic;
using RotfReborn.Hud;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>
    /// The AIR client's InteractPanel (at 0,500 of the side panel, 200 x 100): an invite if one is open, else the panel of the interactive object
    /// nearest to us within 1 tile, else the players around.
    /// </summary>
    [GameSystem(520)]
    public sealed class PanelSystem : GameSystem, IPanels
    {
        internal const float Width = 188, Height = 84; private const int InviteTime = 20000; private const float MaxDistSq = 1;
        private static readonly Rect Area = new Rect(6, 508, Width, Height);
        /// <summary>A Panel shown over all others until answered: trade request, guild and party invite.</summary>
        private sealed class Invite { public string Title, Line2; public float Size; public Action Accept; public int Until; }

        private readonly Dictionary<string, IPanelProvider> providers = new Dictionary<string, IPanelProvider>();
        private Invite invite; private IPanelProvider shown; private Entity shownAt;
        public Entity Current => shownAt;

        public void Register(IPanelProvider provider, params string[] classes) { foreach (string c in classes) providers[c] = provider; }

        protected override void Init()
        {
            Ctx.Provide<IPanels>(this);
            Register(new PlainPanels(), PlainPanels.Classes);
            Ctx.Packets.On<TradeRequested>(p => { if (Option("showTradePopup")) Ask(p.Name + " wants to trade with you", null, 18, () => Ctx.Send(new RequestTrade { Name = p.Name })); });
            Ctx.Packets.On<InvitedToGuild>(p => { if (Option("showGuildInvitePopup")) Ask(p.Name + " invited you to:", p.GuildName, 16, () => Ctx.Send(new JoinGuild { GuildName = p.GuildName })); });
            Ctx.Packets.On<InvitedToParty>(p => Ask(p.Name + " invited you to", "a Party!", 16, () => Ctx.Send(new JoinParty { Leader = p.Name, PartyId = p.PartyId })));
        }
        private bool Option(string key) => Ctx.Get<IOptions>()?.Get(key, true) ?? true;
        private void Ask(string title, string line2, float size, Action accept) { Show(null, null); invite = new Invite { Title = title, Line2 = line2, Size = size, Accept = accept, Until = Ctx.Now + InviteTime }; }

        public override void LeaveWorld() { Show(null, null); invite = null; }

        private void Show(IPanelProvider p, Entity e)
        {
            if (p == shown && e == shownAt) return;
            var old = shown; var oldAt = shownAt; shown = p; shownAt = e;
            old?.PanelShown(oldAt, false); p?.PanelShown(e, true);
        }

        public override void Tick(int now, int dt)
        {
            var me = Ctx.World.Player; bool trading = Ctx.Get<ISocial>()?.Trading ?? false;
            if (Ctx.Screen != Screen.Game || me == null) { Show(null, null); return; }
            if (invite != null && now >= invite.Until) invite = null;
            if (invite != null) return;
            // GameSprite.updateNearestInteractive
            Entity best = null; IPanelProvider provider = null; float bestSq = MaxDistSq;
            foreach (var e in Ctx.World.Entities.Values)
            {
                if (e.Def?.Class == null) continue;
                float dx = e.X - me.X, dy = e.Y - me.Y, d = dx * dx + dy * dy;
                if (d < bestSq && providers.TryGetValue(e.Def.Class, out var p)) { best = e; provider = p; bestSq = d; }
            }
            Show(provider, best);
            // The hidden panel of a trade still listens in the AIR client; walking into a portal in mid-trade helps nobody, so it does not here.
            if (shown != null && !trading && (Ctx.Get<IInput>()?.Pressed("interact") ?? false)) shown.Interact(shownAt);
        }

        public override void DrawUi()
        {
            if (Ctx.Screen != Screen.Game || Ctx.World.Player == null || (Ctx.Get<ISocial>()?.Trading ?? false)) return;
            if (HudSystem.Shown < 1 && Ui.Modern && (invite != null || shown != null))
            {
                // first person with the side panel away: an invite, a portal or a bag shows above the row at the bottom
                float a = 1 - HudSystem.Shown; const float S = .86f; if (a > .01f && (a > .5f || Ui.Repaint)) using (new HudSystem.Fade(a)) using (Ui.At(StageUi.Width / 2 - 100 * S, HudSystem.SlimTop - 26 - 97 * S - 503 * S, S)) { Ui.Pane(new Rect(4, 503, 192, 94), 9, invite != null ? Ui.Accent : Ui.Edge, invite != null ? .8f : .24f); if (invite != null) DrawInvite(); else { shown.DrawPanel(shownAt, Area); if (!InventoryRules.IsContainer(shownAt)) HudSystem.KeyCap(178, 506, "interact"); else if (Ui.Repaint && World3D.FirstPerson.Looking) Ui.Text(0, 488, "Alt for the mouse", 11, Ui.Ink, true, Ui.SoftWorld, Align.Center, 200); } }
            }
            if (HudSystem.Shown <= .01f || !HudSystem.Ready && !Ui.Repaint) return;
            using (HudSystem.Fading()) using (Ui.Panel())
            {
                if (Ui.Modern && Ui.Repaint) { bool any = invite != null || shown != null; int lines = any ? 3 : 0; if (!any) for (int i = 0; i < rows.Length; i++) if (rows[i] != null) lines = i / 2 + 1; if (lines > 0) Ui.Pane(new Rect(8, 502, 184, lines > 3 ? 95 : 6.5f + 29.5f * lines), 9, invite != null ? Ui.Accent : Ui.Edge, invite != null ? .8f : .24f); }
                if (invite != null) DrawInvite(); else if (shown != null) shown.DrawPanel(shownAt, Area); else DrawParty();
            }
        }

        private void DrawInvite()
        {
            var i = invite; float x = Area.x, y = Area.y;
            Ui.Text(x, y, i.Title, i.Size, Draw.White, true, Ui.Shadow, Align.Center, Width, wrap: i.Line2 == null);
            if (i.Line2 != null) Ui.Text(x, y + 20, i.Line2, i.Size, Draw.White, true, Ui.Shadow, Align.Center, Width);
            Vector2 no = Ui.TextButtonSize("Reject", 16), yes = Ui.TextButtonSize("Accept", 16);
            if (Ui.TextButton(x + Width / 4 - no.x / 2, y + Height - no.y - 4, 16, "Reject")) invite = null;
            if (Ui.TextButton(x + Width * 3 / 4 - yes.x / 2, y + Height - yes.y - 4, 16, "Accept")) { invite = null; i.Accept(); }
        }

        // ---- PartyPanel: two columns of four players; since 2.8.0 at 85 %. Modern draws up to six at full size and closes up for more
        private readonly Entity[] rows = new Entity[NearbyPlayers.Shown]; private bool hovering;
        private void DrawParty()
        {
            var social = Ctx.Get<SocialSystem>(); if (social == null) return;
            // Under the mouse or with a menu open the list stands still, so nobody else slides under the click.
            if (Ui.Repaint && !hovering && !social.MenuOpen) for (int i = 0; i < rows.Length; i++) rows[i] = i < social.Members.Count ? social.Members[i] : null;
            bool over = false, many = rows[6] != null || rows[7] != null; int now = Ctx.Now; const float S = .85f;
            for (int i = 0; i < rows.Length; i++)
            {
                var e = rows[i]; if (e == null) continue;
                if (!Ctx.World.Entities.ContainsKey(e.Id)) { rows[i] = null; continue; }
                float x = Area.x + i % 2 * 115 * S, y = Area.y + (i / 2 * 27 - 10) * S;
                Color tint = Color.white;
                if (e.Hp < e.MaxHp * .2f) { float v = (int)(Mathf.Abs(Mathf.Sin(now / 200f)) * 10) / 10f; tint = new Color(1, 1 - v * .5f, 1 - v * .5f); }
                if (!social.Locked(e)) tint *= new Color(.6f, .6f, .6f);
                tint.a = 1; var r = new Rect(x + 8 * S, y + 6 * S, 90 * S, 22 * S);
                if (Ui.Modern) { r = many ? new Rect(11 + i % 2 * 90, 505 + i / 2 * 22.5f, 88, 21.5f) : new Rect(11 + i % 2 * 90, 506 + i / 2 * 29.5f, 88, 27.5f); PlayerRow.Modern(social, e, r, tint, r.Contains(Ui.Mouse)); } else using (Ui.At(x, y, S)) PlayerRow.Short(social, e, 0, 0, tint);
                if (!r.Contains(Ui.Mouse)) continue;
                over = true;
                if (Ui.Repaint && !social.MenuOpen) Ctx.Get<ITooltips>()?.Player(e);
                if (Event.current.type == EventType.MouseDown && Event.current.button == 0) { Event.current.Use(); social.OpenPlayerMenu(e, Ctx.World.Player.Int(StatType.Ispartyleader) == 1); }
            }
            if (Ui.Repaint) hovering = over;
        }
    }

    /// <summary>The panels that are a title and a button (ui/panels): portals, guild objects, character changer, gift chest.</summary>
    internal sealed class PlainPanels : IPanelProvider
    {
        public static readonly string[] Classes = { "Portal", "GuildHallPortal", "GuildRegister", "GuildChronicle", "GuildBoard", "CharacterChanger", "ClosedGiftChest" };
        private const float W = PanelSystem.Width, H = PanelSystem.Height; private const uint Red = 0xFF0000;
        private bool hidden; // GuildRegisterPanel hides itself once its dialog was answered

        private static GameContext Ctx => GameApp.Context;
        private static string Guild => Ctx.World.Player?.Text(StatType.GuildName) ?? "";
        private static bool Locked(Entity e) => e.Def.Xml?.Element("LockedPortal") != null;
        /// <summary>Portal.active_ is true until the server says otherwise.</summary>
        private static bool Active(Entity e) => e.Int(StatType.Active, 1) != 0;

        public void PanelShown(Entity e, bool shown) => hidden = false;

        public void Interact(Entity e)
        {
            switch (e.Def.Class)
            {
                case "Portal": Enter(e); break; // the AIR client sends it for a full portal too; the server decides
                case "GuildHallPortal": if (Guild != "") Enter(e); break;
                case "GuildChronicle": Ctx.Get<GuildSystem>()?.OpenChronicle(); break;
                case "GuildBoard": Ctx.Get<GuildSystem>()?.OpenBoard(); break;
                case "CharacterChanger": Ctx.Get<ISession>()?.LeaveGame(); break;
            }
        }
        private static void Enter(Entity e) => Ctx.Send(new UsePortal { ObjectId = e.Id });

        public void DrawPanel(Entity e, Rect a)
        {
            switch (e.Def.Class)
            {
                case "Portal": Portal(e, a); break;
                case "GuildHallPortal":
                    Title(a, "Guild Hall", 6); if (Guild != "") Choice(e, a, "Enter"); else Note(a, "Not In Guild"); break;
                case "GuildRegister": if (!hidden) Register(a); break;
                case "GuildChronicle": Title(a, "Guild Chronicle", 6); Choice(e, a, "View"); break;
                case "GuildBoard": Title(a, "Guild Board", 6); Choice(e, a, "View"); break;
                case "CharacterChanger": Title(a, "Change Characters", 6); Choice(e, a, "Change"); break;
                case "ClosedGiftChest": Title(a, "Gift Chest is Empty", 6); break;
            }
        }

        private void Portal(Entity e, Rect a)
        {
            string name = e.Name != "" ? e.Name : e.Def.Name;
            if (Locked(e) && name.StartsWith("Locked ", StringComparison.Ordinal)) name = name.Substring(7);
            if (e.Int(StatType.Rarity) != 0) name = "Epic " + name;
            Title(a, name, Ui.Measure(name, 18, true, W).y + 4 > 30 ? 0 : 6);
            if (Locked(e)) Note(a, "Locked"); else if (!Active(e)) Note(a, "Full"); else Choice(e, a, "Enter");
        }

        private void Register(Rect a)
        {
            var me = Ctx.World.Player; if (me == null) return;
            string guild = Guild;
            if (guild != "")
            {
                Title(a, GuildRules.RankName(me.Int(StatType.GuildRank)) + " of \n" + guild, 0);
                Vector2 s = Ui.TextButtonSize("Renounce", 16);
                if (Ui.TextButton(a.x + W / 2 - s.x / 2, a.y + H - s.y - 4, 16, "Renounce"))
                    Ctx.Get<IDialogs>()?.Ask("Renounce Guild", "Are you sure you want to quit:\n" + guild, "Yes, I'll quit", "No, I'll stay", () => { Ctx.Send(new GuildRemove { Name = me.Name }); hidden = true; });
                return;
            }
            Title(a, "Create a Guild", 0);
            if (Price(a, "Create ", 1000)) { hidden = true; Ctx.Get<GuildSystem>()?.OpenCreate(); }
        }

        /// <summary>LegacyBuyButton with a fame price.</summary>
        private static bool Price(Rect a, string prefix, int price)
        {
            const float icon = 20, pad = 5; string text = prefix + price; float textWidth = Ui.Measure(text, 16, true).x, h = Ui.Measure(text, 16, true).y + 8, w = Ui.Metrics(text, 16, true).x + icon + 3 * pad;
            var r = new Rect(a.x + W / 2 - w / 2, a.y + H - h / 2 - 31, w, h);
            Ui.Plate(r, Ui.Over(r));
            float x = r.x + (w - icon - textWidth - pad) * .5f;
            Ui.Text(x, r.y + 1, text, 16, Draw.Dark, true, Ui.Modern ? Ui.Soft : null);
            Ui.Icon(Ui.Sheet("lofiObj3", 224), x + textWidth + pad - 10, r.y + (h - icon) / 2 - 10, 40);
            return Ui.Click(r);
        }

        private static void Title(Rect a, string text, float y) => Ui.Text(a.x, a.y + y, text, 18, Draw.White, true, Ui.Shadow, Align.Center, W, wrap: true);
        private static void Note(Rect a, string text) => Ui.Text(a.x, a.y + H - (Ui.Measure(text, 18, true).y + 4) - 12, text, 18, Red, true, Ui.Shadow, Align.Center, W);
        private void Choice(Entity e, Rect a, string text) { Vector2 s = Ui.TextButtonSize(text, 16); if (Ui.TextButton(a.x + W / 2 - s.x / 2, a.y + H - s.y - 4, 16, text)) Interact(e); }
    }
}
