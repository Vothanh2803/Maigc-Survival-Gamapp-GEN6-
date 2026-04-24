using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicArrowBullet : BaseMagicBullet
{
    private MagicArrowLevelSO levelData;
    private float damage;
    private int pierceCount;
    private float currentSpeed;
    private float duration;
    private float despawnTime;

    private SpriteRenderer spriteRenderer;
    private Sprite originalSprite;

    [Header("FireWorks")]
    private bool isSubBullet = false;
    [SerializeField] private GameObject explosionPrefab;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSprite = spriteRenderer.sprite;
    }

    void Update()
    {
        Movement();

        despawnTime += Time.deltaTime * GameSpeedManager.Instance.Speed;

        if (despawnTime >= duration || TimeManager.Instance.ElapsedTime <= 0.1f)
        {
            if (isSubBullet)
            {
                Explode(transform.position);
            }
            else
            {
                base.DespawnGameObject();
            }
        }
    }

    void Movement()
    {
        transform.Translate(Vector2.right * currentSpeed * Time.deltaTime * GameSpeedManager.Instance.Speed);
    }

    public void Init(MagicArrowLevelSO levelData, MagicRuntime runtime, Vector2 targetPos)
    {
        base.Init(levelData, runtime);

        isSubBullet = false;
        
        this.levelData = levelData;
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack);
        currentSpeed = levelData.flySpeed;
        pierceCount = levelData.pierceCount;
        explosionPrefab = levelData.explosionPrefab;
        this.duration = levelData.duration;
        despawnTime = 0f;

        spriteRenderer.sprite = originalSprite;

        ApplyCustomAttributes();

        float angle = DetectEnemy.Instance.GetQuaternion(transform.position, targetPos);
        transform.Rotate(0f, 0f, angle);

        
    }

    public void InitSubBullet(MagicArrowLevelSO levelData, MagicRuntime runtime, Vector3 startPos, Quaternion startRot)
    {
        base.Init(levelData, runtime);
        this.levelData = levelData;
        
        damage = runtime.GetMultiplierStat(levelData.damage, StatType.Attack) * 1.5f;
        currentSpeed = levelData.flySpeed * 2f;
        
        pierceCount = levelData.pierceCount;
        if (pierceCount < 0) pierceCount = 0; 
        
        isSubBullet = true;

        this.duration = levelData.duration / 4f;
        despawnTime = 0f;

        transform.position = startPos;
        transform.rotation = startRot;
    }

    protected override void ApplyCustomAttributes()
    {

        if (HasTag("Blaster"))
        {
            pierceCount = -1;
            damage *= 1.8f;
            currentSpeed *= 2.8f;

            Vector2 newScale;
            newScale.x = transform.localScale.x * 4f;
            newScale.y = transform.localScale.y * 1.8f;
            transform.localScale = newScale;
        }
        if (HasTag("Pyrotechnics"))
        {
            damage *= 1.5f;
        }
        if (HasTag("Fisson"))
        {
            damage *= 1.5f;
            currentSpeed *= 1.25f;
            pierceCount += 2; 
        }

        Sprite attributeSprite = GetAttributeSprite();
        if (attributeSprite != null)
        {
            Debug.Log(attributeSprite);
            spriteRenderer.sprite = attributeSprite;
        }
    }

    protected override void OnHitEnemy(EnemyController enemy)
    {
        enemy.hitDir = (enemy.transform.position - transform.position).normalized;
        bool isCrit;
        float finalDamage = base.CritDamageCaculate(damage, out isCrit);

        enemy.TakeDamage(finalDamage);

        base.SpawnDamageText(enemy.transform.position, finalDamage * 10, isCrit);
        base.SpawnHitEffect(enemy.transform.position);

        if (HasTag("Pyrotechnics") && !isSubBullet)
        {
            SpawnFireWorksBullets();
            base.DespawnGameObject();
            return;
        }

        if (pierceCount == -1)
        {
            return;
        }

        if (pierceCount > 0)
        {
            pierceCount--;
            return;
        }
        
        if (isSubBullet)
        {
            Explode(transform.position);
        }
        else
        {
            base.DespawnGameObject();
        }
    }

    private void SpawnFireWorksBullets()
    {
        float[] spreadAngles = { -30f, 0f, 30f }; 

        for (int i = 0; i < spreadAngles.Length; i++)
        {
            GameObject subBulletObj = PoolManager.Instance.Spawn(prefabSource, transform.position, Quaternion.identity);
            MagicArrowBullet subBullet = subBulletObj.GetComponent<MagicArrowBullet>();

            if (subBullet != null)
            {
                subBullet.prefabSource = prefabSource;

                Quaternion currentRot = transform.rotation;
                Quaternion spreadRot = Quaternion.Euler(0, 0, spreadAngles[i]);
                Quaternion finalRot = currentRot * spreadRot;

                subBullet.InitSubBullet(levelData, runtime, transform.position, finalRot);
            }
        }
    }

    private void Explode(Vector2 center)
    {
        MagicArrowExplosion explosion = PoolManager.Instance.Spawn(levelData.explosionPrefab, transform.position, Quaternion.identity).GetComponent<MagicArrowExplosion>();

        if (explosion != null)
        {
            explosion.prefabSource = levelData.explosionPrefab;
            explosion.Init(levelData, base.runtime);
        }

        base.DespawnGameObject();
    }
}