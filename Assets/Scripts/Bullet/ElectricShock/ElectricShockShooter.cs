using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricShockShooter : BaseMagicShooter
{
    [SerializeField] private ElectricShockDataSO data;
    protected override BaseMagicDataSO BaseData => data;

    protected override void PerformShoot(BaseMagicLevelSO baseData)
    {
        if (!(baseData is ElectricShockLevelSO levelData)) return;

        List<Vector2> targetPositions = DetectEnemy.Instance.GetRandomEnemies(levelData.projectileCount);

        for (int i = 0; i < targetPositions.Count; i++)
        {   
            GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, transform.position, Quaternion.identity);

            var bullet = bulletObj.GetComponent<ElectricShockBullet>();
            bullet.prefabSource = levelData.bulletPrefab;

            bullet.Init(levelData, runtime, targetPositions[i]);

        }
        
        SoundManager.Instance.Play(levelData.fireSound, transform.position);
    }
}
