using UnityEngine;

/// <summary>Countdown timer based on game time. It needs no Update: start it and poll IsFinished.</summary>
public class GameTimer
{
    public float Duration { get; set; }
    public bool UseUnscaledTime { get; set; }

    /// <summary>True from Start() until the duration has elapsed (false while paused or stopped).</summary>
    public bool IsRunning => state == TimerState.Running && !IsFinished;
    public bool IsPaused => state == TimerState.Paused;
    /// <summary>True once the duration has elapsed. Stays true until Start() or Stop() is called.</summary>
    public bool IsFinished => state == TimerState.Running && Now >= endTime;
    public float Remaining
    {
        get
        {
            switch (state)
            {
                case TimerState.Running:
                    return Mathf.Max(0f, endTime - Now);
                case TimerState.Paused:
                    return remainingOnPause;
                default:
                    return Duration;
            }
        }
    }
    public float Elapsed => Duration - Remaining;
    /// <summary>Normalized progress from 0 (just started or stopped) to 1 (finished).</summary>
    public float Progress => Duration <= 0f ? 1f : 1f - Remaining / Duration;

    private enum TimerState { Stopped, Running, Paused }

    private TimerState state = TimerState.Stopped;
    private float endTime;
    private float remainingOnPause;

    private float Now => UseUnscaledTime ? Time.unscaledTime : Time.time;


    public GameTimer(float duration, bool useUnscaledTime = false)
    {
        Duration = duration;
        UseUnscaledTime = useUnscaledTime;
    }

    /// <summary>Starts (or restarts) the countdown from the full duration.</summary>
    public void Start()
    {
        endTime = Now + Duration;
        state = TimerState.Running;
    }

    /// <summary>Starts (or restarts) the countdown with a new duration.</summary>
    public void Start(float newDuration)
    {
        Duration = newDuration;
        Start();
    }

    public void Pause()
    {
        if (state != TimerState.Running)
            return;

        remainingOnPause = Remaining;
        state = TimerState.Paused;
    }

    public void Resume()
    {
        if (state != TimerState.Paused)
            return;

        endTime = Now + remainingOnPause;
        state = TimerState.Running;
    }

    /// <summary>Cancels the countdown. IsFinished stays false until the next Start().</summary>
    public void Stop()
    {
        state = TimerState.Stopped;
    }
}
