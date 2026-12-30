using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RotfReborn;
using RotfReborn.Data;
using RotfReborn.Hud;
using RotfReborn.Protocol;

static partial class Tests
{
    static Library library;
    static ObjectDef Obj(string id) => library.ObjectsById[id];
    static Entity Make(int id, ObjectDef def, params (int slot, string item)[] items)
    {
        var e = new Entity { Id = id, Type = def.Type, Def = def }; for (int i = 0; i < 20; i++) InventoryRules.Put(e, i, -1, "");
        foreach (var (s, item) in items) InventoryRules.Put(e, s, Obj(item).Type, "{" + s + "}"); return e;
    }
    static byte[] Bytes(OutPacket p) { var w = new WireWriter(); p.Write(w); return w.ToArray(); }

    static void Rules()
    {
        var sent = new List<OutPacket>(); var sounds = new List<string>(); var rules = new InventoryRules(t => library.Objects.TryGetValue(t, out var d) ? d : null, sent.Add, sounds.Add, () => 1234);
        string Last() { if (sent.Count == 0) return "nothing"; var p = sent[sent.Count - 1]; sent.Clear();
            return p is InvSwap s ? $"swap {s.Slot1.ObjectId}:{s.Slot1.SlotId}:{s.Slot1.ObjectType} {s.Slot2.ObjectId}:{s.Slot2.SlotId}:{s.Slot2.ObjectType}" : p is UseItem u ? $"use {u.Slot.ObjectId}:{u.Slot.SlotId}:{u.Slot.ObjectType} at {u.UsePos.X},{u.UsePos.Y} type {u.UseType} time {u.Time}" : p is InvDrop d ? $"drop {d.Slot.ObjectId}:{d.Slot.SlotId}:{d.Slot.ObjectType}" : p.GetType().Name; }
        SlotRef Inv(Entity e, int s) => new SlotRef(e, s, s < 4 ? GridKind.Equipped : GridKind.Inventory, s < 4 ? e.Def.SlotTypes[s] : -1);
        SlotRef Box(Entity e, int s) => new SlotRef(e, s, GridKind.Container);
        var wizard = Obj("Wizard"); var bag = Obj("Loot Bag 0"); int staff = Obj("Energy Staff").Type, sword = Obj("Short Sword").Type, hp = InventoryRules.HealthPotion;

        // what goes where
        Is("a wizard uses staffs", true, rules.Usable(staff, wizard)); Is("no swords", false, rules.Usable(sword, wizard)); Is("potions, always", true, rules.Usable(hp, wizard)); Is("weapon slot", 0, rules.WornSlot(staff, wizard)); Is("no slot", -1, rules.WornSlot(sword, wizard));

        var me = Make(1, wizard, (4, "Energy Staff"), (5, "Short Sword")); var box = Make(2, bag, (0, "Short Sword"), (1, "Health Potion"));
        rules.WearOrUse(me, 4); Is("wear", $"swap 1:4:{staff} 1:0:-1", Last()); Is("worn at once", staff, me.Item(0)); Is("its data goes along", "{4}", me.ItemData(0)); Is("slot empty", -1, me.Item(4));
        rules.WearOrUse(me, 5); Is("a sword is no use to a wizard", "nothing", Last()); Is("and says so", "error", sounds.Last());
        rules.DragToSlot(Inv(me, 5), Inv(me, 0), me); Is("a sword on the staff slot", "nothing", Last());
        rules.DragToSlot(Inv(me, 5), Inv(me, 11), me); Is("move", $"swap 1:5:{sword} 1:11:-1", Last());
        rules.DragToSlot(Inv(me, 0), Inv(me, 11), me); Is("a staff for a sword", "nothing", Last());
        rules.DoubleClick(Box(box, 0), me); Is("take", $"swap 2:0:{sword} 1:4:-1", Last()); Is("the bag is empty there", -1, box.Item(0));
        rules.DoubleClick(Box(box, 1), me); Is("a potion goes to the stack", $"swap 2:1:{hp} 1:254:-1", Last()); Is("one more", 1, InventoryRules.PotionCount(me, hp));
        me.Set(new StatValue { Type = StatType.HealthPotionStack, Int = 9 }); InventoryRules.Put(box, 1, hp, ""); rules.DoubleClick(Box(box, 1), me); Is("not over nine", "nothing", Last());

        // dropping
        rules.DragToGround(Inv(me, 4), me, null); Is("to the ground", $"drop 1:4:{sword}", Last()); Is("gone", -1, me.Item(4));
        InventoryRules.Put(me, 4, sword, ""); rules.DragToGround(Inv(me, 4), me, box); Is("into the open bag", $"swap 1:4:{sword} 2:0:-1", Last());
        rules.DragToGround(Box(box, 0), me, null); Is("not out of another's bag", "nothing", Last());
        InventoryRules.Put(me, 4, sword, ""); var gift = Make(3, library.Objects.Values.First(o => o.Class == "OneWayContainer")); rules.DragToSlot(Inv(me, 4), Box(gift, 0), me); Is("nothing into a gift chest", "nothing", Last());

        // full, backpack, page swap
        for (int i = 4; i < 12; i++) InventoryRules.Put(me, i, sword, ""); Is("full", -1, InventoryRules.FreeSlot(me));
        InventoryRules.Put(box, 0, hp == 0 ? 0 : sword, ""); rules.DoubleClick(Box(box, 0), me); Is("full: a sword cannot be used", "nothing", Last());
        me.Set(new StatValue { Type = StatType.Hasbackpack, Int = 1 }); Is("the backpack has room", 12, InventoryRules.FreeSlot(me));
        rules.CtrlClick(Inv(me, 6), me, false); Is("to the backpack", $"swap 1:6:{sword} 1:12:-1", Last()); rules.CtrlClick(Inv(me, 12), me, true); Is("and back", $"swap 1:12:{sword} 1:6:-1", Last());

        // potions of the stacks
        me.X = 3.5f; me.Y = 4; me.Set(new StatValue { Type = StatType.MaxHp, Int = 100 }); me.Set(new StatValue { Type = StatType.Hp, Int = 100 });
        rules.DrinkPotion(me, hp, me.X, me.Y); Is("not at full health", "nothing", Last());
        me.Set(new StatValue { Type = StatType.Corerunes, Text = "0,7,0,0" }); rules.DrinkPotion(me, hp, me.X, me.Y); Is("Pot Head may", $"use 1:254:{hp} at 3.5,4 type 1 time 1234", Last());
        InventoryRules.Put(me, 7, Obj("Potion of Attack").Type, ""); rules.ShiftClick(Inv(me, 7)); Is("drink from a slot", $"use 1:7:{Obj("Potion of Attack").Type} at 0,0 type 0 time 1234", Last()); Is("used up", -1, me.Item(7));
        me.Set(new StatValue { Type = StatType.Condition, Int = 1 << 20 }); InventoryRules.Put(me, 7, Obj("Potion of Attack").Type, ""); rules.ShiftClick(Inv(me, 7)); Is("not while paused", "nothing", Last());

        // storage
        var stock = new PotionStock(); Is("reply", true, stock.Read("<Potions max=\"20\">1,0,5,0,0,0,0,30</Potions>")); Is("max", 20, stock.Most); Is("wisdom", 30, stock.Count[7]);
        Is("max takes what is needed", 3, stock.Take(2, PotionStock.Max, 3)); Is("left", 2, stock.Count[2]); Is("nothing to consume", 0, stock.Take(1, PotionStock.Consume, 5)); Is("stat is full", 0, stock.Take(7, PotionStock.Consume, 0)); Is("sell all the same", 1, stock.Take(7, PotionStock.Sell, 0));
        Is("no xml", false, stock.Read("oops")); Is("the captured reply", true, stock.Read("<StoredPotions max=\"50\">0,0,0,0,9,0,0,5</StoredPotions>")); Is("nine of speed", 9, stock.Count[4]); Is("fifty fit", 50, stock.Most);
        stock.Read("<StoredPotions>1,2</StoredPotions>"); Is("no max given, none made up", 0, stock.Most); Is("missing counts are 0", 0, stock.Count[7]);
    }

