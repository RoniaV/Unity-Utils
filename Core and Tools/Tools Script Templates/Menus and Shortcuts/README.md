# Menus and Shortcuts

| File | What it is |
|---|---|
| `Editor/MenuTemplate` | Menu items for the menu bar, the Project window and the Hierarchy, with validation and shortcuts. |

## How to add a command to a menu

1. Create a static class in an `Editor` folder.
2. Add a static method with `[MenuItem("path")]`. The path says where it appears.
3. To disable it in some cases, add another static method that returns `bool` with the same path and `true` as the second argument.

| Path starts with | Where it appears |
|---|---|
| `Tools/`, `Window/`... | Menu bar. A new name creates a new menu. |
| `Assets/` | Project window (right click) and the Assets menu. `Assets/Create/` is the Create menu. |
| `GameObject/` | Hierarchy (right click) and the GameObject menu. |
| `CONTEXT/ComponentName/` | Menu of a component (the three dots). `MenuCommand.context` is the component. |

## Cheat sheet

| What | How |
|---|---|
| Shortcut inside the path | `%` Ctrl, `#` Shift, `&` Alt, `_` no modifier: `"Tools/My Command %#d"`, `"Tools/My Command _g"`. |
| Order and separators | The second number is the priority. If two items differ by more than 10, Unity adds a separator between them. |
| Object that was right clicked | Receive a `MenuCommand` and read `command.context`. |
| Shortcut that the user can change | `[Shortcut("Category/Name", KeyCode.R, ShortcutModifiers.Action)]` (needs `using UnityEditor.ShortcutManagement;`). It appears in `Edit > Shortcuts`. |
| Menu in a component of the game | `[ContextMenu("name")]` on a method of the component. |
| Undo | `Undo.RecordObject` before changing an object, `Undo.RegisterCreatedObjectUndo` for new objects. |

## Links

- [MenuItem](https://docs.unity3d.com/ScriptReference/MenuItem.html)
- [ShortcutAttribute](https://docs.unity3d.com/ScriptReference/ShortcutManagement.ShortcutAttribute.html)
- [Undo](https://docs.unity3d.com/ScriptReference/Undo.html)
