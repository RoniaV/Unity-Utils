using UnityEditor;
using UnityEngine;

namespace ToolTemplates.SceneTools
{
    /// <summary>Draws a path and lets the user move each point in world space.</summary>
    [CustomEditor(typeof(EditablePath))]
    public class EditablePathEditor : Editor
    {
        void OnSceneGUI()
        {
            EditablePath path = (EditablePath)target;

            for (int i = 0; i < path.Points.Count; i++)
            {
                Vector3 point = path.transform.TransformPoint(path.Points[i]);

                if (i > 0 || path.Closed)
                {
                    int previous = i == 0 ? path.Points.Count - 1 : i - 1;
                    Handles.DrawLine(path.transform.TransformPoint(path.Points[previous]), point);
                }

                Handles.Label(point + Vector3.up * HandleUtility.GetHandleSize(point) * 0.2f, i.ToString());

                if (UnityEditor.EditorTools.ToolManager.activeToolType == typeof(PathPen))
                    continue;

                EditorGUI.BeginChangeCheck();
                Vector3 next = Handles.PositionHandle(point, path.transform.rotation);

                if (!EditorGUI.EndChangeCheck())
                    continue;

                Undo.RecordObject(path, "Move path point");
                path.Points[i] = path.transform.InverseTransformPoint(next);
                PrefabUtility.RecordPrefabInstancePropertyModifications(path);
            }
        }
    }
}
