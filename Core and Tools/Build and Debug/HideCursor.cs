using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>Hides the mouse cursor (e.g. while recording the screen in the editor) and lets you toggle it with a key.</summary>
public class HideCursor : MonoBehaviour
{
    [SerializeField] bool onlyInEditor = true;
    [SerializeField] InputAction toggleAction;

    private bool isHidden = true;


    void Reset()
    {
        toggleAction = new InputAction("Toggle Cursor", binding: "<Keyboard>/h");
    }

    void Awake()
    {
        if (onlyInEditor && !Application.isEditor)
            enabled = false;
    }

    void OnEnable()
    {
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
        toggleAction.performed += OnTogglePerformed;
        toggleAction.Enable();

        ApplyVisibility();
    }

    void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        toggleAction.performed -= OnTogglePerformed;
        toggleAction.Disable();

        Cursor.visible = true;
    }

    private void OnActiveSceneChanged(Scene previousScene, Scene newScene)
    {
        ApplyVisibility();
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        isHidden = !isHidden;
        ApplyVisibility();
    }

    private void ApplyVisibility()
    {
        Cursor.visible = !isHidden;
    }
}
