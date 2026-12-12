#region

using System;

#endregion

namespace Runtime.Utilities.Reactive
{
    public interface IReadonlyEvent
    {
        public IDisposable Subscribe(Action onInvokeAction);
    }

    public interface IReadonlyEvent<T>
    {
        public IDisposable Subscribe(Action<T> onInvokeAction);
    }

    public interface IReadonlyEvent<T, K>
    {
        public IDisposable Subscribe(Action<T, K> onInvokeAction);
    }
}