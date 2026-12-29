using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Specialized
{
    /// <summary>Edits a small directed graph with draggable nodes, output links and disconnection.</summary>
    public class NodeWindow : EditorWindow
    {
        [Serializable]
        private class Node
        {
            public Rect rect;
            public string title;
            public int output = -1;
        }

        [SerializeField] List<Node> nodes = new List<Node>();

        private int source = -1;


        [MenuItem("Tools/Templates/Node Editor")]
        private static void Open()
        {
            GetWindow<NodeWindow>("Node Editor");
        }

        void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                if (GUILayout.Button("Add Node", EditorStyles.toolbarButton))
                {
                    int index = nodes.Count;
                    nodes.Add(new Node
                    {
                        title = "Node " + index,
                        rect = new Rect(12f + index % 3 * 190f, 42f + index / 3 * 118f, 166f, 94f)
                    });
                }

                if (GUILayout.Button("Cancel Link", EditorStyles.toolbarButton))
                    source = -1;

                GUILayout.Label(source < 0 ? "Choose an output" : "Choose another node's input");
            }

            Handles.BeginGUI();

            foreach (Node node in nodes)
            {
                if (node.output < 0 || node.output >= nodes.Count)
                    continue;

                Rect destination = nodes[node.output].rect;
                Vector3 from = new Vector3(node.rect.xMax, node.rect.center.y);
                Vector3 to = new Vector3(destination.xMin, destination.center.y);
                Handles.DrawBezier(from, to, from + Vector3.right * 60f, to + Vector3.left * 60f, Color.cyan, null, 3f);
            }

            Handles.EndGUI();
            BeginWindows();

            for (int i = 0; i < nodes.Count; i++)
                nodes[i].rect = GUI.Window(i, nodes[i].rect, DrawNode, nodes[i].title);

            EndWindows();
        }

        private void DrawNode(int index)
        {
            Node node = nodes[index];
            node.title = GUILayout.TextField(node.title);

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(source < 0 || source == index))
                {
                    if (GUILayout.Button("In"))
                    {
                        nodes[source].output = index;
                        source = -1;
                    }
                }

                if (GUILayout.Button("Out"))
                    source = index;
            }

            if (GUILayout.Button("Disconnect"))
                node.output = -1;

            GUI.DragWindow(new Rect(0f, 0f, node.rect.width, 18f));
        }
    }
}
