#region

using System;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.UI.CommonView
{
    public class DoubleTextPresenter<T> : IPresenter
    {
        private readonly DoubleTextView _view;
        private readonly IReadonlyVariable<T> _value;
        private readonly string _name;

        protected IDisposable ValueSubscription;

        public DoubleTextPresenter(DoubleTextView view, IReadonlyVariable<T> value, string name)
        {
            _view = view;
            _value = value;
            _name = name;
        }

        public void Initialize()
        {
            ValueSubscription = _value.Subscribe(ValueChanged);

            UpdateValue(_value.Value);
            UpdateName(_name);
        }

        protected virtual void ValueChanged(T oldValue, T newValue)
        {
            UpdateValue(newValue);
        }

        protected virtual void UpdateValue(T value)
        {
            _view.SetValue(value.ToString());
        }

        protected virtual void UpdateName(string name)
        {
            _view.SetName(name);
        }

        public void Dispose()
        {
            ValueSubscription?.Dispose();
        }
    }
}