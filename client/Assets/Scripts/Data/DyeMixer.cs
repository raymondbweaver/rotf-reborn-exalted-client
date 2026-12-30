namespace RotfReborn.Data
{
    /// <summary>
    /// TextureRedrawer.retexture with its Pixel Bender shader: the picture 5 times as large, where the mask's red is set showing the first
    /// dye darkened by the red, else where its green is set the second dye darkened by the green. Cloth repeats from the top left corner.
    /// </summary>
    public static class DyeMixer
    {
        public const int Scale = 5;

        /// <summary>A cloth cell or one plain colour. Picture null: the dye changes nothing.</summary>
        public struct Cloth { public Pixels Picture; public int X, Y, W, H; }

        /// <summary>A Tex1 or Tex2 id (TextureRedrawer.getTexture): the top byte 1 is a colour, 4, 5, 9 and 10 a cell of that textile sheet.</summary>
        public static Cloth Find(Sheets sheets, int id)
        {
            if (id == 0) return default;
            int kind = id < 0 ? 0 : id >> 24, low = id & 0xFFFFFF; // the dye removers' -1 counts as kind 0
            if (kind == 4 || kind == 5 || kind == 9 || kind == 10)
            {
                var s = sheets.Find("textile" + kind + "x" + kind);
                return s != null && s.Cell(low, out int x, out int y) ? new Cloth { Picture = s.Picture, X = x, Y = y, W = s.CellW, H = s.CellH } : default;
            }
            var one = new Pixels(1, 1); // any other kind shows the AIR client's last plain colour, white at first
            one.P[0] = kind == 1 ? 0xFF000000 | (uint)(low & 0xFF) << 16 | (uint)(low & 0xFF00) | (uint)(low >> 16 & 0xFF) : 0xFFFFFFFF;
            return new Cloth { Picture = one, W = 1, H = 1 };
        }

        /// <summary>The part w x h of picture at x, y through the mask at mx, my, drawn into to at tx, ty (Scale times as large).</summary>
        public static void Draw(Pixels picture, int x, int y, int w, int h, Pixels mask, int mx, int my, Cloth c1, Cloth c2, Pixels to, int tx, int ty)
        {
            for (int j = 0; j < h * Scale; j++)
                for (int i = 0; i < w * Scale; i++)
                {
                    uint src = picture.At(x + i / Scale, y + j / Scale), m = mask.At(mx + i / Scale, my + j / Scale), c = src;
                    if (m >> 24 != 0)
                    {
                        uint red = m & 255, green = m >> 8 & 255;
                        // a pixel the mask covers is always opaque, black when the mask has neither red nor green
                        if (red > 0) c = c1.Picture == null ? src : Shade(c1, i, j, red);
                        else if (green > 0) c = c2.Picture == null ? src : Shade(c2, i, j, green);
                        else c = 0xFF000000;
                    }
                    to.P[(ty + j) * to.W + tx + i] = c;
                }
        }

        private static uint Shade(in Cloth c, int i, int j, uint by)
        {
            uint p = c.Picture.P[(c.Y + j % c.H) * c.Picture.W + c.X + i % c.W];
            return 0xFF000000 | ((p >> 16 & 255) * by / 255) << 16 | ((p >> 8 & 255) * by / 255) << 8 | (p & 255) * by / 255;
        }
    }
}
