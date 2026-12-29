using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace ToolTemplates.Inspectors
{
    /// <summary>Uses the inspector's automatic binding to edit and preview a caption.</summary>
    [CustomEditor(typeof(LabelExample)), CanEditMultipleObjects]
    public class LabelExampleEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            root.Add(new TextField("Caption") { bindingPath = "caption" });
            root.Add(new Label { bindingPath = "caption" });
            return root;
        }
    }
}
