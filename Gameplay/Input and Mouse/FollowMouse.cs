using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Moves an object to the pointer position (mouse, touch or pen) over a plane, with optional smoothing.</summary>
public class FollowMouse : MonoBehaviour
{
    [Tooltip("Object to move. If empty, this object is moved.")]
    [SerializeField] Transform target;
    [SerializeField] Camera sourceCamera;
    [Tooltip("World Z of the plane the pointer is projected onto. In 2D it is the Z of the sprites.")]
    [SerializeField] float planeZ = 0f;
    [Tooltip("Approximate smoothing time. 0 follows the pointer instantly.")]
    [SerializeField] float smoothTime = 0f;

    private Vector3 velocity;


    void Awake()
    {
        if (target == null)
            target = transform;

        if (sourceCamera == null)
            sourceCamera = Camera.main;
    }

    void Update()
    {
        if (Pointer.current == null)
            return;

        // A ray against a plane works with orthographic and perspective cameras
        Ray ray = sourceCamera.ScreenPointToRay(Pointer.current.position.ReadValue());
        Plane plane = new Plane(Vector3.back, new Vector3(0f, 0f, planeZ));

        if (!plane.Raycast(ray, out float distance))
            return;

        Vector3 pointerPosition = ray.GetPoint(distance);

        target.position = smoothTime > 0f
            ? Vector3.SmoothDamp(target.position, pointerPosition, ref velocity, smoothTime)
            : pointerPosition;
    }
}
