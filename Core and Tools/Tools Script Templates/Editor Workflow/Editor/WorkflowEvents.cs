using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToolTemplates.Workflow
{
    /// <summary>Tracks scenes, play transitions and selection counts only when the user opts in.</summary>
    [InitializeOnLoad]
    public static class WorkflowEvents
    {
        private static double nextCheck;
        private static int previousCount = -1;


        static WorkflowEvents()
        {
            SetEnabled(SessionState.GetBool(WorkflowSettings.WatchKey, false));
        }

        public static void SetEnabled(bool enabled)
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayState;
            EditorSceneManager.sceneOpened -= OnOpened;
            EditorSceneManager.sceneSaved -= OnSaved;
            EditorSceneManager.sceneClosed -= OnClosed;

            if (!enabled)
                return;

            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayState;
            EditorSceneManager.sceneOpened += OnOpened;
            EditorSceneManager.sceneSaved += OnSaved;
            EditorSceneManager.sceneClosed += OnClosed;
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup < nextCheck)
                return;

            nextCheck = EditorApplication.timeSinceStartup + 0.5;
            int count = Selection.objects.Length;

            if (previousCount == count)
                return;

            previousCount = count;
            Log($"Selected objects: {count}");
        }

        private static void OnPlayState(PlayModeStateChange state)
        {
            Log(state.ToString());
        }

        private static void OnOpened(Scene scene, OpenSceneMode mode)
        {
            Log($"Opened {scene.path} ({mode})");
        }

        private static void OnSaved(Scene scene)
        {
            Log($"Saved {scene.path}");
        }

        private static void OnClosed(Scene scene)
        {
            Log($"Closed {scene.name}");
        }

        private static void Log(string message)
        {
            string time = EditorPrefs.GetBool(WorkflowSettings.PersonalKey, true) ? DateTime.Now.ToString("HH:mm:ss ") : "";
            Debug.Log($"{time}{WorkflowSettings.instance.Label} | {message}");
        }
    }
}
