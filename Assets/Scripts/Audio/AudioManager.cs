using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Main Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource doughSource;

    private Dictionary<AudioSource, float> sfxSources = new();
    private HashSet<AudioSource> continuousSfxSources = new();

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
    [SerializeField] private string mainMenuScene = "MainMenu";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        AudioManager prefab = Resources.Load<AudioManager>("AudioManager");

        if (prefab == null)
        {
            Debug.LogError("AudioManager prefab not found in a Resources folder.");
            return;
        }

        Instantiate(prefab);
    }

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

    private void OnEnable()
    {
        // Subscribe to scene loaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Unsubscribe from scene loaded event
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }


    // --------------------------------------------------------------------------------
    // Master Volume
    // --------------------------------------------------------------------------------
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


    // --------------------------------------------------------------------------------
    // Music Volume
    // --------------------------------------------------------------------------------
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
        if (musicSource != null)
            musicSource.volume = musicMuted ? 0f : musicVolume;
    }

    public void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (musicSource == null)
            return;

        AudioClip next = clip != null 
            ? clip 
            : defaultMusic;

        if (musicSource.isPlaying && musicSource.clip == next)
            return; // Already playing the requested music, don't restart it

        musicSource.clip = next;
        musicSource.volume = volume;
        musicSource.Play();
    }


    // --------------------------------------------------------------------------------
    // SFX Volume
    // --------------------------------------------------------------------------------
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
        if (sfxSource != null)
        {
            sfxSource.volume = sfxMuted ? 0f : sfxVolume;

            if (sfxSources != null)
            {
                foreach (var entry in sfxSources)
                {
                    if (entry.Key != null)
                    {
                        entry.Key.volume = sfxMuted ? 0f : (sfxVolume * entry.Value);
                    }
                }
            }
        }
    }

    // For individual SFX sources 
    public void RegisterSfxSource(AudioSource source, float sourceVolume = 1f)
    {
        if (source != null && !sfxSources.ContainsKey(source))
        {
            sfxSources.Add(source, sourceVolume);
            source.volume = sfxMuted ? 0f : sfxVolume * sourceVolume;
        }
    }

    public void UnregisterSfxSource(AudioSource source)
    {
        if (source != null && sfxSources.ContainsKey(source))
        {
            sfxSources.Remove(source);
        }
    }

    public void PlaySfx(AudioClip clip)
    {
        PlaySfx(clip, sfxSource);
    }        

    public void PlaySfx(
        AudioClip clip,
        AudioSource source,
        float volumeMultiplier = 1f,
        float pitch = 1f)
    {            
        if (clip == null)
        {
            Debug.LogError("No sfx clip assigned.");
            return;
        }
        if (source == null) // try to use default sfxSource
        {
            if (sfxSource == null)
            {
                Debug.LogError("No AudioSource provided and no default sfxSource available.");
                return;
            }
            Debug.LogWarning("No AudioSource provided. Using default sfxSource.");
            source = sfxSource;
            volumeMultiplier = 1f; // Reset to 1 for default
            pitch = 1f; // Reset to 1 for default
        }

        if (!sfxMuted)
        {
            source.pitch = pitch;
            source.PlayOneShot(clip, volumeMultiplier);
        }
    }

    // random pitch needs their own audio source to not mess up default sfxSource's pitch
    public void PlaySfxRandomPitch(
        AudioClip clip,
        AudioSource source,
        float volumeMultiplier = 1f)
    {
        if (clip == null || source == null)
        {
            Debug.LogError("No sfx clip / source assigned.");
            return;
        }

        if (!sfxMuted)
        {
            source.pitch = Random.Range(pitchRange.x, pitchRange.y);
            source.PlayOneShot(clip, volumeMultiplier);
        }
    }

    public void PlayContinuousSfx(AudioClip clip)
    {
        PlayContinuousSfx(clip, sfxSource);
    }

    public void PlayContinuousSfx(
        AudioClip clip,
        AudioSource source,
        float volumeMultiplier = 1f,
        float pitch = 1f)
    {
        if (clip == null)
        {
            Debug.LogError("No sfx clip assigned.");
            return;
        }
        if (source == null) // try to use default sfxSource
        {
            if (sfxSource == null)
            {
                Debug.LogError("No AudioSource provided and no default sfxSource available.");
                return;
            }
            Debug.LogWarning("No AudioSource provided. Using default sfxSource.");
            source = sfxSource;
            volumeMultiplier = 1f; // Reset to 1 for default 
            pitch = 1f; // Reset to 1 for default 
        }
        
        source.clip = clip;
        source.volume *= volumeMultiplier;
        source.pitch = pitch;
        source.loop = true;
        source.Play();        
        continuousSfxSources.Add(source);
    }

    public void StopContinuousSfx()
    {
        StopContinuousSfx(sfxSource);
    }

    public void StopContinuousSfx(AudioSource source)
    {
        if (source == null)
        {
            if (sfxSource == null)
            {
                Debug.LogError("No AudioSource provided and no default sfxSource available.");
                return;
            }
            Debug.LogWarning("No AudioSource provided. Using default sfxSource.");
            source = sfxSource;
        }

        source.Stop();
        source.clip = null;        
        source.loop = false;
        continuousSfxSources.Remove(source);
    }


    // --------------------------------------------------------------------------------
    // Dough Volume
    // --------------------------------------------------------------------------------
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
        if (doughSource != null)
            doughSource.volume = doughMuted ? 0f : doughVolume;
    }


    // --------------------------------------------------------------------------------
    // Scene Detection Music
    // --------------------------------------------------------------------------------
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuScene)
        {
            PlayMusic(defaultMusic);
        }
    }


    // --------------------------------------------------------------------------------
    // Pause / Resume
    // --------------------------------------------------------------------------------
    public void Pause()
    {
        PauseContinuousSfxSources();
        SetMusicMuted(false);
    }

    private void PauseContinuousSfxSources()
    {
        foreach (AudioSource source in continuousSfxSources)
        {
            if (source != null && source.isPlaying)
            {
                source.Pause();
            }
        }
    }

    public void Resume()
    {
        ResumeContinuousSfxSources();
        SetMusicMuted(true);
    }

    public void ResumeContinuousSfxSources()
    {
        foreach (AudioSource source in continuousSfxSources)
        {
            if (source != null && !source.isPlaying)
            {
                source.UnPause();
            }
        }
    }
}
