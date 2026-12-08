using UnityEngine;

public class Oven_Sound_Player : MonoBehaviour
{
    [SerializeField] BreadBaker breadBaker;

    [Header("Audio Source")]
    [SerializeField] private AudioSource ovenAudioSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip ovenTickingSound;
    [SerializeField] private float ovenTickingVolume = 0.8f;
    [SerializeField] private AudioClip ovenDingSound;
    [SerializeField] private float ovenDingVolume = 0.8f;


    void OnEnable()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found.");
            return;
        }
        if (breadBaker == null)
        {
            Debug.LogError("BreadBaker component not found.");
            return;
        }

        AudioManager.Instance.RegisterSfxSource(ovenAudioSource);
        breadBaker.Started += PlayOvenTickingSound;
        breadBaker.Finished += PlayOvenDingSound;
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(ovenAudioSource);
        }
        if (breadBaker != null)
        {
            breadBaker.Started -= PlayOvenTickingSound;
            breadBaker.Finished -= PlayOvenDingSound;
        }
    }


    void PlayOvenTickingSound()
    {
        AudioManager.Instance?.PlayContinuousSfx(
            ovenTickingSound, 
            ovenAudioSource,
            ovenTickingVolume);
    }

    void PlayOvenDingSound()
    {
        AudioManager.Instance?.StopContinuousSfx(ovenAudioSource);

        AudioManager.Instance?.PlaySfx(
            ovenDingSound, 
            ovenAudioSource,
            ovenDingVolume);
    }
}
