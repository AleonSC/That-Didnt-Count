using UnityEditor;
using UnityEngine;

/// <summary>How Unity should read the pictures of Accident Prone (Assets/Resources/AccidentProne), so that nothing has to be set by hand.</summary>
public class ProneImport : AssetPostprocessor
{
    // Raise this after changing anything below: Unity then imports the files again.
    public override uint GetVersion() => 1;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/AccidentProne/")) return;
        var t = (TextureImporter)assetImporter;
        bool flat = assetPath.Contains("/Hud/") || assetPath.Contains("/Menu");
        t.textureType = TextureImporterType.Default;
        t.maxTextureSize = 4096;
        t.npotScale = TextureImporterNPOTScale.None;
        t.wrapMode = TextureWrapMode.Clamp;
        t.textureCompression = TextureImporterCompression.CompressedHQ;
        t.mipmapEnabled = false; // the pieces go where they belong dot for dot
        t.filterMode = FilterMode.Bilinear;
        if (flat) { t.alphaIsTransparency = true; return; }
        t.sRGBTexture = false; // the shaders work with the numbers as they are
        t.alphaSource = TextureImporterAlphaSource.None;
    }
}
