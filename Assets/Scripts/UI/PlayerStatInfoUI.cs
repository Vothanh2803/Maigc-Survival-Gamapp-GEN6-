using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class PlayerStatInfoUI : MonoBehaviour
{
    [SerializeField] private List<StatTextInfo> statTexts;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private GameObject inPausePanel;

    private void Start() {
        if (playerStats == null) playerStats = FindObjectOfType<PlayerStats>();
    }

    public void GetTextValue()
    {
        //kich hoat khi OnClick button tat/mo PausePanel
        if (inPausePanel.activeSelf)
        {
            foreach (StatTextInfo statText in statTexts)
            {
                statText.value = (playerStats.GetMultiplier(statText.statType) - 1) * 100;
                statText.text.text = statText.statType + ": x<size=125%>" + Mathf.RoundToInt(statText.value) + "%</size>"; 
            }

        }
    }


    


}
