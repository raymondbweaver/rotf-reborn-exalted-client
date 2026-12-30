using System;
using RotfReborn.Protocol;

namespace RotfReborn.Controls
{
    /// <summary>What the movement needs to know of a tile and of what stands on it.</summary>
    public interface IMoveMap
    {
        bool Inside(int x, int y);
        /// <summary>World.NoTile where the server sent nothing yet.</summary>
        int TileAt(int x, int y);
        GroundDef Ground(int tileType);
        /// <summary>The static object of that square (AIR Square.obj_), or null.</summary>
        ObjectDef StandingAt(int x, int y);
    }

    /// <summary>
    /// Movement of our own character: the AIR client's Player.update, getMoveSpeed, walkTo, modifyMove, modifyStep, isValidPosition and onMove,
    /// number for number, because the server checks it. Doubles, as ActionScript's Number. No Unity types: tests/Input.Tests replays captures through it.
    /// </summary>
    public sealed class PlayerMover
    {
        public const double MinMoveSpeed = 0.004, MaxMoveSpeed = 0.0096, RotateSpeed = 0.003, MoveThreshold = 0.4;
        public const int MaxSinkLevel = 72;
        // condition_[0] and, above bit 31, condition_[1]
        public const ulong Slowed = 8, Confused = 1024, Paralyzed = 8192, Speedy = 16384, Paused = 1048576, NinjaSpeedy = 268435456, Petrified = 8UL << 32;

        private readonly IMoveMap map;
        private bool hasInput, forceReady;
        private double relX, relY, forceX, forceY, forceSpeed;

        public double X, Y, MoveX, MoveY;
        /// <summary>AIR Parameters.data_.cameraAngle, turned here while a rotate key is held.</summary>
        public double CameraAngle;
        public double Rotate { get; private set; }
        /// <summary>Speed of the tile we stood on at the last Move (moveMultiplier_).</summary>
        public double Multiplier = 1;
        public int SinkLevel;
        /// <summary>The SPEED stat, boosts included, and both condition words, as the server last sent them.</summary>
        public int Speed; public ulong Conditions;

        public PlayerMover(IMoveMap map) { this.map = map; }

        private bool Is(ulong mask) => (Conditions & mask) != 0;
        public bool IsPaused => Is(Paused);
        /// <summary>False until the first key: before that the AIR client treats us as any other object.</summary>
        public bool HasInput => hasInput;

        public void Place(double x, double y) { if (!map.Inside(Floor(x), Floor(y)) || x < 0 || y < 0) return; X = x; Y = y; }

        /// <summary>Player.setRelativeMovement: screen directions, right and down positive. Confusion is looked at only here, as there.</summary>
        public void SetInput(double rotate, double x, double y)
        {
            hasInput = true; Rotate = rotate; relX = x; relY = y;
            if (Is(Confused)) { relX = -y; relY = -x; Rotate = -rotate; }
        }

        /// <summary>RotF's pull: the server walks us to a point (stats FORCETARGETX, FORCETARGETY, FORCESPEED in tiles a second).</summary>
        public void SetForce(byte stat, double value)
        {
            if (stat == StatType.Forcetargetx) { forceX = value; forceReady = true; }
            else if (stat == StatType.Forcetargety) { forceY = value; forceReady = true; }
            else if (stat == StatType.Forcespeed) { forceSpeed = value; if (value <= 0) forceReady = false; }
        }

        /// <summary>Player.getMoveSpeed, tiles a millisecond.</summary>
        public double MoveSpeed()
        {
            if (Is(Slowed)) return MinMoveSpeed * Multiplier;
            double v = MinMoveSpeed + Speed / 75.0 * (MaxMoveSpeed - MinMoveSpeed);
            if (Is(Speedy | NinjaSpeedy)) v *= 1.35;
            return v * Multiplier;
        }

        /// <summary>One frame of Player.update for map_.player_. False when no key was ever pressed: the caller interpolates us like the others.</summary>
        public bool Update(int dt)
        {
            if (IsPaused) return true;
            if (forceReady && forceSpeed > 0)
            {
                double dx = forceX - X, dy = forceY - Y, dist = Math.Sqrt(dx * dx + dy * dy), step = forceSpeed * dt / 1000;
                if (dist <= Math.Max(0.25, step)) { WalkTo(forceX, forceY); forceReady = false; }
                else WalkTo(X + dx / dist * step, Y + dy / dist * step);
            }
            if (!hasInput) return false;
            if (Rotate != 0) CameraAngle += dt * RotateSpeed * Rotate;
            if (relX != 0 || relY != 0)
            {
                double speed = MoveSpeed(), angle = CameraAngle + Math.Atan2(relY, relX);
                MoveX = speed * Math.Cos(angle); MoveY = speed * Math.Sin(angle);
            }
            else MoveX = MoveY = 0;
            var ground = GroundAt(X, Y);
            if (ground != null && ground.Push) { MoveX -= ground.AnimateDx / 1000.0; MoveY -= ground.AnimateDy / 1000.0; }
            WalkTo(X + dt * MoveX, Y + dt * MoveY);
            return true;
        }