    // every inventory packet of the two recorded sessions: the same drag in our client gives the same bytes, and what we show at once is what the server then says
    static void Captures(string root)
    {
        foreach (string file in Directory.GetFiles(Path.Combine(root, "_local"), "*.frames"))
        {
            World world = null; OutPacket ours = null; int time = 0; int swaps = 0, uses = 0, agree = 0, clicks = 0; var stock = new PotionStock(); stock.Read("<StoredPotions max=\"50\">0,0,0,0,9,0,0,5</StoredPotions>"); /* the reply of that session */ var expect = new Dictionary<(int, int), int>(); string name = Path.GetFileName(file);
            var rules = new InventoryRules(t => library.Objects.TryGetValue(t, out var d) ? d : null, p => ours = p, _ => { }, () => time);
            void Stats(Entity e, StatValue[] stats)
            {
                foreach (var v in stats)
                {
                    int slot = v.Type >= 8 && v.Type < 20 ? v.Type - 8 : v.Type >= 67 && v.Type < 75 ? v.Type - 55 : -1;
                    if (slot >= 0 && expect.Remove((e.Id, slot), out int want)) { Is(name + " shown before the server says it", v.Int, want); agree++; }
                    e.Set(v);
                }
            }
            using var r = new BinaryReader(File.OpenRead(file));
            while (r.BaseStream.Position < r.BaseStream.Length)
            {
                r.ReadInt32(); r.ReadDouble(); char dir = (char)r.ReadByte(); byte[] f = r.ReadBytes(r.ReadInt32()); var w = new WireReader(f, 1, f.Length - 1);
                if (dir == 'S')
                {
                    if (f[0] != (byte)PacketId.MapInfo && f[0] != (byte)PacketId.CreateSuccess && f[0] != (byte)PacketId.Update && f[0] != (byte)PacketId.NewTick) continue;
                    var p = PacketFactory.Incoming(f[0]); p.Read(w);
                    if (p is MapInfo m) { world = new World(m); expect.Clear(); }
                    else if (p is CreateSuccess c) world.PlayerId = c.ObjectId;
                    else if (p is Update u) { foreach (var n in u.NewObjects) { if (!library.Objects.TryGetValue(n.ObjectType, out var d)) continue; var e = new Entity { Id = n.Status.ObjectId, Type = n.ObjectType, Def = d }; world.Entities[e.Id] = e; Stats(e, n.Status.Stats); } foreach (int id in u.Drops) world.Entities.Remove(id); }
                    else if (p is NewTick t) foreach (var s in t.Statuses) if (world.Entities.TryGetValue(s.ObjectId, out var e)) Stats(e, s.Stats);
                    continue;
                }
                var me = world?.Player; if (me == null) continue;
                if (f[0] == (byte)PacketId.InvSwap)
                {
                    var from = SlotObject.Read(w); var to = SlotObject.Read(w); ours = null; swaps++;
                    SlotRef At(SlotObject s) { var e = world.Entities[s.ObjectId]; return new SlotRef(e, s.SlotId, e != me ? GridKind.Container : s.SlotId < 4 ? GridKind.Equipped : GridKind.Inventory, e == me && s.SlotId < 4 ? me.Def.SlotTypes[s.SlotId] : -1); }
                    rules.DragToSlot(At(from), At(to), me); Is(name + " InvSwap", Convert.ToHexString(f, 1, f.Length - 1), ours == null ? "nothing" : Convert.ToHexString(Bytes(ours)));
                    expect[(from.ObjectId, from.SlotId)] = At(from).Item; expect[(to.ObjectId, to.SlotId)] = At(to).Item;
                }
                else if (f[0] == (byte)PacketId.PotionStorageInteraction)
                {
                    // the character was at level 1: every stat still has room
                    int kind = f[1], action = f[2]; clicks++; Is(name + " storage click takes one", 1, stock.Take(kind, action, 20));
                    Is(name + " storage packet", Convert.ToHexString(f, 1, f.Length - 1), Convert.ToHexString(Bytes(new PotionStorageInteraction { Type = kind, Action = action })));
                }
                else if (f[0] == (byte)PacketId.UseItem && f[9] >= 254)
                {
                    time = w.I32(); var s = SlotObject.Read(w); var pos = WorldPos.Read(w); ours = null; uses++;
                    rules.DrinkPotion(me, s.ObjectType, pos.X, pos.Y); Is(name + " UseItem", Convert.ToHexString(f, 1, f.Length - 1), ours == null ? "nothing" : Convert.ToHexString(Bytes(ours)));
                }
            }
            if (clicks > 0) Is("the storage ends empty, as the second reply says", 0, stock.Count.Sum());
            Console.WriteLine($"{name}: {clicks} storage clicks, {swaps} swaps, {uses} potions, {agree} slots confirmed by the server");
        }
    }
}
