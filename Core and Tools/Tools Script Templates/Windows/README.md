# Editor windows

| Starting point | Run it | Copy it for |
|---|---|---|
| [SelectionWindow](Editor/SelectionWindow.cs) | Tools > Selection Window | Immediate-mode layout, persistent fields and selection changes |
| [CounterWindow](Editor/CounterWindow.cs) | Tools > Counter Window | An all-C# UI Toolkit window |
| [BrowserWindow](Editor/BrowserWindow.cs) | Tools > Templates > Prefab Browser | Styled layout, live filtering and a reusable list row |
| [HierarchyBrowser](Editor/HierarchyBrowser.cs) | Tools > Templates > Selection Tree | Hierarchical data with expandable children |
| [SelectionUtility](Editor/SelectionUtility.cs) | Tools > Templates > Selection Utility | Floating window and button-anchored popup |
| [GroupWizard](Editor/GroupWizard.cs) | Tools > Templates > Marker Wizard | A one-step form with validation and scene creation |

## Pick a layout

**IMGUI** runs `OnGUI` for multiple events. Read state to draw controls and perform mutations only on a command or change. Keep expensive asset queries out of the paint loop. Use `OnSelectionChange` to request `Repaint` when the context changes.

```csharp
using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
{
    EditorGUILayout.LabelField("Output", EditorStyles.boldLabel);

    using (new EditorGUI.DisabledScope(Selection.activeObject == null))
    {
        if (GUILayout.Button("Ping"))
            EditorGUIUtility.PingObject(Selection.activeObject);
    }
}
```

**UI Toolkit** builds a retained element tree in `CreateGUI`. Rebuild visual elements and callbacks after compilation. Save data in serializable fields. The counter keeps its value during script reloads.

1. Copy the browser's three files together. [Browser.uxml](Editor/Browser.uxml) describes structure and control names. Unity imports it as a `VisualTreeAsset`.
2. [Browser.uss](Editor/Browser.uss) sets layout and appearance. Its imported `StyleSheet` is added to the root. `.prefab` selects a class and `#results` selects a name.
3. Open the window. `CloneTree` instantiates the layout. `Q<TextField>("filter")` finds the input by name. Keep UXML names in sync with queries.
4. Edit the UXML in UI Builder or a text editor. Reopen the window after changing the template. The window resolves both assets relative to its script.

### Collections

A `ListView` creates only the visible elements. `makeItem` creates a reusable row. `bindItem` changes its data whenever the list scrolls. A callback added repeatedly in `bindItem` will accumulate. The row class registers its button once and reads a replaceable path. `RefreshItems` rebinds visible rows. `Rebuild` recreates them when layout or data shape changes. For very large projects cache the original query and filter in memory.

Select a scene parent and open **Selection Tree**. **Read Selection** snapshots its children. Each `TreeViewItemData<T>` needs a distinct integer ID. A production tree should preserve IDs across refreshes if it retains expansion and selection.

## Window API

| Job | API |
|---|---|
| Reuse or create | `GetWindow<T>`, `CreateWindow<T>`, `ShowUtility`, `ShowModalUtility` |
| Appearance | `titleContent`, `minSize`, `maxSize`, `position`, `Focus` |
| Lifecycle | `OnEnable`, `CreateGUI`, `OnFocus`, `OnLostFocus`, `OnDisable`, `Close` |
| Feedback | `ShowNotification`, `RemoveNotification`, `EditorUtility.DisplayDialog`, `HelpBox` |
| Layout | `HorizontalScope`, `VerticalScope`, `ScrollViewScope`, `Foldout`, `GUILayout.FlexibleSpace` |
| UI Toolkit | `Add`, `RemoveFromHierarchy`, `AddToClassList`, `RegisterCallback`, `schedule.Execute` |
| Short interactions | `PopupWindow.Show`, `PopupWindowContent.GetWindowSize`, `ScriptableWizard.DisplayWizard` |

A wizard runs `OnWizardUpdate` to set `isValid` and `errorString`. Put the actual operation in `OnWizardCreate`. For a multi-step tool with live Scene input see [Placement Tool](../Placement%20Tool/README.md).

## Unity reference

[EditorWindow](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorWindow.html) · [PopupWindow](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/PopupWindow.html) · [ScriptableWizard](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ScriptableWizard.html) · [ListView](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/UIElements.ListView.html) · [TreeView](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/UIElements.TreeView.html) · [Walkthrough](https://docs.unity3d.com/2022.3/Documentation/Manual/UIE-HowTo-CreateEditorWindow.html) · [UI-Toolkit](https://docs.unity3d.com/2022.3/Documentation/Manual/UIElements.html)
