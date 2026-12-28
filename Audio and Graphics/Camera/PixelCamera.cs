using UnityEngine;
using UnityEngine.UI;

/// <summary>Lowers the rendered resolution to get a pixelated look. The camera renders to a texture shown in a RawImage.</summary>
[RequireComponent(typeof(Camera))]
public class PixelCamera : MonoBehaviour
{
    public enum PixelScreenMode
    {
        FixedResolution,
        ScaleFactor
    }

    [Header("Screen scaling")]
    [SerializeField] PixelScreenMode mode = PixelScreenMode.FixedResolution;
    [SerializeField] Vector2Int targetResolution = new Vector2Int(256, 144);
    [Tooltip("Used in ScaleFactor mode: the screen size is divided by this value.")]
    [SerializeField, Min(1)] int scaleFactor = 4;
    [Header("Display")]
    [SerializeField] RawImage display;

    private Camera renderCamera;
    private RenderTexture renderTexture;
    private int screenWidth;
    private int screenHeight;


    void Awake()
    {
        renderCamera = GetComponent<Camera>();
    }

    void Start()
    {
        Init();
    }

    void Update()
    {
        if (HasScreenResized())
            Init();
    }

    void OnDestroy()
    {
        ReleaseTexture();
    }

    public void Init()
    {
        screenWidth = Screen.width;
        screenHeight = Screen.height;

        int width = mode == PixelScreenMode.FixedResolution ? targetResolution.x : screenWidth / scaleFactor;
        int height = mode == PixelScreenMode.FixedResolution ? targetResolution.y : screenHeight / scaleFactor;

        // The previous texture is released first, otherwise every resize would leak one
        ReleaseTexture();

        renderTexture = new RenderTexture(Mathf.Max(1, width), Mathf.Max(1, height), 24)
        {
            filterMode = FilterMode.Point,
            antiAliasing = 1
        };

        renderCamera.targetTexture = renderTexture;
        display.texture = renderTexture;
    }

    private bool HasScreenResized()
    {
        return Screen.width != screenWidth || Screen.height != screenHeight;
    }

    private void ReleaseTexture()
    {
        if (renderTexture == null)
            return;

        renderCamera.targetTexture = null;
        renderTexture.Release();
        Destroy(renderTexture);
        renderTexture = null;
    }
}
