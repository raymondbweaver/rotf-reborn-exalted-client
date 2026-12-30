using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using RotfReborn.Protocol;

namespace RotfReborn.Vendors
{
    public enum RuneColor { Red, Green, Blue, Yellow, Mini }

    /// <summary>AIR Runemaster/Utils/RuneUtil: rune ids (1-18 core, 1-8 mini), their items and colours.</summary>
    public static class RuneRules
    {
        public const int CoreSlots = 4, MiniSlots = 8;
        /// <summary>The order the selector shows the core runes in, three a row: red, green, blue.</summary>
        public static readonly int[] CoreOrder = { 1, 2, 8, 9, 10, 11, 18, 3, 4, 5, 12, 13, 6, 7, 14, 15, 16, 17 };
        public static int CoreItem(int id) => id >= 1 && id <= 18 ? 20741 + id : 1;
        public static int MiniItem(int id) => id >= 1 && id <= 8 ? 20759 + id : 1;
        public static RuneColor CoreColor(int id)
        {
            switch (id)
            {
                case 1: case 2: case 8: case 9: case 10: case 11: return RuneColor.Red;
                case 3: case 4: case 5: case 12: case 13: case 18: return RuneColor.Green;
                case 6: case 7: case 14: case 15: case 16: case 17: return RuneColor.Blue;
                default: return RuneColor.Mini;
            }
        }
        public static RuneColor SlotColor(int coreSlot) => coreSlot >= 0 && coreSlot < 4 ? (RuneColor)coreSlot : RuneColor.Mini;
        public static int Rgb(RuneColor c) => c == RuneColor.Green ? 0x08D10F : c == RuneColor.Red ? 0xFC6508 : c == RuneColor.Blue ? 0x5C6CF1 : c == RuneColor.Yellow ? 0xF8EE15 : 0xFFFFFF;
        /// <summary>A yellow slot takes any core rune, the others their own colour (and a yellow one, which does not exist), a mini slot minis only.</summary>
        public static bool Fits(RuneColor slot, RuneColor rune) => slot == RuneColor.Mini ? rune == RuneColor.Mini : rune != RuneColor.Mini && (slot == RuneColor.Yellow || rune == slot || rune == RuneColor.Yellow);
        /// <summary>The rune stats, "0,0,0,0": always count long, so the packet is always 12 ints.</summary>
        public static int[] Parse(string stat, int count)
        {
            var r = new int[count]; var parts = (stat ?? "").Split(',');
            for (int i = 0; i < count && i < parts.Length; i++) r[i] = As3.Int(parts[i]);
            return r;
        }
    }

    /// <summary>State behind MemRunemaster: what is unlocked (/account/grabRunes), what is in the slots, which slot waits for a rune.</summary>
    public sealed class RuneModel
    {
        public sealed class Choice { public int Id, Item; public RuneColor Color; public bool Core => Color != RuneColor.Mini; public bool Unlocked, Dark, Highlighted; }

        public readonly int[] Core, Mini;
        public readonly List<Choice> Choices = new List<Choice>();
        /// <summary>The clicked empty slot; -1 is none. SelectedCore tells which row it is in.</summary>
        public int Selected { get; private set; } = -1; public bool SelectedCore { get; private set; }

        public RuneModel(string coreStat, string miniStat) { Core = RuneRules.Parse(coreStat, RuneRules.CoreSlots); Mini = RuneRules.Parse(miniStat, RuneRules.MiniSlots); }

        /// <summary>The reply lists every slot of the account's unlock array; id 0 is "not yet", so only the ids found are unlocked.</summary>
        public void SetUnlocked(string xml)
        {
            XElement x; try { x = XElement.Parse(xml); } catch (Exception) { return; } // the AIR client then shows no runes at all
            var core = new HashSet<int>(x.Elements("CoreRune").Select(e => As3.Attr(e, "id"))); var mini = new HashSet<int>(x.Elements("MiniRune").Select(e => As3.Attr(e, "id")));
            Choices.Clear();
            foreach (int id in RuneRules.CoreOrder) Choices.Add(new Choice { Id = id, Item = RuneRules.CoreItem(id), Color = RuneRules.CoreColor(id), Unlocked = core.Contains(id) });
            for (int id = 1; id <= 8; id++) Choices.Add(new Choice { Id = id, Item = RuneRules.MiniItem(id), Color = RuneColor.Mini, Unlocked = mini.Contains(id) });
            Shade();
        }

        private bool InSlot(Choice c) => Array.IndexOf(c.Core ? Core : Mini, c.Id) >= 0;
        /// <summary>updateRuneSelectorDarken and resetRuneSelectorDarken: with a slot chosen, what fits is lit and the rest dark.</summary>
        private void Shade()
        {
            foreach (var c in Choices)
            {
                c.Dark = !c.Unlocked || InSlot(c) || Selected >= 0 && !RuneRules.Fits(SelectedCore ? RuneRules.SlotColor(Selected) : RuneColor.Mini, c.Color);
                c.Highlighted = Selected >= 0 && !c.Dark;
            }
        }

        /// <summary>A click on a slot: a filled one empties, an empty one waits for a rune, the waiting one stops waiting.</summary>
        public void ClickSlot(bool core, int slot)
        {
            int[] row = core ? Core : Mini;
            if (Selected == slot && SelectedCore == core) Selected = -1;
            else if (row[slot] != 0) { row[slot] = 0; Selected = -1; }
            else { Selected = slot; SelectedCore = core; }
            Shade();
        }

        /// <summary>A click on a rune while a slot waits. True when it was placed. A rune that does not fit the chosen colour goes into the yellow slot, as in the AIR client.</summary>
        public bool ClickRune(Choice c)
        {
            if (Selected < 0) return false;
            if (c.Core) for (int i = 0; i < Core.Length; i++) if (Core[i] == c.Id && !(SelectedCore && i == Selected)) Core[i] = 0;
            bool placed = false;
            for (int i = 0; c.Unlocked && !placed && i < (SelectedCore ? Core.Length : Mini.Length); i++)
            {
                RuneColor slot = SelectedCore ? RuneRules.SlotColor(i) : RuneColor.Mini;
                if (i != Selected && slot != RuneColor.Yellow || !RuneRules.Fits(slot, c.Color)) continue;
                if (slot == RuneColor.Mini) for (int j = 0; j < Mini.Length; j++) if (j != i && Mini[j] == c.Id) Mini[j] = 0;
                (SelectedCore ? Core : Mini)[i] = c.Id; placed = true;
            }
            Selected = -1; Shade(); return placed;
        }

        public SaveSelectedRunes Packet() => new SaveSelectedRunes { CoreRuneIds = (int[])Core.Clone(), MiniRuneIds = (int[])Mini.Clone() };
    }
}
