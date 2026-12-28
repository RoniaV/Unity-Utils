using FMODUnity;
using UnityEngine;

/// <summary>Central list of the FMOD events of the project. Replace the examples with your own events.</summary>
public class FMODEvents : Singleton<FMODEvents>
{
    [field: Header("Music")]
    [field: SerializeField] public EventReference music { get; private set; }
    [field: Header("UI")]
    [field: SerializeField] public EventReference buttonClick { get; private set; }
    [field: SerializeField] public EventReference buttonHover { get; private set; }
    [field: Header("Gameplay")]
    [field: SerializeField] public EventReference exampleSfx { get; private set; }
}
