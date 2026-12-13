#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.PreparationState
{
    public class PreparationTriggerService
    {
        private readonly ReactiveVariable<bool> _isTriggered = new();

        private readonly ReactiveVariable<bool> _canContinue = new();

        public IReadonlyVariable<bool> CanContinue => _canContinue;
        public IReadonlyVariable<bool> IsTriggered => _isTriggered;

        public void StartPreparationState()
        {
            _canContinue.Value = false;
            _isTriggered.Value = true;
        }

        public void AllowToContinue()
        {
            if (_isTriggered.Value == false || CanContinue.Value)
                return;

            _canContinue.Value = true;
        }

        public void Reset()
        {
            _canContinue.Value = false;
            _isTriggered.Value = false;
        }
    }
}