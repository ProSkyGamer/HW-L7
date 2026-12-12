#region

using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.PreparationState
{
    public class PreparationTiggerService
    {
        private bool _isTriggered;

        public bool CanContinue { get; private set; }

        public void Trigger()
        {
            CanContinue = false;
            _isTriggered = true;
        }

        public void Update(float deltaTime)
        {
            if (_isTriggered == false)
                return;

            if (Input.GetKeyDown(KeyCode.T))
                CanContinue = true;
        }

        public void Reset()
        {
            CanContinue = false;
            _isTriggered = false;
        }
    }
}