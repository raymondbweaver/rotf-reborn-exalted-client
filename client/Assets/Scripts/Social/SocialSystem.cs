using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>
    /// Who is around and what we may do with them (the AIR client's Party and the social flags of Player), and the menus on players and quests (ui/menu).
    /// The lock and ignore lists and the teleport wait live in the session part, which gets their packets.
    /// </summary>
    [GameSystem(690)]
    public sealed class SocialSystem : GameSystem, ISocial
    {
        private readonly NearbyPlayers picker = new NearbyPlayers();
        private readonly List<NearbyPlayers.Candidate> candidates = new List<NearbyPlayers.Candidate>();
        private int updatedAt = int.MinValue;
        /// <summary>Party.members_: up to eight, locked ones first, then the nearest.</summary>
        internal List<Entity> Members { get; } = new List<Entity>();

        protected override void Init() { Ctx.Provide<ISocial>(this); Ctx.Provide(this); }
        public override void LeaveWorld() { Members.Clear(); updatedAt = int.MinValue; menu = null; }

        // ---- flags
        private ISession Session => Ctx.Get<ISession>();
        public bool Locked(Entity e) => Session?.IsStarred(e) ?? false;
        public bool Ignored(Entity e) => Session?.IsIgnored(e) ?? false;
        public bool PartyMember(Entity e)
        {
            var me = Ctx.World.Player; int party = me?.Int(StatType.Partyid) ?? 0;
            return e != null && e != me && e.IsPlayer && party != 0 && e.Int(StatType.Partyid) == party;
        }
        public bool GuildMate(Entity e)
        {
            var me = Ctx.World.Player; string guild = me?.Text(StatType.GuildName);
            return e != null && e != me && e.IsPlayer && !string.IsNullOrEmpty(guild) && e.Text(StatType.GuildName) == guild;
        }
        public bool Hidden(Entity e)
        {
            int list = Ctx.Get<IOptions>()?.Get("hideList", 0) ?? 0; if (list == 0 || e == null || !e.IsPlayer || Ctx.World.Player == null || e == Ctx.World.Player) return false;
            return list == 1 ? !Locked(e) : list == 2 ? !GuildMate(e) : list == 3 ? !PartyMember(e) : list == 4 && !Locked(e) && !GuildMate(e) && !PartyMember(e);
        }
        public bool Teleport(Entity to) => Session?.TeleportTo(to) ?? false;
        public int TeleportWait => Session?.MsUntilTeleport ?? 0;
        private static bool CanTeleportTo(Entity e) => !e.Condition(Paused) && !e.Condition(Invisible);
        private const int Invisible = 13, Paused = 21; // util/ConditionEffect
        public bool Trading => Ctx.Get<TradeSystem>()?.Open ?? false;

        /// <summary>The name colour in lists and menus: party, guild, own name chosen, else the list's own.</summary>
        internal uint NameColor(Entity e, uint none) => PartyMember(e) ? 0xD98EFF : GuildMate(e) ? 0xA6FF5D : e.IsPlayer && e.Int(StatType.NameChosen) != 0 ? 0xFCDF00 : none;
        internal static string NameOf(Entity e) => e.Name != "" ? e.Name : e.Def?.Name ?? "";

        public override void Tick(int now, int dt)
        {
            if (Ctx.Screen != Screen.Game) { menu = null; return; }
            if (menu != null && menu.Gone(Ctx.World)) menu = null;
            if (updatedAt != int.MinValue && now < updatedAt + NearbyPlayers.UpdateTime) return;
            updatedAt = now; Members.Clear(); candidates.Clear(); picker.Locked.Clear();
            var me = Ctx.World.Player; if (me == null) return;
            foreach (var e in Ctx.World.Entities.Values)
            {
                if (e == me || !e.IsPlayer) continue;
                float dx = e.X - me.X, dy = e.Y - me.Y; int account = e.Int(StatType.AccountId);
                if (Locked(e)) picker.Locked.Add(account);
                candidates.Add(new NearbyPlayers.Candidate { ObjectId = e.Id, AccountId = account, DistSq = dx * dx + dy * dy });
            }
            picker.Pick(candidates);
            foreach (var c in candidates) Members.Add(Ctx.World.Entities[c.ObjectId]);
        }

        // ---- menus
        private Menu opened;
        /// <summary>The open menu, or null. While it is open nothing under it sees the mouse (Ui.Cover).</summary>
        private Menu menu { get => opened; set { opened = value; Ui.Uncover(this); if (value != null) Ui.Cover(this, value.Covers); } }
        public bool MenuOpen => menu != null;

        public void PlayerMenu(Entity player) => OpenPlayerMenu(player, false);
        internal void OpenPlayerMenu(Entity player, bool leader) { if (player != null) menu = PlayerOptions(player, leader); }
        /// <summary>GameSprite.addChatPlayerMenu: its lower left corner at the mouse.</summary>
        internal void ChatPlayerMenu(Entity player) { OpenPlayerMenu(player, false); menu.FromChat = true; }
        internal void CloseMenu() => menu = null;
        /// <summary>The middle of a menu's choice in stage units (for the self-test), or null.</summary>
        internal Vector2? MenuRow(string text) => menu?.Row(text);

        private Menu PlayerOptions(Entity p, bool leader)
        {
            string name = p.Name; var me = Ctx.World.Player;
            var m = new Menu(this) { FirstOption = 40 }; m.Players.Add(p);
            if (Ctx.World.Info.AllowPlayerTeleport && CanTeleportTo(p)) m.Add("lofiInterface2", 3, "Teleport", () => Teleport(p), teleport: true);
            if (me != null && me.Int(StatType.GuildRank) >= GuildRules.Officer && p.Text(StatType.GuildName) == "") m.Add("lofiInterfaceBig", 10, "Invite", () => Ctx.Send(new GuildInvite { Name = name }));
            if (!Locked(p)) m.Add("lofiInterface2", 5, "Lock", () => { Session?.SetStarred(p, true); updatedAt = int.MinValue; });
            else m.Add("lofiInterface2", 6, "Unlock", () => { Session?.SetStarred(p, false); updatedAt = int.MinValue; });
            m.Add("lofiInterfaceBig", 21, "Whisper", () => Ctx.Get<IChat>()?.Open("/tell " + name + " "));
            m.Add("lofiInterfaceBig", 7, "Trade", () => Ctx.Send(new RequestTrade { Name = name }));
            if (!PartyMember(p)) m.Add("lofiInterfaceBig", 13, "Party", () => Ctx.Send(new PartyInvite { Name = name }));
            else if (leader) m.Add("lofiInterfaceBig", 13, "Party Kick", () => Ctx.Get<IChat>()?.Say("/pkick " + name));
            if (!Ignored(p)) m.Add("lofiInterfaceBig", 8, "Ignore", () => Session?.SetIgnored(p, true));
            else m.Add("lofiInterfaceBig", 9, "Unignore", () => Session?.SetIgnored(p, false));
            return m;
        }

        public void PlayersMenu(IReadOnlyList<Entity> players)
        {
            var list = new List<Entity>(players); if (list.Count == 0) return;
            var m = new Menu(this); bool teleport = Ctx.World.Info.AllowPlayerTeleport;
            if (teleport) m.Add("lofiInterface2", 3, "Teleport", () =>
            {
                Entity to = list.Find(CanTeleportTo);
                if (to != null) Teleport(to); else Ctx.Get<IChat>()?.Line("*Error*", "No players are eligible for teleporting");
            }, teleport: true);
            m.FirstOption = 8; m.Players.AddRange(list); m.PlayersAt = teleport ? 52 : 4; m.Break = teleport; menu = m;
        }

        public void QuestMenu(Entity quest)
        {
            if (quest == null || !Ctx.World.Info.AllowPlayerTeleport) return; // as the AIR client: without teleporting the menu is empty
            menu = new Menu(this) { FirstOption = 8 };
            menu.Add("lofiInterface2", 3, "Set Quest", () => Ctx.Send(new SetQuest { QuestObjectId = quest.Id }));
        }

        public override void DrawUi() { if (SocialInput.Drawing) ShowMenu(); }
        internal void ShowMenu()
        {
            if (Ctx.Screen != Screen.Game || menu == null) return;
            var shown = menu; bool open; using (Ui.Window(this)) open = shown.Show();
            if (!open && menu == shown) menu = null; // its choice may have opened another
        }
    }

    /// <summary>
    /// Gives the open menu and the guild's windows their mouse and keys before the HUD and the panels: IMGUI hands an event to whoever draws first,
    /// and these draw late to lie on top. Dialogs come before them (the screens part's DialogInput).
    /// </summary>
    [GameSystem(6)]
    public sealed class SocialInput : GameSystem
    {
        protected override void Init() => Ctx.Provide(this);
        /// <summary>True for the events in which a window is painted, false for those it got here already.</summary>
        internal static bool Drawing => Event.current.type == EventType.Repaint || Event.current.type == EventType.Layout;
        public override void DrawUi() { if (Drawing) return; Ctx.Get<GuildSystem>()?.ShowWindow(); Ctx.Get<SocialSystem>()?.ShowMenu(); }
    }

    /// <summary>
    /// ui/menu/Menu with PlayerMenu, PlayerGroupMenu and MiniMapQuestMenu: a dark box at the mouse with players and choices. It closes when the mouse leaves it.
    /// It hangs on the AIR client's real stage, so its units are native pixels.
    /// </summary>
    internal sealed class Menu
    {
        private sealed class Option { public string Sheet, Text; public int Index; public Action Do; public bool Teleport; }
        private const float OptionHeight = 28, FontSize = 18, PlayerHeight = 32;
        private static readonly Fx Drop = Fx.Shadow(0, 0, 0, 1, 16);

        private readonly SocialSystem social; private readonly List<Option> options = new List<Option>();
        internal readonly List<Entity> Players = new List<Entity>();
        internal float FirstOption, PlayersAt; internal bool Break, FromChat;
        private Vector2 at; private Rect box; private bool placed, entered;

        public Menu(SocialSystem owner) { social = owner; }
        public void Add(string sheet, int index, string text, Action act, bool teleport = false) => options.Add(new Option { Sheet = sheet, Index = index, Text = text, Do = act, Teleport = teleport });
        public Vector2? Row(string text) { int i = options.FindIndex(o => o.Text == text); return i < 0 || !placed ? (Vector2?)null : new Vector2(at.x + 40, at.y + FirstOption + i * OptionHeight + 6) * Social.Draw.NativeScale; }
        /// <summary>Whether it lies over a point in stage units.</summary>
        public bool Covers(Vector2 stage) => placed && Offset(box).Contains(stage * StageUi.Scale / Ui.Native);
        public bool Gone(World w) { foreach (var p in Players) if (!w.Entities.ContainsKey(p.Id)) return true; return false; }
        private Rect Offset(Rect r) => new Rect(r.x + at.x, r.y + at.y, r.width, r.height);

        /// <summary>False when it is to be closed.</summary>
        public bool Show()
        {
            using (Ui.At(0, 0, Draw.NativeScale))
            {
                Vector2 mouse = Ui.Mouse;
                if (!placed) Place(mouse);
                Rect area = Offset(box);
                if (Ui.Repaint)
                {
                    bool over = area.Contains(mouse); entered |= over;
                    if (entered && !over || Distance(area, mouse) > 40) return false;
                }
                if (Ui.Modern) Ui.Card(area, 9, true);
                else { Ui.Fill(new Rect(area.x - 4, area.y - 4, area.width + 8, area.height + 8), 0, .25f); Ui.Cut(area, 4, 0x363636); Ui.CutFrame(area, 4, 1, 0xFFFFFF); }
                for (int i = 0; i < Players.Count; i++) PlayerRow.Long(social, Players[i], at.x, at.y + PlayersAt + i * PlayerHeight);
                if (Break) Draw.LineBreak(at.x + 6, at.y + 40, box.width - 36, 0x151515);
                for (int i = 0; i < options.Count; i++) if (DrawOption(options[i], at.x + 8, at.y + FirstOption + i * OptionHeight, area)) { options[i].Do(); return false; }
                Ui.Block(area);
                return true;
            }
        }

        private bool DrawOption(Option o, float x, float y, Rect area)
        {
            float width = Ui.Metrics(o.Text, FontSize, true).x; int wait = o.Teleport ? social.TeleportWait : 0;
            var r = new Rect(x - 4, y - 6, Mathf.Max(24 + width, area.xMax - x), OptionHeight); bool over = r.Contains(Ui.Mouse);
            if (Ui.Modern && Ui.Repaint) { float lit = Ui.Ease(Ui.IdOf(r, 31), over && wait <= 0); if (lit > .01f) Ui.Panel(new Rect(area.x + 4, r.y + 1, area.width - 8, r.height - 2), 6, Ui.Accent, .30f * lit, Ui.Accent, .16f * lit, Ui.Accent, .5f * lit); }
            Color old = GUI.color, tint = wait > 0 ? new Color(.329f, .329f, .329f) : over ? new Color(1, .863f, .522f) : Color.white;
            var s = Ui.Sheet(o.Sheet, o.Index);
            GUI.color = old * tint;
            if (s.Valid) Ui.Icon(s, x - 12, y - 12, 40 / (s.Width / 8));
            Ui.Text(x + 20, y - 6, o.Text, FontSize, 0xFFFFFF, true, Ui.Shadow);
            GUI.color = old;
            // While waiting, white letters fill the grey ones from the left.
            if (wait > 0) using (Ui.Clip(new Rect(x + 20, y - 6, width * (1 - wait / 10000f), OptionHeight))) Ui.Text(x + 20, y - 6, o.Text, FontSize, 0xFFFFFF, true);
            return Ui.Click(r);
        }

        /// <summary>Menu.position: right and below the mouse on the left half and top third of the window, else left and above.</summary>
        private void Place(Vector2 mouse)
        {
            float right = 24, bottom = 0;
            foreach (var p in Players) right = Mathf.Max(right, 32 + PlayerRow.LongWidth(p));
            foreach (var o in options) right = Mathf.Max(right, 8 + 20 + Ui.Metrics(o.Text, FontSize, true).x);
            if (Players.Count > 0) bottom = PlayersAt + Players.Count * PlayerHeight + 8;
            if (options.Count > 0) bottom = Mathf.Max(bottom, FirstOption + (options.Count - 1) * OptionHeight + 28);
            float width = Mathf.Max(154, right + 4 + 12), height = bottom + 4 + 12;
            box = new Rect(-6, -6, width, height);
            Vector2 stage = new Vector2(UnityEngine.Screen.width, UnityEngine.Screen.height) / Ui.Native;
            at.x = mouse.x < stage.x / 2 && !FromChat ? mouse.x + 12 : FromChat ? mouse.x : mouse.x - width - 1;
            at.y = mouse.y < stage.y / 3 && !FromChat ? mouse.y + 12 : mouse.y - height - (FromChat ? 0 : 1);
            placed = true;
        }

        private static float Distance(Rect r, Vector2 p)
        {
            float dx = Mathf.Max(0, Mathf.Max(r.xMin - p.x, p.x - r.xMax)), dy = Mathf.Max(0, Mathf.Max(r.yMin - p.y, p.y - r.yMax));
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
    }

    /// <summary>GameObjectListItem: a portrait and a name, short in the party panel, long in menus.</summary>
    internal static class PlayerRow
    {
        private const float NameSize = 13, NameX = 32, Middle = 19, NameWidth = 66, NameHeight = 20; // Middle: the portrait's; the AIR client puts the name higher

        public static void Short(SocialSystem social, Entity e, float x, float y, Color tint)
        {
            Color old = GUI.color; GUI.color = old * tint;
            Ui.Portrait(e, x - 4, y - 4);
            using (Ui.Clip(new Rect(x + NameX, y + Middle - NameHeight / 2, NameWidth, NameHeight))) Ui.Text(x + NameX, Ui.MiddleY(y + Middle, NameSize, true), SocialSystem.NameOf(e), NameSize, social.NameColor(e, Draw.White), true, Ui.Shadow);
            GUI.color = old;
        }

        /// <summary>A tile with the portrait, the name, and the health as a line below it.</summary>
        public static void Modern(SocialSystem social, Entity e, Rect r, Color tint, bool over)
        {
            if (!Ui.Repaint) return; float share = e.MaxHp > 0 ? Mathf.Clamp01(e.Hp / (float)e.MaxHp) : 1; bool known = social.Locked(e) || social.PartyMember(e) || social.GuildMate(e); Ui.Tile(r, 6, Ui.Ease(Ui.IdOf(r, 32), over)); var s = Ui.PortraitOf(e); float k = r.height / 27.5f; if (!Ui.PortraitPicture(e, r.x + 14.5f, r.y + 14 * k, 24 * k) && s.Valid) Ui.IconWhole(s, r.x + 14, r.y + 14 * k, 21 * k);
            uint ink = social.NameColor(e, Draw.White); if (ink == 0xFCDF00) ink = Ui.Ink; using (Ui.Clip(new Rect(r.x + 27, r.y, r.width - 30, r.height))) Ui.Text(r.x + 27, Ui.MiddleY(r.y + 11.5f * k, Ui.Fit(SocialSystem.NameOf(e), NameSize, r.width - 33), true), SocialSystem.NameOf(e), Ui.Fit(SocialSystem.NameOf(e), NameSize, r.width - 33), ink, true, Ui.Soft, alpha: known ? 1 : .86f);
            var bar = new Rect(r.x + 29, r.yMax - 8 * k + (1 - k) * 3, r.width - 35, 3 * k); Ui.Panel(bar, 1.5f, 0, .6f, 0, .6f); bar.width *= share; uint c = tint.g < tint.r ? 0xFF7A70u : share < .35f ? 0xF0584Eu : share < .7f ? 0xF2B24Bu : 0x7FD673u; if (share > 0) Ui.Panel(bar, 1.5f, c, 1, c, .85f);
        }

        private static string LongText(Entity e)
        {
            string type = e.Def?.Name ?? ""; if (e.Name == "") return "<b>" + type + "</b>";
            int level = e.Int(StatType.Level, -1); return "<b>" + e.Name + "</b> (" + type + (level < 1 ? ")" : " " + level + ")");
        }
        public static float LongWidth(Entity e) => Ui.Metrics(LongText(e), NameSize, false, 0, true).x;
        public static void Long(SocialSystem social, Entity e, float x, float y)
        {
            Ui.Portrait(e, x - 4, y - 4); Ui.Text(x + NameX, Ui.MiddleY(y + Middle, NameSize, e.Name == ""), LongText(e), NameSize, social.NameColor(e, Draw.Grey), false, Ui.Shadow, html: true);
        }
    }
}
