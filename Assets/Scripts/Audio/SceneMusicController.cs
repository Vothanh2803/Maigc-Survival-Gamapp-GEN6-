using UnityEngine;

public class SceneMusicController : MonoBehaviour
{
    public enum MusicMode
    {
        PlayNewTrack,
        StopMusic,
        KeepPreviousTrack
    }

    [Header("Settings")]
    [SerializeField] private MusicMode mode = MusicMode.PlayNewTrack;
    [SerializeField] private AudioClip sceneMusic;
    [SerializeField] private bool loopMusic = true;
    [SerializeField] private bool restartOnLoad = false;

    private void Start()
    {
        if (MusicManager.Instance == null) return;

        switch (mode)
        {
            case MusicMode.PlayNewTrack:
                MusicManager.Instance.PlayMusic(sceneMusic, loopMusic, restartOnLoad);
                break;

            case MusicMode.StopMusic:
                MusicManager.Instance.StopMusic();
                break;

            case MusicMode.KeepPreviousTrack:
                break;
        }
    }
}