#region

using System;
using Runtime.UI.AbilitiesShop;
using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.MainMenu
{
    public class MainMenuPopupService : PopupService
    {
        private readonly MainMenuUIRoot _root;

        public MainMenuPopupService(ViewFactory viewFactory, ProjectPresentersFactory projectPresentersFactory, MainMenuUIRoot mainMenuUIRoot) : base(
            viewFactory, projectPresentersFactory)
        {
            _root = mainMenuUIRoot;
        }

        protected override Transform PopupLayer => _root.PopupsLayer;

        public void OpenAbilitiesShop(Action closeCallback = null)
        {
            AbilitiesShopPopupView view = ViewFactory.CreateView<AbilitiesShopPopupView>(ViewIDs.AbilitiesShopPopup, PopupLayer);
            AbilitiesShopPopupPresenter presenter = ProjectPresentersFactory.CreateAbilitiesShopPopupPresenter(view);

            OnPopupCreated(presenter, view, () => { closeCallback?.Invoke(); });
        }
    }
}