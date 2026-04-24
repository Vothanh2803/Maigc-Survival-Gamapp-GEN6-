using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lofelt.NiceVibrations;

public abstract class BaseItem : MonoBehaviour
{
    public GameObject prefabSource;
    public BaseItemDataSO data;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        //Debug.Log("Player");

        //HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
        
        Collect(other.gameObject);
        Despawn();
    }

    protected abstract void Collect(GameObject player);

    protected virtual void Despawn()
    {
        if (prefabSource != null) PoolManager.Instance.Despawn(prefabSource, gameObject);
        else Destroy(gameObject);
    }

    protected virtual void OnDisable()
    {
        ItemSpawnManager.Instance?.UnregisterItem(gameObject);
    }
}
