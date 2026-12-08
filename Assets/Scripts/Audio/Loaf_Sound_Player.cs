using UnityEngine;

namespace BreadBowl.Bowling
{ 
    public class Loaf_Sound_Player : MonoBehaviour
    {
        [SerializeField] private BreadLauncher breadLauncher;

        [SerializeField] private AudioSource loafAudioSource;

        [Header("Launch")]
        [SerializeField] private AudioClip launchSound;

        [Header("Collision")]
        [SerializeField] private AudioClip collisionSound;
        [SerializeField] private float minImpactVelocity = 1f;
        [SerializeField] private float minSoundInterval = 0.2f;

        private float lastSoundTime;


        void Awake()
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogError("AudioManager instance not found.");
            }

            loafAudioSource = GetComponent<AudioSource>();
            if (loafAudioSource == null)
            {
                Debug.LogWarning("No AudioSource found on loaf.");
            }
        }

        void OnEnable()
        {
            if (breadLauncher == null)
            {
                Debug.LogError("BreadLauncher reference is not assigned.");
                return;
            }

            breadLauncher.Launched += PlayLaunchSound;
        }

        void OnDisable()
        {
            if (breadLauncher == null)
            {
                Debug.LogError("BreadLauncher reference is not assigned.");
                return;
            }
                
            breadLauncher.Launched -= PlayLaunchSound;
        }


        private void PlayLaunchSound()
        {
            Debug.LogError("Playing launch sound");
            AudioManager.Instance?.PlaySfx(launchSound, loafAudioSource);
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impactVelocity = collision.relativeVelocity.magnitude;

            // not fast enough to make a sound
            if (impactVelocity < minImpactVelocity)
                return;

            // not enough time has passed since the last sound
            if (Time.time < lastSoundTime + minSoundInterval)
                return;

            if (collisionSound == null)
                return;

            AudioManager.Instance?.PlaySfxRandomPitch(collisionSound, loafAudioSource);

            lastSoundTime = Time.time;
        }
    }
}
