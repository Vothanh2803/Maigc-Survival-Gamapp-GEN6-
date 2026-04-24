using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureItem : CollectibleBounce
{
    protected override void Collect(GameObject player)
    {
        base.Collect(player);
        StartCoroutine(wait());
    }

    IEnumerator wait()
    {
        yield return new WaitForSeconds(0.55f);
        MagicUpgradeManager.Instance.RequestUpgrade(UpgradeSource.Treasure, 3);
    }
}
