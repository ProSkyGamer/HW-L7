#region

using System;
using Runtime.UI.Core;
using TMPro;
using UnityEngine;

#endregion

namespace Runtime.UI.Gameplay.ResultPopups
{
    public class WinPopupView : PopupViewBase
    {
        public event Action ContinueClicked;

        [SerializeField] private TextMeshProUGUI _title;

        public void SetTitle(string title)
        {
            _title.text = title;
        }

        public void OnContinueClicked()
        {
            ContinueClicked?.Invoke();
        }
    }
}