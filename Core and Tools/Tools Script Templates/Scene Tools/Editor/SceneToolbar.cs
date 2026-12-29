using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEngine.UIElements;

namespace ToolTemplates.SceneTools
{
    /// <summary>Combines two toolbar elements in a Scene overlay.</summary>
    [Overlay(typeof(SceneView), "Selection Toolbar")]
    public class SceneToolbar : ToolbarOverlay
    {
        public SceneToolbar() : base(FrameButton.Id, PivotToggle.Id) { }
    }

    /// <summary>Frames the selection in the Scene view that owns this toolbar.</summary>
    [EditorToolbarElement(Id, typeof(SceneView))]
    public class FrameButton : EditorToolbarButton, IAccessContainerWindow
    {
        public const string Id = "Tool Templates/Frame";
        public EditorWindow containerWindow { get; set; }


        public FrameButton()
        {
            text = "Frame";
            clicked += () => (containerWindow as SceneView)?.FrameSelected();
        }
    }

    /// <summary>Changes the shared transform handle mode for the active selection.</summary>
    [EditorToolbarElement(Id, typeof(SceneView))]
    public class PivotToggle : EditorToolbarToggle
    {
        public const string Id = "Tool Templates/Pivot";


        public PivotToggle()
        {
            text = "Pivot";
            SetValueWithoutNotify(Tools.pivotMode == PivotMode.Pivot);
            this.RegisterValueChangedCallback(change =>
            {
                Tools.pivotMode = change.newValue ? PivotMode.Pivot : PivotMode.Center;
                SceneView.RepaintAll();
            });
        }
    }
}
