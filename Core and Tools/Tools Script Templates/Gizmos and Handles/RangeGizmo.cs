using UnityEngine;

namespace ToolTemplates.Drawing
{
    /// <summary>Shows a world-space radius and the object's forward direction when selected.</summary>
    public class RangeGizmo : MonoBehaviour
    {
        [SerializeField, Min(0f)] float radius = 3f;
        [SerializeField] Color color = Color.cyan;


        void OnDrawGizmosSelected()
        {
            Color previous = Gizmos.color;
            Gizmos.color = color;
            Gizmos.DrawWireSphere(transform.position, radius);
            Gizmos.DrawRay(transform.position, transform.forward * radius);
            Gizmos.color = previous;
        }
    }
}
