using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
#if UNITY_6000_5_OR_NEWER
using ObjectId = UnityEngine.EntityId;
#else
using ObjectId = System.Int32;
#endif

namespace ToolTemplates.Project
{
    /// <summary>Displays the active selection and accepts dropped assets or opened shelf notes.</summary>
    public class AssetShelf : EditorWindow
    {
        [SerializeField] Object[] pinned = new Object[0];


        [MenuItem("Tools/Templates/Asset Shelf")]
        private static void Open()
        {
            GetWindow<AssetShelf>("Asset Shelf");
        }

        [OnOpenAsset(1)]
        private static bool OpenNote(ObjectId id, int line)
        {
#if UNITY_6000_5_OR_NEWER
            Object asset = EditorUtility.EntityIdToObject(id);
#else
            Object asset = EditorUtility.InstanceIDToObject(id);
#endif
            if (!AssetDatabase.GetAssetPath(asset).EndsWith(".shelf.txt"))
                return false;

            GetWindow<AssetShelf>("Asset Shelf").pinned = new[] { asset };
            return true;
        }

        void OnEnable()
        {
            Selection.selectionChanged += Repaint;
        }

        void OnDisable()
        {
            Selection.selectionChanged -= Repaint;
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("Active", Selection.activeObject != null ? Selection.activeObject.name : "None");
            Rect area = GUILayoutUtility.GetRect(0f, 56f, GUILayout.ExpandWidth(true));
            GUI.Box(area, "Drop objects here");
            Event current = Event.current;

            if (area.Contains(current.mousePosition) && (current.type == EventType.DragUpdated || current.type == EventType.DragPerform))
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                if (current.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();
                    pinned = DragAndDrop.objectReferences;
                }

                current.Use();
            }

            foreach (Object item in pinned)
            {
                EditorGUILayout.ObjectField(item, typeof(Object), true);

                if (item is TextAsset note)
                    EditorGUILayout.SelectableLabel(note.text, EditorStyles.wordWrappedLabel, GUILayout.Height(90f));
            }
        }
    }
}
