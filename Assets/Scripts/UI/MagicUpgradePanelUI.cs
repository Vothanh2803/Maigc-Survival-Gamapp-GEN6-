using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class MagicUpgradePanelUI : MonoBehaviour
{
    public MagicUpgradeItemUI itemPrefab;
    public Transform contentParent;
    

    List<MagicUpgradeItemUI> items = new();

    private void OnEnable() {
        PlayAgainManager.Instance.onPlayAgain += HidePlayAgain;
    }
    
    private void OnDisable() {
        PlayAgainManager.Instance.onPlayAgain -= HidePlayAgain;
    }

    public void Show(List<BaseMagicDataSO> magics, PlayerMagicInventory inventory, System.Action<BaseMagicDataSO> onSelect)
    {
        Clear();

        Sequence showSequence = DOTween.Sequence();
        showSequence.SetUpdate(true);

        foreach (var magic in magics)
        {
            int currentLevel = inventory.GetMagicLevel(magic);
            if (currentLevel >= magic.maxLevel)
                continue;

            BaseMagicLevelSO nextLevelData = magic.GetLevelData(currentLevel);

            var item = Instantiate(itemPrefab, contentParent);
            item.Setup(magic, nextLevelData, onSelect);

            items.Add(item);

            //animation
            RectTransform rect = item.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = item.GetComponent<CanvasGroup>();
            showSequence.Append(PlayAppearAnim(rect, canvasGroup));
        }

        showSequence.OnComplete(() =>
        {
            foreach (var item in items)
            {
                CanvasGroup cg = item.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.blocksRaycasts = true;
                }
            }
        });

        gameObject.SetActive(true);
        JoystickController.Instance.Hide();
    }

    void Clear()
    {
        foreach (var item in items)
            Destroy(item.gameObject);

        items.Clear();
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        JoystickController.Instance.Show();
        Clear();
    }

    public void HidePlayAgain()
    {
        gameObject.SetActive(false);
        JoystickController.Instance.Show();
        Clear();
    }

    Sequence PlayAppearAnim(RectTransform rect, CanvasGroup canvasGroup)
    {
        rect.localScale = Vector3.zero;
        canvasGroup.alpha = 0f;

        canvasGroup.blocksRaycasts = false;


        Sequence seq = DOTween.Sequence();
        seq.SetUpdate(true);

        seq.Append(rect.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
        seq.Join(canvasGroup.DOFade(1f, 0.2f));

        return seq;
    }

}
