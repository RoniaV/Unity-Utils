using UnityEngine;

namespace ToolTemplates.Menus
{
    /// <summary>Exposes a component command and a field context action.</summary>
    public class Marker : MonoBehaviour
    {
        [ContextMenuItem("Use Object Name", nameof(UseObjectName))]
        [SerializeField] string label;


        [ContextMenu("Print Label")]
        private void PrintLabel()
        {
            Debug.Log(label, this);
        }

        private void UseObjectName()
        {
            label = name;
        }
    }
}
