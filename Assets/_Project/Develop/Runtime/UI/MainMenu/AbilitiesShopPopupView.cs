#region

using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.AbilitiesShop
{
    public class AbilitiesShopPopupView : PopupViewBase
    {
        [SerializeField] private AbilityShopItemListView _itemsList;

        public AbilityShopItemListView ItemsList => _itemsList;
    }
}
