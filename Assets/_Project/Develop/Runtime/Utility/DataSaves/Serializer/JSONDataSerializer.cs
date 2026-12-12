#region

using Newtonsoft.Json;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class JSONDataSerializer : IDataSerializer
    {
        public string Serialize<TData>(TData data) where TData : ISaveData
        {
            return JsonConvert.SerializeObject(data, new JsonSerializerSettings
            {
                Formatting = Formatting.None,
                TypeNameHandling = TypeNameHandling.Auto
            });
        }

        public TData Deserialize<TData>(string data) where TData : ISaveData
        {
            return JsonConvert.DeserializeObject<TData>(data, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            });
        }
    }
}