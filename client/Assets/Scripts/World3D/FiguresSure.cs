using System;

namespace RotfReborn.World3D
{
    /// <summary>Powers and roots for the models. A sine that ends a hair below zero has no broken power, and one corner that is no number costs the whole model: .NET takes it for 0, Mono for a far negative index.
    /// Where the plain function has no answer these say 0, or the nearest angle there is.</summary>
    internal static class Sure
    {
        public static double Pow(double a, double b) { double r = Math.Pow(a, b); return r == r ? r : 0; }
        public static float Powf(float a, float b) { float r = (float)Math.Pow(a, b); return r == r ? r : 0; }
        public static double Sqrt(double a) => a > 0 ? Math.Sqrt(a) : 0;
        public static float Sqrtf(float a) => a > 0 ? (float)Math.Sqrt(a) : 0;
        public static double Acos(double a) => Math.Acos(a < -1 ? -1 : a > 1 ? 1 : a);
        public static float Acosf(float a) => (float)Math.Acos(a < -1 ? -1 : a > 1 ? 1 : a);
        public static double Asin(double a) => Math.Asin(a < -1 ? -1 : a > 1 ? 1 : a);
        public static float Asinf(float a) => (float)Math.Asin(a < -1 ? -1 : a > 1 ? 1 : a);
    }
}
