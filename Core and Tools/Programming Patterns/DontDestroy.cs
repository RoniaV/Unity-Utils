using System.Collections.Generic;
using UnityEngine;

/// <summary>Keeps the object alive between scenes and destroys duplicates that share the same id.</summary>
public class DontDestroy : MonoBehaviour
{
    private static readonly HashSet<string> activeIds = new HashSet<string>();

    [Tooltip("Objects with the same id are considered the same one. If empty, the object name is used.")]
    [SerializeField] string id = "";

    private string registeredId;


    // Keeps the set clean when Enter Play Mode Options skips the domain reload
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        activeIds.Clear();
    }

    void Awake()
    {
        string currentId = string.IsNullOrEmpty(id) ? gameObject.name : id;

        if (!activeIds.Add(currentId))
        {
            Destroy(gameObject);
            return;
        }

        registeredId = currentId;

        // DontDestroyOnLoad only works on root objects
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (registeredId != null)
            activeIds.Remove(registeredId);
    }
}
