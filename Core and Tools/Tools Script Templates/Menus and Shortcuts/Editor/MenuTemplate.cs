using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

/// <summary>Template with the ways to add commands to the Unity menus and to assign shortcuts to them.</summary>
public static class MenuTemplate
{
    // Menu bar. The shortcut goes at the end of the path: % is Ctrl, # is Shift and & is Alt (Ctrl+Shift+D here)
    [MenuItem("Tools/Templates/Select Parent %#d")]
    private static void SelectParent()
    {
        Selection.activeGameObject = Selection.activeGameObject.transform.parent.gameObject;
    }

    // Same path with true: Unity calls this to know if the command is enabled
    [MenuItem("Tools/Templates/Select Parent %#d", true)]
    private static bool ValidateSelectParent()
    {
        return Selection.activeGameObject != null && Selection.activeGameObject.transform.parent != null;
    }

    // Project window: right click > Create > Templates
    [MenuItem("Assets/Create/Templates/Log Selected Folder")]
    private static void LogSelectedFolder()
    {
        Debug.Log(AssetDatabase.GetAssetPath(Selection.activeObject));
    }

    // Hierarchy: right click, and the GameObject menu. A priority below 50 puts it next to the Unity options
    [MenuItem("GameObject/Templates/Add Marker", false, 10)]
    private static void AddMarker(MenuCommand command)
    {
        GameObject parent = command.context as GameObject;
        GameObject marker = new GameObject("Marker");

        GameObjectUtility.SetParentAndAlign(marker, parent);
        Undo.RegisterCreatedObjectUndo(marker, "Add Marker");
        Selection.activeGameObject = marker;
    }

    // Shortcuts Manager: unlike the % # & shortcuts, the user can change it in Edit > Shortcuts
    [Shortcut("Templates/Reset Selected Transform", KeyCode.R, ShortcutModifiers.Action | ShortcutModifiers.Shift)]
    private static void ResetSelectedTransform()
    {
        foreach (Transform transform in Selection.transforms)
        {
            Undo.RecordObject(transform, "Reset Transform");
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }
    }
}
