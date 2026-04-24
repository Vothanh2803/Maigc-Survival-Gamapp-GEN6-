using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashShockShooter : BaseMagicShooter
{
    [SerializeField] private FlashShockDataSO data;
    protected override BaseMagicDataSO BaseData => data;

    [SerializeField] float delayPerShoot = 0.15f;

    protected override void PerformShoot(BaseMagicLevelSO baseData)
    {
        if (baseData is FlashShockLevelSO levelData)
        {
            StartCoroutine(ShootRoutine(levelData));
        }


        // List<Vector2> targets = DetectEnemy.Instance.GetRandomEnemies(1);
        // if (targets.Count == 0) return;

        // Vector2 targetPos = targets[0];

        // EdgeType edgeType = SpawnPosByCamera.Instance.GetRandomEdge();
        // Vector2 startPos = SpawnPosByCamera.Instance.GetPointOnEdge(edgeType);

        // GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, startPos, Quaternion.identity);
        // FlashShockBullet bullet = bulletObj.GetComponent<FlashShockBullet>();
        
        // if (bullet != null)
        // {
        //     bullet.prefabSource = levelData.bulletPrefab;
        //     bullet.Init(levelData, runtime, startPos, targetPos);
            
        //     SoundManager.Instance.Play(levelData.fireSound, transform.position);
        // }
    }

    IEnumerator ShootRoutine(FlashShockLevelSO levelData)
    {
        List<Vector2> targets = DetectEnemy.Instance.GetRandomEnemies(levelData.projectileCount);

        for (int i = 0; i < levelData.projectileCount; i++)
        {
            while (Mathf.Approximately(GameSpeedManager.Instance.Speed, 0f)) yield return null; //fix khi game speed = 0
            
            GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, transform.position, Quaternion.identity);

            var bullet = bulletObj.GetComponent<FlashShockBullet>();

            bullet.prefabSource = levelData.bulletPrefab;
            Vector2 targetPos = targets[i];
            EdgeType edgeType = SpawnPosByCamera.Instance.GetRandomEdge();
            Vector2 startPos = SpawnPosByCamera.Instance.GetPointOnEdge(edgeType);

            bullet.Init(levelData, runtime, startPos, targetPos);

            SoundManager.Instance.Play(levelData.fireSound, transform.position);

            yield return new WaitForSeconds(delayPerShoot / GameSpeedManager.Instance.Speed);
        }
    }
}