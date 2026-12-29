using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Lets each item select a pricing strategy without a switch on the item type.</summary>
    public abstract class PriceRule : ScriptableObject
    {
        public abstract int Apply(int price);
    }
}
