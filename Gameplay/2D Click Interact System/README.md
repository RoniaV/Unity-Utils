# 2D Click Interact System

Lets the player interact with 2D objects by clicking (or tapping) them.

| Script | What it does |
|---|---|
| `IClickable` | Interface for anything that reacts to a click (`Click()`). |
| `ClickableObject` | Ready-to-use `IClickable` that raises a UnityEvent. Override `Click()` to extend it. |
| `ClickInteractor2D` | Finds the object under the pointer when the click is released and clicks it. |

## Setup

1. Add `ClickInteractor2D` to any object in the scene.
2. Assign a **position** action (Vector2, e.g. `<Pointer>/position`) and a **click** action (button, e.g. `<Pointer>/press`) from your own Input Actions asset.
3. Give the objects a Collider2D and a `ClickableObject` (or your own `IClickable`). The collider can be on a child object. No layers are needed.

## Notes

- Input: the actions are chosen in the inspector, so the system does not depend on the names used in a project. It needs the **New Input System**.
- The actions are enabled by the script but never disabled, because the same action can be used by other scripts.
- If several clickable objects overlap under the pointer, only one of them is clicked and the order is not guaranteed.
- To block clicks (for example during a scene transition), disable the `ClickInteractor2D` component and enable it again when needed.
- `TryClick(screenPosition)` is public: it clicks without the input actions, so it can also be called from code (NPCs, tests).
