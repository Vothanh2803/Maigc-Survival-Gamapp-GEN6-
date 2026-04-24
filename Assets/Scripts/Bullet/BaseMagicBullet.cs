using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseMagicBullet : MonoBehaviour
{
    protected BaseMagicLevelSO baseLevelData;
    protected MagicRuntime runtime;
    public GameObject prefabSource;
    [SerializeField] protected LayerMask targetLayer;
    
    protected virtual void Init(BaseMagicLevelSO data, MagicRuntime runtime)
    {
        this.runtime = runtime;
        baseLevelData = data;

        transform.localScale = data.size;
    }

    protected float CritDamageCaculate(float damage, out bool resultIsCrit)
    {
        float rate = runtime.GetCrit(baseLevelData.critRate, StatType.CritRate);
        float critMult = runtime.GetCrit(baseLevelData.critDamage, StatType.CritDamage);

        resultIsCrit = Random.value <= rate;
        
        return resultIsCrit ? (damage * critMult) : damage;
    }

    protected void SpawnDamageText(Vector2 position, float amount, bool isCrit)
    {
        if (!GlobalSettingsManager.Instance.IsDamageTextEnabled) return;
        if (baseLevelData == null || baseLevelData.damageTextPrefab == null) return;

        Color textColor = (!isCrit) ? baseLevelData.damageTextColor : baseLevelData.criticalTextColor;

        if (DamageTextManager.Instance != null)
        {
            DamageTextManager.Instance.ShowDamageText(baseLevelData.damageTextPrefab, position, amount, isCrit, textColor);
        }
    }

    protected void SpawnHitEffect(Vector2 position)
    {
        if (baseLevelData.hitPrefab == null) return;
        
        GameObject objHit = PoolManager.Instance.Spawn(baseLevelData.hitPrefab, position, Quaternion.identity);

        var hitCtrl = objHit.GetComponent<BulletHitController>();
        if (hitCtrl != null) hitCtrl.prefabSource = baseLevelData.hitPrefab;
    }

    protected void DespawnGameObject()
    {
        PoolManager.Instance.Despawn(prefabSource, gameObject);
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsTargetLayer(other.gameObject)) return;
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy == null) return;

        OnHitEnemy(enemy);
    }

    protected abstract void OnHitEnemy(EnemyController enemy);

    protected bool HasTag(string tag)
    {
        if (runtime == null) return false;
        return runtime.HasAttributeTag(tag);
    }
    protected Sprite GetAttributeSprite()
    {
        Sprite attributeSprite = runtime.GetAttributeSprite();
        return attributeSprite;
    }
    protected virtual void ApplyCustomAttributes() {}
    protected bool IsTargetLayer(GameObject obj)
    {
        return (targetLayer.value & (1 << obj.layer)) > 0;
    }
}
