using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public GameObject prefabSource;
    [SerializeField] public BaseEnemyDataSO enemyDataSO;
    private EnemyHealth health;
    private EnemyMovement movement;
    private EnemyContactDamage contactDamage;
    [SerializeField] private EnemyHealthBar healthBar;
    private EnemyHitFlash hitFlash;
    private EnemyHitStun hitStun;
    private EnemyHitKnockBack hitKnockback;
    private EnemyAnimationController animationController;
    private Transform playerPos;
    private bool playedSound = false;

    float finalHP;
    float finalDamage;
    float finalSpeed;

    public event System.Action<EnemyController> onDeath;
    public enum EnemyDeathType
    {
        Normal,
        Forced,
        ContactPlayer,
        ResetForceKill
    }
    private EnemyDeathType deathType = EnemyDeathType.Normal;
    public Vector2 hitDir;


    private void Awake() {
        health = GetComponent<EnemyHealth>();
        movement = GetComponent<EnemyMovement>();
        contactDamage = GetComponent<EnemyContactDamage>();
        animationController = GetComponent<EnemyAnimationController>();

        hitFlash = GetComponent<EnemyHitFlash>();
        hitStun = GetComponent<EnemyHitStun>();
        hitKnockback = GetComponent<EnemyHitKnockBack>();

        prefabSource = enemyDataSO.objectPrefab;
    }

    public void Init(float scaleHP, float scaleDamage, float scaleSpeed, Transform playerTarget)
    {
        this.playerPos = playerTarget;

        finalHP = enemyDataSO.baseMaxHP * scaleHP;
        finalDamage = enemyDataSO.baseDamage * scaleDamage;
        finalSpeed = enemyDataSO.baseMoveSpeed * scaleSpeed;

        health.Init(finalHP);
        movement.Init(playerPos, finalSpeed);
        contactDamage.Init(finalDamage, enemyDataSO.contactDamageCooldown);
        animationController.Init();

        if (healthBar != null)
        {
            healthBar.Init(finalHP);
            health.onHealthChanged += healthBar.UpdateHP;
        }

        playedSound = false;
        deathType = EnemyDeathType.Normal;
    }

    public void TakeDamage(float damage)
    {
        health.TakeDamage(damage);

        if (health.currentHP <= 0)
        {
            animationController.EnemyDeathAnimation();
        }
        else
        {
            hitFlash?.Play();
            hitStun?.Play();
            hitKnockback?.Play(hitDir);
        }
    }

    public void Die()
    {
        if (deathType == EnemyDeathType.Normal)
        {
            PlayerExpManager.Instance.AddExp((int)enemyDataSO.expReward);

            float rand = Random.value;
            if (rand <= enemyDataSO.dropExpOrbRate)
            {
                ExpOrbManager.Instance.SpawnOrbByChance(transform.position, enemyDataSO.dropExpOrbRate);
            }

            if (enemyDataSO.dropItems.Count > 0)
            {
                foreach(GameObject item in enemyDataSO.dropItems)
                {
                    Vector2 pos = new();
                    pos.x = transform.position.x + Random.Range(-2f, 2f);
                    pos.y = transform.position.y + Random.Range(-2f, 2f);
                    GameObject objitem = PoolManager.Instance.Spawn(item, pos, Quaternion.identity);
                    BaseItem baseItem = objitem.GetComponent<BaseItem>();
                    baseItem.prefabSource = item;
                    ItemSpawnManager.Instance.AddItem(objitem);
                }
            }
        }

        onDeath?.Invoke(this);
        EnemiesKillCountManager.Instance.Count();
        EnemyFactory.Despawn(gameObject.GetComponent<EnemyController>());
    }

    public void StopBeforeDeath()
    {
        movement.Init(playerPos, 0f);
    }

    public void PlaySound()
    {
        if (playedSound) return;
        if (deathType == EnemyDeathType.ResetForceKill) return;

        if (enemyDataSO.deathSound != null)
        {
            SoundManager.Instance.Play(enemyDataSO.deathSound, transform.position);
            playedSound = true;
        }
    }

    public void ForceKill()
    {
        if (deathType == EnemyDeathType.Forced || !enemyDataSO.canForceKill) return;
        
        if (health != null) health.currentHP = 0;

        deathType = EnemyDeathType.Forced;
        animationController.EnemyDeathAnimation();
    }

    public void ResetForceKill()
    {
        if (deathType == EnemyDeathType.ResetForceKill) return;
        
        deathType = EnemyDeathType.ResetForceKill;
        animationController.EnemyDeathAnimation();
    }

    public void ContactPlayerKill()
    {
        if (deathType == EnemyDeathType.ContactPlayer) return;
        
        deathType = EnemyDeathType.ContactPlayer;
        animationController.EnemyDeathAnimation();
    }
}