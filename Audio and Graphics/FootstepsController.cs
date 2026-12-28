using UnityEngine;

/// <summary>Plays randomized footstep sounds at random intervals while the character is walking.</summary>
[RequireComponent(typeof(AudioSource))]
public class FootstepsController : MonoBehaviour
{
    [SerializeField] AudioClip[] footstepClips;
    [Header("Timing")]
    [SerializeField] float minStepInterval = 0.3f;
    [SerializeField] float maxStepInterval = 0.6f;
    [Header("Variation")]
    [SerializeField] Vector2 pitchRange = new Vector2(0.9f, 1.1f);
    [SerializeField] Vector2 volumeRange = new Vector2(0.8f, 1f);

    private AudioSource audioSource;
    private bool isWalking;
    private float nextStepTime;
    private int lastClipIndex = -1;


    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!isWalking || Time.time < nextStepTime)
            return;

        PlayStep();
        nextStepTime = Time.time + Random.Range(minStepInterval, maxStepInterval);
    }

    /// <summary>Call it when the character starts walking.</summary>
    public void StartWalking()
    {
        isWalking = true;
    }

    /// <summary>Call it when the character stops walking.</summary>
    public void StopWalking()
    {
        isWalking = false;
    }

    private void PlayStep()
    {
        if (footstepClips.Length == 0)
            return;

        int clipIndex = Random.Range(0, footstepClips.Length);

        // Avoids playing the same clip twice in a row
        if (footstepClips.Length > 1 && clipIndex == lastClipIndex)
            clipIndex = (clipIndex + 1) % footstepClips.Length;

        lastClipIndex = clipIndex;

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(footstepClips[clipIndex], Random.Range(volumeRange.x, volumeRange.y));
    }
}
