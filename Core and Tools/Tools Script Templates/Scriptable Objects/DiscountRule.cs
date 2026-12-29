using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Applies an authored percentage to an item's base price.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Discount Rule")]
    public class DiscountRule : PriceRule
    {
        [SerializeField, Range(0f, 1f)] float discount = 0.2f;


        public override int Apply(int price)
        {
            return Mathf.RoundToInt(price * (1f - discount));
        }
    }
}
