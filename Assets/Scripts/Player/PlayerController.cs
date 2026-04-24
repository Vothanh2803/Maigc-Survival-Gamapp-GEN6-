using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] public PlayerDataSO playerData;

    private PlayerStats playerStats;
    private PlayerMagicInventory magicInventory;
    private PlayerHealth playerHealth;
    private PlayerExpManager playerExp;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        magicInventory = GetComponent<PlayerMagicInventory>();
        playerHealth = GetComponent<PlayerHealth>();
        playerExp = GetComponent<PlayerExpManager>();

        InitPlayer();
    }

    private void OnEnable()
    {
        magicInventory.onMagicLevelChanged += OnMagicLevelChanged;
    }

    private void OnDisable()
    {
        magicInventory.onMagicLevelChanged -= OnMagicLevelChanged;
    }

    public void InitPlayer()
    {
        playerStats.Init(playerData);
    }

    public void ResetPlayer()
    {
        playerStats.Init(playerData);
        playerHealth.ResetHeath(playerData.baseMaxHP);
        playerExp.ResetLevel();
    }

    void OnMagicLevelChanged(BaseMagicDataSO magicData, int level)
    {
        if (magicData is StatsUpgradeSO statsUpgrade)
        {
            ApplyStatsUpgrade(statsUpgrade, level);
            return;
        }
    }

    void ApplyStatsUpgrade(StatsUpgradeSO statsUpgrade, int level)
{
    var levelData = statsUpgrade.GetLevelData(level - 1) as StatsUpgradeLevelSO;
    if (levelData == null) return;

    playerStats.ApplyUpgrade(levelData);
}
}
