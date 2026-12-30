using System;
using System.Collections.Generic;
using RotfReborn.Data;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>The side panel (kabam.rotmg.ui.view.HUDView): minimap, character details, bars, worn items, tabs, potions. The panel below them is part "social"'s.</summary>
    [GameSystem(300)]
    public sealed partial class HudSystem : GameSystem, IInventory, IPanelProvider
    {
        private InventoryRules rules; private ItemGrids grids; private readonly Minimap map = new Minimap(); private int tab, dropEnd, xpEnd; private bool backpackBefore;
        private float potionClick = -1; private int potionClicked = -1;
        public event Action FameClicked;
        public IItemGrids Tiles => grids;
        internal void DrawDragged() => grids.DrawDragged(Ui.PanelScale);
        internal void ClickFame() => FameClicked?.Invoke();

        public Rect SidePanel => Ready ? new Rect(Ui.PanelX, 0, StageUi.PanelWidth * Ui.PanelScale, StageUi.Height) : new Rect(StageUi.Width, 0, 0, StageUi.Height);
        private Entity Me => Ctx.World.Player;
        private bool Trading => Ctx.Get<ISocial>()?.Trading ?? false;
        /// <summary>A window lies over the panel, or we are paused: it must not react to the mouse.</summary>
        private bool Covered => Me != null && InventoryRules.Paused(Me) || !(Ctx.Get<IInput>()?.PlayerEnabled ?? true) || (Ctx.Get<IOptions>()?.OptionsOpen ?? false) || (Ctx.Get<IDialogs>()?.Open ?? false) || (Ctx.Get<ISocial>()?.MenuOpen ?? false);

        protected override void Init()
        {
            Ctx.Provide<IInventory>(this);
            rules = new InventoryRules(t => Ctx.Get<IGameData>()?.Object(t), Ctx.Send, s => Ctx.Get<IAudio>()?.Sfx(s), () => Ctx.Now);
            grids = new ItemGrids(Ctx, rules);
            Ctx.Packets.On<InvResult>(p => { if (p.Result != 0) Ctx.Get<IAudio>()?.Sfx("error"); });
        }

        public override void Start() => Ctx.Get<IPanels>()?.Register(this, "Container", "OneWayContainer");

        public override void EnterWorld()
        {
            Array.Clear(statText, 0, 6); map.Enter(Ctx); tab = UiDemo.Value("-tab", 0); entered = Ctx.Now; BagOpen = false; dropEnd = xpEnd = 0; grids.Cancel(); Ctx.World.StatsChanged += OnStats;
        }
        public override void LeaveWorld() { Ctx.World.StatsChanged -= OnStats; grids.Cancel(); map.Leave(Ctx); }

        // Player.dropBoost and xpTimer run down on this side between two stats
        private void OnStats(Entity e, IReadOnlyList<byte> changed)
        {
            if (e.Id != Ctx.World.PlayerId) return;
            for (int i = 0; i < changed.Count; i++)
            {
                if (changed[i] == StatType.LdTimer) dropEnd = Ctx.Now + e.Int(StatType.LdTimer) * 1000;
                if (changed[i] == StatType.XpTimerBoost) xpEnd = Ctx.Now + e.Int(StatType.XpTimerBoost) * 1000;
            }
        }

        // ---- IInventory
        public void Use(int slot)
        {
            var me = Me; if (me == null) return;
            if (slot == InventoryRules.HealthSlot || slot == InventoryRules.MagicSlot) rules.DrinkPotion(me, slot == InventoryRules.HealthSlot ? InventoryRules.HealthPotion : InventoryRules.MagicPotion, me.X, me.Y);
            else rules.WearOrUse(me, slot);
        }
        public void Swap(SlotObject a, SlotObject b)
        {
            if (Ctx.World.Entities.TryGetValue(a.ObjectId, out var x) && Ctx.World.Entities.TryGetValue(b.ObjectId, out var y)) rules.Swap(x, a.SlotId, a.ObjectType, y, b.SlotId, b.ObjectType);
        }
        public void Drop(int slot) { if (Me != null) rules.DragToGround(new SlotRef(Me, slot, slot < 4 ? GridKind.Equipped : GridKind.Inventory), Me, Ctx.Get<IPanels>()?.Current); }

        // ---- the panel of a container
        public void DrawPanel(Entity e, Rect area) => grids.Container(area.x + (area.width - 172) / 2, area.y, e);
        public void Interact(Entity e) { }
        public void PanelShown(Entity e, bool shown) { }

        // ---- keys

        private static readonly string[] SlotKeys = { "useInvSlot1", "useInvSlot2", "useInvSlot3", "useInvSlot4", "useInvSlot5", "useInvSlot6", "useInvSlot7", "useInvSlot8" };
        private static readonly List<int> tabsWith = new List<int> { 0, 1, 2 }, tabsWithout = new List<int> { 0, 1 };

        public override void Tick(int now, int dt)
        {
            // hudscale on: the panel's units are the screen's own pixels (times Windows' scaling); off: 600 of them fill the height
            var options = Ctx.Get<IOptions>(); float native = Ui.Native / StageUi.Scale;
            Ui.PanelScale = UiDemo.Native || options != null && options.Get("hudscale", false) ? native : 1;
            Ui.Modern = options == null || options.Get("uiStyle", 0) == 0; UiGlass.Follow(Ui.Modern && Ctx.Screen == Screen.Game ? WorldCamera() : null);
            Ui.ElementScale = options == null || options.Get("uiscale", true) ? 1 : native;
            var me = Me; FollowFirstPerson(dt, Ctx.Get<IInput>()); if (Ctx.Screen != Screen.Game || me == null) { grids.Cancel(); return; }
            bool backpack = InventoryRules.HasBackpack(me);
            if (tab == 2 && !backpack) tab = 0;
            var input = Ctx.Get<IInput>(); if (input == null || !input.HotKeysEnabled) return;
            for (int i = 0; i < 8; i++) if (input.Pressed(SlotKeys[i])) rules.WearOrUse(me, 4 + i + (tab == 2 ? 8 : 0));
            if (input.Pressed("useHealthPotion")) Use(InventoryRules.HealthSlot);
            if (input.Pressed("useMagicPotion")) Use(InventoryRules.MagicSlot);
            if (input.Pressed("switchTabs") && !World3D.FirstPerson.Folded) tab = (tab + 1) % (backpack ? 3 : 2);
            if (input.Pressed("miniMapZoomIn")) map.Zoom(-1);
            if (input.Pressed("miniMapZoomOut")) map.Zoom(1);
        }

        /// <summary>The camera that draws the world: the one of those on the screen that sees layer 31 (WorldViewSystem).</summary>
        private static Camera WorldCamera()
        {
            if (worldCamera != null && worldCamera.isActiveAndEnabled) return worldCamera; worldCamera = null; int n = Camera.GetAllCameras(cameras); for (int i = 0; i < n; i++) if (cameras[i].targetTexture == null && (cameras[i].cullingMask & 1 << 31) != 0) worldCamera = cameras[i];
            return worldCamera;
        }
        public override void Quit() => UiBatch.Dispose();
        private static Camera worldCamera; private static readonly Camera[] cameras = new Camera[16];

        // ---- drawing

        public override void DrawUi()
        {
            var me = Me; if (Ctx.Screen != Screen.Game) return;
            grids.Covered = Covered || Trading; grids.OnBackpack = tab == 2; if (me != null && World3D.FirstPerson.Folded) Slim(me); if (Shown <= .01f || !Ready && !Ui.Repaint) return;
            using (Fading()) using (Ui.Panel())
            {
                float bottom = StageUi.Height / Ui.PanelScale;
                if (Event.current.type != EventType.Repaint && Covered) return;
                grids.Handle(Event.current, me, ItemGrids.Pixels(new Rect(0, 0, 200, bottom)));
                var made = UiDemo.NextDrag();
                if (made != null && me != null) { int before = me.Item(1), first = me.Item(5); string kind = made.type.ToString(); grids.Handle(made, me, ItemGrids.Pixels(new Rect(0, 0, 200, bottom))); Debug.Log($"drag {kind}: slot 1 {before} -> {me.Item(1)}, slot 5 {first} -> {me.Item(5)}"); }
                if (!Ui.Modern) Ui.Fill(new Rect(0, 0, 200, bottom), 0x3A3A3A); // CharacterWindowBackground
                map.Draw(Ctx, 4, 4, !Covered);
                if (Ui.Modern) { if (me != null && !Trading) { ModernDetails(me); ModernBars(me); grids.Equipped(14, 302, me, true); ModernTabs(me); } }
                else if (me != null && !Trading) { Details(me); Bars(me); Worn(me); Tabs(me); }
                Ui.Block(new Rect(0, 0, 200, me == null || Trading ? 200 : 500));
            }
        }

        // CharacterDetailsView at 0,198
        private void Details(Entity me)
        {
            bool boosted = dropEnd > Ctx.Now || me.Int(StatType.XpBoosted) != 0; float y = 198, shift = boosted ? 15 : 0; // portrait -2 or 13; name 36 or 47
            Ui.Portrait(me, -2 + shift, y - 8);
            Ui.Text(boosted ? 47 : 36, y, me.Name, 20, 0xB3B3B3, true, Ui.Shadow);
            bool nexus = Ctx.World.Info.Name == "Nexus";
            if (Ui.IconButton(Ui.Sheet("lofiInterfaceBig", nexus ? 5 : 6), 172, y + 4, out bool over)) { if (nexus) Ctx.Get<IOptions>()?.OpenOptions(); else Ctx.Get<ISession>()?.Nexus(); }
            if (over) Ctx.Get<ITooltips>()?.Text(nexus ? "Options" : "Nexus", "Hotkey: " + (Ctx.Get<IOptions>()?.KeyName(nexus ? "options" : "escapeToNexus") ?? ""));
            if (!boosted) return;
            Ui.Icon(Ui.Sheet("lofiInterfaceBig", 22), 6 - 7, y + 5 - 10, 20);
            if (Ui.Over(new Rect(6, y + 5, 16, 16))) boostFrame = Time.frameCount;
            if (boostFrame >= Time.frameCount - 1) Boosts(me, 6, y + 5 - 75);
        }
        private int boostFrame = -10;

        // BoostPanel, left of its button
        private void Boosts(Entity me, float right, float y)
        {
            bool drop = dropEnd > Ctx.Now, xp = me.Int(StatType.XpBoosted) != 0; float at = 25; float h = Mathf.Max(55, 25 + (drop ? 40 : 0) + (drop && xp ? 30 : 0)), x = right - 152;
            if (Ui.Modern) Ui.Card(new Rect(x, y, 150, h), 9, true); else { Ui.Round(new Rect(x - 1, y - 1, 152, h + 2), 12, 0xFFFFFF); Ui.Round(new Rect(x + 1, y + 1, 148, h - 2), 8, 0x333333); }
            Ui.Icon(Ui.Sheet("lofiInterfaceBig", 22), x - 3, y - 1, 20); Ui.Text(x + 20, y + 4, "Active Boosts", 16, 0x00FF00, true, Ui.Shadow);
            if (drop) { Ui.Text(x + 10, y + at, "1.5x Drop Rate", 16, 0xFFFFFF, false, Ui.Shadow); Ui.Text(x + 10, y + at + 20, Duration(dropEnd - Ctx.Now), 16, 0xFFFF8F, true, Ui.Shadow); at += 40; }
            if (xp) Ui.Text(x + 10, y + at, "1.5x XP Boost", 16, 0xFFFFFF, false, Ui.Shadow);
        }

        /// <summary>TimeWriter.parseTime: "1h 05m 09s".</summary>
        public static string Duration(int ms)
        {
            int s = Mathf.Max(0, ms / 1000), m = s / 60, h = m / 60, d = h / 24; string r = "";
            if (d > 0) r = d + "d "; if (h > 0) r += h % 24 + "h "; if (m > 0) r += (m % 60).ToString("00") + "m "; if (s > 0) r += (s % 60).ToString("00") + "s";
            return r.TrimEnd();
        }

        // StatMetersView at 12,230
        private void Bars(Entity me)
        {
            int level = me.Int(StatType.Level); var max = ClassMax.Of(me.Def); string label = Label(level);
            if (level != 20) StatusBar.Draw(12, 230, me.Int(StatType.Exp), me.Int(StatType.NextLevelExp), 0, StatusBar.Exp, label);
            else StatusBar.Draw(12, 230, me.Int(StatType.CurrFame), me.Int(StatType.NextClassQuestFame), 0, StatusBar.Fame, "Fame");
            bool pact = InventoryRules.HasRune(me, 12); // Blood Pact: no MP bar, a thick HP bar
            StatusBar.Draw(12, 254, me.Hp, me.MaxHp, me.Int(StatType.MaxHpBoost), StatusBar.Hp, "HP", max.Hp, level, 176, pact ? 40 : 16);
            if (!pact) StatusBar.Draw(12, 278, me.Mp, me.MaxMp, me.Int(StatType.MaxMpBoost), StatusBar.Mp, "MP", max.Mp, level);
        }
        private static readonly Dictionary<int, string> labels = new Dictionary<int, string>();
        private static string Label(int level) { if (!labels.TryGetValue(level, out var s)) labels[level] = s = "Lvl " + level; return s; }

        private void Worn(Entity me)
        {
            Ui.Cut(new Rect(11, 301, 178, 46), 6, 0x676767); Ui.Cut(new Rect(14, 304, 172, 40), 6, 0x454545);
            grids.Equipped(14, 304, me, true);
        }

        // TabStripView at 7,346: tabs 28 x 35 at y 8, the frame 186 x 126 from y 27
        private void Tabs(Entity me)
        {
            bool backpack = InventoryRules.HasBackpack(me); int n = backpack ? 3 : 2; const float X = 7, Y = 346;
            for (int i = 0; i < n; i++)
            {
                float x = X + i * 30; if (Ui.Click(new Rect(x, Y + 8, 28, 19))) tab = i;
                Ui.Round(new Rect(x, Y + 8, 28, 35), 9, tab == i ? 0x242222u : 0x6B6A6A); Ui.Icon(Ui.Sheet("lofiInterfaceBig", 24 + i), x - 5, Y + 8 - 11, 20);
            }
            Ui.Cut(new Rect(X, Y + 27, 186, 126), 6, 0x242222);
            if (Ui.Repaint) { var a = ItemGrids.Pixels(new Rect(X, Y + 27, 186, 126)); a.yMin -= 19 * Ui.Scale; grids.Strip = a; }
            if (tab == 1) { Stats(me, X, Y + 27); return; }
            grids.Inventory(X + 7, Y + 34, me, tab == 2 ? 12 : 4, true);
            Potion(me, X + 7, Y + 34 + 88, InventoryRules.HealthPotion, Corners.TL | Corners.BL); Potion(me, X + 7 + 88, Y + 34 + 88, InventoryRules.MagicPotion, Corners.TR | Corners.BR);
        }

        // PotionSlotView: 84 x 24; a shift or double click drinks
        private void Potion(Entity me, float x, float y, int type, Corners corners)
        {
            var r = new Rect(x, y, 84, 24); bool shift = Event.current.shift;
            if (Ui.Click(r))
            {
                bool twice = potionClicked == type && Time.realtimeSinceStartup - potionClick < .25f;
                if (shift || twice) { potionClicked = -1; rules.DrinkPotion(me, type, me.X, me.Y); } else { potionClicked = type; potionClick = Time.realtimeSinceStartup; }
            }
            Ui.Cut(r, 4, 0x545454, 1, corners);
            var s = Ui.Of(rules.Def(type)); Ui.Icon(s, x + 5, y - 11, 58);
            Ui.Text(x + 42, y + 2, Numbers.Pair(InventoryRules.PotionCount(me, type), InventoryRules.MaxPotions), 13, 0xFFFFFF, false, Ui.ShadowStrong);
        }

        // ---- StatsView

        private static readonly (string name, string full, string about, bool red, byte stat, byte boost)[] stats =
        {
            ("ATT -", "Attack", "This stat increases the amount of damage done.", true, StatType.Attack, StatType.AttackBoost),
            ("DEF -", "Defense", "This stat decreases the amount of damage taken.", false, StatType.Defense, StatType.DefenseBoost),
            ("SPD -", "Speed", "This stat increases the speed at which the character moves.", true, StatType.Speed, StatType.SpeedBoost),
            ("DEX -", "Dexterity", "This stat increases the speed at which the character attacks.", true, StatType.Dexterity, StatType.DexterityBoost),
            ("VIT -", "Vitality", "This stat increases the speed at which hit points are recovered.", true, StatType.Vitality, StatType.VitalityBoost),
            ("WIS -", "Wisdom", "This stat increases the speed at which magic points are recovered.", true, StatType.Wisdom, StatType.WisdomBoost),
        };
        private readonly string[] statText = new string[6]; private readonly uint[] statColor = new uint[6]; private readonly int[] statValue = new int[6], statBoost = new int[6];

        /// <summary>StatView's text and colour: "12|38 (+5)", yellow when maxed, red when lowered or 0, green when boosted.</summary>
        public static string StatLine(int value, int boost, int max, bool redOnZero, out uint color)
        {
            bool full = value - boost >= max; color = full ? 0xFCDF00u : redOnZero && value <= 0 || boost < 0 ? 0xFF3838u : boost > 0 ? 0x5EB531u : 0xB3B3B3u;
            return value + (full ? "" : "|" + (max - (value - boost)) + " ") + (boost == 0 ? "" : (boost > 0 ? " (+" : " (") + boost + ")");
        }

        private void Stats(Entity me, float x, float y)
        {
            var max = ClassMax.Of(me.Def); float left = 0, right = 0; const float W = 191, Row = 15;
            for (int i = 0; i < 6; i++)
            {
                var s = stats[i]; int v = me.Int(s.stat), b = me.Int(s.boost);
                if (statText[i] == null || statValue[i] != v || statBoost[i] != b) { statText[i] = StatLine(v, b, max.Stat(i), s.red, out statColor[i]); statValue[i] = v; statBoost[i] = b; }
                float at = i % 2 * W / 2; left = Mathf.Min(left, at - Ui.Metrics(s.name, 13).x); right = Mathf.Max(right, at + Ui.Metrics(statText[i], 13, true).x);
            }
            float ox = x + 30 + (W - (right - left)) * .5f, oy = y + 63 - 22.5f;
            for (int i = 0; i < 6; i++)
            {
                var s = stats[i]; float sx = ox + i % 2 * W / 2, sy = oy + i / 2 * Row; var name = Ui.Metrics(s.name, 13);
                Ui.Text(sx - name.x, sy, s.name, 13, 0xB3B3B3, false, Ui.Shadow); Ui.Text(sx, sy, statText[i], 13, statColor[i], true, Ui.Shadow);
                if (Ui.Over(new Rect(sx - name.x, sy, name.x + Ui.Metrics(statText[i], 13, true).x, Row))) Ctx.Get<ITooltips>()?.Text(s.full, s.about);
            }
        }
    }

    /// <summary>A class's highest stats without boosts, from its XML (Player.attackMax_ and so on).</summary>
    public sealed class ClassMax
    {
        public readonly int Hp, Mp, Attack, Defense, Speed, Dexterity, Vitality, Wisdom;
        private static readonly Dictionary<ObjectDef, ClassMax> all = new Dictionary<ObjectDef, ClassMax>(); private static readonly ClassMax none = new ClassMax(null);
        public static ClassMax Of(ObjectDef d) { if (d?.Xml == null) return none; if (!all.TryGetValue(d, out var m)) all[d] = m = new ClassMax(d); return m; }
        private ClassMax(ObjectDef d)
        {
            int Max(string name) => d?.Xml.Element(name)?.IntAttr("max") ?? 0;
            Hp = Max("MaxHitPoints"); Mp = Max("MaxMagicPoints"); Attack = Max("Attack"); Defense = Max("Defense"); Speed = Max("Speed"); Dexterity = Max("Dexterity"); Vitality = Max("HpRegen"); Wisdom = Max("MpRegen");
        }
        /// <summary>In StatsView's order: attack, defense, speed, dexterity, vitality, wisdom.</summary>
        public int Stat(int i) => i == 0 ? Attack : i == 1 ? Defense : i == 2 ? Speed : i == 3 ? Dexterity : i == 4 ? Vitality : Wisdom;
    }
}
