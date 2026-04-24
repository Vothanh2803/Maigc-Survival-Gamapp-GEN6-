using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private Dictionary<StatType, float> baseStats = new();
    private Dictionary<StatType, float> multiplierBonus = new();

    public event Action<StatType> onStatChanged;

    public void Init(PlayerDataSO data)
    {
        baseStats.Clear();
        multiplierBonus.Clear();

        baseStats[StatType.MaxHP] = data.baseMaxHP;
        baseStats[StatType.Speed] = data.baseSpeed;
        baseStats[StatType.PickupRange] = data.pickupRange;
        baseStats[StatType.ExpGain] = data.expGainMultiplier;
        baseStats[StatType.HpRegen] = data.hpRegenPerSecond;

        foreach (StatType type in Enum.GetValues(typeof(StatType)))
        {
            multiplierBonus[type] = 0f;
        }
    }

    public void AddMultiplier(StatType type, float value)
    {
        multiplierBonus[type] += value / 2f;
        onStatChanged?.Invoke(type);

        //Debug.Log(type + " " + value + " " + multiplierBonus[type]);
    }

    public float GetFinalStat(StatType type)
    {
        float baseValue = baseStats.TryGetValue(type, out var b) ? b : 1f;
        return baseValue * (1f + multiplierBonus[type]);
    }

    public float GetMultiplier(StatType type)
    {
        return 1f + multiplierBonus[type];
    }

    public float GetCrit(StatType type)
    {
        return multiplierBonus[type];
    }

    public void ApplyUpgrade(StatsUpgradeLevelSO levelData)
    {
        AddMultiplier(levelData.statsType, levelData.value);
    }
}
