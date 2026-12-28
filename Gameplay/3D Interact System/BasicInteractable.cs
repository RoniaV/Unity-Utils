using UnityEngine;
using UnityEngine.Events;

/// <summary>Interactable that raises a UnityEvent and shows a highlight object while it is in focus.</summary>
public class BasicInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] UnityEvent onInteract;
    [Header("Highlight")]
    [Tooltip("Object shown while an interactor is focusing this one (outline, icon, prompt...).")]
    [SerializeField] GameObject highlightObject;


    void Awake()
    {
        SetHighlight(false);
    }

    public void Interact(Interactor3D interactor)
    {
        onInteract.Invoke();
    }

    public void FocusEnter()
    {
        SetHighlight(true);
    }

    public void FocusExit()
    {
        SetHighlight(false);
    }

    private void SetHighlight(bool active)
    {
        if (highlightObject != null)
            highlightObject.SetActive(active);
    }
}
