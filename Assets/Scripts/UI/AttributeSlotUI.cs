using UnityEngine;
using UnityEngine.UI;
using System;

public class AttributeSlotUI : MonoBehaviour
{
    [Header("UI Refs")]
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject highlightBorder; 
    [SerializeField] private Button btn;
    [SerializeField] private CanvasGroup canvasGroup;

    private MagicAttributeSO data;
    private Action<AttributeSlotUI, MagicAttributeSO> onClickCallback;

    public void Init(MagicAttributeSO data, Action<AttributeSlotUI, MagicAttributeSO> callback)
    {
        this.data = data;
        this.onClickCallback = callback;
        
        iconImage.sprite = data.icon;
        
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => onClickCallback?.Invoke(this, data));

        UpdateVisualState(isSelected: false, isAnySelected: false);
        
        gameObject.SetActive(true);
    }

    public void UpdateVisualState(bool isSelected, bool isAnySelected)
    {
        if (isSelected)
        {
            canvasGroup.alpha = 1f;
            if (highlightBorder) highlightBorder.SetActive(true);
        }
        else
        {
            if (highlightBorder) highlightBorder.SetActive(true);

            if (isAnySelected)
            {
                canvasGroup.alpha = 0.25f; 
            }
            else
            {
                canvasGroup.alpha = 1f;
            }
        }
    }
}