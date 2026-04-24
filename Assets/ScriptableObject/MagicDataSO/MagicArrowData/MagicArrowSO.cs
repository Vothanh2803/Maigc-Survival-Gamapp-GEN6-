using UnityEngine;

[CreateAssetMenu(fileName = "MagicArrow_Data",menuName = "Bullet/Magic Arrow/Data")]
public class MagicArrowDataSO : BaseMagicDataSO
{
    public MagicArrowLevelSO[] levels;
    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}
