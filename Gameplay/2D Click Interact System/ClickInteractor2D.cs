using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Clicks the IClickable under the pointer when the click action is released. Disable the component to block clicks.</summary>
public class ClickInteractor2D : MonoBehaviour
{
    [SerializeField] Camera worldCamera;
    [Header("Input")]
    [SerializeField] InputActionReference positionAction;
    [SerializeField] InputActionReference clickAction;

    private readonly Collider2D[] hitBuffer = new Collider2D[16];
    private ContactFilter2D contactFilter;


    void Awake()
    {
        if (worldCamera == null)
            worldCamera = Camera.main;

        contactFilter = new ContactFilter2D { useTriggers = true };
    }

    void OnEnable()
    {
        positionAction.action.Enable();
        clickAction.action.Enable();
    }

    void Update()
    {
        if (clickAction.action.WasReleasedThisFrame())
            TryClick(positionAction.action.ReadValue<Vector2>());
    }

    /// <summary>Clicks whatever is under the screen position. It can be called without the input actions, e.g. by an NPC or a test.</summary>
    public bool TryClick(Vector2 screenPosition)
    {
        Vector2 worldPosition = worldCamera.ScreenToWorldPoint(screenPosition);
        int hitCount = Physics2D.OverlapPoint(worldPosition, contactFilter, hitBuffer);

        for (int i = 0; i < hitCount; i++)
        {
            // Searches in the parents too, so the collider can be on a child object
            IClickable clickable = hitBuffer[i].GetComponentInParent<IClickable>();

            if (clickable == null)
                continue;

            clickable.Click();
            return true;
        }

        return false;
    }
}
