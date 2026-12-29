using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Stores shared settings for Item Settings.</summary>
    [CreateAssetMenu(fileName = "ItemSettings", menuName = "Scriptable Objects/Item Settings")]
    public class ItemSettings : ScriptableObject
    {
        [field: SerializeField, Min(0f)] public float Duration { get; private set; } = 1f;
    }
}
