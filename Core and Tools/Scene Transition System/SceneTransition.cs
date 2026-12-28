using UnityEngine;

/// <summary>Asset that points to an animation state of the transition Animator, so transitions can be picked in the inspector.</summary>
[CreateAssetMenu(fileName = "SceneTransition", menuName = "Scriptable Objects/Scene Transition")]
public class SceneTransition : ScriptableObject
{
    [field: Tooltip("Name of the state in the transition Animator.")]
    [field: SerializeField] public string stateName { get; private set; } = "FadeOut";
}
