using System;
using System.Linq;
using System.Xml.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>
    /// -socialdemo chat|trade|invite|request|menu|group|guild|manage|board|create|popup|arena, with -replay: shows a window no capture has, from made-up packets.
    /// Together with -shot file.png ms (UiDemo) it makes a picture to lay beside the video.
    /// -socialdemo selftest types and clicks through the chat, a trade, an invite and a menu; the replay server then lists what was sent.
    /// -socialdemo keys only watches: it logs each time the chat field opens or shuts, somebody else gets the keys, or the player begins or stops to walk (tools/side/keys.ps1 presses real keys).
    /// </summary>
    [GameSystem(5)]
    public sealed class SocialDemo : GameSystem
    {
        private static readonly string what = Environment.GetCommandLineArgs() is string[] a && Array.IndexOf(a, "-socialdemo") is int i && i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        private int at = -1; private bool done; private string seen;

        public override void Tick(int now, int dt)
        {
            if (what == null || done || !(Ctx.Get<ISession>()?.InWorld ?? false) || Ctx.Screen != Screen.Game || Ctx.World.Player == null) return;
            if (what == "keys") { Watch(); return; } if (what == "minimap") { Clump(now); return; }
            if (at < 0) at = now + 1500; if (now < at) return;
            done = true;
            if (what == "selftest") { test = Test().GetEnumerator(); return; }
            var others = Ctx.World.Entities.Values.Where(e => e.IsPlayer && e != Ctx.World.Player).Take(4).ToList();
            switch (what)
            {
                case "chat": Chat(); break;
                case "trade":
                    int[] items = Ctx.Get<IGameData>().Objects.Where(d => d.IsItem && d.SlotType > 0).Take(400).Where((d, n) => n % 25 == 0).Select(d => d.Type).ToArray();
                    TradeItem[] Side(int from, int count) => Enumerable.Range(0, 12).Select(n => new TradeItem { Item = n < count ? items[(from + n) % items.Length] : -1, SlotType = n < 4 ? new[] { 1, 13, 7, 9 }[n] : 10, Tradeable = n > 1, ItemData = "" }).ToArray();
                    Ctx.Packets.Raise(new TradeStart { MyItems = Side(0, 7), YourName = "Dio", YourItems = Side(7, 9) });
                    Ctx.Packets.Raise(new TradeChanged { Offer = Enumerable.Range(0, 12).Select(n => n == 5).ToArray() }); break;
                case "invite": Ctx.Packets.Raise(new InvitedToGuild { Name = "Dio", GuildName = "Fallen" }); break;
                case "request": Ctx.Packets.Raise(new TradeRequested { Name = "Dio" }); break;
                case "menu": if (others.Count > 0) Ctx.Get<ISocial>().PlayerMenu(others[0]); break;
                case "group": Ctx.Get<ISocial>().PlayersMenu(others); break;
                case "guild": case "manage": Ctx.Get<GuildSystem>().Demo(Guild(), what == "guild"); break;
                case "board": Ctx.Get<GuildSystem>().Demo("Welcome to the guild!\nRules & news: https://example.com/rules\n\n" + string.Join("\n", Enumerable.Range(1, 30).Select(n => "Line " + n + " of a long board, long enough that this line has to wrap at its end once"))); break;
                case "create": Ctx.Get<GuildSystem>().OpenCreate(); break;
                case "arena": Ctx.World.Info.Name = "Arena"; Ctx.Packets.Raise(new ImminentArenaWave { CurrentState = 1, Wave = 3 }); break;
                case "popup": Ctx.Packets.Raise(new PopupNotification { Name = "Legendary" }); break;
            }
        }

        // -socialdemo minimap folder: four players and a quest stand on our spot, the mouse rests there; pictures of the tooltip as set by default, with Quest first, and of the menu a click opens
        private Entity quest; private int clump, shown; private bool opened;
        private void Clump(int now)
        {
            var w = Ctx.World; var me = w.Player; if (quest == null) { clump = now; w.Info.AllowPlayerTeleport = true; var d = Ctx.Get<IGameData>().Objects.First(x => x.IsEnemy && x.IsQuest && x.Class == "Character" && !x.NoMiniMap); quest = new Entity { Id = 98765432, Type = d.Type, Def = d }; w.Add(quest); Debug.Log("minimap: quest " + d.Id); }
            int k = 0; foreach (var e in w.Entities.Values.Where(e => e.IsPlayer && e != me).Take(4).Append(quest)) { bool q = e == quest; e.X = e.ServerX = me.X + (q ? 0 : (k % 2 - 0.5f) * 0.8f); e.Y = e.ServerY = me.Y + (q ? 0 : (k / 2 - 0.5f) * 0.8f); e.MoveX = e.MoveY = 0; k++; }
            Vector2 at = Panel(100, 100); int t = now - clump; Ui.FakeMouse = at; var o = Ctx.Get<IOptions>(); string dir = Environment.GetCommandLineArgs()[Array.IndexOf(Environment.GetCommandLineArgs(), "-socialdemo") + 2];
            void Shot(string n) { ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, n + ".png")); Debug.Log("minimap: " + n + ", priority " + o.Get("minimapTooltipPriority", "") + ", " + (k - 1) + " players on the spot"); }
            if (shown == 0 && t > 2500) { shown++; Shot("1-default"); } if (shown == 1 && t > 3200) { shown++; o.Set("minimapTooltipPriority", "Quest"); } if (shown == 2 && t > 4200) { shown++; Shot("2-quest-first"); }
            if (shown == 3 && t > 4900) { shown++; o.Set("minimapTooltipPriority", "Players"); } if (shown == 4 && t > 5600) { shown++; test = Click<Hud.HudSystem>(at).GetEnumerator(); } if (shown == 5 && test == null && t < 6600 && Ctx.Get<ISocial>().MenuOpen && !opened) { opened = true; Debug.Log("minimap: the click opened a menu"); } if (shown == 5 && t > 6600) { shown++; Shot("3-click"); } if (shown == 6 && t > 7400) Application.Quit();
        }

        private void Watch()
        {
            var keys = Ctx.Get<IInput>() as Controls.InputSystem; string is_ = $"focus {Application.isFocused}, chat {((Ctx.Get<IChat>() as ChatSystem)?.Typing == true ? "open" : "shut")}, keys to {(keys?.Captured == true ? "text" : "game")}, walk {keys?.Analog}, look {World3D.FirstPerson.Looking}";
            if (is_ != seen) { seen = is_; Debug.Log("keys: frame " + Time.frameCount + ": " + is_); }
        }

        // ---- selftest: one step per repaint; each runs events of its own through the real windows
        private System.Collections.Generic.IEnumerator<bool> test;
        public override void DrawUi() { if (test == null || !Ui.Repaint) return; var rests = Ui.FakeMouse; Ui.FakeMouse = null; /* a click brings its own mouse */ bool more = test.MoveNext(); Ui.FakeMouse = rests; if (!more) { Debug.Log("selftest done"); test = null; } }

        private void Feed<T>(EventType type, Vector2 at = default, KeyCode key = KeyCode.None, char letter = '\0', int button = 0) where T : GameSystem
        {
            // Unity gives a made-up event the real mouse's place, whatever is written into it: shift the stage so that the place asked for lies there.
            var real = Event.current; var stage = GUI.matrix; var moved = stage; Vector2 mouse = real.mousePosition; moved.m03 = stage.m03 + (mouse.x - at.x) * stage.m00; moved.m13 = stage.m13 + (mouse.y - at.y) * stage.m11;
            try { Event.current = new Event { type = type, keyCode = key, character = letter, button = button }; GUI.matrix = moved; Vector2 seen = Event.current.mousePosition; if ((seen - at).sqrMagnitude > 1) Debug.Log($"selftest FAIL the mouse is at {seen}, not at {at}");
                (Ctx.Get<T>() ?? Ctx.Get<IChat>() as T ?? Ctx.Get<IPanels>() as T ?? Ctx.Get<IInventory>() as T)?.DrawUi(); }
            finally { Event.current = real; GUI.matrix = stage; }
        }
        private System.Collections.Generic.IEnumerable<bool> Click<T>(Vector2 at) where T : GameSystem { Feed<T>(EventType.MouseDown, at); yield return true; Feed<T>(EventType.MouseUp, at); yield return true; }
        private static void Say(string what, bool ok) => Debug.Log("selftest " + (ok ? "PASS " : "FAIL ") + what);
        /// <summary>A point of the side panel in stage units.</summary>
        private static Vector2 Panel(float x, float y) => new Vector2(Ui.PanelX + x * Ui.PanelScale, y * Ui.PanelScale);

        private System.Collections.Generic.IEnumerable<bool> Test()
        {
            var chat = Ctx.Get<IChat>();
            chat.Open("/g "); for (int i = 0; i < 3; i++) yield return true;
            foreach (char c in "hi you") Feed<ChatSystem>(EventType.KeyDown, default, KeyCode.None, c);
            Feed<ChatSystem>(EventType.KeyDown, default, KeyCode.Return); yield return true; Feed<ChatSystem>(EventType.KeyUp, default, KeyCode.Return); yield return true;

            var items = Ctx.Get<IGameData>().Objects.Where(d => d.IsItem).Take(12).Select(d => new TradeItem { Item = d.Type, Tradeable = true, ItemData = "" }).ToArray();
            Ctx.Packets.Raise(new TradeStart { MyItems = items, YourName = "Dio", YourItems = Enumerable.Range(0, 12).Select(n => new TradeItem { Item = -1 }).ToArray() }); yield return true;
            Feed<TradeSystem>(EventType.MouseDown, Panel(14 + 44 + 20, 200 + 46 + 44 + 20)); yield return true;
            for (int end = Ctx.Now + 3300; Ctx.Now < end;) yield return true;
            foreach (bool b in Click<TradeSystem>(Panel(150, 575))) yield return b;
            Ctx.Packets.Raise(new TradeDone { Description = "Trade successful!" }); yield return true;

            Ctx.Packets.Raise(new InvitedToGuild { Name = "Dio", GuildName = "Fallen" }); yield return true;
            foreach (bool b in Click<PanelSystem>(Panel(6 + 141, 575))) yield return b;
            Ctx.Packets.Raise(new InvitedToParty { Name = "Dio", PartyId = 7 }); yield return true;
            foreach (bool b in Click<PanelSystem>(Panel(6 + 47, 575))) yield return b; // Reject sends nothing

            // the guild's windows, with an app engine that answers (or without: then only the requests are seen)
            var guild = Ctx.Get<GuildSystem>(); guild.OpenChronicle(); for (int end = Ctx.Now + 500; Ctx.Now < end;) yield return true;
            Feed<SocialInput>(EventType.MouseDown, new Vector2(StageUi.MenuX + 400, StageUi.Height - 56)); yield return true; Feed<SocialInput>(EventType.MouseUp, new Vector2(StageUi.MenuX + 400, StageUi.Height - 56)); yield return true;
            Say("chronicle closed by Done", !guild.IsOpen);
            guild.OpenBoard(); for (int end = Ctx.Now + 500; Ctx.Now < end;) yield return true;
            guild.DemoEdit(); yield return true;
            foreach (char c in "ab") Feed<SocialInput>(EventType.KeyDown, default, KeyCode.None, c);
            Feed<SocialInput>(EventType.KeyDown, default, KeyCode.Return); Feed<SocialInput>(EventType.KeyDown, default, KeyCode.None, 'c'); Feed<SocialInput>(EventType.KeyDown, default, KeyCode.LeftArrow); Feed<SocialInput>(EventType.KeyDown, default, KeyCode.Backspace);
            guild.DemoSave(); for (int end = Ctx.Now + 500; Ctx.Now < end;) yield return true;
            Debug.Log("selftest board now: " + guild.Board?.Replace("\n", "|")); guild.DemoClose(); yield return true;

            // the menu's row "Lock" lies at 40 below its place, which is 12 right and below the mouse
            var other = Ctx.World.Entities.Values.FirstOrDefault(e => e.IsPlayer && e != Ctx.World.Player); if (other == null) yield break;
            Ctx.Get<ISocial>().PlayerMenu(other); yield return true;
            if (Ctx.Get<SocialSystem>().MenuRow("Lock") is Vector2 at) { Feed<SocialInput>(EventType.MouseDown, at); yield return true; Feed<SocialInput>(EventType.MouseUp, at); }
            yield return true;
            Say("menu closed by its choice", !Ctx.Get<ISocial>().MenuOpen);

            // a right click on a chat line and a click on the first name of the player list open the player's menu
            Ctx.Packets.Raise(new Text { Name = other.Name, ObjectId = other.Id, NumStars = 3, Recipient = "", Message = "hello there" }); yield return true;
            Feed<ChatSystem>(EventType.MouseDown, new Vector2(60, StageUi.Height - 12), button: 1); Say("menu from the chat", Ctx.Get<ISocial>().MenuOpen); yield return true;
            Ctx.Get<SocialSystem>().CloseMenu(); for (int end = Ctx.Now + 700; Ctx.Now < end;) yield return true;
            Feed<PanelSystem>(EventType.MouseDown, Panel(40, 516)); Say("menu from the player list", Ctx.Get<ISocial>().MenuOpen); Ctx.Get<SocialSystem>().CloseMenu(); yield return true;
        }

        private void Chat()
        {
            void Say(string name, int stars, string to, string text, int name_ = 0, int color = 0) => Ctx.Packets.Raise(new Text { Name = name, ObjectId = -1, NumStars = stars, Recipient = to, Message = text, NameColor = name_, TextColor = color });
            string me = Ctx.World.Player.Name;
            Say("Marcel", 7, "", "nothing but spd from crates"); Say("No", 22, "", "nice :D :bocchi: yes"); Say("#Oryx the Mad God", -1, "", "You are a food to my minions!"); Say("Ann", 70, "*Guild*", "guild talk");
            Say("Bob", 45, "*Party*", "party talk"); Say("Cid", 30, me, "a tell to me"); Say(me, 1, "Cid", "a tell from me that is so long that it has to go on in a second row, which starts a little to the right of the first one");
            Say("@Mod", -1, "", "an admin"); Ctx.Get<IChat>().Open("/tell Cid ");
        }

        private static XElement Guild()
        {
            string[] names = { "Ann", "Bob", "Cid", "Dora", "Emil", "Finn", "Gwen", "Hal", "Ida" }; int[] ranks = { 40, 30, 20, 20, 10, 10, 10, 0, 0 };
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return new XElement("Guild", new XAttribute("name", "Fallen"), new XElement("CurrentFame", 17250), new XElement("LootBoost", 2), new XElement("FameBoost", 3), new XElement("SlotBoost", 0),
                names.Select((n, i) => new XElement("Member", new XElement("Name", n), new XElement("Rank", ranks[i]), new XElement("Fame", 5000 - i * 431), new XElement("LastSeen", now - i * i * 3000))));
        }
    }
}
