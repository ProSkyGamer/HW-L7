#region

using System;
using System.Collections;
using DG.Tweening;
using Runtime.Utility.CoroutinesPerformer;
using UnityEngine;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupPresenterBase : IPresenter
    {
        public event Action<PopupPresenterBase> CloseRequested;

        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private Coroutine _process;

        protected abstract PopupViewBase View { get; }

        protected PopupPresenterBase(ICoroutinesPerformer coroutinesPerformer)
        {
            _coroutinesPerformer = coroutinesPerformer;
        }

        public virtual void Initialize()
        {
        }

        public void Show()
        {
            KillProcess();

            _process = _coroutinesPerformer.StartPerform(ProcessShow());
        }

        public void Hide(Action callback = null)
        {
            KillProcess();

            _process = _coroutinesPerformer.StartPerform(ProcessHide(callback));
        }

        private IEnumerator ProcessShow()
        {
            OnPreShow();

            yield return View.Show().WaitForCompletion();

            OnPostShow();
        }

        private IEnumerator ProcessHide(Action callback = null)
        {
            OnPreHide();

            yield return View.Hide().WaitForCompletion();

            OnPostHide();

            callback?.Invoke();
        }

        private void KillProcess()
        {
            if (_process != null)
                _coroutinesPerformer.StopPerform(_process);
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

            KillProcess();
        }
    }
}