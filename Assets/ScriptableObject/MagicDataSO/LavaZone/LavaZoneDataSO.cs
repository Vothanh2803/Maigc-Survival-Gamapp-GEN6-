using UnityEngine;

[CreateAssetMenu(fileName = "LavaZone_Data", menuName = "Bullet/Lava Zone/Data", order = 0)]
public class LavaZoneDataSO : BaseMagicDataSO {

    public LavaZoneLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }

}