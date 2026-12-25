using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Dedicated icon folder: import each PNG as a UI sprite without manual Inspector setup.
public sealed class MobileIconImporter : AssetPostprocessor
{
    private const string Folder = "Assets/Resources/MobileIcons/";

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder, StringComparison.OrdinalIgnoreCase) ||
            !assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            return;
        var settings = (TextureImporter)assetImporter;
        settings.textureType = TextureImporterType.Sprite;
        settings.spriteImportMode = SpriteImportMode.Single;
        settings.alphaIsTransparency = true;
        settings.mipmapEnabled = false;
        settings.wrapMode = TextureWrapMode.Clamp;
        settings.filterMode = FilterMode.Bilinear;
        settings.maxTextureSize = 512;
        settings.textureCompression = TextureImporterCompression.Uncompressed;
        // Normalize monochrome downloads at import time. Preserve the source PNG:
        // transparent silhouettes use their alpha; white-on-black icons use red
        // as the opacity mask. This also makes a black transparent silhouette white.
        settings.swizzleR = settings.swizzleG = settings.swizzleB = TextureImporterSwizzle.One;
        settings.swizzleA = HasTransparency(assetPath) ? TextureImporterSwizzle.A : TextureImporterSwizzle.R;
    }

    private static bool HasTransparency(string path)
    {
        var preview = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        try
        {
            if (!ImageConversion.LoadImage(preview, File.ReadAllBytes(path)))
                return true;
            foreach (Color32 pixel in preview.GetPixels32())
                if (pixel.a < 255) return true;
            return false;
        }
        finally { UnityEngine.Object.DestroyImmediate(preview); }
    }

    [MenuItem("Tools/Stealth Heist/Refresh Mobile Icons")]
    public static void RefreshIcons()
    {
        foreach (string name in new[] { "Sprint", "Crouch", "Interact", "Throw" })
        {
            string path = Folder + name + ".png";
            if (File.Exists(path))
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        Debug.Log("Mobile icon sprites refreshed. Exit and restart Play Mode to show them.");
    }
}
