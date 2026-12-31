using System;
using System.Collections.Generic;

namespace RotfReborn.Social
{
    /// <summary>One line of the chat: the AIR client's TextBoxLine.</summary>
    public sealed class ChatLine
    {
        public int Time, ObjectId = -1, Stars = -1, NameColor, TextColor; public string Name = "", Recipient = "", Text = ""; public bool ToMe;
        /// <summary>TextBoxMediator.isChatChannelEnabled: the option that can switch this line off, or null for what is always shown (the server, enemies without an object, errors).</summary>
        public string Channel => Recipient == ChatFormat.ToGuild ? "showGuildChat" : Recipient == ChatFormat.ToParty ? "showPartyChat" : !string.IsNullOrEmpty(Recipient) ? "showTellChat" : ObjectId >= 0 && !string.IsNullOrEmpty(Name) ? "showGlobalChat" : null;
        /// <summary>The rows it wraps to, kept by the drawing side.</summary>
        internal List<ChatPiece> Laid; internal int Rows;
    }

    public enum ChatPieceKind { Star, Text, Emote }

    /// <summary>A run of one colour, a rank star or an emote. X and Row are filled in by ChatFormat.Wrap.</summary>
    public struct ChatPiece { public ChatPieceKind Kind; public string Text; public int Color; public float X, Width; public int Row; }

    /// <summary>TextBoxLine.getTextBlock: which colours and parts a line has. The colours are those of ElementFormats.</summary>
    public static class ChatFormat
    {
        public const int Normal = 0xFFFFFF, Server = 0xFFFF00, Client = 0x0000FF, Help = 0xFF5B05, Error = 0xFF0000, Admin = 0xFFFF00, Enemy = 0xFFA800,
            Player = 0x00FF00, Separator = 0x363636, Tell = 0x00F0FF, Guild = 0xA6FF5D, Party = 0xD98EFF, Subtext = 0xCCBB00;
        public const string ToGuild = "*Guild*", ToParty = "*Party*";
        /// <summary>A name colour the server uses to mean "slightly darker green".</summary>
        private const int GreenName = 0x123456;

        public static List<ChatPiece> Pieces(ChatLine line, Func<string, bool> isEmote)
        {
            var list = new List<ChatPiece>();
            string name = line.Name ?? "", text = line.Text ?? "";
            int nameColor = line.NameColor == 0 ? Player : line.NameColor == GreenName ? 0x00FE00 : line.NameColor & 0xFFFFFF;
            int textColor = line.TextColor == 0 ? Normal : line.TextColor & 0xFFFFFF;
            bool star = line.Stars >= 0;
            string shown = name;
            switch (name)
            {
                case "": textColor = Server; break;
                case "&": shown = ""; textColor = Subtext; break;
                case "*Client*": shown = ""; textColor = Client; break;
                case "*Help*": shown = ""; textColor = Help; break;
                case "*Error*": shown = ""; textColor = Error; break;
            }
            if (name.StartsWith("#", StringComparison.Ordinal)) { shown = name.Substring(1); nameColor = Enemy; }
            if (name.StartsWith("@", StringComparison.Ordinal)) { shown = name.Substring(1); nameColor = textColor = Admin; }
            if (line.Recipient == ToGuild) nameColor = textColor = Guild;
            else if (line.Recipient == ToParty) nameColor = textColor = Party;
            else if (!string.IsNullOrEmpty(line.Recipient))
            {
                nameColor = textColor = Tell;
                if (!line.ToMe) { list.Add(Run("To: ", Tell)); shown = line.Recipient; star = false; }
            }
            if (star) list.Add(new ChatPiece { Kind = ChatPieceKind.Star });
            if (shown != "") { list.Add(Run("<" + shown + ">", nameColor)); list.Add(Run(" ", Separator)); }

            string[] words = text.Split(' ');
            if (isEmote == null || !Array.Exists(words, w => isEmote(w))) { list.Add(Run(text, textColor)); return list; }
            // With an emote in it every word is a piece of its own, and white whatever the line's colour is.
            foreach (string w in words) list.Add(isEmote(w) ? new ChatPiece { Kind = ChatPieceKind.Emote, Text = w, Color = Normal } : Run(w + " ", Normal));
            return list;
        }

        private static ChatPiece Run(string text, int color) => new ChatPiece { Kind = ChatPieceKind.Text, Text = text, Color = color };

