using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Screens
{
    /// <summary>
    /// The screens outside the world. The session part moves between Loading, Connecting, Game and Death; everything the player chooses in the menus
    /// goes through ScreenFlow. One class per screen draws it (IMenuScreen); this one keeps what they share.
    /// </summary>
    [GameSystem(700)]
    public sealed class ScreensSystem : GameSystem, INavigator
    {
        internal static ScreensSystem Instance { get; private set; }
        internal ScreenFlow Flow { get; private set; }
        internal AccountModel Model { get; private set; } = new AccountModel();
        internal ClassesModel Classes { get; private set; }
        internal Dialogs Dialogs { get; private set; }
        internal IAccount Account { get; private set; } internal ISession Session { get; private set; }
        internal GameContext Context => Ctx;
        /// <summary>The character last sent into a world (PlayerModel.currentCharId).</summary>
        internal int PlayedChar { get; set; } = -1;
        /// <summary>The last moment of the world a death ended, until the fame screen took it.</summary>
        internal Texture2D LastMoment { get; set; }

        private readonly Dictionary<Screen, MenuScreen> screens = new Dictionary<Screen, MenuScreen>();
        private MenuScreen shown; private XElement list; private bool started; private Death death; private int shownAt; private bool capturing;

        protected override void Init()
        {
            Instance = this; Flow = new ScreenFlow(this);
            screens[Screen.Loading] = new LoadingScreen(); screens[Screen.Title] = new TitleScreen(); screens[Screen.Login] = screens[Screen.Title];
            screens[Screen.Servers] = new ServersScreen(); screens[Screen.Characters] = new CharactersScreen(); screens[Screen.NewCharacter] = new NewCharacterScreen();
            screens[Screen.Legends] = new LegendsScreen(); screens[Screen.Death] = new FameScreen();
            foreach (var s in screens.Values) s.System = this;
            Ctx.Packets.On<Death>(OnDeath);
            Ctx.ScreenChanged += OnScreen;
        }

        public override void Start()
        {
            Account = Ctx.Get<IAccount>(); Session = Ctx.Get<ISession>(); Dialogs = Ctx.Get<IDialogs>() as Dialogs;
            if (Account != null)
            {
                Account.Changed += Reload;
                // GetAppEngineNewsTask. The AIR client asks for the news and complains when they do not come, but no screen of it shows them (nothing makes a NewsView).
                Account.Request("/app/globalNews", new Dictionary<string, string>(), 0, false, (ok, body) => { if (!ok) Debug.LogWarning("Unable to get news data."); });
            }
            started = true; OnScreen(Ctx.Screen);
        }

        /// <summary>As the Play button of a card.</summary>
        internal void Play(SavedChar c) => ((CharactersScreen)screens[Screen.Characters]).Play(c);

        // ---- INavigator
        public Screen Current => Ctx.Screen;
        /// <summary>From the classes to the skins the screen stays the same, but it starts afresh.</summary>
        public void Show(Screen s) { if (Ctx.Screen != s) Ctx.Screen = s; else { shownAt = Ctx.Now; shown?.Entered(); } }
        public void ShowWithList(Screen s) { if (Account != null) Account.ShowScreen(s); else Ctx.Screen = s; }
        public void Invalidate() => Account?.Invalidate();

        private void OnScreen(Screen s)
        {
            if (!started) return;
            if (s == Screen.Death && death != null) { var d = death; death = null; Flow.Died(d.AccountId, d.CharId, d.FakeDeath); }
            screens.TryGetValue(s, out var next); if (next == shown) return;
            shown?.Left(); shown = next; shownAt = Ctx.Now; shown?.Entered();
        }

        /// <summary>The account's list came or changed.</summary>
        private void Reload()
        {
            if (Account.CharList == list && list != null) return;
            list = Account.CharList; Read();
        }
        /// <summary>From the list as it is now; also after a character was taken out of it.</summary>
        internal void Read()
        {
            var played = new Dictionary<int, long>();
            if (list != null && Session != null) foreach (var c in list.Elements("Char")) { int id = X.Attr(c, "id"); played[id] = (long)Session.LastPlayed(id); }
            Model = AccountModel.Parse(list, played);
            if (Classes != null && list != null) Classes.ReadCharList(list);
        }

        public override void Tick(int now, int dt)
        {
            if (Classes == null && Ctx.Get<IGameData>() is IGameData data && data.Ready) { Classes = new ClassesModel(data.Classes.Select(c => c.Xml), data.Skins.Select(s => s.Object.Xml)); if (list != null) Classes.ReadCharList(list); }
            if (Account != null && Account.CharList != list) Reload();
            if (Classes != null) shown?.Tick(now);
        }

        public override void DrawUi()
        {
            if (shown == null || capturing) return;
            // Everything below needs the game data; the session may be faster than the XML.
            var s = Classes == null && Ctx.Screen != Screen.Loading ? screens[Screen.Loading] : shown;
            s.Draw(Ctx.Now - shownAt); Menu.DrawTip();
        }

        // ---- death

        private void OnDeath(Death p)
        {
            if (death != null) return;
            death = p; Dialogs?.CloseWindows(); capturing = true;
            Object.FindAnyObjectByType<GameApp>().StartCoroutine(TakeLastMoment());
        }
        /// <summary>GameServerConnection.onDeath draws the game into a bitmap that then fades over the fame screen. Here the frame has to end first.</summary>
        private IEnumerator TakeLastMoment()
        {
            yield return new WaitForEndOfFrame();
            if (LastMoment != null) Object.Destroy(LastMoment);
            LastMoment = ScreenCapture.CaptureScreenshotAsTexture(); LastMoment.hideFlags = HideFlags.HideAndDontSave; capturing = false; shownAt = Ctx.Now;
        }

        // ---- requests the screens share

        internal static XElement Parse(string body) { try { return XElement.Parse(body); } catch (XmlException) { return null; } }
        internal void Click() => Ui.ClickSound();

        /// <summary>SoundIcon: music and sounds on or off together.</summary>
        internal void SoundIcon()
        {
            var options = Ctx.Get<IOptions>(); bool on = options == null || options.Get("playMusic", true) || options.Get("playSFX", true);
            if (Ui.Click(new Rect(0, 0, 32, 32)) && options != null) { on = !on; foreach (string key in new[] { "playMusic", "playSFX", "playPewPew" }) options.Set(key, on); }
            Ui.Icon(Ui.Sheet("lofiInterfaceBig", on ? 3 : 4), -12, -12, 40);
        }

        /// <summary>AccountScreen: bars, title, sound icon, stars, legion, guild, and the login on the right.</summary>
        internal void Header(string title, float titleY = 13, bool rank = false, bool legion = false)
        {
            if (Ui.Modern) { ModernHeader(title, titleY, rank, legion); return; }
            Menu.Frame(title, titleY); SoundIcon();
            if (rank) Rank(36, 4);
            if (legion)
            {
                int l = Model.Legion, icon = l <= 15 ? 36 : l <= 47 ? 39 : l <= 87 ? 40 : l <= 143 ? 41 : l <= 207 ? 42 : 43; // LegionUtil.legionToIcon
                Ui.Icon(Ui.Sheet("custom8x8", icon), 84 - 15, 5 - 13, 60); Ui.Text(84 + 22, 5, $"Legion ({l})", 16, Menu.White, false, Ui.Shadow);
                float gx = 186 + (l > 100 ? 5 : 0); if (Model.GuildName != "") { Ui.Icon(Ui.Sheet("lofiInterfaceBig", GuildIcon(Model.GuildRank)), gx - 8, 6 - 8, 20); Ui.Text(gx + 24, 5, Model.GuildName, 16, Menu.White, false, Ui.Shadow); }
            }
            // WebAccountInfoView, laid out from its right end
            bool on = Account != null && Account.LoggedIn; string action = on ? "Log out" : "Log in", who = on ? "logged in as " + (Model.Name != "" ? Model.Name : Account.Name) + " " : "Not Signed in - ";
            float x = Menu.W - 10 - Ui.Metrics(action, 18, true).x;
            if (Ui.ClickText(x, 7, action, 18, true)) { if (on) Session?.Logout(); else Dialogs?.Show(new LoginFrame()); }
            if (Ui.Modern) Menu.TextTo(x, 7 + 1, who.TrimEnd(), 17, Ui.Faint, false, Ui.Soft); else Menu.TextTo(x, 6, who, 18, Menu.Grey, false, Menu.Shadow4);
        }
        /// <summary>The same in one line with one margin: sound, stars, legion and guild from the left, the account at the right.</summary>
        private void ModernHeader(string title, float titleY, bool rank, bool legion)
        {
            Menu.Frame(title, titleY); const float Margin = 20, Mid = 25, Size = 14; var options = Ctx.Get<IOptions>(); bool on = options == null || options.Get("playMusic", true) || options.Get("playSFX", true); float x = Margin + 11;
            if (Ui.RoundButton(on ? "sound" : "mute", x, Mid, 11, out _) && options != null) { on = !on; foreach (string key in new[] { "playMusic", "playSFX", "playPewPew" }) options.Set(key, on); } x += 22;
            if (rank) { Rank(x, Mid - 12.5f); x += Ui.Metrics(Model.Stars.ToString(), 18, true).x + 38; }
            if (legion)
            {
                int l = Model.Legion, icon = l <= 15 ? 36 : l <= 47 ? 39 : l <= 87 ? 40 : l <= 143 ? 41 : l <= 207 ? 42 : 43; string s = "Legion " + l; Ui.IconWhole(Ui.Sheet("custom8x8", icon), x + 8, Mid, 17); Ui.Text(x + 19, Ui.MiddleY(Mid, Size, true), s, Size, Ui.Ink, true, Ui.Soft); x += 19 + Ui.Measure(s, Size, true).x + 20;
                if (Model.GuildName != "") { Ui.IconWhole(Ui.Sheet("lofiInterfaceBig", GuildIcon(Model.GuildRank)), x + 8, Mid, 15); Ui.Text(x + 19, Ui.MiddleY(Mid, Size, true), Model.GuildName, Size, Ui.Ink, true, Ui.Soft); }
            }
            bool known = Account != null && Account.LoggedIn; string action = known ? "Log out" : "Log in", who = known ? Model.Name != "" ? Model.Name : Account.Name : "Not signed in"; float w = Ui.Measure(action, Size, true).x, right = Menu.W - Margin; var r = new Rect(right - w - 20, Mid - 11, w + 20, 22); bool click = Ui.Click(r, out bool over, out bool down);
            if (Ui.Repaint) { Ui.ButtonFace(r, Ui.Face.Quiet, over, down); Ui.Text(r.x - 2, Ui.MiddleY(Mid, Size, true), action, Size, Ui.Ink, true, Ui.Soft, Align.Center, r.width + 4); float ww = Ui.Measure(who, Size, true).x; Ui.Text(r.x - 12 - ww, Ui.MiddleY(Mid, Size, true), who, Size, Ui.Mute, true, Ui.Soft); Ui.Glyph("person", r.x - 12 - ww - 10, Mid, 14, Ui.Mute); }
            if (click) { Ui.ClickSound(); if (known) Session?.Logout(); else Dialogs?.Show(new LoginFrame()); }
        }
        private static int GuildIcon(int rank) => rank >= 40 ? 16 : rank >= 30 ? 17 : rank >= 20 ? 18 : rank >= 10 ? 19 : 20; // GuildUtil.rankToIcon

        /// <summary>RankText with its dark plate, and RankToolTip.</summary>
        private void Rank(float x, float y)
        {
            string n = Model.Stars.ToString(); var m = Ui.Metrics(n, 18, true); const float size = 12 * 1.4f; float sy = (int)(m.y / 2 - size / 2) + 1; int classes = Classes?.Classes.Count ?? 14;
            var plate = new Rect(x - 2, y + sy - 3, (int)(m.x + 2 + size) + 6, size + 8); Ui.Round(plate, 12, 0, .4f);
            Ui.Text(x, y + 1, n, 18, Menu.Grey, true, Ui.ShadowStrong); Menu.Star(x + m.x + 2, y + sy, (uint)FameUtil.StarColor(Model.Stars, classes), 1.4f);
            if (!Ui.Over(plate)) return;
            Menu.Tip(180, 62 + 6 * 19 + 14, r =>
            {
                string t = "You have earned " + n; Ui.Text(r.x + 6, r.y + 2, t, 13, Menu.Grey, true, Ui.Shadow); Menu.Star(r.x + Ui.Metrics(t, 13, true).x + 7, r.y + 6, Menu.Grey);
                Ui.Text(r.x + 6, r.y + 30, "You can earn more by completing Class Quests.", 13, Menu.Grey, false, Ui.Shadow, Align.Left, 174, true); Menu.Break(r.x + 6, r.y + 74, r.width - 10);
                for (int i = 0; i <= 5; i++)
                {
                    float ly = r.y + 78 + i * 19; string range = i == 5 ? ": " + 5 * classes : $": {i * classes} - {(i + 1) * classes - 1}";
                    Menu.Star(r.x + 6, ly + 4, i == 5 ? Menu.White : (uint)FameUtil.Colors[i]); Ui.Text(r.x + 18, ly, range, 13, Menu.Grey, true, Ui.Shadow); Menu.Star(r.x + 20 + Ui.Metrics(range, 13, true).x, ly + 4, Menu.Grey);
                }
            });
        }
    }

    /// <summary>One screen. Draw runs for every OnGUI event; age is how long it has been open, in ms.</summary>
    internal abstract class MenuScreen
    {
        public ScreensSystem System; protected ScreenFlow Flow => System.Flow; protected AccountModel Model => System.Model; protected ClassesModel Classes => System.Classes; protected Dialogs Dialogs => System.Dialogs;
        protected IAccount Account => System.Account; protected GameContext Ctx => System.Context;
        public virtual void Entered() { } public virtual void Left() { } public virtual void Tick(int now) { }
        public abstract void Draw(int age);
        protected void NoServers() => Dialogs?.Message("No Servers", "There are currently no servers online.", "Close");
        protected bool HasServers => System.Session != null && System.Session.Servers.Count > 0;
    }

    /// <summary>LoadingScreen, also the AccountLoadingScreen of the start.</summary>
    internal sealed class LoadingScreen : MenuScreen
    {
        public override void Draw(int age)
        {
            if (Ui.Modern) { Menu.Base(); System.SoundIcon(); string s = Account?.LoadingText; Ui.Caps(0, Menu.H / 2 - 20, string.IsNullOrEmpty(s) ? "Loading" : s.TrimEnd('.'), 24, Ui.Ink, Align.Center, Menu.W, .22f); Menu.Waiting(Menu.Mid, Menu.H / 2 + 34); return; }
            Menu.Base(); System.SoundIcon(); string t = Account?.LoadingText; Menu.Text(Menu.Mid, Menu.H / 2, string.IsNullOrEmpty(t) ? "Loading..." : t, 30, Menu.White, true, Menu.Shadow4);
        }
    }

    /// <summary>TitleView without the map editor's button (it is no part of the port).</summary>
    internal sealed class TitleScreen : MenuScreen
    {
        private bool checking;

        /// <summary>CheckVersionTask, each time the title opens.</summary>
        public override void Entered()
        {
            if (checking || Account == null || Ctx.Screen != Screen.Title) return;
            checking = true;
            Account.Request("/app/version", new Dictionary<string, string> { ["version"] = Hello.Build }, 2, false, (ok, body) =>
            {
                checking = false; if (ok) return;
                if (AccountRules.ErrorText(body) == "Incorrect version") Dialogs?.Message("Outdated Client", "Your client is out of date.\nAn update is required to continue playing.", "Close", Application.Quit);
                else Dialogs?.Message("Server Unavailable", "Could not reach the server.\nTry again later.", "Close", Application.Quit);
            });
        }

        public override void Draw(int age)
        {
            var old = GUI.color; Ui.Fill(new Rect(0, 0, Menu.W, Menu.H), 0); GUI.color = new Color(1, 1, 1, Mathf.Clamp01(age / 400f)); // GTween 0.4 s
            if (Ui.Modern) { DrawModern(age); GUI.color = old; return; }
            Menu.Backdrop("TitleView_BackgroundLayer", 220); System.Header("Menu", 13, true);
            const float w = 100, gap = 32; float y = Menu.H - 83, play = Menu.Mid - w / 2 - 2;
            if (Menu.GreyButton(play - w - gap, y + 1, "Servers")) Flow.Servers();
            if (Menu.GreyButton(play + w + gap, y + 1, "Account")) OpenAccount();
            if (Menu.GreyButton(play + 2 * (w + gap), y + 1, "Legends")) Flow.Legends();
            if (Menu.GreenButton(play, y, "Play")) Play();
            Ui.Text(0, Menu.H - 19, "<font color=\"#4254d6\">release:</font> " + Hello.Build, 12, 0xAAAAAA, false, Ui.Shadow, Align.Left, 0, false, true);
            Menu.TextTo(Menu.W, Menu.H - 19, "RotF Exalted", 12, 0xAAAAAA, false, Ui.Shadow);
            GUI.color = old;
        }

        /// <summary>The landscape with the title on its dark side and the choices below it, one under the other.</summary>
        private void DrawModern(int age)
        {
            Ui.Scene(); if (Ui.Repaint) Hud.Portraits.Ahead(); if (Ui.Repaint) { Ui.Glow(new Rect(-160, -60, 430, Menu.H + 120), 60, 260, 0x05060A, .88f, true); Ui.Panel(new Rect(0, Menu.H - 130, Menu.W, 130), 0, 0x05060A, 0, 0x05060A, .75f); }
            System.Header("", 13, true); float x = 56, top = Menu.H * .16f; var logo = Ui.ModernFile("logo.png"); float lw = Mathf.Min(430, Menu.W * .52f), lh = lw * .35f, rise = 1 - Mathf.Clamp01(age / 700f); rise *= rise;
            Ui.Tex(new Rect(x - lw * .115f, top - 14 * rise, lw, lh), logo); Ui.Caps(x + 2, top + lh - 14, "The Scorched Plains", 13.5f, 0xE9C3A0, spacing: .34f, alpha: .95f);
            float y = top + lh + 34; if (Item(0, x, y, "Play", "play", age, true)) Play(); y += 58; if (Item(1, x, y, "Servers", "server", age)) Flow.Servers(); y += 40; if (Item(2, x, y, "Account", "person", age)) OpenAccount(); y += 40; if (Item(3, x, y, "Legends", "crown", age)) Flow.Legends();
            Ui.Text(14, Menu.H - 24, "Release " + Hello.Build, 12, Ui.Faint, false, Ui.Soft); Menu.TextTo(Menu.W - 12, Menu.H - 24, "RotF Exalted", 12, Ui.Faint, false, Ui.Soft);
        }

        private static bool Item(int i, float x, float y, string text, string sign, int age, bool main = false)
        {
            float h = main ? 46 : 34, w = main ? 236 : 210, late = Mathf.Clamp01((age - 180 - i * 70) / 320f), slide = (1 - late) * (1 - late) * 26; var r = new Rect(x, y, w, h); bool click = Ui.Click(r, out bool over, out bool down); if (click) Ui.ClickSound(); if (!Ui.Repaint) return click;
            var old = GUI.color; GUI.color = new Color(old.r, old.g, old.b, old.a * late); float lit = Ui.Ease(Ui.IdOf(r, 42), over, 14); r.x -= slide;
            if (main) { Ui.ButtonFace(r, Ui.Face.Primary, over, down); Ui.Glyph(sign, r.x + 26, r.center.y, 20, Ui.Ink); Ui.Caps(r.x + 46, Ui.MiddleY(r.center.y, 23, true), text, 23, Ui.Ink, spacing: .20f); }
            else
            {
                Ui.Panel(r, 7, 0x2A3342, .20f + .55f * lit, 0x10141C, .12f + .55f * lit, over ? Ui.AccentLight : Ui.Edge, .06f + .4f * lit); if (lit > .01f) { var bar = new Rect(r.x, r.center.y - 9 * lit, 3, 18 * lit); Ui.Glow(bar, 1, 6, Ui.Accent, .7f * lit); Ui.Panel(bar, 1.5f, Ui.AccentLight, 1, Ui.Accent, 1); }
                Ui.Glyph(sign, r.x + 26 + 4 * lit, r.center.y, 16, over ? Ui.AccentLight : Ui.Mute); Ui.Caps(r.x + 46 + 4 * lit, Ui.MiddleY(r.center.y, 16, true), text, 16, over ? Ui.Ink : 0xD5DBE6, spacing: .18f);
            }
            GUI.color = old; return click;
        }

        private void OpenAccount() { if (Account == null) return; if (Account.LoggedIn) Dialogs?.Show(new AccountFrame()); else Dialogs?.Show(new LoginFrame()); }
        private void Play()
        {
            switch (Flow.Play(HasServers ? 1 : 0, Account != null && Account.LoggedIn))
            {
                case ScreenFlow.PlayResult.NoServers: NoServers(); break;
                case ScreenFlow.PlayResult.NewGuest: System.Session.CreateCharacter(Classes.SelectedClass, Classes.SelectedSkin); break;
            }
        }
    }

    /// <summary>ServersScreen with its ServerBoxes.</summary>
    internal sealed class ServersScreen : MenuScreen
    {
        private const float BoxW = 384; private readonly UiScrollbar bar = new UiScrollbar(); private int lastRefresh = -1000; private bool asking;
        private static Texture2D plate, lit; // the box's picture in white, to lay Tint.add's grey over it

        public override void Tick(int now) { if (now - lastRefresh >= 200 && Dialogs?.Open != true && Ctx.Get<IInput>()?.Pressed("refresh_button_servers") == true) Refresh(); }
        private void Refresh()
        {
            lastRefresh = Ctx.Now; if (asking || System.Session == null) return;
            asking = true; System.Session.RefreshServers(() => { asking = false; if (!HasServers) NoServers(); });
        }

        public override void Draw(int age)
        {
            Menu.Base(); System.Header("Servers");
            Ui.Text(18, 72, "Select Server", 18, Menu.Grey, true, Menu.Shadow8); Menu.Rule();
            var servers = System.Session?.Servers; int count = servers?.Count ?? 0; string preferred = System.Session?.PreferredServer;
            bool known = false; for (int i = 0; i < count; i++) known |= servers[i].Name == preferred;
            float window = 400 + StageUi.Extra, content = count == 0 ? 70 : ((count + 1) / 2) * 56 + 15 + 56, left = Menu.Mid - 388, over = Menu.W / 2 + 139;
            if (content > window) bar.Draw(left + 768, 104, 16, window, window, content, new Rect(0, 100, Menu.W, window + 30)); else bar.Pos = 0;
            // over the first box, so it asks for its click first
            if (Ui.Click(new Rect(over - 10, 125, 36, 36), out bool refresh, out _)) { Ui.ClickSound(); Refresh(); }
            using (Ui.Clip(new Rect(left, 100, 776, window)))
            {
                float y = 108 - bar.Offset(window, content);
                if (Box(left + 194, y, "Best Server", null, 0, !known)) Choose(null);
                for (int i = 0; i < count; i++)
                {
                    var s = servers[i]; var (text, color) = MenuRules.Status(s);
                    if (Box(left + i % 2 * (BoxW + 4), y + (i / 2 + 1) * 56 + 15, s.Name, text, color, known && s.Name == preferred)) Choose(s.Name);
                }
            }
            Ui.Slice("generic_green_button", over - 10, 125, 36, 0, refresh ? Look.Hover : Look.Normal);
            Ui.Icon(Ui.Sheet("customspecial8x8", 18), over - 12, 123, 40, 0, Look.Normal, refresh ? new Color(1, .863f, .522f) : (Color?)null);
            if (refresh) Menu.Tip("Refresh", "Hotkey: " + KeyName("refresh_button_servers", "F5"), 200);
            if (Menu.GreenButton(Menu.Mid - 52, Menu.H - 83, "Done")) Flow.Title();
        }
        private string KeyName(string option, string none) { int key = Ctx.Get<IOptions>()?.Get(option, 0) ?? 0; return key >= 112 && key <= 123 ? "F" + (key - 111) : key > 32 && key < 91 ? ((char)key).ToString() : none; }
        private void Choose(string name) { if (System.Session != null) System.Session.PreferredServer = name; }

        private static bool Box(float x, float y, string name, string status, uint color, bool selected)
        {
            bool click = Ui.Click(new Rect(x, y, BoxW, 70), out bool over, out _); Ui.Slice("popup_header_title", x, y, BoxW);
            if (selected || over) Lighten(x, y, selected ? .5f : .2f);
            var m = Ui.Metrics(name, 18, true); float ty = y + 26 - (int)m.y / 4f + 3;
            Ui.Text(status == null ? x + BoxW / 2 - m.x / 2 + 3 : x + 100, ty, name, 18, Menu.White, true, Menu.Shadow8);
            if (status != null) Menu.TextTo(x + 281, ty, status, 18, color, true, Menu.Shadow8);
            return click;
        }
        /// <summary>Tint.add(background, 0x6B6B6B, amount): the shape again in that colour, that much of it.</summary>
        private static void Lighten(float x, float y, float amount)
        {
            if (!Ui.Repaint) return; if (Ui.Modern) { Ui.Panel(new Rect(x + 18, y + 11, BoxW - 36, 48), 9, Ui.Accent, amount * .5f, Ui.Accent, amount * .3f, Ui.AccentLight, amount * 1.6f); return; }
            if (lit == null)
            {
                plate = Menu.Sprites?.Picture("UIAssets_UI"); if (plate == null || !plate.isReadable) return;
                var p = plate.GetPixels32(); lit = new Texture2D(210, 70, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; var q = new Color32[210 * 70];
                for (int j = 0; j < 70; j++) for (int i = 0; i < 210; i++) q[j * 210 + i] = new Color32(255, 255, 255, p[(plate.height - 137 - 70 + j) * plate.width + 2 + i].a); // popup_header_title's frame in the sheet
                lit.SetPixels32(q); lit.Apply(false, true);
            }
            var old = GUI.color; GUI.color = new Color(107 / 255f, 107 / 255f, 107 / 255f, amount * old.a);
            GUI.DrawTextureWithTexCoords(new Rect(x, y, 105, 70), lit, new Rect(0, 0, .5f, 1)); GUI.DrawTextureWithTexCoords(new Rect(x + 105, y, BoxW - 209, 70), lit, new Rect(.5f, 0, 1 / 210f, 1)); GUI.DrawTextureWithTexCoords(new Rect(x + BoxW - 104, y, 104, 70), lit, new Rect(106 / 210f, 0, 104 / 210f, 1));
            GUI.color = old;
        }
    }
}
