using System;
using RotfReborn.Data;
using RotfReborn.Protocol;

namespace RotfReborn.Hud
{
    public enum GridKind { Equipped, Inventory, Container }

    /// <summary>One tile of a grid: whose slot it is and what may go in (EquipmentTile.itemType; -1: anything).</summary>
    public struct SlotRef
    {
        public Entity Owner; public int Slot; public GridKind Kind; public int Takes;
        public SlotRef(Entity owner, int slot, GridKind kind, int takes = -1) { Owner = owner; Slot = slot; Kind = kind; Takes = takes; }
        public int Item => Owner.Item(Slot);
        public bool Same(SlotRef o) => Owner == o.Owner && Slot == o.Slot;
    }

    /// <summary>
    /// ItemGridMediator, PotionSlotMediator, UseBuyPotionCommand and the inventory calls of GameServerConnection: which packet a drag, a click or a key
    /// sends, and what the client already shows before the server answers. No Unity here. There is no undo on a failed InvResult, as in the AIR
    /// client: it plays the error sound and the server's next stats put things right.
    /// </summary>
    public sealed class InventoryRules
    {
        public const int HealthPotion = 2594, MagicPotion = 2595, HealthSlot = 254, MagicSlot = 255, MaxPotions = 9, Slots = 8;
        private readonly Func<int, ObjectDef> def; private readonly Action<OutPacket> send; private readonly Action<string> sound; private readonly Func<int> now;
        public InventoryRules(Func<int, ObjectDef> def, Action<OutPacket> send, Action<string> sound, Func<int> now) { this.def = def; this.send = send; this.sound = sound; this.now = now; }

        // ---- ObjectLibrary and Player

        public ObjectDef Def(int type) => type < 0 ? null : def(type);
        /// <summary>ObjectLibrary.getSlotTypeFromType; -1 without one.</summary>
        public int SlotType(int type) { var x = Def(type)?.Xml; return x != null && x.Has("SlotType") ? x.Int("SlotType") : -1; }
        /// <summary>ObjectLibrary.isUsableByPlayer: the red slot behind an item is shown when this is false.</summary>
        public bool Usable(int type, ObjectDef player)
        {
            if (player?.SlotTypes == null) return true;
            int slot = SlotType(type); if (slot == -1) return false;
            return slot == 10 || Array.IndexOf(player.SlotTypes, slot) >= 0;
        }
        /// <summary>ObjectLibrary.getMatchingSlotIndex: the worn slot (0..3) an item goes in, or -1.</summary>
        public int WornSlot(int type, ObjectDef player)
        {
            if (type == -1 || player?.SlotTypes == null || Def(type) == null) return -1;
            int slot = Def(type).Xml.Int("SlotType");
            for (int i = 0; i < 4 && i < player.SlotTypes.Length; i++) if (player.SlotTypes[i] == slot) return i;
            return -1;
        }
        public static bool HasBackpack(Entity p) => p.Int(StatType.Hasbackpack) != 0;
        /// <summary>Player.nextAvailableInventorySlot.</summary>
        public static int FreeSlot(Entity p) => FirstEmpty(p, 4, HasBackpack(p) ? 20 : 12);
        /// <summary>Player.swapInventoryIndex: the first empty slot on the other of the two pages.</summary>
        public static int OtherPageSlot(Entity p, bool onBackpack) => !HasBackpack(p) ? -1 : onBackpack ? FirstEmpty(p, 4, 12) : FirstEmpty(p, 12, 20);
        private static int FirstEmpty(Entity e, int from, int to) { for (int i = from; i < to; i++) if (e.Item(i) == -1) return i; return -1; }
        public static bool Paused(Entity p) => p.Condition(21);
        public static bool IsPotion(int type) => type == HealthPotion || type == MagicPotion;
        public static int PotionSlot(int type) => type == HealthPotion ? HealthSlot : type == MagicPotion ? MagicSlot : -1;
        public static int PotionCount(Entity p, int type) => type == HealthPotion ? p.Int(StatType.HealthPotionStack) : type == MagicPotion ? p.Int(StatType.MagicPotionStack) : 0;
        /// <summary>Player.hasRune: 12 is Blood Pact (abilities cost HP, no MP bar), 7 Pot Head (potions also at full HP).</summary>
        public static bool HasRune(Entity p, int rune)
        {
            string s = p.Text(StatType.Corerunes); int n = 0; bool any = false; // read by hand: asked every frame
            for (int i = 0; i <= s.Length; i++)
            {
                char c = i < s.Length ? s[i] : ','; if (c >= '0' && c <= '9') { n = n * 10 + c - '0'; any = true; continue; }
                if (c == ',') { if (any && n == rune) return true; n = 0; any = false; }
            }
            return false;
        }