        /// <summary>
        /// Breaks a line into rows as TextBox.addTextBlock does: the first row is width wide, the next ones start 'indent' in.
        /// width(piece) measures; text may break after a space, and a line feed always breaks. Returns the number of rows.
        /// </summary>
        public static int Wrap(List<ChatPiece> pieces, float width, float indent, Func<ChatPiece, float> measure, List<ChatPiece> into)
        {
            into.Clear(); int row = 0; float x = 0; bool fresh = true;
            void NewRow() { row++; x = indent; fresh = true; }
            foreach (ChatPiece piece in pieces)
            {
                if (piece.Kind != ChatPieceKind.Text)
                {
                    float w = measure(piece);
                    if (x + w > width && !fresh) NewRow();
                    var p = piece; p.X = x; p.Row = row; p.Width = w; into.Add(p); x += w; fresh = false;
                    continue;
                }
                string text = piece.Text; int start = 0, from = 0; // the run from 'start' is on this row; words up to 'from' are known to fit
                float startX = x;
                void Flush(int end)
                {
                    if (end > start) { var p = piece; p.Text = text.Substring(start, end - start); p.X = startX; p.Row = row; p.Width = measure(p); into.Add(p); x = startX + p.Width; }
                    start = end;
                }
                float Room(int end) { var p = piece; p.Text = text.Substring(start, end - start).TrimEnd(' '); return width - startX - measure(p); }
                while (from < text.Length)
                {
                    if (text[from] == '\n') { Flush(from); start = ++from; NewRow(); startX = x; continue; }
                    int end = from; while (end < text.Length && text[end] != ' ' && text[end] != '\n') end++;
                    while (end < text.Length && text[end] == ' ') end++;
                    if (Room(end) >= 0) { from = end; fresh = false; continue; }
                    if (from > start || !fresh) { Flush(from); NewRow(); startX = x; continue; }
                    // One word wider than a row: the AIR client drops the rest of the line there. Cut it instead, so nothing is lost.
                    int cut = from + 1; while (cut < end && Room(cut + 1) >= 0) cut++;
                    Flush(cut); from = cut; if (from < text.Length) { NewRow(); startX = x; }
                }
                Flush(text.Length);
            }
            return row + 1;
        }
    }

    /// <summary>The lines, scrolling and whom to answer: the state of the AIR client's TextBox.</summary>
    public sealed class ChatLog
    {
        public const int MaxLines = 7, LineTime = 20000;
        public List<ChatLine> Lines { get; } = new List<ChatLine>();
        private readonly List<string> tellers = new List<string>();
        private int scrolled, teller;
        /// <summary>Scrolled up: old lines stay visible.</summary>
        public bool ShowAll { get; private set; }

        public ChatLine Add(ChatLine line, string me)
        {
            bool fromMe = !string.IsNullOrEmpty(line.Recipient) && line.Name == me;
            line.ToMe = !string.IsNullOrEmpty(line.Recipient) && line.Recipient == me;
            Lines.Add(line);
            // The AIR client also remembers "*Guild*" and "*Party*" here when we talk to them: its test for them can never fail.
            string other = line.ToMe ? line.Name : fromMe ? line.Recipient : null;
            if (other != null && (tellers.Count == 0 || tellers[tellers.Count - 1] != other)) tellers.Add(other);
            return line;
        }

        /// <summary>The AIR client has a new TextBox in every world: it forgets the tellers and the scrolling, not the lines.</summary>
        public void NewWorld() { tellers.Clear(); teller = scrolled = 0; ShowAll = false; }

        /// <summary>First line to draw and one past the last; skip those for which Visible is false.</summary>
        public void Range(out int first, out int end) { first = Math.Max(0, Lines.Count - 1 - scrolled - MaxLines); end = Math.Min(Lines.Count, first + MaxLines + 1); }
        public bool Visible(ChatLine line, int now) => ShowAll || now <= line.Time + LineTime;

        public void ScrollUp() { if (!ShowAll) ShowAll = true; else scrolled = Math.Max(0, Math.Min(Lines.Count - MaxLines, scrolled + MaxLines)); }
        public void ScrollDown() { if (scrolled == 0) ShowAll = false; else scrolled = Math.Max(0, scrolled - MaxLines); }

        /// <summary>The input field opened: start at the newest teller again.</summary>
        public void ResetTeller() => teller = tellers.Count;
        /// <summary>insertTellPrefix: each press goes one teller back, with shift one forward.</summary>
        public string TellPrefix(bool shift)
        {
            if (tellers.Count == 0) return "/tell ";
            teller = Math.Min(tellers.Count - 1, Math.Max(0, teller + (shift ? 1 : -1)));
            return "/tell " + tellers[teller] + " ";
        }
    }

    /// <summary>ParseChatMessageCommand: the only command the AIR client handles itself is /mscale. All others go to the server.</summary>
    public static class ChatCommands
    {
        public static bool IsLocal(string text) => text.IndexOf("/mscale", StringComparison.Ordinal) >= 0;

        /// <summary>Returns the line to show, or null when it is not understood (then nothing happens). scale is the new one, or null.</summary>
        public static string Run(string text, string current, out float? scale)
        {
            scale = null; text = text.ToLowerInvariant();
            if (text == "/mscale") return "Map Scale: " + current + " - Usage: /mscale <any decimal number from 0.5 to 5>.";
            var m = System.Text.RegularExpressions.Regex.Match(text, @"^/mscale (\d*\.*\d+)$");
            if (!m.Success) return null;
            float.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v);
            scale = Math.Min(5, Math.Max(0.5f, v));
            return "Map Scale: " + m.Groups[1].Value;
        }
    }
}
