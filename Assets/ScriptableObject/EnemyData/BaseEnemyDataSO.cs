using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "Enemy/Data", order = 0)]
public class BaseEnemyDataSO : ScriptableObject, SpawnableData 
{
    [Header("Base Stats")]
    public float baseMaxHP;
    public float baseDamage;
    public float baseMoveSpeed;
    public float contactDamageCooldown;

    [Header("Visual")]
    public GameObject objectPrefab;
    //public Vector2 size;

    public GameObject Prefab => objectPrefab; //spawnable data

    [Header("Other")]
    public bool canForceKill = true;
    public float expReward;
    [Range(0f, 1f)] public float dropExpOrbRate;
    public List<GameObject> dropItems;
    public SoundDataSO deathSound = null;
    
}
