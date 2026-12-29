using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Previews a folder preset and checks every path before creating anything.</summary>
    public class FolderPresetWindow : EditorWindow
    {
        [SerializeField] FolderStructure preset;

        private Vector2 scroll;


        public static void Open()
        {
            FolderPresetWindow window = GetWindow<FolderPresetWindow>(true, "Create From Preset");
            window.minSize = new Vector2(320f, 230f);

            if (Selection.activeObject is FolderStructure selected)
                window.preset = selected;
        }

        void OnGUI()
        {
            preset = (FolderStructure)EditorGUILayout.ObjectField("Folder structure", preset, typeof(FolderStructure), false);

            if (preset == null)
            {
                EditorGUILayout.HelpBox("Create a preset under Create > Folders > Folder Structure Preset. Drag it here or use the object picker.", MessageType.Info);
                return;
            }

            string error = FolderCreator.GetError(preset.DefaultName, preset.Paths);

            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Warning);
                return;
            }

            EditorGUILayout.LabelField(preset.DefaultName, EditorStyles.boldLabel);
            scroll = EditorGUILayout.BeginScrollView(scroll);

            foreach (string path in preset.Paths)
                EditorGUILayout.LabelField("    " + path);

            EditorGUILayout.EndScrollView();
            EditorGUILayout.HelpBox("Open the destination in Project, then click Name Folder.", MessageType.None);

            if (GUILayout.Button("Name Folder"))
            {
                FolderStructure structure = preset;
                Close();
                FolderCreator.StartCreation(structure.DefaultName, structure.Paths);
            }
        }
    }
}
