using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseMagicShooter : MonoBehaviour
{
    protected abstract BaseMagicDataSO BaseData { get; }

    protected MagicRuntime runtime;
    protected float lastShootTime;
    protected PlayerMagicInventory inventory;
    protected float cooldownVal;

    #region awake/enable/disable
    protected virtual void Awake()
    {
        inventory = FindObjectOfType<PlayerMagicInventory>();
    }

    protected virtual void OnEnable()
    {
        inventory.onMagicAdded += OnMagicAdded;
        inventory.onMagicLevelUp += OnMagicLevelUp;
        inventory.onInventoryReset += OnInventoryReset;
    }

    protected virtual void OnDisable()
    {
        inventory.onMagicAdded -= OnMagicAdded;
        inventory.onMagicLevelUp -= OnMagicLevelUp;
        inventory.onInventoryReset -= OnInventoryReset;
    }
    #endregion

    void Update()
    {
        //check dieu kien de magic duoc shoot
        if (!GameStateManager.Instance.IsPlaying()) return;

        if (runtime == null)
        {
            OnRuntimeMissing();
            return;
        }

        //logic cho phep ban dan
        UpdateLogic();
    }

    protected virtual void UpdateLogic()
    {
        var baseLevelData = runtime.GetLevelData<BaseMagicLevelSO>();
        if (baseLevelData == null) return;

        float gameSpeed = GameSpeedManager.Instance.Speed;
        if (gameSpeed == 0) gameSpeed = 0.00001f;

        cooldownVal = runtime.GetCooldown(baseLevelData.cooldown);

        CheckAttributeTag();

        float now = TimeManager.Instance.ElapsedTime;
        float finalCooldown = cooldownVal / gameSpeed;

        if (now - lastShootTime >= finalCooldown)
        {
            PerformShoot(baseLevelData);
            lastShootTime = now + ((BaseData.hasDurationCooldown) ? baseLevelData.duration : 0f);
        }
    }

    protected virtual void CheckAttributeTag() {}

    //cach ban dan
    protected abstract void PerformShoot(BaseMagicLevelSO levelData);

    protected virtual void OnRuntimeMissing() { } //de electric zone unactive

    #region Event Handlers
    protected virtual void OnMagicAdded(MagicRuntime rt)
    {
        if (rt.magicData != BaseData) return;
        runtime = rt;
        lastShootTime = 0f;
    }

    protected virtual void OnMagicLevelUp(MagicRuntime rt)
    {
        if (rt.magicData != BaseData) return;
        runtime = rt;
    }

    protected virtual void OnInventoryReset()
    {
        runtime = null;
        lastShootTime = 0f;
        StopAllCoroutines();
    }
    #endregion
}
