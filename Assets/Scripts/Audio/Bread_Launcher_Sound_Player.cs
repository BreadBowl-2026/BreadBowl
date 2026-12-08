using UnityEngine;
using BreadBowl.Bowling;

public class Bread_Launcher_Sound_Player : MonoBehaviour
{
    [SerializeField] private BreadLauncher breadLauncher;

    [SerializeField] private AudioSource launcherAudioSource;
    [SerializeField] private AudioClip[] launchSounds;


    void OnEnable()
    {
        if (breadLauncher == null)
        {
            Debug.LogError("BreadLauncher component not found.");
            return;
        }

        breadLauncher.Launched += PlayLaunchSound;
    }

    void OnDisable()
    {
        if (breadLauncher == null)
        {
            Debug.LogError("BreadLauncher component not found.");
            return;
        }

        breadLauncher.Launched -= PlayLaunchSound;
    }


    public void PlayLaunchSound()
    {
        if (launchSounds == null || launchSounds.Length == 0)
        {
            Debug.Log("No launch sounds assigned.");
            return;
        }
        if (AudioManager.Instance == null)
        {
            Debug.Log("AudioManager instance not found.");
            return;
        }
        AudioClip randomLaunchSound = launchSounds[Random.Range(0, launchSounds.Length)];
        AudioManager.Instance.PlaySfxRandomPitch(randomLaunchSound, launcherAudioSource);
    }
}
