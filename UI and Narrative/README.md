# UI and Narrative

Menus, texts, dialogues and everything related to showing information to the player.

## Systems

| Folder | What it is |
|---|---|
| `Menu System` | Menu screens with transitions, navigation history and Back. |
| `Chat System` | Chat conversations like a messaging app. |
| `Text Displayer` | Texts shown sentence by sentence, with typewriter effect. |
| `Language System` | Texts in several languages read from a CSV. |

## Scripts

| Script | What it does |
|---|---|
| `Typer` | Typing game logic: reports correct and wrong letters and completed words. |
| `ImageParallax` | Parallax effect for a UI image. It follows the pointer, or the device tilt on mobile (gravity sensor). |
| `SetCameraToCanvas` | Assigns the main camera to a Screen Space - Camera canvas, also after loading a scene. |
| `DateTimeText` | Shows the current date and/or time in a TextMeshPro text with a .NET format string. |

## Notes

- `Typer` and `ImageParallax` use the **New Input System** (`Typer` listens to `Keyboard.onTextInput`).
- On mobile, `ImageParallax` measures the tilt from the pose the device had when the script started. The mapping depends on how the device is held, so use `Invert Tilt` and `Tilt Range` to adjust it.
