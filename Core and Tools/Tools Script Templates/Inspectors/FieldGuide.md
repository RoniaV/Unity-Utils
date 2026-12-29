# Inspector field guide

[RangeExample](RangeExample.cs) is a live sampler. The following tables also cover attributes that belong on other target types or change lifecycle behaviour. Apply only the ones the component needs.

## Serialization and access

| Declaration | Effect or use |
|---|---|
| `[SerializeField] float speed` | A private field visible to the serializer and default inspector. Expose read access with `public float Speed => speed`. |
| `[field: SerializeField] public float Speed { get; private set; }` | Targets the auto-property backing field. Use `field:` on its tooltip and range too. |
| `[System.Serializable]` | Enables a plain class or struct to be stored inside its owner. |
| `[SerializeReference]` | Stores managed references, nulls and derived classes within one host. Use a serializable concrete class. Share data across hosts with an asset. |
| `[System.NonSerialized]` | Keeps a public field out of serialized state. |
| `[HideInInspector]` | Hides a serialized field without discarding it. |
| `[FormerlySerializedAs("oldName")]` | Migrates an older serialized field name. Import `UnityEngine.Serialization`. Preserve migration attributes until all content has been resaved. |
| `[MovedFrom("Old.Namespace")]` | Supplies type migration information. Import `UnityEngine.Scripting.APIUpdating`. Preserve script meta files when moving scripts. |
| `ISerializationCallbackReceiver` | Convert unsupported representations to serialized lists and rebuild caches after loading. |

Unity normally serializes supported fields. Static, constant and readonly fields are unsuitable for authored values. Editing a backing field bypasses the property's setter. Validate loaded data separately. A property drawer needs the actual serialized name, such as `<Speed>k__BackingField`. Prefer an explicit field for a stable path when other tools access it.

```csharp
[System.Serializable]
public abstract class Reward
{
    public abstract int GetAmount();
}

[System.Serializable]
public class FixedReward : Reward
{
    public override int GetAmount() => 5;
}

// Inside the host component
[SerializeReference] Reward reward = new FixedReward();
```

Changing the concrete type can be implemented with `SerializedProperty.managedReferenceValue` and a popup. Do not assign a UnityEngine.Object to a managed-reference field. For a dictionary, serialize keys and values in `OnBeforeSerialize`, rebuild in `OnAfterDeserialize` and handle duplicate keys. Keep these callbacks limited to owned data because serialization can run on a worker thread.

## Presentation

| Attribute | Result |
|---|---|
| `Header("Movement")`, `Space(8f)` | A section title and extra vertical space |
| `Tooltip("World units per second.")` | Help text on hover. Include units and special values. |
| `InspectorName("Follow Target")` | Friendly label for an enum entry |
| `Range(0f, 1f)`, `Min(0f)` | Slider or lower bound in the inspector. Clamp programmatic input separately. |
| `Delayed` | Commit eligible values on Return or focus loss |
| `Multiline(3)`, `TextArea(2, 8)` | Fixed lines or a growing text box with scrolling |
| `ColorUsage(true, true)` | Displays alpha and enables HDR |
| `GradientUsage(true)` | Enables an HDR gradient |
| `ContextMenuItem("Reset", nameof(ResetSpeed))` | Adds a field context action |
| `ContextMenu("Rebuild")` | Puts a parameterless instance method in the component menu |
| `ReadOnly`, `ShowIf`, `Button`, `Separator` | Project attributes implemented here. Copy the associated drawers and header too. |

```csharp
[field: Header("Dialogue")]
[field: SerializeField, TextArea(3, 10)]
public string Text { get; private set; }
```

For a message containing text and a linked object, keep both in one serializable entry. Reordering an array of entries keeps those references aligned.

## Type and execution attributes

| Attribute or hook | Use |
|---|---|
| `RequireComponent(typeof(Rigidbody))` | Adds a dependency when attaching the component. Audit existing instances separately. |
| `DisallowMultipleComponent` | Prevents another instance of the same component family on the object |
| `AddComponentMenu("Gameplay/Sensor")` | Chooses the component menu path |
| `HelpURL("https://…")` | Links the inspector help button to the component's documentation |
| `CreateAssetMenu` | Specifies menu name, file name and order for a ScriptableObject |
| `DefaultExecutionOrder(-50)` | Places a behaviour before default-order scripts. Explicit dependencies are easier to track. |
| `ExecuteAlways` | Runs callbacks during editing and in prefab stages. Guard play-only effects. |
| `ExecuteInEditMode` | Older edit-mode pattern. Prefer ExecuteAlways when handling prefab editing explicitly. |
| `SelectionBase` | Makes the object a selection root when picking children in Scene |
| `ImageEffectAllowedInSceneView` | Allows a compatible Built-in camera effect in Scene |
| `HideFlags` | Runtime flags for temporary objects, inspector visibility and persistence. Clean up objects your tool owns. |

## Reset, validation and play state

- `Reset` provides defaults when a component is added in the editor or the user chooses Reset. A good place to find a sibling component.
- `OnValidate` can run after deserialization, a reload or an inspector edit. Clamp numbers, enforce relationships and recompute simple derived values. It may run frequently and off the main thread. Avoid creating objects, rendering, searching the scene or writing files here.
- Use an explicit inspector button for expensive changes. In editor UI code, `EditorApplication.delayCall` moves work outside the current inspector pass. Check that the target still exists.
- `Application.isPlaying` reports the global play state. `Application.IsPlaying(gameObject)` checks whether a specific object belongs to the playing world, important when the prefab stage stays open.
- `#if UNITY_EDITOR` excludes editor APIs from player builds. Keep complete editor classes in an Editor folder. `OnEnable` and `OnDisable` should pair subscriptions even when domain reload is disabled.

```csharp
[SerializeField] float minimum;
[SerializeField] float maximum = 5f;

void OnValidate()
{
    minimum = Mathf.Max(0f, minimum);
    maximum = Mathf.Max(minimum, maximum);
}
```

Try pasting a negative number, duplicating the object and resetting the component. Then test a runtime assignment through your own method. The method must enforce its own invariants.

## Unity reference

[Serialization](https://docs.unity3d.com/2022.3/Documentation/Manual/script-Serialization.html) · [SerializeField](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SerializeField.html) · [SerializeReference](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SerializeReference.html) · [PropertyAttribute](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/PropertyAttribute.html) · [OnValidate](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MonoBehaviour.OnValidate.html) · [Reset](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MonoBehaviour.Reset.html) · [ExecuteAlways](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ExecuteAlways.html) · [ISerializationCallbackReceiver](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/ISerializationCallbackReceiver.html)
