using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Typing game logic: the player types the current word letter by letter and the script reports hits and mistakes.</summary>
public class Typer : MonoBehaviour
{
    public event Action OnCorrectLetter;
    public event Action OnWrongLetter;
    public event Action OnWordCompleted;

    public bool IsTyping => word != null && index < word.Length;

    [SerializeField] TextMeshProUGUI wordOutput;
    [SerializeField] bool caseSensitive = true;
    [Tooltip("Spaces are shown with this character so they are visible.")]
    [SerializeField] char spaceSymbol = '_';

    private string word;
    private int index;


    void OnEnable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput += OnTextInput;
    }

    void OnDisable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput -= OnTextInput;
    }

    /// <summary>Sets the word (or phrase) to type and shows it. A line break in the word is typed with space or Enter.</summary>
    public void SetCurrentWord(string newWord)
    {
        word = newWord;
        index = 0;

        UpdateOutput();
    }

    private void OnTextInput(char typedLetter)
    {
        if (!IsTyping)
            return;

        // Ignores backspace, tab and other non-printable keys, but accepts Enter
        if (char.IsControl(typedLetter) && !IsLineBreak(typedLetter))
            return;

        if (!Matches(typedLetter, word[index]))
        {
            OnWrongLetter?.Invoke();
            return;
        }

        index++;
        UpdateOutput();
        OnCorrectLetter?.Invoke();

        if (!IsTyping)
            OnWordCompleted?.Invoke();
    }

    private bool Matches(char typedLetter, char expectedLetter)
    {
        // A line break in the word can be typed with space or Enter
        if (expectedLetter == '\n')
            return typedLetter == ' ' || IsLineBreak(typedLetter);

        if (caseSensitive)
            return typedLetter == expectedLetter;

        return char.ToLowerInvariant(typedLetter) == char.ToLowerInvariant(expectedLetter);
    }

    private static bool IsLineBreak(char letter)
    {
        return letter == '\n' || letter == '\r';
    }

    private void UpdateOutput()
    {
        // Only the remaining letters are shown
        wordOutput.text = word.Substring(index).Replace(' ', spaceSymbol);
    }
}
