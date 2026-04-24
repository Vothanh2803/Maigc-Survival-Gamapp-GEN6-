using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class StageSelectController : MonoBehaviour
{
    [SerializeField] List<StageDataSO> stageData;
    private int stageIndex = 0;
    [SerializeField] TMP_Text stageName;
    [SerializeField] GameObject stageTimePanel;
    [SerializeField] TMP_Text stageTime;
    [SerializeField] Image stageImage;
    [SerializeField] Image StageLeftArrow;
    [SerializeField] Image StageRightArrow;
    [SerializeField] GameObject lockedPanel;
    [SerializeField] TMP_Text enterText;
    [SerializeField] Button enterButton;

    private SpawnManager spawnManager;

    private void Awake() {
        DontDestroyOnLoad(gameObject);
    }

    private void Start() {
        lockedPanel.SetActive(false);
        ApplyData(stageData[0]);
        UpdateArrowState();
    }

    void ApplyData(StageDataSO data)
    {
        Scene currentScene = SceneManager.GetActiveScene();
        bool check = (currentScene.name == "StageSelectScene");
        //Debug.Log(currentScene.name);

        if (stageName != null)  {
            stageName.text = data.stageName;
            stageName.gameObject.SetActive(check);
        }
        if (stageTime != null) {
            stageTime.text = data.stageTime;
            stageTimePanel.gameObject.SetActive(check);
        }
        if (stageImage != null) {
            stageImage.sprite = data.stageImage;
            stageImage.gameObject.SetActive(check);
        }

        lockedPanel.SetActive(data.isLocked);
        enterButton.interactable = !data.isLocked;
        enterText.text = (data.isLocked) ? "Level Locked" : "Enter Area";

    }

    public void ConfirmStage()
    {
        SceneController.Instance.stageData = stageData[stageIndex];
    }

    public void ChangeStageLeft()
    {
        if (stageIndex > 0)
        {
            stageIndex--;
            ApplyData(stageData[stageIndex]);
            UpdateArrowState();
        }
    }

    public void ChangeStageRight()
    {
        if (stageIndex < stageData.Count - 1)
        {
            stageIndex++;
            ApplyData(stageData[stageIndex]);
            UpdateArrowState();
        } 
    }
    private void UpdateArrowState()
    {
        bool canGoLeft = (stageIndex > 0);
        SetButtonState(StageLeftArrow, canGoLeft);

        bool canGoRight = (stageIndex < stageData.Count - 1);
        SetButtonState(StageRightArrow, canGoRight);
    }
    private void SetButtonState(Image btnImage, bool isActive)
    {
        if (btnImage == null) return;

        btnImage.raycastTarget = isActive;

        Color tempColor = btnImage.color;
        tempColor.a = isActive ? 1f : 0.3f;
        btnImage.color = tempColor;
    }
        
}
