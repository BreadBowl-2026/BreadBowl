using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl
{
    /// <summary>
    /// Shows a <see cref="BakeState"/> as an icon and a label. Each state has
    /// its own sprite slot (empty keeps the current sprite) and tint.
    /// </summary>
    public class BakeStateIcon : MonoBehaviour
    {
        [System.Serializable]
        private struct StateLook
        {
            public string Label;
            public Sprite Sprite;
            public Color Tint;
        }

        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text label;

        [Tooltip("One entry per BakeState, in enum order.")]
        [SerializeField] private StateLook[] looks =
        {
            new StateLook
            {
                Label = "Raw", Tint = new Color(1f, 1f, 1f, 0.35f)
            },
            new StateLook
            {
                Label = "Underbaked", Tint = new Color(1f, 1f, 1f, 0.65f)
            },
            new StateLook
            {
                Label = "Perfect", Tint = Color.white
            },
            new StateLook
            {
                Label = "Overbaked", Tint = new Color(0.6f, 0.42f, 0.3f)
            },
            new StateLook
            {
                Label = "Burnt", Tint = new Color(0.25f, 0.17f, 0.12f)
            }
        };

        public void Show(BakeState state)
        {
            int index = (int)state;

            if (index >= looks.Length)
            {
                return;
            }

            StateLook look = looks[index];

            if (look.Sprite != null)
            {
                icon.sprite = look.Sprite;
            }

            icon.color = look.Tint;
            label.text = look.Label;
        }
    }
}
