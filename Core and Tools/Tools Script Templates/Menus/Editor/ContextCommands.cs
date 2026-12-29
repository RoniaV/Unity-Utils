using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Menus
{
    /// <summary>Places commands in the Project, Hierarchy and component menus.</summary>
    public static class ContextCommands
    {
        [MenuItem("Assets/Templates/Copy Asset Path")]
        private static void CopyPath()
        {
            EditorGUIUtility.systemCopyBuffer = AssetDatabase.GetAssetPath(Selection.activeObject);
        }

        [MenuItem("Assets/Templates/Copy Asset Path", true)]
        private static bool CanCopyPath()
        {
            return EditorUtility.IsPersistent(Selection.activeObject);
        }

        [MenuItem("Assets/Create/Templates/Note")]
        private static void CreateNote()
        {
            ProjectWindowUtil.CreateAssetWithContent("Note.txt", "New note");
        }

        [MenuItem("GameObject/Templates/Marker", false, 10)]
        private static void CreateMarker(MenuCommand command)
        {
            GameObject marker = new GameObject("Marker", typeof(Marker));
            GameObjectUtility.SetParentAndAlign(marker, command.context as GameObject);
            Undo.RegisterCreatedObjectUndo(marker, "Create marker");
            Selection.activeGameObject = marker;
        }

        [MenuItem("CONTEXT/Transform/Templates/Copy World Position")]
        private static void CopyPosition(MenuCommand command)
        {
            Transform target = (Transform)command.context;
            EditorGUIUtility.systemCopyBuffer = target.position.ToString("F4");
        }
    }
}
