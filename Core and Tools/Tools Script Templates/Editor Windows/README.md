# Editor Windows

| File | What it is |
|---|---|
| `Editor/EditorWindowTemplate` | Window drawn with IMGUI: the code runs every time the window is drawn. |
| `Editor/UIToolkitWindowTemplate` | Window made with UI Toolkit: the elements are created once in `CreateGUI`. |

IMGUI is shorter for simple tools. UI Toolkit is the newer system and is better for bigger windows.

## How to make a window

1. Create a class in an `Editor` folder that inherits from `EditorWindow`.
2. Add a static method with `[MenuItem("Window/My Window")]` that calls `GetWindow<MyWindow>("Title")`.
3. Draw the content in `OnGUI` (IMGUI) or build it in `CreateGUI` (UI Toolkit).
4. Fields marked with `[SerializeField]` keep their value when the code is recompiled. To keep a value between sessions, use `EditorPrefs`.

## IMGUI cheat sheet

| API | What it does |
|---|---|
| `EditorGUILayout.LabelField`, `TextField`, `IntField`, `FloatField`, `Toggle` | Common controls. |
| `EditorGUILayout.ObjectField(label, object, type, false)` | Field to assign an object. |
| `EditorGUILayout.Popup`, `EnumPopup` | Dropdown. |
| `EditorGUILayout.Foldout`, `BeginScrollView` and `EndScrollView` | Collapsible group and scroll. |
| `EditorGUILayout.BeginHorizontal` and `EndHorizontal` | Controls in a row. |
| `GUILayout.Button("text")` | Button. It returns true when it is pressed. |
| `Repaint()` | Draws the window again. |

## UI Toolkit

- A window has a `rootVisualElement`. Elements (`Label`, `Button`, `TextField`, `Toggle`, `ListView`...) are added to it with `Add`.
- **UXML** is a file that describes the layout of the elements, like HTML. **USS** is the file with the styles, like CSS. They are optional: the template builds everything in C#.
- To use them, add a `VisualTreeAsset` and a `StyleSheet` as `[SerializeField]` fields (assign them in the script asset) and use them in `CreateGUI`:

```csharp
rootVisualElement.Add(visualTreeAsset.Instantiate());
rootVisualElement.styleSheets.Add(styleSheet);
```

- Unity creates the three files for you in `Assets > Create > UI Toolkit > Editor Window`.

## Links

- [EditorWindow](https://docs.unity3d.com/ScriptReference/EditorWindow.html)
- [EditorGUILayout](https://docs.unity3d.com/ScriptReference/EditorGUILayout.html)
- [UI Toolkit](https://docs.unity3d.com/Manual/UIElements.html)
