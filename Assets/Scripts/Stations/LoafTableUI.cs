using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl.Levels
{
    public class LaneUI : MonoBehaviour
    {
        [SerializeField] private Button bowlButton;
        [SerializeField] private Button bakeButton;
        [SerializeField] private TMP_Text loafCountText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private CanvasGroup messageBackdrop;
        // [SerializeField] private Button menuButton;

        // public event System.Action MenuPressed;
        public event System.Action BowlPressed;
        public event System.Action BakePressed;

        private void Awake()
        {
            bowlButton.onClick.AddListener(() => BowlPressed?.Invoke());
            bakeButton.onClick.AddListener(() => BakePressed?.Invoke());
            // menuButton.onClick.AddListener(() => MenuPressed?.Invoke());
            if (messageBackdrop == null)
                messageBackdrop = transform.Find("MessageBanner/Backdrop")?.GetComponent<CanvasGroup>();

            if (messageBackdrop != null)
                messageBackdrop.alpha = 0f;
        }

        public void Show(int loafCount, int maxLoaves, string message)
        {
            gameObject.SetActive(true);
            bowlButton.interactable = loafCount > 0;
            bakeButton.interactable = loafCount < maxLoaves;
            loafCountText.text = $"{loafCount}/{maxLoaves}";
            messageText.text = message;
            if (messageBackdrop != null)
                messageBackdrop.alpha = string.IsNullOrWhiteSpace(message) ? 0f : 1f;
        }

        public void Hide()
        {
            if (messageBackdrop != null)
                messageBackdrop.alpha = 0f;
            gameObject.SetActive(false);
        }
    }
}

