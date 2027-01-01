using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

/// <summary>Template for a tool that is chosen in the Scene view toolbar, like Move or Rotate. This one moves a Transform.</summary>
// Replace Transform with the component that should show the tool
[EditorTool("Editor Tool Template", typeof(Transform))]
public class EditorToolTemplate : EditorTool
{
    public override void OnToolGUI(EditorWindow window)
    {
        // The tool also receives the other windows that can have tools
        if (!(window is SceneView))
            return;

        Transform selected = (Transform)target;

        EditorGUI.BeginChangeCheck();
        Vector3 position = Handles.PositionHandle(selected.position, Quaternion.identity);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(selected, "Move With Tool");
            selected.position = position;
        }
    }
}
