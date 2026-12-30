using System.Collections.Generic;
using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// Item and character pictures as smooth, lit icons, each worked out once on the graphics card at the size it is shown (Resources/UiIcon.shader) and kept in
    /// one texture. When that is full it starts again; at most a few are made per frame, the rest a frame later, so a window full of new ones does not hold anything up.
    /// </summary>
    internal static class UiIcons
    {
        internal struct Slot { public int X, Y, W, H, Made; }
        private const int Size = 4096, PerFrame = 48;
        private static readonly Dictionary<(Texture2D tex, int x, int y, int w, int h, int pw, int ph, int margin, Look look, uint ink, int dyed), Slot> slots = new Dictionary<(Texture2D, int, int, int, int, int, int, int, Look, uint, int), Slot>();
        private static Material material; private static int x, y, row, frame, made;
        public static RenderTexture Atlas { get; private set; }
        private static readonly int cellId = Shader.PropertyToID("_Cell"), sizeId = Shader.PropertyToID("_Size"), inkId = Shader.PropertyToID("_Ink"), wayId = Shader.PropertyToID("_Way"), lookId = Shader.PropertyToID("_Look"), sId = Shader.PropertyToID("_S"), fineId = Shader.PropertyToID("_Fine"), shapeId = Shader.PropertyToID("_Shape"), softId = Shader.PropertyToID("_Soft");

        /// <summary>The picture pw x ph pixels large with a margin around it for its shadow. False: not yet, ask again in the next frame.</summary>
        public static bool Find(SpriteRef s, int pw, int ph, int margin, Look look, uint ink, out Slot slot)
        {
            var uv = s.Uv; int tw = s.Texture.width, th = s.Texture.height, sx = Mathf.RoundToInt(uv.x * tw), sw = Mathf.Max(1, Mathf.RoundToInt(uv.width * tw)), sh = Mathf.Max(1, Mathf.RoundToInt(uv.height * th)), sy = Mathf.RoundToInt(uv.y * th);
            int hash = 0; if (s.Texture.isReadable) { var page = s.Texture.GetPixelData<Color32>(0); for (int j = sy; j < sy + sh; j++) for (int i = j * tw + sx, end = i + sw; i < end; i++) { var c = page[i]; hash = unchecked(hash * 31 + (c.r | c.g << 8 | c.b << 16 | c.a << 24)); } } // as in Ui.Redraw: dyed pages are used again
            var key = (s.Texture, sx, sy, sw, sh, pw, ph, margin, look, ink, hash);
            if (Atlas != null && !Atlas.IsCreated()) Clear(); // the graphics card forgot it
            if (slots.TryGetValue(key, out slot)) return true;
            if (frame != Time.frameCount) { frame = Time.frameCount; made = 0; } if (made++ >= PerFrame) return false;
            int w = pw + 2 * margin, h = ph + 2 * margin; if (w >= Size / 2 || h >= Size / 2) return false;
            if (Atlas == null) { Atlas = new RenderTexture(Size, Size / 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave, useMipMap = false }; Atlas.Create(); }
            if (x + w + 2 > Size) { x = 0; y += row + 2; row = 0; }
            if (y + h + 2 > Size / 2) { UiBatch.Flush(); Clear(); }
            slot = new Slot { X = x, Y = y, W = w, H = h, Made = Time.frameCount }; x += w + 2; row = Mathf.Max(row, h); float fine = s.Width > 0 && sw > s.Width && sw % s.Width == 0 ? sw / s.Width : 1; Bake(s.Texture, new Vector4(sx, sy, sw / fine, sh / fine), fine, slot, margin, look, ink, 2f * pw * fine / sw); slots[key] = slot; return true;
        }

        private static void Clear() { slots.Clear(); x = y = row = 0; }

        private static void Bake(Texture2D sheet, Vector4 cell, float fine, Slot to, int margin, Look look, uint ink, float perPixel)
        {
            if (material == null) material = new Material(Resources.Load<Shader>("UiIcon")) { hideFlags = HideFlags.HideAndDontSave };
            int w = to.W * 2, h = to.H * 2; var active = RenderTexture.active;
            RenderTexture New(int a, int b, RenderTextureFormat f) { var t = RenderTexture.GetTemporary(a, b, 0, f, RenderTextureReadWrite.Linear); t.filterMode = FilterMode.Bilinear; t.wrapMode = TextureWrapMode.Clamp; return t; }
            RenderTexture shape = New(w, h, RenderTextureFormat.ARGBHalf), one = New(w, h, RenderTextureFormat.ARGBHalf), soft = New(w, h, RenderTextureFormat.ARGBHalf), done = New(to.W, to.H, RenderTextureFormat.ARGB32);
            Color c = look == Look.Silhouette ? Ui.Rgb(0x8C97AA, .5f) : ink == 0 ? Color.clear : Ui.Rgb(ink);
            material.SetVector(cellId, cell); material.SetVector(sizeId, new Vector4(w, h, 2 * margin, 2 * margin)); material.SetVector(inkId, c); material.SetFloat(lookId, (int)look); material.SetFloat(sId, perPixel); material.SetFloat(fineId, fine);
            Graphics.Blit(sheet, shape, material, 0); material.SetVector(wayId, new Vector2(1, 0)); Graphics.Blit(shape, one, material, 1); material.SetVector(wayId, new Vector2(0, 1)); Graphics.Blit(one, soft, material, 1);
            material.SetTexture(shapeId, shape); material.SetTexture(softId, soft); Graphics.Blit(shape, done, material, 2); Graphics.CopyTexture(done, 0, 0, 0, 0, to.W, to.H, Atlas, 0, 0, to.X, to.Y);
            foreach (var t in new[] { shape, one, soft, done }) RenderTexture.ReleaseTemporary(t);
            RenderTexture.active = active;
        }
    }
}
