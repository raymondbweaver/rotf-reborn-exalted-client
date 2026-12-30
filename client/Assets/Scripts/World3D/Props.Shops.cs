using System.Collections.Generic;
using RotfReborn.Protocol;
using RotfReborn.World3D;
using UnityEngine;

namespace RotfReborn.WorldView
{
    /// <summary>Who stands in a shop, and what lies on a merchant's table.</summary>
    public sealed partial class WorldObjects
    {
        private readonly Dictionary<ObjectView, ObjectView> keepers = new Dictionary<ObjectView, ObjectView>(); private readonly Dictionary<string, ObjectDef> folk = new Dictionary<string, ObjectDef>();
        private ObjectDef Folk(string id) { if (!folk.TryGetValue(id, out var d)) { foreach (var o in data.Objects) if (o.Id == id) { d = o; break; } folk[id] = d; } return d; }

        /// <summary>The one who keeps the shop is a figure like all others, behind the counter.</summary>
        private void Keeper(ObjectView v, PropView p, float ghost)
        {
            if (hallucinating) return; bool market = p.Model.Form == PropForm.Stall; if (!keepers.TryGetValue(v, out var k)) { var d = Folk(market ? "LH Blue Cultist" : "LH Purple Cultist"); if (d != null) k = new ObjectView(new Entity { Id = v.E.Id ^ 0x40000000, Type = d.Type, Def = d }, sprites, data); keepers[v] = k; } if (k == null) return;
            Vector3 at = p.At.MultiplyPoint3x4(market ? new Vector3(-0.17f, 0, -0.17f) : new Vector3(0.02f, 0, 0.13f)); k.E.X = at.x; k.E.Y = -at.z; k.Square = v.Square; k.Foot = cam.Project(k.E.X, k.E.Y); k.UpdateTexture(); var cell = CellOf(Character(k, k.Texture.Sheet, k.Texture.Index), out _); if (!cell.Valid) return; var skin = Scene3D.Figure; skin.Tint = new Vector4(1, 1, 1, ghost); Figure(k, cell, market ? 108 : 100, 0, 0, 0, 0, 0, skin);
        }

        /// <summary>A merchant is a small table with his ware on a cushion: the item itself where it can be made, a flask, a key, a casket for the rest.</summary>
        private bool Wares(ObjectView v, float ghost)
        {
            var d = data.Object(v.MerchantType); if (d == null || hallucinating) return false; var cell = CellOf(sprites.Of(d), out _); if (!cell.Valid) return false; int id = v.E.Id & int.MaxValue; var table = Props.Thing(PropForm.Display, "", cell, id % Props.Variants); if (!table.Ready) return true; bool first = Scene.First; if (!InView(v, first)) return true;
            var face = PropMaker.Spin(first ? Mathf.Round(Mathf.Atan2(v.E.X - (float)cam.X, (float)cam.Y - v.E.Y) / Mathf.PI * 2) * 90 : cam.Angle * Mathf.Rad2Deg); Vector3 foot = Scene3D.At(v.E.X, v.E.Y); bool far = Scene.Detail > 1 || cam.ScaleAt(v.E.X, v.E.Y) * cam.PixelsPerUnit < 0.8f; Props.Draw(table, Matrix4x4.TRS(foot, face, Vector3.one), Vector4.one, default, far); const float top = 0.47f; float grow = 0.85f + 0.15f * ghost;
            float s = cam.ScaleAt(v.E.X, v.E.Y); Vector2 head = cam.Project(v.E.X, v.E.Y, 0.85); v.Sprite = new Rect(v.Foot.x - 0.4f * WorldCamera.Tile * s, head.y, 0.8f * WorldCamera.Tile * s, v.Foot.y - head.y); var skin = Scene3D.Figure; skin.Tint = new Vector4(1, 1, 1, ghost); int kind = d.SlotType; bool armour = kind == 6 || kind == 7 || kind == 14, made = kind > 0 && kind != 10 && kind != 26 && !armour;
            if (made)
            {
                float turn = now * 0.02f + id % 360, length; if (Weapons.Ready(d, cell, false, out length)) { bool blade = length > 0.45f; var q = blade ? face * Quaternion.Euler(0, 0, 58) * Quaternion.Euler(0, turn * 0, 0) : Quaternion.Euler(0, turn, 0); Vector3 at = foot + Vector3.up * (top + (blade ? 0.10f : 0.14f)) + (blade ? face * new Vector3(0.24f, 0, -0.02f) : Vector3.zero); Weapons.Draw(d, cell, Matrix4x4.TRS(at, q, Vector3.one * grow * (blade ? 0.72f : 0.95f)), skin, 0, false, 1); return true; }
            }
            var ware = Props.Thing(armour ? PropForm.Armor : PropForm.Ware, armour ? "Ware Armor" : d.Id, cell, 0); if (ware.Ready && !ware.Poured) Props.Draw(ware, Matrix4x4.TRS(foot + Vector3.up * (armour ? top - 0.03f : top), armour ? face : Quaternion.Euler(0, now * 0.02f + id % 360, 0), Vector3.one * grow * (armour ? 0.5f : 1)), new Vector4(1, 1, 1, ghost), default, false); return true;
        }
    }
}
