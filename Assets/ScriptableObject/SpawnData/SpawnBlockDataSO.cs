using UnityEngine;

[CreateAssetMenu(fileName = "SpawnBlockDataSO", menuName = "Stage/Spawn Block", order = 0)]
public class SpawnBlockDataSO : ScriptableObject {
    public string Description;
    
    [Header("Timing")]
    public MinuteSecondTime startTime;
    public MinuteSecondTime endTime; 

    [Header("Spawn Settings")]
    public BaseEnemyDataSO spawnData;
    
    public SpawnMode spawnMode = SpawnMode.TimeDuration;
    public int totalCountToSpawn; 

    public Vector2Int spawnCountRange; 
    public Vector2 spawnIntervalRange;
    public bool mustSpawn = true;

    [Header("Win Condition")]
    public bool mustKillToWin = false;
    public bool showOnBossBar = true;
    public BossBarMode bossBarMode = BossBarMode.EnemyCount;
}