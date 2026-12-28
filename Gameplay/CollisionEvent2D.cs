using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Raises an event when this 2D collider hits, or enters the trigger of, an object in the selected layers.</summary>
[RequireComponent(typeof(Collider2D))]
public class CollisionEvent2D : MonoBehaviour
{
    public event Action<GameObject> Collided;

    [SerializeField] LayerMask collisionLayers;
    [SerializeField] UnityEvent onCollision;


    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if ((collisionLayers.value & (1 << other.layer)) == 0)
            return;

        onCollision.Invoke();
        Collided?.Invoke(other);
    }
}
