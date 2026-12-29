using UnityEditor;

namespace ToolTemplates.Inspectors
{
    /// <summary>Draws the target's serialized fields and shows the size of a multi-selection.</summary>
    [CustomEditor(typeof(RangeExample)), CanEditMultipleObjects]
    public class RangeExampleEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "m_Script");
            serializedObject.ApplyModifiedProperties();

            if (targets.Length > 1)
                EditorGUILayout.HelpBox($"Editing {targets.Length} objects.", MessageType.Info);
        }
    }
}
