using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ToolTemplates.Placement
{
    /// <summary>Draws a static mesh preview without running any scripts on the prefab.</summary>
    public static class PlacementToolSceneGUI
    {
        public static void Draw(SceneView view, PlacementToolWindow window)
        {
            PlacementToolSettings settings = window.Settings;

            if (!window.Recording || !PlacementTool.IsReady(settings) || EditorApplication.isPlayingOrWillChangePlaymode ||
                PrefabStageUtility.GetCurrentPrefabStage() != null || SceneView.currentDrawingSceneView != SceneView.lastActiveSceneView)
                return;

            Event current = Event.current;

            if (current.alt)
                return;

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
            {
                window.StopPlacement();
                current.Use();
                return;
            }

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.R)
            {
                window.Rotate();
                current.Use();
            }

            if (current.type == EventType.MouseMove)
                view.Repaint();

            int control = GUIUtility.GetControlID(FocusType.Passive);

            if (current.type == EventType.Layout)
                HandleUtility.AddDefaultControl(control);

            Ray ray = HandleUtility.GUIPointToWorldRay(current.mousePosition);

            if (!PlacementTool.TryGetPose(settings, ray, window.Yaw, out Pose pose, out var scene))
                return;

            if (current.type == EventType.Repaint)
                Preview(settings.Prefab, pose, view.camera);

            if (current.type == EventType.MouseDown && current.button == 0 && HandleUtility.nearestControl == control)
            {
                PlacementTool.Place(settings.Prefab, pose, scene);
                current.Use();
            }
        }

        private static void Preview(GameObject prefab, Pose pose, Camera camera)
        {
            Matrix4x4 root = Matrix4x4.TRS(pose.position, pose.rotation, prefab.transform.localScale);
            Matrix4x4 inverse = prefab.transform.worldToLocalMatrix;

            foreach (MeshFilter filter in prefab.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh == null || !filter.TryGetComponent(out MeshRenderer renderer) || !renderer.enabled)
                    continue;

                Matrix4x4 matrix = root * inverse * filter.transform.localToWorldMatrix;
                using (new Handles.DrawingScope(Color.cyan, matrix))
                    Handles.DrawWireCube(filter.sharedMesh.bounds.center, filter.sharedMesh.bounds.size);

                Material[] materials = renderer.sharedMaterials;

                for (int i = 0; i < Mathf.Min(materials.Length, filter.sharedMesh.subMeshCount); i++)
                {
                    if (materials[i] != null)
                        Graphics.DrawMesh(filter.sharedMesh, matrix, materials[i], 0, camera, i);
                }
            }

            Handles.DrawWireDisc(pose.position, pose.up, HandleUtility.GetHandleSize(pose.position) * 0.4f);
            Handles.ArrowHandleCap(0, pose.position, pose.rotation, HandleUtility.GetHandleSize(pose.position), EventType.Repaint);
        }
    }
}
