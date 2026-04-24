using UnityEngine;

public class FlashShockBullet : BaseMagicBullet
{
    FlashShockLevelSO levelData;
    private float damage;
    
    public void Init(FlashShockLevelSO levelData, MagicRuntime runtime, Vector2 startPos, Vector2 targetPos)
    {
        this.levelData = levelData;
        base.Init(levelData, runtime);

        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);
        
        transform.position = startPos;

        Vector2 direction = targetPos - startPos;
        float angle = DetectEnemy.Instance.GetQuaternion(transform.position, direction);
        transform.rotation = Quaternion.Euler(0, 0, angle);

    }
    protected override void OnHitEnemy(EnemyController enemy)
    {
        if (enemy == null) return;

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