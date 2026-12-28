using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Database of the objects (furniture, walls and floors) the player can place.</summary>
[CreateAssetMenu(fileName = "ObjectsDatabase", menuName = "Scriptable Objects/Objects Database")]
public class ObjectsDatabase : ScriptableObject
{
    public List<ObjectData> objectsData;


    public ObjectData GetObjectDataWithID(int id)
    {
        ObjectData objectData = objectsData.Find(data => data.ID == id);

        if (objectData == null)
            Debug.LogWarning($"No ObjectData found with ID {id}");

        return objectData;
    }
}

[Serializable]
public class ObjectData
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public int ID { get; private set; }
    [field: SerializeField] public Vector3Int Size { get; private set; } = Vector3Int.one;
    [field: SerializeField] public GameObject Prefab { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }
    [field: SerializeField] public bool CanBeRotated { get; private set; }
    [field: SerializeField] public GameObject RotatedPrefab { get; private set; }
    [field: SerializeField] public bool CanBeOnTop { get; private set; }
    [field: SerializeField] public bool CantBeDeleted { get; private set; }


    public ObjectData(string name, int id, Vector3Int size, GameObject prefab, Sprite icon, bool canBeRotated,
        GameObject rotatedPrefab, bool canBeOnTop = false, bool cantBeDeleted = false)
    {
        Name = name;
        ID = id;
        Size = size;
        Prefab = prefab;
        Icon = icon;
        CanBeRotated = canBeRotated;
        RotatedPrefab = rotatedPrefab;
        CanBeOnTop = canBeOnTop;
        CantBeDeleted = cantBeDeleted;
    }

    public GameObject GetPrefab(bool isRotated)
    {
        return CanBeRotated && isRotated ? RotatedPrefab : Prefab;
    }

    /// <summary>Size of the object. A rotated object swaps its X and Z.</summary>
    public Vector3Int GetSize(bool isRotated)
    {
        return CanBeRotated && isRotated ? new Vector3Int(Size.z, Size.y, Size.x) : Size;
    }
}
