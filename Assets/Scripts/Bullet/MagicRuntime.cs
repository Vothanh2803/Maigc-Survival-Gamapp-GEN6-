using System;
using System.Collections.Generic;
using UnityEngine;

public class MagicRuntime
{
    public BaseMagicDataSO magicData { get; private set; }
    public int level { get; private set; }

    public List<MagicAttributeSO> activeAttributes { get; private set; } = new();

    private PlayerStats playerStats;

    public MagicRuntime(BaseMagicDataSO magicData, PlayerStats playerStats)
    {
        this.magicData = magicData;
        this.playerStats = playerStats;
        
        Reset(); 
    }
    public void Reset()
    {
        level = 1;
        activeAttributes.Clear(); 
    }
    public void LevelUp()
    {
        level++;
        ApplyCurrentLevel();
    }

    public void AddAttribute(MagicAttributeSO attr)
    {
        if (!activeAttributes.Contains(attr))
        {
            activeAttributes.Add(attr);
        }
    }

    public bool HasAttribute(MagicAttributeSO attr)
    {
        return activeAttributes.Contains(attr);
    }

    public bool HasAttributeTag(string tag)
    {
        if (string.IsNullOrEmpty(tag)) return false;
        return activeAttributes.Exists(a => a.compilationTag == tag);
    }
    public Sprite GetAttributeSprite()
    {
        if (activeAttributes != null && activeAttributes.Count > 0)
        {
            return activeAttributes[0].attributeSprite;
        }

        return null; 
    }


    public void ApplyCurrentLevel()
    {
        if (magicData is StatsUpgradeSO statsSO)
        {
            var levelData = statsSO.GetLevelData(level - 1) as StatsUpgradeLevelSO;
            if (levelData != null)
            {
                playerStats.ApplyUpgrade(levelData);
            }
        }
    }

    public T GetLevelData<T>() where T : BaseMagicLevelSO
    {
        return magicData.GetLevelData(level - 1) as T;
    }

    public float GetMultiplierStat(float baseStat, StatType statType)
    {
        return baseStat * playerStats.GetMultiplier(statType);
    }

    public float GetCooldown(float baseCooldown)
    {
        return baseCooldown / playerStats.GetMultiplier(StatType.Cooldown);
    }

    public float GetCrit(float baseCrit, StatType statType)
    {
        if (statType != StatType.CritDamage &&  statType != StatType.CritRate) return 0;

        return baseCrit + playerStats.GetCrit(StatType.CritRate);
    }

    
}
