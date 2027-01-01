using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine.UIElements;

/// <summary>Template for an overlay: a panel that floats over the Scene view. It is shown from the overlay menu (the ` key).</summary>
[Overlay(typeof(SceneView), "overlay-template", "Overlay Template", true)]
public class OverlayTemplate : Overlay
{
    // Builds the content of the panel with UI Toolkit
    public override VisualElement CreatePanelContent()
    {
        VisualElement root = new VisualElement();

        Label label = new Label("Selected objects: 0");
        Button button = new Button(() => label.text = $"Selected objects: {Selection.objects.Length}") { text = "Count" };

        root.Add(label);
        root.Add(button);

        return root;
    }
}
