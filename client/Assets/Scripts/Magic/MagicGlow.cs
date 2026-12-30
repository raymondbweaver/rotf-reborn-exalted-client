using UnityEngine;

namespace RotfReborn.Magic
{
    /// <summary>Bloom: what is brighter than white shines onto its surroundings. Sits on the world's camera while the magic look is on.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class MagicGlow : MonoBehaviour
    {
        public float Strength = 0.5f; public bool Busy; // Busy: something magic is on the screen
        private Material material; private readonly RenderTexture[] steps = new RenderTexture[6];
        private static readonly int glowId = Shader.PropertyToID("_Glow"), strengthId = Shader.PropertyToID("_Strength");

        private void OnRenderImage(RenderTexture from, RenderTexture to)
        {
            if (material == null) material = new Material(Resources.Load<Shader>("MagicBloom")) { hideFlags = HideFlags.HideAndDontSave };
            if (!Busy || Strength <= 0) { material.SetFloat(strengthId, 0); material.SetTexture(glowId, Texture2D.blackTexture); Graphics.Blit(from, to, material, 3); return; }
            int w = from.width / 2, h = from.height / 2, n = 0; Texture last = from;
            for (; n < steps.Length && h >= 8 && w >= 8; n++, w /= 2, h /= 2)
            {
                steps[n] = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.RGB111110Float, RenderTextureReadWrite.Linear); steps[n].filterMode = FilterMode.Bilinear; steps[n].wrapMode = TextureWrapMode.Clamp;
                Graphics.Blit(last, steps[n], material, n == 0 ? 0 : 1); last = steps[n];
            }
            for (int i = n - 1; i > 0; i--) Graphics.Blit(steps[i], steps[i - 1], material, 2);
            material.SetTexture(glowId, n > 0 ? steps[0] : (Texture)Texture2D.blackTexture); material.SetFloat(strengthId, Strength / Mathf.Max(1, n)); Graphics.Blit(from, to, material, 3);
            for (int i = 0; i < n; i++) { RenderTexture.ReleaseTemporary(steps[i]); steps[i] = null; }
        }
        private void OnDestroy() { if (material != null) Destroy(material); }
    }
}
