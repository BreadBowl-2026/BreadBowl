using UnityEngine;

public class Bucket_Sound_Player : MonoBehaviour
{
    [SerializeField] private AudioSource bucketAudioSource;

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
        AudioManager.Instance.RegisterSfxSource(bucketAudioSource);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(bucketAudioSource);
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
        AudioManager.Instance?.PlaySfxRandomPitch(randomCollisionSound, bucketAudioSource);
    }
}
