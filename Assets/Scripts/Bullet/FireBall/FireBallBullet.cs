using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallBullet : BaseMagicBullet
{
    private FireBallLevelSO levelData;
    private float damage;
    private float despawnTime;
    private float duration;
    private bool exploded = false;

    public void Init(FireBallLevelSO levelData, MagicRuntime runtime, Vector2 targetPos)
    {
        base.Init(levelData, runtime);

        this.levelData = levelData; 
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);

        float angle = DetectEnemy.Instance.GetQuaternion(transform.position, targetPos);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        duration = levelData.duration;
        despawnTime = 0f;

        exploded = false;
    }

    private void Update() {
        if (!exploded) Movement();

        despawnTime += Time.deltaTime * GameSpeedManager.Instance.Speed;
        
        if (despawnTime >= duration  && !exploded)
        {
            enableExplosion();
        }
    }

    void Movement()
    {
        transform.Translate(Vector2.right * levelData.flySpeed * Time.deltaTime * GameSpeedManager.Instance.Speed);
    }


    void enableExplosion()
    {
        exploded = true;
        FireBallExplosion explosion = PoolManager.Instance.Spawn(levelData.explosionPrefab, transform.position, Quaternion.identity).GetComponent<FireBallExplosion>();

        if (explosion == null) return;

        explosion.prefabSource = levelData.explosionPrefab;
        explosion.Init(levelData, base.runtime);

        base.DespawnGameObject();
    }

    protected override void OnHitEnemy(EnemyController enemy)
    {
        if (enemy == null) return;
        
        bool isCrit;
        float finalDamage = CritDamageCaculate(damage, out isCrit);
        //Debug.Log("Fire Ball " + finalDamage);
        enemy.TakeDamage(finalDamage);

        SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);
        
        if (!exploded) enableExplosion();
    }

}
