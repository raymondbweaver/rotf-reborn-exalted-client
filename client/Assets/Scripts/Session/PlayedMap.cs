using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace RotfReborn.Session
{
    /// <summary>The text form of charIdUseMap.</summary>
    public static class PlayedMap
    {
        public static Dictionary<int, double> Parse(string s)
        {
            var d = new Dictionary<int, double>();
            foreach (string part in (s ?? "").Split(','))
            {
                int at = part.IndexOf(':');
                if (at > 0 && int.TryParse(part.Substring(0, at), out int id) && double.TryParse(part.Substring(at + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out double ms)) d[id] = ms;
            }
            return d;
        }
        public static string Format(Dictionary<int, double> d) => string.Join(",", d.Select(p => p.Key.ToString(CultureInfo.InvariantCulture) + ":" + p.Value.ToString("F0", CultureInfo.InvariantCulture)));
    }
}
