#region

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
    }
}