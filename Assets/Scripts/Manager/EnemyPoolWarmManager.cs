using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct EnemyWarmupData
{
    public string enemyName; // Để dễ quản lý trong Inspector
    public GameObject prefab;
    public int count;
}

public class EnemyPoolWarmManager : MonoBehaviour
{
    public static EnemyPoolWarmManager Instance;

    [Header("Configuration")]
    [SerializeField] private List<EnemyWarmupData> enemiesToWarmup;
    [SerializeField] private int creationPerFrame = 5;

    [Header("Status")]
    public bool isWarmingUp = false;
    public bool canWarm;

    private void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {
        if (canWarm) StartCoroutine(StartWarmupRoutine());
    }

    public IEnumerator StartWarmupRoutine()
    {
        isWarmingUp = true;
        Debug.Log("--- Start Pooling Warmup ---");

        foreach (var data in enemiesToWarmup)
        {
            if (data.prefab == null || data.count <= 0) continue;

            int spawnedCount = 0;
            while (spawnedCount < data.count)
            {
                int batchSize = Mathf.Min(creationPerFrame, data.count - spawnedCount);
                
                PoolManager.Instance.PreWarmObject(data.prefab, batchSize);
                
                spawnedCount += batchSize;

                yield return null; 
            }
        }

        Debug.Log("--- Finished Pooling Warmup ---");
        isWarmingUp = false;
    }
}