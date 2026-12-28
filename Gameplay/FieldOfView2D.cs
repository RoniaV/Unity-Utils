using UnityEngine;

/// <summary>Draws a 2D field of view mesh that is blocked by obstacles. Inspired by Code Monkey's field of view tutorial.</summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FieldOfView2D : MonoBehaviour
{
    public float FieldOfViewAngle
    {
        get => fieldOfViewAngle;
        set => fieldOfViewAngle = Mathf.Clamp(value, 1f, 360f);
    }
    public float ViewDistance
    {
        get => viewDistance;
        set => viewDistance = Mathf.Max(0f, value);
    }

    [SerializeField] LayerMask obstacleLayers;
    [SerializeField, Range(1f, 360f)] float fieldOfViewAngle = 90f;
    [SerializeField] float viewDistance = 5f;
    [Tooltip("Number of rays used to build the mesh. More rays give a smoother edge.")]
    [SerializeField, Min(2)] int rayCount = 100;

    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;
    private float aimAngle;


    void Awake()
    {
        mesh = new Mesh { name = "FieldOfView2D" };
        mesh.MarkDynamic();
        GetComponent<MeshFilter>().mesh = mesh;

        AllocateBuffers();
    }

    void LateUpdate()
    {
        if (vertices.Length != rayCount + 2)
            AllocateBuffers();

        Vector3 origin = transform.position;
        float angle = aimAngle + fieldOfViewAngle * 0.5f;
        float angleStep = fieldOfViewAngle / rayCount;

        // The mesh is built in local space, so this object can be placed and rotated freely
        vertices[0] = Vector3.zero;

        for (int i = 0; i <= rayCount; i++)
        {
            Vector2 direction = AngleToDirection(angle);
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, viewDistance, obstacleLayers);

            Vector3 worldPoint = hit.collider == null
                ? origin + (Vector3)(direction * viewDistance)
                : new Vector3(hit.point.x, hit.point.y, origin.z);

            vertices[i + 1] = transform.InverseTransformPoint(worldPoint);
            angle -= angleStep;
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
    }

    /// <summary>Sets the direction the field of view looks at, in world space.</summary>
    public void SetAimDirection(Vector2 direction)
    {
        aimAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void AllocateBuffers()
    {
        vertices = new Vector3[rayCount + 2];
        triangles = new int[rayCount * 3];

        for (int i = 0; i < rayCount; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
    }

    private static Vector2 AngleToDirection(float angleInDegrees)
    {
        float radians = angleInDegrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 origin = transform.position;
        Vector3 leftEdge = origin + (Vector3)(AngleToDirection(aimAngle + fieldOfViewAngle * 0.5f) * viewDistance);
        Vector3 rightEdge = origin + (Vector3)(AngleToDirection(aimAngle - fieldOfViewAngle * 0.5f) * viewDistance);

        Gizmos.DrawLine(origin, leftEdge);
        Gizmos.DrawLine(origin, rightEdge);
    }
}
