using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Creates a GameObject with children as one undoable action and starts renaming it in the Hierarchy.</summary>
    public static class GameObjectCreator
    {
        public static void Create(MenuCommand command, string name, params string[] children)
        {
            Create(command, name, root =>
            {
                foreach (string child in children)
                    AddChild(child, root);
            });
        }

        public static void Create(MenuCommand command, string name, Action<GameObject> build)
        {
            GameObject root = new GameObject(name);

            // The object goes to the open scene (or Prefab stage), below the clicked object if there is one
            StageUtility.PlaceGameObjectInCurrentStage(root);
            GameObjectUtility.SetParentAndAlign(root, command.context as GameObject);

            build(root);

            // Registered after building it, so Undo removes the root with all its children
            Undo.RegisterCreatedObjectUndo(root, "Create " + name);
            Selection.activeGameObject = root;
            EditorApplication.delayCall += StartRename;
        }

        public static GameObject AddChild(string name, GameObject parent, bool isUI = false)
        {
            GameObject child = isUI ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
            child.transform.SetParent(parent.transform, false);

            // UI children fill their parent
            if (isUI)
            {
                RectTransform rect = (RectTransform)child.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            return child;
        }

        private static void StartRename()
        {
            EditorWindow window = EditorWindow.focusedWindow;

            if (window == null || !window.GetType().Name.Contains("Hierarchy"))
                return;

            // Unity has no public API to start a rename in the Hierarchy, so the rename key is sent to the window
            KeyCode key = Application.platform == RuntimePlatform.OSXEditor ? KeyCode.Return : KeyCode.F2;
            window.SendEvent(new Event { type = EventType.KeyDown, keyCode = key });
        }
    }
}
