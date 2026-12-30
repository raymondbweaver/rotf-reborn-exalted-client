using System;
using System.Collections.Generic;
using RotfReborn.Protocol;
using RotfReborn.Session;

namespace RotfReborn.Combat
{
    /// <summary>One flying Projectile.</summary>
    /// <summary>What became of a shot, for its looks: out of range, a wall, somebody hit, off the map.</summary>
    public enum ShotEnd { Range, Wall, Target, Edge }

    public sealed class Shot
    {
        public BodyDef Container; public ProjectileDef Props;
        public int OwnerId, BulletId, ContainerType, StartTime, Damage, LastTrail;
        public double StartX, StartY, X, Y, Z, Angle, DirAngle, SpeedMul;
        public bool HitsPlayers, ReturnHits, Returning, Live;
        public readonly Dictionary<int, int> Struck = new Dictionary<int, int>(); // multiHitDict_: 1 on the way out, 2 on the way back
        public ShotEnd End;
        public object Look; // the drawing side's texture for it
        public object Notes; // what the drawing side has worked out about its way; it knows itself whether they are still about this shot
        public bool HitsEnemies => !HitsPlayers;
    }

    /// <summary>What a shot or blast does outside the field: the packets, texts and particles.</summary>
    public interface ICombatEvents
    {
        void Send(OutPacket p);
        void Queue(OutPacket p);
        void Miss(Entity target);
        /// <summary>GameObject.damage for a hit this client worked out.</summary>
        void Damage(Entity target, int amount, int[] effects, bool kill, Shot by, bool pierce);
        /// <summary>Projectile.spawnHit: sparks where a player's shot met a wall.</summary>
        void WallSparks(Shot s);
        void CountDamage(Entity target, int amount);
    }

    /// <summary>
    /// The flying shots of one world and what they meet: Projectile.update and getHit, and the target lists of Map.update.
    /// No Unity here, so tests can replay a captured fight through it.
    /// </summary>
    public sealed class ShotField
    {
        private struct Target { public Entity E; public BodyDef B; }
        private static readonly Comparison<Target> ByX = (a, b) => a.E.X.CompareTo(b.E.X);
        private const double Radius = 0.5; // radius_: nothing in the AIR client changes it

        private readonly World world;
        private readonly BodyLibrary bodies;
        private readonly Func<int, GroundDef> ground;
        private readonly ICombatEvents events;
        private readonly GameRandom evasion; // evasionRand_
        private readonly Random chance;
        private readonly List<Shot> shots = new List<Shot>();
        private readonly List<Shot> finished = new List<Shot>();
        private readonly Stack<Shot> pool = new Stack<Shot>();
        private readonly Dictionary<int, Shot> byKey = new Dictionary<int, Shot>(); // objBullIdToObjId_
        private readonly Dictionary<int, Entity> statics = new Dictionary<int, Entity>(); // Square.obj_
        private readonly List<Target> enemies = new List<Target>(), players = new List<Target>();

        /// <summary>The "Consistent Onslaught" rune: our hits pierce.</summary>
        public bool Onslaught;
        /// <summary>For the drawing only: a shot is over, or one that hits many has hit somebody.</summary>
        public Action<Shot, ShotEnd> Ended;
        public IReadOnlyList<Shot> Shots => shots;

        public ShotField(World world, BodyLibrary bodies, Func<int, GroundDef> ground, ICombatEvents events, GameRandom evasion, Random chance)
        {
            this.world = world; this.bodies = bodies; this.ground = ground; this.events = events; this.evasion = evasion; this.chance = chance;
            foreach (var e in world.Entities.Values) OnAdded(e);
            world.Added += OnAdded; world.Removed += OnRemoved;
        }

        public void Close() { world.Added -= OnAdded; world.Removed -= OnRemoved; shots.Clear(); byKey.Clear(); }

        private int Cell(double x, double y) => (int)x + (int)y * world.Width;
        private bool Inside(double x, double y) => x >= 0 && y >= 0 && x < world.Width && y < world.Height;
        private void OnAdded(Entity e) { if (e.Def != null && e.Def.Static && Inside(e.X, e.Y)) statics[Cell(e.X, e.Y)] = e; }
        private void OnRemoved(Entity e)
        {
            if (e.Def != null && e.Def.Static && Inside(e.X, e.Y) && statics.TryGetValue(Cell(e.X, e.Y), out var s) && s == e) statics.Remove(Cell(e.X, e.Y));
        }
        /// <summary>The still object on a square (Square.obj_), or null.</summary>
        public Entity StaticAt(double x, double y) => Inside(x, y) && statics.TryGetValue(Cell(x, y), out var e) ? e : null;

