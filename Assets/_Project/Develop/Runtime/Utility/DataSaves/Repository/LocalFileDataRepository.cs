#region

using System;
using System.Collections;
using System.IO;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class LocalFileDataRepository : IDataRepository
    {
        private readonly string _folderPath;
        private readonly string _fileExtension;

        public LocalFileDataRepository(string folderPath, string fileExtension)
        {
            _folderPath = folderPath;
            _fileExtension = fileExtension;
        }

        public IEnumerator Load(string key, Action<string> callback)
        {
            string text = File.ReadAllText(GetFullPathFor(key));

            callback?.Invoke(text);

            yield break;
        }

        public IEnumerator Save(string key, string data)
        {
            File.WriteAllText(GetFullPathFor(key), data);

            yield break;
        }

        public IEnumerator Remove(string key)
        {
            File.Delete(GetFullPathFor(key));

            yield break;
        }

        public IEnumerator Exists(string key, Action<bool> callback)
        {
            bool exists = File.Exists(GetFullPathFor(key));

            callback?.Invoke(exists);

            yield break;
        }

        private string GetFullPathFor(string key)
        {
            return $"{Path.Combine(_folderPath, key)}.{_fileExtension}";
        }
    }
}