#region

using JetBrains.Annotations;
using UnityEngine;

#endregion

namespace Runtime.Utility.AssetsLoader
{
    public class ResourcesAssetsLoader
    {
        public T Load<T>([PathReference] string resourcePath) where T : Object
        {
            return Resources.Load<T>(resourcePath);
        }
    }
}