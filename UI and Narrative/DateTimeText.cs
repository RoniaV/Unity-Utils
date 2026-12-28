using System;
using TMPro;
using UnityEngine;

/// <summary>Shows the current date and/or time in a TextMeshPro text, using a standard .NET format string.</summary>
public class DateTimeText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [Tooltip("Standard .NET format: HH:mm:ss for the time, d for the short date, g for both.")]
    [SerializeField] string format = "HH:mm:ss";

    private string lastText;


    void Update()
    {
        string currentText = DateTime.Now.ToString(format);

        // The text is only updated when it changes, to avoid rebuilding it every frame
        if (currentText == lastText)
            return;

        lastText = currentText;
        text.text = currentText;
    }
}
