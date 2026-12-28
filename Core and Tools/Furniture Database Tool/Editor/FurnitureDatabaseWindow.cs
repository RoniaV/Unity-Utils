using UnityEditor;
using UnityEngine;

namespace FurnitureDatabaseTool
{
    /// <summary>Editor window to add furniture to the objects database (creating its prefabs) and to edit many prefabs at once.</summary>
    public class FurnitureDatabaseWindow : EditorWindow
    {
        [SerializeField] ObjectsDatabase database;
        [SerializeField] GameObject basePrefab;
        [SerializeField] DefaultAsset outputFolder;
        [SerializeField] string furnitureName;
        [SerializeField] FurnitureType type = FurnitureType.Furniture;
        [SerializeField] Vector3Int size = Vector3Int.one;
        [SerializeField] Sprite sprite;
        [SerializeField] bool canBeRotated;
        [SerializeField] bool canBeOnTop;
        [SerializeField] bool cantBeDeleted;
        [SerializeField] GameObject[] batchPrefabs;

        private SerializedObject serializedWindow;


        [MenuItem("Tools/Furniture Database")]
        private static void Open()
        {
            GetWindow<FurnitureDatabaseWindow>("Furniture Database");
        }

        void OnEnable()
        {
            serializedWindow = new SerializedObject(this);
        }

        void OnGUI()
        {
            serializedWindow.Update();

            DrawSection("Setup", "database", "basePrefab", "outputFolder");
            DrawNewFurnitureSection();
            DrawBatchSection();

            serializedWindow.ApplyModifiedProperties();
        }

        private void DrawNewFurnitureSection()
        {
            DrawSection("New Furniture", "furnitureName", "type", "size", "sprite", "canBeRotated", "canBeOnTop", "cantBeDeleted");

            string error = GetFormError();

            if (error != null)
                EditorGUILayout.HelpBox(error, MessageType.Info);

            using (new EditorGUI.DisabledScope(error != null))
            {
                if (GUILayout.Button("Add Furniture to Database"))
                    AddFurniture();
            }
        }

        private void DrawBatchSection()
        {
            DrawSection("Batch Edit", "batchPrefabs");
            EditorGUILayout.HelpBox("Applies the BatchOperation method of this window to every prefab of the list. Edit that method to change what it does.", MessageType.None);

            using (new EditorGUI.DisabledScope(batchPrefabs == null || batchPrefabs.Length == 0))
            {
                if (GUILayout.Button("Apply Batch Operation"))
                    ApplyBatchOperation();
            }
        }

        private void DrawSection(string title, params string[] propertyNames)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);

            foreach (string propertyName in propertyNames)
                EditorGUILayout.PropertyField(serializedWindow.FindProperty(propertyName), true);
        }

        // Returns what is missing to add the furniture, or null if everything is correct
        private string GetFormError()
        {
            if (database == null || basePrefab == null || outputFolder == null)
                return "Assign the database, the base prefab and the output folder.";

            if (!AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(outputFolder)))
                return "The output folder is not a folder of the project.";

            if (basePrefab.GetComponentInChildren<SpriteRenderer>() == null)
                return "The base prefab needs a SpriteRenderer (it can be on a child).";

            if (string.IsNullOrWhiteSpace(furnitureName) || sprite == null)
                return "Write a name and assign a sprite.";

            if (size.x < 1 || size.y < 1 || size.z < 1)
                return "Every axis of the size must be at least 1.";

            return null;
        }

        private void AddFurniture()
        {
            int id = FurnitureFactory.GetNextId(database, type);

            if (id < 0)
            {
                Debug.LogError($"There are no free ids left for the type {type}.");
                return;
            }

            string folderPath = AssetDatabase.GetAssetPath(outputFolder);

            GameObject prefab = FurnitureFactory.CreatePrefab(basePrefab, folderPath, furnitureName, sprite, false);
            GameObject rotatedPrefab = canBeRotated
                ? FurnitureFactory.CreatePrefab(basePrefab, folderPath, furnitureName, sprite, true)
                : null;

            if (prefab == null)
                return;

            Undo.RecordObject(database, "Add furniture to database");
            database.objectsData.Add(new ObjectData(furnitureName, id, size, prefab, sprite, canBeRotated, rotatedPrefab, canBeOnTop, cantBeDeleted));

            // Without this, the changes in the asset could be lost when Unity closes
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();

            Debug.Log($"{furnitureName} added to the database with ID {id}.");
        }

        private void ApplyBatchOperation()
        {
            foreach (GameObject prefab in batchPrefabs)
            {
                string path = AssetDatabase.GetAssetPath(prefab);

                if (string.IsNullOrEmpty(path))
                    continue;

                GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);

                BatchOperation(prefabRoot);

                PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Batch operation applied to {batchPrefabs.Length} prefabs.");
        }

        // Edit this method to change every prefab of the list at once. The example puts the sprite object back at the center of the prefab
        private static void BatchOperation(GameObject prefabRoot)
        {
            if (prefabRoot.transform.childCount > 0)
                prefabRoot.transform.GetChild(0).localPosition = Vector3.zero;
        }
    }
}
