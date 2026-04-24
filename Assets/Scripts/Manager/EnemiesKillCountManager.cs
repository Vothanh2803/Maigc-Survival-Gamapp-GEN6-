using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MoreMountains.Feedbacks;


public class EnemiesKillCountManager : MonoBehaviour
{
    public static EnemiesKillCountManager Instance;

    public int killCount = 0;
    [SerializeField] TMP_Text killCountText;
    public MMF_Player killCountFeedback;
    
    private void Awake() {
        Instance = this;
        killCountText.text = "" + killCount;
    }

    private void OnEnable() {
        PlayAgainManager.Instance.onPlayAgain += ResetKillCount;
    }

    private void OnDisable() {
        PlayAgainManager.Instance.onPlayAgain -= ResetKillCount;
    }

    public void Count()
    {
        killCountFeedback.PlayFeedbacks();
        killCount++;
        killCountText.text = "" + killCount;
    }

    public void ResetKillCount()
    {
        killCount = 0;
        killCountText.text = "" + killCount;
    }
}
