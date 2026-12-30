using UnityEngine;

namespace RotfReborn.Controls
{
    /// <summary>
    /// The Display tab's window mode, VSync and frame rate, after the user's own Unity client (VideoSettings). Not in the AIR client, which has only a full
    /// screen switch; that switch stays and follows. Unity keeps the window's size and mode between starts by itself.
    /// </summary>
    [GameSystem(951)]
    public sealed class DisplaySystem : GameSystem
    {
        public const int Windowed = 0, Borderless = 1, Fullscreen = 2;
        private IOptions options; private Vector2Int window; private int last = -1, full = Borderless; private float settled; private bool applying;

        public override void Start()
        {
            options = Ctx.Get<IOptions>(); if (options == null) return;
            FrameRate(); last = Now(); if (last != Windowed) full = last; Note(last); options.Changed += Changed;
        }

        private static int Now() => UnityEngine.Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen ? Fullscreen : UnityEngine.Screen.fullScreenMode == FullScreenMode.FullScreenWindow ? Borderless : Windowed;
        private void Note(int mode) { applying = true; options.Set("windowMode", mode); options.Set("toggleFullscreen", mode != Windowed); applying = false; }

        private void Changed(string key)
        {
            if (key == "vSync" || key == "fps") FrameRate();
            if (applying) return;
            if (key == "windowMode") Apply(options.Get("windowMode", Windowed));
            else if (key == "toggleFullscreen") Apply(options.Get("toggleFullscreen", false) ? full : Windowed);
        }

        private void FrameRate()
        {
            QualitySettings.vSyncCount = Mathf.Clamp(options.Get("vSync", 0), 0, 2); // with VSync on, Unity ignores the frame rate
            Application.targetFrameRate = options.Get("fps", 60);
        }

        private void Apply(int mode)
        {
            mode = Mathf.Clamp(mode, Windowed, Fullscreen); if (mode == last) { Note(mode); return; }
            if (last == Windowed) window = new Vector2Int(UnityEngine.Screen.width, UnityEngine.Screen.height);
            if (mode != Windowed) full = mode;
            var d = UnityEngine.Screen.mainWindowDisplayInfo;
            if (mode == Windowed)
            {
                if (window.x == 0) window = new Vector2Int(d.width * 2 / 3, d.height * 2 / 3);
                UnityEngine.Screen.SetResolution(window.x, window.y, FullScreenMode.Windowed);
            }
            else UnityEngine.Screen.SetResolution(d.width, d.height, mode == Fullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.FullScreenWindow);
            last = mode; settled = Time.realtimeSinceStartup + 2; Note(mode);
        }

        public override void Tick(int now, int dt)
        {
            if (options == null) return;
            if (Ctx.Get<IInput>()?.Pressed("fullscreenKey") == true) Apply(last == Windowed ? full : Windowed);
            if (Time.realtimeSinceStartup < settled) return;
            int mode = Now(); if (mode != last) { last = mode; if (mode != Windowed) full = mode; Note(mode); } // Alt+Enter
        }
    }
}
