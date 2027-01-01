# Inspectors

| File | What it is |
|---|---|
| `AttributesTemplate` | Component that uses the most common attributes and the `Reset` and `OnValidate` callbacks. |
| `ReadOnlyAttribute` and `Editor/ReadOnlyDrawer` | Template of an attribute with its property drawer. |
| `Editor/CustomInspectorTemplate` | Template of a custom Inspector for `AttributesTemplate`. |

## Attributes

| Attribute | Where | What it does |
|---|---|---|
| `[SerializeField]` | Field | Shows a private field in the Inspector and saves it. |
| `[HideInInspector]` | Field | Saves a public field but hides it. |
| `[NonSerialized]` | Field | A public field that is neither saved nor shown. |
| `[field: SerializeField]` | Property | Saves an auto-property. Other attributes also need `field:` (`[field: Header("")]`). |
| `[Header("")]`, `[Space]` | Field | Title and space between fields. |
| `[Tooltip("")]` | Field | Text shown when the mouse is over the field. |
| `[Range(min, max)]`, `[Min(x)]` | Field | Slider and minimum value. |
| `[Delayed]` | Field | The value changes when you press Enter, not while you type. |
| `[TextArea(min, max)]`, `[Multiline]` | Field | Text box with several lines. |
| `[ColorUsage(showAlpha, hdr)]` | Field | Options of the color picker. |
| `[InspectorName("")]` | Enum value | Name shown in the Inspector. |
| `[ContextMenuItem("name", "method")]` | Field | Adds an option to the right-click menu of the field. |
| `[FormerlySerializedAs("oldName")]` | Field | Keeps the saved value after renaming the field. |
| `[AddComponentMenu("path")]` | Class | Where the component is in the Add Component menu. |
| `[RequireComponent(typeof(X))]` | Class | Adds component X automatically and prevents removing it. |
| `[DisallowMultipleComponent]` | Class | Only one on each object. |
| `[ExecuteAlways]` | Class | Runs `Update` and other messages in Edit mode too. |
| `[SelectionBase]` | Class | Clicking a child in the Scene view selects this object. |
| `[HelpURL("")]` | Class | The help button of the component opens this link. |
| `[ContextMenu("name")]` | Method | Adds the method to the component menu (the three dots). |

## Callbacks

- `Reset()`: when the component is added and when Reset is chosen in its menu. Use it for default values that depend on the object.
- `OnValidate()`: when a value changes in the Inspector. Use it to clamp values or keep two values consistent. Do not create or destroy objects inside it.

## How to make a custom Inspector

1. Create a class in an `Editor` folder that inherits from `Editor`, with `[CustomEditor(typeof(MyComponent))]`.
2. Find the properties in `OnEnable` with `serializedObject.FindProperty("fieldName")`.
3. Draw them in `OnInspectorGUI`, between `serializedObject.Update()` and `serializedObject.ApplyModifiedProperties()`. This gives Undo and prefab support.
4. To change the component directly (for example from a button), call `Undo.RecordObject(target, "name")` first.

| API | What it does |
|---|---|
| `DrawDefaultInspector()` | Draws all the fields as usual. |
| `DrawPropertiesExcluding(serializedObject, "m_Script", "field")` | All the fields except the ones in the list. |
| `EditorGUILayout.PropertyField(property)` | Draws one property with its attributes. |
| `EditorGUILayout.HelpBox(text, MessageType)` | Info, warning or error box. |
| `EditorGUI.BeginChangeCheck()` and `EndChangeCheck()` | Detect if the user changed a control. |
| `[CanEditMultipleObjects]` | Allows the Inspector with several objects selected. Use `targets` instead of `target`. |

## How to make a property drawer

1. Create the attribute (a class that inherits from `PropertyAttribute`) outside the `Editor` folder.
2. Create the drawer in an `Editor` folder with `[CustomPropertyDrawer(typeof(MyAttribute))]`, inheriting from `PropertyDrawer`.
3. Draw the field in `OnGUI(Rect position, SerializedProperty property, GUIContent label)`.
4. If the field has another height than normal, return it in `GetPropertyHeight`. To hide a field depending on a condition (a "ShowIf"), return 0 there and do not draw it.

## Links

- [Editor](https://docs.unity3d.com/ScriptReference/Editor.html) and [CustomEditor](https://docs.unity3d.com/ScriptReference/CustomEditor.html)
- [SerializedProperty](https://docs.unity3d.com/ScriptReference/SerializedProperty.html)
- [PropertyDrawer](https://docs.unity3d.com/ScriptReference/PropertyDrawer.html)
- [Attributes of UnityEngine](https://docs.unity3d.com/ScriptReference/HeaderAttribute.html) (the other attributes are in the same list)
