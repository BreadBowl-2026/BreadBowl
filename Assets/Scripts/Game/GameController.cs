using BreadBowl.Levels;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BreadBowl
{
    public class GameController : MonoBehaviour
    {
        private const string MainMenuScene = "MainMenu";

        public static GameController Instance { get; private set; }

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
            LoadMainMenu();
        }
    }
}