using System;

namespace RotfReborn.Social
{
    /// <summary>GuildUtil and MemberListLine.getLastSeen.</summary>
    public static class GuildRules
    {
        public const int Initiate = 0, Member = 10, Officer = 20, Leader = 30, Founder = 40, MaxMembers = 50;
        /// <summary>Guild upgrades (GuildStatNode): the next level costs (level + 1) * this in guild fame, up to MaxLevel.</summary>
        public const int UpgradePrice = 5000, MaxLevel = 100;

        public static string RankName(int rank)
        {
            switch (rank) { case Initiate: return "Initiate"; case Member: return "Member"; case Officer: return "Officer"; case Leader: return "Leader"; case Founder: return "Founder"; default: return "Unknown"; }
        }
        /// <summary>Index in the sheet lofiInterfaceBig, or -1.</summary>
        public static int RankIcon(int rank) => rank >= 0 && rank <= 40 && rank % 10 == 0 ? 20 - rank / 10 : -1;

        private static bool AllowedChange(int by, int from, int to) => from != to &&
            (by == Founder && from < Founder && to < Founder || by == Leader && from < Leader && to <= Leader || by == Officer && from < Officer && to < Officer);
        public static int Promoted(int rank) => rank == Initiate ? Member : rank == Member ? Officer : rank == Officer ? Leader : Founder;
        public static int Demoted(int rank) => rank == Officer ? Member : rank == Leader ? Officer : rank == Founder ? Leader : Initiate;
        public static bool CanPromote(int by, int rank) => AllowedChange(by, rank, Promoted(rank));
        public static bool CanDemote(int by, int rank) => AllowedChange(by, rank, Demoted(rank));
        public static bool CanRemove(int by, int rank) => by >= Officer && rank < by;

        public static int UpgradeCost(int level) => (level + 1) * UpgradePrice;
        public static bool CanUpgrade(int guildFame, int level) => level < MaxLevel && guildFame >= UpgradeCost(level);

        /// <summary>As the AIR client: it compares year, month, hour and minute, never the day, so "Online" can also mean the same minute of another day.</summary>
        public static string LastSeen(DateTime seen, DateTime now, bool me)
        {
            string text = "Online";
            if (me) return text;
            if (now.Year > seen.Year) text = Ago(now.Year - seen.Year, "year");
            else if (now.Month > seen.Month) text = now.Month - seen.Month > 1 ? now.Month - seen.Month + " months ago" : " month ago";
            else if (now.Hour > seen.Hour) text = Ago(now.Hour - seen.Hour, "hour");
            else if (now.Minute > seen.Minute) text = Ago(now.Minute - seen.Minute, "minute");
            return text == "Online" ? text : "last seen: " + text;
        }
        private static string Ago(int n, string unit) => n + " " + unit + (n > 1 ? "s ago" : " ago");
    }
}
