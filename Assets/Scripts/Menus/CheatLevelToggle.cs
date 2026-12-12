using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl
{
    public class CheatLevelToggle : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;
        [SerializeField] private TMP_Text levelLabel;

        private Action<bool> onToggleChanged;


        public void Setup(string levelName, bool isCompleted, Action<bool> callback)
        {
            levelLabel.text = levelName;
            onToggleChanged = callback;

            toggle.SetIsOnWithoutNotify(isCompleted);
            toggle.onValueChanged.AddListener(HandleToggle);
        }

        private void HandleToggle(bool isOn)
        {
            onToggleChanged?.Invoke(isOn);
        }

        private void OnDestroy()
        {
            toggle.onValueChanged.RemoveListener(HandleToggle);
        }
    }
}
