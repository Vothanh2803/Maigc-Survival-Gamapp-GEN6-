using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class MapTransitionController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image flashImage;
    [SerializeField] private Color flashColor = Color.white;

    [Header("Timing")]
    [SerializeField] private float fadeInTime = 0.15f;
    [SerializeField] private float fadeOutTime = 0.2f;
    //[SerializeField] private float waitFadeTime = 0.2f;

    bool isTransitioning;

    void Awake()
    {
        flashImage.gameObject.SetActive(true);
        ResetFlashColor();
    }

    private void ResetFlashColor()
    {
        Color tempColor = flashColor;
        tempColor.a = 0f;
        flashImage.color = tempColor;
    }

    public void PlayTransition(Action onMidFlash = null)
    {
        if (isTransitioning) return;
        isTransitioning = true;

        ResetFlashColor();

        Sequence seq = DOTween.Sequence();

        seq.Append(flashImage.DOFade(1f, fadeInTime));

        seq.AppendCallback(() => {onMidFlash?.Invoke();});

        seq.Append(flashImage.DOFade(0f, fadeOutTime));

        seq.OnComplete(() => {isTransitioning = false;});
    }

}
