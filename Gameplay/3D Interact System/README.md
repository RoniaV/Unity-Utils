# 3D Interact System

Lets the player interact with objects of a 3D scene: look at an object to focus it (highlight) and press a button to interact.

| Script | What it does |
|---|---|
| `IInteractable` | Interface with `Interact`, `FocusEnter` and `FocusExit`. |
| `BasicInteractable` | Ready-to-use `IInteractable`: raises a UnityEvent and shows a highlight object while it is in focus. |
| `Interactor3D` | Casts a ray every frame, keeps the focused `IInteractable` and interacts with it. |

## Setup

1. Add `Interactor3D` to the object that interacts (the player, or any object with a ray source) and assign an **interact** action from your own Input Actions asset.
2. Give the objects a Collider and a `BasicInteractable` (or your own `IInteractable`). The collider can be on a child object. No layers are needed.
3. Set `Interact Range`.

## Ray source

- **Transform**: the ray goes forward from the `Ray Source` (this object if it is empty).
- **Pointer**: the ray goes from the camera through the pointer. The range is measured from the `Ray Source`, which should be the character.

Select the object to see the range as a Gizmo: a ray in Transform mode, and a sphere around the `Ray Source` (plus the pointer ray while playing) in Pointer mode.

## What can be focused

The nearest collider hit by the ray decides. If it has an `IInteractable` it gets the focus; if it is anything else (a wall), nothing is focused, so objects cannot be used through walls. Triggers are ignored by default and the colliders of the character that interacts never block the ray.

## Notes

- The action is enabled by the script but never disabled, because the same action can be used by other scripts.
- `FocusChanged` is raised when the focus changes (with `null` when nothing is in focus). Use it, for example, to show an "Interact" prompt.
- `Interact()` is public, so it can be called without the input action (NPCs, tests).
- It needs the **New Input System**.
