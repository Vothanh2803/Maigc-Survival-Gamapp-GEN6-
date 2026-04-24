using UnityEngine;


public abstract class BaseMagicLevelSO : ScriptableObject
{
    [Header("Magic Info")]
    public string upgradeTitle;

    [TextArea(1, 6)]
    public string upgradeDescription;

    [Header("Base Stats")]
    public float damage;
    public float critDamage = 1.5f;
    public float critRate = 0.15f;
    public float cooldown;
    public float duration = 0;
    public int projectileCount;
    public Vector2 size;

    [Header("Visual")]
    public GameObject bulletPrefab;

    [Header("Hit")]
    public GameObject hitPrefab;

    [Header("Damage Text")]
    public GameObject damageTextPrefab;
    public Color damageTextColor = Color.white;
    public Color criticalTextColor = Color.white;

    [Header("Audio")]
    public SoundDataSO fireSound;
}
