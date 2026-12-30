using System;

namespace RotfReborn.Controls
{
    /// <summary>
    /// The steps of the world's zoom, as in the user's own Unity client: the wheel with Ctrl (the AIR client offers that as "Enable Scroll Scale" and never
    /// did it) and two keys. A step is a value of mscale, which /mscale still sets to anything from 0.5 to 5.
    /// </summary>
    public static class Zoom
    {
        public static readonly double[] Steps = { 0.5, 0.6, 0.7, 0.85, 1, 1.2, 1.4, 1.7, 2, 2.5, 3 };

        /// <summary>The next step in (1) or out (-1) from any scale; the scale itself when there is none.</summary>
        public static double Next(double scale, int way)
        {
            if (way > 0) { foreach (double s in Steps) if (s > scale + 0.001) return s; }
            else if (way < 0) for (int i = Steps.Length - 1; i >= 0; i--) if (Steps[i] < scale - 0.001) return Steps[i];
            return scale;
        }

        /// <summary>One frame of the glide to the goal: the same speed at any frame rate, and it arrives.</summary>
        public static float Glide(float now, float goal, int dt)
        {
            if (Math.Abs(goal - now) < goal * 0.002f) return goal;
            return now + (goal - now) * (1 - (float)Math.Exp(-dt / 60.0));
        }
    }
}
