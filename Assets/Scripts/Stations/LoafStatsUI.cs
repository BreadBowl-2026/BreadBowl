using System;
using BreadBowl.Bowling;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl
{
    public class LoafStatsUI : MonoBehaviour
    {
        [Serializable]
        private struct Row
        {
            public TMP_Text Text;
            public Image Dot;
        }

        [Serializable]
        private struct Band
        {
            public float Below;
            public string Label;
            public Color Color;

            public Band(float below, string label, Color color)
            {
                Below = below;
                Label = label;
                Color = color;
            }
        }

        private static readonly Color Good = new Color(0.643f, 0.812f, 0.549f);
        private static readonly Color Okay = new Color(0.906f, 0.706f, 0.408f);
        private static readonly Color Bad = new Color(0.851f, 0.584f, 0.490f);

        [SerializeField] private Row riseRow;
        [SerializeField] private Row lumpinessRow;
        [SerializeField] private Row stickinessRow;
        [SerializeField] private Row rollsRow;

        [SerializeField] private Band[] riseBands =
        {
            new Band(0.2f, "Flat", Bad),
            new Band(0.45f, "Low", Okay),
            new Band(0.7f, "Good", Good),
            new Band(1f, "Tall", Good)
        };

        [SerializeField] private Band[] lumpinessBands =
        {
            new Band(0.15f, "Smooth", Good),
            new Band(0.4f, "Bumpy", Okay),
            new Band(1f, "Lumpy", Bad)
        };

        [SerializeField] private Band[] stickinessBands =
        {
            new Band(0.25f, "Crusty", Good),
            new Band(0.6f, "Soft", Okay),
            new Band(1f, "Doughy", Bad)
        };

        public void Show(Loaf loaf)
        {
            LoafStats stats = loaf.Stats;

            SetRow(riseRow, "Rise", Pick(riseBands, stats.Rise));
            SetRow(lumpinessRow, "Lumpiness", Pick(lumpinessBands, stats.Lumpiness));
            SetRow(stickinessRow, "Stickiness", Pick(stickinessBands, stats.Stickiness));

            rollsRow.Text.text = $"Rolls: {loaf.RollsLeft}/{loaf.MaxRolls}";
            rollsRow.Dot.color = loaf.RollsLeft > 1 ? Good : Okay;
        }

        private static Band Pick(Band[] bands, float value)
        {
            foreach (Band band in bands)
            {
                if (value < band.Below)
                {
                    return band;
                }
            }

            return bands[bands.Length - 1];
        }

        private static void SetRow(Row row, string name, Band band)
        {
            row.Text.text = $"{name}: {band.Label}";
            row.Dot.color = band.Color;
        }
    }
}