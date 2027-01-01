using UnityEngine;

/// <summary>Template with the most used Gizmos calls for a component.</summary>
public class GizmosTemplate : MonoBehaviour
{
    [SerializeField] float radius = 1f;
    [SerializeField] Vector3 areaSize = new Vector3(2f, 1f, 2f);
    [SerializeField] Color color = Color.yellow;


    // Drawn all the time, whether the object is selected or not
    void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawWireSphere(transform.position, radius);

        // The image has to be in a folder called Gizmos, for example Assets/Gizmos/MyIcon.png
        Gizmos.DrawIcon(transform.position, "MyIcon.png", true);
    }

    // Drawn only while the object is selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(color.r, color.g, color.b, 0.3f);
        Gizmos.DrawSphere(transform.position, radius);

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * radius);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * radius);

        // The matrix makes the cube follow the position, rotation and scale of the object
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(Vector3.zero, areaSize);
        Gizmos.matrix = Matrix4x4.identity;

#if UNITY_EDITOR
        // Text in the Scene view. Handles is an editor class, so it can only be used inside this #if
        UnityEditor.Handles.Label(transform.position + Vector3.up * radius, name);
#endif
    }
}
