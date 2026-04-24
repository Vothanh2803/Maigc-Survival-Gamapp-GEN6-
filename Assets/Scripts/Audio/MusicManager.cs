using UnityEngine;
using DG.Tweening;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Settings")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float crossFadeDuration = 1.0f;
    [Range(0f, 1f)] [SerializeField] private float masterVolume = 0.5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (musicSource == null) musicSource = GetComponent<AudioSource>();
            if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();

            musicSource.playOnAwake = false;
            musicSource.volume = masterVolume;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (!DOTween.IsTweening(musicSource))
        {
            musicSource.volume = masterVolume;
        }
    }

    public void PlayMusic(AudioClip newClip, bool shouldLoop = true, bool forceRestart = false)
    {
        musicSource.DOKill();

        if (newClip == null)
        {
            musicSource.Stop();
            return;
        }

        if (!forceRestart && musicSource.clip == newClip && musicSource.isPlaying)
        {
            musicSource.DOFade(masterVolume, crossFadeDuration);
            return;
        }

        if (!musicSource.isPlaying || musicSource.volume <= 0.05f)
        {
            musicSource.volume = 0;
            StartPlayNewClip(newClip, shouldLoop);
        }
        else
        {
            musicSource.DOFade(0, crossFadeDuration * 0.5f).OnComplete(() =>
            {
                StartPlayNewClip(newClip, shouldLoop);
            });
        }
    }

    private void StartPlayNewClip(AudioClip clip, bool shouldLoop)
    {
        musicSource.clip = clip;
        musicSource.loop = shouldLoop;
        musicSource.time = 0f;
        musicSource.Play();

        musicSource.DOKill();
        musicSource.DOFade(masterVolume, crossFadeDuration);
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.DOFade(0, crossFadeDuration).OnComplete(() =>
            {
                musicSource.Stop();
                musicSource.clip = null;
            });
        }
    }
}