using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Plays chat conversations: shows the messages of each participant one by one, like a messaging app.</summary>
public class ChatController : MonoBehaviour
{
    public event Action<ChatMessage> MessageShown;
    public event Action<ChatConversation> ConversationEnded;

    public bool IsPlaying { get; private set; }

    [Tooltip("Parent of the message rows. It needs a Vertical Layout Group (see the README).")]
    [SerializeField] RectTransform content;
    [Tooltip("Optional. If assigned, the chat scrolls down when a message appears.")]
    [SerializeField] ScrollRect scrollRect;
    [Header("Timing")]
    [SerializeField] float defaultTypingDelay = 1.5f;
    [SerializeField] float delayBetweenMessages = 0.5f;
    [Header("Messages written by the player")]
    [Tooltip("Text that shows what the player is writing.")]
    [SerializeField] LeftElidedText composeText;
    [SerializeField] InputActionReference typeAction;
    [SerializeField, Min(1)] int charactersPerPress = 1;
    [Header("Events")]
    [SerializeField] UnityEvent onMessageShown;
    [SerializeField] UnityEvent onCharacterTyped;

    private readonly Queue<ChatConversation> pendingConversations = new Queue<ChatConversation>();
    private Coroutine playRoutine;
    private RectTransform typingIndicatorRow;


    void OnEnable()
    {
        if (typeAction != null)
            typeAction.action.Enable();
    }

    /// <summary>Plays a conversation. If another one is playing, it starts when that one ends.</summary>
    public void Play(ChatConversation conversation)
    {
        pendingConversations.Enqueue(conversation);

        if (playRoutine == null)
            playRoutine = StartCoroutine(PlayRoutine());
    }

    /// <summary>Stops playing and discards the queued conversations. The messages already shown stay.</summary>
    public void Stop()
    {
        if (playRoutine != null)
            StopCoroutine(playRoutine);

        playRoutine = null;
        IsPlaying = false;
        pendingConversations.Clear();

        if (typingIndicatorRow != null)
            Destroy(typingIndicatorRow.gameObject);

        if (composeText != null)
            composeText.Text = "";
    }

    /// <summary>Removes every message from the chat.</summary>
    public void Clear()
    {
        for (int i = content.childCount - 1; i >= 0; i--)
            Destroy(content.GetChild(i).gameObject);
    }

    private IEnumerator PlayRoutine()
    {
        IsPlaying = true;

        while (pendingConversations.Count > 0)
        {
            ChatConversation conversation = pendingConversations.Dequeue();

            foreach (ChatMessage message in conversation.messages)
            {
                yield return ShowMessageRoutine(message);
                yield return new WaitForSeconds(delayBetweenMessages);
            }

            ConversationEnded?.Invoke(conversation);
        }

        IsPlaying = false;
        playRoutine = null;
    }

    private IEnumerator ShowMessageRoutine(ChatMessage message)
    {
        switch (message.Mode)
        {
            case ChatMessageMode.Automatic:
                yield return ShowTypingIndicatorRoutine(message);
                break;
            case ChatMessageMode.TypedByPlayer:
                yield return TypeByPlayerRoutine(message.Text);
                break;
        }

        ChatBubble bubble = CreateBubble(message);

        onMessageShown.Invoke();
        MessageShown?.Invoke(message);

        yield return ScrollToBottomRoutine();

        if (message.Mode == ChatMessageMode.Reply)
            yield return WaitForClickRoutine(bubble);
    }

    private IEnumerator ShowTypingIndicatorRoutine(ChatMessage message)
    {
        float delay = message.TypingDelay >= 0f ? message.TypingDelay : defaultTypingDelay;
        GameObject indicatorPrefab = message.Participant.typingIndicatorPrefab;

        if (indicatorPrefab != null)
        {
            typingIndicatorRow = CreateRow(message.Participant.side);
            Instantiate(indicatorPrefab, typingIndicatorRow);

            yield return ScrollToBottomRoutine();
        }

        yield return new WaitForSeconds(delay);

        if (typingIndicatorRow != null)
            Destroy(typingIndicatorRow.gameObject);
    }

    private IEnumerator TypeByPlayerRoutine(string text)
    {
        int typedCharacters = 0;
        composeText.Text = "";

        while (typedCharacters < text.Length)
        {
            while (!typeAction.action.WasPressedThisFrame())
                yield return null;

            typedCharacters = Mathf.Min(typedCharacters + charactersPerPress, text.Length);
            composeText.Text = text.Substring(0, typedCharacters);

            onCharacterTyped.Invoke();
        }

        // The message is sent: the text field is cleared and the bubble appears
        composeText.Text = "";
    }

    private IEnumerator WaitForClickRoutine(ChatBubble bubble)
    {
        bool clicked = false;
        Action onClicked = () => clicked = true;

        bubble.Clicked += onClicked;
        yield return new WaitUntil(() => clicked);
        bubble.Clicked -= onClicked;
    }

    private IEnumerator ScrollToBottomRoutine()
    {
        if (scrollRect == null)
            yield break;

        // The layout is updated at the end of the frame, so the scroll has to wait for it
        yield return null;
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        scrollRect.verticalNormalizedPosition = 0f;
    }

    private ChatBubble CreateBubble(ChatMessage message)
    {
        RectTransform row = CreateRow(message.Participant.side);
        ChatBubble bubble = Instantiate(message.Participant.bubblePrefab, row);
        bubble.SetText(message.Text);

        return bubble;
    }

    // Every message goes in a row that aligns it to the left or to the right of the chat
    private RectTransform CreateRow(ChatSide side)
    {
        GameObject rowObject = new GameObject($"{side} Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        rowObject.transform.SetParent(content, false);

        HorizontalLayoutGroup layout = rowObject.GetComponent<HorizontalLayoutGroup>();
        layout.childAlignment = side == ChatSide.Left ? TextAnchor.UpperLeft : TextAnchor.UpperRight;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        return (RectTransform)rowObject.transform;
    }
}
