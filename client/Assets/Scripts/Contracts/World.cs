using System;
using System.Collections.Generic;
using RotfReborn.Protocol;

namespace RotfReborn
{
    /// <summary>One world: its tiles and entities, as the server told us. Only the session part changes it (Update, NewTick, Goto).</summary>
    public sealed class World
    {
        private readonly int[] tiles;
        public MapInfo Info { get; }
        public int Width => Info.Width;
        public int Height => Info.Height;
        public Dictionary<int, Entity> Entities { get; } = new Dictionary<int, Entity>();
        public int PlayerId = -1, CharId = -1, QuestId = -1;
        /// <summary>Our character, or null until its Update came.</summary>
        public Entity Player => Entities.TryGetValue(PlayerId, out var e) ? e : null;

        public World(MapInfo info)
        {
            Info = info; tiles = new int[Math.Max(0, info.Width) * Math.Max(0, info.Height)];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = NoTile;
        }

        public const int NoTile = 255;
        public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
        public int TileAt(int x, int y) => Inside(x, y) ? tiles[y * Width + x] : NoTile;

        public event Action<int, int, int> TileChanged;
        public event Action<Entity> Added, Removed;
        /// <summary>Stats came for an entity (also the first ones, before Added). The bytes are the changed StatType ids.</summary>
        public event Action<Entity, IReadOnlyList<byte>> StatsChanged;

        /// <summary>A player's handleLevelUp (ours) or levelUpEffect (others), and handleExpUp/handleFameUp with how much (exp, fame). Raised after StatsChanged,
        /// for others only when the AIR client shows it.</summary>
        public event Action<Entity> LeveledUp; public event Action<Entity, int, int> Gained;

        public void SetTile(int x, int y, int type) { if (!Inside(x, y)) return; tiles[y * Width + x] = type; TileChanged?.Invoke(x, y, type); }
        public void Add(Entity e) { Entities[e.Id] = e; Added?.Invoke(e); }
        public void Remove(int id) { if (Entities.TryGetValue(id, out var e)) { Entities.Remove(id); Removed?.Invoke(e); } }
        public void RaiseStats(Entity e, IReadOnlyList<byte> changed) => StatsChanged?.Invoke(e, changed);
        public void RaiseLevelUp(Entity e) => LeveledUp?.Invoke(e);
        public void RaiseGained(Entity e, int exp, int fame) => Gained?.Invoke(e, exp, fame);
    }

    /// <summary>One object of the world. Stats are kept raw; use the named getters or Int/Text with a StatType id.</summary>
    public sealed class Entity
    {
        private readonly StatValue[] stats = new StatValue[256];
        private readonly bool[] has = new bool[256];

        public int Id; public int Type; public ObjectDef Def;
        /// <summary>Where it is drawn this frame (moved every frame by the movement part) and where the server last said it is.</summary>
        public float X, Y, Z, ServerX, ServerY;
        public float MoveX, MoveY; // tiles per ms, the AIR client's moveVec_
        public float Facing; public float AttackAngle; public int AttackStart = int.MinValue, AttackPeriod;
        /// <summary>When it last used its ability (ours only): what the hands do in first person.</summary>
        public int AbilityStart = int.MinValue / 2;
        public int LastTickTime, LastTickId = -1;
        /// <summary>dead_: a hit killed it; the server takes it away shortly.</summary>
        public bool Dead;
        /// <summary>FlashDescription, set by combat: until FlashStart + FlashPeriod * FlashRepeats the picture glows toward FlashColor. No flash at 0 repeats.</summary>
        public int FlashStart, FlashColor, FlashPeriod, FlashRepeats;

        public void Set(StatValue v) { stats[v.Type] = v; has[v.Type] = true; }
        public bool Has(byte stat) => has[stat];
        public int Int(byte stat, int none = 0) => has[stat] ? stats[stat].Int : none;
        public float Float(byte stat, float none = 0) => has[stat] ? stats[stat].Float : none;
        public string Text(byte stat) => has[stat] ? stats[stat].Text ?? "" : "";

        public int Hp => Int(StatType.Hp); public int MaxHp => Int(StatType.MaxHp);
        public int Mp => Int(StatType.Mp); public int MaxMp => Int(StatType.MaxMp);
        public string Name => Text(StatType.Name);
        public int Size => Int(StatType.Size, 100);
        public bool IsPlayer => Def != null && Def.IsPlayer;
        /// <summary>Both condition words (docs/air .../util/ConditionEffect.txt). Effect n below 32 is bit n-1; the second word starts at effect 32, so from there it is bit n.</summary>
        public ulong Conditions => (uint)Int(StatType.Condition) | (ulong)(uint)Int(StatType.Condition2) << 32;
        public bool Condition(int effect) => effect > 0 && (Conditions >> (effect < 32 ? effect - 1 : effect) & 1) != 0;

        /// <summary>Item in slot 0-11 (worn and inventory) or 12-19 (backpack); -1 when empty.</summary>
        public int Item(int slot) => Int((byte)(slot < 12 ? StatType.Inventory0 + slot : StatType.Backpack0 + slot - 12), -1);
        public string ItemData(int slot) => Text((byte)(slot < 12 ? StatType.Invdata0 + slot : StatType.Backpackdata0 + slot - 12));
    }
}
