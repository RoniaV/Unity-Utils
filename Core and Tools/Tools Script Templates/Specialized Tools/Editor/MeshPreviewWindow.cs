using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Specialized
{
    /// <summary>Renders a selected mesh without instantiating the prefab in the user's scene.</summary>
    public class MeshPreviewWindow : EditorWindow
    {
        [SerializeField] GameObject prefab;
        [SerializeField] float yaw;

        private PreviewRenderUtility preview;


        [MenuItem("Tools/Templates/Mesh Preview")]
        private static void Open()
        {
            GetWindow<MeshPreviewWindow>("Mesh Preview");
        }

        void OnEnable()
        {
            preview = new PreviewRenderUtility();
            preview.camera.fieldOfView = 30f;
            preview.lights[0].intensity = 1.2f;
            preview.lights[0].transform.rotation = Quaternion.Euler(35f, 40f, 0f);
            preview.lights[1].intensity = 0.6f;
        }

        void OnGUI()
        {
            prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", prefab, typeof(GameObject), false);
            yaw = EditorGUILayout.Slider("Yaw", yaw, -180f, 180f);
            MeshFilter filter = prefab != null ? prefab.GetComponentInChildren<MeshFilter>(true) : null;

            if (filter == null || filter.sharedMesh == null || !filter.TryGetComponent(out MeshRenderer renderer))
            {
                EditorGUILayout.HelpBox("Choose a prefab with a MeshFilter and MeshRenderer.", MessageType.Info);
                return;
            }

            Rect rect = GUILayoutUtility.GetRect(64f, 64f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            if (Event.current.type != EventType.Repaint || rect.width < 1f || rect.height < 1f)
                return;

            Mesh mesh = filter.sharedMesh;
            Quaternion rotation = Quaternion.Euler(15f, yaw, 0f);
            Matrix4x4 matrix = Matrix4x4.TRS(rotation * -mesh.bounds.center, rotation, Vector3.one);
            float radius = Mathf.Max(0.01f, mesh.bounds.extents.magnitude);
            float distance = radius * 4.5f * Mathf.Max(1f, rect.height / rect.width);
            preview.camera.transform.position = Vector3.back * distance;
            preview.camera.transform.rotation = Quaternion.identity;
            preview.camera.nearClipPlane = radius * 0.05f;
            preview.camera.farClipPlane = distance + radius * 2f;
            preview.BeginPreview(rect, GUIStyle.none);
            Material[] materials = renderer.sharedMaterials;

            for (int i = 0; i < Mathf.Min(materials.Length, mesh.subMeshCount); i++)
            {
                if (materials[i] != null)
                    preview.DrawMesh(mesh, matrix, materials[i], i);
            }

            preview.Render(true);
            GUI.DrawTexture(rect, preview.EndPreview(), ScaleMode.StretchToFill, false);
        }

        void OnDisable()
        {
            preview?.Cleanup();
            preview = null;
        }
    }
}
