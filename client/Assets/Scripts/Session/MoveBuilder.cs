using System;
using System.Collections.Generic;
using RotfReborn.Protocol;

namespace RotfReborn.Session
{
    /// <summary>GameServerConnection.move: which position and which movement records go into the answer to a NewTick.</summary>
    public static class MoveBuilder
    {
        public const int PausedEffect = 21;

        public static Move Build(int tickId, int time, Entity me, IReadOnlyList<MoveRecord> records, int lastClearTime)
        {
            var m = new Move { TickId = tickId, Time = time, NewPosition = me != null && !me.Condition(PausedEffect) ? new WorldPos(me.X, me.Y) : new WorldPos(-1, -1), Input = 17, MouseX = 128, MouseY = 128 };
            // Records only bridge a long gap between two ticks, at most ten, and none from the last 25 ms.
            if (records == null || lastClearTime < 0 || time - lastClearTime <= 125) return m;
            for (int i = 0, n = Math.Min(10, records.Count); i < n && records[i].Time < time - 25; i++) m.Records.Add(records[i]);
            return m;
        }
    }
}
