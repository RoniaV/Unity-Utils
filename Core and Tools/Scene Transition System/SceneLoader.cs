using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Loads scenes with a visual transition. The out and in transitions are chosen separately on every load.</summary>
public class SceneLoader : Singleton<SceneLoader>
{
    public event Action TransitionStarted;
    /// <summary>Raised when the out transition has finished and the screen is covered, just before the scene loads.</summary>
    public event Action ScreenCovered;
    public event Action TransitionFinished;

    public bool IsTransitioning { get; private set; }

    [SerializeField] Animator transitionAnimator;
    [Tooltip("The screen stays covered at least this long, e.g. to show a loading screen.")]
    [SerializeField] float minimumCoveredTime = 0f;


    /// <summary>Loads a scene by name. Transitions can be null to skip them.</summary>
    public void Load(string sceneName, SceneTransition outTransition, SceneTransition inTransition)
    {
        if (IsTransitioning)
            return;

        StartCoroutine(LoadRoutine(() => SceneManager.LoadSceneAsync(sceneName), outTransition, inTransition));
    }

    /// <summary>Loads a scene by build index. Transitions can be null to skip them.</summary>
    public void Load(int buildIndex, SceneTransition outTransition, SceneTransition inTransition)
    {
        if (IsTransitioning)
            return;

        StartCoroutine(LoadRoutine(() => SceneManager.LoadSceneAsync(buildIndex), outTransition, inTransition));
    }

    /// <summary>Plays a transition without loading a scene, e.g. a fade in when the game starts.</summary>
    public void PlayTransition(SceneTransition transition)
    {
        if (IsTransitioning)
            return;

        StartCoroutine(PlayOnlyRoutine(transition));
    }

    private IEnumerator LoadRoutine(Func<AsyncOperation> loadScene, SceneTransition outTransition, SceneTransition inTransition)
    {
        IsTransitioning = true;
        TransitionStarted?.Invoke();

        yield return PlayRoutine(outTransition);
        ScreenCovered?.Invoke();

        float coveredTime = 0f;
        AsyncOperation operation = loadScene();

        // The scene is not activated until it is loaded and the minimum covered time has passed
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f || coveredTime < minimumCoveredTime)
        {
            coveredTime += Time.unscaledDeltaTime;
            yield return null;
        }

        operation.allowSceneActivation = true;
        yield return operation;

        yield return PlayRoutine(inTransition);

        IsTransitioning = false;
        TransitionFinished?.Invoke();
    }

    private IEnumerator PlayOnlyRoutine(SceneTransition transition)
    {
        IsTransitioning = true;
        TransitionStarted?.Invoke();

        yield return PlayRoutine(transition);

        IsTransitioning = false;
        TransitionFinished?.Invoke();
    }

    private IEnumerator PlayRoutine(SceneTransition transition)
    {
        if (transition == null)
            yield break;

        int stateHash = Animator.StringToHash(transition.stateName);
        transitionAnimator.Play(stateHash, 0, 0f);

        // The Animator needs a frame to enter the new state
        yield return null;

        // Waits until the state has played once. If the state does not exist, the Animator stays in another one and this ends right away
        while (true)
        {
            AnimatorStateInfo stateInfo = transitionAnimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.shortNameHash != stateHash || stateInfo.normalizedTime >= 1f)
                break;

            yield return null;
        }
    }
}
