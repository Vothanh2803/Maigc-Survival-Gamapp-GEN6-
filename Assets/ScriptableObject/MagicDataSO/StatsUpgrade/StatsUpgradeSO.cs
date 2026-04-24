using UnityEngine;

[CreateAssetMenu(fileName = "StatsUpgrade_Data", menuName = "Stats/Data")]
public class StatsUpgradeSO : BaseMagicDataSO
{
    public StatsUpgradeLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}
