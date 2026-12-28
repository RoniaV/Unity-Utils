using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Closes the application with a key press (Escape by default). It can also be called from a UI button.</summary>
public class QuitApp : MonoBehaviour
{
    [SerializeField] InputAction quitAction;


    void Reset()
    {
        quitAction = new InputAction("Quit", binding: "<Keyboard>/escape");
    }

    void Awake()
    {
        // Browsers do not allow closing the page from the build
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            enabled = false;
    }

    void OnEnable()
    {
        quitAction.performed += OnQuitPerformed;
        quitAction.Enable();
    }

    void OnDisable()
    {
        quitAction.performed -= OnQuitPerformed;
        quitAction.Disable();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnQuitPerformed(InputAction.CallbackContext context)
    {
        Quit();
    }
}
