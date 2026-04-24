using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMagicInventory : MonoBehaviour
{
    private Dictionary<BaseMagicDataSO, MagicRuntime> runtimes = new();

    [Header("Starting Magic")]
    [SerializeField] private List<BaseMagicDataSO> startingMagics;

    private PlayerStats playerStats;

    public event Action<MagicRuntime> onMagicAdded;
    public event Action<MagicRuntime> onMagicLevelUp;

    public event Action<BaseMagicDataSO, int> onMagicLevelChanged;
    public event Action onInventoryReset;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        InitStartingMagics();
    }

    void InitStartingMagics()
    {
        foreach (var magic in startingMagics)
        {
            AddMagic(magic);
        }
    }

    public bool HasMagic(BaseMagicDataSO magic)
    {
        return runtimes.ContainsKey(magic);
    }

    public MagicRuntime GetRuntime(BaseMagicDataSO magic)
    {
        return runtimes.TryGetValue(magic, out var runtime) ? runtime : null;
    }

    public void LearnOrUpgrade(BaseMagicDataSO magic)
    {
        if (!runtimes.ContainsKey(magic))
        {
            AddMagic(magic);
        }
        else
        {
            var runtime = runtimes[magic];
            runtime.LevelUp();

            onMagicLevelUp?.Invoke(runtime);
            onMagicLevelChanged?.Invoke(magic, runtime.level);
        }
    }

    void AddMagic(BaseMagicDataSO magic)
    {
        var runtime = new MagicRuntime(magic, playerStats);
        runtimes.Add(magic, runtime);

        runtime.ApplyCurrentLevel();

        onMagicAdded?.Invoke(runtime);
        onMagicLevelChanged?.Invoke(magic, runtime.level);
    }


    public int GetMagicLevel(BaseMagicDataSO magic)
    {
        if (!runtimes.TryGetValue(magic, out var runtime))
            return 0;

        return runtime.level;
    }

    public void ResetInventory()
    {
        runtimes.Clear();
        
        onInventoryReset?.Invoke();

        if (startingMagics != null)
        {
            foreach (var magic in startingMagics)
            {
                AddMagic(magic);
            }
        }
    }
}
