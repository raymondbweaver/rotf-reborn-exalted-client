using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Vendors
{
    /// <summary>
    /// "Select a Skin" (AIR characters/reskin/view/ReskinCharacterView with CharacterSkinListItem), centred. The AIR client stretches it sideways on a wide window.
    /// </summary>
    internal sealed class SkinWindow : VendorWindow
    {
        private readonly List<Skin> skins; private readonly List<ObjectDef> pets; private readonly Bar bar = new Bar();
        private Skin picked; private int pet = -1; private bool showPets;
        public override bool StopsInput => false;

        public SkinWindow()
        {
            var data = Ctx.Get<IGameData>(); var me = Ctx.World.Player; var list = Ctx.Get<IAccount>()?.CharList;
            skins = SkinRules.For(me.Type, data?.Objects ?? Enumerable.Empty<ObjectDef>(), list); pets = SkinRules.Pets(Def, list);
            int now = me.Int(StatType.Texture); picked = skins.FirstOrDefault(s => s.Id == now) ?? skins[0];
        }

        private float ox, oy;
        private Rect R(float x, float y, float w, float h) => new Rect(ox + x, oy + y, w, h);

        public override void Draw(float w)
        {
            Ui.Fill(new Rect(0, 0, w, StageUi.Height), 0x151515, .6f);
            const float width = 462; int count = showPets ? pets.Count : skins.Count; float listHeight = Mathf.Max(0, count * 65 - 5), tabs = pets.Count > 0 ? 32 : 0, height = Mathf.Min(420, listHeight) + 87 + tabs;
            ox = Mathf.Round((w - width) / 2); oy = Mathf.Round((StageUi.Height - height) / 2); // the AIR client stretches this window sideways
            var frame = R(0, 0, width, height); if (Ui.Modern) { Ui.Card(R(-6, -6, width + 12, height + 12), 13, true); Ui.Hair(ox + 10, oy + 27, width - 20); } else { Ui.Cut(frame, 4, 0x363636); Ui.CutFrame(frame, 4, 1, 0xFFFFFF); Ui.Fill(R(1, 26, width - 2, 2), 0x5B5B5B); }
            if (Ui.Modern) Ui.Caps(ox, oy - 1, showPets ? "Select a Pet" : "Select a Skin", 17, Ui.Ink, Align.Center, width, .14f); else Ui.Text(ox, oy, showPets ? "Select a Pet" : "Select a Skin", 18, 0xB6B6B6, true, null, Align.Center, width);
            if (tabs > 0)
            {
                using (Alpha(showPets ? .65f : 1)) if (Ui.TextButton(ox + 107, oy + 37, 16, "Skins", 120)) { showPets = false; bar.Pos = 0; }
                using (Alpha(showPets ? 1 : .65f)) if (Ui.TextButton(ox + 235, oy + 37, 16, "Pets", 120)) { showPets = true; pet = -1; bar.Pos = 0; }
            }

            float top = 37 + tabs; bool scrolls = listHeight > 410; float itemWidth = scrolls ? 420 : 445, offset = scrolls ? bar.Pos * (listHeight - 410) : 0;
            if (!Ui.Modern) Ui.Fill(R(5, top - 10, 2, 416), 0x545454);
            if (scrolls) bar.Draw(R(10 + 417 + 5, top, 20, 410), (int)(410 * (410 / listHeight)));
            using (Ui.Clip(R(10, top, 442, 410)))
                for (int i = 0; i < count; i++)
                {
                    float y = top + i * 65 - offset; if (y > top + 410 || y < top - 65) continue;
                    if (showPets) Pet(pets[i], y, itemWidth); else Item(skins[i], y, itemWidth);
                }

            var b = Ui.TextButtonSize("Cancel", 16); float by = oy + height - b.y - 10;
            bool cancel = Ui.TextButton(ox + (width - 240) * .25f, by, 16, "Cancel", 120), select = Ui.TextButton(ox + (3 * width - 240) * .25f, by, 16, "Select", 120);
            if (select && showPets) { if (pet < 0) return; Ctx.Send(new Reskin { SkinId = 0, PetId = pet }); }
            else if (select) Ctx.Send(new Reskin { SkinId = picked.Id });
            if (cancel || select) Close();
        }

        private bool Row(float y, float itemWidth, string name, bool radio, bool on)
        {
            var r = R(10 + 4 - 1.75f, y + .25f, 407 + 3.5f, 59.5f); if (Ui.Modern) { if (Ui.Repaint) Ui.Tile(r, 8, Ui.Ease(Ui.IdOf(r, 62), Ui.Over(r)), on ? Ui.AccentLight : Ui.Edge); } else { Ui.Cut(r, 7, 0x484848); Ui.Cut(new Rect(r.x + 3.5f, r.y + 3.5f, r.width - 7, r.height - 7), 5, 0x1F1F1F); }
            Ui.Text(ox + 85, oy + y + 15, name, 18, 0xFFFFFF, true, Wide);
            if (!radio) return false;
            float rx = 10 + itemWidth - 30 - 20, ry = y + 15; var o = R(rx - 1, ry - 1, 30, 30); if (Ui.Modern) Ui.Radio(o.center.x, o.center.y, on); else Ui.CutFrame(o, 5, 2, 0xFFFFFF); if (on && !Ui.Modern) Ui.Cut(R(rx + 4, ry + 4, 20, 20), 2, 0xFFFFFF);
            return Ui.Click(R(10, y, itemWidth, 60));
        }

        private void Item(Skin s, float y, float itemWidth)
        {
            if (Row(y, itemWidth, s.Name, s.State == SkinState.Owned, s == picked)) picked = s;
            var sprite = s.File == null ? default : Ctx.Get<ISprites>()?.Character(s.File, s.Index, 0, CharAction.Stand, 0, 0, 0) ?? default; float w = (s.Is16 ? 2.5f : 5) * sprite.Width, h = (s.Is16 ? 2.5f : 5) * sprite.Height;
            Stretched(sprite, ox + (10 + 8 + 6 + w / 2), oy + y + 4 + 6 + h / 2, w, h);
            if (s.State == SkinState.Purchasable)
            {
                var z = VendorSystem.BuyButtonSize("Buy for ", s.Cost, ShopRules.Gold, 120);
                if (VendorSystem.BuyButton(ox + (10 + itemWidth - 16) - z.x, oy + y + 30 - z.y / 2, "Buy for ", s.Cost, ShopRules.Gold, true, 120)) Buy(s);
            }
            else if (s.State != SkinState.Owned)
            {
                string text = s.State == SkinState.Purchasing ? "Purchasing..." : "Unlock at Level " + s.UnlockLevel; var m = Ui.Metrics(text, 14); float x = ox + (10 + itemWidth - 15) - m.x;
                Ui.Text(x, oy + y + 30 - m.y / 2, text, 14, 0xFFFFFF); if (s.State == SkinState.Locked) Ui.Picture(Ui.Sheet("lofiInterface2", 5), new Rect(x - 21, oy + y + 26, 16, 16));
            }
        }

        private void Pet(ObjectDef d, float y, float itemWidth)
        {
            if (Row(y, itemWidth, d.Name, true, pet == d.Type)) pet = d.Type;
            using (Ui.Clip(R(10, y, 60, 58))) Ui.Item(d, ox + 10, oy + y - 2, 100);
        }

        /// <summary>BuyCharacterSkinCommand and BuySkinTask.</summary>
        private void Buy(Skin s)
        {
            if (Ctx.World.Player.Int(StatType.Credits) < s.Cost) { Ctx.Get<IDialogs>()?.Message("Not Enough Gold", "You do not have enough Gold for this item.", "Cancel"); return; }
            s.State = SkinState.Purchasing;
            Ctx.Get<IAccount>()?.Request("/account/purchaseSkin", new Dictionary<string, string> { ["skinType"] = s.Id.ToString() }, (ok, body) =>
            {
                s.State = ok ? SkinState.Owned : SkinState.Purchasable; if (ok) picked = s; else Ctx.Get<IDialogs>()?.Message("Error", body, "Ok");
            });
        }

        /// <summary>kabam util/components/VerticalScrollbar: a groove with a light bar, 20 wide.</summary>
        private sealed class Bar
        {
            public float Pos; private float grab; private static readonly int hint = "SkinBar".GetHashCode();
            public void Draw(Rect r, float size)
            {
                var e = Event.current; int id = GUIUtility.GetControlID(hint, FocusType.Passive); float room = r.height - size; var knob = new Rect(r.x, r.y + room * Pos, r.width, size); bool over = Ui.Over(knob);
                if (!GUI.enabled) over = false;
                else if (e.type == EventType.MouseDown && e.button == 0 && Ui.Over(r)) { if (!over) Pos = Mathf.Clamp01((Ui.Mouse.y - r.y - size / 2) / room); grab = Ui.Mouse.y - r.y - room * Pos; GUIUtility.hotControl = id; e.Use(); }
                else if (GUIUtility.hotControl == id && e.type == EventType.MouseDrag) { Pos = Mathf.Clamp01((Ui.Mouse.y - grab - r.y) / room); e.Use(); }
                else if (GUIUtility.hotControl == id && e.type == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
                if (Ui.Modern) { bool hot = over || GUIUtility.hotControl == id; Ui.Panel(new Rect(r.x + 6, r.y, 8, r.height), 4, 0x05070A, .6f, 0x05070A, .6f); Ui.Panel(new Rect(r.x + 6, r.y + room * Pos, 8, size), 4, hot ? Ui.AccentLight : 0x8793A8, 1, hot ? Ui.Accent : 0x5F6A7F, 1); return; }
                Ui.Cut(r, 4, 0x545454); Ui.Cut(new Rect(r.x, r.y + room * Pos, r.width, size), 4, over || GUIUtility.hotControl == id ? 0xFFDC84u : 0xCCCCCC);
            }
        }
    }
}
