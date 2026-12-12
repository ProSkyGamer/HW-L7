#region

using Runtime.Utilities.Reactive;
using Runtime.Utility.DataSaves;
using Runtime.Utility.DataSaves.DataProviders;

#endregion

namespace Runtime.Meta.Statistics
{
    public class WinLossStatistics : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly ReactiveVariable<int> _winCount = new();
        private readonly ReactiveVariable<int> _loseCount = new();

        public IReadonlyVariable<int> WinCount => _winCount;
        public IReadonlyVariable<int> LoseCount => _loseCount;

        public WinLossStatistics(PlayerDataProvider playerDataProvider)
        {
            playerDataProvider.RegisterReader(this);
            playerDataProvider.RegisterWriter(this);
        }

        public void AddWin()
        {
            _winCount.Value++;
        }

        public void AddLoss()
        {
            _loseCount.Value++;
        }

        public void ResetData()
        {
            _winCount.Value = 0;
            _loseCount.Value = 0;
        }

        public void ReadFrom(PlayerData data)
        {
            _winCount.Value = data.WinCount;
            _loseCount.Value = data.LossCount;
        }

        public void WriteTo(PlayerData data)
        {
            data.WinCount = _winCount.Value;
            data.LossCount = _loseCount.Value;
        }
    }
}