using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TsunamiBullet : BaseMagicBullet
{
    private TsunamiLevelSO levelData;
    private float damage;
    private float despawnTime;
    private float duration;
    float gameSpeed = 1f;

    [Header("Visual Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Tween currentTween;


    // Update is called once per frame
    void Update()
    {
        Movement();

        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.timeScale = GameSpeedManager.Instance.Speed;
        }

        despawnTime += Time.deltaTime * GameSpeedManager.Instance.Speed;

        if (despawnTime >= duration || TimeManager.Instance.ElapsedTime <= 0.1f)
        {
            currentTween?.Kill();
            base.DespawnGameObject();
        }
    }

    void Movement()
    {
        transform.Translate(Vector2.right * levelData.flySpeed * Time.deltaTime * GameSpeedManager.Instance.Speed);
    }

    public void Init(TsunamiLevelSO levelData, MagicRuntime runtime)
    {
        base.Init(levelData, runtime);
        
        this.levelData = levelData;
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);

        duration = levelData.duration;
        despawnTime = 0f;

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        Color initColor = Color.white;
        initColor.a = 1f;
        spriteRenderer.color = initColor;

        StartDisappearEffect();
    }

    protected override void OnHitEnemy(EnemyController enemy)
    {
        enemy.hitDir = (enemy.transform.position - transform.position).normalized;
        bool isCrit;
        float finalDamage = base.CritDamageCaculate(damage, out isCrit);

        enemy.TakeDamage(finalDamage);

        base.SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);
        base.SpawnHitEffect(enemy.transform.position);
    }

      void StartDisappearEffect()
    {
        currentTween?.Kill();

        Color targetColor = Color.white;
        targetColor.a = 0f;


        currentTween = spriteRenderer.DOColor(targetColor, levelData.duration / gameSpeed).SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                base.DespawnGameObject();
            });
    }
}
