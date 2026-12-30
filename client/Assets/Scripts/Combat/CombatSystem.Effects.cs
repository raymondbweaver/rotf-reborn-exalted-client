using RotfReborn.Protocol;

namespace RotfReborn.Combat
{
    // GameServerConnection.onShowEffect.
    public sealed partial class CombatSystem
    {
        private void OnShowEffect(ShowEffect p)
        {
            if (field == null) return;
            bool ours = p.TargetObjectId == world.PlayerId, none = Option("disableAllParticles", false);
            world.Entities.TryGetValue(p.TargetObjectId, out Entity go);
            // what somebody's ability does tells that he used it: throws, novas, beams, lightning, cones, music
            if (!ours && go != null && go.IsPlayer && (p.EffectType == 4 || p.EffectType == 5 || p.EffectType == 7 || p.EffectType == 8 || p.EffectType >= 10 && p.EffectType <= 13 || p.EffectType == 17) && Ctx.Now - go.AbilityStart > 350) go.AbilityStart = Ctx.Now;
            if (!OtherPlayerParticles && !ours && go != null && go.IsPlayer) return;
            uint color = (uint)p.Color & 0xFFFFFF; double x1 = p.Pos1.X, y1 = p.Pos1.Y, x2 = p.Pos2.X, y2 = p.Pos2.Y;
            bool hidden = !ours && none; // what most of them ask first
            switch (p.EffectType)
            {
                // canShowEffect is the wrong way round in the AIR client: heals show only on other players, and only while disableAllyParticles is on (its default)
                case 1: if (go != null && !ours && go.IsPlayer && Option("disableAllyParticles", true)) effects.Heal(color, go); break;
                case 2: if (!hidden) effects.Teleport(x1, y1); break;
                case 3: if (!hidden) effects.Stream(color, x1, y1, x2, y2); break;
                case 4: if (go != null) { x2 = go.X; y2 = go.Y; } effects.Throw(color, x2, y2, x1, y1, p.Duration); break;
                case 5:
                    // pos2.y 255 marks a nova that belongs to the player numbered pos2.x
                    if (y2 == 255 && x2 != world.PlayerId && (none || Option("disableAllyParticles", true))) break;
                    if (go != null) { x1 = go.X; y1 = go.Y; }
                    effects.Nova(color, x1, y1, x2); break;
                case 6: if (!hidden && go != null) effects.Poison(color, go.X, go.Y); break;
                case 7: if (!hidden && go != null) effects.Line(color, go.X, go.Y, x1, y1); break;
                case 8: if (!hidden && go != null) effects.Burst(color, x1, y1, x2, y2); break;
                case 9: if (!hidden && go != null) effects.Flow(color, x1, y1, go); break;
                case 10: if (hidden) break; if (go != null) { x1 = go.X; y1 = go.Y; } effects.Ring(color, x1, y1, x2); break;
                case 11: if (go != null) effects.Lightning(color, go.X, go.Y, x1, y1, (int)x2); break;
                case 12: if (!hidden && go != null) effects.Collapse(color, x1, y1, x2, y2); break;
                case 13: if (!hidden && go != null) effects.Cone(color, go.X, go.Y, x1, y1, x2); break;
                case 14: if (!hidden) view?.StartJitter(); break;
                case 15: if (!hidden && go != null) Flash(go, color, x1, y1); break;
                case 16: effects.ThrowObject(data?.Object(p.ObjectType), x2, y2, x1, y1, p.Duration); break;
                case 17: if (go != null) { effects.Inspire(go, x1); Flash(go, color, x2, y2); } break;
                case 18: if (go != null) effects.BreadCrumb(color, go); break;
            }
        }

        /// <summary>FlashDescription: a glow of the object's picture, seconds long, repeated.</summary>
        private void Flash(Entity e, uint color, double period, double repeats) { e.FlashStart = Ctx.Now; e.FlashColor = (int)color; e.FlashPeriod = (int)(period * 1000); e.FlashRepeats = (int)repeats; }
    }
}
