using System.IO;
using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Assets
{
    /// <summary>Creates folders, prefab copies and multi-object assets without replacing existing files.</summary>
    public static class AssetCommands
    {
        private const string Menu = "Assets/Template Actions/";


        [MenuItem(Menu + "Create Feature Folder")]
        private static void CreateFolder()
        {
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);

            if (!AssetDatabase.IsValidFolder(path))
                path = Path.GetDirectoryName(path)?.Replace('\\', '/');

            if (string.IsNullOrEmpty(path) || (path != "Assets" && !path.StartsWith("Assets/")))
                path = "Assets";

            string guid = AssetDatabase.CreateFolder(path, "New Feature");

            if (string.IsNullOrEmpty(guid))
                return;

            string folder = AssetDatabase.GUIDToAssetPath(guid);
            AssetDatabase.CreateFolder(folder, "Scripts");
            ProjectWindowUtil.ShowCreatedAsset(AssetDatabase.LoadMainAssetAtPath(folder));
        }

        [MenuItem("Tools/Templates/Save Selection As Prefab")]
        private static void SavePrefab()
        {
            GameObject source = Selection.activeGameObject;

            if (source == null || EditorUtility.IsPersistent(source))
                return;

            string path = EditorUtility.SaveFilePanelInProject("Save prefab copy", source.name, "prefab", "Choose a destination.");

            if (string.IsNullOrEmpty(path))
                return;

            GameObject copy = Object.Instantiate(source);

            try
            {
                copy.name = source.name;
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(copy, AssetDatabase.GenerateUniqueAssetPath(path));
                EditorGUIUtility.PingObject(prefab);
            }
            finally
            {
                Object.DestroyImmediate(copy);
            }
        }

        [MenuItem(Menu + "Create Palette Asset")]
        private static void CreatePalette()
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/GeneratedPalette.asset");
            Texture2D texture = new Texture2D(2, 1) { name = "Swatches" };
            texture.SetPixels(new[] { Color.cyan, Color.yellow });
            texture.Apply();
            AssetDatabase.CreateAsset(texture, path);
            Shader shader = Shader.Find("Unlit/Texture");

            if (shader != null)
            {
                Material material = new Material(shader) { name = "Preview", mainTexture = texture };
                AssetDatabase.AddObjectToAsset(material, texture);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(path);
            EditorGUIUtility.PingObject(texture);
        }
    }
}
