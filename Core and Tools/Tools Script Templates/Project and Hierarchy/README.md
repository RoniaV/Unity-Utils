# Project and Hierarchy extensions

## Badges and row callbacks

Enable **Tools > Templates > Show Badges**. Look for a P on prefab assets and a yellow mark on inactive Hierarchy rows. Toggle it again to remove both callbacks. [ProjectBadges](Editor/ProjectBadges.cs) stores this choice for the editor session.

`EditorApplication.projectWindowItemOnGUI` receives an asset GUID and a rectangle. Resolve the path with `AssetDatabase.GUIDToAssetPath`. Hierarchy supplies an object identifier. Unity 6000.5 and later use `hierarchyWindowItemByEntityIdOnGUI` and `EntityIdToObject`. The earlier branch uses integer IDs. Store durable asset references as GUIDs or serialized references.

For a clickable badge use a small region of the row and consume only clicks within it.

```csharp
Rect button = new Rect(rect.xMax - 18f, rect.y, 18f, rect.height);

if (GUI.Button(button, "•", EditorStyles.miniButton))
    EditorGUIUtility.PingObject(item);
```

Drawing-only callbacks can return early outside Repaint. Interactive controls need the input events too. Avoid project-wide searches inside either callback. Cache expensive data and invalidate it on `projectChanged` or `hierarchyChanged`.

## Asset shelf

Open **Tools > Templates > Asset Shelf** and drag several assets into the box. Select another object. The active label changes but the pinned items remain. Create a file named `Example.shelf.txt` with a short message and double-click it.

- `Selection.selectionChanged` triggers a repaint. Pair registration with removal when the window closes.
- `DragUpdated` sets `DragAndDrop.visualMode`. On `DragPerform` call `AcceptDrag`, read `objectReferences` and consume the event. Use `DragAndDrop.paths` for file paths.
- `[OnOpenAsset(1)]` intercepts only the sample suffix. Return false to preserve other handlers. The version guard also covers this callback's identifier.
- To start a drag, call `PrepareStartDrag`, set `objectReferences` and call `StartDrag` on a genuine mouse drag.

## Search

Open Unity Search and enter `tplprefab:chair`. [PrefabSearch](Editor/PrefabSearch.cs) registers an explicit provider so a general search does no extra work. Change the prefix, provider ID and `FindAssets` filter together when adapting it. Use `CreateItem` to return an ID, score, label and path. `toObject` resolves the result to an asset. Narrow the folder array if the project contains many prefabs.

## Unity reference

[EditorApplication](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorApplication.html) · [Selection](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Selection.html) · [DragAndDrop](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/DragAndDrop.html) · [OnOpenAssetAttribute](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Callbacks.OnOpenAssetAttribute.html) · [SearchProvider](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Search.SearchProvider.html) · [SearchItem](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Search.SearchItem.html)
