using System;
using UnityEditor;
using UnityEditor.EditorTools;

namespace ToolTemplates.SceneTools
{
    /// <summary>Substitutes a custom Move tool while this context is active.</summary>
    [EditorToolContext("Selection Editing")]
    public class PathContext : EditorToolContext
    {
        public override void OnToolGUI(EditorWindow window)
        {
            if (window is SceneView && Selection.activeTransform != null)
                Handles.Label(Selection.activeTransform.position, "Selection Editing");
        }

        protected override Type GetEditorToolType(Tool tool)
        {
            return tool == Tool.Move ? typeof(MoveSelectionTool) : null;
        }
    }
}
