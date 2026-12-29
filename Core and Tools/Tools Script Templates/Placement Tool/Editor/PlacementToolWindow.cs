using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Placement
{
    /// <summary>Edits a placement preset and owns its Scene view callback.</summary>
    public class PlacementToolWindow : EditorWindow
    {
        public PlacementToolSettings Settings => settings;
        public bool Recording { get; private set; }
        public float Yaw { get; private set; }

        [SerializeField] PlacementToolSettings settings;

        private Editor settingsEditor;


        [MenuItem("Tools/Templates/Prefab Placement")]
        private static void Open()
        {
            GetWindow<PlacementToolWindow>("Prefab Placement");
        }

        void OnEnable()
        {
            SceneView.duringSceneGui += DrawScene;
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            settings = (PlacementToolSettings)EditorGUILayout.ObjectField("Settings", settings, typeof(PlacementToolSettings), false);

            if (EditorGUI.EndChangeCheck())
                StopPlacement();

            if (settings == null)
            {
                EditorGUILayout.HelpBox("Use Create > Tool Templates > Placement Settings inside an Editor folder.", MessageType.Info);
                return;
            }

            Editor.CreateCachedEditor(settings, null, ref settingsEditor);
            settingsEditor.OnInspectorGUI();
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Scene view: Click to place, R to rotate, Esc to stop. Use the normal scene outside Play Mode.", MessageType.Info);

            if (!PlacementTool.IsReady(settings))
            {
                EditorGUILayout.HelpBox("Choose the root of a prefab asset.", MessageType.Warning);
                return;
            }

            if (GUILayout.Button(Recording ? "Stop Placing" : "Start Placing"))
            {
                Recording = !Recording;
                SceneView.RepaintAll();
            }

            if (GUILayout.Button($"Rotate ({Yaw:0.#}°)"))
                Rotate();
        }

        void OnDisable()
        {
            SceneView.duringSceneGui -= DrawScene;
            Recording = false;
            DestroyImmediate(settingsEditor);
            SceneView.RepaintAll();
        }

        public void Rotate()
        {
            Yaw = Mathf.Repeat(Yaw + settings.RotationStep, 360f);
            Repaint();
            SceneView.RepaintAll();
        }

        public void StopPlacement()
        {
            Recording = false;
            Repaint();
            SceneView.RepaintAll();
        }

        private void DrawScene(SceneView view)
        {
            PlacementToolSceneGUI.Draw(view, this);
        }
    }
}
