using UnityEngine;

public enum ChatSide
{
    Left,
    Right
}

/// <summary>Someone who talks in a chat: name, side of the chat and the prefabs used for their messages.</summary>
[CreateAssetMenu(fileName = "ChatParticipant", menuName = "Scriptable Objects/Chat Participant")]
public class ChatParticipant : ScriptableObject
{
    [field: SerializeField] public string displayName { get; private set; }
    [field: SerializeField] public ChatSide side { get; private set; }
    [field: SerializeField] public ChatBubble bubblePrefab { get; private set; }
    [field: Tooltip("Optional. Shown while this participant is 'writing' a message, e.g. three animated dots.")]
    [field: SerializeField] public GameObject typingIndicatorPrefab { get; private set; }
}
