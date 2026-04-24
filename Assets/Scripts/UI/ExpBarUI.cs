using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ExpBarUI : MonoBehaviour
{
    [SerializeField] Image expFill;
    [SerializeField] float fillDuration = 0.3f;
    [SerializeField] float drainDuration = 0.2f;

    PlayerExpManager expManager;
    Tween fillTween;
    private int savedLevel;

    private void Start()
    {
        expManager = PlayerExpManager.Instance;
        expManager.onExpChanged += UpdateExpBar;
        PlayAgainManager.Instance.onPlayAgain += ResetExpBar;

        savedLevel = expManager.currentLevel;
        ForceUpdateVisual();
    }

    void UpdateExpBar()
    {
        float targetFill = (expManager.expToNextLevel == 0) ? 1 : (float)expManager.currentExp / expManager.expToNextLevel;

        fillTween?.Kill();

        if (expManager.currentLevel > savedLevel)
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(expFill.DOFillAmount(1f, fillDuration * 0.5f).SetEase(Ease.OutCubic));
            seq.AppendInterval(0.4f);
            seq.Append(expFill.DOFillAmount(0f, drainDuration).SetEase(Ease.Linear));
            seq.Append(expFill.DOFillAmount(targetFill, fillDuration).SetEase(Ease.OutCubic));

            fillTween = seq;
            savedLevel = expManager.currentLevel;
        }
        else
        {
            fillTween = expFill.DOFillAmount(targetFill, fillDuration).SetEase(Ease.OutCubic);
        }
    }

    void ForceUpdateVisual()
    {
        float targetFill = (expManager.expToNextLevel == 0) ? 1 : (float)expManager.currentExp / expManager.expToNextLevel;
        expFill.fillAmount = targetFill;
    }

    private void ResetExpBar()
    {
        savedLevel = 1;
        expFill.fillAmount = 0;
        fillTween?.Kill();
    }

    private void OnDestroy()
    {
        if (expManager != null)
            expManager.onExpChanged -= UpdateExpBar;
        
        fillTween?.Kill();
    }
}