using UnityEngine;

public class Hoop : MonoBehaviour
{
    [SerializeField] private HoopGoal parent;
    [SerializeField] private ParticleSystem vfx;

    [Header("Audio")]
    [SerializeField] private AudioSource hoopAudioSource;
    [SerializeField] private AudioClip sparkleSound;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(gameObject.name + " passed through");
        parent.HoopJumpedThrough();
        vfx.Play();
        AudioManager.Instance?.PlaySfx(sparkleSound, hoopAudioSource);
    }
}