        private static int Key(int owner, int bullet) => bullet << 24 | owner;

        /// <summary>reset, setDamage and Map.addObj. Null when the type has no such shot or the place is off the map.</summary>
        public Shot Add(int containerType, int bulletType, int ownerId, int bulletId, double angle, int time, double x, double y, int damage, double speedMul = 1)
        {
            BodyDef c = bodies.Get(containerType);
            if (c == null || !c.Def.Projectiles.TryGetValue(bulletType, out var props) || !Inside(x, y)) return null;
            Shot s = pool.Count > 0 ? pool.Pop() : new Shot();
            s.Container = c; s.Props = props; s.ContainerType = containerType; s.OwnerId = ownerId; s.BulletId = bulletId;
            s.Angle = s.DirAngle = CombatMath.BoundToPi(angle); s.StartTime = time; s.SpeedMul = speedMul; s.Damage = damage;
            s.StartX = s.X = x; s.StartY = s.Y = y; s.LastTrail = 0; s.Look = null; s.Live = true;
            s.HitsPlayers = c.Def.IsEnemy;
            s.ReturnHits = props.MultiHit && props.Boomerang && s.HitsEnemies; s.Returning = false; s.Struck.Clear();
            s.Z = Height(s);
            byKey[Key(ownerId, bulletId)] = s; shots.Add(s);
            return s;
        }

        /// <summary>Projectile.addTo: half a tile up, lower over sinking ground or from a sunken player.</summary>
        private double Height(Shot s)
        {
            GroundDef g = ground(world.TileAt((int)s.StartX, (int)s.StartY));
            if (!s.Container.Def.Flying && g != null && g.Sink)
            {
                Entity o = StaticAt(s.StartX, s.StartY);
                return o?.Def != null && o.Def.ProtectFromSink ? 0.5 : 0.1;
            }
            int sunk = world.Entities.TryGetValue(s.OwnerId, out var owner) && owner.IsPlayer ? owner.Int(StatType.SinkLevel) : 0;
            return sunk > 0 ? 0.5 - 0.4 * (sunk / 72.0) : 0.5;
        }

        /// <summary>onDamage: the shot the server says has hit. It goes unless it hits many.</summary>
        public Shot Struck(int ownerId, int bulletId)
        {
            if (!byKey.TryGetValue(Key(ownerId, bulletId), out var s)) return null;
            if (!s.Props.MultiHit) { int at = shots.IndexOf(s); if (at >= 0) { Ended?.Invoke(s, ShotEnd.Target); RemoveAt(at); } }
            return s; // its fields stay good until the pool hands it out again
        }

        private void RemoveAt(int i)
        {
            Shot s = shots[i];
            shots[i] = shots[shots.Count - 1]; shots.RemoveAt(shots.Count - 1);
            byKey.Remove(Key(s.OwnerId, s.BulletId)); s.Live = false; pool.Push(s);
        }

        /// <summary>One frame, after everybody moved: Map.update's target lists, then every shot.</summary>
        public void Update(int now, bool smartAngle)
        {
            enemies.Clear(); players.Clear();
            foreach (var e in world.Entities.Values)
            {
                if (e.Def == null || !e.Def.IsEnemy && !e.Def.IsPlayer) continue;
                BodyDef b = bodies.Of(e);
                if (!BodyLibrary.Untargetable(e, b)) (e.Def.IsEnemy ? enemies : players).Add(new Target { E = e, B = b });
            }
            enemies.Sort(ByX); players.Sort(ByX);
            // in order, the finished ones out afterwards as Map.update does: our evasion rolls and PlayerHits must keep one order
            for (int i = 0; i < shots.Count; i++) if (!Step(shots[i], now, smartAngle)) finished.Add(shots[i]);
            foreach (Shot s in finished) { Ended?.Invoke(s, s.End); RemoveAt(shots.IndexOf(s)); }
            finished.Clear();
        }

