#region

using System;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayScreenView : MonoBehaviour, IView
    {
        public event Action StartNextWaveButtonPressed;
        public event Action PlacementMinesButtonPressed;

        [field: SerializeField] public IconTextView WavesCountView { get; private set; }
        [field: SerializeField] public IconTextView GoldCountView { get; private set; }
        [field: SerializeField] public DoubleIconTextView GameplayStageStatus { get; private set; }
        [SerializeField] private Button _startNextWaveButton;
        [SerializeField] private Button _turnOnPlacementMinesButton;
        [SerializeField] private Button _turnOffPlacementMinesButton;

        private void Awake()
        {
            _startNextWaveButton.onClick.AddListener(OnStartNextWaveButtonPressed);
            _turnOnPlacementMinesButton.onClick.AddListener(OnPlacementMinesButtonPressed);
            _turnOffPlacementMinesButton.onClick.AddListener(OnPlacementMinesButtonPressed);
        }

        public void ChangeNextWaveButtonVisibility(bool state)
        {
            _startNextWaveButton.gameObject.SetActive(state);
        }

        public void HidePlacementMinesButton()
        {
            _turnOnPlacementMinesButton.gameObject.SetActive(false);
            _turnOffPlacementMinesButton.gameObject.SetActive(false);
        }

        public void ChangePlacementMinesButtonState(bool isActive)
        {
            _turnOnPlacementMinesButton.gameObject.SetActive(isActive == false);
            _turnOffPlacementMinesButton.gameObject.SetActive(isActive);
        }

        private void OnPlacementMinesButtonPressed()
        {
            PlacementMinesButtonPressed?.Invoke();
        }

        private void OnStartNextWaveButtonPressed()
        {
            StartNextWaveButtonPressed?.Invoke();
        }

        private void OnDestroy()
        {
            _startNextWaveButton.onClick.RemoveListener(OnStartNextWaveButtonPressed);
            _turnOnPlacementMinesButton.onClick.RemoveListener(OnPlacementMinesButtonPressed);
            _turnOffPlacementMinesButton.onClick.RemoveListener(OnPlacementMinesButtonPressed);
        }
    }
}