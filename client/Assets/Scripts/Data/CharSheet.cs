using System;

namespace RotfReborn.Data
{
    /// <summary>
    /// A sheet of animated characters (AnimatedChars.add) with every frame the AIR client makes of it drawn out on one picture: left is
    /// right mirrored, an attack's second frame is three cells wide with its reach in the last one. So a frame is one rectangle, never flipped.
    /// </summary>
    public sealed class CharSheet
    {
        public const int Right = 0, Left = 1, Down = 2, Up = 3;
        public const int Stand = 0, Walk = 1, Attack = 2;

        public struct Frame { public int X, Y, W, H; }

        public readonly int Count, CellW, CellH, FirstDir;
        /// <summary>The frames, and the dye masks in the same places (null when the sheet has none).</summary>
        public readonly Pixels Picture, Mask;
        /// <summary>Every distinct frame; Find gives places in it.</summary>
        public readonly Frame[] Frames;
        /// <summary>Per character: whether its block has a mask at all (the mask sheet can be shorter).</summary>
        public readonly bool[] HasMask;
        // per character, direction and action: the first and second frame, -1 for none (24 per character)
        private readonly int[] table;

        // SEC_TO_DIRS: for each eighth of the circle the directions to try, the first the character has wins
        private static readonly int[] Tries = { Left, Up, Down, Up, Left, Down, Up, Right, Down, Right, Up, Down, Right, Down, Down, Down, Right, Right, Down, Left, Left, Left, Down, Down };

        /// <summary>w x h is one frame, blockW x blockH one character's part of the sheet, firstDir the way its first row faces (Right or Down).</summary>
        public CharSheet(Pixels sheet, Pixels mask, int w, int h, int blockW, int blockH, int firstDir)
        {
            CellW = w; CellH = h; FirstDir = firstDir;
            int across = sheet.W / blockW, down = sheet.H / blockH, perRow = blockW / w, images = perRow * (blockH / h);
            Count = across * down; table = new int[Count * 24]; HasMask = new bool[Count];
            for (int i = 0; i < table.Length; i++) table[i] = -1;
            int maskCount = mask == null ? 0 : mask.W / blockW * (mask.H / blockH), maskAcross = mask == null ? 1 : Math.Max(1, mask.W / blockW);

            // Which row of images serves each direction; -1 for none
            var first = new[] { -1, -1, -1, -1 };
            if (firstDir == Right) { first[Right] = first[Left] = 0; if (images >= 14) first[Down] = 7; if (images >= 21) first[Up] = 14; }
            else { first[Down] = 0; if (images >= 14) first[Right] = first[Left] = 7; if (images >= 21) first[Up] = 14; }
            int dirs = 0; foreach (int f in first) if (f >= 0) dirs++;

            // Per direction one line of stand, walk 1, walk 2, attack 1 and the wide attack 2, a clear pixel between frames
            int lineW = 7 * w + 5, lineH = h + 1, blocks = Count * dirs;
            int columns = Math.Max(1, (int)Math.Ceiling(Math.Sqrt((double)blocks * lineH / lineW)));
            int lines = Math.Max(1, (blocks + columns - 1) / columns); // a sheet smaller than one character has none
            Picture = new Pixels(columns * lineW, lines * lineH); if (mask != null) Mask = new Pixels(Picture.W, Picture.H);
            Frames = new Frame[blocks * 5];

            int block = 0;
            for (int c = 0; c < Count; c++)
            {
                int cx = c % across * blockW, cy = c / across * blockH, mx = c % maskAcross * blockW, my = c / maskAcross * blockH;
                bool masked = HasMask[c] = c < maskCount;
                for (int dir = 0; dir < 4; dir++)
                {
                    if (first[dir] < 0) continue;
                    int slot = block * 5, x0 = block % columns * lineW, y0 = block / columns * lineH; block++;
                    for (int i = 0; i < 5; i++) Frames[slot + i] = new Frame { X = x0 + i * (w + 1), Y = y0, W = i == 4 ? 3 * w : w, H = h };
                    bool mirror = dir == Left, turns = dir == Down || dir == Up;

                    void Draw(int image, int to, int at = 0, int turn = 0)
                    {
                        int ix = (first[dir] + image) % perRow * w, iy = (first[dir] + image) / perRow * h; var f = Frames[slot + to];
                        if (turn == 0 && mirror) { turn = w; at = f.W - w - at; } // a wide frame is mirrored as a whole
                        Picture.Copy(sheet, cx + ix, cy + iy, w, h, f.X + at, f.Y, turn);
                        if (masked) Mask.Copy(mask, mx + ix, my + iy, w, h, f.X + at, f.Y, turn);
                    }
                    bool Empty(int image) => sheet.Clear(cx + (first[dir] + image) % perRow * w, cy + (first[dir] + image) / perRow * h, w, h);

                    // AnimatedChar.loadDir. Image 3 of a row is never shown.
                    Draw(0, 0); Draw(1, 1);
                    int walk2 = slot + 2;
                    if (!Empty(2)) Draw(2, 2);
                    else if (turns) Draw(1, 2, 0, Math.Min(7, w)); // the AIR client turns only 7 columns over, whatever the width
                    else walk2 = slot;
                    int attack1 = Empty(4) ? -1 : slot + 3, attack2 = Empty(5) ? -1 : slot + 4;
                    if (attack1 >= 0) Draw(4, 3);
                    if (attack2 >= 0)
                    {
                        if (Empty(6)) { Frames[slot + 4].W = w; Draw(5, 4); }
                        else { Draw(5, 4, w); Draw(6, 4, 2 * w); }
                    }
                    int t = c * 24 + dir * 6;
                    table[t] = slot; table[t + 2] = (slot + 1); table[t + 3] = walk2;
                    if (attack1 < 0 && attack2 < 0) { table[t + 4] = table[t + 2]; table[t + 5] = table[t + 3]; }
                    else { table[t + 4] = (attack1 >= 0 ? attack1 : attack2); table[t + 5] = (attack1 >= 0 ? attack2 : -1); }
                }
            }
        }

        /// <summary>AnimatedChar.imageFromAngle: the place in Frames for an angle on screen (radians, clockwise from right), or -1.</summary>
        public int Find(int index, double angle, int action, double phase)
        {
            if (index < 0 || index >= Count) return -1;
            // boundToPI, then the eighth of the circle
            angle -= Math.Floor((angle + Math.PI) / (2 * Math.PI)) * 2 * Math.PI;
            int eighth = (int)(angle / (Math.PI / 4) + 4) & 7;
            for (int i = 0; i < 3; i++)
            {
                int t = index * 24 + Tries[eighth * 3 + i] * 6;
                if (table[t] < 0) continue;
                t += action * 2;
                int n = table[t + 1] < 0 ? 1 : 2;
                return table[t + (int)(Math.Max(0, Math.Min(0.99999, phase)) * n)];
            }
            return -1;
        }

        /// <summary>AnimatedChar.imageFromDir: the same for one direction, or -1 when the character has no such row.</summary>
        public int FindDir(int index, int dir, int action, double phase)
        {
            if (index < 0 || index >= Count) return -1;
            int t = index * 24 + dir * 6; if (table[t] < 0) return -1;
            t += action * 2;
            return table[t + (int)(Math.Max(0, Math.Min(0.99999, phase)) * (table[t + 1] < 0 ? 1 : 2))];
        }
    }
}
