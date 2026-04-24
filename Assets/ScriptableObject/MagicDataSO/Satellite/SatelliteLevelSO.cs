using UnityEngine;

[CreateAssetMenu(fileName = "Satellite_Level", menuName = "Bullet/Satellite/Level")]
public class SatelliteLevelSO : BaseMagicLevelSO
{
    [Header("Satellite Stats")]
    public float orbitRadius = 2f;
    public float rotationSpeed = 180f;
    public float damageInterval = 0.5f;
}