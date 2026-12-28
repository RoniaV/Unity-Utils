using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Message bubble. It grows with the text until a maximum width and can optionally work as a button.</summary>
[RequireComponent(typeof(LayoutElement))]
public class ChatBubble : MonoBehaviour
{
    public event Action Clicked;

    [SerializeField] TMP_Text label;
    [Tooltip("Optional. Needed for Reply messages.")]
    [SerializeField] Button button;
    [SerializeField] float maxWidth = 500f;
    [Tooltip("Horizontal space the bubble adds around the text (padding of its layout group).")]
    [SerializeField] float horizontalPadding = 40f;

    private LayoutElement layoutElement;


    void Awake()
    {
        layoutElement = GetComponent<LayoutElement>();

        if (button != null)
            button.onClick.AddListener(OnButtonClicked);
    }

    public void SetText(string text)
    {
        label.text = text;

        // The bubble is as wide as its text up to maxWidth. After that, the text wraps
        float textWidth = label.GetPreferredValues(text).x;
        layoutElement.preferredWidth = Mathf.Min(textWidth + horizontalPadding, maxWidth);
    }

    private void OnButtonClicked()
    {
        // A message can only be sent once
        button.interactable = false;
        Clicked?.Invoke();
    }
}
