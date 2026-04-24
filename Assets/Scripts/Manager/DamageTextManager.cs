using UnityEngine;

public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private int maxActiveTexts = 50;
    [SerializeField] private bool alwaysShowCrit = true;

    private int currentActiveCount = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void ShowDamageText(GameObject prefab, Vector2 position, float amount, bool isCrit, Color color)
    {
        if (prefab == null) return;
        if (currentActiveCount >= maxActiveTexts)
        {
            if (!isCrit || !alwaysShowCrit) return;
        }
        Vector2 spawnPos = position + new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(0.3f, 0.6f));
        GameObject textObj = PoolManager.Instance.Spawn(prefab, spawnPos, Quaternion.identity);
        
        currentActiveCount++;

        DamageTextController textCtrl = textObj.GetComponent<DamageTextController>();
        if (textCtrl != null)
        {
            textCtrl.prefabSource = prefab;
            textCtrl.Init(amount, isCrit, color);
        }
    }
    public void OnTextDespawned()
    {
        currentActiveCount--;
        if (currentActiveCount < 0) currentActiveCount = 0;
    }
}