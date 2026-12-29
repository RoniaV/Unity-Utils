using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Creates a settings asset and lets the user choose its final name.</summary>
    public static class SettingsFactory
    {
        [MenuItem("Assets/Create/Tool Templates/Settings From Code")]
        private static void Create()
        {
            ItemSettings settings = ScriptableObject.CreateInstance<ItemSettings>();
            ProjectWindowUtil.CreateAsset(settings, "ItemSettings.asset");
        }
    }
}
