# Asset Tools

| File | What it is |
|---|---|
| `Editor/AssetPostprocessorTemplate` | Changes the import settings of textures automatically when they are imported. |
| `Editor/BatchProcessTemplate` | Command that processes the selected assets, with a progress bar. |

## How to automate an import

1. Create a class in an `Editor` folder that inherits from `AssetPostprocessor`.
2. Add one of the messages below. `assetPath` is the asset that is being imported and `assetImporter` is its importer.
3. Check the path to apply it only to the assets you want, and `assetImporter.importSettingsMissing` to apply it only the first time.

| Message | When it is called |
|---|---|
| `OnPreprocessTexture`, `OnPreprocessModel`, `OnPreprocessAudio` | Before importing that type of asset. Here the import settings are changed. |
| `OnPostprocessTexture`, `OnPostprocessModel` | After importing it. |
| `static OnPostprocessAllAssets(...)` | After any import, with the list of imported, deleted and moved assets. |

## How to process many assets

1. Get the assets: `Selection.GetFiltered<T>(SelectionMode.Assets)`, or `AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Folder" })` and `AssetDatabase.GUIDToAssetPath`.
2. Change them. For importers use `AssetImporter.GetAtPath(path)` and `SaveAndReimport()`. For ScriptableObjects use `EditorUtility.SetDirty` and `AssetDatabase.SaveAssets()`. For prefabs use `PrefabUtility.LoadPrefabContents`, `SaveAsPrefabAsset` and `UnloadPrefabContents`.
3. Put `AssetDatabase.StartAssetEditing()` before the loop and `StopAssetEditing()` after it, inside `try` and `finally`. This makes Unity refresh only once.
4. Show the progress with `EditorUtility.DisplayProgressBar` and always call `ClearProgressBar` at the end.

## Notes

- Import settings changes cannot be undone with Ctrl+Z. Use version control.
- The Furniture Database Tool has an example of a batch edit of prefabs: [Furniture Database Tool](../../Furniture%20Database%20Tool).

## Links

- [AssetPostprocessor](https://docs.unity3d.com/ScriptReference/AssetPostprocessor.html)
- [AssetDatabase](https://docs.unity3d.com/ScriptReference/AssetDatabase.html)
- [EditorUtility.DisplayProgressBar](https://docs.unity3d.com/ScriptReference/EditorUtility.DisplayProgressBar.html)
