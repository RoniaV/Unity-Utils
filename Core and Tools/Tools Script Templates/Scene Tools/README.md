# Editing in Scene

## Try a path

1. Add [EditablePath](EditablePath.cs) to a scene object, select it and switch to the component's **Draw Path** tool. The pen operates on the object's local XZ plane. Rotate the object to change the plane.
2. Click three points. Shift-click picks an object, Alt leaves view navigation alone. Toggle **Closed** in the inspector to draw the final segment.
3. Switch back to Move. Drag the handles and try Undo. Move the parent and check that the local points follow it.

[EditablePathEditor](Editor/EditablePathEditor.cs) draws only while its target is inspected. [PathPen](Editor/PathPen.cs) owns the click operation. Both use `TransformPoint` and `InverseTransformPoint`, so points are editable in world space but stored in local space.

## Choose a host

| Goal | API and example |
|---|---|
| Draw controls for one selection | `Editor.OnSceneGUI` in the path editor |
| Keep drawing with no selection | `SceneView.duringSceneGui` in [Placement Tool](../Placement%20Tool/README.md) |
| Globally selectable tool | `[EditorTool("Move Selection")]` in [MoveSelectionTool](Editor/MoveSelectionTool.cs) |
| Component tool | `[EditorTool("Draw Path", typeof(EditablePath))]` restricts the target |
| Change the active tool set | [PathContext](Editor/PathContext.cs) maps Move to the custom tool. Select **Selection Editing** in the tool context selector and return to the default context to restore the usual tools. |
| Dockable Scene controls | [SceneFrameOverlay](Editor/SceneFrameOverlay.cs) returns UI Toolkit content |
| Horizontal or vertical toolbar | [SceneToolbar](Editor/SceneToolbar.cs) combines a frame button and a pivot toggle. Use the Overlays menu to show it. |

The toolbar IDs in `EditorToolbarElement` must match the IDs passed to `ToolbarOverlay`. `IAccessContainerWindow` identifies which view owns a button when several Scene windows are open. `ToolManager.SetActiveTool<T>()`, `RestorePreviousTool()` and `activeToolType` help when switching from a custom window.

## Mouse input and picking

- `Event.current.mousePosition` is in GUI coordinates. Use `HandleUtility.GUIPointToWorldRay`. `Plane.Raycast` gives a distance to an infinite plane. `Physics.Raycast` hits matching 3D colliders. For 2D use `Physics2D.GetRayIntersection`.
- `HandleUtility.PickGameObject` selects rendered geometry at a GUI point. `WorldToGUIPoint` converts a world position to a GUI label anchor.
- During Layout, request a control ID and call `HandleUtility.AddDefaultControl` only while the tool is active. Respect `HandleUtility.nearestControl` on click. Consume only input you handle. Avoid consuming Layout or Repaint.
- For dragging, claim `GUIUtility.hotControl` on mouse down, update on drag and release it on mouse up or tool deactivation. Provide an Escape cancellation path.
- Repaint on mouse movement for a live preview. Draw expensive geometry on Repaint. Always let interactive handles process their required events.

## Manipulators

```csharp
EditorGUI.BeginChangeCheck();
Quaternion rotation = Handles.RotationHandle(target.rotation, target.position);

if (EditorGUI.EndChangeCheck())
{
    Undo.RecordObject(target, "Rotate target");
    target.rotation = rotation;
    PrefabUtility.RecordPrefabInstancePropertyModifications(target);
}
```

Use `PositionHandle`, `RotationHandle`, `ScaleHandle`, `RadiusHandle` or `Slider`. For a custom clickable point combine `Handles.Button`, `HandleUtility.GetHandleSize` and `Handles.SphereHandleCap`. For a movable area use `UnityEditor.IMGUI.Controls.BoxBoundsHandle` and copy its center and size back after a change. See [Gizmos and Handles](../Gizmos%20and%20Handles/README.md) for formulas.

## Unity reference

[OnSceneGUI](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Editor.OnSceneGUI.html) · [duringSceneGui](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SceneView-duringSceneGui.html) · [EditorTool](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorTools.EditorTool.html) · [EditorToolContext](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorTools.EditorToolContext.html) · [Overlay](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Overlays.Overlay.html) · [ToolbarOverlay](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Overlays.ToolbarOverlay.html) · [HandleUtility](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/HandleUtility.html) · [Handles](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Handles.html)
