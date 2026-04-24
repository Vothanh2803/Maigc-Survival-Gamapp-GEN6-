using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using DG.Tweening;

public class AttributeSelectionPanelUI : MonoBehaviour
{
    [Header("Static Slots")]
    [SerializeField] private List<AttributeSlotUI> preDefinedSlots; 
    
    [Header("Detail Info")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private Button selectButton;
    [SerializeField] private CanvasGroup panelCanvasGroup;

    private MagicAttributeSO selectedAttribute;
    private System.Action<MagicAttributeSO> onConfirmCallback;

    private void Awake()
    {
        selectButton.onClick.AddListener(OnConfirmClicked);
    }

    public void Show(List<MagicAttributeSO> attributes, System.Action<MagicAttributeSO> callback)
    {
        onConfirmCallback = callback;
        selectedAttribute = null;

        JoystickController.Instance.Hide();

        nameText.text = "Select Attribute";
        descText.text = "Choose an attribute to modify this magic.";
        selectButton.interactable = false;
        
        
        foreach(var slot in preDefinedSlots) slot.gameObject.SetActive(false);

        for(int i = 0; i < attributes.Count; i++)
        {
            if(i >= preDefinedSlots.Count) break;

            preDefinedSlots[i].Init(attributes[i], OnSlotClicked);
        }

        gameObject.SetActive(true);
        PlayOpenAnim();
    }

    private void OnSlotClicked(AttributeSlotUI clickedSlot, MagicAttributeSO data)
    {
        selectedAttribute = data;
        
        nameText.text = data.attributeName;
        descText.text = data.description;
        
        selectButton.interactable = true;

        foreach(var slot in preDefinedSlots)
        {
            if (!slot.gameObject.activeSelf) continue;

            bool isThisSlotSelected = (slot == clickedSlot);
            slot.UpdateVisualState(isThisSlotSelected, true); 
        }
    }

    private void OnConfirmClicked()
    {
        if(selectedAttribute != null)
        {
            onConfirmCallback?.Invoke(selectedAttribute);
            Hide();
        }
    }

    public void Hide()
    {
        JoystickController.Instance.Show();
        gameObject.SetActive(false);
    }

    private void PlayOpenAnim()
    {
        transform.localScale = Vector3.one * 0.8f;
        if(panelCanvasGroup) panelCanvasGroup.alpha = 0f;

        Sequence seq = DOTween.Sequence();
        seq.SetUpdate(true);
        seq.Append(transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));
        if(panelCanvasGroup) seq.Join(panelCanvasGroup.DOFade(1f, 0.2f));
    }
}