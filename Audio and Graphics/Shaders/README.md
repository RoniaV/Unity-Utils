# Shaders

A collection of shaders (some written by me, some adapted from tutorials and other developers) for the **Built-in Render Pipeline**.

## Code shaders

| Shader | Script | What it does |
|---|---|---|
| `RadiusClip.shader` (`Custom/RadiusClip`) | `RadiusClipController` | Shows only the part of an object inside a circle around a world position (measured on the XZ plane). |
| `DepthPreview.shader` (`Custom/DepthPreview`) | `DepthPreviewEffect` | Image effect that shows the depth of the scene as a grayscale image. Meant for debugging. |
| `OccludedMask.shader` (`Custom/OccludedMask`) | - | Draws an object only where it is hidden behind other geometry, e.g. a silhouette behind walls. |
| `MovingDashedLine.shader` (`Custom/MovingDashedLine`) | - | Scrolls a dash texture along an object to make a moving dashed line. |
| `Wobbling.shader` (`Custom/Wobbling`) | - | Makes a texture wobble like a hand-drawn animation, using a flow map. |
| `TMP_DistanceField_InvertColor.shader` (`TextMeshPro/Distance Field Invert`) | - | Modified copy of the TextMeshPro Distance Field shader: the text inverts the colors behind it. |

### Notes

- **RadiusClip**: while no enabled `RadiusClipController` is in the scene, the objects with this shader are not drawn.
- **DepthPreview**: `DepthPreviewEffect` uses `OnRenderImage`, which only exists in the Built-in Render Pipeline. Assign a material that uses the shader so it is included in builds.
- **TMP_DistanceField_InvertColor**: it is based on a shader of Unity's TextMeshPro package, and the only change is the blend mode. It works best with white text.

## Shader Graphs

These graphs are included as they are, and they are pending to be converted to code shaders.

| Graph | Pipeline |
|---|---|
| `GridShader` | Built-in |
| `PreviewShader` | Built-in |
| `HighLightShader` | URP |
