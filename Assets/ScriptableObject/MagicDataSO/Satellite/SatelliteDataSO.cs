using UnityEngine;

[CreateAssetMenu(fileName = "Satellite_Data",menuName = "Bullet/Satellite/Data")]
public class SatelliteDataSO : BaseMagicDataSO
{
    public SatelliteLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}
