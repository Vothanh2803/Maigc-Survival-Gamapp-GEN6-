using UnityEngine;

public class SatelliteShooter : BaseMagicShooter
{
    [SerializeField] private SatelliteDataSO magicData;
    protected override BaseMagicDataSO BaseData => magicData;

    protected override void PerformShoot(BaseMagicLevelSO baseData)
    {
        if (baseData is not SatelliteLevelSO levelData) return;

        int count = levelData.projectileCount;
        if (count <= 0) return;

        float angleStep = 360f / count; 

        float startOffset = Random.Range(0f, 360f); 

        for (int i = 0; i < count; i++)
        {
            GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, transform.position, Quaternion.identity);
            
            SatelliteBullet bullet = bulletObj.GetComponent<SatelliteBullet>();
            if (bullet != null)
            {
                bullet.prefabSource = levelData.bulletPrefab;
                
                float angle = startOffset + (i * angleStep);
                
                bullet.Init(levelData, runtime, this.transform, angle);
            }
        }
    }
}