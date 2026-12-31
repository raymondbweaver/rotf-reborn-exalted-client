using System;
using System.Collections.Generic;

namespace RotfReborn.Social
{
    /// <summary>The AIR client's Party: locked and ignored accounts, and the eight players listed under the inventory.</summary>
    public sealed class NearbyPlayers
    {
        public const int Shown = 8, UpdateTime = 500; public const float DistanceSq = 2500;
        public HashSet<int> Locked { get; } = new HashSet<int>();
        public HashSet<int> Ignored { get; } = new HashSet<int>();

        public struct Candidate { public int ObjectId, AccountId; public float DistSq; }

        /// <summary>AccountList 0 adds to the locks; list 1 replaces the ignored ones.</summary>
        public void SetList(int listId, string[] accountIds)
        {
            if (listId == 1) Ignored.Clear();
            if (listId != 0 && listId != 1) return;
            foreach (string s in accountIds) if (int.TryParse(s, out int id)) (listId == 0 ? Locked : Ignored).Add(id);
        }

        /// <summary>Sorts and cuts the list: locked players first (from any distance), then the nearest.</summary>
        public void Pick(List<Candidate> players)
        {
            players.RemoveAll(p => p.DistSq > DistanceSq && !Locked.Contains(p.AccountId));
            players.Sort((a, b) =>
            {
                int c = Locked.Contains(b.AccountId).CompareTo(Locked.Contains(a.AccountId));
                if (c == 0) c = a.DistSq.CompareTo(b.DistSq);
                return c != 0 ? c : a.ObjectId.CompareTo(b.ObjectId);
            });
            if (players.Count > Shown) players.RemoveRange(Shown, players.Count - Shown);
        }
    }
}
