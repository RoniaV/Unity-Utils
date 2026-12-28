using System;
using UnityEngine;

public enum ChatMessageMode
{
    /// <summary>Appears by itself after the typing indicator.</summary>
    Automatic,
    /// <summary>Appears as a button the player has to press to send it. The chat waits for it.</summary>
    Reply,
    /// <summary>The player writes it by pressing the type action, and it is sent when it is complete.</summary>
    TypedByPlayer
}

/// <summary>A single message of a conversation.</summary>
[Serializable]
public class ChatMessage
{
    [field: SerializeField] public ChatParticipant Participant { get; private set; }
    [field: SerializeField, TextArea(3, 10)] public string Text { get; private set; }
    [field: SerializeField] public ChatMessageMode Mode { get; private set; }
    [field: Tooltip("Seconds the typing indicator is shown in Automatic mode. A negative value uses the default of the ChatController.")]
    [field: SerializeField] public float TypingDelay { get; private set; } = -1f;
}
