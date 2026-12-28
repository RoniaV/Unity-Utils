using System.Collections.Generic;
using UnityEngine;

/// <summary>Draws the predicted path of a shot, including bounces, with a LineRenderer. Works with 2D or 3D physics.</summary>
[RequireComponent(typeof(LineRenderer))]
public class TrajectoryPreview : MonoBehaviour
{
    public enum PhysicsMode
    {
        Physics2D,
        Physics3D
    }

    [SerializeField] PhysicsMode physicsMode = PhysicsMode.Physics2D;
    [Tooltip("Where the path starts. If empty, this transform is used.")]
    [SerializeField] Transform origin;
    [Header("Distance")]
    [SerializeField] float minDistance = 1f;
    [SerializeField] float maxDistance = 6f;
    [Tooltip("Remaps the power (0-1) before it is converted into distance.")]
    [SerializeField] AnimationCurve powerCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [Header("Collisions")]
    [Tooltip("The path ends when it hits an object in these layers.")]
    [SerializeField] LayerMask obstacleLayers;
    [Tooltip("The path bounces when it hits an object in these layers.")]
    [SerializeField] LayerMask bounceLayers;
    [SerializeField, Min(0)] int maxBounces = 1;

    private const float SurfaceOffset = 0.01f;

    private struct RaycastResult
    {
        public Vector3 point;
        public Vector3 normal;
        public int layer;
    }

    private LineRenderer line;
    private readonly List<Vector3> points = new List<Vector3>();


    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;

        if (origin == null)
            origin = transform;
    }

    void OnEnable()
    {
        line.enabled = true;
    }

    void OnDisable()
    {
        line.enabled = false;
    }

    /// <summary>Recalculates and draws the path. Power goes from 0 to 1 and sets how far the path reaches.</summary>
    public void UpdatePreview(Vector3 direction, float power)
    {
        float remainingDistance = Mathf.Lerp(minDistance, maxDistance, powerCurve.Evaluate(Mathf.Clamp01(power)));
        Vector3 position = origin.position;
        direction.Normalize();

        points.Clear();
        points.Add(position);

        for (int i = 0; i <= maxBounces && remainingDistance > 0f; i++)
        {
            if (!TryRaycast(position, direction, remainingDistance, out RaycastResult hit))
            {
                points.Add(position + direction * remainingDistance);
                break;
            }

            points.Add(hit.point);
            remainingDistance -= Vector3.Distance(position, hit.point);

            if ((bounceLayers.value & (1 << hit.layer)) == 0)
                break;

            direction = Vector3.Reflect(direction, hit.normal);

            // Moved slightly away from the surface so the next ray does not hit it again
            position = hit.point + hit.normal * SurfaceOffset;
        }

        ApplyPointsToLine();
    }

    private bool TryRaycast(Vector3 position, Vector3 direction, float distance, out RaycastResult result)
    {
        int layers = obstacleLayers.value | bounceLayers.value;
        result = default;

        if (physicsMode == PhysicsMode.Physics2D)
        {
            RaycastHit2D hit2D = Physics2D.Raycast(position, direction, distance, layers);

            if (hit2D.collider == null)
                return false;

            result.point = new Vector3(hit2D.point.x, hit2D.point.y, position.z);
            result.normal = hit2D.normal;
            result.layer = hit2D.collider.gameObject.layer;
            return true;
        }

        if (!Physics.Raycast(position, direction, out RaycastHit hit3D, distance, layers))
            return false;

        result.point = hit3D.point;
        result.normal = hit3D.normal;
        result.layer = hit3D.collider.gameObject.layer;
        return true;
    }

    private void ApplyPointsToLine()
    {
        line.positionCount = points.Count;

        for (int i = 0; i < points.Count; i++)
            line.SetPosition(i, points[i]);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        for (int i = 1; i < points.Count; i++)
            Gizmos.DrawLine(points[i - 1], points[i]);
    }
}
