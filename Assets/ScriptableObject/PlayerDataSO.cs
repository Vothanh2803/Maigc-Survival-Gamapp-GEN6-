using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewPlayerData", menuName = "Player/Player Data", order = 0)]
public class PlayerDataSO : ScriptableObject
{
    [Header("Base Stats")]
    public float baseMaxHP;
    public float baseSpeed;

    [Header("Survivability")]
    public float hpRegenPerSecond;
    public float invincibleTimeAfterHit;

    [Header("Progression")]
    public float pickupRange;
    public float expGainMultiplier;

    [Header("Starting Magic")]
    public List<BaseMagicDataSO> startingMagics;

    [Header("Visual")]
    public Sprite characterSprite;
    public RuntimeAnimatorController animator;

    [Header("Sound")]
    public SoundDataSO levelUpSound;
}
