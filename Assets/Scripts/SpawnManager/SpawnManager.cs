using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] public StageDataSO stageData;
    [SerializeField] SpawnPosByCamera spawnPosByCamera;
    [SerializeField] private EnemyWaveScalingSO enemyWaveScaling;
    [SerializeField] private InfiniteMapManager mapManager;
    [SerializeField] private MapTransitionController mapTransition;
    
    [SerializeField] private bool useBossBar = true;

    HashSet<SpawnBlockDataSO> activeBlocks = new();
    HashSet<SpawnBlockDataSO> completedBlocks = new();
    HashSet<EnemyController> activeMustKillEnemies = new();

    public event Action<int> onChangeWave;
    public event Action onStageCompleted;

    private int inWaveIndex = 0;
    private int lastWaveIndex = 0;
    
    private bool isFinalWaveFinished = false;
    private bool isFinalWaveStarted = false;
    private bool isWaitingForClear = false;

    [SerializeField] int maxEnemyOnScene = 150;
    
    private int pendingBossEnemies = 0;
    private void Start() {
        stageData = SceneController.Instance.stageData;

        if (stageData != null) onChangeWave?.Invoke(1);
    }

    void Update()
    {        
        if (!GameStateManager.Instance.IsPlaying()) return;

        activeMustKillEnemies.RemoveWhere(e => e == null || !e.gameObject.activeSelf || e.GetComponent<EnemyHealth>().currentHP <= 0);

        if (activeMustKillEnemies.Count == 0 && pendingBossEnemies <= 0)
        {
            if (BossHealthBarUI.Instance != null && BossHealthBarUI.Instance.gameObject.activeSelf) 
            {
                BossHealthBarUI.Instance.ForceReset();
            }

            if (isWaitingForClear)
            {
                isWaitingForClear = false;
                TimeManager.Instance.ResumeDisplayTime();
            }
        }

        float displayTime = TimeManager.Instance.DisplayTime;

        foreach(var wave in stageData.waves)
        {
            float waveStartTime = wave.startTime.ToSeconds();
            float waveEndTime = wave.endTime.ToSeconds();

            if (!isWaitingForClear && 
                displayTime >= waveEndTime - 0.5f && 
                displayTime <= waveEndTime + 2f && 
                activeMustKillEnemies.Count > 0)
            {
                if (displayTime >= waveStartTime) 
                {
                    StartWaitForClear();
                    TimeManager.Instance.ForceSetDisplayTime(waveEndTime);
                }
            }

            if (displayTime < waveStartTime || displayTime > waveEndTime) continue;

            UpdateWaveIndex(wave);

            if (wave == stageData.waves[stageData.waves.Count - 1]) isFinalWaveStarted = true;

            if (!isWaitingForClear && displayTime >= waveEndTime - 0.5f && activeMustKillEnemies.Count > 0)
            {
                StartWaitForClear();
            }

            foreach(var block in wave.spawnBlocks)
            {
                if (isWaitingForClear && block.spawnMode == SpawnMode.TimeDuration) continue;

                float blockStartTime = block.startTime.ToSeconds();
                
                if (displayTime >= blockStartTime)
                {
                    if (!activeBlocks.Contains(block) && !completedBlocks.Contains(block))
                    {
                        if (block.spawnMode == SpawnMode.TimeDuration && displayTime > block.endTime.ToSeconds()) 
                            continue;

                        activeBlocks.Add(block);
                        StartCoroutine(SpawnRoutine(block, wave.waveIndex));
                    }
                }
            }
        }
        
        if (isFinalWaveStarted && activeBlocks.Count == 0 && activeMustKillEnemies.Count == 0 && !isWaitingForClear)
        {
             float lastWaveEnd = stageData.waves[stageData.waves.Count - 1].endTime.ToSeconds();
             if (displayTime >= lastWaveEnd)
             {
                 if (!isFinalWaveFinished) 
                 {
                     isFinalWaveFinished = true;
                     onStageCompleted?.Invoke();
                 }
             }
        }
    }

    void UpdateWaveIndex(WaveDataSO wave)
    {
        inWaveIndex = wave.waveIndex;
        if (inWaveIndex != lastWaveIndex)
        {
            lastWaveIndex = inWaveIndex;
            onChangeWave?.Invoke(wave.waveIndex);
            
            if (wave.mapData != null)
            {
                 if (inWaveIndex != 1) mapTransition.PlayTransition(() => {mapManager.SetMap(wave.mapData);});
                 else mapManager.SetMap(wave.mapData);
            }
        }
    }

    void StartWaitForClear()
    {
        if (isWaitingForClear) return;
        isWaitingForClear = true;
        TimeManager.Instance.PauseDisplayTime();
    }

    IEnumerator SpawnRoutine(SpawnBlockDataSO block, int waveIndex)
    {
        float endTime = block.endTime.ToSeconds();
        int totalSpawned = 0;

        bool isBossBlock = block.mustKillToWin && block.showOnBossBar;

        if (isBossBlock && useBossBar && BossHealthBarUI.Instance != null)
        {
            if (block.spawnMode == SpawnMode.FixedCount)
            {
                pendingBossEnemies += block.totalCountToSpawn;
            }

            float amountToAdd = 0f;

            if (block.bossBarMode == BossBarMode.EnemyCount)
            {
                amountToAdd = block.totalCountToSpawn;
            }
            else if (block.bossBarMode == BossBarMode.EnemyHealth)
            {
                SpawnableData spawnable = block.spawnData as SpawnableData;
                if (spawnable != null && spawnable.Prefab != null)
                {
                    var enemyHealth = spawnable.Prefab.GetComponent<EnemyHealth>();
                    if (enemyHealth != null)
                    {
                        float baseHP = enemyHealth.maxHP;
                        float scale = enemyWaveScaling.GetHpScale(waveIndex);
                        amountToAdd = (baseHP * scale) * block.totalCountToSpawn;
                    }
                }
            }

            BossHealthBarUI.Instance.AddWaveTotal(amountToAdd);
        }

        while (GameStateManager.Instance.IsPlaying())
        {
            if (isWaitingForClear && block.spawnMode == SpawnMode.TimeDuration) 
            {
                yield return null; 
                continue;
            }

            bool shouldBreak = false;

            if (block.spawnMode == SpawnMode.TimeDuration)
            {
                if (TimeManager.Instance.DisplayTime > endTime) shouldBreak = true;
            }
            else if (block.spawnMode == SpawnMode.FixedCount)
            {
                if (totalSpawned >= block.totalCountToSpawn) shouldBreak = true;
            }

            if (shouldBreak) break;

            while (Mathf.Approximately(GameSpeedManager.Instance.Speed, 0f)) yield return null; 

            int countToSpawn = UnityEngine.Random.Range(block.spawnCountRange.x, block.spawnCountRange.y + 1);

            if (block.spawnMode == SpawnMode.FixedCount)
            {
                int remaining = block.totalCountToSpawn - totalSpawned;
                countToSpawn = Mathf.Min(countToSpawn, remaining);
            }

            if (countToSpawn > 0)
            {
                int actualSpawned = SpawnBatch(block, waveIndex, countToSpawn);

                if (isBossBlock && block.spawnMode == SpawnMode.FixedCount)
                {
                    pendingBossEnemies -= actualSpawned;
                    if (pendingBossEnemies < 0) pendingBossEnemies = 0;
                }

                totalSpawned += actualSpawned;
            }
            
            float delay = UnityEngine.Random.Range(block.spawnIntervalRange.x, block.spawnIntervalRange.y);
            float adjustedDelay = delay;
            if (GameSpeedManager.Instance.Speed > 0) adjustedDelay /= GameSpeedManager.Instance.Speed;

            yield return new WaitForSeconds(adjustedDelay);
        }

        if (isBossBlock && block.spawnMode == SpawnMode.FixedCount)
        {
            int remainingUnspawned = block.totalCountToSpawn - totalSpawned;
            if (remainingUnspawned > 0)
            {
                 pendingBossEnemies -= remainingUnspawned;
                 if (pendingBossEnemies < 0) pendingBossEnemies = 0;
            }
        }
        
        activeBlocks.Remove(block);
        completedBlocks.Add(block);
    }

    int SpawnBatch(SpawnBlockDataSO block, int waveIndex, int count)
    {
        SpawnableData spawnable = block.spawnData as SpawnableData;
        if (spawnable == null) return 0;

        int successfullySpawnedCount = 0;

        for (int i = 0; i < count; i++)
        {
            if (EnemyManager.Instance.aliveCount >= maxEnemyOnScene)
            {
                bool isPriority = block.mustSpawn;
                if (!isPriority)
                {
                    break;
                }
            }

            Vector2 pos = spawnPosByCamera.GetSpawnPosByCameraEdge(2.5f);
            EnemyController enemy = EnemyFactory.Spawn(spawnable.Prefab, pos, waveIndex, enemyWaveScaling);
            
            if (enemy != null)
            {
                successfullySpawnedCount++;

                if (block.mustKillToWin)
                {
                    activeMustKillEnemies.Add(enemy);
                    enemy.enemyDataSO.canForceKill = false;
                    
                    if (block.showOnBossBar && BossHealthBarUI.Instance != null && useBossBar)
                    {
                        BossHealthBarUI.Instance.RegisterEnemy(enemy, block.bossBarMode);
                    }
                }
            }
        }
        return successfullySpawnedCount;
    }

    public void ResetStage()
    {
        StopAllCoroutines();
        activeBlocks.Clear();
        completedBlocks.Clear();
        activeMustKillEnemies.Clear();
        isWaitingForClear = false;

        pendingBossEnemies = 0;
        
        isFinalWaveFinished = false;
        isFinalWaveStarted = false;
        inWaveIndex = 0;
        lastWaveIndex = 0;

        TimeManager.Instance.ResetTime();
        if (BossHealthBarUI.Instance != null) BossHealthBarUI.Instance.ForceReset();
        
        onChangeWave?.Invoke(1);
        if (stageData.waves.Count > 0 && stageData.waves[0].mapData != null)
            mapManager.SetMap(stageData.waves[0].mapData);
    }
}