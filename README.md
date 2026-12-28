# Unity Utils

A collection of scripts, systems and tools that I reuse between my Unity (C#) projects. Everything is organized by area, and every piece is independent and documented in its own folder.

## Project explanation / Features

**What it is:** a set of reusable pieces taken from my projects: from a single script that you drag and drop to complete systems with their own setup. You copy the folder you need into your project.

**What it is not:** a package or a framework. There is no installer and no assembly definitions, and the pieces do not need each other, except for the few dependencies listed in the [DEMO](#demo) section.

### Gameplay

Mechanics and behaviours of characters and levels. [Folder](Gameplay/)

| Folder | What it does |
|---|---|
| [2D Click Interact System](Gameplay/2D%20Click%20Interact%20System) | Click or tap on 2D objects to interact with them. |
| [3D Interact System](Gameplay/3D%20Interact%20System) | Look at or point to 3D objects to focus them and interact. |
| [3D IK System](Gameplay/3D%20IK%20System) | Foot, hand and head IK for humanoid characters. |
| [Quest System](Gameplay/Quest%20System) | Quests completed through stats reported by the game. |
| [Input and Mouse](Gameplay/Input%20and%20Mouse) | Aiming joystick, shot trajectory preview and pointer scripts. |

It also has single scripts, such as top-down movement, a 2D field of view or screen wrap. They are listed in the folder.

### UI and Narrative

Menus, texts, dialogues and everything related to showing information to the player. [Folder](UI%20and%20Narrative/)

| Folder | What it does |
|---|---|
| [Menu System](UI%20and%20Narrative/Menu%20System) | Menu screens with transitions, navigation history and Back (also from UI buttons). |
| [Chat System](UI%20and%20Narrative/Chat%20System) | Chat conversations like a messaging app, with messages written by the player. |
| [Text Displayer](UI%20and%20Narrative/Text%20Displayer) | Texts shown sentence by sentence with a typewriter effect. |
| [Language System](UI%20and%20Narrative/Language%20System) | Texts in several languages read from a CSV exported from a spreadsheet. |

### Audio and Graphics

Sound, camera, shaders and visual effects. [Folder](Audio%20and%20Graphics/)

| Folder | What it does |
|---|---|
| [FMOD System](Audio%20and%20Graphics/FMOD%20System) | Sound and music managers for FMOD. |
| [Camera](Audio%20and%20Graphics/Camera) | Camera shake, zoom, bounded follow, billboard and pixel camera. |
| [Shaders](Audio%20and%20Graphics/Shaders) | Shaders for the Built-in Render Pipeline. |
| [Spiral Drawer](Audio%20and%20Graphics/Spiral%20Drawer) | Draws a spiral with a LineRenderer. |

### Core and Tools

Foundations used by other systems, and tools for development and publishing. [Folder](Core%20and%20Tools/)

| Folder | What it does |
|---|---|
| [Programming Patterns](Core%20and%20Tools/Programming%20Patterns) | Singleton, timer, object pool, state machine and `DontDestroy`. |
| [Scene Transition System](Core%20and%20Tools/Scene%20Transition%20System) | Scene loading with visual transitions chosen on every load. |
| [Build and Debug](Core%20and%20Tools/Build%20and%20Debug) | Utilities to test during development and to publish a game. |
| [Furniture Database Tool](Core%20and%20Tools/Furniture%20Database%20Tool) | Editor tool to add furniture to a database and edit prefabs in batch. |

### Design decisions

- **Input is not part of the logic.** The scripts do not read a specific Input Actions asset. Small scripts have their own `InputAction` field with a default binding, and the systems take actions as `InputActionReference` fields chosen in the inspector. Because of this, the same script works with the action names of any project, and its logic can also be called from code (for example by an NPC).
- **Simple first.** ScriptableObjects are only used where they help (data that is authored as assets, such as conversations or quests).
- **Consistent style.** The same formatting, member order and short English comments in every script.

### Dependencies

| What | Needed by |
|---|---|
| `Singleton<T>` (Programming Patterns) | `GPGManager`, `SceneLoader`, `QuestManager`, `LocalizationManager` and the FMOD managers. |
| TextMeshPro | UI scripts, `Chat System`, `Text Displayer`, `Language System` and `Typer`. |
| FMOD for Unity | `FMOD System`. |
| Google Play Games plugin for Unity | `GPGManager`. |

The rest of the folders only need Unity and the Input System package. The README of each folder says what it needs.

### Third-party assets

- TextMeshPro (Unity)
- Input System (Unity)
- FMOD for Unity (FMOD)
- Google Play Games plugin for Unity (Google)

The `TMP_DistanceField_InvertColor` shader is a modified copy of a shader of Unity's TextMeshPro package.

## AI Disclaimer

The scripts come from my own projects. This repository was cleaned up with the help of AI. Specifically:

- **Cleanup of my code:** formatting, dead code and bug fixes in the scripts that I wrote.
- **Comments and READMEs:** all the code comments and all the READMEs were written with AI.
- **Shaders:** most of shaders were written with AI assistance.
