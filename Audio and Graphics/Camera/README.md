# Camera

| Script | What it does |
|---|---|
| `CameraShake` | Shakes the camera with smooth noise that fades out. `CameraShake.I.Shake(duration, magnitude)`. |
| `CameraZoom` | Zooms an orthographic camera towards a world position and can return to the original view. Raises `OnZoomEnded`. |
| `BoundedCameraFollow2D` | Follows a target without leaving a rectangle (shown with a Gizmo). Optional smoothing. |
| `FollowTarget` | Follows a target with an offset, instantly or smoothly. It is not limited to cameras. |
| `CameraBillboard` | Copies the main camera rotation so the object (e.g. a sprite) faces the camera, once or continuously. |
| `PixelCamera` | Lowers the rendered resolution for a pixelated look. The camera renders to a texture shown in a RawImage. |

## Notes

- `CameraShake` modifies the local position of the object it is on. If another script moves that same object (for example a follow script), put `CameraShake` on a camera that is a child of the object being moved.
- `CameraZoom` only works with orthographic cameras.
- For a complete camera shake package, see [MilkShake](https://assetstore.unity.com/packages/tools/camera/milkshake-camera-shaker-165604) in the Unity Asset Store. It is not included in this repository.
