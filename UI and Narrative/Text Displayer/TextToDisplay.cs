using UnityEngine;

/// <summary>Asset with the sentences of a text and, optionally, the name of who says it and a sound for each sentence.</summary>
[CreateAssetMenu(fileName = "New Text", menuName = "Scriptable Objects/Text To Display")]
public class TextToDisplay : ScriptableObject
{
    [SerializeField] string speakerName;
    [TextArea(3, 10)]
    [SerializeField] string[] sentences;
    [Header("Custom Sound")]
    [Tooltip("Every AudioClip is played once at the beginning of the sentence with the same index.")]
    [SerializeField] AudioClip[] soundsLinkedWithSentences;


    public string SpeakerName => speakerName;
    public string[] Sentences => sentences;
    public AudioClip[] SoundsLinkedWithSentences => soundsLinkedWithSentences;
}
