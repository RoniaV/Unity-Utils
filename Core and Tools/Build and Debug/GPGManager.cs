#if UNITY_ANDROID && GOOGLE_PLAY && !UNITY_EDITOR
#define GPGS_ENABLED
#endif

using System;
using UnityEngine;

#if GPGS_ENABLED
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

/// <summary>Thin wrapper over Google Play Games Services: sign in, achievements and leaderboards.</summary>
public class GPGManager : Singleton<GPGManager>
{
    public event Action<bool> SignInCompleted;

    public bool IsSignedIn { get; private set; }

    [SerializeField] bool signInOnStart = true;


    void Start()
    {
        if (signInOnStart)
            SignIn();
    }

    public void SignIn()
    {
#if GPGS_ENABLED
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
#endif
    }

    /// <summary>Shows the sign-in prompt again. Meant for a "sign in" button after the automatic sign in failed.</summary>
    public void SignInManually()
    {
#if GPGS_ENABLED
        PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication);
#endif
    }

    public void UnlockAchievement(string achievementId)
    {
        if (!IsSignedIn)
            return;

#if GPGS_ENABLED
        PlayGamesPlatform.Instance.ReportProgress(achievementId, 100.0, success => LogResult(success, $"unlock {achievementId}"));
#endif
    }

    /// <summary>Adds steps to an incremental achievement.</summary>
    public void IncrementAchievement(string achievementId, int steps)
    {
        if (!IsSignedIn)
            return;

#if GPGS_ENABLED
        PlayGamesPlatform.Instance.IncrementAchievement(achievementId, steps, success => LogResult(success, $"increment {achievementId}"));
#endif
    }

    public void ReportScore(long score, string leaderboardId)
    {
        if (!IsSignedIn)
            return;

#if GPGS_ENABLED
        PlayGamesPlatform.Instance.ReportScore(score, leaderboardId, success => LogResult(success, $"report score to {leaderboardId}"));
#endif
    }

    public void ShowAchievements()
    {
        if (!IsSignedIn)
            return;

#if GPGS_ENABLED
        PlayGamesPlatform.Instance.ShowAchievementsUI();
#endif
    }

    public void ShowLeaderboard(string leaderboardId)
    {
        if (!IsSignedIn)
            return;

#if GPGS_ENABLED
        PlayGamesPlatform.Instance.ShowLeaderboardUI(leaderboardId);
#endif
    }

#if GPGS_ENABLED
    private void ProcessAuthentication(SignInStatus status)
    {
        IsSignedIn = status == SignInStatus.Success;
        Debug.Log(IsSignedIn ? "Signed in to Google Play Games." : $"Could not sign in to Google Play Games ({status}).");

        SignInCompleted?.Invoke(IsSignedIn);
    }

    private static void LogResult(bool success, string action)
    {
        Debug.Log(success ? $"GPGS: {action} succeeded." : $"GPGS: {action} failed.");
    }
#endif
}

/*
 * SETUP GUIDE (Google Play Games Services for Unity, plugin v11 or newer)
 *
 * 1. Play Console: open the game, go to Grow users > Play Games Services > Setup and management > Configuration
 *    and create the achievements and leaderboards you need.
 * 2. Download the Google Play Games plugin for Unity from its GitHub repository (the .unitypackage inside
 *    "current-build"), import it and switch the build platform to Android.
 * 3. Player Settings: set the scripting backend to IL2CPP and create a keystore (Publishing Settings).
 *    The keystore is needed to create the credentials; follow the official guide for that part.
 * 4. Window > Google Play Games > Setup > Android Setup: paste the Android resources (XML) copied from Play Console
 *    and choose a constants class name. The plugin generates a C# class with the ids of your achievements and leaderboards.
 * 5. Add the scripting define symbol GOOGLE_PLAY (Player Settings > Other Settings > Scripting Define Symbols).
 *    The GPGS calls in this script only compile in Android device builds with that symbol, never in the editor.
 * 6. Add this component to a GameObject in the first scene and call it with the generated ids:
 *       GPGManager.I.UnlockAchievement(GPGSIds.achievement_example);
 *       GPGManager.I.ReportScore(score, GPGSIds.leaderboard_example);
 *
 * Requires: Singleton<T> (Programming Patterns).
 *
 * References
 *  - Official setup guide:  https://developer.android.com/games/pgs/unity/unity-start
 *  - Plugin repository:     https://github.com/playgameservices/play-games-plugin-for-unity
 */
