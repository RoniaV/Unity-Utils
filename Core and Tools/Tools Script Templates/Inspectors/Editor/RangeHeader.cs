using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Inspectors
{
    /// <summary>Adds actions only to RangeExample headers without replacing another inspector.</summary>
    [InitializeOnLoad]
    public static class RangeHeader
    {
        static RangeHeader()
        {
            Editor.finishedDefaultHeaderGUI += DrawActions;
        }

        private static void DrawActions(Editor editor)
        {
            if (!(editor.target is RangeExample))
                return;

            foreach (MethodInfo method in typeof(RangeExample).GetMethods(BindingFlags.Instance | BindingFlags.Public))
            {
                ButtonAttribute button = method.GetCustomAttribute<ButtonAttribute>();

                if (button == null || method.GetParameters().Length != 0 || !GUILayout.Button(button.Label))
                    continue;

                Undo.RecordObjects(editor.targets, button.Label);

                foreach (Object item in editor.targets)
                {
                    method.Invoke(item, null);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item);
                }
            }
        }
    }
}
