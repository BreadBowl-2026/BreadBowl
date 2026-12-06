
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace BreadBowl
{
    public class BreadBowlPauseMenu : MonoBehaviour
    {
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Shared confirmation dialog")]
        [SerializeField] private GameObject confirmationPanel;
        [SerializeField] private TMPro.TMP_Text confirmationHeading;
        [SerializeField] private TMPro.TMP_Text confirmationMessage;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        private bool returnToMenu;

        private GameObject pausePanel;
        private SoundMenu soundMenu;
        private bool isPaused;

        public bool IsPaused => isPaused;

        private void Awake()
        {
            pausePanel = transform.Find("PausePanel").gameObject;
            soundMenu = GetComponentInChildren<SoundMenu>(true);

            Bind("PauseButton", TogglePause);
            Bind("PausePanel/Window/ResumeButton", Resume);
            Bind("PausePanel/Window/SoundButton", OpenSound);
            Bind("PausePanel/Window/MainMenuButton", () => ShowConfirmation(true));
            Bind("PausePanel/Window/QuitButton", () => ShowConfirmation(false));

            confirmButton.onClick.AddListener(ConfirmSelection);
            cancelButton.onClick.AddListener(CloseConfirmations);
            CloseConfirmations();

            if (soundMenu != null) soundMenu.CloseMenu();
            pausePanel.SetActive(false);
        }

        private void Bind(string path, UnityEngine.Events.UnityAction action)
        {
            transform.Find(path).GetComponent<Button>()
                .onClick.AddListener(action);
        }

        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
                HandleEscape();
        }

        private void HandleEscape()
        {
            if (confirmationPanel != null && confirmationPanel.activeSelf)
            {
                CloseConfirmations();
                return;
            }

            if (isPaused && soundMenu != null &&
                soundMenu.gameObject.activeSelf)
                soundMenu.CloseMenu();
            else
                TogglePause();
        }

        public void TogglePause()
        {
            if (isPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            isPaused = true;
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            CloseConfirmations();
            if (soundMenu != null) soundMenu.CloseMenu();

            isPaused = false;
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        public void OpenSound()
        {
            if (soundMenu != null)
                soundMenu.OpenMenu();
            else
                Debug.LogWarning("SoundMenu not found!");
        }

        public void MainMenu()
        {
            Resume();
            SceneManager.LoadScene(mainMenuSceneName);
        }

        public void Quit()
        {
            Resume();

            #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
            #else
                        Application.Quit();
            #endif
        }

        private void ShowConfirmation(bool mainMenu)
        {
            returnToMenu = mainMenu;
            confirmationHeading.text = mainMenu ? "MAIN MENU?" : "EXIT GAME?";
            confirmationMessage.text =
                "Your current progress will be lost.\nAre you sure you want to continue?";
            confirmButton.GetComponentInChildren<TMPro.TMP_Text>(true).text =
                mainMenu ? "YES, RETURN" : "YES, EXIT";
            confirmationPanel.SetActive(true);
            cancelButton.Select();
        }

        public void ConfirmSelection()
        {
            if (!confirmationPanel.activeSelf) return;
            CloseConfirmations();
            if (returnToMenu) MainMenu();
            else Quit();
        }

        public void CloseConfirmations()
        {
            if (confirmationPanel != null)
                confirmationPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (isPaused) Time.timeScale = 1f;
        }
    }
}
