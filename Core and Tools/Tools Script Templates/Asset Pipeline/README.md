# Assets, importers and prefab batches

## Create assets

- Select a folder and choose **Assets > Template Actions > Create Feature Folder**. [AssetCommands](Editor/AssetCommands.cs) converts the returned folder GUID to a path before creating Scripts. This preserves the actual name when Unity adds a suffix.
- In a scene select an object and use **Tools > Templates > Save Selection As Prefab**. The command saves a temporary copy and destroys it in a finally block. Use a plain object without edit-mode side effects when testing.
- Run **Assets > Template Actions > Create Palette Asset**. Inspect the generated texture under Assets. When the Built-in Unlit/Texture shader is available, a material is stored as a sub-asset pointing at the texture. Expand it in Project.

Use `ProjectWindowUtil.CreateAsset` for interactive naming. Use `GenerateUniqueAssetPath` before an explicit `AssetDatabase.CreateAsset` to avoid overwriting an existing file. Call `AddObjectToAsset` only on a compatible Unity-owned asset file. Give every sub-asset a useful name.

| Need | Useful calls |
|---|---|
| Locate assets | `FindAssets("t:Prefab", folders)`, `GUIDToAssetPath`, `AssetPathToGUID` |
| Read | `LoadAssetAtPath<T>`, `LoadMainAssetAtPath`, `LoadAllAssetsAtPath`, `GetDependencies` |
| Manage paths | `IsValidFolder`, `CreateFolder`, `CopyAsset`, `MoveAsset`, `RenameAsset` |
| Persist | `EditorUtility.SetDirty`, `SaveAssetIfDirty`, `SaveAssets`, `ImportAsset` |
| Inspect prefabs | `IsPartOfPrefabAsset`, `IsPartOfPrefabInstance`, `GetCorrespondingObjectFromSource` |
| Prefab edits | `LoadPrefabContents`, `SaveAsPrefabAsset`, `UnloadPrefabContents` |

`ImportAsset` updates one file. Use `Refresh` only when external changes require a scan. For large batches pair `StartAssetEditing` with `StopAssetEditing` in a finally block. Imported objects may be unavailable until the batch finishes.

## Validate and copy

Select one or more .prefab files under Assets and choose **Assets > Template Actions > Validate Selected Prefabs**. Check the Console for missing scripts, including inactive children. The companion **Copy Prefabs With Centered Visuals** command centers a direct child named Visuals in a new file beside each source. Other prefabs are skipped. Cancel stops further copies and keeps completed output.

[PrefabBatch](Editor/PrefabBatch.cs) is a starting point for a batch editor. Keep validation separate from the write loop, ask for confirmation, and release the isolated scene even on failure. To set another field, change the transform edit in `Copy`. Report per-file errors for long jobs.

```csharp
GameObject root = PrefabUtility.LoadPrefabContents(path);

try
{
    root.transform.localRotation = Quaternion.identity;
    PrefabUtility.SaveAsPrefabAsset(root, AssetDatabase.GenerateUniqueAssetPath(path));
}
finally
{
    PrefabUtility.UnloadPrefabContents(root);
}
```

## Import and modification hooks

| Example | Trigger | Change it here |
|---|---|---|
| [TextureImportRule](Editor/TextureImportRule.cs) | Import a texture below `Assets/TextureImportRule/` | Filter `assetPath` first, then configure the TextureImporter before import. |
| [NoteImporter](Editor/NoteImporter.cs) | Create `Example.toolnote` containing plain text | Choose a unique extension, convert file content, give each imported object a stable ID and call `SetMainObject`. |
| [ChangeLog](Editor/ChangeLog.cs) | Save, move or delete files under `Assets/WatchExample/` | Return the original paths and the DidNotMove or DidNotDelete result to let Unity perform the operation. |

Use `OnPreprocessModel`, `OnPostprocessTexture` or `OnPostprocessAllAssets` for other import events. Avoid a SaveAndReimport loop inside a callback. Increment the scripted importer version after changing output semantics. Use `DependsOnSourceAsset` or `DependsOnArtifact` for external inputs.

## Unity reference

[AssetDatabase](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetDatabase.html) · [GenerateUniqueAssetPath](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetDatabase.GenerateUniqueAssetPath.html) · [PrefabUtility](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/PrefabUtility.html) · [AssetPostprocessor](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetPostprocessor.html) · [AssetModificationProcessor](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetModificationProcessor.html) · [ScriptedImporter](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetImporters.ScriptedImporter.html) · [AssetImportContext](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetImporters.AssetImportContext.html)
