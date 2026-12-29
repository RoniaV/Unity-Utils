using UnityEngine;

namespace ToolTemplates.Placement
{
    /// <summary>Keeps placement preferences in an editor-only asset.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Placement Settings")]
    public class PlacementToolSettings : ScriptableObject
    {
        [field: SerializeField] public GameObject Prefab { get; private set; }
        [field: SerializeField] public LayerMask Surfaces { get; private set; } = ~0;
        [field: SerializeField] public bool Snap { get; private set; } = true;
        [field: SerializeField, Min(0.01f)] public float Spacing { get; private set; } = 1f;
        [field: SerializeField] public bool AlignToSurface { get; private set; } = true;
        [field: SerializeField, Min(1f)] public float RotationStep { get; private set; } = 45f;
    }
}
