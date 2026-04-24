using UnityEngine;

[CreateAssetMenu(fileName = "ElectricShock_Data",menuName = "Bullet/Electric Shock/Data")]
public class ElectricShockDataSO : BaseMagicDataSO
{
    public ElectricShockLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}
