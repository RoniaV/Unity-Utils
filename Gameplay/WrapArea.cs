using UnityEngine;

/// <summary>Defines the world rectangle that WrapAround objects use to wrap from one side to the other.</summary>
public class WrapArea : MonoBehaviour
{
    /// <summary>Area in world space, centered on this object.</summary>
    public Rect WorldRect => new Rect((Vector2)transform.position - size * 0.5f, size);

    [SerializeField] Vector2 size = new Vector2(20f, 12f);


    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, size);
    }
}
