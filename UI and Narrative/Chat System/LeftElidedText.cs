using TMPro;
using UnityEngine;

/// <summary>
/// Shows the end of a text that does not fit in its box, like the message field of a chat app:
/// the part that overflows is cut on the left, so the last typed characters stay visible.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class LeftElidedText : MonoBehaviour
{
    public string Text
    {
        get => fullText;
        set
        {
            if (fullText == value)
                return;

            fullText = value;
            Refresh();
        }
    }

    [Tooltip("Set Wrapping to Disabled and Overflow to Overflow in the TextMeshPro component.")]
    [SerializeField, TextArea] string fullText = "";

    private TextMeshProUGUI textMesh;


    void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        Refresh();
    }

    void OnRectTransformDimensionsChange()
    {
        if (textMesh != null)
            Refresh();
    }

    private void Refresh()
    {
        if (textMesh == null)
            return;

        float availableWidth = textMesh.rectTransform.rect.width - textMesh.margin.x - textMesh.margin.z;

        // Before the first layout the width is 0, so the text is left as is
        if (availableWidth <= 0f || TextFits(fullText, availableWidth))
        {
            textMesh.text = fullText;
            return;
        }

        // Binary search for the longest ending of the text that fits
        int low = 0;
        int high = fullText.Length;

        while (low < high)
        {
            int middle = (low + high) / 2;

            if (TextFits(fullText.Substring(middle), availableWidth))
                high = middle;
            else
                low = middle + 1;
        }

        textMesh.text = fullText.Substring(low);
    }

    private bool TextFits(string text, float availableWidth)
    {
        return string.IsNullOrEmpty(text) || textMesh.GetPreferredValues(text).x <= availableWidth;
    }
}
