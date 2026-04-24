using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;

public class LavaZoneBullet : BaseMagicBullet
{
    [Header("Visual Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float fadeDuration = 0.5f;
    private Color originalColor = Color.white;
    private bool isDespawning = false;
    private Tween currentTween;

    LavaZoneLevelSO levelData;
    private float damage;
    private float despawnTime;
    private float duration;

    Dictionary<EnemyController, float> enemyTimers = new();

    private List<EnemyController> keysToRemove = new List<EnemyController>();
    private List<EnemyController> activeEnemies = new List<EnemyController>();

    public void Init(LavaZoneLevelSO levelData, MagicRuntime runtime, Vector2 targetPos)
    {
        base.Init(levelData, runtime);

        this.levelData = levelData;
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);

        transform.position = targetPos;

        Vector3 pos = transform.position;
        pos.z = Random.Range(0f, 0.001f); 
        transform.position = pos;
        
        duration = levelData.duration;
        despawnTime = 0f;

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = Color.white;
        originalColor.a = 1f;


        StartAppearEffect();
    }

    private void Update() {
        despawnTime += Time.deltaTime * GameSpeedManager.Instance.Speed;

        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.timeScale = GameSpeedManager.Instance.Speed;
        }

        if (TimeManager.Instance.ElapsedTime <= 0.1f)
        {
            currentTween?.Kill();
            base.DespawnGameObject();
            return;
        }

        if (isDespawning) return;

        if (despawnTime >= duration)
        {
            StartDisappearEffect();
        }
        else
        {
            Attack();
        }
    }

    void Attack()
    {
        float time = Time.deltaTime * GameSpeedManager.Instance.Speed;
        if (time <= 0) return;

        bool hasDealtDamageThisFrame = false;

        activeEnemies.Clear();
        activeEnemies.AddRange(enemyTimers.Keys);
        keysToRemove.Clear();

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

    void StartAppearEffect()
    {
        isDespawning = false;
        currentTween?.Kill();

        Color startColor = Color.black;
        startColor.a = 0f;
        spriteRenderer.color = startColor;

        currentTween = spriteRenderer.DOColor(originalColor, fadeDuration).SetEase(Ease.OutQuad);
    }

    void StartDisappearEffect()
    {
        isDespawning = true;
        currentTween?.Kill();

        Color targetColor = Color.black;
        targetColor.a = 0f;

        currentTween = spriteRenderer.DOColor(targetColor, fadeDuration).SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                base.DespawnGameObject();
            });
    }
}

