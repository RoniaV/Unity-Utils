using System.Collections.Generic;
using UnityEngine;

namespace ToolTemplates.SceneTools
{
    /// <summary>Stores local path points so the path follows its transform.</summary>
    public class EditablePath : MonoBehaviour
    {
        [field: SerializeField] public List<Vector3> Points { get; private set; } = new List<Vector3>();
        [field: SerializeField] public bool Closed { get; private set; }
    }
}
