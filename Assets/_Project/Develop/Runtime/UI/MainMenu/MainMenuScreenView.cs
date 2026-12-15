#region

using System;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.MainMenu
{
    public class MainMenuScreenView : MonoBehaviour, IView
    {
        public event Action PlayButtonPressed;
        public event Action ShopButtonPressed;

        [field: SerializeField] public IconTextListView WalletView { get; private set; }
        [field: SerializeField] public DoubleTextListView WinLossView { get; private set; }

        [SerializeField] private Button _playButton;
        [SerializeField] private Button _shopButton;

        private void Awake()
        {
            _playButton.onClick.AddListener(OnPlayButtonPressed);
            _shopButton.onClick.AddListener(OnShopButtonPressed);
        }

        private void OnPlayButtonPressed()
        {
            PlayButtonPressed?.Invoke();
        }

        private void OnShopButtonPressed()
        {
            ShopButtonPressed?.Invoke();
        }

        private void OnDestroy()
        {
            _playButton.onClick.RemoveListener(OnPlayButtonPressed);
            _shopButton.onClick.RemoveListener(OnShopButtonPressed);
        }
    }
}