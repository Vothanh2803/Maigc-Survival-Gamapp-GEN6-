using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChangeSpeedUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] Button speedButton;
    [SerializeField] TextMeshProUGUI speedText;

    [Header("Speed Settings")]
    [SerializeField] float[] speeds = { 1f, 1.25f, 1.5f };

    int currentIndex = 0;

    void Awake()
    {
        speedButton.onClick.AddListener(OnSpeedButtonClicked);
    }

    void OnEnable()
    {
        GameSpeedManager.Instance.onSpeedChanged += UpdateUI;
    }

    void OnDisable()
    {
        GameSpeedManager.Instance.onSpeedChanged -= UpdateUI;
    }

    void Start()
    {
        UpdateUI(GameSpeedManager.Instance.Speed);
    }

    void OnSpeedButtonClicked()
    {
        if (!GameStateManager.Instance.IsPlaying() || Mathf.Approximately(GameSpeedManager.Instance.Speed, 0f)) return;

        currentIndex = (currentIndex + 1) % speeds.Length;
        GameSpeedManager.Instance.SetSpeed(speeds[currentIndex]);
    }

    void UpdateUI(float newSpeed)
    {
        if (Mathf.Approximately(newSpeed, 0f)) return;

        speedText.text = "x" + newSpeed;

        for (int i = 0; i < speeds.Length; i++)
        {
            if (Mathf.Approximately(speeds[i], newSpeed))
            {
                currentIndex = i;
                break;
            }
        }
    }
}
