using System.Collections.Generic;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// The item tiles (ItemGrid and its tiles) and the mouse on them (InteractiveItemTile). Any part draws a grid with Equipped, Inventory or Container
    /// inside DrawUi; the HUD finds the tiles of the last picture again when the mouse does something, and draws the dragged item on top.
    /// </summary>
    public sealed class ItemGrids : IItemGrids
    {
        private const float DoubleClick = .25f, DragDistance = 3;
        private readonly GameContext ctx; private readonly InventoryRules rules;
        private struct Seen { public Rect Pixels; public SlotRef Slot; }
        private readonly List<Seen> tiles = new List<Seen>(); private int frame = -1; // of the last picture
        private SlotRef? pressed, clicked; private Vector2 pressedAt; private float clickedAt, scale = 1; private bool dragging;
        /// <summary>Screen rectangles of the tab strip (tabs and frame), for letting go beside a slot.</summary>
        public Rect Strip;
        public bool OnBackpack;
        /// <summary>Under a window or menu: tiles are drawn but do not react.</summary>
        public bool Covered;
        public ItemGrids(GameContext ctx, InventoryRules rules) { this.ctx = ctx; this.rules = rules; }

        public bool Dragging => dragging;
        private T Option<T>(string key, T none) { var o = ctx.Get<IOptions>(); return o == null ? none : o.Get(key, none); }
        /// <summary>A rectangle of the current units in screen pixels, top down.</summary>
        public static Rect Pixels(Rect r) { var m = GUI.matrix; return new Rect(m.m00 * r.x + m.m03, m.m11 * r.y + m.m13, m.m00 * r.width, m.m11 * r.height); }

        // ---- grids; x, y is the grid's corner, tiles are 40 with 4 between

        /// <summary>EquippedGrid. interactive: our own; else only tooltips.</summary>
        public void Equipped(float x, float y, Entity owner, bool interactive)
        {
            var types = owner.Def?.SlotTypes; if (types == null) return;
            for (int i = 0; i < 4 && i < types.Length; i++)
            {
                var s = new SlotRef(owner, i, GridKind.Equipped, types[i]); float tx = x + i * 44;
                if (Ui.Modern) Slot(s, tx, y, interactive); else Ui.Cut(new Rect(tx, y, 40, 40), 4, 0x454545, 1, i == 0 ? Corners.TL | Corners.BL : i == 3 ? Corners.TR | Corners.BR : Corners.None);
                Red(s, tx, y, interactive);
                if (Shown(s) == -1 && Empty.TryGetValue(types[i], out var at) && !(Ui.Repaint && Ui.SlotHint(types[i], tx + 20, y + 20, 34))) Ui.Icon(Ui.Sheet(at.sheet, at.index), tx + 3 - 12, y + 3 - 12, 80, 0, Look.Silhouette);
                Tile(s, tx, y, interactive, Dimmed(owner, i));
            }
        }

        /// <summary>InventoryGrid: 8 slots from first (4, or 12 for the backpack), numbered.</summary>
        public void Inventory(float x, float y, Entity owner, int first, bool interactive)
        {
            for (int i = 0; i < 8; i++)
            {
                var s = new SlotRef(owner, first + i, GridKind.Inventory); float tx = x + i % 4 * 44, ty = y + i / 4 * 44;
                if (Ui.Modern) Slot(s, tx, ty, interactive); else Ui.Cut(new Rect(tx, ty, 40, 40), 4, 0x545454, 1, Eight(i)); Red(s, tx, ty, interactive);
                if (Shown(s) == -1 && Ui.Modern) Ui.Text(tx + 20 - Ui.Metrics(Digits[i], 15, true).x / 2, Ui.MiddleY(ty + 20, 15, true), Digits[i], 15, Ui.Faint, true, null, alpha: .7f);
                else if (Shown(s) == -1) { string n = Digits[i]; Ui.Text(tx + 20 - Ui.Metrics(n, 26, true).x / 2, Ui.MiddleY(ty + 20, 26, true), n, 26, 0x363636, true); }
                Tile(s, tx, ty, interactive, false);
            }
        }

        /// <summary>ContainerGrid: loot bags, vault and gift chests.</summary>
        public void Container(float x, float y, Entity owner)
        {
            for (int i = 0; i < 8; i++)
            {
                var s = new SlotRef(owner, i, GridKind.Container); float tx = x + i % 4 * 44, ty = y + i / 4 * 44;
                if (Ui.Modern) Slot(s, tx, ty, true); else Ui.Cut(new Rect(tx, ty, 40, 40), 4, 0x545454, 1, Eight(i)); Red(s, tx, ty, true); Tile(s, tx, ty, true, false);
            }
        }

        private static readonly string[] Digits = { "1", "2", "3", "4", "5", "6", "7", "8" };
        private static Corners Eight(int i) => i == 0 ? Corners.TL : i == 3 ? Corners.TR : i == 4 ? Corners.BL : i == 7 ? Corners.BR : Corners.None;
        private int Shown(SlotRef s) => dragging && pressed.HasValue && pressed.Value.Same(s) ? -1 : s.Item;

        // ItemTile.restrictedUseIndicator
        private void Red(SlotRef s, float x, float y, bool mine)
        {
            int type = Shown(s); if (type == -1 || !Ui.Repaint || Ui.Modern) return;
            var reader = mine ? ctx.World.Player : s.Owner;
            if (rules.Usable(type, reader?.Def)) return;
            int i = s.Kind == GridKind.Equipped ? s.Slot : s.Kind == GridKind.Container ? s.Slot : (s.Slot - 4) % 8;
            Ui.Cut(new Rect(x, y, 40, 40), 4, 0x5C1D1D, 1, s.Kind == GridKind.Equipped ? (i == 0 ? Corners.TL | Corners.BL : i == 3 ? Corners.TR | Corners.BR : Corners.None) : Eight(i));
        }

        private void Slot(SlotRef s, float x, float y, bool mine)
        {
            if (!Ui.Repaint) return; int type = Shown(s); var r = new Rect(x, y, 40, 40); if (type == -1) { Ui.EmptyBox(r, !Covered && Ui.Over(r)); return; } bool ours = type == -1 || rules.Usable(type, (mine ? ctx.World.Player : s.Owner)?.Def);
            Ui.SlotBox(r, ours ? 0 : 1, ours ? Ui.Rarity(rules.Def(type)) : 0, !Covered && Ui.Over(r));
        }

        private void Tile(SlotRef s, float x, float y, bool interactive, bool dim)
        {
            if (!Ui.Repaint) return;
            var r = new Rect(x, y, 40, 40);
            if (interactive) Register(r, s);
            int type = Shown(s); var def = rules.Def(type);
            if (def != null) Ui.ItemTile(def, x, y, Stack(s), dim ? Look.Dim : Look.Normal, Option("showTierTag", true));
            if (dragging || Covered || !Ui.Over(r)) return;
            var tips = ctx.Get<ITooltips>(); if (tips == null) return;
            if (def != null) { if (tips is TooltipSystem own) own.Item(type, s.Owner.ItemData(s.Slot), s.Owner, s.Kind == GridKind.Equipped ? s.Slot : -1); else tips.Item(type, s.Owner.ItemData(s.Slot), s.Owner); }
            else tips.Text(null, "Empty " + (s.Kind == GridKind.Equipped ? SlotName(s.Takes) : "item") + " Slot");
        }

        /// <summary>One worn item for looking at only: first person's row.</summary>
        public void Quiet(Entity me, int i, Rect r)
        {
            int type = me.Item(i); var def = rules.Def(type); bool dim = Dimmed(me, i); uint rare = Ui.Rarity(def); Ui.Panel(r, 6, 0x0B0E14, .50f, 0x1C222D, .60f, rare != 0 ? rare : Ui.Edge, rare != 0 ? .55f : .20f); float k = r.width / 40;
            if (def == null) { var types = me.Def?.SlotTypes; if (types != null && i < types.Length) Ui.SlotHint(types[i], r.center.x, r.center.y, 30 * k); return; } if (!Ui.ItemIcon(def, r.center.x, r.center.y, 37 * k, dim ? Look.Dim : Look.Normal)) Ui.ItemAt(def, r.center.x, r.center.y, (int)(74 * k), 0, dim ? Look.Dim : Look.Normal);
            if (Option("showTierTag", true) && ItemTier.Tag(def, out string tag, out uint color)) Ui.TierTag(tag, color, r.xMax + 1, r.yMax - 16, 10.5f);
        }
        private int Stack(SlotRef s) => ItemDataText.Read(s.Owner.ItemData(s.Slot)).Stack;

        // EquipmentTile.updateDim: weapon or ability forbidden here, or not enough MP (HP with Blood Pact), or still cooling down
        private bool Dimmed(Entity e, int slot)
        {
            if (e != ctx.World.Player || slot > 1) return false;
            if (slot == 0) return ctx.World.Info.DisableShooting;
            if (ctx.World.Info.DisableAbilities) return true;
            var x = rules.Def(e.Item(1))?.Xml; if (x == null || x.Element("Usable") == null) return false;
            bool phases = x.Element("MultiPhase") != null; int cost = Data.Xml.Int(x, phases ? "MpEndCost" : "MpCost");
            if (cost <= 0) return false;
            if (ctx.Now < (ctx.Get<ICombatHud>()?.NextAbility ?? 0)) return true;
            if (InventoryRules.HasRune(e, 12)) return phases ? e.Hp <= Mathf.Ceil(e.MaxHp * .05f) : e.Hp < e.MaxHp * .2f;
            return e.Mp < cost;
        }

        // ---- mouse

        private void Register(Rect r, SlotRef s)
        {
            if (frame != Time.frameCount) { frame = Time.frameCount; tiles.Clear(); }
            tiles.Add(new Seen { Pixels = Pixels(r), Slot = s });
        }
        private SlotRef? At(Vector2 pixel)
        {
            if (frame < Time.frameCount - 2) return null; // nothing drawn lately
            foreach (var t in tiles) if (t.Pixels.Contains(pixel) && ctx.World.Entities.ContainsKey(t.Slot.Owner.Id)) return t.Slot;
            return null;
        }

        /// <summary>Call for every event, before any tile is drawn. panel: the side panel in pixels; what is let go outside it falls to the ground.</summary>
        public void Handle(Event e, Entity player, Rect panel)
        {
            var mouse = Pixels(new Rect(e.mousePosition, Vector2.zero)).position; scale = Mathf.Max(.01f, GUI.matrix.m00);
            if (player == null) { Cancel(); return; }
            if (clicked.HasValue && Time.realtimeSinceStartup - clickedAt > DoubleClick) clicked = null;
            if (pressed.HasValue && !ctx.World.Entities.ContainsKey(pressed.Value.Owner.Id)) Cancel(); // the bag is gone
            switch (e.type)
            {
                case EventType.MouseDown:
                    if (Covered || Ui.Hidden) return;
                    var s = At(mouse); if (!s.HasValue) return;
                    if (e.button == 0) { pressed = s; pressedAt = mouse; dragging = false; GUIUtility.hotControl = hint; e.Use(); }
                    else if (e.button == 1) { if (e.control) rules.Breakdown(s.Value); e.Use(); }
                    break;
                case EventType.MouseDrag:
                    if (!pressed.HasValue) return;
                    if (!dragging && pressed.Value.Item != -1 && (mouse - pressedAt).magnitude > DragDistance * scale) { dragging = true; clicked = null; }
                    e.Use(); break;
                case EventType.MouseUp:
                    if (e.button != 0 || !pressed.HasValue) return;
                    var from = pressed.Value; bool dragged = dragging; Cancel(); e.Use();
                    if (dragged) Dropped(from, mouse, player, panel); else Click(from, At(mouse), e, player);
                    break;
            }
        }
        private static readonly int hint = "ItemGrids".GetHashCode();

        public void Cancel() { pressed = null; dragging = false; if (GUIUtility.hotControl == hint) GUIUtility.hotControl = 0; }

        private void Dropped(SlotRef from, Vector2 mouse, Entity player, Rect panel)
        {
            var to = At(mouse);
            if (to.HasValue) rules.DragToSlot(from, to.Value, player);
            else if (Strip.Contains(mouse)) rules.DragToStrip(from, player);
            else if (!panel.Contains(mouse)) rules.DragToGround(from, player, ctx.Get<IPanels>()?.Current);
        }

        private void Click(SlotRef s, SlotRef? up, Event e, Entity player)
        {
            if (!up.HasValue || !up.Value.Same(s)) return;
            if (e.shift) { clicked = null; rules.ShiftClick(s); }
            else if (e.control) { clicked = null; if (Option("inventorySwap", true)) rules.CtrlClick(s, player, OnBackpack); }
            else if (clicked.HasValue && clicked.Value.Same(s)) { clicked = null; rules.DoubleClick(s, player); }
            else { clicked = s; clickedAt = Time.realtimeSinceStartup; }
        }

        /// <summary>The item on the mouse, above everything. Stage units.</summary>
        public void DrawDragged(float panelScale)
        {
            if (!dragging || !Ui.Repaint) return;
            var def = rules.Def(pressed.Value.Item); if (def == null) return;
            var at = Ui.RealMouse; using (Ui.At(at.x, at.y, panelScale)) Ui.ItemAt(def, 0, 0);
        }

        // ---- names

        /// <summary>ItemConstants.itemTypeToName.</summary>
        public static string SlotName(int type) => type >= 0 && type < names.Length ? names[type] : "Invalid Type!";
        private static readonly string[] names = { "Any", "Sword", "Dagger", "Bow", "Tome", "Shield", "Leather Armor", "Armor", "Wand", "Accessory", "Potion", "Spell", "Holy Seal", "Cloak", "Robe",
            "Quiver", "Helm", "Staff", "Poison", "Skull", "Trap", "Orb", "Prism", "Scepter", "Katana", "Shuriken", "Any", "Wakizashi", "Lute" };

        // EquipmentTile.setType: the grey picture of an empty slot
        private static readonly Dictionary<int, (string sheet, int index)> Empty = new Dictionary<int, (string, int)>
        {
            [1] = ("lofiObj5", 48), [2] = ("lofiObj5", 96), [3] = ("lofiObj5", 80), [4] = ("lofiObj6", 80), [5] = ("lofiObj6", 112), [6] = ("lofiObj5", 0), [7] = ("lofiObj5", 32), [8] = ("lofiObj5", 64),
            [9] = ("lofiObj", 44), [11] = ("lofiObj6", 64), [12] = ("lofiObj6", 160), [13] = ("lofiObj6", 32), [14] = ("lofiObj5", 16), [15] = ("lofiObj6", 48), [16] = ("lofiObj6", 96), [17] = ("lofiObj5", 112),
            [18] = ("lofiObj6", 128), [19] = ("lofiObj6", 0), [20] = ("lofiObj6", 16), [21] = ("lofiObj6", 144), [22] = ("lofiObj6", 176), [23] = ("lofiObj6", 192), [24] = ("lofiObj3", 540), [25] = ("lofiObj3", 555),
            [27] = ("lofiObj6", 224), [28] = ("lofiObj6", 208),
        };
    }
}
