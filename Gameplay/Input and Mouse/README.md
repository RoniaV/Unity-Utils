# Input and Mouse

Scripts that read the pointer (mouse, touch or pen) or handle the cursor.

| Script | What it does |
|---|---|
| `AimJoystick` | World-space joystick to aim and release: dragging aims, releasing outside the deadzone raises `Released`. Exposes `Direction` and `Power`. |
| `TrajectoryPreview` | Draws the predicted path of a shot with bounces, using 2D or 3D physics. Fed with `UpdatePreview(direction, power)`. |
| `FollowMouse` | Moves an object to the pointer position over a plane. It works with orthographic and perspective cameras, with optional smoothing. |
| `CursorLock` | Locks (or confines) and hides the cursor while enabled, and restores it when disabled. |
| `ShowCustomCursor` | Replaces the cursor image. It forces the software cursor in WebGL. |

## Notes

- All of them use the **New Input System**. `FollowMouse` reads `Pointer.current` and `AimJoystick` takes two `InputActionReference` fields (a position action and a press action).
- The actions of `AimJoystick` are enabled by the script but never disabled, because the same action can be used by other scripts.
- `AimJoystick` supports one touch (the primary pointer) and orthographic cameras. For a regular joystick, Unity's `On-Screen Stick` (Input System) is probably a better fit.
- `AimJoystick` and `TrajectoryPreview` are independent: connect them from your own code with `UpdatePreview(joystick.Direction, joystick.Power)`.
