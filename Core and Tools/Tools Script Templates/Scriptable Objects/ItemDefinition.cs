using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Defines one item shared by inventory entries.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField, TextArea(2, 5)] public string Description { get; private set; }
        [field: SerializeField, Min(0)] public int Price { get; private set; }

        [SerializeField] PriceRule rule;


        public int GetPrice()
        {
            return rule != null ? rule.Apply(Price) : Price;
        }
    }
}
