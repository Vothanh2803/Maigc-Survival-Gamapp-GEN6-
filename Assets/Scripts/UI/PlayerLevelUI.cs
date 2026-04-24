using UnityEngine;
using TMPro;

public class PlayerLevelUI : MonoBehaviour
{
    [SerializeField] TMP_Text levelText;

    void Start()
    {
        UpdateLevel(PlayerExpManager.Instance.currentLevel);
        PlayerExpManager.Instance.onLevelUp += UpdateLevel;
    }

    void UpdateLevel(int level)
    {
        levelText.text = "Level: " + level;
    }

    void OnDestroy()
    {
        if (PlayerExpManager.Instance != null)
            PlayerExpManager.Instance.onLevelUp -= UpdateLevel;
    }
}
