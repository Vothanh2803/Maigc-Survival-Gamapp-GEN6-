using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricShockBullet : BaseMagicBullet
{
    protected BaseMagicLevelSO levelData;
    protected float damage;
    public void Init(BaseMagicLevelSO levelData, MagicRuntime runtime, Vector2 targetPos)
    {
        base.Init(levelData, runtime);
        this.levelData = levelData; 

        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);
        transform.localScale = levelData.size;
        
        float angle = DetectEnemy.Instance.GetQuaternion(transform.position, targetPos);
        transform.rotation = Quaternion.Euler(0, 0, angle);
        //transform.Rotate(0f, 0f, angle);
    }
    protected override void OnHitEnemy(EnemyController enemy)
    {
        enemy.hitDir = Vector2.zero;
        bool isCrit;
        float finalDamage = CritDamageCaculate(damage, out isCrit);

        enemy.TakeDamage(finalDamage);

        base.SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);
        base.SpawnHitEffect(enemy.transform.position);
    }

    public void OnEndAnimation()
    {
        base.DespawnGameObject();
    }

}
