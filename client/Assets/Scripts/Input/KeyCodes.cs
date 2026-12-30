using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.Controls
{
    /// <summary>The AIR client's key codes (com.company.util.KeyCodes, Windows' virtual keys): their names on the options screen and Unity's keys for them.</summary>
    public static class KeyCodes
    {
        private static readonly string[] names = new string[256];
        private static readonly KeyCode[][] unity = new KeyCode[256][];
        /// <summary>Codes that some Unity key gives.</summary>
        public static readonly List<int> Known = new List<int>();

        static KeyCodes()
        {
            names[0] = "[Unset]";
            for (int c = 'A'; c <= 'Z'; c++) Add(c, ((char)c).ToString(), KeyCode.A + (c - 'A'));
            for (int c = '0'; c <= '9'; c++) Add(c, ((char)c).ToString(), KeyCode.Alpha0 + (c - '0'));
            for (int i = 0; i < 10; i++) Add(96 + i, "Numpad " + i, KeyCode.Keypad0 + i);
            for (int i = 0; i < 15; i++) Add(112 + i, "F" + (i + 1), KeyCode.F1 + i);
            Add(8, "Backspace", KeyCode.Backspace); Add(9, "Tab", KeyCode.Tab); Add(12, "Clear", KeyCode.Clear); Add(13, "Enter", KeyCode.Return, KeyCode.KeypadEnter);
            Add(16, "Shift", KeyCode.LeftShift, KeyCode.RightShift); Add(17, "Ctrl", KeyCode.LeftControl, KeyCode.RightControl); Add(18, "Alt", KeyCode.LeftAlt, KeyCode.RightAlt);
            Add(19, "Pause", KeyCode.Pause); Add(20, "CapsLock", KeyCode.CapsLock); Add(27, "Esc", KeyCode.Escape); Add(32, "Space", KeyCode.Space);
            Add(33, "PgUp", KeyCode.PageUp); Add(34, "PgDn", KeyCode.PageDown); Add(35, "End", KeyCode.End); Add(36, "Home", KeyCode.Home);
            Add(37, "Left", KeyCode.LeftArrow); Add(38, "Up", KeyCode.UpArrow); Add(39, "Right", KeyCode.RightArrow); Add(40, "Down", KeyCode.DownArrow);
            Add(45, "Insert", KeyCode.Insert); Add(46, "Delete", KeyCode.Delete); Add(91, "", KeyCode.LeftWindows); Add(92, "Win", KeyCode.RightWindows); Add(93, "Menu", KeyCode.Menu);
            Add(106, "Numpad *", KeyCode.KeypadMultiply); Add(107, "Numpad +", KeyCode.KeypadPlus); Add(109, "Numpad -", KeyCode.KeypadMinus); Add(110, "Numpad .", KeyCode.KeypadPeriod); Add(111, "Numpad /", KeyCode.KeypadDivide);
            Add(144, "NumLock", KeyCode.Numlock); Add(145, "ScrLock", KeyCode.ScrollLock);
            Add(186, ";", KeyCode.Semicolon); Add(187, "=", KeyCode.Equals); Add(188, ",", KeyCode.Comma); Add(189, "-", KeyCode.Minus); Add(190, ".", KeyCode.Period); Add(191, "/", KeyCode.Slash); Add(192, "`", KeyCode.BackQuote);
            Add(219, "[", KeyCode.LeftBracket); Add(220, "\\", KeyCode.Backslash); Add(221, "]", KeyCode.RightBracket); Add(222, "'", KeyCode.Quote);
        }

        private static void Add(int code, string name, params KeyCode[] keys) { names[code] = name; unity[code] = keys; Known.Add(code); }

        /// <summary>CharCodeStrings.</summary>
        public static string Name(int code) => code >= 0 && code < 256 ? names[code] ?? "" : "";

        public static bool Held(int code) => Any(code, 0);
        public static bool Down(int code) => Any(code, 1);
        public static bool Up(int code) => Any(code, 2) && !Held(code);

        private static bool Any(int code, int what)
        {
            var keys = code > 0 && code < 256 ? unity[code] : null; if (keys == null) return false;
            foreach (var k in keys) if (what == 0 ? UnityEngine.Input.GetKey(k) : what == 1 ? UnityEngine.Input.GetKeyDown(k) : UnityEngine.Input.GetKeyUp(k)) return true;
            return false;
        }
    }
}
