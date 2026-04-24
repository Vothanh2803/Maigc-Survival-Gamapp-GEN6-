using UnityEngine;

[CreateAssetMenu(fileName = "StatUpgrade_Level", menuName = "Stats/Level")]
public class StatsUpgradeLevelSO : BaseMagicLevelSO
{
    [Header("Stat Upgrade")]
    public StatType statsType;
    public float value;
    public bool isMultiplier = true;
}