        // ---- packets, with what the client shows at once

        private static SlotObject Obj(Entity e, int slot, int type) => new SlotObject(e.Id, slot, type);
        private static byte ItemStat(int slot) => (byte)(slot < 12 ? StatType.Inventory0 + slot : StatType.Backpack0 + slot - 12);
        private static byte DataStat(int slot) => (byte)(slot < 12 ? StatType.Invdata0 + slot : StatType.Backpackdata0 + slot - 12);
        /// <summary>Puts an item in a slot on this side only.</summary>
        public static void Put(Entity e, int slot, int type, string data)
        {
            e.Set(new StatValue { Type = ItemStat(slot), Int = type });
            if (data != null) e.Set(new StatValue { Type = DataStat(slot), Text = data });
        }

        /// <summary>GameServerConnection.invSwap. type2 is what the caller says is in the second slot, as there.</summary>
        public void Swap(Entity a, int slotA, int typeA, Entity b, int slotB, int typeB)
        {
            send(new InvSwap { Slot1 = Obj(a, slotA, typeA), Slot2 = Obj(b, slotB, typeB) });
            int item = a.Item(slotA); string data = a.ItemData(slotA);
            Put(a, slotA, b.Item(slotB), b.ItemData(slotB)); Put(b, slotB, item, data);
            sound("inventory_move_item");
        }

        /// <summary>GameServerConnection.invSwapPotion: a potion into the stack. (The other way, dragging out of the stack, is switched off in RotF: PotionSlotView.showPots is never set.)</summary>
        private void SwapPotion(Entity player, Entity a, int slotA, int type, Entity b, int slotB)
        {
            Put(a, slotA, -1, "");
            byte stack = type == HealthPotion ? StatType.HealthPotionStack : StatType.MagicPotionStack;
            if (IsPotion(type)) player.Set(new StatValue { Type = stack, Int = player.Int(stack) + 1 });
            send(new InvSwap { Slot1 = Obj(a, slotA, type), Slot2 = Obj(b, slotB, -1) }); sound("inventory_move_item");
        }

        private void DropPacket(Entity e, int slot, int type)
        {
            send(new InvDrop { Slot = Obj(e, slot, type) });
            Put(e, slot, -1, null);
        }

        /// <summary>GameServerConnection.useItem_new.</summary>
        public bool UseItem(Entity owner, int slot)
        {
            int type = owner.Item(slot); var x = Def(type)?.Xml;
            if (x == null || Paused(owner) || !(x.Has("Consumable") || x.Has("InvUse"))) { sound("error"); return false; }
            send(new UseItem { Time = now(), Slot = Obj(owner, slot, type) });
            if (x.Has("Consumable")) Put(owner, slot, -1, null);
            sound("use_potion"); return true;
        }

        // ---- ItemGridMediator

        /// <summary>canSwapItems.</summary>
        public bool CanSwap(SlotRef from, SlotRef to) => Holds(from, to.Item) && Holds(to, from.Item) && to.Owner.Def?.Class != "OneWayContainer";
        private bool Holds(SlotRef s, int type) => s.Takes == -1 || type <= 0 || s.Takes == SlotType(type);

        /// <summary>Let go over another tile.</summary>
        public void DragToSlot(SlotRef from, SlotRef to, Entity player)
        {
            if (from.Item == -1) return; // onto its own slot sends a swap with itself, as there
            if (IsPotion(from.Item)) { if (to.Owner == player && to.Kind == GridKind.Inventory) AddToStack(from, player); return; } // onPotionMove looks for the tab strip only
            if (!CanSwap(from, to)) { sound("error"); return; }
            Swap(from.Owner, from.Slot, from.Item, to.Owner, to.Slot, to.Item);
        }

