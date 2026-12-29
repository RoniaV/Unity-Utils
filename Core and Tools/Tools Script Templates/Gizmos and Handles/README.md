# Gizmos and Handles

A Gizmo visualizes state. An editor handle can change it. Start with [GizmoGallery](GizmoGallery.cs) for drawing and [GizmoGalleryEditor](Editor/GizmoGalleryEditor.cs) for interaction. The runtime file also works alone.

## A minimal component

Copy [RangeGizmo](RangeGizmo.cs) or add this method to a component, select it and enable Gizmos in Scene. Use `OnDrawGizmos` for an always-visible diagnostic. Keep each shape in a single callback to avoid drawing twice.

```csharp
void OnDrawGizmosSelected()
{
    Color previous = Gizmos.color;
    Gizmos.color = Color.cyan;
    Gizmos.DrawWireSphere(transform.position, 3f);
    Gizmos.DrawRay(transform.position, transform.forward * 3f);
    Gizmos.color = previous;
}
```

## Try the gallery

Add the component to an empty object, leave **Always Visible** off and change **Mode**. Rotate it, then scale it non-uniformly to see how local shapes change. The local ground plane is XZ. For a 2D game use XY and a forward normal.

| Mode | Technique and useful change |
|---|---|
| FieldOfView | Sample directions from minus half-angle to plus half-angle. Raycast each direction to clip the view against obstacles. |
| DetectionRange | A wire sphere with an editable radius. Put volumes on an unscaled Transform for a world-space radius. |
| Raycast | Draw only up to the hit, then mark the contact point and normal. Change the layer mask for targeting. |
| Trajectory | Sample `p + v*t + 0.5*g*t*t` over two seconds. Use a linecast between samples to stop at the first obstacle. |
| PatrolRoute | Connect local points including the return segment. Skip the final segment for a one-way path. |
| Direction | Draw a shaft and two short arrowhead lines. |
| Grid | Draw parallel lines along two axes and outline a cell. Multiply coordinates by your cell size. |
| Bounds | Drag the faces of the BoxBoundsHandle to edit center and size. Use a renderer's `bounds.center` and `bounds.size` with an identity matrix for a world-aligned box. |
| Capsule | Draw two rings, side lines and orthogonal half arcs. Height includes both caps and bottoms out at the diameter. |
| Cylinder | Join top and bottom rings at four angles. Increase the samples for smoother caps. |
| Cone | Connect a base circle to one tip. Set the base radius to `height * Mathf.Tan(halfAngle * Mathf.Deg2Rad)`. |
| Arc | Draw consecutive samples in an arbitrary basis. Change start and sweep for turret limits. |
| Bezier | Drag End, Control A and Control B in Scene. The start is the local origin. |
| SpawnArea | Combine a translucent solid cube with its wire border. |
| LocalAxes | Right, up and forward in red, green and blue. |
| Distance | Drag the endpoint. The editor labels the actual world distance at the midpoint. |
| CameraFrustum | Draw the camera pyramid from FOV, far plane, near plane and aspect. |
| Mesh | Assign a Mesh to inspect its wireframe using the object's transform. |

## Drawing API

| Need | Calls and pitfalls |
|---|---|
| Local geometry | `Gizmos.matrix = transform.localToWorldMatrix` includes scale. Pass local points. |
| Rotation without scale | `Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one)` |
| World geometry | `Matrix4x4.identity` with world points. Physics hits and gravity are already in world space. |
| Segments | `DrawLine(start, end)`, `DrawRay(start, direction * length)` |
| Solids | `DrawSphere`, `DrawCube`, `DrawMesh` and their Wire variants. Cubes take full size. |
| Icon | Put a small texture in `Assets/Gizmos` and use `Gizmos.DrawIcon(position, "Marker.png", true)`. |
| Texture | `Gizmos.DrawGUITexture` draws a texture on a rectangle. For screen-space overlays use `Handles.BeginGUI` and `EndGUI`. |
| Camera | `DrawFrustum`, `Camera.current` during rendering, `SceneView.lastActiveSceneView.camera` in editor code |
| State | Restore color and matrix after drawing. Use try/finally around branches with early returns. |

## Draw from a standalone window

Open **Tools > Templates > Scene Ruler**. [RulerWindow](Editor/RulerWindow.cs) works without a component. Drag either endpoint, enter world coordinates in the window or move the start to the active selection. Undo updates both the fields and Scene. Close the window to remove the controls.

## Editor-only drawing

`[DrawGizmo(GizmoType.Selected)]` keeps a renderer separate from the component. Combine flags such as `NonSelected`, `Pickable` and `InSelectionHierarchy` for other display rules. For a window, subscribe to `SceneView.duringSceneGui` in `OnEnable` and unsubscribe in `OnDisable`. The placement chapter shows that setup. Use `Handles` inside this callback.

```csharp
using (new Handles.DrawingScope(Color.cyan))
{
    float size = HandleUtility.GetHandleSize(point) * 0.12f;
    Handles.DrawWireDisc(point, Vector3.up, radius);
    Handles.Label(point + Vector3.up * size, "Origin");

    if (Handles.Button(point, Quaternion.identity, size, size, Handles.SphereHandleCap))
        Selection.activeObject = owner;
}
```

| Editor control | API |
|---|---|
| Curves and lines | `DrawBezier`, `DrawAAPolyLine`, `DrawDottedLine`, `DrawWireArc` |
| Flat shapes | `DrawSolidArc`, `DrawSolidDisc`, `DrawWireDisc`, `DrawSolidRectangleWithOutline` |
| Manipulation | `PositionHandle`, `RotationHandle`, `ScaleHandle`, `RadiusHandle`, `Slider` |
| Size and visibility | `HandleUtility.GetHandleSize`, `Handles.zTest`, `CompareFunction.LessEqual` |
| Labels and controls | `Label`, `Button`, `ArrowHandleCap`, `ConeHandleCap`, `CubeHandleCap` |
| GUI conversion | `HandleUtility.WorldToGUIPoint`, `GUIPointToWorldRay`, `PickGameObject` |

Pair change checks, record only actual changes and use serialized properties for prefab tracking. Keep simulation outside drawing callbacks. For an expensive trajectory, cache the points when inputs change.

## Unity reference

[Gizmos](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Gizmos.html) · [OnDrawGizmos](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MonoBehaviour.OnDrawGizmos.html) · [OnDrawGizmosSelected](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MonoBehaviour.OnDrawGizmosSelected.html) · [DrawGizmo](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/DrawGizmo.html) · [Handles](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Handles.html) · [HandleUtility](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/HandleUtility.html) · [Scene-callback](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SceneView-duringSceneGui.html)
