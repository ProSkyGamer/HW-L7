#region

using System.Collections;
using UnityEngine;

#endregion

namespace Runtime.Utility.CoroutinesPerformer
{
    public interface ICoroutinesPerformer
    {
        public Coroutine StartPerform(IEnumerator coroutine);
        public void StopPerform(Coroutine coroutine);
    }
}