using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine.UIElements;

namespace ToolTemplates.SceneTools
{
    /// <summary>Adds a framing command to a movable Scene view panel.</summary>
    [Overlay(typeof(SceneView), "Scene Frame")]
    public class SceneFrameOverlay : Overlay
    {
        public override VisualElement CreatePanelContent()
        {
            return new Button(() => (containerWindow as SceneView)?.FrameSelected()) { text = "Frame Selection" };
        }
    }
}
