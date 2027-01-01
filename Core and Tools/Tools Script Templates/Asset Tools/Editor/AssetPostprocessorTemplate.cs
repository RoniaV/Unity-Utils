using UnityEditor;
using UnityEngine;

/// <summary>Template that changes the import settings of the textures in a Sprites folder when they are imported.</summary>
public class AssetPostprocessorTemplate : AssetPostprocessor
{
    // Called by Unity before a texture is imported. assetPath and assetImporter belong to that texture
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/Sprites/"))
            return;

        // Only the first time it is imported, so the settings changed by hand are not overwritten
        if (!assetImporter.importSettingsMissing)
            return;

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
