using UnityEngine;

[CreateAssetMenu(fileName = "FireBall_Data", menuName = "Bullet/Fire Ball/Data")]
public class FireBallDataSO : BaseMagicDataSO 
{
    public FireBallLevelSO[] levels;

    public override BaseMagicLevelSO GetLevelData(int level)
    {
        return levels[level];
    }
}