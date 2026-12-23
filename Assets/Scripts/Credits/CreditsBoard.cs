using UnityEngine;
using TMPro;

namespace BreadBowl
{
    public class CreditsBoard : MonoBehaviour
    {
        [SerializeField] private TextAsset creditsTeamLeftFile;
        [SerializeField] private TextAsset creditsTeamRightFile;
        [SerializeField] private TextAsset creditsMusicLeftFile;
        [SerializeField] private TextAsset creditsMusicRightFile;
        [SerializeField] private TextAsset creditsSfxLeftFile;
        [SerializeField] private TextAsset creditsSfxRightFile;
        [SerializeField] private TextAsset creditsAssetLeftFile;
        [SerializeField] private TextAsset creditsAssetRightFile;

        [SerializeField] private TMP_Text creditsTeamLeftText;
        [SerializeField] private TMP_Text creditsTeamRightText;
        [SerializeField] private TMP_Text creditsMusicLeftText;
        [SerializeField] private TMP_Text creditsMusicRightText;
        [SerializeField] private TMP_Text creditsSfxLeftText;
        [SerializeField] private TMP_Text creditsSfxRightText;
        [SerializeField] private TMP_Text creditsAssetLeftText;
        [SerializeField] private TMP_Text creditsAssetRightText;


        private void Start()
        {
            if (creditsTeamLeftFile != null && creditsTeamRightFile != null &&
                creditsTeamLeftText != null && creditsTeamRightText != null)
            {
                creditsTeamLeftText.text = creditsTeamLeftFile.text;
                creditsTeamRightText.text = creditsTeamRightFile.text;
            }

            if (creditsMusicLeftFile != null && creditsMusicRightFile != null &&
                creditsMusicLeftText != null && creditsMusicRightText != null)
            {
                creditsMusicLeftText.text = creditsMusicLeftFile.text;
                creditsMusicRightText.text = creditsMusicRightFile.text;
            }

            if (creditsSfxLeftFile != null && creditsSfxRightFile != null &&
                creditsSfxLeftText != null && creditsSfxRightText != null)
            {
                creditsSfxLeftText.text = creditsSfxLeftFile.text;
                creditsSfxRightText.text = creditsSfxRightFile.text;
            }

            if (creditsAssetLeftFile != null && creditsAssetRightFile != null &&
                creditsAssetLeftText != null && creditsAssetRightText != null)
            {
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
