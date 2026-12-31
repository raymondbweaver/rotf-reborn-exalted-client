using System.Collections.Generic;

namespace RotfReborn.Controls
{
    /// <summary>One entry of the options screen: a key, a choice, the volume slider, or a gap.</summary>
    public sealed class OptionEntry
    {
        public enum Kinds { Gap, Key, Choice, Slider }
        public Kinds Kind; public string Name, Text, Tip; public string[] Labels; public object[] Values; public float Dx, Dy; public bool ModernOnly;
    }

    /// <summary>What the AIR client's Options puts on each tab, in its order and words (add...Options). Two columns, left to right. The last tab is ours.</summary>
    public static class OptionsPages
    {
        public static readonly string[] Tabs = { "Controls", "Hot Keys", "Chat", "Graphics", "Sound", "Misc", "Recon", "Display" };
        private static readonly string[] onOff = { "On", "Off" }; private static readonly object[] trueFalse = { true, false };

        private static OptionEntry Key(string name, string text, string tip) => new OptionEntry { Kind = OptionEntry.Kinds.Key, Name = name, Text = text, Tip = tip };
        private static OptionEntry Switch(string name, string text, string tip) => Choice(name, onOff, trueFalse, text, tip);
        private static OptionEntry Choice(string name, string[] labels, object[] values, string text, string tip) => new OptionEntry { Kind = OptionEntry.Kinds.Choice, Name = name, Labels = labels, Values = values, Text = text, Tip = tip };
        /// <summary>The Exalted look's plainer words for what is ours (the Display tab): the row's text, and its choices where they needed it. The original's options keep the names players know.</summary>
        public static readonly Dictionary<string, (string text, string[] labels)> Clearer = new Dictionary<string, (string, string[])>
        {
            ["mscale"] = ("World Zoom", null), ["MouseWheelMScale"] = ("Zoom with Ctrl + Wheel", null), ["windowMode"] = ("Window Mode", new[] { "Window", "Borderless", "Full Screen" }), ["fullscreenKey"] = ("Full Screen On/Off", null), ["vSync"] = ("Vertical Sync", new[] { "Off", "On", "Half Rate" }), ["cursorScale"] = ("Mouse Cursor Size", null),
            ["hpBarsFor"] = ("Show Health Bars Of", new[] { "Everyone", "Enemies", "Only Me", "Me + Enemies", "Players" }), ["firstPersonKey"] = ("Switch First / Third Person", null), ["lookSpeed"] = ("Mouse Look Speed", new[] { "Slow", "Normal", "Fast", "Very Fast" }), ["viewMode"] = ("Camera View", new[] { "Flat, Original", "Flat, Magic", "3D from Above", "First Person" }), ["viewKey"] = ("Switch Camera View", null),
            ["allyShotsDeep"] = ("Show Other Players' Shots (3D, First Person)", null), ["allyShots"] = ("Show Other Players' Shots (Normal, Magic)", null), ["worldDetail"] = ("3D World Detail", null), ["magicShots"] = ("Look of Shots", new[] { "Real Magic", "Original" }), ["magicGlow"] = ("Glow of Shots", null), ["uiStyle"] = ("Interface Look", new[] { "Exalted", "Classic" }), ["smallConditions"] = ("Small Status Icons", null), ["foldPanel"] = ("Tuck Side Panel Away", null), ["heroRing"] = ("Ring Under My Hero", null),
        };
        /// <summary>Descriptions that name a choice, in the words of <see cref="Clearer"/>.</summary>
        public static readonly Dictionary<string, string> ClearerTips = new Dictionary<string, string>
        {
            ["vSync"] = "Draws in step with the screen, so nothing tears. The FPS option has no effect while it is on. Half Rate draws every second time.",
            ["hpBarsFor"] = "Whose health bars show while Health Bars, on the Graphics page, is on.",
            ["viewMode"] = "Flat, Original is the game as it always looked. Flat, Magic makes the shots real fire, ice and lightning. 3D from Above shows the whole world with depth, sun and shadows. First Person looks through your character's eyes.",
            ["magicShots"] = "Real Magic draws shots as fire, ice, lightning and magic, and blades as slices. Original draws their pictures.",
            ["uiStyle"] = "Exalted draws glass panels, smooth icons and moving bars. Classic is the interface of the old client.",
        };
        private static OptionEntry Mine(OptionEntry o) { o.ModernOnly = true; return o; }
        private static readonly OptionEntry gap = new OptionEntry();
        private static object[] Numbers(params double[] n) { var r = new object[n.Length]; for (int i = 0; i < n.Length; i++) r[i] = n[i]; return r; }

