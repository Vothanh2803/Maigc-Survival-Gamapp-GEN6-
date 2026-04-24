using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
    //[SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject inPausePanel;

    private float saveGameSpeed;

    private void Start() {
        inPausePanel.SetActive(false);
    }

    private void OnEnable() {
        PlayAgainManager.Instance.onPlayAgain += OnDisablePlayAgain;
    }
    private void OnDisable() {
        PlayAgainManager.Instance.onPlayAgain -= OnDisablePlayAgain;
    }

    public void checkPausePanel()
    {
        if (inPausePanel.activeSelf)  
            OnDisablePause();
        else 
            OnEnablePause();
    }
    
    public void OnEnablePause()
    {
        inPausePanel.SetActive(true);
        saveGameSpeed = GameSpeedManager.Instance.Speed;
        GameSpeedManager.Instance.SetSpeed(0f);
    }

    public void OnDisablePause()
    {
        inPausePanel.SetActive(false);
        GameSpeedManager.Instance.SetSpeed(saveGameSpeed);
    }

    public void OnDisablePlayAgain()
    {
        inPausePanel.SetActive(false);
        GameSpeedManager.Instance.SetSpeed(1f);
    }
}
