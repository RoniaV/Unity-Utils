using UnityEditor;
using UnityEngine;

namespace FurnitureDatabaseTool
{
    public enum FurnitureType
    {
        Floor,
        Wall,
        Furniture
    }

    /// <summary>Creates furniture prefabs and calculates the ids of the new database entries.</summary>
    public static class FurnitureFactory
    {
        // Every type has its own range of ids
        private const int FloorFirstId = 0;
        private const int WallFirstId = 100;
        private const int FurnitureFirstId = 200;

        /// <summary>Returns the next free id of the type, or -1 if its range is full.</summary>
        public static int GetNextId(ObjectsDatabase database, FurnitureType type)
        {
            int firstId = GetFirstId(type);
            int lastId = GetLastId(type);
            int nextId = firstId;

            foreach (ObjectData data in database.objectsData)
            {
                if (data.ID >= firstId && data.ID <= lastId && data.ID >= nextId)
                    nextId = data.ID + 1;
            }

            return nextId > lastId ? -1 : nextId;
        }

        /// <summary>Saves a copy of the base prefab as a new prefab with the sprite assigned. The rotated version has the sprite flipped.</summary>
        public static GameObject CreatePrefab(GameObject basePrefab, string folderPath, string furnitureName, Sprite sprite, bool rotated)
        {
            GameObject instance = Object.Instantiate(basePrefab);
            instance.name = furnitureName;

            SpriteRenderer spriteRenderer = instance.GetComponentInChildren<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.flipX = rotated;

            string fileName = rotated ? $"{furnitureName}_R.prefab" : $"{furnitureName}.prefab";

            // If a prefab with the same name exists, a number is added to the name instead of overwriting it
            string path = AssetDatabase.GenerateUniqueAssetPath($"{folderPath}/{fileName}");
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path, out bool success);

            Object.DestroyImmediate(instance);

            if (!success)
                Debug.LogError($"The prefab {path} could not be created.");

            return success ? prefab : null;
        }

        private static int GetFirstId(FurnitureType type)
        {
            switch (type)
            {
                case FurnitureType.Floor:
                    return FloorFirstId;
                case FurnitureType.Wall:
                    return WallFirstId;
                default:
                    return FurnitureFirstId;
            }
        }

        private static int GetLastId(FurnitureType type)
        {
            switch (type)
            {
                case FurnitureType.Floor:
                    return WallFirstId - 1;
                case FurnitureType.Wall:
                    return FurnitureFirstId - 1;
                default:
                    return int.MaxValue;
            }
        }
    }
}
