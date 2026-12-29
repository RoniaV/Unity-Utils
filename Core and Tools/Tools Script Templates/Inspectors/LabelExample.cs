using UnityEngine;

namespace ToolTemplates.Inspectors
{
    /// <summary>Provides a field for a bound UI Toolkit inspector.</summary>
    public class LabelExample : MonoBehaviour
    {
        public string Caption => caption;

        [SerializeField] string caption = "Hello";
    }
}
