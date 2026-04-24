using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Lofelt.NiceVibrations;

public class MagicUpgradeItem : MonoBehaviour
{
    [SerializeField] Image iconImage;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] Button button;

    BaseMagicDataSO magicData;
    MagicUpgradeManager manager;

    public void Setup(BaseMagicDataSO data, string description, MagicUpgradeManager upgradeManager)
    {
        magicData = data;
        manager = upgradeManager;

        iconImage.sprite = data.icon;
        nameText.text = data.magicName;
        descriptionText.text = description;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
        manager.OnMagicSelected(magicData);
    }
}
