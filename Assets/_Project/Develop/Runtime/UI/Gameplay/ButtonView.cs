#region

using System;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Gameplay
{
    public class ButtonView : MonoBehaviour, IView
    {
        public event Action ButtonClicked;

        [SerializeField] private Button _button;
        [SerializeField] private Transform _selectedTransform;
        [SerializeField] private IconCurrencyView _iconCurrencyView;
        [SerializeField] private Transform _lockedTransform;

        private void Awake()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        public void SetupVisuals(Sprite currencyIcon, string currencyValue, Sprite icon)
        {
            _iconCurrencyView.SetCurrencyIcon(currencyIcon);
            _iconCurrencyView.SetCurrencyValue(currencyValue);
            _iconCurrencyView.SetIcon(icon);
        }

        public void ChangeSelectedState(bool active)
        {
            _selectedTransform.gameObject.SetActive(active);
        }

        public void ChangeLockedState(bool active)
        {
            _button.interactable = active;
            _lockedTransform.gameObject.SetActive(active == false);
        }

        public void ChangeVisualsDisplayState(bool active)
        {
            gameObject.SetActive(active);
        }

        private void OnButtonClicked()
        {
            ButtonClicked?.Invoke();
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }
}