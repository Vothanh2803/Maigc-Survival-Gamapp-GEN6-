using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    public Vector2 lastDir = Vector2.down;
    public bool isMoving = false;
    PlayerMovement playerMovement;
    // Start is called before the first frame update
    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        AnimationControl();
    }

    void AnimationControl()
    {
        Vector2 input = playerMovement.input;
        if (input != Vector2.zero)
        {
            lastDir = input;
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
        animator.SetBool("IsMoving", isMoving);

        spriteRenderer.flipX = (input.x < 0);

    }

    void OnEnable()
    {
        GameSpeedManager.Instance.onSpeedChanged += SetSpeed;
        animator.speed = GameSpeedManager.Instance.Speed;
    }

    void OnDisable()
    {
        GameSpeedManager.Instance.onSpeedChanged -= SetSpeed;
    }

    void SetSpeed(float speed)
    {
        animator.speed = speed;
    }
}
