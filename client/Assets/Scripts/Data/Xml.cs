using System;
using System.Globalization;
using System.Xml.Linq;

namespace RotfReborn.Data
{
    /// <summary>
    /// XML read with the AIR client's rules (E4X and Flash's Number): a missing or empty value is 0, hex is allowed, and a value that
    /// is there twice is not a number, so 0 too.
    /// </summary>
    public static class Xml
    {
        public static bool Has(this XElement x, string name) => x.Element(name) != null;
        public static string Attr(this XElement x, string name) => x.Attribute(name)?.Value;

        /// <summary>The child's text; "" without one. Two or more children of the name give text no number can be read from.</summary>
        public static string Text(this XElement x, string name)
        {
            var e = x.Element(name);
            if (e == null) return "";
            XNode n = e.NextNode;
            for (; n != null; n = n.NextNode) if (n is XElement other && other.Name == e.Name) return "<" + name + ">";
            return Text(e);
        }

        /// <summary>The element's own text, as E4X toString gives it for simple content (comments left out, white space at the ends too).</summary>
        public static string Text(XElement e) => e.Value.Trim();

        public static int Int(this XElement x, string name) => ToInt(x.Text(name));
        public static int IntAttr(this XElement x, string name) => ToInt(x.Attr(name));
        public static double Num(this XElement x, string name) => ToNumber(x.Text(name));

        /// <summary>Flash's Number(String): NaN when it is not one.</summary>
        public static double ToNumber(string s)
        {
            if (s == null) return 0;
            s = s.Trim();
            if (s.Length == 0) return 0;
            bool minus = s[0] == '-'; int at = minus || s[0] == '+' ? 1 : 0;
            if (s.Length > at + 2 && s[at] == '0' && (s[at + 1] == 'x' || s[at + 1] == 'X'))
                return ulong.TryParse(s.Substring(at + 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong hex) ? (minus ? -(double)hex : hex) : double.NaN;
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : double.NaN;
        }

        /// <summary>Flash's int(Number): cut toward zero, wrapped to 32 bits, 0 for NaN. uint is the same bits.</summary>
        public static int ToInt(double d)
        {
            if (double.IsNaN(d) || double.IsInfinity(d)) return 0;
            if (d > int.MinValue && d <= int.MaxValue) return (int)d;
            return unchecked((int)(uint)(long)Math.IEEERemainder(Math.Truncate(d), 4294967296.0));
        }

        public static int ToInt(string s) => ToInt(ToNumber(s));

        /// <summary>ConversionUtil.toIntVector.</summary>
        public static int[] Ints(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return new int[0];
            var parts = s.Split(','); var r = new int[parts.Length];
            for (int i = 0; i < r.Length; i++) r[i] = ToInt(parts[i]);
            return r;
        }
    }
}
