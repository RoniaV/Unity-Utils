using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

/// <summary>Plays one FMOD music event at a time (plus optional extra layers) and sets parameters on everything that is playing.</summary>
public class MusicManager : Singleton<MusicManager>
{
    public bool IsPlaying => IsInstancePlaying(musicInstance);

    private EventInstance musicInstance;
    private FMOD.GUID currentMusicGuid;
    private readonly Dictionary<FMOD.GUID, EventInstance> layerInstances = new Dictionary<FMOD.GUID, EventInstance>();


    protected override void OnDestroy()
    {
        // A duplicate that was destroyed in Awake must not stop the music of the real one
        if (I == this)
        {
            StopMusic(false);

            foreach (EventInstance layer in layerInstances.Values)
                StopAndRelease(layer, false);

            layerInstances.Clear();
        }

        base.OnDestroy();
    }

    /// <summary>Starts a music event. If it is already playing nothing happens, and if another one is playing it is stopped first.</summary>
    public void PlayMusic(EventReference music, bool fadeOutPrevious = true)
    {
        if (music.IsNull)
            return;

        if (IsPlaying && currentMusicGuid.Equals(music.Guid))
            return;

        StopMusic(fadeOutPrevious);

        musicInstance = RuntimeManager.CreateInstance(music);
        currentMusicGuid = music.Guid;
        musicInstance.start();
    }

    public void StopMusic(bool fadeOut = true)
    {
        StopAndRelease(musicInstance, fadeOut);
        musicInstance = default;
        currentMusicGuid = default;
    }

    /// <summary>Starts an extra event over the music, e.g. a heartbeat. A layer that is already playing is not started again.</summary>
    public void PlayLayer(EventReference layer)
    {
        if (layer.IsNull)
            return;

        if (layerInstances.TryGetValue(layer.Guid, out EventInstance existingLayer) && IsInstancePlaying(existingLayer))
            return;

        EventInstance layerInstance = RuntimeManager.CreateInstance(layer);
        layerInstances[layer.Guid] = layerInstance;
        layerInstance.start();
    }

    public void StopLayer(EventReference layer, bool fadeOut = true)
    {
        if (!layerInstances.TryGetValue(layer.Guid, out EventInstance layerInstance))
            return;

        StopAndRelease(layerInstance, fadeOut);
        layerInstances.Remove(layer.Guid);
    }

    /// <summary>Sets a numeric parameter on the music and on every layer. Events that do not have it ignore it.</summary>
    public void SetParameter(string parameterName, float value)
    {
        musicInstance.setParameterByName(parameterName, value);

        foreach (EventInstance layer in layerInstances.Values)
            layer.setParameterByName(parameterName, value);
    }

    /// <summary>Sets a labeled parameter on the music and on every layer.</summary>
    public void SetParameter(string parameterName, string label)
    {
        musicInstance.setParameterByNameWithLabel(parameterName, label);

        foreach (EventInstance layer in layerInstances.Values)
            layer.setParameterByNameWithLabel(parameterName, label);
    }

    /// <summary>Sets a global parameter of FMOD Studio, which affects every event.</summary>
    public void SetGlobalParameter(string parameterName, float value)
    {
        RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
    }

    private static bool IsInstancePlaying(EventInstance instance)
    {
        if (!instance.isValid())
            return false;

        instance.getPlaybackState(out PLAYBACK_STATE state);
        return state != PLAYBACK_STATE.STOPPED;
    }

    private static void StopAndRelease(EventInstance instance, bool fadeOut)
    {
        if (!instance.isValid())
            return;

        instance.stop(fadeOut ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
        instance.release();
    }
}
