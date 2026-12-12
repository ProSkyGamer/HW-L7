#region

using System;
using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Gameplay.ResultPopups
{
    public class DefeatPopupView : PopupViewBase
    {
        public event Action ContinueClicked;

        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private Button _continueButton;

        public void SetTitle(string title)
        {
            _title.text = title;
        }

        protected override void OnPreShow()
        {
            base.OnPreShow();

            _continueButton.onClick.AddListener(OnContinueButtonClicked);
        }

        protected override void OnPreHide()
        {
            base.OnPreHide();

            _continueButton.onClick.RemoveListener(OnContinueButtonClicked);
        }

        private void OnDisable()
        {
            _continueButton.onClick.RemoveListener(OnContinueButtonClicked);
        }

        private void OnContinueButtonClicked()
        {
            ContinueClicked?.Invoke();
        }
    }
}