using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Windows
{
    /// <summary>Opens a floating utility with a small anchored popup.</summary>
    public class SelectionUtility : EditorWindow
    {
        [MenuItem("Tools/Templates/Selection Utility")]
        private static void Open()
        {
            GetWindow<SelectionUtility>(true, "Selection Utility");
        }

        void OnGUI()
        {
            Rect button = EditorGUILayout.GetControlRect();

            if (GUI.Button(button, "Selection Details"))
                PopupWindow.Show(button, new SelectionPopup());
        }
    }

    /// <summary>Shows a transient summary without changing the selection.</summary>
    public class SelectionPopup : PopupWindowContent
    {
        public override Vector2 GetWindowSize()
        {
            return new Vector2(220f, 54f);
        }

        public override void OnGUI(Rect rect)
        {
            GUILayout.Label($"Objects: {Selection.objects.Length}");
            GUILayout.Label(Selection.activeObject != null ? Selection.activeObject.name : "None");
        }
    }
}
