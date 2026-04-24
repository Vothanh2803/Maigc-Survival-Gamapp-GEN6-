using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicArrowExplosion : BaseMagicBullet
{
    private float damage;
    private MagicArrowLevelSO levelData;
    private bool exploded = false;

    public void Init(MagicArrowLevelSO levelData, MagicRuntime runtime)
    {
        base.Init(levelData, runtime);
        this.levelData = levelData;

        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);
        transform.localScale = new Vector2(1f, 1f);
        exploded = false;
    }

    public void StartAnimation() //goi trong animation event cua explosion
    {
        //SoundManager.Instance.Play(levelData.explosionAudio, transform.position);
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