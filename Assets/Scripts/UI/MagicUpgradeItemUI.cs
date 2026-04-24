using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MagicUpgradeItemUI : MonoBehaviour
{
    [Header("UI")]
    public Image iconImage;
    public TMP_Text nameText;
    public TMP_Text descText;
    public Button button;

    BaseMagicDataSO magicData;
    Action<BaseMagicDataSO> onSelected;

    public void Setup(BaseMagicDataSO data, BaseMagicLevelSO levelData, Action<BaseMagicDataSO> callback)
    {
        magicData = data;
        onSelected = callback;

        iconImage.sprite = data.icon;
        nameText.text = levelData.upgradeTitle;
        descText.text = levelData.upgradeDescription;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        onSelected?.Invoke(magicData);
    }
}
