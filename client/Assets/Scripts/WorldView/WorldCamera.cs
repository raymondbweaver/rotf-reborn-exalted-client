using System;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>
    /// map/Camera: the oblique view. Everything here is in "map units", the AIR client's pixels before mscale: a tile is 50 of them, x to the right,
    /// y down, and (0, 0) is the spot the camera looks at (the player's feet). A point z tiles up is drawn 50 * z higher.
    /// </summary>
    public sealed class WorldCamera
    {
        public const float Tile = 50;
        public double X, Y; public float Angle;
        /// <summary>clipRect_: what the window shows, in map units.</summary>
        public float Left, Top, Width, Height;
        public float Right => Left + Width; public float Bottom => Top + Height;
        /// <summary>Squares farther than this from the player's are not drawn.</summary>
        public float MaxDistSq;
        /// <summary>Map units per screen pixel is 1 / PixelsPerUnit.</summary>
        public float PixelsPerUnit = 1;
        private double cos = 1, sin;
        /// <summary>Exalted's 3D camera looks at a spot, Height tiles up, from Distance tiles away, Pitch radians downward; that spot stays at (0, 0) and keeps its size. In first person the distance is 0. Focal 0: the AIR client's flat view.</summary>
        public float Pitch, Distance, Focal, EyeHeight; public bool Tilted => Focal > 0; public bool First => Focal > 0 && Distance == 0;
        /// <summary>First person: how high the land swells at a place. Everything stands, flies and is written that much higher there.</summary>
        public static Func<double, double, float> Swell; private double Rise(double x, double y) => First && Swell != null ? Swell(x, y) : 0;
        private double sinPitch = 1, cosPitch; private const double Nearest = 0.18;
        public void Flat() { Focal = Pitch = EyeHeight = 0; Distance = 1; }
        public void Orbit(float pitch, float distance) { Look(pitch); Distance = distance; EyeHeight = 0; Focal = Tile * distance; }
        /// <summary>From somebody's eyes. fov: how much one sees from top to bottom, radians.</summary>
        public void Eyes(float pitch, float height, float fov) { Look(pitch); Distance = 0; EyeHeight = height; Focal = Height / 2 / Mathf.Tan(fov / 2); }
        private void Look(float pitch) { Pitch = pitch; sinPitch = Math.Sin(pitch); cosPitch = Math.Cos(pitch); }
        /// <summary>How many tiles in front of the camera a place is; below 0.2 it cannot be drawn.</summary>
        public float FarAt(double x, double y, double z = 0) => (float)(Distance + ((x - X) * sin - (y - Y) * cos) * cosPitch - (z + Rise(x, y) - EyeHeight) * sinPitch);
        /// <summary>How large things at a place look against the flat view.</summary>
        public float ScaleAt(double x, double y, double z = 0) => Tilted ? Math.Min(6, Focal / (Tile * Math.Max(0.2f, FarAt(x, y, z)))) : 1;

        /// <summary>adjustDimensions and configure. The view is centred in what the side panel leaves free: panelPixels wide, else a third of the height as on the 800 x 600 stage.</summary>
        public void Configure(double x, double y, float angle, float screenWidth, float screenHeight, float pixelsPerUnit, bool centerOnPlayer, float panelPixels = -1)
        {
            X = x; Y = y; Angle = angle; PixelsPerUnit = pixelsPerUnit; cos = Math.Cos(angle); sin = Math.Sin(angle);
            Width = screenWidth / pixelsPerUnit; Height = screenHeight / pixelsPerUnit;
            Left = ((panelPixels < 0 ? Height / 3 : panelPixels / pixelsPerUnit) - Width) / 2; Top = centerOnPlayer ? -Height * 13 / 24 : -Height * 3 / 4;
            float far = Math.Max(-Left, Right) / Tile, high = Math.Max(-Top, Bottom) / Tile, max = (float)Math.Sqrt(far * far + high * high) + 1;
            MaxDistSq = max * max;
        }

        public Vector2 Project(double x, double y, double z = 0)
        {
            double dx = x - X, dy = y - Y;
            if (Tilted)
            {
                double f = dx * sin - dy * cos, r = dx * cos + dy * sin, h = z + Rise(x, y) - EyeHeight, far = Distance + f * cosPitch - h * sinPitch; if (far < Nearest) return new Vector2(r < 0 ? -1e5f : 1e5f, 3e4f); // behind us: far out on its side
                double k = Focal / far; return new Vector2((float)(r * k), (float)(-(f * sinPitch + h * cosPitch) * k));
            }
            return new Vector2((float)((dx * cos + dy * sin) * Tile), (float)((dy * cos - dx * sin - z) * Tile));
        }

        /// <summary>The ground point (z 0) under a map-unit point: Project's exact inverse.</summary>
        public Vector2 Unproject(Vector2 p, double z = 0)
        {
            if (Tilted)
            {
                double u = p.x / Focal, v = -p.y / Focal, h = z - EyeHeight, down = sinPitch - v * cosPitch, f = down < 0.02 ? 16 : (v * (Distance - h * sinPitch) - h * cosPitch) / down; if (First) f = Math.Max(0.3, Math.Min(16, f)); // toward the sky there is no ground: as far as one sees
                double r = u * (Distance + f * cosPitch - h * sinPitch);
                return new Vector2((float)(X + r * cos + f * sin), (float)(Y + r * sin - f * cos));
            }
            double a = p.x / (double)Tile, b = p.y / (double)Tile;
            return new Vector2((float)(X + a * cos - b * sin), (float)(Y + a * sin + b * cos));
        }

        // The stage is StageUi's: 600 high whatever the window.
        public float StagePerUnit(float screenHeight) => PixelsPerUnit * 600 / screenHeight;
        public Vector2 ToStage(Vector2 map, float screenHeight) { float s = StagePerUnit(screenHeight); return new Vector2((map.x - Left) * s, (map.y - Top) * s); }
        public Vector2 FromStage(Vector2 stage, float screenHeight) { float s = StagePerUnit(screenHeight); return new Vector2(stage.x / s + Left, stage.y / s + Top); }

        /// <summary>RectangleUtil.lineSegmentIntersectXY from (0, 0): where the way to (x, y) leaves the rectangle, false when the point is inside.</summary>
        public static bool Leaves(float left, float top, float right, float bottom, float x, float y, out Vector2 at)
        {
            at = default;
            if (x <= left || x >= right)
            {
                float ex = x <= left ? left : right, ey = y / x * ex;
                if (ey >= top && ey <= bottom) { at = new Vector2(ex, ey); return true; }
            }
            if (y <= top || y >= bottom)
            {
                float ey = y <= top ? top : bottom, ex = x / y * ey;
                if (ex >= left && ex <= right) { at = new Vector2(ex, ey); return true; }
            }
            return false;
        }

        /// <summary>GameObjectArrow.draw: how the arrow turns (degrees), kept pointing out of the edge it sits on.</summary>
        public static float ArrowTurn(float left, float top, float right, float bottom, Vector2 at, float x, float y)
        {
            double t = 270 - 180 / Math.PI * Math.Atan2(x, y);
            while (t > 180) t -= 360; while (t < -180) t += 360;
            if (at.x < left + 5) t = Math.Max(-45, Math.Min(45, t));
            else if (at.x > right - 5) { if (t > 0) t = Math.Max(135, t); else t = Math.Min(-135, t); }
            if (at.y < top + 5) t = Math.Max(45, Math.Min(135, t));
            else if (at.y > bottom - 5) t = Math.Max(-135, Math.Min(-45, t));
            return (float)t;
        }
    }
}