        /// <summary>Let go over the inventory's frame or its tabs, not on a tile: into the first empty slot.</summary>
        public void DragToStrip(SlotRef from, Entity player)
        {
            if (from.Item == -1) return;
            if (IsPotion(from.Item)) { AddToStack(from, player); return; }
            int free = FreeSlot(player); if (free != -1) Swap(from.Owner, from.Slot, from.Item, player, free, -1);
        }

        /// <summary>addToPotionStack.</summary>
        public void AddToStack(SlotRef from, Entity player)
        {
            if (PotionCount(player, from.Item) >= MaxPotions) return;
            SwapPotion(player, from.Owner, from.Slot, from.Item, player, PotionSlot(from.Item));
        }

        /// <summary>dropItem: over the world. near is the container whose panel is open, or null; it gets the item if it has room.</summary>
        public void DragToGround(SlotRef from, Entity player, Entity near)
        {
            int type = from.Item; if (type == -1) return;
            bool ours = from.Owner == player || IsContainer(from.Owner) && from.Owner.Int(StatType.OwnerAccountId, -1) == player.Int(StatType.AccountId) && Def(type)?.Xml.Has("Soulbound") != true;
            if (!ours) return;
            if (IsContainer(near))
                for (int i = 0; i < Slots; i++)
                    if (near.Item(i) < 0) { Swap(from.Owner, from.Slot, type, near, i, -1); return; }
            DropPacket(from.Owner, from.Slot, type);
        }
        public static bool IsContainer(Entity e) => e?.Def != null && (e.Def.Class == "Container" || e.Def.Class == "OneWayContainer");

        /// <summary>onDoubleClick: potions to the stack; from a container into the inventory; else wear it or use it.</summary>
        public void DoubleClick(SlotRef s, Entity player)
        {
            if (s.Item == -1) return;
            if (IsPotion(s.Item)) { AddToStack(s, player); return; }
            if (s.Kind == GridKind.Container)
            {
                int free = FreeSlot(player);
                if (free != -1) Swap(s.Owner, s.Slot, s.Item, player, free, -1); else UseItem(s.Owner, s.Slot);
                return;
            }
            WearOrUse(player, s.Slot);
        }

        /// <summary>equipOrUseInventory and MapUserInput.useItem (the number keys; add 8 to slot on the Backpack tab).</summary>
        public void WearOrUse(Entity player, int slot)
        {
            int type = player.Item(slot), worn = WornSlot(type, player.Def);
            if (worn != -1) Swap(player, slot, type, player, worn, player.Item(worn)); else UseItem(player, slot);
        }

        public void ShiftClick(SlotRef s) { if (s.Kind != GridKind.Equipped) UseItem(s.Owner, s.Slot); }

        /// <summary>onCtrlClick: to the other inventory page (option inventorySwap).</summary>
        public void CtrlClick(SlotRef s, Entity player, bool onBackpack)
        {
            if (s.Kind != GridKind.Inventory || s.Item == -1) return;
            int to = OtherPageSlot(player, onBackpack); if (to != -1) Swap(s.Owner, s.Slot, s.Item, player, to, -1);
        }

        /// <summary>onRightCtrlClick: break the item down.</summary>
        public void Breakdown(SlotRef s) { if (s.Kind != GridKind.Equipped) send(new BreakdownSlot { Time = now(), Slot = s.Slot, ObjectId = s.Owner.Id }); }

        /// <summary>UseBuyPotionCommand: nothing at full HP or MP (unless Pot Head), nothing with an empty stack.</summary>
        public void DrinkPotion(Entity player, int type, float x, float y)
        {
            if (PotionCount(player, type) <= 0) return;
            bool full = type == HealthPotion ? player.Hp >= player.MaxHp : player.Mp >= player.MaxMp;
            if (full && !HasRune(player, 7)) return;
            send(new UseItem { Time = now(), Slot = Obj(player, PotionSlot(type), type), UsePos = new WorldPos(x, y), UseType = 1 });
        }
    }
}
