using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Creates a folder with the given subfolders after the user types its name.</summary>
    public class FolderCreator : ProjectNameAction
    {
        [SerializeField] string[] subfolders;


        public static void StartCreation(string defaultName, params string[] subfolders)
        {
            FolderCreator action = CreateInstance<FolderCreator>();
            action.subfolders = subfolders;
            action.Begin(defaultName, EditorGUIUtility.IconContent("Folder Icon").image as Texture2D);
        }

        protected override void Create(string folder, string name)
        {
            string guid = AssetDatabase.CreateFolder(folder, name);

            if (string.IsNullOrEmpty(guid))
            {
                Debug.LogWarning($"Could not create the folder {name} in {folder}.");
                return;
            }

            string rootPath = AssetDatabase.GUIDToAssetPath(guid);

            foreach (string subfolder in subfolders)
                AssetDatabase.CreateFolder(rootPath, subfolder);

            ProjectWindowUtil.ShowCreatedAsset(AssetDatabase.LoadAssetAtPath<DefaultAsset>(rootPath));
        }
    }
}
