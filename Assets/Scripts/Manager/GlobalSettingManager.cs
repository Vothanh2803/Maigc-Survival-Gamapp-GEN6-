using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Lofelt.NiceVibrations;
using UnityEngine.SceneManagement;

public class GlobalSettingsManager : MonoBehaviour
{
    public static GlobalSettingsManager Instance;

    [Header("UI Containers")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject settingsIcon;

    [Header("Volume Settings")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumePercentText;
    [SerializeField] private Image soundIconImage;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    [Header("Vibration Settings")]
    [SerializeField] private Toggle vibrationToggle; 

    [Header("DamageText Settings")]
    [SerializeField] private Toggle showDamageTextToggle; 
    public bool IsDamageTextEnabled; 

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    private void Start()
    {
        settingsPanel.SetActive(false);

        float savedVol = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
        bool savedVibration = PlayerPrefs.GetInt("Vibration", 1) == 1; 
        bool savedDamageText = PlayerPrefs.GetInt("ShowDamageText", 1) == 1;

        volumeSlider.value = savedVol;
        if(vibrationToggle != null) vibrationToggle.isOn = savedVibration;
        if(showDamageTextToggle != null) showDamageTextToggle.isOn = savedDamageText;

        ApplyVolume(savedVol);
        ApplyVibration(savedVibration);
        ApplyShowDamageText(savedDamageText);

        volumeSlider.onValueChanged.AddListener(ApplyVolume);
        if (vibrationToggle != null) vibrationToggle.onValueChanged.AddListener(ApplyVibration);
        if (showDamageTextToggle != null) showDamageTextToggle.onValueChanged.AddListener(ApplyShowDamageText);

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    public void ApplyVolume(float value)
    {
        AudioListener.volume = value;
        if (volumePercentText != null) volumePercentText.text = Mathf.RoundToInt(value * 100).ToString(); 
        
        if (soundIconImage != null && soundOnSprite != null && soundOffSprite != null)
        {
            soundIconImage.sprite = (value <= 0) ? soundOffSprite : soundOnSprite;
        }
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void ApplyVibration(bool isActive)
    {
        HapticController.hapticsEnabled = isActive;
        PlayerPrefs.SetInt("Vibration", isActive ? 1 : 0);
    }

    public void ApplyShowDamageText(bool isShow)
    {
        IsDamageTextEnabled = isShow;
        PlayerPrefs.SetInt("ShowDamageText", isShow ? 1 : 0);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        Time.timeScale = 1;
    }

    public void ToggleSettings()
    {
        bool isActive = !settingsPanel.activeSelf; 
        settingsPanel.SetActive(isActive);
        Time.timeScale = isActive ? 0 : 1;
    }

    private void FixedUpdate() 
    {
        if (settingsIcon != null)
            settingsIcon.SetActive(SceneManager.GetActiveScene().name != "StageSelectScene");
    }
}