using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Assets
{
    /// <summary>Validates prefab hierarchies and writes edited copies of selected prefab assets.</summary>
    public static class PrefabBatch
    {
        private const string Menu = "Assets/Template Actions/";


        [MenuItem(Menu + "Validate Selected Prefabs")]
        private static void Validate()
        {
            foreach (string path in GetPaths())
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                int missing = 0;

                foreach (Transform child in prefab.GetComponentsInChildren<Transform>(true))
                    missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject);

                Debug.Log($"{path} has {missing} missing scripts.", prefab);
            }
        }

        [MenuItem(Menu + "Copy Prefabs With Centered Visuals")]
        private static void Process()
        {
            List<string> paths = GetPaths();

            if (paths.Count == 0 || !EditorUtility.DisplayDialog("Create prefab copies",
                $"Center the direct Visuals child in copies of up to {paths.Count} prefabs?", "Create Copies", "Cancel"))
                return;

            try
            {
                for (int i = 0; i < paths.Count; i++)
                {
                    if (EditorUtility.DisplayCancelableProgressBar("Copy prefabs", paths[i], (float)i / paths.Count))
                        break;

                    Copy(paths[i]);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static List<string> GetPaths()
        {
            List<string> paths = new List<string>();

            foreach (string guid in Selection.assetGUIDs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (path.StartsWith("Assets/") && path.EndsWith(".prefab"))
                    paths.Add(path);
            }

            return paths;
        }

        private static void Copy(string path)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            try
            {
                Transform visuals = root.transform.Find("Visuals");

                if (visuals == null)
                {
                    Debug.LogWarning($"Skipped {path}. No Visuals child.");
                    return;
                }

                visuals.localPosition = Vector3.zero;
                string output = Path.ChangeExtension(path, null) + " Centered.prefab";
                string unique = AssetDatabase.GenerateUniqueAssetPath(output);
                PrefabUtility.SaveAsPrefabAsset(root, unique, out bool success);

                if (!success)
                    Debug.LogError($"Could not write {unique}.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
