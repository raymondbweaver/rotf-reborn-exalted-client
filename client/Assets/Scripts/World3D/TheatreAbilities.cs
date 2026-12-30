using System;
using RotfReborn.Combat;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.World3D
{
    // What a server answers when somebody uses his ability: the effects it shows, the shots it makes, whom it heals, hurts or holds. Kinds and colours as in the recorded sessions where they had them.
    public sealed partial class Theatre
    {
        private void Ability(Actor a, float x, float y)
        {
            int item = a.E.Item(1); var d = data.Object(item); if (d == null) return; float mx = a.E.X, my = a.E.Y, way = Mathf.Atan2(y - my, x - mx);
            if (!a.Hero) { Ctx.Packets.Raise(new ServerPlayerShoot { OwnerId = a.Id, ContainerType = item, StartingPos = new WorldPos(mx, my), Angle = way }); a.E.Facing = way; } // others show that they used it, not what it fired
            switch (d.SlotType)
            {
                case HandMoves.Tome: Show(10, a.Id, 0, 0, 5, 0, 0xFFFFFF); Heal(a, 5, 160); break;
                case HandMoves.Seal: Show(10, a.Id, 0, 0, 4.5f, 0, 0xFF0080); foreach (var o in Friends(a, 4.5f)) { Ill(o, 18, 4000); Ill(o, 19, 4000); Tell(o, "+45", 0x00FF00); Raise(o, 45); } break;
                case HandMoves.Helm: Show(10, a.Id, 0, 0, 4.5f, 0, 0xFFFFFF); foreach (var o in Friends(a, 4.5f)) Ill(o, 20, 5000); Ill(a, 15, 5000); break;
                case HandMoves.Cloak: Show(5, a.Id, 0, 0, 1, 0, 0xFFFFFF); Ill(a, 13, 3500); break;
                case HandMoves.Spell: Show(7, a.Id, x, y, 0, 0, 0xFF00AA); if (a.Hero) for (int i = 0; i < 20; i++) Ctx.Packets.Raise(new ServerPlayerShoot { OwnerId = a.Id, ContainerType = item, BulletId = 200 + i, StartingPos = new WorldPos(x, y), Angle = i * Mathf.PI / 10, Damage = Roll(item) }); else After(150, () => Around(a, x, y, 3.2f, Roll(item))); break;
                case HandMoves.Quiver: case HandMoves.Shield: case HandMoves.Star: case HandMoves.Waki: if (!a.Hero || d.SlotType == HandMoves.Star || d.SlotType == HandMoves.Waki) AbilityShots(a, item, way); if (d.SlotType == HandMoves.Star) Ill(a, 15, 700); break;
                case HandMoves.Poison: { int fly = 900; Show(4, a.Id, x, y, 0, 0, 0xDDFF00, fly); After(fly, () => { Show(5, -1, x, y, 3.4f, 0, 0xDDFF00); Around(a, x, y, 3.4f, 260); for (int i = 1; i < 6; i++) After(i * 500, () => Around(a, x, y, 4, 110)); }); break; }
                case HandMoves.Trap: { int fly = 700; Show(4, a.Id, x, y, 0, 0, 0x9000FF, fly); After(fly + 350, () => { Show(8, a.Id, x, y, x + 3.2f, y, 0x9000FF); Around(a, x, y, 3.2f, 520, 9); }); break; }
                case HandMoves.Skull: Show(7, a.Id, x, y, 0, 0, 0xFF0000); Show(8, a.Id, x, y, x + 3.4f, y, 0xFF0000); foreach (var o in cast) if (Hit(o, x, y, 3.4f)) { Show(9, a.Id, o.E.X, o.E.Y, 0, 0, 0xFFFFFF); Hurt(o, 420, a); } Raise(a, 110); Tell(a, "+110", 0x00FF00); break;
                case HandMoves.Orb: Show(12, a.Id, x, y, x + 3, y, 0xFFFFFF); foreach (var o in cast) if (Hit(o, x, y, 3)) { if (o.Def.StasisImmune) Tell(o, "Immune", 0xFF0000); else { Tell(o, "Stasis", 0xFF0000); Ill(o, 22, 3000); } } break;
                case HandMoves.Prism: { var decoy = Def("Decoy"); if (decoy != null) { int id = nextId += 7; coming.Add(new NewObject { ObjectType = a.Def.Type, Status = new ObjectStatus { ObjectId = id, Pos = new WorldPos(mx, my), Stats = new[] { Stat(StatType.MaxHp, 820), Stat(StatType.Hp, 820), Stat(StatType.Inventory0, a.E.Item(0)), Stat(StatType.Inventory1, item), Stat(StatType.Inventory2, a.E.Item(2)), Stat(StatType.Inventory3, a.E.Item(3)), Stat(StatType.Condition, 0) } } }); Say(); if (Ctx.World.Entities.TryGetValue(id, out var e)) echoes.Add((e, x - mx, y - my, Ctx.Now)); After(2600, () => { Show(5, -1, e.X, e.Y, 1.6f, 0, 0xFF88FF); going.Add(id); }); } Show(5, a.Id, 0, 0, 1.2f, 0, 0xFF88FF); break; }
                case HandMoves.Scepter: { Actor from = a, to = Near(x, y, 3); int most = 780; float reach = 7; var done = new System.Collections.Generic.HashSet<Actor>(); for (int i = 0; i < 4 && to != null; i++) { Show(11, from.Id, to.E.X, to.E.Y, 350, 0, 0xFF0088); done.Add(to); Hurt(to, most, a); most = most * 3 / 4; from = to; Actor next = null; foreach (var o in cast) if (!done.Contains(o) && Hit(o, from.E.X, from.E.Y, reach)) { float dx = o.E.X - from.E.X, dy = o.E.Y - from.E.Y; if (dx * dx + dy * dy < reach * reach) { next = o; reach = Mathf.Sqrt(dx * dx + dy * dy); } } reach = 7; to = next; } break; }
                case HandMoves.Lute: Show(17, a.Id, 0.6f, 0, 0.5f, 4, 0xFFD000); foreach (var o in Friends(a, 5)) Ill(o, 15, 4000); break;
            }
        }
        private readonly System.Collections.Generic.List<(Entity e, float dx, float dy, int at)> echoes = new System.Collections.Generic.List<(Entity, float, float, int)>();
        /// <summary>A decoy walks on the way it was sent, a tile and a half a second.</summary>
        private void Echo(System.Collections.Generic.List<ObjectStatus> news) { for (int i = echoes.Count - 1; i >= 0; i--) { var (e, dx, dy, at) = echoes[i]; if (Ctx.Now - at > 2500 || !Ctx.World.Entities.ContainsKey(e.Id)) { echoes.RemoveAt(i); continue; } float m = Mathf.Max(0.1f, Mathf.Sqrt(dx * dx + dy * dy)), t = (Ctx.Now - at + TickMs) / 1000f * 2.6f; if (at0.TryGetValue(e.Id, out var p) == false) at0[e.Id] = p = new Vector2(e.X, e.Y); news.Add(new ObjectStatus { ObjectId = e.Id, Pos = new WorldPos(p.x + dx / m * t, p.y + dy / m * t), Stats = new StatValue[0] }); } }
        private readonly System.Collections.Generic.Dictionary<int, Vector2> at0 = new System.Collections.Generic.Dictionary<int, Vector2>();

        private int Roll(int item) { var b = Body(item); return b != null && b.Def.Projectiles.TryGetValue(0, out var p) ? p.MinDamage + dice.Next(Math.Max(1, p.MaxDamage - p.MinDamage + 1)) : 200; }
        private void AbilityShots(Actor a, int item, float way)
        {
            var w = Body(item); if (w == null || w.Def.Projectiles.Count == 0) return; if (!a.Hero) { Shot(a, w, way); return; }
            for (int i = 0; i < w.NumShots; i++) Ctx.Packets.Raise(new ServerPlayerShoot { OwnerId = a.Id, ContainerType = item, BulletId = 220 + i, StartingPos = new WorldPos(a.E.X, a.E.Y), Angle = way + (float)w.ArcGap * Mathf.Deg2Rad * (i - (w.NumShots - 1) / 2f), Damage = Roll(item) });
        }
        private bool Hit(Actor o, float x, float y, float r) { if (!o.Foe || !o.Shown || Dead(o)) return false; float dx = o.E.X - x, dy = o.E.Y - y; return dx * dx + dy * dy <= r * r; }
        private Actor Near(float x, float y, float r) { Actor best = null; float far = r * r; foreach (var o in cast) if (Hit(o, x, y, r)) { float dx = o.E.X - x, dy = o.E.Y - y; if (dx * dx + dy * dy <= far) { far = dx * dx + dy * dy; best = o; } } return best; }
        private void Around(Actor by, float x, float y, float r, int damage, int ill = 0) { foreach (var o in cast.ToArray()) if (Hit(o, x, y, r)) { Hurt(o, CombatMath.DamageWithDefense(damage, o.E.Int(StatType.Defense), false, o.E.Conditions), by); if (ill > 0) Ill(o, ill, 3000); } }
        private System.Collections.Generic.IEnumerable<Actor> Friends(Actor a, float r) { foreach (var o in cast) if (!o.Foe && o.Shown && !Dead(o) && (new Vector2(o.E.X, o.E.Y) - new Vector2(a.E.X, a.E.Y)).sqrMagnitude <= r * r) yield return o; }
        private void Raise(Actor o, int hp) { int now = Math.Min(o.E.MaxHp, combat.HpLeft(o.E) + hp); o.ShownHp = now; o.News.Add(Stat(StatType.Hp, now)); }
        private void Heal(Actor a, float r, int hp) { foreach (var o in Friends(a, r)) { int more = Math.Min(hp, o.E.MaxHp - combat.HpLeft(o.E)); Show(1, o.Id, 0, 0, 0, 0, 0xFFFFFF); if (more > 0) { Raise(o, more); Tell(o, "+" + more, 0x00FF00); } } }
        /// <summary>A thrown bomb of an enemy: seen in the air, then a blast that hurts whoever still stands there.</summary>
        private void Bomb(Actor a, float x, float y, float radius, int damage, uint rgb, int ms = 1200)
        {
            if (Dead(a)) return; Show(4, a.Id, x, y, 0, 0, rgb, ms); int type = a.Def.Type; After(ms, () => { Ctx.Packets.Raise(new Aoe { Pos = new WorldPos(x, y), Radius = radius, Damage = (ushort)damage, OrigType = (ushort)type, Color = unchecked((int)(0xFF000000 | rgb)) }); foreach (var o in cast) if (!o.Foe && !o.Hero && o.Shown && !Dead(o) && (new Vector2(o.E.X - x, o.E.Y - y)).magnitude < radius) Hurt(o, CombatMath.DamageWithDefense(damage, o.E.Int(StatType.Defense), false, o.E.Conditions), a); });
        }
    }
}
