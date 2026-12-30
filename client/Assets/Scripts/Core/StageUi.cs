using UnityEngine;

namespace RotfReborn
{
    /// <summary>
    /// The AIR client's stage, at least 800 x 600 units whatever the window: one scale for both axes, so nothing is stretched or cut off.
    /// A window wider than 4:3 has more Width, a narrower one more Height; the side panel stays at the right edge. Anchor to Width and Height,
    /// never to 800 and 600. Inside DrawUi everything is in stage units, Event.current.mousePosition too. Positions copy from docs/air.
    /// </summary>
    public static class StageUi
    {
        public const float PanelWidth = 200;
        /// <summary>How many of the AIR client's own pixels its window was high in the user's recording: the look every window size keeps.</summary>
        private const float NativeHeight = 893;
        private static Matrix4x4 old;
        public static float Scale => Mathf.Max(0.1f, Mathf.Min(UnityEngine.Screen.height / 600f, UnityEngine.Screen.width / 800f));
        public static float Width => UnityEngine.Screen.width / Scale;
        public static float Height => UnityEngine.Screen.height / Scale;
        /// <summary>Screen pixels per map unit at map scale 1: the same part of the world at every window size.</summary>
        public static float WorldPixels => Scale * 600 / NativeHeight;
        /// <summary>
        /// Screen pixels per pixel of what the AIR client draws in its own pixels (tooltips, menus, the compact HUD). There that size is fixed;
        /// here it follows the window, but in a small one it stays readable (Windows' display scaling) as long as it fits.
        /// </summary>
        public static float Native => Mathf.Max(WorldPixels, Mathf.Min(Scale, UnityEngine.Screen.dpi / 96));
        /// <summary>Left edge of the side panel (600 on the original stage).</summary>
        public static float PanelX => Width - PanelWidth;
        /// <summary>Offset that centres an 800-wide menu screen.</summary>
        public static float MenuX => (Width - 800) / 2;
        /// <summary>How much further down than on the 600-high stage the bottom is: 0 unless the window is narrower than 4:3.</summary>
        public static float Extra => Height - 600;
        internal static void Begin() { old = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1)); }
        internal static void End() => GUI.matrix = old;
        public static Vector2 FromScreen(Vector2 bottomUpPixels) => new Vector2(bottomUpPixels.x / Scale, (UnityEngine.Screen.height - bottomUpPixels.y) / Scale);
    }
}
