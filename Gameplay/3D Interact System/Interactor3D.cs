using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Finds the IInteractable the player is looking at or pointing to, and interacts with it.</summary>
public class Interactor3D : MonoBehaviour
{
    public enum RaySourceMode
    {
        Transform,
        Pointer
    }

    public event Action<IInteractable> FocusChanged;

    public IInteractable CurrentInteractable { get; private set; }

    [Tooltip("Transform: the ray goes forward from the ray source. Pointer: the ray goes from the camera through the pointer.")]
    [SerializeField] RaySourceMode raySourceMode = RaySourceMode.Transform;
    [Tooltip("Where the ray starts in Transform mode, and where the range is measured from in both modes. If empty, this object is used.")]
    [SerializeField] Transform raySource;
    [Tooltip("Camera used in Pointer mode. If empty, the main camera is used.")]
    [SerializeField] Camera pointerCamera;
    [SerializeField] float interactRange = 3f;
    [SerializeField] QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
    [Header("Input")]
    [SerializeField] InputActionReference interactAction;

    private const float PointerRayLength = 200f;

    private readonly RaycastHit[] hitBuffer = new RaycastHit[16];
    private Ray lastRay;
    private float lastRayDistance;


    void Awake()
    {
        if (raySource == null)
            raySource = transform;

        if (pointerCamera == null)
            pointerCamera = Camera.main;
    }

    void OnEnable()
    {
        interactAction.action.performed += OnInteractPerformed;
        interactAction.action.Enable();
    }

    void Update()
    {
        UpdateFocus();
    }

    void OnDisable()
    {
        interactAction.action.performed -= OnInteractPerformed;

        SetFocus(null);
    }

    /// <summary>Interacts with the object in focus. It can be called without the input action, e.g. by an NPC.</summary>
    public void Interact()
    {
        if (CurrentInteractable == null)
            return;

        CurrentInteractable.Interact(this);
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        Interact();
    }

    private void UpdateFocus()
    {
        // An interface reference is not null when its Unity object has been destroyed
        if (CurrentInteractable is UnityEngine.Object currentObject && currentObject == null)
            CurrentInteractable = null;

        SetFocus(FindInteractable());
    }

    private void SetFocus(IInteractable newInteractable)
    {
        if (newInteractable == CurrentInteractable)
            return;

        CurrentInteractable?.FocusExit();
        CurrentInteractable = newInteractable;
        CurrentInteractable?.FocusEnter();

        FocusChanged?.Invoke(CurrentInteractable);
    }

    // The nearest collider hit by the ray decides: if it is an interactable it gets the focus, and if it is anything else (a wall) nothing does
    private IInteractable FindInteractable()
    {
        bool usePointer = raySourceMode == RaySourceMode.Pointer;
        Ray ray = usePointer ? GetPointerRay() : new Ray(raySource.position, raySource.forward);
        float rayLength = usePointer ? PointerRayLength : interactRange;

        lastRay = ray;
        lastRayDistance = rayLength;

        int hitCount = Physics.RaycastNonAlloc(ray, hitBuffer, rayLength, Physics.AllLayers, triggerInteraction);
        int nearestIndex = -1;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            // The colliders of the character that interacts are ignored, so they never block the ray
            if (hitBuffer[i].collider.transform.root == transform.root)
                continue;

            if (hitBuffer[i].distance >= nearestDistance)
                continue;

            nearestIndex = i;
            nearestDistance = hitBuffer[i].distance;
        }

        if (nearestIndex < 0)
            return null;

        RaycastHit hit = hitBuffer[nearestIndex];
        lastRayDistance = hit.distance;

        // With the pointer, the range is measured from the ray source (the character) and not from the camera
        if (usePointer && Vector3.Distance(raySource.position, hit.point) > interactRange)
            return null;

        // Searches in the parents too, so the collider can be on a child object
        return hit.collider.GetComponentInParent<IInteractable>();
    }

    private Ray GetPointerRay()
    {
        Vector2 screenPosition = Pointer.current != null
            ? Pointer.current.position.ReadValue()
            : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        return pointerCamera.ScreenPointToRay(screenPosition);
    }

    void OnDrawGizmosSelected()
    {
        Transform origin = raySource != null ? raySource : transform;
        Gizmos.color = CurrentInteractable != null ? Color.green : Color.cyan;

        if (raySourceMode == RaySourceMode.Transform)
        {
            Gizmos.DrawRay(origin.position, origin.forward * interactRange);
            return;
        }

        // Pointer mode: the range is a sphere around the ray source, and the ray from the camera is drawn while playing
        Gizmos.DrawWireSphere(origin.position, interactRange);

        if (Application.isPlaying)
            Gizmos.DrawRay(lastRay.origin, lastRay.direction * lastRayDistance);
    }
}
