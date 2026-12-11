using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelsMontage : MonoBehaviour
{
    [Header("Montage")]
    [SerializeField] private Image levelImage;
    [SerializeField] private Sprite[] levelImages;

    [Header("Timing")]
    [SerializeField] private float imageInterval = 1f;

    [Header("Panels")]
    [SerializeField] private GameObject montagePanel;


    public IEnumerator PlayMontage()
    {
        Debug.Log("Start montage fr: " + Time.time);

        montagePanel.SetActive(true);

        for (int i = 0; i < levelImages.Length; i++)
        {
            levelImage.sprite = levelImages[i];

            yield return new WaitForSeconds(imageInterval);
        }

        montagePanel.SetActive(false);
    }
}
