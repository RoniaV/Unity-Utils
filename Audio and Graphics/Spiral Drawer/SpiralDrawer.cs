using System;
using System.Collections;
using UnityEngine;

/// <summary>Draws a spiral with a LineRenderer that starts at one point and winds in towards another one.</summary>
[RequireComponent(typeof(LineRenderer))]
public class SpiralDrawer : MonoBehaviour
{
    public event Action OnDrawingEnded;

    public bool IsDrawing { get; private set; }

    [SerializeField, Min(2)] int pointCount = 50;
    [Tooltip("Distance the spiral gets closer to its center on every turn. Smaller values give more turns.")]
    [SerializeField] float turnDistance = 0.25f;
    [Tooltip("Seconds the spiral takes to be drawn. 0 draws it at once.")]
    [SerializeField] float drawDuration = 0.3f;
    [SerializeField] bool clockwise = false;

    private LineRenderer lineRenderer;
    private Coroutine drawRoutine;


    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
    }

    /// <summary>Draws a spiral that starts at startPosition and ends at endPosition, which is its center.</summary>
    public void Draw(Vector3 startPosition, Vector3 endPosition)
    {
        if (drawRoutine != null)
            StopCoroutine(drawRoutine);

        drawRoutine = StartCoroutine(DrawRoutine(CalculatePoints(startPosition, endPosition)));
    }

    public void Clear()
    {
        if (drawRoutine != null)
            StopCoroutine(drawRoutine);

        drawRoutine = null;
        IsDrawing = false;
        lineRenderer.positionCount = 0;
    }

    private Vector3[] CalculatePoints(Vector3 startPosition, Vector3 endPosition)
    {
        Vector3 direction = startPosition - endPosition;
        float distance = direction.magnitude;

        // The first point is on the start position, so the angle starts pointing at it from the center
        float startAngle = Mathf.Atan2(direction.y, direction.x);
        float turns = distance / turnDistance;
        float angleStep = 2f * Mathf.PI * turns / (pointCount - 1) * (clockwise ? -1f : 1f);

        Vector3[] points = new Vector3[pointCount];

        for (int i = 0; i < pointCount; i++)
        {
            float progress = (float)i / (pointCount - 1);
            float radius = Mathf.Lerp(distance, 0f, progress);
            float angle = startAngle + angleStep * i;

            points[i] = new Vector3(
                endPosition.x + radius * Mathf.Cos(angle),
                endPosition.y + radius * Mathf.Sin(angle),
                Mathf.Lerp(startPosition.z, endPosition.z, progress));
        }

        return points;
    }

    private IEnumerator DrawRoutine(Vector3[] points)
    {
        IsDrawing = true;

        lineRenderer.positionCount = 1;
        lineRenderer.SetPosition(0, points[0]);

        int revealedPoints = 1;
        float elapsed = 0f;

        // The points shown depend on the elapsed time, so the duration is respected at any frame rate
        while (revealedPoints < points.Length)
        {
            elapsed += Time.deltaTime;

            int pointsToShow = drawDuration > 0f
                ? 1 + Mathf.FloorToInt(elapsed / drawDuration * (points.Length - 1))
                : points.Length;

            pointsToShow = Mathf.Min(pointsToShow, points.Length);

            if (pointsToShow > revealedPoints)
            {
                lineRenderer.positionCount = pointsToShow;

                for (int i = revealedPoints; i < pointsToShow; i++)
                    lineRenderer.SetPosition(i, points[i]);

                revealedPoints = pointsToShow;
            }

            yield return null;
        }

        IsDrawing = false;
        drawRoutine = null;

        OnDrawingEnded?.Invoke();
    }
}
