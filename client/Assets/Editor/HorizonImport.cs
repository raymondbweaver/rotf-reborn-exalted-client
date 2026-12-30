using UnityEditor;
using UnityEngine;

/// <summary>The landscapes on the horizon hold numbers, not colours: no gamma, close round the seam.</summary>
public sealed class HorizonImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.Contains("World3D/Horizon/")) return; var t = (TextureImporter)assetImporter; t.sRGBTexture = false; t.alphaIsTransparency = false; t.mipmapEnabled = true; t.maxTextureSize = 8192; t.npotScale = TextureImporterNPOTScale.None; t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; t.filterMode = FilterMode.Trilinear;
        t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Standalone", overridden = true, maxTextureSize = 8192, format = TextureImporterFormat.BC7 });
    }
}
