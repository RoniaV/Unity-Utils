using System.Collections;
using UnityEngine;

/// <summary>Destroys (or deactivates) the object once its particle system, including child systems, has finished.</summary>
[RequireComponent(typeof(ParticleSystem))]
public class ParticleAutoDestroy : MonoBehaviour
{
    [Tooltip("Deactivate the object instead of destroying it (useful for pooled objects).")]
    [SerializeField] bool deactivateInsteadOfDestroy = false;

    private ParticleSystem particles;


    void Awake()
    {
        particles = GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        StartCoroutine(WaitForParticlesToEnd());
    }

    private IEnumerator WaitForParticlesToEnd()
    {
        // Gives the system a frame to start emitting before checking if it is alive
        yield return null;
        yield return new WaitWhile(() => particles.IsAlive(true));

        if (deactivateInsteadOfDestroy)
            gameObject.SetActive(false);
        else
            Destroy(gameObject);
    }
}
