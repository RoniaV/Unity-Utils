using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using UnityEngine.Rendering;

namespace ToolTemplates.Drawing
{
    /// <summary>Edits local dimensions in Scene and annotates the distance in world units.</summary>
    [CustomEditor(typeof(GizmoGallery))]
    public class GizmoGalleryEditor : Editor
    {
        private readonly BoxBoundsHandle bounds = new BoxBoundsHandle();


        void OnSceneGUI()
        {
            GizmoGallery gallery = (GizmoGallery)target;

            if (gallery.Mode == GizmoGallery.Example.Distance)
                DrawDistance(gallery.transform.position, gallery.End);

            serializedObject.Update();

            using (new Handles.DrawingScope(Color.yellow, gallery.transform.localToWorldMatrix))
            {
                switch (gallery.Mode)
                {
                    case GizmoGallery.Example.DetectionRange:
                        EditorGUI.BeginChangeCheck();
                        float radius = Handles.RadiusHandle(Quaternion.identity, Vector3.zero, gallery.Radius);

                        if (EditorGUI.EndChangeCheck())
                            serializedObject.FindProperty("radius").floatValue = radius;
                        break;
                    case GizmoGallery.Example.Bounds:
                        DrawBounds();
                        break;
                    case GizmoGallery.Example.Bezier:
                        DrawPoint("controlA");
                        DrawPoint("controlB");
                        DrawPoint("end");
                        break;
                    case GizmoGallery.Example.Distance:
                        DrawPoint("end");
                        break;
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawBounds()
        {
            SerializedProperty center = serializedObject.FindProperty("boundsCenter");
            SerializedProperty size = serializedObject.FindProperty("boundsSize");
            bounds.center = center.vector3Value;
            bounds.size = size.vector3Value;
            EditorGUI.BeginChangeCheck();
            bounds.DrawHandle();

            if (!EditorGUI.EndChangeCheck())
                return;

            center.vector3Value = bounds.center;
            size.vector3Value = bounds.size;
        }

        private void DrawPoint(string name)
        {
            SerializedProperty point = serializedObject.FindProperty(name);
            EditorGUI.BeginChangeCheck();
            Vector3 position = Handles.PositionHandle(point.vector3Value, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
                point.vector3Value = position;
        }

        private static void DrawDistance(Vector3 origin, Vector3 end)
        {
            CompareFunction depth = Handles.zTest;

            try
            {
                Handles.zTest = CompareFunction.LessEqual;
                Handles.DrawWireDisc(end, Vector3.up, HandleUtility.GetHandleSize(end) * 0.1f);
                Handles.Label((origin + end) * 0.5f, $"{Vector3.Distance(origin, end):0.00} units");
            }
            finally
            {
                Handles.zTest = depth;
            }
        }

        [DrawGizmo(GizmoType.Selected)]
        private static void DrawCenter(GizmoGallery gallery, GizmoType type)
        {
            Color previous = Gizmos.color;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(gallery.transform.position, 0.05f);
            Gizmos.color = previous;
        }
    }
}
