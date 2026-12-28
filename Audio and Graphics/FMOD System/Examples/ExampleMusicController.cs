using FMODUnity;
using UnityEngine;

/// <summary>
/// Example of how to wrap MusicManager with the music rules of a specific game. It is based on the music logic of BITE:
/// one music event whose "sceneType" parameter changes the arrangement, and a heartbeat layer that only plays during gameplay.
/// This script is not needed by the system: copy it and adapt it to your own music.
/// </summary>
public class ExampleMusicController : MonoBehaviour
{
    private enum SceneType
    {
        Gameplay,
        Menu,
        Narrative
    }

    [Header("Events")]
    [SerializeField] EventReference generalMusic;
    [SerializeField] EventReference heartbeat;
    [Header("Parameter names (as written in FMOD Studio)")]
    [SerializeField] string sceneTypeParameter = "sceneType";
    [SerializeField] string intensityParameter = "intensity";


    public void PlayMenu()
    {
        SetSceneType(SceneType.Menu);
        MusicManager.I.StopLayer(heartbeat);
    }

    public void PlayGameplay()
    {
        SetSceneType(SceneType.Gameplay);
        MusicManager.I.PlayLayer(heartbeat);
    }

    public void PlayNarrative()
    {
        SetSceneType(SceneType.Narrative);
        MusicManager.I.StopLayer(heartbeat);
    }

    /// <summary>Sets the intensity from the progress of the player (0 to 1).</summary>
    public void SetProgress(int completedLevels, int totalLevels)
    {
        float intensity = (float)completedLevels / totalLevels;

        MusicManager.I.SetGlobalParameter(intensityParameter, intensity);
        MusicManager.I.SetParameter(intensityParameter, intensity);
    }

    // PlayMusic does nothing if the music is already playing, so only the parameter changes between scenes
    private void SetSceneType(SceneType sceneType)
    {
        MusicManager.I.PlayMusic(generalMusic);
        MusicManager.I.SetParameter(sceneTypeParameter, (float)sceneType);
    }
}
