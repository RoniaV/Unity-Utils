using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>World-space "aim and release" joystick: drag to aim and release outside the deadzone to confirm the action.</summary>
public class AimJoystick : MonoBehaviour
{
    public event Action Pressed;
    public event Action Released;

    public bool IsPressed { get; private set; }
    public bool InDeadzone { get; private set; }
    /// <summary>Normalized aim direction. Inside the deadzone it keeps the last valid direction.</summary>
    public Vector2 Direction => InDeadzone ? lastValidDirection : smoothedDirection.normalized;
    /// <summary>Distance of the finger from the center, from 0 to 1 (1 means the handle is at its maximum distance).</summary>
    public float Power { get; private set; }
    public Vector3 TouchPoint { get; private set; }
    public Vector3 CenterPoint => center.position;

    [SerializeField] Transform center;
    [SerializeField] Transform handle;
    [Tooltip("Camera used to convert the pointer position to world space. Orthographic cameras only.")]
    [SerializeField] Camera worldCamera;
    [Header("Input")]
    [SerializeField] InputActionReference positionAction;
    [SerializeField] InputActionReference pressAction;
    [Header("Distances")]
    [Tooltip("The joystick is pressed if the touch starts closer to the center than this.")]
    [SerializeField] float activationDistance = 0.5f;
    [SerializeField] float handleMaxDistance = 0.35f;
    [SerializeField] float deadzoneDistance = 0.1f;
    [SerializeField] float handleReturnTime = 0.5f;
    [Header("Direction smoothing")]
    [SerializeField, Range(0f, 0.1f)] float baseSensitivity = 0.05f;
    [Tooltip("Makes the direction catch up faster the further it is from the finger.")]
    [SerializeField] float sensitivityMultiplier = 13f;
    [Header("Animation (optional)")]
    [SerializeField] Animator animator;
    [SerializeField] string pressedParameter = "Pressed";

    private Vector2 smoothedDirection;
    private Vector2 lastValidDirection;
    private Coroutine handleReturnRoutine;
    private int pressedHash;


    void Awake()
    {
        if (worldCamera == null)
            worldCamera = Camera.main;

        pressedHash = Animator.StringToHash(pressedParameter);
    }

    void OnEnable()
    {
        positionAction.action.Enable();
        pressAction.action.Enable();
    }

    void Update()
    {
        if (pressAction.action.WasPressedThisFrame())
            TryPress();

        if (IsPressed)
        {
            Drag();

            if (pressAction.action.WasReleasedThisFrame())
                Release();
        }

        if (animator != null)
            animator.SetBool(pressedHash, IsPressed);
    }

    void OnDisable()
    {
        IsPressed = false;
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }

    private void TryPress()
    {
        TouchPoint = ReadWorldPosition();

        if (Vector2.Distance(TouchPoint, center.position) >= activationDistance)
            return;

        if (handleReturnRoutine != null)
            StopCoroutine(handleReturnRoutine);

        IsPressed = true;
        Power = 0f;
        Pressed?.Invoke();
    }

    private void Drag()
    {
        TouchPoint = ReadWorldPosition();

        Vector2 rawDirection = TouchPoint - center.position;
        float distance = rawDirection.magnitude;
        Power = Mathf.InverseLerp(0f, handleMaxDistance, distance);

        if (distance < deadzoneDistance)
        {
            InDeadzone = true;
            smoothedDirection = rawDirection;
        }
        else
        {
            InDeadzone = false;

            // The further the smoothed direction is from the finger, the faster it moves towards it
            float directionDifference = Vector2.Distance(rawDirection, smoothedDirection.normalized);
            float sensitivity = Mathf.Clamp(baseSensitivity * (directionDifference * sensitivityMultiplier), baseSensitivity, 1000f);

            smoothedDirection = Vector2.MoveTowards(smoothedDirection, rawDirection, sensitivity);
            lastValidDirection = smoothedDirection.normalized;
        }

        handle.position = distance > handleMaxDistance
            ? center.position + (Vector3)(smoothedDirection.normalized * handleMaxDistance)
            : TouchPoint;
    }

    private void Release()
    {
        IsPressed = false;
        handleReturnRoutine = StartCoroutine(HandleReturnRoutine());

        // Releasing inside the deadzone cancels the action
        if (!InDeadzone)
            Released?.Invoke();

        InDeadzone = false;
    }

    private Vector3 ReadWorldPosition()
    {
        Vector3 worldPosition = worldCamera.ScreenToWorldPoint(positionAction.action.ReadValue<Vector2>());
        worldPosition.z = 0f;

        return worldPosition;
    }

    private IEnumerator HandleReturnRoutine()
    {
        Vector3 startPosition = handle.position;
        float elapsed = 0f;

        while (elapsed < handleReturnTime)
        {
            elapsed += Time.deltaTime;
            handle.position = Vector3.Lerp(startPosition, center.position, elapsed / handleReturnTime);

            yield return null;
        }

        handle.position = center.position;
        handleReturnRoutine = null;
    }

    void OnDrawGizmosSelected()
    {
        if (center == null)
            return;

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(center.position, activationDistance);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center.position, handleMaxDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center.position, deadzoneDistance);
    }
}
