using UnityEngine;

/// <summary>Base class for MonoBehaviour singletons: destroys duplicates and can persist between scenes.</summary>
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T I { get; private set; }

    [SerializeField] bool persistBetweenScenes = true;


    // Derived classes that need their own Awake/OnDestroy must override them and call base.Awake()/base.OnDestroy()
    protected virtual void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = (T)this;

        if (persistBetweenScenes)
        {
            // DontDestroyOnLoad only works on root objects
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        if (I == this)
            I = null;
    }
}
