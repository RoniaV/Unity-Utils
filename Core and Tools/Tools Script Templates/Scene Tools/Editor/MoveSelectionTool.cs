using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace ToolTemplates.SceneTools
{
    /// <summary>Moves the active scene transform with a world space handle.</summary>
    [EditorTool("Move Selection")]
    public class MoveSelectionTool : EditorTool
    {
        public override GUIContent toolbarIcon => new GUIContent("Move", "Move Selection");

        public override void OnToolGUI(EditorWindow window)
        {
            Transform selected = Selection.activeTransform;

            if (!(window is SceneView) || selected == null || EditorUtility.IsPersistent(selected))
                return;

            EditorGUI.BeginChangeCheck();
            Vector3 position = Handles.PositionHandle(selected.position, Quaternion.identity);

            if (!EditorGUI.EndChangeCheck())
                return;

            Undo.RecordObject(selected, "Move Selection");
            selected.position = position;
            PrefabUtility.RecordPrefabInstancePropertyModifications(selected);
        }
    }
}
