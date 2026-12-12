namespace Runtime.Utility.DataSaves
{
    public interface IDataSerializer
    {
        public string Serialize<TData>(TData data) where TData : ISaveData;

        public TData Deserialize<TData>(string data) where TData : ISaveData;
    }
}