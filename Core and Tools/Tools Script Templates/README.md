# Tools Script Templates

A collection of small starting points for Unity editor work. Each chapter pairs working C# with a short setup, extension recipes and API links. The examples share a chapter when they solve parts of the same job.

## Start here

Copy one chapter under `Assets` and keep its internal `Editor` folder intact. Runtime components and data types belong outside Editor. If you copy an individual inspector or tool, copy its target too, or change the attribute to your own type. Rename files and matching classes together. Give duplicate menus, overlays, importer extensions and shortcuts distinct names.

The examples target Unity 2022.3 LTS and Unity 6. The Project and Hierarchy callbacks switch to EntityId for Unity 6000.5 and later. The shader example uses the Built-in Render Pipeline. Only the optional test needs the Unity Test Framework. There is no dependency on the separate Creators folder.

| I want to… | Start with | What else is there |
|---|---|---|
| Change an inspector | [Inspectors](Inspectors/README.md) | IMGUI, UI Toolkit, drawers, buttons, reorderable list, header and preview |
| Choose an attribute or callback | [Inspector field guide](Inspectors/FieldGuide.md) | Serialization, validation, migration, edit mode and metadata |
| Build a window | [Windows](Windows/README.md) | IMGUI, C#, UXML, USS, custom rows, tree, utility, popup and wizard |
| Add a command | [Menus](Menus/README.md) | Context clicks, dropdowns, validation, shortcuts and held keys |
| Edit paths in Scene | [Scene Tools](Scene%20Tools/README.md) | Global and component tools, tool context, selection, overlays, toolbar and handles |
| Build a complete tool | [Placement Tool](Placement%20Tool/README.md) | Window, settings, preview, raycasts, grid, rotation, prefab instances and Undo |
| Extend Project or Hierarchy | [Project and Hierarchy](Project%20and%20Hierarchy/README.md) | Badges, selection, drag and drop, open handlers and Search |
| Process files and prefabs | [Asset Pipeline](Asset%20Pipeline/README.md) | Creation, sub-assets, validators, batches, import and save hooks |
| Manage editor state or builds | [Editor Workflow](Editor%20Workflow/README.md) | Settings, callbacks, preferences, progress, Undo and build hooks |
| Author reusable data | [Scriptable Objects](Scriptable%20Objects/README.md) | Definitions, settings, strategies, databases, runtime copies, signals and factories |
| Visualize spatial logic | [Gizmos and Handles](Gizmos%20and%20Handles/README.md) | Shape gallery, local and world space, scene labels and editing |
| Start a specialized tool | [Specialized Tools](Specialized%20Tools/README.md) | Materials, animations, generators, mesh preview, nodes and Edit Mode tests |

## Three quick experiments

1. Add `RangeExample` to a GameObject. Toggle **Use Target**, change the radius, edit two objects together and try **Reset Angle** in the header.
2. Open **Tools > Templates > Prefab Browser**. Filter the list and click a row to ping its asset. Change `Browser.uss` to style the rows.
3. Add `EditablePath` to a GameObject. Choose **Draw Path** from the component tools, click in Scene, then switch to Move to edit the points.

## Copying safely

- Place the sample collection in a scratch project when exploring every registration. For a production project, take the chapter you need. The import samples own the `.toolnote` extension and the `Assets/TextureImportRule/` path. The shelf handles `.shelf.txt`.
- Many examples write only after a menu click. File creation and batch output live on disk, while Undo normally applies to scene or serialized object edits. Read the chapter before running a generator.
- The sample tests are guarded by `UNITY_INCLUDE_TESTS`. Follow the [test setup](Specialized%20Tools/README.md) to enable them.
- To adapt a snippet, keep its namespace or import the types it uses. Snippets in the guides assume the surrounding class shown in that chapter.

### Check a port

After importing, check the Console, select multiple targets, modify a prefab instance, undo and redo, recompile with a window open and reopen the project. Make a player build after copying runtime components to catch accidental UnityEditor references.

[Unity 2022.3 scripting reference](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/) · [Unity 6 manual](https://docs.unity3d.com/6000.0/Documentation/Manual/) · [Unity 6.5 identifier migration](https://docs.unity.com/en-us/engine/6000.5/manual/scripting/fundamental-unity-types/instanceid-to-entityid-migration)
