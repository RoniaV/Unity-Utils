using System;
using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Resolves the inspected type before generating a custom inspector or property drawer.</summary>
    public class ScriptTargetWindow : EditorWindow
    {
        [SerializeField] MonoScript script;
        [SerializeField] bool drawer;


        public static void Open(bool drawer)
        {
            ScriptTargetWindow window = GetWindow<ScriptTargetWindow>(true, "Choose Target");
            window.drawer = drawer;
            window.script = Selection.activeObject as MonoScript;
            window.minSize = new Vector2(365f, 130f);
        }

        void OnGUI()
        {
            script = (MonoScript)EditorGUILayout.ObjectField("Target script", script, typeof(MonoScript), false);
            Type type = script != null ? script.GetClass() : null;

            if (type == null || !type.IsVisible || type.IsGenericType || !IsSupported(type))
            {
                string hint = drawer ? "a public PropertyAttribute or serializable data class" : "a public MonoBehaviour or ScriptableObject";
                EditorGUILayout.HelpBox($"Choose a script defining {hint}. The type and file names must match.", MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField(type.FullName);

            if (GUILayout.Button("Name Script"))
            {
                bool isDrawer = drawer;
                Close();
                ScriptCreator.StartCreation(isDrawer ? "PropertyDrawer" : "CustomInspector",
                    type.Name + (isDrawer ? "Drawer" : "Editor"), true, type);
            }
        }

        private bool IsSupported(Type type)
        {
            if (drawer)
                return typeof(PropertyAttribute).IsAssignableFrom(type) ||
                       (!typeof(UnityEngine.Object).IsAssignableFrom(type) && type.IsDefined(typeof(SerializableAttribute), false));

            return typeof(MonoBehaviour).IsAssignableFrom(type) || typeof(ScriptableObject).IsAssignableFrom(type);
        }
    }
}
