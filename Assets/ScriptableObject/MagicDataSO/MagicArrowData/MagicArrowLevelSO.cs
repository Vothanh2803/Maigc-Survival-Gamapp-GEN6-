using UnityEngine;

[CreateAssetMenu(fileName = "MagicArrow_Level", menuName = "Bullet/Magic Arrow/Level")]
public class MagicArrowLevelSO : FlyTypeMagicLevelSO
{
    [Header("Pierce")]
    public bool canPierce;
    public int pierceCount; // -1 = infinite pierce

    [Header("FireWorksAttribute")]
    public GameObject explosionPrefab;
}
