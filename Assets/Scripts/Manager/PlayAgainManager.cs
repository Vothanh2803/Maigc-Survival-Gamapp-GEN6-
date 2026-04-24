using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
public class PlayAgainManager : MonoBehaviour
{
    public static PlayAgainManager Instance;

    [SerializeField] PlayerDataSO playerData;
    [SerializeField] PlayerController playerController;
    [SerializeField] PlayerMagicInventory magicInventory;
    [SerializeField] SpawnManager spawnManager;

    [SerializeField] CanvasGroup hitEffectPanel;
    [SerializeField] CanvasGroup deathEffectPanel;

    public event Action onPlayAgain;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void PlayAgain()
    {
        SceneTransition.Instance.PlayTransition(ActionPlayAgain);
    }

    void ActionPlayAgain()
    {
        onPlayAgain?.Invoke();
        
        EnemyManager.Instance.ClearAllEnemiesByResetGame();

        TimeManager.Instance.ResetTime();
        GameStateManager.Instance.ResetGame();

        playerController.ResetPlayer(); 
        magicInventory.ResetInventory();
        
        spawnManager.ResetStage();

        if (hitEffectPanel != null) hitEffectPanel.alpha = 0f;
        if (deathEffectPanel != null) deathEffectPanel.alpha = 0f;
    }
}
