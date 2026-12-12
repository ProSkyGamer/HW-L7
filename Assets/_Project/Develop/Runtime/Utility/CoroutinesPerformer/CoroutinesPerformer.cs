#region

using System.Collections;
using UnityEngine;

#endregion

namespace Runtime.Utility.CoroutinesPerformer
{
    public class CoroutinesPerformer : MonoBehaviour, ICoroutinesPerformer
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        public Coroutine StartPerform(IEnumerator coroutine)
        {
            Coroutine startedCoroutine = StartCoroutine(coroutine);

            return startedCoroutine;
        }

        public void StopPerform(Coroutine coroutine)
        {
            StopCoroutine(coroutine);
        }
    }
}