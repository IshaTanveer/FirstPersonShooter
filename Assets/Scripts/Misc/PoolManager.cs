using UnityEngine;
using UnityEngine.Pool;

public class PoolManager<T> where T : Component
{
    T prefab;
    ObjectPool<T> pool;
    public PoolManager(T prefab, int dafaultCapacity = 20, int maxSize = 100)
    {
        this.prefab = prefab;
        pool = new ObjectPool<T>(
            createFunc: CreateProjectiles,
            actionOnGet: OnGetFromPool,
            actionOnRelease : OnReleaseToPool, 
            actionOnDestroy : OnDestroyPooledObject,
        true, dafaultCapacity, maxSize);
    }
    T CreateProjectiles()
    {
        return Object.Instantiate(prefab);
    }
    void OnGetFromPool(T item)
    {
        item.gameObject.SetActive(true);
    }
    void OnReleaseToPool(T item)
    {
        item.gameObject.SetActive(false);
    }
    void OnDestroyPooledObject(T item)
    {
        if(item != null) Object.Destroy(item.gameObject);
    }
    public T Get()
    {
        return pool.Get();
    }
    public void Release(T item)
    {
        pool.Release(item);
    }
}
