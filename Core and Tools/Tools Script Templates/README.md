# Tools Script Templates

Templates to copy and paste when making the tools that a technical designer usually needs in Unity. Every folder has the template files and a README with a short how-to guide, a cheat sheet of the most used API and reference links.

| Folder | Templates | For |
|---|---|---|
| [Inspectors](Inspectors) | Attributes, custom Inspector, property drawer | Changing how components look and work in the Inspector. |
| [Editor Windows](Editor%20Windows) | IMGUI window, UI Toolkit window | Tools with their own window. |
| [Menus and Shortcuts](Menus%20and%20Shortcuts) | Menu items, context menus, shortcuts | Adding commands to the Unity menus. |
| [Scene Tools](Scene%20Tools) | Handles, editor tool, overlay | Editing things directly in the Scene view. |
| [Gizmos](Gizmos) | Component gizmos, `DrawGizmo` | Drawing helpers in the Scene view. |
| [Scriptable Objects](Scriptable%20Objects) | Data asset, database | Storing data as assets. |
| [Asset Tools](Asset%20Tools) | Asset postprocessor, batch process | Automating imports and changes on many assets. |

## How to use a template

1. Copy the files to your project. The scripts of the editor (the ones in an `Editor` folder here) have to be in a folder called `Editor`, or the build will fail.
2. Rename the class and the file. They have to have the same name.
3. Delete what you do not need. The comments explain what each part does.

Some templates work together: for example, `CustomInspectorTemplate` edits `AttributesTemplate`. They are written for Unity 2022.3.
