#region

using System;
using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupService : IDisposable
    {
        private class PopupInfo
        {
            public PopupViewBase View { get; }
            public Action CloseCallback { get; }

            public PopupInfo(PopupViewBase view, Action closeCallback)
            {
                View = view;
                CloseCallback = closeCallback;
            }
        }

        protected ViewFactory ViewFactory;
        protected ProjectPresentersFactory ProjectPresentersFactory;

        private readonly Dictionary<PopupPresenterBase, PopupInfo> _presenterToViewInfo = new();

        protected abstract Transform PopupLayer { get; }

        public PopupService(ViewFactory viewFactory, ProjectPresentersFactory projectPresentersFactory)
        {
            ViewFactory = viewFactory;
            ProjectPresentersFactory = projectPresentersFactory;
        }

        protected void OnPopupCreated(PopupPresenterBase popup, PopupViewBase view, Action closeCallback = null)
        {
            _presenterToViewInfo.Add(popup, new PopupInfo(view, closeCallback));

            popup.Initialize();
            popup.Show();

            popup.CloseRequested += ClosePopup;
        }

        public void ClosePopup(PopupPresenterBase popup)
        {
            popup.CloseRequested -= ClosePopup;

            popup.Hide(() =>
            {
                _presenterToViewInfo[popup].CloseCallback?.Invoke();

                DisposeFor(popup);
                _presenterToViewInfo.Remove(popup);
            });
        }

        private void DisposeFor(PopupPresenterBase popup)
        {
            popup.Dispose();

            ViewFactory.ReleaseView(_presenterToViewInfo[popup].View);
        }

        public void Dispose()
        {
            foreach (PopupPresenterBase popup in _presenterToViewInfo.Keys)
            {
                popup.CloseRequested -= ClosePopup;

                DisposeFor(popup);
            }

            _presenterToViewInfo.Clear();
        }
    }
}