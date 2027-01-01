# Build and Debug

Small utilities to test a game during development and to publish it.

| Script | What it does |
|---|---|
| `Restart` | Reloads the active scene with a key (R). Meant for quick tests: by default it only works in the editor and development builds. |
| `HideCursor` | Hides the mouse cursor, for example while recording the screen. A key (H) toggles it. By default it only works in the editor. |
| `Screenshotter` | Saves a screenshot of the game view with a key (F12), with a timestamped name. Useful for store captures. |
| `Editor/DeleteAllPlayerPrefsMenu` | Editor menu item (`Tools > Delete All PlayerPrefs`, Ctrl+Shift+Alt+P) with a confirmation dialog. |
| `Editor/Creators` | Menus to create folders, scene objects and scripts with the structure of my projects. |
| `QuitApp` | Closes the application with a key (Escape). `Quit()` is public, so a UI button can call it. Disabled in WebGL, and it stops Play Mode in the editor. |
| `SetSafeArea` | Fits a RectTransform to the device safe area (notches, rounded corners) on mobile. |
| `GPGManager` | Wrapper for Google Play Games Services (sign in, achievements, leaderboards). The setup guide is at the end of the script. |

## Input

Scripts with a key binding (`Restart`, `QuitApp`, `Screenshotter`, `HideCursor`) use an `InputAction` field. When you add the component in the editor it already comes with a default binding, and you can change it in the inspector. They use the **New Input System** (Project Settings > Player > Active Input Handling: `Input System Package (New)` or `Both`).

## Dependencies

- `GPGManager` needs `Singleton<T>` (Programming Patterns) and the Google Play Games plugin.
