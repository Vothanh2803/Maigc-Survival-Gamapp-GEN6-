using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ElectricZoneShooter : BaseMagicShooter
{
    [SerializeField] private ElectricZoneDataSO data;
    [SerializeField] private Transform parent;

    private GameObject electricZoneObj;
    private ElectricZoneBullet bullet;
    private BaseMagicLevelSO currentLevel;

    protected override BaseMagicDataSO BaseData => data;

    protected override void UpdateLogic()
    {
        if (electricZoneObj == null)
        {
            CreateZone();
        }
        
        ApplyLevelData();
    }

    protected override void OnRuntimeMissing()
    {
        DisableZone();
    }
    
    protected override void OnInventoryReset()
    {
        base.OnInventoryReset();
        if (electricZoneObj != null)
        {
            Destroy(electricZoneObj);
            electricZoneObj = null;
            bullet = null;
        }
    }
    void CreateZone()
    {
        var levelData = runtime.GetLevelData<ElectricZoneLevelSO>();
        electricZoneObj = Instantiate(levelData.bulletPrefab, transform.position, Quaternion.identity, parent);
        bullet = electricZoneObj.GetComponent<ElectricZoneBullet>();
    }

    void ApplyLevelData()
    {
        if (bullet == null || runtime == null) return;
        var levelData = runtime.GetLevelData<ElectricZoneLevelSO>();
        
        if (levelData != currentLevel)
        {
            currentLevel = levelData;
            
            bullet.Init(levelData, runtime);
            electricZoneObj.SetActive(true);
        }
        
    }

    void DisableZone()
    {
        if (electricZoneObj != null) electricZoneObj.SetActive(false);
    }

    protected override void PerformShoot(BaseMagicLevelSO levelData) { }
}