using UnityEditor;
using UnityEngine;

/// <summary>Template that processes the selected assets: it sets the maximum size of the selected textures.</summary>
public static class BatchProcessTemplate
{
    private const int MaxSize = 512;


    [MenuItem("Assets/Templates/Set Max Texture Size")]
    private static void SetMaxTextureSize()
    {
        Texture2D[] textures = Selection.GetFiltered<Texture2D>(SelectionMode.Assets);

        // Groups the imports so Unity refreshes only once at the end
        AssetDatabase.StartAssetEditing();

        try
        {
            for (int i = 0; i < textures.Length; i++)
            {
                string path = AssetDatabase.GetAssetPath(textures[i]);
                EditorUtility.DisplayProgressBar("Processing textures", path, (float)i / textures.Length);

                if (AssetImporter.GetAtPath(path) is TextureImporter importer)
                {
                    importer.maxTextureSize = MaxSize;
                    importer.SaveAndReimport();
                }
            }
        }
        finally
        {
            // Always runs, even if there is an error, so the progress bar does not stay open
            AssetDatabase.StopAssetEditing();
            EditorUtility.ClearProgressBar();
        }
    }

    // The command is only enabled if there is a texture selected
    [MenuItem("Assets/Templates/Set Max Texture Size", true)]
    private static bool ValidateSetMaxTextureSize()
    {
        return Selection.GetFiltered<Texture2D>(SelectionMode.Assets).Length > 0;
    }
}
