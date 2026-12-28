using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

/// <summary>Plays FMOD events: one shots, and event instances that are released when they are no longer needed.</summary>
public class SoundManager : Singleton<SoundManager>
{
    private readonly List<EventInstance> eventInstances = new List<EventInstance>();


    protected override void OnDestroy()
    {
        // A duplicate that was destroyed in Awake must not release the sounds of the real one
        if (I == this)
            CleanUp();

        base.OnDestroy();
    }

    /// <summary>Plays an event once, without keeping a reference to it.</summary>
    public void PlaySound(EventReference sound)
    {
        if (sound.IsNull)
            Debug.LogWarning("No Event Reference to sound");
        else
            RuntimeManager.PlayOneShot(sound);
    }

    /// <summary>Plays an event once at a world position (for 3D events).</summary>
    public void PlaySound(EventReference sound, Vector3 position)
    {
        if (sound.IsNull)
            Debug.LogWarning("No Event Reference to sound");
        else
            RuntimeManager.PlayOneShot(sound, position);
    }

    /// <summary>Creates an event instance to control it (start, stop, parameters). It is released with ReleaseInstance or when this object is destroyed.</summary>
    public EventInstance CreateEventInstance(EventReference sound)
    {
        EventInstance eventInstance = new EventInstance();

        if (!sound.IsNull)
        {
            eventInstance = RuntimeManager.CreateInstance(sound);
            eventInstances.Add(eventInstance);
        }

        return eventInstance;
    }

    public void ReleaseInstance(EventInstance eventInstance, FMOD.Studio.STOP_MODE stopMode = FMOD.Studio.STOP_MODE.ALLOWFADEOUT)
    {
        eventInstances.Remove(eventInstance);

        eventInstance.stop(stopMode);
        eventInstance.release();
    }

    private void CleanUp()
    {
        foreach (EventInstance eventInstance in eventInstances)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            eventInstance.release();
        }

        eventInstances.Clear();
    }
}
