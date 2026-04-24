using UnityEngine;

[CreateAssetMenu(fileName = "Tsunami_Data",menuName = "Bullet/Tsunami/Data")]
public class TsunamiDataSO : BaseMagicDataSO
{
    public TsunamiLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}
