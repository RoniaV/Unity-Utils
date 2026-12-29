using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace ToolTemplates.SceneTools
{
    /// <summary>Adds points on a local ground plane or selects a scene object with Shift-click.</summary>
    [EditorTool("Draw Path", typeof(EditablePath))]
    public class PathPen : EditorTool
    {
        public override GUIContent toolbarIcon => new GUIContent("Pen", "Draw Path");

        public override void OnToolGUI(EditorWindow window)
        {
            if (!(window is SceneView view) || !(target is EditablePath path))
                return;

            Event current = Event.current;

            if (current.alt || current.button != 0)
                return;

            int id = GUIUtility.GetControlID(FocusType.Passive);

            if (current.type == EventType.Layout)
                HandleUtility.AddDefaultControl(id);

            Ray ray = HandleUtility.GUIPointToWorldRay(current.mousePosition);
            Plane plane = new Plane(path.transform.up, path.transform.position);

            if (!plane.Raycast(ray, out float distance))
                return;

            Vector3 point = ray.GetPoint(distance);

            if (current.type == EventType.MouseMove)
                view.Repaint();

            if (current.type == EventType.Repaint)
                Handles.DrawWireDisc(point, plane.normal, HandleUtility.GetHandleSize(point) * 0.1f);

            if (current.type != EventType.MouseDown || HandleUtility.nearestControl != id)
                return;

            if (current.shift)
                Selection.activeGameObject = HandleUtility.PickGameObject(current.mousePosition, false);
            else
            {
                Undo.RecordObject(path, "Add path point");
                path.Points.Add(path.transform.InverseTransformPoint(point));
                PrefabUtility.RecordPrefabInstancePropertyModifications(path);
            }

            current.Use();
        }
    }
}
