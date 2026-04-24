using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyManager : MonoBehaviour
{
    //Quan li tat ca enemy hien co trong scene
    public static EnemyManager Instance { get; private set; }

    public Transform PlayerTarget { get; private set; }
    private HashSet<EnemyController> aliveEnemies = new();
    public int aliveCount => aliveEnemies.Count;

    [Header("Debug")]
    public TMP_Text aliveEnemiesText;

    private void Update() {
        aliveEnemiesText.text = "alive enemies: " + aliveCount;
    }

    private void Awake() {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }    

        Instance = this;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) 
        {
            PlayerTarget = playerObj.transform;
        }
    }

    public void RegisterEnemy(EnemyController enemy)
    {
        if (enemy == null) return;

        aliveEnemies.Add(enemy);
        enemy.onDeath += HandleEnemyDeath;
    }

    public void UnregisterEnemy(EnemyController enemy)
    {
        if (enemy == null) return;

        enemy.onDeath -= HandleEnemyDeath;
        aliveEnemies.Remove(enemy);
    }

    void HandleEnemyDeath(EnemyController enemy)
    {
        //UnregisterEnemy(enemy);
    }

    public void ClearAllEnemies()
    {
        List<EnemyController> enemiesToKill = new List<EnemyController>(aliveEnemies);

        //Debug.Log(aliveCount);
        foreach(var enemy in enemiesToKill)
        {
            if (enemy == null) continue;
            
            enemy.onDeath -= HandleEnemyDeath;
            enemy.ForceKill();
        } 

    }

    public void ClearAllEnemiesByResetGame()
    {
        List<EnemyController> enemiesToKill = new List<EnemyController>(aliveEnemies);

        //Debug.Log(aliveCount);
        foreach(var enemy in enemiesToKill)
        {
            if (enemy == null) continue;
            
            enemy.onDeath -= HandleEnemyDeath;
            enemy.ResetForceKill();
        } 

    }

    public void StopAllEnemies()
    {
        //Debug.Log(aliveCount);
        foreach(var enemy in aliveEnemies)
        {
            if (enemy == null) continue;

            enemy.StopBeforeDeath();
        }
    }
}
