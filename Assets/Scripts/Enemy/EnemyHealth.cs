using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHP;
    public float currentHP;

    public event Action<float> onHealthChanged; // current, max

    public void Init(float dataHP)
    {
        maxHP = dataHP;
        currentHP = dataHP;
        onHealthChanged?.Invoke(currentHP);
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        onHealthChanged?.Invoke(currentHP);
    }

    
}
