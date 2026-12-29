using UnityEngine;

namespace ToolTemplates.Inspectors
{
    /// <summary>Stores an ordered collection of swatches for the inspector preview.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Palette")]
    public class Palette : ScriptableObject
    {
        [SerializeField] Color[] colors = { Color.cyan, Color.yellow, Color.white };
    }
}
