#region

using System.Collections.Generic;
using Runtime.Meta.Statistics;
using Runtime.UI.CommonView;
using Runtime.UI.Core;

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
            DoubleTextView winView = _viewFactory.CreateView<DoubleTextView>(ViewIDs.DoubleTextView);
            DoubleTextPresenter<int> winPresenter = _projectPresentersFactory.CreateDoubleTextPresenter(winView, _winLossStatistics.WinCount, "W");
            _presenters.Add(winPresenter);
            _listView.AddElement(winView);

            DoubleTextView lossView = _viewFactory.CreateView<DoubleTextView>(ViewIDs.DoubleTextView);
            DoubleTextPresenter<int> lossPresenter = _projectPresentersFactory.CreateDoubleTextPresenter(lossView, _winLossStatistics.LoseCount, "L");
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