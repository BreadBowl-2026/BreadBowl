using UnityEngine;

public class Bag_Sound_Player : MonoBehaviour
{
    [SerializeField] private AudioSource bagAudioSource;

    [Header("Collision")]
    [SerializeField] private AudioClip[] collisionSounds;
    private AudioClip randomCollisionSound;
    [SerializeField] private float minImpactVelocity = 0.5f;
    
    
    void OnEnable()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found.");
            return;
        }
        AudioManager.Instance.RegisterSfxSource(bagAudioSource);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(bagAudioSource);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (AudioManager.Instance == null)
            return;

        float impactVelocity = collision.relativeVelocity.magnitude;

        // not fast enough to make a sound
        if (impactVelocity < minImpactVelocity)
            return;

        randomCollisionSound = collisionSounds[Random.Range(0, collisionSounds.Length)];
        AudioManager.Instance?.PlaySfxRandomPitch(randomCollisionSound, bagAudioSource);
    }
}
