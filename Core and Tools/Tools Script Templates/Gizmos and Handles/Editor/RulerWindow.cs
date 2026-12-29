using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Drawing
{
    /// <summary>Measures between two editable world positions while the window is open.</summary>
    public class RulerWindow : EditorWindow
    {
        [SerializeField] Vector3 start;
        [SerializeField] Vector3 end = Vector3.right * 3f;


        [MenuItem("Tools/Templates/Scene Ruler")]
        private static void Open()
        {
            GetWindow<RulerWindow>("Scene Ruler");
        }

        void OnEnable()
        {
            SceneView.duringSceneGui += DrawRuler;
            Undo.undoRedoPerformed += Refresh;
            SceneView.RepaintAll();
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            Vector3 from = EditorGUILayout.Vector3Field("From", start);
            Vector3 to = EditorGUILayout.Vector3Field("To", end);

            if (EditorGUI.EndChangeCheck())
                Move(from, to);

            EditorGUILayout.LabelField("Distance", Vector3.Distance(start, end).ToString("0.00"));

            using (new EditorGUI.DisabledScope(Selection.activeTransform == null))
            {
                if (GUILayout.Button("Start At Selection"))
                    Move(Selection.activeTransform.position, end);
            }
        }

        void OnDisable()
        {
            SceneView.duringSceneGui -= DrawRuler;
            Undo.undoRedoPerformed -= Refresh;
            SceneView.RepaintAll();
        }

        private void DrawRuler(SceneView view)
        {
            EditorGUI.BeginChangeCheck();
            Vector3 from = Handles.PositionHandle(start, Quaternion.identity);
            Vector3 to = Handles.PositionHandle(end, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
                Move(from, to);

            using (new Handles.DrawingScope(Color.cyan))
            {
                Handles.DrawDottedLine(start, end, 4f);
                Handles.Label((start + end) * 0.5f, $"{Vector3.Distance(start, end):0.00} units");
            }
        }

        private void Move(Vector3 from, Vector3 to)
        {
            Undo.RecordObject(this, "Move ruler");
            start = from;
            end = to;
            Refresh();
        }

        private void Refresh()
        {
            Repaint();
            SceneView.RepaintAll();
        }
    }
}
