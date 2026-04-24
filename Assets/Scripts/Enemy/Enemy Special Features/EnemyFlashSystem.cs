using System.Collections.Generic;
using UnityEngine;

public class EnemyFlashSystem : MonoBehaviour
{
    public static EnemyFlashSystem Instance;

    [Header("Performance Settings")]
    [SerializeField] private int initialCapacity = 200; 

    private struct ActiveFlash
    {
        public int id;
        public SpriteRenderer renderer;
        public float currentTimer;
        public float maxDuration;
    }

    private List<ActiveFlash> activeFlashes;
    private MaterialPropertyBlock sharedMpb;
    private int flashAmountID;
    private int flashColorID;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        activeFlashes = new List<ActiveFlash>(initialCapacity);
        
        sharedMpb = new MaterialPropertyBlock();
        flashAmountID = Shader.PropertyToID("_FlashAmount");
        flashColorID = Shader.PropertyToID("_FlashColor");
    }

    public void Register(SpriteRenderer sprite, float duration, Color color)
    {
        if (sprite == null) return;
        int id = sprite.GetInstanceID();

        for (int i = 0; i < activeFlashes.Count; i++)
        {
            if (activeFlashes[i].id == id)
            {
                var existingFlash = activeFlashes[i];
                existingFlash.currentTimer = duration;
                existingFlash.maxDuration = duration;
                
                ApplyFlashEffect(existingFlash.renderer, 1f, color);
                
                activeFlashes[i] = existingFlash;
                return;
            }
        }

        ApplyFlashEffect(sprite, 1f, color);
        
        activeFlashes.Add(new ActiveFlash
        {
            id = id,
            renderer = sprite,
            currentTimer = duration,
            maxDuration = duration
        });
    }

    public void Unregister(SpriteRenderer sprite)
    {
        if (sprite == null) return;
        int id = sprite.GetInstanceID();

        for (int i = activeFlashes.Count - 1; i >= 0; i--)
        {
            if (activeFlashes[i].id == id)
            {
                ResetEffect(activeFlashes[i].renderer);
                activeFlashes.RemoveAt(i);
                return;
            }
        }
    }

    private void Update()
    {
        if (activeFlashes.Count == 0) return;

        float dt = Time.deltaTime;


        for (int i = activeFlashes.Count - 1; i >= 0; i--)
        {
            ActiveFlash flash = activeFlashes[i];

            if (flash.renderer == null || !flash.renderer.gameObject.activeSelf)
            {
                activeFlashes.RemoveAt(i);
                continue;
            }

            flash.currentTimer -= dt;

            if (flash.currentTimer <= 0)
            {
                ResetEffect(flash.renderer);
                activeFlashes.RemoveAt(i);
            }
            else
            {
                float amount = flash.currentTimer / flash.maxDuration;
                
                UpdateFlashAmount(flash.renderer, amount);
                
                activeFlashes[i] = flash;
            }
        }
    }

    void ApplyFlashEffect(SpriteRenderer r, float amount, Color color)
    {
        r.GetPropertyBlock(sharedMpb);
        sharedMpb.SetColor(flashColorID, color);
        sharedMpb.SetFloat(flashAmountID, amount);
        r.SetPropertyBlock(sharedMpb);
    }

    void UpdateFlashAmount(SpriteRenderer r, float amount)
    {
        r.GetPropertyBlock(sharedMpb); 
        sharedMpb.SetFloat(flashAmountID, amount);
        r.SetPropertyBlock(sharedMpb);
    }

    void ResetEffect(SpriteRenderer r)
    {
        if (r == null) return;
        r.GetPropertyBlock(sharedMpb);
        sharedMpb.SetFloat(flashAmountID, 0f);
        r.SetPropertyBlock(sharedMpb);
    }

    public void ResetSprite(SpriteRenderer r)
    {
        ResetEffect(r);
    }
}