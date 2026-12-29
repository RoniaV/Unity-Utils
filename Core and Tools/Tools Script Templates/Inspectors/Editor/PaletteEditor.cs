using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace ToolTemplates.Inspectors
{
    /// <summary>Edits a palette as a reorderable list and previews its swatches.</summary>
    [CustomEditor(typeof(Palette))]
    public class PaletteEditor : Editor
    {
        private SerializedProperty colors;
        private ReorderableList list;


        void OnEnable()
        {
            colors = serializedObject.FindProperty("colors");
            list = new ReorderableList(serializedObject, colors, true, true, true, true);
            list.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Swatches");
            list.drawElementCallback = (rect, index, active, focused) =>
            {
                rect.y += 1f;
                rect.height = EditorGUIUtility.singleLineHeight;
                EditorGUI.PropertyField(rect, colors.GetArrayElementAtIndex(index), GUIContent.none);
            };
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            list.DoLayoutList();
            serializedObject.ApplyModifiedProperties();
        }

        public override bool HasPreviewGUI()
        {
            return true;
        }

        public override void OnPreviewGUI(Rect rect, GUIStyle background)
        {
            float width = rect.width / Mathf.Max(1, colors.arraySize);

            for (int i = 0; i < colors.arraySize; i++)
                EditorGUI.DrawRect(new Rect(rect.x + width * i, rect.y, width, rect.height), colors.GetArrayElementAtIndex(i).colorValue);
        }
    }
}
