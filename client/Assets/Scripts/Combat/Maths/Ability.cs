using System;
using RotfReborn.Protocol;

namespace RotfReborn.Combat
{
    /// <summary>Player.useAltWeapon: may the worn ability be used now, and the UseItem for it.</summary>
    public sealed class Ability
    {
        /// <summary>nextAltAttack_: when the ability may be used again, ms.</summary>
        public int NextUse { get; private set; }

        public struct Answer
        {
            /// <summary>What useAltWeapon returns.</summary>
            public bool Used;
            /// <summary>Null when nothing is sent. Sound: "error" or "no_mana" when refused with one.</summary>
            public UseItem Packet; public string Sound;
            /// <summary>The ability fires its own shots here (Activate "Shoot").</summary>
            public bool Shoots;
        }

        /// <summary>
        /// mouseX and mouseY are map.mouseX and mouseY; the target is the middle of the square under them, or null where no ground is drawn (pSTopW).
        /// start: useType 1, else 2 (letting go of a two-phase ability).
        /// </summary>
        public Answer Use(Entity me, BodyDef body, BodyDef item, Runes runes, int now, double mouseX, double mouseY, (double x, double y)? target, double camera, bool start, Func<double, double, bool> standable)
        {
            var no = new Answer(); var error = new Answer { Sound = "error" };
            if (me.Is(Cond.Paused) || item == null || !item.Usable) return no;
            if (target == null) return error;
            if (me.Is(Cond.Silenced)) return no;
            bool shoots = false;
            foreach (string a in item.Activates)
            {
                if (a == "Teleport" && !standable(target.Value.x, target.Value.y)) return error;
                if (a == "Shoot") shoots = true;
            }
            var packet = new UseItem
            {
                Time = now, Slot = new SlotObject(me.Id, 1, item.Def.Type), UsePos = new WorldPos((float)target.Value.x, (float)target.Value.y),
                UseType = start ? 1 : 2, Angle = (float)(camera + Math.Atan2(mouseY, mouseX)),
            };
            if (!start) return new Answer { Used = true, Packet = item.MultiPhase ? packet : null };
            if (now < NextUse) return error;
            int hp = BodyLibrary.Hp(me, body), maxHp = BodyLibrary.MaxHp(me, body);
            if (runes.BloodPact) { if (item.MultiPhase ? hp <= Math.Ceiling(maxHp * 0.05) : hp < maxHp * 0.2) return no; }
            else if (item.MpCost > me.Mp) return new Answer { Sound = "no_mana" };
            NextUse = now + item.Cooldown;
            if (shoots && me.Is(Cond.Stunned)) return no;
            return new Answer { Used = true, Packet = packet, Shoots = shoots };
        }
    }
}
