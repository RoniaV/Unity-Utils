using UnityEditor;
using UnityEngine;
#if UNITY_6000_5_OR_NEWER
using ObjectId = UnityEngine.EntityId;
#else
using ObjectId = System.Int32;
#endif

namespace ToolTemplates.Project
{
    /// <summary>Marks prefabs and inactive objects only while badges are enabled.</summary>
    [InitializeOnLoad]
    public static class ProjectBadges
    {
        private const string Menu = "Tools/Templates/Show Badges";
        private const string Key = "ToolTemplates.Badges";


        static ProjectBadges()
        {
            if (SessionState.GetBool(Key, false))
                Subscribe(true);
        }

        [MenuItem(Menu)]
        private static void Toggle()
        {
            bool enabled = !SessionState.GetBool(Key, false);
            SessionState.SetBool(Key, enabled);
            Subscribe(enabled);
            EditorApplication.RepaintHierarchyWindow();
            EditorApplication.RepaintProjectWindow();
        }

        [MenuItem(Menu, true)]
        private static bool Validate()
        {
            UnityEditor.Menu.SetChecked(Menu, SessionState.GetBool(Key, false));
            return true;
        }

        private static void Subscribe(bool enabled)
        {
            EditorApplication.projectWindowItemOnGUI -= DrawAsset;
#if UNITY_6000_5_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI -= DrawSceneItem;
#else
            EditorApplication.hierarchyWindowItemOnGUI -= DrawSceneItem;
#endif
            if (!enabled)
                return;

            EditorApplication.projectWindowItemOnGUI += DrawAsset;
#if UNITY_6000_5_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += DrawSceneItem;
#else
            EditorApplication.hierarchyWindowItemOnGUI += DrawSceneItem;
#endif
        }

        private static void DrawAsset(string guid, Rect rect)
        {
            if (Event.current.type == EventType.Repaint && AssetDatabase.GUIDToAssetPath(guid).EndsWith(".prefab"))
                EditorGUI.LabelField(new Rect(rect.xMax - 18f, rect.y, 18f, 16f), "P", EditorStyles.miniBoldLabel);
        }

        private static void DrawSceneItem(ObjectId id, Rect rect)
        {
            if (Event.current.type != EventType.Repaint)
                return;

#if UNITY_6000_5_OR_NEWER
            GameObject item = EditorUtility.EntityIdToObject(id) as GameObject;
#else
            GameObject item = EditorUtility.InstanceIDToObject(id) as GameObject;
#endif
            if (item != null && !item.activeSelf)
                EditorGUI.DrawRect(new Rect(rect.xMax - 8f, rect.center.y - 2f, 4f, 4f), Color.yellow);
        }
    }
}
