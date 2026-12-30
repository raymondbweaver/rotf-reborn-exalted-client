using System;
using System.Collections.Generic;
using System.Globalization;
using RotfReborn.Protocol;

namespace RotfReborn.Controls
{
    /// <summary>
    /// Moves everything, once a frame, before combat and drawing: ourselves with PlayerMover, the rest with ObjectMover (the update methods called by the
    /// AIR client's Map.update), and turns characters the way getTexture does. Only this writes Entity.X and Y after an entity was added.
    /// </summary>
    [GameSystem(50)]
    public sealed class MovementSystem : GameSystem, IMovement, IMoveMap
    {
        private sealed class Body
        {
            public Entity E; public ObjectMover Mover; public bool Static, DontFaceAttacks, HasMoveZ; public float MoveZ;
        }

        private readonly Dictionary<int, Body> bodies = new Dictionary<int, Body>();
        private readonly List<Body> order = new List<Body>();
        private readonly MoveReport report = new MoveReport();
        private readonly Field<Entity> standing = new Field<Entity>();
        private World world; private IGameData data; private InputSystem input; private IOptions options;
        private PlayerMover me; private Entity mine;
        private int lastTickId = -1;

        private int StepTime; // gs_.lastUpdate_: the time X and Y belong to
        public int Analog => input?.Analog ?? 17;
        public int CameraByte => MoveReport.EncodeAngle(Angle);
        public int MouseXByte => MoveReport.EncodeMouse(input?.MapMouse.x ?? 0, 400);
        public int MouseYByte => MoveReport.EncodeMouse(input?.MapMouse.y ?? 0, 300);
        public IReadOnlyList<MoveRecord> Records => report.Records;
        public int LastClearTime => report.LastClear;
        public void ClearRecords(int time) => report.Clear(time);
        /// <summary>For the options screen and tests: our speed in tiles a second.</summary>
        public double Speed => me == null ? 0 : me.MoveSpeed() * 1000;

        private double Angle => Ctx.Get<IWorldView>()?.CameraAngle ?? options?.Get("cameraAngle", OptionsStore.DefaultAngle) ?? OptionsStore.DefaultAngle;

        protected override void Init()
        {
            Ctx.Provide<IMovement>(this);
            // After the session's handler, which has given every status of this tick to OnTickPos: gsc_.lastTickId_.
            Ctx.Packets.On<NewTick>(p => lastTickId = p.TickId);
        }

        public override void Start() { data = Ctx.Get<IGameData>(); options = Ctx.Get<IOptions>(); input = Ctx.Get<IInput>() as InputSystem; }

        public override void EnterWorld()
        {
            Forget(); world = Ctx.World; standing.Enter(world.Width, world.Height);
            world.Added += OnAdded; world.Removed += OnRemoved; world.StatsChanged += OnStats;
            foreach (var e in world.Entities.Values) OnAdded(e);
            me = new PlayerMover(this); lastTickId = -1; report.Reset(); StepTime = Ctx.Now;
        }

        public override void LeaveWorld() => Forget();

        private void Forget()
        {
            if (world != null) { world.Added -= OnAdded; world.Removed -= OnRemoved; world.StatsChanged -= OnStats; }
            world = null; me = null; mine = null; bodies.Clear(); order.Clear(); standing.Clear();
        }

        // ---- the map as the movement sees it
        public bool Inside(int x, int y) => world != null && world.Inside(x, y);
        public int TileAt(int x, int y) => world == null ? World.NoTile : world.TileAt(x, y);
        public GroundDef Ground(int type) => data?.Ground(type);
        public ObjectDef StandingAt(int x, int y) => Inside(x, y) ? standing[x, y]?.Def : null;

        // ---- entities
        private void OnAdded(Entity e)
        {
            var def = e.Def; var b = new Body { E = e, Mover = new ObjectMover(e.X, e.Y), Static = def != null && def.Static };
            if (def != null)
            {
                e.Z = def.Z; b.DontFaceAttacks = def.Xml?.Element("DontFaceAttacks") != null;
                var moving = def.Xml?.Element("WhileMoving"); b.HasMoveZ = moving != null;
                if (moving?.Element("Z") is System.Xml.Linq.XElement z) float.TryParse(z.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out b.MoveZ);
            }
            if (bodies.TryGetValue(e.Id, out var old)) order.Remove(old);
            bodies[e.Id] = b; order.Add(b);
            if (b.Static) Stand(e, e.X, e.Y);
        }

        private void OnRemoved(Entity e)
        {
            if (!bodies.TryGetValue(e.Id, out var b) || b.E != e) return;
            bodies.Remove(e.Id); order.Remove(b); if (b.Static) Leave(e); if (e == mine) mine = null;
        }

        /// <summary>Square.obj_: the last static object put on a square; walls and trees stop us through it.</summary>
        private void Stand(Entity e, double x, double y) { if (Inside((int)x, (int)y)) standing[(int)x, (int)y] = e; }
        private void Leave(Entity e) { if (Inside((int)e.X, (int)e.Y) && standing[(int)e.X, (int)e.Y] == e) standing[(int)e.X, (int)e.Y] = null; }

