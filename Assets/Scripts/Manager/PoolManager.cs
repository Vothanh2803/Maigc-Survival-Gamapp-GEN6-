using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;
    public GameObject parent;

    Dictionary<GameObject, ObjectPool> pools = new();

    private void Awake() {
        Instance = this;
    }

    public GameObject Spawn(GameObject prefab, Vector2 pos, Quaternion rotate)
    {
        if (!pools.TryGetValue(prefab, out var  pool))
        {
            pool = new ObjectPool(prefab);
            pools.Add(prefab, pool);
        }

        

        return pool.Spawn(pos, rotate);
    }

    public void Despawn(GameObject prefab, GameObject gameObject) 
    {
        if (pools.TryGetValue(prefab, out var pool))
        {
            pool.Despawn(gameObject);
        }
    }

    public void PreWarmObject(GameObject prefab, int count)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new ObjectPool(prefab);
            pools.Add(prefab, pool);
        }
        
        pool.PreWarm(count); 
    }   
}
