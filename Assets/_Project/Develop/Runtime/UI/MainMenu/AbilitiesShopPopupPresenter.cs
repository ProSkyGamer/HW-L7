#region

using System.Collections.Generic;
using Runtime.Configs.Abilities;
using Runtime.Meta.Abilities;
using Runtime.UI.Core;
using Runtime.Utility.CoroutinesPerformer;

#endregion

namespace Runtime.UI.AbilitiesShop
{
    public class AbilitiesShopPopupPresenter : PopupPresenterBase
    {
        private readonly AbilitiesShopPopupView _view;
        private readonly AbilitiesService _abilitiesService;
        private readonly ProjectPresentersFactory _presentersFactory;
        private readonly ViewFactory _viewFactory;

        private readonly List<AbilityShopItemPresenter> _itemPresenters = new();
        private readonly List<AbilityShopItemView> _itemViews = new();

        protected override PopupViewBase View => _view;

        public AbilitiesShopPopupPresenter(AbilitiesShopPopupView view, AbilitiesService abilitiesService, ProjectPresentersFactory presentersFactory,
            ViewFactory viewFactory, ICoroutinesPerformer coroutinesPerformer) : base(coroutinesPerformer)
        {
            _view = view;
            _abilitiesService = abilitiesService;
            _presentersFactory = presentersFactory;
            _viewFactory = viewFactory;
        }

        public override void Initialize()
        {
            base.Initialize();

            foreach (AbilityConfig ability in _abilitiesService.AllAbilities)
            {
                AbilityShopItemView itemView = _viewFactory.CreateView<AbilityShopItemView>(ViewIDs.AbilityShopItemView, _view.ItemsList.transform);
                _view.ItemsList.AddElement(itemView);

                AbilityShopItemPresenter itemPresenter = _presentersFactory.CreateAbilityShopItemPresenter(itemView, ability);
                itemPresenter.Initialize();

                _itemViews.Add(itemView);
                _itemPresenters.Add(itemPresenter);
            }
        }

        public override void Dispose()
        {
            foreach (AbilityShopItemPresenter itemPresenter in _itemPresenters)
            {
                itemPresenter.Dispose();
            }

            foreach (AbilityShopItemView itemView in _itemViews)
            {
                if (itemView != null)
                    _viewFactory.ReleaseView(itemView);
            }

            _itemPresenters.Clear();
            _itemViews.Clear();

            base.Dispose();
        }
    }
}