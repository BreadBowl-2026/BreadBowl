using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class RollingCredits : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip creditSong;
    [SerializeField] private float songVolume = 1f;

    [Header("Scrolling")]
    [SerializeField] private RectTransform creditsContent;
    [SerializeField] private RectTransform viewPort;
    [SerializeField] private float scrollSpeed = 200f;

    private bool isRolling;

    float contentBottom;


    void Start()
    {
        StartCredits();
    }

    private void Update()
    {
        if (!isRolling) return;

        Debug.Log(creditsContent.anchoredPosition);

        creditsContent.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        contentBottom = creditsContent.anchoredPosition.y
                        - creditsContent.rect.height;

        // Stop once the credits have completely left the screen.
        if (contentBottom >= viewPort.rect.height)
        {
            Debug.Log($"{contentBottom} >= {viewPort.rect.height}");
            isRolling = false;
        }
    }


    public void StartCredits()
    {
        StartCoroutine(InitializeCredits());
    }

    private IEnumerator InitializeCredits()
    {
        isRolling = false;

        // Wait for Unity to calculate the UI layout.
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(creditsContent);
        Canvas.ForceUpdateCanvases();

        yield return null;

        Debug.Log($"Content Height: {creditsContent.rect.height}");

        foreach (RectTransform child in creditsContent)
        {
            Debug.Log($"{child.name}: {child.rect.height}");
        }

        // Start below the viewport.
        creditsContent.anchoredPosition = new Vector2(
            creditsContent.anchoredPosition.x,
            -viewPort.rect.height
        );
        Debug.Log($"Content's anchoredPosition: {creditsContent.anchoredPosition}");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance?.PlayMusic(creditSong, songVolume);
        }

        isRolling = true;
    }
}
