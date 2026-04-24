using UnityEngine;
using DG.Tweening;

public class ExpOrb : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float retreatDistance = 1.5f; 
    [SerializeField] float retreatDuration = 0.35f;

    private GameObject prefabSource;
    private ExpOrbSO expOrbData;
    private SpriteRenderer spriteRenderer;

    public bool isMovingToPlayer;
    private bool isInitOrb;
    private bool isActuallyFlying;
    private bool isCollected;

    private float expAmount;
    private float flySpeed;
    private Transform player;
    private PlayerStats playerStat;
    private Tweener retreatTweener;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(ExpOrbSO data, Transform playerTransform, PlayerStats playerStatData, bool initOrb, GameObject sourcePrefab)
    {
        expOrbData = data;
        prefabSource = sourcePrefab;
        
        expAmount = data.expAmount;
        flySpeed = data.flySpeed;
        isInitOrb = initOrb;
        player = playerTransform;
        playerStat = playerStatData;

        isMovingToPlayer = false;
        isActuallyFlying = false;
        isCollected = false;
        
        retreatTweener?.Kill();
        transform.DOKill();
        
        SetVisualState(true);
    }

    private void Update()
    {
        if (player == null || isCollected) return;

        if (retreatTweener != null && retreatTweener.IsActive())
            retreatTweener.timeScale = GameSpeedManager.Instance.Speed;

        if (isMovingToPlayer)
        {
            if (!isActuallyFlying)
            {
                if (retreatTweener == null || !retreatTweener.IsActive()) 
                    StartRetreatEffect();
            }
            else
            {
                MoveToPlayer();
            }
        }
        else
        {
            float pickupRange = playerStat.GetFinalStat(StatType.PickupRange);
            
            if (Vector2.Distance(transform.position, player.position) <= pickupRange)
            {
                TriggerMoveToPlayer();
            }
        }
    }

    private void StartRetreatEffect()
    {
        Vector3 retreatDir = (transform.position - player.position).normalized;
        if (retreatDir == Vector3.zero) retreatDir = Vector3.up;

        Vector3 targetPos = transform.position + retreatDir * retreatDistance; 

        retreatTweener = transform.DOMove(targetPos, retreatDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => isActuallyFlying = true);
    }

    private void MoveToPlayer()
    {
        float step = flySpeed * Time.deltaTime * GameSpeedManager.Instance.Speed;
        transform.position = Vector3.MoveTowards(transform.position, player.position, step);

        if (Vector2.Distance(transform.position, player.position) < 0.2f)
            Collect();
    }

    public void TriggerMoveToPlayer()
    {
        if (isMovingToPlayer) return;
        isMovingToPlayer = true;
        SetVisualState(true); 
    }

    void Collect()
    {
        if (isCollected) return;
        isCollected = true;
        
        PlayerExpManager.Instance.AddExp(Mathf.RoundToInt(expAmount));
        ExpAudioManager.Instance.PlayCollectSound(expOrbData.collectSound, transform.position);

        ExpOrbManager.Instance.RemoveOrbFromList(this);
        
        Recycle();
    }

    public void Recycle()
    {
        retreatTweener?.Kill();
        transform.DOKill(); 

        if (prefabSource != null)
        {
            PoolManager.Instance.Despawn(prefabSource, gameObject);
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    public void SetVisualState(bool isVisible)
    {
        if (spriteRenderer != null && spriteRenderer.enabled != isVisible)
            spriteRenderer.enabled = isVisible;
    }

    private void OnDisable()
    {
        retreatTweener?.Kill();
        transform.DOKill();
    }
}