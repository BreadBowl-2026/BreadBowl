using UnityEngine;
using System.Collections;

public class EndCreditController : MonoBehaviour
{
    [SerializeField] private LevelsMontage levelsMontage;
    [SerializeField] private RollingCredits rollingCredits;

    [Header("Audio")]
    [SerializeField] private AudioClip creditSong;
    [SerializeField] private float songVolume = 1f;

    
    void Awake()
    {
        PlayEnding();
    }

    
    public void PlayEnding()
    {
        StartCoroutine(EndingRoutine());
    }

    private IEnumerator EndingRoutine()
    {
        //// Stage 1: Prepare credits and wait for Canvas.
        //rollingCredits.PrepareCredits();
        
        //yield return null;

        // Stage 2: Play all 13 level images.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(creditSong, songVolume);
        }
        yield return StartCoroutine(levelsMontage.PlayMontage());

        // Stage 3: Start rolling credits.
        rollingCredits.StartCredits();
    }
}
