using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Workflow
{
    /// <summary>Stores project defaults separately from per-user and per-session options.</summary>
    [FilePath("ProjectSettings/ToolTemplateSettings.asset", FilePathAttribute.Location.ProjectFolder)]
    public class WorkflowSettings : ScriptableSingleton<WorkflowSettings>
    {
        public const string WatchKey = "ToolTemplates.Workflow.Watch";
        public const string PersonalKey = "ToolTemplates.Workflow.ShowTime";

        public string Label => label;

        [SerializeField] string label = "Workflow";


        [SettingsProvider]
        private static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/Tool Templates", SettingsScope.Project)
            {
                label = "Tool Templates",
                guiHandler = search => instance.Draw()
            };
        }

        private void Draw()
        {
            EditorGUI.BeginChangeCheck();
            label = EditorGUILayout.DelayedTextField("Project log prefix", label);

            if (EditorGUI.EndChangeCheck())
                Save(true);

            bool time = EditorPrefs.GetBool(PersonalKey, true);
            bool showTime = EditorGUILayout.Toggle("Include time for me", time);

            if (showTime != time)
                EditorPrefs.SetBool(PersonalKey, showTime);

            bool enabled = SessionState.GetBool(WatchKey, false);
            bool watch = EditorGUILayout.Toggle("Watch this session", enabled);

            if (watch != enabled)
            {
                SessionState.SetBool(WatchKey, watch);
                WorkflowEvents.SetEnabled(watch);
            }
        }
    }
}
