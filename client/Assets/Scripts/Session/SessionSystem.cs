using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Session
{
    /// <summary>
    /// The connection side of GameServerConnection with what GameSprite, PlayGameCommand and TransitionFromGameToMenuCommand do around it:
    /// entering, the world's state, reconnects, retries and the way back to the menu.
    /// </summary>
    [GameSystem(20)]
    public sealed class SessionSystem : GameSystem, ISession
    {
        private const int NexusId = -2, RetryMs = 1200, Retries = 12, ConnectTimeoutMs = 20000, TeleportWaitMs = 10000, Minute = 60000;

        /// <summary>One GameServerConnection's constructor arguments; a reconnect makes the next one.</summary>
        private sealed class Target { public string Name, Host; public int Port, GameId = NexusId, KeyTime = -1; public byte[] Key = new byte[0]; }

        private readonly BatchQueue batch = new BatchQueue();
        private readonly HashSet<int> starred = new HashSet<int>(), ignored = new HashSet<int>();
        private AccountSystem account; private GameApp app;
        private ClientSignature signature;
        private WorldUpdater updater;
        private Target target; private GameConnection connection;
        private bool helloSent, entered, mayRetry, died, worldOpen;
        private bool create; private int charId, classType, skinType;
        private int attempts, retryAt = -1, lastUpdate, nextTeleportAt, idleMs; private Vector3 lastMouse; private bool keyPressed;
        private string playedHere = "";

        public bool InWorld => entered && connection != null && connection.Connected;
        public uint Seed => Ctx.World.Info.Seed;
        public GameRandom Rand { get; private set; } = new GameRandom();
        public GameRandom EvasionRand { get; private set; } = new GameRandom();
        public int PingMs { get; private set; }
        public void Send(OutPacket p) => connection?.Send(p);
        public void Queue(OutPacket p) => batch.Enqueue(p);

        /// <summary>getTimer(), which moves on within a frame; Ctx.Now does not.</summary>
        private static int Timer => (int)(Time.realtimeSinceStartupAsDouble * 1000);
        private bool Local => account.Options.Local;
        private void Line(string name, string text) => Ctx.Get<IChat>()?.Line(name, text);
        private T Option<T>(string key, T fallback) { var o = Ctx.Get<IOptions>(); return o == null ? fallback : o.Get(key, fallback); }

        protected override void Init()
        {
            Ctx.Provide<ISession>(this);
            Ctx.Packets.On<MapInfo>(OnMapInfo);
            Ctx.Packets.On<CreateSuccess>(OnCreateSuccess);
            Ctx.Packets.On<Update>(p => { if (updater == null) return; SyncUpdater(); updater.Apply(p); });
            Ctx.Packets.On<NewTick>(OnNewTick);
            Ctx.Packets.On<Goto>(p => { Send(new GotoAck { Time = Ctx.Now }); if (updater == null) return; SyncUpdater(); updater.Apply(p, Ctx.Now); });
            Ctx.Packets.On<Protocol.Ping>(p => { PingMs = p.RoundTripTime; Send(new Pong { Serial = p.Serial, Time = Timer }); });
            Ctx.Packets.On<QuestObjId>(p => Ctx.World.QuestId = p.ObjectId);
            Ctx.Packets.On<AccountList>(OnAccountList);
            Ctx.Packets.On<SwitchMusic>(p => Ctx.Get<IAudio>()?.Music(p.Music));
            Ctx.Packets.On<Reconnect>(OnReconnect);
            Ctx.Packets.On<Failure>(OnFailure);
            // The screen changes in the next frame: the screens part takes its picture at the end of this one, with the world and HUD still drawn.
            Ctx.Packets.On<Death>(p => { Disconnect(); account.Invalidate(); died = true; Debug.Log("Died in " + Ctx.World.Info.Name); });
            // Any other screen takes the GameSprite's place, also while still connecting.
            Ctx.ScreenChanged += s => { if (target != null && s != Screen.Game && s != Screen.Connecting && s != Screen.Death) { target = null; Disconnect(); CloseWorld(); } };
        }

        public override void Start()
        {
            account = (AccountSystem)Ctx.Get<IAccount>();
            app = UnityEngine.Object.FindAnyObjectByType<GameApp>();
            if (account.Options.Replay) Play();
        }

        // ---- entering: PlayGameCommand ----

        public void EnterGame(int id) { create = false; charId = id; Play(); }
        public void CreateCharacter(int type, int skin)
        {
            create = true; classType = type; skinType = skin;
            charId = (int?)account.CharList?.Attribute("nextCharId") ?? 0;
            Play();
        }

        private void Play()
        {
            var o = account.Options;
            if (o.Replay) { Join(new Target { Name = "replay", Host = "127.0.0.1", Port = o.Port > 0 ? o.Port : 3250 }); return; }
            if (Servers.Count == 0)
            {
                Action toTitle = () => Ctx.Screen = Screen.Title;
                var d = Ctx.Get<IDialogs>();
                if (d == null) toTitle(); else d.Message("No Servers", "There are currently no servers online.", "Close", toTitle);
                return;
            }
            var s = account.ServerModel.Choose(PreferredServer);
            if (s == null) { Debug.LogWarning("Unable to connect - no valid server found"); LeaveGame(); return; }
            Join(new Target { Name = s.Name, Host = s.Address, Port = s.Port });
        }

        /// <summary>A new GameSprite with its GameServerConnection.</summary>
        private void Join(Target t, bool first = true)
        {
            Disconnect(); CloseWorld();
            // A development server's replies may still name the live one.
            if (Local) { t.Host = "127.0.0.1"; if (account.Options.Port > 0) t.Port = account.Options.Port; }
            target = t; entered = false; mayRetry = true; attempts = 1; idleMs = 0;
            MarkPlayed(charId);
            Ctx.Screen = Screen.Connecting;
            if (first) Line("*Client*", "Connecting to " + t.Name); // the recorded client says it for the first connection only
            Open();
        }

        private void Open()
        {
            Disconnect();
            connection = new GameConnection();
            connection.Unreadable += (id, e) => Debug.LogWarning($"Packet {id}: {e.GetType().Name} {e.Message}");
            connection.Connect(target.Host, target.Port, ConnectTimeoutMs);
        }

        private void Disconnect() { connection?.Dispose(); connection = null; helloSent = false; retryAt = -1; batch.Clear(); }

        private void OnConnected()
        {
            helloSent = true;
            int particles = Option("hideParticles", 2);
            Send(new Hello
            {
                GameId = target.GameId, Guid = LoginCipher.Encrypt(account.UserId), Password = LoginCipher.Encrypt(account.Password), KeyTime = target.KeyTime, Key = target.Key,
                ClientSize = Signature().ClientSize, AllyShots = true /* always: without it the server never says that others attack, and nobody but us would move */, OtherPlayerParticles = particles != 1 && particles != 2,
            });
            Line("*Client*", "Connected!");
        }

        /// <summary>The AIR client's unpacked SWF: beside the exe, or in _local while developing.</summary>
        private ClientSignature Signature()
        {
            if (signature != null) return signature;
            foreach (string path in new[] { Path.Combine(Application.dataPath, "..", "client.swf"), Path.Combine(Application.dataPath, "..", "..", "_local", "client.swf"), @"C:\temp\rotf-reborn-port\_local\client.swf" })
                if (System.IO.File.Exists(path)) return signature = new ClientSignature(System.IO.File.ReadAllBytes(path));
            throw new FileNotFoundException("client.swf is missing: unpack Rotf.dll with tools/unswf.py");
        }

        private void OnMapInfo(MapInfo p)
        {
            Ctx.Screen = Screen.Connecting; // the map loading view
            CloseWorld();
            app.SetWorld(new World(p)); worldOpen = true;
            updater = new WorldUpdater(Ctx.World) { MoveOwn = account.Options.Replay };
            updater.UnknownType += t => Debug.LogWarning("Object type 0x" + t.ToString("x") + " is not in the game data");
            Rand = new GameRandom(p.Seed); EvasionRand = new GameRandom(p.Seed); nextTeleportAt = 0;
            Ctx.Get<IAudio>()?.Music(p.Music);
            string s = Signature().For(p.Seed);
            if (create) Send(new Create { ClassType = classType, SkinType = skinType, Signature = s }); else Send(new Load { CharId = charId, Signature = s });
        }

        private void OnCreateSuccess(CreateSuccess p)
        {
            Ctx.World.PlayerId = p.ObjectId; Ctx.World.CharId = charId = p.CharId;
            create = false; entered = true;
            Debug.Log("Entered " + Ctx.World.Info.Name + " with character " + charId);
            Ctx.Screen = Screen.Game;
        }

        // ---- the world ----

        /// <summary>Services may turn up after the world was opened, and options change while playing.</summary>
        private void SyncUpdater()
        {
            var data = Ctx.Get<IGameData>();
            // Not only once Ready: an object let in without its definition would never get one, and the first lookup waits for the XML.
            if (data != null && updater.Defs == null) updater.Defs = data.Object;
            updater.Movement = Ctx.Get<IMovement>();
            updater.NoAllyNotifications = Option("noAllyNotifications", false);
        }

        private void OnNewTick(NewTick p)
        {
            var movement = Ctx.Get<IMovement>(); var me = Ctx.World.Player; int time = Ctx.Now;
            Move m = MoveBuilder.Build(p.TickId, time, me, movement?.Records, movement?.LastClearTime ?? -1);
            m.Batch = batch;
            if (movement != null) { m.Input = movement.Analog; m.CameraAngle = movement.CameraByte; m.MouseX = movement.MouseXByte; m.MouseY = movement.MouseYByte; movement.ClearRecords(time); }
            Send(m);
            if (me != null) movement?.OnMove(time);
            if (updater == null) return;
            SyncUpdater(); updater.Apply(p, time);
        }

        /// <summary>Leaves the world and puts an empty one in its place, so nothing of the old one is found any more.</summary>
        private void CloseWorld()
        {
            if (!worldOpen) return;
            worldOpen = false; entered = false; updater = null; starred.Clear(); ignored.Clear();
            app.SetWorld(null);
            Ctx.World = new World(new MapInfo { Name = "", DisplayName = "", Music = "" });
        }

        // ---- leaving, reconnecting, failing ----

        /// <summary>As the AIR client's escape: nothing before we are in.</summary>
        public void Nexus() { if (entered) Send(new Escape()); }

        /// <summary>TransitionFromGameToMenuCommand.</summary>
        public void LeaveGame()
        {
            Debug.Log("Leaving the game");
            target = null; Disconnect(); CloseWorld();
            if (account.Options.Replay) { Ctx.Screen = Screen.Title; return; }
            account.Invalidate(); account.ShowScreen(Screen.Characters);
        }

        public void Logout() { target = null; Disconnect(); CloseWorld(); account.Logout(); }

        private void OnReconnect(Reconnect p)
        {
            bool same = p.Host.Length == 0; // same server
            Join(new Target { Name = p.Name, Host = same ? target.Host : p.Host, Port = same ? target.Port : p.Port, GameId = p.GameId, KeyTime = p.KeyTime, Key = p.Key }, false);
        }

        private void OnFailure(Failure p)
        {
            switch (p.ErrorId)
            {
                case 1: mayRetry = false; Tell("Client Update Needed", "Client version: " + Hello.Build + "\nServer version: " + p.Description); break;
                case 2: Line("*Error*", p.Description); mayRetry = false; LeaveGame(); break;
                case 3: Line("*Error*", p.Description); nextTeleportAt = 0; break;
                case 4: mayRetry = false; Tell("Big L", p.Description); break; // the AIR client's own title for a world it may not enter
                default: Line("*Error*", p.Description); break;
            }
        }

        private void Tell(string title, string text)
        {
            var from = target; Action leave = () => { if (target == from) LeaveGame(); };
            var d = Ctx.Get<IDialogs>();
            if (d == null) { Debug.LogWarning(title + ": " + text); leave(); } else d.Message(title, text, "Ok", leave);
        }

        /// <summary>SocketServer's error text and GameServerConnection.onClosed.</summary>
        private void OnClosed(string reason)
        {
            Disconnect();
            if (reason != "The server closed the connection") Line("*Error*", "The server is offline right now, retrying to connect...");
            if (entered) { LeaveGame(); return; }
            if (!mayRetry) return;
            if (attempts >= Retries) { LeaveGame(); return; }
            if (attempts == 5) Ctx.Screen = Screen.Game; // HideMapLoading: show the chat with its errors
            attempts++; retryAt = Timer + RetryMs;
            Line("*Error*", "Connection failed!  Retrying...");
        }

        // ---- every frame ----

        public override void Tick(int now, int dt)
        {
            if (died) { died = false; if (Ctx.Screen == Screen.Game || Ctx.Screen == Screen.Connecting) Ctx.Screen = Screen.Death; }
            // Flash handles socket data between frames, so gs_.lastUpdate_ is still the last frame's time and matches where everything was drawn.
            Ctx.Now = lastUpdate;
            try { Receive(); }
            finally { Ctx.Now = now; lastUpdate = now; }
            if (retryAt >= 0 && Timer >= retryAt) Open();
            if (target != null && (Ctx.Screen == Screen.Game || Ctx.Screen == Screen.Connecting)) Idle(dt);
        }

        private void Receive()
        {
            GameConnection c = connection;
            if (c == null) return;
            bool closed = c.Closed; // asked first: what came before the end is still handled
            if (!helloSent && c.Connected) OnConnected();
            while (c == connection && c.TryReceive(out InPacket p)) Ctx.Packets.Raise(p);
            if (closed && c == connection) OnClosed(c.CloseReason);
        }

        /// <summary>IdleWatcher: warnings after 10 and 15 minutes without mouse or key, out after 20.</summary>
        private void Idle(int dt)
        {
            Vector3 mouse = Input.mousePosition;
            if (mouse != lastMouse || keyPressed) { lastMouse = mouse; keyPressed = false; idleMs = 0; return; }
            int before = idleMs; idleMs += dt;
            foreach (int m in new[] { 10, 15 })
                if (before < m * Minute && idleMs >= m * Minute) { Line("*Error*", "You have been idle for " + m + " minutes, you will be disconnected if you are idle for more than 20 minutes."); return; }
            if (before < 20 * Minute && idleMs >= 20 * Minute) { Line("*Error*", "You have been idle for 20 minutes, disconnecting."); LeaveGame(); }
        }

        public override void DrawUi() { if (Event.current.type == EventType.KeyDown) keyPressed = true; }

        // ---- teleport: Player.teleportTo ----

        public int MsUntilTeleport => Math.Max(0, nextTeleportAt - Timer);

        public bool TeleportTo(Entity player)
        {
            const int paused = 21, invisible = 13;
            var me = Ctx.World.Player;
            if (me == null || player == null) return false;
            if (me.Condition(paused)) { Line("*Error*", "Can not teleport while paused."); return false; }
            int wait = MsUntilTeleport;
            if (wait > 0) { Line("*Error*", "You can not teleport for another " + (wait / 1000 + 1) + " seconds."); return false; }
            if (player.Condition(paused) || player.Condition(invisible))
            {
                if (player.Condition(invisible)) Line("*Error*", "Can not teleport to " + player.Name + " while they are invisible.");
                Line("*Error*", "Can not teleport to " + player.Name);
                return false;
            }
            Send(new Teleport { ObjectId = player.Id });
            nextTeleportAt = Timer + TeleportWaitMs;
            return true;
        }

        // ---- locked and ignored players: Party ----

        private void OnAccountList(AccountList p)
        {
            if (p.ListId == 1) ignored.Clear(); // setIgnores starts over, setStars adds
            if (p.ListId != 0 && p.ListId != 1) return;
            foreach (string id in p.AccountIds) if (int.TryParse(id, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) (p.ListId == 0 ? starred : ignored).Add(n);
        }

        public bool IsStarred(Entity player) => player != null && starred.Contains(player.Int(StatType.AccountId));
        public bool IsIgnored(Entity player) => player != null && ignored.Contains(player.Int(StatType.AccountId));
        public void SetStarred(Entity player, bool on) => SetList(0, starred, player, on);
        public void SetIgnored(Entity player, bool on) => SetList(1, ignored, player, on);
        private void SetList(int list, HashSet<int> ids, Entity player, bool on)
        {
            int id = player.Int(StatType.AccountId);
            if (on) ids.Add(id); else ids.Remove(id);
            Send(new EditAccountList { ListId = list, Add = on, ObjectId = player.Id });
        }

        // ---- servers ----

        public IReadOnlyList<ServerInfo> Servers => account.ServerModel.Servers;
        private string preferredHere;
        public string PreferredServer
        {
            get => Option("preferredServer", preferredHere);
            set { preferredHere = value; Ctx.Get<IOptions>()?.Set("preferredServer", value); }
        }

        /// <summary>ServersScreen.request: a reply without servers, or none at all, leaves an empty list.</summary>
        public void RefreshServers(Action done) => account.Request("/app/serverList", null, 0, false, (ok, body) =>
        {
            System.Xml.Linq.XElement x = null;
            if (ok) try { x = System.Xml.Linq.XElement.Parse(body); } catch (System.Xml.XmlException) { }
            account.ServerModel.SetServers(x); done?.Invoke();
        });

        // ---- charIdUseMap, kept as "id:ms,id:ms" in the options ----

        private Dictionary<int, double> Played() => PlayedMap.Parse(Option("charIdUseMap", playedHere));
        public double LastPlayed(int id) => Played().TryGetValue(id, out double at) ? at : 0;
        private void MarkPlayed(int id) { var all = Played(); all[id] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); SavePlayed(PlayedMap.Format(all)); }
        internal void ForgetPlayed() => SavePlayed("");
        private void SavePlayed(string s) { playedHere = s; Ctx.Get<IOptions>()?.Set("charIdUseMap", s); }

        public override void Quit() => Disconnect();
    }
}
