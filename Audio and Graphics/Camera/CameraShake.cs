using System.Collections;
using UnityEngine;

/// <summary>Shakes the camera with smooth noise that fades out over time.</summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake I { get; private set; }

    [SerializeField] float frequency = 25f;
    [Tooltip("Shake strength over the shake duration (X: normalized time, Y: strength multiplier).")]
    [SerializeField] AnimationCurve falloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);
    [SerializeField] bool useUnscaledTime = false;

    private Vector3 originalLocalPosition;
    private Coroutine shakeRoutine;


    void Awake()
    {
        I = this;
    }

    void OnDisable()
    {
        StopShake();
    }

    void OnDestroy()
    {
        if (I == this)
            I = null;
    }

    /// <summary>Starts a shake. A new shake replaces the one in progress.</summary>
    public void Shake(float duration, float magnitude)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);
        else
            originalLocalPosition = transform.localPosition;

        shakeRoutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    public void StopShake()
    {
        if (shakeRoutine == null)
            return;

        StopCoroutine(shakeRoutine);
        shakeRoutine = null;
        transform.localPosition = originalLocalPosition;
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float seed = Random.value * 100f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float strength = magnitude * falloff.Evaluate(elapsed / duration);
            float noiseTime = elapsed * frequency;
            float offsetX = (Mathf.PerlinNoise(seed, noiseTime) * 2f - 1f) * strength;
            float offsetY = (Mathf.PerlinNoise(seed + 50f, noiseTime) * 2f - 1f) * strength;

            transform.localPosition = originalLocalPosition + new Vector3(offsetX, offsetY, 0f);

            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            yield return null;
        }

        StopShake();
    }
}
