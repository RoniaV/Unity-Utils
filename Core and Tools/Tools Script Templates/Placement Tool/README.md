# Prefab placement

An editor-only tool for placing connected prefab instances on a collider or a ground plane. This chapter is independent of the path tools.

## Setup

1. Copy the entire Editor directory. Create a **Tool Templates > Placement Settings** asset from the Project Create menu inside an Editor folder.
2. Choose a prefab asset root. Give the prefab a visible mesh and put its pivot where it should meet the surface.
3. Add a floor with a collider. Choose the surface mask. For repeated painting, exclude the layer of the placed props to prevent the next ray hitting a prop.
4. Open **Tools > Templates > Prefab Placement**, assign the settings and click **Start Placing**. Move the pointer in Scene. Press R to rotate and click to place. Press Escape or close the window to stop.
5. Check the prefab link in Hierarchy. Undo the last click and redo it. The example operates in normal edit mode outside Prefab Mode.

## Separate responsibilities

| File | Change it when… |
|---|---|
| [PlacementToolWindow](Editor/PlacementToolWindow.cs) | Adding controls, a new preset picker or tool state |
| [PlacementToolSettings](Editor/PlacementToolSettings.cs) | Adding authored defaults, masks or snap options |
| [PlacementTool](Editor/PlacementTool.cs) | Changing placement rules or prefab creation |
| [PlacementToolSceneGUI](Editor/PlacementToolSceneGUI.cs) | Changing input, preview geometry or keyboard controls |

The window subscribes in `OnEnable` and unsubscribes in `OnDisable`. `Editor.CreateCachedEditor` reuses the settings inspector. Session-only placement state defaults to stopped after reload. The settings asset holds the durable fields.

## How the pose is solved

`HandleUtility.GUIPointToWorldRay` turns the pointer into a ray. The first allowed non-trigger hit supplies the point, surface normal and destination scene. A ray that misses uses a horizontal plane at world Y zero and the active scene. Remove that branch for strict surface-only painting.

`Quaternion.FromToRotation(Vector3.up, normal)` constructs a tangent frame. The inverse converts the hit to that frame. Round X and Z in cell units and keep Y unchanged. Transform back and concatenate the yaw. This keeps points on a flat slope. Curved ground and mesh edges may need a second raycast along the normal after snapping.

```csharp
float Snap(float coordinate, float spacing)
{
    float step = Mathf.Max(0.01f, spacing);
    return Mathf.Round(coordinate / step) * step;
}
```

## Preview and commit

The preview submits static MeshFilter submeshes with their materials and draws cyan bounds and a pivot. Renderer, camera and pipeline settings affect preview shading. Animated, skinned, particle and sprite content needs a specialized preview. No temporary prefab is instantiated for mouse movement. For a brush with many renderers, cache mesh data when the selected prefab changes.

`PrefabUtility.InstantiatePrefab` preserves the prefab connection. `Undo.RegisterCreatedObjectUndo` records creation, `Undo.RecordObject` covers the transform edit and `RecordPrefabInstancePropertyModifications` stores overrides. To implement continuous painting open one Undo group on mouse down and collapse it on release. Reject duplicate cells and handle lost focus before enabling drag placement.

## Unity reference

[Scene-callback](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SceneView-duringSceneGui.html) · [GUIPointToWorldRay](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/HandleUtility.GUIPointToWorldRay.html) · [Raycast](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Physics.Raycast.html) · [Raycast](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Plane.Raycast.html) · [InstantiatePrefab](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/PrefabUtility.InstantiatePrefab.html) · [Undo](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Undo.html) · [DrawMesh](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Graphics.DrawMesh.html)
