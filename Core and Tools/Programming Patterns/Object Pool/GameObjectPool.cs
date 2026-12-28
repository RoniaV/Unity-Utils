using System.Collections.Generic;
using UnityEngine;

/// <summary>Pool of prefab instances. When it runs out it either creates more instances or reuses the oldest ones.</summary>
public class GameObjectPool : MonoBehaviour
{
    public enum OverflowMode
    {
        Grow,
        Recycle
    }

    [SerializeField] GameObject prefab;
    [SerializeField, Min(1)] int initialSize = 10;
    [Tooltip("Grow: create new instances. Recycle: reuse the oldest instance, even if it is still in use.")]
    [SerializeField] OverflowMode overflowMode = OverflowMode.Grow;
    [Tooltip("Parent of the pooled instances. If empty, this transform is used.")]
    [SerializeField] Transform instancesParent;

    private ObjectPool<GameObject> pool;
    private readonly List<GameObject> instances = new List<GameObject>();
    private int recycleIndex;


    void Awake()
    {
        if (instancesParent == null)
            instancesParent = transform;

        pool = new ObjectPool<GameObject>(CreateInstance, null, instance => instance.SetActive(false), initialSize);
    }

    /// <summary>Returns an active instance placed at the given position and rotation.</summary>
    public GameObject Get(Vector3 position, Quaternion rotation)
    {
        // Check disabled GameOjects
        if (pool.CountInactive == 0)
        {
            foreach (GameObject candidate in instances)
            {
                if (candidate != null && !candidate.activeSelf)
                    pool.Release(candidate);
            }
        }

        GameObject instance;

        if (pool.CountInactive == 0 && overflowMode == OverflowMode.Recycle)
        {
            instance = instances[recycleIndex];
            recycleIndex = (recycleIndex + 1) % instances.Count;

            // Toggle it so OnDisable/OnEnable run again on the reused instance
            instance.SetActive(false);
        }
        else
            instance = pool.Get();

        instance.transform.SetPositionAndRotation(position, rotation);
        instance.SetActive(true);

        return instance;
    }

    /// <summary>Deactivates the instance and makes it available again.</summary>
    public void Release(GameObject instance)
    {
        pool.Release(instance);
    }

    private GameObject CreateInstance()
    {
        GameObject instance = Instantiate(prefab, instancesParent);
        instance.SetActive(false);
        instances.Add(instance);

        return instance;
    }
}
