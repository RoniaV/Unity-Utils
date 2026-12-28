using System;
using System.Collections.Generic;

/// <summary>Generic object pool in plain C#. It has no Unity dependency, so it can pool any class.</summary>
public class ObjectPool<T> where T : class
{
    public int CountInactive => available.Count;
    public int CountAll { get; private set; }

    private readonly Stack<T> available = new Stack<T>();
    private readonly Func<T> createFunc;
    private readonly Action<T> onGet;
    private readonly Action<T> onRelease;


    public ObjectPool(Func<T> createFunc, Action<T> onGet = null, Action<T> onRelease = null, int prewarm = 0)
    {
        this.createFunc = createFunc;
        this.onGet = onGet;
        this.onRelease = onRelease;

        for (int i = 0; i < prewarm; i++)
            Release(Create());
    }

    /// <summary>Returns a pooled item, creating a new one if none is available.</summary>
    public T Get()
    {
        T item = available.Count > 0 ? available.Pop() : Create();
        onGet?.Invoke(item);

        return item;
    }

    /// <summary>Returns an item to the pool. Releasing the same item twice is not checked.</summary>
    public void Release(T item)
    {
        onRelease?.Invoke(item);
        available.Push(item);
    }

    public void Clear()
    {
        available.Clear();
        CountAll = 0;
    }

    private T Create()
    {
        CountAll++;
        return createFunc();
    }
}
