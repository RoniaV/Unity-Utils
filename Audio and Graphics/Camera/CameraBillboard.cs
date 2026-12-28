using UnityEngine;

/// <summary>Copies the main camera rotation so the object (e.g. a sprite) always faces the camera.</summary>
public class CameraBillboard : MonoBehaviour
{
    [Tooltip("If disabled, the object only faces the camera once, when it starts.")]
    [SerializeField] bool continuous = false;

    private Transform cameraTransform;


    void Start()
    {
        cameraTransform = Camera.main.transform;
        FaceCamera();

        enabled = continuous;
    }

    void LateUpdate()
    {
        FaceCamera();
    }

    private void FaceCamera()
    {
        transform.rotation = cameraTransform.rotation;
    }
}
