#region

using System;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.AbilitiesShop
{
    public class AbilityShopItemView : MonoBehaviour, IView
    {
        public event Action UpgradeClicked;

        [SerializeField] private Image _abilityIcon;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _descriptionText;

        [SerializeField] private GameObject _upgradeContainer;
        [SerializeField] private IconTextView _costView;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TextMeshProUGUI _upgradeButtonText;

        [SerializeField] private GameObject _maxLevelContainer;

        public IconTextView CostView => _costView;

        private void Awake()
        {
            _upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
        }

        private void OnDestroy()
        {
            _upgradeButton.onClick.RemoveListener(OnUpgradeButtonClicked);
        }

        public void SetIcon(Sprite sprite)
        {
            _abilityIcon.sprite = sprite;
        }

        public void SetLevelText(string text)
        {
            _levelText.text = text;
        }

        public void SetDescription(string text)
        {
            _descriptionText.text = text;
        }

        public void SetUpgradeButtonText(string text)
        {
            _upgradeButtonText.text = text;
        }

        public void SetUpgradeInteractable(bool value)
        {
            _upgradeButton.interactable = value;
        }

        public void ShowUpgrade()
        {
            _upgradeContainer.SetActive(true);
            _maxLevelContainer.SetActive(false);
        }

        public void ShowMaxLevel()
        {
            _upgradeContainer.SetActive(false);
            _maxLevelContainer.SetActive(true);
        }

        private void OnUpgradeButtonClicked()
        {
            UpgradeClicked?.Invoke();
        }
    }
}
