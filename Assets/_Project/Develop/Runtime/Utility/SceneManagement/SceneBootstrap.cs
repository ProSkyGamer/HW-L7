#region

using System.Collections;
using Runtime.Infrastructure.DI;
using UnityEngine;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public abstract class SceneBootstrap : MonoBehaviour
    {
        public abstract void ProcessRegistrations(DIContainer c, ISceneArgs args = null);
        public abstract IEnumerator Initialize();
        public abstract void Run();
    }
}