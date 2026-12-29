using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToolTemplates.Windows
{
    /// <summary>Loads a UXML layout and shows a searchable list of project prefabs.</summary>
    public class BrowserWindow : EditorWindow
    {
        private readonly List<string> paths = new List<string>();
        private ListView results;


        [MenuItem("Tools/Templates/Prefab Browser")]
        private static void Open()
        {
            GetWindow<BrowserWindow>("Prefab Browser");
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(this))).Replace('\\', '/');
            VisualTreeAsset layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(folder + "/Browser.uxml");
            StyleSheet style = AssetDatabase.LoadAssetAtPath<StyleSheet>(folder + "/Browser.uss");

            if (layout == null || style == null)
            {
                root.Add(new Label("Keep Browser.uxml and Browser.uss next to BrowserWindow.cs."));
                return;
            }

            layout.CloneTree(root);
            root.styleSheets.Add(style);
            results = root.Q<ListView>("results");
            results.makeItem = () => new PrefabRow();
            results.bindItem = (item, index) => ((PrefabRow)item).Bind(paths[index]);
            results.fixedItemHeight = 24f;
            results.itemsSource = paths;
            root.Q<TextField>("filter").RegisterValueChangedCallback(change => Refresh(change.newValue));
            Refresh("");
        }

        private void Refresh(string filter)
        {
            paths.Clear();

            foreach (string guid in AssetDatabase.FindAssets("t:Prefab " + filter, new[] { "Assets" }))
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));

            paths.Sort();
            results.Rebuild();
        }
    }

    /// <summary>Reuses the same button as a virtualized row changes its bound asset.</summary>
    public class PrefabRow : VisualElement
    {
        private readonly Button button;
        private string path;


        public PrefabRow()
        {
            button = new Button(() => EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(path)));
            button.AddToClassList("prefab");
            Add(button);
        }

        public void Bind(string assetPath)
        {
            path = assetPath;
            button.text = Path.GetFileNameWithoutExtension(path);
            button.tooltip = path;
        }
    }
}
