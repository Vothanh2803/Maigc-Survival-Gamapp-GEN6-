using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public float ElapsedTime { get; private set; } 
    public float DisplayTime { get; private set; } 

    private bool isDisplayTimePaused = false;

    void Awake()
    {
        if (Instance != null) 
        { 
            Destroy(gameObject); 
            return; 
        }
        Instance = this;
    }

    void Update()
    {
        if (!GameStateManager.Instance.IsPlaying()) return;

        float delta = Time.deltaTime * GameSpeedManager.Instance.Speed;

        ElapsedTime += delta;

        if (!isDisplayTimePaused)
        {
            DisplayTime += delta;
        }
    }

    public void PauseDisplayTime() => isDisplayTimePaused = true;
    public void ResumeDisplayTime() => isDisplayTimePaused = false;
    
    public void ForceSetDisplayTime(float time)
    {
        DisplayTime = time;
    }

    public void ResetTime()
    {
        ElapsedTime = 0f;
        DisplayTime = 0f;
        isDisplayTimePaused = false;
    }
}