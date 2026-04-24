using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class BossHealthBarUI : MonoBehaviour
{
    public static BossHealthBarUI Instance { get; private set; }

    [SerializeField] GameObject panel;
    [SerializeField] Image fillImage;

    private float totalMaxHP = 0f;
    private float totalCurrentHP = 0f;

    private Dictionary<EnemyController, float> trackedEnemiesHP = new();
    private Dictionary<EnemyController, System.Action<float>> healthEventHandlers = new();

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    public void AddWaveTotal(float amount)
    {
        Debug.Log("Add");
        totalMaxHP += amount;
        totalCurrentHP += amount;
        UpdateUI();
        Show();
    }

    public void RegisterEnemy(EnemyController enemy, BossBarMode mode)
    {
        if (enemy == null) return;

        if (mode == BossBarMode.EnemyCount)
        {
            enemy.onDeath += OnEnemyCountDeath;
        }
        else if (mode == BossBarMode.EnemyHealth)
        {
            var healthComp = enemy.GetComponent<EnemyHealth>();
            if (healthComp != null)
            {
                trackedEnemiesHP[enemy] = healthComp.currentHP;

                System.Action<float> onHealthChangeAction = (current) => OnEnemyHealthChanged(enemy, current);
                healthEventHandlers[enemy] = onHealthChangeAction;

                healthComp.onHealthChanged += onHealthChangeAction;
                enemy.onDeath += OnEnemyHealthDeath;
            }
        }
    }

    void OnEnemyCountDeath(EnemyController enemy)
    {
        enemy.onDeath -= OnEnemyCountDeath;
        DecreaseCurrentHP(1f);
    }

    void OnEnemyHealthChanged(EnemyController enemy, float newCurrentHP)
    {
        if (trackedEnemiesHP.ContainsKey(enemy))
        {
            float oldHP = trackedEnemiesHP[enemy];
            float damageTaken = oldHP - newCurrentHP;
            
            if (damageTaken > 0)
            {
                DecreaseCurrentHP(damageTaken);
            }
            
            trackedEnemiesHP[enemy] = newCurrentHP;
        }
    }

    void OnEnemyHealthDeath(EnemyController enemy)
    {
        enemy.onDeath -= OnEnemyHealthDeath;
        
        if (healthEventHandlers.ContainsKey(enemy))
        {
            var healthComp = enemy.GetComponent<EnemyHealth>();
            if(healthComp != null)
            {
                healthComp.onHealthChanged -= healthEventHandlers[enemy];
            }
            healthEventHandlers.Remove(enemy);
        }

        if (trackedEnemiesHP.ContainsKey(enemy))
        {
            trackedEnemiesHP.Remove(enemy);
        }
    }

    void DecreaseCurrentHP(float amount)
    {
        totalCurrentHP -= amount;
        if (totalCurrentHP < 0) totalCurrentHP = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (fillImage == null) return;

        if (totalMaxHP > 0)
            fillImage.fillAmount = totalCurrentHP / totalMaxHP;
        else
            fillImage.fillAmount = 0;
        
        Debug.Log("Boss Health Bar");
    }

    public void ForceReset()
    {
        foreach (var kvp in healthEventHandlers)
        {
            EnemyController enemy = kvp.Key;
            System.Action<float> action = kvp.Value;

            if (enemy != null)
            {
                var health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.onHealthChanged -= action;
                }
                enemy.onDeath -= OnEnemyHealthDeath;
            }
        }

        healthEventHandlers.Clear();
        trackedEnemiesHP.Clear();

        totalMaxHP = 0;
        totalCurrentHP = 0;
        
        if (fillImage != null) fillImage.fillAmount = 0;
        
        Hide();
    }

    public void Show() 
    {
        Debug.Log("Show");
        if (panel != null) panel.SetActive(true);
    } 
    
    public void Hide() 
    {
        if (panel != null) panel.SetActive(false);
    }
}