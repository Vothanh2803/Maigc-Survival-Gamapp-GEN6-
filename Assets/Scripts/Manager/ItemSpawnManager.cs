using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawnManager : MonoBehaviour
{
    public static ItemSpawnManager Instance;
    
    [Header("Target")]
    [SerializeField] Transform player;

    [Header("Spawn Rate (Tick)")]
    [SerializeField] float spawnRate = 0.1f;
    float spawnMeter;

    [Header("Spawn Radius")]
    [SerializeField] float minRadius = 3f;
    [SerializeField] float maxRadius = 6f;

    [Header("Items")]
    [SerializeField] GameObject[] itemPrefabs;
    private List<GameObject> items = new();

    private Dictionary<GameObject, int> totalSpawnedMap = new Dictionary<GameObject, int>();
    private Dictionary<GameObject, int> activeSpawnedMap = new Dictionary<GameObject, int>();

    [Header("Gimoz")]
    public bool enableGimoz;

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        if (player == null)
        {
            var pObj = GameObject.FindWithTag("Player");
            if(pObj != null) player = pObj.transform;
        }

        PlayAgainManager.Instance.onPlayAgain += ResetAllItem;
        InitCounters();
    }

    private void InitCounters()
    {
        totalSpawnedMap.Clear();
        activeSpawnedMap.Clear();
        foreach (var prefab in itemPrefabs)
        {
            if (!totalSpawnedMap.ContainsKey(prefab)) totalSpawnedMap.Add(prefab, 0);
            if (!activeSpawnedMap.ContainsKey(prefab)) activeSpawnedMap.Add(prefab, 0);
        }
    }

    private void OnEnable()
    {
        if (PlayAgainManager.Instance != null) {
            PlayAgainManager.Instance.onPlayAgain -= ResetAllItem;
            PlayAgainManager.Instance.onPlayAgain += ResetAllItem;
        }
    }

    private void OnDisable()
    {
        if (PlayAgainManager.Instance != null)
            PlayAgainManager.Instance.onPlayAgain -= ResetAllItem;
    }

    private void Update()
    {
        if (GameStateManager.Instance != null && !GameStateManager.Instance.IsPlaying()) return;
        TickSpawn();
    }

    void TickSpawn()
    {
        spawnMeter += spawnRate * Time.deltaTime * GameSpeedManager.Instance.Speed;

        while (spawnMeter >= 1f)
        {
            SpawnItem();
            spawnMeter -= 1f;
        }
    }

    void SpawnItem()
    {
        if (player == null || itemPrefabs.Length == 0) return;

        GameObject prefab = GetValidRandomItemPrefab();
        
        if (prefab == null) return;

        Vector2 pos = GetRandomPosAroundPlayer();

        GameObject itemObject = PoolManager.Instance.Spawn(prefab, pos, Quaternion.identity);

        BaseItem baseItem = itemObject.GetComponent<BaseItem>();
        if (baseItem != null)
        {
            baseItem.prefabSource = prefab;
        }
        items.Add(itemObject);

        IncrementCount(prefab);
    }

    GameObject GetValidRandomItemPrefab()
    {
        List<GameObject> validCandidates = new List<GameObject>();

        foreach (var prefab in itemPrefabs)
        {
            BaseItem baseItemScript = prefab.GetComponent<BaseItem>();
            if (baseItemScript == null || baseItemScript.data == null) continue;

            BaseItemDataSO data = baseItemScript.data;
            
            int currentTotal = totalSpawnedMap.GetValueOrDefault(prefab, 0);
            int currentActive = activeSpawnedMap.GetValueOrDefault(prefab, 0);

            bool canSpawnTotal = (data.maxTotalSpawn == -1) || (currentTotal < data.maxTotalSpawn);
            bool canSpawnActive = (data.maxCurrentSpawn == -1) || (currentActive < data.maxCurrentSpawn);

            if (canSpawnTotal && canSpawnActive)
            {
                validCandidates.Add(prefab);
            }
        }

        if (validCandidates.Count == 0) return null;

        int index = UnityEngine.Random.Range(0, validCandidates.Count);
        return validCandidates[index];
    }

    void IncrementCount(GameObject prefabSource)
    {
        if (!totalSpawnedMap.ContainsKey(prefabSource)) totalSpawnedMap[prefabSource] = 0;
        if (!activeSpawnedMap.ContainsKey(prefabSource)) activeSpawnedMap[prefabSource] = 0;

        totalSpawnedMap[prefabSource]++;
        activeSpawnedMap[prefabSource]++;
    }

    public void AddItem(GameObject itemObject)
    {
        BaseItem baseItem = itemObject.GetComponent<BaseItem>();
        if (baseItem != null)
        {
            baseItem.prefabSource = itemObject;
        }
        items.Add(itemObject);
    }

    public void UnregisterItem(GameObject item)
    {
        if (items.Contains(item))
        {
            items.Remove(item);
        }

        BaseItem baseItem = item.GetComponent<BaseItem>();
        if (baseItem != null && baseItem.prefabSource != null)
        {
            GameObject source = baseItem.prefabSource;
            if (activeSpawnedMap.ContainsKey(source))
            {
                activeSpawnedMap[source]--;
                if (activeSpawnedMap[source] < 0) activeSpawnedMap[source] = 0;
            }
        }
    }

    Vector2 GetRandomPosAroundPlayer()
    {
        Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
        float radius = UnityEngine.Random.Range(minRadius, maxRadius);
        return (Vector2)player.position + dir * radius;
    }

    private void OnDrawGizmosSelected()
    {
        if (player == null) return;
        if (!enableGimoz) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(player.position, minRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.position, maxRadius);
    }

    public void ResetAllItem()
    {
        spawnMeter = 0f;
        InitCounters();

        for (int i = items.Count - 1; i >= 0; i--)
        {
            GameObject item = items[i];
            if (item != null)
            {
                BaseItem baseItem = item.GetComponent<BaseItem>();
                if (baseItem != null && baseItem.prefabSource != null)
                {
                    PoolManager.Instance.Despawn(baseItem.prefabSource, item);
                }
                else
                {
                    Destroy(item);
                }
            }
        }
        items.Clear();
    }
}