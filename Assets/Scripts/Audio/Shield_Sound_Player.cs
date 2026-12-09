using UnityEngine;

public class Shield_Sound_Player : MonoBehaviour
{
    [SerializeField] private AudioSource shieldAudioSource;

    [Header("Sound clips")]
    [SerializeField] private AudioClip smallCollisionSound;
    [SerializeField] private AudioClip bigCollisionSound;

    [Header("Impact Velocity ranges")]
    [SerializeField] private Vector2 smallImpactVelocityRange = new Vector2(1f, 7f);
    [SerializeField] private Vector2 bigImpactVelocityRange = new Vector2(7f, 14f);
    private float impactVelocity;
    private float impactVolume;


    void OnEnable()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found.");
            return;
        }
        AudioManager.Instance.RegisterSfxSource(shieldAudioSource);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(shieldAudioSource);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (AudioManager.Instance == null)
            return;

        impactVelocity = collision.relativeVelocity.magnitude;

        // too small impact, don't play any sound
        if (impactVelocity < smallImpactVelocityRange.x)
        {
            return;
        }

        // small impact, play small collision sound
        if (impactVelocity < bigImpactVelocityRange.x)
        {
            impactVolume = Mathf.InverseLerp(
                smallImpactVelocityRange.x,
                smallImpactVelocityRange.y,
                impactVelocity);

            AudioManager.Instance.PlaySfxRandomPitch(
                smallCollisionSound,
                shieldAudioSource
                );
            return;
        }

        // big impact, play big collision sound
        impactVolume = Mathf.InverseLerp(bigImpactVelocityRange.x, bigImpactVelocityRange.y, impactVelocity);
        AudioManager.Instance.PlaySfxRandomPitch(
            bigCollisionSound,
            shieldAudioSource
            );
    }
}
