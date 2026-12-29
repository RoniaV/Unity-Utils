# Editor state, events and builds

## Preferences with an explicit lifetime

Open **Edit > Project Settings > Tool Templates**. Change the project prefix and enable **Watch this session**. Select a few objects, save a scene and enter and exit Play Mode. Disable the watcher when done.

| Lifetime | API | Example |
|---|---|---|
| One instance | Private fields | A cached Editor or transient preview |
| Window and script recompile | Serialized EditorWindow fields | A selected settings asset |
| Current editor session | `SessionState` | Watcher opt-in |
| Current machine and user | `EditorPrefs` | Include the time in messages |
| Shared project | `SettingsProvider` and `ScriptableSingleton<T>` | A prefix stored under ProjectSettings |

[WorkflowSettings](Editor/WorkflowSettings.cs) writes only the project field to its own file. Version that file if the team should share it. A preference key can include a project identifier for per-project user settings. For a Preferences page set `SettingsScope.User` and a `Preferences/...` path. Call `Save(true)` after a change to write a text asset.

## Event lifecycle

[WorkflowEvents](Editor/WorkflowEvents.cs) initializes after editor load or script reload. It removes its existing delegates before adding them. Keep static initialization light. Defer asset-dependent work until import completes.

| Event | Use |
|---|---|
| `InitializeOnLoad`, `InitializeOnLoadMethod` | Register a service or run setup |
| `EditorApplication.delayCall` | Defer a one-off UI action |
| `EditorApplication.update` | Poll when needed. Throttle with `timeSinceStartup`. |
| `playModeStateChanged` | Handle ExitingEditMode, EnteredPlayMode, ExitingPlayMode and EnteredEditMode |
| `EditorSceneManager.sceneOpened`, `sceneSaved`, `sceneClosed` | Track scene changes without polling |
| `AssemblyReloadEvents.beforeAssemblyReload` | Release temporary resources before recompilation |
| `EditorApplication.quitting` | Close an editor service |

When domain reload is disabled, static fields and handlers can survive a Play Mode transition. Reset state explicitly or use idempotent subscriptions.

## Undo and Redo

Select a disposable scene parent. Run **Tools > Templates > Add Or Remove Test Marker**. Run it again to remove the named child after confirmation. Undo twice, then redo twice. [UndoCommands](Editor/UndoCommands.cs) shows a single history entry for related edits.

| Operation | Call |
|---|---|
| Serialized field | `SerializedObject.Update`, edit, `ApplyModifiedProperties` |
| Direct changes | `Undo.RecordObject` or `RecordObjects` before mutation |
| New object or component | `RegisterCreatedObjectUndo`, `Undo.AddComponent<T>` |
| Reparent or move scenes | `SetTransformParent`, `MoveGameObjectToScene` |
| Snapshot a hierarchy | `RegisterFullObjectHierarchyUndo` |
| Remove | `Undo.DestroyObjectImmediate` |
| Group actions | `IncrementCurrentGroup`, `GetCurrentGroup`, `SetCurrentGroupName`, `CollapseUndoOperations` |
| Refresh UI | Subscribe to `Undo.undoRedoPerformed` and unsubscribe on disable |

Record prefab instance overrides after direct edits. If an editor intentionally bypasses Undo, use `EditorSceneManager.MarkSceneDirty` for scenes or `EditorUtility.SetDirty` for assets as appropriate. Undo of a scene edit does not restore arbitrary files written to disk.

## Progress and cancellation

The [prefab batch](../Asset%20Pipeline/Editor/PrefabBatch.cs) uses a cancelable progress bar. Always clear it, including on exceptions. For background jobs Unity's `Progress` API exposes `Start`, `Report`, `Finish` and `Remove`. Keep Unity object access on the main thread.

```csharp
try
{
    for (int i = 0; i < paths.Length; i++)
    {
        if (EditorUtility.DisplayCancelableProgressBar("Validate", paths[i], (float)i / paths.Length))
            break;

        Debug.Log(AssetDatabase.GetDependencies(paths[i]).Length);
    }
}
finally
{
    EditorUtility.ClearProgressBar();
}
```

## Development builds

[BuildExample](Editor/BuildExample.cs) checks the selected desktop platform and enabled scenes, asks for a destination and creates a timestamped output folder. Install the build support module first. Select **Tools > Templates > Build Desktop Player** only when ready to start a real development build. Its build hooks check the product name and log the output for this command.

Use `BuildPlayerOptions.scenes` for explicit scene order, `target` for platform, `locationPathName` for output and `options` for flags. Inspect `report.summary.result`, `totalSize`, `totalErrors` and `totalTime`. Use `BuildFailedException` to stop an invalid build in `IPreprocessBuildWithReport`. Adjust the scene source for custom Unity 6 build profiles. Do not rely on a post-build hook for cleanup after a failed build.

## Unity reference

[SettingsProvider](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SettingsProvider.html) · [ScriptableSingleton](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ScriptableSingleton_1.html) · [EditorPrefs](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorPrefs.html) · [SessionState](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SessionState.html) · [EditorApplication](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorApplication.html) · [Undo](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Undo.html) · [BuildPlayer](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/BuildPipeline.BuildPlayer.html) · [BuildReport](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Build.Reporting.BuildReport.html)
