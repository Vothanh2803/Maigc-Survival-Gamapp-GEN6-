using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource audioSourcePrefab;
    private Queue<AudioSource> pool = new();
    [SerializeField] private Transform parent;

    private void Awake()
    {
        Instance = this;
    }
    public void Play(SoundDataSO data, Vector2 position, float? customPitch = null)
    {
        if (data == null || data.clips.Length == 0) return;
        AudioSource source = GetSource();

        source.transform.position = position;

        source.clip = data.clips[Random.Range(0, data.clips.Length)];
        source.volume = data.volume * Random.Range(data.volumeRandomRange.x, data.volumeRandomRange.y);

        if (customPitch.HasValue)
        {
            source.pitch = customPitch.Value;
        }
        else
        {
            source.pitch = Random.Range(data.pitchRandomRange.x, data.pitchRandomRange.y);
        }
        source.priority = data.priority;
        
        source.Play();
        StartCoroutine(ReleaseAfterPlay(source));
    }
    AudioSource GetSource()
    {
        if (pool.Count > 0) {
            AudioSource sound = pool.Dequeue();
            sound.gameObject.SetActive(true);
            return sound;
        }
        return Instantiate(audioSourcePrefab, parent);
    }
    IEnumerator ReleaseAfterPlay(AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);
        source.gameObject.SetActive(false);

        pool.Enqueue(source);
    }
}