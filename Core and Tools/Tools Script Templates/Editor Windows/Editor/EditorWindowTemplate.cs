using UnityEditor;
using UnityEngine;

/// <summary>Template for an editor window drawn with IMGUI.</summary>
public class EditorWindowTemplate : EditorWindow
{
    // Serialized fields keep their value when scripts are recompiled
    [SerializeField] string message = "Hello";
    [SerializeField] bool showAdvanced;

    private Vector2 scrollPosition;


    // Window opened or code recompiled: subscribe to events and load data here
    void OnEnable()
    {
        Selection.selectionChanged += Repaint;
    }

    void OnDisable()
    {
        Selection.selectionChanged -= Repaint;
    }

    // Called every time the window is drawn. Everything is drawn here, again and again
    void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);
        message = EditorGUILayout.TextField("Message", message);

        showAdvanced = EditorGUILayout.Foldout(showAdvanced, "Advanced");

        if (showAdvanced)
            EditorGUILayout.HelpBox($"{Selection.objects.Length} objects selected.", MessageType.Info);

        EditorGUILayout.Space();

        if (GUILayout.Button("Run"))
            Run();

        EditorGUILayout.EndScrollView();
    }

    [MenuItem("Window/Templates/Editor Window")]
    private static void Open()
    {
        EditorWindowTemplate window = GetWindow<EditorWindowTemplate>("Editor Window Template");
        window.minSize = new Vector2(300f, 200f);
    }

    private void Run()
    {
        Debug.Log(message);
    }
}
