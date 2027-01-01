using UnityEngine;

/// <summary>Template that shows the attributes and callbacks that change how a component looks in the Inspector.</summary>
[AddComponentMenu("Templates/Attributes Template")]
[DisallowMultipleComponent]
public class AttributesTemplate : MonoBehaviour
{
    // A property needs "field:" to put an attribute on its hidden backing field
    [field: Header("Properties")]
    [field: SerializeField] public int Health { get; private set; } = 10;

    [Header("Numbers")]
    [Tooltip("Text shown when the mouse is over the field.")]
    [ContextMenuItem("Reset speed", nameof(ResetSpeed))]
    [SerializeField] float speed = 5f;
    [SerializeField, Range(0f, 1f)] float chance = 0.5f;
    [SerializeField, Min(0)] int amount = 1;

    [Space]
    [Header("Text and colors")]
    [SerializeField, TextArea(2, 5)] string description;
    [SerializeField, ColorUsage(true, true)] Color color = Color.white;

    [Header("Read only and hidden")]
    [SerializeField, ReadOnly] float currentValue;
    [HideInInspector] public int hiddenValue;


    // Called when the component is added and when Reset is chosen in the component menu
    void Reset()
    {
        speed = 5f;
    }

    // Called when a value changes in the Inspector (and when the script is loaded)
    void OnValidate()
    {
        amount = Mathf.Max(amount, 1);
    }

    public void ResetValues()
    {
        ResetSpeed();
        chance = 0.5f;
        amount = 1;
    }

    // Appears in the component menu (the three dots)
    [ContextMenu("Print Values")]
    private void PrintValues()
    {
        Debug.Log($"Speed: {speed}, chance: {chance}, amount: {amount}", this);
    }

    private void ResetSpeed()
    {
        speed = 5f;
    }
}
