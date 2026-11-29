using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BreadBowl.Bowling
{
    public class LaunchControlsUI : MonoBehaviour
    {
        [Tooltip("Leave empty to use the BreadLauncher on this same object")]
        [SerializeField] private BreadLauncher launcher;

        [Header("Lane Movement")]
        [SerializeField] private HoldButton moveLeftButton;
        [SerializeField] private HoldButton moveRightButton;

        [Header("Rotation")]
        [SerializeField] private HoldButton rotateUpButton;
        [SerializeField] private HoldButton rotateDownButton;
        [SerializeField] private HoldButton rotateLeftButton;
        [SerializeField] private HoldButton rotateRightButton;

        [Header("Aim")]
        [SerializeField] private HoldButton aimLeftButton;
        [SerializeField] private HoldButton aimRightButton;

        [Header("Launch")]
        [SerializeField] private HoldButton launchButton;
        [SerializeField] private RectTransform powerFill;
        [SerializeField] private Outline powerOutline;
        [SerializeField] private Color lowPowerColor = Color.green;
        [SerializeField] private Color middlePowerColor = Color.yellow;
        [SerializeField] private Color highPowerColor = Color.red;
        [SerializeField] private CanvasGroup controlsGroup;
        [SerializeField] private AudioClip launchSound;

        private Image powerFillImage;

        // Keyboard controls from the Bowling map in InputSystem_Actions
        private InputAction moveAction;
        private InputAction rotateAction;
        private InputAction aimAction;
        private InputAction launchAction;

        private void Awake()
        {
            powerFillImage = powerFill.GetComponent<Image>();

            if (launcher == null)
            {
                launcher = GetComponent<BreadLauncher>();
            }

            if (launcher == null)
            {
                Debug.LogError("LaunchControlsUI: no BreadLauncher assigned", this);
            }

            moveAction = InputSystem.actions.FindAction("Bowling/Move", true);
            rotateAction = InputSystem.actions.FindAction("Bowling/Rotate", true);
            aimAction = InputSystem.actions.FindAction("Bowling/Aim", true);
            launchAction = InputSystem.actions.FindAction("Bowling/Launch", true);

            // Buttons need an EventSystem, so add one if this level doesn't have it yet
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        private void OnEnable()
        {
            launchButton.Pressed += OnLaunchPressed;

            moveAction.Enable();
            rotateAction.Enable();
            aimAction.Enable();
            launchAction.Enable();
        }

        private void OnDisable()
        {
            launchButton.Pressed -= OnLaunchPressed;

            moveAction.Disable();
            rotateAction.Disable();
            aimAction.Disable();
            launchAction.Disable();
        }

        private void Update()
        {
            if (launcher == null)
            {
                return;
            }

            // Keys do nothing while the pause menu has the game frozen
            bool paused = Time.timeScale == 0f;

            if (!launcher.HasLaunched)
            {
                if (!paused)
                {
                    ClearUISelection();
                }

                Vector2 rotateKeys = paused ? Vector2.zero : rotateAction.ReadValue<Vector2>();

                float move = Combine(Axis(moveLeftButton, moveRightButton), paused ? 0f : moveAction.ReadValue<float>());
                if (move != 0f)
                {
                    launcher.Move(move);
                }

                float yaw = Combine(Axis(rotateLeftButton, rotateRightButton), rotateKeys.x);
                float tilt = Combine(Axis(rotateDownButton, rotateUpButton), rotateKeys.y);
                if (yaw != 0f || tilt != 0f)
                {
                    launcher.Rotate(yaw, tilt);
                }

                float aim = Combine(Axis(aimLeftButton, aimRightButton), paused ? 0f : aimAction.ReadValue<float>());
                if (aim != 0f)
                {
                    launcher.Aim(aim);
                }

                if (!paused && launchAction.WasPressedThisFrame())
                {
                    OnLaunchPressed();
                }
            }

            float power = Mathf.Clamp01(launcher.Power);
            powerFill.anchorMax = new Vector2(power, powerFill.anchorMax.y);

            Color powerColor = power <= 0.5f
                ? Color.Lerp(lowPowerColor, middlePowerColor, power * 2f)
                : Color.Lerp(middlePowerColor, highPowerColor, (power - 0.5f) * 2f);
            powerFillImage.color = powerColor;
            powerOutline.effectColor = powerColor;

            controlsGroup.interactable = !launcher.HasLaunched;
        }

        private void OnLaunchPressed()
        {
            if (launcher != null && !launcher.HasLaunched)
            {
                AudioManager.Instance?.PlaySFX(launchSound);
                launcher.Launch();
            }
        }

        // A clicked button stays selected, and the UI map would then press it
        // with Space or move the selection with the arrow keys while aiming
        private static void ClearUISelection()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem != null && eventSystem.currentSelectedGameObject != null)
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }

        private static float Axis(HoldButton negative, HoldButton positive)
        {
            return (positive.IsHeld ? 1f : 0f) - (negative.IsHeld ? 1f : 0f);
        }

        // On-screen button and key held together still move at full speed, not double
        private static float Combine(float buttons, float keys)
        {
            return Mathf.Clamp(buttons + keys, -1f, 1f);
        }
    }
}
