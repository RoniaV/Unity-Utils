# Creators

Menu options that create folders, scene objects and scripts with the structure I use in my projects.

I organize the assets by **system**, not by type. For example, the material of the player is in `Player/Materials` and not in a global `Materials` folder. This way, when I work on a system, I only need to open its folder to find its scripts, prefabs, animations and sprites.

## Menus

| Where | Menu | What it creates |
|---|---|---|
| Project window | `Create > Folders` | A feature folder with its subfolders: System, Complete System, 3D Object, 2D Object, UI and Editor Tool. |
| Project window | `Create > Scripts` | A script with my code style: MonoBehaviour, Scriptable Object, C# Class, Abstract Class, Interface, Editor Window and Menu Item. |
| Hierarchy and `GameObject` menu | `Structures` | An object with its children: Visible Object, Weapon, Camera Rig, Waypoint Path, UI Screen and Scene Organization. |

- Folders and scripts ask for a name right after being created, like any other asset. Scripts that belong to the editor are created in an `Editor` folder.
- Objects are created below the object you right-click, can be undone with Ctrl+Z and start in rename mode.
- Unity cannot undo changes in the Project window: to remove a folder or a script, delete it.

## How to change it

- **Folders:** edit `Folders/FolderCreationMenu.cs`. Every option is a method with the name of the folder and its subfolders.
- **Structures:** edit `GameObjects/GameObjectCreationMenu.cs`. Every option is a method with the name of the object and its children.
- **Scripts:** edit `Scripts/ScriptTemplates.cs`. `#NAME#` is replaced with the class name and `#TITLE#` with the same name with spaces.
