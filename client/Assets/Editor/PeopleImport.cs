using UnityEditor;
using UnityEngine;

/// <summary>Skin, brows and lashes hold numbers against a mean: no gamma, no resizing, and all of one kind so that they stack.</summary>
public sealed class PeopleImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.Contains("World3D/People/")) return; var t = (TextureImporter)assetImporter; t.sRGBTexture = false; t.alphaIsTransparency = false; t.mipmapEnabled = true; t.maxTextureSize = 2048; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = assetPath.Contains("cloth") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; t.filterMode = FilterMode.Trilinear; t.mipMapsPreserveCoverage = assetPath.Contains("card") || assetPath.Contains("hair"); t.alphaTestReferenceValue = 0.4f;
        t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Standalone", overridden = true, maxTextureSize = 2048, format = assetPath.Contains("cloth") ? TextureImporterFormat.RGBA32 : TextureImporterFormat.BC7 });
    }
}
