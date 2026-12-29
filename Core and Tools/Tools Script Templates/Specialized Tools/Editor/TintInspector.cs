using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Specialized
{
    /// <summary>Draws the example shader's controls in a custom material inspector.</summary>
    public class TintInspector : ShaderGUI
    {
        public override void OnGUI(MaterialEditor editor, MaterialProperty[] properties)
        {
            EditorGUILayout.LabelField("Surface", EditorStyles.boldLabel);
            editor.ShaderProperty(FindProperty("_Tint", properties), "Tint");
            editor.ShaderProperty(FindProperty("_Strength", properties), "Strength");
            editor.RenderQueueField();
        }
    }

    /// <summary>Constrains a float to a normalized range while preserving mixed values.</summary>
    public class TemplateStrengthDrawer : MaterialPropertyDrawer
    {
        public override void OnGUI(Rect position, MaterialProperty property, string label, MaterialEditor editor)
        {
            bool previous = EditorGUI.showMixedValue;
            EditorGUI.showMixedValue = property.hasMixedValue;
            EditorGUI.BeginChangeCheck();
            float value = EditorGUI.Slider(position, label, property.floatValue, 0f, 1f);

            if (EditorGUI.EndChangeCheck())
                property.floatValue = value;

            EditorGUI.showMixedValue = previous;
        }
    }
}
