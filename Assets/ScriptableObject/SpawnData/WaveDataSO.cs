using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "WaveData", menuName = "Stage/Wave", order = 0)]
public class WaveDataSO : ScriptableObject {
    public int waveIndex;
    public MinuteSecondTime startTime;
    public MinuteSecondTime endTime;

    [Header("Map")]
    public MapDataSO mapData;

    [Header("Spawn")]
    public List<SpawnBlockDataSO> spawnBlocks;
}