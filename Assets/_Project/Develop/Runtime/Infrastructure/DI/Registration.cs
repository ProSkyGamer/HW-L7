#region

using System;

#endregion

namespace Runtime.Infrastructure.DI
{
    public class Registration : IRegistrationOptions
    {
        private readonly Func<DIContainer, object> _creator;
        private object _instance;

        public bool IsNonLazy { get; private set; }

        public Registration(Func<DIContainer, object> creator)
        {
            _creator = creator;
        }

        public object CreateInstanceFrom(DIContainer container)
        {
            if (_instance != null)
                return _instance;

            if (_creator == null)
                throw new InvalidOperationException("Not has instance or creator");

            _instance = _creator.Invoke(container);

            return _instance;
        }

        public void OnInitialize()
        {
            if (_instance is IInitializable initializable)
                initializable.Initialize();
        }

        public void OnDispose()
        {
            if (_instance is IDisposable disposable)
                disposable.Dispose();
        }

        public void NonLazy()
        {
            IsNonLazy = true;
        }
    }
}