        public static readonly List<OptionEntry>[] Pages =
        {
            new List<OptionEntry>
            {
                Key("moveUp", "Move Up", "Key to will move character up"), Key("moveLeft", "Move Left", "Key to will move character to the left"),
                Key("moveDown", "Move Down", "Key to will move character down"), Key("moveRight", "Move Right", "Key to will move character to the right"),
                Switch("allowRotation", "Allow Camera Rotation", "Toggles whether to allow for camera rotation"), gap,
                Key("rotateLeft", "Rotate Left", "Key to will rotate the camera to the left"), Key("rotateRight", "Rotate Right", "Key to will rotate the camera to the right"),
                Key("useSpecial", "Use Special Ability", "This key will activate your special ability"), Key("autofireToggle", "Autofire Toggle", "This key will toggle autofire"),
                Key("resetToDefaultCameraAngle", "Reset To Default Camera Angle", "This key will reset the camera angle to the default position"),
                Key("togglePerformanceStats", "Toggle Performance Stats", "This key will toggle a display of fps and memory usage"),
                Key("toggleCentering", "Toggle Centering of Player", "This key will toggle the position between centered and offset"),
                Key("firstPersonKey", "First / Third Person", "This key looks through your character's eyes, and back to the view you had. The mouse turns your head; hold Alt to use the mouse on the panel. Red arcs point at shots you cannot see."),
                Key("viewKey", "Switch Camera View", "This key steps through the four views: Normal, Magic, 3D and First Person."),
                Key("interact", "Interact/Buy", "This key will allow you to enter a portal or buy an item"),
                Switch("contextualClick", "Contextual Click", "Toggle the contextual click functionality"),
            },
            new List<OptionEntry>
            {
                Key("useHealthPotion", "Use/Buy Health Potion", "This key will use health potions if available, buy if unavailable"), Key("useMagicPotion", "Use/Buy Magic Potion", "This key will use magic potions if available, buy if unavailable"),
                Key("useInvSlot1", "Use Inventory Slot 1", "Use item in inventory slot 1"), Key("useInvSlot2", "Use Inventory Slot 2", "Use item in inventory slot 1"),
                Key("useInvSlot3", "Use Inventory Slot 3", "Use item in inventory slot 1"), Key("useInvSlot4", "Use Inventory Slot 4", "Use item in inventory slot 1"),
                Key("useInvSlot5", "Use Inventory Slot 5", "Use item in inventory slot 1"), Key("useInvSlot6", "Use Inventory Slot 6", "Use item in inventory slot 1"),
                Key("useInvSlot7", "Use Inventory Slot 7", "Use item in inventory slot 1"), Key("useInvSlot8", "Use Inventory Slot 8", "Use item in inventory slot 1"),
                Key("miniMapZoomIn", "Mini-Map Zoom In", "This key will zoom in the minimap"), Key("miniMapZoomOut", "Mini-Map Zoom Out", "This key will zoom out the minimap"),
                Key("escapeToNexus", "Escape To Nexus", "This key will instantly escape you to the Nexus"), Key("options", "Show Options", "This key will bring up the options screen"),
                Key("switchTabs", "Switch Tabs", "This key will switch from available tabs"),
                Switch("inventorySwap", "Switch item to/from backpack.", "Hold the Ctrl key and click on an item to swap it between your inventory and your backpack."),
            },
            new List<OptionEntry>
            {
                Key("chat", "Activate Chat", "This key will bring up the chat input box"), Key("chatCommand", "Start Chat Command", "This key will bring up the chat with a '/' prepended to allow for commands such as /who, /ignore, etc."),
                Key("tell", "Begin Tell", "This key will bring up a tell (private message) in the chat input box"), Key("guildChat", "Begin Guild Chat", "This key will bring up a guild chat in the chat input box"),
                Key("partyChat", "Begin Party Chat", "This key will bring up a Party Chat in the chat input box"),
                Key("scrollChatUp", "Scroll Chat Up", "This key will scroll up to older messages in the chat buffer"), Key("scrollChatDown", "Scroll Chat Down", "This key will scroll down to newer messages in the chat buffer"),
                Switch("showGlobalChat", "Show Global Chat", "Show or hide player messages in global chat."), Switch("showTellChat", "Show Tell Chat", "Show or hide private messages."),
                Switch("showPartyChat", "Show Party Chat", "Show or hide party messages."), Switch("showGuildChat", "Show Guild Chat", "Show or hide guild messages."),
            },
            new List<OptionEntry>
            {
                Choice("defaultCameraAngle", new[] { "45\u00b0", "0\u00b0" }, Numbers(OptionsStore.DefaultAngle, 0), "Default Camera Angle", "This toggles the default camera angle"),
                Switch("centerOnPlayer", "Center On Player", "This toggles whether the player is centered or offset"), Switch("showQuestPortraits", "Show Quest Portraits", "This toggles whether quest portraits are displayed"),
                Choice("minimapTooltipPriority", new[] { "Quest", "Players" }, new object[] { "Quest", "Players" }, "Minimap Tooltip Priority", "Choose which tooltip is shown when a quest marker and players overlap on the minimap."),
                Choice("toggleBarText", onOff, Numbers(1, 0), "Toggle HP/MP Text", "Always show text value for remaining HP/MP"), Switch("drawShadows", "Draw Shadows", "This toggles whether to draw shadows"),
                Switch("textBubbles", "Draw Text Bubbles", "This toggles whether to draw text bubbles"),
                Switch("showTradePopup", "Show Trade Request Panel", "This toggles whether to show trade requests in the lower-right panel or just in chat."),
                Switch("showGuildInvitePopup", "Show Guild Invite Panel", "This toggles whether to show guild invites in the lower-right panel or just in chat."),
                Choice("cursorSelect", new[] { "Off", "ProX", "X2", "X3", "X4", "Corner1", "Corner2", "Symb", "Alien", "Xhair", "Dystopia+" }, new object[] { "auto", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" }, "Custom Cursor", "Click here to change the mouse cursor. May help with aiming."),
                Switch("GPURender", "Hardware Acceleration", "Enables Hardware Acceleration if your system supports it"), Switch("hpBars", "Health Bars", "This toggles whether to health bars under entities (players & enemies)."),
                Switch("uiQuality", "UI Quality", "Enable High/Low UI Quality."), Choice("hideList", new[] { "Off", "Locked", "Guild", "Party", "L/G/P" }, Numbers(0, 1, 2, 3, 4), "Hide Players", "Hide players on screen"),
                Switch("showTierTag", "Show Tier Tag", "This toggles whether to show tier tags on your gear"),
                Choice("fps", new[] { "60", "75", "120", "144", "165", "240", "360", "580", "Max" }, Numbers(60, 75, 120, 144, 165, 240, 360, 580, -1), "FPS", "Increase or Decrease the framerate."),
                Switch("toggleFullscreen", "Fullscreen Mode", "Changes your game to Fullscreen mode."), Switch("showStatistics", "Performance Stats", "Changes whether or not you see performance stats."),
            },
            new List<OptionEntry>
            {
                Switch("playMusic", "Play Music", "This toggles whether music is played"), gap,
                new OptionEntry { Kind = OptionEntry.Kinds.Slider, Name = "musicVolume", Dx = 90, Dy = 15 }, gap,
                Switch("playSFX", "Play Sound Effects", "This toggles whether sound effects are played"), gap,
                Switch("playPewPew", "Play Weapon Sounds", "This toggles whether weapon sounds are played"),
            },
            new List<OptionEntry>
            {
                Choice("hideParticles", new[] { "World", "Players", "Both", "Off" }, Numbers(0, 1, 2, 3), "Hide Particles", "Choose which particles to hide."),
                Choice("itemDataOutlines", onOff, Numbers(0, 1), "Tooltip Outlines", "Change the outlines of the xml's!"),
                Switch("uiscale", "Element Scaling", "Scales chat and other elements."), Switch("hudscale", "HUD Scaling", "Scales chat and other elements."),
                Switch("damageHpInfo", "Damage HP Info", "If this is enabled, damage will display as -dmg [Health]."),
                Switch("dynamicDamage", "Dynamic Damage Colours", "If this is enabled, damage will change colour depending on the health of the enemy!."),
                Switch("MouseWheelMScale", "Enable Scroll Scale", "Enables using ctrl + scroll to change MScale"),
                Switch("allyShots", "Other Players' Shots (Flat)", "Shows what other players shoot in the Normal and Magic views. Disable this to improve performance."),
                Switch("allyShotsDeep", "Other Players' Shots (3D)", "Shows what other players shoot in the 3D and First Person views, fainter than your own. Disable this to improve performance."),
                Switch("allyDamage", "Ally Damage", "This toggles whether to show damage dealt to and by allies. Disable this to improve performance."),
                Switch("noAllyNotifications", "Disable Ally Notifications", "Disable text notifications above allies."), Switch("projOutline", "Projectile Outline", "Makes projectiles have an outline."),
                Switch("smartProjectiles", "Projectile Direction", "Makes projectiles face the direction they're going."), Switch("HPBarcolors", "Dynamic HP Colors", "Make the background of HPBar and others have color."),
                Switch("dynamicHPcolor", "Dynamic Damage Text", "Makes the damage text change color based on health"),
                Choice("popupScale", new[] { "50%", "75%", "100%", "125%" }, Numbers(0.5, 0.75, 1, 1.25), "Popup Scale", "Changes the size of the loot and passive popups."),
                Choice("chatScale", new[] { "50%", "75%", "100%", "125%", "150%" }, Numbers(0.5, 0.75, 1, 1.25, 1.5), "Chat Scale", "Changes the size of the chat."),
                Choice("containerPreview", new[] { "On", "Hover", "Off" }, Numbers(1, 2, 0), "Container Preview", "Draws the items of a container above it. Hover shows them only under the mouse."),
                Choice("containerPreviewScope", new[] { "Bag", "All" }, Numbers(0, 1), "Container Preview Type", "Bag previews loot bags only. All previews every container."),
            },
            new List<OptionEntry>
            {
                Key("reconGuildHall", "Recon Guild Hall", "Allows you to reconnect to the Guild Hall!"), Key("reconVault", "Recon Vault", "Allows you to reconnect to Vault!"),
                Key("reconRealm", "Recon Realm", "Allows you to reconnect to Realm!"), Key("GPURenderToggle", "GPU Render Toggle", "Enable and Disable the Hardware Acceleration."),
                Key("uiQualityToggle", "UI Quality Toggle", "Enable High/Low UI Quality."), Key("partyInviteWorld", "Invite World Party", "Invite your members Party to your World!"),
                Key("partyJoinWorld", "Join World Party", "Join to the World you were invited!"),
            },
            new List<OptionEntry>
            {
                Key("zoomIn", "Zoom In", "This key will zoom the world in. Ctrl and the mouse wheel do the same."), Key("zoomOut", "Zoom Out", "This key will zoom the world out. Ctrl and the mouse wheel do the same."),
                Choice("mscale", new[] { "50%", "60%", "70%", "85%", "100%", "120%", "140%", "170%", "200%", "250%", "300%" }, Numbers(Zoom.Steps), "Zoom", "How large the world is drawn. The server decides how far you can see, so far out the edges stay black."),
                Switch("MouseWheelMScale", "Ctrl + Scroll Zoom", "Zooms the world with Ctrl and the mouse wheel. Without Ctrl the wheel zooms the mini-map."),
                Choice("windowMode", new[] { "Window", "No Border", "Full" }, Numbers(DisplaySystem.Windowed, DisplaySystem.Borderless, DisplaySystem.Fullscreen), "Window Mode", "A window, a borderless window over the whole screen, or full screen."),
                Key("fullscreenKey", "Toggle Fullscreen", "This key will switch between the window and the full screen mode used last"),
                Choice("vSync", new[] { "Off", "On", "Half" }, Numbers(0, 1, 2), "VSync", "Draws in step with the screen, so nothing tears. The FPS option has no effect while it is on. Half draws every second time."),
                Choice("cursorScale", new[] { "100%", "200%", "300%" }, Numbers(1, 2, 3), "Cursor Size", "Changes the size of the custom cursor."),
                Choice("hpBarsFor", new[] { "All", "Enemies", "Self", "Both", "Allies" }, Numbers(0, 1, 2, 3, 4), "Health Bars For", "Whose health bars show while Health Bars is on. Both is yourself and enemies."),
                Choice("lookSpeed", new[] { "Slow", "Normal", "Fast", "Very fast" }, Numbers(0.6, 1, 1.6, 2.5), "Look Speed", "How fast the mouse turns your head in first person."),
                Choice("viewMode", new[] { "Normal", "Magic", "3D", "First Person" }, Numbers(0, 1, 2, 3), "View", "Normal is the game as it always looked. Magic keeps it flat but makes shots real fire, ice and lightning. 3D shows the whole world with depth, sun and shadows. First Person looks through your character's eyes."),
                Choice("worldDetail", new[] { "High", "Medium", "Low" }, Numbers(0, 1, 2), "World Detail", "How much grass, stones, smoothing and shading the 3D world has. Lower is faster; Low also draws it a little coarser, for weak graphics cards."),
                Choice("magicShots", new[] { "Real", "Classic" }, Numbers(0, 1), "Projectile Style", "Real draws shots as fire, ice, lightning and magic, and blades as slices. Classic draws their pictures."),
                Choice("magicGlow", new[] { "Off", "Low", "Medium", "High" }, Numbers(0, 0.25, 0.5, 0.9), "Projectile Glow", "How strongly real projectiles shine."),
                Choice("uiStyle", new[] { "Modern", "Classic" }, Numbers(0, 1), "Interface Style", "Modern draws glass panels, smooth icons and moving bars. Classic is the interface of the AIR client."),
                Switch("smallConditions", "Small Condition Icons", "Draws the icons of status effects at half their size."),
                Mine(Switch("foldPanel", "Folding Side Panel", "Puts the side panel away while it is not needed and shows health, gear and potions in a slim row, as in first person. It comes back at the window's right edge, beside a loot bag, with the Switch Tabs key or while you hold Alt.")),
                Mine(Switch("heroRing", "Ring at My Feet", "Seen from above, a faint ring marks where you stand among all the shots.")),
            },
        };
    }
}
