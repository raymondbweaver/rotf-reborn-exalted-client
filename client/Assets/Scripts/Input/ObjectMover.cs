using System;

namespace RotfReborn.Controls
{
    /// <summary>Movement of everything the server moves: GameObject.onTickPos, onGoto and update. A glide to each tick's position over that tick's length.</summary>
    public sealed class ObjectMover
    {
        private double fromX, fromY, toX, toY;
        private int since, duration, tickId = -1;
        public double X, Y, MoveX, MoveY;
        public bool Moving { get; private set; }

        public ObjectMover(double x, double y) { X = fromX = toX = x; Y = fromY = toY = y; }

        /// <summary>lastTickId is the tick before this one (gsc_.lastTickId_): an object that skipped it first jumps to where it should have been.</summary>
        public void OnTick(double x, double y, int tickTime, int newTickId, int lastTickId, int now)
        {
            if (tickId < lastTickId) { X = toX; Y = toY; }
            since = now; toX = x; toY = y; fromX = X; fromY = Y; duration = tickTime; tickId = newTickId;
            if (tickTime > 0) { MoveX = (toX - fromX) / tickTime; MoveY = (toY - fromY) / tickTime; } else MoveX = MoveY = 0;
        }

        public void OnGoto(double x, double y, int now) { X = fromX = toX = x; Y = fromY = toY = y; since = now; MoveX = MoveY = 0; }

        /// <summary>True when it moved this frame.</summary>
        public bool Update(int now, int lastTickId)
        {
            Moving = false;
            if (MoveX == 0 && MoveY == 0) return false;
            if (tickId < lastTickId) { MoveX = MoveY = 0; X = toX; Y = toY; return true; } // no news in the last tick: it stands
            int t = Math.Min(now - since, duration);
            X = fromX + t * MoveX; Y = fromY + t * MoveY;
            return Moving = true;
        }
    }
}
