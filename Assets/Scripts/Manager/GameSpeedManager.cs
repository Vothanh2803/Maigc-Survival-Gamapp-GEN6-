using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class GameSpeedManager : MonoBehaviour
{
    public static GameSpeedManager Instance { get; private set; }

    public float Speed { get; private set; } = 1f;
    public event Action<float> onSpeedChanged;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetSpeed(float newSpeed)
    {
        if (Mathf.Approximately(Speed, newSpeed)) return;

        Speed = newSpeed;
        onSpeedChanged?.Invoke(Speed);
    }
}
