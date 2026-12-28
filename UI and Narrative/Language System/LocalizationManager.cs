using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Loads the texts from a CSV file, keeps the current language (saved between sessions) and gives the texts by key.</summary>
public class LocalizationManager : Singleton<LocalizationManager>
{
    /// <summary>Raised when the language changes and once when the texts are loaded.</summary>
    public static event Action LanguageChanged;

    public IReadOnlyList<string> Languages => table.Languages;
    public int CurrentLanguageIndex { get; private set; }
    public string CurrentLanguage => table.Languages[CurrentLanguageIndex];

    [Tooltip("CSV with the texts. The first column is the key and each other column is a language (the header is the language name).")]
    [SerializeField] TextAsset localizationCsv;
    [Tooltip("Language used when a text is missing in the current one.")]
    [SerializeField] int fallbackLanguageIndex = 0;

    private const string LanguagePrefsKey = "Language";

    private LocalizationTable table;


    protected override void Awake()
    {
        base.Awake();

        // A duplicate has already been destroyed by the base class
        if (I != this)
            return;

        table = new LocalizationTable(localizationCsv.text);
        CurrentLanguageIndex = GetInitialLanguageIndex();

        LanguageChanged?.Invoke();
    }

    public void SetLanguage(int languageIndex)
    {
        if (languageIndex < 0 || languageIndex >= table.Languages.Count || languageIndex == CurrentLanguageIndex)
            return;

        CurrentLanguageIndex = languageIndex;
        PlayerPrefs.SetString(LanguagePrefsKey, CurrentLanguage);
        PlayerPrefs.Save();

        LanguageChanged?.Invoke();
    }

    public void SetLanguage(string languageName)
    {
        SetLanguage(IndexOfLanguage(languageName));
    }

    /// <summary>Gets the text of a key in the current language. A missing key is shown as [key] so it is easy to spot.</summary>
    public string GetText(string key)
    {
        if (table.TryGetText(key, CurrentLanguageIndex, out string text))
            return text;

        if (table.TryGetText(key, fallbackLanguageIndex, out text))
            return text;

        return $"[{key}]";
    }

    // Saved language, then the language of the device (the names in the CSV header are SystemLanguage names), then the fallback
    private int GetInitialLanguageIndex()
    {
        int index = IndexOfLanguage(PlayerPrefs.GetString(LanguagePrefsKey, ""));

        if (index < 0)
            index = IndexOfLanguage(Application.systemLanguage.ToString());

        return index >= 0 ? index : Mathf.Clamp(fallbackLanguageIndex, 0, table.Languages.Count - 1);
    }

    private int IndexOfLanguage(string languageName)
    {
        for (int i = 0; i < table.Languages.Count; i++)
        {
            if (string.Equals(table.Languages[i], languageName, StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }
}
