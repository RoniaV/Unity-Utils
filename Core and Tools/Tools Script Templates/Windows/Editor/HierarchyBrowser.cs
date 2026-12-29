using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToolTemplates.Windows
{
    /// <summary>Shows the selected transform's children in a UI Toolkit tree.</summary>
    public class HierarchyBrowser : EditorWindow
    {
        private int nextId;


        [MenuItem("Tools/Templates/Selection Tree")]
        private static void Open()
        {
            GetWindow<HierarchyBrowser>("Selection Tree");
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            rootVisualElement.Add(new Button(Rebuild) { text = "Read Selection" });
            Rebuild();
        }

        private void Rebuild()
        {
            TreeView previous = rootVisualElement.Q<TreeView>();
            previous?.RemoveFromHierarchy();

            if (Selection.activeTransform == null)
                return;

            nextId = 0;
            TreeView tree = new TreeView();
            tree.style.flexGrow = 1f;
            tree.makeItem = () => new Label();
            tree.bindItem = (item, index) => ((Label)item).text = tree.GetItemDataForIndex<string>(index);
            tree.SetRootItems(new List<TreeViewItemData<string>> { Read(Selection.activeTransform) });
            rootVisualElement.Add(tree);
            tree.Rebuild();
        }

        private TreeViewItemData<string> Read(Transform item)
        {
            List<TreeViewItemData<string>> children = new List<TreeViewItemData<string>>();

            foreach (Transform child in item)
                children.Add(Read(child));

            return new TreeViewItemData<string>(nextId++, item.name, children);
        }
    }
}