        private void OnStats(Entity e, IReadOnlyList<byte> changed)
        {
            if (me == null || e.Id != world.PlayerId) return;
            for (int i = 0; i < changed.Count; i++)
            {
                byte s = changed[i];
                if (s == StatType.Forcetargetx || s == StatType.Forcetargety || s == StatType.Forcespeed) me.SetForce(s, e.Float(s));
                else if (s == StatType.SinkLevel) ShowSink(); // ours is our own count
            }
        }

        private void ShowSink() { if (mine != null) mine.Set(new StatValue { Type = StatType.SinkLevel, Int = me.SinkLevel }); }

        public void OnTickPos(Entity e, float x, float y, int tickTime, int tickId)
        {
            if (e.Id == world?.PlayerId || !bodies.TryGetValue(e.Id, out var b)) return;
            b.Mover.OnTick(x, y, tickTime, tickId, lastTickId, StepTime); Write(b);
        }

        public void OnGoto(Entity e, float x, float y, int time)
        {
            if (!bodies.TryGetValue(e.Id, out var b)) return;
            b.Mover.OnGoto(x, y, time);
            if (e.Id == world.PlayerId && me != null) { me.Place(x, y); me.MoveX = me.MoveY = 0; e.X = (float)me.X; e.Y = (float)me.Y; e.MoveX = e.MoveY = 0; } else Write(b);
        }

        public void OnMove(int time)
        {
            if (me == null || mine == null) return;
            var here = StandingAt((int)me.X, (int)me.Y);
            if (here?.Xml?.Element("Teleport") != null) Ctx.Send(new ActivateTeleporter { Time = time, Position = new WorldPos((float)me.X, (float)me.Y) });
            int before = me.SinkLevel; me.AfterMovePacket(); if (before != me.SinkLevel) ShowSink();
        }

        // ---- input
        /// <summary>setRelativeMovement: from MapUserInput after every key event.</summary>
        internal void SetInput(double rotate, double x, double y) { if (me == null || mine == null) return; me.Conditions = mine.Conditions; me.SetInput(rotate, x, y); }

        public override void Tick(int now, int dt)
        {
            if (world == null || me == null) return;
            dt = Math.Max(0, now - StepTime);
            var player = world.Player;
            if (player != mine) { mine = player; if (player != null) { me.Place(player.X, player.Y); ShowSink(); } }
            for (int i = 0; i < order.Count; i++)
            {
                var b = order[i]; if (b.E == mine) continue;
                if (b.Mover.Update(now, lastTickId) || b.Mover.MoveX != b.E.MoveX || b.Mover.MoveY != b.E.MoveY) Write(b);
                if (b.HasMoveZ) b.E.Z = b.Mover.Moving ? b.MoveZ : b.E.Def.Z;
                Face(b, now);
            }
            if (mine != null) StepPlayer(now, dt);
            StepTime = now;
        }

        private void StepPlayer(int now, int dt)
        {
            me.Speed = mine.Int(StatType.Speed); me.Conditions = mine.Conditions;
            double before = me.CameraAngle = Angle;
            me.Update(dt);
            if (me.CameraAngle != before) { var view = Ctx.Get<IWorldView>(); if (view != null) view.CameraAngle = (float)me.CameraAngle; else options?.Set("cameraAngle", me.CameraAngle); }
            mine.X = (float)me.X; mine.Y = (float)me.Y; mine.MoveX = (float)me.MoveX; mine.MoveY = (float)me.MoveY;
            if (bodies.TryGetValue(mine.Id, out var b)) Face(b, now);
            report.Add(now, me.X, me.Y);
        }

        private void Write(Body b)
        {
            var e = b.E; var m = b.Mover;
            if (m.X >= 0 && m.Y >= 0 && Inside((int)m.X, (int)m.Y)) // GameObject.moveTo refuses anything off the map
            {
                if (b.Static) { Leave(e); e.X = (float)m.X; e.Y = (float)m.Y; Stand(e, e.X, e.Y); } else { e.X = (float)m.X; e.Y = (float)m.Y; }
            }
            e.MoveX = (float)m.MoveX; e.MoveY = (float)m.MoveY;
        }

        /// <summary>facing_ in GameObject.getTexture and Player.getTexture: toward an attack while it lasts, else the way it walks.</summary>
        private static void Face(Body b, int now)
        {
            var e = b.E;
            if (now < e.AttackStart + (e.IsPlayer ? e.AttackPeriod : 300)) { if (e.IsPlayer || !b.DontFaceAttacks) e.Facing = e.AttackAngle; return; }
            float still = e.IsPlayer ? 0 : 1e-5f;
            if (Math.Abs(e.MoveX) > still || Math.Abs(e.MoveY) > still) e.Facing = (float)Math.Atan2(e.MoveY, e.MoveX);
        }
    }
}
