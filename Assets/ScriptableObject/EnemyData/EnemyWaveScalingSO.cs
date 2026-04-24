using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Scaling/Wave Scaling")]
public class EnemyWaveScalingSO : ScriptableObject
{
    public AnimationCurve hpMultiplier;
    public AnimationCurve damageMultiplier;
    public AnimationCurve speedMultiplier;

    public float GetHpScale(int wave)
    {
        return hpMultiplier.Evaluate(wave);
    }

    public float GetDamageScale(int wave)
    {
        return damageMultiplier.Evaluate(wave);
    }

    public float GetSpeedScale(int wave)
    {
        return speedMultiplier.Evaluate(wave);
    }
}
