using System.Collections.Generic;
using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Looks up definitions by stable ID and checks authoring mistakes on demand.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        [SerializeField] ItemDefinition[] items = new ItemDefinition[0];


        public bool TryGet(string id, out ItemDefinition result)
        {
            foreach (ItemDefinition item in items)
            {
                if (item != null && item.Id == id && !string.IsNullOrWhiteSpace(id))
                {
                    result = item;
                    return true;
                }
            }

            result = null;
            return false;
        }

        [ContextMenu("Validate IDs")]
        private void ValidateIds()
        {
            HashSet<string> ids = new HashSet<string>();

            for (int i = 0; i < items.Length; i++)
            {
                ItemDefinition item = items[i];

                if (item == null || string.IsNullOrWhiteSpace(item.Id))
                    Debug.LogWarning($"Entry {i} has no item or ID.", this);
                else if (!ids.Add(item.Id))
                    Debug.LogWarning($"Duplicate ID: {item.Id}", this);
            }
        }
    }
}
