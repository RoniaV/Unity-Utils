using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Windows
{
    /// <summary>Shows the current selection and keeps a note across script reloads.</summary>
    public class SelectionWindow : EditorWindow
    {
        [SerializeField] string note;


        [MenuItem("Tools/Selection Window")]
        private static void Open()
        {
            GetWindow<SelectionWindow>("Selection Window");
        }

        void OnSelectionChange()
        {
            Repaint();
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("Selected objects", Selection.objects.Length.ToString());
            note = EditorGUILayout.TextField("Note", note);

            using (new EditorGUI.DisabledScope(Selection.activeObject == null))
            {
                if (GUILayout.Button("Ping Selection"))
                    EditorGUIUtility.PingObject(Selection.activeObject);
            }
        }
    }
}
