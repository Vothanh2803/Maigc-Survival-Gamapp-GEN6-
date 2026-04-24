using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAllEnemies : CollectibleBounce
{
    protected override void Collect(GameObject player)
    {
        EnemyManager.Instance.ClearAllEnemies();
        base.Collect(player);
    }
}
