using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ShowPanelUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] FinishStageUI finishStageUI;

    private void Awake()
    {
        root.SetActive(false);
    }

    public void Show()
    {
        root.SetActive(true);
        finishStageUI.UpdateText();
    }

    public void Hide()
    {
        root.SetActive(false);
        JoystickController.Instance.Show();
    }
}
