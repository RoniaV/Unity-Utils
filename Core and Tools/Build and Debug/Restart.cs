using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>Reloads the active scene with a key press. Meant for quick tests in the editor and development builds.</summary>
public class Restart : MonoBehaviour
{
    [SerializeField] InputAction restartAction;
    [Tooltip("If enabled, the script does nothing in release builds.")]
    [SerializeField] bool developmentOnly = true;


    void Reset()
    {
        restartAction = new InputAction("Restart", binding: "<Keyboard>/r");
    }

    void Awake()
    {
        if (developmentOnly && !Debug.isDebugBuild)
            enabled = false;
    }

    void OnEnable()
    {
        restartAction.performed += OnRestartPerformed;
        restartAction.Enable();
    }

    void OnDisable()
    {
        restartAction.performed -= OnRestartPerformed;
        restartAction.Disable();
    }

    private void OnRestartPerformed(InputAction.CallbackContext context)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
