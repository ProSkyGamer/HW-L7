#region

using System;
using System.Collections.Generic;
using Runtime.Utility.AssetsLoader;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.UI.Core
{
    public class ViewFactory
    {
        private readonly ResourcesAssetsLoader _assetsLoader;

        private readonly Dictionary<string, string> _viewIDToResourcePath = new()
        {
            { ViewIDs.CurrencyView, "UI/Wallet/CurrencyView" },
            { ViewIDs.DoubleTextView, "UI/Common/DoubleTextView" },
            { ViewIDs.DefeatPopup, "UI/Gameplay/DefeatPopup" },
            { ViewIDs.WinPopup, "UI/Gameplay/WinPopup" },
            { ViewIDs.ButtonView, "UI/Gameplay/ButtonView" },
            { ViewIDs.AbilitiesShopPopup, "UI/Abilities/AbilityShopPopup" },
            { ViewIDs.AbilityShopItemView, "UI/Abilities/AbilityShopItemView" }
        };

        public ViewFactory(ResourcesAssetsLoader assetsLoader)
        {
            _assetsLoader = assetsLoader;
        }

        public TView CreateView<TView>(string viewID, Transform parent = null) where TView : MonoBehaviour, IView
        {
            if (_viewIDToResourcePath.TryGetValue(viewID, out string resourcePath) == false)
                throw new ArgumentException($"Resorce path for {viewID} not found");

            GameObject viewPrefab = _assetsLoader.Load<GameObject>(resourcePath);
            GameObject instance = Object.Instantiate(viewPrefab, parent);

            TView view = instance.GetComponent<TView>();

            if (view == null)
                throw new InvalidOperationException($"Component with type {typeof(TView).Name} not found) on {viewPrefab.name}");

            return view;
        }

        public void ReleaseView<TView>(TView view) where TView : MonoBehaviour, IView
        {
            Object.Destroy(view.gameObject);
        }
    }
}