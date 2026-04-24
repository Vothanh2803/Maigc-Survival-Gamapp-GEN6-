using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicAnimationController : MonoBehaviour
{
    private Animator animator;
    private void Awake() {
        animator = GetComponent<Animator>();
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
