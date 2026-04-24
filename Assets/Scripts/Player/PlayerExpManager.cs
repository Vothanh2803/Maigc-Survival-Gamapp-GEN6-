using System;
using UnityEngine;
using MoreMountains.Feedbacks;

public class PlayerExpManager : MonoBehaviour
{
    public static PlayerExpManager Instance;

    public int currentLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel;

    public event Action onExpChanged;
    public event Action<int> onLevelUp;

    public bool canGetExp;

    private PlayerStats playerStats;

    private PlayerDataSO playerData;
    public MMF_Player expFeedback;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        expToNextLevel = ExpCaculator.GetExpForNextLevel(currentLevel);

        playerStats = GetComponent<PlayerStats>();

    }

    private void Start() {
        playerData = GetComponent<PlayerController>().playerData;
    }

    public void AddExp(int amount)
    {
        if (!canGetExp) return;

        float finalAmount = amount * playerStats.GetMultiplier(StatType.ExpGain);
        currentExp += (int)finalAmount;

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
        }

        onExpChanged?.Invoke();
    }

    void LevelUp()
    {
        if (GameStateManager.Instance.CurrentState != GameState.Playing || currentLevel > 99) return;

        currentLevel++;
        expToNextLevel = ExpCaculator.GetExpForNextLevel(currentLevel);;
        //Debug.Log("Level Up! Lv " + currentLevel);

        expFeedback.PlayFeedbacks();

        onLevelUp?.Invoke(currentLevel);
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.E))
        {
            AddExp(expToNextLevel);
        }
    }

    public void ResetLevel()
    {
        currentLevel = 1;
        currentExp = 0;
        expToNextLevel = ExpCaculator.GetExpForNextLevel(currentLevel);
        onLevelUp?.Invoke(currentLevel);
    }
    
}