        private bool Step(Shot s, int now, bool smartAngle)
        {
            int age = now - s.StartTime;
            s.End = ShotEnd.Range; if (age > s.Props.Lifetime) return false;
            s.Props.PositionAt(age, s.StartX, s.StartY, s.Angle, s.BulletId, s.SpeedMul, out double x, out double y);
            double dx = x - s.X, dy = y - s.Y;
            if (smartAngle && dx * dx + dy * dy > 1e-8) s.DirAngle = Math.Atan2(dy, dx);
            if (Inside(x, y)) { s.X = x; s.Y = y; }
            Entity wall = StaticAt(s.X, s.Y);
            if (!Inside(x, y) || world.TileAt((int)x, (int)y) == World.NoTile)
            {
                s.End = wall != null ? ShotEnd.Wall : ShotEnd.Edge;
                if (s.HitsPlayers) events.Send(new SquareHit { Time = now, BulletId = s.BulletId, ObjectId = s.OwnerId });
                else if (wall != null) events.WallSparks(s);
                return false;
            }
            if (wall?.Def != null && (!wall.Def.IsEnemy || s.HitsPlayers) && (wall.Def.EnemyOccupySquare || !s.Props.PassesCover && wall.Def.OccupySquare))
            {
                s.End = ShotEnd.Wall;
                if (s.HitsPlayers) events.Send(new OtherHit { Time = now, BulletId = s.BulletId, ObjectId = s.OwnerId, TargetId = wall.Id });
                else events.WallSparks(s);
                return false;
            }
            s.Returning = s.ReturnHits && s.Props.Progress(age / Math.Max(1.0, s.Props.Lifetime)) > 0.5;

            Target t = Hit(s, x, y);
            if (t.E == null) return true;
            Entity me = world.Player;
            bool enemy = t.E.Def.IsEnemy;
            if (me != null && (s.HitsPlayers || enemy && s.OwnerId == me.Id)) Report(s, t, me, enemy, now);
            if (!s.Props.MultiHit) { s.End = ShotEnd.Target; return false; }
            Ended?.Invoke(s, ShotEnd.Target);
            s.Struck[t.E.Id] = s.Returning ? 2 : 1;
            return true;
        }

        private void Report(Shot s, Target t, Entity me, bool enemy, int now)
        {
            bool pierce = s.Props.ArmorPiercing || enemy && Onslaught;
            int d = CombatMath.DamageWithDefense(s.Damage, BodyLibrary.Defense(t.E, t.B), pierce, t.E.Conditions);
            if (t.E == me)
            {
                // the roll is in step with the server's; the hit is reported either way
                if (evasion.RollAlways(me.Int(StatType.Evasion))) events.Miss(me); else events.Damage(me, d, null, false, s, false);
                events.Send(new PlayerHit { BulletId = s.BulletId, ObjectId = s.OwnerId });
            }
            else if (enemy)
            {
                if (chance.NextDouble() * 100 < 2) { events.Miss(t.E); return; } // getHitMiss: 2 % of our hits are never reported
                events.Queue(new EnemyHit { Time = now, BulletId = s.BulletId, TargetId = t.E.Id });
                events.Damage(t.E, d, s.Props.Effects, false, s, pierce);
                if (t.B != null && t.B.Tracked) events.CountDamage(t.E, d);
            }
            else if (!s.Props.MultiHit) events.Send(new OtherHit { Time = now, BulletId = s.BulletId, ObjectId = s.OwnerId, TargetId = t.E.Id });
        }

        /// <summary>getHit: the nearest target within half a tile on both axes; our own player before anybody else.</summary>
        private Target Hit(Shot s, double x, double y)
        {
            var list = s.HitsEnemies ? enemies : players;
            int lo = 0, hi = list.Count;
            while (lo < hi) { int mid = lo + hi >> 1; if (list[mid].E.X < x - Radius) lo = mid + 1; else hi = mid; }
            Target best = default; double bestDist = double.MaxValue;
            for (int i = lo; i < list.Count; i++)
            {
                Target t = list[i];
                if (t.E.X > x + Radius) break;
                double dx = Math.Abs(t.E.X - x), dy = Math.Abs(t.E.Y - y);
                if (dx > Radius || dy > Radius) continue;
                if (s.Props.MultiHit && s.Struck.TryGetValue(t.E.Id, out int leg) && (!s.Returning || leg == 2)) continue;
                if (BodyLibrary.Untargetable(t.E, t.B)) continue; // an earlier shot of this frame may have changed it
                if (t.E.Id == world.PlayerId) return t;
                double d = dx * dx + dy * dy;
                if (d < bestDist) { bestDist = d; best = t; }
            }
            return best;
        }
    }
}
