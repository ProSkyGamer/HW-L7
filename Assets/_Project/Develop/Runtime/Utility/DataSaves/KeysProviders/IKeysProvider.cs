namespace Runtime.Utility.DataSaves
{
    public interface IKeysProvider
    {
        public string GetKeyFor<TData>() where TData : ISaveData;
    }
}