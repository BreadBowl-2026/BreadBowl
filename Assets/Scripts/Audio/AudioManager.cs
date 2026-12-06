using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource doughSource;

    [Header("Volume")]
    [field: SerializeField, Range(0f, 1f)] 
    public float masterVolume { get; private set; } = 1f;

    [field: SerializeField, Range(0f, 1f)] 
    public float musicVolume { get; private set; } = 0.2f;

    [field: SerializeField, Range(0f, 1f)] 
    public float sfxVolume { get; private set; } = 1f;

    [field: SerializeField, Range(0f, 1f)] 
    public float doughVolume { get; private set; } = 1f;

    [Header("Mute States")]
    [field: SerializeField] public bool masterMuted { get; private set; } = false;
    [field: SerializeField] public bool musicMuted { get; private set; } = false;
    [field: SerializeField] public bool sfxMuted { get; private set; } = false;
    [field: SerializeField] public bool doughMuted { get; private set; } = false;

    [Header("Randomness")]
    [SerializeField] private Vector2 pitchRange = new Vector2(0.8f, 1.2f);

    [Header("Music")]
    [SerializeField] private AudioClip defaultMusic;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        ApplyMasterVolume();
        ApplyMusicVolume();
        ApplySfxVolume();
        ApplyDoughVolume();
    }

    // -------------------------
    // Master Volume
    // -------------------------
    public void SetMasterVolume(float value)
    {
        masterVolume = value;
        ApplyMasterVolume();
    }

    public void SetMasterMuted(bool muted)
    {
        masterMuted = !muted;
        ApplyMasterVolume();
    }

    private void ApplyMasterVolume()
    {
        AudioListener.volume = masterMuted ? 0f : masterVolume;
    }

    // -------------------------
    // Music Volume
    // -------------------------
    public void SetMusicVolume(float value)
    {
        musicVolume = value;
        ApplyMusicVolume();
    }

    public void SetMusicMuted(bool muted)
    {
        musicMuted = !muted;
        ApplyMusicVolume();
    }

    private void ApplyMusicVolume()
    {
        musicSource.volume = musicMuted ? 0f : musicVolume;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource != null && !musicMuted)
        {
            if (clip != null)
            {
                musicSource.clip = clip;
            }
            else
            {
                musicSource.clip = defaultMusic;
            }
            musicSource.Play();
        }
    }

    // -------------------------
    // SFX Volume
    // -------------------------
    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
        ApplySfxVolume();
    }

    public void SetSFXMuted(bool muted)
    {
        sfxMuted = !muted;
        ApplySfxVolume();
    }

    private void ApplySfxVolume()
    {
        sfxSource.volume = sfxMuted ? 0f : sfxVolume;
    }

    public bool IsSFXMuted()
    {
        return masterMuted || sfxMuted;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null && !IsSFXMuted())
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlaySFXWithRandomPitch(AudioClip clip)
    {
        if (sfxSource != null && clip != null && !IsSFXMuted())
        {
            float randomPitch = Random.Range(pitchRange.x, pitchRange.y);
            sfxSource.pitch = randomPitch;
            sfxSource.PlayOneShot(clip);
            sfxSource.pitch = 1f; // Reset pitch after playing
        }
    }

    public void PlaySFXPitchVolume(AudioClip clip, float pitch, float volume)
    {
        if (sfxSource != null && clip != null && !IsSFXMuted())
        {
            sfxSource.pitch = pitch;
            sfxSource.volume = volume;
            Debug.Log($"Playing SFX: {clip.name} with pitch: {sfxSource.pitch} and volume: {sfxSource.volume}");
            sfxSource.PlayOneShot(clip, volume);
            sfxSource.pitch = 1f; // Reset pitch after playing
            sfxSource.volume = sfxVolume; // Reset volume after playing
        }
    }

    public void PlayContinuousSound(AudioClip clip)
    {
        if (sfxSource != null && clip != null && !IsSFXMuted())
        {
            sfxSource.clip = clip;
            sfxSource.loop = true;
            sfxSource.Play();
        }
    }

    public void StopContinuousSound()
    {
        if (sfxSource != null) 
        {
            sfxSource.Stop();
            sfxSource.loop = false;
            sfxSource.clip = null;
        }
    }

    // -------------------------
    // Kneading Volume
    // -------------------------
    public void SetDoughVolume(float value)
    {
        doughVolume = value;
        ApplyDoughVolume();
    }

    public void SetDoughMuted(bool muted)
    {
        doughMuted = !muted;
        ApplyDoughVolume();
    }

    private void ApplyDoughVolume()
    {
        doughSource.volume = doughMuted ? 0f : doughVolume;
    }
    
}
