using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace RotfReborn.Session
{
    /// <summary>kabam.rotmg.servers.api.Server.</summary>
    public sealed class ServerInfo
    {
        public string Name = "", Address = "", UsageText = ""; public int Port; public double Lat, Long, Usage; public bool AdminOnly;
        public bool Crowded => Usage >= 0.66;
        public bool Full => Usage >= 1;
        /// <summary>Lower is better.</summary>
        public int Priority => AdminOnly ? 2 : Crowded ? 1 : 0;
    }

    /// <summary>LiveServerModel and ParseServerDataCommand.</summary>
    public sealed class ServerModel
    {
        private readonly List<ServerInfo> servers = new List<ServerInfo>();
        private double lat = 37.4436, lon = -122.412; private bool admin;
        public IReadOnlyList<ServerInfo> Servers => servers;

        /// <summary>From any reply with Servers/Server below its root; null clears the list.</summary>
        public void SetServers(XElement data)
        {
            servers.Clear();
            if (data == null) return;
            foreach (var list in data.Elements("Servers"))
                foreach (var s in list.Elements("Server"))
                    servers.Add(new ServerInfo
                    {
                        Name = (string)s.Element("Name") ?? "", Address = ((string)s.Element("DNS") ?? "").Trim(), Port = (int)Number(s.Element("Port")), Lat = Number(s.Element("Lat")), Long = Number(s.Element("Long")),
                        Usage = Number(s.Element("Usage")), AdminOnly = s.Element("AdminOnly") != null, UsageText = (string)s.Element("UsageText") ?? "",
                    });
        }

        /// <summary>What getServer knows of the player: SavedCharactersList's position and admin flag (the tag's presence, whatever it holds).</summary>
        public void SetPlayer(XElement charList)
        {
            admin = charList?.Element("Account")?.Element("Admin") != null;
            XElement a = charList?.Element("Lat"), o = charList?.Element("Long");
            if (a != null && o != null) { lat = Number(a); lon = Number(o); } else { lat = 37.4436; lon = -122.412; }
        }

        /// <summary>The preferred server, else the emptiest class of them, else the nearest. Null when all are full.</summary>
        public ServerInfo Choose(string preferred)
        {
            ServerInfo best = null; double nearest = double.MaxValue; int priority = int.MaxValue;
            foreach (var s in servers)
            {
                if (s.Full && !admin) continue;
                if (s.Name == preferred) return s;
                double d = Distance(lat, lon, s.Lat, s.Long);
                if (s.Priority < priority || (s.Priority == priority && d < nearest)) { best = s; nearest = d; priority = s.Priority; }
            }
            return best;
        }

        /// <summary>LatLong.distance.</summary>
        private static double Distance(double lat1, double long1, double lat2, double long2)
        {
            const double rad = Math.PI / 180;
            double c = Math.Sin(lat1 * rad) * Math.Sin(lat2 * rad) + Math.Cos(lat1 * rad) * Math.Cos(lat2 * rad) * Math.Cos((long1 - long2) * rad);
            return Math.Acos(c) / rad * 111189.57696;
        }

        private static double Number(XElement e) => e != null && double.TryParse(e.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0;
    }
}
