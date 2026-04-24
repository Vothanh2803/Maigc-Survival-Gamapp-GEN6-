using UnityEngine;

public class ExpAudioManager : MonoBehaviour
{
    public static ExpAudioManager Instance;

    [Header("Pitch Settings")]
    public float pitchStep = 0.05f;
    public float maxPitch = 1.8f;
    public float resetTime = 0.8f;

    [Header("Random Settings")]
    public float pitchVariance = 0.1f; 

    private float currentPitch = 1.0f;
    private float lastCollectTime;

    void Awake() => Instance = this;

    public void PlayCollectSound(SoundDataSO expSoundData, Vector2 position)
    {
        if (Time.time - lastCollectTime > resetTime)
        {
            currentPitch = 1.0f;
        }

        if (SoundManager.Instance != null && expSoundData != null)
        {
            float randomOffset = Random.Range(-pitchVariance, pitchVariance);
            float finalPitchToPlay = currentPitch + randomOffset;

            finalPitchToPlay = Mathf.Max(0.5f, finalPitchToPlay);

            SoundManager.Instance.Play(expSoundData, position, finalPitchToPlay);
        }

        currentPitch = Mathf.Min(currentPitch + pitchStep, maxPitch);
        
        lastCollectTime = Time.time;
    }
}