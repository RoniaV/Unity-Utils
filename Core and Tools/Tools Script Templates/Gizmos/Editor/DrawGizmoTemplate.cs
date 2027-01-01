using UnityEditor;
using UnityEngine;

/// <summary>Draws a gizmo for GizmosTemplate from an editor script, without adding code to the component.</summary>
public static class DrawGizmoTemplate
{
    // The method has to be static and receive the component and the GizmoType.
    // Selected: when selected. NonSelected: when not selected. Pickable: lets you select the object by clicking the gizmo
    [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected | GizmoType.Pickable)]
    private static void DrawLabel(GizmosTemplate component, GizmoType gizmoType)
    {
        Handles.Label(component.transform.position + Vector3.down * 0.3f, "Drawn by DrawGizmo");
    }
}
