using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreadBowl
{
    public class ConfirmPrompt : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;

        private Action onConfirm;

        private void Awake()
        {
            confirmButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(Close);
            Close();
        }

        public void Ask(string message, Action confirmed)
        {
            messageText.text = message;
            onConfirm = confirmed;
            panel.SetActive(true);
        }

        private void Confirm()
        {
            Action confirmed = onConfirm;
            Close();
            confirmed?.Invoke();
        }

        private void Close()
        {
            onConfirm = null;
            panel.SetActive(false);
        }
    }
}