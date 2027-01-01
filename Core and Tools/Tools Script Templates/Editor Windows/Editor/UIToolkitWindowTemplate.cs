using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Template for an editor window built with UI Toolkit, using only C#.</summary>
public class UIToolkitWindowTemplate : EditorWindow
{
    // Called when the window is created. The window is built once, not drawn every frame like in IMGUI
    public void CreateGUI()
    {
        // Every window has a root element, and elements can contain other elements
        VisualElement root = rootVisualElement;

        Label title = new Label("UI Toolkit Window");
        TextField messageField = new TextField("Message") { value = "Hello" };
        Button button = new Button(() => Debug.Log(messageField.value)) { text = "Run" };

        root.Add(title);
        root.Add(messageField);
        root.Add(button);
    }

    [MenuItem("Window/Templates/UI Toolkit Window")]
    private static void Open()
    {
        GetWindow<UIToolkitWindowTemplate>("UI Toolkit Window Template");
    }
}
