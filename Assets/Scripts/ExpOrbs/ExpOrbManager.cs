using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ExpOrbManager : MonoBehaviour
{
    public static ExpOrbManager Instance;

    [Header("References")]
    [SerializeField] GameObject player;
    [SerializeField] TMP_Text expOrbCountText;

    [Header("Orb Data")]
    [SerializeField] ExpOrbSO smallOrbSO;
    [SerializeField] ExpOrbSO mediumOrbSO;
    [SerializeField] ExpOrbSO bigOrbSO;

    [Header("Settings")]
    [SerializeField] int initialOrbCount = 40;
    [SerializeField] int maxOrbOnPlay = 300;
    [SerializeField] int maxGlobalOrb = 1500;

    [Header("Optimization")]
    [SerializeField] float viewDistance = 25f;
    [SerializeField] float cullCheckInterval = 0.5f;

    [Header("Rates")]
    [Range(0f, 1f)] [SerializeField] float smallOrbRate;
    [Range(0f, 1f)] [SerializeField] float mediumOrbRate;
    public float BigOrbRate => Mathf.Clamp01(1f - (smallOrbRate + mediumOrbRate));

    private HashSet<ExpOrb> expOrbs = new HashSet<ExpOrb>();
    private Transform playerPos;
    private PlayerStats playerStats;
    private float viewDistanceSqr;
    private int visibleOrbCount = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (player == null) player = GameObject.Find("Player");
        playerPos = player.transform;
        playerStats = player.GetComponent<PlayerStats>();
        
        viewDistanceSqr = viewDistance * viewDistance;

        SpawnInitialOrbs();
        
        PlayAgainManager.Instance.onPlayAgain += ResetExpOrb;
        StartCoroutine(CullOrbsRoutine());
        StartCoroutine(UpdateUITextRoutine());
    }

    #region Spawning Logic

    void SpawnInitialOrbs()
    {
        for (int i = 0; i < initialOrbCount; i++)
        {
            Vector2 pos = (Vector2)playerPos.position + Random.insideUnitCircle * 10f;
            SpawnOrbInternal(pos, GetOrbDataByChance(), true);
        }
    }

    public void SpawnOrbByChance(Vector2 position, float dropRate)
    {
        if (dropRate != 1.1f && Random.value > dropRate) return;

        if (expOrbs.Count >= maxGlobalOrb) RecycleFurthestOrb();
        
        float distSqr = ((Vector3)position - playerPos.position).sqrMagnitude;
        if (distSqr <= viewDistanceSqr && visibleOrbCount >= maxOrbOnPlay) RecycleFurthestOrb();

        SpawnOrbInternal(position, GetOrbDataByChance(), false);
    }

    void SpawnOrbInternal(Vector2 position, ExpOrbSO data, bool isInit)
    {
        GameObject obj = PoolManager.Instance.Spawn(data.expOrbPrefab, position, Quaternion.identity);
        ExpOrb orb = obj.GetComponent<ExpOrb>();
        
        orb.Init(data, playerPos, playerStats, isInit, data.expOrbPrefab);
        
        expOrbs.Add(orb);
    }

    ExpOrbSO GetOrbDataByChance()
    {
        float rand = Random.value;
        if (rand < smallOrbRate) return smallOrbSO;
        if (rand < smallOrbRate + mediumOrbRate) return mediumOrbSO;
        return bigOrbSO;
    }

    #endregion

    #region Management & Optimization

    void RecycleFurthestOrb()
    {
        ExpOrb furthestOrb = null;
        float maxDistSqr = -1f;
        Vector3 pPos = playerPos.position;

        foreach (var orb in expOrbs)
        {
            if (orb.isMovingToPlayer) continue;

            float d = (orb.transform.position - pPos).sqrMagnitude;
            if (d > maxDistSqr)
            {
                maxDistSqr = d;
                furthestOrb = orb;
            }
        }

        if (furthestOrb != null)
        {
            expOrbs.Remove(furthestOrb);
            furthestOrb.Recycle();
        }
    }

    public void RemoveOrbFromList(ExpOrb orb)
    {
        if (expOrbs.Contains(orb)) expOrbs.Remove(orb);
    }

    IEnumerator CullOrbsRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(cullCheckInterval);
        while (true)
        {
            yield return wait;
            if (playerPos == null) continue;

            int visibleCount = 0;
            Vector3 pPos = playerPos.position;

            foreach (ExpOrb orb in expOrbs)
            {
                if (orb.isMovingToPlayer)
                {
                    orb.SetVisualState(true);
                    visibleCount++;
                    continue;
                }

                float d = (orb.transform.position - pPos).sqrMagnitude;
                bool isVisible = d <= viewDistanceSqr;
                
                orb.SetVisualState(isVisible);
                if (isVisible) visibleCount++;
            }
            visibleOrbCount = visibleCount;
        }
    }

    #endregion

    #region Feature: Collection Item

    public void CollectAllOrbInRadius(float radius)
    {
        List<ExpOrb> orbsToCollect = new List<ExpOrb>();
        Vector3 pPos = playerPos.position;
        float radiusSqr = radius * radius;

        foreach(var orb in expOrbs)
        {
            if (!orb.isMovingToPlayer)
            {
                float distSqr = (orb.transform.position - pPos).sqrMagnitude;
                if (distSqr <= radiusSqr) orbsToCollect.Add(orb);
            }
        }

        foreach(var orb in orbsToCollect) orb.TriggerMoveToPlayer();
    }

    #endregion

    #region Utility

    public void ResetExpOrb()
    {
        List<ExpOrb> temp = new List<ExpOrb>(expOrbs);
        foreach (var orb in temp) orb.Recycle();
        expOrbs.Clear();
        visibleOrbCount = 0;
        SpawnInitialOrbs();
    }

    IEnumerator UpdateUITextRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);
        while(true)
        {
            yield return wait;
            expOrbCountText.text = $"Total: {expOrbs.Count} | View: {visibleOrbCount}";
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (playerPos != null) Gizmos.DrawWireSphere(playerPos.position, viewDistance);
    }

    #endregion
}