using UnityEngine;

namespace RotfReborn.Social
{
    /// <summary>What the social panels draw with beyond Ui: rank stars, emotes, a line.</summary>
    internal static class Draw
    {
        public const uint White = 0xFFFFFF, Grey = 0xB3B3B3, Dark = 0x363636, Over = 0xFFDC85, Disabled = 0x7F7F7F;
        private const int StarShape = 0x50C1;

        /// <summary>One unit of the AIR client's real stage (menus and tooltips live there, unscaled) in the current units.</summary>
        public static float NativeScale => Ui.Native / Ui.Scale;

        /// <summary>FameUtil.numStarsToImage: a 12 x 12 star in the colour of the rank.</summary>
        public static void Star(float x, float y, int stars, float alpha = 1) => Ui.Shape(StarShape, x, y, 12, 12, StarPoints, StarColor(stars), alpha);
        private static readonly float[] StarPoints = { 0, 4.55f, 4.1f, 3.95f, 6, 0, 7.85f, 3.95f, 12, 4.55f, 9, 7.65f, 9.7f, 12, 6, 9.9f, 2.25f, 12, 3, 7.65f };

        public static uint StarColor(int stars)
        {
            int n = GameApp.Context.Get<IGameData>()?.Classes.Count ?? 14;
            return stars < n ? 0x8A98DEu : stars < n * 2 ? 0x314DDBu : stars < n * 3 ? 0xC1272Du : stars < n * 4 ? 0xF7931Eu : stars < n * 5 ? 0xFFFF00u : White;
        }

        /// <summary>A picture with a black line about it.</summary>
        public static void Picture(SpriteRef s, Rect r)
        {
            if (!Ui.Repaint || !s.Valid) return; if (Ui.Modern) { Ui.Picture(s, r); return; }
            Color old = GUI.color; float d = 1 / Ui.Scale * Mathf.Max(1, Mathf.Round(Ui.Scale));
            GUI.color = new Color(0, 0, 0, old.a);
            for (int i = 0; i < 8; i++) GUI.DrawTextureWithTexCoords(new Rect(r.x + Around[i, 0] * d, r.y + Around[i, 1] * d, r.width, r.height), s.Texture, s.Uv);
            GUI.color = old; GUI.DrawTextureWithTexCoords(r, s.Texture, s.Uv);
        }
        private static readonly int[,] Around = { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 }, { -1, -1 }, { 1, -1 }, { -1, 1 }, { 1, 1 } };

        /// <summary>LineBreakDesign: a 2 high line with a diamond at each end.</summary>
        public static void LineBreak(float x, float y, float width, uint color)
        {
            if (Ui.Modern) { Ui.Hair(x, y, width); return; }
            Ui.Fill(new Rect(x, y - 1, width, 2), color);
            Ui.Shape(StarShape + 1, x - 4, y - 4, 8, 8, Diamond, color); Ui.Shape(StarShape + 1, x + width - 4, y - 4, 8, 8, Diamond, color);
        }
        private static readonly float[] Diamond = { 4, 0, 8, 4, 4, 8, 0, 4 };
    }
}
