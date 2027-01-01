# Scriptable Objects

| File | What it is |
|---|---|
| `ScriptableObjectTemplate` | Asset that stores the data of one item. It has `Reset`, `OnValidate` and a context menu. |
| `DatabaseTemplate` | Asset with a list of the previous ones, and a method to find them by id. |

## How to make one

1. Create a class that inherits from `ScriptableObject` and add `[CreateAssetMenu(fileName, menuName)]`.
2. Create the asset in `Assets > Create > Scriptable Objects`.
3. Reference the asset from a component with a `[SerializeField]` field.

My way of writing the data: `[field: SerializeField] public int Id { get; private set; }`. It can be read from other scripts but only be changed in the Inspector.

## Cheat sheet

| What | How |
|---|---|
| Default values | `Reset()` runs when the asset is created. |
| Check values | `OnValidate()` runs when a value changes in the Inspector. |
| Runtime copy | `Instantiate(asset)` creates a copy, so the changes do not modify the asset. |
| Create an asset by code | `ScriptableObject.CreateInstance<T>()` and `AssetDatabase.CreateAsset(asset, path)` (editor only). |
| Save changes made by editor code | `EditorUtility.SetDirty(asset)` and `AssetDatabase.SaveAssets()`. |
| Option in the asset menu | `[ContextMenu("name")]` on a method. |

## Patterns

- **Data asset**: one asset per item, enemy, weapon... (`ScriptableObjectTemplate`).
- **Database**: one asset with the list of the previous ones (`DatabaseTemplate`). A real example is `ObjectsDatabase` in the [Furniture Database Tool](../../Furniture%20Database%20Tool).
- **Variable or event channel**: an asset that stores a value or has an event, to connect objects without referencing each other.

## Notes

- Changes made to an asset in Play mode stay in the Editor. In a build they are lost when the game closes.

## Links

- [ScriptableObject](https://docs.unity3d.com/ScriptReference/ScriptableObject.html)
- [CreateAssetMenu](https://docs.unity3d.com/ScriptReference/CreateAssetMenuAttribute.html)
