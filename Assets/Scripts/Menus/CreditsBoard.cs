using UnityEngine;
using TMPro;

namespace BreadBowl
{
    public class CreditsBoard : MonoBehaviour
    {
        [SerializeField] private TextAsset creditsMusicLeftFile;
        [SerializeField] private TextAsset creditsMusicRightFile;
        [SerializeField] private TextAsset creditsSfxLeftFile;
        [SerializeField] private TextAsset creditsSfxRightFile;
        [SerializeField] private TextAsset creditsAssetLeftFile;
        [SerializeField] private TextAsset creditsAssetRightFile;

        [SerializeField] private TMP_Text creditsMusicLeftText;
        [SerializeField] private TMP_Text creditsMusicRightText;
        [SerializeField] private TMP_Text creditsSfxLeftText;
        [SerializeField] private TMP_Text creditsSfxRightText;
        [SerializeField] private TMP_Text creditsAssetLeftText;
        [SerializeField] private TMP_Text creditsAssetRightText;

        private void Start()
        {
            if (creditsMusicLeftFile != null && creditsMusicRightFile != null &&
                creditsSfxLeftFile != null && creditsSfxRightFile != null &&
                creditsAssetLeftFile != null && creditsAssetRightFile != null &&
                creditsMusicLeftText != null && creditsMusicRightText != null &&
                creditsSfxLeftText != null && creditsSfxRightText != null &&
                creditsAssetLeftText != null && creditsAssetRightText != null 
                )
            {
                creditsMusicLeftText.text = creditsMusicLeftFile.text;
                creditsMusicRightText.text = creditsMusicRightFile.text;

                creditsSfxLeftText.text = creditsSfxLeftFile.text;
                creditsSfxRightText.text = creditsSfxRightFile.text;

                creditsAssetLeftText.text = creditsAssetLeftFile.text;
                creditsAssetRightText.text = creditsAssetRightFile.text;
            }
        }

        public void OpenCreditsBoard()
        {
            gameObject.SetActive(true);
        }

        public void CloseCreditsBoard()
        {
            gameObject.SetActive(false);
        }
    }
}
