using System;
using System.Collections.Generic;
using RotfReborn.Protocol;

namespace RotfReborn.Session
{
    /// <summary>
    /// Applies Update, NewTick and Goto to a World as GameServerConnection's addObject, processObjectStatus and updateGameObject with Map's
    /// addObj and removeObj do. Plain C#, so tests can feed it a capture.
    /// </summary>
    public sealed class WorldUpdater
    {
        private readonly World world;
        private readonly List<byte> changed = new List<byte>(32);
        private readonly HashSet<int> unknown = new HashSet<int>();
        /// <summary>Type to definition; null while the data part is missing, then every object is let in without one.</summary>
        public Func<int, ObjectDef> Defs;
        /// <summary>The input part, or null: then objects jump to where the server says they are.</summary>
        public IMovement Movement;
        /// <summary>The option noAllyNotifications.</summary>
        public bool NoAllyNotifications;
        /// <summary>Without the input part our own character follows the server too (a replayed session).</summary>
        public bool MoveOwn;
        public event Action<int> UnknownType;

        public WorldUpdater(World world) { this.world = world; }

        public void Apply(Update p)
        {
            foreach (var t in p.Tiles) world.SetTile(t.X, t.Y, t.Type);
            foreach (var n in p.NewObjects) Add(n);
            foreach (int id in p.Drops) world.Remove(id);
        }

        private void Add(NewObject n)
        {
            ObjectStatus s = n.Status;
            // Map.internalAddObj: an id that is still there keeps its object, which only takes the new stats.
            if (world.Entities.TryGetValue(s.ObjectId, out var old)) { Status(old, s); return; }
            ObjectDef def = Defs?.Invoke(n.ObjectType);
            if (Defs != null && def == null) { if (unknown.Add(n.ObjectType)) UnknownType?.Invoke(n.ObjectType); return; }
            // GameObject.addTo fails outside the map.
            if (!(s.Pos.X >= 0 && s.Pos.Y >= 0 && s.Pos.X < world.Width && s.Pos.Y < world.Height)) return;
            var e = new Entity { Id = s.ObjectId, Type = n.ObjectType, Def = def, X = s.Pos.X, Y = s.Pos.Y, ServerX = s.Pos.X, ServerY = s.Pos.Y };
            Status(e, s);
            world.Add(e);
        }

        public void Apply(NewTick p, int now)
        {
            foreach (var s in p.Statuses)
            {
                if (!world.Entities.TryGetValue(s.ObjectId, out var e)) continue;
                bool mine = s.ObjectId == world.PlayerId;
                e.ServerX = s.Pos.X; e.ServerY = s.Pos.Y;
                if (p.TickTime != 0 && !mine && Movement != null) Movement.OnTickPos(e, s.Pos.X, s.Pos.Y, p.TickTime, p.TickId);
                else if (Movement == null && (!mine || MoveOwn)) { e.X = s.Pos.X; e.Y = s.Pos.Y; }
                e.LastTickId = p.TickId; e.LastTickTime = now;
                Status(e, s);
            }
        }

        public void Apply(Goto p, int now)
        {
            if (!world.Entities.TryGetValue(p.ObjectId, out var e)) return;
            e.ServerX = p.Pos.X; e.ServerY = p.Pos.Y;
            if (Movement != null) { Movement.OnGoto(e, p.Pos.X, p.Pos.Y, now); return; }
            e.X = p.Pos.X; e.Y = p.Pos.Y; e.MoveX = e.MoveY = 0;
        }

        private void Status(Entity e, ObjectStatus s)
        {
            if (s.Stats.Length == 0) return;
            bool mine = e.Id == world.PlayerId;
            int level = e.Int(StatType.Level, -1), exp = e.Int(StatType.Exp), fame = e.Int(StatType.Fame);
            changed.Clear();
            foreach (var v in s.Stats)
            {
                if (!Applies(v.Type, mine)) continue;
                e.Set(v); changed.Add(v.Type);
                // No party, no leader.
                if (v.Type == StatType.Partyid && v.Int < 1) { e.Set(new StatValue { Type = StatType.Ispartyleader }); changed.Add(StatType.Ispartyleader); }
            }
            if (changed.Count > 0) world.RaiseStats(e, changed);

            // The first level of a player is where it starts, not a gain.
            if (level == -1 || (e.Def != null && !e.Def.IsPlayer)) return;
            int newLevel = e.Int(StatType.Level, -1), newExp = e.Int(StatType.Exp);
            if (newLevel > level) { if (mine || NoAllyNotifications) world.RaiseLevelUp(e); }
            // The option works the other way round from its text ("Disable Ally Notifications"): the AIR client shows other players' gains only when it is on.
            else if (newExp > exp && (mine || NoAllyNotifications)) world.RaiseGained(e, newExp - exp, e.Int(StatType.Fame) - fame);
        }

        /// <summary>updateGameObject's isMyObject checks: what it ignores for our own character (it knows better) and for everybody else.</summary>
        public static bool Applies(byte stat, bool mine)
        {
            switch (stat)
            {
                case StatType.Tf: case StatType.SinkLevel: return !mine;
                case StatType.Forcetargetx: case StatType.Forcetargety: case StatType.Forcespeed: case StatType.Evade: return mine;
                default: return true;
            }
        }
    }
}
