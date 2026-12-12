using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BreadBowl.Levels
{
    public class CheatMenu : MonoBehaviour
    {
        public static CheatMenu Instance { get; private set; }

        [Header("Components")]
        [SerializeField] private GameObject cheatCanvas;
        [SerializeField] private Transform contentParent;
        [SerializeField] private CheatLevelToggle togglePrefab;
        [SerializeField] private Button doneButton;
        private bool togglesWereInstantialized;
        private bool comboWasPressed;

        [Header("Completion Settings")]
        [SerializeField] private int totalRolls = 100;
        [SerializeField] private BreadShape completionShape;
        

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateInstance()
        {
            CheatMenu prefab = Resources.Load<CheatMenu>("CheatMenu");

            if (prefab == null)
            {
                Debug.LogError("CheatMenu prefab not found in a Resources folder.");
                return;
            }

            Instantiate(prefab);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            cheatCanvas.SetActive(false);
        }

        private void Start()
        {
            PopulateCheatLevelToggles();
        }

        private void OnEnable()
        {
            doneButton.onClick.AddListener(CloseMenu);
        }

        private void OnDisable()
        {
            doneButton.onClick.RemoveListener(CloseMenu);
        }

        private void Update()
        {
            if (Keyboard.current == null)
                return;

            bool shortcutPressed =
                Keyboard.current.aKey.isPressed &&
                Keyboard.current.sKey.isPressed &&
                Keyboard.current.hKey.isPressed &&
                Keyboard.current.kKey.isPressed &&
                Keyboard.current.bKey.isPressed &&
                Keyboard.current.nKey.isPressed;

            // Toggle only once per key combination press.
            if (shortcutPressed && !comboWasPressed)
            {
                ToggleMenu();
            }

            comboWasPressed = shortcutPressed;

            // Escape closes the menu.
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                cheatCanvas.SetActive(false);
        }


        private void PopulateCheatLevelToggles()
        {
            if (togglesWereInstantialized)
                return;

            var levelNames = GameController.GetLevelNames();

            Debug.Log("Got " + levelNames.Count + " levels.");

            foreach (string levelName in levelNames)
            {
                bool isCompleted = LevelProgress.IsCompleted(levelName);

                CheatLevelToggle toggle =
                    Instantiate(togglePrefab, contentParent);

                toggle.Setup(
                    levelName,
                    isCompleted,
                    isOn => HandleCheatLevelToggle(levelName, isOn)
                );

                Debug.Log("Created toggle for: " + levelName);
            }

            togglesWereInstantialized = true;
        }

        private void HandleCheatLevelToggle(string sceneName, bool isOn)
        {
            if (isOn)
            {
                LevelProgress.RecordCompletion(
                    sceneName,
                    totalRolls,
                    completionShape
                );
            }
            else
            {
                LevelProgress.RemoveCompletion(sceneName);
            }

            Debug.Log($"Cheat: {sceneName} completed = {isOn}");
        }

        public void ToggleMenu()
        {
            cheatCanvas.SetActive(!cheatCanvas.activeSelf);
        }

        public void CloseMenu()
        {
            cheatCanvas.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
