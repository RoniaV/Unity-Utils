# Inspectors and drawers

Use [RangeExampleEditor](Editor/RangeExampleEditor.cs) for a minimal IMGUI inspector, [LabelExampleEditor](Editor/LabelExampleEditor.cs) for UI Toolkit and [PaletteEditor](Editor/PaletteEditor.cs) for an asset editor with a preview. The [field guide](FieldGuide.md) covers component-side attributes.

## Draw an inspector

1. Add `RangeExample` to two scene objects and give them different radii.
2. Select both. The inspector handles mixed values. Toggle **Use Target**, change the radius, undo the edit and check **Diameter**.
3. Copy the editor, replace the target type in `CustomEditor` and rename the file and class. Use one custom editor per target type.
4. Add specific controls between `Update` and `ApplyModifiedProperties`. Exclude manually drawn fields from the default pass.

```csharp
serializedObject.Update();
SerializedProperty radius = serializedObject.FindProperty("radius");
EditorGUILayout.Slider(radius, 0f, 20f);
DrawPropertiesExcluding(serializedObject, "m_Script", "radius");
serializedObject.ApplyModifiedProperties();
```

`Update` refreshes the serialized view and discards unapplied local edits. Commit before reading values from a button handler. `CanEditMultipleObjects` enables a shared inspector. Use `hasMultipleDifferentValues` for mixed state, and iterate `targets` for a command that should run once on each object. Serialized editing provides Undo and prefab override tracking for the fields it changes.

### UI Toolkit

Select a GameObject with `LabelExample`. Both controls point at `caption`. The inspector binds the returned tree automatically. In a separate window, call `root.Bind(serializedObject)` from `UnityEditor.UIElements` and unbind when the target changes. For arrays or nested values use `new PropertyField(property)`.

| Need | Useful API |
|---|---|
| Draw default fields | `DrawDefaultInspector`, `DrawPropertiesExcluding`, `PropertyField(property, true)` |
| Read nested data | `FindPropertyRelative`, `arraySize`, `GetArrayElementAtIndex`, `propertyPath` |
| Preserve inspector state | `isExpanded`, `EditorGUILayout.Foldout`, `EditorGUI.IndentLevelScope` |
| Disable or annotate | `DisabledScope`, `HelpBox`, `EditorGUIUtility.labelWidth` |
| Dynamic UI | `RegisterValueChangedCallback`, `TrackPropertyValue`, `SetEnabled`, `SetValueWithoutNotify` |
| Preview | `HasPreviewGUI`, `OnPreviewGUI`, `OnInteractivePreviewGUI`, `RenderStaticPreview` |

## Reusable field behaviour

- `ReadOnlyAttribute` is a runtime marker. Its [drawer](Editor/ReadOnlyDrawer.cs) disables GUI interaction and still asks Unity for the full height of nested data.
- `ShowIfAttribute` stores a sibling's name. [ShowIfDrawer](Editor/InspectorDrawers.cs) resolves it from the serialized path, including arrays. Mixed values and missing conditions leave the field visible. To invert the test change the final boolean expression.
- `SeparatorDrawer` is a decorator. Its height belongs to the space before the field. A decorator can coexist with a property drawer.
- `ButtonAttribute` marks a public parameterless instance method. [RangeHeader](Editor/RangeHeader.cs) listens to `Editor.finishedDefaultHeaderGUI` and limits reflection to this one type. It records the targets before invoking the method and records prefab overrides afterward.

To draw every occurrence of a serializable class instead, target `[CustomPropertyDrawer(typeof(YourData))]`. Read children with `property.FindPropertyRelative("fieldName")`. Pair `EditorGUI.BeginProperty` and `EndProperty` around custom subcontrols. Report the same height you consume. A UI Toolkit drawer can return a visual tree from `CreatePropertyGUI`. Keep `OnGUI` when an IMGUI parent also needs it.

## Reorder a palette

Use **Create > Tool Templates > Palette**. Add three colors, reorder them and expand the preview at the inspector bottom. The preview reads the same array the list edits.

`ReorderableList` lives in `UnityEditorInternal`. Its API can change. Replace it with a bound `ListView` for a UI Toolkit project. Common hooks include `drawHeaderCallback`, `drawElementCallback`, `elementHeightCallback`, `onAddCallback`, `onRemoveCallback` and `onReorderCallback`. Initialize new entries explicitly when copied array values would be misleading.

## Unity reference

[Editor](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/Editor.html) · [CustomEditor](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/CustomEditor.html) · [SerializedObject](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SerializedObject.html) · [SerializedProperty](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/SerializedProperty.html) · [PropertyDrawer](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/PropertyDrawer.html) · [DecoratorDrawer](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/DecoratorDrawer.html) · [EditorGUI](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/EditorGUI.html) · [ListView](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/UIElements.ListView.html)
