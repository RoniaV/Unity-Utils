using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>Controls which MenuScreen is visible and keeps a history so Back returns to the previous one.</summary>
public class MenuNavigator : MonoBehaviour
{
    public MenuScreen CurrentScreen => history.Count > 0 ? history.Peek() : null;
    public bool IsTransitioning { get; private set; }

    [Tooltip("Screen shown at start. If empty, all screens start hidden (e.g. a pause menu).")]
    [SerializeField] MenuScreen initialScreen;
    [Tooltip("If enabled, the next screen starts showing while the previous one is still hiding.")]
    [SerializeField] bool overlapTransitions = false;
    [Header("Back")]
    [Tooltip("Optional. Action that goes back, e.g. Cancel (Escape / gamepad B). A UI button can call Back too.")]
    [SerializeField] InputActionReference backAction;
    [Tooltip("Called when Back is used on the first screen, e.g. to close the pause menu.")]
    [SerializeField] UnityEvent onBackFromFirstScreen;

    private readonly Stack<MenuScreen> history = new Stack<MenuScreen>();


    void Awake()
    {
        // Every MenuScreen below this object is managed, including inactive ones
        foreach (MenuScreen screen in GetComponentsInChildren<MenuScreen>(true))
            screen.SetVisible(false);
    }

    void OnEnable()
    {
        if (backAction == null)
            return;

        backAction.action.performed += OnBackPerformed;
        backAction.action.Enable();
    }

    void Start()
    {
        if (initialScreen == null)
            return;

        history.Push(initialScreen);
        initialScreen.SetVisible(true);
    }

    void OnDisable()
    {
        if (backAction == null)
            return;

        backAction.action.performed -= OnBackPerformed;
    }

    /// <summary>Goes to a screen. The current one is kept in the history so Back can return to it.</summary>
    public void Open(MenuScreen screen)
    {
        if (IsTransitioning || screen == null || screen == CurrentScreen)
            return;

        MenuScreen previousScreen = CurrentScreen;
        history.Push(screen);

        StartCoroutine(TransitionRoutine(previousScreen, screen));
    }

    /// <summary>Returns to the previous screen. On the first screen it raises the "back from first screen" event instead.</summary>
    public void Back()
    {
        if (IsTransitioning || CurrentScreen == null)
            return;

        if (history.Count == 1)
        {
            onBackFromFirstScreen.Invoke();
            return;
        }

        MenuScreen previousScreen = history.Pop();
        StartCoroutine(TransitionRoutine(previousScreen, CurrentScreen));
    }

    /// <summary>Hides the current screen and clears the history.</summary>
    public void CloseAll()
    {
        if (IsTransitioning || CurrentScreen == null)
            return;

        MenuScreen previousScreen = CurrentScreen;
        history.Clear();

        StartCoroutine(TransitionRoutine(previousScreen, null));
    }

    private void OnBackPerformed(InputAction.CallbackContext context)
    {
        Back();
    }

    private IEnumerator TransitionRoutine(MenuScreen from, MenuScreen to)
    {
        IsTransitioning = true;

        if (overlapTransitions)
        {
            // StartCoroutine does not wait: Hide keeps playing in the background while Show is awaited
            Coroutine hiding = from != null ? StartCoroutine(from.Hide()) : null;

            if (to != null)
                yield return to.Show();

            // If Hide already finished, waiting for it returns immediately
            if (hiding != null)
                yield return hiding;
        }
        else
        {
            // yield return waits: Show does not start until Hide has finished
            if (from != null)
                yield return from.Hide();

            if (to != null)
                yield return to.Show();
        }

        IsTransitioning = false;
    }
}