        /// <summary>Player.onMove, right after each Move packet: sinking and the tile's speed count from here to the next one.</summary>
        public void AfterMovePacket()
        {
            var g = GroundAt(X, Y); double tile = g?.Speed ?? 1;
            if (g != null && g.Sinking)
            {
                SinkLevel = Math.Min(SinkLevel + 1, MaxSinkLevel);
                Multiplier = 0.1 + (1 - SinkLevel / (double)MaxSinkLevel) * (tile - 0.1);
            }
            else { SinkLevel = 0; Multiplier = tile; }
        }

        private void WalkTo(double x, double y)
        {
            if (Is(Paralyzed | Petrified)) return;
            double dx = x - X, dy = y - Y, nx, ny;
            if (dx < MoveThreshold && dx > -MoveThreshold && dy < MoveThreshold && dy > -MoveThreshold) { ModifyStep(x, y, out nx, out ny); Place(nx, ny); return; }
            // A long step goes in pieces of 0.4 tiles. As in the AIR client each piece is still judged from where the frame began.
            double part = MoveThreshold / Math.Max(Math.Abs(dx), Math.Abs(dy)), done = 0; bool last = false;
            nx = X; ny = Y;
            while (!last)
            {
                if (done + part >= 1) { part = 1 - done; last = true; }
                ModifyStep(nx + dx * part, ny + dy * part, out nx, out ny); done += part;
            }
            Place(nx, ny);
        }

        private void ModifyStep(double x, double y, out double nx, out double ny)
        {
            bool crossX = X % 0.5 == 0 && x != X || (int)(X / 0.5) != (int)(x / 0.5);
            bool crossY = Y % 0.5 == 0 && y != Y || (int)(Y / 0.5) != (int)(y / 0.5);
            if (!crossX && !crossY || Valid(x, y)) { nx = x; ny = y; return; }
            double edgeX = 0, edgeY = 0;
            if (crossX) { edgeX = x > X ? (int)(x * 2) / 2.0 : (int)(X * 2) / 2.0; if ((int)edgeX > (int)X) edgeX -= 0.01; }
            if (crossY) { edgeY = y > Y ? (int)(y * 2) / 2.0 : (int)(Y * 2) / 2.0; if ((int)edgeY > (int)Y) edgeY -= 0.01; }
            if (!crossX) { nx = x; ny = edgeY; return; }
            if (!crossY) { nx = edgeX; ny = y; return; }
            double overX = x > X ? x - edgeX : edgeX - x, overY = y > Y ? y - edgeY : edgeY - y;
            if (overX > overY)
            {
                if (Valid(x, edgeY)) { nx = x; ny = edgeY; return; }
                if (Valid(edgeX, y)) { nx = edgeX; ny = y; return; }
            }
            else
            {
                if (Valid(edgeX, y)) { nx = edgeX; ny = y; return; }
                if (Valid(x, edgeY)) { nx = x; ny = edgeY; return; }
            }
            nx = edgeX; ny = edgeY;
        }

        /// <summary>Player.isValidPosition: the square may be walked on, and no wall is nearer than half a tile.</summary>
        public bool Valid(double x, double y)
        {
            int tx = (int)x, ty = (int)y; bool inside = x >= 0 && y >= 0 && map.Inside(tx, ty);
            bool same = inside && tx == (int)X && ty == (int)Y;
            if (!same && !(inside && Walkable(tx, ty))) return false;
            double fx = x - tx, fy = y - ty;
            int sx = fx < 0.5 ? -1 : fx > 0.5 ? 1 : 0, sy = fy < 0.5 ? -1 : fy > 0.5 ? 1 : 0;
            if (sx != 0 && Full(x + sx, y)) return false;
            if (sy != 0 && Full(x, y + sy)) return false;
            return !(sx != 0 && sy != 0 && Full(x + sx, y + sy));
        }

        private bool Walkable(int x, int y)
        {
            var g = map.Ground(map.TileAt(x, y)); if (g == null || g.NoWalk) return false;
            var o = map.StandingAt(x, y); return o == null || !o.OccupySquare;
        }

        private bool Full(double x, double y)
        {
            int tx = (int)x, ty = (int)y; // lookupSquare(int, int): -0.5 is square 0
            if (!map.Inside(tx, ty) || map.TileAt(tx, ty) == World.NoTile) return true;
            var o = map.StandingAt(tx, ty); return o != null && o.FullOccupy;
        }

        public GroundDef GroundAt(double x, double y) => map.Ground(map.TileAt((int)x, (int)y));
        private static int Floor(double v) => (int)Math.Floor(v);
    }
}
