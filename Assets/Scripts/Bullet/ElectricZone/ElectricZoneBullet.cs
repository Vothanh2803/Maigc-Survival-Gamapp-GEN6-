using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ElectricZoneBullet : BaseMagicBullet
{
    private float damage;
    ElectricZoneLevelSO levelData;

    Dictionary<EnemyController, float> enemyTimers = new();

    private List<EnemyController> keysToRemove = new List<EnemyController>();
    private List<EnemyController> activeEnemies = new List<EnemyController>();

    public void Init(ElectricZoneLevelSO levelData, MagicRuntime runtime)
    {
        base.Init(levelData, runtime);

        this.levelData = levelData;
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);

        transform.localScale = levelData.size;
    }

    private void OnDisable()
    {
        foreach (var enemy in enemyTimers)
        {
            if (enemy.Key != null)
            {
                enemy.Key.onDeath -= RemoveEnemy;
            }
        }
        enemyTimers.Clear();
    }

    private void Update() {
        Attack();
    }

    void Attack()
    {
        float time = Time.deltaTime * GameSpeedManager.Instance.Speed;
        bool hasDealtDamageThisFrame = false;

        activeEnemies.Clear();
        activeEnemies.AddRange(enemyTimers.Keys);

        foreach(var enemy in activeEnemies)
        {
            if (enemy == null || !enemy.gameObject.activeInHierarchy) {
                keysToRemove.Add(enemy);
                continue;
            }

            enemyTimers[enemy] -= time;

            if (enemyTimers[enemy] <= 0)
            {
                enemy.hitDir = Vector2.zero;
                bool isCrit;
                float finalDamage = base.CritDamageCaculate(damage, out isCrit);

                enemy.TakeDamage(finalDamage);

                SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);

                enemyTimers[enemy] = levelData.damageInterval;

                base.SpawnHitEffect(enemy.transform.position);
                hasDealtDamageThisFrame = true;
            }
        }

        if (keysToRemove.Count > 0)
            {
                foreach (var key in keysToRemove)
                {
                    if (enemyTimers.ContainsKey(key)) enemyTimers.Remove(key);
                }
                keysToRemove.Clear();
            }

        if (hasDealtDamageThisFrame)
            {
                SoundManager.Instance.Play(levelData.fireSound, transform.position);
            }
    }

    protected override void OnHitEnemy(EnemyController enemy)
    {
        if (enemyTimers.ContainsKey(enemy)) return;

        enemyTimers.Add(enemy, 0f);
        enemy.onDeath += RemoveEnemy;
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (!IsTargetLayer(other.gameObject)) return;

        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy == null) return;

        RemoveEnemy(enemy);
    }

    void RemoveEnemy(EnemyController enemy)
    {
        if (!enemyTimers.ContainsKey(enemy)) return;

        enemyTimers.Remove(enemy);
        enemy.onDeath -= RemoveEnemy;
    }
}

