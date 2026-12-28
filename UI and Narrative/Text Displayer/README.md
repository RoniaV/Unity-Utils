# Text Displayer

A simple system to show text on screen, sentence by sentence. It has optional open and close animations and can show the characters one by one. It is meant for texts that appear at a specific moment and need little interaction.

| Script | What it does |
|---|---|
| `TextDisplayer` | Shows a text: opens the GUI, types the sentences and closes it. |
| `TextToDisplay` | Asset with the sentences, the name of who says them and an optional sound for each sentence. |

## Setup

1. Create a `TextToDisplay` asset (`Create > Scriptable Objects > Text To Display`) and write its sentences.
2. Create the GUI (a panel with a `TextMeshPro - Text (UI)`, and optionally a name text and a continue button) and add `TextDisplayer`.
3. Call `DisplayText(textToDisplay)` from code or a UnityEvent.

```csharp
textDisplayer.DisplayText(myText);
textDisplayer.OnEndDisplaying += OnTextFinished;
```

## Notes

- **Continue**: the `Button` of the continue button should call `TextDisplayer.Continue()`. If the sentence is still being typed, it is completed at once; if it is complete, the next sentence is shown. Without a continue button, the next sentence appears after `Delay Between Sentences`.
- **Animations**: the Animator is optional. It receives the triggers `Open` and `Close` (configurable names).
- **Sounds**: with an `AudioSource`, `Typing Sounds` are played while typing and the clips of `TextToDisplay` are played when their sentence starts.
- `Characters Per Second` set to 0 shows every sentence at once.
