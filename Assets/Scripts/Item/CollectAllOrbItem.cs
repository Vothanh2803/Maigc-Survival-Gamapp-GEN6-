using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectAllOrbItem : CollectibleBounce
{
    public float radius;
    protected override void Collect(GameObject player)
    {
        ExpOrbManager.Instance.CollectAllOrbInRadius(radius);
        base.Collect(player);
    }
}
