using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Assigns the main camera to a Screen Space - Camera canvas, including after loading a new scene.</summary>
[RequireComponent(typeof(Canvas))]
public class SetCameraToCanvas : MonoBehaviour
{
    private Canvas canvas;


    void Awake()
    {
        canvas = GetComponent<Canvas>();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        AssignCamera();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AssignCamera();
    }

    private void AssignCamera()
    {
        canvas.worldCamera = Camera.main;
    }
}
