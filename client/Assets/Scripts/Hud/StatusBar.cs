using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>com...ui.StatusBar: the level, HP and MP bars, also in tooltips and the trade panel.</summary>
    public static class StatusBar
    {
        public const uint Exp = 0x5A8025, Fame = 0xE25F00, Hp = 0xE03434, Mp = 0x6084E0, Back = 0x545454;

        /// <summary>
        /// maxMax: the class's highest max without boosts (-1: not shown). level: 20 and up adds "|n", the potions still missing.
        /// always: show the numbers whatever the option toggleBarText says.
        /// </summary>
        public static void Draw(float x, float y, int value, int max, int boost, uint color, string label, int maxMax = -1, int level = 0, float w = 176, float h = 16, int size = 14, bool always = false)
        {
            if (!Ui.Repaint) return;
            if (max > 0) value = Mathf.Min(max, Mathf.Max(0, value));
            if (Ui.Modern) { Modern(x, y, value, max, boost, color, label, maxMax, level, w, h, size, always); return; }
            Ui.Fill(new Rect(x, y, w, h), Back); Ui.Fill(new Rect(x, y, max > 0 ? w * value / max : w, h), color);
            uint text = maxMax > 0 && max - boost == maxMax ? 0xFCDF00u : boost > 0 ? 0x5EB531u : 0xFFFFFF;
            float top = Ui.MiddleY(y + h / 2 - .3f, size, true); // the .3 keeps the | of the missing potions inside, which reaches lower than the digits
            Ui.Text(x, top, label, size, 0xFFFFFF, true, Ui.Shadow);
            int option = GameApp.Context.Get<IOptions>()?.Get("toggleBarText", 1) ?? 1;
            if (!(always || option == 1 || option == 3 || Ui.Over(new Rect(x, y, w, h)) && h > 4)) return;
            string s = value.ToString();
            if (max > 0) { s = Numbers.Pair(value, max); int missing = maxMax - (max - boost); if (level >= 20 && missing > 0) s += "|" + Mathf.CeilToInt(missing * .2f); }
            string extra = boost == 0 ? null : (boost > 0 ? " (+" : " (") + boost + ")";
            var m = Ui.Metrics(s, size, true); float more = extra == null ? 0 : Ui.Metrics(extra, size, true).x, left = x + (w - m.x - more) / 2;
            Ui.Text(left, top, s, size, text, true, Ui.Shadow);
            if (extra != null) Ui.Text(left + m.x, top, extra, size, text, true, Ui.Shadow, Align.Left); // the AIR client draws it at 60%, hard to read on the red
        }

        // the number large and white, what surrounds it quieter: the most, what potions still add, what the gear adds
        private static void Modern(float x, float y, int value, int max, int boost, uint color, string label, int maxMax, int level, float w, float h, int size, bool always)
        {
            var r = new Rect(x, y, w, h); uint light, dark; bool hp = color == Hp;
            switch (color) { case Hp: light = 0xF0453C; dark = 0x8E1420; break; case Mp: light = 0x4F8DFF; dark = 0x1B3FA8; break; case Fame: light = 0xFF9A33; dark = 0xB14708; break; case Exp: light = 0x86CC3E; dark = 0x3D7A1C; break; default: light = color; dark = color; break; }
            Ui.Bar(r, max > 0 ? value / (float)max : 1, light, dark, hp && max > 0 && value < max * .3f, value >= 0);
            float top = Ui.MiddleY(y + h / 2, size, true), small = size * .82f; Ui.Text(x + 5, Ui.MiddleY(y + h / 2, small, true), label, small, Ui.Ink, true, Ui.Soft, alpha: .92f, spacing: .05f);
            int option = GameApp.Context.Get<IOptions>()?.Get("toggleBarText", 1) ?? 1; if (!(always || option == 1 || option == 3 || Ui.Over(r) && h > 4)) return;
            bool full = maxMax > 0 && max - boost == maxMax; string n = Numbers.Pair(value, max), more = boost != 0 ? Numbers.Signed(boost) : null, missing = null; if (max <= 0) n = Numbers.One(value);
            if (max > 0 && level >= 20 && maxMax - (max - boost) > 0) missing = Numbers.One(Mathf.CeilToInt((maxMax - (max - boost)) * .2f));
            float nw = Ui.Measure(n, size, true).x, mw = missing == null ? 0 : Ui.Measure(missing, small, true).x + 11, bw = more == null ? 0 : Ui.Measure(more, small, true).x + 6, left = x + (w - nw - mw - bw) / 2; left = Mathf.Max(left, x + 32);
            Ui.Text(left - 2, top, n, size, full ? 0xFFDB73u : Ui.Ink, true, Ui.SoftWorld); left += nw; float ty = Ui.MiddleY(y + h / 2, small, true);
            if (missing != null) { Ui.Fill(new Rect(left + 5, y + h / 2 - size * .32f, 1, size * .64f), 0xFFFFFF, .45f); Ui.Text(left + 7.5f, ty, missing, small, 0xFFD9A0, true, Ui.SoftWorld); left += mw; }
            if (more != null) Ui.Text(left + 4, ty, more, small, boost > 0 ? 0xA6F08Eu : 0xFFB0A8u, true, Ui.SoftWorld);
        }
    }

    /// <summary>"12/150" without making a new string every frame.</summary>
    internal static class Numbers
    {
        private static readonly System.Collections.Generic.Dictionary<long, string> pairs = new System.Collections.Generic.Dictionary<long, string>();
        public static string Pair(int a, int b)
        {
            long k = (long)a << 32 | (uint)b; if (pairs.TryGetValue(k, out string s)) return s;
            if (pairs.Count > 2000) pairs.Clear();
            return pairs[k] = a + "/" + b;
        }
        private static readonly System.Collections.Generic.Dictionary<int, string> ones = new System.Collections.Generic.Dictionary<int, string>(), signed = new System.Collections.Generic.Dictionary<int, string>();
        public static string One(int n) { if (ones.TryGetValue(n, out string s)) return s; if (ones.Count > 2000) ones.Clear(); return ones[n] = n.ToString(); }
        public static string Signed(int n) { if (signed.TryGetValue(n, out string s)) return s; if (signed.Count > 500) signed.Clear(); return signed[n] = n > 0 ? "+" + n : n.ToString(); }
    }
}
