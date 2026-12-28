# Scene Transition System

Loads scenes with a visual transition. The transition that plays when leaving the current scene (**out**) and the one that plays when entering the next scene (**in**) are chosen separately on every load.

| Script | What it does |
|---|---|
| `SceneTransition` | Asset that points to an animation state by name, so transitions can be picked in the inspector. |
| `SceneLoader` | Singleton that plays the out transition, loads the scene asynchronously and plays the in transition. |
| `LoadSceneTrigger` | Component with a public `Load()` to load a scene (by name or build index) from a UnityEvent, e.g. a button. |

## Setup

1. Create a canvas (it can be a prefab) with a full-screen image, an `Animator` and the `SceneLoader` component. The canvas is kept between scenes.
2. In the Animator, add one state per transition (for example `FadeOut`, `FadeIn`, `CircleOut`) and **no connections**. They are played by name.
3. Create a `SceneTransition` asset (`Create > Scriptable Objects > Scene Transition`) for each state and write the state name.
4. Load scenes with `SceneLoader.I.Load(scene, outTransition, inTransition)`, or add a `LoadSceneTrigger` to a button.

```csharp
SceneLoader.I.Load("Level1", fadeOutBlack, fadeInBlack);
SceneLoader.I.Load(2, circleOut, null);   // No in transition
```

## Notes

- An **out** animation ends with the screen covered and an **in** animation starts covered and ends clear. If the last frame of the out animation does not match the first frame of the in animation (for example fade to black, then fade in from orange), the change is visible in one frame.
- Set the Animator `Update Mode` to `Unscaled Time` if scenes can be loaded while `Time.timeScale` is 0.
- `SceneLoader` events: `TransitionStarted`, `ScreenCovered` (out finished, before loading) and `TransitionFinished` (in finished). `IsTransitioning` blocks new loads while it is true.
- `Minimum Covered Time` keeps the screen covered for at least that long, which is useful for a loading screen.
- `PlayTransition(transition)` plays a transition without loading a scene, for example a fade in at the start of the game.
- Requires `Singleton<T>` (Programming Patterns).
