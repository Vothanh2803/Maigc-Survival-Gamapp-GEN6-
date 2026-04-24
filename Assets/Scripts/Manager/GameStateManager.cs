using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lofelt.NiceVibrations;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Playing;

    [SerializeField] SpawnManager spawnManager;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] ShowPanelUI victoryPanel;
    [SerializeField] ShowPanelUI losePanel;

    private MapTransitionController mapTransition;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        mapTransition = GetComponent<MapTransitionController>();
    }

    private void OnEnable()
    {
        spawnManager.onStageCompleted += HandleStageCompleted;
        playerHealth.onPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        spawnManager.onStageCompleted -= HandleStageCompleted;
        playerHealth.onPlayerDeath -= HandlePlayerDeath;
    }

    void HandleStageCompleted()
    {
        SetState(GameState.Victory);
    }

    void HandlePlayerDeath()
    {
        SetState(GameState.Lose);
    }

    void SetState(GameState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;

        switch (newState)
        {
            case GameState.Victory:
                StartCoroutine(OnVictory());
                break;
            case GameState.Lose:
                StartCoroutine(OnLose());
                break;
        }
    }

    IEnumerator OnVictory()
    {
        Debug.Log("GAME STATE: VICTORY");

        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success);

        EnemyManager.Instance.ClearAllEnemiesByResetGame();
        yield return new WaitForSeconds(1f);

        mapTransition.PlayTransition();
        yield return new WaitForSeconds(0.8f);
        if (victoryPanel != null)
        {
            victoryPanel.Show();
            JoystickController.Instance.Hide();
        }
    }

    IEnumerator OnLose()
    {
        Debug.Log("GAME STATE: LOSE");

        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Failure);

        EnemyManager.Instance.StopAllEnemies();
        yield return new WaitForSeconds(1f);

        mapTransition.PlayTransition();
        yield return new WaitForSeconds(0.8f);
        if (losePanel != null)
        {
            losePanel.Show();
            JoystickController.Instance.Hide();
        }
        yield return new WaitForSeconds(0.01f);
        EnemyManager.Instance.ClearAllEnemiesByResetGame();
    }


    public bool IsPlaying()
    {
        return CurrentState == GameState.Playing;
    }

    public void ResetGame()
    {
        CurrentState = GameState.Playing;

        if (victoryPanel != null) victoryPanel.Hide();
        if (losePanel != null) losePanel.Hide();
        JoystickController.Instance.Show();
    }


}
