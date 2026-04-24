using UnityEngine;
using TMPro; 
using DG.Tweening;

public class DamageTextController : MonoBehaviour
{
    [SerializeField] TextMeshPro textMesh;
    
    [Header("Animation Settings")]
    [SerializeField] float moveDuration = 0.5f;
    [SerializeField] float jumpHeight = 1.0f;
    [SerializeField] float horizontalSpread = 1.0f;
    [SerializeField] float jumpWidth = 0.5f;
    [SerializeField] float fadeDuration = 0.3f;
    [SerializeField] float critDamageScale = 1.5f;
    [SerializeField] Ease motionEase = Ease.OutQuad;

    [HideInInspector] public GameObject prefabSource;

    private void Awake()
    {
        if (textMesh == null) textMesh = GetComponent<TextMeshPro>();
    }

    public void Init(float damage, bool isCrit, Color color)
    {
        textMesh.text = Mathf.RoundToInt(damage).ToString();
        textMesh.color = color;
        textMesh.alpha = 1f;

        float baseScale = isCrit ? critDamageScale : 1.0f;
        transform.localScale = Vector3.one * baseScale;
        transform.rotation = Quaternion.identity;

        textMesh.fontStyle = isCrit ? FontStyles.Bold : FontStyles.Normal;
        

        PlayAnimationAndDespawn(baseScale);
    }


    private void PlayAnimationAndDespawn(float startScale)
    {
        Sequence seq = DOTween.Sequence();

        float[] options = {-horizontalSpread, 0f, horizontalSpread};
        float[] widthOptions = {-1, 0f, 1};
        int randomIndex = Random.Range(0, options.Length);
        float randomX =  options[randomIndex];
        float width = jumpWidth * widthOptions[randomIndex];

        Vector2 targetPos = (Vector2)transform.position + new Vector2(width, jumpHeight / Mathf.Cos(randomX * Mathf.Deg2Rad));
        transform.rotation = Quaternion.Euler(0, 0, randomX);

        seq.Append(transform.DOMove(targetPos, moveDuration).SetEase(motionEase));

        seq.Insert(0f, transform.DOScale(startScale * 1.2f, moveDuration * 0.5f).SetEase(Ease.OutBack));
        seq.Insert(moveDuration * 0.5f, transform.DOScale(0f, moveDuration * 0.5f).SetEase(Ease.InBack));

        seq.Insert(moveDuration - fadeDuration, textMesh.DOFade(0f, fadeDuration));

        seq.OnComplete(() =>
        {
            if (DamageTextManager.Instance != null)
            {
                DamageTextManager.Instance.OnTextDespawned();
            }
            
            if (prefabSource != null)
            {
                PoolManager.Instance.Despawn(prefabSource, gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        });
    }

    private void OnDisable()
    {
        transform.DOKill();
    }
}