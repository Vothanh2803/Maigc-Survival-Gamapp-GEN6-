using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public bool followPlayer;
    public float CurrentSpeed { get; private set; }
    public bool IsStunned { get; private set; } = false;
    public Vector2 FixedDirection { get; private set; }
    public EnemyAnimationController AnimController;

    private Transform playerPos;

    private void Awake() {
        if (AnimController == null) AnimController = GetComponent<EnemyAnimationController>();
    }

    private void OnEnable()
    {
        if (EnemyMovementSystem.Instance != null) 
            EnemyMovementSystem.Instance.Register(this);
    }

    private void OnDisable()
    {
        if (EnemyMovementSystem.Instance != null) 
            EnemyMovementSystem.Instance.Unregister(this);
    }

    public void Init(Transform playerPosData, float dataSpeed)
    {
        playerPos = playerPosData;
        CurrentSpeed = dataSpeed;

        if (!followPlayer)
        {
            if (playerPos == null) return;
            Vector2 dir = playerPos.position - transform.position;
            FixedDirection = dir.normalized;
        }

        // if (EnemyMovementSystem.Instance != null) 
        //     EnemyMovementSystem.Instance.Register(this);
    }

    public void SetStunned(bool value)
    {
        IsStunned = value;
    }
}
