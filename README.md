# Unity Utils

A collection of scripts, systems and tools that I reuse between my Unity (C#) projects. Everything is organized by area, and every piece is independent and documented in its own folder.

## Project explanation / Features

**What it is:** a set of reusable pieces taken from my projects: from a single script that you drag and drop to complete systems with their own setup. You copy the folder you need into your project.

**What it is not:** a package or a framework. There is no installer and no assembly definitions, and the pieces do not need each other, except for the few dependencies listed in the [Dependencies](#dependencies) section.

### Gameplay

Mechanics and behaviours of characters and levels. [Folder](Gameplay/)

| Folder | What it does |
|---|---|
| [2D Click Interact System](Gameplay/2D%20Click%20Interact%20System) | Click or tap on 2D objects to interact with them. |
| [3D Interact System](Gameplay/3D%20Interact%20System) | Look at or point to 3D objects to focus them and interact. |
| [3D IK System](Gameplay/3D%20IK%20System) | Foot, hand and head IK for humanoid characters. |
| [Quest System](Gameplay/Quest%20System) | Quests completed through stats reported by the game. |
| [Input and Mouse](Gameplay/Input%20and%20Mouse) | Aiming joystick, shot trajectory preview and pointer scripts. |

![Interaction system in action](ADD_IMAGE_OR_GIF_PATH_HERE)

![Foot IK on stairs](ADD_IMAGE_OR_GIF_PATH_HERE)

It also has single scripts, such as top-down movement, a 2D field of view or screen wrap. They are listed in the folder.

### UI and Narrative

Menus, texts, dialogues and everything related to showing information to the player. [Folder](UI%20and%20Narrative/)

| Folder | What it does |
|---|---|
| [Menu System](UI%20and%20Narrative/Menu%20System) | Menu screens with transitions, navigation history and Back (also from UI buttons). |
| [Chat System](UI%20and%20Narrative/Chat%20System) | Chat conversations like a messaging app, with messages written by the player. |
| [Text Displayer](UI%20and%20Narrative/Text%20Displayer) | Texts shown sentence by sentence with a typewriter effect. |
| [Language System](UI%20and%20Narrative/Language%20System) | Texts in several languages read from a CSV exported from a spreadsheet. |

![Chat system](ADD_IMAGE_OR_GIF_PATH_HERE)

### Audio and Graphics

Sound, camera, shaders and visual effects. [Folder](Audio%20and%20Graphics/)

| Folder | What it does |
|---|---|
| [FMOD System](Audio%20and%20Graphics/FMOD%20System) | Sound and music managers for FMOD. |
| [Camera](Audio%20and%20Graphics/Camera) | Camera shake, zoom, bounded follow, billboard and pixel camera. |
| [Shaders](Audio%20and%20Graphics/Shaders) | Shaders for the Built-in Render Pipeline. |
| [Spiral Drawer](Audio%20and%20Graphics/Spiral%20Drawer) | Draws a spiral with a LineRenderer. |

![Shaders and camera effects](ADD_IMAGE_OR_GIF_PATH_HERE)

### Core and Tools

Foundations used by other systems, and tools for development and publishing. [Folder](Core%20and%20Tools/)

| Folder | What it does |
|---|---|
| [Programming Patterns](Core%20and%20Tools/Programming%20Patterns) | Singleton, timer, object pool, state machine and `DontDestroy`. |
| [Scene Transition System](Core%20and%20Tools/Scene%20Transition%20System) | Scene loading with visual transitions chosen on every load. |
| [Build and Debug](Core%20and%20Tools/Build%20and%20Debug) | Utilities to test during development and to publish a game, and menus to create folders, objects and scripts. |
| [Furniture Database Tool](Core%20and%20Tools/Furniture%20Database%20Tool) | Editor tool to add furniture to a database and edit prefabs in batch. |
| [Tools Script Templates](Core%20and%20Tools/Tools%20Script%20Templates) | Templates to copy and paste to make editor tools: inspectors, windows, menus, Scene tools, gizmos and more. |

![Furniture Database Tool](ADD_IMAGE_OR_GIF_PATH_HERE)

## Dependencies

| What | Needed by |
|---|---|
| `Singleton<T>` (Programming Patterns) | `GPGManager`, `SceneLoader`, `QuestManager`, `LocalizationManager` and the FMOD managers. |
| TextMeshPro | UI scripts, `Chat System`, `Text Displayer`, `Language System` and `Typer`. |
| FMOD for Unity | `FMOD System`. |
| Google Play Games plugin for Unity | `GPGManager`. |

The rest of the folders only need Unity and the Input System package. The README of each folder says what it needs.

## AI Disclaimer

The scripts come from my own projects. They were cleaned up and refactored with the help of AI, under my direction and review. Specifically:

- **Cleanup of my code:** formatting, dead code and bug fixes in the scripts that I wrote.
- **Comments and READMEs:** all the code comments and all the READMEs were written with AI.
- **Refactored:** some scripts were refactored in order to separate logic from previous games or responsibilities.
- **Creators and Tools Script Templates:** these two folders (`Build and Debug/Editor/Creators` and `Tools Script Templates`) were generated with AI from my specifications.
- **Shaders:** all shaders were written with AI (or modified from shaders that were public online), since I don't know shader programming.
