using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn
{
    // Each interface has one owner (docs/PORT-SPEC.md). Add members to your own; ask the merge session to change another's.

    /// <summary>Part "data".</summary>
    public interface IGameData
    {
        bool Ready { get; } float Progress { get; }
        ObjectDef Object(int type); ObjectDef Object(string id); GroundDef Ground(int type);
        IEnumerable<ObjectDef> Objects { get; }

        // Every member may be called before Ready: the first call then waits for the XML (under a second).
        GroundDef Ground(string id); IEnumerable<GroundDef> Grounds { get; }
        /// <summary>The player classes in the AIR client's order (ObjectLibrary.playerChars_), and what a hexed player can look like.</summary>
        IReadOnlyList<ObjectDef> Classes { get; } IReadOnlyList<ObjectDef> Hexable { get; }
        IReadOnlyList<SkinDef> Skins { get; }
        IReadOnlyList<SkillNodeDef> SkillNodes { get; }
        /// <summary>The EquipmentSet with this type (an item's setType), or null.</summary>
        System.Xml.Linq.XElement EquipmentSet(int type);
        /// <summary>ObjectLibrary.getPetDataXMLByType: a pet, pet ability or pet behaviour, or null.</summary>
        System.Xml.Linq.XElement PetXml(int type);
        RegionDef Region(int type); ParticleDef Particle(string id);
        /// <summary>The portal that leads to a dungeon by its DungeonName, or null.</summary>
        ObjectDef DungeonPortal(string dungeon);
        /// <summary>The classes that can use an item (ObjectLibrary.usableBy); null when that says nothing about it.</summary>
        List<ObjectDef> UsableBy(ObjectDef item);
        /// <summary>Any other XML of StreamingAssets/Data by its name without ".xml" (EmotesXML, TutorialScriptCXML), or null. Read each time.</summary>
        System.Xml.Linq.XElement Xml(string name);
    }

    /// <summary>A rectangle of a texture. Texture is point filtered; Uv is in Unity's bottom-up order.</summary>
    public struct SpriteRef { public Texture2D Texture, Mask; public Rect Uv, MaskUv; public int Width, Height; public bool Valid => Texture != null; }
    public enum CharAction { Stand, Walk, Attack }

    /// <summary>Part "data": sprite sheets, animated characters, models, dyes.</summary>
    public interface ISprites
    {
        SpriteRef Get(string sheet, int index);
        /// <summary>The object's icon or still picture (portrait frame for characters).</summary>
        SpriteRef Of(ObjectDef def, int seed = 0);
        /// <summary>A character frame. facing is radians on screen; flip means draw mirrored. phase is 0..1 through the action.</summary>
        SpriteRef Character(string sheet, int index, float facing, CharAction action, float phase, out bool flip);
        Mesh Model(string name);

        // Lookups make no garbage. Ask again every frame instead of keeping a SpriteRef of a dyed picture: its texture is reused.
        // Width and Height are the art's own pixels (8 for a small character), also for a dyed picture, whose texture is 5 times finer.
        // A character's second attack frame is three cells wide, the body in the middle. flip is always false: every frame is drawn out.

        /// <summary>A def's picture. seed picks one of a RandomTexture: the object's id, or for a tile what Square uses.</summary>
        SpriteRef Of(TextureDef texture, int seed = 0);
        /// <summary>A character frame dyed with Tex1 and Tex2 (0: no dye).</summary>
        SpriteRef Character(string sheet, int index, float facing, CharAction action, float phase, int tex1, int tex2);
        /// <summary>The picture dyed through its mask, or as it is when it has none or both dyes are 0.</summary>
        SpriteRef Dye(SpriteRef sprite, int tex1, int tex2);
        /// <summary>Whether an AnimatedTexture or skin of this name and index exists.</summary>
        bool HasCharacter(string sheet, int index);
        /// <summary>The most common colour, 0xRRGGBB (GameObject.getColor: the minimap's colour of a thing without one).</summary>
        int CommonColor(SpriteRef sprite);
        /// <summary>The picture alone on a repeating texture of its own, for models whose u and v leave 0..1.</summary>
        Texture2D Alone(SpriteRef sprite);
        /// <summary>A whole picture of StreamingAssets/Sheets by its name, with or without ".png" (UI backgrounds, the UI atlas), or null.</summary>
        Texture2D Picture(string name);
        /// <summary>A model's faces, or null. Model gives the same as a mesh: x east, y south, z up, v turned for Unity, corners not shared, submesh 1 the Solid faces.</summary>
        ModelDef Shape(string name);
    }

    /// <summary>Part "session": account, connection, world state.</summary>
    public interface ISession
    {
        bool InWorld { get; }
        void Send(OutPacket p); void Queue(OutPacket p);
        void EnterGame(int charId); void CreateCharacter(int classType, int skinType);
        void Nexus(); void Logout();
        /// <summary>Synced randomness seeded by MapInfo (com.company.util.Random), as the AIR client's rand_.</summary>
        uint Seed { get; }
        /// <summary>The AIR client's rand_ and evasionRand_, one of each per world. The server draws the same numbers: draw only where the AIR client does.</summary>
        Session.GameRandom Rand { get; } Session.GameRandom EvasionRand { get; }
        /// <summary>gs_.closed: leave the world for the character screen (options "Home", character changer, idle kick).</summary>
        void LeaveGame();
        /// <summary>Player.teleportTo with its 10 s wait and its chat errors. False when refused.</summary>
        bool TeleportTo(Entity player); int MsUntilTeleport { get; }
        /// <summary>The Party lists of AccountList (lock and ignore); setting one tells the server.</summary>
        bool IsStarred(Entity player); bool IsIgnored(Entity player); void SetStarred(Entity player, bool on); void SetIgnored(Entity player, bool on);
        /// <summary>LiveServerModel. PreferredServer is the option of that name; RefreshServers asks /app/serverList.</summary>
        IReadOnlyList<Session.ServerInfo> Servers { get; } string PreferredServer { get; set; } void RefreshServers(Action done);
        /// <summary>When a character was last played on this PC (ms since 1970, 0 never): Parameters.data_.charIdUseMap.</summary>
        double LastPlayed(int charId);
        /// <summary>The Ping packet's round trip time, for the statistics display.</summary>
        int PingMs { get; }
    }

    /// <summary>Part "input", asked by "session" for each Move (GameServerConnection.move). While nobody provides it a Move says "standing still"
    /// and everything jumps to its server position; once it is there, only it changes Entity.X and Y after an entity was added.</summary>
    public interface IMovement
    {
        /// <summary>MapUserInput.analog(): x &lt;&lt; 4 | y, each 0, 1 or 2; 17 at rest.</summary>
        int Analog { get; }
        /// <summary>Parameters.encodeAngle() and encodeMousePos().</summary>
        int CameraByte { get; } int MouseXByte { get; } int MouseYByte { get; }
        /// <summary>MoveRecords: the records since LastClearTime (-1 at first), oldest first. Session picks which go into the Move.</summary>
        IReadOnlyList<MoveRecord> Records { get; } int LastClearTime { get; } void ClearRecords(int time);
        /// <summary>Player.onMove, right after the Move was sent (teleporters, sinking).</summary>
        void OnMove(int time);
        /// <summary>GameObject.onTickPos and onGoto. ServerX and ServerY are already the new ones; LastTickId and LastTickTime are still the old ones in OnTickPos.</summary>
        void OnTickPos(Entity e, float x, float y, int tickTime, int tickId); void OnGoto(Entity e, float x, float y, int time);
    }

    public interface IAccount
    {
        bool LoggedIn { get; } string Email { get; } string Name { get; }
        /// <summary>The last /char/list reply's XML, or null.</summary>
        System.Xml.Linq.XElement CharList { get; }
        event Action Changed;
        void Login(string email, string password, bool remember, Action<string> done); // done(null) is success, else the error
        /// <summary>code is the redeem code, "" without one.</summary>
        void Register(string email, string password, string name, Action<string> done, string code = "");
        void Refresh(Action<string> done);
        /// <summary>Any other app-engine call, signed in. done(ok, body) on the main thread.</summary>
        void Request(string path, IDictionary<string, string> form, Action<bool, string> done);
        /// <summary>The same with AppEngineClient.setMaxRetries, and without guid and password when signed is false (/app/globalNews, /fame/list...).</summary>
        void Request(string path, IDictionary<string, string> form, int retries, bool signed, Action<bool, string> done);
        /// <summary>WebChangePasswordTask.</summary>
        void ChangePassword(string current, string next, Action<string> done);
        /// <summary>WebAccount.clear: forgets the login, on disk too.</summary>
        void Logout();
        /// <summary>InvalidateData and SetScreenWithValidData: go to a screen, first through Loading and /char/list when the list is stale.</summary>
        void Invalidate(); void ShowScreen(Screen screen);
        /// <summary>/app/init's reply, or null. LoadingText is the loading screen's message.</summary>
        System.Xml.Linq.XElement AppInit { get; } string LoadingText { get; }
        /// <summary>StringMap of /app/getLanguageStrings: the text of a key such as "Options.title", or the key itself.</summary>
        string Text(string key);
        /// <summary>http://rotfreborn.xyz:8080, or the offline server while developing. Sounds and music hang below it.</summary>
        string BaseUrl { get; }
    }

    /// <summary>One shot for IWorldView.DrawProjectile. SortKey: shots are drawn in this order (their container type). ShadowSize 0: none.</summary>
    public struct WorldSprite { public SpriteRef Sprite; public float X, Y, Z, Size, Rotation, ShadowSize; public int ShadowRgb, SortKey, GlowRgb; public Color Tint; public bool Flip; }

    /// <summary>Part "world": the camera and drawing of the world.</summary>
    public interface IWorldView
    {
        Vector2 WorldToStage(float x, float y, float z = 0);
        Vector2 StageToWorld(Vector2 stage);
        float CameraAngle { get; set; } void ResetCamera();
        /// <summary>From our character to what a stage point shows at a height, in the AIR client's map units as its flat view would lay them: map.mouseX and mouseY.</summary>
        Vector2 Aim(Vector2 stage, float z = 0);
        /// <summary>StageUi units per AIR map unit (a tile is 50 of those), and the camera's centre on the stage.</summary>
        float StagePerUnit { get; } Vector2 PlayerStage { get; }
        Camera Camera { get; }
        /// <summary>A BasicObject of visible_ (particles), for this frame: call it in Tick. Sorted with the objects by its ground point (x, y), centred on (x, y, z),
        /// one texel 5 * size / 100 units, turned clockwise in radians. Its picture is copied once per texture and place, so reuse textures.</summary>
        void DrawSprite(SpriteRef sprite, float x, float y, float z, float size, float rotation, Color tint, bool flip = false);
        /// <summary>A Projectile of visibleProj_, for this frame: above all objects, outlined, its shadow below them.</summary>
        void DrawProjectile(in WorldSprite sprite);
        /// <summary>Map.addStatusText (CharacterStatusText): text that rises from an object. randomized as for damage. QueueText shows one after the other (QueuedStatusText).</summary>
        void StatusText(Entity e, string text, int rgb, int lifetimeMs, int delayMs = 0, bool randomized = false);
        void QueueText(Entity e, string text, int rgb, int lifetimeMs, int delayMs = 0);
        /// <summary>SpeechBalloon. Balloons of Text packets come by themselves. hideable: gone with the option textBubbles off.</summary>
        void SpeechBalloon(Entity e, string text, int back, int outline, int textRgb, int seconds, bool hideable = true);
        /// <summary>GameObject.drawn_: whether it was in view in the last frame.</summary>
        bool IsDrawn(Entity e);
        /// <summary>camera_.startJitter (ShowEffect 14).</summary>
        void StartJitter();
    }

    /// <summary>Part "combat".</summary>
    public interface ICombat
    {
        /// <summary>Fire the worn weapon toward a screen angle (radians), if its rate allows.</summary>
        void Shoot(float angle);
        /// <summary>useAltWeapon. target is the AIR client's map.mouseX and mouseY (from the player's spot on screen); start false is the key's release.</summary>
        bool UseAbility(Vector2 target, bool start);
        void FloatText(Entity e, string text, Color color, int lifetimeMs = 1000);
        /// <summary>rtHp_: the health the server last named, less every hit shown since.</summary>
        int HpLeft(Entity e);
        /// <summary>A quest enemy, chest or ForceDamageIndicator object was hurt: gs_.bossHealthBar.setGameObject.</summary>
        event Action<Entity> BossHit;
    }

    /// <summary>Part "input".</summary>
    public interface IOptions
    {
        /// <summary>Values of the AIR client's Parameters.data_ by its own key names.</summary>
        T Get<T>(string key, T fallback); void Set<T>(string key, T value); event Action<string> Changed;
        void OpenOptions(); void CloseOptions(); bool OptionsOpen { get; }
        /// <summary>The key's name as the AIR client writes it ("Space", "0"), from KeyCodes.CharCodeStrings.</summary>
        string KeyName(string key);
    }

    /// <summary>Keys by their option name ("interact", "useInvSlot1"). Poll in Tick.</summary>
    public interface IInput
    {
        /// <summary>A keyDown event of that key this frame, repeats of a held key included; false while typing or in the options. The wheel presses the two
        /// miniMapZoom keys. The chat keys (chat, chatCommand, tell, guildChat, partyChat, scrollChatUp, scrollChatDown) come on key up, as the AIR TextBox's.</summary>
        bool Pressed(string key);
        bool Held(string key);
        Vector2 StageMouse { get; }
        /// <summary>The AIR client's gs_.map.mouseX and mouseY: from the player's spot on screen, in its map units (a tile is 50).</summary>
        Vector2 MapMouse { get; }
        /// <summary>Somebody types. A focused GUI control with a name (GUI.SetNextControlName) counts without setting it.</summary>
        bool Captured { get; set; }
        /// <summary>mui_.setEnablePlayerInput and setEnableHotKeysInput: the full screen windows (market, runes...) set both false while open.</summary>
        bool PlayerEnabled { get; set; } bool HotKeysEnabled { get; set; }
        /// <summary>mui_.clearInput: every held key and the mouse button count as released.</summary>
        void Clear();
        /// <summary>The key (Flash code) that is down has done its work: letting it go is not reported.</summary>
        void Spend(int code);
    }

    /// <summary>
    /// Part "hud": tooltips. Call one in DrawUi in every event while the mouse is over the thing; it follows the mouse, lies above everything and goes away
    /// when nobody calls any more. The last call of a frame wins.
    /// </summary>
    public interface ITooltips
    {
        /// <summary>EquipmentToolTip. itemData: the slot's JSON or null. owner: whose item it is (the player: "Double-Click to equip"), null for a shop or the market.</summary>
        void Item(int type, string itemData, Entity owner = null);
        /// <summary>TextToolTip(3552822, 10197915, title, body, 200). title or body may be null.</summary>
        void Text(string title, string body);
        void Text(string title, string body, int width, uint back = 0x363636, uint line = 0x9B9B9B);
        /// <summary>PlayerToolTip (party panel), PlayerGroupToolTip (minimap, arrows), MiniMapQuestToolTip, RankToolTip.</summary>
        void Player(Entity player); void Players(IReadOnlyList<Entity> players); void Quest(Entity quest); void Rank(int stars);
        /// <summary>Any other: width x height units of content that draw makes at 0,0, in the usual ToolTip box.</summary>
        void Custom(float width, float height, Action draw, uint back = 0x363636, uint line = 0xFFFFFF, float backAlpha = 1);
    }
    public interface IInventory
    {
        /// <summary>slot 4-11 inventory, 12-19 backpack: wear it or use it, as its number key; 254 and 255 drink a potion of the stacks.</summary>
        void Use(int slot);
        /// <summary>GameServerConnection.invSwap between two objects' slots, shown at once.</summary>
        void Swap(SlotObject a, SlotObject b);
        void Drop(int slot);
        /// <summary>The side panel in stage units, from the top of the window to its bottom.</summary>
        Rect SidePanel { get; }
        /// <summary>Credits' fame button in the Nexus was clicked: the AIR client opens FameContentPopup. Part "screens" listens.</summary>
        event Action FameClicked;
        /// <summary>The item tiles, for grids elsewhere: Tiles.Equipped(x, y, entity, false) and so on.</summary>
        IItemGrids Tiles { get; }
    }
    /// <summary>EquippedGrid, InventoryGrid and ContainerGrid with their tooltips; x, y is the corner, tiles are 40 with 4 between. interactive: with drag, clicks and packets.</summary>
    public interface IItemGrids
    {
        void Equipped(float x, float y, Entity owner, bool interactive);
        /// <summary>first: 4 for the inventory, 12 for the backpack.</summary>
        void Inventory(float x, float y, Entity owner, int first, bool interactive);
        void Container(float x, float y, Entity owner);
    }
    /// <summary>What the HUD asks part "combat" (which provides it): Player.nextAltAttack_ in Ctx.Now's ms, and Parameters.DamageCounter, our damage to an enemy so far.</summary>
    public interface ICombatHud { int NextAbility { get; } int DamageTo(int objectId); }

    /// <summary>Part "social": the chat lines, and the panel under the inventory for whatever is near (portals, vendors, players).</summary>
    public interface IChat { void Line(string name, string text, Color? color = null); void Open(string prefix = ""); void Say(string text); }
    /// <summary>
    /// Part "social": the panel under the inventory (AIR InteractPanel). It shows the interactive object nearest to the player (closer than 1 tile),
    /// else the party panel. Other parts register the classes they draw, from Start: Ctx.Get&lt;IPanels&gt;()?.Register(this, "Merchant", "MarketNPC").
    /// </summary>
    public interface IPanels
    {
        /// <summary>classes: the object XML's Class. A later Register of the same class replaces the earlier one.</summary>
        void Register(IPanelProvider provider, params string[] classes);
        /// <summary>The object whose panel is shown, or null while it is the party panel or an invite.</summary>
        Entity Current { get; }
    }

    /// <summary>Draws the panel of one kind of interactive object, as the AIR object's getPanel does.</summary>
    public interface IPanelProvider
    {
        /// <summary>Every OnGUI event while e is nearest. The call comes inside Ui.Panel(), so in the side panel's units; area is the AIR Panel: 188 x 84 at 6, 508. Its middle is also the side panel's.</summary>
        void DrawPanel(Entity e, Rect area);
        /// <summary>The interact key was pressed while e's panel is shown and nobody is typing. Buttons in the panel are the provider's own.</summary>
        void Interact(Entity e);
        /// <summary>e's panel appeared (true) or went away (false): the AIR panel's addedToStage and removedFromStage.</summary>
        void PanelShown(Entity e, bool shown);
    }

    /// <summary>Part "social": who is locked, ignored, in our party or guild, teleporting to players, the menus on players and quests, and trading.</summary>
    public interface ISocial
    {
        /// <summary>Player.starred_, ignored_, isPartyMember_ (name colour 0xD98EFF) and isFellowGuild_ (0xA6FF5D). The party colour wins over the guild's.</summary>
        bool Locked(Entity e); bool Ignored(Entity e); bool PartyMember(Entity e); bool GuildMate(Entity e);
        /// <summary>Player.isHiddenByHideList: the option Hide Players leaves them out, with their shots; the minimap still shows them. Never ourselves.</summary>
        bool Hidden(Entity e);
        /// <summary>Player.teleportTo: checks pause, cooldown and invisibility, says why not in the chat, else sends Teleport.</summary>
        bool Teleport(Entity to);
        /// <summary>Ms until the next teleport is allowed (Player.msUtilTeleport).</summary>
        int TeleportWait { get; }
        /// <summary>Open PlayerMenu, PlayerGroupMenu (minimap, arrows) or MiniMapQuestMenu at the mouse. One menu is open at a time.</summary>
        void PlayerMenu(Entity player); void PlayersMenu(IReadOnlyList<Entity> players); void QuestMenu(Entity quest);
        bool MenuOpen { get; }
        /// <summary>The trade panel covers the side panel from y 200 down: the HUD hides everything there (HUDView.startTrade).</summary>
        bool Trading { get; }
    }

    /// <summary>Part "screens".</summary>
    public interface IDialogs
    {
        void Message(string title, string text, string button = "Ok", Action done = null); bool Open { get; }
        /// <summary>"no" is the left button, as nearly everywhere in the AIR client; yesLeft for the market's (DialogUtils.returnDialog).</summary>
        void Ask(string title, string text, string yes, string no, Action onYes, bool yesLeft = false);
        /// <summary>FameContentPopup of our own character in the world (CreditDisplay's fame button).</summary>
        void FameOverview();
    }

    /// <summary>Part "audio".</summary>
    public interface IAudio
    {
        /// <summary>SoundEffectLibrary.play by the XML's name ("monster/default_hit"); weapon: its third argument false, then the option playPewPew decides instead of playSFX.</summary>
        void Sfx(string name, float volume = 1, bool weapon = false);
        /// <summary>Music.load: "Menu", MapInfo's and SwitchMusic's names. Session asks for those; PlaySound packets are played here.</summary>
        void Music(string name);
        /// <summary>The loudspeaker of the menus (SoundIcon): on while music or effects are; Toggle switches music, effects and weapon sounds together.</summary>
        bool SoundOn { get; } void ToggleSound();
    }
}
