#region

using System;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupPresenterBase : IPresenter
    {
        public event Action<PopupPresenterBase> CloseRequested;

        protected abstract PopupViewBase View { get; }

        public virtual void Initialize()
        {
        }

        public void Show()
        {
            OnPreShow();

            View.Show();

            OnPostShow();
        }

        public void Hide(Action callback)
        {
            OnPreHide();

            View.Hide();

            OnPostHide();

            callback?.Invoke();
        }

        protected virtual void OnPreShow()
        {
            View.CloseRequested += OnCloseRequested;
        }

        protected void OnCloseRequested()
        {
            CloseRequested?.Invoke(this);
        }

        protected virtual void OnPostShow() { }

        protected virtual void OnPreHide()
        {
            View.CloseRequested -= OnCloseRequested;
        }

        protected virtual void OnPostHide() { }

        public virtual void Dispose()
        {
            View.CloseRequested -= OnCloseRequested;
        }
    }
}