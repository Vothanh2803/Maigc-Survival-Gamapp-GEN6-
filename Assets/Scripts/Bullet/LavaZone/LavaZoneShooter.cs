using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaZoneShooter : BaseMagicShooter
{
    [SerializeField] private LavaZoneDataSO data;
    protected override BaseMagicDataSO BaseData => data;
    
    protected override void PerformShoot(BaseMagicLevelSO baseData)
    {
        if (!(baseData is LavaZoneLevelSO levelData)) return;

        List<Vector2> targetPositions = DetectEnemy.Instance.GetRandomEnemies(levelData.projectileCount);

        for (int i = 0; i < targetPositions.Count; i++)
        {   
            GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, transform.position, Quaternion.identity);

            var bullet = bulletObj.GetComponent<LavaZoneBullet>();

            bullet.prefabSource = levelData.bulletPrefab;
            bullet.Init(levelData, runtime, targetPositions[i]);
        }
    }
}
