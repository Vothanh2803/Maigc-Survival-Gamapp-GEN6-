using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseItemDataSO", menuName = "Item/Data", order = 0)]
public class BaseItemDataSO : ScriptableObject {
    public SoundDataSO collectSound;
    public int maxTotalSpawn = -1;
    public int maxCurrentSpawn = - 1;
}
