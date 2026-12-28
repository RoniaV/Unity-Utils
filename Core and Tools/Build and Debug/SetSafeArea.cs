using UnityEngine;

/// <summary>Fits a RectTransform to the device safe area. Mainly meant for mobile builds.</summary>
[RequireComponent(typeof(RectTransform))]
public class SetSafeArea : MonoBehaviour
{
    private RectTransform safeArea;
    private Rect lastSafeArea;
    private ScreenOrientation lastOrientation;


    void Awake()
    {
        safeArea = GetComponent<RectTransform>();
        AdjustSafeArea();
    }

    void Update()
    {
        if (Screen.orientation != lastOrientation || Screen.safeArea != lastSafeArea)
            AdjustSafeArea();
    }

    private void AdjustSafeArea()
    {
        Rect safeRect = Screen.safeArea;
        lastSafeArea = safeRect;
        lastOrientation = Screen.orientation;

        // Screen.safeArea is in device pixels, while offsetMin/offsetMax are in canvas units (they only match when the
        // Canvas Scaler factor is 1). Normalized anchors do not depend on the canvas scale, so they are used instead.
        // This assumes the RectTransform (or its parent) stretches over the whole screen: anchors min (0,0) and max (1,1).
        Vector2 anchorMin = safeRect.position;
        Vector2 anchorMax = safeRect.position + safeRect.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        safeArea.anchorMin = new Vector2(Mathf.Clamp01(anchorMin.x), Mathf.Clamp01(anchorMin.y));
        safeArea.anchorMax = new Vector2(Mathf.Clamp01(anchorMax.x), Mathf.Clamp01(anchorMax.y));
    }
}
