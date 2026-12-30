using System.Collections.Generic;
using RotfReborn.Protocol;

namespace RotfReborn.Vendors
{
    /// <summary>What a shop stand says over its item, "New!", "2 left!", "20% off!": one after the other every 5 seconds, at once when its offer changes (AIR Merchant.update).</summary>
    [GameSystem(130)]
    public sealed class StandBalloons : GameSystem
    {
        private sealed class Stand { public Entity E; public int Wait, Index; }
        private readonly List<Stand> stands = new List<Stand>(); private World world;

        public override void EnterWorld()
        {
            LeaveWorld(); world = Ctx.World; world.Added += Added; world.Removed += Removed; world.StatsChanged += Changed;
        }
        public override void LeaveWorld()
        {
            stands.Clear(); if (world == null) return;
            world.Added -= Added; world.Removed -= Removed; world.StatsChanged -= Changed; world = null;
        }
        private void Added(Entity e) { if (e.Def?.Class == "Merchant") stands.Add(new Stand { E = e }); }
        private void Removed(Entity e) { for (int i = stands.Count - 1; i >= 0; i--) if (stands[i].E == e) stands.RemoveAt(i); }
        private void Changed(Entity e, IReadOnlyList<byte> stats)
        {
            foreach (var s in stands)
                if (s.E == e) for (int i = 0; i < stats.Count; i++)
                    if (stats[i] == StatType.MerchandisePrice || stats[i] >= StatType.MerchandiseCount && stats[i] <= StatType.MerchandiseRankReq) s.Wait = 0;
        }

        public override void Tick(int now, int dt)
        {
            if (Ctx.Screen != Screen.Game) return;
            foreach (var s in stands)
            {
                if ((s.Wait -= dt) > 0) continue;
                s.Wait = 5000; int mins = s.E.Int(StatType.MerchandiseMinsLeft, -1), count = s.E.Int(StatType.MerchandiseCount, -1), off = s.E.Int(StatType.MerchandiseDiscount);
                var say = ShopRules.Messages(mins, count, off); if (say.Count == 0) continue;
                s.Index = (s.Index + 1) % say.Count; var b = ShopRules.Balloon(say[s.Index], mins, count, off);
                Ctx.Get<IWorldView>()?.SpeechBalloon(s.E, b.text, b.back, b.outline, b.color, 6, false);
            }
        }
    }
}
