using UnityEngine;

namespace ToolTemplates.Drawing
{
    /// <summary>Draws one diagnostic at a time using the selected object's local axes.</summary>
    public class GizmoGallery : MonoBehaviour
    {
        public enum Example
        {
            FieldOfView, DetectionRange, Raycast, Trajectory, PatrolRoute, Direction, Grid, Bounds,
            Capsule, Cylinder, Cone, Arc, Bezier, SpawnArea, LocalAxes, Distance, CameraFrustum, Mesh
        }

        public Example Mode => mode;
        public Vector3 End => transform.TransformPoint(end);
        public float Radius => radius;

        [SerializeField] Example mode;
        [SerializeField] bool alwaysVisible;
        [SerializeField] Color color = Color.cyan;
        [SerializeField, Min(0.01f)] float radius = 2f;
        [SerializeField, Min(0.01f)] float height = 4f;
        [SerializeField, Range(0f, 360f)] float angle = 80f;
        [SerializeField, Range(3, 96)] int segments = 32;
        [SerializeField] Vector3 end = new Vector3(3f, 0f, 3f);
        [SerializeField] Vector3 controlA = Vector3.up * 3f;
        [SerializeField] Vector3 controlB = Vector3.right * 2f;
        [SerializeField] Vector3 velocity = new Vector3(0f, 6f, 4f);
        [SerializeField] Vector3[] points = { Vector3.zero, Vector3.forward, Vector3.right };
        [SerializeField] Vector3 boundsCenter;
        [SerializeField] Vector3 boundsSize = Vector3.one * 2f;
        [SerializeField] Mesh mesh;


        private void Draw()
        {
            Matrix4x4 matrix = Gizmos.matrix;
            Color previous = Gizmos.color;

            try
            {
                Gizmos.color = color;
                Gizmos.matrix = transform.localToWorldMatrix;
                DrawExample();
            }
            finally
            {
                Gizmos.matrix = matrix;
                Gizmos.color = previous;
            }
        }

        private void DrawExample()
        {
            switch (mode)
            {
                case Example.FieldOfView:
                case Example.Arc:
                    DrawArc(Vector3.zero, Vector3.forward, Vector3.right, -angle * 0.5f, angle);

                    if (mode == Example.FieldOfView)
                    {
                        Gizmos.DrawLine(Vector3.zero, Circle(-angle * 0.5f) * radius);
                        Gizmos.DrawLine(Vector3.zero, Circle(angle * 0.5f) * radius);
                    }
                    break;
                case Example.DetectionRange:
                    Gizmos.DrawWireSphere(Vector3.zero, radius);
                    break;
                case Example.Raycast:
                    DrawRaycast();
                    break;
                case Example.Trajectory:
                    DrawTrajectory();
                    break;
                case Example.PatrolRoute:
                    for (int i = 0; i < points.Length; i++)
                    {
                        Gizmos.DrawSphere(points[i], 0.08f);
                        Gizmos.DrawLine(points[i], points[(i + 1) % points.Length]);
                    }
                    break;
                case Example.Direction:
                    Gizmos.DrawRay(Vector3.zero, Vector3.forward * height);
                    Vector3 tip = Vector3.forward * height;
                    Gizmos.DrawLine(tip, tip + (Vector3.left + Vector3.back) * 0.3f);
                    Gizmos.DrawLine(tip, tip + (Vector3.right + Vector3.back) * 0.3f);
                    break;
                case Example.Grid:
                    for (int i = -4; i <= 4; i++)
                    {
                        Gizmos.DrawLine(new Vector3(i, 0f, -4f), new Vector3(i, 0f, 4f));
                        Gizmos.DrawLine(new Vector3(-4f, 0f, i), new Vector3(4f, 0f, i));
                    }

                    Gizmos.DrawWireCube(new Vector3(0.5f, 0f, 0.5f), new Vector3(1f, 0.1f, 1f));
                    break;
                case Example.Bounds:
                    Gizmos.DrawWireCube(boundsCenter, boundsSize);
                    break;
                case Example.SpawnArea:
                    Vector3 size = new Vector3(radius * 2f, height, radius * 2f);
                    Gizmos.DrawWireCube(Vector3.zero, size);

                    Gizmos.color = new Color(color.r, color.g, color.b, 0.15f);
                    Gizmos.DrawCube(Vector3.zero, size);
                    break;
                case Example.Capsule:
                case Example.Cylinder:
                case Example.Cone:
                    DrawVolume();
                    break;
                case Example.Bezier:
                    Vector3 previous = Vector3.zero;

                    for (int i = 1; i <= segments; i++)
                    {
                        float t = i / (float)segments;
                        float u = 1f - t;
                        Vector3 next = 3f * u * u * t * controlA + 3f * u * t * t * controlB + t * t * t * end;
                        Gizmos.DrawLine(previous, next);
                        previous = next;
                    }
                    break;
                case Example.LocalAxes:
                    Gizmos.color = Color.red;
                    Gizmos.DrawRay(Vector3.zero, Vector3.right);
                    Gizmos.color = Color.green;
                    Gizmos.DrawRay(Vector3.zero, Vector3.up);
                    Gizmos.color = Color.blue;
                    Gizmos.DrawRay(Vector3.zero, Vector3.forward);
                    break;
                case Example.Distance:
                    Gizmos.DrawLine(Vector3.zero, end);
                    Gizmos.DrawWireSphere(end, 0.1f);
                    break;
                case Example.CameraFrustum:
                    Gizmos.DrawFrustum(Vector3.zero, 60f, height, 0.1f, 16f / 9f);
                    break;
                case Example.Mesh:
                    if (mesh != null)
                        Gizmos.DrawWireMesh(mesh, Vector3.zero);
                    break;
            }
        }

