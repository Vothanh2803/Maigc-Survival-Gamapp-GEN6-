using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    private Animator animator;
    private float originalSpeed = 1f;
    private Coroutine pauseCoroutine;

    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Collider2D coll; //collider cua gameobject (hitbox)
    [SerializeField] Collider2D subColl; //collider cua object phu (de cac object khong chong cheo nhau)

    private void Awake() {
        animator = GetComponent<Animator>();

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (coll == null) coll = GetComponent<Collider2D>();
        if (subColl == null) subColl = GetComponentInChildren<Collider2D>();
    }

    public void Init()
    {
        animator.SetBool("isDie", false);
        coll.enabled = true;
        subColl.enabled = true;
    }

    public void EnemyDeathAnimation()
    {
        animator.SetBool("isDie", true);
        coll.enabled = false;
        subColl.enabled = false;
    }

    private void OnEnable()
    {
        GameSpeedManager.Instance.onSpeedChanged += OnSpeedChanged;
        animator.speed = GameSpeedManager.Instance.Speed;
    }

    private void OnDisable()
    {
        if (GameSpeedManager.Instance != null)
            GameSpeedManager.Instance.onSpeedChanged -= OnSpeedChanged;
    }

    void OnSpeedChanged(float speed)
    {
        animator.speed = speed;
    }

    public void FreezeAnimation(float duration)
    {
        if (pauseCoroutine != null) StopCoroutine(pauseCoroutine);
        pauseCoroutine = StartCoroutine(PauseRoutine(duration));
    }

    IEnumerator PauseRoutine(float duration)
    {
        if (animator.speed > 0.01f) 
        {
            originalSpeed = animator.speed;
        }
    
        animator.speed = 0f;

        yield return new WaitForSeconds(duration);

        animator.speed = originalSpeed;
        pauseCoroutine = null;
    }

    public void SetFacing(float xDirection)
    {
        if (spriteRenderer == null) return;
        
        if (xDirection < 0) 
        {
            spriteRenderer.flipX = true;
        }
        else if (xDirection > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
}
