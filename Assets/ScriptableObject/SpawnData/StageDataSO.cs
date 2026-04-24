using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "StageDataSO", menuName = "Stage/Stage Data", order = 0)]
public class StageDataSO : ScriptableObject {
    public List<WaveDataSO> waves; 

    [Header("Stage Info")]
    public string stageName;
    public string stageTime;
    public Sprite stageImage;
    public bool isLocked = true;
}