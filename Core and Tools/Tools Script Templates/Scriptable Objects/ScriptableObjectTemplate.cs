using UnityEngine;

/// <summary>Template for a ScriptableObject that stores data as an asset. The asset is created in Create > Scriptable Objects.</summary>
[CreateAssetMenu(fileName = "NewItem", menuName = "Scriptable Objects/Item Template", order = 0)]
public class ScriptableObjectTemplate : ScriptableObject
{
    [field: Header("Data")]
    [field: SerializeField] public int Id { get; private set; }
    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField, TextArea] public string Description { get; private set; }
    [field: SerializeField, Min(0f)] public float Price { get; private set; } = 1f;
    [field: SerializeField] public Sprite Icon { get; private set; }


    // Called when the asset is created and when Reset is chosen in its menu
    void Reset()
    {
        DisplayName = name;
    }

    // Called when a value changes in the Inspector
    void OnValidate()
    {
        Price = Mathf.Max(Price, 0f);
    }

    // Appears in the menu of the asset (the three dots)
    [ContextMenu("Print Data")]
    private void PrintData()
    {
        Debug.Log($"{DisplayName} ({Id}): {Price}", this);
    }
}
