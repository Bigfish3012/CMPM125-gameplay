using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip track1;
    [SerializeField] private AudioClip track2;
    // music from https://www.newgrounds.com/audio/listen/1483232 and https://www.newgrounds.com/audio/listen/1479141
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource != null && musicSource.clip == null && track1 != null)
        {
            PlayClip(track1);
        }
    }

    public static MusicManager Instance => instance;

    public void PlayTrack1()
    {
        PlayClip(track1);
    }

    public void PlayTrack2()
    {
        PlayClip(track2);
    }

    public void SetVolume(float v)
    {
        if (musicSource != null)
        {
            musicSource.volume = v;
        }
    }

    public float GetVolume()
    {
        return musicSource != null ? musicSource.volume : 0f;
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
}
