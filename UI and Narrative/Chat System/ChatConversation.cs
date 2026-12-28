using UnityEngine;

/// <summary>Asset with the messages of a conversation, played in order by a ChatController.</summary>
[CreateAssetMenu(fileName = "ChatConversation", menuName = "Scriptable Objects/Chat Conversation")]
public class ChatConversation : ScriptableObject
{
    [field: SerializeField] public ChatMessage[] messages { get; private set; }
}
