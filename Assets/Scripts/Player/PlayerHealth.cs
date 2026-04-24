using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using Lofelt.NiceVibrations;
using MoreMountains.Feedbacks;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] float currentHP;
    [SerializeField] float delayTime = 0.5f;

    [Header("UI")]
    [SerializeField] Transform healthBarRoot;
    [SerializeField] Transform healthFill;
    [SerializeField] float hideDelay = 2f;
    [SerializeField] CanvasGroup hitEffectPanel;
    [SerializeField] float hitAlpha = 0.5f;
    [SerializeField] float hitDuration = 0.2f;
    [SerializeField] CanvasGroup deathEffectPanel;
    [SerializeField] float deathAlpha = 0.5f;
    [SerializeField] float deathDuration = 0.2f;

    [Header("Haptics")]
    [SerializeField] bool enableVibration = true;
    [SerializeField] public MMF_Player deathFeedback;

    

    public event Action onPlayerDeath;

    float maxHP;
    float lastDamageTime;
    bool canDamage = true;

    float saveHealthBarScaleX;
    Coroutine hideBarCoroutine;

    PlayerStats playerStats;

    Tween scaleTween;
    Tween hitTween;

    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    void OnEnable()
    {
        playerStats.onStatChanged += HandleStatChanged;
    }

    void OnDisable()
    {
        playerStats.onStatChanged -= HandleStatChanged;
    }

    void Start()
    {
        saveHealthBarScaleX = healthFill.localScale.x;
        healthBarRoot.gameObject.SetActive(false);

        RecalculateMaxHP(true);
        UpdateHealthBar();
        ShowHealthBar();
        StartCoroutine(RegenHP());

        if (hitEffectPanel != null)
        {
            hitEffectPanel.gameObject.SetActive(true);
            hitEffectPanel.alpha = 0f;
            hitEffectPanel.blocksRaycasts = false;
        }
        if (deathEffectPanel != null)
        {
            deathEffectPanel.gameObject.SetActive(true);
            deathEffectPanel.alpha = 0f;
            deathEffectPanel.blocksRaycasts = false;
        }
    }

    void Update()
    {
        if (!canDamage && Time.time - lastDamageTime >= delayTime)
        {
            canDamage = true;
        }
    }

    void HandleStatChanged(StatType type)
    {
        if (type == StatType.MaxHP)
        {
            RecalculateMaxHP(false);
            UpdateHealthBar();
        }
    }

    void RecalculateMaxHP(bool fullHeal)
    {
        float oldMax = maxHP;
        maxHP = playerStats.GetFinalStat(StatType.MaxHP);

        if (fullHeal || oldMax <= 0f)
        {
            currentHP = maxHP;
        }
        else
        {
            float percent = currentHP / oldMax;
            currentHP = percent * maxHP;
        }
    }

    public void TakeDamage(float damage)
    {
        if (!canDamage || GameSpeedManager.Instance.Speed == 0) return;

        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);

        canDamage = false;
        lastDamageTime = Time.time;

        //rung dien thoai
        if (GameStateManager.Instance.CurrentState == GameState.Playing && enableVibration) 
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);

        UpdateHealthBar();
        //ShowHealthBar();

        if (currentHP <= 0f)
        {
            if (GameStateManager.Instance.CurrentState == GameState.Playing) 
            DeathEffect();

            onPlayerDeath?.Invoke();
            
        }
        else
        {
            if (GameStateManager.Instance.CurrentState == GameState.Playing) 
            HitEffect();
        }

        
        
    }

    public IEnumerator RegenHP()
    {
        while(true)
        {
            if (currentHP <= playerStats.GetFinalStat(StatType.MaxHP))
            {
                currentHP += Mathf.Min(playerStats.GetFinalStat(StatType.HpRegen), playerStats.GetFinalStat(StatType.MaxHP) - currentHP);
                UpdateHealthBar();  
            }

            yield return new WaitForSeconds(1f);
        }
    }

    public void HealthEffect(float percent)
    {
        float val = Mathf.Min((maxHP - currentHP), (percent * maxHP / 100));
        currentHP += val;
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        scaleTween?.Kill();

        float scaleX = (currentHP / maxHP) * saveHealthBarScaleX;
        scaleTween = healthFill.transform.DOScale(new Vector2(scaleX, healthFill.localScale.y), 0.2f);
    }

    void ShowHealthBar()
    {
        healthBarRoot.gameObject.SetActive(true);

        // if (hideBarCoroutine != null)
        //     StopCoroutine(hideBarCoroutine);

        // hideBarCoroutine = StartCoroutine(HideHealthBar());
    }

    IEnumerator HideHealthBar()
    {
        yield return new WaitForSeconds(hideDelay);
        healthBarRoot.gameObject.SetActive(false);
    }

    private void HitEffect()
    {
        if (hitEffectPanel == null) return;

        hitTween?.Kill();
        hitEffectPanel.alpha = hitAlpha;
        hitTween = hitEffectPanel.DOFade(0f, hitDuration);
    }
    private void DeathEffect()
    {
        if (deathEffectPanel == null) return;

        hitTween?.Kill();
        deathEffectPanel.alpha = deathAlpha;
        deathFeedback.PlayFeedbacks();
        hitTween = deathEffectPanel.DOFade(0f, deathDuration);
    }

    public void ResetHeath(float maxHPData) 
    {
        maxHP = maxHPData;
        currentHP = maxHP;
        healthFill.localScale = new Vector2(saveHealthBarScaleX, healthFill.localScale.y);
    }
}
