# Creators

Small Unity menu commands for projects organized by feature. Create a player, UI or transition folder where it belongs. Add a hierarchy or generate a script when you need one.

## Install

Copy this directory into `Assets/Editor/Creators` or any existing `Editor` folder. Keep `Scripts/Templates` next to `ScriptCreator.cs`. The menu commands do not depend on the Tools Script Templates collection. No installation outside the project is needed.

Designed for Unity 2022.3 LTS and Unity 6. The name callback switches to `AssetCreationEndAction` and `EntityId` in 6000.5. If you use custom assembly definitions, place the creators in an editor-only assembly with access to UnityEditor.

## Feature folders

Open the destination in Project. Right-click and choose **Create > Folders**, enter the parent name and press Return. Escape cancels the name edit. Unity resolves the current Project directory, including when a file is selected. Use a writable directory under `Assets`.

| Command | Children |
|---|---|
| System | Scripts |
| 3D Object | Scripts, Prefabs, 3D Models, Materials |
| 2D Object | Scripts, Prefabs, Sprites |
| UI | Scripts, Prefabs, Sprites, Animations |
| Editor Tool | Editor |
| Scene | Scenes, Scripts, Prefabs, Lighting |
| Complete System | Scripts, Prefabs, Data, Animations, Audio, Visuals |

### Define your own structure

1. Use **Create > Folders > Folder Structure Preset**. Keep the preset in an Editor folder since it references an editor-only class.
2. Name the asset `EnemyStructure`. Set **Default Name** to `New Enemy`. Add one entry per path in **Paths**.
3. For example, enter `Scripts`, `Prefabs`, `Data`, `Visuals/3D Models` and `Visuals/Materials`. The two paths share one Visuals folder.
4. Open your destination, then **Create > Folders > From Preset...**. Choose the preset with the object picker. Check the preview and click **Name Folder**.
5. Rename the new folder to `Archer`. Repeat with `Guard` to reuse the structure.

Every path is relative. Use forward slashes. Empty entries, hidden paths, reserved names, inconsistent case, leading or trailing spaces and parent traversal are rejected before creating the root. Repeating an exact entry is harmless. The preset stores a recipe. Editing it leaves previously created folders alone.

If the root name is taken, Unity adds a suffix. Subfolders use the actual returned path. Creating files and folders is a disk operation outside the hierarchy Undo group. Cancel before confirming. An unexpected disk failure can leave a partial folder. The console reports the affected location so you can inspect it without losing new work.

## Scene objects

Right-click in Hierarchy and open **Structures**, or use **GameObject > Structures**. A context click supplies the parent. Under a normal Transform the new root starts at the parent's origin. Without context the target is the active scene or the open prefab stage. Unity selects the root for renaming. With custom shortcuts or a different focused window use the Hierarchy rename command.

| Command | Result |
|---|---|
| Visible Object | Visuals |
| Weapon | Visuals and FirePoint |
| Camera Rig | A Pivot holding a Camera five local units back. No extra AudioListener. |
| Waypoint Path | Point 0 and Point 1, ready to move |
| UI Screen | Stretch anchors on Background, Content and Overlay. Adds a screen space Canvas on the root if none exists above it. |
| Scene Organization | A Scene root holding Systems, Environment, Characters, Gameplay, UI and Audio |
| Create Parent From Selection | Inserts a Group at the first sibling index, preserving the selected objects' order and world transforms |
| Create Visual Parent | Gives a new parent the selected object's name, position and rotation. Moves the original under it as Visuals and keeps its scale on the child. |

The two grouping commands operate on top-level selected Transform objects. Select siblings in one scene, or a single root for **Create Visual Parent**. Nested selections move with their selected ancestors. RectTransforms, prefab stage roots and nested prefab parts are excluded. Group uses the mean of the selected pivots, so meshes of different sizes receive equal weight. Its axes match the previous parent. Both operations preserve local scale signs, even under a scaled ancestor.

Create Visual Parent keeps existing components, references and children on the original object. Check animation paths and code that uses `transform.parent` or hard-coded names after wrapping. Undo and Redo act on the creation as a group. A subsequent manual rename may be a separate step. The UI command only creates layout containers. Add your preferred scaler, raycaster and event system when needed.

## C# scripts

Right-click in Project and choose **Create > Scripts**.

| Category | Templates |
|---|---|
| General | MonoBehaviour, Scriptable Object, C# Class, Abstract Class, Abstract MonoBehaviour, Interface, Extension Methods, Generic Class |
| Editor | Custom Inspector, Editor Window (IMGUI), Editor Window (UI Toolkit), Property Drawer, Property Attribute, Menu Item, Editor Tool, Scene Overlay, Asset Postprocessor, Scripted Importer |

- Type a unique class name using English letters, digits and underscores, beginning with a letter. Spaces are removed, the initial letter is capitalized, and interfaces receive a single conventional `I` prefix. A local file collision appends a number to both file and class. Type names in other folders and namespaces are your responsibility.
- Editor scripts go inside the current Editor subtree or a new adjacent `Editor` folder. Runtime scripts requested inside Editor move to the parent of the first Editor directory. The Property Attribute command also emits runtime code so a component can use it in a player build.
- For a **Custom Inspector** or **Property Drawer**, select or drag a public target script into the picker. Use a class matching its file name. The generated editor must reference the target's assembly. For the drawer example create a property attribute first, wait for compilation, then choose its script. The default drawer shows the field as read-only.
- For a **Scripted Importer**, choose an unused extension and update the generated attribute before adding matching assets. For an **Asset Postprocessor**, the default filter only matches `Assets/<ClassName>/`.
- Rename the example extension method if you create several extension classes for the same receiver.

### Customize generated source

Edit a file in [Scripts/Templates](Scripts/Templates/). `#NAME#` is the final identifier, `#TITLE#` its display name, `#TARGET#` the qualified inspected type, and `#EXTENSION#` a lower-case extension. Keep `#NAME#` in each template. The interface template uses `interface #NAME#`. These text files are expanded by the local creator. The equivalent examples in Tools Script Templates have concrete names and their own namespaces.

## Quick checks

1. Create a duplicate System folder, then cancel a third one. Verify each completed folder has exactly one Scripts directory.
2. Test a nested preset with repeated shared prefixes. Replace one entry with `../Outside` and verify the warning appears.
3. Group two rotated siblings under a scaled parent. Check positions, then Undo and Redo. Wrap one prefab root and check that its instance link survives.
4. Generate `IDamageable`, a settings asset type and a window from a feature directory. Check file names and the new Editor child after Unity recompiles.

## Unity reference

[CreateFolder](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetDatabase.CreateFolder.html) · [RegisterCreatedObjectUndo](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Undo.RegisterCreatedObjectUndo.html) · [MenuItem](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MenuItem.html) · [Hierarchy](https://docs.unity3d.com/2022.3/Documentation/Manual/Hierarchy.html)
