# ScriptableObjects

Start with [ItemSettings](ItemSettings.cs) for a tiny read-only settings asset. Use **Create > Scriptable Objects > Item Settings**. Drag the asset onto a serialized `ItemSettings` field and read `settings.Duration`. Both consumers see edits to the same asset.

## Definitions, databases and interchangeable behaviour

1. Create an **Item Definition** from **Create > Tool Templates**. Set its ID, icon, description and price. An ID is a stable key. The asset name can change.
2. Create a **Discount Rule** and assign it to the definition. `ItemDefinition.GetPrice()` applies the selected strategy. Add another [PriceRule](PriceRule.cs) subclass to support different pricing without modifying consumers.
3. Create an **Item Database** and add the definitions. Run **Validate IDs** from the inspector context menu to find missing or duplicate entries.
4. Look up an item from gameplay code.

```csharp
if (database.TryGet("health_potion", out ItemDefinition item))
    Debug.Log(item.GetPrice());
```

[ItemDatabase](ItemDatabase.cs) uses a linear scan for a short authored list. Build a nonserialized dictionary for large catalogs. Rebuild the index when a definition changes and check for duplicate keys before filling it.

For dialogue data, serialize one entry per line and optional target object. This keeps them together when reordering.

```csharp
[System.Serializable]
public class Message
{
    [field: SerializeField, TextArea(3, 10)] public string Text { get; private set; }
    [field: SerializeField] public GameObject VisualPrefab { get; private set; }
}
```

An asset can reference prefab assets. Resolve scene-specific objects from a consuming component when loading the scene.

## Separate authored defaults and live state

[SignalChannel](SignalChannel.cs) and [IntVariable](IntVariable.cs) demonstrate a shared signal and a value with change notification.

1. Create an Int Variable and Signal Channel. Assign both to two GameObjects with [VariableExample](VariableExample.cs).
2. Enable **Use Copy** on one listener. Enter Play Mode and select the channel asset and use **Raise In Play Mode** in its context menu. You can also call `channel.Raise()` from a button or event. The Console reports each value.
3. Disable one listener, raise again and re-enable it. The private copy has its own lifetime. If two listeners increment the same shared variable, a single signal applies both increments. Put the mutation in one owner when that is unwanted.
4. Exit Play Mode. The initial value remains authored on the asset. Reset shared state from one session owner with `ResetValue()` if you disable domain reload.

`Instantiate(source)` duplicates serialized data but referenced assets can still be shared. Destroy only the temporary objects you own. A runtime variable is not a save file. Persist progress separately. Direct edits to serialized asset fields during Play Mode can remain in the editor after leaving play.

## Creation and lifecycle

| API | Use |
|---|---|
| `CreateAssetMenu` | Add the type to Create and choose its default name |
| `CreateInstance<T>()` | Allocate an in-memory object using Unity's lifecycle |
| `Instantiate(source)` | Copy an authored asset to isolate mutable state |
| `OnEnable`, `OnDisable` | Initialize transient data and release subscriptions when loaded or unloaded |
| `OnValidate` | Validate simple values in the editor. Avoid loading other assets here. |
| `Destroy` | Release owned runtime copies |
| `ProjectWindowUtil.CreateAsset` | Ask the user for a name, as in [SettingsFactory](Editor/SettingsFactory.cs) |
| `AssetDatabase.CreateAsset` | Save an asset at an explicit unique path in editor code |
| `AddObjectToAsset` | Embed related objects in a single file |
| `Undo.RecordObject`, `EditorUtility.SetDirty`, `AssetDatabase.SaveAssetIfDirty` | Record an edit, mark an asset modified and explicitly persist it |

```csharp
ItemSettings settings = ScriptableObject.CreateInstance<ItemSettings>();
string path = AssetDatabase.GenerateUniqueAssetPath("Assets/ItemSettings.asset");
AssetDatabase.CreateAsset(settings, path);
EditorGUIUtility.PingObject(settings);
```

Keep the factory in Editor. Put runtime models where players can compile them. Use a direct serialized reference from a scene or prefab to include an asset in a build, or load it through your project's chosen asset system.

## Unity reference

[ScriptableObject](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ScriptableObject.html) · [CreateAssetMenuAttribute](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/CreateAssetMenuAttribute.html) · [CreateInstance](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ScriptableObject.CreateInstance.html) · [Instantiate](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Object.Instantiate.html) · [CreateAsset](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetDatabase.CreateAsset.html) · [AddObjectToAsset](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetDatabase.AddObjectToAsset.html)
