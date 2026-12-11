using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class RollingCredits : MonoBehaviour
{    
    [SerializeField] private RectTransform viewPort;

    [Header("Credit content")]
    [SerializeField] private RectTransform creditsContent;
    [SerializeField] private float scrollSpeed = 200f;
    [SerializeField] private float contentHeight = 1600f;
    private float contentBottom;
    private bool isRolling = false;


    void Awake()
    {
        if (creditsContent == null)
        {
            Debug.LogWarning("creditsContent not assigned.");
            return;
        }
    }


    private void Update()
    {
        if (!isRolling) return;

        creditsContent.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        contentBottom = creditsContent.anchoredPosition.y - contentHeight;

        if (contentBottom >= 0)
        {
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
