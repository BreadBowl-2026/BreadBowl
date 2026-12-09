using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class RollingCredits : MonoBehaviour
{
    [Header("Scrolling")]
    [SerializeField] private RectTransform creditsContent;
    [SerializeField] private RectTransform viewPort;
    [SerializeField] private float scrollSpeed = 200f;

    float contentHeight;
    float contentBottom;
    private bool isRolling = false;


    void Awake()
    {
        if (creditsContent == null)
        {
            Debug.LogWarning("creditsContent not assigned.");
            return;
        }
        contentHeight = creditsContent.rect.height;
        Debug.Log("CreditsContent's height: " + contentHeight);
    }


    private void Update()
    {
        if (!isRolling) return;

        Debug.Log(creditsContent.anchoredPosition);

        creditsContent.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        contentBottom = creditsContent.anchoredPosition.y - contentHeight;

        if (contentBottom >= viewPort.rect.height)
        {
            Debug.Log($"{contentBottom} >= {viewPort.rect.height}");
            isRolling = false;
        }
    }


    //public void PrepareCredits()
    //{
    //    // Set credit contents below the viewport.
    //    creditsContent.anchoredPosition = new Vector2(
    //        creditsContent.anchoredPosition.x,
    //        -viewPort.rect.height
    //    );
    //}
    
    public void StartCredits()
    {
        isRolling = true;
    }
}
