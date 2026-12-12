#region

using System;

#endregion

namespace Runtime.Utilities.Reactive
{
    public interface IReadonlyVariable<T>
    {
        public IDisposable Subscribe(Action<T, T> action);

        public T Value { get; }
    }
}