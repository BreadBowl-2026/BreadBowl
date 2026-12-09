using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl
{
    public class MainMenu : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        [Header("Panels")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private SoundMenu soundMenu;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private CreditsBoard creditsBoard;


        private void Awake()
        {
            settingsButton.onClick.AddListener(OpenSettings);
            creditsButton.onClick.AddListener(OpenCreditsBoard);
            quitButton.onClick.AddListener(() => GameController.Instance.QuitGame());
        }

        private void Start()
        {
            settingsPanel.SetActive(false);
        }

        public void OpenSettings()
        {
            settingsPanel.SetActive(true);
            soundMenu.OpenMenu();
        }

        public void CloseSettings()
        {
            soundMenu.CloseMenu();
            settingsPanel.SetActive(false);
        }

        public void OpenCreditsBoard()
        {
            creditsPanel.SetActive(true);
            creditsBoard.OpenCreditsBoard();
        }
    }
}