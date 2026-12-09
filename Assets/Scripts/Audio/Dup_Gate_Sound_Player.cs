using UnityEngine;

public class Dup_Gate_Sound_Player : MonoBehaviour
{
    [SerializeField] private AudioSource gateAudioSource;

    [Header("Collision")]
    [SerializeField] private AudioClip collisionSound;
    [SerializeField] private float collisionVolumeMultiplier = 1.5f;


    void OnEnable()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found.");
            return;
        }
        AudioManager.Instance.RegisterSfxSource(gateAudioSource);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(gateAudioSource);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (AudioManager.Instance == null)
            return;

        if (other.CompareTag("BowlingBall"))
        {
            AudioManager.Instance?.PlaySfxRandomPitch(
                collisionSound,
                gateAudioSource,
                collisionVolumeMultiplier);
        }
    }
}

