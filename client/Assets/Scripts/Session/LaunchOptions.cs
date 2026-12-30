using System;

namespace RotfReborn.Session
{
    /// <summary>
    /// Command line switches for development. None of them: the live server.
    ///   -replay          skip the login and enter the world tools/replay_server.py plays
    ///   -offline [port]  the app engine is tools/replay_server.py's web side (--http, 8080), so login and character list work too
    ///   -app URL         another app engine
    ///   -port N          world server port on this PC, instead of 3250 or the server list's
    ///   -autoplay        with -offline: sign in with a made-up login and enter with the first character
    /// Whenever the app engine is on this PC, world connections stay on it too, whatever address a reply holds.
    /// </summary>
    public sealed class LaunchOptions
    {
        public const string LiveUrl = "http://rotfreborn.xyz:8080";
        public bool Replay, AutoPlay, Local; public int Port; public string BaseUrl = LiveUrl;

        public static LaunchOptions Parse(string[] args)
        {
            var o = new LaunchOptions();
            for (int i = 1; i < args.Length; i++)
            {
                string next = i + 1 < args.Length ? args[i + 1] : "";
                switch (args[i])
                {
                    case "-replay": o.Replay = true; o.BaseUrl = "http://127.0.0.1:8080"; break;
                    case "-offline": o.BaseUrl = "http://127.0.0.1:" + (int.TryParse(next, out int web) ? web : 8080); break;
                    case "-app": if (Uri.TryCreate(next, UriKind.Absolute, out var u)) o.BaseUrl = u.GetLeftPart(UriPartial.Authority); break;
                    case "-port": int.TryParse(next, out o.Port); break;
                    case "-autoplay": o.AutoPlay = true; break;
                }
            }
            o.Local = o.Replay || new Uri(o.BaseUrl).IsLoopback;
            o.AutoPlay &= o.Local && !o.Replay;
            return o;
        }
    }
}
