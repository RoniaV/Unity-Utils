using System;
using System.Collections;
using UnityEngine;

/// <summary>Zooms an orthographic camera towards a target position. Limited to 2D (orthographic) cameras.</summary>
public class CameraZoom : MonoBehaviour
{
    public event Action OnZoomEnded;

    [SerializeField] Camera targetCamera;
    [SerializeField] float zoomDuration = 1f;
    [SerializeField] float zoomedSize = 2f;
    [SerializeField] AnimationCurve zoomCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Vector3 originalPosition;
    private float originalSize;
    private bool isZoomed;
    private Coroutine zoomRoutine;


    void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    /// <summary>Zooms in and centers the camera on the given world position.</summary>
    public void ZoomToTarget(Vector3 target)
    {
        // The original state is stored only on the first zoom, so ResetZoom always returns to it
        if (!isZoomed)
        {
            originalPosition = targetCamera.transform.position;
            originalSize = targetCamera.orthographicSize;
            isZoomed = true;
        }

        StartZoom(target, zoomedSize);
    }

    /// <summary>Returns the camera to the position and size it had before the first zoom.</summary>
    public void ResetZoom()
    {
        if (!isZoomed)
            return;

        isZoomed = false;
        StartZoom(originalPosition, originalSize);
    }

    private void StartZoom(Vector3 position, float size)
    {
        if (zoomRoutine != null)
            StopCoroutine(zoomRoutine);

        zoomRoutine = StartCoroutine(ZoomRoutine(position, size));
    }

    private IEnumerator ZoomRoutine(Vector3 endPosition, float endSize)
    {
        Transform cameraTransform = targetCamera.transform;
        Vector3 startPosition = cameraTransform.position;
        float startSize = targetCamera.orthographicSize;

        // The camera keeps its own depth
        endPosition.z = startPosition.z;

        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            float t = zoomCurve.Evaluate(elapsed / zoomDuration);

            cameraTransform.position = Vector3.LerpUnclamped(startPosition, endPosition, t);
            targetCamera.orthographicSize = Mathf.LerpUnclamped(startSize, endSize, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        cameraTransform.position = endPosition;
        targetCamera.orthographicSize = endSize;
        zoomRoutine = null;

        OnZoomEnded?.Invoke();
    }
}
