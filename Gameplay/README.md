# Gameplay

Mechanics and behaviours of characters and levels. Bigger systems have their own folder and README. Single scripts are listed here.

## Systems

| Folder | What it is |
|---|---|
| `2D Click Interact System` | Click (or tap) on 2D objects to interact with them. |
| `3D Interact System` | Look at or point to 3D objects to focus them and interact. |
| `3D IK System` | Foot, hand and head IK for humanoid characters. |
| `Quest System` | Quests completed through stats reported by the game. |
| `Input and Mouse` | Aiming joystick, trajectory preview, mouse follow and cursor scripts. |

## Scripts

| Script | What it does |
|---|---|
| `TopDownMovement2D` | Top-down 2D movement with a Rigidbody2D. It comes with WASD, arrow keys and gamepad controls and an optional Animator. |
| `FieldOfView2D` | Draws a 2D field of view mesh blocked by obstacles. `SetAimDirection` changes where it looks. |
| `CollisionEvent2D` / `CollisionEvent3D` | Raise an event (UnityEvent and C# event) when colliding with objects of the chosen layers. |
| `WrapArea` / `WrapAround` | Teleport an object to the opposite side of an area when it leaves it. |
| `LevelFlipper` | Mirrors a level horizontally and/or vertically, randomly on start or with `Flip`. |
| `PlayAnimRandom` | Fires an Animator trigger at random intervals. |

## Notes

- `TopDownMovement2D` uses the **New Input System**: it has its own `InputAction` field with default controls.
- `FieldOfView2D` is inspired by a Code Monkey tutorial.
