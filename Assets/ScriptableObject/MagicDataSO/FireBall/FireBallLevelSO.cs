using UnityEngine;

[CreateAssetMenu(fileName = "FireBall_Level", menuName = "Bullet/Fire Ball/Level")]
public class FireBallLevelSO : FlyTypeMagicLevelSO 
{
    [Header("Explosion")]
    public Vector2 scale; 
    public float explosionDamage;

    [Header("Visual Explosion")]
    public GameObject explosionPrefab;

    [Header("Special Audio")]
    public SoundDataSO explosionAudio;
    
}