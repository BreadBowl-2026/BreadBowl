using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl
{
    /// <summary>
    /// Shows an <see cref="OvenHeat"/> run as two horizontal bars: a target
    /// zone with the bread icon, and the fire level the player controls.
    /// </summary>
    public class HeatGaugeUI : MonoBehaviour
    {
        [SerializeField] private OvenHeat oven;

        [Header("Target Bar")]
        [Tooltip("Spans target +/- tolerance, clamped to the bar.")]
        [SerializeField] private RectTransform targetZone;
        [Tooltip("Sits in the middle of the visible zone.")]
        [SerializeField] private RectTransform breadIcon;

        [Header("Fire Bar")]
        [Tooltip("Stretched to the bar; its right anchor follows the heat.")]
        [SerializeField] private Image heatFill;
        [SerializeField] private Color onTargetColor =
            new Color(0.40f, 0.75f, 0.40f);
        [SerializeField] private Color tooLowColor =
            new Color(0.91f, 0.73f, 0.36f);
        [SerializeField] private Color tooHighColor =
            new Color(0.85f, 0.30f, 0.25f);

        private void Update()
        {
            if (oven == null)
            {
                return;
            }

            float target = oven.Target;
            float tolerance = oven.Tolerance;
            float zoneMin = Mathf.Max(0f, target - tolerance);
            float zoneMax = Mathf.Min(1f, target + tolerance);
            targetZone.anchorMin = new Vector2(zoneMin, 0f);
            targetZone.anchorMax = new Vector2(zoneMax, 1f);

            float zoneMiddle = (zoneMin + zoneMax) / 2f;
            breadIcon.anchorMin = new Vector2(zoneMiddle, 0.5f);
            breadIcon.anchorMax = new Vector2(zoneMiddle, 0.5f);

            heatFill.rectTransform.anchorMax = new Vector2(oven.Heat, 1f);
            heatFill.color = HeatColor();
        }

        private Color HeatColor()
        {
            if (oven.OnTarget)
            {
                return onTargetColor;
            }

            return oven.Heat < oven.Target ? tooLowColor : tooHighColor;
        }
    }
}
