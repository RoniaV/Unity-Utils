using UnityEngine;

/// <summary>Music-player style visualizer: resizes UI bars with the audio spectrum of an AudioSource.</summary>
public class AudioSpectrumVisualizer : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [Tooltip("Bars to resize. If empty, the direct children of this object are used.")]
    [SerializeField] RectTransform[] bars;
    [Header("Bar settings")]
    [SerializeField] float minHeight = 15f;
    [SerializeField] float maxHeight = 425f;
    [SerializeField] bool mirror;
    [Tooltip("Spectrum samples. Must be a power of two between 64 and 8192.")]
    [SerializeField] int sampleCount = 64;
    [SerializeField] float spectrumGain = 5f;
    [SerializeField, Range(0f, 1f)] float smoothness = 0.2f;

    private float[] spectrumData;


    void Awake()
    {
        if (bars == null || bars.Length == 0)
            bars = GetDirectChildren();

        spectrumData = new float[sampleCount];
    }

    void Update()
    {
        audioSource.GetSpectrumData(spectrumData, 0, FFTWindow.Rectangular);

        // Each bar reads one sample, so the bars beyond the sample count are ignored
        int barCount = Mathf.Min(bars.Length, spectrumData.Length);

        for (int i = 0; i < barCount; i++)
        {
            RectTransform bar = bars[mirror ? bars.Length - i - 1 : i];
            Vector2 size = bar.sizeDelta;

            float targetHeight = minHeight + spectrumData[i] * (maxHeight - minHeight) * spectrumGain;
            size.y = Mathf.Clamp(Mathf.Lerp(size.y, targetHeight, smoothness), minHeight, maxHeight);

            bar.sizeDelta = size;
        }
    }

    void OnValidate()
    {
        sampleCount = Mathf.ClosestPowerOfTwo(Mathf.Clamp(sampleCount, 64, 8192));
    }

    private RectTransform[] GetDirectChildren()
    {
        RectTransform[] children = new RectTransform[transform.childCount];

        for (int i = 0; i < children.Length; i++)
            children[i] = (RectTransform)transform.GetChild(i);

        return children;
    }
}
