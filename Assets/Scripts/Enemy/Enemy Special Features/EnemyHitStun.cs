using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHitStun : MonoBehaviour
{
    [SerializeField] float stunDuration = 0.06f;

    EnemyMovement movement;
    EnemyAnimationController ani;
    Coroutine routine;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        ani = GetComponent<EnemyAnimationController>();
    }

    public void Play()
    {
        if (movement == null) return;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(Stun());
    }

    IEnumerator Stun()
    {
        movement.SetStunned(true);
        ani.FreezeAnimation(stunDuration);
        yield return new WaitForSeconds(stunDuration);
        movement.SetStunned(false);
    }
}
