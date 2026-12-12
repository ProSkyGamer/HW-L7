#region

using System;
using Runtime.UI.Core;
using Runtime.UI.Gameplay.ResultPopups;
using UnityEngine;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayPopupService : PopupService
    {
        private readonly GameplayUIRoot _uiRoot;

        private readonly GameplayPresentersFactory _gameplayPresentersFactory;

        public GameplayPopupService(ViewFactory viewFactory, ProjectPresentersFactory projectPresentersFactory, GameplayUIRoot gameplayUIRoot,
            GameplayPresentersFactory gameplayPresentersFactory) : base(
            viewFactory, projectPresentersFactory)
        {
            _uiRoot = gameplayUIRoot;
            _gameplayPresentersFactory = gameplayPresentersFactory;
        }

        protected override Transform PopupLayer => _uiRoot.PopupsLayer;

        public void ShowDefeatPopup(Action callback = null)
        {
            DefeatPopupView view = ViewFactory.CreateView<DefeatPopupView>(ViewIDs.DefeatPopup, PopupLayer);
            DefeatPopupPresenter presenter = _gameplayPresentersFactory.CreateDefeatPopupPresenter(view);

            OnPopupCreated(presenter, view, callback);
        }

        public void ShowWinPopup(Action callback = null)
        {
            WinPopupView view = ViewFactory.CreateView<WinPopupView>(ViewIDs.WinPopup, PopupLayer);
            WinPopupPresenter presenter = _gameplayPresentersFactory.CreateWinPopupPresenter(view);

            OnPopupCreated(presenter, view, callback);
        }
    }
}