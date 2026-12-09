using UnityEngine;

public class Baker_Vision_Sound_Player : MonoBehaviour
{
    [SerializeField] private AudioSource bakerVisionAudioSource;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private float buttonSoundVolume = 1.0f;

    
    void OnEnable()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found.");
            return;
        }
        AudioManager.Instance.RegisterSfxSource(bakerVisionAudioSource);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(bakerVisionAudioSource);
        }
    }


    public void PlayButtonSound()
    {
        if (buttonSound == null)
        {
            Debug.Log("No button sound assigned.");
            return;
        }

        if (AudioManager.Instance == null)
        {
            Debug.Log("AudioManager instance not found.");
            return;
        }

        AudioManager.Instance.PlaySfx(buttonSound, bakerVisionAudioSource, buttonSoundVolume);
    }
}
