using System;
using System.Collections.Generic;
using RotfReborn.Protocol;

namespace RotfReborn.Controls
{
    /// <summary>What a Move packet tells besides the position: MoveRecords, MapUserInput.analog, Parameters.encodeAngle and encodeMousePos.</summary>
    public sealed class MoveReport
    {
        private readonly List<MoveRecord> records = new List<MoveRecord>();
        public int LastClear { get; private set; } = -1;

        /// <summary>MoveRecords.addRecord, every frame: keeps the position nearest to each 100 ms since the last Move.</summary>
        public void Add(int time, double x, double y)
        {
            if (LastClear < 0) return;
            int id = Slot(time); if (id < 1 || id > 10) return;
            var r = new MoveRecord { Time = time, X = (float)x, Y = (float)y };
            if (records.Count == 0) { records.Add(r); return; }
            int last = records.Count - 1;
            if (id != Slot(records[last].Time)) records.Add(r);
            else if (Off(id, time) < Off(id, records[last].Time)) records[last] = r;
        }

        private int Slot(int time) => (time - LastClear + 50) / 100;
        private int Off(int slot, int time) => Math.Abs(time - LastClear - slot * 100);

        /// <summary>Oldest first. The session part picks which of them go into a Move (GameServerConnection.move).</summary>
        public IReadOnlyList<MoveRecord> Records => records;
        /// <summary>MoveRecords.clear, with each Move.</summary>
        public void Clear(int time) { records.Clear(); LastClear = time; }
        public void Reset() { records.Clear(); LastClear = -1; }

        /// <summary>Held move keys: high nibble left 0, none 1, right 2; low nibble up 0, none 1, down 2.</summary>
        public static int Analog(bool left, bool right, bool up, bool down) => (right ? 2 : left ? 0 : 1) << 4 | (down ? 2 : up ? 0 : 1);

        public static int EncodeAngle(double a)
        {
            if (double.IsNaN(a) || double.IsInfinity(a)) return 0;
            a %= Math.PI * 2; if (a < 0) a += Math.PI * 2;
            return Round(a / (Math.PI * 2) * 255);
        }

        /// <summary>pos from the player's spot on the 800 x 600 stage; half is 400 across and 300 down.</summary>
        public static int EncodeMouse(double pos, double half) =>
            double.IsNaN(pos) || double.IsInfinity(pos) ? 128 : Math.Max(0, Math.Min(255, Round((pos + half) / (half * 2) * 255)));

        private static int Round(double v) => (int)Math.Floor(Math.Max(-1e6, Math.Min(1e6, v)) + 0.5); // ActionScript rounds halves up
    }
}
