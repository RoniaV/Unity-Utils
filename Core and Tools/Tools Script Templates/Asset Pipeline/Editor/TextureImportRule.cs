using UnityEditor;

namespace ToolTemplates.Assets
{
    /// <summary>Disables mipmaps for textures in a dedicated opt-in folder.</summary>
    public class TextureImportRule : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/TextureImportRule/"))
                return;

            TextureImporter importer = (TextureImporter)assetImporter;
            importer.mipmapEnabled = false;
        }
    }
}
