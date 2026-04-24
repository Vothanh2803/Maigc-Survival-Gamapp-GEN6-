using UnityEngine;

[CreateAssetMenu(fileName = "ElectricZone_Data", menuName = "Bullet/Electric Zone/Data", order = 0)]
public class ElectricZoneDataSO : BaseMagicDataSO {

    public ElectricZoneLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }

}