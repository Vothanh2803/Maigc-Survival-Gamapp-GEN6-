using System.Collections;
using UnityEngine;

public class TsunamiShooter : BaseMagicShooter
{
    [SerializeField] private TsunamiDataSO data;
    [SerializeField] private float minDelayPerShoot = 0.15f;
    [SerializeField] private float maxDelayPerShoot = 0.15f;
    [SerializeField] private float offset = 0.15f;
    [SerializeField] private float rotateAngle = -52f;
    protected override BaseMagicDataSO BaseData => data;

    protected override void PerformShoot(BaseMagicLevelSO baseData)
    {
        if (baseData is TsunamiLevelSO levelData)
        {
            StartCoroutine(ShootRoutine(levelData));
        }
    }

    IEnumerator ShootRoutine(TsunamiLevelSO levelData)
    {
        for (int i = 0; i < levelData.projectileCount; i++)
        {
            while (Mathf.Approximately(GameSpeedManager.Instance.Speed, 0f)) yield return null; //fix khi game speed = 0

            if (i == 0) SoundManager.Instance.Play(levelData.fireSound, transform.position);
            
            GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, transform.position, Quaternion.identity);

            var bullet = bulletObj.GetComponent<TsunamiBullet>();
            //float finalDamage = runtime.GetDamage(levelData.damage);

            bullet.prefabSource = levelData.bulletPrefab;

            Vector2 startPos = SpawnPosByCamera.Instance.GetCornerPosition(CornerType.TopLeft);
            startPos.x += Random.Range(-offset, offset);
            startPos.y += Random.Range(-offset, offset);

            Vector3 pos = new Vector3(startPos.x, startPos.y, Random.Range(0f, 0.001f));
            bulletObj.transform.position = pos;
            bulletObj.transform.Rotate(0f, 0f, rotateAngle);

            bullet.Init(levelData, runtime);


            yield return new WaitForSeconds(Random.Range(minDelayPerShoot, maxDelayPerShoot) / GameSpeedManager.Instance.Speed);
        }
        
    }
}
