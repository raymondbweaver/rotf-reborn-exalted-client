using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace RotfReborn.Session
{
    /// <summary>
    /// One call to the app engine as AppEngineRetryLoader makes it: a POST form with "ignore", the retry rule and the error texts.
    /// Send blocks, so call it on a worker thread.
    /// </summary>
    public static class AppEngine
    {
        public const string NoContact = "Unable to contact server";
        public enum Verdict { Ok, Retry, Fatal }

        /// <summary>URLVariables: a form with %20 for spaces.</summary>
        public static string Form(int ignore, IEnumerable<KeyValuePair<string, string>> fields)
        {
            var sb = new StringBuilder("ignore=").Append(ignore);
            if (fields != null) foreach (var f in fields) sb.Append('&').Append(Escape(f.Key)).Append('=').Append(Escape(f.Value ?? "null")); // as ActionScript writes a null
            return sb.ToString();
        }

        /// <summary>Uri.EscapeDataString has a length limit under Mono, and guild boards are long.</summary>
        private static string Escape(string s)
        {
            if (s.Length < 1000) return Uri.EscapeDataString(s);
            var sb = new StringBuilder(s.Length * 2);
            for (int at = 0, n; at < s.Length; at += n)
            {
                n = Math.Min(1000, s.Length - at);
                if (at + n < s.Length && char.IsHighSurrogate(s[at + n - 1])) n--;
                sb.Append(Uri.EscapeDataString(s.Substring(at, n)));
            }
            return sb.ToString();
        }

        /// <summary>handleTextResponse. Only the exact tags count: "&lt;FatalError/&gt;" is a reply like any other.</summary>
        public static Verdict Judge(string body) =>
            body.StartsWith("<Error>", StringComparison.Ordinal) ? Verdict.Retry : body.StartsWith("<FatalError>", StringComparison.Ordinal) ? Verdict.Fatal : Verdict.Ok;

        /// <summary>parseXML: the text inside the tags, or all of it.</summary>
        public static string ErrorText(string body) { var m = Regex.Match(body, "<.*>(.*)</.*>"); return m.Success ? m.Groups[1].Value : body; }

        /// <summary>True with the reply, or false with the error to show, after up to 1 + retries tries.</summary>
        public static bool Send(string url, IDictionary<string, string> fields, int retries, Func<int> timer, out string result)
        {
            for (; ; retries--)
            {
                Verdict v;
                try { result = Post(url, Form(timer(), fields)); v = Judge(result); }
                catch (WebException e) { result = Body(e); if (result.Length == 0) result = NoContact; v = Verdict.Retry; }
                catch (IOException) { result = NoContact; v = Verdict.Retry; }
                if (v == Verdict.Ok) return true;
                if (v == Verdict.Fatal || retries <= 0) { result = ErrorText(result); return false; }
            }
        }

        private static string Post(string url, string form)
        {
            byte[] body = Encoding.UTF8.GetBytes(form);
            var r = (HttpWebRequest)WebRequest.Create(url);
            r.Method = "POST"; r.ContentType = "application/x-www-form-urlencoded"; r.ContentLength = body.Length;
            r.Proxy = null; r.Timeout = r.ReadWriteTimeout = 30000; r.ServicePoint.Expect100Continue = false;
            using (var s = r.GetRequestStream()) s.Write(body, 0, body.Length);
            using (var reply = r.GetResponse()) return Read(reply);
        }

        private static string Body(WebException e)
        {
            if (e.Response == null) return "";
            try { using (e.Response) return Read(e.Response); }
            catch (Exception x) when (x is IOException || x is WebException || x is ObjectDisposedException) { return ""; }
        }

        private static string Read(WebResponse r) { using (var s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) return s.ReadToEnd(); }
    }

    /// <summary>GetLanguageService's reply: [["key","value","en"], ...].</summary>
    public static class LanguageStrings
    {
        private static readonly Regex Entry = new Regex("\\[\\s*\"((?:\\\\.|[^\"\\\\])*)\"\\s*,\\s*\"((?:\\\\.|[^\"\\\\])*)\"\\s*,", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static Dictionary<string, string> Parse(string json)
        {
            var d = new Dictionary<string, string>();
            foreach (Match m in Entry.Matches(json)) d[Unescape(m.Groups[1].Value)] = Unescape(m.Groups[2].Value);
            return d;
        }

        private static string Unescape(string s)
        {
            if (s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '\\' || i + 1 >= s.Length) { sb.Append(s[i]); continue; }
                char c = s[++i];
                if (c == 'u' && i + 4 < s.Length && ushort.TryParse(s.Substring(i + 1, 4), System.Globalization.NumberStyles.HexNumber, null, out ushort u)) { sb.Append((char)u); i += 4; }
                else sb.Append(c == 'n' ? '\n' : c == 'r' ? '\r' : c == 't' ? '\t' : c == 'b' ? '\b' : c == 'f' ? '\f' : c);
            }
            return sb.ToString();
        }
    }
}
