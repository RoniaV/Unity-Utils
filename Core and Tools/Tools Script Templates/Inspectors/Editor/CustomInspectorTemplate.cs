using UnityEditor;
using UnityEngine;

/// <summary>Template for a custom Inspector. It draws AttributesTemplate with a warning and a button.</summary>
[CustomEditor(typeof(AttributesTemplate))]
public class CustomInspectorTemplate : Editor
{
    private SerializedProperty speed;


    void OnEnable()
    {
        // Properties are found by the name of the field
        speed = serializedObject.FindProperty("speed");
    }

    public override void OnInspectorGUI()
    {
        // Everything is drawn between Update and ApplyModifiedProperties, which also gives Undo and prefab overrides
        serializedObject.Update();

        EditorGUILayout.PropertyField(speed);

        if (speed.floatValue > 10f)
            EditorGUILayout.HelpBox("This speed is very high.", MessageType.Warning);

        // The rest of the fields are drawn as usual (m_Script is the script field at the top)
        DrawPropertiesExcluding(serializedObject, "m_Script", "speed");

        serializedObject.ApplyModifiedProperties();

        if (GUILayout.Button("Reset Values"))
        {
            // target is the component that is being inspected
            Undo.RecordObject(target, "Reset Values");
            ((AttributesTemplate)target).ResetValues();
        }
    }
}
