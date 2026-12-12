#region

using System;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupViewBase : MonoBehaviour, IShowableView
    {
        public event Action CloseRequested;

        [SerializeField] private CanvasGroup _mainGroup;
        [SerializeField] private Image _antiClicker;
        [SerializeField] private CanvasGroup _body;

        private void Awake()
        {
            _mainGroup.alpha = 0;
        }

        public void OnCloseButtonClicked()
        {
            CloseRequested?.Invoke();
        }

        public void Show()
        {
            OnPreShow();

            gameObject.SetActive(true);

            OnPostShow();
            _mainGroup.alpha = 1;
        }

        public void Hide()
        {
            OnPreHide();

            _mainGroup.alpha = 0;
            gameObject.SetActive(false);

            OnPostHide();
        }

        protected virtual void OnPreShow() { }

        protected virtual void OnPostShow() { }

        protected virtual void OnPreHide() { }

        protected virtual void OnPostHide() { }
    }
}