using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Defines the relative paths to create inside one feature folder.</summary>
    [CreateAssetMenu(fileName = "FolderStructure", menuName = "Folders/Folder Structure Preset", order = 88)]
    public class FolderStructure : ScriptableObject
    {
        [field: SerializeField] public string DefaultName { get; private set; } = "New Feature";
        [field: Tooltip("One path per entry. Use / for nested folders, for example Visuals/Materials.")]
        [field: SerializeField] public string[] Paths { get; private set; } = new[] { "Scripts", "Prefabs", "Visuals/Materials" };
    }
}
