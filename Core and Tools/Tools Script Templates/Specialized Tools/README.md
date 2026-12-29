# Specialized editor tools

Each example here can be copied separately. Keep the shader and its inspector together.

## Materials

Create a material using **Tool Templates/Tint** in a Built-in Render Pipeline project. [Tint.shader](Tint.shader) selects [TintInspector](Editor/TintInspector.cs) by fully qualified name. The ShaderGUI draws two properties and the render queue. The `[TemplateStrength]` property attribute maps to `TemplateStrengthDrawer`. Edit the same property on several materials to test mixed values.

Use `FindProperty` for a required property, `MaterialEditor.ShaderProperty` to preserve drawers, `TexturePropertySingleLine` for a compact texture row and `RegisterPropertyChangeUndo` for direct material commands. Update the shader's CustomEditor string when renaming the class. In another render pipeline use a compatible shader and keep the editor pattern.

## Animation, texture and mesh creation

[AssetGenerators](Editor/AssetGenerators.cs) registers three independent menu commands under **Assets > Create > Tool Templates**.

| Create | Try it | Extend it |
|---|---|---|
| Bounce Clip | Assign the generated .anim to a state on a disposable object's Animator. The root Y curve loops over one second. | Use `AnimationUtility.CalculateTransformPath` for a child, `GetCurveBindings` and `GetEditorCurve` to read a curve, and `SetEditorCurve` to replace one. |
| Gradient PNG | Choose a file inside Assets and inspect the imported texture. | Use `SetPixels32` for large buffers, `Apply` before encoding and `ImportAsset` after writing. |
| Quad Mesh | Assign the asset to a MeshFilter with a MeshRenderer and a material. View it from negative Z. | Update vertices and UVs together. Reverse winding to flip visibility. Recalculate bounds, normals and tangents. Use 32-bit indices for large meshes. |

Select an Animator state and add [StateSignal](StateSignal.cs) with **Add Behaviour**. Set an existing trigger name. Leave it empty to do nothing. Use `OnStateEnter` for initialization, `OnStateUpdate` for per-frame logic and `OnStateExit` for transitions. Avoid retriggering a transition loop.

## Preview a model

Open **Tools > Templates > Mesh Preview**. Pick a static prefab and drag Yaw. [MeshPreviewWindow](Editor/MeshPreviewWindow.cs) frames its first mesh by its bounds, rotates about the mesh center and renders each available submesh material. The example uses mesh-local coordinates. A full multi-object preview should accumulate child matrices relative to the root and compute aggregate bounds.

Allocate `PreviewRenderUtility` once, draw only on Repaint, pair `BeginPreview` with `EndPreview` and call `Cleanup` on disable. For skinned animation consider baking the current pose into an owned temporary mesh and destroying it afterward.

## Prototype a graph

Open **Tools > Templates > Node Editor**. Add two nodes, drag the headers, click Out on the first and In on the second. Disconnect removes the outgoing link. [NodeWindow](Editor/NodeWindow.cs) uses IMGUI windows and Bézier curves with one output per node.

The graph is window state. For a reusable graph asset store node IDs and links in a ScriptableObject. Record changes with Undo, validate missing endpoints and handle cycles before execution. Use `Event.current.mousePosition` for hit tests and `GUI.matrix` for zoom with saved and restored state.

## Run an Edit Mode test

1. Install **Unity Test Framework**. Use **Window > General > Test Runner** and create an Edit Mode test assembly for the project.
2. Move [MarkerTests](Editor/MarkerTests.cs) to that assembly's folder. Keep its references to the test assemblies and the Editor platform. The guard keeps NUnit out of ordinary compilation. If your test assembly does not define `UNITY_INCLUDE_TESTS`, remove the outer guard in the test-only copy.
3. Open an empty test scene, run **UndoRestoresLocalPosition** and verify that the transient marker disappears. The test records the transform, flushes recorded changes, reverts its own group and checks the result.
4. For further tests use `SetUp` and `TearDown` for fixtures, `TestCase` for multiple inputs and `UnityTest` for work that spans frames. Put production code in a referenced assembly when testing other types from an asmdef.

## Unity reference

[ShaderGUI](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ShaderGUI.html) · [MaterialPropertyDrawer](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MaterialPropertyDrawer.html) · [StateMachineBehaviour](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/StateMachineBehaviour.html) · [AnimationUtility](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AnimationUtility.html) · [Mesh](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Mesh.html) · [Texture2D](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Texture2D.html) · [EditorWindow](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorWindow.html)

[Unity Test Framework manual](https://docs.unity3d.com/Packages/com.unity.test-framework@1.3/manual/index.html)
