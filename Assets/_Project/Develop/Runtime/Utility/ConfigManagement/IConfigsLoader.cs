#region

using System;
using System.Collections;
using System.Collections.Generic;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public interface IConfigsLoader
    {
        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> callback);
    }
}