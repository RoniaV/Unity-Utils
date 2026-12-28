using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Raises an event when this 3D collider hits, or enters the trigger of, an object in the selected layers.</summary>
[RequireComponent(typeof(Collider))]
public class CollisionEvent3D : MonoBehaviour
{
    public event Action<GameObject> Collided;

    [SerializeField] LayerMask collisionLayers;
    [SerializeField] UnityEvent onCollision;


    void OnCollisionEnter(Collision collision)
    {
        HandleCollision(collision.gameObject);
    }

    void OnTriggerEnter(Collider other)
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
