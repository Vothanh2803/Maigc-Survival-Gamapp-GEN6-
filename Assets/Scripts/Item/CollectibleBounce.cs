using UnityEngine;
using DG.Tweening;

public class CollectibleBounce : BaseItem
{
    private BaseItemDataSO itemData;
    [SerializeField] float duration = 0.5f;
    [SerializeField] float jumpHeight = 1.0f;
    [SerializeField] float scaleVal = 1.5f;
    [SerializeField] Ease scaleEase = Ease.OutBack;

    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Collider2D myCollider;

    private bool isCollecting;
    private Vector2 initialScale;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (myCollider == null) myCollider = GetComponent<Collider2D>();
        initialScale = transform.localScale;
    }

    private void Start() {
        itemData = GetComponent<BaseItem>().data;
    }
    

    protected override void Collect(GameObject player)
    {
        if (itemData != null && itemData.collectSound != null)
        {
            SoundManager.Instance.Play(data.collectSound, transform.position);
        }

        isCollecting = true;
        if (myCollider != null) myCollider.enabled = false;

        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOMoveY(transform.position.y + jumpHeight, duration).SetEase(Ease.OutQuad));
        
        seq.Join(transform.DOScale(initialScale * scaleVal, duration * 0.5f).SetEase(scaleEase))
           .Append(transform.DOScale(0f, duration * 0.5f).SetEase(Ease.InBack));

        if (spriteRenderer != null)
        {
            seq.Join(spriteRenderer.DOFade(0f, duration).SetEase(Ease.Linear));
        }

        seq.OnComplete(() =>
        {
            isCollecting = false;
            base.Despawn();
        });
    }

    protected override void Despawn()
    {
        if (isCollecting) return;
        base.Despawn();
    }

    protected override void OnDisable()
    {
        transform.DOKill();
        
        isCollecting = false;
        transform.localScale = initialScale;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
        }
        
        if (myCollider != null) myCollider.enabled = true;

        base.OnDisable();
    }
}