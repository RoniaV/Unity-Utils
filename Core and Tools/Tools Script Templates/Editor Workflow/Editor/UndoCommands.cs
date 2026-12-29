using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Workflow
{
    /// <summary>Groups creation, parenting, transform edits and removal into one history entry.</summary>
    public static class UndoCommands
    {
        [MenuItem("Tools/Templates/Add Or Remove Test Marker")]
        private static void Toggle()
        {
            Transform parent = Selection.activeTransform;

            if (parent == null || EditorUtility.IsPersistent(parent))
                return;

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            string action = "Toggle test marker";
            Undo.SetCurrentGroupName(action);
            Transform child = parent.Find("Template Marker");

            if (child == null)
            {
                GameObject marker = new GameObject("Template Marker");
                Undo.RegisterCreatedObjectUndo(marker, action);

                if (marker.scene != parent.gameObject.scene)
                    Undo.MoveGameObjectToScene(marker, parent.gameObject.scene, action);

                Undo.SetTransformParent(marker.transform, parent, action);
                Undo.RecordObject(marker.transform, action);
                marker.transform.localPosition = Vector3.up;
            }
            else if (EditorUtility.DisplayDialog("Remove marker", "Remove Template Marker and all of its children?", "Remove", "Cancel"))
                Undo.DestroyObjectImmediate(child.gameObject);

            Undo.CollapseUndoOperations(group);
        }
    }
}
