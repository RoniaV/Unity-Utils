using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Shows texts on screen sentence by sentence, with optional open and close animations, typewriter effect and sounds.</summary>
public class TextDisplayer : MonoBehaviour
{
    public event Action OnEndDisplaying;

    public bool IsTyping { get; private set; }
    public bool IsOpen { get; private set; }

    [Header("GUI Elements")]
    [Tooltip("Optional. Shows the name of who says the text.")]
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI text;
    [Tooltip("Optional. Shown when a sentence is complete. Its Button should call Continue.")]
    [SerializeField] GameObject continueButton;
    [Header("Display Settings")]
    [Tooltip("0 shows every sentence at once.")]
    [SerializeField] float charactersPerSecond = 10f;
    [Tooltip("Seconds before the next sentence when no continue button is used.")]
    [SerializeField] float delayBetweenSentences = 0f;
    [Tooltip("Wait for Continue to show the next sentence.")]
    [SerializeField] bool useContinueButton = true;
    [Tooltip("Clear the text before displaying the next sentence.")]
    [SerializeField] bool clearTextBeforeDisplay = true;
    [Header("Animations (optional)")]
    [SerializeField] Animator animator;
    [SerializeField] string openTriggerName = "Open";
    [SerializeField] string closeTriggerName = "Close";
    [Header("Sounds (optional)")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] typingSounds;
    [Tooltip("A typing sound is played every this many characters.")]
    [SerializeField, Min(1)] int charactersPerSound = 2;

    private Coroutine displayRoutine;
    private bool isWaitingForContinue;
    private bool skipRequested;
    private bool continueRequested;


    /// <summary>Shows a text from its first sentence. If another one is being shown, it is replaced.</summary>
    public void DisplayText(TextToDisplay textToDisplay)
    {
        if (displayRoutine != null)
            StopCoroutine(displayRoutine);

        displayRoutine = StartCoroutine(DisplayRoutine(textToDisplay));
    }

    /// <summary>Completes the sentence that is being typed or, if it is complete, goes to the next one. Meant for the continue button or an input.</summary>
    public void Continue()
    {
        if (IsTyping)
            skipRequested = true;
        else if (isWaitingForContinue)
            continueRequested = true;
    }

    public void CloseGUI()
    {
        if (displayRoutine != null)
            StopCoroutine(displayRoutine);

        displayRoutine = null;
        IsTyping = false;
        isWaitingForContinue = false;

        if (continueButton != null)
            continueButton.SetActive(false);

        if (!IsOpen)
            return;

        IsOpen = false;
        SetTrigger(closeTriggerName);
    }

    private IEnumerator DisplayRoutine(TextToDisplay textToDisplay)
    {
        if (!IsOpen)
        {
            IsOpen = true;
            SetTrigger(openTriggerName);
        }

        if (nameText != null)
            nameText.text = textToDisplay.SpeakerName;

        text.text = "";

        for (int i = 0; i < textToDisplay.Sentences.Length; i++)
        {
            PlayLinkedSound(textToDisplay, i);
            yield return TypeSentenceRoutine(textToDisplay.Sentences[i]);

            if (useContinueButton && continueButton != null)
                yield return WaitForContinueRoutine();
            else
                yield return new WaitForSeconds(delayBetweenSentences);
        }

        OnEndDisplaying?.Invoke();
        CloseGUI();
    }

    private IEnumerator TypeSentenceRoutine(string sentence)
    {
        IsTyping = true;
        skipRequested = false;

        // With maxVisibleCharacters the text is set once, so rich text tags are never shown half written
        int firstCharacter = clearTextBeforeDisplay ? 0 : text.textInfo.characterCount;
        text.text = clearTextBeforeDisplay ? sentence : text.text + sentence;
        text.ForceMeshUpdate();

        int totalCharacters = text.textInfo.characterCount;
        int visibleCharacters = firstCharacter;
        float elapsed = 0f;

        text.maxVisibleCharacters = visibleCharacters;

        while (visibleCharacters < totalCharacters && !skipRequested)
        {
            elapsed += Time.deltaTime;

            int charactersToShow = charactersPerSecond > 0f
                ? firstCharacter + Mathf.FloorToInt(elapsed * charactersPerSecond)
                : totalCharacters;

            if (charactersToShow > visibleCharacters)
            {
                visibleCharacters = Mathf.Min(charactersToShow, totalCharacters);
                text.maxVisibleCharacters = visibleCharacters;

                PlayTypingSound(visibleCharacters);
            }

            yield return null;
        }

        text.maxVisibleCharacters = totalCharacters;
        IsTyping = false;
    }

    private IEnumerator WaitForContinueRoutine()
    {
        continueRequested = false;
        isWaitingForContinue = true;
        continueButton.SetActive(true);

        yield return new WaitUntil(() => continueRequested);

        isWaitingForContinue = false;
        continueButton.SetActive(false);
    }

    private void PlayLinkedSound(TextToDisplay textToDisplay, int sentenceIndex)
    {
        AudioClip[] clips = textToDisplay.SoundsLinkedWithSentences;

        if (audioSource == null || clips == null || sentenceIndex >= clips.Length || clips[sentenceIndex] == null)
            return;

        audioSource.PlayOneShot(clips[sentenceIndex]);
    }

    private void PlayTypingSound(int visibleCharacters)
    {
        if (audioSource == null || typingSounds.Length == 0 || visibleCharacters % charactersPerSound != 0)
            return;

        audioSource.PlayOneShot(typingSounds[UnityEngine.Random.Range(0, typingSounds.Length)]);
    }

    private void SetTrigger(string triggerName)
    {
        if (animator != null)
            animator.SetTrigger(triggerName);
    }
}
