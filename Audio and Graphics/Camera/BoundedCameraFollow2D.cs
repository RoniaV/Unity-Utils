using UnityEngine;

/// <summary>Makes an orthographic camera follow a target without leaving a rectangular area.</summary>
[RequireComponent(typeof(Camera))]
public class BoundedCameraFollow2D : MonoBehaviour
{
    [SerializeField] Transform target;
    [Tooltip("Area (in world units) the camera cannot leave.")]
    [SerializeField] Rect bounds = new Rect(-10f, -10f, 20f, 20f);
    [Tooltip("If enabled, the edges of the camera view stay inside the bounds, not only its center.")]
    [SerializeField] bool considerCameraSize = true;
    [Tooltip("Approximate smoothing time. 0 follows the target instantly.")]
    [SerializeField] float smoothTime = 0.3f;

    private Camera cam;
    private Vector3 velocity;


    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
        desiredPosition = ClampToBounds(desiredPosition);

        transform.position = smoothTime > 0f
            ? Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime)
            : desiredPosition;
    }

    private Vector3 ClampToBounds(Vector3 position)
    {
        float halfHeight = considerCameraSize ? cam.orthographicSize : 0f;
        float halfWidth = considerCameraSize ? halfHeight * cam.aspect : 0f;

        position.x = ClampAxis(position.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
        position.y = ClampAxis(position.y, bounds.yMin + halfHeight, bounds.yMax - halfHeight);

        return position;
    }

    // If the bounds are smaller than the camera view, the camera stays centered
    private static float ClampAxis(float value, float min, float max)
    {
        return min > max ? (min + max) * 0.5f : Mathf.Clamp(value, min, max);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(bounds.center, bounds.size);
    }
}