        private void DrawRaycast()
        {
            Gizmos.matrix = Matrix4x4.identity;
            Vector3 origin = transform.position;
            Vector3 direction = transform.forward;

            if (Physics.Raycast(origin, direction, out RaycastHit hit, height))
            {
                Gizmos.DrawLine(origin, hit.point);
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(hit.point, 0.08f);
                Gizmos.DrawRay(hit.point, hit.normal);
            }
            else
                Gizmos.DrawRay(origin, direction * height);
        }

        private void DrawTrajectory()
        {
            Gizmos.matrix = Matrix4x4.identity;
            Vector3 initial = transform.TransformDirection(velocity);
            Vector3 previous = transform.position;

            for (int i = 1; i <= segments; i++)
            {
                float t = i * 2f / segments;
                Vector3 point = transform.position + initial * t + 0.5f * Physics.gravity * t * t;
                Gizmos.DrawLine(previous, point);
                previous = point;
            }
        }

        private void DrawVolume()
        {
            bool capsule = mode == Example.Capsule;
            bool cone = mode == Example.Cone;
            float offset = capsule ? Mathf.Max(0f, height * 0.5f - radius) : height * 0.5f;
            Vector3 top = Vector3.up * offset;
            DrawArc(-top, Vector3.forward, Vector3.right, 0f, 360f);

            if (!cone)
                DrawArc(top, Vector3.forward, Vector3.right, 0f, 360f);

            for (int i = 0; i < 4; i++)
            {
                Vector3 side = Circle(i * 90f);
                Gizmos.DrawLine(-top + side * radius, cone ? top : top + side * radius);

                if (capsule && i < 2)
                {
                    DrawArc(top, side, Vector3.up, 0f, 180f);
                    DrawArc(-top, side, Vector3.down, 0f, 180f);
                }
            }
        }

        private static Vector3 Circle(float degrees)
        {
            return Quaternion.AngleAxis(degrees, Vector3.up) * Vector3.forward;
        }

        private void DrawArc(Vector3 center, Vector3 x, Vector3 y, float start, float sweep)
        {
            Vector3 previous = center;

            for (int i = 0; i <= segments; i++)
            {
                float radians = (start + sweep * i / segments) * Mathf.Deg2Rad;
                Vector3 next = center + radius * (x * Mathf.Cos(radians) + y * Mathf.Sin(radians));

                if (i > 0)
                    Gizmos.DrawLine(previous, next);

                previous = next;
            }
        }

        void OnDrawGizmos()
        {
            if (alwaysVisible)
                Draw();
        }

        void OnDrawGizmosSelected()
        {
            if (!alwaysVisible)
                Draw();
        }
    }
}
