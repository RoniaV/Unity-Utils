using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Parallax for a UI image. It follows the pointer, or the device tilt when a gravity sensor is available.</summary>
[RequireComponent(typeof(RectTransform))]
public class ImageParallax : MonoBehaviour
{
    [Header("Position range")]
    [SerializeField] Vector2 horizontalRange = new Vector2(-76f, 76f);
    [SerializeField] Vector2 verticalRange = new Vector2(-135f, 0f);
    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] float parallaxMultiplier = 1f;
    [Tooltip("Approximate smoothing time.")]
    [SerializeField] float smoothTime = 0.5f;
    [Header("Mobile tilt")]
    [SerializeField] bool useTiltOnMobile = true;
    [Tooltip("How much the device gravity direction has to change (from its resting pose) to reach the end of the range.")]
    [SerializeField, Range(0.1f, 1f)] float tiltRange = 0.5f;
    [SerializeField] bool invertTilt = false;

    private RectTransform rectTransform;
    private Vector2 velocity;
    private bool useTilt;
    private bool hasRestGravity;
    private Vector3 restGravity;


    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        useTilt = useTiltOnMobile && Application.isMobilePlatform && GravitySensor.current != null;
        hasRestGravity = false;

        if (useTilt)
            InputSystem.EnableDevice(GravitySensor.current);
    }

    void OnDisable()
    {
        if (useTilt)
            InputSystem.DisableDevice(GravitySensor.current);
    }

    void Update()
    {
        Vector2 normalized = useTilt ? GetNormalizedTilt() : GetNormalizedPointer();

        Vector2 desiredPosition = new Vector2(
            Mathf.Lerp(horizontalRange.x, horizontalRange.y, normalized.x),
            Mathf.Lerp(verticalRange.x, verticalRange.y, normalized.y)) * parallaxMultiplier;

        rectTransform.anchoredPosition =
            Vector2.SmoothDamp(rectTransform.anchoredPosition, desiredPosition, ref velocity, smoothTime);
    }

    // Pointer position as a 0-1 value on both axes
    private Vector2 GetNormalizedPointer()
    {
        if (Pointer.current == null)
            return new Vector2(0.5f, 0.5f);

        Vector2 position = Pointer.current.position.ReadValue();

        return new Vector2(
            Mathf.InverseLerp(0f, Screen.width, position.x),
            Mathf.InverseLerp(0f, Screen.height, position.y));
    }

    // Tilt as a 0-1 value on both axes, measured from the gravity direction the device had when the script started.
    // Only the direction is used, so it does not depend on the unit the sensor reports.
    private Vector2 GetNormalizedTilt()
    {
        Vector3 gravity = GravitySensor.current.gravity.ReadValue().normalized;

        if (!hasRestGravity)
        {
            restGravity = gravity;
            hasRestGravity = true;
        }

        Vector3 delta = (gravity - restGravity) * (invertTilt ? -1f : 1f);

        return new Vector2(
            Mathf.InverseLerp(-tiltRange, tiltRange, delta.x),
            Mathf.InverseLerp(-tiltRange, tiltRange, delta.y));
    }
}
