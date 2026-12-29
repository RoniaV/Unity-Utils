using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Inspectors
{
    /// <summary>Hides the field and its vertical spacing unless the condition is true or mixed.</summary>
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return IsVisible(property) ? EditorGUI.GetPropertyHeight(property, label, true) : -EditorGUIUtility.standardVerticalSpacing;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsVisible(property))
                EditorGUI.PropertyField(position, property, label, true);
        }

        private bool IsVisible(SerializedProperty property)
        {
            string path = property.propertyPath;
            string parent = path.Substring(0, path.LastIndexOf('.') + 1);
            string name = ((ShowIfAttribute)attribute).Condition;
            SerializedProperty condition = property.serializedObject.FindProperty(parent + name);

            return condition == null || condition.propertyType != SerializedPropertyType.Boolean ||
                   condition.hasMultipleDifferentValues || condition.boolValue;
        }
    }

    /// <summary>Draws a separator without taking over the property's own drawer.</summary>
    [CustomPropertyDrawer(typeof(SeparatorAttribute))]
    public class SeparatorDrawer : DecoratorDrawer
    {
        public override float GetHeight()
        {
            return 12f;
        }

        public override void OnGUI(Rect position)
        {
            position.y += 5f;
            position.height = 1f;
            EditorGUI.DrawRect(position, Color.gray);
        }
    }
}
