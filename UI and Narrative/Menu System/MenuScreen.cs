using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>A menu panel that a MenuNavigator can show and hide, with a fade or Animator transition.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class MenuScreen : MonoBehaviour
{
    public enum TransitionMode
    {
        None,
        Fade,
        Animator
    }

    [SerializeField] TransitionMode transitionMode = TransitionMode.Fade;
    [Tooltip("Selectable that is highlighted when the screen is shown, so the menu can be used with keyboard or gamepad.")]
    [SerializeField] Selectable firstSelected;
    [Tooltip("Event system used to select the first selectable. If empty, the current one is used.")]
    [SerializeField] EventSystem eventSystem;
    [Header("Fade")]
    [SerializeField] float fadeDuration = 0.2f;
    [Header("Animator")]
    [Tooltip("The Animator should use Unscaled Time if the menu is used while the game is paused.")]
    [SerializeField] Animator animator;
    [SerializeField] string showState = "Show";
    [SerializeField] string hideState = "Hide";
    [Header("Events")]
    [SerializeField] UnityEvent onShown;
    [SerializeField] UnityEvent onHidden;

    private CanvasGroup canvasGroup;
    private CanvasGroup CanvasGroup
    {
        get
        {
            // Loaded on demand because the screen can be inactive, so its Awake may not have run yet
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            return canvasGroup;
        }
    }


    /// <summary>Shows or hides the screen immediately, without transitions or events.</summary>
    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
        CanvasGroup.alpha = visible ? 1f : 0f;
        CanvasGroup.interactable = visible;

        if (visible)
            SelectFirst();
    }

    public IEnumerator Show()
    {
        gameObject.SetActive(true);

        // Buttons cannot be pressed while the screen is moving
        CanvasGroup.interactable = false;
        yield return PlayTransition(true);

        CanvasGroup.alpha = 1f;
        CanvasGroup.interactable = true;

        SelectFirst();
        onShown.Invoke();
    }

    public IEnumerator Hide()
    {
        CanvasGroup.interactable = false;
        yield return PlayTransition(false);

        gameObject.SetActive(false);
        onHidden.Invoke();
    }

    private void SelectFirst()
    {
        EventSystem system = eventSystem != null ? eventSystem : EventSystem.current;

        if (firstSelected == null || system == null)
            return;

        // Selecting null first makes the highlight play again if it was already selected
        system.SetSelectedGameObject(null);
        system.SetSelectedGameObject(firstSelected.gameObject);
    }

    private IEnumerator PlayTransition(bool show)
    {
        switch (transitionMode)
        {
            case TransitionMode.Fade:
                yield return Fade(show ? 0f : 1f, show ? 1f : 0f);
                break;
            case TransitionMode.Animator:
                // The animation controls the look of the screen, so the group is fully visible
                CanvasGroup.alpha = 1f;
                yield return PlayAnimatorState(show ? showState : hideState);
                break;
            default:
                CanvasGroup.alpha = show ? 1f : 0f;
                break;
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            CanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);

            yield return null;
        }

        CanvasGroup.alpha = to;
    }

    private IEnumerator PlayAnimatorState(string stateName)
    {
        int stateHash = Animator.StringToHash(stateName);
        animator.Play(stateHash, 0, 0f);

        // The Animator needs a frame to enter the new state
        yield return null;

        // If the state does not exist, the Animator stays in another one and this ends right away
        while (true)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.shortNameHash != stateHash || stateInfo.normalizedTime >= 1f)
                break;

            yield return null;
        }
    }
}
