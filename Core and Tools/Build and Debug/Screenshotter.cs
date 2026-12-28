using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Saves a screenshot of the game view with a key press. Handy for store captures without a device or build.</summary>
public class Screenshotter : MonoBehaviour
{
    [SerializeField] InputAction screenshotAction;
    [Tooltip("Output folder. If empty, a 'Screenshots' folder next to the Assets folder is used.")]
    [SerializeField] string folderPath = "";
    [Tooltip("Multiplies the resolution of the captured image.")]
    [SerializeField, Min(1)] int superSize = 1;


    void Reset()
    {
        screenshotAction = new InputAction("Take Screenshot", binding: "<Keyboard>/f12");
    }

    void OnEnable()
    {
        screenshotAction.performed += OnScreenshotPerformed;
        screenshotAction.Enable();
    }

    void OnDisable()
    {
        screenshotAction.performed -= OnScreenshotPerformed;
        screenshotAction.Disable();
    }

    private void OnScreenshotPerformed(InputAction.CallbackContext context)
    {
        string folder = string.IsNullOrEmpty(folderPath)
            ? Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots")
            : folderPath;

        Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
        ScreenCapture.CaptureScreenshot(path, superSize);

        Debug.Log($"Screenshot saved to {path}");
    }
}
