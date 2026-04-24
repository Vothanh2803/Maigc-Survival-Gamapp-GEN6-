using UnityEngine;
using DG.Tweening;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Transform fill;   // Sprite thanh máu
    [SerializeField] private GameObject healthBar;
    [SerializeField] private float tweenTime = 0.2f;

    private float maxHP;
    private float baseScaleX;

    private Tween scaleTween;
    public void Init(float maxHP)
    {
        baseScaleX = fill.localScale.x;
        this.maxHP = maxHP;
        SetImmediate(1f);
    }

    public void UpdateHP(float currentHP)
    {
        float percent = Mathf.Clamp01(currentHP / maxHP);
        AnimateTo(percent);
    }

    private void AnimateTo(float percent)
    {
        scaleTween?.Kill();

        float targetX = baseScaleX * percent;

        scaleTween = fill.DOScaleX(targetX, tweenTime).SetEase(Ease.OutQuad);
    }

    private void SetImmediate(float percent)
    {
        Vector3 scale = fill.localScale;
        scale.x = baseScaleX * percent;
        fill.localScale = scale;
    }
}
