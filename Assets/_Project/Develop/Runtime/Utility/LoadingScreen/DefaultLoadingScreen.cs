#region

using UnityEngine;

#endregion

namespace Runtime.Utility.LoadingScreen
{
    public class DefaultLoadingScreen : MonoBehaviour, ILoadingScreen
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}