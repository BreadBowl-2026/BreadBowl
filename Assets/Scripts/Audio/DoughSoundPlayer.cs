using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class DoughSoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource doughAudioSource;

    [Header("Audio clips")]
    [SerializeField] private AudioClip[] kneadingSounds;
    [SerializeField] private AudioClip[] foldingSounds;
    [SerializeField] private AudioClip[] rotatingSounds;

    [Header("Timing")]
    [SerializeField] private float minSoundDuration = 0.2f;
    private float nextSoundTime;

    private InputAction rotateCCWAction;
    private InputAction rotateCWAction;
    private InputAction palmAction;
    private InputAction foldGrabAction;
    private InputAction pressRow1Action;
    private InputAction pressRow2Action;
    private InputAction pressRow3Action;
    private InputAction pressRow4Action;


    private void Awake()
    {
        rotateCCWAction = InputSystem.actions.FindAction("Knead/RotateCCW", true);
        rotateCWAction = InputSystem.actions.FindAction("Knead/RotateCW", true);
        palmAction = InputSystem.actions.FindAction("Knead/Palm", true);
        foldGrabAction = InputSystem.actions.FindAction("Knead/FoldGrab", true);
        pressRow1Action = InputSystem.actions.FindAction("Knead/PressRow1", true);
        pressRow2Action = InputSystem.actions.FindAction("Knead/PressRow2", true);
        pressRow3Action = InputSystem.actions.FindAction("Knead/PressRow3", true);
        pressRow4Action = InputSystem.actions.FindAction("Knead/PressRow4", true);
    }

    private void OnEnable()
    {
        rotateCCWAction.performed += OnRotate;
        rotateCWAction.performed += OnRotate;

        foldGrabAction.performed += OnFold;

        palmAction.performed += OnKnead;
        pressRow1Action.performed += OnKnead;
        pressRow2Action.performed += OnKnead;
        pressRow3Action.performed += OnKnead;
        pressRow4Action.performed += OnKnead;
    }

    private void OnDisable()
    {
        rotateCCWAction.performed -= OnRotate;
        rotateCWAction.performed -= OnRotate;
        foldGrabAction.performed -= OnFold;
        palmAction.performed -= OnKnead;
        pressRow1Action.performed -= OnKnead;
        pressRow2Action.performed -= OnKnead;
        pressRow3Action.performed -= OnKnead;
        pressRow4Action.performed -= OnKnead;
    }


    private void OnKnead(InputAction.CallbackContext context)
    {
        PlayRandomSound(kneadingSounds);
    }

    private void OnFold(InputAction.CallbackContext context)
    {
        PlayRandomSound(foldingSounds);
    }

    private void OnRotate(InputAction.CallbackContext context)
    {
        PlayRandomSound(rotatingSounds);
    }

    private void PlayRandomSound(AudioClip[] sounds)
    {
        if (sounds == null || sounds.Length == 0 || doughAudioSource == null || 
            AudioManager.Instance == null || AudioManager.Instance.doughMuted)
            return;

        // can it play a new sound yet?
        if (Time.time < nextSoundTime) 
            return;

        AudioClip clip = sounds[Random.Range(0, sounds.Length)];
        AudioManager.Instance?.PlaySfxRandomPitch(clip, doughAudioSource);

        nextSoundTime = Time.time + minSoundDuration;
    }
}
