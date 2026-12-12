using System;
using System.Collections.Generic;
using System.IO;
using BreadBowl.Levels;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BreadBowl
{
    public class GameController : MonoBehaviour
    {
        public static GameController Instance { get; private set; }

        // for end_credits -----
        public const int LevelCount = 13;
        private const string MainMenuScene = "MainMenu"; //except this
        private const string CreditsScene = "end_credits";

        private static readonly HashSet<string> NonLevelScenes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            MainMenuScene, "LevelSelect", "Tutorial", CreditsScene
        };
        private HashSet<string> levels;

        private const string CreditsKey = "creditsShown";
        private bool warnedAboutCredits;
        // ---------------------


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateInstance()
        {
            new GameObject(nameof(GameController)).AddComponent<GameController>();
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // for end_credits -----
            levels = GetLevelNames();
            if (levels.Count != LevelCount)
                Debug.LogWarning($"Found {levels.Count} levels; expected {LevelCount}. " +
                    $"Check Build Scenes: {string.Join(", ", levels)}", this);
        }

        // for end_credits -----
        public static HashSet<string> GetLevelNames()
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string name = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
                if (!string.IsNullOrWhiteSpace(name) && !NonLevelScenes.Contains(name))
                    names.Add(name);
            }
            return names;
        }

        // for end_credits -----
        public static void ResetCredits()
        {
            PlayerPrefs.DeleteKey(CreditsKey);
            PlayerPrefs.Save();
        }

        //private void Update() => TryShowCredits();

        // for end_credits -----
        private bool TryShowCredits()
        {
            if (levels.Count != LevelCount) return false;

            foreach (string name in levels)
            {
                if (!LevelProgress.IsCompleted(name))
                {
                    if (PlayerPrefs.HasKey(CreditsKey)) ResetCredits();
                    warnedAboutCredits = false;
                    return false;
                }
            }

            bool inCredits = SceneManager.GetActiveScene().name == CreditsScene;
            if (!inCredits && PlayerPrefs.GetInt(CreditsKey, 0) == 1) return false;

            if (!inCredits && !Application.CanStreamedLevelBeLoaded(CreditsScene))
            {
                if (!warnedAboutCredits)
                    Debug.LogWarning($"All levels are complete, but '{CreditsScene}' cannot be loaded. Enable it in Build Scenes.", this);
                warnedAboutCredits = true;
                return false;
            }

            if (PlayerPrefs.GetInt(CreditsKey, 0) != 1)
            {
                PlayerPrefs.SetInt(CreditsKey, 1);
                PlayerPrefs.Save();
            }

            if (!inCredits)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(CreditsScene);
            }
            return true;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }
        
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void LoadLevel(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void LoadMainMenu()
        {
            SceneManager.LoadScene(MainMenuScene);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            LevelController level = FindFirstObjectByType<LevelController>();

            if (level != null)
            {
                level.Finished += HandleLevelFinished;
            }
        }

        private void HandleLevelFinished(LevelResult result)
        {
            Debug.Log($"Level finished: {result.Outcome}, {result.LoavesBowled} loaves, {result.Time:F0}s", this);
            if (!TryShowCredits()) LoadMainMenu();
        }
    }
}
