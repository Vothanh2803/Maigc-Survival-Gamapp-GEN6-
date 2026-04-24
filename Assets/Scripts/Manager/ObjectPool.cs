using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private GameObject prefab;

    private Queue<GameObject> pool = new();

    public ObjectPool(GameObject prefab)
    {
        this.prefab = prefab;
    }
    
    public GameObject Spawn(Vector2 pos, Quaternion rotate)
    {
        GameObject obj = (pool.Count > 0) ? pool.Dequeue() : GameObject.Instantiate(prefab, pos, rotate);

        obj.transform.position = pos;
        obj.transform.rotation = rotate;
        obj.SetActive(true);

        // gan cho item
        if (obj.TryGetComponent<BaseItem>(out var item))
        item.prefabSource = prefab;

        return obj;
    }

    public void Despawn(GameObject gameObject)
    {
        gameObject.SetActive(false);
        pool.Enqueue(gameObject);
    }

       public void PreWarm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = GameObject.Instantiate(prefab);
            obj.SetActive(false);
            
            if (obj.TryGetComponent<BaseItem>(out var item))
                item.prefabSource = prefab;
            
            pool.Enqueue(obj);
        }
    }
}
