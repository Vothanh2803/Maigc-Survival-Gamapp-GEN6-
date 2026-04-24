using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthItem : CollectibleBounce
{
    protected override void Collect(GameObject player)
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

        playerHealth.HealthEffect(20);

        base.Collect(player);
    }
}
