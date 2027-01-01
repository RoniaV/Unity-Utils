using UnityEditor;
using UnityEngine;

/// <summary>Draws handles in the Scene view for SceneHandlesTemplate. It only runs while the object is selected.</summary>
[CustomEditor(typeof(SceneHandlesTemplate))]
public class SceneHandlesTemplateEditor : Editor
{
    // Called every time the Scene view is drawn
    void OnSceneGUI()
    {
        SceneHandlesTemplate template = (SceneHandlesTemplate)target;

        // The point is saved in local space, but handles work in world space
        Vector3 worldPoint = template.transform.TransformPoint(template.Point);

        EditorGUI.BeginChangeCheck();
        Vector3 newWorldPoint = Handles.PositionHandle(worldPoint, Quaternion.identity);

        // The value is only changed if the handle was moved
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(template, "Move Point");
            template.Point = template.transform.InverseTransformPoint(newWorldPoint);
        }

        Handles.color = Color.yellow;
        Handles.DrawWireDisc(worldPoint, Vector3.up, template.Radius);
        Handles.Label(worldPoint, "Point");
    }
}
