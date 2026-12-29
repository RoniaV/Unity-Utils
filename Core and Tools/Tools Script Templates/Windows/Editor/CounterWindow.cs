using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToolTemplates.Windows
{
    /// <summary>Rebuilds a small UI Toolkit counter after each script reload.</summary>
    public class CounterWindow : EditorWindow
    {
        [SerializeField] int count;


        [MenuItem("Tools/Counter Window")]
        private static void Open()
        {
            GetWindow<CounterWindow>("Counter Window");
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            Label label = new Label(count.ToString());
            rootVisualElement.Add(label);
            rootVisualElement.Add(new Button(() => label.text = (++count).ToString()) { text = "Add One" });
        }
    }
}
