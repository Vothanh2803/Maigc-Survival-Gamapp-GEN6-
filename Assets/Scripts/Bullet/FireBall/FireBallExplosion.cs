using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallExplosion : BaseMagicBullet
{
    public float damage;
    private Vector2 scale;
    private FireBallLevelSO levelData;
    private bool exploded = false;

    public void Init(FireBallLevelSO levelData, MagicRuntime runtime)
    {
        base.Init(levelData, runtime);
        this.levelData = levelData;

        damage = runtime.GetMultiplierStat(levelData.explosionDamage, StatType.Attack);
        transform.localScale = levelData.scale;

        exploded = false;
    }

    public void StartAnimation() //goi trong animation event cua explosion
    {
        SoundManager.Instance.Play(levelData.explosionAudio, transform.position);
        Explode();
    }

    public void EndAnimation() //goi trong animation event cua explosion
    {
        base.DespawnGameObject();
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;

        CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();
        float radius = circleCollider.radius * transform.localScale.x;
        
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius, targetLayer);

        foreach (Collider2D hit in colliders)
        {
            EnemyController enemy = hit.GetComponent<EnemyController>();
            if (enemy == null) continue;

            bool isCrit;
            float finalDamage = base.CritDamageCaculate(damage, out isCrit);

            enemy.hitDir = (enemy.transform.position - transform.position).normalized;
            enemy.TakeDamage(finalDamage);
            //Debug.Log("explode " + finalDamage);

            base.SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);
        }
    }
    protected override void OnHitEnemy(EnemyController enemy) { }

} 
