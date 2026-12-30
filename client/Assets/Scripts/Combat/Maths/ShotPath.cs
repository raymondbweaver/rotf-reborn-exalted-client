using System;

namespace RotfReborn.Combat
{
    /// <summary>The way a shot flies.</summary>
    public static class ShotPath
    {
        /// <summary>Projectile.positionAt: where the shot is, age ms after it left.</summary>
        public static void PositionAt(this ProjectileDef p, int age, double startX, double startY, double angle, int bulletId, double speedMul, out double x, out double y)
        {
            double life = Math.Max(1, p.Lifetime);
            double dist = p.Progress(age / life) * life * (p.Speed / 10000.0) * speedMul;
            double phase = bulletId % 2 == 0 ? 0 : Math.PI;
            x = startX; y = startY;
            if (p.Wavy)
            {
                double a = angle + Math.PI / 64 * Math.Sin(phase + 6 * Math.PI * age / 1000);
                x += dist * Math.Cos(a); y += dist * Math.Sin(a);
            }
            else if (p.Parametric)
            {
                double t = (double)age / p.Lifetime * 2 * Math.PI;
                double u = Math.Sin(t) * (bulletId % 2 != 0 ? 1 : -1), v = Math.Sin(2 * t) * (bulletId % 4 < 2 ? 1 : -1);
                double sin = Math.Sin(angle), cos = Math.Cos(angle);
                x += (u * cos - v * sin) * p.Magnitude; y += (u * sin + v * cos) * p.Magnitude;
            }
            else
            {
                if (p.Boomerang)
                {
                    double half = p.Lifetime * (p.Speed * speedMul / 10000) / 2;
                    if (dist > half) dist = half - (dist - half);
                }
                x += dist * Math.Cos(angle); y += dist * Math.Sin(angle);
                if (p.Amplitude != 0)
                {
                    double d = p.Amplitude * Math.Sin(phase + (double)age / p.Lifetime * p.Frequency * 2 * Math.PI);
                    x += d * Math.Cos(angle + Math.PI / 2); y += d * Math.Sin(angle + Math.PI / 2);
                }
            }
        }
    }
}
