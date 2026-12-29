using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Search;
using SearchProvider = UnityEditor.Search.SearchProvider;

namespace ToolTemplates.Project
{
    /// <summary>Finds project prefabs by name using a dedicated Unity Search prefix.</summary>
    public static class PrefabSearch
    {
        [SearchItemProvider]
        private static SearchProvider CreateProvider()
        {
            return new SearchProvider("tool_templates_prefabs", "Project Prefabs")
            {
                filterId = "tplprefab:",
                isExplicitProvider = true,
                fetchItems = (context, items, provider) => Find(context, provider),
                toObject = (item, type) => AssetDatabase.LoadMainAssetAtPath(item.id)
            };
        }

        private static IEnumerable<SearchItem> Find(SearchContext context, SearchProvider provider)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab " + context.searchQuery, new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                yield return provider.CreateItem(context, path, 0, Path.GetFileNameWithoutExtension(path), path, null, null);
            }
        }
    }
}
