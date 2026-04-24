using UnityEngine;

[CreateAssetMenu(fileName = "FlashShock_Data",menuName = "Bullet/Flash Shock/Data")]
public class FlashShockDataSO : BaseMagicDataSO
{
    public FlashShockLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}
