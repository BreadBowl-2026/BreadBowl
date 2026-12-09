using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BreadBowl.Bowling
{
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private AudioClip pressedSound;

        private Selectable selectable;

        public bool IsHeld { get; private set; }

        public event Action Pressed;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
        }

        private void OnDisable()
        {
            Release();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            if (selectable != null && !selectable.IsInteractable())
            {
                return;
            }

            AudioManager.Instance?.PlayContinuousSfx(pressedSound);
            IsHeld = true;
            Pressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        private void Release()
        {
            if (!IsHeld)
            {
                return;
            }

            AudioManager.Instance?.StopContinuousSfx();
            IsHeld = false;
        }
    }
}
