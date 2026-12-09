using UnityEngine;
using TMPro;

namespace BreadBowl
{
    public class CreditsBoard : MonoBehaviour
    {
        [SerializeField] private TextAsset creditsFile;
        [SerializeField] private TMP_Text creditsText;

        private void Start()
        {
            if (creditsFile != null && creditsText != null)
            {
                creditsText.text = creditsFile.text;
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
