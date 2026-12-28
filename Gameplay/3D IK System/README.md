# 3D IK System

Inverse Kinematics scripts for humanoid characters. Add them to the object that has the `Animator`.

| Script | What it does |
|---|---|
| `FootIK` | Plants each foot on the ground and lowers the body on slopes and stairs. |
| `HandIK` | Moves a hand (and optionally the elbow) towards a target, blending the weight smoothly. |
| `HeadLookAtIK` | Makes the head look at a target, fading out when the target is behind the body. |

## Requirements

- The character must use a **Humanoid** avatar.
- Enable **IK Pass** on the Animator layer (Animator window > Layers > gear icon). `FootIK` and `HeadLookAtIK` use the base layer.
- `FootIK` assumes the origin of the Animator object is at the character's feet.

## FootIK

- The ground is searched above and below the animated foot (`Max Step Height`), only in `Ground Layers`.
- Optional: add float parameters `IKLeftFootWeight` and `IKRightFootWeight` to the Animator and drive them with curves in the animation clips (1 while the foot is planted, 0 while it is in the air). Without them, a foot is only planted when it reaches the ground.
- Set `Weight` to 0 while the character is in the air (e.g. while jumping) and back to 1 when it lands.

## HandIK

- `SetTarget(transform)` chooses what the hand reaches for and `SetWeightGoal(1)` / `SetWeightGoal(0)` blends it in and out.
- An optional elbow hint object makes the elbow bend towards that point.

## HeadLookAtIK

- `SetTarget(transform)` changes what the character looks at. For a first person camera, use an empty object in front of the camera as the target.
