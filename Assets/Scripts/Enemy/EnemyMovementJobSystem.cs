using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Jobs;
using Unity.Collections;
using Unity.Jobs;

public class EnemyMovementSystem : MonoBehaviour
{
    public static EnemyMovementSystem Instance;
    private List<EnemyMovement> activeEnemies = new List<EnemyMovement>();
    private TransformAccessArray transformAccessArray;

    private void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        Instance = this;
    }

    private void Update()
    {
        if (activeEnemies.Count == 0 || GameSpeedManager.Instance.Speed == 0) return;

        int count = activeEnemies.Count;

        NativeArray<float> moveSpeeds = new NativeArray<float>(count, Allocator.TempJob);
        NativeArray<Vector3> directions = new NativeArray<Vector3>(count, Allocator.TempJob);
        NativeArray<bool> isStunned = new NativeArray<bool>(count, Allocator.TempJob);
        NativeArray<bool> followPlayer = new NativeArray<bool>(count, Allocator.TempJob);
        
        Transform[] transforms = new Transform[count];

        Vector3 playerPos = Vector3.zero;
        if (EnemyManager.Instance.PlayerTarget != null)
        {
            playerPos = EnemyManager.Instance.PlayerTarget.position;
        }

        for (int i = 0; i < count; i++)
        {
            var enemy = activeEnemies[i];
            transforms[i] = enemy.transform;
            
            moveSpeeds[i] = enemy.CurrentSpeed; 
            isStunned[i] = enemy.IsStunned;
            followPlayer[i] = enemy.followPlayer;
            directions[i] = (Vector3)enemy.FixedDirection; 

            if (!enemy.IsStunned && enemy.AnimController != null)
            {
                float dirX = 0;
                if (enemy.followPlayer)
                {
                    dirX = enemy.transform.position.x - playerPos.x;
                }
                else
                {
                    dirX = enemy.FixedDirection.x;
                }
                enemy.AnimController.SetFacing(dirX);
            }
        }

        transformAccessArray = new TransformAccessArray(transforms);

        MoveJob job = new MoveJob
        {
            deltaTime = Time.deltaTime,
            gameSpeed = GameSpeedManager.Instance.Speed,
            playerTargetPos = playerPos,
            moveSpeeds = moveSpeeds,
            directions = directions,
            isStunned = isStunned,
            followPlayer = followPlayer
        };

        JobHandle handle = job.Schedule(transformAccessArray);

        handle.Complete();

        transformAccessArray.Dispose();
        moveSpeeds.Dispose();
        directions.Dispose();
        isStunned.Dispose();
        followPlayer.Dispose();
    }

    public void Register(EnemyMovement enemy)
    {
        if (!activeEnemies.Contains(enemy)) activeEnemies.Add(enemy);
    }

    public void Unregister(EnemyMovement enemy)
    {
        if (activeEnemies.Contains(enemy)) activeEnemies.Remove(enemy);
    }
}


[Unity.Burst.BurstCompile]
public struct MoveJob : IJobParallelForTransform
{
    public float deltaTime;
    public float gameSpeed;
    public Vector3 playerTargetPos;

    [ReadOnly] public NativeArray<float> moveSpeeds;
    [ReadOnly] public NativeArray<Vector3> directions;
    [ReadOnly] public NativeArray<bool> isStunned;
    [ReadOnly] public NativeArray<bool> followPlayer;

    public void Execute(int index, TransformAccess transform)
    {
        if (isStunned[index]) return;

        Vector3 dir;
        if (followPlayer[index])
        {
            dir = (playerTargetPos - transform.position).normalized;
        }
        else
        {
            dir = directions[index];
        }

        transform.position += dir * moveSpeeds[index] * deltaTime * gameSpeed;
    }
}