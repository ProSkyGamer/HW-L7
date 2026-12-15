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

        [field: SerializeField] public IconTextView WavesCountView { get; private set; }
        [field: SerializeField] public IconTextView GoldCountView { get; private set; }
        [field: SerializeField] public DoubleIconTextView GameplayStageStatus { get; private set; }
        [SerializeField] private Button _startNextWaveButton;
        [field: SerializeField] public ButtonViewElementsListView PlacementButtonListView { get; private set; }

        private void Awake()
        {
            _startNextWaveButton.onClick.AddListener(OnStartNextWaveButtonPressed);
        }

        public void ChangeNextWaveButtonVisibility(bool state)
        {
            _startNextWaveButton.gameObject.SetActive(state);
        }

        private void OnStartNextWaveButtonPressed()
        {
            StartNextWaveButtonPressed?.Invoke();
        }

        private void OnDestroy()
        {
            _startNextWaveButton.onClick.RemoveListener(OnStartNextWaveButtonPressed);
        }
    }
}