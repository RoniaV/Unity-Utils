using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToolTemplates.Placement
{
    /// <summary>Solves placement on a collider or the ground plane and creates connected instances.</summary>
    public static class PlacementTool
    {
        public static bool IsReady(PlacementToolSettings settings)
        {
            return settings != null && settings.Prefab != null && PrefabUtility.IsPartOfPrefabAsset(settings.Prefab) &&
                   settings.Prefab.transform.parent == null;
        }

        public static bool TryGetPose(PlacementToolSettings settings, Ray ray, float yaw, out Pose pose, out Scene scene)
        {
            scene = SceneManager.GetActiveScene();
            pose = default;
            Vector3 normal = Vector3.up;
            Vector3 point;

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, settings.Surfaces, QueryTriggerInteraction.Ignore))
            {
                point = hit.point;
                normal = hit.normal;
                scene = hit.collider.gameObject.scene;
            }
            else
            {
                Plane ground = new Plane(Vector3.up, Vector3.zero);

                if (!ground.Raycast(ray, out float distance))
                    return false;

                point = ray.GetPoint(distance);
            }

            Quaternion basis = Quaternion.FromToRotation(Vector3.up, normal);

            if (settings.Snap)
            {
                // Keep the normal coordinate so rounding cannot lift the pivot off the tangent plane.
                Vector3 local = Quaternion.Inverse(basis) * point;
                float cell = Mathf.Max(0.01f, settings.Spacing);
                local.x = Mathf.Round(local.x / cell) * cell;
                local.z = Mathf.Round(local.z / cell) * cell;
                point = basis * local;
            }

            Quaternion rotation = settings.AlignToSurface ? basis : Quaternion.identity;
            pose = new Pose(point, rotation * Quaternion.Euler(0f, yaw, 0f));
            return true;
        }

        public static void Place(GameObject prefab, Pose pose, Scene scene)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(instance, "Place prefab");
            Undo.RecordObject(instance.transform, "Set placement");
            instance.transform.SetPositionAndRotation(pose.position, pose.rotation);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        }
    }
}
