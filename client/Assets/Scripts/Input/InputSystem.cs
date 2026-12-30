using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Controls
{
    /// <summary>
    /// The AIR client's MapUserInput: what each key and the mouse do in the game. Keys go by their Flash code, so a rebound key works at once.
    /// What belongs to the HUD or the chat is only reported (IInput.Pressed) and done there.
    /// </summary>
    [GameSystem(30)]
    public sealed class InputSystem : GameSystem, IInput
    {
        private const ulong Unstable = 536870912;
        // Windows' usual key repeat; Flash repeats keyDown with it, and only for the key pressed last.
        private const int RepeatDelay = 500, RepeatEvery = 33;
        private static readonly HashSet<string> chatKeys = new HashSet<string> { "chat", "chatCommand", "tell", "guildChat", "partyChat", "scrollChatUp", "scrollChatDown" };
        private static readonly HashSet<string> mapKeys = new HashSet<string> { "useInvSlot1", "useInvSlot2", "useInvSlot3", "useInvSlot4", "useInvSlot5", "useInvSlot6", "useInvSlot7", "useInvSlot8", "useHealthPotion", "useMagicPotion", "switchTabs", "miniMapZoomIn", "miniMapZoomOut" };

        private readonly List<int> held = new List<int>(), down = new List<int>(), up = new List<int>();
        private bool left, right, forward, back, rotateLeft, rotateRight, mouseDown, autofire, specialDown;
        private bool playerEnabled = true, hotKeysEnabled = true, typing, captured, focused = true;
        private int repeatCode, repeatAt, spent; private float wheel;
        private IOptions options; private MovementSystem movement; private ICombat combat; private IWorldView view;

        protected override void Init() { Ctx.Provide<IInput>(this); }
        public override void Start() { options = Ctx.Get<IOptions>(); movement = Ctx.Get<IMovement>() as MovementSystem; combat = Ctx.Get<ICombat>(); view = Ctx.Get<IWorldView>(); }
        public override void EnterWorld() { playerEnabled = hotKeysEnabled = true; specialDown = false; Clear(); } // a new GameSprite has a new MapUserInput
        public override void LeaveWorld() => Clear();

        // ---- for the others
        public Vector2 StageMouse => World3D.FirstPerson.Looking ? World3D.FirstPerson.Middle : StageUi.FromScreen(UnityEngine.Input.mousePosition);
        public Vector2 MapMouse => view != null && view.StagePerUnit > 0 ? view.Aim(StageMouse) : StageMouse - new Vector2(StageUi.PanelX / 2, 325);
        public int Analog => MoveReport.Analog(left, right, forward, back);
        public bool Captured { get => captured || typing; set => captured = value; }
        public bool PlayerEnabled { get => playerEnabled; set { if (playerEnabled == value) return; playerEnabled = value; Clear(); } }
        public bool HotKeysEnabled { get => hotKeysEnabled; set { if (hotKeysEnabled == value) return; hotKeysEnabled = value; Clear(); } }

        private int Code(string key) => options == null ? 0 : options.Get(key, 0);
        private bool Is(string key, int code) => code != 0 && Code(key) == code;
        private bool InOptions => options != null && options.OptionsOpen;

        public bool Pressed(string key)
        {
            if (InOptions) return false;
            if (wheel != 0 && key == (wheel > 0 ? "miniMapZoomIn" : "miniMapZoomOut")) return true;
            if (mapKeys.Contains(key) && !hotKeysEnabled) return false;
            int code = Code(key); if (code == 0) return false;
            if (chatKeys.Contains(key)) return up.Contains(code) && (key == "tell" || !Captured);
            return down.Contains(code) && (!Captured || WhileTyping(code));
        }

        public bool Held(string key) => !Captured && !InOptions && KeyCodes.Held(Code(key));

        public void Clear()
        {
            left = right = forward = back = rotateLeft = rotateRight = mouseDown = autofire = false;
            SetPlayerMovement();
        }

        public void Spend(int code) => spent = code;

        /// <summary>F1 to F12 and Insert work while a text field has the focus.</summary>
        private static bool WhileTyping(int code) => code >= 112 && code <= 123 || code == 45;

        public override void Tick(int now, int dt)
        {
            down.Clear(); up.Clear(); wheel = UnityEngine.Input.mouseScrollDelta.y;
            if (wheel != 0 && KeyCodes.Held(17) && (options?.Get("MouseWheelMScale", true) ?? true)) { if (Ctx.Screen == Screen.Game && !InOptions && Application.isFocused) ZoomBy(wheel > 0 ? 1 : -1); wheel = 0; }
            if (Application.isFocused != focused) { focused = Application.isFocused; if (!focused) { Clear(); held.Clear(); repeatCode = spent = 0; } } // onDeactivate
            if (!focused) return;
            for (int i = held.Count - 1; i >= 0; i--)
                if (!KeyCodes.Held(held[i])) { int code = held[i]; held.RemoveAt(i); if (repeatCode == code) repeatCode = 0; if (spent == code) spent = 0; else up.Add(code); if (!InOptions) KeyUp(code); }
            if (UnityEngine.Input.anyKeyDown)
                foreach (int code in KeyCodes.Known)
                    if (KeyCodes.Down(code)) { if (!held.Contains(code)) held.Add(code); repeatCode = code; repeatAt = now + RepeatDelay; KeyDown(code); }
            if (repeatCode != 0 && now >= repeatAt) { repeatAt = now + RepeatEvery; KeyDown(repeatCode); }
            if (!UnityEngine.Input.GetMouseButton(0)) mouseDown = false;

            // onEnterFrame
            if (playerEnabled && (mouseDown || autofire) && Ctx.World.Player is Entity me && Ctx.Screen == Screen.Game)
                combat?.Shoot((me.Conditions & Unstable) != 0 ? Random.value * 360 : MouseAngle());
        }

        private float MouseAngle() { var m = view != null ? view.Aim(StageMouse, 0.5f) : MapMouse; return Mathf.Atan2(m.y, m.x); /* shots fly half a tile up */ }

        private void KeyDown(int code)
        {
            if (InOptions) { (options as OptionsSystem)?.KeyDown(code); return; } // the options screen stops the event
            down.Add(code);
            if (!hotKeysEnabled || Captured && !WhileTyping(code) || Ctx.Screen != Screen.Game) return;
            if (Is("options", code)) options.OpenOptions();
            var me = Ctx.World.Player; if (me == null) return;
            bool unstable = (me.Conditions & Unstable) != 0; string map = Ctx.World.Info.Name;
            if (Is("moveUp", code)) forward = true;
            else if (Is("moveDown", code)) back = true;
            else if (Is("moveLeft", code)) left = true;
            else if (Is("moveRight", code)) right = true;
            else if (Is("rotateLeft", code)) { if (options.Get("allowRotation", true)) rotateLeft = true; }
            else if (Is("rotateRight", code)) { if (options.Get("allowRotation", true)) rotateRight = true; }
            else if (Is("resetToDefaultCameraAngle", code)) { options.Set("cameraAngle", options.Get("defaultCameraAngle", OptionsStore.DefaultAngle)); if (view != null) view.CameraAngle = options.Get("cameraAngle", 0f); }
            else if (Is("useSpecial", code))
            {
                // A held key asks again with each repeat until the ability went off, then waits for its release.
                if (!specialDown && combat != null && combat.UseAbility(unstable ? new Vector2(Random.value * 600 - 300, Random.value * 600 - 300) : MapMouse, true)) specialDown = true;
            }
            else if (Is("autofireToggle", code)) autofire = !autofire;
            else if (Is("zoomIn", code)) ZoomBy(1);
            else if (Is("zoomOut", code)) ZoomBy(-1);
            else if (Is("togglePerformanceStats", code)) Flip("showStatistics");
            else if (Is("escapeToNexus", code)) { if (Already(map, "Nexus", "Nexus")) return; Ctx.Get<ISession>()?.Nexus(); options.Set("needsRandomRealm", false); }
            else if (Is("toggleCentering", code)) Flip("centerOnPlayer");
            else if (Is("reconVault", code)) { if (Already(map, "Vault", "Vault")) return; Say("/vault"); }
            else if (Is("reconRealm", code)) { if (Already(map, "Realm", "Realm")) return; Say("/realm"); }
            else if (Is("GPURenderToggle", code)) Flip("GPURender");
            else if (Is("uiQualityToggle", code)) Flip("uiQuality");
            else if (Is("reconGuildHall", code)) { if (Already(map, "GuildHall", "Guild Hall")) return; Say("/ghall"); }
            else if (Is("partyInviteWorld", code)) Say("/psummon");
            else if (Is("partyJoinWorld", code)) Say("/paccept");
            SetPlayerMovement();
        }

        private void KeyUp(int code)
        {
            if (Is("moveUp", code)) forward = false;
            else if (Is("moveDown", code)) back = false;
            else if (Is("moveLeft", code)) left = false;
            else if (Is("moveRight", code)) right = false;
            else if (Is("rotateLeft", code)) rotateLeft = false;
            else if (Is("rotateRight", code)) rotateRight = false;
            else if (Is("useSpecial", code) && specialDown)
            {
                specialDown = false;
                if (Ctx.World.Player is Entity me) combat?.UseAbility((me.Conditions & Unstable) != 0 ? new Vector2(Random.value * 600 - 300, Random.value * 600 - 325) : MapMouse, false);
            }
            SetPlayerMovement();
        }

        private void ZoomBy(int way) => options?.Set("mscale", Zoom.Next(options.Get("mscale", 1.0), way));
        private void Flip(string option) => options.Set(option, !options.Get(option, false));
        private void Say(string text) => Ctx.Send(new PlayerText { Text = text });
        private bool Already(string map, string name, string shown) { if (map != name) return false; Ctx.Get<IChat>()?.Line("*Error*", "You're already are in the " + shown + "..."); return true; }

        private void SetPlayerMovement()
        {
            int N(bool b) => b ? 1 : 0;
            if (playerEnabled) movement?.SetInput(N(rotateRight) - N(rotateLeft), N(right) - N(left), N(back) - N(forward)); else movement?.SetInput(0, 0, 0);
        }

        /// <summary>MapUserInput.onMouseDown, for a click that no control on top of the world took.</summary>
        internal void WorldMouseDown(bool shift)
        {
            GUIUtility.keyboardControl = 0; // as in Flash, a click beside the text field takes its focus
            if (!(Ctx.World.Player is Entity me) || !playerEnabled) return;
            bool unstable = (me.Conditions & Unstable) != 0;
            if (shift)
            {
                int item = me.Item(1); if (item == -1 || Ctx.Get<IGameData>()?.Object(item)?.Xml?.Element("EndMpCost") != null) return;
                combat?.UseAbility(unstable ? new Vector2(Random.value * 600 - 300, Random.value * 600 - 325) : MapMouse, true);
                return;
            }
            combat?.Shoot(MouseAngle()); mouseDown = true;
        }

        internal void SetTyping(bool on) => typing = on;
    }

    /// <summary>Sees each GUI event last, so a mouse press that is still unused fell on the world. Also notices a text field with the focus.</summary>
    [GameSystem(2000)]
    public sealed class WorldClickSystem : GameSystem
    {
        private InputSystem input;
        public override void Start() => input = Ctx.Get<IInput>() as InputSystem;

        public override void DrawUi()
        {
            var e = Event.current; if (input == null) return;
            if (e.type == EventType.Repaint) input.SetTyping(GUIUtility.keyboardControl != 0 && GUI.GetNameOfFocusedControl().Length > 0);
            if (e.type != EventType.MouseDown || e.button != 0 || Ctx.Screen != Screen.Game) return;
            if (Ctx.Get<IOptions>()?.OptionsOpen == true || Ctx.Get<IDialogs>()?.Open == true) return;
            var panel = Ctx.Get<IInventory>()?.SidePanel ?? new Rect(StageUi.PanelX, 0, StageUi.PanelWidth, StageUi.Height);
            if (!panel.Contains(e.mousePosition)) input.WorldMouseDown(e.shift);
        }
    }
}
