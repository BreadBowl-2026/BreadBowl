using UnityEngine;
using UnityEngine.EventSystems;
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

            // Buttons need an EventSystem, so add one if this level doesn't have it yet
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        private void OnEnable()
        {
            launchButton.Pressed += OnLaunchPressed;
        }

        private void OnDisable()
        {
            launchButton.Pressed -= OnLaunchPressed;
        }

        private void Update()
        {
            if (launcher == null)
            {
                return;
            }

            if (!launcher.HasLaunched)
            {
                float move = Axis(moveLeftButton, moveRightButton);
                if (move != 0f)
                {
                    launcher.Move(move);
                }

                float yaw = Axis(rotateLeftButton, rotateRightButton);
                float tilt = Axis(rotateDownButton, rotateUpButton);
                if (yaw != 0f || tilt != 0f)
                {
                    launcher.Rotate(yaw, tilt);
                }

                float aim = Axis(aimLeftButton, aimRightButton);
                if (aim != 0f)
                {
                    launcher.Aim(aim);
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
            if (launcher != null)
            {
                AudioManager.Instance?.PlaySFX(launchSound);
                launcher.Launch();
            }
        }

        private static float Axis(HoldButton negative, HoldButton positive)
        {
            return (positive.IsHeld ? 1f : 0f) - (negative.IsHeld ? 1f : 0f);
        }
    }
}
