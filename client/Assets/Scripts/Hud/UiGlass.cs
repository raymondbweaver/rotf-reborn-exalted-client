using UnityEngine;

namespace RotfReborn.Hud
{
    /// <summary>
    /// Keeps a small blurred copy of the world's picture for the glass panels. Sits on the world's camera, behind whatever else works on its picture, while the
    /// Modern interface shows a world.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class UiGlass : MonoBehaviour
    {
        private static UiGlass on; private static RenderTexture blurred; private static int frame = -10;
        /// <summary>This frame's copy, or null: no world is drawn.</summary>
        internal static Texture Blurred => blurred != null && frame >= Time.frameCount - 1 ? blurred : null;
        private Material material; private static readonly int step = Shader.PropertyToID("_Step");

        /// <summary>The camera that draws the world; null takes the copy away again.</summary>
        internal static void Follow(Camera world)
        {
            if (on != null && world != null && on.gameObject == world.gameObject) return;
            if (on != null) { Destroy(on); on = null; }
            if (world != null) on = world.gameObject.AddComponent<UiGlass>();
        }

        private void OnRenderImage(RenderTexture from, RenderTexture to)
        {
            if (material == null) material = new Material(Resources.Load<Shader>("UiGlass")) { hideFlags = HideFlags.HideAndDontSave };
            int w = Mathf.Max(16, from.width / 8), h = Mathf.Max(16, from.height / 8);
            if (blurred == null || blurred.width != w || blurred.height != h) { if (blurred != null) { blurred.Release(); Destroy(blurred); } blurred = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; }
            var a = RenderTexture.GetTemporary(w * 2, h * 2, 0, RenderTextureFormat.ARGB32); var b = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32); a.filterMode = b.filterMode = FilterMode.Bilinear;
            Pass(from, a, 1); Pass(a, blurred, 1); Pass(blurred, b, 1.5f); Pass(b, blurred, 2.5f); Pass(blurred, b, 2.5f); Pass(b, blurred, 3.5f);
            RenderTexture.ReleaseTemporary(a); RenderTexture.ReleaseTemporary(b); frame = Time.frameCount; Graphics.Blit(from, to);
        }
        private void Pass(Texture a, RenderTexture b, float wide) { material.SetFloat(step, wide); Graphics.Blit(a, b, material); }
        private void OnDestroy() { if (material != null) Destroy(material); }
    }
}
