using UnityEditor;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>Import settings of the UI pieces made by Tools/build_ui_kit.py.</summary>
    public sealed class UiKitImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Art/UI/Kit/")) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Default;
            t.mipmapEnabled = false;
            t.alphaIsTransparency = true;
            t.npotScale = TextureImporterNPOTScale.None;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            // Tiles repeat, plates must not bleed over their edges.
            bool tile = assetPath.Contains("stripes") || assetPath.Contains("grid") || assetPath.Contains("dots");
            t.wrapMode = tile ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        }
    }
}
