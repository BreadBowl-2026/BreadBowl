using UnityEngine;
using BreadBowl.Levels;

[RequireComponent(typeof(LevelController))]
public class Level_Complete_Sound_Player : MonoBehaviour
{
    private LevelController levelController;

    [Header("Audio Source")]
    [SerializeField] private AudioSource levelCompleteAudioSource;

    [Header("Stage")]
    [SerializeField] private AudioClip stageCompleteSound;
    [SerializeField] private float stageCompleteVolume = 1f;

    [Header("Level")]
    [SerializeField] private AudioClip levelCompleteSound;
    [SerializeField] private float levelCompleteVolume = 1f;


    private void Awake()
    {
        levelController = GetComponent<LevelController>();
    }

    private void OnEnable()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager instance not found.");
            return;
        }
        if (levelController != null)
        {
            levelController.OnStageCompleted += HandleStageComplete;
            levelController.OnLevelCompleted += HandleLevelComplete;
        }
        AudioManager.Instance.RegisterSfxSource(levelCompleteAudioSource);
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UnregisterSfxSource(levelCompleteAudioSource);
        }
        if (levelController != null)
        {
            levelController.OnStageCompleted -= HandleStageComplete;
            levelController.OnLevelCompleted -= HandleLevelComplete;
        }
    }


    private void HandleStageComplete()
    {
        if (AudioManager.Instance != null && levelCompleteAudioSource != null &&
            stageCompleteSound != null)
        {
            AudioManager.Instance.PlaySfx(
                stageCompleteSound, 
                levelCompleteAudioSource,
                stageCompleteVolume);
        }
    }

    private void HandleLevelComplete()
    {
        if (AudioManager.Instance != null && levelCompleteAudioSource != null && 
            levelCompleteSound != null)
        {
            AudioManager.Instance.PlaySfx(
                levelCompleteSound, 
                levelCompleteAudioSource,
                levelCompleteVolume);
        }
    }
}
