using UnityEngine;

namespace BreadBowl.Bowling
{
    public class Loaf_Sound_Player : MonoBehaviour
    {
        [SerializeField] private AudioSource loafAudioSource;

        [Header("Collision")]
        [SerializeField] private AudioClip[] collisionSounds;
        [SerializeField] private float minImpactVelocity = 0.5f;

        private void OnEnable()
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogError("AudioManager instance not found.");
                return;
            }

            AudioManager.Instance.RegisterSfxSource(loafAudioSource);
        }

        private void OnDisable()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.UnregisterSfxSource(loafAudioSource);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (AudioManager.Instance == null || collisionSounds.Length == 0)
            {
                return;
            }

            if (collision.relativeVelocity.magnitude < minImpactVelocity)
            {
                return;
            }

            AudioClip clip = collisionSounds[Random.Range(0, collisionSounds.Length)];
            AudioManager.Instance.PlaySfxRandomPitch(clip, loafAudioSource);
        }
    }
}