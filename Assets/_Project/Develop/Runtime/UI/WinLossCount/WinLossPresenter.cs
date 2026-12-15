#region

using System.Collections.Generic;
using Runtime.Meta.Statistics;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.WinLossCount
{
    public class WinLossPresenter : IPresenter
    {
        private readonly DoubleTextListView _listView;
        private readonly ProjectPresentersFactory _projectPresentersFactory;
        private readonly WinLossStatistics _winLossStatistics;
        private readonly List<IPresenter> _presenters = new();
        private readonly ViewFactory _viewFactory;

        private readonly Color _winNameColor = new(0, 231, 144);
        private readonly Color _winValueColor = new(179, 255, 181);
        private readonly Color _lossNameColor = new(243, 115, 86);
        private readonly Color _lossValueColor = new(233, 145, 140);

        public WinLossPresenter(DoubleTextListView listView, ProjectPresentersFactory projectPresentersFactory, WinLossStatistics winLossStatistics,
            ViewFactory viewFactory)
        {
            _listView = listView;
            _projectPresentersFactory = projectPresentersFactory;
            _winLossStatistics = winLossStatistics;
            _viewFactory = viewFactory;
        }

        public void Initialize()
        {
            CreateWinLossTextViews();

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Initialize();
            }
        }

        private void CreateWinLossTextViews()
        {
            DoubleTextView winView = _viewFactory.CreateView<DoubleTextView>(ViewIDs.DoubleTextView, _listView.transform);
            DoubleTextPresenter<int> winPresenter = _projectPresentersFactory.CreateDoubleTextPresenter(winView, _winLossStatistics.WinCount, "W");

            winView.SetNameColor(_winNameColor);
            winView.SetValueColor(_winValueColor);

            _presenters.Add(winPresenter);
            _listView.AddElement(winView);

            DoubleTextView lossView = _viewFactory.CreateView<DoubleTextView>(ViewIDs.DoubleTextView, _listView.transform);
            DoubleTextPresenter<int> lossPresenter = _projectPresentersFactory.CreateDoubleTextPresenter(lossView, _winLossStatistics.LoseCount, "L");

            lossView.SetNameColor(_lossNameColor);
            lossView.SetValueColor(_lossValueColor);

            _presenters.Add(lossPresenter);
            _listView.AddElement(lossView);
        }

        public void Dispose()
        {
            foreach (IPresenter presenter in _presenters)
            {
                presenter.Dispose();
            }
        }
    }
}