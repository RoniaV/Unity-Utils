# Scene Tools

Three ways to edit things in the Scene view. They are chosen depending on who starts the tool.

| File | What it is | When it appears |
|---|---|---|
| `SceneHandlesTemplate` and `Editor/SceneHandlesTemplateEditor` | Handles drawn with `OnSceneGUI` of a custom Editor. | While the object with the component is selected. |
| `Editor/EditorToolTemplate` | Tool like Move or Rotate. | When the user chooses it in the Scene view toolbar. |
| `Editor/OverlayTemplate` | Panel with buttons over the Scene view. | When it is enabled in the overlay menu (the ` key). |

## How to make a handle for a component

1. Create a custom Editor for the component (see [Inspectors](../Inspectors)).
2. Add `void OnSceneGUI()` and draw the handles there.
3. Wrap each interactive handle in `EditorGUI.BeginChangeCheck()` and `EndChangeCheck()`. When it changes, call `Undo.RecordObject` and apply the value.

| API | What it does |
|---|---|
| `Handles.PositionHandle`, `RotationHandle`, `ScaleHandle` | Move, rotate and scale handles. |
| `Handles.DrawLine`, `DrawWireDisc`, `DrawSolidDisc`, `DrawWireCube` | Shapes. Their color is `Handles.color`. |
| `Handles.Label(position, text)` | Text in the Scene view. |
| `Handles.matrix` | Draws in the local space of an object. |

## Click to place objects

A tool with its own window can listen to the Scene view with `SceneView.duringSceneGui`:

```csharp
SceneView.duringSceneGui += OnSceneGUI;   // OnEnable. Remove it in OnDisable

private void OnSceneGUI(SceneView sceneView)
{
    Event currentEvent = Event.current;

    // Stops the click from selecting other objects
    HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

    if (currentEvent.type == EventType.MouseDown && currentEvent.button == 0 && !currentEvent.alt)
    {
        Ray ray = HandleUtility.GUIPointToWorldRay(currentEvent.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
            Debug.Log(hit.point);

        currentEvent.Use();
    }
}
```

## Links

- [Handles](https://docs.unity3d.com/ScriptReference/Handles.html)
- [EditorTool](https://docs.unity3d.com/ScriptReference/EditorTools.EditorTool.html)
- [Overlay](https://docs.unity3d.com/ScriptReference/Overlays.Overlay.html)
- [SceneView.duringSceneGui](https://docs.unity3d.com/ScriptReference/SceneView-duringSceneGui.html)
