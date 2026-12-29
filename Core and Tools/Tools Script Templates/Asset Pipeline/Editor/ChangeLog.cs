using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Assets
{
    /// <summary>Observes save, move and delete requests only for a sample project folder.</summary>
    public class ChangeLog : UnityEditor.AssetModificationProcessor
    {
        private const string Root = "Assets/WatchExample/";


        private static string[] OnWillSaveAssets(string[] paths)
        {
            foreach (string path in paths)
            {
                if (path.StartsWith(Root))
                    Debug.Log($"Saving {path}");
            }

            return paths;
        }

        private static AssetMoveResult OnWillMoveAsset(string from, string to)
        {
            if (from.StartsWith(Root))
                Debug.Log($"Moving {from} to {to}");

            return AssetMoveResult.DidNotMove;
        }

        private static AssetDeleteResult OnWillDeleteAsset(string path, RemoveAssetOptions options)
        {
            if (path.StartsWith(Root))
                Debug.Log($"Deleting {path}");

            return AssetDeleteResult.DidNotDelete;
        }
    }
}
