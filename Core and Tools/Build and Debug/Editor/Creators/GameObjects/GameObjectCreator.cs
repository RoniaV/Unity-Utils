using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityUtils.Creators
{
    /// <summary>Builds or groups scene objects as a single undoable operation.</summary>
    public static class GameObjectCreator
    {
        private static bool groupPending;


        public static void Create(MenuCommand command, string name, params string[] children)
        {
            Build(command, name, root =>
            {
                foreach (string child in children)
                    Add(child, root.transform, root.scene);
            });
        }

        public static void CreateRig(MenuCommand command)
        {
            Build(command, "Camera Rig", root =>
            {
                GameObject pivot = Add("Pivot", root.transform, root.scene);
                GameObject camera = Add("Camera", pivot.transform, root.scene);
                Undo.AddComponent<Camera>(camera);
                camera.transform.localPosition = Vector3.back * 5f;
            });
        }

        public static void CreateScreen(MenuCommand command)
        {
            Build(command, "UI Screen", root =>
            {
                if (root.GetComponentInParent<Canvas>(true) == null)
                {
                    Canvas canvas = Undo.AddComponent<Canvas>(root);
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                }

                foreach (string name in new[] { "Background", "Content", "Overlay" })
                    Add(name, root.transform, root.scene, true);
            }, true);
        }

        public static bool CanGroup(Transform[] targets, bool visual)
        {
            if (targets.Length == 0 || (visual && targets.Length != 1) || targets[0] == null)
                return false;

            foreach (Transform target in targets)
            {
                if (target == null || target is RectTransform || EditorUtility.IsPersistent(target))
                    return false;

                if (target.parent != targets[0].parent || target.gameObject.scene != targets[0].gameObject.scene)
                    return false;

                if (PrefabUtility.IsPartOfNonAssetPrefabInstance(target) && !PrefabUtility.IsOutermostPrefabInstanceRoot(target.gameObject))
                    return false;

                var stage = PrefabStageUtility.GetPrefabStage(target.gameObject);

                if (stage != null && stage.prefabContentsRoot == target.gameObject)
                    return false;
            }

            return true;
        }

        public static void ScheduleGroup(bool visual)
        {
            // A context menu can dispatch once per selected GameObject.
            if (groupPending)
                return;

            Transform[] targets = Selection.transforms;
            groupPending = true;
            EditorApplication.delayCall += () =>
            {
                groupPending = false;

                if (CanGroup(targets, visual))
                    Group(targets, visual);
            };
        }

        private static void Group(Transform[] targets, bool visual)
        {
            Array.Sort(targets, (a, b) => a.GetSiblingIndex().CompareTo(b.GetSiblingIndex()));
            Transform first = targets[0];
            string name = visual ? first.name : "Group";
            int index = first.GetSiblingIndex();
            Vector3 center = Vector3.zero;

            foreach (Transform target in targets)
                center += target.localPosition;

            center /= targets.Length;
            int group = Begin("Create " + name);
            GameObject root = Add(name, first.parent, first.gameObject.scene);
            root.layer = first.gameObject.layer;
            root.transform.localPosition = center;
            root.transform.localRotation = visual ? first.localRotation : Quaternion.identity;
            root.transform.SetSiblingIndex(index);

            foreach (Transform target in targets)
            {
                Vector3 position = target.localPosition;
                Quaternion rotation = target.localRotation;
                Vector3 scale = target.localScale;
                Undo.SetTransformParent(target, root.transform, "Group objects");
                Undo.RecordObject(target, "Restore local transform");

                // Rebuild local values exactly, even below a rotated, non-uniformly scaled parent.
                target.localPosition = visual ? Vector3.zero : position - center;
                target.localRotation = visual ? Quaternion.identity : rotation;
                target.localScale = scale;

                if (visual)
                {
                    Undo.RecordObject(target.gameObject, "Rename visual");
                    target.name = "Visuals";
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target.gameObject);
                }

                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            }

            Finish(root, group);
        }

        private static void Build(MenuCommand command, string name, Action<GameObject> populate, bool ui = false)
        {
            GameObject context = command.context as GameObject;
            Transform parent = context != null ? context.transform : null;
            Scene scene = context != null ? context.scene : SceneManager.GetActiveScene();
            var stage = PrefabStageUtility.GetCurrentPrefabStage();

            if (parent == null && stage != null)
            {
                parent = stage.prefabContentsRoot.transform;
                scene = stage.scene;
            }

            int group = Begin("Create " + name);
            GameObject root = Add(name, parent, scene, ui);
            populate(root);
            Finish(root, group);
        }

        private static GameObject Add(string name, Transform parent, Scene scene, bool ui = false)
        {
            GameObject item = ui ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
            Undo.RegisterCreatedObjectUndo(item, "Create " + name);

            if (item.scene != scene)
                Undo.MoveGameObjectToScene(item, scene, "Move to target scene");

            if (parent != null)
            {
                Undo.SetTransformParent(item.transform, parent, "Set parent");
                item.layer = parent.gameObject.layer;
            }

            Undo.RegisterCompleteObjectUndo(item.transform, "Align " + name);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
            item.transform.localScale = Vector3.one;

            if (item.transform is RectTransform rect)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            return item;
        }

        private static int Begin(string name)
        {
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(name);
            return Undo.GetCurrentGroup();
        }

        private static void Finish(GameObject root, int group)
        {
            Undo.CollapseUndoOperations(group);
            Selection.activeGameObject = root;
            EditorApplication.RepaintHierarchyWindow();
            EditorApplication.delayCall += () => BeginRename(root);
        }

        private static void BeginRename(GameObject root)
        {
            if (root == null || Selection.activeGameObject != root || EditorGUIUtility.editingTextField)
                return;

            EditorWindow window = EditorWindow.focusedWindow;

            // Limit the fallback shortcut to the Hierarchy that still owns the selection.
            if (window == null || !window.GetType().Name.Contains("Hierarchy"))
                return;

            KeyCode key = Application.platform == RuntimePlatform.OSXEditor ? KeyCode.Return : KeyCode.F2;
            window.SendEvent(new Event { type = EventType.KeyDown, keyCode = key });
        }
    }
}
