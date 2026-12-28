using System;
using UnityEngine;

/// <summary>Teleports the object to the opposite side of a WrapArea when it leaves it.</summary>
public class WrapAround : MonoBehaviour
{
    /// <summary>Raised after wrapping, with the displacement that was applied. Useful for moving a camera along.</summary>
    public event Action<Vector2> Wrapped;

    [SerializeField] WrapArea area;
    [SerializeField] bool wrapHorizontally = true;
    [SerializeField] bool wrapVertically = false;


    void LateUpdate()
    {
        Rect rect = area.WorldRect;
        Vector3 position = transform.position;
        Vector2 displacement = Vector2.zero;

        if (wrapHorizontally)
        {
            if (position.x < rect.xMin)
                displacement.x = rect.width;
            else if (position.x > rect.xMax)
                displacement.x = -rect.width;
        }

        if (wrapVertically)
        {
            if (position.y < rect.yMin)
                displacement.y = rect.height;
            else if (position.y > rect.yMax)
                displacement.y = -rect.height;
        }

        if (displacement == Vector2.zero)
            return;

        transform.position += (Vector3)displacement;
        Wrapped?.Invoke(displacement);
    }
}
