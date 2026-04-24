using System.Collections;
using UnityEngine;

public class MagicArrowShooter : BaseMagicShooter
{
    [SerializeField] private MagicArrowDataSO data;
    protected override BaseMagicDataSO BaseData => data;

    [SerializeField] private float delayPerShoot = 0.15f;
    protected int number = 0;

    protected override void CheckAttributeTag()
    {
        if (runtime.HasAttributeTag("Pyrotechnics"))
        {
            base.cooldownVal *= 1.2f; 
        }
        else if (runtime.HasAttributeTag("Blaster"))
        {
            base.cooldownVal *= 1.2f;
            delayPerShoot = 0.1f; 
        }
        else if (runtime.HasAttributeTag("Fission"))
        {
            base.cooldownVal *= 0.9f; 
            delayPerShoot = 0.05f;
            number = 3;
        }
        else
        {
            base.cooldownVal *= 1f; 
            delayPerShoot = 0.15f;
            number = 0;
        }
    }  

    protected override void PerformShoot(BaseMagicLevelSO baseData)
    {
        if (baseData is MagicArrowLevelSO levelData)
        {
            StartCoroutine(ShootRoutine(levelData));
        }
    }

IEnumerator ShootRoutine(MagicArrowLevelSO levelData)
    {
        int fireNumber = number + levelData.projectileCount;
        for (int i = 0; i < fireNumber; i++)
        {
            while (Mathf.Approximately(GameSpeedManager.Instance.Speed, 0f)) yield return null; //fix khi game speed = 0
            
            GameObject bulletObj = PoolManager.Instance.Spawn(levelData.bulletPrefab, transform.position, Quaternion.identity);

            var bullet = bulletObj.GetComponent<MagicArrowBullet>();
            //float finalDamage = runtime.GetDamage(levelData.damage);

            bullet.prefabSource = levelData.bulletPrefab;
            Vector2 targetPos = DetectEnemy.Instance.GetRandomEnemy();
            bullet.Init(levelData, runtime, targetPos);

            SoundManager.Instance.Play(levelData.fireSound, transform.position);

            yield return new WaitForSeconds(delayPerShoot / GameSpeedManager.Instance.Speed);
        }
    }
}
