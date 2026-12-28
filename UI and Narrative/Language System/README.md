# Language System

Manages the languages of a game and makes the texts change automatically when the language changes. It is designed for **TextMeshPro**. The texts are written in a spreadsheet (exported as CSV) instead of in every text object.

| Script | What it does |
|---|---|
| `LocalizationManager` | Singleton that loads the CSV, keeps the current language (saved with `PlayerPrefs`) and gives texts by key. |
| `LocalizationTable` | Reads the CSV (plain C#, no Unity dependency). |
| `LocalizedText` | Component for a TextMeshPro text: it shows the text of a key and updates it when the language changes. |
| `LanguageDropdown` | Fills a `TMP_Dropdown` with the languages and changes the language. |
| `LanguageButton` | Button that sets a language. It is disabled while that language is the current one. |

## Setup

1. Write the texts in a spreadsheet: the first column is the **key** and each other column is a **language**. The header of each language is its name. See `Example/Localization.csv`.

   | Key | English | Spanish | Korean |
   |---|---|---|---|
   | menu.play | Play | Jugar | 플레이 |

2. Export it as **CSV (UTF-8)** and put the file in the project. Unity imports it as a `TextAsset`.
3. Add a `LocalizationManager` to a GameObject of the first scene and assign the CSV. It persists between scenes.
4. Add `LocalizedText` to every TextMeshPro text and write its key. Add a `LanguageDropdown` or `LanguageButton` to the options menu.

```csharp
string text = LocalizationManager.I.GetText("menu.play");
LocalizationManager.I.SetLanguage("Spanish");
LocalizationManager.LanguageChanged += OnLanguageChanged;
```

## Notes

- **Initial language**: the saved one, then the language of the device if it is in the CSV (the headers should be `SystemLanguage` names: `English`, `Spanish`, `Korean`...) and then `Fallback Language Index`.
- **Missing texts**: if a text is empty in the current language, the fallback language is used. If the key does not exist, the text shows `[key]` so it is easy to find.
- **CSV details**: it supports quoted cells, line breaks inside quotes (Alt+Enter in Excel) or `\n` written in the cell, and the semicolon delimiter that Excel uses in some regions.
- **Fonts**: some languages need their own font (for example Korean). Add it as a fallback font in the TextMeshPro font asset.
- For a large project (plurals, variables, assets per language...), consider Unity's official Localization package. This system is a lightweight alternative for small games.
