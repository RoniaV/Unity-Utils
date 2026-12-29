# Commands, context menus and shortcuts

Use [FocusSelectionMenu](Editor/FocusSelectionMenu.cs) as a small command with validation. Select a scene object and try **Tools > Focus Selection**. Clear the selection and check that the command becomes unavailable.

| Entry point | Example | Context |
|---|---|---|
| Top bar | `Tools/Focus Selection` | Static method, active selection |
| Project context | `Assets/Templates/Copy Asset Path` | Selected file or folder |
| Project creation | `Assets/Create/Templates/Note` | Inline name editor for a new file |
| Hierarchy context | `GameObject/Templates/Marker` | `MenuCommand.context` is the clicked parent |
| Component header | `CONTEXT/Transform/Templates/Copy World Position` | `command.context` is the clicked Transform |
| Own component | `[ContextMenu("Print Label")]` | Instance method on [Marker](Marker.cs) |
| Field | `[ContextMenuItem("Use Object Name", nameof(UseObjectName))]` | Right-click the label field |

## Write a command

1. Place a static method in an Editor script. Give the attribute a unique slash-separated path.
2. Use the same path with `true` for the validation method. Keep validation fast and free of mutations. A lower numerical priority appears earlier. Leave a gap larger than ten to separate groups.
3. For a creation entry in Hierarchy, use priority 10, accept `MenuCommand` and call `GameObjectUtility.SetParentAndAlign`. Register creation with Undo and select the new object.
4. For global state, refresh a checkmark with `UnityEditor.Menu.SetChecked` during validation. See [ProjectBadges](../Project%20and%20Hierarchy/Editor/ProjectBadges.cs).

```csharp
[MenuItem("Tools/Templates/Ping Active", false, 120)]
private static void Ping()
{
    EditorGUIUtility.PingObject(Selection.activeObject);
}
```

## Dynamic menus

Open **Tools > Templates > Selection Menus** with several objects selected. The IMGUI button creates a `GenericMenu` each time. Use `AddItem` with a checked boolean, `AddDisabledItem`, `AddSeparator`, `ShowAsContext` or `DropDown(rect)`. Capture the selected item in each callback. Create nested choices with a slash in the label.

The Toolkit example owns a `ToolbarMenu`. Its `DropdownMenu` supports `AppendAction`, `AppendSeparator`, `InsertAction` and status callbacks for disabled or checked entries. For a right-click action on a visual element use a manipulator.

```csharp
element.AddManipulator(new ContextualMenuManipulator(menu =>
    menu.menu.AppendAction("Clear", action => element.Clear())));
```

## Bind shortcuts

Open **Edit > Shortcuts** and search for **Tool Templates**. Bind **Selection Menus** and **Hold Selection Count** to unused keys. The first opens a window. With that window focused, hold the second binding to see the count. Releasing it removes the notification.

`Shortcut` fires once, `ClutchShortcut` sends `ShortcutStage.Begin` and `End`. Both accept a context type. The examples ship unbound to preserve existing shortcuts. To suggest a default use `[Shortcut("My Tools/Frame", KeyCode.F, ShortcutModifiers.Shift)]`. Legacy MenuItem suffixes include `%` for Ctrl or Cmd, `#` for Shift, `&` for Alt and `_` for a plain key. Add a space before a suffix. Check conflicts on your operating system.

## Unity reference

[MenuItem](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MenuItem.html) · [MenuCommand](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MenuCommand.html) · [GenericMenu](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/GenericMenu.html) · [ContextMenu](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ContextMenu.html) · [ContextMenuItem](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ContextMenuItemAttribute.html) · [ShortcutAttribute](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ShortcutManagement.ShortcutAttribute.html) · [ClutchShortcutAttribute](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ShortcutManagement.ClutchShortcutAttribute.html)
