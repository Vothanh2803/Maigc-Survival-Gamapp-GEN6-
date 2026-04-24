using System.Collections.Generic;
using UnityEngine;

public class MagicUpgradeManager : MonoBehaviour
{
    public static MagicUpgradeManager Instance;

    [Header("All Magic In Game")]
    [SerializeField] List<BaseMagicDataSO> allMagics;
    [SerializeField] MagicUpgradePanelUI upgradePanelUI;
    [SerializeField] AttributeSelectionPanelUI attributePanelUI;

    PlayerMagicInventory inventory;

    Queue<UpgradeRequest> pendingRequests = new();
    bool isShowingUpgrade = false;

    public PlayerController playerController;
    private float currentGameSpeed;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        inventory = FindObjectOfType<PlayerMagicInventory>();
        PlayerExpManager.Instance.onLevelUp += OnPlayerLevelUp;
        playerController = FindObjectOfType<PlayerController>(); 
    }

    private void OnDestroy()
    {
        if (PlayerExpManager.Instance != null)
            PlayerExpManager.Instance.onLevelUp -= OnPlayerLevelUp;
    }

    void OnPlayerLevelUp(int newLevel)
    {
        if (newLevel <= 1) return;
        RequestUpgrade(UpgradeSource.LevelUp, 1);
    }

    public void RequestUpgrade(UpgradeSource source, int times)
    {
        for(int i = 0; i < times; i++)
        {
            pendingRequests.Enqueue(new UpgradeRequest(source));
        }
        TryShowNextUpgrade();
    }

    void TryShowNextUpgrade()
    {
        if (isShowingUpgrade) return;

        if (pendingRequests.Count == 0) 
        {
            ResumeGame();
            return;
        }

        PauseGame();

        isShowingUpgrade = true;
        ShowMagicChoices();
    }

    void ShowMagicChoices()
    {
        SoundManager.Instance.Play(playerController.playerData.levelUpSound, transform.position);

        List<BaseMagicDataSO> candidates = new();

        foreach (var magic in allMagics)
        {
            int currentLevel = inventory.GetMagicLevel(magic);
            if (currentLevel < magic.maxLevel)
                candidates.Add(magic);
        }

        if (candidates.Count == 0)
        {
            FinishUpgrade();
            return;
        }

        Shuffle(candidates);

        var selected = candidates.GetRange(0, Mathf.Min(3, candidates.Count));

        upgradePanelUI.Show(selected, inventory, OnMagicSelected);
    }

    void FinishUpgrade()
    {
        pendingRequests.Dequeue();
        isShowingUpgrade = false;
        TryShowNextUpgrade();
    }

    public void OnMagicSelected(BaseMagicDataSO magic)
    {
        inventory.LearnOrUpgrade(magic);
        upgradePanelUI.Hide();
        
        int currentLevel = inventory.GetMagicLevel(magic);
        

        var milestone = magic.GetMilestoneAtLevel(currentLevel);

        if (milestone != null && milestone.availableAttributes.Count > 0)
        {   
            attributePanelUI.Show(milestone.availableAttributes, (selectedAttr) => 
            {
                MagicRuntime runtime = inventory.GetRuntime(magic);
                
                if (runtime != null)
                {
                    runtime.AddAttribute(selectedAttr);
                    //Debug.Log($"Đã thêm Attribute {selectedAttr.attributeName} vào {magic.magicName}");
                }

                FinishUpgrade();
            });
        }
        else
        {
            FinishUpgrade();
        }
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    void PauseGame()
    {
        if (GameSpeedManager.Instance.Speed != 0)
        {
            currentGameSpeed = GameSpeedManager.Instance.Speed;
            GameSpeedManager.Instance.SetSpeed(0f);
        }
    }

    void ResumeGame()
    {
        GameSpeedManager.Instance.SetSpeed(currentGameSpeed);
    }
}
