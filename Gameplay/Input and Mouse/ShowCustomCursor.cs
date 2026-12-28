using UnityEngine;

/// <summary>Replaces the mouse cursor image. Forces the software cursor in WebGL, where the hardware one gave problems.</summary>
public class ShowCustomCursor : MonoBehaviour
{
    [SerializeField] Texture2D cursorTexture;
    [Tooltip("Pixel of the texture that acts as the click point.")]
    [SerializeField] Vector2 hotspot = Vector2.zero;


    void Awake()
    {
#if UNITY_WEBGL
        Cursor.SetCursor(cursorTexture, hotspot, CursorMode.ForceSoftware);
#else
        Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
#endif
    }
}
