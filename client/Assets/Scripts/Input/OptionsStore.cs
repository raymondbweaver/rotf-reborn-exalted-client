using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RotfReborn.Controls
{
    /// <summary>
    /// The AIR client's Parameters.data_: named values (bool, number, string, null) with its defaults and its rule that a key has one use.
    /// A value nobody set and that has no default stays unset, as there (playMusic: off). Text form is one flat JSON object. No Unity types.
    /// </summary>
    public sealed class OptionsStore
    {
        /// <summary>5.497787143782138, 45 degrees.</summary>
        public const double DefaultAngle = Math.PI * 7 / 4;

        private readonly Dictionary<string, object> data = new Dictionary<string, object>(); // bool, double, string, or null
        // Files saved by v2.3 hold "Quest" though nobody chose it: it was the default. They change over once; who picks Quest afterwards keeps it.
        private const string PlayersOnce = "minimapPlayersOnce";
        private static readonly HashSet<string> keyNames = new HashSet<string>();
        private static readonly Dictionary<string, object> defaults = new Dictionary<string, object>();
        private int version;
        public event Action<string> Changed;
        public static ICollection<string> KeyNames => keyNames;
        public IEnumerable<string> Names => data.Keys;

        static OptionsStore()
        {
            // Parameters.setDefaults: keys (Flash key codes), then the rest
            foreach (var (n, k) in new[]
            {
                ("partyJoinWorld", 0), ("partyInviteWorld", 0), ("partyChat", 80), ("uiQualityToggle", 0), ("GPURenderToggle", 0), ("reconGuildHall", 0), ("reconVault", 0), ("reconRealm", 0),
                ("moveLeft", 65), ("moveRight", 68), ("moveUp", 87), ("moveDown", 83), ("rotateLeft", 81), ("rotateRight", 69), ("useSpecial", 32), ("interact", 48),
                ("useInvSlot1", 49), ("useInvSlot2", 50), ("useInvSlot3", 51), ("useInvSlot4", 52), ("useInvSlot5", 53), ("useInvSlot6", 54), ("useInvSlot7", 55), ("useInvSlot8", 56),
                ("escapeToNexus", 82), ("escapeToNexus2", 116), ("autofireToggle", 73), ("scrollChatUp", 33), ("scrollChatDown", 34), ("miniMapZoomOut", 189), ("miniMapZoomIn", 187),
                ("resetToDefaultCameraAngle", 0), ("togglePerformanceStats", 76), ("options", 79), ("toggleCentering", 88), ("chat", 13), ("chatCommand", 191), ("tell", 9), ("guildChat", 71),
                ("testOne", 74), ("testTwo", 75), ("useHealthPotion", 70), ("useMagicPotion", 86), ("switchTabs", 66), ("refresh_button_servers", 116),
                ("zoomIn", 221), ("zoomOut", 219), ("fullscreenKey", 122), ("firstPersonKey", 67), ("viewKey", 72), // ours: ], [ and F11, free in the AIR client
            }) { keyNames.Add(n); defaults[n] = (double)k; }
            foreach (var (n, v) in new (string, object)[]
            {
                ("showStatistics", false), ("disableAllParticles", false), ("hideParticles", 2.0), ("uiQuality", false), ("FS", true), ("disableAllyParticles", true), ("hideList", 0.0), ("cursorSelect", "4"),
                ("HPBarcolors", true), ("showTierTag", true), ("reduceParticles", 2.0), ("itemDataOutlines", 0.0), ("toggleBarText", 1.0), ("sellMaxyPots", 2.0), ("smartProjectiles", false), ("projOutline", true),
                ("dynamicHPcolor", true), ("playerObjectType", 782.0), ("musicVolume", 0.5), ("playSFX", true), ("playPewPew", true), ("centerOnPlayer", true), ("preferredServer", null),
                ("cameraAngle", DefaultAngle), ("defaultCameraAngle", DefaultAngle), ("showQuestPortraits", true), ("minimapTooltipPriority", "Players") /* the AIR client: Quest */, (PlayersOnce, true), ("allowRotation", true), ("charIdUseMap", "{}"), ("drawShadows", true), ("textBubbles", true), ("showGlobalChat", true), ("showTellChat", true), ("showPartyChat", true), ("showGuildChat", true),
                ("showTradePopup", true), ("paymentMethod", null), ("showGuildInvitePopup", true), ("contextualClick", true), ("inventorySwap", true), ("GPURender", true), ("eyeCandyParticles", true),
                ("hpBars", true), ("allyShots", false), ("allyDamage", true), ("noAllyNotifications", false), ("fps", 60.0), ("noParticlesMaster", false), ("dynamicDamage", true), ("damageHpInfo", true),
                ("popupScale", 1.0), ("chatScale", 1.0), ("containerPreview", 0.0), ("containerPreviewScope", 0.0),
                ("mscale", 1.4), ("stageScale", "noScale"), ("uiscale", true), // GameSprite.connect
                ("MouseWheelMScale", true), ("windowMode", 0.0), ("vSync", 0.0), ("hpBarsFor", 0.0), ("smallConditions", false), ("foldPanel", false), ("heroRing", true), ("cursorScale", 1.0), ("magicShots", 0.0), ("uiStyle", 0.0), ("viewMode", 2.0), ("allyShotsDeep", true), ("worldLook", 0.0), ("worldDetail", 0.0), ("firstPerson", false), ("lookSpeed", 1.0), ("magicGlow", 0.5), // ours, on the Display tab
            }) defaults[n] = v;
        }

        public OptionsStore() { SetDefaults(); }

        /// <summary>Gives every missing value its default; what is there stays.</summary>
        public void SetDefaults()
        {
            foreach (var d in defaults) if (!data.ContainsKey(d.Key)) Put(d.Key, d.Value);
            foreach (string n in new[] { "popupScale", "chatScale" }) { double v = Get(n, 0.0); if (v != 0.5 && v != 0.75 && v != 1 && v != 1.25) Put(n, 1.0); } // setDefaultScale (150 % does not survive a restart)
        }

        /// <summary>The options screen's Reset: delete the shown ones, then the defaults.</summary>
        public void Reset(IEnumerable<string> names)
        {
            foreach (string n in names) if (data.Remove(n)) { version++; if (!defaults.ContainsKey(n)) Changed?.Invoke(n); }
            SetDefaults();
        }

        public bool Has(string key) => data.ContainsKey(key);

        /// <summary>Parameters.setKey: whatever used this key before loses it.</summary>
        public void SetKey(string name, int code)
        {
            foreach (string n in keyNames) if (n != name && Get(n, 0) == code) Put(n, 0.0);
            Put(name, (double)code);
        }

        public void Set<T>(string key, T value)
        {
            object v = value;
            if (v is Enum || !(v is null || v is bool || v is string)) v = Convert.ToDouble(v, CultureInfo.InvariantCulture);
            Put(key, v);
        }

        private void Put(string key, object v)
        {
            if (data.TryGetValue(key, out object old) && Equals(old, v)) return;
            data[key] = v; version++; Changed?.Invoke(key);
        }

        // Typed copies, so reading an option every frame makes no garbage. One store per game: the version tells an old copy.
        private static class Typed<T> { public static OptionsStore Of; public static int Version; public static readonly Dictionary<string, (bool set, T value)> Values = new Dictionary<string, (bool, T)>(); }

        public T Get<T>(string key, T none)
        {
            if (Typed<T>.Of != this || Typed<T>.Version != version) { Typed<T>.Of = this; Typed<T>.Version = version; Typed<T>.Values.Clear(); }
            if (!Typed<T>.Values.TryGetValue(key, out var v)) Typed<T>.Values[key] = v = data.TryGetValue(key, out object o) && As(o, out T t) ? (true, t) : (false, default);
            return v.set ? v.value : none;
        }

        /// <summary>As ActionScript would read it: a number as Boolean is "not 0", a string as Number is parsed.</summary>
        private static bool As<T>(object o, out T value)
        {
            value = default; if (o == null) return false;
            if (o is T same) { value = same; return true; }
            Type t = typeof(T);
            try
            {
                if (t == typeof(object)) { value = (T)o; return true; }
                if (t == typeof(string)) { value = (T)(object)(o is bool b ? b ? "true" : "false" : Convert.ToString(o, CultureInfo.InvariantCulture)); return true; }
                if (t == typeof(bool)) { value = (T)(object)(o is double d ? d != 0 : o is string s && s.Length > 0); return true; }
                double n = o is bool flag ? flag ? 1 : 0 : o is double num ? num : double.Parse((string)o, NumberStyles.Float, CultureInfo.InvariantCulture);
                if (t.IsEnum) { value = (T)Enum.ToObject(t, (int)n); return true; }
                value = (T)Convert.ChangeType(n, t, CultureInfo.InvariantCulture); return true;
            }
            catch (Exception e) when (e is FormatException || e is InvalidCastException || e is OverflowException) { return false; }
        }

        public string ToJson()
        {
            var b = new StringBuilder("{"); bool first = true;
            var names = new List<string>(data.Keys); names.Sort(StringComparer.Ordinal);
            foreach (string n in names)
            {
                b.Append(first ? "\n  " : ",\n  "); first = false; Quote(b, n); b.Append(": ");
                switch (data[n]) { case null: b.Append("null"); break; case bool f: b.Append(f ? "true" : "false"); break; case double d: b.Append(d.ToString("R", CultureInfo.InvariantCulture)); break; case string s: Quote(b, s); break; }
            }
            return b.Append("\n}\n").ToString();
        }

        private static void Quote(StringBuilder b, string s)
        {
            b.Append('"');
            foreach (char c in s) { if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < ' ') b.Append("\\u").Append(((int)c).ToString("x4")); else b.Append(c); }
            b.Append('"');
        }

        /// <summary>Takes the values of a saved file over the defaults. A damaged file gives what could be read before the damage.</summary>
        public void Load(string json)
        {
            int i = 0; json = json ?? "";
            void Space() { while (i < json.Length && char.IsWhiteSpace(json[i])) i++; }
            bool Is(char c) { Space(); if (i >= json.Length || json[i] != c) return false; i++; return true; }
            string Text()
            {
                if (!Is('"')) return null; var b = new StringBuilder();
                while (i < json.Length && json[i] != '"')
                {
                    char c = json[i++]; if (c != '\\') { b.Append(c); continue; }
                    if (i >= json.Length) return null; c = json[i++];
                    if (c == 'u') { if (i + 4 > json.Length || !int.TryParse(json.Substring(i, 4), NumberStyles.HexNumber, null, out int u)) return null; b.Append((char)u); i += 4; }
                    else b.Append(c == 'n' ? '\n' : c == 't' ? '\t' : c == 'r' ? '\r' : c);
                }
                if (i >= json.Length) return null; i++; return b.ToString();
            }
            if (!Is('{')) return;
            Put(PlayersOnce, false);
            do
            {
                string name = Text(); if (name == null || !Is(':')) break; Space(); if (i >= json.Length) break;
                if (json[i] == '"') { string s = Text(); if (s == null) break; Put(name, s); continue; }
                int from = i; while (i < json.Length && json[i] != ',' && json[i] != '}' && !char.IsWhiteSpace(json[i])) i++;
                string word = json.Substring(from, i - from);
                if (word == "true" || word == "false") Put(name, word == "true"); else if (word == "null") Put(name, null);
                else if (double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) && !double.IsNaN(d) && !double.IsInfinity(d)) Put(name, d); else break;
            } while (Is(','));
            if (!Get(PlayersOnce, false)) { Put(PlayersOnce, true); Put("minimapTooltipPriority", "Players"); }
            SetDefaults();
        }
    }
}
