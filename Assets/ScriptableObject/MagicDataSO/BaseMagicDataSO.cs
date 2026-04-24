using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AttributeMilestone
{
    public int targetLevel;
    public List<MagicAttributeSO> availableAttributes;
}

public abstract class BaseMagicDataSO : ScriptableObject
{
    public string magicName;
    public Sprite icon;
    public int maxLevel;
    public bool hasDurationCooldown;

    public abstract BaseMagicLevelSO GetLevelData(int level);

    [Header("Attribute System")]
    public List<AttributeMilestone> attributeMilestones; 
    public AttributeMilestone GetMilestoneAtLevel(int level)
    {
        if (attributeMilestones == null) return null;
        return attributeMilestones.Find(m => m.targetLevel == level);
    }
}

