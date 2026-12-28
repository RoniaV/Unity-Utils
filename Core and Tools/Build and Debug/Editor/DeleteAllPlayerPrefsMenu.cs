using UnityEditor;
using UnityEngine;

/// <summary>Editor menu item (Ctrl+Shift+Alt+P) that deletes all PlayerPrefs after asking for confirmation.</summary>
public static class DeleteAllPlayerPrefsMenu
{
    [MenuItem("Tools/Delete All PlayerPrefs %#&p")]
    private static void DeleteAll()
    {
        bool confirmed = EditorUtility.DisplayDialog(
            "Delete all PlayerPrefs",
            "This will permanently delete every PlayerPrefs key stored for this project.",
            "Delete",
            "Cancel");

        if (!confirmed)
            return;

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("All PlayerPrefs deleted.");
    }
}
