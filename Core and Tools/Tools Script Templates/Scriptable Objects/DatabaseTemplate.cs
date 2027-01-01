using System.Collections.Generic;
using UnityEngine;

/// <summary>Template for a ScriptableObject that keeps a list of assets and finds them by id.</summary>
[CreateAssetMenu(fileName = "NewDatabase", menuName = "Scriptable Objects/Database Template", order = 1)]
public class DatabaseTemplate : ScriptableObject
{
    [field: SerializeField] public List<ScriptableObjectTemplate> Items { get; private set; } = new List<ScriptableObjectTemplate>();


    // Warns about repeated ids as soon as the list is edited
    void OnValidate()
    {
        HashSet<int> ids = new HashSet<int>();

        foreach (ScriptableObjectTemplate item in Items)
        {
            if (item != null && !ids.Add(item.Id))
                Debug.LogWarning($"The id {item.Id} is repeated in {name}.", this);
        }
    }

    public ScriptableObjectTemplate GetItem(int id)
    {
        return Items.Find(item => item.Id == id);
    }
}
