using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SatelliteBullet : BaseMagicBullet
{
    private SatelliteLevelSO levelData;
    private float damage;
    
    private Transform centerPoint;
    private float currentAngle;
    private float currentRadius;
    private float currentSpeed;
    private float despawnTime;
    private float duration;

    private Dictionary<EnemyController, float> enemyTimers = new Dictionary<EnemyController, float>();
    private List<EnemyController> activeEnemies = new List<EnemyController>();
    private List<EnemyController> keysToRemove = new List<EnemyController>();

    public void Init(SatelliteLevelSO levelData, MagicRuntime runtime, Transform center, float startAngle)
    {
        base.Init(levelData, runtime);
        
        this.levelData = levelData;
        this.centerPoint = center;
        this.currentAngle = startAngle;
        
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);
        currentRadius = levelData.orbitRadius;
        currentSpeed = levelData.rotationSpeed;
        
        duration = levelData.duration;
        despawnTime = 0f;

        enemyTimers.Clear();

        UpdatePosition();

        PlayAgainManager.Instance.onPlayAgain += PlayAgain;
    }

    private void OnDisable()
    {
        foreach (var kvp in enemyTimers)
        {
            if (kvp.Key != null) kvp.Key.onDeath -= RemoveEnemy;
        }
        enemyTimers.Clear();
        PlayAgainManager.Instance.onPlayAgain -= PlayAgain;
    }

    void Update()
    {
        despawnTime += Time.deltaTime * GameSpeedManager.Instance.Speed;
        if (despawnTime >= duration || TimeManager.Instance.ElapsedTime <= 0.01f)
        {
            base.DespawnGameObject();
            return;
        }

        float dt = Time.deltaTime * GameSpeedManager.Instance.Speed;
        
        if (dt <= 0) return;

        currentAngle -= currentSpeed * dt;
        currentAngle %= 360f; 
        
        UpdatePosition();

        HandleAttack(dt);
    }

    void UpdatePosition()
    {
        if (centerPoint == null) return;

        float rad = currentAngle * Mathf.Deg2Rad;
        float x = centerPoint.position.x + Mathf.Cos(rad) * currentRadius;
        float y = centerPoint.position.y + Mathf.Sin(rad) * currentRadius;

        transform.position = new Vector3(x, y, 0);
    }

    void HandleAttack(float deltaTime)
    {
        bool hasDealtDamageThisFrame = false;

        activeEnemies.Clear();
        activeEnemies.AddRange(enemyTimers.Keys);
        keysToRemove.Clear();

        foreach (var enemy in activeEnemies)
        {
            if (enemy == null || !enemy.gameObject.activeInHierarchy)
            {
                keysToRemove.Add(enemy);
                continue;
            }

            enemyTimers[enemy] -= deltaTime;

            if (enemyTimers[enemy] <= 0)
            {
                enemy.hitDir = Vector2.zero;
                bool isCrit;
                float finalDamage = base.CritDamageCaculate(damage, out isCrit);

                enemy.TakeDamage(finalDamage);
                base.SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);
                base.SpawnHitEffect(enemy.transform.position);

                enemyTimers[enemy] = levelData.damageInterval;
                hasDealtDamageThisFrame = true;
            }
        }

        if (keysToRemove.Count > 0)
        {
            foreach (var key in keysToRemove) RemoveEnemy(key);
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

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null) RemoveEnemy(enemy);
    }

    void RemoveEnemy(EnemyController enemy)
    {
        if (!enemyTimers.ContainsKey(enemy)) return;
        enemyTimers.Remove(enemy);
        if (enemy != null) enemy.onDeath -= RemoveEnemy;
    }

    void PlayAgain()
    {
        base.DespawnGameObject();
    }
}