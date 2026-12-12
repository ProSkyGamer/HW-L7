#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Utilities.Reactive
{
    public class ReactiveEvent : IReadonlyEvent
    {
        private readonly List<Subscriber> _toAdd = new();
        private readonly List<Subscriber> _subscribers = new();
        private readonly List<Subscriber> _toRemove = new();

        public IDisposable Subscribe(Action onInvokeAction)
        {
            Subscriber subscriber = new Subscriber(onInvokeAction, Remove);
            _toAdd.Add(subscriber);

            return subscriber;
        }

        public void Invoke()
        {
            if (_toAdd.Count > 0)
            {
                _subscribers.AddRange(_toAdd);
                _toAdd.Clear();
            }

            if (_toRemove.Count > 0)
            {
                foreach (Subscriber subscriber in _toRemove)
                {
                    _subscribers.Remove(subscriber);
                }

                _toRemove.Clear();
            }

            foreach (Subscriber subscriber in _subscribers)
            {
                subscriber?.Invoke();
            }
        }

        private void Remove(Subscriber subscriber)
        {
            _toRemove.Add(subscriber);
        }
    }

    public class ReactiveEvent<T> : IReadonlyEvent<T>
    {
        private readonly List<Subscriber<T>> _toAdd = new();
        private readonly List<Subscriber<T>> _subscribers = new();
        private readonly List<Subscriber<T>> _toRemove = new();

        public IDisposable Subscribe(Action<T> onInvokeAction)
        {
            Subscriber<T> subscriber = new Subscriber<T>(onInvokeAction, Remove);
            _toAdd.Add(subscriber);

            return subscriber;
        }

        public void Invoke(T value)
        {
            if (_toAdd.Count > 0)
            {
                _subscribers.AddRange(_toAdd);
                _toAdd.Clear();
            }

            if (_toRemove.Count > 0)
            {
                foreach (Subscriber<T> subscriber in _toRemove)
                {
                    _subscribers.Remove(subscriber);
                }

                _toRemove.Clear();
            }

            foreach (Subscriber<T> subscriber in _subscribers)
            {
                subscriber?.Invoke(value);
            }
        }

        private void Remove(Subscriber<T> subscriber)
        {
            _toRemove.Add(subscriber);
        }
    }

    public class ReactiveEvent<T, K> : IReadonlyEvent<T, K>
    {
        private readonly List<Subscriber<T, K>> _toAdd = new();
        private readonly List<Subscriber<T, K>> _subscribers = new();
        private readonly List<Subscriber<T, K>> _toRemove = new();

        public IDisposable Subscribe(Action<T, K> onInvokeAction)
        {
            Subscriber<T, K> subscriber = new Subscriber<T, K>(onInvokeAction, Remove);
            _toAdd.Add(subscriber);

            return subscriber;
        }

        public void Invoke(T value1, K value2)
        {
            if (_toAdd.Count > 0)
            {
                _subscribers.AddRange(_toAdd);
                _toAdd.Clear();
            }

            if (_toRemove.Count > 0)
            {
                foreach (Subscriber<T, K> subscriber in _toRemove)
                {
                    _subscribers.Remove(subscriber);
                }

                _toRemove.Clear();
            }

            foreach (Subscriber<T, K> subscriber in _subscribers)
            {
                subscriber?.Invoke(value1, value2);
            }
        }

        private void Remove(Subscriber<T, K> subscriber)
        {
            _toRemove.Add(subscriber);
        }
    }
}