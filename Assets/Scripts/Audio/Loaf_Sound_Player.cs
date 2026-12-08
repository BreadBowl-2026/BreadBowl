using UnityEngine;

namespace BreadBowl.Bowling
{ 
    public class Loaf_Sound_Player : MonoBehaviour
    {
        [SerializeField] private BreadLauncher breadLauncher;

        [SerializeField] private AudioSource loafAudioSource;

        [Header("Launch")]
        [SerializeField] private AudioClip[] launchSounds;
        private AudioClip randomLaunchSound;

        [Header("Collision")]
        [SerializeField] private AudioClip[] collisionSounds;
        private AudioClip randomCollisionSound;
        [SerializeField] private float minImpactVelocity = 0.5f;
        //[SerializeField] private float minSoundInterval = 0.2f;
        //private float lastSoundTime;


        void OnEnable()
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogError("AudioManager instance not found.");
                return;
            }
            if (breadLauncher == null)
            {
                Debug.LogError("BreadLauncher reference is not assigned.");
                return;
            }

            AudioManager.Instance.RegisterSfxSource(loafAudioSource);
            //breadLauncher = FindFirstObjectByType<BreadLauncher>();
            breadLauncher.Launched += PlayLaunchSound;
        }

        void OnDisable()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.UnregisterSfxSource(loafAudioSource);
            }
            if (breadLauncher != null)
            {
                breadLauncher.Launched -= PlayLaunchSound;
            }
        }

        // I can't figure out how to get the refence of the BreadLauncher.Launched to work.
        // For now, the launch sound is played from BreadLauncher, not Loaf.
        private void PlayLaunchSound()
        {
            if (AudioManager.Instance == null)
            {
                Debug.Log("AudioManager instance not found.");
                return;
            }
            if (launchSounds == null || launchSounds.Length == 0)
            {
                Debug.Log("No launch sounds assigned.");
                return;
            }

            Debug.Log("Playing launch sound.");
            randomLaunchSound = launchSounds[Random.Range(0, launchSounds.Length)];
            AudioManager.Instance?.PlaySfxRandomPitch(randomLaunchSound, loafAudioSource);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (AudioManager.Instance == null) 
                return;

            float impactVelocity = collision.relativeVelocity.magnitude;

            // not fast enough to make a sound
            if (impactVelocity < minImpactVelocity)
                return;

            // not enough time has passed since the last sound
            //if (Time.time < lastSoundTime + minSoundInterval)
            //    return;

            randomCollisionSound = collisionSounds[Random.Range(0, collisionSounds.Length)];
            AudioManager.Instance?.PlaySfxRandomPitch(randomCollisionSound, loafAudioSource);

            //lastSoundTime = Time.time;
        }
    }
}
