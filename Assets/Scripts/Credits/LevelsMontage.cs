using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelsMontage : MonoBehaviour
{
    [Header("Montage")]
    [SerializeField] private Image levelImage;
    [SerializeField] private Sprite[] levelImages;

    [Header("Timing")]
    [SerializeField] private float imageInterval = 0.94f;

    [Header("Panels")]
    [SerializeField] private GameObject montagePanel;


    public IEnumerator PlayMontage()
    {
        for (int i = 0; i < levelImages.Length; i++)
        {
            levelImage.sprite = levelImages[i];

            yield return new WaitForSeconds(imageInterval);
        }

        montagePanel.SetActive(false);
    }
}
