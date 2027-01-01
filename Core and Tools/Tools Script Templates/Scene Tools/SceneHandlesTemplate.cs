using UnityEngine;

/// <summary>Component with a point that can be moved with a handle in the Scene view. See SceneHandlesTemplateEditor.</summary>
public class SceneHandlesTemplate : MonoBehaviour
{
    [field: SerializeField] public Vector3 Point { get; set; } = Vector3.forward;
    [field: SerializeField, Min(0f)] public float Radius { get; private set; } = 1f;
}
