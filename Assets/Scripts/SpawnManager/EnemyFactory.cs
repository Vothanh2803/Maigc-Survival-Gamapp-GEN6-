using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyFactory
{
    public static EnemyController Spawn(GameObject enemyPrefab, Vector2 position, int wave, EnemyWaveScalingSO scaling)
    {
        GameObject obj = PoolManager.Instance.Spawn(enemyPrefab, position, Quaternion.identity);
        EnemyController enemy = obj.GetComponent<EnemyController>();
        EnemyManager.Instance.RegisterEnemy(enemy);

        float scaleHP = scaling.GetHpScale(wave);
        float scaleDamage = scaling.GetDamageScale(wave);
        float scaleSpeed = scaling.GetSpeedScale(wave);
        
        Transform target = EnemyManager.Instance.PlayerTarget;

        enemy.Init(scaleHP, scaleDamage, scaleSpeed, target);

        return enemy;
    }

    public static void Despawn(EnemyController enemy)
    {
        EnemyManager.Instance.UnregisterEnemy(enemy);
        PoolManager.Instance.Despawn(enemy.prefabSource , enemy.gameObject);
    }
}
