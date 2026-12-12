#region

using System;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.UI.Wallet
{
    public class CurrencyPresenter : IPresenter
    {
        private readonly IReadonlyVariable<int> _currency;
        private readonly CurrencyTypes _currencyType;
        private readonly CurrencyIconConfig _currencyIconConfigData;

        private IDisposable _currencySubscription;

        public IconTextView View { get; }

        public CurrencyPresenter(IconTextView view, IReadonlyVariable<int> currency, CurrencyTypes currencyType,
            CurrencyIconConfig currencyIconConfigData)
        {
            View = view;
            _currency = currency;
            _currencyType = currencyType;
            _currencyIconConfigData = currencyIconConfigData;
        }

        public void Initialize()
        {
            _currencySubscription = _currency.Subscribe(OnCurrencyChanged);

            View.SetImage(_currencyIconConfigData.GetIcon(_currencyType));
            UpdateValue(_currency.Value);
        }

        private void OnCurrencyChanged(int arg1, int newValue)
        {
            UpdateValue(newValue);
        }

        private void UpdateValue(int value)
        {
            View.SetText(value.ToString());
        }

        public void Dispose()
        {
            _currencySubscription?.Dispose();
        }
    }
}