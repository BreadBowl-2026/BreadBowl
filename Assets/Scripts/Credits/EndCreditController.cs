using UnityEngine;
using System.Collections;
using System.Diagnostics;

public class EndCreditController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private LevelsMontage levelsMontage;
    [SerializeField] private RollingCredits rollingCredits;

    [Header("Audio")]
    [SerializeField] private AudioClip creditSong;
    [SerializeField] private float songVolume = 1f;
    [SerializeField] private float timeBeforeCredits = 2f;

    private Stopwatch stopWatch;

    void Awake()
    {
        stopWatch = Stopwatch.StartNew();
        PlayEnding();
    }

    
    public void PlayEnding()
    {
        StartCoroutine(EndingRoutine());
    }

    private IEnumerator EndingRoutine()
    {
        // wait until frame is available
        yield return new WaitForEndOfFrame();

        //// Step 1: Play song
        LogTime("Music starting");
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(creditSong, songVolume);
        }

        //// Step 2: Play all 13 level images.
        LogTime("Montage starting");
        yield return StartCoroutine(levelsMontage.PlayMontage());
        yield return new WaitForSeconds(timeBeforeCredits);

        // Step 3: Start rolling credits.
        LogTime("Credits starting");
        rollingCredits.StartCredits();   
    }

    private void LogTime(string message)
    {
        UnityEngine.Debug.Log(
            $"{message} | Realtime: {stopWatch.Elapsed.TotalSeconds:F3}s"
        );
    }
}
