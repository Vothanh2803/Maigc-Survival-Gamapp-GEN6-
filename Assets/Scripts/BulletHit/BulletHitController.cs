using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletHitController : MonoBehaviour
{
    public GameObject prefabSource;

    public void EndAnimation()
    {
        PoolManager.Instance.Despawn(prefabSource, gameObject);
    }
}
