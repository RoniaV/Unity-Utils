# Gizmos

| File | What it is |
|---|---|
| `GizmosTemplate` | Component that draws gizmos with `OnDrawGizmos` and `OnDrawGizmosSelected`. |
| `Editor/DrawGizmoTemplate` | Draws a gizmo for that component from an editor script, with `[DrawGizmo]`. |

## How to draw a gizmo

1. In the component, add `OnDrawGizmos` (always drawn) or `OnDrawGizmosSelected` (only when the object is selected).
2. Set `Gizmos.color` and call one of the draw methods.
3. To draw in the local space of the object, set `Gizmos.matrix = transform.localToWorldMatrix` and set it back to `Matrix4x4.identity` when you finish.

| API | What it does |
|---|---|
| `Gizmos.DrawLine(a, b)`, `DrawRay(origin, direction)` | Line and ray. |
| `Gizmos.DrawWireSphere`, `DrawSphere` | Sphere (lines or solid). |
| `Gizmos.DrawWireCube`, `DrawCube` | Cube (lines or solid). |
| `Gizmos.DrawMesh`, `DrawWireMesh` | Mesh. |
| `Gizmos.DrawFrustum` | Camera frustum. |
| `Gizmos.DrawIcon(position, "Name.png")` | Icon from the `Gizmos` folder. |
| `Handles.Label(position, text)` | Text. It is an editor class, so it needs `#if UNITY_EDITOR` in a component. |

## Other options

- **Without changing the component:** `[DrawGizmo(GizmoType.Selected)]` on a static method of an editor script. Useful for components that you cannot edit.
- **For tools and windows:** gizmos only work inside the callbacks above. A tool draws in the Scene view with `Handles` (see [Scene Tools](../Scene%20Tools)).
- Gizmos are not drawn in builds. In the Game view they are shown if the Gizmos button is enabled.

## Links

- [Gizmos](https://docs.unity3d.com/ScriptReference/Gizmos.html)
- [DrawGizmo](https://docs.unity3d.com/ScriptReference/DrawGizmo.html)
- [MonoBehaviour.OnDrawGizmos](https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnDrawGizmos.html)
