# Audio and Graphics

Sound, camera, shaders and visual effects.

## Systems

| Folder | What it is |
|---|---|
| `FMOD System` | Sound and music managers for FMOD. |
| `Shaders` | Shaders and Shader Graphs for the Built-in Render Pipeline. |
| `Camera` | Camera shake, zoom, follow, billboard and pixel camera. |
| `Spiral Drawer` | Draws a spiral with a LineRenderer. |

## Scripts

| Script | What it does |
|---|---|
| `FootstepsController` | Plays randomized footstep sounds while the character walks (`StartWalking` / `StopWalking`). |
| `AudioSpectrumVisualizer` | Music-player style visualizer: resizes UI bars with the spectrum of an AudioSource. |
| `ParticleAutoDestroy` | Destroys or deactivates the object when its particle systems finish. |

## Notes

- `AudioSpectrumVisualizer` uses the direct children of its object as bars if the list is empty. The sample count must be a power of two between 64 and 8192 (it is corrected in the inspector).
