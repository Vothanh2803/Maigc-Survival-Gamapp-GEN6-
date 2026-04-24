using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FinishStageUI : MonoBehaviour
{
    [SerializeField] TMP_Text surviveTimeText;
    [SerializeField] TMP_Text enemiesKillCountText;
    [SerializeField] TMP_Text levelText;

    private float time;
    private int minute;
    private int second;
    private string minuteText;
    private string secondText;

    private void OnEnable() {
        PlayAgainManager.Instance.onPlayAgain += Hide;
    }

    private void OnDisable() {
        PlayAgainManager.Instance.onPlayAgain -= Hide;
    }

    private void Start() {
        Hide();
    }

    void Hide()
    {
        surviveTimeText.gameObject.SetActive(false);
        enemiesKillCountText.gameObject.SetActive(false);
        levelText.gameObject.SetActive(false);
    }

    public void UpdateText()
    {
        time = TimeManager.Instance.DisplayTime;

        minute = (int)time / 60;
        second = (int)time % 60;

        minuteText = (minute < 10) ? "0" + minute : "" + minute;
        secondText = (second < 10) ? "0" + second : "" + second;

        surviveTimeText.text = "Time Survived <color=#00FFFF>" + minuteText + ":" + secondText + "</color>";
        enemiesKillCountText.text = "Enemies Killed: " + EnemiesKillCountManager.Instance.killCount;

        levelText.text = "Level Reached: " + PlayerExpManager.Instance.currentLevel;

        surviveTimeText.gameObject.SetActive(true);
        enemiesKillCountText.gameObject.SetActive(true);
        levelText.gameObject.SetActive(true);
    }
}
